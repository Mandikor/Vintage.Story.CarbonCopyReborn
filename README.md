# Carbon Copy Reborn

Carbon Copy Reborn is a client-side mod for Vintage Story that saves selected builds as local WorldEdit schematics. It continues [Melchior's original Carbon Copy](https://mods.vintagestory.at/show/mod/1574).

## Compatibility

Version 0.1.0 was tested on **Vintage Story 1.22.8** in single-player and multiplayer. Chiseled blocks and chests were preserved when the schematics were imported and placed with WorldEdit.

Download the release ZIP from the [Vintage Story Mod DB](https://mods.vintagestory.at/carboncopyreborn) and place it in your client's Mods folder. The server does not need Carbon Copy Reborn, and exporting works in Survival.

## Export a build

Carbon Copy Reborn's role ends when it saves the selected area as a schematic. Vanilla WorldEdit handles import, placement, and rotation.

Press **Ctrl+Shift+C** to open or close the selection dialog. You can rebind the shortcut in the game's controls settings. Set the red and blue corners at your current position, type coordinates, or use the minus and plus buttons to move each corner one block. The dialog uses the same coordinates as the vanilla coordinate HUD. X and Z are relative to the world spawn, and Y is absolute.

Enter an optional export name, select any entities to include, and click **Save schematic**. The dialog and the chat commands below share the same selection, which persists while the dialog is closed.

In single-player, the selection dialog was tested successfully, including GUI scaling, the colored corner and selection highlights, and exporting a schematic and importing it with WorldEdit. Multiplayer testing of the selection dialog is still pending.

1. Stand at one corner and run `.export mark start`.
2. Stand at the opposite corner and run `.export mark end`. The selection includes both corner blocks.
3. If needed, adjust an existing marker with a signed offset on one axis, such as `.export mark start x+1` or `.export mark end y-1`. Run the mark command without an offset to move that marker to your current position.
4. Run `.export save MyBuild`. The mod writes `MyBuild.json` to the `Exports` folder in your Vintage Story data directory. Omit the name to generate one automatically.
5. Load and place the JSON schematic with WorldEdit in the destination world.

Use `.export mark clear` or `.export clear` to reset the selection. A successful export clears it automatically. If the selection includes unloaded chunks, move closer and retry.

Exports include blocks, liquids, decorations, and block-entity data available to your client.

On Vintage Story 1.22.8, WorldEdit preserved the contents and arrangement of display cases, shelves, cabinets, and ground storage when importing schematics at both 0° and 90° rotation.

The same result was verified at both rotations with schematics exported from a multiplayer server.

On Vintage Story 1.22.8, WorldEdit also preserved the text and orientation of wall signs, ground signs, and labeled chests at both 0° and 90° import rotation.

The same result was verified at both rotations with schematics exported from a multiplayer server.

Carbon Copy Reborn deliberately preserves vanilla signpost behavior when WorldEdit rotates a schematic. At 0°, each arrow keeps its assigned text. At 90°, the arrows and their text keep their original compass directions while the build rotates. Both results were also verified with signposts exported from a multiplayer server.

On Vintage Story 1.22.8, WorldEdit imported doors, trapdoors, and fence gates with the correct orientation and preserved their open or closed state at both 0° and 90°.

Both rotations were also verified with schematics exported from a multiplayer server.

Animals and other creatures are always excluded from standalone entity export. Vanilla armor stands remain supported through `--armor-stands`.

The skeleton arm (`skeletonarm`), skeleton (`skeletonwithloot`), Library Resonator (`libraryresonator`), and Echo Chamber (`echochamber`) are story objects and are always excluded from export.

Elevator platforms (`EntityElevator`), Creative test ships (`EntityTestShip`), and dropped items (`EntityItem`) are always excluded from standalone entity export.

## Export armor stands

Starting with 0.1.1, add `--armor-stands` to include loaded vanilla armor stands, as in `.export save MyBuild --armor-stands`. Include at least one block or fluid in the selection, such as the floor under the stand. Armor stand export is off by default.

On Vintage Story 1.22.8, a vanilla armor stand exported from a multiplayer server kept its pose, orientation, and equipment when imported and placed with WorldEdit.

## Export straw dummies and rafts

Starting with 0.1.2, use `.export save MyBuild --straw-dummies` to include loaded vanilla straw dummies, or `.export save MyBuild --rafts` to include empty vanilla rafts. Both options are off by default and can be combined. Include at least one block or fluid in the selection. Rafts with passengers or attachments are skipped.

On Vintage Story 1.22.8, a straw dummy and an empty raft kept their position and orientation after WorldEdit import. The straw dummy could still be picked up, and the raft could still be boarded and steered.

Schematics of both entities exported from a multiplayer server were also imported successfully with WorldEdit.

## Export sailboats

Starting with 0.1.3, use `.export save MyBuild --sailboats` to include unoccupied vanilla sailboats. Include water or another block in the selection. The option is off by default and includes the sail setting, attachments, and cargo available to the client.

On Vintage Story 1.22.8, a sailboat kept its sail setting, attachments, and chest contents after WorldEdit import. It could still be boarded and steered.

A sailboat exported from a multiplayer server also retained its sail setting, attachments, and chest contents after WorldEdit import.

## Export unfinished sailboats

Starting with 0.1.4, use `.export save MyBuild --boat-construction` to include unfinished vanilla sailboats. Include at least one block or fluid in the selection, such as part of the shore. The option is off by default and preserves the construction stage and any selected wood type. Boats being launched are skipped.

On Vintage Story 1.22.8, an unfinished oak hull kept its construction stage and wood type after WorldEdit import. Construction continued using oak planks.

An unfinished sailboat exported from a multiplayer server also kept its construction stage and wood type after WorldEdit import and could still be built further.

## Export block and item lists

Run `.export dump blocks` or `.export dump items` to write a TSV file to the same `Exports` folder. Add a domain to filter the list, as in `.export dump blocks game`.

See the [changelog](CHANGELOG.md) for release history.

## AI assistance disclosure

I used AI assistance to analyze the original code, port it to Vintage Story 1.22.8, and prepare the release text. I personally tested schematic export and WorldEdit import in single-player and multiplayer.
