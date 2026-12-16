using Dalamud.Utility;
using FFXIVClientStructs.FFXIV.Client.Game;
using FFXIVClientStructs.FFXIV.Client.UI.Agent;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace HaselDebug.Extensions;

public static unsafe class ImGuiContextMenuBuilderExtensions
{
    public static void AddCopyRowId(this ImGuiContextMenuBuilder builder, uint rowId)
    {
        builder.Add(new ImGuiContextMenuEntry()
        {
            Visible = rowId != 0,
            Label = ServiceProvider.GetService<TextService>()?.Translate("ContextMenu.CopyRowId") ?? "Copy RowId",
            ClickCallback = () => ImGui.SetClipboardText(rowId.ToString())
        });
    }

    public static void AddCopyName(this ImGuiContextMenuBuilder builder, string name)
    {
        builder.Add(new ImGuiContextMenuEntry()
        {
            Visible = !string.IsNullOrEmpty(name),
            Label = ServiceProvider.GetService<TextService>()?.Translate("ContextMenu.CopyName") ?? "Copy Name",
            ClickCallback = () => ImGui.SetClipboardText(name)
        });
    }

    public static void AddCopyAddress(this ImGuiContextMenuBuilder builder, nint address)
    {
        builder.Add(new ImGuiContextMenuEntry()
        {
            Visible = address != 0,
            Label = ServiceProvider.GetService<TextService>()?.Translate("ContextMenu.CopyAddress") ?? "Copy Address",
            ClickCallback = () => ImGui.SetClipboardText(address.ToString("X"))
        });
    }

    public static void AddCopyValueString(this ImGuiContextMenuBuilder builder, string text)
    {
        builder.Add(new ImGuiContextMenuEntry()
        {
            Visible = !string.IsNullOrEmpty(text),
            Label = ServiceProvider.GetService<TextService>()?.Translate("ContextMenu.CopyValueString", text) ?? $"Copy {text}",
            ClickCallback = () => ImGui.SetClipboardText(text)
        });
    }

    public static void AddViewOutfitGlamourReadyItems(this ImGuiContextMenuBuilder builder, ItemHandle item)
    {
        builder.Add(new ViewOutfitGlamourReadyItemsContextMenuEntry(item));
    }

    public static void AddRestoreItem(this ImGuiContextMenuBuilder builder, ItemHandle item)
    {
        builder.Add(new RestoreItemContextMenuEntry(item));
    }

    private readonly struct ViewOutfitGlamourReadyItemsContextMenuEntry(ItemHandle item) : IImGuiContextMenuEntry
    {
        public bool Visible
        {
            get
            {
                if (!AgentMiragePrismPrismBox.Instance()->IsAgentActive())
                    return false;

                if (TryGetAddon<AtkUnitBase>("MiragePrismPrismSetConvert", out _))
                    return false;

                if (!TryGetAddon<AtkUnitBase>("MiragePrismPrismBoxCrystallize", out _))
                    return false;

                if (!TryGetAddon<AtkUnitBase>("MiragePrismPrismBox", out var _))
                    return false;

                if (!ServiceProvider.TryGetService<ExcelService>(out var excelService) || !excelService.GetSheet<MirageStoreSetItemLookup>().HasRow(item.ItemId))
                    return false;

                return GetInventoryItem() != null;
            }
        }

        public bool Enabled => true;
        public bool Selected => false;
        public string Label => ServiceProvider.GetService<TextService>()?.GetAddonText(15635) ?? "View Outfit Glamour-ready Items";
        public bool LoseFocusOnClick => false;
        public Action? ClickCallback => OnClick;
        public Action? HoverCallback => null;

        public void Draw(IterationArgs args)
        {
            // TODO: this sucks, lol

            if (ImGui.MenuItem(Label, false, Enabled))
            {
                ClickCallback?.Invoke();

                if (LoseFocusOnClick)
                    ImGui.SetWindowFocus();
            }
            if (ImGui.IsItemHovered())
                HoverCallback?.Invoke();
        }

        public void OnClick()
        {
            var slot = GetInventoryItem();
            if (slot == null)
                return;

            if (TryGetAddon<AtkUnitBase>("MiragePrismPrismSetConvert", out _))
                return;

            if (!TryGetAddon<AtkUnitBase>("MiragePrismPrismBoxCrystallize", out var crystallizeAddon))
                return;

            if (!TryGetAddon<AtkUnitBase>("MiragePrismPrismBox", out var prismPrismBox))
                return;

            AgentMiragePrismPrismSetConvert.Instance()->Open(item, slot->GetInventoryType(), slot->GetSlot(), crystallizeAddon->Id, prismPrismBox->Id, true);
        }

        private InventoryItem* GetInventoryItem()
        {
            for (var i = 0; i < 4; i++)
            {
                var container = InventoryManager.Instance()->GetInventoryContainer((InventoryType)i);
                if (container == null || !container->IsLoaded)
                    continue;

                for (var j = 0; j < container->GetSize(); j++)
                {
                    var slot = container->GetInventorySlot(j);
                    if (slot == null || slot->IsEmpty())
                        continue;

                    if (slot->GetItemId() == item.ItemId)
                        return slot;
                }
            }

            return null;
        }
    }

    private struct RestoreItemContextMenuEntry(ItemHandle item) : IImGuiContextMenuEntry
    {
        public bool Visible
        {
            get
            {
                if (!AgentMiragePrismPrismBox.Instance()->IsAgentActive())
                    return false;

                var mirageManager = MirageManager.Instance();
                if (!mirageManager->PrismBoxLoaded)
                    return false;

                if (mirageManager->PrismBoxItemIds.IndexOf(item) == -1)
                    return false;

                return true;
            }
        }

        public bool Enabled => true;
        public bool Selected => false;
        public string Label => ServiceProvider.GetService<TextService>()?.GetAddonText(11904) ?? "Restore Item";
        public bool LoseFocusOnClick => false;
        public Action? ClickCallback => OnClick;
        public Action? HoverCallback => null;

        public void Draw(IterationArgs args)
        {
            // TODO: this sucks, lol

            if (ImGui.MenuItem(Label, false, Enabled))
            {
                ClickCallback?.Invoke();

                if (LoseFocusOnClick)
                    ImGui.SetWindowFocus();
            }
            if (ImGui.IsItemHovered())
                HoverCallback?.Invoke();
        }

        public void OnClick()
        {
            var manager = MirageManager.Instance();
            if (!manager->PrismBoxLoaded) return;

            var index = MirageManager.Instance()->PrismBoxItemIds.IndexOf(item);
            if (index == -1) return;

            MirageManager.Instance()->RestorePrismBoxItem((uint)index);
        }
    }
}
