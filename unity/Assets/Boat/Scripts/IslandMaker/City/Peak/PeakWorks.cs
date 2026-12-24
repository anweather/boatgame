using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// All that stands on the crown of the peak beside its houses (docs/design/studies/city-from-ground/quarters/peak-crown/kinds.md): the rock itself, the rope bridges and what holds them, the stairs of slabs let into a stack, the nets that comb the cloud, the bowl on the summit, the mast that signals to the harbour, the kite deck, the ferry chair, the children's green, steps, lamps, gutters and what people leave lying. What moves in wind is a piece of its own whose name begins with Stirs, and Moving says how each one moves.
public static class PeakWorks
{
    public const string Stirs = "stirs ";

    static float U(int seed, int k, int salt) => CrownParts.U(seed, k, salt);

    static (KitRecipe r, Grown g) New(string type, int seed = 1)
    {
        var r = new KitRecipe("plain", type, BuildingRole.Street, true, 1f, 1f, seed);
        r.Begin(KitPart.Beam, CrownParts.Timber);
        return (r, new Grown(r));
    }

    public static readonly List<PlaceStir> Moving = new();
    static readonly object held = new();

    static void Moves(string piece, string kind, Vector3 from, Vector3 to, float much, float high = 1f) => Moving.Add(new PlaceStir(piece, kind, from, to, much, high));

    public static List<(KitRecipe, Vector3)> All(CrownPlan p)
    {
        lock (held)
        {
            Moving.Clear();
            var all = new List<(KitRecipe, Vector3)>();
            foreach (var s in p.stacks) all.AddRange(CrownRock.Made(s, at => PeakCrown.TopOf(p, s, at), p.cuts[s.name]));
            for (int i = 0; i < p.bridges.Count; i++) Bridge(all, p, p.bridges[i], i);
            foreach (var s in p.stairs) Stair(all, p, s);
            Nets(all, p);
            Bowl(all, p);
            Mast(all, p);
            Deck(all, p);
            Chair(all, p);
            Green(all, p);
            Streets(all, p);
            Arrival(all, p);
            Yards(all, p);
            Pines(all, p);
            Edges(all, p);
            Plots(all, p);
            return all;
        }
    }

    static void Bridge(List<(KitRecipe, Vector3)> all, CrownPlan p, CrownBridge b, int i)
    {
        var name = Stirs + b.name;
        var (r, g) = New(name, 700 + i);
        Vector3 o = b.from, way = (b.to - b.from).normalized, side = new Vector3(-way.z, 0f, way.x).normalized;
        float long_ = b.Long;
        Vector3 At(float u, float s, float up) => b.At(u) - o + side * (s * b.half * (1f - 0.12f * Mathf.Sin(Mathf.PI * u))) + Vector3.up * up;
        int planks = Mathf.RoundToInt(long_ / 0.3f);
        for (int k = 0; k < planks; k++)
        {
            float u = (k + 0.5f) / planks, t = U(700 + i, k, 9611);
            Vector3 a = At(u, -1.05f, -0.02f), c = At(u, 1.05f, -0.02f);
            var along = (b.At(Mathf.Min(1f, u + 0.004f)) - b.At(Mathf.Max(0f, u - 0.004f))).normalized;
            var q = Quaternion.LookRotation(along, Vector3.up) * Quaternion.Euler(0f, 5f * (t - 0.5f), 3f * (U(700 + i, k, 9612) - 0.5f));
            r.Add(SolidShape.Box, t < 0.2f ? CrownParts.OldBoard : t > 0.95f ? CrownParts.Pale : CrownParts.Board, (a + c) * 0.5f, new Vector3((c - a).magnitude + 0.12f * t, 0.045f, 0.225f), q);
        }
        int parts = Mathf.Max(8, Mathf.RoundToInt(long_ / 2f));
        foreach (float s in new[] { -1f, 1f })
        {
            g.Tube(Enumerable.Range(0, parts + 1).Select(k => At(k / (float)parts, s * 0.9f, -0.07f)).ToArray(), _ => 0.045f, 6, (_, _) => CrownParts.Rope, null, false);
            Vector3 Hand(float u) => At(u, s * 1.22f, 1.04f - 0.12f * Mathf.Sin(Mathf.PI * u));
            g.Tube(Enumerable.Range(0, parts + 1).Select(k => Hand(k / (float)parts)).ToArray(), _ => 0.034f, 6, (_, _) => CrownParts.Rope, null, false);
            int ties = Mathf.RoundToInt(long_ / 1.15f);
            for (int k = 0; k < ties; k++)
            {
                float u0 = (k + 0.5f) / ties, u1 = Mathf.Min(1f, (k + 1f) / ties);
                CrownParts.Line(g, Hand(u0), At(u0, s, -0.05f), 0f, 0.012f, 1);
                CrownParts.Line(g, At(u0, s, -0.05f), Hand(u1), 0f, 0.01f, 1);
                if (k % 7 == 3) CrownParts.Hung(g, Hand(u0) + way * 0.02f, Hand(u0) + way * 0.2f, 0.34f, U(i, k, 9613) < 0.4f ? CrownParts.Brown : CrownParts.Cloth, k);
            }
            r.Rail(At(0f, s * 1.1f, 0f), At(1f, s * 1.1f, 0f));
        }
        all.Add((r, o));
        Moves(name, "bridge", b.from, b.to, Mathf.Clamp(long_ / 80f, 0.12f, 1f), b.sag);
        foreach (bool end in new[] { false, true })
        {
            var (a, h) = New("a bridge's holdfast", 740 + i);
            Vector3 at = end ? b.to : b.from, out_ = end ? way : -way;
            out_ = new Vector3(out_.x, 0f, out_.z).normalized;
            foreach (float s in new[] { -1f, 1f })
            {
                Vector3 foot = side * (s * (b.half * 1.22f + 0.1f)) + out_ * 0.12f, head = foot + Vector3.up * 1.42f + out_ * 0.12f, tie = foot + out_ * 1.9f + side * (s * 0.45f);
                float ground = PeakCrown.TopAt(p, new Vector2(at.x + tie.x, at.z + tie.z)) - at.y;
                bool wall = ground is < -3f or > 3f;
                if (wall) tie = foot + out_ * 3.4f + Vector3.up * 2.9f;
                else tie.y = Mathf.Clamp(ground, -0.6f, 1.2f);
                CrownParts.Pole(h, foot - Vector3.up * 1.1f, head, 0.13f, CrownParts.Timber, 9);
                CrownParts.Lashed(h, foot + Vector3.up * 1.05f, 0.16f);
                CrownParts.Lashed(h, foot + Vector3.up * 0.02f, 0.165f);
                CrownParts.Line(h, head - Vector3.up * 0.3f, tie + Vector3.up * 0.2f, 0.02f, 0.036f, 3);
                if (wall) continue;
                CrownParts.Boulder(h, tie + Vector3.up * 0.12f, 0.36f, 40 + i, CrownParts.Stone);
                CrownParts.Pole(h, tie - Vector3.up * 0.3f + side * s * 0.1f, tie + Vector3.up * 0.55f - out_ * 0.1f, 0.06f);
            }
            for (int k = 0; k < 4; k++) CrownParts.Block(a, k % 2 == 0 ? CrownParts.OldBoard : CrownParts.Board, out_ * (0.05f + 0.27f * k) - Vector3.up * 0.03f, new Vector3(b.half * 2.3f, 0.07f, 0.25f), Quaternion.LookRotation(out_, Vector3.up));
            CrownParts.Pole(h, side * (b.half * 1.6f) - out_ * 0.1f - Vector3.up * 0.25f, side * (-b.half * 1.6f) - out_ * 0.1f - Vector3.up * 0.25f, 0.15f);
            if (i % 2 == 0 == end) CrownParts.Lamp(a, h, side * (b.half * 1.22f + 0.1f) + out_ * 0.12f + Vector3.up * 1.75f, 0.26f, 0f);
            all.Add((a, at));
        }
    }

