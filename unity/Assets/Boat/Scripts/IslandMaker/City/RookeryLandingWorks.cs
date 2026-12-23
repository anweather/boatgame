using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What stands between the rookery landing's houses, as building kit recipes placed on the plan's cliff: the quay, the market's deck and stalls, the zigzag stair's steps and white cheeks, the brackets, boards and rails along every gallery, the oil bowls, the boats, the foam at the cliff's foot and the birds on the air; and what the people make, dry, mend, sell and leave lying (birds hung to dry, quilts airing, cleits, nets, egg baskets, feather frames, sacks of guano, cisterns), each by a plain rule that keeps it off every way and doorway.
public static class RookeryLandingWorks
{
    const string White = RookeryParts.White, Black = RookeryParts.Black, Scrub = RookeryParts.Scrub, Straw = RookeryParts.Straw, Deep = RookeryParts.Deep, Yolk = RookeryParts.Yolk;
    public const string YardThing = "a yard thing", EggStall = "an egg stall", Lamp = "an oil bowl";

    static float U(int k, int n, int salt) => RookeryParts.U(k, n, salt);

    static KitRecipe Recipe(string what, int seed) => new(RookeryLandingKit.Id, what, BuildingRole.Street, true, 1f, 1f, seed);

    public static List<(KitRecipe recipe, Vector3 corner, float turn)> Pieces(RookPlan p)
    {
        var all = new List<(KitRecipe, Vector3, float)>();
        bool Peopled(Vector3 at) => p.Off(at) < 1.1f || p.OffWalls(at) < 0.5f;
        foreach (var (r, corner) in RookeryFace.Pieces(p.rooms, Peopled)) all.Add((r, corner, 0f));
        Flights(all);
        Foam(all);
        Quay(all);
        Market(all, p);
        Stairs(all);
        Edges(all, p);
        Flags(all, p);
        Boats(all, p);
        Lamps(all, p);
        Gut(all, p);
        Weighing(all, p);
        Water(all);
        Greens(all);
        Evening(all);
        Slip(all);
        Columns(all, p);
        Yards(all, p);
        Terrace(all, p);
        return all;
    }

    static void Flights(List<(KitRecipe, Vector3, float)> all)
    {
        void Flock(string name, int count, int seed, Func<int, (Vector3 at, float heading)> of, float size)
        {
            var (mid, _) = of(0);
            var r = Recipe("birds on the air", seed);
            var g = new Grown(r) { at = -mid };
            for (int k = 0; k < count; k++)
            {
                var (at, heading) = of(k);
                RookeryBirds.Flying(g, at, heading, size * (0.85f + 0.3f * U(k, seed, 9101)), k + seed);
            }
            all.Add((r, mid, 0f));
        }
        void Wheel(Vector3 c, float reach, float high, int count, int seed, float size = 1.05f) => Flock("wheel", count, seed, k =>
        {
            float a = 2f * Mathf.PI * U(k, seed, 9102), t = U(k, seed, 9103), out_ = reach * (0.35f + 0.75f * Mathf.Sqrt(U(k, seed, 9104))) * (0.7f + 0.5f * t);
            return (c + new Vector3(Mathf.Cos(a) * out_, high * (t - 0.4f), Mathf.Sin(a) * out_ * 0.8f), -a * Mathf.Rad2Deg + 25f * (U(k, seed, 9105) - 0.5f));
        }, size);
        Wheel(new Vector3(470f, 78f, 232f), 34f, 46f, 190, 1);
        Wheel(new Vector3(392f, 104f, 258f), 38f, 34f, 120, 2);
        Wheel(new Vector3(250f, 48f, 322f), 40f, 40f, 90, 3);
        Wheel(new Vector3(150f, 50f, 280f), 46f, 36f, 80, 4);
        Wheel(new Vector3(345f, 34f, 282f), 24f, 26f, 40, 6);
        Flock("a string coming home", 70, 5, k =>
        {
            float t = (k + 0.6f * U(k, 5, 9106)) / 70f;
            return (new Vector3(Mathf.Lerp(60f, 430f, t) + 7f * (U(k, 5, 9107) - 0.5f), 34f + 40f * t + 10f * Mathf.Sin(7f * t) + 7f * U(k, 5, 9108), Mathf.Lerp(120f, 226f, t) + 14f * (U(k, 5, 9109) - 0.5f)), 72f + 20f * (U(k, 5, 9110) - 0.5f));
        }, 1.1f);
        Flock("low over the water", 46, 7, k => (new Vector3(210f + 190f * U(k, 7, 9111), 2.5f + 9f * U(k, 7, 9112), 170f + 110f * U(k, 7, 9113)), 360f * U(k, 7, 9114)), 1f);
    }

    static void Foam(List<(KitRecipe, Vector3, float)> all)
    {
        void Run(string name, Func<float, (Vector2 at, Vector2 out_)> of, float length, int seed)
        {
            var (c, _) = of(0f);
            var r = Recipe("foam", seed);
            var g = new Grown(r) { at = new Vector3(-c.x, 0f, -c.y) };
            int n = Mathf.CeilToInt(length / 0.8f);
            Vector3 P(int i, float share)
            {
                var (at, out_) = of(length * i / n);
                float wide = Mathf.Max(0f, 1.5f + 2.2f * SettlementSums.Noise(length * i / n / 3f, seed, 9121) + 1.1f * SettlementSums.Noise(length * i / n / 0.9f, seed, 9122));
                var q = at + out_ * (-1.6f + share * (wide + 1.6f));
                return new Vector3(q.x, 0.06f, q.y);
            }
            for (int i = 0; i < n; i++)
            {
                g.Facet(P(i, 0f), P(i, 1f), P(i + 1, 1f), RookeryParts.Feather);
                g.Facet(P(i, 0f), P(i + 1, 1f), P(i + 1, 0f), RookeryParts.Feather);
                g.Facet(P(i, 0f), P(i + 1, 1f), P(i, 1f), RookeryParts.Feather);
                g.Facet(P(i, 0f), P(i + 1, 0f), P(i + 1, 1f), RookeryParts.Feather);
            }
            all.Add((r, new Vector3(c.x, 0f, c.y), 0f));
        }
        void Cliff(float x0, float x1, int seed)
        {
            float s0 = RookeryCliff.AlongAt(x0), s1 = RookeryCliff.AlongAt(x1);
            Run("foam", s =>
            {
                var q = RookeryCliff.At(s0 + s, RookeryCliff.Back(s0 + s, 0f, 0) - 1.1f, 0f);
                return (new Vector2(q.x, q.z), -RookeryCliff.Into(s0 + s));
            }, s1 - s0, seed);
        }
        Cliff(0f, 90f, 1);
        Cliff(90f, 181f, 2);
        Cliff(390f, 470f, 3);
        Cliff(470f, 600f, 4);
        foreach (var t in RookeryShelf.Stacks)
            Run("foam", s =>
            {
                float a = -s / t.round;
                var q = t.On(0f, a, 0.3f);
                return (new Vector2(q.x, q.z), new Vector2(Mathf.Cos(a), Mathf.Sin(a)));
            }, 2f * Mathf.PI * t.round, 10 + t.number);
    }

    static void Paved(KitRecipe r, float x0, float x1, float z0, float z1, float y, float thick, int seed, Func<int, int, string> look)
    {
        r.Begin(KitPart.Footing, Black);
        int row = 0;
        for (float z = z0; z < z1 - 0.05f; row++)
        {
            float next = Mathf.Min(z1, z + 0.75f + 0.45f * U(seed, row, 9131));
            if (z1 - next < 0.4f) next = z1;
            int n = 0;
            for (float x = x0; x < x1 - 0.05f; n++)
            {
                float to = Mathf.Min(x1, x + 0.7f + 0.9f * U(seed + row, n, 9132));
                if (x1 - to < 0.45f) to = x1;
                r.Box(look(row, n), new Vector3(x + 0.012f, y - thick, z + 0.012f), new Vector3(to - 0.012f, y - 0.025f * U(seed + row, n, 9133), next - 0.012f));
                x = to;
            }
            z = next;
        }
    }

