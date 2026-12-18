using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace CSGen;

internal static class YamlParser {
    private enum RootSection { None, Enums, Structs }
    private enum StructSubSection { None, Fields, VirtualFunctions, MemberFunctions, StaticMembers, StaticMemberFunctions }
    private enum FieldSubSection { None, Bits, Parameters }

    public static StructDatabase Parse(string yamlContent) {
        var db = new StructDatabase();
        using var reader = new StringReader(yamlContent);

        var root = RootSection.None;
        EnumDef? currentEnum = null;
        bool inEnumValues = false;
        int enumValuesIndent = -1;

        StructDef? currentStruct = null;
        var structSub = StructSubSection.None;
        int structSubIndent = -1;

        FieldDef? currentField = null;
        var fieldSub = FieldSubSection.None;
        int fieldSubIndent = -1;
        BitFieldDef? currentBit = null;
        FunctionParamDef? currentParam = null;

        VirtualFunctionDef? currentVFunc = null;
        MemberFunctionDef? currentMFunc = null;
        StaticMemberDef? currentStaticMember = null;
        bool inRelativeOffsets = false;
        int relativeOffsetsIndent = -1;

        string? rawLine;
        while ((rawLine = reader.ReadLine()) != null) {
            if (string.IsNullOrWhiteSpace(rawLine))
                continue;

            var indent = CountLeadingSpaces(rawLine);
            var line = rawLine.AsSpan(indent).TrimEnd();
            if (line.IsEmpty || line[0] == '#')
                continue;

            // Top-level keys at indent 0 (not starting with '-')
            if (indent == 0 && line[0] != '-') {
                inEnumValues = false;
                structSub = StructSubSection.None;
                fieldSub = FieldSubSection.None;
                inRelativeOffsets = false;
                currentEnum = null;
                currentStruct = null;

                if (line.StartsWith("enums:".AsSpan())) {
                    root = RootSection.Enums;
                } else if (line.StartsWith("structs:".AsSpan())) {
                    root = RootSection.Structs;
                } else {
                    root = RootSection.None;
                }
                continue;
            }

            if (root == RootSection.Enums) {
                if (inEnumValues && indent > enumValuesIndent && !line.StartsWith("- ".AsSpan())) {
                    if (currentEnum != null && TrySplitKeyValue(line, out var k, out var v)) {
                        currentEnum.Values.Add(new KeyValuePair<string, string>(Unquote(k), Unquote(v)));
                    }
                    continue;
                }
                inEnumValues = false;

                if (line.StartsWith("- ".AsSpan())) {
                    currentEnum = new EnumDef();
                    db.Enums.Add(currentEnum);
                    line = line.Slice(2).TrimStart();
                }

                if (currentEnum != null && TrySplitKeyValue(line, out var key, out var val)) {
                    var k = Unquote(key);
                    var v = Unquote(val);
                    switch (k) {
                        case "type": currentEnum.Type = v; break;
                        case "name": currentEnum.Name = v; break;
                        case "underlying": currentEnum.Underlying = v; break;
                        case "namespace": currentEnum.Namespace = v; break;
                        case "flags": currentEnum.Flags = ParseBool(v); break;
                        case "values":
                            if (v != "{}") {
                                inEnumValues = true;
                                enumValuesIndent = indent;
                            }
                            break;
                    }
                }
            } else if (root == RootSection.Structs) {
                // Start of a new struct item at root list indent (indent == 0)
                if (indent == 0 && line.StartsWith("- ".AsSpan())) {
                    currentStruct = new StructDef();
                    db.Structs.Add(currentStruct);
                    structSub = StructSubSection.None;
                    fieldSub = FieldSubSection.None;
                    inRelativeOffsets = false;
                    currentField = null;
                    currentBit = null;
                    currentParam = null;
                    currentVFunc = null;
                    currentMFunc = null;
                    currentStaticMember = null;

                    line = line.Slice(2).TrimStart();
                    if (TrySplitKeyValue(line, out var sk, out var sv)) {
                        ApplyStructProperty(currentStruct, Unquote(sk), Unquote(sv));
                    }
                    continue;
                }

                if (currentStruct == null)
                    continue;

                // Check if we exited a sub-section by dedenting back to struct property level
                if (structSub != StructSubSection.None && indent <= structSubIndent && !line.StartsWith("- ".AsSpan())) {
                    structSub = StructSubSection.None;
                    fieldSub = FieldSubSection.None;
                    inRelativeOffsets = false;
                }

                if (structSub == StructSubSection.None) {
                    if (TrySplitKeyValue(line, out var sk, out var sv)) {
                        var k = Unquote(sk);
                        var v = Unquote(sv);
                        switch (k) {
                            case "fields":
                                if (v != "[]") {
                                    structSub = StructSubSection.Fields;
                                    structSubIndent = indent;
                                }
                                break;
                            case "virtual_functions":
                                if (v != "[]") {
                                    structSub = StructSubSection.VirtualFunctions;
                                    structSubIndent = indent;
                                }
                                break;
                            case "member_functions":
                                if (v != "[]") {
                                    structSub = StructSubSection.MemberFunctions;
                                    structSubIndent = indent;
                                }
                                break;
                            case "static_members":
                                if (v != "[]") {
                                    structSub = StructSubSection.StaticMembers;
                                    structSubIndent = indent;
                                }
                                break;
                            case "static_member_functions":
                                if (v != "[]") {
                                    structSub = StructSubSection.StaticMemberFunctions;
                                    structSubIndent = indent;
                                }
                                break;
                            default:
                                ApplyStructProperty(currentStruct, k, v);
                                break;
                        }
                    }
                    continue;
                }

                // Inside one of the struct's list subsections
                if (structSub == StructSubSection.Fields) {
                    if (fieldSub != FieldSubSection.None && indent <= fieldSubIndent && !line.StartsWith("- ".AsSpan())) {
                        fieldSub = FieldSubSection.None;
                    }

                    if (indent == structSubIndent && line.StartsWith("- ".AsSpan())) {
                        currentField = new FieldDef();
                        currentStruct.Fields.Add(currentField);
                        fieldSub = FieldSubSection.None;
                        currentBit = null;
                        currentParam = null;
                        line = line.Slice(2).TrimStart();
                        if (TrySplitKeyValue(line, out var fk, out var fv)) {
                            ApplyFieldProperty(currentField, Unquote(fk), Unquote(fv), indent, ref fieldSub, ref fieldSubIndent);
                        }
                        continue;
                    }

                    if (currentField == null) continue;

                    if (fieldSub == FieldSubSection.Bits) {
                        if (line.StartsWith("- ".AsSpan())) {
                            currentBit = new BitFieldDef();
                            currentField.Bits ??= new List<BitFieldDef>();
                            currentField.Bits.Add(currentBit);
                            line = line.Slice(2).TrimStart();
                        }
                        if (currentBit != null && TrySplitKeyValue(line, out var bk, out var bv)) {
                            var k = Unquote(bk);
                            var v = Unquote(bv);
                            switch (k) {
                                case "type": currentBit.Type = v; break;
                                case "offset": currentBit.Offset = ParseInt(v); break;
                                case "size": currentBit.Size = ParseInt(v); break;
                                case "name": currentBit.Name = v; break;
                            }
                        }
                    } else if (fieldSub == FieldSubSection.Parameters) {
                        if (line.StartsWith("- ".AsSpan())) {
                            currentParam = new FunctionParamDef();
                            currentField.Parameters ??= new List<FunctionParamDef>();
                            currentField.Parameters.Add(currentParam);
                            line = line.Slice(2).TrimStart();
                        }
                        if (currentParam != null && TrySplitKeyValue(line, out var pk, out var pv)) {
                            var k = Unquote(pk);
                            var v = Unquote(pv);
                            switch (k) {
                                case "type": currentParam.Type = v; break;
                                case "name": currentParam.Name = v; break;
                            }
                        }
                    } else if (TrySplitKeyValue(line, out var fk, out var fv)) {
                        ApplyFieldProperty(currentField, Unquote(fk), Unquote(fv), indent, ref fieldSub, ref fieldSubIndent);
                    }
                } else if (structSub == StructSubSection.VirtualFunctions) {
                    if (fieldSub != FieldSubSection.None && indent <= fieldSubIndent && !line.StartsWith("- ".AsSpan())) {
                        fieldSub = FieldSubSection.None;
                    }

                    if (indent == structSubIndent && line.StartsWith("- ".AsSpan())) {
                        currentVFunc = new VirtualFunctionDef();
                        currentStruct.VirtualFunctions.Add(currentVFunc);
                        fieldSub = FieldSubSection.None;
                        currentParam = null;
                        line = line.Slice(2).TrimStart();
                        if (TrySplitKeyValue(line, out var vk, out var vv)) {
                            ApplyVFuncProperty(currentVFunc, Unquote(vk), Unquote(vv), indent, ref fieldSub, ref fieldSubIndent);
                        }
                        continue;
                    }

                    if (currentVFunc == null) continue;

                    if (fieldSub == FieldSubSection.Parameters) {
                        if (line.StartsWith("- ".AsSpan())) {
                            currentParam = new FunctionParamDef();
                            currentVFunc.Parameters ??= new List<FunctionParamDef>();
                            currentVFunc.Parameters.Add(currentParam);
                            line = line.Slice(2).TrimStart();
                        }
                        if (currentParam != null && TrySplitKeyValue(line, out var pk, out var pv)) {
                            var k = Unquote(pk);
                            var v = Unquote(pv);
                            switch (k) {
                                case "type": currentParam.Type = v; break;
                                case "name": currentParam.Name = v; break;
                            }
                        }
                    } else if (TrySplitKeyValue(line, out var vk, out var vv)) {
                        ApplyVFuncProperty(currentVFunc, Unquote(vk), Unquote(vv), indent, ref fieldSub, ref fieldSubIndent);
                    }
                } else if (structSub == StructSubSection.MemberFunctions || structSub == StructSubSection.StaticMemberFunctions) {
                    if (fieldSub != FieldSubSection.None && indent <= fieldSubIndent && !line.StartsWith("- ".AsSpan())) {
                        fieldSub = FieldSubSection.None;
                    }

                    if (indent == structSubIndent && line.StartsWith("- ".AsSpan())) {
                        currentMFunc = new MemberFunctionDef();
                        if (structSub == StructSubSection.MemberFunctions)
                            currentStruct.MemberFunctions.Add(currentMFunc);
                        else
                            currentStruct.StaticMemberFunctions.Add(currentMFunc);
                        fieldSub = FieldSubSection.None;
                        currentParam = null;
                        line = line.Slice(2).TrimStart();
                        if (TrySplitKeyValue(line, out var mk, out var mv)) {
                            ApplyMFuncProperty(currentMFunc, Unquote(mk), Unquote(mv), indent, ref fieldSub, ref fieldSubIndent);
                        }
                        continue;
                    }

                    if (currentMFunc == null) continue;

                    if (fieldSub == FieldSubSection.Parameters) {
                        if (line.StartsWith("- ".AsSpan())) {
                            currentParam = new FunctionParamDef();
                            currentMFunc.Parameters.Add(currentParam);
                            line = line.Slice(2).TrimStart();
                        }
                        if (currentParam != null && TrySplitKeyValue(line, out var pk, out var pv)) {
                            var k = Unquote(pk);
                            var v = Unquote(pv);
                            switch (k) {
                                case "type": currentParam.Type = v; break;
                                case "name": currentParam.Name = v; break;
                            }
                        }
                    } else if (TrySplitKeyValue(line, out var mk, out var mv)) {
                        ApplyMFuncProperty(currentMFunc, Unquote(mk), Unquote(mv), indent, ref fieldSub, ref fieldSubIndent);
                    }
                } else if (structSub == StructSubSection.StaticMembers) {
                    if (inRelativeOffsets && indent <= relativeOffsetsIndent && !line.StartsWith("- ".AsSpan())) {
                        inRelativeOffsets = false;
                    }

                    if (indent == structSubIndent && line.StartsWith("- ".AsSpan())) {
                        currentStaticMember = new StaticMemberDef();
                        currentStruct.StaticMembers.Add(currentStaticMember);
                        inRelativeOffsets = false;
                        line = line.Slice(2).TrimStart();
                        if (TrySplitKeyValue(line, out var smk, out var smv)) {
                            ApplyStaticMemberProperty(currentStaticMember, Unquote(smk), Unquote(smv), indent, ref inRelativeOffsets, ref relativeOffsetsIndent);
                        }
                        continue;
                    }

                    if (currentStaticMember == null) continue;

                    if (inRelativeOffsets && line.StartsWith("- ".AsSpan())) {
                        var item = Unquote(line.Slice(2).Trim());
                        if (int.TryParse(item, NumberStyles.Integer, CultureInfo.InvariantCulture, out var off))
                            currentStaticMember.RelativeFollowOffsets.Add(off);
                        continue;
                    }

                    if (TrySplitKeyValue(line, out var smk2, out var smv2)) {
                        ApplyStaticMemberProperty(currentStaticMember, Unquote(smk2), Unquote(smv2), indent, ref inRelativeOffsets, ref relativeOffsetsIndent);
                    }
                }
            }
        }

        db.BuildIndices();
        return db;
    }

