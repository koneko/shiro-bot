using Discord;
using Discord.Commands;
using shiro_csharp.Services;
using System.ComponentModel;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace shiro_csharp.Modules;

public class GenericModule : ModuleBase<SocketCommandContext>
{

    private readonly CommandService _service;
    public GenericModule(CommandService service)
    {
        _service = service;
    }

    [Name("help")]
    [Command("help")]
    [Summary("Lists all available commands and their descriptions.")]
    [Usage("{prefix}help [optional command]")]
    [Example("{prefix}help\n{prefix}help res")]
    public async Task HelpAsync()
    {
        var embed = new EmbedBuilder()
            .WithColor(new Color(0, 255,0))
            .WithTitle("Commands Helper");
        foreach (var module in _service.Modules)
        {
            foreach (var cmd in module.Commands)
            {
                var result = await cmd.CheckPreconditionsAsync(Context);
                if (result.IsSuccess)
                {
                    embed.AddField(cmd.Name, cmd.Summary ?? "No description found for command.");
                }
            }
        }
        await ReplyAsync(embed: embed.Build());
    }
}