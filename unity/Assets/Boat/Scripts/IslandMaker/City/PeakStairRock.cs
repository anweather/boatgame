using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static WayUpLooks;

// The rock one walks beside on the stair up the mountain (PeakStair), as close as one's hand: the mountain's beds, each a step in or out from the one under it and broken along its length, wet and dark, moss on the ledges as far up as moss grows; a rope on iron pins to hold; small falls that come down the rock, run over the steps and go over the edge; a lamp in a niche of stones every hundred steps; and the brow the first dry steps lie under. The beds are the mountain's, not the stair's: they lie where they lie, and the stair climbs through them.
public static class PeakStairRock
{
    public const float Off = 0.2f, Lean = 0.05f, Tall = 5.4f, Least = 1f, Deep = 2.5f, Bed = 0.62f, Folds = 1.7f, FallsWide = 0.42f, WalledEvery = 170f, WalledFor = 14f;
    const int Salt = 861;

    public readonly struct Column
    {
        public readonly PeakStair.Spot spot;
        public readonly Vector3 into, world;
        public readonly float high, room;

        public Column(PeakStair.Spot spot, Vector3 into, Vector3 world, float high, float room) => (this.spot, this.into, this.world, this.high, this.room) = (spot, into, world, high, room);

        public Vector3 On(float up, float proud) => spot.at + into * (spot.half + Mathf.Min(room, Off + Lean * Mathf.Max(0f, up) + 0.75f - proud)) + Vector3.up * up;
    }

    public static Column Of(PeakStop stop, in PeakStair.Spot s)
    {
        Vector3 corner = new(stop.seat.corner.x, 0f, stop.seat.corner.y), world = s.at + corner, into = PeakStair.Uphill(new PeakStair.Spot(world, s.along, s.gone, s.half));
        return new Column(s, into, world, High(s, world, into, out float room), room);
    }

    static float High(in PeakStair.Spot s, Vector3 world, Vector3 into, out float room)
    {
        room = Deep;
        float over = Tall * 2f;
        if (s.half > PeakStair.Half || Mathf.Repeat(s.gone, WalledEvery) < WalledFor) return 0f;
        for (float far = 0.6f; far < Deep; far += 0.2f)
        {
            var p = world + into * (s.half + far);
            if (PeakStair.Off(p.x, p.z, out float high) > PeakStair.Half + 0.45f) continue;
            if (high < s.at.y + Least + 0.4f || far < 0.75f) return 0f;
            (room, over) = (far - 0.2f, high - s.at.y - 0.3f);
            break;
        }
        foreach (var n in PeakStair.Niches)
            if (new Vector2(n.at.x - world.x, n.at.z - world.z).magnitude < PeakStair.NicheIn + 0.75f) return 0f;
        var back = world + into * (s.half + 3.1f);
        float tall = Mathf.Min(Mathf.Min(over, PeakSeats.Made(back.x, back.z) - s.at.y + 0.4f), Tall * (0.72f + 0.4f * PeakRock.Noise(world.x / 9f, 0f, world.z / 9f, Salt)));
        return tall < Least ? 0f : tall;
    }

    static float Edge(int bed, Vector3 world) => Bed * (bed + 0.6f * (U(bed, 1, Salt) - 0.5f)) + Folds * PeakRock.Noise(world.x / 31f, 0f, world.z / 31f, Salt + 1);

    static float Proud(int bed, float gone) => 0.36f * U(bed, 2, Salt) + 0.2f * U(bed, Mathf.FloorToInt((gone + 7f * U(bed, 3, Salt)) / (1.6f + 1.9f * U(bed, 4, Salt))), Salt + 2) + 0.13f * U(bed, Mathf.RoundToInt(gone), Salt + 10);

    static float ProudAt(in Column c, float up)
    {
        int bed = Mathf.FloorToInt((c.world.y + up) / Bed) - 5;
        while (Edge(bed + 1, c.world) < c.world.y + up) bed++;
        return Proud(bed, c.spot.gone);
    }

