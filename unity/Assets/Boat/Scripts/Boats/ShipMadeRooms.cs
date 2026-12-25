using System;
using System.Collections.Generic;
using UnityEngine;

// The rooms of the ship made as a home (ShipMade): each room's lining of boards on her frames with the light coming in by her ports, the knees and beams overhead kept inside the plan's own ceiling; the cabin, the crew's own: four berths, each one person's, a tile stove by the door, the chart table under the charm shelf in the bow; the stern room with the great table, the window seat under the stern windows and the shelves; the lower deck where the hired hands row, cook, mend, eat and sleep: a sea chest at each oar, the galley on its box of sand with its flue, a table slung round the mizzen, hammocks rolled by day and slung by night, the stores lashed forward, and through a grating in the floor the hold with her ballast. On the night before the last voyage 24 people's beds and things lie in all of it, their cups on one beam.
public static class ShipMadeRooms
{
    const string Board = CityLooks.ShipBoard, Trodden = CityLooks.ShipTrodden, Tar = CityLooks.ShipTar, Oak = CityLooks.ShipOak, Dark = CityLooks.ShipOakDark, Pale = CityLooks.ShipOakPale, Beam = CityLooks.ShipBeam, Cream = CityLooks.ShipCream, Grey = CityLooks.ShipGrey, Orange = CityLooks.BillOrange, Iron = CityLooks.Soot, Copper = CityLooks.Copper, Rope = CityLooks.Rope;
    const float Main = ShipPlan.MainDeck, Low = ShipPlan.LowerDeck;

    public static readonly Vector3 Galley = new(2.78f, Low, -7.75f);
    public static readonly ShipPlan.Box HoldGrating = new(-0.6f, 3.05f, 0.6f, 4.25f);

    public static void Doorways(KitRecipe r)
    {
        foreach (float z in new[] { ShipPlan.Break, ShipPlan.Forecastle }) r.Threshold(new Vector3(-0.45f, Main, z - 0.1f), new Vector3(0.45f, Main + 2f, z + 0.1f), z);
        r.Threshold(new Vector3(-0.6f, Main - 1.4f, ShipPlan.HatchAft), new Vector3(0.6f, Main, ShipPlan.HatchFore), (ShipPlan.HatchAft + ShipPlan.HatchFore) * 0.5f);
        foreach (var o in ShipPlan.SternWindows) r.Threshold(new Vector3(o.middle.x - 0.2f, o.middle.y - 1f, ShipPlan.Stern), new Vector3(o.middle.x + 0.2f, o.middle.y, ShipPlan.Stern + 0.1f), ShipPlan.Stern);
        for (int k = 0; k < ShipPlan.Portholes.Length; k++) r.Threshold(ShipPlan.Portholes[k].middle - Vector3.up, ShipPlan.Portholes[k].middle, ShipPlan.Portholes[k].middle.z);
    }

    public static void Lay(ShipWright w, ShipDress d)
    {
        Lining(w, d, ShipPlan.LowerDeckRoom, new[] { Low, -2.52f, -2.24f, -1.96f, -1.55f, -1.25f, -1f, ShipPlan.LowerDeckRoom.ceiling + 0.14f });
        Lining(w, d, ShipPlan.SternRoom, new[] { Main, -0.3f, 0f, 0.3f, 0.6f, 0.9f, 1.2f, 1.5f, 1.8f, ShipPlan.SternRoom.ceiling + 0.14f });
        Lining(w, d, ShipPlan.Cabin, new[] { Main, -0.3f, 0f, 0.35f, 0.71f, 0.99f, 1.2f, ShipPlan.Cabin.ceiling + 0.14f });
        ShipMadeDecks.Boards(w, d, "lower deck", ShipPlan.LowerAft, ShipPlan.LowerFore, false, HoldGrating);
        ShipMadeDecks.Boards(w, d, "main deck", ShipPlan.Stern + ShipPlan.Wall, ShipPlan.Break, false);
        ShipMadeDecks.Boards(w, d, "main deck", ShipPlan.Forecastle, ShipPlan.CabinEnd, false);
        ShipMadeDecks.Boards(w, d, "main deck", ShipPlan.LowerAft, ShipPlan.LowerFore, true);
        ShipMadeDecks.Boards(w, d, "wheel deck", ShipPlan.Stern + ShipPlan.Wall, ShipPlan.Break, true);
        ShipMadeDecks.Boards(w, d, "fore deck", ShipPlan.Forecastle, ShipPlan.CabinEnd, true);
        Beams(w, "main deck", ShipPlan.LowerAft, ShipPlan.LowerFore, true);
        Beams(w, "wheel deck", ShipPlan.Stern + 0.3f, ShipPlan.Break, false);
        Beams(w, "fore deck", ShipPlan.Forecastle, ShipPlan.CabinEnd, false);
        Wall(w, ShipPlan.LowerAft, Low, ShipPlan.LowerDeckRoom.ceiling + 0.14f, 1f, null);
        Wall(w, ShipPlan.LowerFore, Low, ShipPlan.LowerDeckRoom.ceiling + 0.14f, -1f, null);
        Wall(w, ShipPlan.CabinEnd, Main, ShipPlan.Cabin.ceiling + 0.14f, -1f, null);
        Wall(w, ShipPlan.Stern + ShipPlan.Wall, Main, ShipPlan.SternRoom.ceiling + 0.14f, 1f, ShipPlan.SternWindows);
        ShipMadeDecks.Stair(w, d, ShipPlan.Hatch);
        if (d.onSlip && !d.Built(ShipStage.SailsAndName) && d.done < SlipGrowth.Furnished) return;
        Masts(w);
        Cabin(w, d);
        SternRoom(w, d);
        LowerDeck(w, d);
        Hold(w);
        foreach (var k in ShipMade.Keepsakes) if (d.Has(k.gift) && ShipMadeThings.Indoors(k.gift)) ShipMadeThings.Keepsake(w, k.gift);
        if (d.age == ShipAge.LastNight) LastNight(w);
    }

    static void Backing(ShipWright w, float side, float a, float b, float[] rows)
    {
        if (b - a < 0.01f) return;
        int from = 0;
        void Run(int to)
        {
            if (to <= from) return;
            Vector3 P(float z, float y) => new(side * (ShipParts.InsideFace(z, y) + 0.06f), y, z);
            const int step = 1;
            for (int j = from; j < to; j += step) w.Flat(Tar, P(a, rows[j]), P(b, rows[j]), P(b, rows[Mathf.Min(to, j + step)]), P(a, rows[Mathf.Min(to, j + step)]), Vector3.left * side, 1);
        }
        for (int j = 1; j < rows.Length; j++)
            if (PortBetween(a, b, rows[j - 1], rows[j] - 0.012f))
            {
                Run(j - 1);
                from = j;
            }
        Run(rows.Length - 1);
    }

    static bool PortBetween(float a, float b, float y0, float y1)
    {
        float m = (a + b) * 0.5f, y = (y0 + y1) * 0.5f;
        foreach (var h in ShipMadeHull.Holes) if (Mathf.Abs(m - h.z) < h.wide * 0.5f && Mathf.Abs(y - h.y) < h.high * 0.5f) return true;
        return false;
    }