    static void Stair(List<(KitRecipe, Vector3)> all, CrownPlan p, CrownStair s)
    {
        int treads = s.Treads, each = 36;
        if (s.wide < 1f)
        {
            var (r, g) = New("the stair's landing", 769);
            var foot = s.At(0f);
            float a = s.from * Mathf.Deg2Rad;
            Vector3 way = new(Mathf.Sin(a), 0f, Mathf.Cos(a)), side = new(way.z, 0f, -way.x);
            for (int k = 0; k < 13; k++) CrownParts.Block(r, k % 4 == 1 ? CrownParts.OldBoard : CrownParts.Board, way * (-0.9f + 0.27f * k) + side * 0.1f - Vector3.up * 0.04f, new Vector3(2.5f, 0.07f, 0.24f), Quaternion.LookRotation(way, Vector3.up));
            foreach (float e in new[] { -1f, 1f }) CrownParts.Pole(g, side * (e * 1.05f) + way * 2.2f - Vector3.up * 0.15f, side * (e * 0.8f) - way * 1.2f - Vector3.up * 3.2f, 0.12f);
            all.Add((r, foot));
        }
        for (int from = 0; from < treads; from += each)
        {
            var (r, g) = New("a stair of slabs", 770 + from);
            var o = s.At((from + 0.5f) / treads);
            for (int k = from; k < Mathf.Min(treads, from + each); k++)
            {
                float u = (k + 0.5f) / treads, a = Mathf.Lerp(s.from, s.to, u), t = U(770, k, 9621), arc = Mathf.Abs(s.to - s.from) * Mathf.Deg2Rad * s.round / treads;
                var c = s.At(u);
                c.y = Mathf.Lerp(s.low, s.high, (k + 1f) / treads);
                float reach = s.wide * 0.5f + 0.1f * t, inner = s.wide * 0.5f + (s.wide < 1f ? 2.4f : 1.5f);
                var way = new Vector3(Mathf.Sin(a * Mathf.Deg2Rad), 0f, Mathf.Cos(a * Mathf.Deg2Rad));
                r.Add(SolidShape.Box, t < 0.3f ? CrownParts.Stone : t < 0.45f ? CrownParts.Deep : CrownParts.Pale, c - o + way * ((reach - inner) * 0.5f) - Vector3.up * 0.085f, new Vector3(arc + 0.09f, 0.17f, reach + inner), Quaternion.Euler(1.5f * (t - 0.5f), a + 3f * (t - 0.5f), 0f));
                if (k % 3 == 1) CrownParts.Pole(g, c - o + way * (reach - 0.12f) - Vector3.up * 0.16f, c - o - way * (s.wide * 0.5f + 0.5f) - Vector3.up * (0.75f + s.wide * 0.5f), 0.06f, CrownParts.Timber, 6);
                if (k % 5 == 2)
                {
                    var hand = c + way * (-s.wide * 0.5f - 0.02f) + Vector3.up * 0.98f - o;
                    CrownParts.Pole(g, hand - way * 0.5f, hand + way * 0.05f, 0.022f, CrownParts.Timber, 5);
                    if (k + 5 < treads)
                    {
                        var n = s.At((k + 5.5f) / treads, -s.wide * 0.5f + 0.02f);
                        CrownParts.Line(g, hand, n - o + Vector3.up * (0.98f + (s.high - s.low) * 0.5f / treads), 0.07f, 0.024f, 4);
                    }
                }
                if (s.wide > 1f && k % 9 == 4) CrownParts.Lamp(r, g, c + way * (-s.wide * 0.5f + 0.06f) + Vector3.up * 2f - o, 0.24f, 0.18f);
            }
            all.Add((r, o));
        }
    }

    static void Nets(List<(KitRecipe, Vector3)> all, CrownPlan p)
    {
        for (int i = 0; i < p.nets.Count; i++)
        {
            var n = p.nets[i];
            var (r, g) = New("a net's poles", 800 + i);
            Vector3 o = n.from, d = n.to - n.from, up = Vector3.up * n.high, side = new Vector3(-d.z, 0f, d.x).normalized;
            bool last = i == p.nets.Count - 1 || (p.nets[i + 1].from - n.to).sqrMagnitude > 0.1f;
            foreach (var at in last ? new[] { Vector3.zero, d } : new[] { Vector3.zero })
            {
                CrownParts.Pole(g, at - Vector3.up * 0.6f, at + up + Vector3.up * 0.25f, 0.075f, CrownParts.Cane, 7);
                foreach (float s in new[] { -1f, 1f })
                {
                    var foot = at + side * (s * 1.5f);
                    foot.y = Mathf.Max(at.y - 2.5f, PeakCrown.TopAt(p, new Vector2(o.x + foot.x, o.z + foot.z)) - o.y);
                    CrownParts.Line(g, at + up * 0.94f, foot, 0f, 0.014f, 1);
                }
                CrownParts.Lashed(g, at + up * 0.97f, 0.1f);
            }
            CrownParts.Line(g, up, d + up, 0.1f, 0.018f, 6);
            var low = Vector3.up * 0.5f;
            CrownParts.Gutter(g, low + side * 0.05f, d + Vector3.up * 0.42f + side * 0.05f, 0.09f);
            if (i % 3 == 1) CrownParts.Jar(g, d * 0.5f + side * 0.25f + Vector3.up * (PeakCrown.TopAt(p, new Vector2(o.x + d.x * 0.5f + side.x * 0.25f, o.z + d.z * 0.5f + side.z * 0.25f)) - o.y - 0.03f), 0.6f, 800 + i);
            all.Add((r, o));
            string name = $"{Stirs}net {i}";
            var (c, k) = New(name, 830 + i);
            int across = Mathf.Max(5, Mathf.RoundToInt(d.magnitude / 0.32f)), rows = Mathf.RoundToInt((n.high - 0.65f) / 0.32f);
            Vector3 P(float u, float v) => d * u + Vector3.up * Mathf.Lerp(n.high - 0.4f * u * (1f - u) - 0.03f, 0.6f, v) + side * (0.34f * Mathf.Sin(Mathf.PI * u) * Mathf.Sin(Mathf.PI * v * 0.8f));
            const float thin = 0.009f;
            for (int a = 0; a <= across; a++)
                for (int b = 0; b < rows; b++)
                {
                    float u = a / (float)across;
                    foreach (int lean in new[] { -1, 1 })
                    {
                        float u1 = u + lean / (float)across;
                        if (u1 < -0.001f || u1 > 1.001f) continue;
                        Vector3 q0 = P(u, b / (float)rows), q1 = P(u1, (b + 1f) / rows), w = (d.normalized) * thin;
                        k.Facet(q0 - w, q1 - w, q1 + w, CrownParts.Net);
                        k.Facet(q0 - w, q1 + w, q0 + w, CrownParts.Net);
                        k.Facet(q0 - w, q1 + w, q1 - w, CrownParts.Net);
                        k.Facet(q0 - w, q0 + w, q1 + w, CrownParts.Net);
                    }
                }
            c.soft = true;
            all.Add((c, o));
            Moves(name, "net", n.from, n.to, 0.34f, n.high);
        }
    }

    static void Bowl(List<(KitRecipe, Vector3)> all, CrownPlan p)
    {
        var (r, g) = New("the bowl's rim", 870);
        var o = p.basin;
        const int n = 132;
        for (int k = 0; k < n; k++)
        {
            float a = 360f * (k + 0.5f) / n, t = U(870, k, 9631);
            CrownParts.Block(r, t < 0.3f ? CrownParts.Stone : CrownParts.Pale, CrownParts.Round(Vector3.zero, a, p.basinRound + 0.42f, -0.17f), new Vector3(2f * Mathf.PI * (p.basinRound + 0.8f) / n - 0.015f, 0.42f, 0.95f + 0.12f * t), Quaternion.Euler(0f, a, 0f));
        }
        var (w, h) = New("the bowl's water", 871);
        h.Sheet(96, 1, (i, j) => CrownParts.Round(Vector3.zero, 3.75f * i, (p.basinRound - 0.02f) * (1f - j), 0f), (_, _) => CrownParts.Water, true, true);
        foreach (float a in new[] { 42f, 96f, 140f })
        {
            var q = Quaternion.Euler(0f, a, 0f);
            CrownParts.Block(r, CrownParts.Board, CrownParts.Round(Vector3.zero, a, p.basinRound - 0.6f, 0.1f), new Vector3(1.3f, 0.07f, 2.6f), q);
            foreach (float s in new[] { -0.5f, 0.5f }) CrownParts.Pole(g, CrownParts.Round(Vector3.zero, a, p.basinRound - 1.7f, 0.08f) + q * new Vector3(s, 0f, 0f), CrownParts.Round(Vector3.zero, a, p.basinRound - 1.7f, -1.2f) + q * new Vector3(s, 0f, 0f), 0.06f);
            for (int k = 0; k < 2; k++) CrownParts.Jar(g, CrownParts.Round(Vector3.zero, a + 2.4f, p.basinRound + 0.2f + 0.45f * k, 0.03f), 0.5f - 0.1f * k, 870 + k + (int)a);
        }
        var spout = CrownParts.Round(Vector3.zero, 122f, p.basinRound - 0.1f, -0.02f);
        CrownParts.Gutter(g, spout, CrownParts.Round(Vector3.zero, 122f, p.basinRound + 4.4f, -0.12f), 0.13f);
        all.Add((r, o));
        w.soft = true;
        all.Add((w, o));
    }

    static void Mast(List<(KitRecipe, Vector3)> all, CrownPlan p)
    {
        var at = new Vector2(243.6f, 401.6f);
        var o = new Vector3(at.x, PeakCrown.TopAt(p, at), at.y);
        var (r, g) = New("the signal mast", 880);
        const float high = 15f;
        CrownParts.Pole(g, Vector3.down * 0.6f, Vector3.up * high, 0.2f, CrownParts.Timber, 10);
        for (int k = 0; k < 8; k++) CrownParts.Boulder(g, CrownParts.Round(Vector3.zero, 45f * k, 0.55f, 0.1f), 0.32f, 880 + k);
        foreach (float a in new[] { 40f, 130f, 175f, 290f })
        {
            var foot = CrownParts.Round(Vector3.zero, a, a > 200f ? 4f : 5.5f, 0f);
            foot.y = Mathf.Max(-4f, PeakCrown.TopAt(p, new Vector2(o.x + foot.x, o.z + foot.z)) - o.y);
            CrownParts.Line(g, Vector3.up * high * 0.9f, foot, 0.1f, 0.022f, 4);
        }
        float[] ups = { 13.6f, 10.2f, 6.9f };
        for (int k = 0; k < ups.Length; k++)
        {
            var q = Quaternion.Euler(0f, 72f, 0f);
            float half = 1.5f + 0.35f * k;
            CrownParts.Pole(g, Vector3.up * ups[k] - q * Vector3.right * half, Vector3.up * ups[k] + q * Vector3.right * half, 0.055f);
            CrownParts.Lashed(g, Vector3.up * ups[k], 0.24f);
            string name = $"{Stirs}signal {k}";
            var (c, h) = New(name, 881 + k);
            Vector3 a = Vector3.up * (ups[k] - 0.06f) - q * Vector3.right * (half - 0.1f) + q * Vector3.forward * 0.12f, b = Vector3.up * (ups[k] - 0.06f) + q * Vector3.right * (half - 0.1f) + q * Vector3.forward * 0.12f;
            CrownParts.Hung(h, a, b, 2.5f, k == 1 ? CrownParts.Blue : CrownParts.Cloth, k, 0.05f, CrownParts.Rope);
            c.soft = true;
            all.Add((c, o));
            Moves(name, "cloth", o + a, o + b, 0.55f, 2.5f);
        }
        CrownParts.Line(g, Vector3.up * 13.6f + Vector3.right * 0.24f, new Vector3(0.5f, 1.1f, 0.2f), 0f, 0.016f, 2);
        CrownParts.Line(g, Vector3.up * 10.2f + Vector3.right * 0.26f, new Vector3(0.4f, 1f, 0.35f), 0f, 0.016f, 2);
        all.Add((r, o));
    }

