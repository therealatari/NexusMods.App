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

    // Filter game-folder files out of the sync tree entirely. Nexus's FileHashes DB
    // has no vanilla baseline for Expedition 33 yet, so every game file would
    // otherwise be flagged as "External Changes" on first loadout creation, and
    // the clean-install dialog would demand action on ~146 files for a fresh
    // Steam install. Mod installers add tracked entries directly; they don't
    // depend on the disk scan, so pak mods in Paks/~mods/ and ASI mods installed
    // via the app stay fully managed. Remove this override once a vanity version
    // + hashes land upstream.
    protected override IGamePathFilter GamePathFilter { get; } = GamePathFilters.Create(
        path => path.LocationId == LocationId.Game
    );

    public override bool IsIgnoredBackupPath(GamePath path)
    {
        if (_settings.DoFullGameBackup) return false;
        if (path.LocationId != LocationId.Game) return false;
        return path.Path.InFolder(GameFolder.Path);
    }
}
