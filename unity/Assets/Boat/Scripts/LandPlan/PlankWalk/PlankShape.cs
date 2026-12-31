// A plank walk as it is drawn (brief 700), in three forms: near, every board, beam, link and knot; farther off, the same boards and beams as plain pieces with the chain as one thread; and from the sea, a thin dark line with the ends of its beams. All from the plan, each stretch of about thirteen metres a piece of its own.
using System.Collections.Generic;
using UnityEngine;

public static class PlankShape
{
    public const float Stretch = 13f, NearTo = 26f, MiddleTo = 110f;
    const float LinkEvery = 0.125f, LinkTall = 0.17f, LinkWide = 0.07f, LinkThick = 0.018f, ClothTall = 0.5f;

    static readonly Color Old = new(0.47f, 0.43f, 0.375f), Dark = new(0.33f, 0.28f, 0.23f), Pale = new(0.63f, 0.48f, 0.31f), Rust = new(0.19f, 0.13f, 0.1f), Hemp = new(0.5f, 0.41f, 0.27f), Red = new(0.62f, 0.07f, 0.05f), Hewn = new(0.5f, 0.47f, 0.42f), Green = new(0.36f, 0.37f, 0.27f);

    static float U(PlankWalk walk, int a, int what) => Seeded.Unit(walk.seed, a, 900 + what);

    static bool In(float along, float from, float to) => along >= from && along < to;

    public static int Stretches(PlankWalk walk) => Mathf.CeilToInt((walk.length + 0.5f) / Stretch);

    public static PlankPieces Near(PlankWalk walk, int stretch)
    {
        float from = stretch == 0 ? -100f : stretch * Stretch, to = stretch == Stretches(walk) - 1 ? 1000f : (stretch + 1) * Stretch;
        var p = new PlankPieces();
        for (int k = 0; k < walk.beams.Count; k++) if (In(walk.beams[k].along, from, to)) Beam(p, walk, k, true);
        for (int k = 0; k < walk.boards.Count; k++) if (In(walk.boards[k].from, from, to)) Board(p, walk, k, true);
        Runners(p, walk, from, to, 7);
        for (int k = 0; k < walk.holes.Count; k++) if (In(walk.holes[k].along, from, to)) Hole(p, walk, k);
        for (int k = 0; k < walk.footholds.Count; k++) if (In(walk.footholds[k].from, from, to)) Foothold(p, walk, k);
        for (int k = 0; k < walk.pins.Count; k++) if (In(walk.pins[k].along, from, to)) Pin(p, walk, k);
        if (In(walk.niche.along, from, to)) Bench(p, walk, walk.niche, 0.34f);
        if (In(walk.hollow.along, from, to)) Keeper(p, walk);
        if (In(walk.length - 0.01f, from, to)) Bell(p, walk);
        return p;
    }

    public static PlankPieces Middle(PlankWalk walk, int stretch)
    {
        float from = stretch == 0 ? -100f : stretch * Stretch, to = stretch == Stretches(walk) - 1 ? 1000f : (stretch + 1) * Stretch;
        var p = new PlankPieces();
        for (int k = 0; k < walk.beams.Count; k++) if (In(walk.beams[k].along, from, to)) Beam(p, walk, k, false);
        for (int k = 0; k < walk.boards.Count; k++) if (In(walk.boards[k].from, from, to)) Board(p, walk, k, false);
        for (int k = 0; k < walk.footholds.Count; k++) if (In(walk.footholds[k].from, from, to)) Foothold(p, walk, k);
        for (int k = 0; k < walk.pins.Count - 1; k++)
        {
            if (!In(walk.pins[k].along, from, to)) continue;
            (p.stuff, p.paint, p.own) = (walk.pins[k].rope ? PlankStuff.Rope : PlankStuff.Iron, walk.pins[k].rope ? Hemp : Rust, 0.5f);
            var all = new List<Vector3>();
            for (int n = 0; n <= 4; n++) all.Add(walk.ChainAt(k, n * 0.25f));
            p.Rod(all, 0.04f, 3, 0f);
            if (walk.pins[k].cloth) Cloth(p, walk, k, 1);
        }
        if (In(walk.length - 0.01f, from, to)) Bell(p, walk);
        return p;
    }

