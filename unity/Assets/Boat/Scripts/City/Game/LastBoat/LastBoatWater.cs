using System.Collections.Generic;
using UnityEngine;

// The water the last boat comes home over (-last-boat), as plain sums: the good way in (home, a LeadingLine from the open sea through the gap to the low lamp's place), how far out along it the reef and his waiting place lie, where it breaks for a canoe, where he goes ashore, and whether a lamp is hidden from him by the ground, a house or a palm (BoatPalm; its glow stands a little over the flame, so a brow just before it does not hide it). The ground's height and the houses are asked, the palms given; nothing else is known of the island.
public sealed class LastBoatWater
{
    public const float Eye = 0.9f, Breaks = 0.95f, Aground = 0.35f, OutBeyond = 45f, InsideBy = 14f, SightStep = 2f, SightFrom = 1.5f, RoofHigh = 3.4f, Glow = 0.9f;

    public readonly LeadingLine home;
    public readonly float reef, outside;
    public readonly Vector2 landing;
    public readonly System.Func<Vector2, float> height;
    public readonly IReadOnlyList<BoatPalm> palms;
    readonly System.Func<Vector2, bool> housed;

    public LastBoatWater(LeadingLine home, Vector2 gap, System.Func<Vector2, float> height, System.Func<Vector2, bool> housed = null, IReadOnlyList<BoatPalm> palms = null)
    {
        this.home = home;
        this.height = height;
        this.housed = housed;
        this.palms = palms;
        reef = Seaward(gap);
        outside = reef + OutBeyond;
        landing = home.near;
        for (float s = 0f; s < reef; s += 0.5f)
        {
            landing = home.At(s);
            if (height(landing) < -Aground) break;
        }
    }

    public float Seaward(Vector2 at) => Vector2.Dot(at - home.near, home.Seaward);

    public float Aside(Vector2 at) => home.Aside(at);

    public Vector2 Place(float seaward, float aside)
    {
        var way = home.Seaward;
        return home.near + way * seaward + new Vector2(way.y, -way.x) * aside;
    }

    public bool Inside(Vector2 at) => Seaward(at) < reef - InsideBy;

    public bool Shoal(Vector2 from, Vector2 way, float metres)
    {
        for (float t = 0f; t <= metres; t += 1f)
        {
            var p = from + way * t;
            if (!Inside(p) && height(p) > -Breaks) return true;
        }
        return false;
    }

    public static Vector2 OnRow(LeadingLine line, LastBoatWater water, float seaward)
    {
        var way = line.Seaward;
        float gains = Vector2.Dot(way, water.home.Seaward);
        if (gains < 0.2f) return water.Place(seaward, water.Aside(line.near) > 0f ? 1e3f : -1e3f);
        return line.near + way * ((seaward - water.Seaward(line.near)) / gains);
    }

    public bool Sees(Vector2 eye, Vector2 lamp, float lampHigh)
    {
        var way = eye - lamp;
        float far = way.magnitude;
        if (far < 1f) return true;
        for (float t = SightFrom; t < far; t += SightStep)
        {
            var p = lamp + way * (t / far);
            float ground = height(p), ray = Mathf.Lerp(lampHigh + Glow, Eye, t / far);
            if (ground > ray) return false;
            if (housed != null && ground > 0f && ray < ground + RoofHigh && housed(p)) return false;
        }
        for (int k = 0; palms != null && k < palms.Count; k++)
            if (palms[k].Hides(lamp, lampHigh, eye, Eye)) return false;
        return true;
    }
}