    static void Quay(List<(KitRecipe, Vector3, float)> all)
    {
        const float half = 2.6f, top = RookeryLanding.QuayDeck, length = RookeryLanding.QuayTo - RookeryLanding.QuayFrom, headTo = 6.5f, wing = 5.6f;
        var r = Recipe("the quay", 31);
        var g = new Grown(r);
        string Look(int row, int n) => U(row * 5, n, 9141) < 0.5f ? Deep : U(row * 5, n, 9141) < 0.86f ? Black : RookeryParts.Bare;
        void Block(float x0, float x1, float z0, float z1, int seed)
        {
            Paved(r, x0, x1, z0, z1, top, 0.35f, seed, Look);
            r.Begin(KitPart.Wall, Black);
            r.Box(Black, new Vector3(x0 + 0.25f, -5f, z0 + 0.25f), new Vector3(x1 - 0.25f, top - 0.3f, z1));
            for (int course = 0; course < 4; course++)
                foreach (var (along, from, to, at, sign) in new[] { (true, z0, z1, x0, -1f), (true, z0, z1, x1, 1f), (false, x0, x1, z0, -1f) })
                {
                    int n = 0;
                    for (float q = from; q < to - 0.05f; n++)
                    {
                        float e = Mathf.Min(to, q + 0.8f + 0.8f * U(seed + course * 7 + (int)(at * 3f), n, 9142)), y1 = top - 0.36f - 0.62f * course, jog = 0.06f * U(seed + course, n + (int)at, 9143) + 0.07f * course;
                        if (to - e < 0.4f) e = to;
                        string look = y1 < 0.75f ? CityLooks.Soot : U(seed + course, n, 9144) < 0.5f ? Black : Deep;
                        if (along) r.Box(look, new Vector3(at - (sign < 0f ? jog : 0.35f), y1 - 0.6f, q + 0.01f), new Vector3(at + (sign < 0f ? 0.35f : jog), y1, e - 0.01f));
                        else r.Box(look, new Vector3(q + 0.01f, y1 - 0.6f, at - jog), new Vector3(e - 0.01f, y1, at + 0.35f));
                        q = e;
                    }
                }
        }
        Block(-half, half, headTo, length + 1.5f, 3);
        Block(-wing, wing, 0f, headTo, 9);
        for (float z = headTo + 1f; z < length - 1f; z += 1.9f)
            foreach (float s in new[] { -1f, 1f }) r.Box(U((int)z, (int)s, 9145) < 0.7f ? White : RookeryParts.Streak, new Vector3(s * half - 0.17f, top - 0.02f, z), new Vector3(s * half + 0.17f, top + 0.17f, z + 1.7f + 0.15f * U((int)z, 3, 9145)));
        foreach (var (x, z) in new[] { (-5.1f, 0.6f), (5.1f, 0.6f), (-5.1f, 5.7f), (5.1f, 5.7f), (-2.15f, 14f), (2.15f, 20f), (-2.15f, 26f), (2.15f, 32f) })
            g.Tube(new[] { new Vector3(x, top - 0.2f, z), new Vector3(x, top + 0.42f, z), new Vector3(x, top + 0.5f, z), new Vector3(x, top + 0.72f, z) }, t => t < 0.4f ? 0.17f : t < 0.8f ? 0.27f : 0.2f, 9, (_, j) => j > 1 ? White : Black);
        foreach (var (x, z) in new[] { (-5.1f, 0.6f), (5.1f, 5.7f), (-2.15f, 14f), (2.15f, 32f) }) Coil(g, new Vector3(x * 0.82f, top, z + 0.5f), 0.36f);
        var post = new Vector3(-4.7f, top, 3.2f);
        RookeryParts.Pole(g, post, post + Vector3.up * 5.4f, 0.13f, 4);
        RookeryParts.Pole(g, post + new Vector3(0f, 4.7f, 0f), post + new Vector3(2.5f, 4.9f, 0f), 0.08f, 5);
        RookeryParts.Pole(g, post + new Vector3(0f, 3.7f, 0f), post + new Vector3(1.4f, 4.8f, 0f), 0.05f, 6);
        SignGannet(g, post + new Vector3(1.55f, 3.55f, -0.02f), 1f);
        foreach (float x in new[] { 0.95f, 2.15f }) RookeryParts.Line(g, post + new Vector3(x, 4.8f, 0f), post + new Vector3(x, 3.9f, 0f), 0f, 0.02f, 1);
        RookeryParts.OilBowl(r, g, post + new Vector3(0.45f, 0f, 0f), 2.1f, 1.25f);
        for (int k = 0; k < 4; k++) RookeryParts.Basket(g, new Vector3(3.1f + 0.75f * (k % 2), top, 1.6f + 0.7f * (k / 2)), 0.6f, k);
        for (int k = 0; k < 9; k++) RookeryParts.Sack(g, new Vector3(3f + 0.62f * (k % 3), top + (k > 5 ? 0.55f : 0f), 4.3f + 0.6f * (k / 3 % 2)), 0.62f, k);
        for (int k = 0; k < 4; k++) Log(r, new Vector3(-2.6f + 0.26f * (k % 3), top + 0.13f + (k == 3 ? 0.23f : 0f), 3.4f), 3.6f, k);
        for (int s = 0; s < 7; s++) r.Box(Deep, new Vector3(half - 0.05f, top - 0.32f - 0.27f * s, 27f - 0.42f * s), new Vector3(half + 1.15f, top - 0.05f - 0.27f * s, 27.45f - 0.42f * s));
        all.Add((r, new Vector3(RookeryLanding.QuayX, 0f, RookeryLanding.QuayFrom), 0f));
    }

    static void SignGannet(Grown g, Vector3 at, float size)
    {
        void Both(Vector2 a, Vector2 b, Vector2 c, string look)
        {
            Vector3 P(Vector2 q) => at + new Vector3(q.x, q.y, 0f) * size;
            foreach (float s in new[] { -1f, 1f })
            {
                Vector3 mid = (P(a) + P(b) + P(c)) / 3f + new Vector3(0f, 0f, 0.05f * s);
                foreach (var (u, v) in new[] { (a, b), (b, c), (c, a) })
                {
                    Vector3 x = P(u), y = P(v);
                    if (Vector3.Cross(y - x, mid - x).z * s < 0f) (x, y) = (y, x);
                    g.Facet(x, y, mid, look);
                }
            }
        }
        foreach (float s in new[] { -1f, 1f })
        {
            Vector2 V(float x, float y) => new(x * s, y);
            Both(V(0f, 0.3f), V(0.75f, 0.42f), V(0f, -0.25f), White);
            Both(V(0.75f, 0.42f), V(0.8f, 0.05f), V(0f, -0.25f), White);
            Both(V(0.75f, 0.42f), V(1.3f, -0.2f), V(0.8f, 0.05f), CityLooks.Soot);
        }
        Both(new(-0.16f, 0.25f), new(0.16f, 0.25f), new(0f, -0.8f), White);
        Both(new(-0.13f, 0.27f), new(0f, 0.62f), new(0.13f, 0.27f), Yolk);
        Both(new(-0.05f, 0.52f), new(0f, 0.86f), new(0.05f, 0.52f), RookeryParts.Streak);
    }

    static void Coil(Grown g, Vector3 at, float round) => SmallThings.Coil(g, at, round, 4, 0.07f, CityLooks.Rope);

    static void Log(KitRecipe r, Vector3 at, float length, int seed)
    {
        r.Begin(KitPart.Post, CityLooks.OldPlank);
        r.Add(SolidShape.Round, seed % 2 == 0 ? CityLooks.OldPlank : CityLooks.Log, at, new Vector3(0.24f, length, 0.24f), Quaternion.Euler(90f, 3f * (U(seed, 1, 9151) - 0.5f), 0f));
    }

    static Vector3 Beside(float s, float out_, float y)
    {
        var q = RookeryLanding.Rock(null, s, y, out_);
        return new Vector3(q.x, y, q.z);
    }

    static void Market(List<(KitRecipe, Vector3, float)> all, RookPlan p)
    {
        float s0 = RookeryCliff.AlongAt(RookeryLanding.MarketFrom), s1 = RookeryCliff.AlongAt(RookeryLanding.MarketTo), y = RookeryLanding.MarketDeck, stepsAt = RookeryCliff.AlongAt(273f);
        var c = Beside((s0 + s1) * 0.5f, 4f, 0f);
        var r = Recipe("the market's deck", 41);
        var g = new Grown(r) { at = -c };
        r.Begin(KitPart.Decking, CityLooks.OldPlank);
        int n = 0;
        float Edge(float s) => RookeryLanding.MarketOut + 0.35f * Mathf.Sin(s / 4f);
        int lengths = Mathf.CeilToInt((s1 - s0) / 1.6f);
        float On(int i) => Mathf.Lerp(s0, s1, i / (float)lengths);
        var laid = g.Of(CityLooks.QuayBoards);
        void Strip(Func<int, int, Vector3> at, Vector3 way)
        {
            var p = new Vector3[lengths + 1, 2];
            var ways = new Vector3[lengths + 1, 2];
            var uv = new Vector2[lengths + 1, 2];
            for (int i = 0; i <= lengths; i++)
                foreach (int e in new[] { 0, 1 }) (p[i, e], ways[i, e], uv[i, e]) = (at(i, e) - c, way, new Vector2(On(i) / (TidePaint.Planks * TidePaint.Plank), (e == 0 ? 0.9f : Edge(On(i))) / TidePaint.PlankRun));
            laid.Painted(p, ways, uv);
        }
        Strip((i, e) => Beside(On(i), e == 0 ? 0.9f : Edge(On(i)), y), Vector3.up);
        Strip((i, e) => Beside(On(i), e == 0 ? 0.9f : Edge(On(i)), y - 0.09f), Vector3.down);
        Strip((i, e) => Beside(On(i), Edge(On(i)), y - 0.09f * e), Beside(On(0), 9f, 0f) - Beside(On(0), 8f, 0f));
        for (float s = s0 + 0.3f; s < s1 - 0.3f; s += 0.9f + 1.6f * U(n, 1, 9161), n++)
        {
            Vector3 a = Beside(s, 1.4f, y), b = Beside(s, Edge(s) + 0.06f + 0.16f * U(n, 3, 9161), y);
            r.Add(SolidShape.Box, U(n, 2, 9161) < 0.6f ? CityLooks.OldPlank : CityLooks.WornPlank, (a + b) * 0.5f - c - Vector3.up * 0.05f, new Vector3(0.255f, 0.07f, (b - a).magnitude), Quaternion.LookRotation(b - a, Vector3.up));
        }
        for (float s = s0 + 0.4f; s < s1; s += 2.35f)
        {
            foreach (float o in new[] { 2.4f, 5.2f, Edge(s) - 0.25f })
            {
                var q = Beside(s, o, y);
                RookeryParts.Pole(g, new Vector3(q.x, RookeryLanding.Height(q.x, q.z) - 0.4f, q.z), q - Vector3.up * 0.08f, 0.11f, (int)(s * 3f + o));
            }
            if (Mathf.Abs(s - stepsAt) < 2.2f || s + 2.35f > s1) continue;
            RookeryParts.Pole(g, Beside(s, Edge(s) - 0.2f, y - 0.14f), Beside(s + 2.35f, Edge(s + 2.35f) - 0.2f, y - 0.14f), 0.08f, (int)s);
            RookeryParts.Pole(g, Beside(s, Edge(s) - 0.25f, y - 0.75f), Beside(s + 1.1f, Edge(s) - 0.2f, y - 0.1f), 0.05f, (int)s + 5);
        }
        var rail = new List<Vector3>();
        for (float s = s0 + 0.2f; s <= s1; s += 1.9f)
        {
            if (Mathf.Abs(s - stepsAt) < 2f)
            {
                if (rail.Count > 1) RookeryParts.Rail(g, rail, 71);
                rail.Clear();
                continue;
            }
            rail.Add(Beside(s, Edge(s) - 0.15f, y));
        }
        if (rail.Count > 1) RookeryParts.Rail(g, rail, 72);
        var way = -RookeryCliff.Into(stepsAt);
        var out_ = new Vector3(way.x, 0f, way.y);
        for (int k = 0; k < 6; k++)
        {
            var q = Beside(stepsAt, Edge(stepsAt) + 0.25f + 0.36f * k, y - 0.17f * (k + 1));
            float ground = RookeryLanding.Height(q.x, q.z);
            if (q.y < ground + 0.02f) break;
            r.Add(SolidShape.Box, k % 2 == 0 ? Black : Deep, q - c - Vector3.up * 0.4f, new Vector3(3.5f + 0.15f * k, 0.8f, 0.42f), Quaternion.LookRotation(out_, Vector3.up));
        }
        foreach (var (name, edge) in new[] { ("the market's east steps", s1), ("the market's west steps", s0) })
        {
            var last = p.Way(name).line;
            for (int k = 0; k < 6; k++)
            {
                float t = (k + 0.5f) / 6f;
                var q = Vector3.Lerp(Beside(edge, 3.6f, y), last[1], t);
                r.Add(SolidShape.Box, k % 2 == 0 ? Black : Deep, new Vector3(q.x, y - 0.16f * (k + 1) - 0.4f, q.z) - c, new Vector3(2.4f, 0.8f, (last[1] - last[0]).magnitude / 6f + 0.08f), Quaternion.LookRotation(Vector3.Scale(last[1] - last[0], new Vector3(1f, 0f, 1f)).normalized, Vector3.up));
            }
        }
        all.Add((r, c, 0f));
        int stall = 0;
        foreach (var (at, turn) in p.stalls) all.Add((StallOf(stall++), at, turn));
        Overhead(all, s0, s1, y);
    }

