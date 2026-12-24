using System;
using System.Collections.Generic;
using UnityEngine;

// The terns that nest in the open sand of the made cay (CayPlan, -cay-made): one by each nest, sitting head to the wind. One who walks up to them puts them up: a bird rises when somebody is within Rises of it, the ones about it with it, wheels over its own nest and comes down when nobody is within Settles any more. Plain sums: a step moves each bird's height between its nest and its turn in the air; CayMade draws them.
public sealed class CayTerns
{
    public const float Rises = 7.5f, WithIt = 5.4f, Settles = 13f, UpTime = 2.2f, DownTime = 5f, RoundTime = 6.5f;

    public struct Bird
    {
        public Vector3 at;
        public float turn, phase, high, wide;
        public float up;
        public bool roused;
    }

    public static List<Bird> Of(CayPlan cay, Func<Vector2, float> high, int seed)
    {
        var birds = new List<Bird>();
        var nests = CayShore.NestPlaces(cay, seed);
        for (int k = 0; k < nests.Count; k++)
        {
            float U(int i) => Seeded.Short(seed * 31 + 8, k * 5 + i);
            var l = cay.Local(nests[k] + new Vector2(0.09f, 0.05f));
            birds.Add(new Bird { at = new Vector3(l.x, high(l), l.y), turn = cay.Bearing(180f + (U(0) - 0.5f) * 50f), phase = U(1), high = Mathf.Lerp(4f, 9f, U(2)), wide = Mathf.Lerp(3f, 8f, U(3)) });
        }
        return birds;
    }

    public static CayLaid Sitting()
    {
        var c = new CayLaid(null, null, 0);
        const string Back = CityLooks.HullTar, White = CityLooks.WhiteFeather;
        Vector3 Body(float a, float t)
        {
            float round = Mathf.Sin(Mathf.PI * Mathf.Pow(t, 0.75f)) * 0.062f;
            return new Vector3(Mathf.Cos(a) * round, 0.105f + 0.035f * t + Mathf.Sin(a) * round * 0.95f, Mathf.Lerp(-0.15f, 0.12f, t));
        }
        c.g.Sheet(8, 6, (i, j) => Body(2f * Mathf.PI * i / 8f, j / 6f), (i, _) => i is >= 1 and <= 2 ? Back : White, true, true);
        c.g.Sheet(6, 4, (i, j) =>
        {
            float a = 2f * Mathf.PI * i / 6f, b = Mathf.PI * j / 4f;
            return new Vector3(Mathf.Cos(a) * Mathf.Sin(b) * 0.034f, 0.198f - Mathf.Cos(b) * 0.034f, 0.125f + Mathf.Sin(a) * Mathf.Sin(b) * 0.042f);
        }, (_, j) => j > 1 ? Back : White, true, true);
        RigShapes.Spar(c.g, new Vector3(0f, 0.196f, 0.16f), new Vector3(0f, 0.186f, 0.225f), 0.016f, 0.004f, CityLooks.Soot, 5);
        foreach (float s in new[] { -1f, 1f })
        {
            c.g.Facet(new Vector3(s * 0.055f, 0.155f, 0.06f), new Vector3(s * 0.062f, 0.11f, -0.04f), new Vector3(s * 0.018f, 0.135f, -0.29f), Back);
            c.g.Facet(new Vector3(s * 0.062f, 0.11f, -0.04f), new Vector3(s * 0.055f, 0.155f, 0.06f), new Vector3(s * 0.018f, 0.135f, -0.29f), Back);
            RigShapes.Spar(c.g, new Vector3(s * 0.02f, 0.06f, 0f), new Vector3(s * 0.02f, 0f, 0.012f), 0.009f, 0.007f, CityLooks.Soot, 4);
        }
        return c;
    }

    public static void Step(Bird[] birds, IReadOnlyList<Vector3> people, float seconds)
    {
        for (int k = 0; k < birds.Length; k++)
        {
            float near = float.MaxValue;
            foreach (var p in people) near = Mathf.Min(near, new Vector2(p.x - birds[k].at.x, p.z - birds[k].at.z).magnitude);
            if (near < Rises) birds[k].roused = true;
            else if (near > Settles) birds[k].roused = false;
        }
        for (int k = 0; k < birds.Length; k++)
        {
            bool with = birds[k].roused;
            for (int o = 0; o < birds.Length && !with; o++) with = birds[o].roused && birds[o].up > 0.25f && (birds[o].at - birds[k].at).magnitude < WithIt;
            birds[k].up = Mathf.Clamp01(birds[k].up + seconds * (with ? 1f / UpTime : -1f / DownTime));
        }
    }

    public static (Vector3 at, Quaternion facing) Where(Bird b, double time)
    {
        if (b.up <= 0f) return (b.at, Quaternion.Euler(0f, b.turn, 0f));
        float up = Mathf.SmoothStep(0f, 1f, b.up), a = (float)((time / RoundTime + b.phase) % 1.0) * 2f * Mathf.PI;
        var round = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * b.wide;
        var at = b.at + round * up + Vector3.up * (b.high + 0.7f * Mathf.Sin(a * 3f)) * up;
        float share = Mathf.Clamp01(b.up * 3f);
        return (at, Quaternion.Euler(0f, b.turn + Mathf.DeltaAngle(b.turn, -a * Mathf.Rad2Deg) * share, 20f * share));
    }

    public static (Vector3 at, Quaternion turn) CrabRun(CayPlan cay, Vector3 from, float t, Func<Vector2, float> high)
    {
        var way = cay.Local(new Vector2(0.86f, 0.5f));
        var at = from + new Vector3(way.x, 0f, way.y) * (3.4f * t);
        float ground = high(new Vector2(at.x, at.z)) + 0.045f - 0.12f * Mathf.Clamp01(t * 8f - 7f);
        at.y = Mathf.Max(ground, from.y - 9f * t * t * 2f);
        return (at, Quaternion.Euler(0f, cay.Bearing(150f), 0f));
    }
}
