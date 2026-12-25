# Changelog

## [1.76.5] (2026-12-25)

- **Added:** Support for private FixedSizeArrays.
- **Changed:** Addons starting with `_DalamudOverlay` are now sorted to the bottom of the node picker list.
- **Updated:** ClientStructs now at [99650274](https://github.com/aers/FFXIVClientStructs/tree/99650274) ([compare](https://github.com/aers/FFXIVClientStructs/compare/ec6c3ab2..99650274)).

## [1.76.4] (2026-12-23)

- **Updated:** An attempt for better dynamic array support. Still requires a lot of special cases, sadly.
- **Updated:** All ulong fields ending with ContentId now have the name resolved.
- **Updated:** The ATK node picker no longer ends selection automatically when no hovered nodes are found, which is likely to happen in the chara select screen.
- **Updated:** The ATK node picker can now be cancelled by pressing ESC.
- **Updated:** ClientStructs now at [ec6c3ab2](https://github.com/aers/FFXIVClientStructs/tree/ec6c3ab2) ([compare](https://github.com/aers/FFXIVClientStructs/compare/0db4247b..ec6c3ab2)).
- **Updated:** Lumina.Excel now at [13f36520](https://github.com/NotAdam/Lumina.Excel/tree/13f36520) ([compare](https://github.com/NotAdam/Lumina.Excel/compare/a39a756..13f36520)).

## [1.76.3] (2026-12-10)

- **Fixed:** The Address Inspector was not resolving types correctly.

## [1.76.2] (2026-12-08)

- **Added:** `ItemArray` and `OrderedItemArrayIndexes` in `AgentGrandCompanySupply` now draw as lists.
- **Fixed:** Some ATK nodes didn't properly expand when clicked on since v1.76.0.
- **Updated:** ClientStructs now at [0db4247b](https://github.com/aers/FFXIVClientStructs/tree/0db4247b) ([compare](https://github.com/aers/FFXIVClientStructs/compare/d3c47967..0db4247b)).

## [1.76.1] (2026-12-01)

Update for Patch 7.58 HotFix 1.

- **Updated:** Improved ImGui TreeNode id uniqueness in ATK node renderer. (Thanks @MidoriKami)
- **Updated:** ClientStructs now at [d3c47967](https://github.com/aers/FFXIVClientStructs/tree/d3c47967) ([compare](https://github.com/aers/FFXIVClientStructs/compare/80cb4a7b..d3c47967)).

## [1.76.0] (2026-11-17)

- **Added:** Execute Command Log tab to inspect parameters from ExecuteCommand calls.
- **Added:** Execute Location Command Log tab to inspect parameters from ExecuteLocationCommandLogTab calls.
- **Changed:** Expanded nodes in the Addon Inspector will now stay expanded throughout closing and reopening an addon.
  - How it works: Instead of relaying on the address of either a AtkUnitBase or AtkResNode, it generates a hash from the addons name and uses the nodes id for the ImGui TreeNode id.

## [1.75.4] (2026-11-10)

Update for Patch 7.58.

- **Added:** Type redirect for DrawObjectType CullingBox.
- **Added:** Housing Signboard Packet Log tab to inspect data from that packet.
- **Fixed:** Text in the Unlock Links table should no longer overlap due to missing line break when the completed checkbox is drawn on an item icon.
- **Updated:** ClientStructs now at [80cb4a7b](https://github.com/aers/FFXIVClientStructs/tree/80cb4a7b) ([compare](https://github.com/aers/FFXIVClientStructs/compare/78975d83..80cb4a7b)).

## [1.75.3] (2026-10-13)

Update for Patch 7.57.

- **Updated:** ClientStructs now at [78975d83](https://github.com/aers/FFXIVClientStructs/tree/78975d83) ([compare](https://github.com/aers/FFXIVClientStructs/compare/97a7fc48..78975d83)).

## [1.75.2] (2026-10-09)

- **Added:** Type redirect for InstanceContentCrucibleOfTheUnbroken.
- **Updated:** ClientStructs now at [97a7fc48](https://github.com/aers/FFXIVClientStructs/tree/97a7fc48) ([compare](https://github.com/aers/FFXIVClientStructs/compare/29c7c22e..97a7fc48)).

## [1.75.1] (2026-09-26)

- **Updated:** Image node property inputs were added for WrapMode and Flags.
- **Updated:** Image node assets now draw paths per part. (Thanks @MidoriKami)
- **Fixed:** In the Chocobo Taxi Stands tab, TimeRequired and Fare were swapped due to updated sheets.
- **Updated:** ClientStructs now at [29c7c22e](https://github.com/aers/FFXIVClientStructs/tree/29c7c22e) ([compare](https://github.com/aers/FFXIVClientStructs/compare/f64a80e8..29c7c22e)).

## [1.75.0] (2026-09-17)

- **Added:** HaselDebug now ships with custom Lumina.Excel. It uses the latest branch from EXDSchema (currently at [f3cacf3b](https://github.com/xivdev/EXDSchema/tree/f3cacf3b)) for the Excel tab when the Experimental Sheets checkbox is selected.
- **Added:** `Guid` structs are now displaying their text form and can be copied.
- **Fixed:** TextNodes weren't displaying the text as macro string anymore since the change in Lumina.
- **Updated:** ClientStructs now at [f64a80e8](https://github.com/aers/FFXIVClientStructs/tree/f64a80e8) ([compare](https://github.com/aers/FFXIVClientStructs/compare/1f10edb6..f64a80e8)).

## [1.74.0] (2026-09-08)

Update for Patch 7.56.

- **Added:** Type redirect for GuildleveAssignmentEventHandler.
- **Added:** The Outfits unlock tab now has a Online Store column, displaying whether the set can be bought.
- **Updated:** The plugin now disposes asynchronously, concurrently and on the Framework thread.
- **Updated:** The GameWindow tab was removed because a special case for the Arguments pointer was added to draw them as array.
- **Updated:** ClientStructs now at [1f10edb6](https://github.com/aers/FFXIVClientStructs/tree/1f10edb6) ([compare](https://github.com/aers/FFXIVClientStructs/compare/5af9ff4c..1f10edb6)).

## [1.73.0] (2026-09-02)

- **Updated:** The AtkResNode highlight now supports transformations. (Thanks to @MidoriKami)
- **Updated:** The GameObject highlight now draws a line even if the object is out of field of view.
- **Updated:** The GameObject highlight now draws an oriented bounding box, if available.
- **Updated:** ClientStructs now at [5af9ff4c](https://github.com/aers/FFXIVClientStructs/tree/5af9ff4c) ([compare](https://github.com/aers/FFXIVClientStructs/compare/a2b1eace..5af9ff4c)).

## [1.72.0] (2026-08-31)

- **Added:** Rapture Gearset Module tab to display gearsets in a nice table. (Thanks to @Jaksuhn)
- **Updated:** ClientStructs now at [a2b1eace](https://github.com/aers/FFXIVClientStructs/tree/a2b1eace) ([compare](https://github.com/aers/FFXIVClientStructs/compare/7ef0af2c..a2b1eace)).

## [1.71.0] (2026-08-22)

- **Added:** A Reaction Event Object Manager tab for, well, objects from the ReactionEventObjectManager.
- **Added:** Type redirect for RetainerBuybackEventHandler.
- **Changed:** Renamed Lgb Inspector to Layout Inspector.
- **Updated:** ClientStructs now at [7ef0af2c](https://github.com/aers/FFXIVClientStructs/tree/7ef0af2c) ([compare](https://github.com/aers/FFXIVClientStructs/compare/50e46a84..7ef0af2c)).

## [1.70.0] (2026-08-14)

Update for Patch 7.55hf2.

- **Added:** ILayoutInstances type redirects for the following types:
  - PositionMarkerLayoutInstance
  - QuestMarkerLayoutInstance
  - ClientPathLayoutInstance
  - ServerPathLayoutInstance
  - TargetMarkerLayoutInstance
  - SphereCastRangeLayoutInstance
  - WaterRangeLayoutInstance
  - ShowHideRangeLayoutInstance
  - GameContentsRangeLayoutInstance
  - EventEffectRangeLayoutInstance
  - CullingBoxLayoutInstance
  - VolumetricCloudLayoutInstance
- **Updated:** The a3 field in the Event Complete Log tab was renamed to LuaState and a6 was added.
- **Updated:** ClientStructs now at [50e46a84](https://github.com/aers/FFXIVClientStructs/tree/50e46a84) ([compare](https://github.com/aers/FFXIVClientStructs/compare/dc21e187..50e46a84)).

## [1.69.0] (2026-08-09)

Got some *nice* updates for ya! :)

- **Added:** Excel columns that contain a collection are now clickable and open the collection in a new window!
- **Fixed:** Nested structs in excel sheets like Quest and SpecialShop are now properly drawn in the TreeNode view, instead of just drawing their full type name.
- **Fixed:** Pinned instances are now sorted by their displayed title.
- **Updated:** ClientStructs now at [dc21e187](https://github.com/aers/FFXIVClientStructs/tree/dc21e187) ([compare](https://github.com/aers/FFXIVClientStructs/compare/8121cbbc..dc21e187)).

## [1.68.1] (2026-08-08)

- **Fixed:** The TypeBase in the Inventory Operations tab was incorrect since it grew out of byte range.

## [1.68.0] (2026-08-07)

Update for Patch 7.55hf1.

- **Added:** Type redirects for Atk components XBMItem and XBMContentStageEventMap.
- **Added:** A MKDRelicGrowth tab to test QuestCustomTodoManager, and to be an example of how it works. This requires to be on the quest "Aether, Aether, Everywhere".
- **Added:** A Server Request Callback Log tab to log server responses for those requests. Due to how it's coded, it's not under the Packet Logs category and only shows the payload as hex, sorry.
- **Added:** EventSceneTaskInterface type redirects, based on their EventSceneTaskType, for PlayCutSceneTask and PlayStaffRollTask.
- **Updated:** The Tasks tab in the Event Framework tab now draws the EventSceneTaskInterface struct.
- **Fixed:** Packet Log tabs did not free the allocated memory for packet copies when clearing records or on unloading the plugin.
- **Updated:** ClientStructs now at [8121cbbc](https://github.com/aers/FFXIVClientStructs/tree/8121cbbc) ([compare](https://github.com/aers/FFXIVClientStructs/compare/de18d8b2..8121cbbc)).

## [1.67.0] (2026-07-31)

6-7, hehe.

- **Added:** A Resource Handle tab to load and inspect resource handles by path.
- **Updated:** ClientStructs now at [de18d8b2](https://github.com/aers/FFXIVClientStructs/tree/de18d8b2) ([compare](https://github.com/aers/FFXIVClientStructs/compare/cc474ca9..de18d8b2)).

## [1.66.0] (2026-07-30)

- **Added:** A Chara Card Packet Log tab to inspect data from that packet.
- **Added:** Unlock Span Length Test tab now supports PlayerState.UnlockedFramersKitsBitArray.
- **Added:** ILayoutInstances type redirects for the following types:
  - LightLayoutInstance
  - VfxLayoutInstance
  - EventNpcLayoutInstance
  - BattleNpcLayoutInstance
  - CharacterLayoutInstance
  - AetheryteLayoutInstance
  - EnvSpaceLayoutInstance
  - GatheringLayoutInstance
  - WeaponLayoutInstance
  - EventObjectLayoutInstance
  - ChairMarkerLayoutInstance
  - ClickableRangeLayoutInstance
  - FateRangeLayoutInstance
- **Updated:** ClientStructs now at [4a00dc68](https://github.com/aers/FFXIVClientStructs/tree/4a00dc68) ([compare](https://github.com/aers/FFXIVClientStructs/compare/cc474ca9..4a00dc68)).

## [1.65.2] (2026-07-28)

- **Added:** ILayoutInstances type redirect for TreasureLayoutInstance.
- **Added:** ILayoutInstances type redirect for types Aetheryte, Gathering, EventObject and Character. These are currently using the parent class GameObjectLayoutInstance.
- **Fixed:** Active ILayoutInstances were greyed out. (That still doesn't mean active ones are visible, hmm..)
- **Updated:** ClientStructs now at [cc474ca9](https://github.com/aers/FFXIVClientStructs/tree/cc474ca9) ([compare](https://github.com/aers/FFXIVClientStructs/compare/3e2b738f..cc474ca9)).

## [1.65.1] (2026-07-28)

Second update for Patch 7.55.

- **Fixed:** Broken sig in InventoryOperationsTab preventing the plugin from loading.
- **Updated:** ClientStructs now at [3e2b738f](https://github.com/aers/FFXIVClientStructs/tree/3e2b738f) ([compare](https://github.com/aers/FFXIVClientStructs/compare/b2e56484..3e2b738f)).

## [1.65.0] (2026-07-28)

Update for Patch 7.55.

- **Added:** Fate Reward Log tab to inspect data from that packet.
- **Updated:** ClientStructs now at [b2e56484](https://github.com/aers/FFXIVClientStructs/tree/b2e56484) ([compare](https://github.com/aers/FFXIVClientStructs/compare/502941fe..b2e56484)).

## [1.64.0] (2026-07-26)

- **Added:** ILayoutInstances type redirect for PopRangeLayoutInstance.
- **Added:** Support for sequencial structs like System.Numerics.Vector2/3/4.
- **Updated:** ClientStructs now at [502941fe](https://github.com/aers/FFXIVClientStructs/tree/502941fe) ([compare](https://github.com/aers/FFXIVClientStructs/compare/af24e2e9..502941fe)).

## [1.63.0] (2026-07-15)

- **Added:** The Config tab now has a tab to inspect the DevConfig.
- **Updated:** ClientStructs now at [af24e2e9](https://github.com/aers/FFXIVClientStructs/tree/af24e2e9) ([compare](https://github.com/aers/FFXIVClientStructs/compare/dbe41718..af24e2e9)).

## [1.62.1] (2026-07-09)

- **Added:** A context menu was added to the Beast Tribes and Custom Deliveries names to open the location on the map.
- **Fixed:** The coordinates of the closest aetherytes (used for Beast Tribes and Custom Deliveries) were not calculated correctly.

## [1.62.0] (2026-07-09)

- **Added:** ResourceHandler type redirects based their the FileType.
- **Added:** Toast tab to log the different toasts. (Thanks to @Jaksuhn)
  - I have reworked the implementation to not use Dalamuds IToastGui service and instead hook the functions directly. Sorry if this is not what you wanted.
- **Updated:** ClientStructs now at [dbe41718](https://github.com/aers/FFXIVClientStructs/tree/dbe41718) ([compare](https://github.com/aers/FFXIVClientStructs/compare/cb804dc0..dbe41718)).

## [1.61.1] (2026-07-06)

- **Updated:** TreeNodes for AtkComponentTreeListItem now display their first string as label for simpler identification.
- **Updated:** ClientStructs now at [cb804dc0](https://github.com/aers/FFXIVClientStructs/tree/cb804dc0) ([compare](https://github.com/aers/FFXIVClientStructs/compare/b81ab14d..cb804dc0)).

## [1.61.0] (2026-06-26)

- **Added:** Event Complete Log tab to inspect data passed to the `PacketDispatcher.SendEventCompletePacket` function.
- **Updated:** Lgb Inspector: Reworked to show all layouts in their own tab (Global, Active, Unk28, Prefetch).
- **Fixed:** Lgb Inspector: Non-active instances are now expandable.
- **Fixed:** Lgb Inspector: Instances with the same InstanceKey and LayerKey are now expandable. For that u0 and SubId were added to the TreeNodes label.
- **Updated:** ClientStructs now at [b81ab14d](https://github.com/aers/FFXIVClientStructs/tree/b81ab14d) ([compare](https://github.com/aers/FFXIVClientStructs/compare/bd339349..b81ab14d)).

## [1.60.3] (2026-06-23)

- **Fixed:** The TypeBase type was incorrect now. I'm not paying enough attention.

## [1.60.2] (2026-06-23)

- **Fixed:** The plugin wouldn't load properly due to outdated sig for TypeBase in the Inventory Operations tab.

## [1.60.1] (2026-06-23)

- **Updated:** ILayoutInstances with type `InstanceType.PrefetchRange` are now drawn resolved as `PrefetchRangeLayoutInstance`. I forgot.

## [1.60.0] (2026-06-23)

Update for Patch 7.51 HotFix 2.

- **Added:** A new Prepare Zoning Log tab.
- **Added:** A new known string pointer `WarpInfo.TerritoryTypeBg`.
- **Updated:** ILayoutInstances with type `InstanceType.ExitRange` are now drawn resolved as `ExitRangeLayoutInstance`.
- **Updated:** ILayoutInstances with type `InstanceType.LineVfx` are now drawn resolved as `LineVfxLayoutInstance`.
- **Updated:** ClientStructs now at [bd339349](https://github.com/aers/FFXIVClientStructs/tree/bd339349) ([compare](https://github.com/aers/FFXIVClientStructs/compare/04d9d3df..bd339349)).

## [1.59.4] (2026-06-17)

- **Updated:** ProcessInfoService is now disposing faster.
- **Updated:** ClientStructs now at [04d9d3df](https://github.com/aers/FFXIVClientStructs/tree/04d9d3df) ([compare](https://github.com/aers/FFXIVClientStructs/compare/bad8d3f2..04d9d3df)).

## [1.59.3] (2026-06-02)

Update for Patch 7.51 HotFix.

- **Added:** Actor Cast Packet Log tab to inspect data from that packet.
- **Updated:** Added `RaptureAtkModule.NamePlateInfo.NameOverride` as known string pointer.
- **Fixed:** FixedSizeArray strings were not reading until null terminator withing the array length.
- **Updated:** ClientStructs now at [bad8d3f2](https://github.com/aers/FFXIVClientStructs/tree/bad8d3f2) ([compare](https://github.com/aers/FFXIVClientStructs/compare/5deef083..bad8d3f2)).

## [1.59.2] (2026-06-02)

Update for Patch 7.51.

- **Updated:** ClientStructs now at [5deef083](https://github.com/aers/FFXIVClientStructs/tree/5deef083) ([compare](https://github.com/aers/FFXIVClientStructs/compare/af278e8f..5deef083)).

## [1.59.1] (2026-05-29)

- **Fixed:** The callback handler of an addon is now properly resolved via ParentId, if set.
- **Updated:** ClientStructs now at [af278e8f](https://github.com/aers/FFXIVClientStructs/tree/af278e8f) ([compare](https://github.com/aers/FFXIVClientStructs/compare/9f95801b..af278e8f)).

## [1.59.0] (2026-05-28)

- **Added:** An Exd Module tab for checking out sheets in ExdModule.
- **Updated:** Private fields are now displayed with a dimmed green color.
- **Updated:** The following types now have special handling:
  - `ExcelSheet.ColumnDefinitions` is now drawn as array.
  - `FileAccessPath` is now drawn as string.
  - The TreeNode of a `Math.Size` now shows the dimensions.
  - ILayoutInstances with type `InstanceType.EnvLocation` are now drawn resolved as `EnvLocationLayoutInstance`.
- **Updated:** May have improved performance by using `Attribute.IsDefined` more.
- **Fixed:** `AgentInterface` can no longer be pinned by accident.
- **Updated:** ClientStructs now at [9f95801b](https://github.com/aers/FFXIVClientStructs/tree/9f95801b) ([compare](https://github.com/aers/FFXIVClientStructs/compare/1c23f405..9f95801b)).

## [1.58.2] (2026-05-19)

- **Updated:** Clicking on the set name in the Outfits tab now previews the full set.
- **Updated:** ClientStructs now at [1c23f405](https://github.com/aers/FFXIVClientStructs/tree/1c23f405) ([compare](https://github.com/aers/FFXIVClientStructs/compare/4909a842..1c23f405)).

## [1.58.1] (2026-05-19)

- **Updated:** Gathering Items tab now shows collectible icon on names and has a new Type column (except for Key Items, because I don't care).
- **Updated:** ClientStructs now at [4909a842](https://github.com/aers/FFXIVClientStructs/tree/4909a842) ([compare](https://github.com/aers/FFXIVClientStructs/compare/b60db3d9..4909a842)).

## [1.58.0] (2026-05-19)

- **Added:** A new unlocks tab Gathering Items.
- **Fixed:** FixedSizeArray strings were reading until null terminator. This has been limited to the arrays length.
- **Updated:** Datashare keys for custom node types. (Thanks to @MidoriKami)
- **Updated:** ClientStructs now at [b60db3d9](https://github.com/aers/FFXIVClientStructs/tree/b60db3d9) ([compare](https://github.com/aers/FFXIVClientStructs/compare/6e03f96a..b60db3d9)).

## [1.57.3] (2026-05-12)

- **Updated:** The Outfits table now has a toggle to only display sets with items storable in the Armoire.
- **Updated:** The contrast between collected and non-collected items in the Outfits table was improved.
- **Fixed:** The amount of collected sets didn't take sets stored in the Armoire into account.
- **Updated:** ClientStructs now at [6e03f96a](https://github.com/aers/FFXIVClientStructs/tree/6e03f96a) ([compare](https://github.com/aers/FFXIVClientStructs/compare/a4901d90..6e03f96a)).

## [1.57.2] (2026-05-10)

- **Fixed:** Inherited fields of classes with multiple inheritance were displayed at incorrect offsets, because only the first vtable was taken into account.
- **Updated:** ClientStructs now at [a4901d90](https://github.com/aers/FFXIVClientStructs/tree/a4901d90) ([compare](https://github.com/aers/FFXIVClientStructs/compare/b23bf540..a4901d90)).

## [1.57.1] (2026-05-09)

- **Fixed:** The Outfits tab was even more wrong. It's fixed now and now also supports sets storable in the Armoire.

## [1.57.0] (2026-05-09)

- **Added:** Director Update Log tab to inspect data from that packet.
- **Fixed:** The Outfits tab was displaying unlocked items which are part of a set incorrectly. I hope that works properly now.^^
- **Updated:** ClientStructs now at [b23bf540](https://github.com/aers/FFXIVClientStructs/tree/b23bf540) ([compare](https://github.com/aers/FFXIVClientStructs/compare/fcb5a932..b23bf540)).

## [1.56.0] (2026-05-03)

- **Added:** The Input tab now has a button to copy the values for the InputId enum.
- **Added:** The Input tab now compares game values vs. InputId enum and will highlight if they match or not.
- **Fixed:** The UIColor tab was updated to use new names in the experimental UIColor Lumina sheet.
- **Updated:** ClientStructs now at [fcb5a932](https://github.com/aers/FFXIVClientStructs/tree/fcb5a932) ([compare](https://github.com/aers/FFXIVClientStructs/compare/d95cb0d6..fcb5a932)).

## [1.55.0] (2026-04-30)

- **Added:** Event Play and Event Yield Log tab to inspect data from those packets.
- **Added:** A new Lgb Inspector tab to display information of the active layout.
- **Updated:** Scene.Objects are now highlighted when hovering over them.
- **Updated:** The following Scene.Object sub-classes are now resolved based on the type: Terrain, BgObject, VfxObject, Light, EnvSpace, EnvLocation and Decal.
- **Updated:** The following ILayoutInstance-implementing classes are now resolved based on the type: BgPart, Sound, MapRange, Timeline, CollisionBox and DoorRange.
- **Updated:** The type of AtkValues is now shown.
- **Updated:** The Unlock Span Length Test now also lists `UIState.TitleList.UnlockedTitles`, which is a BitArray now.
- **Fixed:** Names in Atk Handler Calls tab tab were updated (their index shifted by 1 this patch).
- **Fixed:** Clicking on BitField addresses while holding shift copied an incorrect address.
- **Updated:** ClientStructs now at [d95cb0d6](https://github.com/aers/FFXIVClientStructs/tree/d95cb0d6) ([compare](https://github.com/aers/FFXIVClientStructs/compare/9c7551ac..d95cb0d6)).

## [1.54.0] (2026-04-07)

- **Added:** Zone Init Log tab to inspect ZoneInit packets.
- **Fixed:** TreeNodes in Packet Log tabs couldn't be opened.
- **Updated:** ClientStructs now at [9c7551ac](https://github.com/aers/FFXIVClientStructs/tree/9c7551ac) ([compare](https://github.com/aers/FFXIVClientStructs/compare/4245e53d..9c7551ac)).

## [1.53.0] (2026-04-06)

- **Updated:** The excel renderer now supports Subrow sheets and SubrowRefs.
- **Updated:** The Unlock Links tab now displays unknown entries and a couple system unlocks have been manually added.
- **Fixed:** Region names in the Aetherytes tab have been corrected.
- **Fixed:** DescriptionPages in the Unlock Links tab now properly display the Subrow id.
- **Updated:** ClientStructs now at [9c7551ac](https://github.com/aers/FFXIVClientStructs/tree/9c7551ac) ([compare](https://github.com/aers/FFXIVClientStructs/compare/4245e53d..9c7551ac)).

## [1.52.0] (2026-03-30)

- **Added:** A config option to toggle the /xldev menu entry.
- **Added:** Support for AgentLifecycle vtable replacements. The original vtable address is now resolved. Can be disabled in the plugin configuration.
- **Added:** Fields of type short, int, ushort or uint and name containing "WorldId" will now additionally display the World name.
- **Added:** A Party Finder Listing Log tab was added to log incoming CrossRealmListingSegmentPackets.
- **Updated:** Packet Log tabs are now grouped together.
- **Updated:** The Chara Select Character List tab was overhauled and is now displayed as table, like in other tabs.
- **Fixed:** An exception in the BitField renderer when the underlying type is not ulong and shift was held for the hex view.
- **Updated:** ClientStructs now at [4245e53d](https://github.com/aers/FFXIVClientStructs/tree/4245e53d) ([compare](https://github.com/aers/FFXIVClientStructs/compare/bc101ec2..4245e53d)).

## [1.51.1] (2026-03-13)

- **Fixed:** NodeOptions were using `default`, causing properties not to be initialized.
- **Updated:** ClientStructs now at [bc101ec2](https://github.com/aers/FFXIVClientStructs/tree/bc101ec2) ([compare](https://github.com/aers/FFXIVClientStructs/compare/1757d8f3..bc101ec2)).

## [1.51.0] (2026-03-11)

- **Added:** The Addon Inspector now has an "Observe Events" button on addons, which opens a window to log ReceiveEvent calls.
- **Fixed:** Only one field at an offset were shown. I forgot unions existed.
- **Updated:** Handler names in the Atk Handler Calls tab were updated.
- **Updated:** ClientStructs now at [1757d8f3](https://github.com/aers/FFXIVClientStructs/tree/1757d8f3) ([compare](https://github.com/aers/FFXIVClientStructs/compare/008914bf..1757d8f3)).

## [1.50.0] (2026-03-01)

- **Added:** A LogMessage Log tab that lists all dispatched IChatGui.LogMessage events.
- **Added:** A new Sound Manager tab for playing around with sounds.
- **Added:** Highlighting a positional SoundData entry will draw a line to its position.
- **Updated:** ClientStructs now at [008914bf](https://github.com/aers/FFXIVClientStructs/tree/008914bf) ([compare](https://github.com/aers/FFXIVClientStructs/compare/302aacc9..008914bf)).

## [1.49.0] (2026-02-14)

- **Added:** Bit fields are now rendered.
- **Added:** Private/internal fields from parent structs (that the inheritance generator doesn't copy) are now rendered.
- **Updated:** ClientStructs now at [302aacc9](https://github.com/aers/FFXIVClientStructs/tree/302aacc9) ([compare](https://github.com/aers/FFXIVClientStructs/compare/a97e9f89..302aacc9)).

## [1.48.1] (2026-02-10)

- **Updated:** ClientStructs now at [a97e9f89](https://github.com/aers/FFXIVClientStructs/tree/a97e9f89) ([compare](https://github.com/aers/FFXIVClientStructs/compare/ba66cafa..a97e9f89)).

## [1.48.0] (2026-02-10)

- **Updated:** The Inventory Operation tab now additionally tracks the following packet handlers:
  - HandleInventoryItemPacket
  - HandleInventoryItemUpdatePacket
  - HandleInventoryItemCurrencyPacket
  - HandleInventoryItemSymbolicPacket
- **Fixed:** The Instance tab wouldn't show the structs name when the address was null.
- **Updated:** ClientStructs now at [ba66cafa](https://github.com/aers/FFXIVClientStructs/tree/ba66cafa) ([compare](https://github.com/aers/FFXIVClientStructs/compare/c1430546..ba66cafa)).

## [1.47.2] (2026-02-06)

- **Updated:** ClientStructs now at [c1430546](https://github.com/aers/FFXIVClientStructs/tree/c1430546) ([compare](https://github.com/aers/FFXIVClientStructs/compare/cb1f076a..c1430546)).

## [1.47.1] (2026-02-01)

- **Fixed:** Instances with a `StaticAddresses` that had `isPointer: true` were incorrectly cached.
- **Updated:** ClientStructs now at [cb1f076a](https://github.com/aers/FFXIVClientStructs/tree/cb1f076a) ([compare](https://github.com/aers/FFXIVClientStructs/compare/5b9ecbd8..cb1f076a)).

## [1.47.0] (2026-01-28)

- **Changed:** The plugin window now hides itself when picking a node in the Addon Inspector.
- **Added:** It is now possible to pick nodes in `AtkUnitBase.AdditionalFocusableNodes`, for example the docked detail window in the Mogpendium.
- **Added:** Added an Actor Control Log tab to log ActorControl packets that the client receives (only non-recorded packets and only stored in memory, so don't forget to disable it again).

## [1.46.0] (2026-01-27)

- **Changed:** Renamed Pointer Inspector to Address Inspector.
- **Added:** Right-clicking on a nodes/components address, addon or agent now opens a context menu to open the address in the Address Inspector.
- **Added:** Spawn Object Log and Spawn Treasure Log tabs.
- **Updated:** Excel sheet property names and values are now copyable in the inspector.
- **Updated:** The SeString preview is now copyable in the inspector.
- **Updated:** The SeString preview now shows the macro string when holding shift, also letting you copy it.
- **Fixed:** Opening SeStrings in Excel sheets didn't work properly.
- **Fixed:** In the Address Inspector, some FixedArrays weren't displayed and pointers of type `Pointer<T>` are now unboxed.
- **Updated:** ClientStructs now at [5b9ecbd8](https://github.com/aers/FFXIVClientStructs/tree/5b9ecbd8) ([compare](https://github.com/aers/FFXIVClientStructs/compare/2eff417b..5b9ecbd8)).

## [1.45.3] (2026-01-17)

- **Fixed:** Using ReadProcessMemory in ProcessInfoService again, so it fails safely when reading module data from another thread.
- **Updated:** ClientStructs now at [2eff417b](https://github.com/aers/FFXIVClientStructs/tree/2eff417b) ([compare](https://github.com/aers/FFXIVClientStructs/compare/2858c274..2eff417b)).

## [1.45.2] (2026-01-15)

- **Fixed:** Reworked ProcessInfoService. More efficient and safer (hopefully).

## [1.45.1] (2026-01-14)

- **Fixed:** The Addon Inspector node picker wouldn't draw.

## [1.45.0] (2026-01-13)

- **Added:** A Spawn Npc Log tab, to log `SpawnNpcPacket`s that the client receives (only stored in memory, so don't forget to disable it again).
- **Changed:** The Object Tables were simplified.
  - Columns:
    - ObjectId column was removed, as it is the same as EntityId.
    - ObjectKind column was merged into the Name column as prefix.
    - EventHandler column was removed, because it was annoyingly big.
  - Context Menu:
    - New context menu entries to open the struct in a new window, to copy the name or address.
    - Existing context menu entries (Enable/Disable Draw) were removed, because the game would update the flag anyways.
- **Changed:** The export button in the Config tab now renames the second `LockonDefaultZoom` (index appended with `_186`) to the intended `LockonDefaultDistance`.
- **Changed:** The plugin no longer scans for valid memory sections when the window is closed. Also the code was updated to no longer use ReadProcessMemory.
- **Updated:** The Orchestrion unlock tab can now preview tracks, as long as you have unlocked them.
- **Updated:** ClientStructs now at [2858c274](https://github.com/aers/FFXIVClientStructs/tree/2858c274) ([compare](https://github.com/aers/FFXIVClientStructs/compare/14fcd3fc..2858c274)).

## [1.44.1] (2026-01-09)

- **Fixed:** A possible crash in the Agent Map Event Markers tab due to stale pointers.
- **Updated:** ClientStructs now at [14fcd3fc](https://github.com/aers/FFXIVClientStructs/tree/14fcd3fc) ([compare](https://github.com/aers/FFXIVClientStructs/compare/e1e99cf..14fcd3fc)).

## [1.44.0] (2026-01-04)

- **Added:** The Addon Inspector now displays the class name of KTK nodes. (Thanks to @MidoriKami)
  - A config option "Better readable KTK Node Names" allows to toggle whether the original class name should be preserved ('ExampleName'), or if it should split on a capital letter ('Example Name', default).
- **Changed:** Types are now loaded asynchronously when the plugin loads. This should fix an issue when the "Auto-open HaselDebug" option was enabled, where the last selected tab wasn't restored due to instances not being loaded.

## [1.43.0] (2026-01-03)

Happy new year!

- **Changed:** Addons starting with `KTK_Overlay` are now sorted to the bottom of the node picker list.
- **Updated:** The node list search in the Addon Inspector was slightly improved, so that you can specify more precisely what to search.  
  Supported tags are:
  - Node ids with `id:15` or just `#15`
  - Node types with `type:res`
  - Node addresses with `addr:0x28EFEDA19F0`, `addr:2813184317936`
  - ImageNode IconId with `img:123456`
  - ImageNode Filename with `img:ui/uld/ChatLog_hr1.tex`
  - ImageNode PartId with `part:15`
  - TextNode NodeText with `text:Title` or with space `text:"Free Company"`

  It's possible to exclude these tags by prefixing them with a `-`.  
  Naturally these are mixable with each other and still work without prefix.

- **Updated:** Holding shift while the node picker is active will now display nodes inside components.
- **Updated:** The struct displayed in the Atk Event tab is now automatically changed for further events:
  - `AtkEventType.ChildAddonAttached` uses `AtkEventData.AtkAddonControlData`
  - `AtkEventType.ValueUpdate` uses `AtkEventData.AtkValueData`
  - `AtkEventType.TimelineActiveLabelChanged` uses `AtkEventData.AtkTimelineData`
- **Fixed:** The highlight rectangle when hovering a node did not take the game windows position into account when playing in windowed mode.

## [1.42.7] (2025-12-28)

- **Fixed:** Possible crash when hovering invalid GameObjects. Before grabbing its position for the highlight-line, it will check if the object is listed in the object table (GameObjectManager).

## [1.42.6] (2025-12-27)

- **Added:** Texture TreeNodes now have a context menu to copy path, size and format.
- **Added:** The CurrencyManager tab now has xmldocs copy buttons for the different item buckets.
- **Added:** A part list selector for UldAssets, similar to Dalamuds Addon Inspector v2.
- **Fixed:** Node popouts crashing the game due to empty window name.
- **Updated:** ClientStructs now at [b71506d2](https://github.com/aers/FFXIVClientStructs/tree/b71506d2) ([compare](https://github.com/aers/FFXIVClientStructs/compare/f0e6cae9..b71506d2)).

## [1.42.5] (2025-12-25)

- **Fixed:** Popout window titles being broken, causing exceptions when opening more windows of the same type.
- **Updated:** ClientStructs now at [f0e6cae9](https://github.com/aers/FFXIVClientStructs/tree/f0e6cae9) ([compare](https://github.com/aers/FFXIVClientStructs/compare/f27d2f6f..f0e6cae9)).

## [1.42.4] (2025-12-20)

- **Fixed:** The Outfits tab now pulls data directly from MirageManager instead of the ItemFinderModule when it's loaded, because the data in ItemFinderModule is out of date when you're not actively running item searches.
- **Fixed:** The Restore Item context menu entry when right-clicking an item in the Outfits tab no longer has a checkmark next to it. (Note: Restoring might still fail. Maybe there is also some internal countdown. Just retry.)

## [1.42.3] (2025-12-20)

I don't know what I've been thinking.

- **Updated:** The items in the Outfits tab now have better indicators:
  - Green = Item collected in partial set (Outfit Glamour-ready Item)
  - Yellow = Item in Inventory
  - Orange = Item in Glamour Dresser

## [1.42.2] (2025-12-20)

- **Updated:** The items in the Outfits tab now have better indicators:
  - Yellow = Item collected in partial set (Outfit Glamour-ready Item)
  - Orange = Item in glamour dresser or inventory
- **Updated:** ClientStructs now at [f27d2f6f](https://github.com/aers/FFXIVClientStructs/tree/f27d2f6f) ([compare](https://github.com/aers/FFXIVClientStructs/compare/9653cf4f..f27d2f6f)).

## [1.42.1] (2025-12-19)

Update for 7.4hf1.

- **Updated:** The Unknown0 and Unknown1 columns in the UIColor tab were renamed to Clear White and Clear Green.
- **Updated:** ClientStructs now at [9653cf4f](https://github.com/aers/FFXIVClientStructs/tree/9653cf4f) ([compare](https://github.com/aers/FFXIVClientStructs/compare/82de587a..9653cf4f)).

## [1.42.0] (2025-12-19)

Update for 7.4. You're welcome.

- **Added:** A new Pointer Inspector tab. (Thanks to @MidoriKami and me!)  
  This tool tries to find pointers with vtables that are known in the data.yml. It doesn't update the list every frame, just when hitting enter on the address/size. The size is automatically detected when the pointer points to memory with a vtable that has a dtor at vf0.
- **Changed:** Clicking on an offset now copies the offset, as intended. Hold shift to copy the address. Sorry about your muscle memory.
- **Updated:** Some small Lua Debug tab improvements.
  - More colors.
  - `__index` displays the tables `className` when available.
  - Native functions now print the address of the function.
- **Updated:** The Outfits tab now supports partial outfits.
- **Updated:** The categories in the Config tab are now drawn in yellow for easier distinction.
- **Updated:** Replaced the on-the-spot pointer validation with a periodic (every second) comitted memory section scan and a range check.
- **Updated:** Filtered out ExcelPage and RowOffset properties from all Excel displays.
- **Updated:** Support for AddonLifecycle vtable replacements in Dalamud v14. The original vtable is now resolved.
- **Fixed:** The addons listed in the Addon Names tab no longer open when clicked. This was leftover testing code. It now only copies the name when clicking on them. Sorry about that.
- **Updated:** ClientStructs now at [82de587a](https://github.com/aers/FFXIVClientStructs/tree/82de587a) ([compare](https://github.com/aers/FFXIVClientStructs/compare/6f339d8f..82de587a)).

## [1.41.0] (2025-12-06)

- **Added:** Addon Inspector now shows field names or possible field offsets for nodes in cyan.
- **Added:** A new option to enable pointer validation (default on). This is resource-intensive, but might prevent crashes.
- **Fixed:** A crash when setting an empty text for a TextNode.
- **Fixed:** A possible crash when hovering nodes.
- **Updated:** ClientStructs now at [6f339d8f](https://github.com/aers/FFXIVClientStructs/tree/6f339d8f) ([compare](https://github.com/aers/FFXIVClientStructs/compare/e5dedba4..6f339d8f)).

## [1.40.1] (2025-12-04)

- **Added:** A new Beast Tribe tab. Nothing special, just displaying some values.
- **Fixed:** `ImGuiHelpers.SeStringWrapped` from Dalamud now requires the font to be set when passing in a draw list (used to calculate tooltip text sizes in here).

## [1.40.0] (2025-12-02)

- **Added:** A new Inventory Operations tab. Please note that not all inventory operations are actually logged and that the types might be incorrect.
- **Added:** A new "Observe AtkValues" button was added to the Addon Inspector which allows logging AtkValues from OnSetup and OnRefresh calls.
- **Added:** A LuaLogger to log `print` and panic output to `/xllog`. Needs to be enabled in the plugin configuration.
- **Fixed:** The last selected tab wasn't restored when the window opened. It is now selected after the pinned instances are loaded.
- **Fixed:** The last entry of every id range in the Completion tab was missing.
- **Updated:** Added support for checking the Achievement.CompletedAchievements BitArray to the Unlock Span Length Test tab.
- **Updated:** ClientStructs now at [e5dedba4](https://github.com/aers/FFXIVClientStructs/tree/e5dedba4) ([compare](https://github.com/aers/FFXIVClientStructs/compare/94e37492..e5dedba4)).

## [1.39.1] (2025-11-25)

- **Added:** Found 2 Permissions names: 150 = Idle Camera, 178 = Group Pose
- **Added:** The Excel (v2) tab now supports searching values in collections.
- **Removed:** The Excel tab was removed.
- **Changed:** The Excel (v2) tab was renamed to Excel.
- **Fixed:** It was not possible to search for macros in the excel sheet columns.

## [1.39.0] (2025-11-24)

- **Added:** Excel (v2) now supports displaying untyped sheets and now has a global search (Thanks to @Oblituarius!)
  - I made the following changes after the PR has been merged:
    - **Added:** A toggle allows searching for strings as macro strings.
    - **Added:** Subrow sheets are now supported in the global search.
    - **Updated:** Improved performace for global search by adding parallelization and checking column types.
- **Fixed:** The "Outfits" table is now refreshed when logging in.
- **Fixed:** The "Unlocks" summary table now renders correctly again.
- **Fixed:** The tables in the "Drag Drop Type" tab now have a fixed height of 600px, so they are actually usable.
- **Changed:** The "Item Action Type" tab was renamed to "Item Actions". The ItemAction sheet a mapping between the Item and the Action sheet. Who knew?
- **Changed:** A couple services now load asynchronously to make opening the window faster and not hang the game for a couple seconds.
- **Updated:** The RowIds in the "Excel (v2)" tab can now be copied.
- **Updated:** ClientStructs now at [94e37492](https://github.com/aers/FFXIVClientStructs/tree/94e37492) ([compare](https://github.com/aers/FFXIVClientStructs/compare/f2341514..94e37492)).

## [1.38.0] (2025-10-28)

- **Added:** New unlock tab "Items".
- **Added:** Type redirect for FishingEventHandler.
- **Added:** Support to switch to experimental sheets in the "Excel (v2)" tab.
- **Added:** A Patch column was added to the "Recipes" unlock tab.
- **Added:** The missing 4 new unknown columns to the "UIColor" tab.
- **Added:** "Unlock Span Length Test" tab now lists arrays from QuestManager.
- **Fixed:** "UIColor" inputs are now correctly spanning the whole width of the column.
- **Fixed:** PlaceNames in the "Territory Intended Use" tab are now correctly using the UI language.
- **Updated:** The "Territory Intended Use" and "Item Action Type" tabs now load their data asynchronously.
- **Updated:** ClientStructs now at [f2341514](https://github.com/aers/FFXIVClientStructs/tree/f2341514) ([compare](https://github.com/aers/FFXIVClientStructs/compare/b1dabe8d..f2341514)).

## [1.37.0] (2025-10-13)

- **Added:** A Furniture Catalog tab to preview all indoor and outdoor furniture, including those that aren't listed in the games list.
- **Added:** A Gaiji Fontdata (gfd) tab, including names of Dalamuds BitmapFontIcon.
- **Updated:** Currency Manager tab now shows currency icons and items have a context menu.
- **Updated:** Added support for the following sheets to the Unlock Links table: BGMSwitch, DescriptionSection, EmjVoiceNpc, EventTutorial, MKDLore and PatchMark.
- **Updated:** Added support for Occult Record Items to the Unlock Links table.
- **Updated:** ClientStructs now at [b1dabe8d](https://github.com/aers/FFXIVClientStructs/tree/b1dabe8d) ([compare](https://github.com/aers/FFXIVClientStructs/compare/b41eccb6..b1dabe8d)).
- **Fixed:** The width of the Sheet/Row column in the Unlock Links table has been increased slightly to fit the text.
- **Fixed:** Filtered out 3 unobtainable Chocobo Taxi Stands.
- **Fixed:** Filtered out Emotes without a value in the Order column.

## [1.36.0] (2025-09-29)

- **Added:** Golden Agent/Addon navigation links in the Addon Inspector and Agents tabs.
- **Added:** The Addon Inspector now shows the callback handler, including EventKind.
- **Added:** ByteColor structs now also show the color in CSS hex color notation (8 digits), the UIColor RowId (if found for the current theme) and a small visual preview.
- **Added:** Type redirect for MassivePcContentDirector.
- **Updated:** ClientStructs now at [b41eccb6](https://github.com/aers/FFXIVClientStructs/tree/b41eccb6) ([compare](https://github.com/aers/FFXIVClientStructs/compare/775e4363..b41eccb6)).

## [1.35.1] (2025-09-23)

- **Updated:** Text in the "Completion" tab is now copyable.
- **Fixed:** The categories in the "Completion" tab are now correctly force-opened when the search term has changed and exists.

## [1.35.0] (2025-09-23)

- **Added:** A Completion tab to search through auto-translate texts.
- **Updated:** The "Export Timeline" button now copies code that is indented using tabs.
- **Updated:** Updated Link macro expression names and added names for Description, WKSPioneeringTrail and MKDLore links.
- **Fixed:** When using the "Export Timeline" button, `textColor` and `textOutlineColor` parameters had a closing bracket too much after the value.
- **Updated:** ClientStructs now at [775e4363](https://github.com/aers/FFXIVClientStructs/tree/775e4363) ([compare](https://github.com/aers/FFXIVClientStructs/compare/e6a625a0..775e4363)).

## [1.34.2] (2025-09-21)

- **Fixed:** In the Addon Inspector, the "Export Timeline" button now also supports Text Color keyframes. I forgot to add this last update.

## [1.34.1] (2025-09-21)

- **Fixed:** In the Addon Inspector, Text Nodes now correctly show Text Color keyframes instead of Part ID keyframes.
- **Updated:** ClientStructs now at [e6a625a0](https://github.com/aers/FFXIVClientStructs/tree/e6a625a0) ([compare](https://github.com/aers/FFXIVClientStructs/compare/c5652dd3..e6a625a0)).

## [1.34.0] (2025-09-17)

- **Added:** An "Event Object Manager" tab.
- **Added:** New unlock tabs "Chocobo Taxi Stands" and "HowTos".
- **Added:** An "Unlock Span Length Test" tab to quickly validate most bit arrays in UIState and PlayerState.
- **Fixed:** `void*` no longer show their own address. Instead, the address it points to is shown.
- **Updated:** ClientStructs now at [c5652dd3](https://github.com/aers/FFXIVClientStructs/tree/c5652dd3) ([compare](https://github.com/aers/FFXIVClientStructs/compare/59feea87..c5652dd3)).

## [1.33.0] (2025-09-11)

- **Added:** The agent context menu in the Agents tab now has a "Show Agent"/"Hide Agent" option when the agent is activatable. Use at your own risk!
- **Added:** Visible agents in the Agents tab are now listed in green.
- **Added:** The Main Commands tab now displays stats recorded by the McAggreModule.
- **Fixed:** Agents with an Unk entry in the AgentId enum are now once again using the addon name as fallback when it's open.
- **Updated:** ClientStructs now at [59feea87](https://github.com/aers/FFXIVClientStructs/tree/59feea87) ([compare](https://github.com/aers/FFXIVClientStructs/compare/dd9edd91..59feea87)).

## [1.32.2] (2025-09-04)

- **Updated:** ClientStructs now at [dd9edd91](https://github.com/aers/FFXIVClientStructs/tree/dd9edd91) ([compare](https://github.com/aers/FFXIVClientStructs/compare/834d3cc9..dd9edd91)).

## [1.32.1] (2025-09-02)

- **Updated:** ClientStructs now at [834d3cc9](https://github.com/aers/FFXIVClientStructs/tree/834d3cc9) ([compare](https://github.com/aers/FFXIVClientStructs/compare/24edbea0..834d3cc9)).

## [1.32.0] (2025-09-01)

- **Added:** A Permissions tab to check which Permissions match the current Conditions.
- **Updated:** ClientStructs now at [24edbea0](https://github.com/aers/FFXIVClientStructs/tree/24edbea0) ([compare](https://github.com/aers/FFXIVClientStructs/compare/0e5c2ea3..24edbea0)).

## [1.31.0] (2025-08-26)

- **Added:** Keybinds are now displayed in the Input tab.
- **Added:** The Addon Config tab now has a sub-tab that lists all HudLayout configurable addons.
- **Updated:** The GlobalParameters list in the RaptureTextModule tab was updated.
- **Updated:** ClientStructs now at [0e5c2ea3](https://github.com/aers/FFXIVClientStructs/tree/0e5c2ea3) ([compare](https://github.com/aers/FFXIVClientStructs/compare/2d10f753..0e5c2ea3)).

## [1.30.5] (2025-08-15)

- **Fixed:** There was a substantial FPS loss when displaying structs with a lot of field due to inheritance checks for type redirects. The result of inheritance checks is now cached.
- **Fixed:** Hovering over an uninitialized `Character.CompanionObject` to highlight the position would crash the game because VirtualTable was a nullptr.
- **Updated:** ClientStructs now at [2d10f753](https://github.com/aers/FFXIVClientStructs/tree/2d10f753) ([compare](https://github.com/aers/FFXIVClientStructs/compare/48d43753..2d10f753)).

## [1.30.4] (2025-08-13)

- **Fixed:** The signatures for generating addon name hashes in the Addon Config tab were outdated.
- **Updated:** ClientStructs now at [48d43753](https://github.com/aers/FFXIVClientStructs/tree/48d43753) ([compare](https://github.com/aers/FFXIVClientStructs/compare/08480efc..48d43753)).

## [1.30.3] (2025-08-11)

- **Added:** More event handler type redirects: FateDirector and BattleLeveDirector. CompanyLeveDirector, CompanyLeveOfficer and GatheringLeveDirector use LeveDirector for now.
- **Updated:** The Drag Drop Type tab was reworked into separate lists.
- **Updated:** The flag enum input was changed so that it shows the bit and fills in unknown values.
- **Updated:** ClientStructs now at [08480efc](https://github.com/aers/FFXIVClientStructs/tree/08480efc) ([compare](https://github.com/aers/FFXIVClientStructs/compare/a1b91b0b..08480efc)).

## [1.30.2] (2025-08-09)

- **Added:** In the RaptureTextModule Definitions tab, the vfunc index is now displayed.
- **Fixed:** In the RaptureTextModule Definitions tab, the parameters displayed garbage after the TotalParamCount was reached.
- **Fixed:** Drawing AtkTextures no longer replaces the struct view, instead the texture is displayed inside the struct at the end.
- **Updated:** ClientStructs now at [a1b91b0b](https://github.com/aers/FFXIVClientStructs/tree/a1b91b0b) ([compare](https://github.com/aers/FFXIVClientStructs/compare/3d153390..a1b91b0b)).

## [1.30.1] (2025-08-07)

- **Fixed:** The Outfits table was empty.

## [1.30.0] (2025-08-07)

Update for 7.3.

- **Added:** `InventoryItem.CrafterContentId` now shows a name, if available.
- **Added:** The wedding date on InventoryItems is now displayed.
- **Added:** Addon Factories tab was added.
- **Updated:** Tabs now load data when they are opened for the first time, not when the plugin starts.
- **Updated:** The address of ConfigOptions can be copied by holding shift.
- **Temporarily:** Drag Drop Type tab is disabled due to new ImGui bindings not handling that many columns. Needs a rewrite.
- **Updated:** ClientStructs now at [3d153390](https://github.com/aers/FFXIVClientStructs/tree/3d153390) ([compare](https://github.com/aers/FFXIVClientStructs/compare/62ea2008..3d153390)).

## [1.29.1] (2025-07-15)

- **Fixed:** The border around highlighted nodes didn't respect the user-set scaling of the addon.
- **Fixed:** The border around highlighted component nodes wasn't shown when `AtkResNode` was null. It now falls back to `OwnerNode`.
- **Updated:** It's now possible to copy values from the Addon Config table.
- **Updated:** ClientStructs now at [62ea2008](https://github.com/aers/FFXIVClientStructs/tree/62ea2008) ([compare](https://github.com/aers/FFXIVClientStructs/compare/8b3a8f45..62ea2008)).

## [1.29.0] (2025-07-12)

- **Added:** An Item Action Type tab to list all ItemActions grouped by Type and their items.
- **Updated:** The Addon Inspector's Node Picker now opens the TreeNodes up to the node that was clicked on and only resets the selection index when hovered nodes change, not when the cursor moved by a single pixel.
- **Updated:** ClientStructs updated to the branch used in my [Update InventoryItem PR](https://github.com/aers/FFXIVClientStructs/pull/1480), based on [8b3a8f45](https://github.com/aers/FFXIVClientStructs/tree/8b3a8f45) ([compare](https://github.com/aers/FFXIVClientStructs/compare/8a6e0bb6..2ee1714c)).

## [1.28.1] (2025-06-24)

- **Updated:** ClientStructs now at [8a6e0bb6](https://github.com/aers/FFXIVClientStructs/tree/8a6e0bb6) ([compare](https://github.com/aers/FFXIVClientStructs/compare/a93b68f5..8a6e0bb6)).

## [1.28.0] (2025-06-20)

- **Added:** StdLinkedLists are now supported.
- **Added:** StdStrings are now rendered as normal, copyable strings.
- **Added:** ResourceHandle.FileType is now written as string.
- **Added:** The following pointers are now rendered as array:
  - AtkUldManager.Assets
  - AtkUldManager.PartsList
  - AtkUldManager.NodeList
  - AtkUldManager.Objects (exception for ObjectCount 1 which is displayed directly)
  - AtkUldWidgetInfo.NodeList
  - AtkTimelineManager.Timelines
  - AtkTimelineManager.Animations
  - AtkTimelineManager.LabelSets
  - AtkTimelineManager.KeyFrames
- **Updated:** Atk nodes as TreeNode are now always highlighted on hover.
- **Changed:** The AtkValues table is no longer limited in size.

## [1.27.0] (2025-06-19)

- **Added:** Addon Inspector can now display Events. Target and Listener columns are hidden unless an event points to something different than the same Node or UnitBase.
- **Added:** A Drag Drop Type tab displaying the matrix of DragDropTypeMasks.
- **Updated:** Animation Group values in the Addon Inspector are now copyable and colors are shown with ImGui.ColorEdit3 (can't make them read-only with Dalamuds ImGui version).
- **Fixed:** Addon Inspector now primarily uses the addon id, before checking the addon name. This should fix displaying the wrong addon if multiple have the same name.
- **Fixed:** TreeNode ids were no longer unique with the last update.
- **Updated:** ClientStructs updated to the branch used in my [DragDrop PR](https://github.com/aers/FFXIVClientStructs/pull/1457), based on [a93b68f5](https://github.com/aers/FFXIVClientStructs/tree/a93b68f5) ([compare](https://github.com/aers/FFXIVClientStructs/compare/b45b7d42..a93b68f5)).

## [1.26.0] (2025-06-14)

- **Added:** Addon Inspector can now display Animation Groups and has an "Export Timeline" button to copy code for KamiToolKit. (Thanks to @MidoriKami!)
- **Added:** A new Atk Handler Calls tab to log calls of `AtkStage->AtkExternalInterface->CallHandler`. I named as many handlers as I could.
- **Updated:** More AtkValue ValueTypes are now rendered, including nested AtkValues.
- **Updated:** ClientStructs now at [b45b7d42](https://github.com/aers/FFXIVClientStructs/tree/b45b7d42) ([compare](https://github.com/aers/FFXIVClientStructs/compare/7028ecae..b45b7d42)).

## [1.25.0] (2025-06-10)

- **Updated:** Addon Inspector was updated a bit:
  - Addons and Nodes can be popped out into their own window (rightclick the tree nodes)
  - Most properties are now editable
  - Label Sets are now displayed
  - Added a search bar to the top-level (=addon) Node List, which can find nodes by address (hex only), NodeId, NodeType, ComponentType

  It's still work in progress. Animations and Parts will be added later.

- **Updated:** ClientStructs now at [7028ecae](https://github.com/aers/FFXIVClientStructs/tree/7028ecae) ([compare](https://github.com/aers/FFXIVClientStructs/compare/3d53c797..7028ecae)).

## [1.24.2] (2025-06-04)

- **Added:** Type redirect for PublicContentOccultCrescent.
- **Updated:** ClientStructs now at [3d53c797](https://github.com/aers/FFXIVClientStructs/tree/3d53c797) ([compare](https://github.com/aers/FFXIVClientStructs/compare/901b2362..3d53c797)).

## [1.24.1] (2025-05-27)

- **Updated:** ClientStructs now at [901b2362](https://github.com/aers/FFXIVClientStructs/tree/901b2362) ([compare](https://github.com/aers/FFXIVClientStructs/compare/bd82d122..901b2362)).

## [1.24.0] (2025-05-27)

- **Added:** Type redirects for AtkResNode and AtkComponentBase.
- **Added:** Blue Mage Actions tab.
- **Added:** Input tab.
- **Changed:** The AtkEventData in the Atk Events tab now displays the correct struct based on the AtkEventType.
- **Fixed:** BuddyAction and QuestAcceptAdditionCondition unlock link indexes were off by 1.
- **Updated:** ClientStructs now at [bd82d122](https://github.com/aers/FFXIVClientStructs/tree/bd82d122) ([compare](https://github.com/aers/FFXIVClientStructs/compare/ba0a6602..bd82d122)).

## [1.23.1] (2025-04-30)

- **Added:** DrawObject type redirects, based on their ObjectType:
  - CharacterBase, based on their ModelType:
    - Human
    - Demihuman
    - Monster
    - Weapon
- **Changed:** The "Icon" name check to draw icons was reverted. Instead, an additional `uint` check was added.
- **Updated:** ClientStructs now at [ba0a6602](https://github.com/aers/FFXIVClientStructs/tree/ba0a6602) ([compare](https://github.com/aers/FFXIVClientStructs/compare/377ddb3..ba0a6602)).

## [1.23.0] (2025-04-30)

- **Added:** A Conditions tab, using the CS Conditions struct instead of Dalamuds ConditionFlags enum, providing xmldoc comments if available.
- **Added:** A new Object Tables category, featuring:
  - Character Manager,
  - Chara Select Character List,
  - Client Object Manager,
  - Game Object Manager, now with 3 tabs IndexSorted, GameObjectIdSorted and EntityIdSorted,
  - and the newly reversed Stand Object Manager, displaying nameless, "lively" EventNpcs and EventObjects.

  These now reuse the same table code and I've added the EntityId and ObjectId columns. It's now possible to hide columns, though settings are not saved for these tables.

- **Changed:** Previously, fields with "IconId" in their name showed the icon next to the value, now it's for all fields containing just "Icon".
- **Updated:** I updated my TerritoryIntendedUse enum in HaselCommon, so 60 is now called CosmicExploration.
- **Updated:** ClientStructs now at [377ddb3](https://github.com/aers/FFXIVClientStructs/tree/377ddb3) ([compare](https://github.com/aers/FFXIVClientStructs/compare/09d40c6a..377ddb3)).

## [1.22.0] (2025-04-23)

- **Added:** Added a "Copy as hex" button to SeStringMaker that lets you copy the SeString as raw byte data.
- **Fixed:** Incorrect StdSet/SetMap memory alignment.
- **Fixed:** Inventory tab now correctly relies on functions, so it can work in space (Cosmopouch1/2).
- **Fixed:** Unreleased Glasses (rows without icons) are now hidden.
- **Fixed:** Fish not connected with an item are now hidden.
- **Fixed:** Aether Currents table was missing the increment for the numbering.
- **Fixed:** Errors that are thrown while rendering a tab are now properly logged.
- **Updated:** ClientStructs now at [09d40c6a](https://github.com/aers/FFXIVClientStructs/tree/09d40c6a) ([compare](https://github.com/aers/FFXIVClientStructs/compare/4ae9f561..09d40c6a)).

## [1.21.0] (2025-04-13)

- **Added:** Holding shift in Unlock Links -> Titles now shows the english version of the titles.
- **Added:** Added Radius to the Agent Map Event Markers table.
- **Updated:** Excel v2 now has a better preview for column values.
- **Fixed:** Agent Map Event Markers table broke when the icon wasn't found.
- **Fixed:** Added the missing GameObject -> Companion type redirect.
- **Fixed:** Object Table tab now sorts by index.
- **Updated:** ClientStructs now at [4ae9f561](https://github.com/aers/FFXIVClientStructs/tree/4ae9f561) ([compare](https://github.com/aers/FFXIVClientStructs/compare/a625ce4d..4ae9f561)).

## [1.20.1] (2025-03-30)

- **Added:** Node ID is now shown in the Node List in the Addon Inspector.
- **Added:** Right clicking the Columns button in Excel (v2) now clears all columns (except for RowId/SubrowId).
- **Fixed:** Enums with FlagsAttribute displayed incorrect values.
- **Updated:** ClientStructs now at [a625ce4d](https://github.com/aers/FFXIVClientStructs/tree/a625ce4d) ([compare](https://github.com/aers/FFXIVClientStructs/compare/b484eac4..a625ce4d)).

## [1.20.0] (2025-03-26)

First update for Patch 7.2.

- **Added:** A work in progress Excel (v2) tab, which is based on Lumina.Excel properties.
- **Added:** Support for IconId arrays in the struct renderer.
- **Removed:** Noun Processor and Sheet Redirect Test tabs were removed, because the SeStringEvaluator is now part of Dalamud and therefore I removed those services.
- **Fixed:** HouseIds in the Housing tab are now correctly displayed as structs.
- **Updated:** ClientStructs now at [b484eac4](https://github.com/aers/FFXIVClientStructs/tree/b484eac4) ([compare](https://github.com/aers/FFXIVClientStructs/compare/4d473c7..b484eac4)).

## [1.19.0] (2025-03-17)

- **Added:** An AtkEvents tab for global events, excluding MouseMove, MouseOver, MouseOut, FocusStart, FocusStop, WindowRollOver, WindowRollOut, TimerTick, 74 and 79 to avoid spam.
- **Added:** The Excel tab now features the LogKind sheet.
- **Added:** SeString inspector now shows the name of the Item, Quest, Achievement, HowTo, Status, and AkatsukiNote that was linked in the Link payload.
- **Added:** The Shop tab now displays the used AtkComponentList struct.
- **Changed internally:** The Excel tab was rewritten, so that things can be reused.
- **Updated:** SeStringEvaluator is now reflecting the state of my Dalamud PR, correctly handling Sheet redirects.
- **Updated:** ClientStructs now at [4d473c7](https://github.com/aers/FFXIVClientStructs/tree/4d473c7) ([compare](https://github.com/aers/FFXIVClientStructs/compare/977a8fd..4d473c7)), which is my PR 1322 based on the `7.2_prep` branch.

## [1.18.2] (2025-03-07)

- **Updated:** Added expression names for macro codes Num, String, Caps, Split, LevelPos.
- **Fixed:** NounProcessor tab didn't initialize.

## [1.18.1] (2025-03-06)

- **Updated:** ClientStructs now at [977a8fd](https://github.com/aers/FFXIVClientStructs/tree/977a8fd) ([compare](https://github.com/aers/FFXIVClientStructs/compare/4a727b4..977a8fd)).

## [1.18.0] (2025-02-25)

- **Added:** A very simple Special Shops tab to explore the sheet.
- **Updated:** ClientStructs now at [4a727b4](https://github.com/aers/FFXIVClientStructs/tree/4a727b4) ([compare](https://github.com/aers/FFXIVClientStructs/compare/1c32fa48..4a727b4)).

## [1.17.0] (2025-02-23)

- **Added:** Rapture Text Module/Definitions: The address of the decoder function was added, including the address of the resolved vfunc (since they are just small functions that jump to there).
- **Updated:** Rapture Text Module/Definitions: The table is now sorted by macro code id.
- **Updated:** SeStringEvaluator now supports Ordinal and Split macros.
- **Changed:** SeStringEvaluator now passes through payloads that were not evaluated.
- **Changed:** Lots of code was rewritten to use the Injectio and AutoCtor generators.
- **Fixed:** Rapture Text Module/Definitions: The parameter columns were shifted because of a leftover `ImGui.TableNextColumn` call.
- **Fixed:** Unlocks: The unlock progress for Emotes was incorrectly using the "Can use" state.
- **Removed:** The plugin no longer depends on the Yoga layout engine, therefore the Unlocks overview is now a boring table and the Triple Triad Card preview in the tooltip was also replaced with "normal" ImGui code.

## [1.16.0] (2025-02-18)

- **Added:** An Addon Names tab that lists addon names used by the `RaptureAtkModule.OpenAddon` function.
- **Added:** A Territory Intended Use tab to debug the enum I added to my HaselCommon lib.
- **Added:** EventHandler type redirects based on the ContentId for:
  - QuestEventHandler
  - GatheringPointEventHandler
  - ShopEventHandler
  - AetheryteEventHandler
  - CraftEventHandler
  - CustomTalkEventHandler
  - InstanceContentDirector
    - InstanceContentDeepDungeon
    - InstanceContentOceanFishing
  - PublicContentDirector
    - PublicContentBozja
    - PublicContentEureka
  - GoldSaucerDirector
- **Added:** Rapture Text Module: A new Icon2 Mapping tab, which displays the Icon2 macros remapped icons based on the controller button mappings.
- **Updated:** Rapture Text Module: Reversed some more global parameters.
- **Updated:** SeStringEvaluator now supports MacroCodes LowerHead, Lower, PcName, IfPcGender, IfPcName and IfSelf. Icon2 now respects controller button mappings, as written above.
- **Updated:** ClientStructs now at [1c32fa48](https://github.com/aers/FFXIVClientStructs/tree/1c32fa48) ([compare](https://github.com/aers/FFXIVClientStructs/compare/ee4144e0..1c32fa48)).

## [1.15.0] (2025-01-30)

- **Added:** A Zone column was added to the Sightseeing Log table.
- **Added:** A tooltip was added to the name column of the Sightseeing Log table.
- **Added:** The SeString inspector window now also shows the payloads that are the result of evaluation by the SeStringEvaluator.
- **Added:** The new StringPointer type in CS is now handled as SeString.
- **Changed:** In the Utf8String Sanitize tab, the Unicode range has been moved to the front for better readability.
- **Fixed:** Sheet macros have an optional fourth parameter that was treated as a required parameter by the SeStringEvaluator.
- **Fixed:** Images in tooltips of the Quests, Tiple Triad Cards, and Sightseeing Log tables are now pre-loaded, so they don't flicker.
- **Updated:** ClientStructs now at [ee4144e0](https://github.com/aers/FFXIVClientStructs/tree/ee4144e0) ([compare](https://github.com/aers/FFXIVClientStructs/compare/70ac7923..ee4144e0)).

## [1.14.0] (2025-01-27)

- **Added:** An Utf8String Sanitize tab to see which characters are filtered with which flags.
- **Added:** StringMaker now has a Preview window, which uses my SeStringEvaluator and allows you to test local parameters, if there are any.
- **Added:** StringMaker now has a Print Evaluated button, which prints the string that went through my SeStringEvaluator (as seen in the Preview window) instead of the games MacroEncoder/TextModule/PronounModule whatever.
- **Added:** The SeStringEvaluator now supports Fixed macros, except for the auto-translate/completion feature (I will add that another time).
- **Changed:** For now, the SeStringEvaluator will simply pass through NonBreakingSpace, Hyphen and SoftHyphen payloads instead of converting them to their Unicode counterparts. I might revisit this decision in the future.
- **Removed:** StringMaker no longer shows the output of each entry due to the addition of the preview window.
- **Fixed:** In the SeStringEvaluator. the Sheet macro will now correctly generate strings for numeric columns.
- **Fixed:** In the SeStringEvaluator, sheet name redirects passed to the Sheet macro will now be resolved.
- **Fixed:** In the SeStringEvaluator, LevelPos macros now use the language that was defined with the context.
- **Updated:** SeStrings rendered with the DebugRenderer will now display names for expressions of Fixed macros.
- **Updated:** ClientStructs now at [70ac7923](https://github.com/aers/FFXIVClientStructs/tree/70ac7923) ([compare](https://github.com/aers/FFXIVClientStructs/compare/8a31ad5..70ac7923)).

## [1.13.1] (2025-01-22)

Update for Patch 7.16.

- **Changed:** Replaced the plugins glamour dresser cache with the games glamour dresser cache from ItemFinderModule for the Outfits tab.
- **Updated:** ClientStructs now at [8a31ad5](https://github.com/aers/FFXIVClientStructs/tree/8a31ad5) ([compare](https://github.com/aers/FFXIVClientStructs/compare/71e803c..8a31ad5)).

## [1.13.0] (2025-01-18)

- **Updated:** Completely reworked all Unlock tables.
  - Added nice looking tooltips for Items, EventItems, Quests, Triple Triad Cards and other things.
  - Added a useless progress overview on the Unlock category itself.
  - RowIds are now clickable and open the Row in a new window.
  - Removed rewards from Quest table.
- **Added:** A Target tab.
- **Added:** GameObject type overrides based on their ObjectKind.
- **Added:** CS Docs now support simple lists.
- **Changed:** Reworked dependency injection by using Injectio.
- **Fixed:** CS Docs are no longer displayed twice when the field is inherited.
- **Updated:** ClientStructs now at [71e803c](https://github.com/aers/FFXIVClientStructs/tree/71e803c) ([compare](https://github.com/aers/FFXIVClientStructs/compare/fb4dfc09..71e803c)).

There is probably some change that I forgot to list. :)

## [1.12.2] (2025-01-08)

- **Added:** Excel tab now also has support for AddonTransient sheet.
- **Fixed:** Info on Triple Triad Card tooltips didn't render correctly.

## [1.12.1] (2025-01-06)

- **Added:** A checkbox in the Unlock Links tab to filter CharaMakeCustomize rows, displaying only those that are usable by the currently logged-in character.
- **Fixed:** Forgot to update the version number last release and the CS version had the wrong text (it's at fb4dfc09, as linked).

## [1.12.0] (2025-01-06)

- **Added:** Unlock tabs Quests and Triple Triad Cards.
- **Added:** Excel supports Lobby sheet now. (This is all hardcoded btw, so sadly this is still not a super duper Excel browser and won't be for a while.)
- **Added:** For my SeStringEvaluator I've added support for sheet redirects (It resolves ActStr, ObjStr etc. if you've ever seen those). A tab for testing that has been added.
- **Updated:** Continued work on TextDecoder, now called NounProcessor, in preparations of possible contribution to Lumina, once finished.
  - Renamed to NounProcessor, as it implements the games Noun classes and doesn't actually do any decoding.
  - The Person argument/rows was renamed to ArticleType and every language has its own enum now, because the values have different meanings depending on the language.
  - Grammatical cases are only valid for the German language, so the columns were removed when displaying other languages.
- **Updated:** ClientStructs now at [fb4dfc09](https://github.com/aers/FFXIVClientStructs/tree/fb4dfc09) ([compare](https://github.com/aers/FFXIVClientStructs/compare/7ba7ab4..fb4dfc09)).

## [1.11.1] (2025-01-03)

- **Added:** An ImGui Main Menu button for /xldev to toggle the HaselDebug window.
- **Changed:** The Unlocks tabs are now sub-categories in the sidebar.
- **Changed:** In the EventFramework tab, the task history is now logged by hooking the AddTask function, instead of observing the Tasks vector.
- **Changed:** In the Lua Debug tab, the types have been moved to the front and the TreeNodes now have the SpanAvailWidth flag.
- **Fixed:** When searching Agents by name, the results couldn't be clicked on, because it would auto-select the first entry. This was removed, so it's now possible to select the agents.
- **Updated:** ClientStructs now at [f26035a](https://github.com/aers/FFXIVClientStructs/tree/7ba7ab4) ([compare](https://github.com/aers/FFXIVClientStructs/compare/f26035a..7ba7ab4)).

## [1.11.0] (2024-12-29)

- **Added:** New tab Addon Config.
- **Added:** Support for StdSet.
- **Added:** ILayoutInstance type redirect to SharedGroupLayoutInstance, when the type matches.
- **Updated:** Instance Content Director tab now uses the correct struct type based on InstanceContentType or PublicContentDirectorType.
- **Fixed:** A line to 3D positions is now also drawn for structs that inherit ILayoutInstance.
- **Fixed:** Incorrect usage of Std\* struct types.
- **Updated:** ClientStructs now at [f26035a](https://github.com/aers/FFXIVClientStructs/tree/f26035a) ([compare](https://github.com/aers/FFXIVClientStructs/compare/cc98a564..f26035a)).

## [1.10.1] (2024-12-22)

Last update broke StdMap for many structs. This time it actually fetches the value offset directly instead of calculating where it could be based on the key type.

## [1.10.0] (2024-12-22)

- **Added:** Unlock tabs Outfits.
- **Updated:** A new context menu on all StdDeque, StdList, StdMap, StdVector nodes that allows to copy the address and to pop them out into a new window.
- **Updated:** GameObjects and its subclasses, and ILayoutInstances in any struct (not only in the Object Table tab) now draw a line from the cursor to the 3D position.
- **Updated:** Clicking on collected items in the unlock tabs Fashion Accessories, Minions and Mounts now summon them.
- **Updated:** Unlock Links now supports entries from the BannerCondition (BannerBg, BannerFrame, BannerDecoration, BannerFacial, BannerTimeline), BuddyAction, CSBonusContentType, CharaMakeCustomize, CraftAction, MJILandmark, Perform, QuestAcceptAdditionCondition and Trait sheets.
- **Fixed:** Inconsistencies in hiding achievement spoilers were hopefully fully fixed.
- **Fixed:** An issue with the StdMap key size was solved by using a minimum size of 8 bytes (seen in LayoutManager.InstancesByType where the key is an enum with the underlying type byte).
- **Fixed:** Removed soft hypens from MainCommands entries.
- **Fixed:** The Orchestrion Rolls category icon was moved to the Category column.

## [1.9.0] (2024-12-20)

- **Added:** Unlock tabs Fish and Spearfish.
- **Updated:** It's now possible to click on the NPC name in the Satisfaction Supply tab to teleport to the closest aetheryte.
- **Updated:** Currency Manager tab got a little facelift.
- **Updated:** Namespaces in xml docs are now truncated based on the parents namespace.
- **Fixed:** A parsing issue with multiple c-tags on a single xml doc line.
- **Fixed:** Hidden achievements displayed the description in the tooltip when the Hide Spoilers checkbox was enabled.
- **Updated:** ClientStructs now at [cc98a564](https://github.com/aers/FFXIVClientStructs/tree/cc98a564) ([compare](https://github.com/aers/FFXIVClientStructs/compare/b3a25a18..cc98a564)).

## [1.8.0] (2024-12-04)

- **Added:** More unlock tabs (Achievements, Glasses, Minions, Mounts, Orchestrion Rolls and Fashion Accessories).
- **Added:** Config tab now shows all config options in a table.
- **Added:** XML docs on ClientStructs fields are now shown in their tooltip. Fields that have docs are shown with an underline.
- **Added:** Shift-clicking on offsets now copies the offset. (Clicking on offsets without shift still copies the entire address.)
- **Fixed:** MainCommands tooltip no longer flickers on first show.
- **Updated:** ClientStructs now at [b3a25a18](https://github.com/aers/FFXIVClientStructs/tree/b3a25a18) ([compare](https://github.com/aers/FFXIVClientStructs/compare/e8b73d8f..b3a25a18)).

## [1.7.0] (2024-11-28)

- **Added:** Housing tab, displaying some useless info.
- **Added:** Unlock tab Aether Currents (Thanks @Scrxtchy; I allowed myself to enhance it a little^^).
- **Added:** Unlock tab BuddyEquip.
- **Added:** Support for excel Collection structs (like ItemStruct in SpecialShop).
- **Changed:** Addon and LogMessage tabs have been consolidated into a new Excel tab.
- **Updated:** SeString inspector will now draw the icon of Icon and Icon2 payloads.
- **Updated:** Small changes to the header in the Addon Inspector. It will now show the agents using this addon, or the host addon.
- **Removed:** Addons in the Addon Inspector can no longer be pinned to the sidebar.
- **Updated:** ClientStructs now at [e8b73d8f](https://github.com/aers/FFXIVClientStructs/tree/e8b73d8f) ([compare](https://github.com/aers/FFXIVClientStructs/compare/cf5ba30..e8b73d8f)).

## [1.6.5] (2024-10-20)

Update for 7.1.

- **Added:** Unknown Agents will show the Addon name in yellow, if they are active.
- **Added:** Addon Inspector will now highlight the nodes on hover.
- **Fixed:** StdList rendering was incorrect.
- **Updated:** ClientStructs now at [cf5ba30](https://github.com/aers/FFXIVClientStructs/tree/cf5ba30) ([compare](https://github.com/aers/FFXIVClientStructs/compare/81fb801..cf5ba30)).

## [1.6.4] (2024-09-28)

- **Added:** EventFramework Task History (not very useful, but still better than nothing).
- **Updated:** ClientStructs now at [81fb801](https://github.com/aers/FFXIVClientStructs/tree/81fb801)

## [1.6.3] (2024-07-22)

- **Fixed:** StdMap table column count was incorrect.

## [1.6.2] (2024-07-22)

- **Fixed:** Sheet payloads using a column of type SeString were not evaluated with the ColumnParam expression as lnum(1).
- **Fixed:** Added missing sheets Aetheryte and BNpcName to the Text Decoder tab.

## [1.6.1] (2024-07-22)

- **Fixed:** Some local parameters were not automatically detected, for example the condition in If payloads.

## [1.6.0] (2024-07-21)

- **Added:** The SeString Inspector window now has inputs for local parameters.  
  These are automatically detected from what's in the string. If you find a string with incorrectly detected parameters please open an issue.
- **Added:** The SeString evaluator now evaluates Digit, Head, HeadAll, JaNoun, EnNoun, DeNoun and FrNoun payloads.
- **Fixed:** Strings from the Addon/LogMessage tabs could not be opened in different languages.
- **Fixed:** Evaluating gstr parameters would produce garbage.
- **Fixed:** Evaluating Kilo payloads with a value of 0 would result in an empty string.
- **Fixed:** Evaluating Sheet payloads with a numeric column would produce a string. It now produces a Num payload as a workaround for not being able to write an integer expression directly.

## [1.5.0] (2024-07-20)

- **Added:** A LogMessage tab to search through texts from the LogMessage sheet (until a full Excel tab is implemented).
- **Added:** A language selector to the right of the search bar in the Addon and LogMessage tabs.
- **Added:** Holding shift while closing a SeString Inspector window will close all SeString Inspector windows.
- **Fixed:** The context menu to popout a tab was visible even when the window was already open.

## [1.4.3] (2024-07-19)

- **Changed:** Merged Addon Inspector and Addon Inspector 2 tabs.
- **Fixed:** The `/haseldebug` command didn't auto-register.

## [1.4.2] (2024-07-19)

- **Added:** It's now possible to pop-out tabs (including pinned ones) with a right click -> Open in new window.
- **Updated:** ClientStructs now at [36a3e4c](https://github.com/aers/FFXIVClientStructs/tree/36a3e4c)

## [1.4.1] (2024-07-16)

- **Changed:** Field names are now copyable.
- **Changed:** TreeNodes are now disabled when the struct doesn't have any fields.
- **Changed:** TreeNodes, tables and SeString Inspector windows no longer save ImGui settings (they kinda spammed the config).
- **Other:** TextDecoder was updated to use Luminas SeStringBuilder instead of Utf8Strings. I noticed some names include payloads, which I want to preserve. The TextDecoder tab though extracts the text now, so no payloads are visible there.

## [1.4.0] (2024-07-14)

- **Added:** Instances and Agents are now pinnable.  
  Right-clicking the TreeNode of an Instance or Agent gives an option to pin it to the sidebar. Agents must implement their own struct (AgentInterface is not pinnable).
- **Added:** TreeNodes for Vector2, Vector3 and Vector4 fields now show the coordinates instead of type name.
- **Added:** An Addon tab to search through texts from the Addon sheet (currently just playing around with it).
- **Added:** A new SeString Inspector window (used in the Addon and Chat tab for now).
- **Added:** SeString expressions now have a name, if known.
- **Added:** Agents are now searchable (just the agents name).
- **Added:** Instances are now searchable (just the type name).

## [1.3.0] (2024-07-11)

- **Added:** A new configuration window was added.  
  Accessible via the plugin installer, `/haseldebug config` or the cogwheel in the main window.  
  Currently it only has a single setting to toggle the automatic opening of the main window when the plugin loads.
- **Added:** GameObjects in the Object Table how have a context menu to toggle drawing.
- **Removed:** The Lobby tab was removed as the current CharaSelect character is also listed in the Objects Table.

## [1.2.1] (2024-07-11)

- **Added:** Support for StdList

## [1.2.0] (2024-07-10)

- **Added:** Early version of the Addon Inspector 2 tab.
- **Added:** Unlocks -> Store Items tab.
- **Added:** uint fields named IconId will show their icon in front of their id.
- **Added:** Known byte\* strings will now be displayed as string, instead of just a single byte.  
  This has to be maintained by hand. Currently handled fields are:
  - MapMarkerBase.Subtext
  - ExcelSheet.SheetName
- **Changed:** Extend Arrays are now displayed as MapMarkerBase\*.
- **Changed:** String Arrays strings are now rendered as SeString, so payloads can be inspected.
- **Changed:** FixedSizeArray strings are now rendered as SeString, so payloads can be inspected.
- **Changed:** Interactable Selectables in the Unlocks tab now show a hand cursor.
- **Changed:** AtkTextures are now in their own TreeNode.

## [1.1.1] (2024-07-08)

Updated CS for 7.05hf1

## [1.1.0] (2024-07-08)

- **Added:** ExdSheets dependency and renderer. See it in action in the Territory Type tab.
- **Added:** Text Decoder tab to display output of my C# version of the games TextDecoder.
- **Changed:** StringMaker is now a table.
- **Fixed:** Restored fixed string generation in the StringMaker.

## [1.0.0] (2024-07-07)

First release! 🥳

[unreleased]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.76.5...main
[1.76.5]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.76.4...v1.76.5
[1.76.4]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.76.3...v1.76.4
[1.76.3]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.76.2...v1.76.3
[1.76.2]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.76.1...v1.76.2
[1.76.1]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.76.0...v1.76.1
[1.76.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.75.4...v1.76.0
[1.75.4]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.75.3...v1.75.4
[1.75.3]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.75.2...v1.75.3
[1.75.2]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.75.1...v1.75.2
[1.75.1]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.75.0...v1.75.1
[1.75.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.74.0...v1.75.0
[1.74.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.73.0...v1.74.0
[1.73.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.72.0...v1.73.0
[1.72.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.71.0...v1.72.0
[1.71.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.70.0...v1.71.0
[1.70.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.69.0...v1.70.0
[1.69.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.68.1...v1.69.0
[1.68.1]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.68.0...v1.68.1
[1.68.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.67.0...v1.68.0
[1.67.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.66.0...v1.67.0
[1.66.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.65.2...v1.66.0
[1.65.2]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.65.1...v1.65.2
[1.65.1]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.65.0...v1.65.1
[1.65.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.64.0...v1.65.0
[1.64.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.63.0...v1.64.0
[1.63.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.62.1...v1.63.0
[1.62.1]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.62.0...v1.62.1
[1.62.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.61.1...v1.62.0
[1.61.1]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.61.0...v1.61.1
[1.61.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.60.3...v1.61.0
[1.60.3]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.60.2...v1.60.3
[1.60.2]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.60.1...v1.60.2
[1.60.1]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.60.0...v1.60.1
[1.60.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.59.4...v1.60.0
[1.59.4]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.59.3...v1.59.4
[1.59.3]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.59.2...v1.59.3
[1.59.2]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.59.1...v1.59.2
[1.59.1]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.59.0...v1.59.1
[1.59.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.58.2...v1.59.0
[1.58.2]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.58.1...v1.58.2
[1.58.1]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.58.0...v1.58.1
[1.58.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.57.3...v1.58.0
[1.57.3]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.57.2...v1.57.3
[1.57.2]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.57.1...v1.57.2
[1.57.1]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.57.0...v1.57.1
[1.57.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.56.0...v1.57.0
[1.56.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.55.0...v1.56.0
[1.55.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.54.0...v1.55.0
[1.54.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.53.0...v1.54.0
[1.53.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.52.0...v1.53.0
[1.52.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.51.1...v1.52.0
[1.51.1]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.51.0...v1.51.1
[1.51.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.50.0...v1.51.0
[1.50.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.49.0...v1.50.0
[1.49.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.48.1...v1.49.0
[1.48.1]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.48.0...v1.48.1
[1.48.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.47.2...v1.48.0
[1.47.2]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.47.1...v1.47.2
[1.47.1]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.47.0...v1.47.1
[1.47.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.46.0...v1.47.0
[1.46.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.45.3...v1.46.0
[1.45.3]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.45.2...v1.45.3
[1.45.2]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.45.1...v1.45.2
[1.45.1]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.45.0...v1.45.1
[1.45.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.44.1...v1.45.0
[1.44.1]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.44.0...v1.44.1
[1.44.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.43.0...v1.44.0
[1.43.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.42.7...v1.43.0
[1.42.7]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.42.6...v1.42.7
[1.42.6]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.42.5...v1.42.6
[1.42.5]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.42.4...v1.42.5
[1.42.4]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.42.3...v1.42.4
[1.42.3]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.42.2...v1.42.3
[1.42.2]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.42.1...v1.42.2
[1.42.1]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.42.0...v1.42.1
[1.42.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.41.0...v1.42.0
[1.41.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.40.1...v1.41.0
[1.40.1]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.40.0...v1.40.1
[1.40.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.39.1...v1.40.0
[1.39.1]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.39.0...v1.39.1
[1.39.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.38.0...v1.39.0
[1.38.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.37.0...v1.38.0
[1.37.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.36.0...v1.37.0
[1.36.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.35.1...v1.36.0
[1.35.1]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.35.0...v1.35.1
[1.35.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.34.2...v1.35.0
[1.34.2]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.34.1...v1.34.2
[1.34.1]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.34.0...v1.34.1
[1.34.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.33.0...v1.34.0
[1.33.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.32.2...v1.33.0
[1.32.2]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.32.1...v1.32.2
[1.32.1]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.32.0...v1.32.1
[1.32.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.31.0...v1.32.0
[1.31.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.30.5...v1.31.0
[1.30.5]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.30.4...v1.30.5
[1.30.4]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.30.3...v1.30.4
[1.30.3]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.30.2...v1.30.3
[1.30.2]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.30.1...v1.30.2
[1.30.1]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.30.0...v1.30.1
[1.30.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.29.1...v1.30.0
[1.29.1]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.29.0...v1.29.1
[1.29.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.28.1...v1.29.0
[1.28.1]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.28.0...v1.28.1
[1.28.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.27.0...v1.28.0
[1.27.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.26.0...v1.27.0
[1.26.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.25.0...v1.26.0
[1.25.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.24.2...v1.25.0
[1.24.2]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.24.1...v1.24.2
[1.24.1]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.24.0...v1.24.1
[1.24.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.23.1...v1.24.0
[1.23.1]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.23.0...v1.23.1
[1.23.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.22.0...v1.23.0
[1.22.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.21.0...v1.22.0
[1.21.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.20.1...v1.21.0
[1.20.1]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.20.0...v1.20.1
[1.20.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.19.0...v1.20.0
[1.19.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.18.2...v1.19.0
[1.18.2]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.18.1...v1.18.2
[1.18.1]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.18.0...v1.18.1
[1.18.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.17.0...v1.18.0
[1.17.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.16.0...v1.17.0
[1.16.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.15.0...v1.16.0
[1.15.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.14.0...v1.15.0
[1.14.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.13.1...v1.14.0
[1.13.1]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.13.0...v1.13.1
[1.13.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.12.2...v1.13.0
[1.12.2]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.12.1...v1.12.2
[1.12.1]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.12.0...v1.12.1
[1.12.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.11.1...v1.12.0
[1.11.1]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.11.0...v1.11.1
[1.11.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.10.1...v1.11.0
[1.10.1]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.10.0...v1.10.1
[1.10.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.9.0...v1.10.0
[1.9.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.8.0...v1.9.0
[1.8.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.7.0...v1.8.0
[1.7.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.6.5...v1.7.0
[1.6.5]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.6.4...v1.6.5
[1.6.4]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.6.3...v1.6.4
[1.6.3]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.6.2...v1.6.3
[1.6.2]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.6.1...v1.6.2
[1.6.1]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.6.0...v1.6.1
[1.6.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.5.0...v1.6.0
[1.5.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.4.3...v1.5.0
[1.4.3]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.4.2...v1.4.3
[1.4.2]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.4.1...v1.4.2
[1.4.1]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.4.0...v1.4.1
[1.4.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.3.0...v1.4.0
[1.3.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.2.1...v1.3.0
[1.2.1]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.2.0...v1.2.1
[1.2.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.1.1...v1.2.0
[1.1.1]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.1.0...v1.1.1
[1.1.0]: https://github.com/Haselnussbomber/HaselDebug/compare/v1.0.0...v1.1.0
[1.0.0]: https://github.com/Haselnussbomber/HaselDebug/commit/eb8a00af
