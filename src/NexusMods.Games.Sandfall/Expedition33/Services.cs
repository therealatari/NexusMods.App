using Microsoft.Extensions.DependencyInjection;
using NexusMods.Abstractions.Games;
using NexusMods.Abstractions.Loadouts;
using NexusMods.Sdk.Settings;

namespace NexusMods.Games.Sandfall.Expedition33;

public static class Services
{
    public static IServiceCollection AddExpedition33(this IServiceCollection services)
    {
        return services
            .AddGame<Expedition33>()
            .AddSingleton<ITool, Expedition33RunGameTool>()
            .AddSettings<Expedition33Settings>();
    }
}
