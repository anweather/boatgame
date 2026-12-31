// The boards of a plank walk laid on its beams (brief 700): along it where it runs straight, three or four side by side with a finger's gap or two between them, each over two or three beams; across it on two runners where it goes round a bend and on the stage at its end; one of them newer, one split, one tied on with rope.
using System.Collections.Generic;
using UnityEngine;

public sealed partial class PlankWalk
{
    public float BeamTop(in PlankBeam beam, float off) => beam.up - beam.droop * Mathf.Clamp01((off - beam.root) / (beam.tip - beam.root));

    void Boards()
    {
        int from = 0;
        for (int k = 1; k <= beams.Count; k++)
        {
            if (k < beams.Count && !Between(beams[k - 1].along, beams[k].along)) continue;
            Stretch(from, k - 1);
            from = k;
        }
        for (int k = 0; k < beams.Count; k++)
        {
            var beam = beams[k];
            beam.tip = Mathf.Max(beam.tip, Outer(beam.along) + 0.05f);
            beams[k] = beam;
        }
        Mark(BoardKind.Newer, length * 0.13f);
        Mark(BoardKind.Split, length * 0.44f);
        Mark(BoardKind.Roped, length * 0.76f);
    }

    bool Between(float a, float b)
    {
        foreach (var (from, to) in hewn)
            if (a <= from && b >= to) return true;
        return false;
    }

    void Mark(BoardKind kind, float along)
    {
        int best = -1;
        float least = float.MaxValue;
        for (int k = 0; k < boards.Count; k++)
        {
            if (boards[k].kind != BoardKind.Old || boards[k].last - boards[k].first < 2 && kind != BoardKind.Newer) continue;
            float d = Mathf.Abs((boards[k].from + boards[k].to) * 0.5f - along) + 0.6f * U(k, 15);
            if (d < least) (least, best) = (d, k);
        }
        if (best < 0) return;
        var b = boards[best];
        b.kind = kind;
        boards[best] = b;
    }

    bool Bends(int k) => Mathf.Abs(line.Turns(beams[k].along, 3f)) > CornerTurns * 2.2f || beams[k].along > length - EndRuns + 0.4f;

    void Stretch(int from, int to)
    {
        int k = from;
        while (k < to)
        {
            int end = k + 1;
            bool bends = Bends(k) || Bends(k + 1);
            while (end < to && (Bends(end) || Bends(end + 1)) == bends) end++;
            if (bends) Across(k, end);
            else Along(k, end);
            k = end;
        }
    }

    void Along(int from, int to)
    {
        for (int k = from; k < to;)
        {
            int end = Mathf.Min(to, k + (U(k, 19) < 0.6f ? 2 : 3));
            if (to - end == 1) end = to - k > 3 ? end - 1 : to;
            Bay(k, end);
            k = end;
        }
    }

    void Bay(int a, int b)
    {
        float oa = Outer(beams[a].along), ob = Outer(beams[b].along), sa = beams[a].along + (a == 0 || Hewn(beams[a].along - 0.4f) ? -0.12f : 0.012f), sb = beams[b].along + (b == beams.Count - 1 || Hewn(beams[b].along + 0.4f) ? 0.043f : -0.012f), foot = float.MinValue;
        Straight(a, b, oa, ob);
        for (float s = beams[a].along; s <= beams[b].along; s += 0.2f) foot = Mathf.Max(foot, Foot(s) - Outer(s));
        Vector2 from = new(oa, oa - LaneWide * (0.74f + 0.5f * U(a * 7, 18))), to = new(ob, ob - LaneWide * (0.74f + 0.5f * U(a * 7, 18)));
        for (int lane = 1; lane < 9; lane++)
        {
            from.y = Mathf.Max(from.y, oa + foot + 0.02f);
            to.y = Mathf.Max(to.y, ob + foot + 0.02f);
            if (Mathf.Min(from.x - from.y, to.x - to.y) < Narrowest) return;
            Lay(a, b, sa, sb, from, to, lane);
            float ga = Gap(a, lane), gb = Gap(a + 40, lane), wide = LaneWide * (0.74f + 0.5f * U(a * 7 + lane, 18));
            (from, to) = (new Vector2(from.y - ga, from.y - ga - wide), new Vector2(to.y - gb, to.y - gb - wide));
        }
    }

    float Gap(int end, int lane) => Mathf.Lerp(GapLeast, GapMost, U(end * 11 + lane, 20) * U(end * 11 + lane, 42));