    static void Lining(ShipWright w, ShipDress d, ShipPlan.Room room, float[] rows)
    {
        float from = Mathf.Max(room.aft, ShipPlan.Stern + ShipPlan.Wall), to = room.fore;
        var at = new List<float> { from, to };
        foreach (var h in ShipMadeHull.Holes)
            if (h.y > room.floor && h.y < room.ceiling && h.z > from && h.z < to)
            {
                at.Add(h.z - h.wide * 0.5f);
                at.Add(h.z + h.wide * 0.5f);
            }
        for (float z = ShipPlan.PortsFrom - 0.6f - 8.4f; z < to; z += 1.2f) if (z > from + 0.1f && z < to - 0.1f) at.Add(z);
        at.Sort();
        foreach (float side in new[] { -1f, 1f })
        {
            for (int i = 1; i < at.Count; i++) Backing(w, side, at[i - 1], at[i], rows);
            for (int i = 1; i < at.Count; i++)
                for (int j = 1; j < rows.Length; j++)
                {
                    float a = at[i - 1], b = at[i], y0 = rows[j - 1], y1 = rows[j] - 0.012f;
                    if (b - a < 0.01f || PortBetween(a, b, y0, y1)) continue;
                    Vector3 P(float z, float y) => new(side * ShipParts.InsideFace(z, y), y, z);
                    int key = 7000 + j * 19 + Mathf.FloorToInt((a + 20f + j) / 3.3f) + (side > 0f ? 700 : 0);
                    float u = ShipWright.U(key, 11);
                    string look = u < 0.25f ? Pale : u < 0.45f ? Dark : Oak;
                    if (room == ShipPlan.Cabin && y0 > 0.3f) look = u < 0.2f ? CityLooks.OchreBoard : CityLooks.WhiteBoard;
                    w.Quad(look, P(a, y0), P(b, y0), P(b, y1), P(a, y1), ShipWright.Uv(look, key, a, 0f), ShipWright.Uv(look, key, b, 0f), ShipWright.Uv(look, key, b, 1f), ShipWright.Uv(look, key, a, 1f), Vector3.left * side);
                }
            foreach (float z in Frames(from, to))
            {
                var path = new List<Vector3>();
                for (int i = 0; i <= 5; i++)
                {
                    float y = Mathf.Lerp(room.floor, room.ceiling, i / 5f);
                    path.Add(new Vector3(side * (ShipParts.InsideFace(z, y) - 0.05f), y, z));
                }
                w.Bent(Beam, path, _ => 0.17f, _ => 0.12f, Vector3.back, false);
                float half = ShipParts.InsideFace(z, room.ceiling - 0.05f) - 0.1f, wall = ShipParts.InsideFace(z, room.ceiling - 0.45f) - 0.1f;
                w.Bent(Beam, new[] { new Vector3(side * wall, room.ceiling - 0.48f, z), new Vector3(side * (half - 0.1f), room.ceiling - 0.2f, z), new Vector3(side * (half - 0.5f), room.ceiling + 0.02f, z) }, _ => 0.11f, t => 0.12f + 0.08f * Mathf.Sin(Mathf.PI * t), Vector3.back, false);
            }
        }
    }

    public static IEnumerable<float> Frames(float from, float to)
    {
        for (float z = ShipPlan.PortsFrom - 0.6f - 8.4f; z < to; z += 1.2f) if (z > from + 0.15f && z < to - 0.15f) yield return z;
    }

    internal static void Beams(ShipWright w, string name, float from, float to, bool hatch)
    {
        ShipParts.Floor f = null;
        foreach (var o in ShipParts.Floors) if (o.name == name) f = o;
        foreach (float z in Frames(from, to))
        {
            float y = f.y - ShipParts.BoardThick - ShipParts.BeamHigh * 0.5f, half = f.HalfAt(z) - 0.03f;
            if (hatch && z > ShipPlan.HatchAft && z < ShipPlan.HatchFore)
                foreach (float s in new[] { -1f, 1f }) w.Timber(Beam, new Vector3(s * ShipPlan.HatchHalf, y, z), new Vector3(s * half, y, z), 0.22f, ShipParts.BeamHigh, Vector3.up, false);
            else w.Timber(Beam, new Vector3(-half, y, z), new Vector3(half, y, z), 0.22f, ShipParts.BeamHigh, Vector3.up, false);
        }
        foreach (float x in new[] { -1.62f, 1.62f }) w.Timber(Beam, new Vector3(x, f.y - 0.1f, from), new Vector3(x, f.y - 0.1f, to), 0.12f, 0.08f, Vector3.up, false);
    }

    internal static void Wall(ShipWright w, float z, float floor, float ceiling, float faces, ShipPlan.Opening[] windows)
    {
        const int rows = 9;
        for (int j = 0; j < rows; j++)
        {
            float y0 = Mathf.Lerp(floor, ceiling, j / (float)rows), y1 = Mathf.Lerp(floor, ceiling, (j + 1f) / rows) - (windows == null ? 0.01f : 0f), mid = (y0 + y1) * 0.5f;
            float half = Mathf.Min(ShipParts.InsideFace(z, y0), ShipParts.InsideFace(z, y1)) + 0.05f;
            if (windows == null) w.Flat(Tar, new Vector3(-half, y0 - 0.01f, z - faces * 0.02f), new Vector3(half, y0 - 0.01f, z - faces * 0.02f), new Vector3(half, y1 + 0.02f, z - faces * 0.02f), new Vector3(-half, y1 + 0.02f, z - faces * 0.02f), Vector3.forward * faces, 1);
            var cuts = new List<(float, float)>();
            if (windows != null) foreach (var o in windows) if (mid > o.middle.y - o.high * 0.5f && mid < o.middle.y + o.high * 0.5f) cuts.Add((o.middle.x - o.wide * 0.5f, o.middle.x + o.wide * 0.5f));
            float at = -half;
            cuts.Add((half, half));
            foreach (var (a, b) in cuts)
            {
                int key = 8000 + j * 7 + (int)(z * 3f);
                string look = ShipWright.U(key, 12) < 0.3f ? Pale : Oak;
                if (a > at) w.Quad(look, new Vector3(at, y0, z), new Vector3(a, y0, z), new Vector3(a, y1, z), new Vector3(at, y1, z), ShipWright.Uv(look, key, at, 0f), ShipWright.Uv(look, key, a, 0f), ShipWright.Uv(look, key, a, 1f), ShipWright.Uv(look, key, at, 1f), Vector3.forward * faces);
                at = b;
            }
        }
        if (windows == null) return;
        foreach (var o in windows)
        {
            float hx = o.wide * 0.5f, hy = o.high * 0.5f, x = o.middle.x, y = o.middle.y, back = ShipPlan.Stern - 0.02f;
            foreach (float s in new[] { -1f, 1f })
            {
                w.Flat(Cream, new Vector3(x + s * hx, y - hy, z), new Vector3(x + s * hx, y + hy, z), new Vector3(x + s * hx, y + hy, back), new Vector3(x + s * hx, y - hy, back), Vector3.left * s);
                w.Flat(Cream, new Vector3(x - hx, y + s * hy, z), new Vector3(x + hx, y + s * hy, z), new Vector3(x + hx, y + s * hy, back), new Vector3(x - hx, y + s * hy, back), Vector3.down * s);
                w.Box(Beam, new Vector3(x + s * (hx + 0.04f), y, z + 0.02f), new Vector3(0.07f, o.high + 0.16f, 0.04f));
                w.Box(Beam, new Vector3(x, y + s * (hy + 0.04f), z + 0.02f), new Vector3(o.wide + 0.16f, 0.07f, 0.04f));
            }
        }
    }

    static void Masts(ShipWright w)
    {
        foreach (var m in ShipPlan.Masts)
        {
            w.Spar(CityLooks.Pole, new Vector3(0f, Low - 0.02f, m.z), new Vector3(0f, Main - 0.05f, m.z), m.diameter, m.diameter, 12, false);
            w.Spar(Tar, new Vector3(0f, Low, m.z), new Vector3(0f, Low + 0.1f, m.z), m.diameter + 0.16f, m.diameter + 0.1f, 12);
        }
    }

