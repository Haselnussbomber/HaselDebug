using System;
using System.Collections.Generic;

namespace CSGen;

internal enum RequestKind {
    Type,
    NamespaceWildcard,
    Member,
    AllMembersOfType,
}

internal sealed class RequestEntry {
    public RequestEntry(string rawText, int lineNumber, bool isExclusion, string pattern) {
        RawText = rawText;
        LineNumber = lineNumber;
        IsExclusion = isExclusion;
        Pattern = pattern;
    }

    public string RawText { get; }
    public int LineNumber { get; }
    public bool IsExclusion { get; }
    public string Pattern { get; }
}

internal sealed class ResolvedRequests {
    public HashSet<string> RequestedEnums { get; } = new(StringComparer.Ordinal);
    public HashSet<string> FullStructs { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, HashSet<string>> RequestedMembers { get; } = new(StringComparer.Ordinal);
    public HashSet<string> AllMembersStructs { get; } = new(StringComparer.Ordinal);
    public List<(int LineNumber, string Message, bool IsWarning)> Diagnostics { get; } = new();
}

internal static class RequestParser {
    public static List<RequestEntry> ParseLines(string content) {
        var entries = new List<RequestEntry>();
        var lines = content.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
        for (int i = 0; i < lines.Length; i++) {
            var line = lines[i];
            var trimmed = StripComment(line).Trim();
            if (trimmed.Length == 0)
                continue;

            bool isExclusion = false;
            if (trimmed[0] == '-') {
                isExclusion = true;
                trimmed = trimmed.Substring(1).Trim();
                if (trimmed.Length == 0)
                    continue;
            }

            entries.Add(new RequestEntry(line.Trim(), i + 1, isExclusion, trimmed));
        }
        return entries;
    }

    private static string StripComment(string line) {
        int hash = line.IndexOf('#');
        int slash = line.IndexOf("//", StringComparison.Ordinal);
        int cut = -1;
        if (hash >= 0 && slash >= 0) cut = Math.Min(hash, slash);
        else if (hash >= 0) cut = hash;
        else if (slash >= 0) cut = slash;
        return cut >= 0 ? line.Substring(0, cut) : line;
    }

    public static ResolvedRequests Resolve(StructDatabase db, IReadOnlyList<RequestEntry> entries) {
        var result = new ResolvedRequests();

        // Build lookup indices for short names and dotted names
        var enumsByShort = new Dictionary<string, List<EnumDef>>(StringComparer.Ordinal);
        var structsByShort = new Dictionary<string, List<StructDef>>(StringComparer.Ordinal);
        var typesByDotted = new Dictionary<string, string>(StringComparer.Ordinal);

        foreach (var e in db.Enums) {
            if (!enumsByShort.TryGetValue(e.Name, out var list))
                enumsByShort[e.Name] = list = new List<EnumDef>();
            list.Add(e);
            typesByDotted[ToDotted(e.Type)] = e.Type;
        }

        foreach (var s in db.Structs) {
            if (!structsByShort.TryGetValue(s.Name, out var list))
                structsByShort[s.Name] = list = new List<StructDef>();
            list.Add(s);
            typesByDotted[ToDotted(s.Type)] = s.Type;
        }

        foreach (var entry in entries) {
            var p = entry.Pattern;

            // 1. Namespace wildcard: Foo::Bar::* or Foo.Bar.*
            if (p.EndsWith("::*", StringComparison.Ordinal) || p.EndsWith(".*", StringComparison.Ordinal)) {
                var prefix = p.EndsWith("::*", StringComparison.Ordinal)
                    ? p.Substring(0, p.Length - 3)
                    : p.Substring(0, p.Length - 2);

                // Check if prefix is actually a struct name (meaning all members of that struct)
                if (TryResolveType(db, enumsByShort, structsByShort, typesByDotted, prefix, entry.LineNumber, result.Diagnostics, out var resolvedType, out var isEnum, reportNotFound: false)) {
                    if (!isEnum) {
                        if (entry.IsExclusion) {
                            result.AllMembersStructs.Remove(resolvedType);
                            result.RequestedMembers.Remove(resolvedType);
                        } else {
                            result.FullStructs.Add(resolvedType);
                            result.AllMembersStructs.Add(resolvedType);
                        }
                        continue;
                    }
                }

                // Otherwise treat as namespace wildcard
                var nsPrefixDotted = prefix.Replace("::", ".");
                var nsPrefixColon = prefix.Replace(".", "::") + "::";
                bool anyMatched = false;

                foreach (var e in db.Enums) {
                    if (string.Equals(e.Namespace, nsPrefixDotted, StringComparison.Ordinal) ||
                        e.Namespace.StartsWith(nsPrefixDotted + ".", StringComparison.Ordinal) ||
                        e.Type.StartsWith(nsPrefixColon, StringComparison.Ordinal)) {
                        anyMatched = true;
                        if (entry.IsExclusion) result.RequestedEnums.Remove(e.Type);
                        else result.RequestedEnums.Add(e.Type);
                    }
                }
                foreach (var s in db.Structs) {
                    if (string.Equals(s.Namespace, nsPrefixDotted, StringComparison.Ordinal) ||
                        s.Namespace.StartsWith(nsPrefixDotted + ".", StringComparison.Ordinal) ||
                        s.Type.StartsWith(nsPrefixColon, StringComparison.Ordinal)) {
                        anyMatched = true;
                        if (entry.IsExclusion) result.FullStructs.Remove(s.Type);
                        else result.FullStructs.Add(s.Type);
                    }
                }

                if (!anyMatched) {
                    result.Diagnostics.Add((entry.LineNumber, $"No types matched wildcard '{p}'.", true));
                }
                continue;
            }

            // 2. Direct type match (enum or struct)
            if (TryResolveType(db, enumsByShort, structsByShort, typesByDotted, p, entry.LineNumber, result.Diagnostics, out var typeName, out var typeIsEnum, reportNotFound: false)) {
                if (typeIsEnum) {
                    if (entry.IsExclusion) result.RequestedEnums.Remove(typeName);
                    else result.RequestedEnums.Add(typeName);
                } else {
                    if (entry.IsExclusion) {
                        result.FullStructs.Remove(typeName);
                        result.AllMembersStructs.Remove(typeName);
                        result.RequestedMembers.Remove(typeName);
                    } else {
                        result.FullStructs.Add(typeName);
                    }
                }
                continue;
            }

            // 3. Member / function match (including chained: Owner.Field1.Field2)
            if (TryResolveMemberChain(db, enumsByShort, structsByShort, typesByDotted, p, entry.LineNumber, entry.IsExclusion, result)) {
                continue;
            }

            // 4. Not found (or already reported ambiguity)
            TryResolveType(db, enumsByShort, structsByShort, typesByDotted, p, entry.LineNumber, result.Diagnostics, out _, out _, reportNotFound: true);
        }

        return result;
    }

