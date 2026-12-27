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
            int rows = Mathf.Max(1, Mathf.CeilToInt((to - from) * front / LongestRow));
            for (int k = 0; k < rows; k++) Row(l, front, deep, Mathf.Lerp(from, to, k / (float)rows), Mathf.Lerp(from, to, (k + 1) / (float)rows), walk);
        }
        if (l.Count(SquareKind.Row) == 0) return;
        foreach (var m in site.mouths)
            if (m.half <= ArchTo) Arch(l, m);
    }

    static IEnumerable<(float from, float to)> Between(SquareSite site, float front)
    {
        var shut = new List<(float at, float half)>();
        foreach (var m in site.mouths)
        {
            var on = m.at + m.inward * Mathf.Max(0f, site.radius - front) - site.at;
            shut.Add((Mathf.Repeat(Mathf.Atan2(on.y, on.x), Mathf.PI * 2f), (m.half + BesideTheWay) / front));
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
        Vector2 Edge(float at) => l.site.at + new Vector2(Mathf.Cos(at), Mathf.Sin(at)) * front;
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

    static bool Stands(SquareLaid l, in SquareOblong on)
    {
        for (float a = -1f; a <= 1f; a += 0.25f)
            for (float f = -1f; f <= 1f; f += 0.25f)
            {
                var p = on.At(a, f);
                if (!l.site.level(p)) return false;
                foreach (var s in l.streams)
                    if (s.half <= SquareLaying.DoorHalf && s.Off(p) < 0.3f) return false;
            }
        foreach (var m in l.site.mouths)
        {
            var way = new SquareStream(m.at - m.inward * 14f, m.at + m.inward * (l.site.radius * 0.45f), m.half);
            foreach (float x in new[] { -1f, 0f, 1f })
                foreach (float z in new[] { -1f, 0f, 1f })
                    if (way.Off(on.At(x, z)) < 0.4f) return false;
        }
        foreach (var o in l.site.stands)
            if (on.Meets(o, Behind)) return false;
        foreach (var (stone, round) in l.site.stones)
            if (on.Off(stone) < round + 2f) return false;
        foreach (var t in l.things)
            if (t.kind == SquareKind.Row && on.Meets(t.on, -0.6f)) return false;
        return true;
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