    static void Cabin(ShipWright w, ShipDress d)
    {
        foreach (var b in ShipPlan.Beds)
        {
            float s = Mathf.Sign(b.MiddleX), near = s > 0f ? b.xMin : b.xMax, wall = s > 0f ? b.xMax : b.xMin;
            foreach (float y in new[] { ShipPlan.BedLow, ShipPlan.BedHigh })
            {
                w.Box(Oak, new Vector3(b.MiddleX, Main + y - 0.1f, b.MiddleZ), new Vector3(b.xMax - b.xMin, 0.06f, b.zMax - b.zMin));
                w.Box(Grey, new Vector3(near, Main + y - 0.02f, b.MiddleZ), new Vector3(0.04f, 0.24f, b.zMax - b.zMin));
                w.Box(Cream, new Vector3(near - s * 0.01f, Main + y + 0.11f, b.MiddleZ), new Vector3(0.06f, 0.035f, b.zMax - b.zMin));
            }
            foreach (float z in new[] { b.zMin, b.zMax })
            {
                w.Timber(Cream, new Vector3(near, Main, z), new Vector3(near, ShipPlan.Cabin.ceiling, z), 0.08f, 0.08f, Vector3.forward);
                for (int k = 0; k < 4; k++) w.Box(k % 2 == 0 ? Grey : CityLooks.ShipGreyDark, new Vector3(Mathf.Lerp(near, wall, (k + 0.5f) / 4f), Main + 0.95f, z), new Vector3(Mathf.Abs(wall - near) / 4f - 0.008f, 1.9f, 0.035f));
                w.Box(Cream, new Vector3((near + wall) * 0.5f, Main + 1.93f, z), new Vector3(Mathf.Abs(wall - near), 0.05f, 0.07f));
            }
            w.Timber(Trodden, new Vector3(near - s * 0.05f, Main, b.zMin + 0.42f), new Vector3(near - s * 0.05f, Main + ShipPlan.BedHigh + 0.12f, b.zMin + 0.42f), 0.05f, 0.05f, Vector3.right);
            for (int k = 0; k < 4; k++) w.Box(Trodden, new Vector3(near - s * 0.05f, Main + 0.3f + 0.3f * k, b.zMin + 0.22f), new Vector3(0.035f, 0.035f, 0.4f));
            RigShapes.Cloth(w.g, new Vector3(near - s * 0.04f, ShipPlan.Cabin.ceiling - 0.03f, b.zMax - 0.05f), new Vector3(near - s * 0.04f, ShipPlan.Cabin.ceiling - 0.03f, b.zMax - 0.3f), 1.5f, 3, s < 0f ? CityLooks.Woad : CityLooks.Herb);
            foreach (float k in new[] { -1f, 1f }) w.Box(Dark, new Vector3(near + s * 0.01f, Main + 0.19f, b.MiddleZ + k * 0.47f), new Vector3(0.03f, 0.27f, 0.88f));
            foreach (float k in new[] { -1f, 1f }) w.Spar(Copper, new Vector3(near - s * 0.03f, Main + 0.2f, b.MiddleZ + k * 0.47f), new Vector3(near, Main + 0.2f, b.MiddleZ + k * 0.47f), 0.05f, 0.05f, 6);
        }
        for (int i = 0; i < d.berths.Length; i++) Berth(w, d, d.berths[i], i);
        Stove(w);
        var bed = ShipPlan.Beds[0];
        w.Box(Beam, new Vector3(bed.MiddleX, Main + 1.6f, bed.zMin - 0.04f), new Vector3(0.78f, 0.09f, 0.04f));
        string[] coats = { CityLooks.Woad, CityLooks.OchreBoard, CityLooks.Herb, CityLooks.Russet };
        for (int k = 0; k < 4 && d.Worn; k++)
        {
            float x = Mathf.Lerp(bed.xMin + 0.1f, bed.xMax - 0.1f, k / 3f);
            Coat(w, new Vector3(x, Main + 1.58f, bed.zMin - 0.11f), coats[k], 0.72f + 0.13f * (k % 2));
            foreach (float s in new[] { -0.045f, 0.045f }) Boot(w, new Vector3(x + s, Main, bed.zMin - 0.24f), k % 2 == 0 ? Tar : CityLooks.HullBrown);
        }
        var other = ShipPlan.Beds[1];
        w.Box(Beam, new Vector3(other.MiddleX, Main + 1.6f, other.zMin - 0.04f), new Vector3(0.78f, 0.09f, 0.04f));
        for (int k = 0; k < 4 && d.Worn; k++)
        {
            var hook = new Vector3(Mathf.Lerp(other.xMin + 0.12f, other.xMax - 0.12f, k / 3f), Main + 1.55f, other.zMin - 0.1f);
            w.Rope(hook + new Vector3(0f, 0.04f, 0.04f), hook - Vector3.up * 0.02f, 0f, 0.014f, 1, Copper);
            ShipMadeThings.Mug(w, hook - Vector3.up * 0.13f, d.berths[k].blanket);
        }
        w.Box(Trodden, new Vector3(other.MiddleX, Main + 1.2f, other.zMin - 0.1f), new Vector3(0.76f, 0.025f, 0.16f));
        for (int k = 0; k < (d.Worn ? 5 : 2); k++) ShipMadeThings.Jar(w, new Vector3(other.xMin + 0.1f + 0.14f * k, Main + 1.215f, other.zMin - 0.1f), 0.14f + 0.04f * (k % 2), 0.05f, new[] { CityLooks.HullBrown, CityLooks.OldRed, CityLooks.Woad }[k % 3]);
        if (d.Worn) RigShapes.Cloth(w.g, new Vector3(other.xMin + 0.08f, Main + 1.16f, other.zMin - 0.06f), new Vector3(other.xMin + 0.42f, Main + 1.16f, other.zMin - 0.06f), 0.42f, 2, CityLooks.Linen);
        ChartEnd(w, d);
        ShipMadeThings.Lamp(w, new Vector3(0f, ShipPlan.Cabin.ceiling, 10.35f), 0.07f, 0.085f);
        for (int k = 0; k < 6; k++) w.Flat(k % 2 == 0 ? CityLooks.Russet : CityLooks.OldSail, new Vector3(-0.32f, Main + 0.012f, 9.6f + 0.25f * k), new Vector3(0.32f, Main + 0.012f, 9.6f + 0.25f * k), new Vector3(0.32f, Main + 0.012f, 9.85f + 0.25f * k), new Vector3(-0.32f, Main + 0.012f, 9.85f + 0.25f * k), Vector3.up);
    }

    static void Coat(ShipWright w, Vector3 peg, string look, float long_)
    {
        w.g.Tube(new[] { peg, peg - Vector3.up * 0.09f, peg - Vector3.up * long_ * 0.5f, peg - Vector3.up * long_ }, t => t < 0.1f ? 0.03f : t < 0.5f ? 0.1f : t < 0.9f ? 0.12f : 0.145f, 7, (_, _) => look, (a, _) => 0.55f + 0.45f * Mathf.Abs(Mathf.Sin(a)));
    }

    static void Boot(ShipWright w, Vector3 foot, string look)
    {
        w.g.Tube(new[] { foot + Vector3.up * 0.3f, foot + Vector3.up * 0.08f, foot + new Vector3(0f, 0.045f, -0.03f), foot + new Vector3(0f, 0.035f, -0.17f) }, t => t < 0.4f ? 0.05f : t < 0.9f ? 0.045f : 0.035f, 6, (_, _) => look);
    }

