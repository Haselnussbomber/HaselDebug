using HaselDebug.Utils;

namespace HaselDebug.Services;

public unsafe partial class DebugRenderer
{
    public void DrawArray<T>(Span<T> span, NodeOptions nodeOptions) where T : unmanaged
        => DrawArray((nint)span.GetPointer(0), span.Length, typeof(T), nodeOptions);

    public void DrawArray(nint ptr, int length, Type type, NodeOptions nodeOptions)
    {
        if (length == 0)
        {
            ImGui.Text("No values"u8);
            return;
        }

        nodeOptions = nodeOptions.WithAddress(ptr);

        using var node = DrawTreeNode(nodeOptions.WithTitle($"{length} value{(length != 1 ? "s" : "")}") with { DrawSeStringTreeNode = false });
        if (!node) return;

        nodeOptions = nodeOptions.ConsumeTreeNodeOptions();

        using var table = ImRaii.Table(nodeOptions.GetKey("Array"), 2, ImGuiTableFlags.Borders | ImGuiTableFlags.RowBg | ImGuiTableFlags.NoSavedSettings);
        if (!table) return;

        ImGui.TableSetupColumn("Index"u8, ImGuiTableColumnFlags.WidthFixed, 40);
        ImGui.TableSetupColumn("Value");
        ImGui.TableSetupScrollFreeze(2, 1);
        ImGui.TableHeadersRow();

        var size = type.SizeOf();
        for (var i = 0; i < length; i++)
        {
            ImGui.TableNextRow();

            ImGui.TableNextColumn(); // Index
            ImGui.Text(i.ToString());

            ImGui.TableNextColumn(); // Value

            DrawPointerType(ptr, type, nodeOptions);
            ptr += size;
        }
    }
}
