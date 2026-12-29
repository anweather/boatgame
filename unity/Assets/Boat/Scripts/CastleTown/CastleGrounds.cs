using UnityEngine;

// What the castle town's people laid or trod between their streets (#1824): the wall's own lane, the castle's drive and yards, the quay, and the fields beyond.
public static class CastleGrounds
{
    static readonly CastleLine[] Drives =
    {
        new(new[] { new Vector2(-144f, 0f), new Vector2(-322f, 0f) }),
        new(new[] { new Vector2(-226f, 0f), new Vector2(-226f, 66f) }),
        new(new[] { new Vector2(-168f, 0f), new Vector2(-166f, -74f) }),
        new(new[] { new Vector2(-190f, 0f), new Vector2(-190f, 46f) }),
        new(new[] { new Vector2(-316f, 0f), new Vector2(-312f, 66f), new Vector2(-346f, 116f), new Vector2(-300f, 122f), new Vector2(-250f, 108f), new Vector2(-226f, 66f) }),
        new(new[] { new Vector2(-316f, 0f), new Vector2(-312f, -66f), new Vector2(-346f, -116f), new Vector2(-300f, -99f), new Vector2(-240f, -106f), new Vector2(-166f, -98f) }),
    };

    public static (float setts, float flags, float earth, float field) Laid(CastlePlan plan, Vector2 p, float setts, float flags, float earth, float field)
    {
        if (plan.InHold(p))
        {
            earth = Mathf.Max(earth, 4.6f - plan.holdWall.Off(p));
            setts = Mathf.Max(setts, 4.4f - Drives[0].Off(p));
            for (int k = 1; k < Drives.Length; k++) earth = Mathf.Max(earth, 2.3f - Drives[k].Off(p));
            Vector2 yard = p - CastleWard.StableYard, line = p - CastleWard.RangeLine, front = p - (plan.middle + new Vector2(50f, 0f));
            earth = Mathf.Max(earth, Mathf.Min(16f - Mathf.Abs(yard.x), 11.5f - Mathf.Abs(yard.y)));
            earth = Mathf.Max(earth, Mathf.Min(3.4f - Mathf.Abs(line.x), 19f - Mathf.Abs(line.y)));
            flags = Mathf.Max(flags, Mathf.Min(9f - Mathf.Abs(front.x), 27f - Mathf.Abs(front.y)));
        }
        else if (plan.InTown(p)) earth = Mathf.Max(earth, 4.6f - plan.townWall.Off(p) + (CastleNoise.Rolling(p, 9f, 3) - 0.3f) * 3f);
        if (p.x > 428f && p.x < 490f && Mathf.Abs(p.y) < 104f) setts = Mathf.Max(setts, Mathf.Min(p.x - 452f, Mathf.Min(490f - p.x, p.y < 14f ? p.y + 86f : 74f - p.y)));
        foreach (var plot in plan.plots)
        {
            Vector2 by = p - plot.at;
            if (by.sqrMagnitude > 500f) continue;
            float out_ = Mathf.Max(Mathf.Abs(Vector2.Dot(by, plot.Side)) - plot.wide * 0.5f, Mathf.Abs(Vector2.Dot(by, plot.facing)) - plot.deep * 0.5f);
            earth = Mathf.Max(earth, 1.3f - out_ + (CastleNoise.Rolling(p, 5f, 4) - 0.5f) * 2.4f);
        }
        return (setts, flags, earth, Field(plan, p));
    }

    public static float Field(CastlePlan plan, Vector2 p)
    {
        if (p.y > -164f || plan.InTown(p)) return -4f;
        float least = CastleTrees.Cleared(plan, p) - 15f;
        if (least < -4f) return -4f;
        foreach (var w in plan.ways)
            if (w.track) least = Mathf.Min(least, w.line.Off(p) - w.half - 1.6f);
        float orchard = Mathf.Max(Mathf.Abs(p.x - 230f) - 40f, Mathf.Abs(p.y + 223f) - 24f), strip = Mathf.Abs(Mathf.Repeat(p.x / 34f, 1f) - 0.5f) * 34f, across = Mathf.Abs(Mathf.Repeat(p.y / 52f, 1f) - 0.5f) * 52f;
        least = Mathf.Min(least, Mathf.Min(orchard, Mathf.Min(16.3f - strip, 25.2f - across)));
        foreach (var plot in plan.plots)
            if (plot.use == CastlePlan.Use.Poor) least = Mathf.Min(least, (p - plot.at).magnitude - 10f);
        return least;
    }
}
