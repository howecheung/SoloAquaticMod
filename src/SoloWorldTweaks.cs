using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Klei;
using ProcGen;
using UnityEngine;

namespace SoloAquaticMod
{
    /// <summary>
    /// Applies the player's mod options to the cloned world definition right
    /// before world generation starts.
    /// </summary>
    internal static class SoloWorldTweaks
    {
        public const string SoloWorldKey = "worlds/SoloAquaticWorld";
        public const string SoloWorldNameKey = "STRINGS.WORLDS.SOLO_AQUATIC_WORLD.NAME";
        public static string ActiveSwappedWorldKey;

        private const BindingFlags Flags =
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        public static bool IsSoloWorld(ProcGen.World world)
        {
            if (world == null) return false;
            if (!string.IsNullOrEmpty(world.filePath) &&
                world.filePath.EndsWith("SoloAquaticWorld", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
            if (string.Equals(world.name, SoloWorldNameKey, StringComparison.Ordinal)) return true;
            if (!string.IsNullOrEmpty(ActiveSwappedWorldKey) &&
                string.Equals(world.filePath, ActiveSwappedWorldKey, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            // When a different base start world is selected, the world object comes
            // from vanilla. In that case the active cluster layout identifies our run.
            try
            {
                if (CustomGameSettings.Instance != null)
                {
                    Klei.CustomSettings.SettingLevel level = CustomGameSettings.Instance.GetCurrentQualitySetting(
                        Klei.CustomSettings.CustomGameSettingConfigs.ClusterLayout.id);
                    if (level != null && level.id == "clusters/SoloAquaticCluster") return true;
                }
            }
            catch (Exception)
            {
            }
            return false;
        }

        public static void Apply(MutatedWorldData data, SoloPlanetOptions options)
        {
            if (data == null || data.world == null || options == null) return;
            try
            {
                ProcGen.World world = data.world;
                RemoveCrossPlanetRules(world);
                ApplyMapSize(world, options);
                Debug.Log("[SoloAquaticMod] world=" + world.filePath + " size=" +
                    world.worldsize.x + "x" + world.worldsize.y + " compact=" +
                    IsCompactWorld(world.worldsize) + " nativeRules=" +
                    (world.worldTemplateRules == null ? -1 : world.worldTemplateRules.Count));
                ApplyCompactWorldRules(world);
                ApplyExtraFeatures(world, options);
                ApplyExtraTerrain(data, world, options);
                ApplyExtraMobs(data, world, options);
            }
            catch (Exception e)
            {
                Debug.LogWarning("[SoloAquaticMod] Failed to apply world tweaks: " + e);
            }
        }

        private static void RemoveCrossPlanetRules(ProcGen.World world)
        {
            if (world.worldTemplateRules == null) return;
            world.worldTemplateRules.RemoveAll(delegate(ProcGen.World.TemplateSpawnRules rule)
            {
                if (rule == null || rule.names == null) return false;
                foreach (string name in rule.names)
                {
                    if (string.IsNullOrEmpty(name)) continue;
                    if (name.IndexOf("/warp/", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        name.IndexOf("poi/warp", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        return true;
                    }
                }
                return false;
            });
        }

        private static void ApplyMapSize(ProcGen.World world, SoloPlanetOptions options)
        {
            if (!options.UseCustomMapSize) return;
            Vector2I size = new Vector2I(
                Mathf.Clamp(options.CustomWidth, 128, 384),
                Mathf.Clamp(options.CustomHeight, 128, 448));
            if (world.worldsize.x != size.x || world.worldsize.y != size.y)
            {
                SetProp(world, "worldsize", size);
            }
        }

        /// <summary>
        /// At 128x96 / 128x128 and other sub-160x240 sizes the full native
        /// minCount/POI set cannot fit. Keep the same world and starting biome,
        /// but turn optional native subworlds into weighted fillers and drop
        /// native POI/geyser guarantee rules. Extra options are added afterwards.
        /// </summary>
        private static bool IsCompactWorld(Vector2I size)
        {
            // 160x274 is the native Aquatic height. Anything shorter (including
            // 160x240) cannot fit all native minCount/POI rules; use compact.
            return size.x < 160 || size.y < 274;
        }

        private static void ApplyCompactWorldRules(ProcGen.World world)
        {
            if (!IsCompactWorld(world.worldsize)) return;

            if (world.subworldFiles != null)
            {
                foreach (WeightedSubworldName subworld in world.subworldFiles)
                {
                    if (subworld == null) continue;
                    if (string.Equals(subworld.name, world.startSubworldName, StringComparison.Ordinal)) continue;
                    // Native minCounts are tuned for 160x274. On tiny maps they
                    // would throw "Could not guarantee minCount", so make every
                    // non-start subworld a weighted optional filler instead.
                    // Also remove per-subworld maxCount limits: otherwise a
                    // filler with maxCount 1 disappears after the first node and
                    // the remaining nodes have no allowed subworld.
                    subworld.minCount = 0;
                    subworld.maxCount = int.MaxValue;
                }
            }

            // GuaranteeOne/GuaranteeAll POIs (reef, abyss, ocean, gravitas,
            // curated geysers) can fail on a tiny map. Keep the native rules,
            // but downgrade guarantees to optional TryOne attempts so they can
            // still appear when space allows without failing worldgen.
            if (world.worldTemplateRules != null)
            {
                foreach (ProcGen.World.TemplateSpawnRules rule in world.worldTemplateRules)
                {
                    if (rule == null) continue;
                    if (rule.listRule == ProcGen.World.TemplateSpawnRules.ListRule.TryOne) continue;
                    SetProp(rule, "listRule", ProcGen.World.TemplateSpawnRules.ListRule.TryOne);
                    int times = rule.times;
                    if (times < 1) times = 1;
                    SetProp(rule, "times", times);
                    SetProp(rule, "allowDuplicates", true);
                }
            }

            // Native unknown-cell rules can leave some Voronoi nodes with an
            // empty allowed set on a tiny map, producing blank regions. Append
            // a final UnionWith fallback outside the surface band so every
            // non-space node gets at least one filler subworld.
            if (world.unknownCellsAllowedSubworlds != null)
            {
                string filler = FindCompactFiller(world);
                if (!string.IsNullOrEmpty(filler))
                {
                    world.unknownCellsAllowedSubworlds.Add(MakeSubworldFilter(
                        ProcGen.World.AllowedCellsFilter.Command.UnionWith,
                        ProcGen.World.AllowedCellsFilter.TagCommand.DistanceFromTag,
                        "AtSurface", 2, 999, new[] { filler }));
                }
            }

            // On tiny maps the edge cells are often vacuum/void, so
            // DrawWorldBorder skips them and the asteroid has no visible
            // unobtanium rim. Fill the edges with the start subworld, then put
            // the space surface back on top, so left/right/bottom get a normal
            // border while the top stays open to space.
            if (world.unknownCellsAllowedSubworlds != null)
            {
                string edgeFiller = world.startSubworldName;
                if (!string.IsNullOrEmpty(edgeFiller))
                {
                    world.unknownCellsAllowedSubworlds.Add(MakeSubworldFilter(
                        ProcGen.World.AllowedCellsFilter.Command.Replace,
                        ProcGen.World.AllowedCellsFilter.TagCommand.DistanceFromTag,
                        "AtEdge", 0, 0, new[] { edgeFiller }));
                }
                List<string> spaceNames = FindSpaceSubworlds(world);
                if (spaceNames.Count > 0)
                {
                    world.unknownCellsAllowedSubworlds.Add(MakeSubworldFilter(
                        ProcGen.World.AllowedCellsFilter.Command.Replace,
                        ProcGen.World.AllowedCellsFilter.TagCommand.DistanceFromTag,
                        "AtSurface", 0, 1, spaceNames));
                }
            }

            // Keep the normal border visible, but use a compact 2-cell rim so
            // a 96x96 asteroid is not mostly border.
            if (world.defaultsOverrides != null && world.defaultsOverrides.data != null)
            {
                world.defaultsOverrides.data["DrawWorldBorder"] = true;
                world.defaultsOverrides.data["DrawWorldBorderForce"] = false;
                world.defaultsOverrides.data["WorldBorderThickness"] = 2;
                world.defaultsOverrides.data["WorldBorderRange"] = 0;
            }

            // WorldLayout still requires OverworldMinNodes points. Native
            // 160x274 uses 18 points per fixed density; at 128x96 that can
            // yield fewer than the default minimum of 5. Use TinyStart's
            // proven tiny-map sampling: density 20, avoid radius 10, min 1.
            DefaultSettings defaults = world.defaultsOverrides;
            if (defaults != null && defaults.data != null)
            {
                // TinyStart uses density 20 / avoid 10. For 64x64 and other
                // ultra-small canvases, sample denser so WorldLayout still gets
                // a start node.
                bool ultra = world.worldsize.x < 100 || world.worldsize.y < 100;
                float density = ultra ? 40f : 20f;
                float avoid = ultra ? 4f : 10f;
                defaults.data["OverworldMinNodes"] = 1;
                defaults.data["OverworldMaxNodes"] = 200;
                defaults.data["OverworldDensityMin"] = density;
                defaults.data["OverworldDensityMax"] = density;
                defaults.data["OverworldAvoidRadius"] = avoid;
            }
        }

        private static List<string> FindSpaceSubworlds(ProcGen.World world)
        {
            List<string> result = new List<string>();
            if (world.subworldFiles == null) return result;
            foreach (WeightedSubworldName subworld in world.subworldFiles)
            {
                if (subworld == null || string.IsNullOrEmpty(subworld.name)) continue;
                if (subworld.name.IndexOf("space", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    result.Add(subworld.name);
                }
            }
            return result;
        }

        private static string FindCompactFiller(ProcGen.World world)
        {
            if (world.subworldFiles != null)
            {
                foreach (WeightedSubworldName subworld in world.subworldFiles)
                {
                    if (subworld == null || string.IsNullOrEmpty(subworld.name)) continue;
                    if (string.Equals(subworld.name, world.startSubworldName, StringComparison.Ordinal)) continue;
                    if (subworld.name.IndexOf("space", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                    return subworld.name;
                }
            }
            return world.startSubworldName;
        }

        private static ProcGen.World.AllowedCellsFilter MakeSubworldFilter(
            ProcGen.World.AllowedCellsFilter.Command command,
            ProcGen.World.AllowedCellsFilter.TagCommand tagCommand,
            string tag,
            int minDistance,
            int maxDistance,
            IEnumerable<string> subworldNames)
        {
            ProcGen.World.AllowedCellsFilter filter = MakeFilter(
                command, tagCommand, tag, minDistance, maxDistance, null);
            if (subworldNames != null)
            {
                SetProp(filter, "subworldNames", new List<string>(subworldNames));
            }
            return filter;
        }

        private static void ApplyExtraFeatures(ProcGen.World world, SoloPlanetOptions options)
        {
            if (world.worldTemplateRules == null)
            {
                SetProp(world, "worldTemplateRules", new List<ProcGen.World.TemplateSpawnRules>());
            }
            List<ProcGen.World.TemplateSpawnRules> rules = world.worldTemplateRules;
            if (options.FeatureCounts == null) return;

            bool compact = IsCompactWorld(world.worldsize);
            Debug.Log("[SoloAquaticMod] Feature placement: " +
                options.FeatureCounts.Count + " selected types, compact=" + compact);

            foreach (KeyValuePair<string, int> pair in options.FeatureCounts)
            {
                string name = pair.Key;
                if (string.IsNullOrWhiteSpace(name)) continue;
                int count = Mathf.Clamp(pair.Value, 1, 20);
                string ruleId = "SoloPick_" + SanitizeId(name);
                if (name.StartsWith("dlc2::poi/geothermal/", StringComparison.Ordinal))
                {
                    // Each facility set is one controller plus three vents. Keep the
                    // huge controller POI to a sane maximum on small maps.
                    AddGeothermalFacility(rules, Math.Min(count, 3), ruleId, compact);
                    continue;
                }
                AddTryRule(rules, new[] { name }, count, ruleId, compact);
            }
        }

        private static void AddGeothermalFacility(
            List<ProcGen.World.TemplateSpawnRules> rules,
            int sets,
            string ruleId,
            bool compact)
        {
            // A geothermal vent only receives material from a controller. Spawn one
            // controller and three vents so the DLC2 facility is usable after repair.
            for (int set = 0; set < sets; set++)
            {
                AddTryRule(rules,
                    new[] { "dlc2::poi/geothermal/geothermal_controller" },
                    1, ruleId + "_controller" + set, compact);
                for (int i = 1; i <= 3; i++)
                {
                    AddTryRule(rules,
                        new[] { "dlc2::poi/geothermal/geothermal_vent_" + i },
                        1, ruleId + "_vent" + set + "_" + i, compact);
                }
            }
        }

        private static string SanitizeId(string name)
        {
            return new string(name.Select(c => char.IsLetterOrDigit(c) ? c : '_').ToArray());
        }

        private static bool SafeTemplateExists(string name)
        {
            try
            {
                return TemplateCache.TemplateExists(name);
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static void AddTryRule(
            List<ProcGen.World.TemplateSpawnRules> rules,
            IEnumerable<string> names,
            int times,
            string ruleId,
            bool compact = false)
        {
            if (rules == null || times <= 0) return;
            List<string> valid = names
                .Where(n => !string.IsNullOrWhiteSpace(n))
                .Distinct()
                .Where(SafeTemplateExists)
                .ToList();
            if (valid.Count == 0)
            {
                Debug.LogWarning("[SoloAquaticMod] No valid templates for rule " + ruleId);
                return;
            }
            Debug.Log("[SoloAquaticMod] Feature rule " + ruleId +
                " compact=" + compact + " templates=" + valid.Count + " times=" + times);

            ProcGen.World.TemplateSpawnRules rule = new ProcGen.World.TemplateSpawnRules();
            SetProp(rule, "ruleId", ruleId);
            SetProp(rule, "names", valid);
            SetProp(rule, "listRule", ProcGen.World.TemplateSpawnRules.ListRule.TryOne);
            SetProp(rule, "times", times);
            SetProp(rule, "priority", 5f);
            SetProp(rule, "allowDuplicates", true);
            SetProp(rule, "allowNearStart", compact);
            SetProp(rule, "useRelaxedFiltering", compact);
            SetProp(rule, "allowExtremeTemperatureOverlap", compact);

            List<ProcGen.World.AllowedCellsFilter> filters = new List<ProcGen.World.AllowedCellsFilter>();
            // Anywhere at least 2 nodes away from the start location.
            filters.Add(MakeFilter(
                ProcGen.World.AllowedCellsFilter.Command.Replace,
                ProcGen.World.AllowedCellsFilter.TagCommand.DistanceFromTag,
                "AtStart", compact ? 0 : 2, 999, null));
            // Never inside space.
            filters.Add(MakeFilter(
                ProcGen.World.AllowedCellsFilter.Command.ExceptWith,
                ProcGen.World.AllowedCellsFilter.TagCommand.Default,
                null, 0, 0, new List<SubWorld.ZoneType> { SubWorld.ZoneType.Space }));
            // Keep the vanilla restriction on full-sized worlds. On a tiny map
            // the tag can cover nearly every buildable cell, so omit it and let
            // the player's explicit selection place.
            if (!compact)
            {
                filters.Add(MakeFilter(
                    ProcGen.World.AllowedCellsFilter.Command.ExceptWith,
                    ProcGen.World.AllowedCellsFilter.TagCommand.AtTag,
                    "NoGlobalFeatureSpawning", 0, 0, null));
            }

            SetProp(rule, "allowedCellsFilter", filters);
            rules.Add(rule);
        }

        private static ProcGen.World.AllowedCellsFilter MakeFilter(
            ProcGen.World.AllowedCellsFilter.Command command,
            ProcGen.World.AllowedCellsFilter.TagCommand tagCommand,
            string tag,
            int minDistance,
            int maxDistance,
            List<SubWorld.ZoneType> zoneTypes)
        {
            ProcGen.World.AllowedCellsFilter filter = new ProcGen.World.AllowedCellsFilter();
            SetProp(filter, "command", command);
            SetProp(filter, "tagcommand", tagCommand);
            if (tag != null) SetProp(filter, "tag", tag);
            SetProp(filter, "minDistance", minDistance);
            SetProp(filter, "maxDistance", maxDistance);
            if (zoneTypes != null) SetProp(filter, "zoneTypes", zoneTypes);
            return filter;
        }

        private static void ApplyExtraTerrain(MutatedWorldData data, ProcGen.World world, SoloPlanetOptions options)
        {
            List<string> selected = new List<string>();
            if (options.SelectedBiomes != null)
            {
                foreach (string name in options.SelectedBiomes.Distinct())
                {
                    if (!string.IsNullOrWhiteSpace(name) && !selected.Contains(name)) selected.Add(name);
                }
            }
            if (selected.Count == 0) return;

            if (data.subworlds == null) return;
            foreach (string name in selected)
            {
                if (!data.subworlds.ContainsKey(name))
                {
                    Debug.LogWarning("[SoloAquaticMod] Optional subworld not loaded: " + name);
                    continue;
                }

                WeightedSubworldName entry = world.subworldFiles.FirstOrDefault(x => x != null && x.name == name);
                if (entry == null)
                {
                    entry = new WeightedSubworldName(name, 2f);
                    world.subworldFiles.Add(entry);
                    entry.minCount = 0;
                    entry.maxCount = int.MaxValue;
                }
                else
                {
                    // Never lower an existing native minCount (e.g. Forest on the
                    // Aquatic start world). Only raise the selection weight.
                    entry.weight = Mathf.Max(entry.weight, 2f);
                    entry.maxCount = Mathf.Max(entry.maxCount, 1);
                }

                foreach (ProcGen.World.AllowedCellsFilter rule in world.unknownCellsAllowedSubworlds)
                {
                    if (rule == null || rule.subworldNames == null || rule.subworldNames.Count == 0) continue;
                    if (rule.command != ProcGen.World.AllowedCellsFilter.Command.Replace) continue;

                    bool target = false;
                    if (rule.tagcommand == ProcGen.World.AllowedCellsFilter.TagCommand.Default)
                    {
                        target = true;
                    }
                    else if (rule.tagcommand == ProcGen.World.AllowedCellsFilter.TagCommand.DistanceFromTag)
                    {
                        if (rule.tag == "AtStart" && rule.minDistance >= 2) target = true;
                        else if (rule.tag == "AtDepths") target = true;
                        // Some vanilla start worlds (Terra/Forest/Swamp) use
                        // "AtSurface >= 3" as their main interior rule instead
                        // of a Default rule. Do not add land biomes to the
                        // thin surface/space bands (distances 0..2).
                        else if (rule.tag == "AtSurface" && rule.minDistance >= 3 && rule.maxDistance >= 10) target = true;
                    }
                    if (target && !rule.subworldNames.Contains(name))
                    {
                        rule.subworldNames.Add(name);
                    }
                }
            }
        }

        private static void ApplyExtraMobs(MutatedWorldData data, ProcGen.World world, SoloPlanetOptions options)
        {
            Dictionary<string, int> mobCounts = new Dictionary<string, int>();
            AddMobCounts(mobCounts, options.PlantCounts, 10);
            AddMobCounts(mobCounts, options.CritterCounts, 10);
            if (mobCounts.Count == 0 || data.mobs == null || data.subworlds == null) return;

            float globalScale = Mathf.Clamp(options.ExtraMobDensityPercent, 10, 200) / 100f;
            HashSet<string> usedSubworlds = new HashSet<string>(
                world.subworldFiles.Where(x => x != null).Select(x => x.name));

            // Subworlds that actually take part in this world (not space, not the start cave).
            List<SubWorld> targetSubworlds = new List<SubWorld>();
            foreach (KeyValuePair<string, SubWorld> kv in data.subworlds)
            {
                if (kv.Value == null || kv.Value.biomes == null || kv.Value.biomes.Count == 0) continue;
                if (!usedSubworlds.Contains(kv.Key)) continue;
                if (string.Equals(kv.Key, world.startSubworldName, StringComparison.Ordinal)) continue;
                if (kv.Value.zoneType == SubWorld.ZoneType.Space) continue;
                targetSubworlds.Add(kv.Value);
            }
            if (targetSubworlds.Count == 0) return;

            foreach (KeyValuePair<string, int> pair in mobCounts)
            {
                string key = pair.Key;
                if (!data.mobs.HasMob(key)) continue;
                Mob source = data.mobs.GetMob(key);
                if (source == null) continue;

                int copies = Mathf.Clamp(pair.Value, 1, 10);
                float scale = globalScale * copies;
                string alias = "SoloPlanet_" + key;
                if (!data.mobs.HasMob(alias))
                {
                    data.mobs.MobLookupTable[alias] = CloneMobScaled(source, key, scale);
                }

                foreach (SubWorld subworld in targetSubworlds)
                {
                    foreach (WeightedBiome biome in subworld.biomes)
                    {
                        if (biome.tags == null) continue;
                        if (!biome.tags.Contains(alias)) biome.tags.Add(alias);
                    }
                }
            }
        }

        private static void AddMobCounts(
            Dictionary<string, int> target,
            Dictionary<string, int> source,
            int maxCount)
        {
            if (source == null) return;
            foreach (KeyValuePair<string, int> pair in source)
            {
                if (string.IsNullOrWhiteSpace(pair.Key)) continue;
                int value = Mathf.Clamp(pair.Value, 1, maxCount);
                int current;
                if (!target.TryGetValue(pair.Key, out current) || value > current)
                {
                    target[pair.Key] = value;
                }
            }
        }

        private static Mob CloneMobScaled(Mob source, string sourceKey, float scale)
        {
            Mob mob = new Mob(source.location);
            SetProp(mob, "prefabName", string.IsNullOrEmpty(source.prefabName) ? sourceKey : source.prefabName);
            SetProp(mob, "selectMethod", source.selectMethod);
            SetProp(mob, "density", new MinMax(source.density.min * scale, source.density.max * scale));
            SetProp(mob, "width", source.width);
            SetProp(mob, "height", source.height);
            SetProp(mob, "paddingX", source.paddingX);
            SetProp(mob, "sampleBehaviour", source.sampleBehaviour);
            SetProp(mob, "doAvoidPoints", source.doAvoidPoints);
            SetProp(mob, "dontRelaxChildren", source.dontRelaxChildren);
            SetProp(mob, "avoidRadius", source.avoidRadius);
            return mob;
        }

        private static void SetProp(object obj, string name, object value)
        {
            if (obj == null) throw new ArgumentNullException("obj");
            PropertyInfo prop = null;
            Type type = obj.GetType();
            while (type != null && prop == null)
            {
                prop = type.GetProperty(name, Flags | BindingFlags.DeclaredOnly);
                type = type.BaseType;
            }
            if (prop == null)
            {
                throw new MissingMemberException(obj.GetType().FullName, name);
            }
            prop.SetValue(obj, value, null);
        }
    }
}