    static void Deck(List<(KitRecipe, Vector3)> all, CrownPlan p)
    {
        var (r, g) = New("the kite deck", 900);
        Vector3 o = new(p.deckAt.x, p.deckLevel, p.deckAt.y), out_ = new(p.deckWay.x, 0f, p.deckWay.y), side = new(out_.z, 0f, -out_.x);
        float W = p.deckWide, D = p.deckOut;
        var q = Quaternion.LookRotation(out_, Vector3.up);
        int planks = Mathf.RoundToInt(W / 0.29f);
        for (int k = 0; k < planks; k++)
        {
            float x = (-0.5f + (k + 0.5f) / planks) * W, t = U(900, k, 9641), end = D + 0.35f * (t - 0.5f);
            CrownParts.Block(r, t < 0.24f ? CrownParts.OldBoard : t > 0.96f ? CrownParts.Pale : CrownParts.Board, side * x + out_ * (end * 0.5f - 0.6f) - Vector3.up * 0.03f, new Vector3(0.24f, 0.06f, end + 1.2f), q);
        }
        foreach (float z in new[] { 0.4f, D * 0.4f, D * 0.72f, D - 0.5f }) CrownParts.Pole(g, side * (-W * 0.53f) + out_ * z - Vector3.up * 0.2f, side * (W * 0.53f) + out_ * z - Vector3.up * 0.2f, 0.14f);
        for (int k = 0; k < 5; k++)
        {
            float x = (-0.5f + k / 4f) * W * 0.94f;
            var root = side * (x * 0.62f);
            CrownParts.Pole(g, side * x + out_ * (D - 0.6f) - Vector3.up * 0.3f, root - out_ * 1.6f - Vector3.up * (9.5f + 1.3f * (k % 2)), 0.17f, CrownParts.Timber, 9);
            CrownParts.Pole(g, side * x + out_ * (D * 0.5f) - Vector3.up * 0.3f, root - out_ * 1.2f - Vector3.up * 5.6f, 0.13f);
            CrownParts.Pole(g, side * x - out_ * 1.8f - Vector3.up * 0.38f, side * x + out_ * D - Vector3.up * 0.36f, 0.12f);
            CrownParts.Lashed(g, side * x + out_ * (D - 0.62f) - Vector3.up * 0.35f, 0.24f, out_);
        }
        foreach (float s in new[] { -1f, 1f })
        {
            for (int k = 0; k < 5; k++)
            {
                var post = side * (s * W * 0.5f) + out_ * (0.3f + 1.9f * k);
                CrownParts.Pole(g, post - Vector3.up * 0.3f, post + Vector3.up * 1.05f, 0.05f);
                if (k > 0) foreach (float y in new[] { 0.55f, 1f }) CrownParts.Line(g, post + Vector3.up * y, post + Vector3.up * y - out_ * 1.9f, 0.05f, 0.022f, 3);
            }
            r.Rail(side * (s * W * 0.5f), side * (s * W * 0.5f) + out_ * 7.9f);
        }
        void Reel(Vector3 at, float big)
        {
            foreach (float s in new[] { -1f, 1f })
            {
                CrownParts.Pole(g, at + side * (s * big) - out_ * big * 0.8f, at + side * (s * big) + Vector3.up * big * 1.5f, 0.055f);
                CrownParts.Pole(g, at + side * (s * big) + out_ * big * 0.8f, at + side * (s * big) + Vector3.up * big * 1.5f, 0.055f);
                CrownParts.Pole(g, at + side * (s * (big + 0.12f)) + Vector3.up * big * 1.4f, at + side * (s * (big + 0.12f)) + Vector3.up * big * 1.4f + out_ * big * 0.6f, 0.035f);
            }
            g.Tube(new[] { at + side * (-big * 0.92f) + Vector3.up * big * 1.4f, at + side * (big * 0.92f) + Vector3.up * big * 1.4f }, _ => big * 0.42f, 12, (_, _) => CrownParts.Rope);
            foreach (float s in new[] { -0.94f, 0.94f }) g.Tube(new[] { at + side * (s * big - 0.03f) + Vector3.up * big * 1.4f, at + side * (s * big + 0.03f) + Vector3.up * big * 1.4f }, _ => big * 0.66f, 14, (i, _) => i % 4 == 0 ? CrownParts.OldBoard : CrownParts.Board);
        }
        Reel(out_ * 6.6f, 0.62f);
        Reel(out_ * 4.4f + side * 3.4f, 0.42f);
        Reel(out_ * 4.2f - side * 3.5f, 0.42f);
        PeakHome.Kite(g, out_ * 2f - side * 3.9f + Vector3.up * 0.8f, q * Quaternion.Euler(-14f, 80f, 0f), 1.7f, 5);
        CrownParts.Basket(g, out_ * 1.4f + side * 4.4f, 0.32f, 0.4f, 2, CrownParts.Cloth);
        CrownParts.Basket(g, out_ * 2.2f + side * 4.5f, 0.26f, 0.34f, 3, CrownParts.Brown);
        CrownParts.Lamp(r, g, side * (W * 0.5f) + out_ * 0.3f + Vector3.up * 1.4f, 0.26f, 0f);
        CrownParts.Lamp(r, g, side * (-W * 0.5f) + out_ * 0.3f + Vector3.up * 1.4f, 0.26f, 0f);
        all.Add((r, o));

        void Flown(string name, Vector3 from, Vector3 way, float line, float size, int seed, string cloth, float much)
        {
            var to = from + way.normalized * line;
            var turn = Quaternion.LookRotation(way.normalized, Vector3.up) * Quaternion.Euler(-22f, 0f, 0f);
            string full = Stirs + name;
            var (k, h) = New(full, seed);
            var c = to;
            if (size > 4f) Great(h, Vector3.zero, turn, size);
            else PeakHome.Kite(h, Vector3.zero, turn, size, seed, cloth);
            k.soft = true;
            all.Add((k, c));
            Moves(full, "kite", from, to, much, line);
            int parts = Mathf.CeilToInt(line / 40f);
            for (int s = 0; s < parts; s++)
            {
                string piece = $"{full}'s line {s}";
                var (l, m) = New(piece, seed);
                Vector3 On(float u) => Vector3.Lerp(from, to, u) - Vector3.up * (line * 0.05f * 4f * u * (1f - u));
                var f = On(s / (float)parts);
                m.Tube(Enumerable.Range(0, 9).Select(j => On((s + j / 8f) / parts) - f).ToArray(), _ => size > 4f ? 0.022f : 0.011f, 4, (_, _) => CrownParts.Rope, null, false);
                l.soft = true;
                all.Add((l, f));
                Moves(piece, "kite", from, to, much, line);
            }
        }
        var wind = new Vector3(0.93f, 0f, -0.36f);
        Flown("the great kite", o + out_ * 6.6f + Vector3.up * 0.9f, wind + Vector3.up * 0.72f, 62f, 9f, 931, null, 3.4f);
        Flown("the blue kite", o + out_ * 4.4f + side * 3.4f + Vector3.up * 0.7f, wind + Vector3.up * 1.05f + side * 0.35f, 46f, 2.6f, 933, CrownParts.Blue, 3f);
        Flown("the white kite", o + out_ * 4.2f - side * 3.5f + Vector3.up * 0.7f, wind + Vector3.up * 0.85f - side * 0.4f, 54f, 2.4f, 934, CrownParts.Cloth, 3.2f);
        var saddle = p.Of(PeakCrown.Saddle).at;
        Flown("the children's kite", new Vector3(saddle.x + 4f, 58.2f, saddle.y + 3f), wind + Vector3.up * 0.9f, 17f, 1.1f, 936, CrownParts.Cloth, 1.4f);

        Vector3 a0 = p.kiteFrom, a1 = p.kiteTo;
        for (int s = 0; s < 3; s++)
        {
            string piece = $"{Stirs}the far line {s}";
            var (l, m) = New(piece, 940 + s);
            Vector3 On(float u) => Vector3.Lerp(a0, a1, u) - Vector3.up * (3.2f * 4f * u * (1f - u));
            var f = On(s / 3f);
            m.Tube(Enumerable.Range(0, 9).Select(j => On((s + j / 8f) / 3f) - f).ToArray(), _ => 0.02f, 4, (_, _) => CrownParts.Rope, null, false);
            for (int k = 0; k < 6; k++)
            {
                var at = On((s + (k + 0.5f) / 6f) / 3f) - f;
                CrownParts.Hung(m, at, at + (a1 - a0).normalized * 0.5f, 0.9f, k % 3 == 0 ? CrownParts.Blue : CrownParts.Cloth, k + s, 0.1f);
            }
            l.soft = true;
            all.Add((l, f));
            Moves(piece, "span", a0, a1, 0.5f, 3.2f);
        }
    }