    static void Overhead(List<(KitRecipe, Vector3, float)> all, float s0, float s1, float y)
    {
        var r = Recipe("lines over the market", 43);
        var c = Beside((s0 + s1) * 0.5f, 4f, 0f);
        var g = new Grown(r) { at = -c };
        int n = 0;
        for (float s = s0 + 3.2f; s < s1 - 1f; s += 5.1f, n++)
        {
            Vector3 a = Beside(s, 1.1f, y + 4.3f), b = Beside(s + 1.6f, RookeryLanding.MarketOut - 0.5f, y + 3.35f), foot = Beside(s + 1.6f, RookeryLanding.MarketOut - 0.5f, y);
            RookeryParts.Pole(g, foot, b + Vector3.up * 0.15f, 0.07f, n);
            RookeryParts.Line(g, a, b, 0.35f, 0.022f, 8);
            for (int k = 1; k < 9; k++)
            {
                float t = k / 9f;
                var q = Vector3.Lerp(a, b, t) - Vector3.up * (1.4f * t * (1f - t));
                if (n % 3 == 1) RookeryParts.Hung(g, q - new Vector3(0.18f, 0f, 0f), q + new Vector3(0.18f, 0f, 0.05f), 0.4f, k % 3 == 0 ? Yolk : RookeryParts.Feather, k + n);
                else RookeryBirds.Hung(g, q, 40f * k, 0.82f);
            }
        }
        all.Add((r, c, 0f));
    }

    static KitRecipe StallOf(int n)
    {
        var r = Recipe(EggStall, n);
        var g = new Grown(r);
        foreach (float x in new[] { -0.75f, 0.75f })
        {
            r.Begin(KitPart.Footing, Black);
            r.Box(Black, new Vector3(x - 0.24f, 0f, -0.35f), new Vector3(x + 0.24f, 0.4f, 0.3f));
            r.Box(Deep, new Vector3(x - 0.2f, 0.4f, -0.3f), new Vector3(x + 0.2f, 0.76f, 0.27f));
        }
        r.Begin(KitPart.Plank, Black);
        r.Add(SolidShape.Box, Black, new Vector3(0f, 0.82f, 0f), new Vector3(2.3f, 0.12f, 0.95f), Quaternion.Euler(0f, 0f, 1.2f));
        foreach (var (x, z, high) in new[] { (-1.15f, 0.55f, 2.05f), (1.15f, 0.55f, 2.1f), (-1.15f, -0.65f, 2.6f), (1.15f, -0.65f, 2.65f) }) RookeryParts.Pole(g, new Vector3(x, 0f, z), new Vector3(x, high, z), 0.05f, n + (int)(x * 3f + z));
        var under = new Grown(r) { turn = Quaternion.Euler(0f, 180f, 0f) };
        RookeryLandingKit.Thatch(under, -1.5f, 1.5f, -0.95f, 0.95f, 2.02f, 2.68f, n + 60);
        for (int k = 0; k < 3; k++)
        {
            var at = new Vector3(-0.72f + 0.72f * k, 0.88f, 0.05f * (k % 2));
            if (n % 4 == 2) RookeryLandingKit.Fish(g, at + Vector3.up * 0.05f, 0.6f, 70f + 20f * k, k);
            else if (n % 4 == 3) RookeryParts.Basket(g, at, 0.4f, k, RookeryParts.Feather);
            else RookeryParts.Basket(g, at, 0.42f, k + n);
        }
        if (n % 4 == 1) RookeryParts.Quilt(g, new Vector3(-1.1f, 1.9f, 0.62f), new Vector3(0.1f, 1.9f, 0.62f), 0.85f, n * 3);
        RookeryParts.Basket(g, new Vector3(-0.1f, 0f, -0.1f), 0.55f, n);
        RookeryParts.Basket(g, new Vector3(1.55f, 0f, 0.2f), 0.6f, n + 1, n % 2 == 0 ? RookeryParts.Egg : null);
        if (n % 2 == 0) RookeryParts.Sack(g, new Vector3(-1.6f, 0f, -0.1f), 0.55f, n);
        g.Tube(new[] { new Vector3(0.6f, 2.15f, 0.4f), new Vector3(0.6f, 1.95f, 0.4f) }, _ => 0.012f, 4, (_, _) => CityLooks.Rope);
        RookeryParts.OilBowl(r, g, new Vector3(0.6f, 1.72f, 0.4f), 0.1f, 0.8f);
        return r;
    }

    static void Stairs(List<(KitRecipe, Vector3, float)> all)
    {
        float from = RookeryCliff.FlightFrom, to = RookeryCliff.FlightTo;
        var flights = new List<(CliffLedge k, float s0, float s1)> { (CliffLedge.CountStair, RookeryCliff.AlongAt(348f), RookeryCliff.AlongAt(377f)), (CliffLedge.FirstFlight, RookeryCliff.AlongAt(187.4f), RookeryCliff.AlongAt(200.8f)), (CliffLedge.SecondFlight, RookeryCliff.AlongAt(187.4f), RookeryCliff.AlongAt(203.4f)) };
        for (var k = CliffLedge.FirstFlight; k <= CliffLedge.FifthFlight; k++)
            if (k is not (CliffLedge.LowGallery or CliffLedge.HighGallery)) flights.Add((k, from, to));
        foreach (var (k, s0, s1) in flights)
        {
            bool count = k == CliffLedge.CountStair;
            float wide = count ? 2.1f : 2.35f;
            var c = RookeryCliff.On(k, (s0 + s1) * 0.5f, 1.2f);
            var r = Recipe("a flight of the stair", 50 + (int)k);
            var g = new Grown(r) { at = -c };
            r.Begin(KitPart.Stair, Black);
            float run = 0.31f;
            int n = 0;
            for (float s = s0 + 0.1f; s < s1 - 0.1f; s += run, n++)
            {
                float y0 = RookeryCliff.Level(k, s), y1 = RookeryCliff.Level(k, s + run), y = Mathf.Max(y0, y1);
                if (Mathf.Abs(y1 - y0) < 0.03f) continue;
                Vector3 a = RookeryCliff.On(k, s + run * 0.5f, 0.02f), b = RookeryCliff.On(k, s + run * 0.5f, wide);
                a.y = b.y = y;
                r.Add(SolidShape.Box, U(n, (int)k, 9171) < 0.62f ? Black : Deep, (a + b) * 0.5f - c - Vector3.up * 0.16f, new Vector3(run + 0.05f, 0.34f, (b - a).magnitude), Quaternion.LookRotation((a - b).normalized, Vector3.up));
            }
            r.Begin(KitPart.Wall, White);
            n = 0;
            const float each = 0.86f;
            float walled = count ? RookeryCliff.AlongAt(RookeryCliff.CountFoot) : s1;
            for (float s = s0 + (count ? 0f : 0.1f); s < walled - each * 0.4f; s += each, n++)
            {
                float mid = s + each * 0.5f, y = RookeryCliff.Level(k, mid);
                Vector3 a = RookeryCliff.On(k, s, wide + 0.16f), b = RookeryCliff.On(k, s + each, wide + 0.16f);
                float slope = Mathf.Atan2(b.y - a.y, new Vector2(b.x - a.x, b.z - a.z).magnitude) * Mathf.Rad2Deg;
                var way = new Vector3(b.x - a.x, 0f, b.z - a.z).normalized;
                var turn = Quaternion.LookRotation(new Vector3(-way.z, 0f, way.x), Vector3.up);
                for (int row = 0; row < 4; row++)
                    r.Add(SolidShape.Box, row < 3 ? U(n * 4 + row, (int)k, 9172) < 0.18f ? RookeryParts.Streak : White : n % 3 == 0 ? Black : White, (a + b) * 0.5f - c + Vector3.up * (-0.55f + 0.42f * row), new Vector3(new Vector2(b.x - a.x, b.z - a.z).magnitude * (row == 3 ? 1.0f : 1.04f), 0.41f, 0.32f + (row == 3 ? 0.08f : 0f)), turn * Quaternion.Euler(0f, 0f, slope));
                if (n % 6 == 3) RookeryParts.OilBowl(r, g, (a + b) * 0.5f + Vector3.up * 0.95f, 0.1f, 0.95f);
                else if (U(n, (int)k, 9173) < 0.3f) RookeryBirds.Standing(g, (a + b) * 0.5f + Vector3.up * 0.92f, 180f + 120f * (U(n, 3, 9174) - 0.5f), 0.82f, n);
            }
            all.Add((r, c, 0f));
        }
    }

    static void Edges(List<(KitRecipe, Vector3, float)> all, RookPlan p)
    {
        foreach (var (k, x0, x1) in new[] { (CliffLedge.LowGallery, 184.5f, 354f), (CliffLedge.HighGallery, 201f, 355.5f), (CliffLedge.HallLedge, 326f, 422f), (CliffLedge.CountStair, 334.5f, 347.5f) })
        {
            float s0 = RookeryCliff.AlongAt(x0), s1 = RookeryCliff.AlongAt(x1);
            for (float s = s0; s < s1 - 1f; s += 18f) all.Add(Edged(p, k, s, Mathf.Min(s1, s + 18f)));
        }
    }

    static bool OnRib(float s) => s > RookeryCliff.FlightFrom - 0.4f && s < RookeryCliff.FlightTo + 0.4f;

