using UnityEngine;
using static RaftMade;

// What the raft carries (RaftMade): the mat down her middle, wearing with its days, and the lashed box on it; the cargo rack to starboard and what lies on it as she fills: sacks, jars, a basket, a log.
public static class RaftMadeStores
{
    public static void MatAndBox(RaftSkins s, RaftDressed d)
    {
        float worn = RaftSea.MatWorn(d.matDays);
        var m = RaftSteps.Mat;
        float Lay(float x, float z) => 0.012f + 0.35f * Mathf.Min(0f, TheRaft.Top(x, 0.09f)) + 0.004f * Mathf.Sin(z * 17f);
        const int strips = 5, along = 16;
        float wide = (m.hi.x - m.lo.x) / strips, end = (m.hi.z - m.lo.z) * 0.02f * (1f + 2f * worn);
        for (int k = 0; k < strips; k++)
            for (int j = 0; j < along; j++)
            {
                float z0 = Mathf.Lerp(m.lo.z + end, m.hi.z - end, j / (float)along), z1 = Mathf.Lerp(m.lo.z + end, m.hi.z - end, (j + 1) / (float)along), x0 = m.lo.x + wide * k, middle = (z0 + z1) * 0.5f;
                bool trodden = U(300 + k * along + j, 1) < worn * (k is > 0 and < 4 ? 0.9f : 0.4f) * (middle < 0.2f ? 1f : 0.6f);
                s.Sheet(trodden ? CityLooks.WornMat : CityLooks.DeckMat, (u, v) => new Vector3(x0 + wide * u, Lay(x0 + wide * u, Mathf.Lerp(z0, z1, v)), Mathf.Lerp(z0, z1, v)), 1, 1, wide, z1 - z0);
            }
        foreach (float x in new[] { m.lo.x, m.hi.x }) s.Rope(CityLooks.OldRope, 0.016f, 3, new Vector3(x, 0.014f, m.lo.z + end), new Vector3(x, 0.014f, m.hi.z - end));
        int frays = 18 + Mathf.RoundToInt(worn * 34f);
        for (int i = 0; i < frays; i++)
        {
            bool aft = i % 2 == 0;
            float x = Mathf.Lerp(m.lo.x, m.hi.x, U(i, 2)), z = aft ? m.lo.z + end : m.hi.z - end, far = (0.03f + 0.07f * worn) * (0.5f + U(i, 3));
            var root = new Vector3(x, 0.014f, z);
            s.Leaf(CityLooks.WornMat, root, root + new Vector3(Off(i, 4) * 0.03f, -0.005f, (aft ? -far : far)), Vector3.right, 0.012f, Vector3.up);
        }
        Chest(s);
    }

    static void Chest(RaftSkins s)
    {
        var b = RaftSteps.Box;
        float x0 = b.lo.x + 0.03f, x1 = b.hi.x - 0.03f, z0 = b.lo.z + 0.03f, z1 = b.hi.z - 0.03f, foot = 0.035f, lid = 0.25f, mx = (x0 + x1) * 0.5f, mz = (z0 + z1) * 0.5f;
        foreach (float z in new[] { z0 + 0.06f, z1 - 0.06f }) s.Box(CityLooks.OldPlank, new Vector3(mx, 0.01f, z), new Vector3(x1 - x0 + 0.06f, 0.05f, 0.05f));
        for (int k = 0; k < 2; k++)
        {
            float y = foot + 0.055f + k * 0.107f;
            foreach (float x in new[] { x0 + 0.01f, x1 - 0.01f }) s.Box(CityLooks.OldPlank, new Vector3(x, y, mz), new Vector3(0.022f, 0.102f, z1 - z0));
            foreach (float z in new[] { z0 + 0.01f, z1 - 0.01f }) s.Box(CityLooks.OldPlank, new Vector3(mx, y, z), new Vector3(x1 - x0, 0.102f, 0.022f));
        }
        for (int k = 0; k < 3; k++) s.Box(k == 1 ? CityLooks.Log : CityLooks.OldPlank, new Vector3(Mathf.Lerp(x0, x1, (k + 0.5f) / 3f), lid + 0.012f, mz), new Vector3((x1 - x0) / 3f + 0.004f, 0.024f, z1 - z0 + 0.04f));
        foreach (float z in new[] { z0 + 0.13f, z1 - 0.13f })
        {
            Loop(s, new Vector3(mx, 0.14f, z), x1 - x0 + 0.02f, 0.28f, 0.02f);
            s.Rope(CityLooks.Rope, 0.02f, 3, new Vector3(x0, 0.03f, z), new Vector3(x0 - 0.02f, -0.03f, z));
        }
        s.Turn(CityLooks.Rope, new Vector3(mx, 0.17f, z0 - 0.008f), Vector3.right, Vector3.up, 0.12f, 0.08f, 0.016f, 8, 3, 180f, 360f);
    }

    static void Loop(RaftSkins s, Vector3 at, float wide, float high, float thick)
    {
        float x = wide * 0.5f, y = high * 0.5f;
        s.Rope(CityLooks.Rope, thick, 4, at + new Vector3(-x, -y, 0f), at + new Vector3(-x, y, 0f), at + new Vector3(x, y, 0f), at + new Vector3(x, -y, 0f), at + new Vector3(-x, -y, 0f));
    }

