using Vintagestory.API.Client;
using Vintagestory.API.Common;

namespace CarbonCopy;

public sealed class CarbonCopyMod : ModSystem
{
    private ICoreClientAPI? client;
    private CarbonCopyCommand? command;

    public override bool ShouldLoad(EnumAppSide forSide) => forSide == EnumAppSide.Client;

    public override void StartClientSide(ICoreClientAPI api)
    {
        client = api;
        command = new CarbonCopyCommand(api);
        api.ChatCommands.Create("export")
            .WithDescription("Mark a region and save it locally as a WorldEdit schematic.")
            .WithArgs(api.ChatCommands.Parsers.OptionalAll("mark, clear, save or dump"))
            .HandleWith(command.Execute);
        api.Event.LeaveWorld += command.Reset;
    }

    public override void Dispose()
    {
        if (client != null && command != null)
        {
            client.Event.LeaveWorld -= command.Reset;
        }

        base.Dispose();
    }
}