    static void Great(Grown g, Vector3 at, Quaternion turn, float size)
    {
        Vector3 P(float x, float y, float z = 0f) => at + turn * new Vector3(x, y, z) * size;
        foreach (bool under in new[] { false, true })
            g.Sheet(18, 10, (i, j) =>
            {
                float u = i / 18f * 2f - 1f, v = j / 10f, half = 0.52f - 0.12f * v * v, scoop = 0.1f * u * u + 0.02f * Mathf.Sin(u * 9f) * v;
                return P(u * half, 0.36f - 0.72f * v + 0.07f * (1f - u * u) * (v < 0.5f ? 1f : -1f) * Mathf.Abs(v - 0.5f) * 2f, -scoop);
            }, (i, j) => i is > 7 and < 10 ? CrownParts.Blue : j is 0 or 9 ? CrownParts.Wool : (i / 3 + j / 3) % 4 == 0 ? CrownParts.Wool : CrownParts.Cloth, false, under);
        foreach (float x in new[] { -0.4f, -0.2f, 0f, 0.2f, 0.4f }) CrownParts.Pole(g, P(x, 0.39f, -0.6f * x * x - 0.005f), P(x * 0.94f, -0.39f, -0.6f * x * x - 0.005f), 0.0045f * size, CrownParts.Cane, 5);
        foreach (float y in new[] { 0.3f, 0f, -0.32f })
        {
            CrownParts.Pole(g, P(-0.5f, y, -0.1f), P(0f, y, -0.004f), 0.005f * size, CrownParts.Cane, 5);
            CrownParts.Pole(g, P(0f, y, -0.004f), P(0.5f, y, -0.1f), 0.005f * size, CrownParts.Cane, 5);
        }
        foreach (float x in new[] { -0.36f, 0f, 0.36f })
            foreach (float y in new[] { 0.28f, -0.2f }) CrownParts.Line(g, P(x, y), P(0f, -0.04f, -0.42f), 0f, 0.0018f * size, 1);
        foreach (float x in new[] { -0.3f, 0.3f }) CrownParts.Hung(g, P(x - 0.03f, -0.37f), P(x + 0.03f, -0.37f), size * 0.55f, CrownParts.Blue, 4, 0.2f);
    }

    static void Chair(List<(KitRecipe, Vector3)> all, CrownPlan p)
    {
        foreach (bool end in new[] { false, true })
        {
            var (r, g) = New("the ferry chair's gallows", 950);
            Vector3 at = end ? p.chairTo : p.chairFrom, other = end ? p.chairFrom : p.chairTo, out_ = new Vector3(other.x - at.x, 0f, other.z - at.z).normalized, side = new(out_.z, 0f, -out_.x);
            for (int k = 0; k < 11; k++) CrownParts.Block(r, k % 4 == 1 ? CrownParts.OldBoard : CrownParts.Board, side * (-1.5f + 0.3f * k) - out_ * 0.8f - Vector3.up * 0.04f, new Vector3(0.27f, 0.07f, 3.4f), Quaternion.LookRotation(out_, Vector3.up));
            foreach (float s in new[] { -1f, 1f })
            {
                CrownParts.Pole(g, side * (s * 1.75f) - out_ * 0.4f - Vector3.up * 0.5f, side * (s * 0.5f) + out_ * 0.2f + Vector3.up * 3.9f, 0.15f, CrownParts.Timber, 9);
                CrownParts.Pole(g, side * (s * 1.7f) - out_ * 3.2f - Vector3.up * 0.3f, side * (s * 0.45f) + out_ * 0.1f + Vector3.up * 3.7f, 0.11f);
                CrownParts.Pole(g, side * (s * 1.3f) + out_ * 0.8f - Vector3.up * 0.1f, side * (s * 0.9f) - out_ * 0.4f - Vector3.up * 3.4f, 0.12f);
            }
            CrownParts.Pole(g, -side * 1.1f + out_ * 0.18f + Vector3.up * 3.75f, side * 1.1f + out_ * 0.18f + Vector3.up * 3.75f, 0.13f);
            g.Tube(new[] { -side * 0.09f + out_ * 0.2f + Vector3.up * 3.5f, side * 0.09f + out_ * 0.2f + Vector3.up * 3.5f }, _ => 0.26f, 12, (i, _) => i % 3 == 0 ? CrownParts.Timber : CrownParts.Board);
            CrownParts.Boulder(g, -out_ * 2.6f + side * 2.3f - Vector3.up * 0.2f, 0.7f, 951);
            CrownParts.Line(g, out_ * 0.1f + side * 0.6f + Vector3.up * 3.7f, -out_ * 2.6f + side * 2.3f + Vector3.up * 0.3f, 0f, 0.035f, 2);
            CrownParts.Lamp(r, g, side * 1.05f + out_ * 0.18f + Vector3.up * 3.3f, 0.28f, 0.25f);
            all.Add((r, at));
        }
        string name = Stirs + "the ferry chair";
        var (c, h) = New(name, 960);
        const float wide = 1.3f, deep = 1.05f;
        for (int k = 0; k < 5; k++) c.Box(k == 2 ? CrownParts.OldBoard : CrownParts.Board, new Vector3(-wide * 0.5f + wide * k / 5f, -0.05f, -deep * 0.5f), new Vector3(-wide * 0.5f + wide * (k + 1f) / 5f - 0.02f, 0f, deep * 0.5f));
        c.Box(CrownParts.Board, new Vector3(-wide * 0.5f, 0.4f, deep * 0.12f), new Vector3(wide * 0.5f, 0.46f, deep * 0.5f));
        foreach (float x in new[] { -1f, 1f })
            foreach (float z in new[] { -1f, 1f })
            {
                CrownParts.Pole(h, new Vector3(x * wide * 0.5f, -0.05f, z * deep * 0.5f), new Vector3(x * wide * 0.5f, 0.95f, z * deep * 0.5f), 0.035f);
                CrownParts.Line(h, new Vector3(x * wide * 0.5f, 0.95f, z * deep * 0.5f), new Vector3(0f, 3.05f, 0f), 0f, 0.022f, 1);
                if (z > 0f) for (int k = 0; k < 3; k++) CrownParts.Pole(h, new Vector3(x * wide * 0.5f, 0.35f + 0.28f * k, -deep * 0.5f), new Vector3(x * wide * 0.5f, 0.35f + 0.28f * k, deep * 0.5f), 0.024f, CrownParts.Cane);
            }
        for (int k = 0; k < 3; k++) CrownParts.Pole(h, new Vector3(-wide * 0.5f, 0.35f + 0.28f * k, deep * 0.5f), new Vector3(wide * 0.5f, 0.35f + 0.28f * k, deep * 0.5f), 0.024f, CrownParts.Cane);
        h.Tube(new[] { new Vector3(-0.05f, 3.2f, 0f), new Vector3(0.05f, 3.2f, 0f) }, _ => 0.2f, 12, (_, _) => CrownParts.OldBoard);
        CrownParts.Hung(h, new Vector3(-wide * 0.45f, 0.5f, deep * 0.5f - 0.03f), new Vector3(wide * 0.45f, 0.5f, deep * 0.5f - 0.03f), 0.42f, CrownParts.Blue, 3);
        c.soft = true;
        all.Add((c, p.chairFrom));
        Moves(name, "chair", p.chairFrom, p.chairTo, 1f, 4.5f);
    }