    private static void ApplyStructProperty(StructDef s, string k, string v) {
        switch (k) {
            case "type": s.Type = v; break;
            case "name": s.Name = v; break;
            case "namespace": s.Namespace = v; break;
            case "union": s.Union = ParseBool(v); break;
            case "size": s.Size = ParseInt(v); break;
            case "vtable_size": s.VtableSize = ParseInt(v); break;
        }
    }

    private static void ApplyFieldProperty(FieldDef f, string k, string v, int indent, ref FieldSubSection sub, ref int subIndent) {
        switch (k) {
            case "type": f.Type = v; break;
            case "name": f.Name = v; break;
            case "offset": f.Offset = ParseInt(v); break;
            case "base": f.Base = ParseBool(v); break;
            case "size": f.Size = ParseInt(v); break;
            case "is_string": f.IsString = ParseBool(v); break;
            case "return_type": f.ReturnType = v; break;
            case "bits":
                if (v != "[]") {
                    sub = FieldSubSection.Bits;
                    subIndent = indent;
                }
                break;
            case "parameters":
                f.Parameters ??= new List<FunctionParamDef>();
                if (v != "[]") {
                    sub = FieldSubSection.Parameters;
                    subIndent = indent;
                }
                break;
        }
    }

    private static void ApplyVFuncProperty(VirtualFunctionDef vf, string k, string v, int indent, ref FieldSubSection sub, ref int subIndent) {
        switch (k) {
            case "name": vf.Name = v; break;
            case "offset": vf.Offset = ParseInt(v); break;
            case "return_type": vf.ReturnType = v; break;
            case "parameters":
                vf.Parameters ??= new List<FunctionParamDef>();
                if (v != "[]") {
                    sub = FieldSubSection.Parameters;
                    subIndent = indent;
                }
                break;
        }
    }

