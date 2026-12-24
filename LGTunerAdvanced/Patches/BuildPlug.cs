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
        LG_Zone fromZone = plug.m_linksFrom.m_zone;
        LG_Zone toZone = plug.m_linksTo.m_zone;
        LG_GridPosition positionFrom = plug.m_linksFrom.m_geomorph.m_tile.m_shape.m_gridPosition;
        LG_GridPosition positionTo = plug.m_linksTo.m_geomorph.m_tile.m_shape.m_gridPosition;

        if (LoadLevelGenerationData.TryGrabGeoOverride(fromZone, positionFrom, out GeoOverride geoOverrideFrom))
        {
            if (DoGeo(plug, ref prefab, geoOverrideFrom, false))
                return;
        }

        if (LoadLevelGenerationData.TryGrabGeoOverride(toZone, positionTo, out GeoOverride geoOverrideTo))
        {
            if (DoGeo(plug, ref prefab, geoOverrideTo, true))
                return;
        }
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
