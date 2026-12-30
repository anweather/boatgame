using System.Collections.Generic;
using UnityEngine;

// The castle town's own sheep, dogs and hens as beasts that live (#1824, Beasts): each where the town's plan has it, going by day between the few spots about it that are free (CastleKept) and lying down at night in its own place. Laid for the day from the seed, so every machine has the same.
public sealed class CastleHerd : Beasts
{
    const float Rises = 5.9f, Rests = 19f, Aside = 0.4f, Over = 0.03f;

    public CastleHerd(IReadOnlyList<CastleBeast> kept, System.Func<Vector2, float> height, Vector2 at, int seed, int day, float hour)
    {
        middle = at;
        round = 520f;
        float High(Vector2 p) => height(p - at) + Over;
        for (int k = 0; k < kept.Count; k++)
        {
            var b = kept[k];
            var home = new Vector2(b.at.x + at.x, b.at.z + at.y);
            var spots = new List<Vector2>();
            foreach (var s in b.spots) spots.Add(new Vector2(s.x + at.x, s.z + at.y));
            Add(k, b, home, spots, High, seed, day, hour);
        }
        if (all.Count > 0) big = small = all[0].own;
    }

    static bool Beside(Vector2 p, Vector2 home, List<Vector2> spots)
    {
        if ((p - home).sqrMagnitude < 0.6f * 0.6f) return true;
        foreach (var s in spots)
        {
            Vector2 d = s - home;
            if ((p - home - d * Mathf.Clamp01(Vector2.Dot(p - home, d) / Mathf.Max(1e-4f, d.sqrMagnitude))).sqrMagnitude < Aside * Aside) return true;
        }
        return false;
    }

    void Add(int k, CastleBeast b, Vector2 home, List<Vector2> spots, System.Func<Vector2, float> high, int seed, int day, float hour)
    {
        Vector2 lo = home - Vector2.one, hi = home + Vector2.one;
        foreach (var s in spots) (lo, hi) = (Vector2.Min(lo, s - Vector2.one), Vector2.Max(hi, s + Vector2.one));
        var ground = new YardGround(lo, hi, high, p => !Beside(p, home, spots));
        float U(int step, int salt) => Seeded.Unit(seed, day, k * 4096 + step, 18260 + salt);
        bool hen = b.kind == CastleBeastKind.Hen, sheep = b.kind == CastleBeastKind.Sheep;
        var one = new Beast
        {
            kind = hen ? k % 9 == 0 ? AshoreKind.Cock : AshoreKind.Hen : sheep ? AshoreKind.Sheep : AshoreKind.Dog, name = "a beast of the castle town", low = true, salt = Seeded.Unit(seed, k, 18261), tint = Seeded.Unit(seed, k, 18262), size = 0.92f + 0.16f * Seeded.Unit(seed, k, 18263),
            shy = hen ? 1.5f : sheep ? 2.2f : 0.7f, quick = hen ? 1.8f : 1.4f, own = ground, day = new BeastDay(ground, ground.On(home), b.turn * Mathf.Deg2Rad),
        };
        all.Add(one);
        var d = one.day;
        var sleeps = hen ? BeastDoes.Settle : BeastDoes.Lie;
        d.Until((Rises + 0.8f * U(0, 1)) * hour, sleeps);
        float pace = hen ? 0.4f : sheep ? 0.5f : 1.1f;
        for (int step = 1; d.Clock < Rests * hour && spots.Count > 0; step++)
        {
            d.Go(spots[(int)(U(step, 2) * spots.Count * 0.999f)], pace);
            float dice = U(step, 3);
            if (hen || sheep && dice > 0.12f) d.For(6f + 14f * U(step, 4), BeastDoes.Feed, d.Facing + 1.6f * (U(step, 5) - 0.5f));
            else if (b.lies || dice > 0.45f) d.For(50f + 110f * U(step, 4), BeastDoes.Lie);
            else d.For(12f + 20f * U(step, 4), dice > 0.25f ? BeastDoes.Sit : BeastDoes.Stand);
        }
        if (d.Clock < Rests * hour) d.Until(Rests * hour, hen ? BeastDoes.Feed : BeastDoes.Lie);
        else d.Go(home, pace);
        d.Until(24f * hour, sleeps);
    }
}
