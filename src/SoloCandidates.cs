using System.Collections.Generic;

namespace SoloAquaticMod
{
    public sealed class SoloCandidate
    {
        public readonly string Id;
        public readonly string Name;
        public readonly string Tooltip;
        public readonly string Icon;
        public readonly int MaxCount;

        public SoloCandidate(string id, string name, string tooltip, string icon, int maxCount = 20)
        {
            Id = id;
            Name = name;
            Tooltip = tooltip;
            Icon = icon;
            MaxCount = maxCount > 0 ? maxCount : 1;
        }
    }

    public static class SoloCandidates
    {
        private const string FeatureTip = "按设置的份数尝试生成；空间不足会自动跳过。";
        private const string BiomeTip = "选中后会把该生态地形混入初始星球。";
        private const string PlantTip = "选中后该植物会在初始星球的生态中野生生成。";
        private const string CritterTip = "选中后该动物会在初始星球的生态中野生生成。";

        public static readonly SoloCandidate[] Features =
        {
            new SoloCandidate("geysers/steam", "低温蒸汽泉", "约 110°C 蒸汽，常用作发电与制氧。" + FeatureTip, "geyser_cool_steam"),
            new SoloCandidate("geysers/hot_steam", "高温蒸汽泉", "约 500°C 蒸汽，热量很高，可用于蒸汽发电。" + FeatureTip, "geyser_hot_steam"),
            new SoloCandidate("geysers/hot_water", "清水泉", "约 95°C 清水，可用于供水与电解制氧。" + FeatureTip, "geyser_hot_water"),
            new SoloCandidate("geysers/salt_water", "盐水泉", "约 95°C 盐水，需要脱盐处理。" + FeatureTip, "geyser_salt_water"),
            new SoloCandidate("geysers/slush_water", "低温污水泉", "约 -10°C 的污染水，可用于降温。" + FeatureTip, "geyser_cool_slush"),
            new SoloCandidate("geysers/slush_salt_water", "低温浓盐水泉", "约 -10°C 的浓盐水，可用于降温与脱盐。" + FeatureTip, "geyser_cool_brine"),
            new SoloCandidate("geysers/filthy_water", "污水泉", "约 30°C 污染水，可过滤成清水。" + FeatureTip, "geyser_filthy_water"),
            new SoloCandidate("geysers/methane", "天然气泉", "约 150°C 天然气，可用于天然气发电机。" + FeatureTip, "geyser_natural_gas"),
            new SoloCandidate("geysers/chlorine_gas", "氯气泉", "约 60°C 氯气，可用于杀菌或种植芳香百合。" + FeatureTip, "geyser_chlorine"),
            new SoloCandidate("geysers/chlorine_gas_cool", "低温氯气泉", "约 -10°C 氯气，可用于杀菌与降温。" + FeatureTip, "geyser_cool_chlorine"),
            new SoloCandidate("geysers/hot_co2", "高温二氧化碳泉", "约 500°C 二氧化碳，可用于产热或碳循环。" + FeatureTip, "geyser_hot_co2"),
            new SoloCandidate("geysers/liquid_co2", "液态二氧化碳泉", "约 -55°C 液态二氧化碳，可用于低温冷却。" + FeatureTip, "geyser_liquid_co2"),
            new SoloCandidate("geysers/hot_hydrogen", "氢气泉", "约 500°C 氢气，可用于氢气发电。" + FeatureTip, "geyser_hydrogen"),
            new SoloCandidate("geysers/hot_po2", "高温污染氧泉", "约 500°C 污染氧，可用于制氧与热量利用。" + FeatureTip, "geyser_hot_po2"),
            new SoloCandidate("geysers/slimy_po2", "污染氧泉", "约 60°C 污染氧，可用于制氧。" + FeatureTip, "geyser_slimy_po2"),
            new SoloCandidate("geysers/oil_drip", "漏油裂隙", "约 327°C 原油，可用于石油工业。" + FeatureTip, "geyser_oil_drip"),
            new SoloCandidate("expansion1::geysers/liquid_sulfur", "液硫泉", "约 165°C 液态硫，可用于种植与工业。" + FeatureTip, "geyser_liquid_sulfur"),
            new SoloCandidate("expansion1::geysers/dirty_slush", "污染泥浆泉", "约 -10°C 污染泥浆，可用于降温与回收水。" + FeatureTip, "geyser_dirty_slush"),
            new SoloCandidate("geysers/big_volcano", "火山", "标准火山，喷发岩浆，热量巨大。" + FeatureTip, "volcano_magma"),
            new SoloCandidate("geysers/small_volcano", "小火山", "小火山，喷发岩浆，适合地热利用。" + FeatureTip, "volcano_small"),
            new SoloCandidate("geysers/molten_copper", "铜火山", "喷发熔融铜，可提供铜资源。" + FeatureTip, "volcano_copper"),
            new SoloCandidate("geysers/molten_gold", "金火山", "喷发熔融金，可提供金资源。" + FeatureTip, "volcano_gold"),
            new SoloCandidate("geysers/molten_iron", "铁火山", "喷发熔融铁，可提供铁资源。" + FeatureTip, "volcano_iron"),
            new SoloCandidate("expansion1::geysers/molten_aluminum", "铝火山", "喷发熔融铝，可提供铝资源。" + FeatureTip, "volcano_aluminum"),
            new SoloCandidate("expansion1::geysers/molten_cobalt", "钴火山", "喷发熔融钴，可提供钴资源。" + FeatureTip, "volcano_cobalt"),
            new SoloCandidate("expansion1::geysers/molten_tungsten", "钨火山", "喷发熔融钨，可提供钨资源。" + FeatureTip, "volcano_tungsten"),
            new SoloCandidate("expansion1::geysers/molten_niobium", "铌火山", "喷发熔融铌，可提供铌资源。" + FeatureTip, "volcano_niobium"),
            new SoloCandidate("dlc2::poi/geothermal/geothermal_vent_1", "地热设施（DLC2）", "DLC2 地热设施：每份 = 1 个控制器 + 3 个喷口，最多 3 份；需在游戏中修复控制器并连接喷口。" + FeatureTip, "geothermal_vent", 3),
            new SoloCandidate("poi/oil/oilpockets_geyser_a", "储油石", "生成一处储油石（天然油藏）；油井需要自己建造。" + FeatureTip, "oil_well"),
            new SoloCandidate("dlc5::poi/reef/tidalspring_med1", "潮汐泉", "水生 DLC5 的潮汐泉，带礁石与海洋生物。" + FeatureTip, "tidal_spring"),
            new SoloCandidate("dlc5::poi/abyss/abyss_geyser", "热气裂缝", "深渊中的热气裂缝；建造水下喷口钻机后可开采甲烷与硫。" + FeatureTip, "thermal_gas_fissure"),
            new SoloCandidate("dlc5::poi/abyss/murky_vent_small", "污染浓盐泉", "深渊喷口，产出污染浓盐水。" + FeatureTip, "polluted_brine_vent"),
            new SoloCandidate("dlc5::poi/beach/spring_small", "小潮汐泉", "海滩/礁石区域的小型潮汐泉，带海洋生物。" + FeatureTip, "tidal_spring")
        };

