# InventoryTools Taiwan API 13 branch

`api13` keeps Critical-Impact/InventoryTools at its last Dalamud API 13 revision for the Taiwan client (game 7.3), plus the changes in [the maintenance record](docs/TW_API13_CHANGES.md). Read that record before changing this branch.

## Invariants

- Keep the live retainer market price path scoped to `ClientLanguage.TraditionalChinese`. Read prices by raw inventory slot before assigning the sorted display slot.
