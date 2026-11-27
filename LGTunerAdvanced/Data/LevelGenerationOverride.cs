using AirNavigation;
using Expedition;
using GameData;
using LevelGeneration;
using LevelGeneration.Core;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using UnityEngine;

namespace LGTunerAdvanced.Data;

[Serializable]
internal class LevelGenerationOverride
{
    public uint LevelLayoutID;
    public List<ZoneOverride> ZoneOverrides = [];
    public List<GeoOverride> GeoOverrides = [];
    public List<Complex> ExtraComplexResourceToLoad = [];

    public bool TryGrabGeoAtPos(LG_GridPosition position, Dimension dimension, out GeoOverride result)
    {
        Vector2Int gridCenter = new Vector2Int(
            dimension.Grid.m_sizeX / 2,
            dimension.Grid.m_sizeZ / 2
            );
        return TryGrabGeoAtPos(position, gridCenter, out result);
    }

    public bool TryGrabGeoAtPos(LG_GridPosition position, Vector2Int cellGridCenter, out GeoOverride result)
    {
        foreach (var geoOverride in GeoOverrides)
        {
            if (geoOverride.Position.x == position.x - cellGridCenter.x && geoOverride.Position.z == position.z - cellGridCenter.y) {
                result = geoOverride;
                return true;
            }
        }

        result = null;
        return false;
    }
}

[Serializable]
internal class ZoneOverride
{
    public bool IgnoreZone = false;
    public List<AreaOverride> AreaOverrides = [];
}

[Serializable]
internal class AreaOverride
{
    public LG_GridPosition PreviousCellPosition;
    public int PreviousCellInternalAreaID;
    public int LG_ExpanderID;
}

[Serializable]
internal class GeoOverride
{
    public LG_GridPosition Position;
    public string Geomorph;
    public GeoRotation Rotation;
    public int Altitude;
    public string NorthPlug = "";
    public string EastPlug = "";
    public string SouthPlug = "";
    public string WestPlug = "";
}

[Serializable]
internal enum GeoRotation
{
    Forwards,
    Right,
    Backwards,
    Left,
}

internal class GeoRotationConverter : JsonConverter<GeoRotation>
{
    public override GeoRotation Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        switch (reader.TokenType)
        {
            case JsonTokenType.String:
                return FromString(reader.GetString());

            case JsonTokenType.Number:
                return FromDegrees(reader.GetDouble());

            default:
                throw new JsonException(
                    $"Unexpected token {reader.TokenType} when parsing {nameof(GeoRotation)}.");
        }
    }

    public override void Write(Utf8JsonWriter writer, GeoRotation value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString());
    }

    private static GeoRotation FromString(string text)
    {
        text = text?.Trim();

        if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double degrees))
            return FromDegrees(degrees);

        if (Enum.TryParse(text, ignoreCase: true, out GeoRotation result) && Enum.IsDefined(typeof(GeoRotation), result))
            return result;

        throw new JsonException($"'{text}' is not a valid {nameof(GeoRotation)}.");
    }

    private static GeoRotation FromDegrees(double degrees)
    {
        double normalized = ((degrees % 360) + 360) % 360;

        return normalized switch
        {
            0 => GeoRotation.Forwards,
            1 => GeoRotation.Right,
            90 => GeoRotation.Right,
            180 => GeoRotation.Backwards,
            2 => GeoRotation.Backwards,
            270 => GeoRotation.Left,
            3 => GeoRotation.Left,
            _ => throw new JsonException($"{degrees} is not a valid {nameof(GeoRotation)}; expected a multiple of 90.")
        };
    }
}