        public static readonly SoloCandidate[] StartPlanets =
        {
            new SoloCandidate("aquatic", "小汪洋星", "DLC5 水生星球。默认生态：海滩、礁石、海藻林、深渊、海洋、锈蚀、森林、放射性。", "planet_aquatic"),
            new SoloCandidate("terra", "类地星", "Spaced Out 类地星。默认生态：砂岩、沼泽、毒沼丛林、废土、冰泥冻原、贫瘠岩层、岩浆核心。", "planet_terra"),
            new SoloCandidate("forest", "森林星", "Spaced Out 森林星。默认生态：森林、锈蚀、冰泥冻原、毒沼丛林、废土、贫瘠岩层、岩浆核心。", "planet_forest"),
            new SoloCandidate("swamp", "沼泽星", "Spaced Out 沼泽星。默认生态：沼泽、废土、毒沼丛林、冰泥冻原、贫瘠岩层、岩浆核心。", "planet_swamp"),
            new SoloCandidate("ceres", "谷神星", "DLC2 谷神星。默认生态：冰窟、胡萝卜矿场、糖木林、冰海、冻锈、冰原、温热森林、废土、岩浆核心。", "planet_ceres"),
            new SoloCandidate("prehistoric", "史前星", "DLC4 史前星。默认生态：史前花园、史前猛禽、史前湿地、海洋、温热锈蚀、放射性、岩浆核心。", "planet_prehistoric")
        };

