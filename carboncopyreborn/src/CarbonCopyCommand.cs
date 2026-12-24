using System;
using System.IO;
using System.Linq;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Config;
using Vintagestory.API.Datastructures;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace CarbonCopy;

internal sealed class CarbonCopyCommand(ICoreClientAPI api)
{
    private const int HighlightSlot = 42;
    private const int MaxSchematicSide = 1024;
    [Flags]
    internal enum EntityExports
    {
        None = 0,
        ArmorStands = 1,
        StrawDummies = 2,
        Rafts = 4,
        Sailboats = 8,
        BoatConstruction = 16
    }

    private BlockPos? start;
    private BlockPos? end;

    public event Action? SelectionChanged;

    public BlockPos? GetCorner(bool isStart) => (isStart ? start : end)?.Copy();

    private BlockPos PlayerPosition => api.World.Player.Entity.Pos.AsBlockPos;

    public TextCommandResult Execute(TextCommandCallingArgs args)
    {
        string input = ((string?)args[0] ?? "").Trim();
        int separator = input.IndexOfAny([' ', '\t']);
        string command = separator < 0 ? input : input[..separator];
        string argument = separator < 0 ? "" : input[(separator + 1)..].Trim();

        if (api.World?.Player?.Entity == null)
        {
            return TextCommandResult.Error("Join a world before using .export.");
        }

        return command.ToLowerInvariant() switch
        {
            "mark" => Mark(argument),
            "clear" when argument.Length == 0 => Clear(),
            "save" => Save(argument),
            "dump" => Dump(argument),
            _ => TextCommandResult.Error("Usage: .export mark start|end [x+1], mark clear, clear, save [name] [--armor-stands] [--straw-dummies] [--rafts] [--sailboats] [--boat-construction], or dump blocks|items [domain].")
        };
    }

    public void Reset()
    {
        start = null;
        end = null;
    }

    private TextCommandResult Mark(string argument)
    {
        string[] words = argument.ToLowerInvariant().Split([' ', '\t'], StringSplitOptions.RemoveEmptyEntries);
        if (words is ["clear"])
        {
            return Clear();
        }

        if (words.Length is < 1 or > 2 || words[0] is not ("start" or "end"))
        {
            return TextCommandResult.Error("Usage: .export mark start|end [x+1], or .export mark clear.");
        }

        bool isStart = words[0] == "start";
        if (words.Length == 1)
        {
            return MarkPlayerPosition(isStart);
        }

        string offset = words[1];
        if (offset.Length < 3 || offset[0] is not ('x' or 'y' or 'z')
            || offset[1] is not ('+' or '-') || !int.TryParse(offset.AsSpan(1), out int distance))
        {
            return TextCommandResult.Error("Use an axis and signed offset, such as x+1 or y-2.");
        }

        return ShiftCorner(isStart, offset[0], distance);
    }

    public TextCommandResult MarkPlayerPosition(bool isStart) => SetCorner(isStart, PlayerPosition);

    public TextCommandResult ShiftCorner(bool isStart, char axis, int distance)
    {
        BlockPos position = GetCorner(isStart) ?? PlayerPosition;
        try
        {
            checked
            {
                if (axis == 'x') position.X += distance;
                if (axis == 'y') position.Y += distance;
                if (axis == 'z') position.Z += distance;
            }
        }
        catch (OverflowException)
        {
            return TextCommandResult.Error(Lang.Get("carboncopyreborn:outside-world"));
        }

        return SetCorner(isStart, position);
    }

    public TextCommandResult SetCorner(bool isStart, BlockPos position)
    {
        BlockPos? other = isStart ? end : start;
        if (position.dimension != PlayerPosition.dimension || (other != null && other.dimension != position.dimension))
        {
            return TextCommandResult.Error(Lang.Get("carboncopyreborn:mark-dimension"));
        }

        if (!api.World.BlockAccessor.IsValidPos(position))
        {
            return TextCommandResult.Error(Lang.Get("carboncopyreborn:outside-world"));
        }

        if (isStart) start = position;
        else end = position;

        RefreshHighlights();
        SelectionChanged?.Invoke();
        if (GetSelectionSize() is not { } size)
        {
            return TextCommandResult.Success($"{(isStart ? "start" : "end")} marked at {position}.");
        }

        return TextCommandResult.Success($"Selection: {size.X} × {size.Y} × {size.Z} blocks.");
    }

