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
        var panel = ElementBounds.Fixed(0, 0, 496, 421);
        var composer = capi.Gui.CreateCompo(Hotkey, ElementStdBounds.AutosizedMainDialog
                .WithAlignment(EnumDialogArea.CenterMiddle))
            .AddShadedDialogBG(panel, false, 0, 0.62f)
            .AddDialogTitleBar(T("title"), () => TryClose())
            .BeginChildElements(panel);

        AddCorner(composer, true, 14);
        AddCorner(composer, false, 262);
        composer
            .AddStaticText(T("coordinates"), CairoFont.WhiteSmallText(), ElementBounds.Fixed(14, 183, 468, 21))
            .AddDynamicText("", CairoFont.WhiteSmallText(), ElementBounds.Fixed(14, 207, 316, 42), "size")
            .AddSmallButton(T("reset"), () => Apply(command.Clear()), ElementBounds.Fixed(344, 207, 138, 25))
            .AddStaticText(T("name"), CairoFont.WhiteSmallText(), ElementBounds.Fixed(14, 252, 235, 21))
            .AddTextInput(ElementBounds.Fixed(14, 274, 235, 26), null, CairoFont.WhiteSmallText(), "name")
            .AddSmallButton(T("save"), Save, ElementBounds.Fixed(261, 274, 221, 26));

        SingleComposer = composer
            .AddStaticText(T("export-folder", CarbonCopyCommand.ExportFolder), CairoFont.WhiteSmallText(), ElementBounds.Fixed(14, 310, 468, 20))
            .AddStaticText(T("included-entities"), CairoFont.WhiteSmallText(), ElementBounds.Fixed(14, 333, 468, 35))
            .AddDynamicText("", CairoFont.WhiteSmallText(), ElementBounds.Fixed(14, 370, 468, 47), "message")
            .EndChildElements()
            .Compose();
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

    private bool Save()
    {
        if (invalidCoordinate)
        {
            Message(T("fix-coordinate"));
            return true;
        }

        var result = command.Save(SingleComposer.GetTextInput("name").GetText());
        if (result.Status == EnumCommandStatus.Success)
        {
            capi.ShowChatMessage(result.StatusMessage);
            Message(T("saved"));
            return true;
        }

        return Apply(result);
    }

    private void Message(string text) => SingleComposer.GetDynamicText("message").SetNewText(text);
}
