# Changelog

## 0.2.2 (2026-12-29)

- Export a material list with block codes and counts from the selected area.
- Protect existing schematic and material files from accidental replacement. Confirm in the dialog or use `--overwrite` in chat.
- Move both selection corners together with the dialog buttons or `.export move`.
- Add translations for the new controls and messages to the existing language files.
- The new commands and dialog controls were tested in single-player and multiplayer. All multiplayer checklist items passed.
- Add export options to omit water, clear stored item stacks, and omit standalone entities. Air handling remains with WorldEdit on import.
- Verify the options in single-player and multiplayer through chat and the dialog, with options enabled and disabled.

## 0.2.1 (2026-12-24)

- Added a mod icon for Carbon Copy Reborn in Vintage Story's mod list.

## 0.2.0 (2026-12-24)

- Save schematics and TSV lists in `WorldEdit/Exports` under the active Vintage Story data directory. The folder is created on demand, and earlier exports stay in their original location.
- Verified in a test world that an export creates both folders when `WorldEdit` is absent and creates the missing `Exports` subfolder when `WorldEdit` already exists. Both exports succeeded.
- Localized the selection dialog, command help, export messages, and list headers for all languages listed by Vintage Story 1.22.8. Added Romanian, which ships with the game as a language asset, and kept English as the fallback.
- Verified in a Vintage Story 1.22.8 test world that the dialog and `.export save` both write valid schematic JSON to `WorldEdit/Exports`. Checked the dialog in German and English for clipped text and missing characters. All text displayed in full in both languages.
- Verified that multiplayer exports are saved in the client's local `WorldEdit/Exports` folder on Vintage Story 1.22.8. Verified WorldEdit import from that folder in single-player and multiplayer.
- Verified that a blocked schematic file path shows an error and preserves the selection. After removing the obstruction, retrying with the same selection saved a valid schematic. No matching error entry was found in the client or server logs.
- Verified block and item TSV exports to `WorldEdit/Exports` on Vintage Story 1.22.8, both without a filter and with the `game` filter. With Paxel loaded, the filter excluded all 13 `paxel` block entries and 42 `paxel` item entries while preserving every `game` row.
- Verified that the local test ZIP built from `040fc07` contains the mod DLL, `modinfo.json`, and all 34 language files. A schematic export from the mod installed using that ZIP succeeded on Vintage Story 1.22.8.

## 0.1.5 (2026-12-24)

- Added a native selection dialog with a rebindable shortcut, editable corner coordinates, colored world highlights, and selection dimensions. The dialog shares its selection with `.export`.
- Localized the dialog in English and German.
- Both the selection dialog and `.export save [name]` now automatically include loaded vanilla armor stands, straw dummies, empty rafts, unoccupied sailboats, and eligible unfinished sailboats in the selection.
- Removed the entity export flags. Existing entity exclusions and chunk-loading requirements still apply.
- Verified mixed schematic export and WorldEdit import in single-player and multiplayer on Vintage Story 1.22.8.

## 0.1.4 (2026-12-23)

- Added optional client-side export of unfinished vanilla sailboats with `--boat-construction`, including the construction stage and any selected wood type.
- Verified on Vintage Story 1.22.8 that an unfinished oak hull kept its construction stage and wood type after WorldEdit import and could be built further using oak planks.
- Also verified on Vintage Story 1.22.8 that an unfinished sailboat exported from a multiplayer server with `--boat-construction` retained its construction stage and wood type after WorldEdit import and could still be built further.
- Verified on Vintage Story 1.22.8 that WorldEdit preserved the contents and arrangement of display cases, shelves, cabinets, and ground storage at both 0° and 90° rotation, including when the schematics were exported from a multiplayer server.
- Verified on Vintage Story 1.22.8 that WorldEdit preserved the text and orientation of wall signs, ground signs, and labeled chests at both 0° and 90° rotation, including when the schematics were exported from a multiplayer server.
- Verified that vanilla signpost text appears on the correct arrows at 0° WorldEdit import rotation. At 90°, the arrows and their text keep their original compass directions while the build rotates. Both results were also verified with signposts exported from a multiplayer server.
- Carbon Copy Reborn deliberately preserves vanilla signpost behavior when WorldEdit rotates a schematic.
- Carbon Copy Reborn's role ends when it saves the selected area as a schematic. Vanilla WorldEdit handles import, placement, and rotation.
- Verified on Vintage Story 1.22.8 that WorldEdit imported doors, trapdoors, and fence gates with the correct orientation and preserved their open or closed state at both 0° and 90°, including when the schematics were exported from a multiplayer server.

## 0.1.3 (2026-12-23)

- Added optional client-side export of unoccupied vanilla sailboats with `--sailboats`, including the sail setting, attachments, and cargo available to the client.
- Verified on Vintage Story 1.22.8 that a sailboat kept its sail setting, attachments, and chest contents after WorldEdit import and could still be boarded and steered.
- Also verified on Vintage Story 1.22.8 that a sailboat exported from a multiplayer server retained its sail setting, attachments, and chest contents after WorldEdit import.

## 0.1.2 (2026-12-23)

- Added optional client-side export of vanilla straw dummies and empty rafts with `--straw-dummies` and `--rafts`.
- Verified on Vintage Story 1.22.8 that both entities kept their position and orientation after WorldEdit import. The straw dummy could still be picked up, and the raft could still be boarded and steered.
- Also verified on Vintage Story 1.22.8 that a straw dummy and an empty raft exported from a multiplayer server could both be imported with WorldEdit.

## 0.1.1 (2026-12-23)

- Added optional client-side export of vanilla armor stands with `.export save [name] --armor-stands`.
- Verified on Vintage Story 1.22.8 that a vanilla armor stand exported from a multiplayer server kept its pose, orientation, and equipment when imported and placed with WorldEdit.

## 0.1.0 (2026-12-23)

- First release of Carbon Copy Reborn, a client-side port of Melchior's Carbon Copy for Vintage Story 1.22.8.
- Retains the `.export` commands for marking, adjusting, clearing, and saving selections as WorldEdit schematics, along with block and item list exports.
- Reports unloaded chunks and save errors while keeping the selection available for retry.
- Verified in single-player and multiplayer that chiseled blocks and chests are preserved through export and placement with WorldEdit.
