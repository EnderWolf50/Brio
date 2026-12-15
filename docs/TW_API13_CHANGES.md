# Brio Taiwan API 13 maintenance

## Lineage

- Upstream: <https://github.com/Etheirys/Brio> (remote `upstream`, default branch `main`). Fork: <https://github.com/EnderWolf50/Brio> (remote `origin`, default branch `api13`).
- Base: `6192b1691e25d851653859cf3fba50aa5e2dee01` ("Create ImBrio.Checkbox.cs", 2025-12-15). No tag; `git describe --tags --long` gives `v0.6.1.1-13-g6192b16`. At this commit `Brio/Brio.csproj` uses `Dalamud.NET.SDK/13.1.0`, `DalamudPackager` `13.1.0`, `net9.0-windows`, `Version` `0.0.0.1`, lockfile restore (`Brio/packages.lock.json`), and `Brio/Brio.json` declares `DalamudApiLevel` `13`.
- Evidence: the next upstream commit moving off API 13 is `2ff29bb2bb1744f14cf781d2254c9b12463ec720` ("API 14 (#201)", 2025-12-18, tag `v0.6.1.2`), whose first parent is the base. It moves `Dalamud.NET.SDK` from `13.1.0` to `14.0.0`, `TargetFramework` from `net9.0-windows` to `net10.0-windows`, `DalamudApiLevel` from `13` to `14`, and introduces the `Libs/Brio API` submodule.
- Submodules: none at the base revision.
- Other remotes compared: `reference` (`https://github.com/cycleapple/Brio`, branch `api13-tw`, tip `6d4e3bdb8ba37e6a159047c5bea0b804df42ddb2`, merged from upstream at `060b4990504e73838e47d20bbcdcdb21f9b6dd45`). Its four commits since `060b49905` cover version/metadata bumps (`da2d9bc`), Traditional Chinese UI localization (`db05243`), an entity hierarchy redraw fix (`7fafdc1`, where `ActorRedrawService.cs` `RedrawStage.Before` is already fixed in the base and `EntityHierarchyView.cs` `.ToList()` snapshotting is a non-regional UI bugfix), and Penumbra/Glamourer spawned-actor IPC behaviour changes (`6d4e3bd`, calling `SetCutsceneParentIndex` and checking `GlamourerApiEc.Success`, which are non-regional behaviour changes; the base already fixed the `PenumbraService.SetCollectionForObject` null reference in `30cb547`). None are required specifically for Taiwan client compatibility, so none were ported.
- Local commits on `api13`: documentation record only (`AGENTS.md` and `docs/TW_API13_CHANGES.md`).

## Changes