        public static string GetStartWorldKey(string id)
        {
            switch (id)
            {
                case "terra": return "expansion1::worlds/TerraMoonlet";
                case "forest": return "expansion1::worlds/ForestMoonlet";
                case "swamp": return "expansion1::worlds/SwampMoonlet";
                case "ceres": return "dlc2::worlds/CeresSpacedOutAsteroid";
                case "prehistoric": return "dlc4::worlds/PrehistoricSpacedOutAsteroid";
                default: return null;
            }
        }

        public static readonly SoloCandidate[] Biomes =
        {
            new SoloCandidate("subworlds/frozen/Frozen", "冰原生境", "冰霜小麦、冰息萝卜、低温环境。" + BiomeTip, "biome_frozen"),
            new SoloCandidate("subworlds/forest/Forest", "森林生境", "森林生态，木材、氧齿蕨与森林动物。" + BiomeTip, "biome_forest"),
            new SoloCandidate("expansion1::subworlds/swamp/Swamp", "沼泽生境", "污染泥土、沼泽植物与动物。" + BiomeTip, "biome_swamp"),
            new SoloCandidate("expansion1::subworlds/metallic/Metallic", "金属生境", "金属矿脉、毛鳞壁虎等。" + BiomeTip, "biome_metallic"),
            new SoloCandidate("subworlds/sandstone/Desert", "沙漠生境", "炎热沙地、哈奇、闪光虫等。" + BiomeTip, "biome_desert"),
            new SoloCandidate("subworlds/ocean/Ocean", "海洋生境", "大片水域、水草与海洋生物。" + BiomeTip, "biome_ocean"),
            new SoloCandidate("subworlds/jungle/Jungle", "丛林生境", "炎热潮湿的毒沼丛林。" + BiomeTip, "biome_jungle"),
            new SoloCandidate("subworlds/oil/OilField", "油质生境", "原油、铅与油质生态。" + BiomeTip, "biome_oil"),
            new SoloCandidate("expansion1::subworlds/radioactive/Radioactive", "辐射生境", "辐射区、铀矿与寒冷环境。" + BiomeTip, "biome_radioactive"),
            new SoloCandidate("expansion1::subworlds/wasteland/WastelandBeetle", "废土生境", "荒芜废土与甲虫生态。" + BiomeTip, "biome_wasteland"),
            new SoloCandidate("expansion1::subworlds/magma/VolcanoBiome", "火山生境", "岩浆与火山，极端高温。" + BiomeTip, "biome_magma"),
            new SoloCandidate("expansion1::subworlds/moo/MooCaverns", "海牛生境", "海牛与释气草洞穴。" + BiomeTip, "biome_moo"),
            new SoloCandidate("expansion1::subworlds/niobium/NiobiumPatch", "铌质生境", "铌矿与极高温度。" + BiomeTip, "biome_niobium"),
            new SoloCandidate("dlc2::subworlds/icecaves/IceCavesBasic", "冰窟生境", "冰窟、冰雕与极低温。" + BiomeTip, "biome_icecaves"),
            new SoloCandidate("dlc2::subworlds/carrotquarry/CarrotQuarryBasic", "胡萝卜矿场", "甜素甲虫、胡萝卜与矿场。" + BiomeTip, "biome_carrotquarry"),
            new SoloCandidate("dlc2::subworlds/sugarwoods/SugarWoodsBasic", "糖木林", "糖心树与糖木林生态。" + BiomeTip, "biome_sugarwoods"),
            new SoloCandidate("dlc4::subworlds/garden/GardenBasic", "史前花园", "史前花园与巨型植物。" + BiomeTip, "biome_garden"),
            new SoloCandidate("dlc4::subworlds/wetlands/WetlandsBasic", "史前湿地", "史前湿地与远古动物。" + BiomeTip, "biome_wetlands"),
            new SoloCandidate("dlc4::subworlds/raptor/RaptorBasic", "猛禽生境", "猛禽与寒冷史前环境。" + BiomeTip, "biome_raptor"),
            new SoloCandidate("dlc5::subworlds/kelpforest/KelpForestBasic", "海藻林", "海藻林、鱼群与水生植物。" + BiomeTip, "biome_kelpforest"),
            new SoloCandidate("dlc5::subworlds/reef/ReefBasic", "礁石生境", "珊瑚礁、贝类与热带水域。" + BiomeTip, "biome_reef"),
            new SoloCandidate("dlc5::subworlds/abyss/AbyssBasic", "深渊生境", "深海深渊、热泉与特殊生物。" + BiomeTip, "biome_abyss")
        };