    public static Vector3 Front(in Column c, float up) => c.On(up, ProudAt(c, up));

    public static void Face(Grown g, Column[] some)
    {
        for (int i = 1; i < some.Length; i++)
        {
            Column a = some[i - 1], b = some[i];
            if (a.high <= 0f && b.high <= 0f || Vector3.Dot(a.into, b.into) < 0.6f) continue;
            int from = Mathf.FloorToInt((Mathf.Min(a.world.y, b.world.y) - Folds) / Bed) - 2, to = Mathf.CeilToInt((Mathf.Max(a.world.y + a.high, b.world.y + b.high) + Folds) / Bed) + 2;
            for (int bed = from; bed <= to; bed++) Layer(g, a, b, bed);
            Vector3 p = Top(a), q = Top(b);
            Laid(g, a, b, p, q, Behind(b, q), Behind(a, p), Mathf.Abs(a.high - b.high) > 1.2f ? CityLooks.WetRock : Mossy(a.world.y, 1f, 0.6f));
        }
    }

    static Vector3 Behind(in Column c, Vector3 top) => top + c.into * Mathf.Min(1.9f, c.room - 0.4f) + Vector3.up * 0.35f;

    static Vector3 Top(in Column c) => c.On(c.high - 0.3f * Mathf.Sign(0.5f - c.high), ProudAt(c, c.high));

    static float Held(in Column c, float y) => Mathf.Clamp(y - c.world.y, -0.4f, c.high > 0f ? c.high : -0.3f);

    static void Layer(Grown g, in Column a, in Column b, int bed)
    {
        float lowA = Held(a, Edge(bed, a.world)), topA = Held(a, Edge(bed + 1, a.world)), lowB = Held(b, Edge(bed, b.world)), topB = Held(b, Edge(bed + 1, b.world));
        if (topA - lowA < 0.01f && topB - lowB < 0.01f) return;
        float inA = Proud(bed, a.spot.gone), inB = Proud(bed, b.spot.gone), overA = Proud(bed + 1, a.spot.gone), overB = Proud(bed + 1, b.spot.gone), round = 0.05f;
        Laid(g, a, b, a.On(lowA, inA), b.On(lowB, inB), b.On(Mathf.Max(lowB, topB - round), inB), a.On(Mathf.Max(lowA, topA - round), inA), Mossy(a.world.y, 0f, U(bed, Mathf.FloorToInt(a.spot.gone / 2f), Salt + 3)));
        Laid(g, a, b, a.On(Mathf.Max(lowA, topA - round), inA), b.On(Mathf.Max(lowB, topB - round), inB), b.On(topB, overB), a.On(topA, overA), Mossy(a.world.y, (inA + inB - overA - overB) * 1.5f, U(bed, Mathf.FloorToInt(a.spot.gone), Salt + 4)));
    }

    static string Mossy(float y, float flat, float luck) => y > 55f && y < PeakStairWorks.BareFrom && luck < 0.06f + flat * 1.6f ? luck < 0.05f ? WayUpLooks.Fern : Moss : CityLooks.WetRock;

    static void Laid(Grown g, in Column from, in Column to, Vector3 a, Vector3 b, Vector3 c, Vector3 d, string look)
    {
        var skin = g.Of(look);
        static Vector2 On(Vector3 p, in Column of) => new(of.spot.gone / RockPaint.BedAcross, (p.y + Vector3.Dot(p - of.spot.at, of.into)) / RockPaint.BedHigh);
        Vector2 ua = On(a, from), ub = On(b, to), uc = On(c, to), ud = On(d, from);
        bool turned = Vector3.Dot(Vector3.Cross(from.spot.along, Vector3.up), from.into) > 0f;
        foreach (var (p, q, o, up, uq, uo) in new[] { (a, b, c, ua, ub, uc), (a, c, d, ua, uc, ud) })
        {
            var n = Vector3.Cross(q - p, o - p);
            if (n.sqrMagnitude < 1e-8f) continue;
            var corners = turned ? new[] { (p, up), (o, uo), (q, uq) } : new[] { (p, up), (q, uq), (o, uo) };
            foreach (var (at, uv) in corners)
            {
                skin.triangles.Add(skin.vertices.Count);
                if (look == CityLooks.WetRock) GrownSkin.Lay(skin.uvs, skin.vertices.Count, uv);
                skin.vertices.Add(g.at + at);
                skin.normals.Add((turned ? -n : n).normalized);
            }
        }
    }

