using System.Collections.Generic;
using UnityEngine;

// The raft as the crew has made her (#1656, behind -raft-made), drawn in her own frame from what she has (RaftDressed): her hull, oars and seat as RaftParts lays them, her lashings drawn lighter where nobody sees them whole, and over them the eight steps, the small things people gave, and what the sea has done to her. Over is what is laid over the game's own raft, all but the sail's mark, which moves with the cloth.
public static class RaftMade
{
    const int Seed = 1656;
    const float Rope = BuiltParts.Rope;

    static float U(int i, int k) => Seeded.Unit(Seed, i, k);

    static float Off(int i, int k) => U(i, k) * 2f - 1f;

    static RaftParts.Raft Hull => RaftKeeps.Hull;

    static float Deck(float x) => Hull.Top(x, 0.02f);

    public static RaftSkins Build(RaftDressed d)
    {
        var all = new RaftSkins();
        all.Take(Logs(d));
        Oars(all, d);
        Rig(all, d);
        AnchorGear(all, d);
        if (d.Has(RaftStep.PaintedSail)) Mark(all, d);
        all.Take(Over(d));
        return all;
    }

    public static RaftSkins Over(RaftDressed d)
    {
        var all = new RaftSkins();
        if (d.Has(RaftStep.MatAndBox)) MatAndBox(all, d);
        if (d.Has(RaftStep.CargoRack)) Rack(all, d);
        if (d.Has(RaftStep.Shelter)) Shelter(all, d);
        if (d.Has(RaftStep.Lamp)) Lamp(all, d);
        if (d.Has(RaftStep.FishLine)) FishLine(all, d);
        if (d.Has(RaftStep.CarvedPost)) CarvedPost(all, d);
        Gifts(all, d);
        Growth(all, d);
        return all;
    }

    public static RaftSkins Logs(RaftDressed d)
    {
        var s = new RaftSkins();
        var r = Hull;
        foreach (var p in RaftParts.Hull(r))
            if (p.kind != BuiltParts.Kind.Collar) s.Add(p);
        for (int b = 0; b < 2; b++)
        {
            float z = RaftCrossBeams.Middle(b, r.length), t = r.BeamThick;
            for (int i = 0; i < r.logs; i++) Crossing(s, r, i, z, t);
        }
        float wet = RaftSea.WetTo(d.waterline, d.seaOverDeck);
        s.CutBelow(CityLooks.Log, CityLooks.WetLog, v => wet >= -0.001f ? 1f : wet + 0.012f * Mathf.Sin(v.z * 5.1f + v.x * 9f) + 0.01f * Mathf.Sin(v.z * 13f));
        return s;
    }

    static void Crossing(RaftSkins s, RaftParts.Raft r, int i, float z, float t)
    {
        float x = r.LogX(i), d = r.LogThick(i);
        const float thick = Rope * 1.15f;
        for (int k = 0; k < 4; k++)
            s.Bound(CityLooks.Rope, new Vector3(x + (k - 1.5f) * thick * 1.05f, r.BeamY, z), Vector3.forward, Vector3.up, t, t, thick, 10, 2, -30f, 210f);
        foreach (float side in new[] { -1f, 1f })
        {
            for (int k = 0; k < 2; k++)
                s.Bound(CityLooks.Rope, new Vector3(x, -d * 0.5f, z + side * (t * 0.5f + Rope * 1.6f + k * thick * 1.05f)), Vector3.right, Vector3.up, d, d, thick, 10, 2, 5f, 175f);
            var lean = Quaternion.Euler(0f, 90f + side * RaftParts.Frap, 0f);
            float top = r.BeamY + t * 0.5f, off = d * 0.5f * 0.35f;
            s.Turn(CityLooks.Rope, new Vector3(x, r.BeamY, z), lean * Vector3.right, Vector3.up, t * 1.32f, (top - r.BeamY) * 2f + Rope * (side > 0f ? 3f : 2.2f) + off, thick, 9, 3, -20f, 200f);
        }
    }

    static void Oars(RaftSkins s, RaftDressed d)
    {
        var r = Hull;
        float half = r.beam * 0.5f;
        foreach (int side in new[] { -1, 1 })
        {
            foreach (var p in RaftParts.OarRest(r, side, half)) Lighter(s, p);
            var oar = new RaftSkins();
            foreach (var p in RaftParts.Oar(side, Mathf.Clamp(r.beam * 1.4f, 2f, 4.2f) * 0.8f)) oar.Add(p);
            s.Take(oar.Turned(Quaternion.identity, RaftParts.OarPivot(r, side, half)));
        }
        foreach (var p in RaftParts.SteerRest(r)) Lighter(s, p);
        foreach (var p in RaftParts.Seat(new Vector3(0f, 0f, -0.45f))) Lighter(s, p);
        var helm = new RaftSkins();
        foreach (var p in RaftParts.Tiller(0.9f * 0.7f)) Lighter(helm, p);
        const float loom = 1.5f, blade = RaftParts.SteerBladeLong;
        foreach (var p in RaftParts.SteeringOar(loom, Mathf.Asin(0.27f / (loom - blade * 0.5f)) * Mathf.Rad2Deg)) helm.Add(p);
        s.Take(helm.Turned(Quaternion.Euler(0f, d.helm, 0f), RaftParts.SteerPivot(r)));
        s.CutBelow(CityLooks.Pole, CityLooks.OldLog, _ => d.waterline);
    }

    static void Lighter(RaftSkins s, BuiltParts.Part p)
    {
        if (p.shape == BuiltParts.Shape.Torus) s.Turn(CityLooks.Rope, p.at, p.Right, p.Up, p.size.x - 2f * p.size.z, p.size.y - 2f * p.size.z, p.size.z, 9, 3);
        else if (p.shape == BuiltParts.Shape.Band) s.Bound(CityLooks.Rope, p.at, p.Right, p.Up, p.size.x * 1.12f, p.size.y * 1.12f, p.size.z, 9);
        else s.Add(p);
    }

