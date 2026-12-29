using System;
using System.Globalization;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.MathTools;

namespace CarbonCopy;

internal sealed class CarbonCopyDialog : GuiDialog
{
    public const string Hotkey = "carboncopyreborn-selection";
    private readonly CarbonCopyCommand command;
    private bool refreshing;
    private string? editingField;
    private bool invalidCoordinate;
    private string? pendingOverwrite;
    private ExportOptions options = new();

    public CarbonCopyDialog(ICoreClientAPI api, CarbonCopyCommand command) : base(api)
    {
        this.command = command;
        command.SelectionChanged += RefreshSelection;
    }

    public override string ToggleKeyCombinationCode => Hotkey;
    public override bool UnregisterOnClose => true;

    public override void OnGuiOpened()
    {
        if (SingleComposer == null)
        {
            ComposeDialog();
        }

        RefreshSelection();
    }

    public override void OnKeyDown(KeyEvent args)
    {
        // Check the toggle before a focused text input consumes the keystroke.
        var hotkey = capi.Input.GetHotKeyByCode(Hotkey);
        if (hotkey != null && hotkey.DidPress(args, capi.World, capi.World.Player, allowCharacterControls: true)
            && TryClose())
        {
            args.Handled = true;
            return;
        }

        base.OnKeyDown(args);
    }

    public override void Dispose()
    {
        TryClose();
        command.SelectionChanged -= RefreshSelection;
        base.Dispose();
    }

    private static string T(string key, params object[] args) => Lang.Get("carboncopyreborn:" + key, args);

    private void ComposeDialog()
    {
        var panel = ElementBounds.Fixed(0, 0, 496, 600);
        var composer = capi.Gui.CreateCompo(Hotkey, ElementStdBounds.AutosizedMainDialog
                .WithAlignment(EnumDialogArea.CenterMiddle))
            .AddShadedDialogBG(panel, false, 0, 0.62f)
            .AddDialogTitleBar(T("title"), () => TryClose())
            .BeginChildElements(panel);

        AddCorner(composer, true, 14);
        AddCorner(composer, false, 262);
        composer.AddStaticText(T("move-selection"), CairoFont.WhiteSmallText(), ElementBounds.Fixed(14, 183, 468, 21));
        int moveX = 14;
        foreach (char axis in "xyz")
        {
            foreach (int distance in new[] { -1, 1 })
            {
                char selectedAxis = axis;
                int step = distance;
                composer.AddSmallButton($"{char.ToUpperInvariant(axis)}{(distance < 0 ? "−" : "+")}",
                    () => Apply(command.MoveSelection(selectedAxis, step)), ElementBounds.Fixed(moveX, 205, 72, 25));
                moveX += 78;
            }
        }
        composer
            .AddStaticText(T("coordinates"), CairoFont.WhiteSmallText(), ElementBounds.Fixed(14, 238, 468, 21))
            .AddDynamicText("", CairoFont.WhiteSmallText(), ElementBounds.Fixed(14, 262, 316, 42), "size")
            .AddSmallButton(T("reset"), () => Apply(command.Clear()), ElementBounds.Fixed(344, 262, 138, 25))
            .AddStaticText(T("name"), CairoFont.WhiteSmallText(), ElementBounds.Fixed(14, 307, 235, 21))
            .AddTextInput(ElementBounds.Fixed(14, 329, 235, 26), null, CairoFont.WhiteSmallText(), "name")
            .AddSmallButton(T("save"), Save, ElementBounds.Fixed(261, 329, 221, 26));

        composer
            .AddSmallButton(T("materials"), () => Export(true), ElementBounds.Fixed(14, 362, 235, 26))
            .AddStaticText(T("export-options"), CairoFont.WhiteSmallText(), ElementBounds.Fixed(14, 397, 468, 21));
        AddOption(composer, "exclude-water", 14, 422, value => options = options with { ExcludeWater = value });
        AddOption(composer, "empty-inventories", 262, 422, value => options = options with { EmptyInventories = value });
        AddOption(composer, "exclude-entities", 14, 454, value => options = options with { ExcludeEntities = value });

        SingleComposer = composer
            .AddStaticText(T("export-folder", CarbonCopyCommand.ExportFolder), CairoFont.WhiteSmallText(), ElementBounds.Fixed(14, 493, 468, 20))
            .AddDynamicText("", CairoFont.WhiteSmallText(), ElementBounds.Fixed(14, 520, 468, 70), "message")
            .EndChildElements()
            .Compose();
        SingleComposer.GetSwitch("exclude-water").SetValue(options.ExcludeWater);
        SingleComposer.GetSwitch("empty-inventories").SetValue(options.EmptyInventories);
        SingleComposer.GetSwitch("exclude-entities").SetValue(options.ExcludeEntities);
    }

    private void AddOption(GuiComposer composer, string key, int x, int y, Action<bool> update)
    {
        composer.AddSwitch(value =>
            {
                update(value);
                pendingOverwrite = null;
                Message("");
            }, ElementBounds.Fixed(x, y, 28, 28), key, size: 28, padding: 2)
            .AddStaticText(T(key), CairoFont.WhiteSmallText(), ElementBounds.Fixed(x + 33, y + 3, 195, 25));
    }