    static (KitRecipe, Vector3, float) Edged(RookPlan p, CliffLedge k, float s0, float s1)
    {
        Vector3 At(float s, float past, float up) => RookeryCliff.On(k, s, RookeryCliff.Wide(k, s) + past) + Vector3.up * up;
        var c = At((s0 + s1) * 0.5f, 0f, 0f);
        var r = Recipe("a gallery's edge", (int)s0 + 100 * (int)k);
        var g = new Grown(r) { at = -c };
        r.Begin(KitPart.Decking, Scrub);
        var rail = new List<Vector3>();
        const float past = 0.55f;
        int n = Mathf.RoundToInt(s0 * 3f);
        bool Meets(float s) => k > CliffLedge.FirstFlight && s < RookeryCliff.AlongAt(206f) && RookeryCliff.Wide(k - 1, s) > 0.8f && RookeryCliff.Level(k, s) - RookeryCliff.Level(k - 1, s) < 1.2f;
        bool Shut(float s) => Meets(s) || OnRib(s) && k != CliffLedge.HallLedge || RookeryCliff.Wide(k, s) < 1.2f || k == CliffLedge.HallLedge && s < RookeryCliff.FlightTo - 1.6f;
        for (float s = s0; s < s1; s += 0.26f, n++)
        {
            if (Shut(s)) continue;
            Vector3 a = At(s, -0.5f, 0.03f), b = At(s, past + 0.12f * U(n, 1, 9181), 0.05f);
            r.Add(SolidShape.Box, U(n, 2, 9181) < 0.55f ? CityLooks.OldPlank : U(n, 2, 9181) < 0.85f ? Scrub : CityLooks.WornPlank, (a + b) * 0.5f - c, new Vector3(0.245f, 0.06f, (b - a).magnitude), Quaternion.LookRotation((b - a).normalized, Vector3.up));
        }
        for (float s = s0 + 0.5f; s < s1; s += 1.75f)
        {
            if (Shut(s))
            {
                float last = s - 1.75f;
                while (rail.Count > 0 && !Shut(last + 0.1f)) last += 0.1f;
                if (rail.Count > 0 && last > s - 1.35f) rail.Add(At(last, past - 0.1f, 0.05f));
                if (rail.Count > 1) RookeryParts.Rail(g, rail, (int)s);
                rail.Clear();
                continue;
            }
            float low = -1.25f - 0.5f * U((int)(s * 3f), 3, 9182);
            var rock = RookeryCliff.At(s, RookeryCliff.Back(s, c.y + low, (int)k) + 0.4f, At(s, 0f, 0f).y + low);
            RookeryParts.Pole(g, rock, At(s, past - 0.12f, -0.03f), 0.075f, (int)(s * 5f));
            RookeryParts.Pole(g, At(s, -0.3f, -0.06f), At(s, past + 0.22f, -0.05f), 0.07f, (int)(s * 7f));
            if (s + 1.75f < s1 && !Shut(s + 1.75f)) RookeryParts.Pole(g, At(s, past - 0.05f, -0.04f), At(s + 1.75f, past - 0.05f, -0.04f), 0.06f, (int)(s * 9f));
            rail.Add(At(s, past - 0.1f, 0.05f));
            if (rail.Count % 7 == 4)
            {
                RookeryParts.OilBowl(r, g, At(s, past - 0.1f, 1.18f), 0.08f, 0.95f);
                continue;
            }
            if (U((int)(s * 4f), 5, 9183) < 0.2f) RookeryBirds.Standing(g, At(s, past - 0.1f, 1.2f), 180f + 200f * (U((int)s, 5, 9184) - 0.5f), 0.8f, (int)s);
            else if (U((int)(s * 4f), 5, 9183) > 0.86f && rail.Count > 1) RookeryParts.Quilt(g, Vector3.Lerp(rail[^2], rail[^1], 0.1f) + Vector3.up * 1.06f, Vector3.Lerp(rail[^2], rail[^1], 0.9f) + Vector3.up * 1.05f, 0.95f, (int)(s * 2f));
        }
        if (rail.Count > 0 && !Shut(s1 + 0.5f)) rail.Add(At(s1 + 0.5f, past - 0.1f, 0.05f));
        if (rail.Count > 1) RookeryParts.Rail(g, rail, (int)s0);
        return (r, c, 0f);
    }

    static void Flags(List<(KitRecipe, Vector3, float)> all, RookPlan p)
    {
        foreach (var w in p.ways)
        {
            bool high = w.kind is RookWay.Gallery || w.name == "the hall's terrace", street = w.kind == RookWay.Street && !high;
            if (!high && !street && w.name != "the lift's landing" && w.name != RookeryLanding.GutName) continue;
            var at = new List<(Vector3 on, float half, float s)>();
            float walked = 0f;
            for (int i = 1; i < w.line.Length; i++)
            {
                float l = (w.line[i] - w.line[i - 1]).magnitude;
                int parts = Mathf.Max(1, Mathf.CeilToInt(l / 1.56f));
                for (int k = i == 1 ? 0 : 1; k <= parts; k++) at.Add((Vector3.Lerp(w.line[i - 1], w.line[i], k / (float)parts), Mathf.Lerp(w.halves[i - 1], w.halves[i], k / (float)parts) + (street ? 0.1f : 0.12f), walked + l * k / parts));
                walked += l;
            }
            const int across = 4, run = 12;
            for (int from = 0; from + 1 < at.Count; from += run)
            {
                int n = Mathf.Min(run, at.Count - 1 - from), first = from;
                var middle = at[from + n / 2].on;
                var r = Recipe("flags", from);
                var g = new Grown(r);
                Vector3 On(int i, int j)
                {
                    var (on, half, _) = at[first + j];
                    Vector3 way = Vector3.Scale(at[Mathf.Min(at.Count - 1, first + j + 1)].on - at[Mathf.Max(0, first + j - 1)].on, new Vector3(1f, 0f, 1f)).normalized, side = new(way.z, 0f, -way.x);
                    float x = Mathf.Clamp(2f * (i - 1f) / across - 1f, -1f, 1f) * (half + (i is 0 or across + 2 ? 0.04f : 0f)), jog = Mathf.Abs(x) > half * 0.9f ? 0.12f * (U(first + j, i, 9323) - 0.5f) : 0f;
                    var p = on + side * (x + jog);
                    float y = high ? on.y + 0.05f : RookeryLanding.Height(p.x, p.z) + 0.06f;
                    return new Vector3(p.x, i is 0 or across + 2 ? y - 0.14f : y, p.z) - middle;
                }
                g.painted = (i, j) => new Vector2(at[first + j].s / (RockPaint.FlagRows * RockPaint.FlagRun), Mathf.Clamp((0.5f + (i - 1f - across * 0.5f) / across * Mathf.Min(1f, at[first + j].half / 1.9f)), 0.01f, 0.99f));
                g.Sheet(across + 2, n, On, (_, _) => CityLooks.Flagstones, false, false);
                all.Add((r, middle, 0f));
            }
        }
    }

    static void Boats(List<(KitRecipe, Vector3, float)> all, RookPlan p)
    {
        int n = 0;
        foreach (var (at, heading, over) in p.boats)
        {
            float ground = RookeryLanding.Height(at.x, at.y);
            all.Add((Boat(n, over), new Vector3(at.x, over ? ground : Mathf.Max(ground - 0.05f, -0.22f), at.y), heading));
            n++;
        }
    }

    static KitRecipe Boat(int n, bool over)
    {
        var r = Recipe("an egg boat", n);
        float length = 5.2f + 1.6f * U(n, 1, 9191), beam = 1.6f + 0.35f * U(n, 2, 9191), deep = 0.72f;
        var g = new Grown(r) { turn = over ? Quaternion.Euler(0f, 0f, 172f) : Quaternion.identity, at = over ? new Vector3(0f, deep + 0.12f, 0f) : Vector3.zero };
        const int along = 14, strakes = 5;
        Vector3 P(int i, int j, float inBy)
        {
            float t = i / (float)along, u = 2f * t - 1f, v = j / (float)strakes, half = beam * 0.5f * Mathf.Pow(Mathf.Max(0f, 1f - Mathf.Pow(Mathf.Abs(u), 2.4f)), 0.75f) * Mathf.Pow(v, 0.55f), up = Mathf.Lerp(0.02f + 0.3f * Mathf.Pow(Mathf.Abs(u), 3f), deep + 0.62f * Mathf.Pow(Mathf.Abs(u), 2.6f), v);
            return new Vector3(Mathf.Max(0f, half - inBy), up + inBy * 0.6f, u * length * 0.5f * (0.9f + 0.1f * v));
        }
        foreach (float s in new[] { -1f, 1f })
            for (int i = 0; i < along; i++)
                for (int j = 0; j < strakes; j++)
                {
                    Vector3 M(Vector3 q) => new(q.x * s, q.y, q.z);
                    float lap = 0.025f;
                    Vector3 a = M(P(i, j, 0f)), b = M(P(i + 1, j, 0f)), c = M(P(i + 1, j + 1, lap)), d = M(P(i, j + 1, lap));
                    string look = j == strakes - 1 ? n % 3 == 0 ? Yolk : White : j == strakes - 2 ? CityLooks.OldPlank : CityLooks.Tarred;
                    if (s > 0f) (b, d) = (d, b);
                    g.Facet(a, c, b, look);
                    g.Facet(a, d, c, look);
                    g.Facet(a, b, c, CityLooks.OldPlank);
                    g.Facet(a, c, d, CityLooks.OldPlank);
                }
        foreach (float s in new[] { -1f, 1f })
        {
            var rim = Enumerable.Range(0, along + 1).Select(i => { var q = P(i, strakes, 0f); return new Vector3(q.x * s, q.y, q.z); }).ToArray();
            g.Tube(rim, _ => 0.035f, 5, (_, _) => Scrub);
            var stem = new[] { new Vector3(0f, 0.1f, s * length * 0.43f), new Vector3(0f, deep * 0.7f, s * length * 0.49f), new Vector3(0f, deep + 0.95f, s * length * 0.505f) };
            g.Tube(stem, _ => 0.055f, 6, (_, j) => j > 1 ? White : CityLooks.Tarred);
        }
        for (int k = 0; k < 3; k++)
        {
            float z = (k - 1) * length * 0.2f, half = P(Mathf.RoundToInt((z / length + 0.5f) * along), 4, 0f).x;
            g.Tube(new[] { new Vector3(-half, deep * 0.72f, z), new Vector3(half, deep * 0.72f, z) }, _ => 0.07f, 5, (_, _) => CityLooks.WornPlank);
        }
        if (over) return r;
        foreach (float s in new[] { -1f, 1f }) RookeryParts.Pole(g, new Vector3(0.25f * s, deep * 0.85f, -length * 0.36f), new Vector3(0.32f * s, deep * 0.9f, length * 0.28f), 0.035f, n + (int)s, CityLooks.WornPlank);
        for (int k = 0; k < 2 + n % 3; k++) RookeryParts.Basket(g, new Vector3(0.3f * (k % 2 == 0 ? 1f : -1f), 0.18f, -length * 0.12f + 0.55f * k), 0.5f, n + k, k % 2 == 0 ? RookeryParts.Egg : null);
        if (n % 2 == 0)
        {
            var foot = new Vector3(0f, 0.1f, length * 0.12f);
            RookeryParts.Pole(g, foot, foot + new Vector3(0f, 4.1f, -0.15f), 0.06f, n);
            Vector3 a = foot + new Vector3(0.12f, 1.2f, 0.9f), b = foot + new Vector3(0.1f, 3.8f, -0.55f);
            g.Tube(new[] { a, Vector3.Lerp(a, b, 0.3f), Vector3.Lerp(a, b, 0.7f), b }, t => 0.05f + 0.11f * Mathf.Sin(Mathf.PI * t), 7, (_, j) => j % 2 == 0 ? CityLooks.SailLook : CityLooks.Linen);
            foreach (float z in new[] { -length * 0.48f, length * 0.48f }) RookeryParts.Line(g, foot + new Vector3(0f, 3.95f, -0.12f), new Vector3(0f, deep + 0.75f, z), 0.02f, 0.012f, 1);
        }
        return r;
    }

