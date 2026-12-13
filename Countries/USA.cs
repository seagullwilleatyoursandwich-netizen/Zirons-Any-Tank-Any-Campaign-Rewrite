using GHPC.Mission;
using MelonLoader;
using ModUtil;
using ZATACR;

namespace ZATACR.Countries
{
    public class USA : Module
    {
        private static MelonPreferences_Entry<string> usaHeader;

        internal static void Config(MelonPreferences_Category cfg)
        {
            usaHeader = cfg.CreateEntry("===== USA VEHICLES =====", "");
            usaHeader.Comment = VehicleSpawnHelp.HowToComment;
        }

        internal static void Apply(TheaterMetaScriptable theaterMeta)
        {
            VehicleSpawnHelp.RegisterAndApply(Mod.cfg, theaterMeta, VehicleSpawnHelp.CampaignFaction.Usa);
        }
    }
}