    private static bool TryResolveType(
        StructDatabase db,
        Dictionary<string, List<EnumDef>> enumsByShort,
        Dictionary<string, List<StructDef>> structsByShort,
        Dictionary<string, string> typesByDotted,
        string query,
        int lineNumber,
        List<(int, string, bool)> diagnostics,
        out string resolvedType,
        out bool isEnum,
        bool reportNotFound) {

        // Exact YAML type
        if (db.EnumsByType.ContainsKey(query)) {
            resolvedType = query;
            isEnum = true;
            return true;
        }
        if (db.StructsByType.ContainsKey(query)) {
            resolvedType = query;
            isEnum = false;
            return true;
        }

        // Dotted or normalized :: form
        var dotted = ToDotted(query);
        if (typesByDotted.TryGetValue(dotted, out var exactFromDotted)) {
            resolvedType = exactFromDotted;
            isEnum = db.EnumsByType.ContainsKey(exactFromDotted);
            return true;
        }

        // Short name lookup
        enumsByShort.TryGetValue(query, out var enumMatches);
        structsByShort.TryGetValue(query, out var structMatches);
        int total = (enumMatches?.Count ?? 0) + (structMatches?.Count ?? 0);

        if (total == 1) {
            if (enumMatches is { Count: 1 }) {
                resolvedType = enumMatches[0].Type;
                isEnum = true;
                return true;
            }
            resolvedType = structMatches![0].Type;
            isEnum = false;
            return true;
        }

        if (total > 1) {
            var candidates = new List<string>();
            if (enumMatches != null) foreach (var e in enumMatches) candidates.Add(e.Type);
            if (structMatches != null) foreach (var s in structMatches) candidates.Add(s.Type);
            diagnostics.Add((lineNumber, $"Ambiguous type '{query}'. Matches: {string.Join(", ", candidates.GetRange(0, Math.Min(5, candidates.Count)))}{(candidates.Count > 5 ? ", ..." : "")}.", true));
            resolvedType = "";
            isEnum = false;
            return false;
        }

        if (reportNotFound) {
            diagnostics.Add((lineNumber, $"Type or member '{query}' was not found in structs YAML.", true));
        }

        resolvedType = "";
        isEnum = false;
        return false;
    }

