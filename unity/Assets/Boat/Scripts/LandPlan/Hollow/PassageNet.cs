// A cave as a net of passages and halls, with its pools, holds, stones and marks: added to one by one by whoever shapes it, then smoothed into short steps that PassageRock turns into rock and air.
using System.Collections.Generic;
using UnityEngine;

public sealed class PassageNet
{
    public const float StepLong = 1f;

    public readonly List<WornPassage> passages = new();
    public readonly List<CaveHall> halls = new();
    public readonly List<CaveStone> stones = new();
    public readonly List<CavePool> pools = new();
    public readonly List<CaveHold> holds = new();
    public readonly List<CaveMarked> marks = new();
    public readonly int seed;

    public PassageNet(int seed) => this.seed = seed;

    public WornPassage Add(string name, PassageKind kind, bool right, float draught, float rill, PassagePoint[] points)
    {
        var passage = new WornPassage { name = name, kind = kind, right = right, draught = draught, rill = rill, points = kind == PassageKind.Shaft ? points : Smoothed(points) };
        passages.Add(passage);
        return passage;
    }

    public CaveHall Hall(string name, float x, float y, float z, float acrossX, float acrossZ, float high, float rough)
    {
        var hall = new CaveHall { name = name, at = new Vector3(x, y, z), acrossX = acrossX, acrossZ = acrossZ, high = high, rough = rough };
        halls.Add(hall);
        return hall;
    }

    public WornPassage Named(string name)
    {
        foreach (var p in passages) if (p.name == name) return p;
        return null;
    }

    public CaveHold HoldNamed(string name)
    {
        foreach (var h in holds) if (h.name == name) return h;
        return null;
    }

    public float Length
    {
        get
        {
            float sum = 0f;
            foreach (var p in passages) sum += p.Length;
            return sum;
        }
    }

    static PassagePoint[] Smoothed(PassagePoint[] given)
    {
        var all = new List<PassagePoint> { given[0] };
        for (int i = 0; i + 1 < given.Length; i++)
        {
            var a = given[Mathf.Max(i - 1, 0)];
            var b = given[i];
            var c = given[i + 1];
            var d = given[Mathf.Min(i + 2, given.Length - 1)];
            int parts = Mathf.Max(1, Mathf.CeilToInt(Vector3.Distance(b.at, c.at) / StepLong));
            for (int k = 1; k <= parts; k++)
            {
                float t = k / (float)parts;
                var at = Curve(a.at, b.at, c.at, d.at, t);
                all.Add(new PassagePoint(at.x, Mathf.Lerp(b.at.y, c.at.y, t), at.z, Mathf.Lerp(b.wide, c.wide, t), Mathf.Lerp(b.high, c.high, t)) { deep = Mathf.Lerp(b.deep, c.deep, t) });
            }
        }
        return all.ToArray();
    }

    static Vector3 Curve(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float t)
    {
        float t2 = t * t, t3 = t2 * t;
        var m0 = (c - a) * 0.4f;
        var m1 = (d - b) * 0.4f;
        return b * (2f * t3 - 3f * t2 + 1f) + m0 * (t3 - 2f * t2 + t) + c * (3f * t2 - 2f * t3) + m1 * (t3 - t2);
    }
}
