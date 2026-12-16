using System;
using System.Collections;
using System.Collections.Generic;
using HarmonyLib;
using Klei;
using ProcGen;
using PeterHan.PLib.Core;
using PeterHan.PLib.Options;
using PeterHan.PLib.UI;
using KMod;

namespace SoloAquaticMod
{
    public class SoloAquaticModEntry : UserMod2
    {
        public static string ModPath;

        public override void OnLoad(Harmony harmony)
        {
            ModPath = mod.ContentPath;
            PUtil.InitLibrary(false);
            SoloPlanetOptions.Reload();
            new POptions().RegisterOptions(this, typeof(SoloPlanetOptions));
            base.OnLoad(harmony);
        }
    }

    [HarmonyPatch(typeof(ColonyDestinationSelectScreen), "LaunchClicked")]
    public static class ColonyDestinationSelectScreen_LaunchClicked_Patch
    {
        public static void Prefix()
        {
            SoloPlanetOptions.Reload();
        }
    }

    [HarmonyPatch(typeof(Db), "Initialize")]
    public static class Db_Initialize_Patch
    {
        public static void Prefix()
        {
            Strings.Add("STRINGS.WORLDS.SOLO_AQUATIC_WORLD.NAME", "小汪洋星·单星球");
            Strings.Add("STRINGS.WORLDS.SOLO_AQUATIC_WORLD.DESCRIPTION",
                "一颗被完整保留的小汪洋星，没有其他星球；可在模组选项中定制地图大小、泉与火山、地形、动植物。");
            Strings.Add("STRINGS.CLUSTER_NAMES.SOLO_AQUATIC_CLUSTER.NAME", "单星球（星球可定制）");
            Strings.Add("STRINGS.CLUSTER_NAMES.SOLO_AQUATIC_CLUSTER.DESCRIPTION",
                "只有一颗起始星球的星群：没有其他星球，但太空中仍然有资源点与遗物；可在模组选项中选择起始星球类型并设置地图大小、泉/火山、额外地形、物种与植物。");
        }
    }

    // Compatibility fix: the game's newer TextMeshPro no longer has TMPro.FaceInfo,
    // which PLib's font metric helpers reference. Provide approximate metrics instead.
    [HarmonyPatch(typeof(PUIUtils), "GetEmWidth", new Type[] { typeof(TextStyleSetting) })]
    public static class PUIUtils_GetEmWidth_Patch
    {
        public static bool Prefix(TextStyleSetting style, ref float __result)
        {
            __result = style != null ? Math.Max(1f, style.fontSize * 0.62f) : 0f;
            return false;
        }
    }

    [HarmonyPatch(typeof(PUIUtils), "GetLineHeight", new Type[] { typeof(TextStyleSetting) })]
    public static class PUIUtils_GetLineHeight_Patch
    {
        public static bool Prefix(TextStyleSetting style, ref float __result)
        {
            __result = style != null ? style.fontSize * 1.25f : 0f;
            return false;
        }
    }

    [HarmonyPatch(typeof(ProcGenGame.Cluster), "InitializeWorlds")]
    public static class Cluster_InitializeWorlds_ResetStartPlanet_Patch
    {
        public static void Prefix()
        {
            SoloWorldTweaks.ActiveSwappedWorldKey = null;
        }
    }

