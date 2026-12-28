using System.Collections.Generic;
using UnityEngine;

// Where a city on dikes builds its ships (#1794): a dike is too narrow for a slipway, so beside the landing its people raise a hard of earth, Wide along the shore and Deep from the lane behind the yard to the flat the slip runs out over. A lane of the same earth joins its inland end to the street from the landing. Both are kept clear of houses, and the hard is looked for on both sides of it, the nearest place first. The slip itself is laid later, by whoever fits the city out.
public static class BoatHard
{
    public const float Wide = 22f, Deep = 50f, Beside = 0.5f, Every = 4f, Most = 60f, Past = 3f, Lowest = 0.5f, Before = 40f, LaneWide = 8f;
    static readonly float[] Inland = { 0f, 6f, -6f, 12f };

    public static FreshPlot Of(Levelled l)
    {
        if (!DikeGrid.Of(l.Recipe)) return null;
        var quay = l.courts[0];
        Vector2 sea = l.main.districts.seaward, across = new(sea.y, -sea.x);
        for (float off = 0f; off <= Most; off += Every)
            foreach (float back in Inland)
                foreach (float side in new[] { 1f, -1f })
                {
                    float rim = quay.form != null ? quay.form.Reach(across * side) : quay.radius, front = quay.form != null ? quay.form.Reach(sea) : quay.radius;
                    var at = quay.at + across * (side * (rim + Beside + off + Wide * 0.5f)) + sea * (front + Past - back - Deep * 0.5f);
                    var hard = new FreshPlot { type = "hard", at = at, front = -sea, wide = Wide, deep = Deep, y = quay.y };
                    if (Lies(l, hard)) return hard;
                }
        return null;
    }

    public static FreshPlot LaneTo(Levelled l, FreshPlot hard)
    {
        Vector2 inland = hard.front, across = new(inland.y, -inland.x), off = hard.at - l.courts[0].at;
        float aside = Vector2.Dot(off, across), end = Vector2.Dot(off, inland) + (Deep - LaneWide) * 0.5f;
        return new FreshPlot { type = "hard", at = l.courts[0].at + across * (aside * 0.5f) + inland * end, front = inland, wide = Mathf.Abs(aside), deep = LaneWide, y = hard.y };
    }

    public static bool Keeps(FreshPlot hard, FreshPlot lane, SquareOblong box) => box.Meets(Box(hard), 0.3f) || box.Meets(Box(lane), 0.3f) || box.Meets(Run(hard), 0.3f);

    static SquareOblong Box(FreshPlot p) => new(p.at, p.front, p.wide, p.deep);

    static SquareOblong Run(FreshPlot hard) => new(hard.at - hard.front * ((Deep + Before) * 0.5f), hard.front, Wide, Before);

    static bool Lies(Levelled l, FreshPlot hard)
    {
        foreach (var q in Points(Box(hard)))
            if (!l.ground.Holds(q) || l.before[q] < BoardedGround.Level - Lowest || Crossed(l, q)) return false;
        foreach (var q in Points(Run(hard)))
            if (!l.ground.Holds(q) || l.read.land.bed[q] > 0f || Crossed(l, q)) return false;
        return true;
    }

    static IEnumerable<Vector2> Points(SquareOblong box)
    {
        for (float x = -1f; x <= 1f; x += 0.25f)
            for (float y = -1f; y <= 1f; y += 0.2f) yield return box.At(x, y);
    }

    static bool Crossed(Levelled l, Vector2 q) => l.CourtAt(q, 0f) != null || l.ways.Exists(w => w.Nearest(q, out _) < w.half + 1f);
}
