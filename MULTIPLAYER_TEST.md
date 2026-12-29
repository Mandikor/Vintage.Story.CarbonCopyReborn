# Carbon Copy Reborn 0.2.2 multiplayer test

Use a disposable test world on Vintage Story 1.22.8. Install the test ZIP on the client. The server does not need the mod. Keep the existing release installed only if it is disabled to avoid duplicate mod IDs.

All multiplayer checks below were reported successful by the user.

## Selection and material list

- [x] Set both corners in the dialog and move the selection with X/Y/Z buttons. Check that the size stays constant and the highlights move together.
- [x] Repeat with `.export move x+5` and `.export move y-2` in chat. Check that the dialog reflects the new coordinates.
- [x] Select a small build with several block variants and water. Run `.export materials TestBuild` and check `WorldEdit/Exports/TestBuild.tsv` for the expected codes and counts.
- [x] Export the same list using the dialog. Confirm the overwrite warning appears and the selection remains active. Click the same button again to replace the file.

## Schematic and overwrite protection

- [x] Save `TestBuild` with `.export save TestBuild`. Import the JSON with WorldEdit in the test world.
- [x] Select the build again and try saving the same name. Confirm the existing JSON stays unchanged until you use `--overwrite` or confirm in the dialog.
- [x] Verify a failed export with unloaded chunks preserves the selection. Move closer and retry.
- [x] Check that the client writes files to its own `WorldEdit/Exports` folder and that the server runs without Carbon Copy Reborn.

The new commands and dialog controls were also tested in single-player.

## Additional export options

The user reported successful tests of the updated options in single-player and multiplayer, using both chat commands and the dialog, with options enabled and disabled.

- [x] Export a waterlogged build with and without `--no-water`. Check the solid blocks and material list.
- [x] Export a filled chest and an equipped armor stand with `--empty-inventories`. Check the placed copies are empty and the originals are unchanged.
- [x] Export with `--no-entities`. Check that standalone entities are omitted and chest/sign block data remains.
- [x] Repeat the options using the dialog switches and check overwrite confirmation after changing a switch.
