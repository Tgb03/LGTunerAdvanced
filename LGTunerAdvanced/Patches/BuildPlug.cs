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

[HarmonyPatch(typeof(LG_BuildPlugBaseJob), nameof(LG_BuildPlugBaseJob.SpawnPlug))]
internal class BuildPlugPatch
{
    [HarmonyPrefix]
    [HarmonyWrapSafe]
    private static void Prefix(LG_Plug plug, ref GameObject prefab) {
        if (plug == null) return;

        if (DoOverridePlug(plug.m_linksFrom, plug, false, ref prefab)) return;
        if (DoOverridePlug(plug.m_linksTo, plug, true, ref prefab)) return;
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