    public static void Rack(RaftSkins s, RaftDressed d)
    {
        const float rail = 0.6f;
        RaftMadeSides.Lay(s, 1, RaftMadeSides.Feet, rail + 0.05f, rail + 0.05f);
        for (int k = 0; k < 6; k++)
        {
            float x = Mathf.Lerp(RaftSteps.SideIn + 0.01f, RaftSteps.SideOut - 0.02f, k / 5f);
            s.Rod(k % 2 == 0 ? CityLooks.Pole : CityLooks.WornPlank, new Vector3(x, RaftSteps.ShelfHigh - 0.012f, RaftSteps.SideAft + 0.03f * U(k, 20)), new Vector3(x, RaftSteps.ShelfHigh - 0.012f, RaftSteps.SideFore - 0.02f - 0.03f * U(k, 21)), 0.04f, 5);
        }
        foreach (float x in new[] { RaftSteps.SideIn + 0.02f, 1.17f })
        {
            s.Rod(CityLooks.Pole, new Vector3(x, rail, RaftSteps.SideAft + 0.01f), new Vector3(x, rail, RaftSteps.SideFore - 0.01f), 0.042f);
            foreach (float z in RaftMadeSides.Feet) s.Lashed(CityLooks.Rope, new Vector3(x, rail, z), new Vector3(0f, 0.7f, 0.7f), 0.075f, 2);
        }
        if (d.cargo > 0f) Cargo(s, d.cargo);
    }

    static void Cargo(RaftSkins s, float full)
    {
        float floor = RaftSteps.ShelfHigh + 0.01f;
        if (full > 0.6f)
            foreach (var (x, y, thick) in new[] { (0.99f, floor + 0.36f, 0.2f) })
                s.Add(CityLooks.Log, BuiltParts.Shape.Hewn, new Vector3(x, y, -1.2f), new Vector3(thick, thick, 1.4f), Quaternion.Euler(0f, 1.5f, 0f));
        void Sack(float x, float y, float z, float wide, float high, float turn, string look)
        {
            s.Round(look, new Vector3(x, y, z), Quaternion.Euler(0f, turn, 0f), new[] { (0f, wide * 0.36f), (high * 0.14f, wide * 0.5f), (high * 0.55f, wide * 0.5f), (high * 0.8f, wide * 0.27f), (high * 0.86f, wide * 0.12f), (high, wide * 0.2f) }, 8);
            s.Turn(CityLooks.OldRope, new Vector3(x, y + high * 0.86f, z), Vector3.right, Vector3.forward, wide * 0.24f, wide * 0.24f, 0.014f, 6, 3);
        }
        Basket(s, new Vector3(0.9f, floor, -0.56f), 0.27f, 0.19f);
        Jar(s, new Vector3(1.16f, floor, -0.72f), 0.24f, 0.3f);
        Sack(0.92f, floor, -0.94f, 0.3f, 0.32f, 20f, CityLooks.OldSail);
        Sack(1.12f, floor, -1.2f, 0.31f, 0.35f, 70f, CityLooks.TanSail);
        if (full > 0.4f) Sack(0.88f, floor, -1.36f, 0.28f, 0.31f, 120f, CityLooks.OldSail);
        if (full > 0.3f) Jar(s, new Vector3(1.08f, floor, -1.68f), 0.27f, 0.32f);
        Jar(s, new Vector3(0.84f, floor, -1.72f), 0.2f, 0.27f);
        if (full <= 0.6f) return;
        foreach (float z in new[] { -0.84f, -1.55f })
            s.Rope(CityLooks.Rope, 0.018f, 4, new Vector3(0.71f, 0.6f, z), new Vector3(0.88f, 0.735f, z), new Vector3(0.92f, 0.79f, z), new Vector3(0.99f, 0.826f, z), new Vector3(1.06f, 0.79f, z), new Vector3(1.1f, 0.735f, z), new Vector3(1.17f, 0.6f, z));
    }

    static void Jar(RaftSkins s, Vector3 at, float wide, float high)
    {
        s.Round(CityLooks.Clay, at, Quaternion.identity, new[] { (0f, wide * 0.3f), (high * 0.3f, wide * 0.5f), (high * 0.6f, wide * 0.46f), (high * 0.85f, wide * 0.22f), (high, wide * 0.27f) }, 9);
        s.Round(CityLooks.OldSail, at + Vector3.up * high, Quaternion.identity, new[] { (0f, wide * 0.29f), (0.02f, wide * 0.24f), (0.03f, 0f) }, 8);
    }

    static void Basket(RaftSkins s, Vector3 at, float wide, float high)
    {
        s.Round(CityLooks.Mat, at, Quaternion.identity, new[] { (0f, wide * 0.4f), (high, wide * 0.5f) }, 9);
        s.Turn(CityLooks.WornMat, at + Vector3.up * high, Vector3.right, Vector3.forward, wide * 0.98f, wide * 0.98f, 0.025f, 9, 3);
        for (int i = 0; i < 4; i++) s.Round(CityLooks.OldLog, at + new Vector3(0.06f * Mathf.Cos(i * 1.7f), high * 0.8f, 0.06f * Mathf.Sin(i * 1.7f)), Quaternion.Euler(20f * i, 0f, 30f), new[] { (0f, 0.02f), (0.04f, 0.06f), (0.1f, 0.055f), (0.13f, 0.01f) }, 6);
    }
}