    static void Green(List<(KitRecipe, Vector3)> all, CrownPlan p)
    {
        var s = p.Of(PeakCrown.Saddle);
        const float level = 57f;
        Vector3 o = new(s.at.x, level, s.at.y);
        var (r, g) = New("the children's green", 980);
        float High(Vector3 q) => PeakCrown.TopAt(p, new Vector2(o.x + q.x, o.z + q.z)) - level;
        for (float a = 214f; a < 328f; a += 3.4f)
        {
            if (a is > 262f and < 270f) continue;
            var way = s.Way(a);
            var at = new Vector3(way.x, 0f, way.y) * (s.Rim(way) - 2.6f);
            for (int row = 0; row < 5; row++)
            {
                float t = U(980 + row, (int)(a * 5f), 9651);
                CrownParts.Block(r, t < 0.25f ? CrownParts.Deep : t < 0.7f ? CrownParts.Stone : CrownParts.Pale, at + Vector3.up * (High(at) + 0.1f + 0.235f * row), new Vector3(0.88f + 0.12f * t, 0.23f, 0.56f - 0.05f * row), Quaternion.Euler(0f, a + 5f * (t - 0.5f) + (row % 2) * 1.2f, 0f));
            }
        }
        void Frame(Vector3 at, float yaw)
        {
            var q = Quaternion.Euler(0f, yaw, 0f);
            at.y = High(at);
            foreach (float x in new[] { -1.5f, 1.5f })
                foreach (float z in new[] { -0.8f, 0.8f }) CrownParts.Pole(g, at + q * new Vector3(x, -0.3f, z), at + q * new Vector3(x * 0.92f, 2.5f, 0f), 0.07f);
            CrownParts.Pole(g, at + q * new Vector3(-1.7f, 2.46f, 0f), at + q * new Vector3(1.7f, 2.46f, 0f), 0.075f);
            foreach (float x in new[] { -0.62f, 0.62f })
            {
                float swing = x < 0f ? 0.32f : -0.12f;
                foreach (float e in new[] { -0.2f, 0.2f }) CrownParts.Line(g, at + q * new Vector3(x + e, 2.44f, 0f), at + q * new Vector3(x + e, 0.5f + 0.05f * Mathf.Abs(swing), swing), 0f, 0.014f, 1);
                CrownParts.Block(r, CrownParts.Board, at + q * new Vector3(x, 0.48f + 0.05f * Mathf.Abs(swing), swing), new Vector3(0.5f, 0.045f, 0.2f), q);
            }
        }
        Frame(new Vector3(-7f, 0f, 4.5f), 100f);
        var saw = new Vector3(5.2f, 0f, -6.4f);
        saw.y = High(saw);
        CrownParts.Boulder(g, saw + Vector3.up * 0.15f, 0.36f, 7);
        CrownParts.Between(r, CrownParts.Board, saw + new Vector3(-1.5f, 0.28f, -0.5f), saw + new Vector3(1.5f, 0.66f, 0.5f), 0.28f, 0.06f);
        for (int k = 0; k < 9; k++)
        {
            var at = new Vector3(-6.4f + 0.75f * k, 0f, -4f + 1.6f * Mathf.Sin(k * 0.8f));
            if (Mathf.Abs(at.x) < 1.6f) continue;
            g.Tube(new[] { at + Vector3.up * (High(at) - 0.2f), at + Vector3.up * (High(at) + 0.16f + 0.16f * (k % 3)) }, _ => 0.19f, 9, (_, j) => j == 2 ? CrownParts.Pale : CrownParts.Timber);
        }
        var trough = new Vector3(5.4f, 0f, 13f);
        trough.y = High(trough);
        CrownParts.Block(r, CrownParts.Pale, trough + Vector3.up * 0.26f, new Vector3(2.1f, 0.62f, 0.8f), Quaternion.Euler(0f, 20f, 0f));
        CrownParts.Block(r, CrownParts.Water, trough + Vector3.up * 0.56f, new Vector3(1.8f, 0.05f, 0.52f), Quaternion.Euler(0f, 20f, 0f));
        CrownParts.Pole(g, trough + new Vector3(0.2f, -0.2f, 1f), trough + new Vector3(0.2f, 1.7f, 1f), 0.08f);
        CrownParts.Gutter(g, trough + new Vector3(0.6f, 1.5f, 2.6f), trough + new Vector3(0.1f, 1.02f, 0.2f), 0.08f);
        CrownParts.Jar(g, trough + new Vector3(-1.5f, 0f, 0.2f), 0.6f, 981);
        CrownParts.Jar(g, trough + new Vector3(-1.4f, 0f, -0.3f), 0.46f, 982);
        foreach (var (x, z, yaw, seed, eats) in new[] { (-9f, -2.4f, 70f, 11, true), (-8.2f, -4.6f, 210f, 12, false), (8.6f, 1.6f, 130f, 13, true) })
        {
            var at = new Vector3(x, 0f, z);
            PeakLife.Goat(g, at + Vector3.up * High(at), yaw, seed, eats, seed == 12 ? 0.75f : 1f);
        }
        foreach (float a in new[] { 40f, 150f, 196f })
        {
            var way = s.Way(a);
            var at = new Vector3(way.x, 0f, way.y) * (s.round - 3.4f);
            at.y = High(at);
            CrownParts.Block(r, CrownParts.Pale, at + Vector3.up * 0.4f, new Vector3(1.7f, 0.12f, 0.46f), Quaternion.Euler(0f, a, 0f));
            foreach (float x in new[] { -0.55f, 0.55f }) CrownParts.Block(r, CrownParts.Stone, at + Quaternion.Euler(0f, a, 0f) * new Vector3(x, 0.12f, 0f), new Vector3(0.3f, 0.5f, 0.4f), Quaternion.Euler(0f, a, 0f));
        }
        all.Add((r, o));
    }

    static void Streets(List<(KitRecipe, Vector3)> all, CrownPlan p)
    {
        int seed = 1000;
        var lamps = new List<Vector2>();
        foreach (var w in p.ways)
        {
            seed++;
            float run = 0f;
            for (int i = 1; i < w.line.Length; i++)
            {
                var o = w.line[i - 1];
                var (r, g) = New("steps and flags", seed);
                Vector3 a = w.line[i - 1], b = w.line[i], flat = new(b.x - a.x, 0f, b.z - a.z);
                float l = flat.magnitude, rise = b.y - a.y;
                if (l < 0.05f) continue;
                var way = flat / l;
                var q = Quaternion.LookRotation(way, Vector3.up);
                if (Mathf.Abs(rise) / l > 0.09f)
                {
                    int n = Mathf.Max(1, Mathf.CeilToInt(Mathf.Abs(rise) / 0.19f));
                    for (int k = 0; k < n; k++)
                    {
                        float u0 = k / (float)n, u1 = (k + 1f) / n, y = a.y + rise * (rise > 0f ? u1 : u0), t = U(seed, k + i * 40, 9661);
                        var c = Vector3.Lerp(a, b, (u0 + u1) * 0.5f);
                        r.Add(SolidShape.Box, t < 0.2f ? CrownParts.Stone : CrownParts.Pale, new Vector3(c.x, y - 0.2f + 0.02f, c.z) - o, new Vector3(w.half * 2f + 0.24f * t, 0.4f, l / n + 0.07f), q * Quaternion.Euler(0f, 4f * (t - 0.5f), 0f));
                    }
                }
                else
                {
                    int n = Mathf.RoundToInt(l / 0.62f), across = Mathf.Max(1, Mathf.RoundToInt(w.half * 2f / 0.72f));
                    var side = q * Vector3.right;
                    for (int k = 0; k < n; k++)
                        for (int c = 0; c < across; c++)
                        {
                            float t = U(seed + c * 7, k + i * 40, 9662);
                            if (t < (w.door ? 0.3f : 0.16f)) continue;
                            var at = Vector3.Lerp(a, b, (k + 0.5f) / n) + side * ((c + 0.5f) / across - 0.5f) * (w.half * 2f) + side * 0.1f * (t - 0.5f);
                            r.Add(SolidShape.Box, t < 0.35f ? CrownParts.Stone : t > 0.93f ? CrownParts.Deep : CrownParts.Pale, new Vector3(at.x, at.y - 0.075f + 0.025f * t, at.z) - o, new Vector3(w.half * 2f / across * (0.7f + 0.24f * t), 0.13f, l / n * (0.74f + 0.2f * t)), q * Quaternion.Euler(0f, 16f * (t - 0.5f), 0f));
                        }
                }
                for (; !w.door && run < l; run += 11.5f)
                {
                    float s = seed % 2 == 0 ? 1f : -1f;
                    var at = Vector3.Lerp(a, b, run / l) + q * Vector3.right * (s * (w.half + 0.42f));
                    var flatAt = new Vector2(at.x, at.z);
                    float top = PeakCrown.TopAt(p, flatAt);
                    if (Mathf.Abs(top - at.y) > 1.3f || lamps.Any(x => Vector2.Distance(x, flatAt) < 8f) || Close(p, flatAt)) continue;
                    lamps.Add(flatAt);
                    var foot = new Vector3(at.x, top, at.z) - o;
                    CrownParts.Pole(g, foot - Vector3.up * 0.4f, foot + Vector3.up * 2.55f, 0.07f);
                    CrownParts.Pole(g, foot + Vector3.up * 2.4f, foot + Vector3.up * 2.62f - q * Vector3.right * (s * 0.55f), 0.035f);
                    CrownParts.Boulder(g, foot + new Vector3(0.12f, 0.06f, 0.1f), 0.26f, seed);
                    CrownParts.Lamp(r, g, foot + Vector3.up * 2.2f - q * Vector3.right * (s * 0.5f), 0.29f, 0.24f);
                }
                run = Mathf.Max(0f, run - l);
                all.Add((r, o));
            }
        }
        foreach (string name in new[] { "the looms' street", "round the bowl", "the combs", "the kites" })
        {
            var w = p.ways.First(x => x.name == name);
            Vector3 was = default;
            var stands = new List<(Vector3 at, Vector3 way)>();
            for (int i = 1; i < w.line.Length; i++)
            {
                float l = Vector3.Distance(w.line[i - 1], w.line[i]);
                int n = Mathf.Max(1, Mathf.RoundToInt(l / 5f));
                for (int k = 0; k < n; k++) stands.Add((Vector3.Lerp(w.line[i - 1], w.line[i], (k + 0.5f) / n), new Vector3(w.line[i].x - w.line[i - 1].x, 0f, w.line[i].z - w.line[i - 1].z).normalized));
            }
            foreach (var (stand, way) in stands)
            {
                var side = Quaternion.Euler(0f, 90f, 0f) * way;
                var at = stand + side * (w.half + 0.45f);
                float top = PeakCrown.TopAt(p, new Vector2(at.x, at.z));
                if (Mathf.Abs(top - at.y) > 2f || Close(p, new Vector2(at.x, at.z)))
                {
                    was = default;
                    continue;
                }
                var o = new Vector3(at.x, top, at.z);
                var (r, g) = New("a gutter on its posts", 1090);
                var head = Vector3.up * (Mathf.Max(top, at.y) + 2.35f - top);
                CrownParts.Pole(g, Vector3.down * 0.4f, head + Vector3.up * 0.05f, 0.055f, CrownParts.Cane);
                foreach (float s in new[] { -1f, 1f }) CrownParts.Pole(g, head - Vector3.up * 0.2f, head + side * (s * 0.16f) + Vector3.up * 0.12f, 0.025f, CrownParts.Cane, 5);
                if (was != default && Vector3.Distance(was, o + head) < 9f) CrownParts.Gutter(g, was - o, head, 0.07f);
                was = o + head;
                all.Add((r, o));
            }
        }
    }

