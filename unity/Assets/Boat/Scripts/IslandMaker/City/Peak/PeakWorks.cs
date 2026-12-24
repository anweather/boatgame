using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// All that stands on the crown of the peak beside its houses (docs/design/studies/city-from-ground/quarters/peak-crown/kinds.md): the rock itself, the rope bridges and what holds them, the stairs of slabs let into a stack, the nets that comb the cloud, the bowl on the summit, the mast that signals to the harbour, the kite deck, the ferry chair, the children's green, steps, lamps, gutters and what people leave lying. What moves in wind is a piece of its own whose name begins with Stirs, and Moving says how each one moves.
public static partial class PeakWorks
{
    public const string Stirs = "stirs ", FerryChair = Stirs + "the ferry chair";
    public const float ChairWide = 1.3f, ChairDeep = 1.05f, ChairSags = 4.5f;

    static float U(int seed, int k, int salt) => CrownParts.U(seed, k, salt);

    static (KitRecipe r, Grown g) New(string type, int seed = 1)
    {
        var r = new KitRecipe("plain", type, BuildingRole.Street, true, 1f, 1f, seed);
        r.Begin(KitPart.Beam, CrownParts.Timber);
        return (r, new Grown(r) { thrifty = true });
    }

    public static readonly List<PlaceStir> Moving = new();
    static readonly object held = new();

    static void Moves(string piece, string kind, Vector3 from, Vector3 to, float much, float high = 1f) => Moving.Add(new PlaceStir(piece, kind, from, to, much, high));

    public static List<(KitRecipe, Vector3)> All(CrownPlan p, bool rock = true)
    {
        lock (held)
        {
            Moving.Clear();
            var all = new List<(KitRecipe, Vector3)>();
            if (rock) foreach (var s in p.stacks) all.AddRange(CrownRock.Made(s, at => PeakCrown.TopOf(p, s, at), p.cuts[s.name]));
            for (int i = 0; i < p.bridges.Count; i++) Bridge(all, p, p.bridges[i], i);
            foreach (var s in p.stairs) Stair(all, p, s);
            Nets(all, p);
            Bowl(all, p);
            Mast(all, p);
            KiteDeck(all, p);
            Chair(all, p);
            Green(all, p);
            Streets(all, p);
            if (rock) Arrival(all, p);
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
                if (wall) tie = foot + out_ * 3.4f + Vector3.up * 4.8f;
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

    static void HandRope(Grown g, CrownStair s, int k, Vector3 c, Vector3 o, Vector3 way)
    {
        int treads = s.Treads;
        var hand = c + way * (-s.wide * 0.5f - 0.02f) + Vector3.up * 0.98f - o;
        CrownParts.Pole(g, hand - way * 0.5f, hand + way * 0.05f, 0.022f, CrownParts.Timber, 5);
        if (k + 5 >= treads) return;
        var n = s.At((k + 5.5f) / treads, -s.wide * 0.5f + 0.02f);
        CrownParts.Line(g, hand, n - o + Vector3.up * (0.98f + (s.high - s.low) * 0.5f / treads), 0.07f, 0.024f, 4);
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
                if (k % 5 == 2) HandRope(g, s, k, c, o, way);
                if (s.wide > 1f && k % 9 == 4) CrownParts.Lamp(r, g, c + way * (-s.wide * 0.5f + 0.06f) + Vector3.up * 2f - o, 0.24f, 0.18f);
            }
            all.Add((r, o));
        }
    }

    static void Woven(Grown k, Vector3 d, Vector3 side, float high)
    {
        k.shown = GrownShown.Whole;
        Woven(k, d, side, high, 0.32f, 0.009f);
        k.shown = GrownShown.Plain;
        Woven(k, d, side, high, 1.05f, 0.022f);
        k.shown = GrownShown.Always;
    }

    static void Woven(Grown k, Vector3 d, Vector3 side, float high, float mesh, float thin)
    {
        int across = Mathf.Max(4, Mathf.RoundToInt(d.magnitude / mesh)), rows = Mathf.RoundToInt((high - 0.65f) / mesh);
        Vector3 P(float u, float v) => d * u + Vector3.up * Mathf.Lerp(high - 0.4f * u * (1f - u) - 0.03f, 0.6f, v) + side * (0.34f * Mathf.Sin(Mathf.PI * u) * Mathf.Sin(Mathf.PI * v * 0.8f));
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
            Woven(k, d, side, n.high);
            c.soft = true;
            all.Add((c, o));
            Moves(name, "net", n.from, n.to, 0.34f, n.high);
        }
    }
}