    private static void ApplyMFuncProperty(MemberFunctionDef mf, string k, string v, int indent, ref FieldSubSection sub, ref int subIndent) {
        switch (k) {
            case "signature": mf.Signature = v; break;
            case "return_type": mf.ReturnType = v; break;
            case "name": mf.Name = v; break;
            case "parameters":
                if (v != "[]") {
                    sub = FieldSubSection.Parameters;
                    subIndent = indent;
                }
                break;
        }
    }

    private static void ApplyStaticMemberProperty(StaticMemberDef sm, string k, string v, int indent, ref bool inOffsets, ref int offsetsIndent) {
        switch (k) {
            case "name": sm.Name = v; break;
            case "signature": sm.Signature = v; break;
            case "is_pointer": sm.IsPointer = ParseBool(v); break;
            case "return_type": sm.ReturnType = v; break;
            case "relative_follow_offsets":
                if (v.StartsWith("[") && v.EndsWith("]")) {
                    var inner = v.Substring(1, v.Length - 2).Trim();
                    if (inner.Length > 0) {
                        foreach (var part in inner.Split(',')) {
                            if (int.TryParse(part.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var off))
                                sm.RelativeFollowOffsets.Add(off);
                        }
                    }
                } else {
                    inOffsets = true;
                    offsetsIndent = indent;
                }
                break;
        }
    }

