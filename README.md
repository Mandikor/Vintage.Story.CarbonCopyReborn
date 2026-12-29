# Carbon Copy Reborn

Carbon Copy Reborn is a client-side mod for Vintage Story that saves selected builds as local WorldEdit schematics. It continues [Melchior's original Carbon Copy](https://mods.vintagestory.at/show/mod/1574).

## Compatibility

Version 0.1.0 was tested on **Vintage Story 1.22.8** in single-player and multiplayer. Chiseled blocks and chests were preserved when the schematics were imported and placed with WorldEdit.

Download the release ZIP from the [Vintage Story Mod DB](https://mods.vintagestory.at/carboncopyreborn) and place it in your client's Mods folder. The server does not need Carbon Copy Reborn, and exporting works in Survival.

## Export a build

Carbon Copy Reborn's role ends when it saves the selected area as a schematic. Vanilla WorldEdit handles import, placement, and rotation.

Press **Ctrl+Shift+C** to open or close the selection dialog. You can rebind the shortcut in the game's controls settings. Set the red and blue corners at your current position, type coordinates, or use the minus and plus buttons to move each corner one block. The dialog uses the same coordinates as the vanilla coordinate HUD. X and Z are relative to the world spawn, and Y is absolute.

Enter an optional export name and click **Save schematic**. The dialog and the chat commands below share the same selection, which persists while the dialog is closed. Both include supported entities automatically.

Version 0.1.5 removed the entity export flags from `.export save [name]`. Update older commands by removing those flags.

Single-player testing verified GUI scaling, the colored corner and selection highlights, and WorldEdit import of a mixed schematic exported through the dialog with blocks and all five supported entity types. Multiplayer testing confirmed that the dialog and `.export` use the same selection and that a mixed selection could be exported from a server and imported with WorldEdit.

1. Stand at one corner and run `.export mark start`.
2. Stand at the opposite corner and run `.export mark end`. The selection includes both corner blocks.
3. If needed, adjust an existing marker with a signed offset on one axis, such as `.export mark start x+1` or `.export mark end y-1`. Run the mark command without an offset to move that marker to your current position.
4. Run `.export save MyBuild`. The mod writes `MyBuild.json` to `WorldEdit/Exports` inside your active Vintage Story data directory. Omit the name to generate one automatically.
5. Load and place the JSON schematic with WorldEdit in the destination world.

Use `.export mark clear` or `.export clear` to reset the selection. A successful export clears it automatically. If the selection includes unloaded chunks, move closer and retry.

## Move a selection and export a material list

Use the **X− / X+**, **Y− / Y+**, and **Z− / Z+** buttons in the dialog to move both corners one block while preserving the selection size. The equivalent chat command accepts a signed distance, for example `.export move x+5` or `.export move y-2`.

Choose **Export material list** or run `.export materials MyBuild` to save a TSV in `WorldEdit/Exports`. The list contains block codes and counts for the selected solid and fluid layers. It does not include entity equipment, container contents, decorations, or crafting ingredients. Exporting the list keeps the selection active.

Schematic and material exports protect existing files. In the dialog, click the same export button again after the overwrite warning. In chat, use `.export save MyBuild --overwrite` or `.export materials MyBuild --overwrite` to replace an existing file explicitly.

## Export options

The dialog offers three switches for schematic exports. The same options are available in chat.

- **Exclude water** (`--no-water`) omits vanilla water, saltwater, rapid water, and boiling water. Other liquids remain included. The material list also supports `--no-water`.
- **Empty inventories** (`--empty-inventories`) removes stored item stacks from exported block-entity data and supported entity equipment. The source world is unchanged.
- **Exclude entities** (`--no-entities`) omits standalone entities. Block entities such as chests and signs remain part of the schematic.

For example, run `.export save MyBuild --no-water --empty-inventories --no-entities`. Chat options apply to that export. The dialog switches retain their settings while the dialog is in use. Choose air handling when importing with WorldEdit.

The dialog and chat commands create `WorldEdit/Exports` on demand. Earlier exports remain in the old `Exports` folder. The mod uses the game's selected language, with English as the fallback.

In the test world, exporting created both folders when `WorldEdit` was absent. When `WorldEdit` already existed, exporting created the missing `Exports` subfolder. Both exports succeeded.

In a Vintage Story 1.22.8 test world, both **Save schematic** and `.export save` wrote valid schematic JSON files to the same `WorldEdit/Exports` folder. All dialog text was fully visible in German and English, with no clipping or missing characters.

Multiplayer exports were also verified on Vintage Story 1.22.8. The schematics were saved in `WorldEdit/Exports` under the client's local data directory. WorldEdit successfully imported schematics from that folder in both single-player and multiplayer.

In the test world, a directory at the intended schematic file path blocked the export. The dialog showed an error and retained the selection. After the directory was removed, retrying with the same selection wrote a valid schematic JSON file. No matching error entry was found in the client or server logs.

Exports include blocks, liquids, decorations, and block-entity data available to your client.

On Vintage Story 1.22.8, WorldEdit preserved the contents and arrangement of display cases, shelves, cabinets, and ground storage when importing schematics at both 0° and 90° rotation.

The same result was verified at both rotations with schematics exported from a multiplayer server.

On Vintage Story 1.22.8, WorldEdit also preserved the text and orientation of wall signs, ground signs, and labeled chests at both 0° and 90° import rotation.

The same result was verified at both rotations with schematics exported from a multiplayer server.

Carbon Copy Reborn deliberately preserves vanilla signpost behavior when WorldEdit rotates a schematic. At 0°, each arrow keeps its assigned text. At 90°, the arrows and their text keep their original compass directions while the build rotates. Both results were also verified with signposts exported from a multiplayer server.

On Vintage Story 1.22.8, WorldEdit imported doors, trapdoors, and fence gates with the correct orientation and preserved their open or closed state at both 0° and 90°.

Both rotations were also verified with schematics exported from a multiplayer server.

Animals and other creatures are always excluded from standalone entity export.

The skeleton arm (`skeletonarm`), skeleton (`skeletonwithloot`), Library Resonator (`libraryresonator`), and Echo Chamber (`echochamber`) are story objects and are always excluded from export.

Elevator platforms (`EntityElevator`), Creative test ships (`EntityTestShip`), and dropped items (`EntityItem`) are always excluded from standalone entity export.

## Export armor stands

Exports automatically include loaded vanilla armor stands inside the selection. Include at least one block or fluid, such as the floor under the stand. This requirement applies to all standalone entities.

On Vintage Story 1.22.8, a vanilla armor stand exported from a multiplayer server kept its pose, orientation, and equipment when imported and placed with WorldEdit.

## Export straw dummies and rafts

Exports automatically include loaded vanilla straw dummies and empty vanilla rafts. Rafts with passengers or attachments are skipped.

On Vintage Story 1.22.8, a straw dummy and an empty raft kept their position and orientation after WorldEdit import. The straw dummy could still be picked up, and the raft could still be boarded and steered.

Schematics of both entities exported from a multiplayer server were also imported successfully with WorldEdit.

## Export sailboats

Exports automatically include loaded, unoccupied vanilla sailboats, including the sail setting, attachments, and cargo available to the client.

On Vintage Story 1.22.8, a sailboat kept its sail setting, attachments, and chest contents after WorldEdit import. It could still be boarded and steered.

A sailboat exported from a multiplayer server also retained its sail setting, attachments, and chest contents after WorldEdit import.

## Export unfinished sailboats

Exports automatically include loaded unfinished vanilla sailboats and preserve the construction stage and any selected wood type. Boats being launched or with incomplete construction data are skipped.

On Vintage Story 1.22.8, an unfinished oak hull kept its construction stage and wood type after WorldEdit import. Construction continued using oak planks.

An unfinished sailboat exported from a multiplayer server also kept its construction stage and wood type after WorldEdit import and could still be built further.

## Export block and item lists

Run `.export dump blocks` or `.export dump items` to write a TSV file to the same `WorldEdit/Exports` folder. Add a domain to filter the list, as in `.export dump blocks game`.

On Vintage Story 1.22.8, both commands wrote valid TSV files with no filter and with the `game` filter. With Paxel loaded, the `game` filter excluded 13 `paxel` block entries and 42 `paxel` item entries. Both filtered files matched the `game` rows of their unfiltered lists exactly.

See the [changelog](CHANGELOG.md) for release history.

## Build a release ZIP

Set `VINTAGE_STORY` to your Vintage Story installation folder and run this command from the repository root.

```sh
dotnet run --project CakeBuild/CakeBuild.csproj -- --target=Package --configuration=Release
```

CakeBuild writes `Releases/carboncopyreborn_v<version>.zip` and preserves existing ZIPs. If the destination ZIP already exists, packaging stops with an error. Rename or move that ZIP before rebuilding the same version.

The local test ZIP built from commit `040fc07` contained `carboncopyreborn.dll`, `modinfo.json`, and all 34 language files. The mod installed from that ZIP exported a schematic successfully on Vintage Story 1.22.8.

## AI assistance disclosure

I used AI assistance to analyze the original code, port it to Vintage Story 1.22.8, and prepare the release text. I personally tested schematic export and WorldEdit import in single-player and multiplayer.
