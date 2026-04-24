using NexusMods.Sdk.Settings;

namespace NexusMods.Games.Sandfall.Expedition33;

public class Expedition33Settings : ISettings
{
    public bool DoFullGameBackup { get; set; } = false;

    public static ISettingsBuilder Configure(ISettingsBuilder settingsBuilder)
    {
        return settingsBuilder.ConfigureProperty(
            x => x.DoFullGameBackup,
            new PropertyOptions<Expedition33Settings, bool>
            {
                Section = Sections.Experimental,
                DisplayName = "Full game backup: Clair Obscur: Expedition 33",
                DescriptionFactory = _ => "Backup all game folders, this will greatly increase disk space usage. Should only be changed before managing the game.",
            },
            new BooleanContainerOptions()
        );
    }
}
