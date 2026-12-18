using System;
using System.Collections.Generic;
using System.Text;

namespace CSGen;

internal sealed class ClosureResult {
    public HashSet<string> Enums { get; } = new(StringComparer.Ordinal);
    /// <summary>All structs to emit (full, member-only, or opaque).</summary>
    public HashSet<string> Structs { get; } = new(StringComparer.Ordinal);
    /// <summary>Structs whose full field layout should be emitted.</summary>
    public HashSet<string> FullStructs { get; } = new(StringComparer.Ordinal);
    /// <summary>Member-only structs: maps struct type -> requested field/bitfield names (empty if only functions were requested).</summary>
    public Dictionary<string, HashSet<string>> PartialFields { get; } = new(StringComparer.Ordinal);
    /// <summary>
    /// Structs whose functions/static members should be emitted (null = all of them, otherwise specific named ones).
    /// </summary>
    public Dictionary<string, HashSet<string>?> StructFunctions { get; } = new(StringComparer.Ordinal);
}

internal sealed class TypeResolver {
    private readonly StructDatabase _db;
    private readonly string _rootNamespace;
    private readonly Dictionary<string, string> _csTypeCache = new(StringComparer.Ordinal);

    private static readonly HashSet<string> CSharpKeywords = new(StringComparer.Ordinal) {
        "abstract", "as", "base", "bool", "break", "byte", "case", "catch", "char", "checked",
        "class", "const", "continue", "decimal", "default", "delegate", "do", "double", "else",
        "enum", "event", "explicit", "extern", "false", "finally", "fixed", "float", "for",
        "foreach", "goto", "if", "implicit", "in", "int", "interface", "internal", "is", "lock",
        "long", "namespace", "new", "null", "object", "operator", "out", "override", "params",
        "private", "protected", "public", "readonly", "ref", "return", "sbyte", "sealed", "short",
        "sizeof", "stackalloc", "static", "string", "struct", "switch", "this", "throw", "true",
        "try", "typeof", "uint", "ulong", "unchecked", "unsafe", "ushort", "using", "virtual",
        "void", "volatile", "while"
    };

    public TypeResolver(StructDatabase db, string rootNamespace) {
        _db = db;
        _rootNamespace = rootNamespace.Trim('.');
    }

