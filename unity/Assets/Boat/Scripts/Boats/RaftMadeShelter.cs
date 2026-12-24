using UnityEngine;
using static RaftMade;

// The raft's shelter (RaftMade): its floor and bed on the port side's shelf, the hoops and the leaves of its roof, its plaited walls with the blind down or rolled up, and the water cask forward of it.
public static class RaftMadeShelter
{
    static Vector3 RoofAt(float across, float z)
    {
        float middle = -(RaftSteps.HutIn + RaftSteps.HutOut) * 0.5f, half = (RaftSteps.HutOut - RaftSteps.HutIn) * 0.5f, a = (1f - across) * Mathf.PI;
        float up = Mathf.Pow(Mathf.Abs(Mathf.Sin(a)), 0.8f);
        return new Vector3(middle + half * Mathf.Cos(a) * -1f, RaftSteps.EavesHigh + (RaftSteps.CrownHigh - RaftSteps.EavesHigh) * up, z);
    }

    static Vector3 RoofUp(float across)
    {
        var along = (RoofAt(Mathf.Min(1f, across + 0.02f), 0f) - RoofAt(Mathf.Max(0f, across - 0.02f), 0f)).normalized;
        var n = new Vector3(-along.y, along.x, 0f);
        return n.y < 0f ? -n : n;
    }

    public static void Lay(RaftSkins s, RaftDressed d)
    {
        float shelf = RaftSteps.ShelfHigh, inner = -(RaftSteps.SideIn + 0.02f), outer = -1.17f, reach = -RaftSteps.SideOut;
        RaftMadeSides.Lay(s, -1, RaftMadeSides.Feet, RaftSteps.EavesHigh + 0.1f, shelf + 0.03f);
        for (int k = 0; k < 7; k++)
        {
            float x = Mathf.Lerp(inner + 0.02f, reach + 0.02f, k / 6f);
            s.Rod(CityLooks.Pole, new Vector3(x, shelf - 0.014f, RaftSteps.SideAft), new Vector3(x, shelf - 0.014f, RaftSteps.SideFore - 0.02f), 0.038f, 5);
        }
        s.Sheet(CityLooks.Plait, (u, v) => new Vector3(Mathf.Lerp(reach, inner, u), shelf + 0.012f + 0.004f * Mathf.Sin(u * 21f), Mathf.Lerp(RaftSteps.SideAft, RaftSteps.SideFore - 0.02f, v)), 4, 5, 0.6f, 1.5f);
        Bed(s, shelf + 0.014f);
        for (int k = 0; k < 4; k++)
        {
            float z = Mathf.Lerp(RaftSteps.HutAft + 0.08f, RaftSteps.HutFore - 0.09f, k / 3f);
            var hoop = new Vector3[8];
            for (int i = 0; i < hoop.Length; i++) hoop[i] = RoofAt(i / 7f, z) - RoofUp(i / 7f) * 0.03f;
            bool rib = k == 3 && d.Has(RaftGift.WhaleRib);
            if (!rib) s.Along(CityLooks.Pole, hoop, _ => 0.016f, 4);
            else s.Along(CityLooks.OldBone, hoop, i => Mathf.Lerp(0.034f, 0.02f, i / 7f), 6);
        }
        foreach (float across in new[] { 0.02f, 0.25f, 0.5f, 0.75f, 0.98f })
        {
            var at = RoofAt(across, 0f) - RoofUp(across) * 0.012f;
            s.Rod(CityLooks.Pole, new Vector3(at.x, at.y, RaftSteps.HutAft + 0.02f), new Vector3(at.x, at.y, RaftSteps.HutFore - 0.02f), 0.032f, 5);
        }
        foreach (float x in new[] { inner, outer })
            foreach (float z in RaftMadeSides.Feet)
                if (x == outer || z != RaftMadeSides.Feet[1]) s.Lashed(CityLooks.Rope, new Vector3(x, RaftSteps.EavesHigh + 0.06f, z), new Vector3(0f, 0.7f, 0.7f), 0.07f, 2);
        Leaves(s);
        Walls(s, d);
        Cask(s);
    }

    static void Bed(RaftSkins s, float floor)
    {
        s.Add(CityLooks.OldSail, BuiltParts.Shape.Round, new Vector3(-1.03f, floor + 0.075f, -1.76f), new Vector3(0.17f, 0.14f, 0.5f), Quaternion.Euler(0f, 88f, 0f));
        s.Turn(CityLooks.Rope, new Vector3(-0.92f, floor + 0.075f, -1.76f), Vector3.forward, Vector3.up, 0.17f, 0.14f, 0.014f, 8, 3);
        s.Turn(CityLooks.Rope, new Vector3(-1.16f, floor + 0.075f, -1.76f), Vector3.forward, Vector3.up, 0.17f, 0.14f, 0.014f, 8, 3);
        s.Sheet(CityLooks.Woad, (u, v) => new Vector3(Mathf.Lerp(-1.3f, -0.76f, u) + 0.02f * Mathf.Sin(v * 6f), floor + 0.022f + 0.014f * Mathf.Sin(u * 9f + v * 5f) * Mathf.Sin(v * 8f), Mathf.Lerp(-1.62f, -1.02f + 0.05f * Mathf.Sin(u * 5f), v)), 8, 6, 0.5f, 0.6f);
    }

