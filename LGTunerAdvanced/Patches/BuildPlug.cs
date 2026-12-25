using GTFO.API;
using HarmonyLib;
using LevelGeneration;
using LevelGeneration.Core;
using LGTunerAdvanced.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace LGTunerAdvanced.Patches;

[HarmonyPatch]
internal class BuildPlugPatch
{
    [HarmonyPatch(typeof(LG_BuildPlugBaseJob), nameof(LG_BuildPlugBaseJob.SpawnPlug))]
    [HarmonyPrefix]
    [HarmonyWrapSafe]
    private static void Prefix(LG_Plug plug, ref GameObject prefab) {
        if (plug == null) return;

        if (DoOverridePlug(plug.m_linksFrom, plug, false, ref prefab)) return;
        if (DoOverridePlug(plug.m_linksTo, plug, true, ref prefab)) return;
    }

    [HarmonyPatch(typeof(LG_BuildPlugJob), nameof(LG_BuildPlugJob.Build))]
    [HarmonyPrefix]
    [HarmonyWrapSafe]
    private static bool Prefix(LG_BuildPlugJob __instance)
    {
        LG_Plug plug = __instance.m_plug;
        if (plug.ExpanderStatus == LG_ZoneExpanderStatus.Connected || plug.m_isZoneSource) return true;
        LG_Area area = plug.m_linksFrom;
        LG_Zone zone = area.m_zone;
        if (!LoadLevelGenerationData.TryGrabGeoOverride(zone, area.m_geomorph.m_tile.m_shape.m_gridPosition, out GeoOverride geoOverride))
            return true;

        string prefabPath = plug.m_dir switch {
            LG_PlugDir.Up => geoOverride.NorthPlug,
            LG_PlugDir.Right => geoOverride.EastPlug,
            LG_PlugDir.Down => geoOverride.SouthPlug,
            LG_PlugDir.Left => geoOverride.WestPlug,
            _ => string.Empty,
        };

        if (prefabPath == "") return true;

        GameObject prefab = AssetAPI.GetLoadedAsset(prefabPath).Cast<GameObject>();
        if (prefab == null)
        {
            Plugin.L.LogError($"Could not replace plug because {prefabPath} did not exist.");
            return true;
        }
        GameObject placed = GameObject.Instantiate(prefab, plug.transform.position, plug.transform.rotation);
        placed.transform.SetParent(plug.transform, true);
        LG_Factory.FindAndBuildSelectorsAndSpawners(placed, __instance.m_rnd.Random.NextSubSeed());
        __instance.ProcessDivider(plug, placed, false, __instance.m_rnd.Random.NextSubSeed());
        plug.m_wasProcessed = true;

        Plugin.L.LogMessage($"Not connected plug prefab replaced with: {prefabPath}");

        return true;
    }

    private static bool DoOverridePlug(LG_Area area, LG_Plug plug, bool isReverse, ref GameObject prefab)
    {
        if (area == null || area.m_zone == null) return false;

        LG_Zone zone = area.m_zone;
        LG_GridPosition position = area.m_geomorph.m_tile.m_shape.m_gridPosition;

        if (LoadLevelGenerationData.TryGrabGeoOverride(zone, position, out GeoOverride geoOverride))
            return DoGeo(plug, ref prefab, geoOverride, isReverse);

        return false;
    }

    private static bool DoGeo(LG_Plug plug, ref GameObject prefab, GeoOverride geoOverride, bool isReverse)
    {
        string newPlugLink = (plug.m_dir, isReverse) switch
        {
            (LG_PlugDir.Up, false) => geoOverride.NorthPlug,
            (LG_PlugDir.Right, false) => geoOverride.EastPlug,
            (LG_PlugDir.Down, false) => geoOverride.SouthPlug,
            (LG_PlugDir.Left, false) => geoOverride.WestPlug,
            (LG_PlugDir.Up, true) => geoOverride.SouthPlug,
            (LG_PlugDir.Right, true) => geoOverride.WestPlug,
            (LG_PlugDir.Down, true) => geoOverride.NorthPlug,
            (LG_PlugDir.Left, true) => geoOverride.EastPlug,
            _ => ""
        };

        if (newPlugLink == "") { return false; }

        GameObject plugPrefab = AssetAPI.GetLoadedAsset(newPlugLink).Cast<GameObject>();
        prefab = plugPrefab;
        Plugin.L.LogMessage($"Plug prefab replaced with: {newPlugLink}");

        return true;
    }
}
