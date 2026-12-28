// The eyes the sleeping hills are looked at from (brief 407): off at sea by distance and bearing, in the cove, at the sea cave, at the hole's edge, on the back, on a beach.
using System;
using UnityEngine;

public static class HillViews
{
    static Vector2 Compass(float bearing) => new(Mathf.Sin(bearing * Mathf.Deg2Rad), Mathf.Cos(bearing * Mathf.Deg2Rad));

    public static HillDrawn Of(string name, int seed)
    {
        var parts = name.Split('-');
        var hill = new SleepingHill(seed, SleepingHillProgram.SizeOf(parts[0]));
        var (eye, yaw, pitch) = Eye(hill, parts[1], parts.Length > 2 ? float.Parse(parts[2]) : 0f);
        return new HillDrawn(hill, eye, yaw, pitch);
    }

    static (Vector3, float, float) Toward(Vector3 eye, Vector3 at)
    {
        var d = at - eye;
        return (eye, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, Mathf.Atan2(d.y, new Vector2(d.x, d.z).magnitude) * Mathf.Rad2Deg);
    }

    static Vector3 On(SleepingHill hill, Vector2 p, float up) => new(p.x, Mathf.Max(0f, hill.Height(p)) + up, p.y);

    static (Vector3, float, float) Sea(SleepingHill hill, float metres, float bearing, float pitch)
    {
        var way = Compass(bearing);
        float shore = 0f;
        for (float r = hill.reach; r > 0f && shore == 0f; r -= 5f) if (hill.Height(way * r) > 0f) shore = r;
        var p = way * (shore + metres);
        return (new Vector3(p.x, 2.6f, p.y), Mathf.Repeat(bearing + 180f, 360f), pitch);
    }

    static (Vector3, float, float) Eye(SleepingHill hill, string name, float bearing)
    {
        var way = Compass(bearing);
        switch (name)
        {
            case "sea25": return Sea(hill, 25000f - hill.halfWide, bearing, 1.2f);
            case "sea8": return Sea(hill, 8000f - hill.halfWide, bearing, 3f);
            case "sea3": return Sea(hill, 3000f, bearing, 8f);
            case "sea2": return Sea(hill, 2000f, bearing, 6f);
            case "sea300": return Sea(hill, 300f, bearing, 14f);
            case "back":
                for (float r = hill.reach; r > 0f; r -= 10f)
                    if (hill.Height(hill.middle + way * r) > 0.9f * hill.peak) return (On(hill, hill.middle + way * (r + 4f), 1.7f), bearing, -9f);
                break;
            case "tarn": return Toward(On(hill, hill.lake + way * (hill.lakeLong + 60f), 1.7f), new Vector3(hill.lake.x, hill.lakeLevel, hill.lake.y));
            case "sink":
                var s = hill.sinks[0];
                return Toward(On(hill, s.at + way * s.reach * 1.1f, 1.7f), new Vector3(s.at.x, hill.Height(s.at), s.at.y));
            case "spring":
                var from = hill.springs[0];
                return Toward(new Vector3(from.toSea.x, 1.9f, from.toSea.y) + new Vector3(from.toSea.x - from.at.x, 0f, from.toSea.y - from.at.y).normalized * 16f, On(hill, from.at, 3f));
            case "cove": return Toward(Ways(-235f, 3.4f, -96f), Ways(-60f, 12f, -95f));
            case "coveup": return Toward(Ways(-300f, 3f, -110f), Ways(-60f, 100f, -40f));
            case "incove": return Toward(Ways(-150f, 6.4f, -101f), Ways(-60f, 8f, -93f));
            case "cave": return Toward(Ways(-74f, 2.6f, -7f), Ways(0f, 6f, -2f));
            case "gate": return Toward(Ways(405f, 2.6f, -300f), Ways(409f, 12f, -205f));
            case "cape": return Toward(Ways(-620f, 2.6f, -560f), Ways(220f, 90f, 40f));
            case "hole": return Toward(OnHole(0.5f, -8.9f, 1.7f), Hole(0f, -80f, 62f));
            case "holefar": return Toward(OnHole(-20f, 24f, 1.7f), Hole(1f, -1f, -3f));
        }
        throw new ArgumentException($"no view {name}");

        Vector3 Ways(float x, float y, float z)
        {
            var p = HillCape.OnIsland(x, z);
            return new Vector3(p.x, y, p.y);
        }

        Vector3 Hole(float x, float up, float z) => new(HillCape.Pins[0].at.x + x, HillCape.Pins[0].height + up, HillCape.Pins[0].at.y + z);

        Vector3 OnHole(float x, float z, float up) => On(hill, HillCape.Pins[0].at + new Vector2(x, z), up);
    }
}