    static void Leaves(RaftSkins s)
    {
        const int courses = 5, fronds = 20;
        s.Sheet(CityLooks.RoofLeaf, (u, v) => RoofAt(u, Mathf.Lerp(RaftSteps.HutAft + 0.04f, RaftSteps.HutFore - 0.03f, v)) + RoofUp(u) * 0.004f, 10, 1, 3f, 3f);
        foreach (int side in new[] { -1, 1 })
            for (int c = 0; c < courses; c++)
                for (int i = 0; i < fronds; i++)
                {
                    int key = (side + 1) * 500 + c * fronds + i;
                    float z = Mathf.Lerp(RaftSteps.HutAft, RaftSteps.HutFore, (i + 0.5f + 0.35f * Off(key, 30)) / fronds);
                    float from = 0.5f + side * (0.44f * c / courses), to = 0.5f + side * (0.44f * c / courses + 0.17f + 0.03f * U(key, 31));
                    float lift = 0.03f - 0.004f * c;
                    Vector3 On(float t) => t is >= 0f and <= 1f ? RoofAt(t, z) + RoofUp(t) * lift : RoofAt(Mathf.Clamp01(t), z) + RoofUp(Mathf.Clamp01(t)) * lift + Vector3.down * (Mathf.Abs(t - Mathf.Clamp01(t)) * 0.7f) + Vector3.right * (side * 0.02f);
                    var root = On(from);
                    var tip = On(to) + new Vector3(0f, -0.006f, 0.05f * Off(key, 32));
                    s.Frond(CityLooks.RoofLeaf, root, On((from + to) * 0.5f) + RoofUp(Mathf.Clamp01((from + to) * 0.5f)) * (0.008f * U(key, 33)), tip, Vector3.forward, 0.068f + 0.02f * U(key, 34), RoofUp(Mathf.Clamp01((from + to) * 0.5f)), key);
                }
        for (int i = 0; i < 40; i++)
            foreach (int side in new[] { -1, 1 })
            {
                int key = 3000 + i * 2 + (side + 1) / 2;
                float z = Mathf.Lerp(RaftSteps.HutAft - 0.02f, RaftSteps.HutFore + 0.02f, (i + 0.5f + 0.4f * Off(key, 37)) / 40f), t = side < 0 ? 0.07f : 0.93f;
                var root = RoofAt(t, z) + RoofUp(t) * 0.022f;
                var tip = new Vector3(root.x + side * (0.03f + 0.03f * U(key, 38)), RaftSteps.EavesHigh - 0.01f - 0.11f * U(key, 39), z + 0.05f * Off(key, 40));
                s.Frond(CityLooks.RoofLeaf, root, Vector3.Lerp(root, tip, 0.45f) + new Vector3(side * 0.018f, 0.01f, 0f), tip, Vector3.forward, 0.034f + 0.016f * U(key, 41), new Vector3(side, 0.25f, 0f), key);
            }
        for (int i = 0; i < 16; i++)
        {
            float z = Mathf.Lerp(RaftSteps.HutAft, RaftSteps.HutFore, (i + 0.5f) / 16f);
            foreach (int side in new[] { -1, 1 })
                s.Frond(CityLooks.RoofLeaf, RoofAt(0.5f - side * 0.05f, z) + Vector3.up * 0.05f, RoofAt(0.5f + side * 0.06f, z) + Vector3.up * 0.05f, RoofAt(0.5f + side * 0.16f, z + 0.03f * Off(i, 36)) + Vector3.up * 0.04f, Vector3.forward, 0.1f, Vector3.up, 700 + i * 2 + (side + 1) / 2);
        }
        foreach (float across in new[] { 0.36f, 0.64f })
        {
            var at = RoofAt(across, 0f) + RoofUp(across) * 0.055f;
            s.Rod(CityLooks.Pole, new Vector3(at.x, at.y, RaftSteps.HutAft - 0.03f), new Vector3(at.x, at.y, RaftSteps.HutFore + 0.03f), 0.026f, 5);
        }
    }

