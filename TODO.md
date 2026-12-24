# TODO

Keep Carbon Copy Reborn focused on exporting the selected area as a schematic. Leave import, placement, and rotation to vanilla WorldEdit.

- [x] Verify the selection dialog in single-player, including dialog controls, GUI scaling, both corner highlights, the selection box, and schematic export followed by WorldEdit import.
- [x] Verify in single-player that the dialog automatically exports a mixed selection of blocks and all five supported entity types and that WorldEdit imports the resulting schematic.
- [x] Verify the selection dialog and automatic entity export in multiplayer. The dialog and `.export` shared the same selection, and WorldEdit imported the mixed schematic exported from the server.

- [x] Verify display cases, shelves, cabinets, and ground storage on Vintage Story 1.22.8. WorldEdit preserved their contents and arrangement at both 0° and 90° rotation.
- [x] Verify multiplayer exports of display cases, shelves, cabinets, and ground storage on Vintage Story 1.22.8. WorldEdit preserved their contents and arrangement at both 0° and 90° rotation.
- [x] Verify wall signs, ground signs, and labeled chests on Vintage Story 1.22.8. WorldEdit preserved their text and orientation at both 0° and 90° import rotation.
- [x] Verify multiplayer exports of wall signs, ground signs, and labeled chests on Vintage Story 1.22.8. WorldEdit preserved their text and orientation at both 0° and 90° import rotation.
- [x] Verify vanilla signposts with multiple arrows on Vintage Story 1.22.8. Text matches the correct arrows at 0° import rotation. At 90°, the arrows and their text keep their original compass directions while the build rotates.
- [x] Verify multiplayer exports of vanilla signposts on Vintage Story 1.22.8. WorldEdit matched text to the correct arrows at 0° and kept the original compass directions of the arrows and their text at 90°.
- [x] Verify doors, trapdoors, and fence gates on Vintage Story 1.22.8. WorldEdit imported them with the correct orientation and preserved their open or closed state at both 0° and 90°.
- [x] Verify multiplayer exports of doors, trapdoors, and fence gates on Vintage Story 1.22.8. WorldEdit imported them with the correct orientation and preserved their open or closed state at both 0° and 90°.
- Keep vanilla signpost behavior for rotated WorldEdit imports. Arrows and their text retain their original compass directions.

The selection dialog and `.export save [name]` automatically include supported vanilla entities inside the selection: loaded armor stands, straw dummies, empty rafts, unoccupied sailboats, and eligible unfinished sailboats. Keep animals and other creatures excluded from standalone entity export.

Keep the skeleton arm (`skeletonarm`), skeleton (`skeletonwithloot`), Library Resonator (`libraryresonator`), and Echo Chamber (`echochamber`) excluded from export because they are part of the vanilla story.

Keep elevator platforms (`EntityElevator`), Creative test ships (`EntityTestShip`), and dropped items (`EntityItem`) excluded from standalone entity export.

## Completed tests for `24c7307`

All planned checks for this development snapshot passed on Vintage Story 1.22.8.

- [x] Verify that the first export creates `WorldEdit/Exports` when `WorldEdit` is absent and creates `Exports` when only the subfolder is absent.
- [x] Export valid schematics to `WorldEdit/Exports` from the dialog and with `.export save`. Verify that multiplayer exports use the client's local export folder and that WorldEdit imports the schematics in single-player and multiplayer.
- [x] Verify that a directory blocking the intended file path triggers a dialog error and preserves the selection. Removing the obstruction allowed the same selection to export successfully. No matching error entry was found in the client or server logs.
- [x] Export block and item TSV lists with and without the `game` filter. With Paxel loaded, the filter removed all 13 `paxel` block entries and 42 `paxel` item entries while preserving every `game` row.
- [x] Validate the JSON, translation keys, and placeholders in all 34 language files. Verify full dialog text with no clipping or missing characters in German and English.
- [x] Verify that the local test ZIP built from `040fc07` contains `carboncopyreborn.dll`, `modinfo.json`, and all 34 language files. Install the mod from that ZIP and successfully export a schematic. Commit `24c7307` updates only the documentation for this verification.

## Historical entity export tests

These checks were completed before version 0.1.5 made entity export automatic and removed the optional flags.

