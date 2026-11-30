# InventoryTools Taiwan API 13 maintenance

## Lineage

- Upstream is Critical-Impact/InventoryTools. The base is `c542405ba9810edcf041ada820db7394785d9cb5`, tag `13.1.9` (2025-11-25). Its project uses `Dalamud.NET.Sdk/13.1.0` and evaluates to `net9.0-windows`.
- The base is the first parent of `9533ae4f2c33ce2ed3767283e8dff3668027ee7d`, tag `14.0.0` (2025-12-22), which changes the SDK to `14.0.1`. The base built and passed the executable signature scan.
- The `reference/api13-tw` branch from cycleapple/InventoryTools has the same merge base. Its seven commits changed 167 paths. Four commits contain interface localization, including the catalog, its loader, UI call sites, and translated manifest text. The version and repository metadata commit and version bumps in later commits were skipped. The optional ChatTwo IPC registration, load-order logging, and unsubscribe changes were skipped as general behavior changes. The retainer market fix was adapted with a Taiwan language gate and without its release notes or version bump.
- Upstream pins CriticalCommonLib at `aaab3333cce5bd16df445f0f36097593437aac33`. The fork pins OtterGui at the same upstream revision `f354444776591ae423e2d8374aae346308d81424`, with its nested OtterGuiInternal at `49631aab5c267953f9d442546488ea3bfdf52fa7`.

## Changes

- `.gitmodules` and `CriticalCommonLib` point to EnderWolf50/CriticalCommonLib commit `4b4fc48a691ba301d24a7a67a168a5296b2cdcb8`, based on the upstream submodule pin.
- `CriticalCommonLib/Services/InventoryScanner.cs` uses the game inventory to track active retainer market listings on Taiwan. Upstream requires the market packet callback to populate a cache before it records any listings. The reference fork reports that listings and tooltip entries disappear on Taiwan and reads prices from `InventoryManager.GetRetainerMarketPrice` instead. The Taiwan path leaves the market packet hook disabled, reads prices by raw slot, and sets the display slot after sorting. The price and item are cleared together when a listing disappears. The standard packet and addon-order paths still serve other client languages.
- `CriticalCommonLib/Services/IMarketOrderService.cs` and `CriticalCommonLib/Services/MarketOrderService.cs` implement the reference's live-list ordering for Taiwan, using item category, quality, row ID, and empty slots last.
- Traditional Chinese (Taiwan) interface, P0 and the most visible P1 only: `InventoryTools/Loc.cs` and the embedded catalog `InventoryTools/Localization/zh-TW.json` (1,258 entries, generated from `docs/zh-TW-inventory.tsv`), shown only while Dalamud's language is `tw`. `Loc.Init` runs in the `InventoryToolsPlugin` constructor and `Loc.Dispose` in `PluginLogic.StopAsync`. Literals are wrapped in `Loc.T`/`Loc.F` where drawn; setting, filter and column names and help, choice labels and popup-menu items are translated where the base classes draw them (`Logic/Settings/Abstract`, `Logic/Filters/Abstract`, `Logic/Columns/Abstract`, `ColumnsFilter`, `CraftColumnsFilter`, `DefaultSortColumnFilter`, `Ui/Widgets/PopupMenu.cs`), so column names stay English in CSV/JSON exports and saved configuration. Hard-coded: the command `HelpMessage` attributes in `Commands/PluginCommands.cs` and the manifest `Punchline`/`Description`. Untranslated by design: list and filter names saved to config, column keys, export fields, IPC, command arguments, text drawn inside CriticalCommonLib, OtterGui or AllaganLib, and 1,128 P1 rows left for later (column help and settings, item-source help, filter and setting help, the help window and the duty/mob/NPC/airship/submarine/venture and equipment recommendation windows).

## Build and package

Run `python scripts/build_plugins.py InventoryTools` from the home repository with the Taiwan API 13 `DALAMUD_HOME`. The packaging project is `InventoryTools/InventoryTools.csproj`.

Last verified build on 2026-11-29 used source commit `f37f7e0ddeee96cf7f3663f39bf7d488339ce7b7`. The documentation commit has identical build inputs.

- With the registry entry as supplied, the build produced API 13, DLL `AssemblyVersion` `1.0.0.0`, and a stamped manifest version of `1.0.0.1`.
- The [official distribution manifest](https://github.com/goatcorp/DalamudPluginsD17/blob/976f1e0841ea9088e5fb2a9f05036bfc06499e12/stable/InventoryTools/manifest.toml) publishes the exact base commit as `1.13.1.9`. Pass `Version=1.13.1.9`, `AssemblyVersion=1.13.1.9`, and `FileVersion=1.13.1.9` in the home registry entry's `buildProperties`. The reference fork's project version is `1.13.1.14`.
- A second build using those properties in memory verified API 13, DLL `AssemblyVersion` `1.13.1.9`, and stamped manifest `AssemblyVersion` `1.13.1.901` with `twPatch` 1.
- The versioned package was staged at `../.local/packages/InventoryTools/latest.zip`. Its SHA-256 was `3c5a4c1390452c49edfb5b7722870688f9d0225d112fab2d4b7305a075c71b76`.

## Runtime verification

Confirmed in game for this branch: none.

- `scripts/sigscan.py InventoryTools` found all six distinct source patterns in the Taiwan executable. The signature for `InventoryManager.GetRetainerMarketPrice` from the installed FFXIVClientStructs also matched once. The target Dalamud assembly exposes `TraditionalChinese` as value 7.
- A temporary probe of the scanner's market logic reproduced the missing listings with an empty price cache. With the patch, it verified that sorting preserved item-to-price pairing, removed listings cleared their prices, and English still used the packet cache. The probe used simulated inventory and prices.
- Check plugin load and reload, localized item searches, crafting and import workflows, and market board lookup. Open the retainer sell list and confirm item order, prices, inventory results, and item tooltips after opening, repricing, removing a listing, and switching retainers.
- Check the existing native layout assumptions for retainer and other inventory tabs, housing storage, the company and submarine views, the craft recipe and event fields, and the container network data on the Taiwan client.
- Pending in game: with Dalamud language `tw`, check the Chinese command help (`/allagantools`), the items and crafts windows (menus, tabs, list editor, column headers, right-click menus), the configuration window and wizard, the item window and source tooltips, the craft overlay and the in-game item tooltip lines. Switch Dalamud to English and confirm the same windows show English again; window titles set at creation and choice lists built at load switch after a plugin reload.

## Rebase policy

Keep `api13` based on `13.1.9`, the first parent of the API 14 transition. Review later fixes individually for API 13 and Taiwan ABI compatibility. Re-check both the executable signatures and retainer listing behavior before updating the CriticalCommonLib pin.