    private void RefreshHighlights()
    {
        // The highlight renderer expects the far corner at the outer edge of the last block.
        api.World.HighlightBlocks(api.World.Player, HighlightSlot,
            TryGetBounds(out BlockPos min, out BlockPos max) ? [min, max.Copy().Add(1, 1, 1)] : [],
            [ColorUtil.ToRgba(50, 75, 205, 255)], EnumHighlightBlocksMode.Absolute, EnumHighlightShape.Cube);
        HighlightCorner(HighlightSlot + 1, start, ColorUtil.ToRgba(175, 65, 65, 255));
        HighlightCorner(HighlightSlot + 2, end, ColorUtil.ToRgba(175, 255, 145, 55));
    }

    private void HighlightCorner(int slot, BlockPos? position, int color)
    {
        api.World.HighlightBlocks(api.World.Player, slot,
            position == null ? [] : [position, position.Copy().Add(1, 1, 1)], [color],
            EnumHighlightBlocksMode.Absolute, EnumHighlightShape.Cube);
    }

    public Vec3i? GetSelectionSize()
    {
        return TryGetBounds(out BlockPos min, out BlockPos max)
            ? new Vec3i(max.X - min.X + 1, max.Y - min.Y + 1, max.Z - min.Z + 1)
            : null;
    }

    private bool TryGetBounds(out BlockPos min, out BlockPos max)
    {
        min = max = null!;
        if (start == null || end == null)
        {
            return false;
        }

        min = new BlockPos(Math.Min(start.X, end.X), Math.Min(start.Y, end.Y), Math.Min(start.Z, end.Z), start.dimension);
        max = new BlockPos(Math.Max(start.X, end.X), Math.Max(start.Y, end.Y), Math.Max(start.Z, end.Z), start.dimension);
        return true;
    }

    public TextCommandResult Clear()
    {
        Reset();
        RefreshHighlights();
        SelectionChanged?.Invoke();
        return TextCommandResult.Success("Marks cleared.");
    }

    private TextCommandResult Save(string name)
    {
        EntityExports entityExports = EntityExports.None;
        while (name.Length > 0)
        {
            int separator = name.LastIndexOfAny([' ', '\t']);
            EntityExports option = name[(separator + 1)..].ToLowerInvariant() switch
            {
                "--armor-stands" => EntityExports.ArmorStands,
                "--straw-dummies" => EntityExports.StrawDummies,
                "--rafts" => EntityExports.Rafts,
                "--sailboats" => EntityExports.Sailboats,
                "--boat-construction" => EntityExports.BoatConstruction,
                _ => EntityExports.None
            };
            if (option == EntityExports.None) break;

            entityExports |= option;
            name = name[..(separator + 1)].TrimEnd();
        }

        return Save(name, entityExports);
    }

