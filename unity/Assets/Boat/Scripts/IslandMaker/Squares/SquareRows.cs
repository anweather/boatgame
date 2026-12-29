using System.Collections.Generic;
using UnityEngine;

// The houses that close a square into a room (#1790, Plaza Mayor's lesson): between its ways in, straight rows of houses shoulder to shoulder stand on its edge where the ground is level and nothing stands, a market's with a covered walk under them behind posts and so set inside its round, which makes a floor too great for its city smaller; and where a lane slips in between two rows, an arch over it. A row turns only at its ends, so the room has walls and corners and is no ring of teeth.
public static class SquareRows
{
    public const float Inside = 5.2f, Deep = 7.4f, PlainDeep = 6f, Shallow = 4.6f, Narrow = 4.7f, Wide = 6f, LongestRow = 23f, BesideTheWay = 0.8f, ArchTo = 2.6f, ArchDeep = 1.1f, LeastRadius = 9f, Behind = 0.7f;

    public static void Lay(SquareLaid l)
    {
        var site = l.site;
        if (!site.rows || site.radius < LeastRadius) return;
        bool walk = site.use == SquareUse.Market;
        float front = site.radius - (walk ? Inside : 0f), deep = walk ? Deep : PlainDeep;
        foreach (var (from, to) in Between(site, front))
        {
            if (site.form != null)
            {
                var turns = new List<float>(site.Turns(from, to));
                for (int e = 1; e < turns.Count; e++) Row(l, front, deep, turns[e - 1], turns[e], walk);
                continue;
            }
            int rows = Mathf.Max(1, Mathf.CeilToInt((to - from) * front / LongestRow));
            for (int k = 0; k < rows; k++) Row(l, front, deep, Mathf.Lerp(from, to, k / (float)rows), Mathf.Lerp(from, to, (k + 1) / (float)rows), walk);
        }
        if (l.Count(SquareKind.Row) == 0) return;
        foreach (var m in site.mouths)
            if (m.half <= ArchTo) Arch(l, m);
    }

    public static IEnumerable<(float from, float to)> Between(SquareSite site, float front)
    {
        var shut = new List<(float at, float half)>();
        foreach (var m in site.mouths)
        {
            var on = m.at + m.inward * Mathf.Max(0f, site.radius - front) - site.at;
            shut.Add((Mathf.Repeat(Mathf.Atan2(on.y, on.x), Mathf.PI * 2f), (m.half + BesideTheWay) / (site.form != null ? Mathf.Max(3f, on.magnitude) : front)));
        }
        shut.Sort((a, b) => a.at.CompareTo(b.at));
        if (shut.Count == 0)
        {
            yield return (0.35f, Mathf.PI * 2f - 0.35f);
            yield break;
        }
        for (int k = 0; k < shut.Count; k++)
        {
            var next = shut[(k + 1) % shut.Count];
            float from = shut[k].at + shut[k].half, to = next.at + (k + 1 == shut.Count ? Mathf.PI * 2f : 0f) - next.half;
            if ((to - from) * front > Narrow) yield return (from, to);
        }
    }

    static void Row(SquareLaid l, float front, float deep, float from, float to, bool walk)
    {
        Vector2 Edge(float at) => l.site.Rim(at, l.site.radius - front);
        Vector2 a = Edge(from), b = Edge(to), along = (b - a).normalized;
        float length = (b - a).magnitude;
        int many = Mathf.Max(1, Mathf.RoundToInt(length / ((Narrow + Wide) * 0.5f)));
        float wide = Mathf.Min(Wide, length / many);
        if (wide < Narrow) return;
        var inward = new Vector2(-along.y, along.x);
        if (Vector2.Dot(l.site.at - a, inward) < 0f) inward = -inward;
        for (int k = 0; k < many; k++)
        {
            SquareOblong On(float back) => new(a + along * ((k + 0.5f) * length / many) - inward * (back * 0.5f), inward, wide, back);
            var on = On(deep);
            if (!Stands(l, on)) on = On(Shallow);
            if (Stands(l, on)) l.things.Add(new SquareThing(SquareKind.Row, on, l.site.seed * 131 + l.things.Count * 17 + 3, walk ? "walk" : null));
        }
    }

    static bool Stands(SquareLaid l, SquareOblong on)
    {
        var doorways = l.streams.FindAll(s => s.half <= SquareLaying.DoorHalf);
        for (int k = 0; k < 81; k++)
        {
            var p = on.At(k % 9 * 0.25f - 1f, k / 9 * 0.25f - 1f);
            if (!l.site.level(p) || doorways.Exists(s => s.Off(p) < 0.3f)) return false;
        }
        if (l.site.mouths.Exists(m => InTheWay(l.site, m, on)) || l.site.stands.Exists(o => on.Meets(o, Behind))) return false;
        return !l.site.stones.Exists(s => on.Off(s.at) < s.round + 2f) && !l.things.Exists(t => t.kind == SquareKind.Row && on.Meets(t.on, -0.6f));
    }

    public static bool InTheWay(SquareSite site, in SquareMouth m, in SquareOblong on)
    {
        var way = new SquareStream(m.at - m.inward * 14f, m.at + m.inward * (site.radius * 0.45f), m.half);
        for (int k = 0; k < 9; k++)
            if (way.Off(on.At(k % 3 - 1f, k / 3 - 1f)) < 0.4f) return true;
        return false;
    }

    static void Arch(SquareLaid l, SquareMouth m)
    {
        float front = l.site.radius - (l.site.use == SquareUse.Market ? Inside : 0f);
        var on = new SquareOblong(m.at + m.inward * (l.site.radius - front - ArchDeep), m.inward, (m.half + BesideTheWay) * 2f + 1f, ArchDeep);
        int beside = l.things.FindAll(t => t.kind == SquareKind.Row && t.on.Meets(on, 1.4f)).Count;
        if (beside < 2) return;
        foreach (var t in l.things)
            if (t.kind == SquareKind.Arch && on.Meets(t.on, 0.5f)) return;
        l.things.Add(new SquareThing(SquareKind.Arch, on, l.site.seed * 7 + 1, null));
    }
}