    static void Berth(ShipWright w, ShipDress d, CrewBerth berth, int number)
    {
        var b = ShipPlan.Beds[berth.bed];
        float s = Mathf.Sign(b.MiddleX), y = Main + (berth.high ? ShipPlan.BedHigh : ShipPlan.BedLow), near = s > 0f ? b.xMin : b.xMax, wall = s > 0f ? b.xMax : b.xMin;
        Vector3 P(float across, float up, float along) => new(Mathf.Lerp(near, wall, across), y + up, Mathf.Lerp(b.zMax, b.zMin, along));
        w.Box(CityLooks.Linen, P(0.52f, 0f, 0.5f), new Vector3(0.68f, 0.12f, 1.8f));
        w.g.Tube(new[] { P(0.12f, 0.1f, 0.12f), P(0.3f, 0.12f, 0.12f), P(0.7f, 0.12f, 0.12f), P(0.88f, 0.1f, 0.12f) }, t => 0.075f + 0.03f * Mathf.Sin(Mathf.PI * t), 7, (_, _) => d.Worn && number % 2 == 1 ? CityLooks.Stockfish : CityLooks.Linen);
        w.g.Sheet(6, 9, (i, j) =>
        {
            float u = i / 6f, v = Mathf.Lerp(0.27f, 0.99f, j / 9f), lump = d.Worn ? 0.025f * Mathf.Sin(5f * v * 6f + number * 2f) * Mathf.Sin(3f * u * 3f + number) : 0f;
            return P(0.025f + 0.96f * u, 0.085f + 0.05f * Mathf.Sin(Mathf.PI * u) + lump * Mathf.Sin(Mathf.PI * u) - (i == 0 ? 0.06f : 0f), v);
        }, (i, j) => j == 0 ? CityLooks.Linen : number == 1 && j % 3 == 1 ? CityLooks.OldSail : number == 3 && (i + j) % 2 == 0 ? CityLooks.TanSail : number == 0 && j == 7 ? CityLooks.Linen : berth.blanket, false, s < 0f);
        if (!d.Worn) return;
        w.Box(Trodden, P(0.93f, 0.44f, 0.5f), new Vector3(0.11f, 0.025f, 1.7f));
        var shelf = P(0.93f, 0.455f, 0f);
        Vector3 S(float along) => new(shelf.x, shelf.y, Mathf.Lerp(b.zMax, b.zMin, along));
        switch (number)
        {
            case 0:
                for (int k = 0; k < 5; k++) w.Box(k % 2 == 0 ? CityLooks.OldRed : CityLooks.HullBrown, S(0.2f + 0.028f * k) + Vector3.up * (0.075f + 0.01f * (k % 3)), new Vector3(0.09f, 0.15f + 0.02f * (k % 3), 0.04f));
                w.Spar(Copper, S(0.5f) + Vector3.up * 0.03f, S(0.65f) + Vector3.up * 0.03f, 0.06f, 0.045f, 8);
                w.Spar(Copper, S(0.65f) + Vector3.up * 0.03f, S(0.76f) + Vector3.up * 0.03f, 0.045f, 0.035f, 8);
                ShipMadeThings.Mug(w, S(0.9f), Cream);
                for (int k = 0; k < 4; k++) w.Rope(P(0.96f, 0.72f, 0.3f + 0.1f * k), P(0.96f, 0.72f - 0.05f * k, 0.36f + 0.1f * k), 0f, 0.012f, 1, k % 2 == 0 ? Orange : Cream, 3);
                break;
            case 1:
                for (int k = 0; k < 5; k++) ShipMadeThings.Lump(w, S(0.2f + 0.09f * k) + Vector3.up * 0.045f, 0.04f + 0.012f * (k % 2), k % 2 == 0 ? Orange : CityLooks.Woad, 7);
                for (int k = 0; k < 3; k++) w.g.Tube(new[] { S(0.74f + 0.07f * k) + Vector3.up * 0.1f, S(0.74f + 0.07f * k), S(0.77f + 0.07f * k) - Vector3.up * 0.03f, S(0.79f + 0.07f * k) + Vector3.up * 0.03f }, _ => 0.006f, 4, (_, _) => Iron, null, false);
                w.Net(P(0.03f, 0.5f, 0.55f), P(0.03f, 0.5f, 0.98f), P(0.05f, 0.18f, 0.98f), P(0.05f, 0.2f, 0.55f), 0.05f, 0.09f);
                break;
            case 2:
                for (int k = 0; k < 4; k++)
                {
                    ShipMadeThings.Jar(w, S(0.2f + 0.16f * k), 0.09f, 0.05f, k % 2 == 0 ? CityLooks.HullBrown : CityLooks.OldRed);
                    ShipMadeThings.Sprig(w, S(0.2f + 0.16f * k) + Vector3.up * 0.08f, 0.17f + 0.05f * (k % 2), k, k == 2 ? CityLooks.Moss : CityLooks.Herb, 7);
                }
                for (int k = 0; k < 4; k++)
                {
                    var hook = P(0.06f, 0.78f, 0.35f + 0.13f * k);
                    for (int j = 0; j < 4; j++) w.Rope(hook, hook + new Vector3(0.03f * (j - 1.5f), -0.2f - 0.02f * j, 0.02f * (j % 2)), 0f, 0.016f, 1, j % 2 == 0 ? CityLooks.Herb : CityLooks.Moss, 3);
                }
                break;
            default:
                for (int k = 0; k < 4; k++) Carved(w, S(0.2f + 0.17f * k), 0.05f + 0.012f * (k % 3), k % 2 == 0 ? Pale : Beam);
                w.g.Tube(new[] { P(0.75f, 0.1f, 0.93f), P(0.75f, 0.24f, 0.93f) }, _ => 0.11f, 10, (_, _) => CityLooks.Stockfish);
                for (int k = 0; k < 3; k++)
                {
                    var hook = new Vector3(Mathf.Lerp(near, wall, 0.25f), ShipPlan.Cabin.ceiling, Mathf.Lerp(b.zMax, b.zMin, 0.3f + 0.2f * k));
                    w.Rope(hook, hook - Vector3.up * (0.12f + 0.05f * k), 0f, 0.006f, 1, CityLooks.Linen, 3);
                    Carved(w, hook - Vector3.up * (0.19f + 0.05f * k), 0.05f, k == 1 ? Orange : Cream);
                }
                break;
        }
    }

    static void Carved(ShipWright w, Vector3 foot, float size, string look)
    {
        w.g.Tube(new[] { foot + new Vector3(0f, size * 0.9f, -size * 1.6f), foot + new Vector3(0f, size * 0.7f, -size * 0.5f), foot + new Vector3(0f, size * 0.9f, size * 0.6f), foot + new Vector3(0f, size * 1.7f, size * 1.1f), foot + new Vector3(0f, size * 1.7f, size * 1.7f) }, t => size * (t < 0.1f ? 0.15f : t < 0.4f ? 0.65f : t < 0.6f ? 0.6f : t < 0.8f ? 0.35f : 0.1f), 6, (_, _) => look);
    }