    static bool Close(CrownPlan p, Vector2 at)
    {
        foreach (var h in p.houses)
        {
            if (Vector2.Distance(h.at, at) < Mathf.Max(h.wide, h.deep) * 0.5f + 0.5f) return true;
            if (Vector2.Distance(h.Door + h.front * 0.7f, at) < 1.1f) return true;
        }
        return false;
    }

    static void Arrival(List<(KitRecipe, Vector3)> all, CrownPlan p)
    {
        var s = p.Of(PeakCrown.Sill);
        var (r, g) = New("the way from below", 1100);
        var o = new Vector3(s.On(176f, -0.6f).x, 4f, s.On(176f, -0.6f).y);
        Vector3 out_ = new(s.Way(176f).x, 0f, s.Way(176f).y), side = new(out_.z, 0f, -out_.x);
        for (int k = 0; k < 12; k++) CrownParts.Block(r, k % 3 == 1 ? CrownParts.OldBoard : CrownParts.Board, side * (-1.65f + 0.3f * k) + out_ * 0.9f - Vector3.up * 0.04f, new Vector3(0.27f, 0.07f, 3.6f), Quaternion.LookRotation(out_, Vector3.up));
        foreach (float e in new[] { -1f, 1f })
        {
            CrownParts.Pole(g, side * (e * 1.9f) + out_ * 0.2f - Vector3.up * 0.6f, side * (e * 0.6f) + out_ * 2.2f + Vector3.up * 4.4f, 0.16f, CrownParts.Timber, 9);
            CrownParts.Pole(g, side * (e * 1.9f) - out_ * 2.2f - Vector3.up * 0.4f, side * (e * 0.55f) + out_ * 2.1f + Vector3.up * 4.2f, 0.12f);
            CrownParts.Pole(g, side * (e * 1.5f) + out_ * 2.3f - Vector3.up * 0.1f, side * (e * 1f) - out_ * 0.6f - Vector3.up * 4f, 0.13f);
        }
        CrownParts.Pole(g, -side * 1f + out_ * 2.15f + Vector3.up * 4.3f, side * 1f + out_ * 2.15f + Vector3.up * 4.3f, 0.14f);
        g.Tube(new[] { -side * 0.1f + out_ * 2.2f + Vector3.up * 4f, side * 0.1f + out_ * 2.2f + Vector3.up * 4f }, _ => 0.36f, 14, (i, _) => i % 3 == 0 ? CrownParts.Timber : CrownParts.Board);
        CrownParts.Line(g, out_ * 2.55f + Vector3.up * 4f, out_ * 2.55f - Vector3.up * 55f, 0f, 0.035f, 2);
        CrownParts.Line(g, out_ * 1.85f + Vector3.up * 4f, new Vector3(0f, 1f, 0f) - out_ * 2.2f, 0f, 0.035f, 2);
        g.Tube(new[] { -side * 0.8f - out_ * 2.2f + Vector3.up * 1f, side * 0.8f - out_ * 2.2f + Vector3.up * 1f }, _ => 0.34f, 12, (_, _) => CrownParts.Rope);
        foreach (float e in new[] { -1f, 1f })
        {
            CrownParts.Pole(g, side * (e * 0.95f) - out_ * 2.2f - Vector3.up * 0.3f, side * (e * 0.95f) - out_ * 2.2f + Vector3.up * 1.35f, 0.1f);
            for (int k = 0; k < 4; k++) CrownParts.Pole(g, side * (e * 1.1f) - out_ * 2.2f + Vector3.up * 1f, side * (e * 1.1f) - out_ * 2.2f + Vector3.up * 1f + Quaternion.AngleAxis(90f * k + 20f, side) * Vector3.up * 0.8f, 0.03f);
        }
        for (int k = 0; k < 5; k++) CrownParts.Basket(g, side * (2.5f + 0.7f * (k % 2)) - out_ * (0.8f + 0.62f * k), 0.32f, 0.5f, k, k % 2 == 0 ? CrownParts.Wool : CrownParts.Horn);
        for (int k = 0; k < 4; k++) CrownParts.Jar(g, -side * (2.6f + 0.3f * k) - out_ * (1f + 0.4f * k), 0.75f, 1100 + k);
        CrownParts.Lamp(r, g, side * 1f + out_ * 2.15f + Vector3.up * 3.8f, 0.3f, 0.3f);
        all.Add((r, o));
    }

    static void Yards(List<(KitRecipe, Vector3)> all, CrownPlan p)
    {
        int n = 0;
        foreach (var h in p.houses)
        {
            n++;
            var o = new Vector3(h.at.x, h.floor, h.at.y);
            Vector3 front = new(h.front.x, 0f, h.front.y), side = new(h.Across.x, 0f, h.Across.y);
            var (r, g) = New("what lies by a door", 1200 + n);
            float High(Vector3 q)
            {
                float t = PeakCrown.TopAt(p, new Vector2(o.x + q.x, o.z + q.z)) - o.y;
                return float.IsNegativeInfinity(t) ? -99f : t;
            }
            bool Free(Vector3 q, float need)
            {
                var at = new Vector2(o.x + q.x, o.z + q.z);
                if (Mathf.Abs(High(q)) > 0.7f) return false;
                foreach (var w in p.ways)
                    for (int i = 1; i < w.line.Length; i++)
                    {
                        Vector2 a = new(w.line[i - 1].x, w.line[i - 1].z), ab = new Vector2(w.line[i].x, w.line[i].z) - a;
                        if (Vector2.Distance(at, a + ab * Mathf.Clamp01(Vector2.Dot(at - a, ab) / Mathf.Max(1e-4f, ab.sqrMagnitude))) < w.half + need) return false;
                    }
                return p.houses.All(x => Vector2.Distance(x.at, at) > Mathf.Max(x.wide, x.deep) * 0.5f + need * 0.6f);
            }
            void Put(float x, float z, float need, Action<Vector3> draw)
            {
                var q = side * x + front * (h.deep * 0.5f + z);
                if (!Free(q, need)) return;
                q.y = High(q);
                draw(q);
            }
            float e = U(n, 1, 9671) < 0.5f ? -1f : 1f;
            Put(e * 1.5f, 0.45f, 0.28f, q => CrownParts.Jar(g, q, 0.85f, n));
            Put(e * 2f, 0.3f, 0.24f, q => CrownParts.Jar(g, q, 0.6f, n + 1));
            Put(e * 1.95f, 0.85f, 0.2f, q => CrownParts.Jar(g, q, 0.42f, n + 2, CrownParts.Brown));
            Put(-e * 1.6f, 0.4f, 0.3f, q =>
            {
                CrownParts.Block(r, CrownParts.Board, q + Vector3.up * 0.42f, new Vector3(1.1f, 0.07f, 0.34f), Quaternion.LookRotation(front, Vector3.up));
                foreach (float x in new[] { -0.42f, 0.42f }) CrownParts.Block(r, CrownParts.Stone, q + side * x + Vector3.up * 0.18f, new Vector3(0.2f, 0.42f, 0.3f), Quaternion.LookRotation(front, Vector3.up));
            });
            Put(-e * 2.6f, 1f, 0.35f, q =>
            {
                if (n % 3 == 0) for (int k = 0; k < 12; k++) CrownParts.Pole(g, q + side * (0.14f * (k % 4)) + Vector3.up * (0.08f + 0.15f * (k / 4)) - front * 0.4f, q + side * (0.14f * (k % 4)) + Vector3.up * (0.08f + 0.15f * (k / 4)) + front * 0.4f, 0.07f, k % 3 == 0 ? CrownParts.Timber : CityLooks.TreeBark, 6);
                else CrownParts.Basket(g, q, 0.3f, 0.42f, n, n % 3 == 1 ? CrownParts.Wool : CrownParts.Horn);
            });
            for (int k = 0; k < 5; k++)
            {
                float x = 5f * (U(n, k, 9672) - 0.5f), z = 0.6f + 2.6f * U(n, k, 9673);
                Put(x, z, 0.3f, q => CrownParts.Boulder(g, q, 0.12f + 0.2f * U(n, k, 9674), n + k));
            }
            all.Add((r, o));
            if (h.kit == PeakKit.Nest && n % 2 == 0)
            {
                Vector3 a = o - front * (h.deep * 0.42f) + side * (h.wide * 0.62f) + Vector3.up * 1.9f, b = a + side * 0.1f - front * 2.6f + Vector3.up * 0.1f;
                Pennon(all, $"{Stirs}washing {n}", a - side * (h.wide * 0.4f) , b, n);
            }
        }
        var dyer = p.houses.First(x => x.use == "dyer");
        var loom = p.houses.First(x => x.name == "the long loom");
        foreach (var (h, many, long_) in new[] { (dyer, 6, 7.5f), (loom, 5, 6f) })
        {
            Vector3 o = new(h.at.x, h.floor, h.at.y), front = new(h.front.x, 0f, h.front.y), side = new(h.Across.x, 0f, h.Across.y);
            for (int k = 0; k < many; k++)
            {
                string name = $"{Stirs}{h.name} {k}";
                var (c, g) = New(name, 1300 + k);
                float x = (-0.5f + (k + 0.5f) / many) * h.wide, drop = long_ * (0.72f + 0.5f * U(k, 3, 9681));
                Vector3 at = o + side * x - front * (h.deep * 0.5f + 0.62f) - Vector3.up * 0.3f, half = side * (h.wide / many * 0.38f);
                CrownParts.Hung(g, -half, half, drop, h == dyer ? k % 3 == 2 ? CrownParts.Cloth : CrownParts.Blue : k % 4 == 1 ? CrownParts.Brown : CrownParts.Cloth, k, 0.06f, CrownParts.Cane);
                c.soft = true;
                all.Add((c, at));
                Moves(name, "cloth", at - half, at + half, 0.9f, drop);
            }
            var (r, b) = New("a drying beam", 1320);
            CrownParts.Pole(b, side * (-h.wide * 0.54f), side * (h.wide * 0.54f), 0.06f, CrownParts.Cane);
            for (int k = 0; k < 4; k++) CrownParts.Pole(b, side * ((-0.45f + 0.3f * k) * h.wide), side * ((-0.45f + 0.3f * k) * h.wide) + front * 0.7f + Vector3.up * 0.1f, 0.05f);
            all.Add((r, o - front * (h.deep * 0.5f + 0.62f) - Vector3.up * 0.26f));
        }
    }