    public static void Rope(Grown g, Column[] some)
    {
        for (int i = 3; i < some.Length; i += 3)
        {
            Column a = some[i - 3], b = some[i];
            if (a.high < 1.5f || b.high < 1.5f || some[i - 2].high < 1.5f || some[i - 1].high < 1.5f) continue;
            Vector3 p = a.spot.at + a.into * (a.spot.half + 0.28f) + Vector3.up * 1.02f, q = b.spot.at + b.into * (b.spot.half + 0.28f) + Vector3.up * 1.02f;
            foreach (var (pin, c) in new[] { (p, a), (q, b) }) PeakParts.Pole(g, pin - c.into * 0.05f + Vector3.up * 0.03f, Front(c, 0.98f) + c.into * 0.2f, 0.022f, Iron);
            PeakParts.Line(g, p, q, 0.09f, 0.026f);
        }
    }

    public static bool Falls(Column[] some, out int k)
    {
        k = 0;
        int n = Mathf.RoundToInt(some[0].spot.gone / 12f);
        if (some[0].world.y > PeakStairWorks.BareFrom || U(n, 1, Salt + 5) > 0.42f) return false;
        for (k = 4; k < some.Length - 3; k++)
            if (some[k].high > 2.6f && some[k + 1].high > 2.6f && !PeakStairMet.Gone(some[k].spot)) return true;
        return false;
    }

    public static void Fall(KitRecipe r, Grown g, in Column c)
    {
        var along = c.spot.along;
        const int rows = 15;
        float top = c.high;
        var line = new Vector3[rows + 1];
        for (int j = 0; j <= rows; j++)
        {
            float up = Mathf.Lerp(0.02f, top, j / (float)rows);
            line[j] = Front(c, up) - c.into * (0.05f + 0.03f * U(j, 1, Salt + 6));
        }
        for (int j = rows - 1; j >= 0; j--)
        {
            var straight = line[j + 1] - c.into * 0.02f;
            if (Vector3.Dot(line[j] - straight, c.into) > 0f) line[j] = new Vector3(straight.x, line[j].y, straight.z);
        }
        Strand(g, line, along, 0f, FallsWide, CityLooks.FreshWater);
        for (int s = 0; s < 5; s++) Strand(g, line.Skip(s % 3).ToArray(), along, FallsWide * (0.75f * U(s, 2, Salt + 6) - 0.37f) * 2f, 0.035f + 0.04f * U(s, 3, Salt + 6), CityLooks.LappedWhite, 0.02f);
        Vector3 foot = c.spot.at, out_ = -c.into;
        var turn = Quaternion.LookRotation(along, Vector3.up);
        for (int k = -1; k <= 1; k++)
        {
            float tread = PeakStairWorks.Riser / PeakStair.Grade, y = Mathf.Ceil(foot.y / PeakStairWorks.Riser + k) * PeakStairWorks.Riser;
            var at = foot + along * ((y - foot.y) / PeakStair.Grade + tread * 0.5f);
            at.y = y + 0.012f;
            float wide = 0.85f - 0.2f * Mathf.Abs(k);
            Block(r, CityLooks.FreshWater, at + out_ * (0.25f - 0.2f * Mathf.Abs(k)), new Vector3(PeakStair.Half * 1.75f * wide + 0.4f, 0.02f, tread), turn);
        }
        var over = new[] { foot + out_ * (c.spot.half - 0.1f) + Vector3.up * 0.05f, foot + out_ * (c.spot.half + 0.22f) - Vector3.up * 0.1f, foot + out_ * (c.spot.half + 0.42f) - Vector3.up * 1.2f, foot + out_ * (c.spot.half + 0.6f) - Vector3.up * 2.6f };
        Strand(g, over.Reverse().ToArray(), along, 0f, 0.3f, CityLooks.FreshWater);
        Strand(g, over.Reverse().ToArray(), along, 0.1f, 0.06f, CityLooks.LappedWhite, 0.02f);
    }

