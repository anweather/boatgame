// Where the first two things between two stand on the home island (-between-two), found from the ground and its palms alone, the same on every machine: a beach to carry a coal along, from a fire to a bare beacon, and a straight way through a grove of the island's own palms to carry a mast through, with trunks close by on both sides and none on it. A place is let be where the village, its dock and its path are.
using System.Collections.Generic;
using UnityEngine;

public sealed class BetweenSites
{
    public const float CoalWay = 56f, MastWay = 26f, Low = 0.9f, High = 6f, Steep = 0.35f, Clear = 0.75f, Close = 3f, ClearAtEnds = 3.2f, Step = 2f, From = 40f, To = 190f, NutUnder = 0.55f, CoalHigh = 0.42f, BeaconHigh = 0.7f, BeachTo = 3.5f, FromTheGrove = 8f, Beside = 1.3f;
    public const int Bearings = 48, MostPalms = 8, FewestPalms = 3;

    public struct Trunk
    {
        public Vector3 foot;
        public float height;
        public Vector2 crown;
    }

    public Vector3 fire, beacon, mast, along, crutches;
    public readonly List<Vector3> palms = new(), nuts = new();
    public bool coal, grove;

    public static BetweenSites On(Vector2 village, System.Func<Vector2, float> height, System.Func<Vector2, bool> taken, IReadOnlyList<Trunk> trunks)
    {
        var sites = new BetweenSites();
        bool Fair(Vector2 p, out float h)
        {
            h = height(p);
            return h > Low && h < High && !taken(p) && Mathf.Abs(height(p + Vector2.right * 1.5f) - height(p - Vector2.right * 1.5f)) < Steep * 3f && Mathf.Abs(height(p + Vector2.up * 1.5f) - height(p - Vector2.up * 1.5f)) < Steep * 3f;
        }
        bool Way(Vector2 a, Vector2 way, float far, float least)
        {
            for (float s = 0f; s <= far + 0.01f; s += Step)
                if (!Fair(a + way * s, out _)) return false;
            return Apart(trunks, a, a + way * far) >= least;
        }
        sites.FindsTheGrove(village, height, Way, trunks);
        sites.FindsTheBeach(village, height, Way, trunks);
        return sites;
    }

    static float Off(Vector2 a, Vector2 b, Vector2 p, out float t)
    {
        var way = b - a;
        t = Vector2.Dot(p - a, way) / Mathf.Max(1e-4f, way.sqrMagnitude);
        return (a + way * Mathf.Clamp01(t) - p).magnitude;
    }

    static float Apart(IReadOnlyList<Trunk> trunks, Vector2 a, Vector2 b)
    {
        float least = float.MaxValue;
        foreach (var k in trunks) least = Mathf.Min(least, Off(a, b, new Vector2(k.foot.x, k.foot.z), out _));
        return least;
    }

    delegate bool WayIs(Vector2 a, Vector2 way, float far, float least);

    void FindsTheGrove(Vector2 village, System.Func<Vector2, float> height, WayIs fair, IReadOnlyList<Trunk> trunks)
    {
        var (best, from, way) = (0f, default(Vector2), default(Vector2));
        foreach (var k in trunks)
        {
            var foot = new Vector2(k.foot.x, k.foot.z);
            float far = (foot - village).magnitude;
            if (far < From || far > To) continue;
            for (int b = 0; b < Bearings; b++)
            {
                Vector2 w = Toward(b / 2), a = foot + new Vector2(w.y, -w.x) * (b % 2 == 0 ? -Beside : Beside) - w * (MastWay * 0.5f);
                float score = Lined(trunks, a, a + w * MastWay) - far * 0.01f;
                if (score <= best || Mathf.Abs(height(a) - height(a + w * MastWay)) > 3f || !fair(a - w * (MastByTwo.Long * 0.5f), w, MastWay + MastByTwo.Long, Clear)) continue;
                (best, from, way, grove) = (score, a, w, true);
            }
        }
        if (!grove) return;
        var to = from + way * MastWay;
        (mast, crutches, along) = (new Vector3(from.x, height(from), from.y), new Vector3(to.x, height(to), to.y), new Vector3(way.x, 0f, way.y));
        var near = new List<(float t, Trunk k)>();
        foreach (var k in trunks)
            if (Off(from, to, new Vector2(k.foot.x, k.foot.z), out float t) < Close && t is > 0f and < 1f) near.Add((t, k));
        near.Sort((p, q) => p.t.CompareTo(q.t));
        for (int i = 0; i < near.Count && i < MostPalms; i++)
        {
            var k = near[i].k;
            palms.Add(k.foot);
            nuts.Add(new Vector3(k.crown.x, k.foot.y + k.height - NutUnder, k.crown.y));
        }
    }

    static float Lined(IReadOnlyList<Trunk> trunks, Vector2 a, Vector2 b)
    {
        int left = 0, right = 0;
        foreach (var k in trunks)
        {
            var p = new Vector2(k.foot.x, k.foot.z);
            if (Off(a, b, p, out float t) > Close || t is <= 0f or >= 1f) continue;
            if ((b.x - a.x) * (p.y - a.y) - (b.y - a.y) * (p.x - a.x) > 0f) left++;
            else right++;
        }
        return left + right < FewestPalms ? 0f : Mathf.Min(MostPalms, left + right) + 2f * Mathf.Min(2, Mathf.Min(left, right));
    }

    void FindsTheBeach(Vector2 village, System.Func<Vector2, float> height, WayIs fair, IReadOnlyList<Trunk> trunks)
    {
        for (float r = From; r < To && !coal; r += 5f)
            for (int k = 0; k < Bearings && !coal; k++)
            {
                var from = village + Toward(k) * r;
                if (Open(from, height, trunks)) FindsTheWay(from, village, height, fair, trunks);
            }
    }

    static bool Open(Vector2 at, System.Func<Vector2, float> height, IReadOnlyList<Trunk> trunks) => height(at) is >= Low and <= BeachTo && Apart(trunks, at, at) >= ClearAtEnds;

    bool FarFromTheGrove(Vector2 from, Vector2 to) => !grove || Off(from, to, new Vector2(mast.x, mast.z), out _) >= FromTheGrove && Off(from, to, new Vector2(crutches.x, crutches.z), out _) >= FromTheGrove;

    void FindsTheWay(Vector2 from, Vector2 village, System.Func<Vector2, float> height, WayIs fair, IReadOnlyList<Trunk> trunks)
    {
        for (int w = 0; w < Bearings; w++)
        {
            Vector2 way = Toward(w), to = from + way * CoalWay;
            if ((to - village).magnitude < From || !Open(to, height, trunks) || !FarFromTheGrove(from, to) || !fair(from, way, CoalWay, Clear)) continue;
            coal = true;
            fire = new Vector3(from.x, height(from) + CoalHigh, from.y);
            beacon = new Vector3(to.x, height(to) + BeaconHigh, to.y);
            return;
        }
    }

    static Vector2 Toward(int bearing) => new(Mathf.Sin(bearing * 2f * Mathf.PI / Bearings), Mathf.Cos(bearing * 2f * Mathf.PI / Bearings));
}