    static float OffWays(CrownPlan p, Vector2 at)
    {
        float best = float.MaxValue;
        foreach (var s in p.stairs)
            for (int k = 0; k <= 80; k++) best = Mathf.Min(best, Vector2.Distance(at, new Vector2(s.At(k / 80f).x, s.At(k / 80f).z)) - s.wide * 0.5f - 0.5f);
        foreach (var w in p.ways)
            for (int i = 1; i < w.line.Length; i++)
            {
                Vector2 a = new(w.line[i - 1].x, w.line[i - 1].z), ab = new Vector2(w.line[i].x, w.line[i].z) - a;
                best = Mathf.Min(best, Vector2.Distance(at, a + ab * Mathf.Clamp01(Vector2.Dot(at - a, ab) / Mathf.Max(1e-4f, ab.sqrMagnitude))) - w.half);
            }
        return best;
    }

    static float OffHouses(CrownPlan p, Vector2 at) => p.houses.Min(h => Vector2.Distance(h.at, at) - Mathf.Max(h.wide, h.deep) * 0.5f);

    static bool Steep(CrownPlan p, CrownStack s, Vector2 at) => Mathf.Abs(PeakCrown.TopOf(p, s, at + new Vector2(0.3f, 0f)) - PeakCrown.TopOf(p, s, at - new Vector2(0.3f, 0f))) + Mathf.Abs(PeakCrown.TopOf(p, s, at + new Vector2(0f, 0.3f)) - PeakCrown.TopOf(p, s, at - new Vector2(0f, 0.3f))) > 0.36f;

    static void Edges(List<(KitRecipe, Vector3)> all, CrownPlan p)
    {
        foreach (var s in p.stacks)
        {
            const float each = 7.2f;
            for (float from = 0f; from < 360f; from += each * 4f)
            {
                var (r, g) = New("a wall at the edge", 1500 + (int)from);
                var first = s.On(from, -0.95f);
                var o = new Vector3(first.x, PeakCrown.TopAt(p, first), first.y);
                bool any = false;
                for (float a = from; a < from + each * 4f - 0.01f; a += 46f / s.round)
                {
                    int k = Mathf.RoundToInt(a * 7f);
                    var at = s.On(a, -0.95f);
                    var along = new Vector2(Mathf.Cos(a * Mathf.Deg2Rad), -Mathf.Sin(a * Mathf.Deg2Rad)) * 0.42f;
                    var out_ = s.Way(a) * 0.25f;
                    float one = PeakCrown.TopAt(p, at + along + out_), two = PeakCrown.TopAt(p, at - along + out_), high = Mathf.Max(PeakCrown.TopAt(p, at - along - out_), PeakCrown.TopAt(p, at + along - out_)), top = Mathf.Min(PeakCrown.TopAt(p, at), Mathf.Min(one, two));
                    if (high - top > 0.55f) continue;
                    float wall = TestGround.Noise(a / 34f, s.seed, 9801);
                    if (top < -50f || OffWays(p, at) < 0.75f || OffHouses(p, at) < 0.7f || p.nets.Any(n => Vector2.Distance(at, new Vector2(n.from.x, n.from.z)) < 3.4f)) continue;
                    if (Vector2.Distance(at, new Vector2(p.basin.x, p.basin.z)) < p.basinRound + 1.4f || Vector2.Distance(at, p.deckAt) < 7f || s.name == PeakCrown.Saddle) continue;
                    var foot = new Vector3(at.x, top, at.y) - o;
                    if (wall > 0.08f)
                    {
                        int rows = wall > 0.35f ? 4 : 2;
                        for (int row = 0; row < rows; row++)
                        {
                            float t = U(1500 + row, k, 9802);
                            r.Add(SolidShape.Box, t < 0.2f ? CrownParts.Deep : t < 0.65f ? CrownParts.Stone : CrownParts.Pale, foot + Vector3.up * (0.08f + 0.19f * row), new Vector3(0.78f + 0.16f * t, 0.2f, 0.48f - 0.05f * row), Quaternion.Euler(4f * (t - 0.5f), a + 9f * (t - 0.5f) + (row % 2) * 1.5f, 0f));
                        }
                        any = true;
                    }
                    else if (U(s.seed, k, 9803) < 0.3f)
                    {
                        CrownParts.Boulder(g, foot + Vector3.up * 0.04f, 0.18f + 0.34f * U(s.seed, k, 9804), k);
                        any = true;
                    }
                }
                if (any) all.Add((r, o));
            }
            int seed = s.seed * 3;
            for (int k = 0; k < s.round * s.round / 7f; k++)
            {
                float a = 360f * U(seed, k, 9811), d = Mathf.Sqrt(U(seed, k, 9812));
                var at = s.at + s.Way(a) * (s.Rim(s.Way(a)) * d * 0.95f);
                if (OffWays(p, at) < 0.35f || OffHouses(p, at) < 0.4f) continue;
                if (s.name == PeakCrown.Crown && Vector2.Distance(at, new Vector2(p.basin.x, p.basin.z)) < p.basinRound + 1.2f) continue;
                float y = PeakCrown.TopOf(p, s, at);
                if (PeakCrown.TopAt(p, at) > y + 0.01f || Steep(p, s, at)) continue;
                var (r, g) = New("a scatter of stones", seed + k);
                for (int c = 0; c < 4; c++)
                {
                    Vector2 off = new(1.3f * (U(k, c, 9813) - 0.5f), 1.3f * (U(k, c, 9814) - 0.5f));
                    if (Steep(p, s, at + off)) continue;
                    CrownParts.Boulder(g, new Vector3(off.x, PeakCrown.TopOf(p, s, at + off) - y + 0.02f, off.y), c == 0 ? 0.1f + 0.24f * U(k, c, 9815) : 0.05f + 0.09f * U(k, c, 9816), k + c);
                }
                r.soft = true;
                all.Add((r, new Vector3(at.x, y, at.y)));
            }
        }
    }