    private static bool TryResolveMemberChain(
        StructDatabase db,
        Dictionary<string, List<EnumDef>> enumsByShort,
        Dictionary<string, List<StructDef>> structsByShort,
        Dictionary<string, string> typesByDotted,
        string pattern,
        int lineNumber,
        bool isExclusion,
        ResolvedRequests result) {

        // Find the longest prefix before '.' or '::' that resolves to a known type
        for (int i = pattern.Length - 1; i > 0; i--) {
            int sepLen = 0;
            if (pattern[i] == '.') sepLen = 1;
            else if (i >= 1 && pattern[i] == ':' && pattern[i - 1] == ':') sepLen = 2;
            else continue;

            int ownerEnd = sepLen == 2 ? i - 1 : i;
            if (ownerEnd <= 0) continue;

            var ownerPart = pattern.Substring(0, ownerEnd);
            var rest = pattern.Substring(i + 1);
            if (rest.Length == 0) continue;

            if (!TryResolveType(db, enumsByShort, structsByShort, typesByDotted, ownerPart, lineNumber, result.Diagnostics, out var ownerType, out var ownerIsEnum, reportNotFound: false))
                continue;

            if (ownerIsEnum) {
                result.Diagnostics.Add((lineNumber, $"'{ownerPart}' is an enum and does not have functions/members ('{pattern}').", true));
                return true;
            }

            var chain = rest.Split(new[] { "::", "." }, StringSplitOptions.None);
            var currentType = ownerType;

            for (int c = 0; c < chain.Length; c++) {
                var memberName = chain[c];
                var structDef = db.StructsByType[currentType];
                if (!HasMember(db, structDef, memberName)) {
                    result.Diagnostics.Add((lineNumber, $"Member or function '{memberName}' was not found on '{currentType}' (in '{pattern}').", true));
                    return true;
                }

                if (isExclusion && c == chain.Length - 1) {
                    if (result.RequestedMembers.TryGetValue(currentType, out var set))
                        set.Remove(memberName);
                } else if (!isExclusion) {
                    if (!result.RequestedMembers.TryGetValue(currentType, out var set))
                        result.RequestedMembers[currentType] = set = new HashSet<string>(StringComparer.Ordinal);
                    set.Add(memberName);
                }

                if (c + 1 < chain.Length) {
                    if (!TryGetMemberTargetStruct(db, structDef, memberName, out var nextType)) {
                        result.Diagnostics.Add((lineNumber, $"Member '{memberName}' on '{currentType}' is not a struct type (in '{pattern}').", true));
                        return true;
                    }
                    currentType = nextType;
                }
            }

            return true;
        }

        return false;
    }

    private static bool TryGetMemberTargetStruct(StructDatabase db, StructDef s, string memberName, out string targetStructType, HashSet<string>? visited = null) {
        visited ??= new HashSet<string>(StringComparer.Ordinal);
        if (!visited.Add(s.Type)) {
            targetStructType = "";
            return false;
        }

        foreach (var f in s.Fields) {
            if (f.Name == memberName) {
                var baseType = TypeResolver.StripPointers(f.Type, out _);
                if (db.StructsByType.ContainsKey(baseType)) {
                    targetStructType = baseType;
                    return true;
                }
            }
        }
        foreach (var sm in s.StaticMembers) {
            if (sm.Name == memberName || ("Get" + sm.Name) == memberName) {
                var baseType = TypeResolver.StripPointers(sm.ReturnType, out _);
                if (db.StructsByType.ContainsKey(baseType)) {
                    targetStructType = baseType;
                    return true;
                }
            }
        }
        foreach (var f in s.Fields) {
            if (f.Base) {
                var baseType = TypeResolver.StripPointers(f.Type, out _);
                if (db.StructsByType.TryGetValue(baseType, out var baseStruct) &&
                    TryGetMemberTargetStruct(db, baseStruct, memberName, out targetStructType, visited)) {
                    return true;
                }
            }
        }

        targetStructType = "";
        return false;
    }

    private static bool HasMember(StructDatabase db, StructDef s, string name, HashSet<string>? visited = null) {
        visited ??= new HashSet<string>(StringComparer.Ordinal);
        if (!visited.Add(s.Type)) return false;

        foreach (var f in s.Fields) {
            if (f.Name == name) return true;
            if (f.Bits != null) {
                foreach (var b in f.Bits) if (b.Name == name) return true;
            }
        }
        foreach (var mf in s.MemberFunctions) if (mf.Name == name) return true;
        foreach (var smf in s.StaticMemberFunctions) if (smf.Name == name) return true;
        foreach (var sm in s.StaticMembers) if (sm.Name == name || ("Get" + sm.Name) == name) return true;
        foreach (var vf in s.VirtualFunctions) if (vf.Name == name) return true;

        foreach (var f in s.Fields) {
            if (f.Base) {
                var baseType = TypeResolver.StripPointers(f.Type, out _);
                if (db.StructsByType.TryGetValue(baseType, out var baseStruct) && HasMember(db, baseStruct, name, visited))
                    return true;
            }
        }
        return false;
    }

    private static string ToDotted(string s) => s.Replace("::", ".");
}
