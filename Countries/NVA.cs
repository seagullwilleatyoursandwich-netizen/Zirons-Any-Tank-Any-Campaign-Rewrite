using GHPC.Mission;
using MelonLoader;
using ModUtil;
using ZATACR;

namespace ZATACR.Countries
{
    public class NVA : Module
    {
        private static MelonPreferences_Entry<string> nvaHeader;

        internal static void Config(MelonPreferences_Category cfg)
        {
            nvaHeader = cfg.CreateEntry("===== NVA VEHICLES =====", "");
            nvaHeader.Comment = VehicleSpawnHelp.HowToComment;
        }

        internal static void Apply(TheaterMetaScriptable theaterMeta)
        {
            VehicleSpawnHelp.RegisterAndApply(
                Mod.cfg,
                theaterMeta,
                VehicleSpawnHelp.CampaignFaction.Nva);
        }
    }
}