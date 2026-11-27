# Brio Taiwan API 13 branch

`api13` keeps Etheirys/Brio at its last Dalamud API 13 revision for the Taiwan client (game 7.3), plus the changes in `docs/TW_API13_CHANGES.md`. Read that record before changing this branch.

## Invariants

- `Brio/DalamudPackager.targets` sets `MakeZip="false"` upstream because CI zips the output externally; pass `-p:PackagerTargetFile=__none__` when building `Brio/Brio.csproj` so DalamudPackager generates `Brio/bin/Release/Brio/latest.zip` without editing upstream packaging files.
- Upstream leaves `Version` at `0.0.0.1` in `Brio/Brio.csproj` and `Brio/Brio.json`; supply distribution versions via `-p:Version=...` rather than modifying upstream version metadata on this branch.
