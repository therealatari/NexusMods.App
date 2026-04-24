using Microsoft.Extensions.DependencyInjection;
using NexusMods.Abstractions.Loadouts.Synchronizers;
using NexusMods.Sdk.Games;
using NexusMods.Sdk.Settings;

namespace NexusMods.Games.Sandfall.Expedition33;

public class Expedition33Synchronizer : ALoadoutSynchronizer
{
    private static readonly GamePath GameFolder = new(LocationId.Game, "");

    private readonly Expedition33Settings _settings;

    public Expedition33Synchronizer(IServiceProvider provider) : base(provider)
    {
        var settingsManager = provider.GetRequiredService<ISettingsManager>();
        _settings = settingsManager.Get<Expedition33Settings>();
    }

    public override bool IsIgnoredBackupPath(GamePath path)
    {
        if (_settings.DoFullGameBackup) return false;
        if (path.LocationId != LocationId.Game) return false;
        return path.Path.InFolder(GameFolder.Path);
    }
}