    static void Walls(RaftSkins s, RaftDressed d)
    {
        float shelf = RaftSteps.ShelfHigh, reach = -RaftSteps.SideOut + 0.01f, aft = RaftSteps.SideAft + 0.02f, fore = RaftSteps.SideFore - 0.03f, back = 0.66f;
        s.Sheet(CityLooks.Plait, (u, v) => new Vector3(reach, Mathf.Lerp(shelf, back, v), Mathf.Lerp(aft, fore, u)), 4, 1, 1.5f, 0.3f);
        s.Rod(CityLooks.Pole, new Vector3(reach, back, aft), new Vector3(reach, back, fore), 0.034f, 5);
        foreach (float z in RaftMadeSides.Feet)
        {
            s.Rod(CityLooks.Pole, new Vector3(reach, shelf - 0.07f, z + 0.03f), new Vector3(reach - 0.02f, RaftSteps.EavesHigh + 0.04f, z + 0.03f), 0.036f, 5);
            s.Lashed(CityLooks.Rope, new Vector3(reach, back, z + 0.03f), new Vector3(0f, 0.7f, 0.7f), 0.06f, 2);
        }
        s.Sheet(CityLooks.OldPlait, (u, v) =>
        {
            float across = 0.06f + 0.86f * u;
            var top = RoofAt(across, aft);
            return new Vector3(top.x, Mathf.Lerp(shelf, top.y - 0.03f, v), aft);
        }, 8, 3, 0.8f, 1.2f);
        if (d.blindDown)
        {
            s.Sheet(CityLooks.WornMat, (u, v) => new Vector3(reach - 0.03f + 0.012f * Mathf.Sin(u * 9f) * v, Mathf.Lerp(RaftSteps.EavesHigh + 0.04f, back - 0.03f, v), Mathf.Lerp(aft, fore, u)), 8, 3, 1.5f, 0.6f);
            for (int i = 1; i < 6; i++)
            {
                float y = Mathf.Lerp(RaftSteps.EavesHigh, back, i / 6f);
                s.Rod(CityLooks.Mat, new Vector3(reach - 0.036f, y, aft), new Vector3(reach - 0.036f, y, fore), 0.014f, 4, false);
            }
            return;
        }
        var roll = new Vector3(reach + 0.02f, RaftSteps.EavesHigh - 0.02f, 0f);
        s.Rod(CityLooks.WornMat, new Vector3(roll.x, roll.y, aft), new Vector3(roll.x, roll.y, fore), 0.09f, 8);
        foreach (float z in new[] { -1.7f, -1.12f, -0.52f }) s.Lashed(CityLooks.Rope, new Vector3(roll.x, roll.y, z), Vector3.forward, 0.095f, 2, 0.014f);
    }

    static void Cask(RaftSkins s)
    {
        var c = RaftSteps.Cask;
        float x = (c.lo.x + c.hi.x) * 0.5f, z = (c.lo.z + c.hi.z) * 0.5f, thick = 0.27f, y = 0.2f;
        s.Round(CityLooks.WaterCask, new Vector3(x, y, z - 0.25f), Quaternion.Euler(90f, 0f, 0f), new[] { (0f, thick * 0.5f), (0.25f, thick * 0.5f * PartsMesh.CaskSwell), (0.5f, thick * 0.5f) }, 14);
        foreach (float at in new[] { -0.19f, -0.07f, 0.07f, 0.19f })
        {
            float round = thick * Mathf.Lerp(PartsMesh.CaskSwell, 1f, Mathf.Abs(at) / 0.25f) - 0.006f;
            s.Turn(CityLooks.OldRope, new Vector3(x, y, z + at), Vector3.right, Vector3.up, round, round, 0.018f, 12, 3);
        }
        s.Rod(CityLooks.Pole, new Vector3(x, y - 0.08f, z + 0.25f), new Vector3(x, y - 0.1f, z + 0.31f), 0.03f, 5);
        s.Rod(CityLooks.Log, new Vector3(x, y + 0.14f, z), new Vector3(x, y + 0.185f, z), 0.05f, 6);
        foreach (float at in new[] { -0.15f, 0.15f })
        {
            foreach (int side in new[] { -1, 1 }) s.Box(CityLooks.OldPlank, new Vector3(x + side * 0.12f, 0.045f, z + at), new Vector3(0.09f, 0.075f, 0.05f), 0f, 0f, side * 28f);
            s.Rope(CityLooks.Rope, 0.018f, 4, new Vector3(x - 0.18f, -0.02f, z + at), new Vector3(x - 0.165f, y, z + at), new Vector3(x - 0.1f, y + 0.14f, z + at), new Vector3(x, y + 0.168f, z + at), new Vector3(x + 0.1f, y + 0.14f, z + at), new Vector3(x + 0.165f, y, z + at), new Vector3(x + 0.18f, -0.02f, z + at));
        }
        s.Round(CityLooks.OldLog, new Vector3(x - 0.02f, y + 0.16f, z + 0.09f), Quaternion.Euler(0f, 0f, 8f), new[] { (0f, 0.02f), (0.02f, 0.055f), (0.055f, 0.062f), (0.056f, 0.05f), (0.025f, 0.02f) }, 8, false);
    }
}