        public static readonly SoloCandidate[] Plants =
        {
            new SoloCandidate("BasicSingleHarvestPlant", "米虱木", "食物作物，可收获米虱。" + PlantTip, "plant_mealwood"),
            new SoloCandidate("PrickleFlower", "刺花", "食物作物，可收获刺果。" + PlantTip, "plant_bristle"),
            new SoloCandidate("MushroomPlant", "夜幕菇", "食物作物，可收获蘑菇。" + PlantTip, "plant_mushroom"),
            new SoloCandidate("ColdWheat", "冰霜小麦", "食物作物，可收获冰霜小麦。" + PlantTip, "plant_sleetwheat"),
            new SoloCandidate("SpiceVine", "火椒藤", "食物作物，可收获火椒。" + PlantTip, "plant_pincha"),
            new SoloCandidate("BasicForagePlantPlanted", "野生淤泥根", "可采集的野生食物。" + PlantTip, "plant_muckroot"),
            new SoloCandidate("Oxyfern", "氧蕨", "消耗二氧化碳产生氧气。" + PlantTip, "plant_oxyfern"),
            new SoloCandidate("BasicFabricPlant", "芦苇", "产纤维，可用于制作衣服与太空服。" + PlantTip, "plant_reed"),
            new SoloCandidate("ColdBreather", "冰息萝卜", "吸收热量，可用于降温。" + PlantTip, "plant_wheezewort"),
            new SoloCandidate("SwampLily", "芳香百合", "可在氯气中生长，产药草。" + PlantTip, "plant_balmlily"),
            new SoloCandidate("ForestTree", "乔木", "产木材，可加工成乙醇。" + PlantTip, "plant_arbor"),
            new SoloCandidate("PrickleGrass", "荆棘", "观赏植物，可提升装饰度。" + PlantTip, "plant_briar"),
            new SoloCandidate("BeanPlant", "小吃芽", "食物作物，可收获小吃豆。" + PlantTip, "plant_nosh_sprout"),
            new SoloCandidate("SeaLettuce", "水草", "水生食物作物，可收获水草。" + PlantTip, "plant_waterweed"),
            new SoloCandidate("GasGrass", "释气草", "可被海牛食用，产天然气。" + PlantTip, "plant_gas_grass"),
            new SoloCandidate("SwampHarvestPlant", "沼浆笼", "沼泽作物，可收获沼浆果。" + PlantTip, "plant_bog_bucket"),
            new SoloCandidate("WormPlant", "虫果树", "可收获虫果，供虫果果虫食用。" + PlantTip, "plant_grubfruit"),
            new SoloCandidate("CritterTrapPlant", "土星动物捕草", "捕食小动物的特殊植物。" + PlantTip, "plant_saturn_critter_trap"),
            new SoloCandidate("BlueGrass", "气囊芦荟", "产氧/辐射相关实用植物。" + PlantTip, "plant_alveo_vera"),
            new SoloCandidate("SpaceTree", "糖心树", "DLC2 糖木林植物，产糖心果。" + PlantTip, "plant_bonbon_tree"),
            new SoloCandidate("CarrotPlant", "羽叶果薯", "DLC2 作物，可收获羽叶果薯。" + PlantTip, "plant_plume_squash"),
            new SoloCandidate("MusselSprout", "贻贝芽", "沙滩野生植物，可收获贝肉。" + PlantTip, "plant_mussel_sprout"),
            new SoloCandidate("FilterPlant", "仙水掌", "可过滤/净化环境的植物。" + PlantTip, "plant_hydrocactus")
        };