    public TextCommandResult Save(string name, EntityExports entityExports)
    {
        if (!TryGetBounds(out BlockPos min, out BlockPos max))
        {
            return TextCommandResult.Error(Lang.Get("carboncopyreborn:missing-corners"));
        }

        if (min.dimension != api.World.Player.Entity.Pos.Dimension)
        {
            return TextCommandResult.Error(Lang.Get("carboncopyreborn:save-dimension"));
        }

        if (max.X - min.X >= MaxSchematicSide || max.Y - min.Y >= MaxSchematicSide
            || max.Z - min.Z >= MaxSchematicSide)
        {
            return TextCommandResult.Error(Lang.Get("carboncopyreborn:max-side", MaxSchematicSide));
        }

        name = name.Trim();
        name = name.Length == 0 ? $"export_{DateTime.UtcNow:yyyyMMdd_HHmmss_fff}" : name;
        if (name.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
        {
            name = name[..^5];
        }

        if (!IsFileName(name))
        {
            return TextCommandResult.Error(Lang.Get("carboncopyreborn:invalid-name"));
        }

        IBlockAccessor blocks = api.World.BlockAccessor;
        int chunkSize = GlobalConstants.ChunkSize;
        BlockPos chunkPos = new(min.dimension);
        for (int x = ChunkIndex(min.X, chunkSize); x <= ChunkIndex(max.X, chunkSize); x++)
        for (int y = ChunkIndex(min.Y, chunkSize); y <= ChunkIndex(max.Y, chunkSize); y++)
        for (int z = ChunkIndex(min.Z, chunkSize); z <= ChunkIndex(max.Z, chunkSize); z++)
        {
            chunkPos.Set(x * chunkSize, y * chunkSize, z * chunkSize);
            if (blocks.GetChunkAtBlockPos(chunkPos) == null)
            {
                return TextCommandResult.Error(Lang.Get("carboncopyreborn:unloaded"));
            }
        }

        string path;
        int entityCount = 0;
        int skippedRafts = 0;
        int skippedSailboats = 0;
        int skippedConstruction = 0;
        try
        {
            path = Path.Combine(api.GetOrCreateDataPath("Exports"), name + ".json");
            BlockSchematic schematic = CaptureBlocks(blocks, min, max);
            if (schematic.BlocksUnpacked.Count == 0)
            {
                return TextCommandResult.Error(Lang.Get("carboncopyreborn:empty"));
            }

            if (!schematic.Pack(api.World, min))
            {
                return TextCommandResult.Error(Lang.Get("carboncopyreborn:pack-failed"));
            }

            if (entityExports != EntityExports.None)
            {
                (skippedRafts, skippedSailboats, skippedConstruction) = CaptureEntities(schematic, min, max, entityExports);
                entityCount = schematic.Entities.Count;
            }

            // Write beside the destination so a failed export cannot replace an existing schematic.
            string temporary = Path.Combine(Path.GetDirectoryName(path)!, $".carboncopy-{Guid.NewGuid():N}.json");
            try
            {
                string? error = schematic.Save(temporary);
                if (error != null)
                {
                    return TextCommandResult.Error(error);
                }

                File.Move(temporary, path, overwrite: true);
            }
            finally
            {
                File.Delete(temporary);
            }
        }
        catch (Exception ex)
        {
            api.Logger.Error(ex);
            return TextCommandResult.Error(Lang.Get("carboncopyreborn:save-failed", ex.Message));
        }

        Clear();
        string summary = Lang.Get("carboncopyreborn:save-path", path);
        if (entityExports != EntityExports.None)
            summary += " " + Lang.Get("carboncopyreborn:entity-count", entityCount);
        if (skippedRafts != 0)
            summary += " " + Lang.Get("carboncopyreborn:skipped-rafts", skippedRafts);
        if (skippedSailboats != 0)
            summary += " " + Lang.Get("carboncopyreborn:skipped-sailboats", skippedSailboats);
        if (skippedConstruction != 0)
            summary += " " + Lang.Get("carboncopyreborn:skipped-construction", skippedConstruction);
        return TextCommandResult.Success(summary);
    }

    private static int ChunkIndex(int coordinate, int chunkSize) =>
        (int)Math.Floor((double)coordinate / chunkSize);

    private static BlockSchematic CaptureBlocks(IBlockAccessor blocks, BlockPos min, BlockPos max)
    {
        // AddArea also runs collectible-mapping hooks on standalone entities.
        // Capture the block layers directly and let BlockSchematic pack the result.
        BlockSchematic schematic = new() { OriginalPos = min.Copy() };
        BlockPos position = new(min.dimension);
        using FastMemoryStream buffer = new();
        for (int x = min.X; x <= max.X; x++)
        for (int y = min.Y; y <= max.Y; y++)
        for (int z = min.Z; z <= max.Z; z++)
        {
            position.Set(x, y, z);
            int solid = blocks.GetBlock(position, BlockLayersAccess.Solid).BlockId;
            int fluid = blocks.GetBlock(position, BlockLayersAccess.Fluid).BlockId;
            if (solid == 0 && fluid == 0)
            {
                continue;
            }

            // Packed coordinates are relative to the selection, with no dimension in the keys.
            BlockPos key = new(x, y, z, 0);
            schematic.BlocksUnpacked[key] = solid == fluid ? 0 : solid;
            schematic.FluidsLayerUnpacked[key] = fluid;
            if (blocks.GetBlockEntity(position) is BlockEntity entity)
            {
                schematic.BlockEntitiesUnpacked[key] = schematic.EncodeBlockEntityData(entity, buffer);
                entity.OnStoreCollectibleMappings(schematic.BlockCodes, schematic.ItemCodes);
            }

            if (blocks.GetSubDecors(position) is { } decors)
            {
                schematic.DecorsUnpacked[key] = decors;
            }
        }

        return schematic;
    }

    private (int SkippedRafts, int SkippedSailboats, int SkippedConstruction) CaptureEntities(
        BlockSchematic schematic, BlockPos min, BlockPos max, EntityExports options)
    {
        BlockPos upper = max.Copy().Add(1, 1, 1);
        BlockPos origin = min.Copy().Add(schematic.PackedOffset.X, schematic.PackedOffset.Y, schematic.PackedOffset.Z);
        using FastMemoryStream buffer = new();
        using BinaryWriter writer = new(buffer);
        int skippedRafts = 0;
        int skippedSailboats = 0;
        int skippedConstruction = 0;
        foreach (Entity entity in api.World.LoadedEntities.Values)
        {
            var pos = entity.Pos;
            if (!entity.Alive || entity.Code?.Domain != "game"
                || pos.Dimension != min.dimension || pos.X < min.X || pos.X >= upper.X
                || pos.Y < min.Y || pos.Y >= upper.Y || pos.Z < min.Z || pos.Z >= upper.Z)
            {
                continue;
            }

            Type type = entity.GetType();
            Entity snapshot;
            if (options.HasFlag(EntityExports.ArmorStands) && type == typeof(EntityArmorStand)
                && entity.Code.Path is "armorstand" or "armorstand-aged")
            {
                snapshot = new EntityArmorStand();
                snapshot.WatchedAttributes.SetInt("curPose", entity.WatchedAttributes.GetInt("curPose"));
                CopyWearables(entity, snapshot, schematic);
            }
            else if (options.HasFlag(EntityExports.StrawDummies) && type == typeof(EntityStrawDummy)
                && entity.Code.Path == "strawdummy")
            {
                snapshot = new EntityStrawDummy();
            }
            else if (options.HasFlag(EntityExports.Rafts) && type == typeof(EntityBoat)
                && entity.Code.Path.StartsWith("boat-raft-", StringComparison.Ordinal))
            {
                if (!IsEmptyRaft(entity))
                {
                    skippedRafts++;
                    continue;
                }

                snapshot = new EntityBoat();
            }
            else if (options.HasFlag(EntityExports.Sailboats) && type == typeof(EntityBoat)
                && entity.Code.Path.StartsWith("boat-sailed-", StringComparison.Ordinal))
            {
                if (!IsUnoccupiedBoat(entity))
                {
                    skippedSailboats++;
                    continue;
                }

                snapshot = new EntityBoat();
                snapshot.WatchedAttributes.SetInt("sailPosition", entity.WatchedAttributes.GetInt("sailPosition"));
                CopyWearables(entity, snapshot, schematic);
            }
            else if (options.HasFlag(EntityExports.BoatConstruction) && type == typeof(EntityBoatConstruction)
                && entity.Code.Path.StartsWith("boatconstruction-sailed-", StringComparison.Ordinal))
            {
                int stage = entity.WatchedAttributes.GetInt("currentStage");
                string? wood = entity.WatchedAttributes.GetTreeAttribute("wildcards")?.GetString("wood");
                if (entity.AnimManager.IsAnimationActive("launch") || stage < 0
                    || (stage > 0 && string.IsNullOrEmpty(wood)))
                {
                    skippedConstruction++;
                    continue;
                }

                snapshot = new BoatConstructionSnapshot(stage, wood);
            }
            else
            {
                continue;
            }

            snapshot.Code = entity.Code.Clone();
            snapshot.Pos.SetFrom(pos);
            snapshot.Pos.Motion.Set(0, 0, 0);
            snapshot.PositionBeforeFalling.Set(pos.X, pos.Y, pos.Z);
            string className = api.World.ClassRegistry.GetEntityClassName(type)
                ?? throw new InvalidDataException($"The entity class for {entity.Code} is unavailable.");
            snapshot.WillExport(origin);
            buffer.Reset();
            writer.Write(className);
            snapshot.ToBytes(writer, forClient: false);
            schematic.Entities.Add(Ascii85.Encode(buffer.ToArray()));
        }

        return (skippedRafts, skippedSailboats, skippedConstruction);
    }

    // The vanilla serializer writes the controller state back to WatchedAttributes.
    // This copy is serialized under the source entity's registered vanilla class.
    private sealed class BoatConstructionSnapshot : EntityBoatConstruction
    {
        public BoatConstructionSnapshot(int stage, string? wood)
        {
            rcc.CurrentCompletedStage = stage;
            if (!string.IsNullOrEmpty(wood))
            {
                rcc.StoredWildCards["wood"] = wood;
            }
        }
    }

    private static bool IsEmptyRaft(Entity raft)
    {
        var cargo = raft.GetBehavior<EntityBehaviorRideableAccessories>()?.Inventory;
        return cargo?.Empty == true && IsUnoccupiedBoat(raft);
    }

    private static bool IsUnoccupiedBoat(Entity boat)
    {
        var seats = boat.GetBehavior<EntityBehaviorSeatable>();
        var seatData = boat.WatchedAttributes.GetTreeAttribute("seatdata");
        // A passenger ID can be synchronized before the corresponding entity is loaded.
        return seats?.Seats != null && !seats.AnyMounted()
            && (seatData == null || !seatData.Any(entry => entry.Value is ITreeAttribute seat
                && seat.GetLong("passenger") != 0));
    }

    private void CopyWearables(Entity source, Entity snapshot, BlockSchematic schematic)
    {
        if (source.WatchedAttributes.GetTreeAttribute("wearablesInv") is { } inventory)
        {
            var inventoryCopy = inventory.Clone();
            StoreStackMappings(inventoryCopy, schematic, source.Code.ToString());
            snapshot.WatchedAttributes.SetAttribute("wearablesInv", inventoryCopy);
        }
    }

    private void StoreStackMappings(ITreeAttribute tree, BlockSchematic schematic, string entityCode)
    {
        foreach (var entry in tree)
        {
            if (entry.Value is ITreeAttribute child)
            {
                StoreStackMappings(child, schematic, entityCode);
            }
            else if (entry.Value is ItemstackAttribute { value: { } stack })
            {
                if (!stack.ResolveBlockOrItem(api.World) || stack.Collectible.Code == null)
                {
                    throw new InvalidDataException($"Could not resolve an item in {entityCode} at slot {entry.Key}.");
                }

                // Vanilla maps direct nested stacks. Descend into their attributes as well
                // so cargo containers nested inside other stacks also get ID mappings.
                StoreStackMappings(stack.Attributes, schematic, entityCode);
                stack.Collectible.OnStoreCollectibleMappings(api.World, new DummySlot(stack),
                    schematic.BlockCodes, schematic.ItemCodes);
            }
        }
    }

    private TextCommandResult Dump(string argument)
    {
        string[] words = argument.Split([' ', '\t'], StringSplitOptions.RemoveEmptyEntries);
        string kind = words.Length == 0 ? "blocks" : words[0].ToLowerInvariant();
        string? domain = words.Length == 2 ? words[1] : null;
        if (words.Length > 2 || kind is not ("items" or "blocks") || (domain != null && !IsFileName(domain)))
        {
            return TextCommandResult.Error("Usage: .export dump blocks|items [domain].");
        }

        try
        {
            string version = GameVersion.ShortGameVersion;
            string suffix = domain == null ? "" : $"_[{domain}]";
            string path = Path.Combine(api.GetOrCreateDataPath("Exports"), $"vs_{kind[..^1]}_list_export_{version}{suffix}.tsv");
            using StreamWriter writer = new(path);
            if (kind == "blocks")
            {
                writer.WriteLine("MC Block Name\tVS Block Name\tVS ID#\tDomain\tMaterial");
                foreach (Block block in api.World.Blocks.Where(block => IncludeInDump(block, domain)))
                {
                    writer.WriteLine($"____\t{block.Code.Path}\t{block.BlockId}\t{block.Code.Domain}\t{block.BlockMaterial}");
                }
            }
            else
            {
                writer.WriteLine("MC Item Name\tVS Item Name\tVS ID#\tDomain\tStorage Flags\tMax Stack Size\tC.I. Tabs");
                foreach (Item item in api.World.Items.Where(item => IncludeInDump(item, domain)))
                {
                    string tabs = item.CreativeInventoryTabs == null ? " " : string.Join(",", item.CreativeInventoryTabs);
                    writer.WriteLine($"____\t{item.Code.Path}\t{item.ItemId}\t{item.Code.Domain}\t{item.StorageFlags}\t{item.MaxStackSize}\t{tabs}");
                }
            }

            return TextCommandResult.Success($"List saved to {path}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            return TextCommandResult.Error($"Could not save the list: {ex.Message}");
        }
    }

    private static bool IncludeInDump(CollectibleObject collectible, string? domain)
    {
        return collectible.Code is { } code && collectible.Id != 0 && !collectible.IsMissing && code.Path != "unknown"
            && (domain == null || code.Domain.Equals(domain, StringComparison.OrdinalIgnoreCase));
    }

    private static bool IsFileName(string name)
    {
        return name.Length > 0 && name[^1] is not ('.' or ' ')
            && name.IndexOfAny(Path.GetInvalidFileNameChars()) < 0
            && name.IndexOfAny(['/', '\\', ':']) < 0;
    }
}