    public static PlankPieces Far(PlankWalk walk)
    {
        var p = new PlankPieces { stuff = PlankStuff.Wood, paint = Dark, own = 0.5f };
        const float every = 2.6f;
        for (float s = 0f; s < walk.length; s += every)
        {
            float e = Mathf.Min(s + every, walk.length), a = walk.Up(s), b = walk.Up(e - 0.01f);
            Vector3 q(float along, float up, float off) => walk.line.Place(along, up, off);
            float ia = walk.Inner(s) - 0.4f, ib = walk.Inner(e) - 0.4f, oa = walk.Outer(s), ob = walk.Outer(e);
            p.Block(new[] { q(s, a - 0.16f, ia), q(e, b - 0.16f, ib), q(e, b - 0.16f, ob), q(s, a - 0.16f, oa) }, new[] { q(s, a + 0.05f, ia), q(e, b + 0.05f, ib), q(e, b + 0.05f, ob), q(s, a + 0.05f, oa) });
        }
        foreach (var beam in walk.beams)
            if (beam.Propped) p.Log(walk.line.Place(beam.along, beam.up - beam.propDown, walk.rock.Face(beam.along, beam.up - beam.propDown) - 0.1f), walk.line.Place(beam.along, beam.up - beam.thick, beam.propFrom), 0.13f, 0.13f, 3, 1, 0f, 1, PlankSinks.Still, PlankSinks.Still, false, false);
        return p;
    }

    public const int Flights = 3;

    public static PlankPieces[] Stair(PlankStair stair)
    {
        var whole = Steps(stair);
        var all = new PlankPieces[Flights];
        for (int k = 0; k < Flights; k++) all[k] = Flight(whole, stair, k);
        return all;
    }

    static int FlightAt(PlankStair stair, float along) => Mathf.Clamp((int)((1f - along / stair.from) * Flights), 0, Flights - 1);

    static PlankPieces Flight(PlankPieces whole, PlankStair stair, int flight)
    {
        var own = new PlankPieces();
        var to = new Dictionary<int, int>();
        for (int t = 0; t < whole.tris.Count; t++)
        {
            if (FlightAt(stair, stair.walk.line.Near(whole.at[whole.tris[t - t % 3]]).x) != flight) continue;
            int v = whole.tris[t];
            if (!to.TryGetValue(v, out int taken)) to[v] = taken = own.Take(whole, v);
            own.tris.Add(taken);
        }
        return own;
    }

    public static PlankPieces StairFarther(PlankStair stair, int flight)
    {
        var p = new PlankPieces { stuff = PlankStuff.Step, paint = new Color(0.5f, 0f, 0.7f), own = 0.5f };
        var line = stair.walk.line;
        foreach (var (from, to, up, landing) in stair.Treads())
        {
            if (landing || to > -PlankStair.TopLevel + 0.01f || FlightAt(stair, from) != flight) continue;
            Vector3 q(float along, float high, float off) => line.Place(along, high, stair.Outer(along) - PlankStair.Wide + off);
            p.Block(new[] { q(from, up - 0.45f, 0.05f), q(to, up - 0.45f, 0.05f), q(to, up - 0.45f, 1.3f), q(from, up - 0.45f, 1.3f) }, new[] { q(from, up, 0.05f), q(to, up, 0.05f), q(to, up, 1.3f), q(from, up, 1.3f) });
        }
        return p;
    }

    static PlankPieces Steps(PlankStair stair)
    {
        var p = new PlankPieces { stuff = PlankStuff.Step };
        var seen = StepsShapes.Of(stair.steps);
        for (int k = 0; k < seen.verts.Count; k++)
        {
            p.paint = seen.told[k];
            p.own = seen.told[k].a;
            p.Corner(seen.verts[k], seen.normals[k], seen.grain[k].x, seen.grain[k].y, PlankSinks.Still);
        }
        p.tris.AddRange(seen.tris);
        return p;
    }

    public static Vector3 RopeEnd(PlankWalk walk)
    {
        float s = walk.length + 0.55f, reach = Vector3.Dot(walk.bell - walk.line.Place(s, walk.bell.y, 0f), walk.line.Out(s));
        return walk.line.Place(walk.length - 0.35f, walk.bell.y - 0.78f - 0.35f - 0.4f, reach - 0.2f);
    }