    [HarmonyPatch(typeof(ProcGen.Worlds), "GetWorldData",
        new Type[] { typeof(ProcGen.WorldPlacement), typeof(int) })]
    public static class Worlds_GetWorldData_StartPlanet_Patch
    {
        public static bool Prefix(ProcGen.Worlds __instance, ProcGen.WorldPlacement placement,
            int seed, ref ProcGen.World __result)
        {
            if (placement == null || placement.world != "worlds/SoloAquaticWorld") return true;

            SoloPlanetOptions options = SoloPlanetOptions.Current;
            string planetId = null;
            if (options.SelectedStartPlanet != null)
            {
                foreach (string id in options.SelectedStartPlanet)
                {
                    if (!string.IsNullOrEmpty(id)) { planetId = id; break; }
                }
            }
            string worldKey = SoloCandidates.GetStartWorldKey(planetId);
            if (string.IsNullOrEmpty(worldKey))
            {
                SoloWorldTweaks.ActiveSwappedWorldKey = null;
                return true;
            }

            ProcGen.World baseWorld = __instance.GetWorldData(worldKey);
            if (baseWorld == null)
            {
                Debug.LogWarning("[SoloAquaticMod] Starting planet world not found: " + worldKey + "; falling back to Aquatic.");
                return true;
            }
            __result = baseWorld;
            SoloWorldTweaks.ActiveSwappedWorldKey = baseWorld.filePath;
            return false;
        }
    }

    [HarmonyPatch(typeof(MutatedWorldData), MethodType.Constructor,
        new Type[] { typeof(ProcGen.World), typeof(List<WorldTrait>), typeof(List<WorldTrait>) })]
    public static class MutatedWorldData_Ctor_Patch
    {
        public static void Postfix(MutatedWorldData __instance)
        {
            if (__instance == null || __instance.world == null) return;
            if (!SoloWorldTweaks.IsSoloWorld(__instance.world)) return;
            SoloWorldTweaks.Apply(__instance, SoloPlanetOptions.Current);
        }
    }

    [HarmonyPatch(typeof(StoryContentPanel), "SelectRandomStories")]
    public static class StoryContentPanel_SelectRandomStories_Patch
    {
        public static bool Prefix(StoryContentPanel __instance)
        {
            if (!IsSoloClusterSelected()) return true;
            try
            {
                System.Reflection.FieldInfo statesField = AccessTools.Field(
                    typeof(StoryContentPanel), "storyStates");
                IDictionary states = statesField == null ? null : statesField.GetValue(__instance) as IDictionary;
                if (states == null) return true;

                Type stateType = statesField.FieldType.GetGenericArguments()[1];
                object forbidden = Enum.Parse(stateType, "Forbidden");
                foreach (var story in Db.Get().Stories.resources)
                {
                    if (story == null || string.IsNullOrEmpty(story.Id)) continue;
                    states[story.Id] = forbidden;
                    Klei.CustomSettings.SettingConfig config;
                    if (CustomGameSettings.Instance != null &&
                        CustomGameSettings.Instance.StorySettings != null &&
                        CustomGameSettings.Instance.StorySettings.TryGetValue(story.Id, out config))
                    {
                        CustomGameSettings.Instance.SetStorySetting(config, false);
                    }
                }

                System.Reflection.MethodInfo refresh = AccessTools.Method(
                    typeof(StoryContentPanel), "RefreshAllStoryStates");
                if (refresh != null) refresh.Invoke(__instance, null);

                System.Reflection.FieldInfo screenField = AccessTools.Field(
                    typeof(StoryContentPanel), "mainScreen");
                object screen = screenField == null ? null : screenField.GetValue(__instance);
                if (screen != null)
                {
                    System.Reflection.MethodInfo rows = AccessTools.Method(
                        screen.GetType(), "RefreshRowsAndDescriptions");
                    if (rows != null) rows.Invoke(screen, null);
                    System.Reflection.MethodInfo label = AccessTools.Method(
                        screen.GetType(), "RefreshStoryLabel");
                    if (label != null) label.Invoke(screen, null);
                }
                return false;
            }
            catch (Exception e)
            {
                Debug.LogWarning("[SoloAquaticMod] Could not disable story traits: " + e);
                return true;
            }
        }

        private static bool IsSoloClusterSelected()
        {
            try
            {
                if (CustomGameSettings.Instance == null) return false;
                Klei.CustomSettings.SettingLevel level = CustomGameSettings.Instance.GetCurrentQualitySetting(
                    Klei.CustomSettings.CustomGameSettingConfigs.ClusterLayout.id);
                return level != null && level.id == "clusters/SoloAquaticCluster";
            }
            catch (Exception)
            {
                return false;
            }
        }
    }

}