        public static readonly SoloCandidate[] Critters =
        {
            new SoloCandidate("Hatch", "哈奇", "吃矿物、产煤，是基础资源动物。" + CritterTip, "critter_hatch"),
            new SoloCandidate("Drecko", "毛鳞壁虎", "吃植物、产纤维，可剪毛。" + CritterTip, "critter_drecko"),
            new SoloCandidate("LightBug", "闪光虫", "发光的小虫，可提供照明。" + CritterTip, "critter_lightbug"),
            new SoloCandidate("Puft", "喷浮飞鱼", "吃污染氧、产软泥。" + CritterTip, "critter_puft"),
            new SoloCandidate("Squirrel", "树鼠", "会种植与收获植物。" + CritterTip, "critter_pip"),
            new SoloCandidate("Glom", "软泥怪", "会留下软泥。" + CritterTip, "critter_glom"),
            new SoloCandidate("Mole", "钻地兽", "在固体中穿行。" + CritterTip, "critter_mole"),
            new SoloCandidate("Pacu", "帕库鱼", "淡水鱼，可产鱼片。" + CritterTip, "critter_pacu"),
            new SoloCandidate("PacuTropical", "热带帕库鱼", "热带淡水鱼，可产鱼片。" + CritterTip, "critter_pacu_tropical"),
            new SoloCandidate("ParrotFish", "鹦鹉鱼", "水生动物，可产鱼片。" + CritterTip, "critter_parrotfish"),
            new SoloCandidate("PufferFish", "河豚", "水生动物，可产鱼片。" + CritterTip, "critter_pufferfish"),
            new SoloCandidate("SeaHorse", "海马", "水生动物。" + CritterTip, "critter_seahorse"),
            new SoloCandidate("Squid", "鱿鱼", "水生动物。" + CritterTip, "critter_squid"),
            new SoloCandidate("Snail", "蜗牛", "会留下黏液。" + CritterTip, "critter_snail"),
            new SoloCandidate("SeaTurtle", "海龟", "水生动物。" + CritterTip, "critter_turtle"),
            new SoloCandidate("SeaFairy", "海仙女", "水生动物。" + CritterTip, "critter_seafairy"),
            new SoloCandidate("BeachCrab", "海滩螃蟹", "水生/滩涂动物，可产蟹肉。" + CritterTip, "critter_beachcrab"),
            new SoloCandidate("CrabFreshWater", "淡水蟹", "淡水动物，可产蟹肉。" + CritterTip, "critter_freshwatercrab"),
            new SoloCandidate("Crab", "螃蟹", "可产蟹肉。" + CritterTip, "critter_crab"),
            new SoloCandidate("Clam", "蛤蜊", "可产蛤蜊肉。" + CritterTip, "critter_clam"),
            new SoloCandidate("PuftBleachstone", "洁净飞鱼", "产漂白石的喷浮飞鱼变种。" + CritterTip, "critter_squeaky_puft"),
            new SoloCandidate("Moo", "释气海牛", "吃释气草、产天然气的海牛。" + CritterTip, "critter_gassy_moo"),
            new SoloCandidate("Staterpillar", "电弧蛞蝓", "可发电的蛞蝓。" + CritterTip, "critter_plug_slug"),
            new SoloCandidate("DivergentBeetle", "甜素甲虫", "产糖蜜的甲虫。" + CritterTip, "critter_sweetle"),
            new SoloCandidate("DivergentWorm", "虫果果虫", "与虫果树共生的蠕虫。" + CritterTip, "critter_grubgrub"),
            new SoloCandidate("BeeHive", "辐射蜂", "产辐射蜂巢的蜂群。" + CritterTip, "critter_beeta"),
            new SoloCandidate("WoodDeer", "狐鹿", "可修剪木头的狐鹿。" + CritterTip, "critter_flox"),
            new SoloCandidate("IceBelly", "绒犸兔", "可修剪毛皮的绒犸兔。" + CritterTip, "critter_bammoth")
        };

        public static SoloCandidate Find(IEnumerable<SoloCandidate> candidates, string id)
        {
            if (candidates == null || id == null) return null;
            foreach (SoloCandidate candidate in candidates)
            {
                if (candidate.Id == id) return candidate;
            }
            return null;
        }
    }
}