    public ClosureResult ComputeClosure(ResolvedRequests requests, bool includeAllFunctionsOnRequestedStructs, bool followPointers) {
        var result = new ClosureResult();
        var structQueue = new Queue<string>();

        void EnqueueEnum(string type) {
            if (_db.EnumsByType.ContainsKey(type))
                result.Enums.Add(type);
        }

        void EnsureStructDeclared(string type) {
            if (_db.StructsByType.TryGetValue(type, out var s) && result.Structs.Add(type)) {
                if (TryGetEnclosingStructType(s, out var parentType)) {
                    EnsureStructDeclared(parentType);
                }
            }
        }

        void EnqueueFullStruct(string type) {
            if (_db.StructsByType.TryGetValue(type, out var s)) {
                EnsureStructDeclared(type);
                if (result.FullStructs.Add(type)) {
                    structQueue.Enqueue(type);
                }
            }
        }

        foreach (var e in requests.RequestedEnums)
            EnqueueEnum(e);

        foreach (var s in requests.FullStructs) {
            EnqueueFullStruct(s);
            if (requests.AllMembersStructs.Contains(s) || (includeAllFunctionsOnRequestedStructs && !requests.RequestedMembers.ContainsKey(s))) {
                result.StructFunctions[s] = null; // null = all functions
            } else if (requests.RequestedMembers.TryGetValue(s, out var members)) {
                result.StructFunctions[s] = new HashSet<string>(members, StringComparer.Ordinal);
            }
        }

        void CollectTypeRef(string yamlType) {
            if (string.IsNullOrWhiteSpace(yamlType) || yamlType == "__fastcall")
                return;

            var baseType = StripPointers(yamlType, out int ptrDepth);
            if (TryMapPrimitive(baseType, out _))
                return;

            if (_db.EnumsByType.ContainsKey(baseType)) {
                EnqueueEnum(baseType);
                return;
            }
            if (_db.StructsByType.ContainsKey(baseType)) {
                if (ptrDepth > 0 && !followPointers) {
                    // Pointer target only needs an opaque struct declaration unless requested
                    EnsureStructDeclared(baseType);
                } else if (!requests.FullStructs.Contains(baseType) && requests.RequestedMembers.ContainsKey(baseType)) {
                    // Value-type target already has explicit member-only requests; keep it partial
                    EnsureStructDeclared(baseType);
                } else {
                    EnqueueFullStruct(baseType);
                }
            }
        }

        void CollectFieldRefs(FieldDef f) {
            CollectTypeRef(f.Type);
            if (f.ReturnType != null)
                CollectTypeRef(f.ReturnType);
            if (f.Parameters != null) {
                foreach (var p in f.Parameters)
                    CollectTypeRef(p.Type);
            }
            if (f.Bits != null) {
                foreach (var b in f.Bits)
                    CollectTypeRef(b.Type);
            }
        }

        // Member-only structs (e.g. Control.LocalPlayer or BattleChara.CharacterData)
        foreach (var kv in requests.RequestedMembers) {
            var typeName = kv.Key;
            if (requests.FullStructs.Contains(typeName))
                continue;
            if (!_db.StructsByType.TryGetValue(typeName, out var s))
                continue;

            EnsureStructDeclared(typeName);
            var requestedSet = kv.Value;
            var fieldSet = new HashSet<string>(StringComparer.Ordinal);
            result.PartialFields[typeName] = fieldSet;
            result.StructFunctions[typeName] = new HashSet<string>(requestedSet, StringComparer.Ordinal);

            foreach (var memberName in requestedSet) {
                if (TryFindFieldRecursive(s, memberName, 0, out var foundField, out _)) {
                    fieldSet.Add(memberName);
                    CollectFieldRefs(foundField);
                }
            }

            foreach (var vf in s.VirtualFunctions) {
                if (!requestedSet.Contains(vf.Name)) continue;
                if (vf.ReturnType != null) CollectTypeRef(vf.ReturnType);
                if (vf.Parameters != null) {
                    foreach (var p in vf.Parameters) CollectTypeRef(p.Type);
                }
            }
            foreach (var mf in s.MemberFunctions) {
                if (!requestedSet.Contains(mf.Name)) continue;
                CollectTypeRef(mf.ReturnType);
                foreach (var p in mf.Parameters) CollectTypeRef(p.Type);
            }
            foreach (var smf in s.StaticMemberFunctions) {
                if (!requestedSet.Contains(smf.Name)) continue;
                CollectTypeRef(smf.ReturnType);
                foreach (var p in smf.Parameters) CollectTypeRef(p.Type);
            }
            foreach (var sm in s.StaticMembers) {
                if (!requestedSet.Contains(sm.Name) && !requestedSet.Contains("Get" + sm.Name)) continue;
                CollectTypeRef(sm.ReturnType + "*");
            }
        }

        while (structQueue.Count > 0) {
            var typeName = structQueue.Dequeue();
            var s = _db.StructsByType[typeName];

            foreach (var f in s.Fields) {
                CollectFieldRefs(f);
            }

            if (result.StructFunctions.TryGetValue(typeName, out var allowedMembers)) {
                // Propagate function generation to base: true structs so inherited methods are available
                if (allowedMembers == null) {
                    foreach (var f in s.Fields) {
                        if (f.Base) {
                            var baseType = StripPointers(f.Type, out _);
                            if (_db.StructsByType.ContainsKey(baseType) && !result.StructFunctions.ContainsKey(baseType)) {
                                result.StructFunctions[baseType] = null;
                            }
                        }
                    }
                }
                foreach (var vf in s.VirtualFunctions) {
                    if (allowedMembers != null && !allowedMembers.Contains(vf.Name)) continue;
                    if (vf.ReturnType != null) CollectTypeRef(vf.ReturnType);
                    if (vf.Parameters != null) {
                        foreach (var p in vf.Parameters) CollectTypeRef(p.Type);
                    }
                }
                foreach (var mf in s.MemberFunctions) {
                    if (allowedMembers != null && !allowedMembers.Contains(mf.Name)) continue;
                    CollectTypeRef(mf.ReturnType);
                    foreach (var p in mf.Parameters) CollectTypeRef(p.Type);
                }
                foreach (var smf in s.StaticMemberFunctions) {
                    if (allowedMembers != null && !allowedMembers.Contains(smf.Name)) continue;
                    CollectTypeRef(smf.ReturnType);
                    foreach (var p in smf.Parameters) CollectTypeRef(p.Type);
                }
                foreach (var sm in s.StaticMembers) {
                    if (allowedMembers != null && !allowedMembers.Contains(sm.Name) && !allowedMembers.Contains("Get" + sm.Name)) continue;
                    CollectTypeRef(sm.ReturnType + "*");
                }
            }
        }

        return result;
    }

