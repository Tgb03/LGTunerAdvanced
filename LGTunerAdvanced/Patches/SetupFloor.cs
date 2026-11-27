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
using XXHashing;

namespace LGTunerAdvanced.Patches;
/*
[HarmonyPatch(typeof(LG_SetupFloor), nameof(LG_SetupFloor.Build))]
internal class SetupFloor
{
    [HarmonyPrefix]
    [HarmonyWrapSafe]
    private static bool SetupFloorBuildPrefix(LG_SetupFloor __instance, ref bool __result)
    {
        if (!LoadLevelGenerationData.TryGrabLastQueried(out LevelGenerationOverride levelOverride))
        {
            Plugin.L.LogWarning("Could not override Elevator because entry does not exist for LevelLayoutID of level");
            return true;
        }

        if (!levelOverride.TryGrabGeoAtPos(new LG_GridPosition(0, 0), __instance.m_floor.m_dimensions[0], out GeoOverride geoOverride))
        {
            Plugin.L.LogWarning("Could not override Elevator Geomorph because entry does not contain geoOverride for (0, 0)");
            return true;
        }

        var tempPrefab = AssetAPI.GetLoadedAsset(geoOverride.Geomorph)?.Cast<GameObject>();
        if (tempPrefab == null)
        {
            Plugin.L.LogError("Failed to load geomorph as GameObject when setting up elevator tile.");
            return true;
        }

        XXHashSequence sequence = GetSequence(__instance);
        LG_FloorTransition floorTransition = GOUtil.SpawnChildAndGetComp<LG_FloorTransition>(tempPrefab, __instance.m_position, __instance.m_rotation);
        floorTransition.m_geoPrefab = tempPrefab;
        floorTransition.SetupAreas(sequence.NextSubSeed());
        floorTransition.SetPlaced();
        __instance.m_floor.Setup(sequence.NextSubSeed(), LG_FloorType.StartFloor, Builder.ComplexResourceSetBlock.LevelGenConfig.TransitionDirection, floorTransition);
        foreach (var dimension in __instance.m_floor.m_dimensions)
        {
            __instance.m_floor.InjectJobs(dimension.DimensionIndex);
        }
        LG_Factory.InjectJob(new LG_BuildFloorJob(__instance.m_floor), LG_Factory.BatchName.BuildFloors);

        __result = true;
        return false;
    }

    private static XXHashSequence GetSequence(LG_SetupFloor setup) {
        uint x = 0;
        if (Builder.LayerBuildDatas[0].m_zoneBuildDatas != null && Builder.LayerBuildDatas[0].m_zoneBuildDatas.Count > 0)
        {
            x = (uint)Builder.LayerBuildDatas[0].m_zoneBuildDatas[0].SubSeed;
        }
        return new XXHashSequence(setup.m_rnd.Seed.SubSeed(x));
    }
}
*/