    static void Strand(Grown g, Vector3[] line, Vector3 along, float beside, float half, string look, float over = 0f)
    {
        var out_ = Vector3.Cross(along, Vector3.up).normalized;
        if (Vector3.Dot(out_, line[0] - line[^1]) < 0f) out_ = -out_;
        g.Leaf(1, line.Length - 1, (i, j) => line[j] + along * (beside + (i * 2f - 1f) * half * (1f + 0.35f * U(j, i, Salt + 7))) + out_ * over, look);
    }

    public static void Niche(KitRecipe r, Grown g, in Column c)
    {
        var turn = Quaternion.LookRotation(c.spot.along, Vector3.up);
        var at = c.spot.at + c.into * (c.spot.half + 0.5f) + Vector3.up * 1.62f;
        bool dry = PeakStairMet.Dried(c.spot);
        string stone = dry ? Dry : StepPale;
        Block(r, stone, at - Vector3.up * 0.3f + c.into * 0.1f, new Vector3(0.72f, 0.12f, 0.86f), turn);
        Block(r, stone, at + Vector3.up * 0.38f + c.into * 0.08f, new Vector3(0.78f, 0.13f, 0.98f), turn * Quaternion.Euler(0f, 0f, 4f));
        foreach (float s in new[] { -0.36f, 0.36f }) Block(r, dry ? DryDark : StepDark, at + c.spot.along * s + Vector3.up * 0.03f + c.into * 0.12f, new Vector3(0.5f, 0.6f, 0.15f), turn);
        Block(r, StepDark, at + c.into * 0.36f, new Vector3(0.2f, 0.66f, 0.8f), turn);
        if (c.high < 2f) Block(r, StepDark, at - Vector3.up * 1.1f + c.into * 0.22f, new Vector3(0.5f, 1.6f, 0.6f), turn);
        PeakParts.Lamp(r, g, at + Vector3.up * -0.06f - c.into * 0.02f, 1.1f);
        for (int k = 0; k < 3 && !dry; k++) PeakParts.Rock(g, at + c.spot.along * (0.3f - 0.3f * k) + Vector3.up * 0.46f + c.into * 0.1f, 0.12f + 0.05f * U(k, Mathf.RoundToInt(c.spot.gone), Salt + 8), k, Moss);
    }

    public static void Brow(Grown g, Column[] some)
    {
        const int across = 7;
        int n = some.Length - 1;
        Vector3 On(int i, int j, float up)
        {
            var c = some[i];
            float t = j / (float)across, ends = Mathf.Sin(Mathf.PI * Mathf.Clamp01((i + 0.6f) / (n + 1.2f)));
            float reach = Mathf.Lerp(2.6f, -(c.spot.half + 0.5f) * (0.35f + 0.65f * ends) - 0.35f * U(i, 1, Salt + 9), t);
            return c.spot.at + c.into * reach + Vector3.up * (3.1f + 0.75f * (1f - t) + 0.35f * U(i, j, Salt + 9) + up * (0.25f + 1.6f * (1f - t)));
        }
        g.Sheet(n, across, (i, j) => On(i, j, 0f), (i, j) => (i * 3 + j) % 4 == 0 ? DryDark : StepDark);
        g.Sheet(n, across, (i, j) => On(i, j, 0f), (i, j) => (i * 3 + j) % 4 == 0 ? DryDark : StepDark, false, true);
        g.Leaf(n, across, (i, j) => On(i, j, 1f), StepDark);
        g.Leaf(n, 1, (i, j) => On(i, across, j), StepDark);
        foreach (int i in new[] { 0, n }) g.Leaf(1, across, (a, j) => On(i, j, a), StepDark);
    }
}