    static void Plots(List<(KitRecipe, Vector3)> all, CrownPlan p)
    {
        int n = 0;
        foreach (var (stack, dx, dz, wide, deep, yaw) in new[] { (PeakCrown.Sill, 6.5f, -8f, 4.5f, 3f, 30f), (PeakCrown.Weavers, -10.4f, 3.4f, 3f, 3f, 10f), (PeakCrown.Weavers, 2f, 13.4f, 3.4f, 2.6f, 0f), (PeakCrown.Goats, 1f, 12.6f, 4f, 3f, 20f), (PeakCrown.Goats, -10.6f, 3.4f, 3f, 3f, 0f), (PeakCrown.Nets, -6.6f, 10.4f, 3.6f, 2.6f, 25f), (PeakCrown.Crown, 21f, -5f, 5f, 3.4f, 80f), (PeakCrown.Crown, 9f, 24f, 4.4f, 3f, 20f), (PeakCrown.Kites, -9.6f, 8f, 3.4f, 2.8f, 60f), (PeakCrown.Tooth, -2.4f, 5.6f, 2.6f, 2.2f, 10f), (PeakCrown.Shoulder, 3.6f, 5f, 3f, 2.4f, 40f) })
        {
            n++;
            var at = p.Of(stack).at + new Vector2(dx, dz);
            if (OffWays(p, at) < 1.5f || OffHouses(p, at) < 1.3f) continue;
            float y = PeakCrown.TopAt(p, at);
            if (y < -50f) continue;
            var (r, g) = New("a garden in stones", 1600 + n);
            var o = new Vector3(at.x, y, at.y);
            var q = Quaternion.Euler(0f, yaw, 0f);
            float High(Vector3 v) => Mathf.Clamp(PeakCrown.TopAt(p, new Vector2(o.x + v.x, o.z + v.z)) - y, -0.5f, 0.5f);
            foreach (float s in new[] { -1f, 1f })
            {
                for (float x = -wide * 0.5f; x < wide * 0.5f; x += 0.5f)
                {
                    var v = q * new Vector3(x + 0.25f, 0f, s * deep * 0.5f);
                    CrownParts.Boulder(g, v + Vector3.up * (High(v) + 0.12f), 0.27f, (int)(x * 9f) + 40 + n);
                }
                for (float z = -deep * 0.5f; z < deep * 0.5f; z += 0.5f)
                {
                    var v = q * new Vector3(s * wide * 0.5f, 0f, z + 0.25f);
                    CrownParts.Boulder(g, v + Vector3.up * (High(v) + 0.12f), 0.27f, (int)(z * 9f) + 80 + n);
                }
            }
            g.Sheet(6, 5, (i, j) =>
            {
                var v = q * new Vector3((i / 6f - 0.5f) * wide, 0f, (j / 5f - 0.5f) * deep);
                return v + Vector3.up * (0.2f + 0.05f * Mathf.Sin(j * 3.1f));
            }, (_, _) => CityLooks.EarthFloor, false, false);
            g.Sheet(6, 5, (i, j) => q * new Vector3((i / 6f - 0.5f) * wide, 0f, (j / 5f - 0.5f) * deep) + Vector3.up * (0.2f + 0.05f * Mathf.Sin(j * 3.1f)), (_, _) => CityLooks.EarthFloor, false, true);
            int rows = Mathf.RoundToInt(deep / 0.5f), along = Mathf.RoundToInt(wide / 0.34f);
            for (int j = 0; j < rows; j++)
                for (int i = 0; i < along; i++)
                {
                    if (U(n * 40 + j, i, 9821) < 0.14f) continue;
                    var root = q * new Vector3((-0.5f + (i + 0.5f) / along) * (wide - 0.5f), 0f, (-0.5f + (j + 0.5f) / rows) * (deep - 0.5f)) + Vector3.up * 0.2f;
                    float tall = (n + j) % 3 == 0 ? 0.62f : 0.26f;
                    string look = (n + j) % 3 == 0 ? CityLooks.HomeStraw : (n + j) % 3 == 1 ? CityLooks.Herb : CityLooks.LeafLight;
                    for (int k = 0; k < 6; k++)
                    {
                        float a = 1.05f * k + i;
                        Vector3 out_ = new(Mathf.Cos(a), 0f, Mathf.Sin(a)), side = new Vector3(-out_.z, 0f, out_.x) * (tall > 0.5f ? 0.02f : 0.04f), tip = root + out_ * (tall > 0.5f ? 0.08f : 0.17f) + Vector3.up * tall;
                        g.Facet(root - side, tip, root + side, look);
                        g.Facet(root - side, root + side, tip, look);
                    }
                }
            all.Add((r, o));
        }
    }

    static void Pines(List<(KitRecipe, Vector3)> all, CrownPlan p)
    {
        var forms = Enumerable.Range(0, 4).Select(Pine).ToArray();
        void One(Vector2 at, int salt)
        {
            if (Close(p, at) || p.houses.Any(h => Vector2.Distance(h.at, at) < Mathf.Max(h.wide, h.deep) * 0.5f + 1.5f)) return;
            foreach (var w in p.ways)
                for (int i = 1; i < w.line.Length; i++)
                {
                    Vector2 a = new(w.line[i - 1].x, w.line[i - 1].z), ab = new Vector2(w.line[i].x, w.line[i].z) - a;
                    if (Vector2.Distance(at, a + ab * Mathf.Clamp01(Vector2.Dot(at - a, ab) / Mathf.Max(1e-4f, ab.sqrMagnitude))) < w.half + 0.9f) return;
                }
            float y = PeakCrown.TopAt(p, at);
            if (y < -50f) return;
            all.Add((forms[salt % forms.Length], new Vector3(at.x, y - 0.12f, at.y)));
        }
        int n = 0;
        foreach (var s in p.stacks)
        {
            foreach (var (at, round, _) in s.crags)
                for (int k = 0; k < 2; k++)
                {
                    n++;
                    float a = 6.283f * U(n, 1, 9721);
                    One(at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (round * (0.15f + 0.55f * U(n, 2, 9722))), n);
                }
            for (int k = 0; k < 3; k++)
            {
                n++;
                if (U(n, 3, 9723) < 0.4f) continue;
                One(s.On(360f * U(n, 4, 9724), -1.3f), n);
            }
        }
    }

    static KitRecipe Pine(int form)
    {
        var (r, g) = New("a wind pine", 1400 + form);
        float high = 2.6f + 0.75f * form, lean = 0.9f + 0.35f * U(form, 1, 9731);
        var wind = new Vector3(0.93f, 0f, -0.36f);
        Vector3 Trunk(float t) => Vector3.up * (high * (t - 0.12f * t * t)) + wind * (lean * high * 0.32f * t * t) + new Vector3(-0.36f, 0f, -0.93f) * (0.22f * Mathf.Sin(t * 6f + form));
        g.Tube(Enumerable.Range(0, 9).Select(k => Trunk(k / 8f)).ToArray(), t => 0.17f * (1.15f - 0.95f * t), 7, (_, _) => CityLooks.TreeBark, (a, t) => 1f + 0.16f * Mathf.Sin(3f * a + 9f * t));
        void Pad(Vector3 at, float wide, int salt)
        {
            const int sides = 11;
            Vector3 P(int i, int j)
            {
                float a = 2f * Mathf.PI * (i % sides) / sides, u = j / 4f, R = wide * Mathf.Sin(Mathf.PI * Mathf.Clamp01(0.04f + 0.92f * u)) * (0.8f + 0.4f * U(salt, i % sides, 9732));
                return at + new Vector3(Mathf.Cos(a) * R, wide * 0.2f * Mathf.Cos(Mathf.PI * u) * (u < 0.5f ? 1f : 0.45f), Mathf.Sin(a) * R * 0.86f);
            }
            g.Sheet(sides, 4, P, (i, j) => j > 1 ? CityLooks.LeafDeep : U(salt + j, i, 9733) < 0.7f ? CityLooks.Leaf : CityLooks.LeafDeep, true, true);
            for (int k = 0; k < 46; k++)
            {
                float a = 6.283f * U(salt, k, 9734), d = Mathf.Sqrt(U(salt, k, 9735)) * wide;
                Vector3 root = at + new Vector3(Mathf.Cos(a) * d, wide * 0.17f * (1f - d * d / (wide * wide)), Mathf.Sin(a) * d * 0.86f), up = new Vector3(Mathf.Cos(a) * 0.5f * d / wide, 0.8f, Mathf.Sin(a) * 0.5f * d / wide).normalized * (0.16f + 0.12f * U(salt, k, 9736)), side = Vector3.Cross(up, new Vector3(Mathf.Sin(k * 2.4f), 0.2f, Mathf.Cos(k * 2.4f))).normalized * 0.07f;
                string look = k % 4 == 0 ? CityLooks.LeafLight : CityLooks.Leaf;
                g.Facet(root - side, root + up, root + side, look);
                g.Facet(root - side, root + side, root + up, look);
            }
        }
        for (int k = 0; k < 5 + form; k++)
        {
            float t = 0.42f + 0.58f * k / (4f + form), out_ = (1f - 0.55f * t) * high * 0.34f;
            Vector3 from = Trunk(t), way = (wind * 0.75f + new Vector3(Mathf.Cos(2.4f * k + form), 0.16f, Mathf.Sin(2.4f * k + form))).normalized, to = from + way * out_ + Vector3.up * 0.06f;
            if (k == 4 + form) to = from;
            else g.Tube(new[] { from, Vector3.Lerp(from, to, 0.5f) - Vector3.up * 0.05f, to }, u => 0.055f * (1.2f - 0.8f * u), 5, (_, _) => CityLooks.TreeBark);
            Pad(to, high * (0.27f - 0.09f * t) + 0.12f, form * 40 + k);
        }
        r.soft = true;
        return r;
    }

    static void Pennon(List<(KitRecipe, Vector3)> all, string name, Vector3 a, Vector3 b, int seed)
    {
        var (r, g) = New("a washing pole", seed);
        CrownParts.Pole(g, Vector3.zero, b - a, 0.03f, CrownParts.Cane, 5);
        CrownParts.Line(g, (b - a) * 0.96f, Vector3.up * 0.8f, 0f, 0.012f, 1);
        all.Add((r, a));
        var (c, h) = New(name, seed);
        for (int k = 0; k < 3; k++) CrownParts.Hung(h, (b - a) * (0.3f + 0.23f * k), (b - a) * (0.48f + 0.23f * k), 0.7f + 0.35f * U(seed, k, 9691), k == seed % 3 ? CrownParts.Brown : k == 1 ? CrownParts.Cloth : CrownParts.Wool, seed + k);
        c.soft = true;
        all.Add((c, a));
        Moves(name, "cloth", a, b, 0.3f, 1f);
    }
}