    static void Rig(RaftSkins s, RaftDressed d)
    {
        var r = Hull;
        float z = RaftKeeps.Design.mastForward, top = RaftKeeps.SailFoot + RaftKeeps.Tall + 0.4f;
        foreach (var p in RaftParts.MastPartner(r, z, RaftKeeps.MastWidth)) Lighter(s, p);
        s.Rod(CityLooks.Pole, new Vector3(0f, -0.2f, z), new Vector3(0f, top, z), RaftKeeps.MastWidth, 8);
        var turn = RaftKeeps.SailTurn(d.boom);
        var mast = new Vector3(0f, 0f, z);
        float yard = RaftKeeps.Wide * 0.54f, high = RaftKeeps.SailFoot + RaftKeeps.Tall, ahead = (d.boom < 0f ? -1f : 1f) * (RaftKeeps.MastWidth * 0.5f + RaftKeeps.YardRound * 0.5f);
        s.Rod(CityLooks.Pole, mast + turn * new Vector3(ahead, high, -yard), mast + turn * new Vector3(ahead, high, yard), RaftKeeps.YardRound, 7);
        s.Lashed(CityLooks.Rope, mast + turn * new Vector3(ahead * 0.5f, high, 0f), Vector3.up, 0.12f, 3, 0.02f);
        var sail = RaftKeeps.Sail(d.boom, d.fill);
        const int across = SailShape.Across, up = SailShape.Up;
        Vector3 At(int i, int j) => sail[j * (across + 1) + i];
        s.Sheet(CityLooks.SailLook, (u, v) => At(Mathf.RoundToInt(u * across), Mathf.RoundToInt(v * up)), across, up, RaftKeeps.Wide, RaftKeeps.Tall);
        var edge = new List<Vector3>();
        for (int j = up; j > 0; j -= 2) edge.Add(At(0, j));
        for (int i = 0; i < across; i += 2) edge.Add(At(i, 0));
        for (int j = 0; j <= up; j += 2) edge.Add(At(across, j));
        s.Along(CityLooks.Rope, edge, _ => 0.011f, 3, false);
        for (int i = 1; i < across; i += 3) s.Turn(CityLooks.Rope, mast + turn * new Vector3(ahead, high - 0.02f, (0.5f - i / (float)across) * RaftKeeps.Wide), turn * Vector3.right, Vector3.up, 0.08f, 0.1f, 0.012f, 6, 3);
        var (port, starboard) = RaftKeeps.Clews(sail);
        foreach (int side in new[] { -1, 1 })
        {
            var cleat = RaftKeeps.Cleat(side);
            s.Rope(CityLooks.Rope, 0.02f, 4, cleat, side < 0 ? port : starboard);
            s.Box(CityLooks.WornPlank, cleat, new Vector3(0.12f, 0.05f, 0.05f));
        }
        s.Rope(CityLooks.Rope, 0.016f, 3, new Vector3(0.1f, 0.05f, z), new Vector3(0.07f, high, z));
        s.Rod(CityLooks.Log, new Vector3(0.42f, 0.045f, -1.4f), new Vector3(0.42f, 0.045f, 1f), 0.09f, 7);
        var wind = new Vector3(0.45f, -0.05f, 0.9f).normalized;
        s.Sheet(CityLooks.Cloth, (u, v) => new Vector3(0f, top - 0.02f - 0.07f * v, z) + wind * (0.34f * u) + Vector3.right * (0.02f * Mathf.Sin(u * 7f)), 4, 1, 0.34f, 0.07f);
        s.Rod(CityLooks.Log, new Vector3(-0.55f, -0.06f, -1.65f), new Vector3(-0.55f, 0.18f, -1.65f), 0.05f);
        s.Round(CityLooks.Tarred, new Vector3(-0.42f, 0.03f, 0.42f), Quaternion.Euler(90f, 0f, 0f), new[] { (0f, 0.02f), (0.12f, 0.04f), (0.3f, 0.075f) }, 8);
    }

    static void AnchorGear(RaftSkins s, RaftDressed d)
    {
        float z = RaftSteps.PostZ;
        if (!d.Has(RaftStep.CarvedPost)) s.Rod(CityLooks.Pole, new Vector3(0f, -0.08f, z), new Vector3(0f, 0.43f, z), 0.09f, 8);
        for (int k = 0; k < 4; k++) s.Turn(CityLooks.Rope, new Vector3(0f, 0.03f + (k % 2) * 0.03f, z), Vector3.right, Vector3.forward, 0.2f + 0.06f * (k / 2), 0.2f + 0.06f * (k / 2), 0.032f, 10, 3);
        float waist = d.Has(RaftStep.CarvedPost) ? 0.17f : 0.12f;
        s.Turn(CityLooks.Rope, new Vector3(0f, d.Has(RaftStep.CarvedPost) ? 0.225f : 0.34f, z), Vector3.right, Vector3.forward, waist, waist, 0.03f, 8, 3);
        s.Add(CityLooks.Damp, BuiltParts.Shape.Cask, new Vector3(0.35f, 0.1f, 1.65f), new Vector3(0.3f, 0.24f, 0.3f), Quaternion.Euler(0f, 90f, 0f));
        s.Turn(CityLooks.Rope, new Vector3(0.35f, 0.1f, 1.65f), Vector3.right, Vector3.up, 0.36f, 0.29f, 0.03f, 10, 3);
        s.Turn(CityLooks.Rope, new Vector3(0.35f, 0.1f, 1.65f), Vector3.forward, Vector3.up, 0.35f, 0.29f, 0.03f, 10, 3);
        for (int k = 0; k < 3; k++) s.Turn(CityLooks.Rope, new Vector3(-0.4f, 0.02f + 0.018f * k, 1.63f), Vector3.right, Vector3.forward, 0.2f - 0.02f * k, 0.2f - 0.02f * k, 0.026f, 10, 3);
    }

