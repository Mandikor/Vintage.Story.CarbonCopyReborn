using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Config;

namespace CarbonCopy;

public sealed class CarbonCopyMod : ModSystem
{
    private ICoreClientAPI? client;
    private CarbonCopyCommand? command;
    private CarbonCopyDialog? dialog;

    public override bool ShouldLoad(EnumAppSide forSide) => forSide == EnumAppSide.Client;

    public override void StartClientSide(ICoreClientAPI api)
    {
        client = api;
        command = new CarbonCopyCommand(api);
        api.ChatCommands.Create("export")
            .WithDescription(Lang.Get("carboncopyreborn:command-description", CarbonCopyCommand.ExportFolder))
            .WithArgs(api.ChatCommands.Parsers.OptionalAll("mark|clear|move|save|materials|dump"))
            .HandleWith(command.Execute);
        api.Input.RegisterHotKey(CarbonCopyDialog.Hotkey, Lang.Get("carboncopyreborn:hotkey"),
            GlKeys.C, HotkeyType.GUIOrOtherControls, ctrlPressed: true, shiftPressed: true);
        api.Input.SetHotKeyHandler(CarbonCopyDialog.Hotkey, ToggleDialog);
        api.Event.LeaveWorld += LeaveWorld;
    }

    private bool ToggleDialog(KeyCombination key)
    {
        if (client?.World?.Player?.Entity == null || command == null)
        {
            return false;
        }

        dialog ??= new CarbonCopyDialog(client, command);
        return dialog.IsOpened() ? dialog.TryClose() : dialog.TryOpen();
    }

    private void LeaveWorld()
    {
        dialog?.Dispose();
        dialog = null;
        command?.Reset();
    }

    public override void Dispose()
    {
        if (client != null && command != null)
        {
            client.Event.LeaveWorld -= LeaveWorld;
            client.Input.SetHotKeyHandler(CarbonCopyDialog.Hotkey, null);
            LeaveWorld();
        }

        base.Dispose();
    }
}
