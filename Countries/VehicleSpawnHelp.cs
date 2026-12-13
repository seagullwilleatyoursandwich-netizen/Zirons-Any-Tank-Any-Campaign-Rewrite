using GHPC;
using GHPC.Mission;
using MelonLoader;
using System;
using System.Collections.Generic;

namespace ZATACR.Countries
{
    internal static class VehicleSpawnHelp
    {
        internal const string PrevalenceSuffix = " Prevalence";
        internal const string MissionUnlockSuffix = " BlockUntilMissionsCompleted";

        // MelonPreferences stores .Comment as a TOML inline comment — must be one line (no \n).
        internal const string HowToComment =
            @"!HOW TO CONTROL VEHICLE SPAWNS!: 1. PREVALENCE = HOW OFTEN A VEHICLE IS PICKED. "
            + @"This is the main setting to change if you want more or fewer of a particular tank. "
            + @"Higher value = more likely to appear. Lower value = less likely to appear. "
            + @"0 = gives the vehicle no selection weight, effectively disabling it from normal spawn selection. "
            + @"This is NOT a percentage chance, and it does not guarantee a specific number of tanks per mission. "
            + @"EXAMPLE: Want more M60A3 TTS tanks? Increase their Prevalence. Want fewer? Decrease it. Want them to stop appearing? Set it to 0. "
            + @"A higher value makes a tank more likely to be picked, but does not guarantee that it will spawn. "
            + @"2. BLOCKUNTILMISSIONSCOMPLETED = WHEN A VEHICLE BECOMES AVAILABLE. "
            + @"Self explanatory, blocks a vehicle from spawning until this many missions has been completed. "
            + @"0 = can appear from the beginning of the campaign. 3 = cannot be selected until 3 campaign missions have been completed. "
            + @"IMPORTANT: These settings do different jobs. Prevalence affects how likely a vehicle is to be selected; "
            + @"BlockUntilMissionsCompleted controls when it becomes eligible. "
            + @"Actual spawns still depend on the mission, available vehicles and other campaign conditions. "
            + @"FOR MOST USERS: Change Prevalence to control how common your favourite tanks are. "
            + @"Leave the mission unlock setting at 0 unless you want the vehicle to appear later in the campaign.";

        private static readonly HashSet<string> RegisteredKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        private static readonly Dictionary<string, MelonPreferences_Entry<float>> PrevalenceByKey =
            new Dictionary<string, MelonPreferences_Entry<float>>(StringComparer.OrdinalIgnoreCase);

        private static readonly Dictionary<string, MelonPreferences_Entry<int>> MissionUnlockByKey =
            new Dictionary<string, MelonPreferences_Entry<int>>(StringComparer.OrdinalIgnoreCase);

        internal enum CampaignFaction
        {
            Usa = 0,
            Nva = 1,
            Ussr = 2,
            Gdr = 3,
        }

        internal static bool IsConfigurableGroundVehicle(TheaterUnitMetadata unit)
        {
            if (unit == null || string.IsNullOrEmpty(unit.Key))
                return false;

            if (unit.Type != UnitType.GroundVehicle)
                return false;

            return !IsAtgmLauncherPlatform(unit);
        }

