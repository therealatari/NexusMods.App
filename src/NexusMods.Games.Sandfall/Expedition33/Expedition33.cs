using System.Collections.Immutable;
using DynamicData.Kernel;
using Microsoft.Extensions.DependencyInjection;
using NexusMods.Abstractions.Diagnostics.Emitters;
using NexusMods.Abstractions.Games;
using NexusMods.Abstractions.Library.Installers;
using NexusMods.Abstractions.Loadouts.Synchronizers;
using NexusMods.Games.Generic.Installers;
using NexusMods.Paths;
using NexusMods.Paths.Utilities;
using NexusMods.Sdk.Games;
using NexusMods.Sdk.IO;

namespace NexusMods.Games.Sandfall.Expedition33;

public class Expedition33 : IGame, IGameData<Expedition33>
{
    public static GameId GameId { get; } = GameId.From("Sandfall.Expedition33");
    public static string DisplayName => "Clair Obscur: Expedition 33";
    public static Optional<Sdk.NexusModsApi.NexusModsGameId> NexusModsGameId => Sdk.NexusModsApi.NexusModsGameId.From(7635);

    public StoreIdentifiers StoreIdentifiers { get; } = new(GameId)
    {
        SteamAppIds = [1903340u],
    };

    public IStreamFactory IconImage { get; } = new EmbeddedResourceStreamFactory<Expedition33>("NexusMods.Games.Sandfall.Resources.Expedition33.thumbnail.webp");
    public IStreamFactory TileImage { get; } = new EmbeddedResourceStreamFactory<Expedition33>("NexusMods.Games.Sandfall.Resources.Expedition33.tile.webp");

    private readonly Lazy<ILoadoutSynchronizer> _synchronizer;
    public ILoadoutSynchronizer Synchronizer => _synchronizer.Value;
    public ILibraryItemInstaller[] LibraryItemInstallers { get; }
    private readonly Lazy<ISortOrderManager> _sortOrderManager;
    public ISortOrderManager SortOrderManager => _sortOrderManager.Value;
    public IDiagnosticEmitter[] DiagnosticEmitters { get; } = [];

    public Expedition33(IServiceProvider provider)
    {
        _synchronizer = new Lazy<ILoadoutSynchronizer>(() => new Expedition33Synchronizer(provider));
        _sortOrderManager = new Lazy<ISortOrderManager>(() =>
        {
            var sortOrderManager = provider.GetRequiredService<SortOrderManager>();
            sortOrderManager.RegisterSortOrderVarieties([], this);
            return sortOrderManager;
        });

        LibraryItemInstallers =
        [
            new GenericPatternMatchInstaller(provider)
            {
                InstallFolderTargets =
                [
                    // Pak mods → Sandfall/Content/Paks/~mods/
                    new InstallFolderTarget
                    {
                        DestinationGamePath = new GamePath(Expedition33Constants.ModsLocationId, ""),
                        KnownValidFileExtensions = [Expedition33Constants.PakFileExtension],
                        FileExtensionsToDiscard =
                        [
                            KnownExtensions.Txt, KnownExtensions.Md, KnownExtensions.Pdf, KnownExtensions.Png,
                            KnownExtensions.Json, new Extension(".lnk"),
                        ],
                    },

                    // ASI plugin / DLL-proxy mods (e.g. ClairObscurFix) → Sandfall/Binaries/Win64/
                    // Archive typically has a proxy DLL at root + a `scripts/` folder with .asi files.
                    new InstallFolderTarget
                    {
                        DestinationGamePath = new GamePath(LocationId.Game, "Sandfall/Binaries/Win64"),
                        KnownValidFileExtensions = [new Extension(".asi"), new Extension(".dll")],
                        Names = ["scripts"],
                        FileExtensionsToDiscard =
                        [
                            KnownExtensions.Txt, KnownExtensions.Md, KnownExtensions.Pdf, KnownExtensions.Png,
                            new Extension(".lnk"),
                        ],
                    },
                ],
            },
        ];
    }

    public ImmutableDictionary<LocationId, AbsolutePath> GetLocations(IFileSystem fileSystem, GameLocatorResult gameLocatorResult)
    {
        return new Dictionary<LocationId, AbsolutePath>()
        {
            { LocationId.Game, gameLocatorResult.Path },
            { Expedition33Constants.ModsLocationId, gameLocatorResult.Path.Combine("Sandfall/Content/Paks/~mods") },
        }.ToImmutableDictionary();
    }

    public GamePath GetPrimaryFile(GameInstallation installation)
    {
        return new GamePath(LocationId.Game, "Expedition33_Steam.exe");
    }

    // NOTE: GetLocalVersion is intentionally not overridden. The default
    // implementation reads PE VERSION_INFO from the primary exe, but both
    // Expedition33_Steam.exe and SandFall-Win64-Shipping.exe ship with
    // completely empty version-info blocks (every field is null). The only
    // meaningful version on disk is Steam's appmanifest `buildid` (an opaque
    // 8-digit integer, not a semver). Once Nexus seeds FileHashes data for
    // this game, vanity versions come through the normal pipeline.
}
