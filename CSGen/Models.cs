using System;
using System.Collections.Generic;

namespace CSGen;

internal sealed class StructDatabase {
    public List<EnumDef> Enums { get; } = new();
    public List<StructDef> Structs { get; } = new();

    public Dictionary<string, EnumDef> EnumsByType { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, StructDef> StructsByType { get; } = new(StringComparer.Ordinal);

    public void BuildIndices() {
        EnumsByType.Clear();
        StructsByType.Clear();
        foreach (var e in Enums) {
            if (!string.IsNullOrEmpty(e.Type))
                EnumsByType[e.Type] = e;
        }
        foreach (var s in Structs) {
            if (!string.IsNullOrEmpty(s.Type))
                StructsByType[s.Type] = s;
        }
    }
}

internal sealed class EnumDef {
    public string Type { get; set; } = "";
    public string Name { get; set; } = "";
    public string Underlying { get; set; } = "int";
    public string Namespace { get; set; } = "";
    public bool Flags { get; set; }
    public List<KeyValuePair<string, string>> Values { get; } = new();
}

internal sealed class StructDef {
    public string Type { get; set; } = "";
    public string Name { get; set; } = "";
    public string Namespace { get; set; } = "";
    public bool Union { get; set; }
    public int? Size { get; set; }
    public int? VtableSize { get; set; }
    public List<FieldDef> Fields { get; } = new();
    public List<VirtualFunctionDef> VirtualFunctions { get; } = new();
    public List<MemberFunctionDef> MemberFunctions { get; } = new();
    public List<StaticMemberDef> StaticMembers { get; } = new();
    public List<MemberFunctionDef> StaticMemberFunctions { get; } = new();
}

internal sealed class FieldDef {
    public string Type { get; set; } = "";
    public string Name { get; set; } = "";
    public int Offset { get; set; } = -1;
    public bool Base { get; set; }
    public int? Size { get; set; }
    public bool IsString { get; set; }
    public string? ReturnType { get; set; }
    public List<FunctionParamDef>? Parameters { get; set; }
    public List<BitFieldDef>? Bits { get; set; }
}

internal sealed class BitFieldDef {
    public string Type { get; set; } = "byte";
    public int Offset { get; set; }
    public int Size { get; set; }
    public string Name { get; set; } = "";
}

internal sealed class FunctionParamDef {
    public string Type { get; set; } = "";
    public string Name { get; set; } = "";
}

internal sealed class VirtualFunctionDef {
    public string Name { get; set; } = "";
    public int Offset { get; set; }
    public string? ReturnType { get; set; }
    public List<FunctionParamDef>? Parameters { get; set; }
}

internal sealed class MemberFunctionDef {
    public string Signature { get; set; } = "";
    public string ReturnType { get; set; } = "void";
    public string Name { get; set; } = "";
    public List<FunctionParamDef> Parameters { get; } = new();
}

internal sealed class StaticMemberDef {
    public string Name { get; set; } = "";
    public string Signature { get; set; } = "";
    public List<int> RelativeFollowOffsets { get; } = new();
    public bool IsPointer { get; set; }
    public string ReturnType { get; set; } = "";
}