    private static int CountLeadingSpaces(string s) {
        int i = 0;
        while (i < s.Length && s[i] == ' ') i++;
        return i;
    }

    private static bool TrySplitKeyValue(ReadOnlySpan<char> line, out ReadOnlySpan<char> key, out ReadOnlySpan<char> value) {
        bool inSingle = false;
        bool inDouble = false;
        for (int i = 0; i < line.Length; i++) {
            char c = line[i];
            if (c == '\'' && !inDouble) {
                inSingle = !inSingle;
            } else if (c == '"' && !inSingle) {
                if (i == 0 || line[i - 1] != '\\')
                    inDouble = !inDouble;
            } else if (c == ':' && !inSingle && !inDouble) {
                if (i + 1 == line.Length || line[i + 1] == ' ') {
                    key = line.Slice(0, i).Trim();
                    value = i + 1 < line.Length ? line.Slice(i + 1).Trim() : ReadOnlySpan<char>.Empty;
                    return true;
                }
            }
        }
        key = default;
        value = default;
        return false;
    }

    private static string Unquote(ReadOnlySpan<char> span) {
        if (span.Length >= 2 && span[0] == '"' && span[span.Length - 1] == '"') {
            var inner = span.Slice(1, span.Length - 2);
            if (inner.IndexOf('\\') < 0)
                return inner.ToString();
            return UnescapeDoubleQuoted(inner);
        }
        if (span.Length >= 2 && span[0] == '\'' && span[span.Length - 1] == '\'') {
            var inner = span.Slice(1, span.Length - 2).ToString();
            return inner.Replace("''", "'");
        }
        return span.ToString();
    }

    private static string UnescapeDoubleQuoted(ReadOnlySpan<char> inner) {
        var chars = new char[inner.Length];
        int len = 0;
        for (int i = 0; i < inner.Length; i++) {
            char c = inner[i];
            if (c == '\\' && i + 1 < inner.Length) {
                char next = inner[++i];
                chars[len++] = next switch {
                    '\\' => '\\',
                    '"' => '"',
                    'n' => '\n',
                    'r' => '\r',
                    't' => '\t',
                    _ => next
                };
            } else {
                chars[len++] = c;
            }
        }
        return new string(chars, 0, len);
    }

    private static bool ParseBool(string v) =>
        string.Equals(v, "true", StringComparison.OrdinalIgnoreCase);

    private static int ParseInt(string v) =>
        int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out var res) ? res : 0;
}
