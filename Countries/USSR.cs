using GHPC.Mission;
using MelonLoader;
using ModUtil;
using ZATACR;

namespace ZATACR.Countries
{
    public class USSR : Module
    {
        private static MelonPreferences_Entry<string> ussrHeader;

        internal static void Config(MelonPreferences_Category cfg)
        {
            ussrHeader = cfg.CreateEntry("===== USSR VEHICLES =====", "");
            ussrHeader.Comment = VehicleSpawnHelp.HowToComment;
        }

        internal static void Apply(TheaterMetaScriptable theaterMeta)
        {
            VehicleSpawnHelp.RegisterAndApply(
                Mod.cfg,
                theaterMeta,
                VehicleSpawnHelp.CampaignFaction.Ussr);
        }
    }
}