- Traditional Chinese (Taiwan) interface: `Brio/Loc.cs` (from `scripts/zh_tw/template/Loc.cs`) loads the embedded catalog `Brio/Localization/zh-TW.json` (`EmbeddedResource` in `Brio/Brio.csproj`) and translates only while Dalamud's `UiLanguage` is `tw`; `Brio/Brio.cs` calls `Loc.Init` first in the constructor and `Loc.Dispose` on dispose. 892 P0/P1 literals across 92 files are wrapped in `Loc.T`/`Loc.F` (main, settings, library, project, appearance, posing, camera and light windows, widgets, notifications, command help); `const` labels in `SettingsWindow`, `ActionTimelineEditor`, `CameraEditor`, `CustomizeEditor` became locals and `AppearanceEditorCommon`'s three label constants became `static readonly`; `u8` labels passed to ImGui became `Loc.T` strings; the `OpenPopup` IDs in `RenameActorModal` and `LibraryWindow` go through the same `Loc.T`/`Loc.F` as their `PopupModal` labels. Hardcoded: the manifest `Description` and `Punchline` in `Brio/Brio.json`. Left English: P2 debug UI and BrioTester, the bone, bone-category and keybind names in Brio's own `Resources/Embedded/Language/en.json` table (`Resources/Localize.cs` loads only that file), library tags and the `Poses`/`Characters`/`Scenes` filter names (compared in `LibraryWindow`), file-dialog filters, and Penumbra/Glamourer/Customize+ default names stored in state. Inventory: `docs/zh-TW-inventory.tsv`.
- Traditional Chinese gap pass: replaced enum `ToString()`/`Enum.GetName()` labels with explicit localized switches in `CustomizeEditor.cs` (`Races`, `Tribes` using Taiwan `Race`/`Tribe` sheet names, `Genders`, `BodyTypes`), `LightEditor.cs` (`FalloffType`), `SettingsWindow.cs` (`OpenBrioBehavior`, `ApplyNPCHack`), and `CameraWindow.cs` (`CameraType`); localized previously preserved UI tooltips and labels in `PosingOverlayToolbarWindow.cs` (8 toolbar tooltips), `UpdateWindow.cs` (tabs, `Close`, tooltip), `LibraryWindow.cs` (display-time translation of filter strip labels `Characters`/`Poses`/`Favorites` while preserving internal filter names), `PosingSelectionType.cs` (`Model Transform`), `CMToolPoseFile.cs`/`PoseFile.cs` (`Import Options`), and made `PosingGraphicalWindow.BonePages` dynamic on language switch. Updated `Brio/Localization/zh-TW.json` (687 entries) and `docs/zh-TW-inventory.tsv`.
- `Brio/Game/Core/AutoSaveService.cs`: `CleanOldSaves` and `CleanAllSaves` return when `Data/AutoSaves` does not exist, from upstream `bd215c6` (2026-07-06, after the base), those guards only. The folder is created only on entering GPose, while the initial `TriggerGPoseChange` at startup calls `Stop`, which cleans it, so every load before the first GPose logged `DirectoryNotFoundException` as `Exception While Cleaning old AutoSaves!`.
- `Brio/Files/Converters/TagCollectionConverter.cs`, registered in both option sets of `Brio/Core/JsonSerializer.cs`: upstream `d0b15bd` (2026-02-06, tag v0.7.1.2, after the base), the converter only, without that commit's `TagCollection`/`Tag` rework. Upstream v0.7.2 and later can edit tags and save them as a string array (`"Tags":["Sitting"]`), which our `TagCollection` could not be deserialized into, so such a `.pose` or `.chara` lost its tags, author and description in the library (`FileSource` swallows the exception) and could not be applied (`AppliableActorFileInfoBase` reloads without a catch). Our own files keep writing `"Tags": null`, since nothing here sets tags.
- Traditional Chinese review fixes on the gap pass: added `Loc.Label` to `Brio/Loc.cs`; the race, tribe, gender, body type, light falloff, Open Brio and NPC appearance combos show upstream's English again (the enum names, such as `Lalafel`, `SeekerOfTheSun`, `OnGPoseEnter`, which the gap pass had respelled), translate the preview with `Loc.T`, and draw each item with `Loc.Label`, so English item IDs are upstream's and `tw` IDs do not depend on the translation. Translation review: ` Changelog ` reads 更新紀錄, as `Information & Changelog` does.
- Kept-English decisions: the camera `FoV` slider and the FOV option texts read 視野範圍; the library file type names (`Character File`, `CMTool Pose File`, `Pose File`, `Scene File`) go through `Loc.T` in their `Name`; the default library source names (`Brio Poses`, `Brio Characters`, `Anamnesis Poses`, `Anamnesis Characters`) stay English in the configuration and are translated where drawn (`FileSource.Name`, `LibrarySourcesEditor`); library tags are translated in `Tag.DisplayName` (search still matches the English name; tags read from files stay as written); the Customize+ profile combo's `None` entry is translated where drawn (`Loc.T` preview, `Loc.Label` item); the two remaining `GPose` settings labels read 集體動作 (Taiwan game data `Group Pose`, Addon 13138). The bone, bone-category and keybind names in Brio's own `Resources/Embedded/Language/en.json` stay English.
- Translation breakage fixes: an ornament's and a mount's friendly name is upstream's English `Ornament (n)` / `Mount (n)` again (`Game/Actor/Extensions/GameObjectExtensions.cs`), as scene files (`Files/ActorFile.cs`) and autosave file names (`Game/Core/AutoSaveService.cs`) carry it; the new `Entity.DisplayName` (overridden in `ActorEntity` through `GetFriendlyDisplayName`) gives the translated name to the entity hierarchy, the hide/show tooltip, Apply To and the rename modal. A new library source is named `New Source` in English again (`UI/Controls/Editors/LibrarySourcesEditor.cs`), and `FileSource.DisplayName` translates it like the four built-in sources.

## Build and package

`$DALAMUD_HOME` (machine-local environment variable) points at the Taiwan Dalamud API 13 injector directory. Pass it explicitly as `DalamudLibPath`, and pass `-p:PackagerTargetFile=__none__` to bypass `Brio/DalamudPackager.targets` (`MakeZip="false"`) so `DalamudPackager` generates `latest.zip`.

Build command, run from the repository root:

```bash
dotnet restore Brio/Brio.csproj --locked-mode "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
dotnet build Brio/Brio.csproj -c Release --no-restore "-p:DalamudLibPath=$DALAMUD_HOME/" "-p:PackagerTargetFile=__none__" --nologo
```

Last verified build: 2026-11-27, commit `6192b1691e25d851653859cf3fba50aa5e2dee01` (source is identical to HEAD; only `AGENTS.md` and `docs/TW_API13_CHANGES.md` sit on top of it):

- `DalamudApiLevel`: 13.
- `AssemblyVersion`: 0.0.0.1.
- Package: `Brio/bin/Release/Brio/latest.zip`.
- `latest.zip` SHA-256: `0dcc1eaeb59a31df18dc82d560c06685d34bae71ee477ad2cdd2c4338fc3446c`.

Offline mechanical checks verified against the Taiwan 7.3 client installation:

