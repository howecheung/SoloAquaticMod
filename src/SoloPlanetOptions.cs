using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using PeterHan.PLib;
using PeterHan.PLib.Options;

namespace SoloAquaticMod
{
    [PeterHan.PLib.Options.ModInfo("", collapse: false)]
    [ConfigFile("config.json", true)]
    [JsonObject(MemberSerialization.OptIn)]
    public sealed class SoloPlanetOptions
    {
        private const string CatWorld = "初始星球";
        private const string CatFeatures = "泉、火山与地形";
        private const string CatMobs = "植物与动物";

        public static SoloPlanetOptions Instance { get; private set; }

        [DynamicOption(typeof(StartPlanetPickerEntry), CatWorld)]
        [JsonProperty]
        public List<string> SelectedStartPlanet { get; set; }

        [Option("自定义地图大小", "关闭时使用星球原生大小（约 160×274）；开启时使用推荐默认 192×320。小于 160×274 会自动精简原生生态/泉（包括 160×240）。", CatWorld)]
        [JsonProperty]
        public bool UseCustomMapSize { get; set; }

        [Option("地图宽度", "64~384 格；64×64 / 96×96 / 128×128 会自动精简原生生态与泉；极小地图为实验性。", CatWorld)]
        [Limit(64, 384)]
        [JsonProperty]
        public int CustomWidth { get; set; }

        [Option("地图高度", "64~448 格；低于 160×274 时自动进入精简生成模式；64×64 为实验性极小地图。", CatWorld)]
        [Limit(64, 448)]
        [JsonProperty]
        public int CustomHeight { get; set; }

        [DynamicOption(typeof(FeaturePickerEntry), CatFeatures)]
        [JsonProperty]
        public Dictionary<string, int> FeatureCounts { get; set; }

        [DynamicOption(typeof(BiomePickerEntry), CatFeatures)]
        [JsonProperty]
        public List<string> SelectedBiomes { get; set; }

        [DynamicOption(typeof(PlantPickerEntry), CatMobs)]
        [JsonProperty]
        public Dictionary<string, int> PlantCounts { get; set; }

        [DynamicOption(typeof(CritterPickerEntry), CatMobs)]
        [JsonProperty]
        public Dictionary<string, int> CritterCounts { get; set; }

        [Option("总密度 (%)", "所有选中的动植物按该总密度生成，再乘以各自数量；100 为游戏原始密度。", CatMobs)]
        [Limit(10, 200)]
        [JsonProperty]
        public int ExtraMobDensityPercent { get; set; }

        // Legacy fields from the old boolean-list UI. They are read once during
        // Normalize so existing config.json files keep their selections.
        [JsonProperty("SelectedFeatures")]
        public List<string> LegacySelectedFeatures { get; set; }

        [JsonProperty("SelectedPlants")]
        public List<string> LegacySelectedPlants { get; set; }

        [JsonProperty("SelectedCritters")]
        public List<string> LegacySelectedCritters { get; set; }

        public SoloPlanetOptions()
        {
            UseCustomMapSize = true;
            CustomWidth = 192;
            CustomHeight = 320;
            ExtraMobDensityPercent = 35;
            SelectedStartPlanet = new List<string> { "aquatic" };
            FeatureCounts = new Dictionary<string, int>();
            SelectedBiomes = new List<string>();
            PlantCounts = new Dictionary<string, int>();
            CritterCounts = new Dictionary<string, int>();
            LegacySelectedFeatures = new List<string>();
            LegacySelectedPlants = new List<string>();
            LegacySelectedCritters = new List<string>();
        }

        public static SoloPlanetOptions Reload()
        {
            SoloPlanetOptions loaded = null;
            try
            {
                loaded = POptions.ReadSettings<SoloPlanetOptions>();
            }
            catch (System.Exception)
            {
                loaded = null;
            }
            if (loaded == null)
            {
                loaded = new SoloPlanetOptions();
            }
            Normalize(loaded);
            Instance = loaded;
            return loaded;
        }

        public static SoloPlanetOptions Current
        {
            get { return Instance ?? Reload(); }
        }

        private static void Normalize(SoloPlanetOptions o)
        {
            if (o.CustomWidth < 64) o.CustomWidth = 64;
            if (o.CustomWidth > 384) o.CustomWidth = 384;
            if (o.CustomHeight < 64) o.CustomHeight = 64;
            if (o.CustomHeight > 448) o.CustomHeight = 448;
            if (o.ExtraMobDensityPercent < 10) o.ExtraMobDensityPercent = 10;
            if (o.ExtraMobDensityPercent > 200) o.ExtraMobDensityPercent = 200;

            o.FeatureCounts = NormalizeCounts(
                o.FeatureCounts, SoloCandidates.Features, 20, o.LegacySelectedFeatures);
            o.PlantCounts = NormalizeCounts(
                o.PlantCounts, SoloCandidates.Plants, 10, o.LegacySelectedPlants);
            o.CritterCounts = NormalizeCounts(
                o.CritterCounts, SoloCandidates.Critters, 10, o.LegacySelectedCritters);
            o.LegacySelectedFeatures = new List<string>();
            o.LegacySelectedPlants = new List<string>();
            o.LegacySelectedCritters = new List<string>();

            if (o.SelectedBiomes == null) o.SelectedBiomes = new List<string>();
            string planet = null;
            if (o.SelectedStartPlanet != null)
            {
                foreach (string id in o.SelectedStartPlanet)
                {
                    if (SoloCandidates.Find(SoloCandidates.StartPlanets, id) != null)
                    {
                        planet = id;
                        break;
                    }
                }
            }
            o.SelectedStartPlanet = new List<string> { planet ?? "aquatic" };
        }

        private static Dictionary<string, int> NormalizeCounts(
            Dictionary<string, int> counts,
            SoloCandidate[] candidates,
            int maxCount,
            List<string> legacy)
        {
            Dictionary<string, int> result = new Dictionary<string, int>();
            if (counts != null)
            {
                foreach (KeyValuePair<string, int> pair in counts)
                {
                    if (string.IsNullOrEmpty(pair.Key)) continue;
                    if (SoloCandidates.Find(candidates, pair.Key) == null) continue;
                    int value = pair.Value;
                    if (value < 1) continue;
                    SoloCandidate candidate = SoloCandidates.Find(candidates, pair.Key);
                    int limit = Math.Min(maxCount, candidate.MaxCount);
                    if (value > limit) value = limit;
                    result[pair.Key] = value;
                }
            }
            if (legacy != null)
            {
                foreach (string id in legacy)
                {
                    if (string.IsNullOrEmpty(id) || result.ContainsKey(id)) continue;
                    if (SoloCandidates.Find(candidates, id) == null) continue;
                    result[id] = 1;
                }
            }
            return result;
        }
    }
}
