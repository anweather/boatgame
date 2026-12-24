using System.Collections.Generic;
using UnityEngine;

// The crow's nest of the ship made as a home (ShipMade, ShipMadeRig lays it on the main mast): its boards on two bearers, its sides of staves held by two iron hoops, a rail of trodden wood over them, open where the ladders come up, stayed to the mast under it, and its lantern.
public static class ShipMadeNest
{
    const int Round = 32;

    static Vector3 Middle => new(0f, ShipPlan.NestFloor, ShipPlan.MainMast.z);

    public static void Lay(ShipWright w)
    {
        var m = ShipPlan.MainMast;
        float r = ShipPlan.NestRadius, y = ShipPlan.NestFloor;
        var c = Middle;
        Floor(w, c, r);
        Sides(w, m, r);
        w.Bent(CityLooks.ShipTar, new List<int>(System.Linq.Enumerable.Range(0, Round + 1)).ConvertAll(k => At(k, -0.1f, -0.06f)), _ => 0.06f, _ => 0.1f, Vector3.up, false);
        for (int k = 0; k < 7; k++)
        {
            float a = 2f * Mathf.PI * k / 7f + 0.2f;
            w.Rope(c + new Vector3(Mathf.Cos(a) * (r - 0.05f), -0.1f, Mathf.Sin(a) * (r - 0.05f)), new Vector3(Mathf.Cos(a) * m.diameter * 0.48f, y - ShipPlan.UnderTheNest, m.z + Mathf.Sin(a) * m.diameter * 0.48f), 0f, 0.04f);
        }
        float abaft = m.TopZ - m.z - m.TopDiameter * 0.5f;
        w.Lantern(c + new Vector3(0f, 1.15f, abaft - 0.28f), 0.05f, 0.12f);
        w.Timber(CityLooks.ShipBeam, c + new Vector3(0f, 1.18f, abaft + 0.05f), c + new Vector3(0f, 1.18f, abaft - 0.33f), 0.05f, 0.05f, Vector3.up);
    }

    static Vector3 At(int k, float up, float wave = 0f)
    {
        float a = 2f * Mathf.PI * k / Round, q = ShipPlan.NestRadius - 0.03f + 0.1f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(up)) + wave;
        return Middle + new Vector3(Mathf.Cos(a) * q, up, Mathf.Sin(a) * q);
    }

    static Vector3 Stave(float k, float up, float outward)
    {
        float a = 2f * Mathf.PI * k / Round, q = ShipPlan.NestRadius - 0.02f + 0.09f * Mathf.Clamp01(up / ShipPlan.Rail) + outward;
        return Middle + new Vector3(Mathf.Cos(a) * q, up, Mathf.Sin(a) * q);
    }

    static void Side(ShipWright w, List<int> run, float r)
    {
        float first = run[0] - 0.5f, last = run[^1] + 0.5f;
        int staves = Mathf.RoundToInt((last - first) * 1.15f);
        for (int n = 0; n < staves; n++)
        {
            float k = Mathf.Lerp(first, last, (n + 0.5f) / staves), foot = -0.12f - 0.05f * ShipWright.U(n + run[0], 61), off = 0.006f * (n % 2);
            w.Timber(CityLooks.DeckWood, Stave(k, foot, off), Stave(k, ShipPlan.Rail - 0.03f, off), 2f * Mathf.PI * r / Round * (last - first) / staves - 0.004f, 0.034f, Stave(k, 0f, 1f) - Stave(k, 0f, 0f), false);
        }
        var ring = run.ConvertAll(k => (float)k);
        ring[0] = first;
        ring[^1] = last;
        foreach (float up in new[] { 0.16f, 0.68f })
            w.g.Sheet(ring.Count - 1, up > 0.5f ? 2 : 1, (i, j) => Stave(ring[i], up + (j == 0 ? -0.032f : 0.032f), j == 2 ? 0.01f : 0.034f), (_, _) => CityLooks.Soot);
        w.Bent(CityLooks.DeckWoodTrod, ring.ConvertAll(k => Stave(k, ShipPlan.Rail - 0.01f, 0.01f)), _ => 0.15f, _ => 0.05f, Vector3.up);
        for (int n = 1; n < 4; n++)
        {
            float k = Mathf.Lerp(first, last, n / 4f);
            var way = (Stave(k + 0.1f, 0f, 0f) - Stave(k - 0.1f, 0f, 0f)).normalized;
            for (int turn = -1; turn <= 1; turn++) ShipMadeRig.Served(w, Stave(k, ShipPlan.Rail - 0.01f, 0.01f) + way * (0.03f * turn), way);
        }
    }

    static void Floor(ShipWright w, Vector3 c, float r)
    {
        const int boards = 9;
        for (int k = 0; k < boards; k++)
        {
            float x0 = Mathf.Lerp(-r, r, k / (float)boards) + 0.008f, x1 = Mathf.Lerp(-r, r, (k + 1f) / boards) - 0.008f;
            float a0 = Mathf.Sqrt(Mathf.Max(0f, r * r - x0 * x0)), a1 = Mathf.Sqrt(Mathf.Max(0f, r * r - x1 * x1));
            foreach (bool up in new[] { true, false })
                w.Flat(k % 3 == 1 ? CityLooks.ShipTrodden : CityLooks.ShipBoard, c + new Vector3(x0, up ? 0f : -0.07f, -a0), c + new Vector3(x0, up ? 0f : -0.07f, a0), c + new Vector3(x1, up ? 0f : -0.07f, a1), c + new Vector3(x1, up ? 0f : -0.07f, -a1), up ? Vector3.up : Vector3.down, k + 60);
        }
        foreach (float x in new[] { -0.5f, 0.5f }) w.Box(CityLooks.ShipTar, c + new Vector3(x, -0.17f, 0f), new Vector3(0.14f, 0.16f, r * 2f - 0.15f));
    }

    static void Sides(ShipWright w, ShipPlan.Mast m, float r)
    {
        var gaps = new List<float>();
        foreach (var l in ShipPlan.Ladders) if (l.mast == m) gaps.Add(Mathf.Atan2(l.head.z - m.z, l.head.x) * Mathf.Rad2Deg);
        bool Open(float a)
        {
            foreach (float g in gaps) if (Mathf.Abs(Mathf.DeltaAngle(a, g)) < 0.45f / r * Mathf.Rad2Deg) return true;
            return false;
        }
        int start = 0;
        while (start < Round && !Open(start * 360f / Round)) start++;
        var run = new List<int>();
        void Flush()
        {
            if (run.Count < 3)
            {
                run.Clear();
                return;
            }
            Side(w, run, r);
            run.Clear();
        }
        for (int i = 1; i <= Round; i++)
        {
            int k = start + i;
            if (Open(k * 360f / Round)) Flush();
            else run.Add(k);
        }
        Flush();
    }
}