- Signature scan: 35 / 35 distinct byte-pattern literals in `Brio` matched the Taiwan `ffxiv_dx11.exe` `.text` section (0 missing).
- Struct offset comparison against Taiwan `$DALAMUD_HOME/FFXIVClientStructs.dll`: overlapping fields in `BrioCharacterBase`, `Attach`, `BrioHuman` (including `ConstantBuffer` `+0x28`), `BrioCamera`, `ActorLookAtService.LookAtTarget`, `LightingService.GameLight`, `BrioEnvManager` (`+0x058`), `ActorCustomize`, and `ActorEquipment` match.
- Custom Lumina sheet probe against Taiwan `sqpack` (`Language.TraditionalChinese` = 8): `BrioActionTimeline` (20,001 rows), `BrioCharaMakeType` (32 rows), `BrioHairMakeType` (32 rows), and `chara/xls/charamake/human.cmp` (178,560 bytes) all load and decode cleanly.

## Runtime verification

Confirmed in game: none.

Pending in the Taiwan client:

- Localization: with Dalamud language `tw`, the main, settings (including Open Brio and NPC Appearance Hack combos), library (including Favorites/Characters/Poses strip and Import Options tooltips), project, appearance (including Race/Tribe/Gender/BodyType combos), posing (including Model Transform, dynamic Body/Face Page strip, and overlay toolbar tooltips), camera (including camera type tags), light (including Falloff Mode combo) and update/changelog windows, `/brio help` output and error notifications show Traditional Chinese, and the rename and library import popups still open; after switching Dalamud to English the interface returns to English.
- Load and reload Brio and open its main window in and outside GPose.
- Verify plugin-defined non-ClientStructs offsets introduced or updated between `060b49905` and `6192b1691`:
  - `Brio/Game/World/LightingService.cs`: `EventGPoseControllerEX` (`+0x0E0 Lights[3]`) and `LightRenderObject` (`Size = 0xA0`) when spawning, toggling, and editing GPose and custom lights.
  - `Brio/Game/Actor/ActorLookAtService.cs`: `LookAtType` (`+0x30`) when targeting eyes, head, and body look-at in GPose.
  - `Brio/Game/GPose/GPoseService.cs`: `TargetNameDetour` (`args + 488`) with `HideNameOnGPoseSettingsWindow` enabled.
  - `Brio/Game/Camera/BrioCamera.cs`: non-ClientStructs fields (`+0x060 Position`, `+0x13C Zoom`, `+0x160 Pan`, `+0x170 Roll`, `+0x180 Mode`, `+0x218 Collide`) in free-camera and GPose camera controls.
  - `Brio/Game/World/BrioEnvManager.cs`: inner `EnvState` struct fields (`Lighting`, `Stars`, `Fog`, `Clouds`, `Rain`, `Dust`, `Wind`, only referenced via `DebugWidget` -> `DynamisService`).
- Verify carried-over non-ClientStructs offsets and hooks: `BrioCharacterBase` (`ScaleFactor1`/`ScaleFactor2` at `+0x2A0`/`+0x2A4`), `AttachmentEntry` (`Size = 0x68`, indexed at `[0]`), `CharacterBase` vtable slots `+0x08` (`ObjectMonitorService`) and `+0xC0` (`ActorAppearanceService`), `EnvScene +0x2C` (`WeatherService`), `IKService` CCD/TwoJoint solvers, and `PhysicsService` freeze toggle.
- Verify GPose actor spawning, posing, animation timelines, appearance/customize/hair/facepaint editors, weather/time/festival overrides, MCDF import/export, and Penumbra/Glamourer/Customize+ IPC integration.
- Review fixes: with English, the appearance combos (race, tribe, gender, body type), the light falloff combo and the Open Brio and NPC appearance settings list the enum names as upstream; with `tw`, they list the Taiwan race and tribe names, and the update window strip reads 更新紀錄.
- Kept-English decisions: under `tw`, the camera editor's FoV slider reads 視野範圍; the library window shows 角色檔/姿勢檔/場景檔 in its import filters, Brio 姿勢/Brio 角色/Anamnesis 姿勢/Anamnesis 角色 as source names (also in Settings → Library sources) and translated tags (人類, 坐騎, 時尚配件, 具名), and typing an English tag still filters; the appearance editor's Customize+ profile combo shows 無; with English all of these are upstream's text and the saved library sources are unchanged.
- Translation breakage fixes: under `tw`, in GPose with a fashion accessory or mount, the scene list reads 時尚配件（n）/坐騎（n）, while a saved scene file and the autosave folder's pose file use `Ornament (n)` / `Mount (n)`; add a library source: the sources list reads 新來源 and the config holds `New Source`. With English all of these read as upstream.

## Rebase policy

Do not fast-forward `api13` across the API 14 transition `2ff29bb2bb1744f14cf781d2254c9b12463ec720`; the base is its first parent, so no newer upstream revision stays on API 13. Review and cherry-pick later upstream fixes individually only after verifying API 13 compatibility and Taiwan binary signature/offset compatibility. Keep the base above when rebuilding or distributing this branch.