        internal static bool IsAtgmLauncherPlatform(TheaterUnitMetadata unit)
        {
            string key = unit.Key;

            if (key.Equals("HMMWV_TOW", StringComparison.OrdinalIgnoreCase))
                return true;

            if (key.IndexOf("M901", StringComparison.OrdinalIgnoreCase) >= 0)
                return true;

            if (key.StartsWith("STATIC_", StringComparison.OrdinalIgnoreCase))
                return true;

            string friendly = unit.FriendlyName;

            if (!string.IsNullOrEmpty(friendly))
            {
                if (friendly.IndexOf("missile carrier", StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;

                if (friendly.IndexOf("ITV", StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;
            }

            return false;
        }

        internal static TheaterFactionMetadata ResolveFaction(TheaterMetadata theater, CampaignFaction faction)
        {
            if (theater?.Factions == null || theater.Factions.Length == 0)
                return null;

            int index = (int)faction;

            if (index < 0 || index >= theater.Factions.Length)
                return null;

            return theater.Factions[index];
        }

        internal static void RegisterPreferences(
            MelonPreferences_Category cfg,
            TheaterMetaScriptable theaterMeta,
            CampaignFaction faction)
        {
            if (cfg == null || theaterMeta?.AllTheaters == null)
                return;

            foreach (var theater in theaterMeta.AllTheaters)
            {
                var factionMeta = ResolveFaction(theater, faction);

                if (factionMeta?.AllUnits == null)
                    continue;

                foreach (var unit in factionMeta.AllUnits)
                {
                    if (!IsConfigurableGroundVehicle(unit))
                        continue;

                    EnsurePreferenceEntries(cfg, unit);
                }
            }
        }

        internal static void Apply(TheaterMetaScriptable theaterMeta, CampaignFaction faction)
        {
            if (theaterMeta?.AllTheaters == null)
                return;

            foreach (var theater in theaterMeta.AllTheaters)
            {
                var factionMeta = ResolveFaction(theater, faction);

                if (factionMeta?.AllUnits == null)
                    continue;

                foreach (var unit in factionMeta.AllUnits)
                {
                    if (!IsConfigurableGroundVehicle(unit))
                        continue;

                    if (!PrevalenceByKey.TryGetValue(unit.Key, out var prevalence) ||
                        !MissionUnlockByKey.TryGetValue(unit.Key, out var unlock))
                        continue;

                    unit.Prevalence = prevalence.Value;
                    unit.BlockUntilMissionsCompleted = unlock.Value;
                }
            }
        }

        internal static void RegisterAndApply(MelonPreferences_Category cfg, TheaterMetaScriptable theaterMeta, CampaignFaction faction)
        {
            RegisterPreferences(cfg, theaterMeta, faction);
            Apply(theaterMeta, faction);
        }

        internal static void RegisterAndApplyModVehicles(MelonPreferences_Category cfg, TheaterMetaScriptable theaterMeta, IReadOnlyCollection<string> modVehicleKeys)
        {
            if (cfg == null || theaterMeta?.AllTheaters == null || modVehicleKeys == null || modVehicleKeys.Count == 0)
                return;

            var keySet = new HashSet<string>(modVehicleKeys, StringComparer.OrdinalIgnoreCase);

            foreach (var theater in theaterMeta.AllTheaters)
            {
                if (theater?.Factions == null)
                    continue;

                foreach (var factionMeta in theater.Factions)
                {
                    if (factionMeta?.AllUnits == null)
                        continue;

                    foreach (var unit in factionMeta.AllUnits)
                    {
                        if (!IsConfigurableGroundVehicle(unit))
                            continue;

                        if (!keySet.Contains(unit.Key))
                            continue;

                        EnsurePreferenceEntries(cfg, unit);
                    }
                }
            }

            foreach (var theater in theaterMeta.AllTheaters)
            {
                if (theater?.Factions == null)
                    continue;

                foreach (var factionMeta in theater.Factions)
                {
                    if (factionMeta?.AllUnits == null)
                        continue;

                    foreach (var unit in factionMeta.AllUnits)
                    {
                        if (!IsConfigurableGroundVehicle(unit) || !keySet.Contains(unit.Key))
                            continue;

                        if (!PrevalenceByKey.TryGetValue(unit.Key, out var prevalence) ||
                            !MissionUnlockByKey.TryGetValue(unit.Key, out var unlock))
                            continue;

                        unit.Prevalence = prevalence.Value;
                        unit.BlockUntilMissionsCompleted = unlock.Value;
                    }
                }
            }
        }

        private static void EnsurePreferenceEntries(MelonPreferences_Category cfg, TheaterUnitMetadata vanillaUnit)
        {
            if (!RegisteredKeys.Add(vanillaUnit.Key))
                return;

            string prevalenceName = vanillaUnit.Key + PrevalenceSuffix;
            string unlockName = vanillaUnit.Key + MissionUnlockSuffix;

            var prevalenceEntry = cfg.CreateEntry(prevalenceName, vanillaUnit.Prevalence);
            var unlockEntry = cfg.CreateEntry(unlockName, vanillaUnit.BlockUntilMissionsCompleted);

            PrevalenceByKey[vanillaUnit.Key] = prevalenceEntry;
            MissionUnlockByKey[vanillaUnit.Key] = unlockEntry;
        }
    }
}