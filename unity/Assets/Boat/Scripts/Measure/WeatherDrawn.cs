using System.Globalization;
using UnityEngine;

// The weather a view really drew, in a line: the wind and the swell, the sky overhead, the nearest storm built and the fog.
public static class WeatherDrawn
{
    public static string Said(Sky sky, Sea sea, Vector3 eye)
    {
        var inv = CultureInfo.InvariantCulture;
        string wind = sea != null ? string.Format(inv, "wind {0:0.00} gusts {1:0.00} swell {2:0.0} m", sea.weather.windStrength, sea.weather.gusts, sea.weather.swellHeight) : "no sea";
        if (sky == null) return wind + "; no sky";
        var h = sky.Here;
        string here = string.Format(inv, "cloud {0:0.00} deck {1:0.00} tops {2:0.00} veils {3:0.00}/{4:0.00} stratus {5:0.00} cirrus {6:0.00} rain {7:0.00} storm overhead {8:0.00}",
            h.humidity, h.overcast, h.tops, h.high, h.mid, h.stratus, h.cirrus, Mathf.Max(h.Rain, h.rainSheet), h.storm);
        string fog = sky.FogLook > 0f ? string.Format(inv, "; fog {0:0.00}, seen {1:0} m", sky.FogLook, sky.FogSeen) : "";
        return $"{wind}; {here}; {NearestStorm(sky, new Vector2(eye.x, eye.z))}{fog}";
    }

    static string NearestStorm(Sky sky, Vector2 at)
    {
        var s = sky.Systems;
        float best = float.MaxValue, built = 0f, size = 0f;
        Vector2 way = Vector2.zero;
        for (int i = 0; i < s.cellCount; i++)
        {
            var c = s.cells[i];
            if (!c.fate || c.intensity < 0.3f || (c.at - at).magnitude >= best) continue;
            best = (c.at - at).magnitude; way = c.at - at; built = c.intensity; size = 0.75f;
        }
        for (int i = 0; i < Storms.Count(s); i++)
        {
            var site = s.sites[i];
            if (site.towers < 0.3f || (site.at - at).magnitude >= best) continue;
            best = (site.at - at).magnitude; way = site.at - at; built = site.towers; size = site.size;
        }
        if (best > 60000f) return "no storm within 60 km";
        float bearing = Mathf.Repeat(Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg, 360f);
        return string.Format(CultureInfo.InvariantCulture, "nearest storm {0:0.0} km at {1:0} deg, built {2:0.00}, size {3:0.00}", best / 1000f, bearing, built, size);
    }
}