    static Vector3 Turned(PlankWalk walk, in PlankBeam beam, float off, float down)
    {
        float t = (off - beam.root) / (beam.tip - beam.root);
        return walk.line.Place(beam.along, walk.BeamTop(beam, off) - down, off) + walk.line.Onward(beam.along) * (beam.turned * (t - 0.6f) * 0.5f);
    }

    static void Beam(PlankPieces p, PlankWalk walk, int k, bool near)
    {
        var beam = walk.beams[k];
        (p.stuff, p.own) = (PlankStuff.Wood, U(walk, k, 1));
        p.paint = Color.Lerp(Dark, Old, 0.25f + 0.6f * U(walk, k, 2));
        var still = new PlankSinks(0f, 0f, k, 0f);
        var tip = new PlankSinks(0f, 0f, k, 1.25f);
        p.Log(Turned(walk, beam, beam.root, beam.thick * 0.5f), Turned(walk, beam, beam.tip, beam.thick * 0.5f), beam.thick * 1.06f, beam.thick * 0.9f, near ? 8 : 4, near ? 5 : 1, near ? 0.09f : 0f, walk.seed + k * 7, still, tip);
        if (near)
        {
            float face = walk.rock.Face(beam.along, beam.up - beam.thick * 0.5f);
            Socket(p, walk, beam.along, beam.up - beam.thick * 0.5f, beam.thick * 1.95f, U(walk, k, 3));
            (p.stuff, p.paint) = (PlankStuff.Wood, Pale * 0.8f);
            Vector3 on = walk.line.Onward(beam.along), out_ = walk.line.Out(beam.along);
            for (int n = 0; n < 3; n++)
            {
                if (n > 0 && U(walk, k * 3 + n, 4) < 0.45f) continue;
                float side = n == 0 ? 0f : n == 1 ? -1f : 1f, half = beam.thick * 0.5f + 0.012f;
                Vector3 wedge = walk.line.Place(beam.along, beam.up - beam.thick * 0.5f, face) + on * (side * half) + Vector3.up * (n == 0 ? half : 0.01f);
                p.Log(wedge - out_ * 0.06f, wedge + out_ * (0.07f + 0.06f * U(walk, k * 3 + n, 24)), 0.03f, 0.052f, 4, 1, 0.1f, k + n, still, still);
            }
        }
        if (!beam.Propped) return;
        (p.stuff, p.paint) = (PlankStuff.Wood, Color.Lerp(Dark, Old, 0.7f * U(walk, k, 5)));
        float low = beam.up - beam.propDown, foot = walk.rock.Face(beam.along, low);
        p.Log(walk.line.Place(beam.along + 0.02f, low - 0.06f, foot - 0.15f), Turned(walk, beam, beam.propFrom, beam.thick * 0.82f), beam.propThick * 1.1f, beam.propThick, near ? 7 : 3, near ? 3 : 1, near ? 0.1f : 0f, walk.seed + k * 11, still, new PlankSinks(0f, 0f, k, 0.8f), false, false);
        if (near) Socket(p, walk, beam.along + 0.02f, low - 0.03f, beam.propThick * 2.2f, U(walk, k, 6));
    }

    static void Socket(PlankPieces p, PlankWalk walk, float along, float up, float size, float own)
    {
        (p.stuff, p.paint, p.own) = (PlankStuff.Hole, Hewn, own);
        float h = size * 0.5f, off = float.MinValue;
        for (int k = 0; k < 9; k++) off = Mathf.Max(off, walk.rock.Face(along + (k % 3 - 1) * h, up + (k / 3 - 1) * h));
        off = Mathf.Min(off, walk.rock.Face(along, up) + 0.06f) + 0.008f;
        Vector3 n = walk.line.Out(along), a = walk.line.Place(along - h, up - h, off), b = walk.line.Place(along + h, up - h, off), up_ = Vector3.up * size;
        int i = p.Corner(a, n, -1f, -1f, new PlankSinks(0f, size, 0f, 0f));
        p.Corner(b, n, 1f, -1f, new PlankSinks(0f, size, 0f, 0f));
        p.Corner(b + up_, n, 1f, 1f, new PlankSinks(0f, size, 0f, 0f));
        p.Corner(a + up_, n, -1f, 1f, new PlankSinks(0f, size, 0f, 0f));
        p.Quad(i, i + 1, i + 2, i + 3);
    }