    public bool TryFindFieldRecursive(StructDef s, string name, int baseOffset, out FieldDef field, out int totalOffset, HashSet<string>? visited = null) {
        visited ??= new HashSet<string>(StringComparer.Ordinal);
        if (!visited.Add(s.Type)) {
            field = null!;
            totalOffset = 0;
            return false;
        }

        foreach (var f in s.Fields) {
            if (f.Name == name) {
                field = f;
                totalOffset = f.Offset >= 0 ? baseOffset + f.Offset : -1;
                return true;
            }
            if (f.Bits != null) {
                foreach (var b in f.Bits) {
                    if (b.Name == name) {
                        field = f;
                        totalOffset = f.Offset >= 0 ? baseOffset + f.Offset : -1;
                        return true;
                    }
                }
            }
        }

        foreach (var f in s.Fields) {
            if (f.Base) {
                var baseType = StripPointers(f.Type, out _);
                if (_db.StructsByType.TryGetValue(baseType, out var baseStruct)) {
                    int nextOffset = baseOffset + Math.Max(0, f.Offset);
                    if (TryFindFieldRecursive(baseStruct, name, nextOffset, out field, out totalOffset, visited))
                        return true;
                }
            }
        }

        field = null!;
        totalOffset = 0;
        return false;
    }

    public bool TryGetEnclosingStructType(StructDef s, out string parentType) {
        if (!string.IsNullOrEmpty(s.Namespace) && _db.StructsByType.ContainsKey(s.Namespace)) {
            parentType = s.Namespace;
            return true;
        }
        var lastColon = s.Type.LastIndexOf("::", StringComparison.Ordinal);
        if (lastColon > 0) {
            var candidate = s.Type.Substring(0, lastColon);
            if (_db.StructsByType.ContainsKey(candidate)) {
                parentType = candidate;
                return true;
            }
        }
        parentType = "";
        return false;
    }

    public bool TryGetEnclosingStructType(EnumDef e, out string parentType) {
        if (!string.IsNullOrEmpty(e.Namespace) && _db.StructsByType.ContainsKey(e.Namespace)) {
            parentType = e.Namespace;
            return true;
        }
        var lastColon = e.Type.LastIndexOf("::", StringComparison.Ordinal);
        if (lastColon > 0) {
            var candidate = e.Type.Substring(0, lastColon);
            if (_db.StructsByType.ContainsKey(candidate)) {
                parentType = candidate;
                return true;
            }
        }
        parentType = "";
        return false;
    }

    public string GetCSharpNamespace(string yamlNamespace) {
        // If nested inside a struct, walk up to the enclosing struct's namespace
        var ns = yamlNamespace;
        while (!string.IsNullOrEmpty(ns) && _db.StructsByType.TryGetValue(ns, out var parent)) {
            ns = parent.Namespace;
        }
        if (ns.Contains("::")) {
            var idx = ns.LastIndexOf("::", StringComparison.Ordinal);
            ns = idx > 0 ? ns.Substring(0, idx).Replace("::", ".") : "";
        }

        if (string.IsNullOrEmpty(_rootNamespace))
            return ns;
        if (string.IsNullOrEmpty(ns))
            return _rootNamespace;
        return $"{_rootNamespace}.{ns}";
    }

    public List<string> GetEnclosingStructNames(StructDef s) {
        var list = new List<string>();
        var cur = s;
        while (TryGetEnclosingStructType(cur, out var parentType)) {
            var parent = _db.StructsByType[parentType];
            list.Add(GetCSharpSimpleName(parent));
            cur = parent;
        }
        list.Reverse();
        return list;
    }