    static void Stove(ShipWright w)
    {
        float z = 8.92f, x = ShipParts.InsideFace(z, Main + 0.3f) - 0.42f;
        w.Box(CityLooks.Slate, new Vector3(x, Main + 0.03f, z), new Vector3(0.72f, 0.06f, 0.72f));
        w.Box(CityLooks.Limewash, new Vector3(x, Main + 0.42f, z), new Vector3(0.5f, 0.72f, 0.5f));
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 4; j++)
            {
                if (i == 1 && j is 1 or 2) continue;
                string look = (i + j) % 2 == 0 ? CityLooks.Woad : CityLooks.Limewash;
                w.Box(look, new Vector3(x - 0.255f, Main + 0.15f + 0.18f * j, z - 0.165f + 0.165f * i), new Vector3(0.015f, 0.165f, 0.15f));
                w.Box(look, new Vector3(x - 0.165f + 0.165f * i, Main + 0.15f + 0.18f * j, z + 0.255f), new Vector3(0.15f, 0.165f, 0.015f));
            }
        w.Box(Iron, new Vector3(x - 0.255f, Main + 0.42f, z), new Vector3(0.03f, 0.32f, 0.2f));
        for (int k = 0; k < 3; k++) w.Box(CityLooks.Ember, new Vector3(x - 0.273f, Main + 0.33f + 0.08f * k, z), new Vector3(0.012f, 0.035f, 0.13f));
        w.r.Glow(SolidShape.Dome, CityLooks.OiledLamp, new Vector3(x - 0.62f, Main + 0.42f, z + 0.1f), Vector3.one * 0.12f, Quaternion.identity);
        w.Box(CityLooks.Slate, new Vector3(x, Main + 0.8f, z), new Vector3(0.56f, 0.05f, 0.56f));
        w.Spar(Iron, new Vector3(x + 0.1f, Main + 0.82f, z), new Vector3(x + 0.1f, ShipPlan.Cabin.ceiling + 0.1f, z), 0.13f, 0.13f, 9, false);
        ShipMadeThings.Kettle(w, new Vector3(x - 0.1f, Main + 0.83f, z + 0.08f), 0.1f);
        for (int k = 0; k < 5; k++) w.Spar(k % 2 == 0 ? CityLooks.OldLog : Pale, new Vector3(x - 0.15f + 0.09f * (k % 3), Main + 0.05f + 0.085f * (k / 3), z + 0.4f), new Vector3(x - 0.15f + 0.09f * (k % 3), Main + 0.05f + 0.085f * (k / 3), z + 0.68f), 0.08f, 0.08f, 6);
    }

    static void ChartEnd(ShipWright w, ShipDress d)
    {
        float z = 12.02f, top = Main + 0.76f, half = ShipParts.InsideFace(z, top) - 0.06f;
        w.Box(Trodden, new Vector3(0f, top, z), new Vector3(half * 2f, 0.05f, 0.72f));
        w.Box(Beam, new Vector3(0f, top - 0.05f, z - 0.35f), new Vector3(half * 2f, 0.07f, 0.04f));
        foreach (float s in new[] { -1f, 1f })
        {
            w.Box(Oak, new Vector3(s * (half - 0.25f), Main + 0.36f, z), new Vector3(0.4f, 0.7f, 0.6f));
            for (int k = 0; k < 3; k++)
            {
                w.Box(k % 2 == 0 ? Pale : Cream, new Vector3(s * (half - 0.25f), Main + 0.15f + 0.21f * k, z - 0.31f), new Vector3(0.36f, 0.18f, 0.02f));
                w.Spar(Copper, new Vector3(s * (half - 0.25f), Main + 0.15f + 0.21f * k, z - 0.35f), new Vector3(s * (half - 0.25f), Main + 0.15f + 0.21f * k, z - 0.31f), 0.03f, 0.03f, 6);
            }
        }
        ShipMadeThings.Chart(w, new Vector3(-0.08f, top + 0.028f, z - 0.02f), Quaternion.Euler(0f, 3f, 0f), 0.95f, 0.58f);
        foreach (float s in new[] { -1f, 1f }) w.Rope(new Vector3(0.12f, top + 0.16f, z - 0.05f), new Vector3(0.12f + s * 0.05f, top + 0.03f, z - 0.08f), 0f, 0.012f, 1, Copper);
        ShipMadeThings.Lamp(w, new Vector3(half - 0.2f, top + 0.33f, z + 0.12f), 0f, 0.09f);
        ShipMadeThings.Stool(w, new Vector3(0.12f, Main, 11.42f));
        for (int k = 0; k < 4; k++) w.Spar(k % 2 == 0 ? CityLooks.Linen : CityLooks.OldSail, new Vector3(-half + 0.1f + 0.05f * k, top + 0.06f + 0.05f * (k % 2), z - 0.2f), new Vector3(-half + 0.12f + 0.05f * k, top + 0.06f + 0.05f * (k % 2), z + 0.3f), 0.05f, 0.05f, 6);
        if (d.played) return;
        float shelf = Main + 1.36f;
        float across = ShipParts.InsideFace(12.35f, shelf) - 0.08f;
        w.Box(Beam, new Vector3(0f, shelf, ShipPlan.CabinEnd - 0.1f), new Vector3(across * 2f, 0.035f, 0.18f));
        w.Box(Dark, new Vector3(0f, shelf + 0.17f, ShipPlan.CabinEnd - 0.03f), new Vector3(across * 2f, 0.3f, 0.03f));
        string[] charms = { CityLooks.Woad, CityLooks.OiledLamp, CityLooks.FireGlass, CityLooks.WhiteBoard, CityLooks.GrownLamp };
        for (int k = 0; k < 5; k++)
        {
            float x = Mathf.Lerp(-across + 0.16f, across - 0.16f, k / 4f);
            w.Spar(Copper, new Vector3(x, shelf + 0.24f, ShipPlan.CabinEnd - 0.04f), new Vector3(x, shelf + 0.255f, ShipPlan.CabinEnd - 0.13f), 0.022f, 0.018f, 5);
            if (!d.Worn && k > 0) continue;
            var at = new Vector3(x, shelf + 0.12f, ShipPlan.CabinEnd - 0.12f);
            w.Rope(at + Vector3.up * 0.13f, at + Vector3.up * 0.04f, 0f, 0.01f);
            ShipMadeThings.Lump(w, at, 0.055f, charms[k], 8);
            w.Band(at, Vector3.forward, 0.058f, 0.01f, 1);
        }
    }

    static void SternRoom(ShipWright w, ShipDress d)
    {
        float y = Main;
        float hz = -13.5f, half = ShipParts.InsideFace(hz, y + 0.4f);
        w.Box(Oak, new Vector3(0f, y + 0.21f, hz), new Vector3(half * 2f - 0.1f, 0.42f, 0.62f));
        for (int k = 0; k < 5; k++) w.Box(k % 2 == 0 ? Grey : Cream, new Vector3(Mathf.Lerp(-1.6f, 1.6f, k / 4f), y + 0.21f, hz + 0.32f), new Vector3(0.68f, 0.32f, 0.02f));
        w.Box(Trodden, new Vector3(0f, y + 0.44f, hz), new Vector3(half * 2f - 0.06f, 0.05f, 0.68f));
        string[] cushions = { CityLooks.Russet, CityLooks.Woad, CityLooks.OldSail, CityLooks.Russet };
        for (int k = 0; k < 4; k++) if (d.Worn || k == 1) w.Box(cushions[k], new Vector3(-1.38f + 0.92f * k, y + 0.51f, hz), new Vector3(0.82f, 0.1f, 0.56f));
        foreach (float s in new[] { -1f, 1f }) RigShapes.Cloth(w.g, new Vector3(s * 1.95f, y + 2f, ShipPlan.Stern + 0.24f), new Vector3(s * 1.68f, y + 2f, ShipPlan.Stern + 0.24f), 1.3f, 2, CityLooks.Russet);
        w.Spar(Copper, new Vector3(-2.05f, y + 2.02f, ShipPlan.Stern + 0.24f), new Vector3(2.05f, y + 2.02f, ShipPlan.Stern + 0.24f), 0.025f, 0.025f, 5);
        Table(w, new Vector3(0f, y, -11.4f), 1.0f, 2.0f);
        foreach (float s in new[] { -1f, 1f }) Bench(w, new Vector3(s * 0.82f, y, -11.4f), 1.8f);
        ShipMadeThings.Lamp(w, new Vector3(0f, ShipPlan.SternRoom.ceiling, -11.1f), 0.28f, 0.12f);
        foreach (float s in new[] { -1f, 1f })
            for (int row = 0; row < 3; row++)
            {
                float shelf = y + 0.8f + 0.42f * row, z0 = -10.7f, z1 = -8.9f;
                Vector3 At(float z) => new(s * (ShipParts.InsideFace(z, shelf) - 0.18f), shelf, z);
                w.Timber(Trodden, At(z0), At(z1), 0.26f, 0.03f, Vector3.up);
                w.Rope(At(z0) + new Vector3(-s * 0.12f, 0.1f, 0f), At(z1) + new Vector3(-s * 0.12f, 0.1f, 0f), 0f, 0.012f);
                for (int k = 0; k < 7; k++)
                {
                    float u = ShipWright.U(k + row * 9 + (s > 0f ? 40 : 0), 13);
                    if (!d.Worn && u > 0.3f) continue;
                    var foot = At(Mathf.Lerp(z0 + 0.12f, z1 - 0.12f, k / 6f)) + Vector3.up * 0.015f;
                    if (u < 0.35f) ShipMadeThings.Jar(w, foot, 0.17f + 0.2f * u, 0.06f + 0.05f * u, u < 0.12f ? CityLooks.OldRed : u < 0.24f ? CityLooks.HullBrown : CityLooks.Woad);
                    else if (u < 0.6f) for (int j = 0; j < 3; j++) w.Box(j % 2 == 0 ? CityLooks.OldRed : CityLooks.Herb, foot + new Vector3(0f, 0.09f, 0.05f * j - 0.05f), new Vector3(0.15f, 0.18f + 0.02f * j, 0.042f));
                    else if (u < 0.8f) ShipMadeThings.Basket(w, foot, 0.13f, 0.09f, u < 0.7f ? CityLooks.Linen : null);
                    else for (int j = 0; j < 2; j++) w.Spar(j == 0 ? Cream : CityLooks.Woad, foot + Vector3.up * 0.045f * j, foot + Vector3.up * (0.045f * j + 0.035f), 0.16f, 0.21f, 8);
                }
            }
        for (int k = 0; k < (d.Worn ? 5 : 2); k++)
        {
            float s = k % 2 == 0 ? -1f : 1f;
            var foot = new Vector3(s * 0.3f, y + 0.755f, -12.1f + 0.36f * k);
            w.Spar(Cream, foot, foot + Vector3.up * 0.02f, 0.18f, 0.22f, 10);
            ShipMadeThings.Mug(w, foot + new Vector3(-s * 0.12f, 0f, 0.15f), k % 2 == 0 ? CityLooks.Woad : CityLooks.OldRed);
        }
        if (!d.Worn) return;
        w.g.Tube(new[] { new Vector3(-0.05f, y + 0.8f, -10.75f), new Vector3(0.05f, y + 0.82f, -10.7f), new Vector3(0.17f, y + 0.8f, -10.65f) }, _ => 0.06f, 7, (_, _) => CityLooks.OchreBoard);
        Voyages(w, d);
        w.Flat(CityLooks.Russet, new Vector3(-0.8f, y + 0.008f, -10.2f), new Vector3(0.8f, y + 0.008f, -10.2f), new Vector3(0.8f, y + 0.008f, -8.95f), new Vector3(-0.8f, y + 0.008f, -8.95f), Vector3.up);
        w.Flat(CityLooks.OldSail, new Vector3(-0.62f, y + 0.012f, -10.05f), new Vector3(0.62f, y + 0.012f, -10.05f), new Vector3(0.62f, y + 0.012f, -9.1f), new Vector3(-0.62f, y + 0.012f, -9.1f), Vector3.up);
    }

    static void Voyages(ShipWright w, ShipDress d)
    {
        float z = ShipPlan.Break - 0.06f;
        for (int k = 0; k < 10; k++)
        {
            float x = 0.75f + 0.115f * k;
            w.Rope(new Vector3(x, Main + 1.95f, z), new Vector3(x, Main + 1.72f - 0.05f * (k % 3), z - 0.01f), 0f, 0.012f);
            w.Box(k % 3 == 0 ? Orange : k % 3 == 1 ? Pale : Cream, new Vector3(x, Main + 1.62f - 0.05f * (k % 3), z - 0.015f), new Vector3(0.07f, 0.17f, 0.018f));
        }
    }

    public static void Table(ShipWright w, Vector3 foot, float wide, float long_)
    {
        for (int k = 0; k < 4; k++) w.Box(k == 2 ? Pale : Trodden, foot + new Vector3(wide * ((k + 0.5f) / 4f - 0.5f), 0.725f, 0f), new Vector3(wide / 4f - 0.008f, 0.05f, long_ - 0.02f * (k % 2)));
        foreach (float s in new[] { -1f, 1f })
        {
            w.Bent(Oak, new[] { foot + new Vector3(-wide * 0.36f, 0.05f, s * (long_ * 0.5f - 0.3f)), foot + new Vector3(0f, 0.38f, s * (long_ * 0.5f - 0.3f)), foot + new Vector3(wide * 0.36f, 0.68f, s * (long_ * 0.5f - 0.3f)) }, _ => 0.07f, _ => 0.09f, Vector3.back);
            w.Bent(Oak, new[] { foot + new Vector3(wide * 0.36f, 0.05f, s * (long_ * 0.5f - 0.3f) - 0.07f), foot + new Vector3(0f, 0.38f, s * (long_ * 0.5f - 0.3f) - 0.07f), foot + new Vector3(-wide * 0.36f, 0.68f, s * (long_ * 0.5f - 0.3f) - 0.07f) }, _ => 0.07f, _ => 0.09f, Vector3.back);
            w.Box(Beam, foot + new Vector3(s * (wide * 0.5f + 0.01f), 0.755f, 0f), new Vector3(0.025f, 0.05f, long_));
        }
        w.Box(Oak, foot + new Vector3(0f, 0.34f, 0f), new Vector3(0.07f, 0.1f, long_ - 0.55f));
    }

    public static void Bench(ShipWright w, Vector3 foot, float long_)
    {
        w.Box(Trodden, foot + Vector3.up * 0.42f, new Vector3(0.28f, 0.05f, long_));
        foreach (float s in new[] { -1f, 1f }) w.Box(Oak, foot + new Vector3(0f, 0.2f, s * (long_ * 0.5f - 0.15f)), new Vector3(0.24f, 0.4f, 0.06f));
    }

    static void LowerDeck(ShipWright w, ShipDress d)
    {
        float c = ShipPlan.LowerDeckRoom.ceiling;
        GalleyOnSand(w, d);
        foreach (var p in ShipPlan.RowingPlaces)
        {
            w.Box(Trodden, p + Vector3.up * 0.42f, new Vector3(ShipPlan.SeatWide, 0.06f, 0.42f));
            foreach (float s in new[] { -1f, 1f }) w.Bent(Oak, new[] { p + new Vector3(s * 0.68f, 0f, 0.12f), p + new Vector3(s * 0.62f, 0.2f, 0f), p + new Vector3(s * 0.68f, 0.4f, 0f) }, _ => 0.09f, _ => 0.3f, Vector3.right);
            w.Box(Oak, p + new Vector3(0f, 0.09f, 0.36f), new Vector3(ShipPlan.SeatWide * 0.9f, 0.08f, 0.1f), Quaternion.Euler(35f, 0f, 0f));
        }
        int n = 0;
        foreach (var p in ShipPlan.OarPorts())
        {
            float s = Mathf.Sign(p.x);
            int k = Mathf.RoundToInt((p.z - ShipPlan.PortsFrom) / ShipPlan.PortSpacing);
            float x = s * (ShipParts.InsideFace(p.z, Low + 0.2f) - 0.42f - ShipMade.RackInboard - 0.06f);
            if (k % 2 == 0 && !(s > 0f && k == 0) && (d.Worn || k % 4 == 0)) ShipMadeThings.Chest(w, new Vector3(x, Low, p.z - 0.42f), 90f, new[] { Oak, Dark, CityLooks.RedBoard, Grey, Pale, CityLooks.OchreBoard }[(n + (s > 0f ? 2 : 0)) % 6], 0.7f, 0.42f, 0.42f);
            n++;
        }
        if (d.oarsDrawn) Oars(w, d);
        Hammocks(w, d);
        var mz = ShipPlan.Masts[2];
        w.Box(Trodden, new Vector3(0f, Low + 0.74f, -6.32f), new Vector3(0.72f, 0.05f, 1.1f));
        foreach (float x in new[] { -0.33f, 0.33f }) foreach (float z in new[] { -6.8f, -5.84f }) w.Rope(new Vector3(x, Low + 0.76f, z), new Vector3(x * 1.2f, c, z), 0f, 0.025f);
        for (int k = 0; k < (d.Worn ? 5 : 1); k++) ShipMadeThings.Mug(w, new Vector3(-0.2f + 0.4f * (k % 2), Low + 0.765f, -6.7f + 0.2f * k), k % 2 == 0 ? CityLooks.HullBrown : CityLooks.Woad);
        ShipMadeThings.Kettle(w, new Vector3(0f, Low + 0.765f, -6.15f), 0.11f, CityLooks.OchreBoard);
        Stores(w, d);
        foreach (var hook in ShipParts.Lanterns) if (hook.y < Main) ShipMadeThings.Lamp(w, hook, 0.1f, 0.12f);
        foreach (var hook in new[] { new Vector3(0f, c, -6.3f), new Vector3(0f, c, 3.3f) }) ShipMadeThings.Lamp(w, hook, 0.06f, 0.11f);
        if (d.Worn) Mending(w);
    }

    static void GalleyOnSand(ShipWright w, ShipDress d)
    {
        var at = new Vector3(2.02f, Low, -7.72f);
        w.Box(Oak, at + Vector3.up * 0.12f, new Vector3(1.5f, 0.24f, 1.2f));
        w.Flat(CityLooks.OchreBoard, at + new Vector3(-0.7f, 0.245f, -0.55f), at + new Vector3(0.7f, 0.245f, -0.55f), at + new Vector3(0.7f, 0.245f, 0.55f), at + new Vector3(-0.7f, 0.245f, 0.55f), Vector3.up);
        w.Box(Beam, at + new Vector3(-0.76f, 0.25f, 0f), new Vector3(0.06f, 0.07f, 1.24f));
        for (int row = 0; row < 3; row++)
            for (int k = 0; k < 4; k++)
            {
                float z = -0.36f + 0.24f * k + (row % 2) * 0.05f;
                w.Box((k + row) % 3 == 0 ? CityLooks.Smoked : CityLooks.OldRed, at + new Vector3(0.52f, 0.31f + 0.125f * row, z), new Vector3(0.2f, 0.115f, 0.22f));
                if (k is 0 or 3) for (int j = 0; j < 3; j++) w.Box((j + row) % 3 == 1 ? CityLooks.Smoked : CityLooks.OldRed, at + new Vector3(0.32f - 0.23f * j, 0.31f + 0.125f * row, k == 0 ? -0.42f : 0.42f), new Vector3(0.21f, 0.115f, 0.13f));
            }
        for (int k = 0; k < 12; k++)
        {
            float a = k * 2.4f, q = 0.26f * Mathf.Sqrt(k / 12f);
            ShipMadeThings.Lump(w, at + new Vector3(0.05f + Mathf.Cos(a) * q, 0.28f + 0.03f * (k % 3), Mathf.Sin(a) * q), 0.055f, k % 3 == 1 ? Iron : CityLooks.Ember, 5);
        }
        for (int k = 0; k < 3; k++) w.Spar(k == 1 ? Iron : CityLooks.OldLog, at + new Vector3(-0.28f, 0.33f, -0.18f + 0.18f * k), at + new Vector3(0.34f, 0.37f, 0.12f - 0.14f * k), 0.08f, 0.07f, 6);
        w.r.Glow(SolidShape.Dome, CityLooks.FireLight, at + new Vector3(-0.55f, 0.75f, 0f), Vector3.one * 0.34f, Quaternion.identity);
        w.Spar(Iron, at + new Vector3(-0.2f, 1.18f, -0.62f), at + new Vector3(-0.2f, 1.18f, 0.6f), 0.035f, 0.035f, 5);
        foreach (float z in new[] { -0.6f, 0.58f }) w.Spar(Iron, at + new Vector3(-0.2f, 0.24f, z), at + new Vector3(-0.2f, 1.22f, z), 0.035f, 0.035f, 5);
        w.Rope(at + new Vector3(-0.2f, 1.17f, -0.08f), at + new Vector3(-0.2f, 0.98f, -0.08f), 0f, 0.02f, 1, Iron);
        ShipMadeThings.Kettle(w, at + new Vector3(-0.2f, 0.55f, -0.08f), 0.22f, CityLooks.OchreBoard);
        if (d.Worn) for (int k = 0; k < 3; k++) w.g.Tube(new[] { at + new Vector3(-0.2f, 1.15f, 0.25f + 0.1f * k), at + new Vector3(-0.2f, 1.02f, 0.25f + 0.1f * k), at + new Vector3(-0.2f, 0.86f, 0.25f + 0.1f * k) }, t => t is > 0.3f and < 0.7f ? 0.035f : 0.008f, 6, (_, _) => CityLooks.Stockfish);
        float c = ShipPlan.LowerDeckRoom.ceiling;
        w.Quad(Copper, at + new Vector3(-0.5f, 1.45f, -0.6f), at + new Vector3(-0.5f, 1.45f, 0.6f), new Vector3(Galley.x - 0.15f, c, Galley.z + 0.12f), new Vector3(Galley.x - 0.15f, c, Galley.z - 0.12f), Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero, Vector3.left);
        w.Quad(Iron, at + new Vector3(-0.5f, 1.44f, -0.6f), at + new Vector3(-0.5f, 1.44f, 0.6f), new Vector3(Galley.x - 0.15f, c - 0.01f, Galley.z + 0.12f), new Vector3(Galley.x - 0.15f, c - 0.01f, Galley.z - 0.12f), Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero, Vector3.down);
        foreach (float z in new[] { -0.6f, 0.6f }) w.Quad(Copper, at + new Vector3(-0.5f, 1.45f, z), at + new Vector3(0.75f, 1.45f, z), new Vector3(Galley.x, c, Galley.z + z * 0.2f), new Vector3(Galley.x - 0.15f, c, Galley.z + z * 0.2f), Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero, Vector3.forward * z);
        w.Box(Trodden, new Vector3(1.05f, Low + 1.5f, ShipPlan.LowerAft + 0.1f), new Vector3(1.1f, 0.03f, 0.16f));
        for (int k = 0; k < 6; k++) ShipMadeThings.Jar(w, new Vector3(0.6f + 0.17f * k, Low + 1.515f, ShipPlan.LowerAft + 0.1f), 0.13f + 0.03f * (k % 3), 0.055f, new[] { CityLooks.HullBrown, CityLooks.Woad, CityLooks.OldRed }[k % 3]);
        for (int k = 0; k < 4; k++)
        {
            var hook = new Vector3(0.65f + 0.22f * k, Low + 1.42f, ShipPlan.LowerAft + 0.09f);
            w.Rope(hook, hook - Vector3.up * 0.24f, 0f, 0.02f, 1, Iron);
            w.g.Tube(new[] { hook - Vector3.up * 0.24f, hook - Vector3.up * 0.26f }, _ => 0.05f + 0.015f * (k % 2), 8, (_, _) => k % 2 == 0 ? Iron : Copper);
        }
        for (int k = 0; k < 7; k++) w.Spar(k % 3 == 0 ? Pale : CityLooks.OldLog, new Vector3(1.02f, Low + 0.07f + 0.12f * (k / 3), -8.35f + 0.13f * (k % 3)), new Vector3(0.45f, Low + 0.07f + 0.12f * (k / 3), -8.35f + 0.13f * (k % 3)), 0.12f, 0.12f, 6);
    }

    static void Oars(ShipWright w, ShipDress d)
    {
        for (int i = 0; i < ShipOars.Count; i++)
        {
            Vector3 at = d.oarsOut ? ShipOars.Ports[i] : ShipMade.OarRacked(i);
            var turn = d.oarsOut ? ShipOars.Pose(i, 0.25f, 1f, true) : ShipOars.ShippedPose(i);
            Vector3 P(float along) => at + turn * Vector3.forward * along;
            bool was = w.Within;
            w.Within = false;
            w.Spar(Pale, new[] { P(-ShipPlan.OarInboard), P(-ShipPlan.OarInboard + 0.35f), P(0f), P(ShipOars.Outboard - ShipOars.BladeLong * 0.5f) }, t => t < 0.2f ? 0.024f : 0.04f, 5);
            w.Box(i % 3 == 0 ? Cream : Pale, P(ShipOars.Outboard), new Vector3(ShipOars.BladeThick, ShipOars.BladeWide, ShipOars.BladeLong), turn);
            w.Box(Orange, P(ShipOars.Outboard + 0.32f), new Vector3(ShipOars.BladeThick + 0.006f, ShipOars.BladeWide + 0.004f, 0.12f), turn);
            w.Within = was;
        }
    }

    public static IEnumerable<(Vector3 a, Vector3 b)> HammockHooks()
    {
        float c = ShipPlan.LowerDeckRoom.ceiling - 0.02f;
        foreach (float s in new[] { -1f, 1f })
        {
            foreach (float z in new[] { -4.8f, -2.4f, 0.0f, 2.4f }) yield return (new Vector3(s * 2.05f, c, z), new Vector3(s * 2.05f, c, z + 2.4f));
        }
    }

    static void Hammocks(ShipWright w, ShipDress d)
    {
        string[] cloths = { CityLooks.Linen, CityLooks.OldSail, CityLooks.TanSail, CityLooks.ShipCanvas }, blankets = { CityLooks.Russet, CityLooks.Woad, CityLooks.Herb, CityLooks.TanSail, CityLooks.OldSail };
        int n = 0;
        foreach (var (a, b) in HammockHooks())
        {
            if (d.hammocksSlung) ShipMadeThings.Slung(w, a, b, 0.62f, cloths[n % 4], blankets[(n * 2 + 1) % 5], true, n);
            else ShipMadeThings.Rolled(w, a + new Vector3(Mathf.Sign(a.x) * 0.35f, -0.13f, 0.5f), b + new Vector3(Mathf.Sign(a.x) * 0.35f, -0.13f, -0.5f), cloths[n % 4]);
            n++;
        }
    }

    static void Stores(ShipWright w, ShipDress d)
    {
        int n = 0;
        foreach (var (x, z, up) in new[] { (-1.9f, 7.95f, 0f), (-1.25f, 8.0f, 0f), (-0.6f, 8.02f, 0f), (0.65f, 8.0f, 0f), (1.3f, 8.0f, 0f), (-1.58f, 7.97f, 0.8f), (-0.92f, 8.0f, 0.8f), (0.97f, 8.0f, 0.8f) })
            w.Cask(new Vector3(x, Low + up, z), 0.78f, 0.31f, false, 0f, n++ % 3 == 0 ? Pale : Oak);
        ShipMadeThings.Crate(w, new Vector3(1.9f, Low, 7.35f), new Vector3(0.75f, 0.55f, 0.6f), 4f);
        ShipMadeThings.Crate(w, new Vector3(1.85f, Low + 0.56f, 7.38f), new Vector3(0.6f, 0.42f, 0.5f), -6f);
        for (int k = 0; k < 4; k++) ShipMadeThings.Sack(w, new Vector3(-1.95f + 0.42f * k, Low, 7.3f + 0.05f * (k % 2)), 0.55f, 0.24f, k % 2 == 0 ? CityLooks.Mat : CityLooks.OldSail, 0.03f * (k - 1));
        w.Net(new Vector3(-2.2f, Low + 1.65f, 7.62f), new Vector3(-0.3f, Low + 1.65f, 7.66f), new Vector3(-0.3f, Low + 0.1f, 7.62f), new Vector3(-2.2f, Low + 0.1f, 7.02f), 0.05f, 0.24f);
        w.Rope(new Vector3(0.4f, Low + 1.2f, 7.66f), new Vector3(1.7f, Low + 1.2f, 7.66f), 0.05f, 0.03f, 3);
        w.Coil(new Vector3(0.05f, Low, 7.45f), 0.3f, 6);
        w.g.Tube(new[] { new Vector3(-2.35f, Low + 1.72f, 5.6f), new Vector3(-2.4f, Low + 1.7f, 7.6f) }, _ => 0.14f, 8, (_, _) => CityLooks.ShipCanvasOld);
    }

    static void Mending(ShipWright w)
    {
        w.g.Sheet(8, 5, (i, j) => new Vector3(Mathf.Lerp(-2.45f, -1.55f, i / 8f), Low + 0.05f + 0.42f * Mathf.Exp(-Mathf.Pow((i - 2.5f) / 2.2f, 2f)) * (1f - 0.12f * j) + 0.03f * Mathf.Sin(i * 2f + j), Mathf.Lerp(1.95f, 3.1f, j / 5f)), (i, j) => i > 4 && j is 2 or 3 ? CityLooks.Woad : CityLooks.ShipCanvas, false, false);
        w.g.Sheet(8, 5, (i, j) => new Vector3(Mathf.Lerp(-2.45f, -1.55f, i / 8f), Low + 0.05f + 0.42f * Mathf.Exp(-Mathf.Pow((i - 2.5f) / 2.2f, 2f)) * (1f - 0.12f * j) + 0.03f * Mathf.Sin(i * 2f + j), Mathf.Lerp(1.95f, 3.1f, j / 5f)), (i, j) => i > 4 && j is 2 or 3 ? CityLooks.Woad : CityLooks.ShipCanvas, false, true);
        ShipMadeThings.Basket(w, new Vector3(-1.35f, Low, 3.45f), 0.26f, 0.19f, CityLooks.OldRope);
        w.Net(new Vector3(2.62f, Low + 1.75f, 4.6f), new Vector3(2.52f, Low + 1.75f, 6.4f), new Vector3(2.35f, Low + 0.5f, 6.4f), new Vector3(2.45f, Low + 0.5f, 4.6f), 0.2f, 0.2f);
    }

    static void Hold(ShipWright w)
    {
        var g = HoldGrating;
        float under = -4.3f;
        for (int k = 0; k <= 6; k++)
        {
            float t = k / 6f;
            w.Box(Trodden, new Vector3(Mathf.Lerp(g.xMin, g.xMax, t), Low - 0.03f, g.MiddleZ), new Vector3(0.05f, 0.06f, g.zMax - g.zMin));
            w.Box(Trodden, new Vector3(g.MiddleX, Low - 0.034f, Mathf.Lerp(g.zMin, g.zMax, t)), new Vector3(g.xMax - g.xMin, 0.055f, 0.05f));
        }
        foreach (float s in new[] { -1f, 1f }) w.Flat(Dark, new Vector3(s * 0.62f, Low, g.zMin), new Vector3(s * 0.62f, Low, g.zMax), new Vector3(s * 0.62f, Low - 0.2f, g.zMax), new Vector3(s * 0.62f, Low - 0.2f, g.zMin), Vector3.left * s);
        w.Flat(CityLooks.HullBrown, new Vector3(-1.8f, under, g.zMin - 1.6f), new Vector3(1.8f, under, g.zMin - 1.6f), new Vector3(1.8f, under, g.zMax + 1.6f), new Vector3(-1.8f, under, g.zMax + 1.6f), Vector3.up);
        foreach (float x in new[] { -1.8f, 1.8f }) w.Flat(Tar, new Vector3(x, under, g.zMin - 1.6f), new Vector3(x, under, g.zMax + 1.6f), new Vector3(x, Low - 0.06f, g.zMax + 1.6f), new Vector3(x, Low - 0.06f, g.zMin - 1.6f), Vector3.left * x, 5);
        foreach (float z in new[] { g.zMin - 1.6f, g.zMax + 1.6f }) w.Flat(Tar, new Vector3(-1.8f, under, z), new Vector3(1.8f, under, z), new Vector3(1.8f, Low - 0.06f, z), new Vector3(-1.8f, Low - 0.06f, z), Vector3.forward * (g.MiddleZ - z), 6);
        for (int k = 0; k < 30; k++)
        {
            float x = 1.5f * (2f * ShipWright.U(k, 15) - 1f), z = Mathf.Lerp(g.zMin - 1.2f, g.zMax + 1.2f, ShipWright.U(k, 16));
            ShipMadeThings.Lump(w, new Vector3(x, under + 0.05f + 0.1f * Mathf.Abs(x), z), 0.11f + 0.1f * ShipWright.U(k, 17), k % 3 == 0 ? CityLooks.Damp : k % 3 == 1 ? CityLooks.Slate : CityLooks.Mossed, 6);
        }
        w.Cask(new Vector3(0.45f, under + 0.12f, g.MiddleZ + 0.25f), 0.85f, 0.32f, true, 75f, Dark);
        w.Cask(new Vector3(-0.35f, under + 0.12f, g.MiddleZ + 0.4f), 0.85f, 0.32f, true, 82f, Oak);
        ShipMadeThings.Lamp(w, new Vector3(-0.75f, Low - 0.12f, g.zMin + 0.4f), 0.2f, 0.17f);
    }

    static void LastNight(ShipWright w)
    {
        float c = ShipPlan.LowerDeckRoom.ceiling;
        string[] cups = { CityLooks.Woad, CityLooks.OldRed, Cream, CityLooks.Herb, CityLooks.OchreBoard, CityLooks.HullBrown };
        w.Timber(Beam, new Vector3(-1.45f, c - 0.07f, 1.5f), new Vector3(1.45f, c - 0.07f, 1.5f), 0.05f, 0.08f, Vector3.up);
        for (int k = 0; k < ShipMade.Souls; k++)
        {
            float x = Mathf.Lerp(-1.4f, 1.4f, k / (ShipMade.Souls - 1f));
            w.Rope(new Vector3(x, c - 0.1f, 1.5f), new Vector3(x, c - 0.14f, 1.5f), 0f, 0.008f, 1, Iron, 3);
            ShipMadeThings.Mug(w, new Vector3(x, c - 0.23f, 1.5f), cups[(k * 5 + k / 6) % 6]);
        }
        string[] cloths = { CityLooks.Russet, CityLooks.Woad, CityLooks.OldSail, CityLooks.TanSail, CityLooks.Herb, CityLooks.Linen };
        int n = 0;
        foreach (float s in new[] { -1f, 1f })
            foreach (float z in new[] { -4.9f, -3.3f, -0.6f, 1.1f, 5.1f })
            {
                ShipMadeThings.BedRoll(w, new Vector3(s * 1.55f, Low + 0.13f, z), new Vector3(s * 2.15f, Low + 0.13f, z + 0.05f), 0.13f, cloths[n % 6]);
                ShipMadeThings.Bundle(w, new Vector3(s * 1.75f, Low, z + 0.5f), 0.3f + 0.05f * (n % 3), cloths[(n + 2) % 6], 40f * n);
                n++;
            }
        ShipMadeThings.Cradle(w, new Vector3(1.25f, Main, -9.35f), 20f);
        ShipMadeThings.Bundle(w, new Vector3(-1.5f, Main + 0.56f, -13.45f), 0.36f, CityLooks.Herb, 10f);
        ShipMadeThings.Bundle(w, new Vector3(1.55f, Main + 0.56f, -13.45f), 0.32f, CityLooks.TanSail, 60f);
        ShipMadeThings.BedRoll(w, new Vector3(-0.35f, Main + 0.7f, -13.5f), new Vector3(0.35f, Main + 0.7f, -13.45f), 0.14f, CityLooks.Woad);
        for (int k = 0; k < 3; k++) ShipMadeThings.Seedlings(w, new Vector3(-1.62f + 1.62f * k, Main + 0.56f, -13.72f), 0.55f, 0.18f, 0f, 0.15f, 20 + k);
    }
}