    static void Hole(PlankPieces p, PlankWalk walk, int k)
    {
        var hole = walk.holes[k];
        Socket(p, walk, hole.along, hole.up, hole.size, U(walk, k, 7));
        if (hole.stub <= 0f) return;
        (p.stuff, p.paint, p.own) = (PlankStuff.Wood, Dark * 0.8f, U(walk, k, 8));
        float face = walk.rock.Face(hole.along, hole.up);
        p.Log(walk.line.Place(hole.along, hole.up, face - 0.1f), walk.line.Place(hole.along + 0.03f, hole.up - 0.1f * hole.stub, face + hole.stub), hole.size * 0.72f, hole.size * 0.36f, 6, 3, 0.35f, walk.seed + k * 13, PlankSinks.Still, PlankSinks.Still);
    }

    static Color BoardPaint(PlankWalk walk, in PlankBoard b, int k) => b.kind == BoardKind.Newer ? Pale : Color.Lerp(Color.Lerp(Old, Dark, U(walk, k, 9)), new Color(0.56f, 0.54f, 0.49f), 0.6f * U(walk, k, 10));

    static void Board(PlankPieces p, PlankWalk walk, int k, bool near)
    {
        var b = walk.boards[k];
        (p.stuff, p.own, p.paint) = (PlankStuff.Wood, b.own, BoardPaint(walk, b, k));
        bool across = b.kind == BoardKind.Across;
        float middle = (b.from + b.to) * 0.5f, first = across ? Mathf.Lerp(b.first, b.last, Mathf.InverseLerp(walk.beams[b.first].along, walk.beams[b.last].along, middle)) : b.first, last = across ? first : b.last;
        Vector3 way = (b.b - b.a).normalized, side = across ? walk.line.Onward(middle) : walk.line.Out(middle);
        side = (side - way * Vector3.Dot(side, way)).normalized;
        PlankSinks sa = new(k + 1f, 0f, first, 0.7f), sb = new(k + 1f, 1f, last, 0.7f);
        float worn = !near ? 0f : b.kind == BoardKind.Newer ? 0.35f : 1f;
        int steps = near ? across ? 3 : 6 : 1, salt = walk.seed + k * 17;
        if (b.kind != BoardKind.Split || !near)
        {
            p.Board(b.a, b.b, side, b.wideA, b.wideB, b.thick, steps, worn, salt, sa, sb);
            if (near) Nails(p, walk, b, side, k, sa, sb);
            if (near && b.kind == BoardKind.Roped) Lashed(p, walk, b);
            return;
        }
        float joins = 0.3f, open = 0.028f, crack = Mathf.Lerp(b.wideA.x, b.wideA.y, 0.42f), end = Mathf.Lerp(b.wideB.x, b.wideB.y, 0.55f);
        Vector3 m = Vector3.Lerp(b.a, b.b, joins);
        Vector2 wm = Vector2.Lerp(b.wideA, b.wideB, joins);
        float at = Mathf.Lerp(crack, end, joins);
        var sm = new PlankSinks(k + 1f, joins, Mathf.Lerp(first, last, joins), 0.7f);
        p.Board(b.a, m, side, b.wideA, wm, b.thick, 2, worn, salt, sa, sm);
        p.Board(m, b.b - Vector3.up * 0.012f, side, new Vector2(wm.x, at - 0.001f), new Vector2(b.wideB.x, end - open * 0.6f), b.thick, 4, worn, salt + 1, sm, sb);
        p.Board(m, b.b + Vector3.up * 0.006f, side, new Vector2(at + 0.001f, wm.y), new Vector2(end + open * 0.4f, b.wideB.y), b.thick, 4, worn, salt + 2, sm, sb);
    }

