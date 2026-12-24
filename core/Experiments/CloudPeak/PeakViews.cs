// The eyes the mountain is looked at from (brief 312): off at sea by distance and bearing, on the quay, along the way by height, in the lift's basket and on the top.
using System;
using UnityEngine;

public static class PeakViews
{
    public static PeakDrawn Of(string name, Vector2 centre)
    {
        var (eye, yaw, pitch) = Eye(name);
        return new PeakDrawn(centre, eye, yaw, pitch);
    }

    static (Vector3, float, float) Toward(Vector3 eye, Vector3 at)
    {
        var d = at - eye;
        return (eye, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, Mathf.Atan2(d.y, new Vector2(d.x, d.z).magnitude) * Mathf.Rad2Deg);
    }

    static (Vector3, float, float) Sea(float km, float bearing, float pitch)
    {
        var p = CloudPeakGround.Compass(bearing) * km * 1000f;
        return (new Vector3(p.x, 2.5f, p.y), Mathf.Repeat(bearing + 180f, 360f), pitch);
    }

    static (Vector3, float, float) OnTheWay(float height, float turned, float pitch)
    {
        var way = CloudPeakWay.Made;
        int i = way.line.FindIndex(p => p.y >= height);
        var d = way.line[Mathf.Min(i + 2, way.line.Count - 1)] - way.line[i];
        return (way.line[i] + Vector3.up * 1.65f, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg + turned, pitch);
    }

    static float Thickest(float from, float to)
    {
        float best = from, most = 0f;
        foreach (var p in CloudPeakWay.Made.line)
        {
            if (p.y < from || p.y > to) continue;
            float sum = 0f;
            for (int k = 0; k < 24; k++)
            {
                var at = new Vector2(p.x, p.z) + CloudPeakGround.Compass(k * 45f) * (8f + 10f * (k / 8));
                sum += PeakDrawn.Woods(at, CloudPeakGround.Natural(at));
            }
            if (sum <= most) continue;
            most = sum;
            best = p.y;
        }
        return best;
    }

    static (Vector3, float, float) Eye(string name)
    {
        var out2 = CloudPeakGround.Compass(CloudPeakGround.LiftBearing);
        Vector3 out3 = new(out2.x, 0f, out2.y), side = new(out2.y, 0f, -out2.x);
        float outward = CloudPeakGround.LiftBearing;
        if (name.StartsWith("climb-")) return OnTheWay(float.Parse(name[6..], System.Globalization.CultureInfo.InvariantCulture), 6f, 3f);
        switch (name)
        {
            case "sea-100": return Sea(100f, 74f, 0.8f);
            case "sea-60": return Sea(60f, 74f, 1.5f);
            case "sea-25": return Sea(25f, 20f, 3f);
            case "sea-8": return Sea(8f, 0f, 9f);
            case "sea-2": return Sea(3.4f, 336f, 21f);
            case "quay": return (out3 * (CloudPeakGround.BayShore + 32f) - side * 1.2f + Vector3.up * 3.2f, outward + 180f, 33f);
            case "shelf": return Toward(out3 * 1440f + side * 26f + Vector3.up * 6.9f, PeakDrawn.LiftFoot(0) + Vector3.up * 40f);
            case "wood": return OnTheWay(Thickest(60f, 700f), 0f, 9f);
            case "wood-back": return Toward(OnTheWay(168f, 0f, 0f).Item1, out3 * (CloudPeakGround.BayShore + 60f));
            case "landing": return Toward(PeakDrawn.LiftFoot(1) - out3 * 17f + side * 11f + Vector3.up * 1.9f, PeakDrawn.LiftFoot(1) - side * 3f + out3 * 1f + Vector3.up * 3.4f);
            case "moss": return OnTheWay(Thickest(1230f, 1480f), 0f, 8f);
            case "grey": return OnTheWay(1700f, 6f, 3f);
            case "ridge": return OnTheWay(1985f, 10f, 12f);
            case "out": return OnTheWay(2130f, 75f, -5f);
            case "basket": return (Vector3.Lerp(PeakDrawn.LiftFoot(2), PeakDrawn.LiftHead(2), 0.86f) + out3 * 12f, outward - 48f, -4f);
            case "top": return (new Vector3(0f, CloudPeakGround.Natural(new Vector2(-30f, 20f)) + 30f, 0f) + new Vector3(-30f, 0f, 20f), 293f, -6f);
            case "top-east": return (new Vector3(30f, CloudPeakGround.Natural(new Vector2(30f, 20f)) + 30f, 20f), 74f, -4f);
        }
        throw new ArgumentException($"no view {name}");
    }
}