    static void Lamps(List<(KitRecipe, Vector3, float)> all, RookPlan p)
    {
        foreach (var (name, each, side) in new[] { (RookeryLanding.StreetName, 8.5f, 1f), ("Stairfoot", 7f, -1f), ("the inn's way", 9f, 1f), ("the hall's terrace", 9f, -1f), ("the beach path", 15f, 1f) })
        {
            var w = p.Way(name);
            float gone = each * 0.45f;
            for (int i = 1; i < w.line.Length; i++)
            {
                Vector3 a = w.line[i - 1], b = w.line[i];
                float l = (b - a).magnitude;
                for (; gone < l; gone += each)
                {
                    var way = (b - a).normalized;
                    var at = Vector3.Lerp(a, b, gone / l) + new Vector3(-way.z, 0f, way.x) * (side * (w.halves[i] + 0.55f));
                    if (p.Off(at) < 0.25f || p.OffWalls(at) < 0.4f) continue;
                    if (at.y < 5f) at.y = RookeryLanding.Height(at.x, at.z);
                    var r = Recipe(Lamp, i);
                    var g = new Grown(r);
                    RookeryParts.Boulder(g, new Vector3(0f, 0.1f, 0f), new Vector3(0.75f, 0.5f, 0.75f), i, Black);
                    RookeryParts.OilBowl(r, g, Vector3.zero, 1.75f, 1.35f);
                    all.Add((r, at, 0f));
                }
                gone -= l;
            }
        }
    }

    static void Gut(List<(KitRecipe, Vector3, float)> all, RookPlan p)
    {
        var w = p.Way(RookeryLanding.GutName);
        var c = w.line[w.line.Length / 2];
        var r = Recipe("lines over the Gut", 81);
        var g = new Grown(r) { at = -c };
        for (int i = 2; i < w.line.Length - 1; i++)
        {
            var q = w.line[i];
            float s = RookeryCliff.AlongAt(q.x);
            var in_ = new Vector3(RookeryCliff.Into(s).x, 0f, RookeryCliff.Into(s).y);
            float high = q.y + 2.95f + 0.7f * U(i, 1, 9201);
            Vector3 a = q + in_ * 1.75f, b = q - in_ * (1.9f + 0.5f * U(i, 2, 9201));
            a.y = high + 0.5f;
            b.y = high;
            RookeryParts.Pole(g, a, b, 0.05f, i);
            for (int k = 0; k < 5; k++)
            {
                float t = 0.22f + 0.14f * k;
                var h = Vector3.Lerp(a, b, t) - Vector3.up * 0.06f;
                if (i % 3 == 0) RookeryBirds.Hung(g, h, 60f * k, 0.8f);
                else if (i % 3 == 1 && k % 2 == 0) RookeryParts.Hung(g, h, Vector3.Lerp(a, b, t + 0.2f) - Vector3.up * 0.06f, 0.75f, k == 2 ? CityLooks.Madder : CityLooks.Linen, i + k);
                else if (i % 3 == 2) for (int m = 0; m < 2; m++) RookeryLandingKit.Fish(g, h - new Vector3(0f, 0.22f, 0f), 0.45f, 0f, k, true);
            }
        }
        all.Add((r, c, 0f));
    }

    delegate void Thing(KitRecipe r, Grown g, int seed);

    static void Yards(List<(KitRecipe, Vector3, float)> all, RookPlan p)
    {
        void Put(Thing thing, Vector3 at, float turn, float room, int seed)
        {
            if (p.Off(at) < room * 0.8f || p.OffWalls(at) < room * 0.75f) return;
            foreach (var b in p.buildings) if (Vector3.Distance(at, RookeryLanding.DoorOf(b)) < 1f + room * 0.5f) return;
            foreach (var (o, corner, _) in all) if (o.type == YardThing && Vector3.Distance(corner, at) < room + 0.35f) return;
            var r = Recipe(YardThing, seed);
            thing(r, new Grown(r), seed);
            all.Add((r, at, turn));
        }
        Thing[] home = { Cleit, BasketsOf, Birds, Coils, BasketsOf, Sacks, Coils }, shore = { NetFrame, Birds, Boulders, Coils, NetFrame, Sacks, BasketsOf }, rock = { Boulders, Birds, Boulders, Sacks, Boulders, BasketsOf, Cleit }, high = { Feathers, Cleit, BasketsOf, Seat, Feathers, Birds };
        foreach (var k in new[] { CliffLedge.LowGallery, CliffLedge.HighGallery })
            for (float s = RookeryCliff.AlongAt(196f); s < RookeryCliff.AlongAt(354f); s += 1.15f)
            {
                int n = Mathf.RoundToInt(s * 7f) + (int)k * 1000;
                if (OnRib(s)) continue;
                float wide = RookeryCliff.Wide(k, s);
                var into = RookeryCliff.Into(s);
                float turn = Mathf.Atan2(into.x, into.y) * Mathf.Rad2Deg;
                foreach (float o in new[] { 0.5f, 0.75f, wide - 1.1f, wide - 2.6f })
                    if (o > 0.3f && U(n, (int)(o * 10f), 9211) < 0.6f && !KeptAt(k, s)) Put((k == CliffLedge.HighGallery ? high : home)[(int)(6f * U(n, 3, 9212))], RookeryCliff.On(k, s, o), turn, 0.62f, n);
            }
        Thing[] deck = { BasketsOf, BasketsOf, Sacks, Coils, BasketsOf, Birds };
        for (float s = RookeryCliff.AlongAt(RookeryLanding.MarketFrom + 1f); s < RookeryCliff.AlongAt(RookeryLanding.MarketTo - 1f); s += 0.7f)
            foreach (float o in new[] { 1.45f, 5.6f, RookeryLanding.MarketOut - 0.75f })
            {
                int n = Mathf.RoundToInt(s * 9f + o * 100f);
                var at = Beside(s, o, RookeryLanding.MarketDeck);
                if (U(n, 1, 9215) < 0.7f && !p.stalls.Exists(q => Vector3.Distance(q.at, at) < 1.6f)) Put(deck[(int)(6f * U(n, 2, 9215))], at, 180f * U(n, 3, 9215), 0.5f, n);
            }
        for (int i = 0; i < 60; i++)
            for (int j = 0; j < 26; j++)
            {
                int n = i * 31 + j;
                float x = 192f + 2.35f * (i + 0.8f * U(n, 1, 9213)), z = 298f + 2.2f * (j + 0.8f * U(n, 2, 9213)), y = RookeryLanding.Height(x, z), cluster = SettlementSums.Noise(x / 7f, z / 7f, 9214);
                if (y < 1.15f || y > 4.4f || cluster < (x < 250f ? 0.12f : z > 317f ? 0.1f : 0.3f) || p.Off(new Vector3(x, y, z)) < 1.6f && x > 262f || Kept(x, z) || z > RookeryCliff.At(RookeryCliff.AlongAt(x), RookeryCliff.Back(RookeryCliff.AlongAt(x), y, 0), 0f).z - 1.2f) continue;
                if (x > RookeryLanding.MarketFrom - 1f && x < RookeryLanding.MarketTo + 2f && z > 339f) continue;
                Put((x < 250f ? shore : rock)[(int)(7f * U(n, 3, 9213))], new Vector3(x, y, z), 360f * U(n, 4, 9213), 1.15f, n);
            }
    }