    static void Nails(PlankPieces p, PlankWalk walk, in PlankBoard b, Vector3 side, int k, PlankSinks sa, PlankSinks sb)
    {
        var wood = (p.stuff, p.paint);
        (p.stuff, p.paint) = (PlankStuff.Iron, Rust);
        Vector3 way = (b.b - b.a).normalized, up = Vector3.Cross(way, side).normalized;
        if (up.y < 0f) up = -up;
        for (int n = 0; n < 4; n++)
        {
            if (U(walk, k * 5 + n, 11) < 0.2f) continue;
            bool end = n > 1;
            var wide = end ? b.wideB : b.wideA;
            float x = Mathf.Lerp(wide.x, wide.y, n % 2 == 0 ? 0.24f : 0.76f), tall = U(walk, k * 5 + n, 12) < 0.12f ? 0.03f : 0.006f;
            Vector3 foot = (end ? b.b - way * 0.07f : b.a + way * 0.07f) + side * x + up * (b.thick * 0.5f - 0.004f);
            p.Log(foot, foot + up * tall, 0.02f, 0.022f, 5, 1, 0.1f, k + n, end ? sb : sa, end ? sb : sa);
        }
        (p.stuff, p.paint) = wood;
    }

    static void Lashed(PlankPieces p, PlankWalk walk, in PlankBoard b)
    {
        (p.stuff, p.paint) = (PlankStuff.Rope, Hemp);
        foreach (int end in new[] { b.first, b.last })
        {
            var beam = walk.beams[end];
            bool head = end == b.first;
            float off = head ? b.offA : b.offB, wide = (head ? b.wideA.y - b.wideA.x : b.wideB.y - b.wideB.x) * 0.5f + 0.018f, way = head ? 1f : -1f;
            Vector3 middle = walk.line.Place(beam.along, walk.BeamTop(beam, off), off), out_ = walk.line.Out(beam.along), on = walk.line.Onward(beam.along) * way;
            for (int n = 0; n < 4; n++)
            {
                float a = 0.045f + 0.026f * n + 0.008f * U(walk, n + end, 13), over = b.thick + 0.016f, under = -beam.thick - 0.012f;
                p.Rod(new[] { middle - out_ * wide + on * a + Vector3.up * over, middle + out_ * wide + on * (a + 0.012f) + Vector3.up * (over + 0.002f), middle + out_ * (wide + 0.012f) + on * a * 0.4f + Vector3.up * (over - 0.03f), middle + out_ * (wide - 0.02f) - on * 0.02f + Vector3.up * under, middle - out_ * (wide - 0.02f) - on * 0.02f + Vector3.up * under, middle - out_ * (wide + 0.012f) + on * a * 0.4f + Vector3.up * (over - 0.03f), middle - out_ * wide + on * (a + 0.02f) + Vector3.up * over }, 0.021f, 5, 14f);
            }
            Vector3 loose = middle + out_ * (wide + 0.01f) + on * 0.1f;
            p.Rod(new[] { loose + Vector3.up * 0.05f, loose + out_ * 0.03f - Vector3.up * 0.06f, loose + out_ * 0.035f + on * 0.03f - Vector3.up * 0.24f, loose + out_ * 0.02f + on * 0.02f - Vector3.up * 0.37f }, 0.019f, 5, 14f);
        }
    }

    static void Runners(PlankPieces p, PlankWalk walk, float from, float to, int sides)
    {
        (p.stuff, p.paint, p.own) = (PlankStuff.Wood, Color.Lerp(Dark, Old, 0.4f), 0.3f);
        for (int k = 0; k < walk.beams.Count - 1; k++)
        {
            float a = walk.beams[k].along, b = walk.beams[k + 1].along, m = (a + b) * 0.5f;
            if (!In(a, from, to) || !walk.boards.Exists(x => x.kind == BoardKind.Across && x.first == k)) continue;
            foreach (float share in new[] { 0.2f, 0.8f })
            {
                float oa = Mathf.Lerp(walk.Foot(a), walk.Outer(a), share), ob = Mathf.Lerp(walk.Foot(b), walk.Outer(b), share), half = PlankWalk.RunnerThick * 0.5f;
                p.Log(walk.line.Place(a - 0.12f, walk.BeamTop(walk.beams[k], oa) + half, oa), walk.line.Place(b + 0.12f, walk.BeamTop(walk.beams[k + 1], ob) + half, ob), 2f * half, 2f * half, sides, 3, 0.12f, k * 3 + (share > 0.5f ? 1 : 0), new PlankSinks(0f, 0f, k, 0.7f), new PlankSinks(0f, 0f, k + 1, 0.7f), true);
            }
        }
    }