    void Straight(int a, int b, float oa, float ob)
    {
        Vector3 pa = line.Place(beams[a].along, 0f, oa), pb = line.Place(beams[b].along, 0f, ob);
        for (int n = 0; n <= 24; n++)
        {
            var near = line.Near(Vector3.Lerp(pa, pb, n / 24f));
            int k = Mathf.RoundToInt(near.x / Step);
            if (Mathf.Abs(k * Step - near.x) < 0.13f && k >= 0 && k < outer.Length) outer[k] = near.y;
        }
    }

    void Lay(int a, int b, float sa, float sb, Vector2 from, Vector2 to, int lane)
    {
        bool parted = b - a > 1 && U(a * 13 + lane, 21) < 0.35f;
        if (!parted)
        {
            Laid(a, b, sa, sb, from, to, lane);
            return;
        }
        int m = a + 1 + (int)((b - a - 1) * 0.999f * U(a * 13 + lane, 43));
        float share = Mathf.InverseLerp(sa, sb, beams[m].along);
        var middle = Vector2.Lerp(from, to, share);
        Vector3 pa = line.Place(sa, 0f, from.x), pb = line.Place(sb, 0f, to.x);
        middle -= Vector2.one * (middle.x - line.Near(Vector3.Lerp(pa, pb, share)).y);
        Laid(a, m, sa, beams[m].along - 0.008f, from, middle, lane);
        Laid(m, b, beams[m].along + 0.008f, sb, middle, to, lane);
    }

    void Laid(int a, int b, float sa, float sb, Vector2 from, Vector2 to, int lane)
    {
        float ma = (from.x + from.y) * 0.5f, mb = (to.x + to.y) * 0.5f, thick = 0.036f + 0.02f * U(a * 17 + lane, 44), lifts = 0.012f * U(a * 19 + lane, 23);
        boards.Add(new PlankBoard
        {
            a = line.Place(sa, BeamTop(beams[a], ma) + thick * 0.5f + lifts, ma), b = line.Place(sb, BeamTop(beams[b], mb) + thick * 0.5f + 0.01f * U(b * 19 + lane, 24), mb),
            wideA = new Vector2(from.y - ma, from.x - ma), wideB = new Vector2(to.y - mb, to.x - mb), thick = thick, own = U(boards.Count, 25), from = sa, to = sb, offA = ma, offB = mb, kind = BoardKind.Old, first = a, last = b,
        });
    }

    void Across(int from, int to)
    {
        float s = beams[from].along + 0.02f, end = beams[to].along - 0.02f + (to == beams.Count - 1 ? 0.08f : 0f);
        int k = from;
        for (int n = 0; s < end - 0.08f; n++)
        {
            float outer = Outer(s), bends = 1f + Mathf.Abs(line.Turns(s, 1f)) * outer, wide = Mathf.Min(0.17f + 0.13f * U(from * 31 + n, 26), end - s), gap = Mathf.Lerp(GapLeast, GapMost * 0.8f, U(from * 31 + n, 27));
            if (end - s - wide - gap < 0.13f) wide = end - s;
            float middle = s + wide * 0.5f, i = Mathf.Max(Foot(middle), Mathf.Max(Foot(s), Foot(s + wide))) + 0.02f + 0.05f * U(from * 31 + n, 28), o = Outer(middle) + 0.16f * (U(from * 31 + n, 29) - 0.35f), thick = 0.034f + 0.016f * U(from * 31 + n, 30);
            while (k < to - 1 && beams[k + 1].along < middle) k++;
            float t = Mathf.InverseLerp(beams[k].along, beams[k + 1].along, middle), y = Read(up, middle) + RunnerThick + thick * 0.5f;
            boards.Add(new PlankBoard
            {
                a = line.Place(middle, y - Mathf.Lerp(beams[k].droop, beams[k + 1].droop, t) * 0.1f, i), b = line.Place(middle, y - Mathf.Lerp(beams[k].droop, beams[k + 1].droop, t), o),
                wideA = new Vector2(-wide * 0.5f, wide * 0.5f), wideB = new Vector2(-wide * 0.5f, wide * 0.5f) * (1f + 0.1f * (U(from * 31 + n, 31) - 0.5f)), thick = thick, own = U(boards.Count, 25), from = s, to = s + wide, offA = i, offB = o, kind = BoardKind.Across, first = k, last = k + 1,
            });
            s += wide + gap;
        }
    }
}
