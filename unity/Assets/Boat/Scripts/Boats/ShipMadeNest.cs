using System.Collections.Generic;
using UnityEngine;

// The crow's nest of the ship made as a home (ShipMade, ShipMadeRig lays it on the main mast): its boards on two bearers, its sides woven of rope and mat with a rail over them, open where the ladders come up, stayed to the mast under it, and its lantern.
public static class ShipMadeNest
{
    const int Round = 40;

    static Vector3 Middle => new(0f, ShipPlan.NestFloor, ShipPlan.MainMast.z);

    public static void Lay(ShipWright w)
    {
        var m = ShipPlan.MainMast;
        float r = ShipPlan.NestRadius, y = ShipPlan.NestFloor;
        var c = Middle;
        Floor(w, c, r);
        Sides(w, m, r);
        w.g.Tube(new List<int>(System.Linq.Enumerable.Range(0, Round + 1)).ConvertAll(k => At(k, -0.09f)), _ => 0.09f, 6, (_, j) => j % 5 == 0 ? CityLooks.OldRope : CityLooks.Rope, null, false);
        for (int k = 0; k < 7; k++)
        {
            float a = 2f * Mathf.PI * k / 7f + 0.2f;
            w.Rope(c + new Vector3(Mathf.Cos(a) * (r - 0.05f), -0.1f, Mathf.Sin(a) * (r - 0.05f)), new Vector3(Mathf.Cos(a) * m.diameter * 0.48f, y - 1.5f, m.z + Mathf.Sin(a) * m.diameter * 0.48f), 0f, 0.04f);
        }
        w.Lantern(c + new Vector3(0f, 1.15f, m.diameter * 0.5f + 0.28f), 0.05f, 0.12f);
        w.Timber(CityLooks.ShipBeam, c + new Vector3(0f, 1.18f, m.diameter * 0.4f), c + new Vector3(0f, 1.18f, m.diameter * 0.5f + 0.33f), 0.05f, 0.05f, Vector3.up);
    }

    static Vector3 At(int k, float up, float wave = 0f)
    {
        float a = 2f * Mathf.PI * k / Round, q = ShipPlan.NestRadius - 0.03f + 0.1f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(up)) + wave;
        return Middle + new Vector3(Mathf.Cos(a) * q, up, Mathf.Sin(a) * q);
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
            for (int row = 0; row < 5; row++)
            {
                float up = 0.08f + 0.19f * row;
                string look = row % 3 == 1 ? CityLooks.OldRope : row % 3 == 0 ? CityLooks.Mat : CityLooks.Rope;
                w.g.Tube(run.ConvertAll(k => At(k, up, (k + row) % 2 == 0 ? 0.035f : -0.02f)), _ => 0.1f, 4, (_, _) => look, null, false);
            }
            w.g.Tube(run.ConvertAll(k => At(k, ShipPlan.Rail)), _ => 0.06f, 6, (i, j) => j % 4 == 0 ? CityLooks.OldRope : CityLooks.Rope);
            foreach (int k in run) if (k % 3 == 0) w.Spar(CityLooks.ShipBeam, At(k, -0.1f), At(k, ShipPlan.Rail), 0.05f, 0.04f, 5, false);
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
