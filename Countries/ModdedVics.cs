using GHPC.Mission;
using MelonLoader;
using ModUtil;
using ZATACR;

namespace ZATACR.Countries
{
    // Optional spawn tuning for standalone vehicles that have campaign entries added by other mods (FEP and etc.).
    internal class ModdedVics : Module
    {
        private static MelonPreferences_Entry<string> moddedHeader;

        private static readonly string[] KnownModVehicleKeys =
        {
            "LEO2K",
            "LEO2A4",
            "LEO2A4_86",
            "LEO2A4_140",
            "T64AV",
            "T64BV",
            "T64BV_1988",
            "T64BV1",
            "T64BV1_1988",
            "M60A1RISEP_ERA",
            "M60A3TTS_ERA",
            "M60A3TTS_1994",
            "T55AMV",
            "T55AMV_1",
            "T62MV",
            "T62MV_1",
        };

        internal static void Config(MelonPreferences_Category cfg)
        {
            moddedHeader = cfg.CreateEntry("===== MODDED VEHICLES =====", "");
            moddedHeader.Comment = VehicleSpawnHelp.HowToComment + " Entries appear here when a matching mod vehicle is present in the campaign roster.";
        }

        internal static void Apply(TheaterMetaScriptable theaterMeta)
        {
            VehicleSpawnHelp.RegisterAndApplyModVehicles(Mod.cfg, theaterMeta, KnownModVehicleKeys);
        }
    }
}