    public List<string> GetEnclosingStructNames(EnumDef e) {
        var list = new List<string>();
        if (TryGetEnclosingStructType(e, out var parentType)) {
            var parent = _db.StructsByType[parentType];
            list.AddRange(GetEnclosingStructNames(parent));
            list.Add(GetCSharpSimpleName(parent));
        }
        return list;
    }

    public string GetCSharpSimpleName(EnumDef e) {
        var name = SanitizeIdentifier(e.Name);
        if (TryGetEnclosingStructType(e, out var parentType) && HasMemberNamed(_db.StructsByType[parentType], name))
            return name + "Enum";
        return name;
    }

    public string GetCSharpSimpleName(StructDef s) {
        string baseName;
        if (!s.Type.Contains("<")) {
            baseName = SanitizeIdentifier(s.Name);
        } else {
            // Monomorphized generic struct: e.g. ConstantBufferPointer<Client::Graphics::Render::VerticalFogPlateConstants>
            var ltIdx = s.Type.IndexOf('<');
            var gtIdx = s.Type.LastIndexOf('>');
            if (ltIdx > 0 && gtIdx > ltIdx) {
                var basePart = s.Name;
                var tickIdx = basePart.IndexOf('`');
                if (tickIdx > 0) basePart = basePart.Substring(0, tickIdx);
                var argsPart = s.Type.Substring(ltIdx + 1, gtIdx - ltIdx - 1);
                var sanitizedArgs = SanitizeGenericArgs(argsPart);
                baseName = SanitizeIdentifier($"{basePart}_{sanitizedArgs}");
            } else {
                baseName = SanitizeIdentifier(s.Name);
            }
        }

        if (TryGetEnclosingStructType(s, out var parentType) && HasMemberNamed(_db.StructsByType[parentType], baseName))
            return baseName + (s.Union ? "Union" : "Type");
        return baseName;
    }

    private static bool HasMemberNamed(StructDef parent, string csName) {
        foreach (var f in parent.Fields) {
            if (SanitizeIdentifier(f.Name) == csName)
                return true;
        }
        return false;
    }

    private static string SanitizeGenericArgs(string args) {
        var sb = new StringBuilder(args.Length);
        var parts = args.Split(',');
        for (int i = 0; i < parts.Length; i++) {
            if (i > 0) sb.Append("__");
            var p = parts[i].Trim();
            int ptrCount = 0;
            while (p.EndsWith("*", StringComparison.Ordinal)) {
                ptrCount++;
                p = p.Substring(0, p.Length - 1).TrimEnd();
            }
            // Take only the short name after last :: (unless it has nested < >)
            if (!p.Contains("<")) {
                var lastColon = p.LastIndexOf("::", StringComparison.Ordinal);
                if (lastColon >= 0) p = p.Substring(lastColon + 2);
            }
            foreach (char c in p) {
                if (char.IsLetterOrDigit(c) || c == '_') sb.Append(c);
                else if (c == ' ' || c == ':' || c == '<' || c == '>' || c == ',') sb.Append('_');
            }
            for (int k = 0; k < ptrCount; k++) sb.Append("Ptr");
        }
        return sb.ToString();
    }

