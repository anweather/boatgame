using System;
using UnityEngine;

// A site ground (D56): a hand-shaped ground's heights in its own frame, carried into an island's shape at a place and a turn, kept exact inside its kept bounds (a rectangle with rounded corners, in the site's frame) and blended into the island's own ground over its blend width outside them; where it is a whole island's it also says how far inland a place is and where fresh water stands (inland, wet); plain sums, any thread.
public sealed class SiteGround
{
    public readonly Func<float, float, float> height;
    public readonly Vector2 keptMin, keptMax;
    public readonly float corner, blend, turn;
    public readonly Vector2 place;
    public Func<float, float, float> inland;
    public Func<float, float, bool> wet;
    readonly float cos, sin;

    public SiteGround(Func<float, float, float> height, Vector2 keptMin, Vector2 keptMax, float corner, float blend, Vector2 place, float turn)
    {
        if (keptMax.x <= keptMin.x || keptMax.y <= keptMin.y) throw new ArgumentException("the kept bounds are empty");
        if (blend <= 0f) throw new ArgumentException("the blend needs a width");
        this.height = height;
        this.keptMin = keptMin;
        this.keptMax = keptMax;
        this.corner = Mathf.Clamp(corner, 0f, 0.5f * Mathf.Min(keptMax.x - keptMin.x, keptMax.y - keptMin.y));
        this.blend = blend;
        this.place = place;
        this.turn = turn;
        cos = Mathf.Cos(turn * Mathf.Deg2Rad);
        sin = Mathf.Sin(turn * Mathf.Deg2Rad);
    }

    public Vector2 ToSite(Vector2 island)
    {
        var d = island - place;
        return new Vector2(d.x * cos + d.y * sin, -d.x * sin + d.y * cos);
    }

    public Vector2 ToIsland(Vector2 site) => place + new Vector2(site.x * cos - site.y * sin, site.x * sin + site.y * cos);

    public Vector2 SiteWay(Vector2 islandWay) => new(islandWay.x * cos + islandWay.y * sin, -islandWay.x * sin + islandWay.y * cos);

    public Vector2 IslandWay(Vector2 siteWay) => new(siteWay.x * cos - siteWay.y * sin, siteWay.x * sin + siteWay.y * cos);

    public float Outside(Vector2 site)
    {
        var mid = (keptMin + keptMax) * 0.5f;
        var half = (keptMax - keptMin) * 0.5f;
        float qx = Mathf.Abs(site.x - mid.x) - (half.x - corner), qz = Mathf.Abs(site.y - mid.y) - (half.y - corner);
        float ox = Mathf.Max(qx, 0f), oz = Mathf.Max(qz, 0f);
        return Mathf.Sqrt(ox * ox + oz * oz) + Mathf.Min(Mathf.Max(qx, qz), 0f) - corner;
    }

    public static float WeightAt(float outside, float blend)
    {
        if (outside <= 0f) return 1f;
        if (outside >= blend) return 0f;
        float t = outside / blend;
        return 1f - t * t * (3f - 2f * t);
    }

    public float Weight(Vector2 island) => WeightAt(Outside(ToSite(island)), blend);

    public bool Keeps(Vector2 island) => Outside(ToSite(island)) <= 0f;

    public bool Reaches(Vector2 island) => Outside(ToSite(island)) < blend;

    public float SiteHeight(Vector2 island)
    {
        var s = ToSite(island);
        return height(s.x, s.y);
    }

    public bool Wet(Vector2 island)
    {
        if (wet == null || !Keeps(island)) return false;
        var s = ToSite(island);
        return wet(s.x, s.y);
    }

    public float Inland(Vector2 island, float own)
    {
        if (inland == null || !Keeps(island)) return own;
        var s = ToSite(island);
        return inland(s.x, s.y);
    }

    public float Blended(Vector2 island, Func<Vector2, float> own)
    {
        var s = ToSite(island);
        float w = WeightAt(Outside(s), blend);
        if (w >= 1f) return height(s.x, s.y);
        if (w <= 0f) return own(island);
        return w * height(s.x, s.y) + (1f - w) * own(island);
    }

    public Vector2[] Outline(float step, float grow = 0f)
    {
        var points = new System.Collections.Generic.List<Vector2>();
        var mid = (keptMin + keptMax) * 0.5f;
        var half = (keptMax - keptMin) * 0.5f - new Vector2(corner, corner);
        float round = corner + grow;
        var corners = new[] { new Vector2(1f, 1f), new Vector2(-1f, 1f), new Vector2(-1f, -1f), new Vector2(1f, -1f) };
        for (int c = 0; c < 4; c++)
        {
            var at = mid + new Vector2(corners[c].x * half.x, corners[c].y * half.y);
            float from = 90f * c;
            int arc = Mathf.Max(2, Mathf.CeilToInt(round * Mathf.PI * 0.5f / step));
            for (int k = 0; k <= arc; k++)
            {
                float a = (from + 90f * k / arc) * Mathf.Deg2Rad;
                points.Add(ToIsland(at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * round));
            }
        }
        points.Add(points[0]);
        return points.ToArray();
    }
}
