using GHPC;
using GHPC.Mission;
using MelonLoader;
using System.Linq;
using System.Reflection;

namespace ZATACR.Countries
{
    public class USA : ModUtil.Module
    {
        private static MelonPreferences_Entry<string> usaHeader;
        private static MelonPreferences_Entry<float> m1ipPrevalence;
        private static MelonPreferences_Entry<int> m1ipMissionUnlock;

        internal static void Config(MelonPreferences_Category cfg)
        {
            // Section header only; this setting does nothing.
            usaHeader = cfg.CreateEntry("===== USA VEHICLES =====", "");
            usaHeader.Comment =
    "!HOW TO CONTROL VEHICLE SPAWNS!: " +

    "1. PREVALENCE = HOW OFTEN A VEHICLE IS PICKED. " +
    "This is the main setting to change if you want more or fewer of a particular tank. " +
    "Higher value = more likely to appear. Lower value = less likely to appear. " +
    "0 = gives the vehicle no selection weight, effectively disabling it from normal spawn selection. " +
    "This is NOT a percentage chance, and it does not guarantee a specific number of tanks per mission. " +

    "EXAMPLE: Want more M60A3 TTS tanks? Increase their Prevalence. " +
    "Want fewer? Decrease it. Want them to stop appearing? Set it to 0. " +
    "A higher value makes a tank more likely to be picked, but does not guarantee that it will spawn. " +

    "2. BLOCKUNTILMISSIONSCOMPLETED = WHEN A VEHICLE BECOMES AVAILABLE. " +
    "0 = can appear from the beginning of the campaign. " +
    "3 = cannot be selected until 3 campaign missions have been completed. " +

    "IMPORTANT: These settings do different jobs. Prevalence affects how likely a vehicle is to be selected; " +
    "BlockUntilMissionsCompleted controls when it becomes eligible. " +
    "Actual spawns still depend on the mission, available vehicles and other campaign conditions. " +

    "FOR MOST USERS: Change Prevalence to control how common your favourite tanks are. " +
    "Leave the mission unlock setting at 0 unless you want the vehicle to appear later in the campaign.";

            m1ipPrevalence = cfg.CreateEntry("M1IP Prevalence", 1.0f);

            m1ipMissionUnlock = cfg.CreateEntry("M1IP BlockUntilMissionsCompleted", 4);
        }

        internal static void Apply(TheaterMetaScriptable theaterMeta)
        {
            if (theaterMeta == null || theaterMeta.AllTheaters == null)
                return;

            foreach (var theater in theaterMeta.AllTheaters)
            {
                if (theater == null || theater.Factions == null)
                    continue;

                foreach (var faction in theater.Factions)
                {
                    if (faction == null || faction.AllUnits == null)
                        continue;

                    var m1ipEntries = faction.AllUnits.Where(x => x != null && x.Key == "M1IP");

                    foreach (var m1ip in m1ipEntries)
                    {
                        m1ip.Prevalence = m1ipPrevalence.Value;
                        m1ip.BlockUntilMissionsCompleted = m1ipMissionUnlock.Value;
                    }
                }
            }
        }
    }
}