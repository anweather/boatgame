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
        s.Sheet(CityLooks.WrapBlue, (u, v) => new Vector3(Mathf.Lerp(-1.3f, -0.76f, u) + 0.02f * Mathf.Sin(v * 6f), floor + 0.03f + 0.022f * Mathf.Sin(u * 11f + v * 5f) * Mathf.Sin(v * 9f + 1f), Mathf.Lerp(-1.62f, -1.02f + 0.05f * Mathf.Sin(u * 5f), v)), 8, 6, 0.5f, 0.6f);
    }

    const int Courses = 6, Slips = 14;
    const float Thick = 0.055f;

    static float CourseFrom(int c) => 0.072f * c;

    static float CourseTo(int c) => c == Courses - 1 ? 0.492f : 0.072f * (c + 1) + 0.068f;

    static Vector3 Roof(int side, float t, float z, float lift) => RoofAt(0.5f + side * t, z) + RoofUp(0.5f + side * t) * lift;

    static void Leaves(RaftSkins s)
    {
        float aft = RaftSteps.HutAft, fore = RaftSteps.HutFore;
        s.Skin(CityLooks.RoofUnder, (i, j) => RoofAt(j / 10f, Mathf.Lerp(aft + 0.02f, fore - 0.02f, i)) + RoofUp(j / 10f) * 0.004f, 1, 10, (i, j) => AboardPaint.OnUnder(i * (fore - aft), j * 0.125f), Vector3.down);
        foreach (int side in new[] { -1, 1 })
        {
            for (int c = 0; c < Courses; c++) Course(s, side, c, aft, fore);
            Eaves(s, side, aft, fore);
        }
        Ridge(s, aft, fore);
        foreach (float z in new[] { aft, fore }) Gable(s, z, z == aft ? -1f : 1f);
    }

    static void Course(RaftSkins s, int side, int c, float aft, float fore)
    {
        int row = c * 2 + (side + 1) / 2;
        float from = CourseFrom(c), to = CourseTo(c), low = 0.01f, high = Thick - 0.003f * c;
        float Hem(float z) => to + 0.005f * Mathf.Sin(z * 9f + row * 2f) + 0.006f * Mathf.Sin(z * 23f + row);
        float Lift(float z, float down) => Mathf.Lerp(low, high, down) + 0.004f * Mathf.Sin(z * 13f + side) * down;
        float Z(int i) => Mathf.Lerp(aft, fore, i / (float)Slips);
        s.Skin(CityLooks.RoofThatch, (i, j) => Roof(side, Mathf.Min(0.499f, Mathf.Lerp(from, Hem(Z(i)), j * 0.5f) + (j == 2 ? 0.011f * Off(row * 20 + i, 36) : 0f)), Z(i), Lift(Z(i), j * 0.5f)), Slips, 2, (i, j) => AboardPaint.OnThatch(Z(i) - aft, row, j * 0.5f), new Vector3(side, 1f, 0f));
        if (c == Courses - 1) return;
        const int tips = 62;
        for (int i = 0; i < tips; i++)
        {
            int key = 100 * row + i;
            float z = Mathf.Lerp(aft, fore, (i + 0.5f + 0.9f * Off(key, 30)) / tips), begins = Hem(z) - 0.045f, ends = Hem(z) + 0.012f + 0.038f * U(key, 31);
            var normal = RoofUp(0.5f + side * begins);
            bool beneath = i % 3 != 0;
            s.Sprig(CityLooks.RoofLeaf, Roof(side, begins, z, beneath ? Lift(z, 0.7f) - 0.008f : Lift(z, 0.7f) - 0.02f), Roof(side, Mathf.Min(0.499f, ends), z + 0.045f * Off(key, 32), Lift(z, 1f) + (beneath ? -0.012f : 0.002f) + 0.012f * U(key, 33)), Vector3.forward, (0.014f + 0.01f * U(key, 34)) * (beneath ? 1f : 0.55f), normal, key, 0.35f);
        }
    }

    static void Eaves(RaftSkins s, int side, float aft, float fore)
    {
        const int tips = 148;
        for (int i = 0; i < tips; i++)
        {
            int key = 3000 + i * 2 + (side + 1) / 2, clump = 5000 + i / 5 * 2 + side;
            bool under = i % 5 < 3;
            float z = Mathf.Lerp(aft - 0.01f, fore + 0.01f, (i + 0.5f + 0.8f * Off(key, 37)) / tips), t = under ? 0.46f : 0.44f + 0.03f * U(key, 35);
            var root = Roof(side, t, z, under ? 0.012f : 0.022f);
            float drop = 0.03f + 0.05f * U(key, 39) + 0.045f * U(clump, 39);
            var tip = new Vector3(root.x + side * (0.02f + 0.035f * U(key, 38)), RaftSteps.EavesHigh + 0.02f - drop, z + 0.035f * Off(key, 40) + 0.03f * Off(clump, 40));
            if (under) s.Sprig(CityLooks.RoofHem, root, tip, Vector3.forward, 0.012f + 0.008f * U(key, 41), new Vector3(side, 0.35f, 0f).normalized, key);
            else s.Frond(CityLooks.RoofHem, root, Vector3.Lerp(root, tip, 0.5f) + new Vector3(side * 0.014f, 0.008f, 0f), tip, new Vector3(0.25f * Off(key, 42), 0f, 1f).normalized, 0.009f + 0.009f * U(key, 41), new Vector3(side, 0.35f, 0f).normalized, key);
        }
    }

    static void Ridge(RaftSkins s, float aft, float fore)
    {
        const float reach = 0.13f;
        float Hem(int side, float z) => reach + 0.014f * Mathf.Sin(z * 11f + side) + 0.008f * Mathf.Sin(z * 27f);
        float Up(float z, float share) => Thick + 0.012f + 0.035f * (1f - share * share) + 0.007f * Mathf.Sin(z * 17f);
        foreach (int side in new[] { -1, 1 })
        {
            float Z(int i) => Mathf.Lerp(aft - 0.03f, fore + 0.03f, i / (float)Slips);
            s.Skin(CityLooks.RoofThatch, (i, j) => Roof(side, Hem(side, Z(i)) * j * 0.5f, Z(i), Up(Z(i), j * 0.5f)), Slips, 2, (i, j) => AboardPaint.OnThatch(Z(i), 20 + side, 0.1f + 0.45f * j), Vector3.up);
            for (int i = 0; i < 44; i++)
            {
                int key = 7000 + i * 2 + (side + 1) / 2;
                float z = Mathf.Lerp(aft, fore, (i + 0.5f + 0.9f * Off(key, 30)) / 44f), begins = Hem(side, z) - 0.04f;
                s.Sprig(CityLooks.RoofLeaf, Roof(side, begins, z, Up(z, 0.8f) - 0.03f), Roof(side, begins + 0.055f + 0.05f * U(key, 31), z + 0.05f * Off(key, 32), Thick + 0.012f * U(key, 33)), Vector3.forward, 0.014f + 0.01f * U(key, 34), RoofUp(0.5f + side * begins), key, 0.35f);
            }
            s.Rope(CityLooks.OldRope, 0.013f, 3, Roof(side, 0.09f, aft - 0.03f, Up(0f, 0.7f) + 0.012f), Roof(side, 0.09f, (aft + fore) * 0.5f, Up(0f, 0.7f) + 0.008f), Roof(side, 0.09f, fore + 0.03f, Up(0f, 0.7f) + 0.012f));
        }
        for (int k = 0; k < 6; k++)
        {
            float z = Mathf.Lerp(aft + 0.12f, fore - 0.12f, k / 5f), lean = k % 2 == 0 ? 0.05f : -0.05f;
            var line = new Vector3[5];
            for (int i = 0; i < 5; i++) line[i] = Roof(1, (i - 2) * 0.055f, z + lean * (i - 2) * 0.5f, Up(z, Mathf.Abs(i - 2) * 0.42f) + 0.007f);
            s.Rope(CityLooks.OldRope, 0.013f, 3, line);
        }
    }

    static void Gable(RaftSkins s, float z, float way)
    {
        const int parts = 12, tips = 46;
        s.Skin(CityLooks.RoofThatch, (i, j) => RoofAt(i / (float)parts, z - way * 0.004f * j) + RoofUp(i / (float)parts) * (j == 0 ? -0.004f : Thick - 0.006f), parts, 1, (i, j) => AboardPaint.OnThatch(i * 0.11f, 31, 0.35f + 0.5f * j), Vector3.forward * way);
        for (int i = 0; i < tips; i++)
        {
            int key = 9000 + i * 2 + (way > 0f ? 1 : 0);
            float t = Mathf.Clamp01((i + 0.5f + 0.9f * Off(key, 30)) / tips), lift = Thick * U(key, 31);
            Vector3 up = RoofUp(t), along = Vector3.Cross(up, Vector3.forward).normalized, root = RoofAt(t, z - way * 0.03f) + up * lift;
            s.Sprig(CityLooks.RoofLeaf, root, root + new Vector3(0f, -0.012f * U(key, 33), way * (0.045f + 0.045f * U(key, 32))) + along * (0.04f * Off(key, 34)), along, 0.014f + 0.01f * U(key, 35), (Vector3.forward * way * 0.5f + up).normalized, key, 0.3f);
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
            s.Bound(CityLooks.OldRope, new Vector3(x, y, z + at), Vector3.right, Vector3.up, round, round, 0.018f, 14);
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