    public string ResolveType(string yamlType, out bool isResolved) {
        if (string.IsNullOrWhiteSpace(yamlType)) {
            isResolved = false;
            return "void*";
        }

        if (_csTypeCache.TryGetValue(yamlType, out var cached)) {
            isResolved = true;
            return cached;
        }

        var baseType = StripPointers(yamlType, out int ptrDepth);
        var ptrSuffix = ptrDepth > 0 ? new string('*', ptrDepth) : "";

        if (TryMapPrimitive(baseType, out var prim)) {
            // Note: in CExporter, `char` is `bool` (1 byte), but `char*` is `CStringPointer` (UTF-8 byte*)
            if (baseType == "char" && ptrDepth > 0)
                prim = "byte";
            var res = prim + ptrSuffix;
            _csTypeCache[yamlType] = res;
            isResolved = true;
            return res;
        }

        if (_db.EnumsByType.TryGetValue(baseType, out var enumDef)) {
            var fqn = BuildFqn(enumDef.Namespace, GetEnclosingStructNames(enumDef), GetCSharpSimpleName(enumDef)) + ptrSuffix;
            _csTypeCache[yamlType] = fqn;
            isResolved = true;
            return fqn;
        }

        if (_db.StructsByType.TryGetValue(baseType, out var structDef)) {
            var fqn = BuildFqn(structDef.Namespace, GetEnclosingStructNames(structDef), GetCSharpSimpleName(structDef)) + ptrSuffix;
            _csTypeCache[yamlType] = fqn;
            isResolved = true;
            return fqn;
        }

        // Fallback for external/unexported types (e.g. Component::Exd::Sheets::*)
        isResolved = false;
        return ptrDepth > 0 ? "void*" : "nint";
    }

    public string ResolveUnderlyingEnumType(string underlying) {
        return TryMapPrimitive(underlying, out var prim) ? prim : "int";
    }

    public string ResolveBitType(string bitType, int size) {
        if (size == 1 && (bitType == "byte" || bitType == "char" || bitType == "__int8"))
            return "bool";
        return ResolveType(bitType, out _);
    }

    public string BuildFunctionPointerType(string? returnType, IReadOnlyList<FunctionParamDef>? parameters) {
        var sb = new StringBuilder();
        sb.Append("delegate* unmanaged<");
        if (parameters != null) {
            foreach (var p in parameters) {
                sb.Append(ResolveType(p.Type, out _));
                sb.Append(", ");
            }
        }
        sb.Append(string.IsNullOrEmpty(returnType) ? "void" : ResolveType(returnType!, out _));
        sb.Append('>');
        return sb.ToString();
    }

    private string BuildFqn(string yamlNamespace, List<string> enclosing, string simpleName) {
        var ns = GetCSharpNamespace(yamlNamespace);
        var sb = new StringBuilder();
        sb.Append("global::");
        if (!string.IsNullOrEmpty(ns)) {
            sb.Append(ns).Append('.');
        }
        foreach (var enc in enclosing) {
            sb.Append(enc).Append('.');
        }
        sb.Append(simpleName);
        return sb.ToString();
    }

    public static string StripPointers(string type, out int pointerDepth) {
        pointerDepth = 0;
        var t = type.Trim();
        while (t.EndsWith("*", StringComparison.Ordinal)) {
            pointerDepth++;
            t = t.Substring(0, t.Length - 1).TrimEnd();
        }
        return t;
    }

    public static bool TryMapPrimitive(string type, out string csType) {
        switch (type) {
            case "void": csType = "void"; return true;
            case "byte": csType = "byte"; return true;
            case "__int8": csType = "sbyte"; return true;
            case "char": csType = "bool"; return true; // CExporter maps bool -> "char"
            case "wchar_t": csType = "char"; return true;
            case "__int16": csType = "short"; return true;
            case "unsigned __int16": csType = "ushort"; return true;
            case "int": csType = "int"; return true;
            case "unsigned int": csType = "uint"; return true;
            case "__int64": csType = "long"; return true;
            case "unsigned __int64": csType = "ulong"; return true;
            case "float": csType = "float"; return true;
            case "double": csType = "double"; return true;
            default: csType = ""; return false;
        }
    }

    public static bool IsFixedBufferPrimitive(string csType) {
        return csType is "byte" or "sbyte" or "short" or "ushort" or "int" or "uint"
            or "long" or "ulong" or "float" or "double" or "char" or "bool";
    }

    public static string SanitizeIdentifier(string name) {
        if (string.IsNullOrEmpty(name))
            return "_unnamed";

        var sb = new StringBuilder(name.Length);
        for (int i = 0; i < name.Length; i++) {
            char c = name[i];
            if (i == 0 && char.IsDigit(c))
                sb.Append('_');
            if (char.IsLetterOrDigit(c) || c == '_')
                sb.Append(c);
            else
                sb.Append('_');
        }

        var result = sb.ToString();
        if (CSharpKeywords.Contains(result))
            return "@" + result;
        return result;
    }
}
