using GHPC.Mission;
using MelonLoader;
using ModUtil;
using ZATACR;

namespace ZATACR.Countries
{
    // GDR campaign faction is not in the game yet; wiring is here for when it ships.
    public class GDR : Module
    {
        private static MelonPreferences_Entry<string> gdrHeader;

        internal static void Config(MelonPreferences_Category cfg)
        {
            gdrHeader = cfg.CreateEntry("===== GDR VEHICLES =====", "");
            gdrHeader.Comment = VehicleSpawnHelp.HowToComment +
                " (This faction is not available in the current game build.)";
        }

        internal static void Apply(TheaterMetaScriptable theaterMeta)
        {
            VehicleSpawnHelp.RegisterAndApply(
                Mod.cfg,
                theaterMeta,
                VehicleSpawnHelp.CampaignFaction.Gdr);
        }
    }
}