    private void AddCorner(GuiComposer composer, bool isStart, int x)
    {
        var heading = CairoFont.WhiteSmallText().WithColor(isStart ? [1, 0.54, 0.54, 1] : [0.48, 0.74, 1, 1]);
        composer
            .AddStaticText(T(isStart ? "start" : "end"), heading, ElementBounds.Fixed(x, 35, 220, 22))
            .AddSmallButton(T("set-here"), () => Apply(command.MarkPlayerPosition(isStart)),
                ElementBounds.Fixed(x, 57, 124, 24))
            .AddDynamicText("", CairoFont.WhiteSmallText(), ElementBounds.Fixed(x + 130, 62, 96, 24), CornerKey(isStart));

        int y = 88;
        foreach (char axis in "xyz")
        {
            string key = FieldKey(isStart, axis);
            composer
                .AddStaticText(char.ToUpperInvariant(axis).ToString(), CairoFont.WhiteSmallText(), ElementBounds.Fixed(x, y + 4, 17, 20))
                .AddTextInput(ElementBounds.Fixed(x + 18, y, 105, 25), text => EditCoordinate(isStart, axis, text),
                    CairoFont.WhiteSmallText(), key)
                .AddSmallButton("−", () => Apply(command.ShiftCorner(isStart, axis, -1)), ElementBounds.Fixed(x + 127, y, 27, 25))
                .AddSmallButton("+", () => Apply(command.ShiftCorner(isStart, axis, 1)), ElementBounds.Fixed(x + 159, y, 27, 25));
            y += 30;
        }
    }

    private static string CornerKey(bool isStart) => isStart ? "start" : "end";
    private static string FieldKey(bool isStart, char axis) => CornerKey(isStart) + axis;

    private void RefreshSelection()
    {
        pendingOverwrite = null;
        if (!IsOpened() || SingleComposer == null)
        {
            return;
        }

        if (editingField == null)
        {
            invalidCoordinate = false;
            Message("");
        }

        var spawn = capi.World.DefaultSpawnPosition.AsBlockPos;
        refreshing = true;
        try
        {
            RefreshCorner(true, spawn);
            RefreshCorner(false, spawn);
        }
        finally
        {
            refreshing = false;
        }

        SingleComposer.GetDynamicText("size").SetNewText(command.GetSelectionSize() is { } size
            ? T("size", size.X, size.Y, size.Z, ((decimal)size.X * size.Y * size.Z).ToString("N0"))
            : T("missing-corners"));
    }

    private void RefreshCorner(bool isStart, BlockPos spawn)
    {
        BlockPos? corner = command.GetCorner(isStart);
        SingleComposer.GetDynamicText(CornerKey(isStart)).SetNewText(T(corner == null ? "unset" : "set"));
        SetCoordinateText(FieldKey(isStart, 'x'), corner?.X - spawn.X);
        SetCoordinateText(FieldKey(isStart, 'y'), corner?.Y);
        SetCoordinateText(FieldKey(isStart, 'z'), corner?.Z - spawn.Z);
    }

    private void SetCoordinateText(string key, int? value)
    {
        if (editingField == key) return;

        var input = SingleComposer.GetTextInput(key);
        string text = value?.ToString(CultureInfo.InvariantCulture) ?? "";
        if (input.GetText() != text)
        {
            input.SetValue(text);
        }
    }

    private void EditCoordinate(bool isStart, char axis, string text)
    {
        if (refreshing) return;

        if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
        {
            invalidCoordinate = true;
            Message(T("invalid-integer"));
            return;
        }

        // Match the vanilla coordinate HUD: X/Z are spawn-relative and Y is absolute.
        BlockPos spawn = capi.World.DefaultSpawnPosition.AsBlockPos;
        BlockPos position = command.GetCorner(isStart) ?? capi.World.Player.Entity.Pos.AsBlockPos;
        if (axis == 'y' && (value < 0 || value >= (position.dimension == 0
                ? capi.World.MapSizeY
                : GlobalConstants.DimensionSizeInChunks * GlobalConstants.ChunkSize)))
        {
            invalidCoordinate = true;
            Message(T("outside-world"));
            return;
        }

        editingField = FieldKey(isStart, axis);
        try
        {
            if (axis == 'x') position.X = checked(value + spawn.X);
            if (axis == 'y') position.Y = value;
            if (axis == 'z') position.Z = checked(value + spawn.Z);
            var result = command.SetCorner(isStart, position);
            invalidCoordinate = result.Status != EnumCommandStatus.Success;
            Message(invalidCoordinate ? result.StatusMessage : "");
        }
        catch (OverflowException)
        {
            invalidCoordinate = true;
            Message(T("outside-world"));
        }
        finally
        {
            editingField = null;
        }
    }

    private bool Apply(TextCommandResult result)
    {
        Message(result.Status == EnumCommandStatus.Success ? "" : result.StatusMessage);
        return true;
    }

    private bool Save() => Export(false);

    private bool Export(bool materials)
    {
        if (invalidCoordinate)
        {
            Message(T("fix-coordinate"));
            return true;
        }

        string name = SingleComposer.GetTextInput("name").GetText();
        string request = (materials ? "materials:" : "schematic:") + name;
        bool overwrite = pendingOverwrite == request;
        var result = materials ? command.SaveMaterials(name, overwrite, options) : command.Save(name, overwrite, options);
        if (result.Status != EnumCommandStatus.Success && result.StatusMessage == T("file-exists"))
        {
            pendingOverwrite = request;
            Message(T("confirm-overwrite"));
            return true;
        }
        pendingOverwrite = null;
        if (result.Status == EnumCommandStatus.Success)
        {
            capi.ShowChatMessage(result.StatusMessage);
            Message(T(materials ? "materials-saved-dialog" : "saved"));
            return true;
        }

        return Apply(result);
    }

    private void Message(string text) => SingleComposer.GetDynamicText("message").SetNewText(text);
}