    static void Foothold(PlankPieces p, PlankWalk walk, int k)
    {
        var f = walk.footholds[k];
        (p.stuff, p.paint, p.own) = (PlankStuff.Stone, Hewn, U(walk, k, 14));
        float m = (f.from + f.to) * 0.5f, deep = 0.75f + 0.5f * U(walk, k, 15), low = f.up - deep, face = walk.rock.Face(m, low) - 0.12f;
        float j(int n) => 0.035f * (U(walk, k * 9 + n, 16) - 0.5f);
        Vector3 q(float along, float up, float off) => walk.line.Place(along, up, off);
        float inner = f.inner - 0.45f, sunk = f.up - 0.018f;
        p.Block(new[] { q(f.from - 0.05f, low, Mathf.Min(face, inner)), q(f.to + 0.05f, low, Mathf.Min(face, inner)), q(f.to + 0.05f, low + 0.1f, Mathf.Max(face, inner + 0.15f) + 0.1f), q(f.from - 0.05f, low + 0.1f, Mathf.Max(face, inner + 0.15f) + 0.1f) },
            new[] { q(f.from + j(1), f.up, inner), q(f.to + j(2), f.up, inner), q(f.to + j(3), sunk, f.outer + 2f * j(4)), q(f.from + j(5), sunk + j(6) * 0.3f, f.outer + 2f * j(7)) });
    }

    static void Pin(PlankPieces p, PlankWalk walk, int k)
    {
        var pin = walk.pins[k];
        Vector3 out_ = walk.line.Out(pin.along), on = walk.line.Onward(pin.along);
        (p.stuff, p.paint, p.own) = (PlankStuff.Iron, Rust, U(walk, k, 17));
        p.Log(pin.at - out_ * 0.12f, pin.at + out_ * 0.05f, 0.032f, 0.028f, 6, 1, 0.06f, k, PlankSinks.Still, PlankSinks.Still);
        p.Link(pin.at + out_ * 0.02f - Vector3.up * 0.035f, Vector3.up, out_, 0.11f, 0.085f, 0.018f);
        if (pin.cloth) Cloth(p, walk, k, 2 + (int)(2.99f * U(walk, k, 18)));
        if (k + 1 >= walk.pins.Count) return;
        float far = walk.pins[k + 1].along - pin.along;
        if (pin.rope)
        {
            (p.stuff, p.paint) = (PlankStuff.Rope, Hemp);
            var all = new List<Vector3>();
            for (int n = 0; n <= 14; n++) all.Add(walk.ChainAt(k, n / 14f));
            p.Rod(all, 0.036f, 7, 9f);
            p.Link(pin.at + out_ * 0.03f - Vector3.up * 0.02f, Vector3.up, on, 0.12f, 0.1f, 0.036f, 8, 5);
            return;
        }
        (p.stuff, p.paint) = (PlankStuff.Iron, Rust);
        int links = Mathf.Max(3, Mathf.RoundToInt(far * 1.03f / LinkEvery));
        for (int n = 0; n < links; n++)
        {
            Vector3 a = walk.ChainAt(k, (n + 0.1f) / links), b = walk.ChainAt(k, (n + 0.9f) / links), way = (b - a).normalized, over = Vector3.Cross(way, out_).normalized;
            float turn = (n % 2 == 0 ? 0.6f : 2.17f) + 0.3f * (U(walk, k * 40 + n, 19) - 0.5f);
            p.Link((a + b) * 0.5f, way, over * Mathf.Cos(turn) + Vector3.Cross(way, over) * Mathf.Sin(turn), LinkTall, LinkWide, LinkThick, 8, 4);
        }
    }

    static void Cloth(PlankPieces p, PlankWalk walk, int k, int strips)
    {
        var pin = walk.pins[k];
        Vector3 out_ = walk.line.Out(pin.along), on = walk.line.Onward(pin.along);
        (p.stuff, p.paint) = (PlankStuff.Cloth, Red);
        for (int n = 0; n < strips; n++)
        {
            float tall = ClothTall * (0.6f + 0.6f * U(walk, k * 4 + n, 20)), wide = 0.03f + 0.025f * U(walk, k * 4 + n, 21);
            p.own = U(walk, k * 4 + n, 22);
            Vector3 top = pin.at + out_ * (0.045f + 0.02f * n) + on * (0.05f * (n - 1f)) - Vector3.up * 0.04f;
            int first = p.at.Count;
            for (int r = 0; r <= 6; r++)
                for (int s = -1; s <= 1; s += 2) p.Corner(top - Vector3.up * (tall * r / 6f) + on * (s * wide * 0.5f), out_, r / 6f, tall, PlankSinks.Still);
            for (int r = 0; r < 6; r++) p.Quad(first + 2 * r, first + 2 * r + 1, first + 2 * r + 3, first + 2 * r + 2);
        }
    }

