using FMOD;
using GHPC.Audio;
using GHPC.Camera;
using GHPC.Mission;
using GHPC.Player;
using GHPC.State;
using GHPC.Vehicle;
using MelonLoader;
using ModUtil;
using System.Collections;
using System.Linq;
using UnityEngine;
using ZATACR;
using ZATACR.Countries;

[assembly: MelonInfo(typeof(Mod), "Ziron's ATAC Rewrite [EARLY INFDEV - PROOF OF CONCEPT BUILD!]", "0.1.0", "ZironTheDerg")]
[assembly: MelonGame("Radian Simulations LLC", "GHPC")]

namespace ZATACR
{
    public class Mod : MelonMod
    {
        private static ModuleManager module_manager;
        internal static Vehicle[] vics;
        internal static MelonPreferences_Category cfg;

        private GameObject game_manager;
        internal static AudioSettingsManager audio_settings_manager;
        internal static PlayerInput player_manager;
        internal static CameraManager camera_manager;

        private int valid_scene_count = 0;
        internal static FMOD.ChannelGroup audio_channel_group;


        public IEnumerator OnPlayerReady(GameState _)
        {
            game_manager = GameObject.Find("_APP_GHPC_");
            audio_settings_manager = game_manager.GetComponent<AudioSettingsManager>();
            player_manager = game_manager.GetComponent<PlayerInput>();
            camera_manager = game_manager.GetComponent<CameraManager>();
            vics = GameObject.FindObjectsByType<Vehicle>(FindObjectsSortMode.None);

            module_manager.LoadAllDynamicAssets();

            yield break;
        }

        public override void OnInitializeMelon()
        {
            module_manager = new ModuleManager("ZATACR");
            cfg = MelonPreferences.CreateCategory("Zirons ATAC Rewrite");
            USA.Config(cfg);
            NVA.Config(cfg);
            USSR.Config(cfg);
            GDR.Config(cfg);
            ModdedVics.Config(cfg);

            MelonPreferences.Save();

            var cor_system = FMODUnity.RuntimeManager.CoreSystem;

            cor_system.createChannelGroup("master", out audio_channel_group);
            audio_channel_group.setVolumeRamp(true);
            audio_channel_group.setMode(MODE._3D_WORLDRELATIVE);

            module_manager.Add("USA", new USA());
            module_manager.Add("NVA", new NVA());
            module_manager.Add("USSR", new USSR());
            module_manager.Add("GDR", new GDR());
            module_manager.Add("Modded", new ModdedVics());

        }
        private bool applyStarted;

        public override void OnSceneWasLoaded(int buildIndex, string sceneName)
        {
            if (applyStarted)
                return;

            applyStarted = true;
            MelonCoroutines.Start(ApplyTheaterMetadata());
        }

            private IEnumerator ApplyTheaterMetadata()
        {
            TheaterMetaScriptable theaterMeta = null;

            while (theaterMeta == null || theaterMeta.AllTheaters == null || theaterMeta.AllTheaters.Length == 0)
            {
                theaterMeta = Resources.FindObjectsOfTypeAll<TheaterMetaScriptable>().FirstOrDefault();

                if (theaterMeta == null || theaterMeta.AllTheaters == null || theaterMeta.AllTheaters.Length == 0)
                {
                    yield return null;
                }
            }

            USA.Apply(theaterMeta);
            NVA.Apply(theaterMeta);
            USSR.Apply(theaterMeta);
            GDR.Apply(theaterMeta);
            ModdedVics.Apply(theaterMeta);

            MelonPreferences.Save();

            MelonLogger.Msg("[ZATACR] Applied campaign vehicle spawn settings.");

            module_manager.LoadAllDynamicAssets();
            StateController.RunOrDefer(GameState.PlayerReady, new GameStateEventHandler(OnPlayerReady), GameStatePriority.Highest);
        }
    }
}
