using Discord;
using Discord.Commands;
using System.IO;
using System.Threading.Tasks;
using shiro_csharp.Services;
using System.ComponentModel;

namespace shiro_csharp.Modules;

// Modules must be public and inherit from an IModuleBase
public class CalculationModule : ModuleBase<SocketCommandContext>
{
    [Name("res")]
    [Command("res")]
    [Summary(":shield: Calculates how much upgrades you need to max your resistances. For Ultimate pieces and better.")]
    [Usage("{prefix}res <res> <res> <res> [res] | <hero stat> <levels> [second hero stat]")]
    [Example("{prefix}res\n{prefix}help res")]
    public async Task CalculateResistancesAsync([Remainder] string query = "Null")
    {
        string result = $"Could not calculate result.\nUse {Program.prefix}help res ";
        if(query == "Null")
        {
            result = $"You did not pass any arguments, please consult `{Program.prefix}help res.`";
        }
        await ReplyAsync(result);
    }
}