    static void MatAndBox(RaftSkins s, RaftDressed d)
    {
        float worn = RaftSea.MatWorn(d.matDays);
        var m = RaftSteps.Mat;
        float Lay(float x, float z) => 0.012f + 0.35f * Mathf.Min(0f, Hull.Top(x, 0.09f)) + 0.004f * Mathf.Sin(z * 17f);
        string mat = worn > 0.3f ? CityLooks.RaftMatWorn : CityLooks.RaftMat;
        float end = (m.hi.z - m.lo.z) * 0.02f * (1f + 2f * worn), wide = m.hi.x - m.lo.x, far = m.hi.z - m.lo.z - 2f * end;
        float Curl(float u, float v) => 0.012f * Mathf.Pow(Mathf.Abs(2f * v - 1f), 9f) * (0.6f + 0.4f * Mathf.Sin(u * 7f + 9f * v));
        s.Sheet(mat, (u, v) => new Vector3(m.lo.x + wide * u, Lay(m.lo.x + wide * u, m.lo.z + end + far * v) + Curl(u, v), m.lo.z + end + far * v), 3, 8, wide, far);
        foreach (float x in new[] { m.lo.x, m.hi.x }) s.Rope(CityLooks.OldRope, 0.022f, 3, new Vector3(x, 0.016f, m.lo.z + end), new Vector3(x, 0.014f, m.hi.z - end));
        int frays = 8 + Mathf.RoundToInt(worn * 34f);
        for (int i = 0; i < frays; i++)
        {
            bool aft = i % 2 == 0;
            float x = Mathf.Lerp(m.lo.x, m.hi.x, U(i, 2)), z = aft ? m.lo.z + end : m.hi.z - end, frayed = (0.03f + 0.07f * worn) * (0.5f + U(i, 3));
            var root = new Vector3(x, 0.014f, z);
            s.Leaf(mat, root, root + new Vector3(Off(i, 4) * 0.03f, -0.005f, aft ? -frayed : frayed), Vector3.right, 0.009f, Vector3.up);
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

    static void Side(RaftSkins s, int side, float[] feet, float railHigh, float middleHigh)
    {
        float inner = side * (RaftSteps.SideIn + 0.02f), outer = side * 1.17f, reach = side * RaftSteps.SideOut, shelf = RaftSteps.ShelfHigh;
        foreach (float z in feet)
        {
            float lean = Off(Mathf.RoundToInt(z * 40f), side + 5) * 0.012f;
            float foot = z == feet[2] ? side * 0.655f : inner;
            s.Rod(CityLooks.Pole, new Vector3(foot, Deck(foot) - 0.05f, z), new Vector3(inner + lean, z == feet[1] ? middleHigh : railHigh, z), 0.046f);
            s.Rod(CityLooks.Pole, new Vector3(outer, Deck(outer) - 0.05f, z), new Vector3(outer - lean, railHigh, z), 0.046f);
            s.Rod(CityLooks.Pole, new Vector3(inner - side * 0.05f, shelf - 0.05f, z + 0.045f), new Vector3(reach, shelf - 0.05f, z + 0.045f), 0.046f);
            foreach (float x in new[] { inner, outer })
            {
                s.Lashed(CityLooks.Rope, new Vector3(x, shelf - 0.045f, z + 0.02f), new Vector3(0.6f * side, 0.8f, 0f), 0.085f, 2);
                float low = x == inner ? foot : x;
                s.Lashed(CityLooks.Rope, new Vector3(low, Deck(low) + 0.02f, z), Vector3.up, 0.05f, 2, 0.022f);
            }
        }
    }

    static readonly float[] SideFeet = { -1.84f, -1.12f, -0.42f };

    static void Rack(RaftSkins s, RaftDressed d)
    {
        const float rail = 0.6f;
        Side(s, 1, SideFeet, rail + 0.05f, rail + 0.05f);
        for (int k = 0; k < 6; k++)
        {
            float x = Mathf.Lerp(RaftSteps.SideIn + 0.01f, RaftSteps.SideOut - 0.02f, k / 5f);
            s.Rod(k % 2 == 0 ? CityLooks.Pole : CityLooks.WornPlank, new Vector3(x, RaftSteps.ShelfHigh - 0.012f, RaftSteps.SideAft + 0.03f * U(k, 20)), new Vector3(x, RaftSteps.ShelfHigh - 0.012f, RaftSteps.SideFore - 0.02f - 0.03f * U(k, 21)), 0.04f, 5);
        }
        foreach (float x in new[] { RaftSteps.SideIn + 0.02f, 1.17f })
        {
            s.Rod(CityLooks.Pole, new Vector3(x, rail, RaftSteps.SideAft + 0.01f), new Vector3(x, rail, RaftSteps.SideFore - 0.01f), 0.042f);
            foreach (float z in SideFeet) s.Lashed(CityLooks.Rope, new Vector3(x, rail, z), new Vector3(0f, 0.7f, 0.7f), 0.075f, 2);
        }
        if (d.cargo > 0f) Cargo(s, d.cargo);
    }

    static void Cargo(RaftSkins s, float full)
    {
        float floor = RaftSteps.ShelfHigh + 0.01f;
        if (full > 0.6f)
            foreach (var (x, y, thick) in new[] { (0.99f, floor + 0.36f, 0.2f) })
                s.Add(CityLooks.Log, BuiltParts.Shape.Hewn, new Vector3(x, y, -1.2f), new Vector3(thick, thick, 1.4f), Quaternion.Euler(0f, 1.5f, 0f));
        void Sack(Vector3 at, float wide, float high, float yaw, Vector2 lean, int key, Quaternion? laid = null)
        {
            const int sides = 2 * SoftShapes.Pleats;
            var turn = laid ?? Quaternion.Euler(0f, yaw, 0f);
            s.Skin(CityLooks.SackCloth, (i, j) => at + turn * SoftShapes.Sack(2f * Mathf.PI * (i % sides) / sides, j, high, wide * 0.5f, lean, key), sides, SoftShapes.SackRows, (i, j) => new Vector2(i / (float)sides, j / (float)SoftShapes.SackRows), Vector3.up, true);
            var neck = at + turn * SoftShapes.SackNeck(high, lean);
            for (int k = 0; k < 2; k++) s.Bound(CityLooks.OldRope, neck + turn * Vector3.up * (0.011f * k), turn * Vector3.right, turn * Vector3.forward, wide * 0.2f, wide * 0.2f, 0.013f, 7);
            var end = neck + turn * new Vector3(wide * 0.1f, 0f, 0.01f);
            s.Rope(CityLooks.OldRope, 0.01f, 3, end, end + turn * new Vector3(0.03f, -0.02f, 0.015f), end + turn * new Vector3(0.045f, -0.08f, 0.02f));
        }
        Basket(s, new Vector3(0.9f, floor, -0.56f), 0.27f, 0.19f);
        Jar(s, new Vector3(1.16f, floor, -0.72f), 0.24f, 0.3f);
        Sack(new Vector3(0.93f, floor, -0.94f), 0.29f, 0.3f, 20f, new Vector2(0.02f, -0.05f), 1);
        Sack(new Vector3(1.0f, floor, -1.25f), 0.33f, 0.27f, 70f, new Vector2(-0.05f, 0.03f), 2);
        if (full > 0.4f) Sack(new Vector3(0.83f, floor + 0.15f, -1.17f), 0.2f, 0.29f, 0f, new Vector2(0f, 0.03f), 3, Quaternion.Euler(-68f, 160f, 0f));
        if (full > 0.3f) Jar(s, new Vector3(1.08f, floor, -1.68f), 0.27f, 0.32f);
        Jar(s, new Vector3(0.84f, floor, -1.72f), 0.2f, 0.27f);
        if (full <= 0.6f) return;
        foreach (float z in new[] { -0.84f, -1.55f })
            s.Rope(CityLooks.Rope, 0.018f, 4, new Vector3(0.71f, 0.6f, z), new Vector3(0.882f, 0.755f, z), new Vector3(0.93f, 0.809f, z), new Vector3(0.99f, 0.827f, z), new Vector3(1.05f, 0.809f, z), new Vector3(1.098f, 0.755f, z), new Vector3(1.17f, 0.6f, z));
    }

    static void Jar(RaftSkins s, Vector3 at, float wide, float high)
    {
        s.Round(CityLooks.Clay, at, Quaternion.identity, new[] { (0f, wide * 0.3f), (high * 0.3f, wide * 0.5f), (high * 0.6f, wide * 0.46f), (high * 0.85f, wide * 0.22f), (high, wide * 0.27f) }, 10);
        s.Round(CityLooks.OldSail, at + Vector3.up * high, Quaternion.identity, new[] { (0f, wide * 0.29f), (0.02f, wide * 0.24f), (0.03f, 0f) }, 8);
    }

    static void Basket(RaftSkins s, Vector3 at, float wide, float high)
    {
        s.Round(CityLooks.RaftMatWorn, at, Quaternion.identity, new[] { (0f, wide * 0.38f), (high * 0.5f, wide * 0.5f), (high, wide * 0.49f) }, 12);
        s.Turn(CityLooks.OldRope, at + Vector3.up * high, Vector3.right, Vector3.forward, wide * 0.98f, wide * 0.98f, 0.025f, 9, 3);
        for (int i = 0; i < 4; i++) s.Round(CityLooks.OldLog, at + new Vector3(0.06f * Mathf.Cos(i * 1.7f), high * 0.8f, 0.06f * Mathf.Sin(i * 1.7f)), Quaternion.Euler(20f * i, 0f, 30f), new[] { (0f, 0.02f), (0.04f, 0.06f), (0.1f, 0.055f), (0.13f, 0.01f) }, 6);
    }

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

    static void Shelter(RaftSkins s, RaftDressed d)
    {
        float shelf = RaftSteps.ShelfHigh, inner = -(RaftSteps.SideIn + 0.02f), outer = -1.17f, reach = -RaftSteps.SideOut;
        Side(s, -1, SideFeet, RaftSteps.EavesHigh + 0.1f, shelf + 0.03f);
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
            foreach (float z in SideFeet)
                if (x == outer || z != SideFeet[1]) s.Lashed(CityLooks.Rope, new Vector3(x, RaftSteps.EavesHigh + 0.06f, z), new Vector3(0f, 0.7f, 0.7f), 0.07f, 2);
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
        foreach (float z in SideFeet)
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

    public static Vector3 LampAt => new(RaftSteps.LampX - 0.2f, RaftSteps.LampHangs, RaftSteps.LampZ);

    static void Lamp(RaftSkins s, RaftDressed d)
    {
        float x = RaftSteps.LampX, z = RaftSteps.LampZ;
        s.Along(CityLooks.Pole, new[] { new Vector3(x, Deck(x) - 0.06f, z), new Vector3(x + 0.008f, 1f, z), new Vector3(x, RaftSteps.LampPole, z) }, i => 0.028f - 0.005f * i, 7);
        s.Rod(CityLooks.Pole, new Vector3(x + 0.05f, RaftSteps.LampPole - 0.1f, z), new Vector3(x - 0.27f, RaftSteps.LampPole - 0.04f, z), 0.03f, 5);
        s.Rod(CityLooks.Pole, new Vector3(x, RaftSteps.LampPole - 0.32f, z), new Vector3(x - 0.17f, RaftSteps.LampPole - 0.07f, z), 0.022f, 5);
        s.Lashed(CityLooks.Rope, new Vector3(x, RaftSteps.LampPole - 0.09f, z), new Vector3(0.6f, 0.8f, 0f), 0.06f, 3);
        foreach (float y in new[] { 0.02f, 0.06f }) s.Lashed(CityLooks.Rope, new Vector3(x, Deck(x) + y, z), Vector3.up, 0.06f, 2, 0.022f);
        var at = LampAt;
        s.Rope(CityLooks.Rope, 0.012f, 3, new Vector3(at.x, RaftSteps.LampPole - 0.055f, z), at + Vector3.up * 0.15f);
        s.Round(CityLooks.LampGlass, at + Vector3.down * 0.085f, Quaternion.identity, new[] { (0f, 0.055f), (0.05f, 0.075f), (0.12f, 0.072f), (0.165f, 0.05f) }, 8);
        s.Round(CityLooks.Bronze, at + Vector3.down * 0.115f, Quaternion.identity, new[] { (0f, 0.045f), (0.02f, 0.068f), (0.035f, 0.062f) }, 8);
        if (!d.Has(RaftGift.GlowCap)) s.Round(CityLooks.Bronze, at + Vector3.up * 0.075f, Quaternion.identity, new[] { (0f, 0.09f), (0.035f, 0.045f), (0.075f, 0.012f) }, 8);
        for (int k = 0; k < 4; k++)
        {
            float a = Mathf.PI * (0.25f + 0.5f * k);
            var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            s.Rod(CityLooks.Bronze, at + way * 0.078f + Vector3.down * 0.09f, at + way * 0.07f + Vector3.up * 0.085f, 0.009f, 3, false);
        }
    }

    static void FishLine(RaftSkins s, RaftDressed d)
    {
        float z = RaftSteps.LampZ, y = RaftSteps.LineHigh;
        var a = new Vector3(RaftSteps.LineX, y, z);
        var b = new Vector3(RaftSteps.LampX, y, z);
        s.Rod(CityLooks.Pole, new Vector3(a.x, Deck(a.x) - 0.06f, z), new Vector3(a.x, y + 0.06f, z), 0.046f);
        s.Lashed(CityLooks.Rope, new Vector3(a.x, Deck(a.x) + 0.03f, z), Vector3.up, 0.05f, 3, 0.022f);
        s.Lashed(CityLooks.Rope, a, Vector3.up, 0.046f, 2);
        s.Lashed(CityLooks.Rope, b, Vector3.up, 0.05f, 2);
        const float sag = 0.05f;
        s.Hung(CityLooks.Rope, a, b, sag, 0.014f);
        for (int i = 0; i < d.fish; i++)
        {
            float t = (i + 0.7f + 0.2f * Off(i, 50)) / (d.fish + 1f), size = 0.23f + 0.12f * U(i, 51);
            Fish(s, RaftSkins.HungAt(a, b, sag, t), size, i);
        }
    }

    static readonly (float middle, float edge, float wide)[] FishRows = { (0.035f, -0.06f, 0.125f), (0.07f, 0.045f, 0.07f), (0.15f, 0.15f, 0.03f), (0.25f, 0.25f, 0.095f), (0.4f, 0.4f, 0.17f), (0.58f, 0.58f, 0.2f), (0.76f, 0.75f, 0.17f), (0.88f, 0.87f, 0.125f), (0.95f, 1f, 0.045f) };

    static void Fish(RaftSkins s, Vector3 hook, float size, int key)
    {
        var turn = Quaternion.Euler(5f * Off(key, 52), 90f + 26f * Off(key, 53), 4f * Off(key, 59));
        float wide = 0.78f + 0.42f * U(key, 54), wring = 0.05f * Off(key, 56), under = 0.055f + 0.02f * U(key, 60);
        Vector3 out_ = turn * Vector3.right, over = turn * Vector3.forward, tail = hook + Vector3.down * under;
        Vector3 On(int side, int k, float share)
        {
            var (middle, edge, half) = FishRows[k];
            float a = Mathf.Lerp(middle, edge, share * share), fold = k < 3 ? 0.1f : 0.34f + 0.3f * U(key * 2 + (side + 1) / 2, 55), ragged = 1f + 0.1f * Off(key * 16 + k + (side + 1) * 4, 57);
            float reach = side * share * half * wide * ragged;
            return tail + turn * new Vector3(size * (Mathf.Abs(reach) * fold - 0.09f * half * Mathf.Sin(Mathf.PI * share) + 0.012f * Mathf.Sin(a * 8f + key)), -(a - 0.15f) * size, size * (reach + wring * a));
        }
        foreach (int side in new[] { -1, 1 })
            s.Skin(CityLooks.SplitFish, (i, j) => On(side, j, i * 0.5f), 2, FishRows.Length - 1, (i, j) => new Vector2(0.5f + side * 0.245f * i, 1f - Mathf.Clamp(Mathf.Lerp(FishRows[j].middle, FishRows[j].edge, i * i * 0.25f) + (j < 3 ? 0f : 0.01f), 0.002f, 0.998f)), out_);
        foreach (int side in new[] { -1, 1 })
        {
            Vector3 gill = On(side, 6, 0.93f), below = On(side, 7, 0.95f);
            s.Laid(CityLooks.SplitFish, On(side, 5, 0.97f) * 0.4f + gill * 0.6f, Vector3.Lerp(gill, below, 0.35f), gill + turn * new Vector3(0.012f, 0.04f + 0.025f * U(key + 40 * side + 40, 61), side * (0.016f + 0.014f * U(key + 40 * side + 40, 62))) * (size * 3.4f), new Vector2(0.45f, 0.93f), new Vector2(0.55f, 0.93f), new Vector2(0.5f, 0.998f), out_, out_, out_);
        }
        s.Bound(CityLooks.Rope, hook, Vector3.up, out_, 0.014f, 0.014f, 0.009f, 6);
        s.Rope(CityLooks.Rope, 0.009f, 3, hook + out_ * 0.01f, tail + out_ * 0.012f, tail - out_ * 0.01f + Vector3.down * 0.004f, hook - out_ * 0.01f);
        for (int k = 0; k < 2; k++) s.Bound(CityLooks.Rope, tail + Vector3.up * (0.009f * (k - 0.5f)), over, out_, 0.06f * size * wide, 0.02f, 0.009f, 6);
    }

    public static readonly (Vector2[] line, float wide, float ends, bool red)[][] Marks =
    {
        new[]
        {
            (new Vector2[] { new(0.03f, -0.29f), new(0.01f, -0.14f), new(-0.01f, 0.04f), new(0f, 0.2f) }, 0.3f, 0.07f, true),
            (new Vector2[] { new(0.03f, 0.12f), new(-0.12f, 0.2f), new(-0.33f, 0.3f), new(-0.5f, 0.47f) }, 0.2f, 0.1f, true),
            (new Vector2[] { new(-0.03f, 0.12f), new(0.12f, 0.2f), new(0.34f, 0.31f), new(0.51f, 0.49f) }, 0.2f, 0.1f, true),
            (new Vector2[] { new(-0.56f, -0.34f), new(-0.38f, -0.26f), new(-0.2f, -0.34f), new(0f, -0.27f), new(0.2f, -0.35f), new(0.38f, -0.27f), new(0.56f, -0.34f) }, 0.055f, 0.055f, false),
        },
        new[]
        {
            (Circle(0.27f, 0f, 0f, 13), 0.08f, 0.08f, true),
            (Circle(0.065f, 0f, 0f, 9), 0.13f, 0.13f, true),
            (new Vector2[] { new(0f, 0.36f), new(0.02f, 0.54f) }, 0.06f, 0.06f, true),
            (new Vector2[] { new(0.26f, 0.26f), new(0.4f, 0.38f) }, 0.06f, 0.06f, true),
            (new Vector2[] { new(-0.26f, 0.26f), new(-0.39f, 0.39f) }, 0.06f, 0.06f, true),
            (new Vector2[] { new(0.36f, 0f), new(0.54f, 0.01f) }, 0.06f, 0.06f, true),
            (new Vector2[] { new(-0.36f, 0f), new(-0.53f, -0.02f) }, 0.06f, 0.06f, true),
            (new Vector2[] { new(-0.56f, -0.42f), new(-0.3f, -0.36f), new(0f, -0.43f), new(0.3f, -0.36f), new(0.56f, -0.42f) }, 0.05f, 0.05f, false),
        },
        new[]
        {
            (new Vector2[] { new(-0.1f, 0.44f), new(0.08f, 0.38f), new(0.12f, 0.2f), new(0.09f, -0.1f), new(0f, -0.32f), new(-0.18f, -0.38f), new(-0.32f, -0.26f), new(-0.34f, -0.08f) }, 0.09f, 0.09f, true),
            (new Vector2[] { new(-0.34f, -0.08f), new(-0.22f, -0.15f) }, 0.07f, 0.07f, true),
            (new Vector2[] { new(0.28f, 0.36f), new(0.4f, 0.2f), new(0.28f, 0.04f) }, 0.05f, 0.05f, false),
            (new Vector2[] { new(0.42f, 0.36f), new(0.54f, 0.2f), new(0.42f, 0.04f) }, 0.05f, 0.05f, false),
        },
    };

    static Vector2[] Circle(float round, float x, float y, int parts)
    {
        var line = new Vector2[parts + 1];
        for (int i = 0; i <= parts; i++) line[i] = new Vector2(x + round * Mathf.Cos(2f * Mathf.PI * i / parts + 0.4f), y + round * Mathf.Sin(2f * Mathf.PI * i / parts + 0.4f));
        return line;
    }

    static List<Vector2> Rounded(Vector2[] line, int parts)
    {
        var points = new List<Vector2>();
        for (int i = 0; i + 1 < line.Length; i++)
        {
            Vector2 a = line[Mathf.Max(i - 1, 0)], b = line[i], c = line[i + 1], e = line[Mathf.Min(i + 2, line.Length - 1)];
            for (int j = 0; j < parts; j++)
            {
                float t = j / (float)parts;
                points.Add((b * 2f + (c - a) * t + (a * 2f - b * 5f + c * 4f - e) * (t * t) + (b * 3f - a - c * 3f + e) * (t * t * t)) * 0.5f);
            }
        }
        points.Add(line[line.Length - 1]);
        return points;
    }

    const float MarkSize = 2.15f, MarkHigh = 0.53f;

    static void Mark(RaftSkins s, RaftDressed d)
    {
        var sail = RaftKeeps.Sail(d.boom, d.fill);
        const int across = SailShape.Across, up = SailShape.Up;
        Vector3 On(Vector2 at)
        {
            float u = at.x * across, v = at.y * up;
            int i = (int)u, j = (int)v;
            Vector3 a = sail[j * (across + 1) + i], b = sail[j * (across + 1) + i + 1], c = sail[(j + 1) * (across + 1) + i], e = sail[(j + 1) * (across + 1) + i + 1];
            return Vector3.Lerp(Vector3.Lerp(a, b, u - i), Vector3.Lerp(c, e, u - i), v - j);
        }
        var n = RaftKeeps.SailTurn(d.boom) * Vector3.right;
        foreach (var (look, p, q, r, t) in MarkOnSail(d.mark))
        {
            Vector3 a = On(p), b = On(q), c = On(r), e = On(t);
            foreach (int face in new[] { -1, 1 })
            {
                var off = n * (0.018f * face);
                s.Triangle(look, a + off, b + off, c + off, n * face);
                s.Triangle(look, a + off, c + off, e + off, n * face);
            }
        }
    }

    public static IEnumerable<(string look, Vector2 a, Vector2 b, Vector2 c, Vector2 e)> MarkOnSail(int mark, int fine = 1)
    {
        static Vector2 On(Vector2 m) => new(Mathf.Clamp(0.5f + m.x * MarkSize / RaftKeeps.Wide, 0f, 0.9999f), Mathf.Clamp(MarkHigh + m.y * MarkSize / RaftKeeps.Tall, 0f, 0.9999f));
        var marks = Marks[Mathf.Abs(mark) % Marks.Length];
        for (int k = 0; k < marks.Length; k++)
        {
            var (line, wide, ends, red) = marks[k];
            string look = red ? CityLooks.MarkRed : CityLooks.MarkBlack;
            bool closed = (line[0] - line[line.Length - 1]).sqrMagnitude < 1e-6f;
            var points = Rounded(line, (line.Length > 8 ? 2 : 4) * fine);
            for (int i = 0; i + 1 < points.Count; i++)
            {
                Vector2 Side(int n)
                {
                    int last = points.Count - 1;
                    var way = points[n == last && closed ? 1 : Mathf.Min(n + 1, last)] - points[n == 0 && closed ? last - 1 : Mathf.Max(n - 1, 0)];
                    way = way.normalized;
                    float end = closed ? 1f : Mathf.Min(1f, 0.4f + 0.3f * Mathf.Min(n, last - n));
                    return new Vector2(-way.y, way.x) * (Mathf.Lerp(wide, ends, n / (points.Count - 1f)) * 0.5f * end * (1f + 0.09f * Off(k * 100 + (closed && n == last ? 0 : n / fine), 60) * (fine > 1 ? 0.4f : 1f)));
                }
                Vector2 s0 = Side(i), s1 = Side(i + 1);
                yield return (look, On(points[i] - s0), On(points[i] + s0), On(points[i + 1] + s1), On(points[i + 1] - s1));
            }
        }
    }

    static void CarvedPost(RaftSkins s, RaftDressed d)
    {
        var at = new Vector3(0f, 0f, RaftSteps.PostZ);
        foreach (var (low, high, foot, head) in new[] { (-0.1f, 0.075f, 0.09f, 0.092f), (0.075f, 0.19f, 0.1f, 0.1f), (0.19f, 0.255f, 0.078f, 0.078f), (0.255f, 0.31f, 0.098f, 0.09f) })
            s.Round(CityLooks.OldLog, at, Quaternion.Euler(0f, 22.5f, 0f), new[] { (low, foot), (high, head) }, 8);
        for (int k = 0; k < 8; k++)
        {
            float a = 2f * Mathf.PI * (k + 0.5f) / 8f, b = a + Mathf.PI / 8f, c = a - Mathf.PI / 8f;
            Vector3 On(float w, float y, float r) => at + new Vector3(Mathf.Cos(w) * r, y, Mathf.Sin(w) * r);
            var n = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            s.Triangle(CityLooks.OldRed, On(b, 0.085f, 0.1025f), On(c, 0.085f, 0.1025f), On(a, 0.178f, 0.1025f), n);
        }
        var neck = new[] { at + new Vector3(0f, 0.25f, -0.07f), at + new Vector3(0f, 0.305f, 0.01f), at + new Vector3(0f, 0.325f, 0.1f), at + new Vector3(0f, 0.345f, 0.2f), at + new Vector3(0f, 0.36f, 0.28f), at + new Vector3(0f, 0.352f, 0.36f) };
        float[] round = { 0.05f, 0.075f, 0.058f, 0.046f, 0.06f, 0.036f };
        s.Along(CityLooks.OldLog, neck, i => round[i], 9);
        s.Along(CityLooks.OldRed, new[] { at + new Vector3(0f, 0.355f, 0.34f), at + new Vector3(0f, 0.345f, 0.42f), at + new Vector3(0f, 0.31f, 0.49f) }, i => 0.03f - 0.0125f * i, 6);
        s.Leaf(CityLooks.OldRed, at + new Vector3(0f, 0.31f, -0.05f), at + new Vector3(0f, 0.3f, -0.22f), Vector3.right, 0.13f, Vector3.up, 0.6f);
        foreach (float along in new[] { 0.1f, 0.15f, 0.2f }) s.Turn(CityLooks.MarkRed, at + new Vector3(0f, 0.325f + (along - 0.1f) * 0.2f, along), Vector3.right, new Vector3(0f, 0.98f, -0.2f), 0.108f - 0.14f * (along - 0.1f), 0.108f - 0.14f * (along - 0.1f), 0.01f, 9, 3);
        foreach (int side in new[] { -1, 1 })
        {
            var eye = at + new Vector3(side * 0.053f, 0.372f, 0.29f);
            s.Round(d.Has(RaftGift.PearlEye) ? CityLooks.SaltWhite : CityLooks.MarkBlack, eye, Quaternion.Euler(0f, 0f, side * -80f), new[] { (0f, 0.02f), (0.009f, 0.015f), (0.013f, 0.004f) }, 8);
            for (int k = 0; k < 3; k++) s.Leaf(k == 1 ? CityLooks.OldRed : CityLooks.OldPlank, at + new Vector3(side * 0.08f, 0.31f - 0.03f * k, 0.05f - 0.02f * k), at + new Vector3(side * (0.13f - 0.012f * k), 0.27f - 0.045f * k, -0.17f + 0.03f * k), Vector3.up, 0.07f, new Vector3(side, 0.3f, 0f), 0.6f);
        }
    }

    static void Gifts(RaftSkins s, RaftDressed d)
    {
        if (d.Has(RaftGift.ShellString) && d.Has(RaftStep.Shelter))
        {
            Vector3 a = new(-RaftSteps.HutIn - 0.03f, 1.3f, RaftSteps.HutAft + 0.1f), b = new(-RaftSteps.HutIn - 0.03f, 1.3f, RaftSteps.HutFore - 0.08f);
            s.Hung(CityLooks.Rope, a, b, 0.05f, 0.008f, 5);
            for (int i = 0; i < 11; i++)
            {
                var at = RaftSkins.HungAt(a, b, 0.05f, (i + 0.8f) / 12f);
                s.Leaf(i % 3 == 0 ? CityLooks.Clay : CityLooks.OldBone, at, at + new Vector3(0.004f, -0.05f - 0.012f * U(i, 70), 0.006f), Vector3.forward, 0.035f, Vector3.right, 0.6f);
            }
        }
        if (d.Has(RaftGift.SheepBell) && d.Has(RaftStep.CargoRack)) Bell(s, new Vector3(RaftSteps.SideIn - 0.005f, 0.57f, -0.86f), 0.05f, 0.08f, CityLooks.Smoked);
        if (d.Has(RaftGift.BlackMirror) && d.Has(RaftStep.Shelter))
        {
            var at = new Vector3(-0.98f, 0.98f, RaftSteps.SideAft + 0.03f);
            s.Round(CityLooks.BlackGlass, at, Quaternion.Euler(90f, 0f, 0f), new[] { (0f, 0.085f), (0.012f, 0.08f) }, 10);
            s.Turn(CityLooks.WornMat, at, Vector3.right, Vector3.up, 0.165f, 0.165f, 0.022f, 10, 3);
            s.Rope(CityLooks.Rope, 0.008f, 3, at + new Vector3(-0.05f, 0.075f, 0.01f), at + new Vector3(0f, 0.2f, 0.005f), at + new Vector3(0.05f, 0.075f, 0.01f));
        }
        if (d.Has(RaftGift.SaltLump) && d.Has(RaftStep.Shelter))
        {
            var at = new Vector3(-1.3f, 1.12f, -0.44f);
            s.Rope(CityLooks.Rope, 0.01f, 3, at + Vector3.up * 0.14f, at + Vector3.up * 0.05f);
            s.Round(CityLooks.SaltWhite, at + Vector3.down * 0.05f, Quaternion.Euler(0f, 20f, 6f), new[] { (0f, 0.02f), (0.02f, 0.045f), (0.07f, 0.042f), (0.1f, 0.014f) }, 5);
            for (int k = 0; k < 3; k++) s.Turn(CityLooks.OldRope, at, Quaternion.Euler(0f, 60f * k, 0f) * Vector3.right, Vector3.up, 0.09f, 0.105f, 0.006f, 8, 3);
        }
        if (d.Has(RaftGift.CrabFloat) && d.Has(RaftStep.CargoRack))
        {
            var at = new Vector3(1.24f, 0.5f, RaftSteps.SideAft + 0.02f);
            string[] looks = { CityLooks.OldRed, CityLooks.WhiteBoard, CityLooks.OchreBoard };
            for (int k = 0; k < 3; k++) s.Round(looks[k], at + new Vector3(0.015f * k, -0.085f * k, -0.01f), Quaternion.Euler(0f, 0f, 10f * k), new[] { (-0.036f, 0.02f), (-0.02f, 0.04f), (0.02f, 0.04f), (0.036f, 0.02f) }, 8);
            s.Rope(CityLooks.Rope, 0.012f, 3, new Vector3(1.17f, 0.6f, RaftSteps.SideAft + 0.04f), at + Vector3.up * 0.04f, at + new Vector3(0.03f, -0.24f, 0f));
        }
        if (!d.Has(RaftStep.Lamp)) return;
        if (d.Has(RaftGift.GlowCap)) s.Round(CityLooks.CapRim, LampAt + Vector3.up * 0.055f, Quaternion.identity, new[] { (0f, 0.15f), (0.02f, 0.155f), (0.06f, 0.12f), (0.095f, 0.06f), (0.105f, 0.012f) }, 10, false);
        if (d.Has(RaftGift.ShipBell)) Bell(s, new Vector3(RaftSteps.LampX + 0.045f, RaftSteps.LampPole - 0.13f, RaftSteps.LampZ), 0.055f, 0.1f, CityLooks.Bronze);
        if (d.Has(RaftGift.FeatherVane))
        {
            var at = new Vector3(RaftSteps.LampX, RaftSteps.LampPole + 0.02f, RaftSteps.LampZ);
            s.Rod(CityLooks.Pole, at + Vector3.down * 0.04f, at + Vector3.up * 0.12f, 0.012f, 4);
            var wind = new Vector3(0.45f, 0f, 0.9f).normalized;
            var side = Vector3.Cross(Vector3.up, wind);
            for (int k = 0; k < 4; k++)
            {
                var root = at + Vector3.up * (0.05f + 0.022f * k);
                s.Leaf(k % 2 == 0 ? CityLooks.WhiteBoard : CityLooks.Smoked, root, root + wind * (0.27f - 0.03f * k) + Vector3.up * (0.05f * (k - 1.5f)), Vector3.up, 0.045f, side, 0.6f);
            }
        }
    }

    static void Bell(RaftSkins s, Vector3 hung, float wide, float high, string look)
    {
        s.Rope(CityLooks.Rope, 0.01f, 3, hung + Vector3.up * 0.03f, hung);
        s.Round(look, hung + Vector3.down * high, Quaternion.identity, new[] { (0f, wide * 0.62f), (high * 0.2f, wide * 0.5f), (high * 0.7f, wide * 0.4f), (high * 0.94f, wide * 0.2f), (high, 0.004f) }, 9, false);
        s.Rod(CityLooks.Tarred, hung + Vector3.down * (high * 0.5f), hung + Vector3.down * (high * 1.12f), 0.01f, 4);
    }

    static void Growth(RaftSkins s, RaftDressed d)
    {
        var r = Hull;
        float weed = RaftSea.Weed(d.daysAfloat), crust = RaftSea.Barnacles(d.daysAfloat);
        int strands = weed <= 0.01f ? 0 : 34, within = weed <= 0.01f ? 0 : 18;
        for (int i = 0; i < r.logs; i++)
        {
            bool outer = i == 0 || i == r.logs - 1;
            float half = r.LogThick(i) * 0.5f, low = d.waterline - 0.02f;
            for (int k = 0; k < (outer ? strands : within); k++)
            {
                int key = i * 100 + k;
                float t = U(i * 100 + k / 5, 80), z = Mathf.Lerp(r.Stern(i) + 0.12f, r.LogMiddle(i) + r.LogLong(i) * 0.5f - 0.35f, t) + 0.07f * Off(key, 86);
                float down = Mathf.Lerp(low, -half * 1.98f, U(key, 81)), dx = Mathf.Sqrt(Mathf.Max(0f, half * half - (down + half) * (down + half))) * (k % 2 == 0 ? -1f : 1f);
                float patch = 0.35f + 0.65f * Mathf.Clamp01(0.5f + Mathf.Sin(z * 3.1f + i * 2f) + 0.4f * Mathf.Sin(z * 7f + i));
                float far = weed * patch * (0.5f + 0.9f * U(key, 82));
                var root = new Vector3(r.LogX(i) + dx, down, z);
                var sway = new Vector3(0.05f * Off(key, 83), 0f, -1f).normalized;
                var line = new Vector3[4];
                for (int j = 0; j < 4; j++)
                {
                    float t1 = j / 3f;
                    line[j] = root + Vector3.down * (far * (t1 - 0.25f * t1 * t1)) + sway * (far * 0.55f * t1 * t1) + Vector3.right * (0.018f * Mathf.Sin(key + j * 2.1f) * t1);
                }
                float lie = Mathf.PI * U(key, 84);
                s.Ribbon(CityLooks.SeaWeed, line, new Vector3(Mathf.Cos(lie), 0f, Mathf.Sin(lie)), 0.026f + 0.026f * U(key, 85));
            }
            int shells = Mathf.RoundToInt(crust * (outer ? 14f : 10f));
            for (int k = 0; k < shells; k++)
            {
                int key = 2000 + i * 40 + k, bed = k / 4;
                float z = Mathf.Lerp(r.Stern(i) + 0.06f, r.LogMiddle(i) + r.LogLong(i) * 0.4f, U(2000 + i * 40 + bed, 90)) + 0.07f * Off(key, 91);
                float a = Mathf.Lerp(200f, 340f, U(2000 + i * 40 + bed, 92)) + 9f * Off(key, 93);
                var way = new Vector3(Mathf.Cos(a * Mathf.Deg2Rad), Mathf.Sin(a * Mathf.Deg2Rad), 0f);
                var at = new Vector3(r.LogX(i), -half, z) + way * (half * 0.97f);
                if (at.y > d.waterline) continue;
                s.Round(CityLooks.Barnacle, at, Quaternion.FromToRotation(Vector3.up, way), new[] { (0f, 0.017f), (0.022f, 0.008f) }, 5);
            }
        }
    }
}