- [x] Add optional client-side export of vanilla armor stands. Verified on Vintage Story 1.22.8 that a vanilla armor stand kept its pose, orientation, and equipment when placed with WorldEdit.
- [x] Verify multiplayer armor stand export on Vintage Story 1.22.8. The stand retained its pose, orientation, and equipment when imported and placed with WorldEdit.
- [x] Add optional export of vanilla straw dummies and empty rafts. Verified on Vintage Story 1.22.8 that WorldEdit preserved their position and orientation, and that the dummy could be picked up and the raft boarded and steered after import.
- [x] Verify multiplayer export with `--straw-dummies` and `--rafts` on Vintage Story 1.22.8. Both entities were imported successfully with WorldEdit.
- [x] Add optional export of unoccupied vanilla sailboats. Verified on Vintage Story 1.22.8 that WorldEdit preserved the sail setting, attachments, and chest contents and that the imported sailboat could be boarded and steered.
- [x] Verify multiplayer export with `--sailboats` on Vintage Story 1.22.8. WorldEdit preserved the sail setting, attachments, and chest contents.
- [x] Add optional export of unfinished vanilla sailboats with `--boat-construction`. On Vintage Story 1.22.8, WorldEdit preserved the construction stage and wood type of an unfinished oak hull, and construction continued using oak planks.
- [x] Verify multiplayer export with `--boat-construction` on Vintage Story 1.22.8. The unfinished sailboat kept its construction stage and wood type after WorldEdit import, and construction could continue.

## Planned 0.2.0 release checklist from `19224ce`

Preparation for 0.2.0 was complete as of `8e2c600`. The final English release notes are approved and saved locally as `Releases/carboncopyreborn_19224ce_release-notes.md`. The 0.2.0 version update, final ZIP verification, and in-game export test are complete. Version 0.2.0 is available on GitHub and the Vintage Story Mod DB.

- [x] Update `carboncopyreborn/modinfo.json` to `0.2.0` and move the unreleased changelog entries under that version.
- [x] Build `Releases/carboncopyreborn_v0.2.0.zip` with CakeBuild and preserve existing archives. Verify the mod DLL, `modinfo.json` with version `0.2.0`, and all 34 language files.
- [x] Install the mod from the final ZIP and successfully export a schematic to `WorldEdit/Exports` on Vintage Story 1.22.8.
- [x] Add the release date to the changelog, tag the release commit as `v0.2.0`, and publish the verified ZIP with the approved English release notes on GitHub. The uploaded ZIP matches the tested local ZIP by SHA-256. [GitHub release](https://github.com/Mandikor/Vintage.Story.CarbonCopyReborn/releases/tag/v0.2.0)
- [x] Publish 0.2.0 on the Vintage Story Mod DB. The Mod DB download matches the verified GitHub ZIP by SHA-256. [Vintage Story Mod DB](https://mods.vintagestory.at/carboncopyreborn)

## Post-release mod icon verification

- [x] Build a separate local test ZIP from `74b4c17`. Verify that `modicon.png` is at the ZIP root and matches the file in the commit. The packaged version is 0.2.0.
- [x] Install the mod from the test ZIP and verify that the mod icon displays correctly in Vintage Story.

The existing 0.2.0 release ZIP and published release were preserved.

## 0.2.1 release checklist

- [x] Publish the verified `carboncopyreborn_v0.2.1.zip` on GitHub with English release notes announcing the new mod icon. The ZIP contains `modicon.png` at its root, and the published download matches the verified local ZIP by SHA-256. [GitHub release](https://github.com/Mandikor/Vintage.Story.CarbonCopyReborn/releases/tag/v0.2.1)
- [x] Publish 0.2.1 on the Vintage Story Mod DB. The Mod DB download matches the verified GitHub ZIP by SHA-256. [Vintage Story Mod DB](https://mods.vintagestory.at/carboncopyreborn)

## Release packaging for 0.1.5

- [x] Verify in an isolated checkout that CakeBuild creates `carboncopyreborn_v0.1.5.zip` with the mod DLL, metadata, and both language files.
- [x] Verify that packaging preserves existing release ZIPs. Older archives retained their checksums, and a second run for version 0.1.5 stopped with an error and preserved the existing archive.
- [x] Confirm that version 0.1.5 is available with the English release notes on both platforms. Both downloads match the tested ZIP's SHA-256 checksum. [GitHub release](https://github.com/Mandikor/Vintage.Story.CarbonCopyReborn/releases/tag/v0.1.5) · [Vintage Story Mod DB](https://mods.vintagestory.at/carboncopyreborn)