    static void Cleit(KitRecipe r, Grown g, int seed)
    {
        float half = 0.62f, deep = 0.5f;
        r.Begin(KitPart.Wall, Black);
        for (int row = 0; row < 5; row++)
            for (int k = 0; k < 10; k++)
            {
                float a = 2f * Mathf.PI * (k + 0.5f * (row % 2)) / 10f;
                if (row < 4 && Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, -90f)) < 20f) continue;
                var out_ = new Vector3(Mathf.Cos(a) * (half - 0.03f * row), 0.13f + 0.25f * row, Mathf.Sin(a) * (deep - 0.03f * row));
                r.Add(SolidShape.Box, U(seed + row, k, 9221) < 0.5f ? Black : Deep, out_, new Vector3(0.33f, 0.21f, 0.24f), Quaternion.Euler(0f, 90f - a * Mathf.Rad2Deg, 5f * (U(seed + row, k, 9222) - 0.5f)));
            }
        r.Box(CityLooks.Soot, new Vector3(-0.42f, 0f, -0.3f), new Vector3(0.42f, 1.2f, 0.34f));
        Hump(g, new Vector3(0f, 1.28f, 0f), 0.86f, 0.74f, 0.55f, seed);
    }

    static void Hump(Grown g, Vector3 at, float x, float z, float high, int seed)
    {
        const int sides = 12, rows = 3;
        Vector3 P(int i, int j)
        {
            float a = 2f * Mathf.PI * (i % sides) / sides, v = j / (float)rows, d = 0.93f + 0.14f * U(seed + i % sides, j, 9223);
            return at + new Vector3(Mathf.Cos(a) * x * d * Mathf.Cos(v * 1.5f), high * Mathf.Sin(v * 1.5708f), Mathf.Sin(a) * z * d * Mathf.Cos(v * 1.5f));
        }
        for (int i = 0; i < sides; i++)
        {
            for (int j = 0; j < rows; j++)
            {
                string look = U(seed + i, j, 9224) < 0.5f ? Straw : RookeryParts.Turf;
                g.Facet(P(i, j), P(i, j + 1), P(i + 1, j + 1), look);
                g.Facet(P(i, j), P(i + 1, j + 1), P(i + 1, j), look);
            }
            RookeryParts.Tuft(g, P(i, 0) + Vector3.up * 0.05f, new Vector3(0f, -0.26f, 0f), 0.1f, Straw);
        }
    }

    static void BasketsOf(KitRecipe r, Grown g, int seed)
    {
        for (int k = 0; k < 2 + seed % 3; k++) RookeryParts.Basket(g, new Vector3(0.55f * Mathf.Cos(2.2f * k + seed), 0f, 0.42f * Mathf.Sin(2.2f * k + seed)) * (k == 0 ? 0f : 1f), 0.46f + 0.18f * U(seed, k, 9231), seed + k, U(seed, k, 9232) < 0.6f ? RookeryParts.Egg : U(seed, k, 9232) < 0.8f ? RookeryParts.Feather : null);
    }

    static void Birds(KitRecipe r, Grown g, int seed)
    {
        foreach (float x in new[] { -0.85f, 0.85f })
        {
            RookeryParts.Pole(g, new Vector3(x - 0.02f, 0f, -0.28f), new Vector3(x, 1.9f, 0.04f), 0.045f, seed);
            RookeryParts.Pole(g, new Vector3(x + 0.02f, 0f, 0.28f), new Vector3(x, 1.9f, -0.04f), 0.045f, seed + 1);
        }
        RookeryParts.Pole(g, new Vector3(-1.05f, 1.82f, 0f), new Vector3(1.05f, 1.84f, 0f), 0.04f, seed + 2);
        for (int k = 0; k < 6; k++)
            if (seed % 4 == 0) RookeryLandingKit.Fish(g, new Vector3(-0.7f + 0.28f * k, 1.56f, 0f), 0.52f, 0f, k, true);
            else RookeryBirds.Hung(g, new Vector3(-0.7f + 0.28f * k, 1.8f, 0f), 50f * k, 0.95f);
    }

    static void Cistern(KitRecipe r, Grown g, int seed)
    {
        r.Begin(KitPart.Wall, Black);
        foreach (var (x, z, w, d) in new[] { (0f, -0.45f, 1.2f, 0.2f), (0f, 0.45f, 1.2f, 0.2f), (-0.5f, 0f, 0.2f, 0.75f), (0.5f, 0f, 0.2f, 0.75f) })
            for (int row = 0; row < 3; row++) r.Add(SolidShape.Box, (row + seed) % 2 == 0 ? Black : Deep, new Vector3(x, 0.12f + 0.24f * row, z), new Vector3(w - 0.05f * (row % 2), 0.23f, d), Quaternion.identity);
        r.Box(CityLooks.Slate, new Vector3(-0.42f, 0.5f, -0.36f), new Vector3(0.42f, 0.56f, 0.36f));
        RookeryParts.Pole(g, new Vector3(-0.35f, 0.58f, 0f), new Vector3(0.9f, 1.05f, 0.2f), 0.03f, seed);
    }

    static void Sacks(KitRecipe r, Grown g, int seed)
    {
        for (int k = 0; k < 4; k++) RookeryParts.Sack(g, new Vector3(0.5f * (k % 3) - 0.5f, k == 3 ? 0.6f : 0f, 0.25f * (k % 2)), 0.6f, seed + k, k % 2 == 0 ? CityLooks.Cloth : CityLooks.Cob);
        Hump0(g, new Vector3(0.1f, 0f, -0.55f), seed);
    }

    static void Hump0(Grown g, Vector3 at, int seed)
    {
        const int sides = 9;
        for (int i = 0; i < sides; i++)
        {
            float a = 2f * Mathf.PI * i / sides, b = 2f * Mathf.PI * (i + 1) / sides;
            g.Facet(at + new Vector3(0.55f * Mathf.Cos(a), 0f, 0.4f * Mathf.Sin(a)), at + Vector3.up * 0.42f, at + new Vector3(0.55f * Mathf.Cos(b), 0f, 0.4f * Mathf.Sin(b)), White);
        }
        RookeryParts.Pole(g, at + new Vector3(0.1f, 0.2f, 0f), at + new Vector3(0.55f, 1.35f, 0.25f), 0.03f, seed);
    }

    static void Coils(KitRecipe r, Grown g, int seed)
    {
        Coil(g, Vector3.zero, 0.34f + 0.1f * U(seed, 1, 9241));
        Coil(g, new Vector3(0.72f, 0f, 0.2f), 0.26f);
    }

    static void Feathers(KitRecipe r, Grown g, int seed)
    {
        foreach (float x in new[] { -0.8f, 0.8f }) RookeryParts.Pole(g, new Vector3(x, 0f, 0f), new Vector3(x * 0.96f, 1.75f, -0.25f), 0.045f, seed + (int)x);
        foreach (float y in new[] { 0.55f, 1.65f }) RookeryParts.Pole(g, new Vector3(-0.95f, y, -0.12f * y), new Vector3(0.95f, y, -0.12f * y), 0.035f, seed + (int)(y * 5f));
        for (int i = 0; i < 9; i++)
            for (int j = 0; j < 4; j++) RookeryParts.Tuft(g, new Vector3(-0.72f + 0.18f * i, 1.6f - 0.27f * j, -0.17f + 0.02f * j), new Vector3(0.05f * (U(seed + i, j, 9251) - 0.5f), -0.26f, 0.03f), 0.07f, U(seed + i, j, 9252) < 0.85f ? RookeryParts.Feather : Yolk);
    }

    static void Seat(KitRecipe r, Grown g, int seed)
    {
        r.Begin(KitPart.Plank, Black);
        r.Box(Black, new Vector3(-0.75f, 0f, -0.15f), new Vector3(-0.4f, 0.36f, 0.25f));
        r.Box(Black, new Vector3(0.4f, 0f, -0.15f), new Vector3(0.75f, 0.36f, 0.25f));
        r.Box(Deep, new Vector3(-0.95f, 0.36f, -0.24f), new Vector3(0.95f, 0.5f, 0.32f));
        r.Box(Straw, new Vector3(-0.6f, 0.5f, -0.18f), new Vector3(0.1f, 0.58f, 0.26f));
    }

    static void NetFrame(KitRecipe r, Grown g, int seed)
    {
        foreach (float x in new[] { -1.5f, 0f, 1.5f })
        {
            RookeryParts.Pole(g, new Vector3(x, -0.2f, -0.3f), new Vector3(x, 1.75f, 0.05f), 0.05f, seed + (int)x);
            RookeryParts.Pole(g, new Vector3(x, -0.2f, 0.35f), new Vector3(x, 1.75f, -0.05f), 0.05f, seed + (int)x + 3);
        }
        RookeryParts.Pole(g, new Vector3(-1.75f, 1.7f, 0f), new Vector3(1.75f, 1.7f, 0f), 0.05f, seed + 9);
        Vector3 P(float u, float v) => new(-1.6f + 3.2f * u, 1.72f - v * (1.15f + 0.22f * Mathf.Sin(9f * u + seed)), 0.1f + 0.3f * v + 0.06f * Mathf.Sin(12f * u));
        for (int i = 0; i <= 14; i++) g.Tube(new[] { P(i / 14f, 0f), P(Mathf.Clamp01(i / 14f + 0.03f), 0.5f), P(i / 14f, 1f) }, _ => 0.011f, 3, (_, _) => CityLooks.Net, null, false);
        for (int j = 0; j <= 7; j++) g.Tube(Enumerable.Range(0, 9).Select(i => P(i / 8f, j / 7f)).ToArray(), _ => 0.011f, 3, (_, _) => CityLooks.Net, null, false);
        for (int k = 0; k < 5; k++) RookeryParts.Boulder(g, P(0.1f + 0.2f * k, 1f), Vector3.one * 0.14f, k, Scrub);
    }

    static void Boulders(KitRecipe r, Grown g, int seed)
    {
        for (int k = 0; k < 4; k++)
        {
            float size = 0.4f + 0.75f * U(seed, k, 9261);
            RookeryParts.Boulder(g, new Vector3(0.7f * Mathf.Cos(2f * k + seed), size * 0.2f, 0.6f * Mathf.Sin(2f * k + seed)) * (k == 0 ? 0f : 1f), new Vector3(size * 1.25f, size * 0.8f, size), seed + k, k % 2 == 0 ? Black : Deep);
            if (k == 0) RookeryBirds.Standing(g, new Vector3(0f, size * 0.36f, 0f), 180f + 60f * k, 0.85f, seed);
        }
    }

    static void Weighing(List<(KitRecipe, Vector3, float)> all, RookPlan p)
    {
        var c = new Vector3(RookeryLanding.Weigh.x, RookeryLanding.Height(RookeryLanding.Weigh.x, RookeryLanding.Weigh.y), RookeryLanding.Weigh.y);
        var r = Recipe("the weighing beam", 95);
        var g = new Grown(r);
        for (int ring = 0; ring < 5; ring++)
        {
            int n = 4 + 6 * ring;
            for (int k = 0; k < n; k++)
            {
                float a = 2f * Mathf.PI * (k + 0.5f * (ring % 2)) / n, out_ = 0.95f * ring + 0.1f;
                r.Begin(KitPart.Footing, Black);
                var at = new Vector3(Mathf.Cos(a) * out_, 0f, Mathf.Sin(a) * out_);
                r.Add(SolidShape.Box, ring == 4 ? White : U(k, ring, 9331) < 0.5f ? Deep : Black, at + Vector3.up * (RookeryLanding.Height(c.x + at.x, c.z + at.z) - c.y + 0.03f), new Vector3(2f * Mathf.PI * Mathf.Max(0.55f, out_) / n - 0.04f, 0.14f, 0.9f), Quaternion.Euler(0f, 90f - a * Mathf.Rad2Deg, 0f));
            }
        }
        foreach (float s in new[] { -1f, 1f })
        {
            RookeryParts.Pole(g, new Vector3(0f, 0f, s * 0.95f), new Vector3(0f, 4.4f, s * 0.12f), 0.13f, (int)s);
            RookeryParts.Pole(g, new Vector3(s * 0.8f, 0f, 0f), new Vector3(s * 0.05f, 4.1f, 0f), 0.1f, 5 + (int)s);
        }
        var pivot = new Vector3(0f, 4.15f, 0f);
        Vector3 left = pivot + new Vector3(-2.6f, 0.38f, 0f), right = pivot + new Vector3(2.6f, -0.38f, 0f);
        RookeryParts.Pole(g, left, right, 0.12f, 9);
        g.Tube(new[] { pivot - Vector3.forward * 0.3f, pivot + Vector3.forward * 0.3f }, _ => 0.2f, 10, (_, _) => Yolk);
        foreach (var (end, drop, full) in new[] { (left, 2.55f, false), (right, 2.6f, true) })
        {
            var pan = end - Vector3.up * drop;
            for (int k = 0; k < 4; k++)
            {
                float a = Mathf.PI * (0.25f + 0.5f * k);
                RookeryParts.Line(g, end, pan + new Vector3(0.72f * Mathf.Cos(a), 0f, 0.72f * Mathf.Sin(a)), 0f, 0.025f, 1);
            }
            g.Tube(new[] { pan - Vector3.up * 0.1f, pan, pan + Vector3.up * 0.16f }, t => 0.6f + 0.25f * t, 12, (_, _) => Scrub);
            if (full) for (int k = 0; k < 4; k++) RookeryParts.Sack(g, pan + new Vector3(0.32f * Mathf.Cos(1.6f * k), 0.08f, 0.32f * Mathf.Sin(1.6f * k)), 0.55f, k);
            else for (int k = 0; k < 3; k++) RookeryParts.Boulder(g, pan + new Vector3(0.3f * Mathf.Cos(2.1f * k), 0.28f, 0.3f * Mathf.Sin(2.1f * k)), Vector3.one * 0.5f, k, Black);
        }
        for (int k = 0; k < 17; k++) RookeryParts.Sack(g, new Vector3(2.2f + 0.66f * (k % 5), k > 9 ? 0.6f : 0f, 2.4f + 0.6f * (k / 5 % 2)), 0.68f, k, k % 3 == 0 ? CityLooks.Cob : CityLooks.Cloth);
        Hump0(g, new Vector3(-2.7f, 0f, 2.3f), 3);
        Hump0(g, new Vector3(-3.3f, 0f, 2.7f), 4);
        for (int k = 0; k < 3; k++) RookeryBirds.Standing(g, Vector3.Lerp(left, right, 0.12f + 0.3f * k) + Vector3.up * 0.1f, 200f + 50f * k, 0.9f, k);
        all.Add((r, c, 24f));
    }

    static void Columns(List<(KitRecipe, Vector3, float)> all, RookPlan p)
    {
        for (int i = 0; i < 46; i++)
            for (int j = 0; j < 18; j++)
            {
                int n = i * 41 + j;
                float x = 250f + 3f * (i + 0.7f * U(n, 1, 9341)), z = 287f + 3.2f * (j + 0.7f * U(n, 2, 9341)), y = RookeryLanding.Height(x, z), shore = 1f - Mathf.Clamp01((y - 1.3f) / 1.1f);
                var at = new Vector3(x, y, z);
                if (y < -1.6f || y > 4.2f || SettlementSums.Noise(x / 9f, z / 9f, 9342) + 0.42f * shore < 0.44f || y > 0.5f && (p.Off(at) < 1.7f || p.OffWalls(at) < 1.8f) || Mathf.Abs(x - RookeryLanding.QuayX) < 9f || Kept(x, z)) continue;
                if (x < RookeryLanding.MarketTo + 3f && z > 341f) continue;
                var r = Recipe(YardThing, 7000 + n);
                r.Begin(KitPart.Post, Black);
                int count = 5 + (int)(9f * U(n, 3, 9341));
                float tall = Mathf.Lerp(0.25f, 1.5f, U(n, 4, 9341) * U(n, 5, 9341)) + 0.35f * shore + Mathf.Max(0f, 0.3f - y);
                for (int k = 0; k < count; k++)
                {
                    int ring = k == 0 ? 0 : k < 7 ? 1 : 2;
                    float a = Mathf.PI / 3f * k + (ring == 2 ? 0.52f : 0f), out_ = 0.74f * ring, high = tall * (1.15f - 0.3f * ring) * (0.65f + 0.6f * U(n, k, 9343));
                    if (high < 0.1f) continue;
                    var q = new Vector3(out_ * Mathf.Cos(a), 0f, out_ * Mathf.Sin(a));
                    r.Add(SolidShape.Round, U(n, k, 9344) < 0.55f ? Black : U(n, k, 9344) < 0.9f ? Deep : RookeryParts.Streak, q + Vector3.up * (high * 0.5f - 0.4f), new Vector3(0.8f, high + 0.8f, 0.8f), Quaternion.Euler(0f, 22f, 0f));
                    if (U(n, k, 9345) < 0.1f) RookeryBirds.Standing(new Grown(r), q + Vector3.up * high, 180f + 100f * (U(n, k, 9346) - 0.5f), 0.85f, k);
                }
                all.Add((r, at, 0f));
            }
    }

    static bool Kept(float x, float z)
    {
        float Off(Vector2 q) => Vector2.Distance(new Vector2(x, z), q);
        return Off(RookeryLanding.Weigh) < 6.6f || Off(RookeryLanding.Basin) < 4.4f || Off(RookeryLanding.Green) < 7f || Off(RookeryLanding.Evening) < 4.2f || Off(RookeryLanding.Slip) < 6f;
    }

    static bool KeptAt(CliffLedge k, float s)
    {
        foreach (var (ledge, x) in RookeryLanding.Cisterns) if (ledge == k && Mathf.Abs(RookeryCliff.AlongAt(x) - s) < 1.7f) return true;
        return RookeryLanding.HighGreen.ledge == k && Mathf.Abs(RookeryCliff.AlongAt(RookeryLanding.HighGreen.x) - s) < 4.2f;
    }

    static Vector3 Ground(Vector2 q) => new(q.x, RookeryLanding.Height(q.x, q.y), q.y);

    static void Water(List<(KitRecipe, Vector3, float)> all)
    {
        var c = Ground(RookeryLanding.Basin);
        var r = Recipe("the rain basin", 96);
        var g = new Grown(r);
        r.Begin(KitPart.Wall, Black);
        for (int row = 0; row < 3; row++)
            for (int k = 0; k < 16; k++)
            {
                float a = 2f * Mathf.PI * (k + 0.5f * (row % 2)) / 16f;
                r.Add(SolidShape.Box, row == 2 ? U(k, row, 9351) < 0.7f ? White : RookeryParts.Streak : U(k, row, 9351) < 0.5f ? Black : Deep, new Vector3(1.75f * Mathf.Cos(a), 0.12f + 0.27f * row, 1.75f * Mathf.Sin(a)), new Vector3(0.7f, 0.27f, row == 2 ? 0.5f : 0.4f), Quaternion.Euler(0f, 90f - a * Mathf.Rad2Deg, 0f));
            }
        g.Tube(new[] { new Vector3(0f, 0.3f, 0f), new Vector3(0f, 0.56f, 0f) }, _ => 1.62f, 20, (_, _) => CityLooks.Slate);
        float s = RookeryCliff.AlongAt(RookeryLanding.Basin.x + 2f);
        var rock = Beside(s, -0.2f, 7.4f) - c;
        var spout = new Vector3(0.35f, 1.75f, 0.9f);
        for (int k = 0; k < 6; k++)
        {
            Vector3 a = Vector3.Lerp(rock, spout, k / 6f), b = Vector3.Lerp(rock, spout, (k + 1.12f) / 6f);
            if (k == 5) b = spout;
            var way = (b - a).normalized;
            r.Add(SolidShape.Box, CityLooks.OldPlank, (a + b) * 0.5f, new Vector3(0.3f, 0.05f, (b - a).magnitude), Quaternion.LookRotation(way, Vector3.up));
            foreach (float e in new[] { -0.15f, 0.15f }) r.Add(SolidShape.Box, Scrub, (a + b) * 0.5f + Vector3.right * e + Vector3.up * 0.08f, new Vector3(0.05f, 0.18f, (b - a).magnitude), Quaternion.LookRotation(way, Vector3.up));
            if (k is 2 or 4) foreach (float e in new[] { -0.5f, 0.5f }) RookeryParts.Pole(g, new Vector3(b.x + e, 0f, b.z), b + Vector3.up * 0.1f, 0.06f, k);
        }
        g.Tube(new[] { spout, spout + new Vector3(-0.05f, -0.4f, -0.22f), spout + new Vector3(-0.08f, -1.2f, -0.32f) }, t => 0.06f - 0.02f * t, 6, (_, _) => RookeryParts.Feather);
        foreach (float x in new[] { -2.9f, 2.7f })
        {
            r.Box(Black, new Vector3(x - 0.55f, 0f, -0.9f), new Vector3(x + 0.55f, 0.42f, 0.5f));
            RookeryParts.Basket(g, new Vector3(x, 0.42f, 0.1f), 0.42f, 5, null);
        }
        foreach (float x in new[] { -2.6f, 1.4f }) RookeryParts.Pole(g, new Vector3(x, 0f, -2.6f), new Vector3(x, 2.1f, -2.6f), 0.05f, (int)x);
        RookeryParts.Line(g, new Vector3(-2.6f, 2.05f, -2.6f), new Vector3(1.4f, 2.05f, -2.6f), 0.08f, 0.018f);
        for (int k = 0; k < 4; k++) RookeryParts.Hung(g, new Vector3(-2.3f + 0.92f * k, 1.98f, -2.6f), new Vector3(-1.6f + 0.92f * k, 1.97f, -2.6f), 0.7f + 0.2f * (k % 2), k == 1 ? CityLooks.Madder : k == 3 ? Yolk : CityLooks.Linen, k);
        all.Add((r, c, 0f));
        foreach (var (ledge, x) in RookeryLanding.Cisterns)
        {
            float at = RookeryCliff.AlongAt(x);
            var into = RookeryCliff.Into(at);
            var small = Recipe("a drip cistern", (int)x);
            var h = new Grown(small);
            Cistern(small, h, (int)x);
            RookeryParts.Pole(h, new Vector3(0.1f, 3.1f, RookeryCliff.Wide(ledge, at) - 0.5f), new Vector3(0f, 1.3f, 0.2f), 0.07f, (int)x);
            foreach (float e in new[] { -0.45f, 0.45f }) RookeryParts.Pole(h, new Vector3(e, 0f, 0.45f), new Vector3(e * 0.15f, 1.45f, 0.4f), 0.04f, (int)x);
            h.Tube(new[] { new Vector3(0f, 1.25f, 0.18f), new Vector3(0f, 0.56f, 0.12f) }, _ => 0.03f, 5, (_, _) => RookeryParts.Feather);
            all.Add((small, RookeryCliff.On(ledge, at, RookeryCliff.Wide(ledge, at) - 0.5f), Mathf.Atan2(into.x, into.y) * Mathf.Rad2Deg));
        }
    }

    static void PlayFrame(KitRecipe r, Grown g, float high, float wide, int seed)
    {
        foreach (float x in new[] { -wide, wide })
            foreach (float z in new[] { -0.7f, 0.7f }) RookeryParts.Pole(g, new Vector3(x * 1.1f, -0.1f, z), new Vector3(x, high, z * 0.1f), 0.075f, seed + (int)(x * 3f + z));
        RookeryParts.Pole(g, new Vector3(-wide - 0.3f, high - 0.08f, 0f), new Vector3(wide + 0.3f, high - 0.08f, 0f), 0.08f, seed);
        int n = Mathf.RoundToInt(wide * 2f / 0.7f);
        for (int k = 1; k < n; k++)
        {
            float x = Mathf.Lerp(-wide, wide, k / (float)n);
            RookeryParts.Line(g, new Vector3(x, high - 0.1f, 0f), new Vector3(x + 0.05f, 0.35f, 0f), 0f, 0.03f, 1);
            if (k % 3 == 0) g.Tube(new[] { new Vector3(x - 0.3f, 0.6f, 0f), new Vector3(x + 0.35f, 0.6f, 0f) }, _ => 0.05f, 6, (_, _) => Yolk);
            else for (float y = 0.4f; y < high - 0.4f; y += 0.42f) g.Tube(new[] { new Vector3(x + 0.03f, y - 0.06f, 0f), new Vector3(x + 0.03f, y + 0.06f, 0f) }, _ => 0.065f, 6, (_, _) => k % 2 == 0 ? CityLooks.Rope : Straw);
        }
    }

    static void Greens(List<(KitRecipe, Vector3, float)> all)
    {
        var c = Ground(RookeryLanding.Green);
        var r = Recipe("the rope green", 97);
        var g = new Grown(r);
        PlayFrame(r, g, 3.1f, 2.2f, 5);
        r.Begin(KitPart.Post, Black);
        for (int k = 0; k < 9; k++)
        {
            float a = 0.42f * k + 2.9f, high = 0.16f + 0.13f * (k % 4);
            r.Add(SolidShape.Round, k % 2 == 0 ? Black : Deep, new Vector3(4.1f * Mathf.Cos(a), high * 0.5f, 3.6f * Mathf.Sin(a)), new Vector3(0.6f, high, 0.6f), Quaternion.identity);
        }
        g.Tube(new[] { new Vector3(1.4f, 0.42f, 2.6f), new Vector3(3f, 0.46f, 3.1f), new Vector3(4.6f, 0.42f, 2.9f) }, _ => 0.13f, 8, (_, _) => CityLooks.WornPlank);
        foreach (var q in new[] { new Vector3(1.6f, 0.15f, 2.7f), new Vector3(4.4f, 0.15f, 2.9f) }) RookeryParts.Boulder(g, q, new Vector3(0.7f, 0.5f, 0.6f), 3, Black);
        Cleit(r, new Grown(r) { at = new Vector3(4.4f, 0f, -1.5f) }, 8);
        RookeryBirds.Standing(g, new Vector3(-4.3f, 0.75f, 1.9f), 140f, 2.1f, 3);
        r.Box(Black, new Vector3(-4.8f, 0f, 1.4f), new Vector3(-3.8f, 0.75f, 2.4f));
        foreach (float x in new[] { -3.4f, -1f })
        {
            r.Box(Black, new Vector3(x - 0.8f, 0f, 3.7f), new Vector3(x - 0.5f, 0.38f, 4.2f));
            r.Box(Black, new Vector3(x + 0.5f, 0f, 3.7f), new Vector3(x + 0.8f, 0.38f, 4.2f));
            r.Box(Deep, new Vector3(x - 0.95f, 0.38f, 3.65f), new Vector3(x + 0.95f, 0.5f, 4.25f));
        }
        all.Add((r, c, 0f));
        float s = RookeryCliff.AlongAt(RookeryLanding.HighGreen.x);
        var into = RookeryCliff.Into(s);
        var up = Recipe("the practice ledge", 98);
        var h = new Grown(up);
        PlayFrame(up, h, 2.3f, 1.35f, 9);
        for (int k = 0; k < 4; k++) up.Add(SolidShape.Round, k % 2 == 0 ? Black : Deep, new Vector3(-3.2f + 0.55f * k, 0.12f + 0.05f * k, 0.5f * (k % 2)), new Vector3(0.45f, 0.24f + 0.1f * k, 0.45f), Quaternion.identity);
        all.Add((up, RookeryCliff.On(RookeryLanding.HighGreen.ledge, s, 5.9f), Mathf.Atan2(into.x, into.y) * Mathf.Rad2Deg));
    }

    static void Evening(List<(KitRecipe, Vector3, float)> all)
    {
        var r = Recipe("the inn's fire", 99);
        var g = new Grown(r);
        for (int k = 0; k < 9; k++)
        {
            float a = 2f * Mathf.PI * k / 9f;
            RookeryParts.Boulder(g, new Vector3(0.62f * Mathf.Cos(a), 0.14f, 0.62f * Mathf.Sin(a)), new Vector3(0.45f, 0.36f, 0.4f), k, k % 2 == 0 ? Black : Deep);
            g.Tube(new[] { new Vector3(0.22f * Mathf.Cos(a), 0.05f, 0.22f * Mathf.Sin(a)), new Vector3(0.16f * Mathf.Cos(a + 0.4f), 0.45f, 0.16f * Mathf.Sin(a + 0.4f)), new Vector3(0.05f * Mathf.Cos(a), 0.75f + 0.2f * (k % 3), 0.05f * Mathf.Sin(a)) }, t => 0.13f * (1f - 0.92f * t), 5, (_, _) => k % 3 == 0 ? CityLooks.Ember : RookeryParts.Flame);
        }
        r.Glow(SolidShape.Dome, RookeryParts.Flame, new Vector3(0f, 0.9f, 0f), Vector3.one * 1.6f, Quaternion.identity);
        for (int k = 0; k < 4; k++)
        {
            float a = 0.9f + 1.35f * k;
            var turn = Quaternion.Euler(0f, 90f - a * Mathf.Rad2Deg, 0f);
            var at = new Vector3(2.1f * Mathf.Cos(a), 0f, 2.1f * Mathf.Sin(a));
            r.Add(SolidShape.Box, Deep, at + Vector3.up * 0.42f, new Vector3(1.9f, 0.13f, 0.55f), turn);
            foreach (float e in new[] { -0.65f, 0.65f }) r.Add(SolidShape.Box, Black, at + turn * new Vector3(e, 0.18f, 0f), new Vector3(0.32f, 0.36f, 0.45f), turn);
            if (k % 2 == 0) r.Add(SolidShape.Box, k == 0 ? Yolk : Straw, at + turn * new Vector3(0.3f, 0.51f, 0f), new Vector3(0.7f, 0.07f, 0.45f), turn);
        }
        for (int k = 0; k < 3; k++) g.Tube(new[] { new Vector3(-3f + 0.7f * k, 0f, 2.6f), new Vector3(-3f + 0.7f * k, 0.4f, 2.6f), new Vector3(-3f + 0.7f * k, 0.8f, 2.6f) }, t => 0.24f + 0.07f * Mathf.Sin(Mathf.PI * t), 10, (_, j) => j == 1 ? CityLooks.OldPlank : CityLooks.Soot);
        all.Add((r, Ground(RookeryLanding.Evening), 0f));
    }

    static void Slip(List<(KitRecipe, Vector3, float)> all)
    {
        var c = Ground(RookeryLanding.Slip);
        var r = Recipe("the fish slip", 100);
        var g = new Grown(r);
        r.Begin(KitPart.Footing, Black);
        for (int j = 0; j < 15; j++)
            for (int k = 0; k < 4; k++)
            {
                float x = -1.8f + 1.2f * k + 0.1f * U(j, k, 9361), z = 3.4f - 0.72f * j, y = RookeryLanding.Height(c.x + x, c.z + z) - c.y;
                r.Add(SolidShape.Box, k is 0 or 3 ? U(j, k, 9362) < 0.6f ? White : RookeryParts.Streak : U(j, k, 9362) < 0.5f ? Black : Deep, new Vector3(x, y + 0.03f, z), new Vector3(1.14f, 0.24f, 0.68f), Quaternion.Euler(4f, 3f * (U(j, k, 9363) - 0.5f), 0f));
            }
        foreach (float x in new[] { -0.95f, 0.95f }) r.Box(Black, new Vector3(x - 0.25f, 0f, 3.9f), new Vector3(x + 0.25f, 1.05f, 4.6f));
        g.Tube(new[] { new Vector3(-1.2f, 0.95f, 4.25f), new Vector3(-0.5f, 0.95f, 4.25f), new Vector3(0.5f, 0.95f, 4.25f), new Vector3(1.2f, 0.95f, 4.25f) }, _ => 0.2f, 10, (_, j) => j == 2 ? CityLooks.Rope : Scrub);
        for (int k = 0; k < 4; k++) RookeryParts.Pole(g, new Vector3(1.28f, 0.95f, 4.25f), new Vector3(1.28f, 0.95f + 0.62f * Mathf.Cos(1.57f * k + 0.5f), 4.25f + 0.62f * Mathf.Sin(1.57f * k + 0.5f)), 0.035f, k);
        RookeryParts.Line(g, new Vector3(0f, 1.1f, 4.1f), new Vector3(0f, 0.55f, 1.2f), 0.1f, 0.03f);
        foreach (float x in new[] { -3.4f, 3.4f })
        {
            r.Box(Black, new Vector3(x - 0.9f, 0.6f, 1.4f), new Vector3(x + 0.9f, 0.76f, 2.3f));
            foreach (float e in new[] { -0.6f, 0.6f }) r.Box(Deep, new Vector3(x + e - 0.18f, -0.2f, 1.6f), new Vector3(x + e + 0.18f, 0.6f, 2.1f));
            for (int k = 0; k < 5; k++) RookeryLandingKit.Fish(g, new Vector3(x - 0.65f + 0.32f * k, 0.82f, 1.85f), 0.6f, 170f + 15f * k, k);
        }
        all.Add((r, c, 0f));
        all.Add((Boat(7, false), new Vector3(c.x, RookeryLanding.Height(c.x, c.z - 1f) + 0.12f, c.z - 1f), 2f));
    }

    static void Terrace(List<(KitRecipe, Vector3, float)> all, RookPlan p)
    {
        foreach (float x in new[] { 373f, 378.5f, 409.5f, 414f })
        {
            float s = RookeryCliff.AlongAt(x), wide = RookeryCliff.Wide(CliffLedge.HallLedge, s);
            var into = RookeryCliff.Into(s);
            var r = Recipe("a ledge seat", (int)x);
            Seat(r, new Grown(r), (int)x);
            all.Add((r, RookeryCliff.On(CliffLedge.HallLedge, s, wide - 0.75f), Mathf.Atan2(into.x, into.y) * Mathf.Rad2Deg));
        }
        float at = RookeryCliff.AlongAt(338.6f);
        var top = Recipe("the count cairn", 91);
        var g = new Grown(top);
        for (int k = 0; k < 9; k++) RookeryParts.Boulder(g, new Vector3(0.1f * Mathf.Sin(3f * k), 0.18f + 0.22f * k, 0.1f * Mathf.Cos(2f * k)), new Vector3(1.25f - 0.11f * k, 0.36f, 1.15f - 0.1f * k), k, k % 3 == 0 ? White : Black);
        RookeryParts.OilBowl(top, g, new Vector3(0f, 2.05f, 0f), 0.1f, 1.9f);
        all.Add((top, RookeryCliff.On(CliffLedge.CountStair, at, 1.1f), 0f));
    }
}