    static void Bench(PlankPieces p, PlankWalk walk, PlankRoom room, float high)
    {
        float face = walk.rock.Face(room.along, room.up + 0.4f), back = face - room.deep + 0.12f, y = room.up + 0.05f, half = room.half - 0.16f;
        Vector3 q(float along, float up, float off) => walk.line.Place(room.along + along, y + up, off);
        (p.stuff, p.paint, p.own) = (PlankStuff.Stone, Hewn * 0.9f, 0.4f);
        foreach (float s in new[] { -half * 0.68f, half * 0.66f })
            p.Block(new[] { q(s - 0.15f, -0.1f, back), q(s + 0.14f, -0.1f, back), q(s + 0.16f, -0.1f, back + 0.36f), q(s - 0.13f, -0.1f, back + 0.33f) }, new[] { q(s - 0.12f, high, back), q(s + 0.12f, high, back), q(s + 0.12f, high, back + 0.31f), q(s - 0.12f, high, back + 0.31f) });
        (p.stuff, p.paint, p.own) = (PlankStuff.Wood, new Color(0.42f, 0.34f, 0.25f), 0.7f);
        p.Board(q(-half, high + 0.026f, back + 0.18f), q(half, high + 0.026f, back + 0.19f), walk.line.Out(room.along), new Vector2(-0.17f, 0.17f), new Vector2(-0.17f, 0.19f), 0.05f, 5, 0.8f, walk.seed + 5, PlankSinks.Still, PlankSinks.Still);
    }

    static void Keeper(PlankPieces p, PlankWalk walk)
    {
        var room = walk.hollow;
        float face = walk.rock.Face(room.along, room.up + 0.4f), y = room.up + 0.1f;
        float wider = room.half - PlankWalk.HollowHalf;
        Vector3 q(float along, float up, float off) => walk.line.Place(room.along + along + (along < 0f ? -wider : wider), y + up, face - off);
        Vector3 on = walk.line.Onward(room.along), out_ = walk.line.Out(room.along);
        (p.stuff, p.paint, p.own) = (PlankStuff.Wood, new Color(0.4f, 0.32f, 0.23f), 0.2f);
        p.Board(q(-0.62f, 0.43f, 0.7f), q(-0.62f, 0.43f, 2.7f), on, new Vector2(-0.2f, 0.17f), new Vector2(-0.2f, 0.16f), 0.05f, 6, 0.7f, walk.seed + 6, PlankSinks.Still, PlankSinks.Still);
        (p.stuff, p.paint) = (PlankStuff.Stone, Hewn * 0.85f);
        foreach (float d in new[] { 1f, 2.35f })
            p.Block(new[] { q(-0.8f, -0.1f, d - 0.16f), q(-0.44f, -0.1f, d - 0.14f), q(-0.45f, -0.1f, d + 0.15f), q(-0.8f, -0.1f, d + 0.15f) }, new[] { q(-0.8f, 0.4f, d - 0.13f), q(-0.47f, 0.4f, d - 0.12f), q(-0.47f, 0.4f, d + 0.13f), q(-0.8f, 0.4f, d + 0.13f) });
        (p.stuff, p.paint) = (PlankStuff.Bronze, new Color(0.45f, 0.3f, 0.13f));
        p.Turned(q(-0.68f, 0.455f, 0.98f), new[] { 0.04f, 0.07f, 0.078f, 0.066f, 0.03f, 0.014f, 0.012f }, new[] { 0f, 0.022f, 0.05f, 0.052f, 0.045f, 0.06f, 0.085f }, 10);
        (p.stuff, p.paint) = (PlankStuff.Wood, new Color(0.35f, 0.25f, 0.16f));
        p.Turned(q(-0.6f, 0.455f, 2.2f), new[] { 0.035f, 0.045f, 0.047f, 0.04f, 0.036f }, new[] { 0f, 0.02f, 0.08f, 0.085f, 0.02f }, 9);
        for (int n = 0; n < 3; n++) p.Log(q(0.82f, 1.42f + 0.02f * n, 1f + 0.32f * n), q(0.6f, 1.47f + 0.02f * n, 1f + 0.32f * n), 0.028f, 0.024f, 5, 1, 0.1f, n, PlankSinks.Still, PlankSinks.Still);
        (p.stuff, p.paint) = (PlankStuff.Rope, Hemp);
        for (int n = 0; n < 4; n++) p.Link(q(0.655f, 1.24f - 0.012f * n, 1.32f + 0.015f * n), Vector3.up, out_, 0.44f + 0.03f * n, 0.24f, 0.022f, 14, 5);
    }

    static void Bell(PlankPieces p, PlankWalk walk)
    {
        float s = walk.length + 0.55f;
        Vector3 bell = walk.bell, out_ = walk.line.Out(s), on = walk.line.Onward(s);
        float top = bell.y + 0.24f, face = walk.rock.Face(s, top), low = walk.rock.Face(s, top - 1.35f), reach = Vector3.Dot(bell - walk.line.Place(s, bell.y, 0f), out_);
        (p.stuff, p.paint, p.own) = (PlankStuff.Wood, Color.Lerp(Dark, Old, 0.3f), 0.61f);
        p.Log(walk.line.Place(s, top, face - 0.3f), walk.line.Place(s, top - 0.03f, reach + 0.42f), 0.2f, 0.17f, 8, 4, 0.08f, walk.seed + 71, PlankSinks.Still, PlankSinks.Still);
        p.Log(walk.line.Place(s, top - 1.35f, low - 0.15f), walk.line.Place(s, top - 0.12f, reach - 0.28f), 0.13f, 0.12f, 7, 3, 0.1f, walk.seed + 72, PlankSinks.Still, PlankSinks.Still, false, false);
        Socket(p, walk, s, top, 0.3f, 0.3f);
        Socket(p, walk, s, top - 1.32f, 0.22f, 0.6f);
        (p.stuff, p.paint, p.own) = (PlankStuff.Iron, Rust, 0.4f);
        for (int n = 0; n < 2; n++) p.Link(bell + Vector3.up * 0.15f + on * (0.07f * (2 * n - 1)), Vector3.up, out_, 0.32f, 0.24f, 0.022f, 12, 5);
        (p.stuff, p.paint, p.own) = (PlankStuff.Bronze, Green, 0.8f);
        Vector3 foot = bell - Vector3.up * 0.78f;
        p.Turned(foot, new[] { 0.37f, 0.415f, 0.405f, 0.345f, 0.29f, 0.262f, 0.25f, 0.255f, 0.245f, 0.2f, 0.12f, 0.03f }, new[] { 0.03f, 0f, 0.045f, 0.13f, 0.28f, 0.44f, 0.58f, 0.6f, 0.62f, 0.7f, 0.765f, 0.785f }, 26);
        p.paint = Green * 0.35f;
        p.Turned(foot, new[] { 0.03f, 0.2f, 0.25f, 0.33f, 0.37f }, new[] { 0.72f, 0.64f, 0.38f, 0.14f, 0.03f }, 20);
        (p.stuff, p.paint) = (PlankStuff.Iron, Rust);
        p.Log(foot + Vector3.up * 0.45f, foot - Vector3.up * 0.03f, 0.025f, 0.03f, 5, 1, 0f, 1, PlankSinks.Still, PlankSinks.Still);
        p.Log(foot - Vector3.up * 0.02f, foot - Vector3.up * 0.12f, 0.12f, 0.1f, 9, 1, 0f, 1, PlankSinks.Still, PlankSinks.Still, true);
        (p.stuff, p.paint) = (PlankStuff.Rope, Hemp);
        Vector3 hangs = foot - Vector3.up * 0.1f, to = walk.line.Place(walk.length - 0.35f, foot.y - 0.35f, reach - 0.2f);
        p.Rod(new[] { hangs, Vector3.Lerp(hangs, to, 0.3f) - Vector3.up * 0.1f, Vector3.Lerp(hangs, to, 0.65f) - Vector3.up * 0.13f, to, to - Vector3.up * 0.18f, to - Vector3.up * 0.4f }, 0.024f, 6, 14f);
        p.Link(to - Vector3.up * 0.42f, Vector3.up, out_, 0.09f, 0.07f, 0.035f, 8, 5);
    }
}
