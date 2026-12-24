using System.Collections.Generic;
using UnityEngine;

// What each of the nine peoples keeps on the ordinary islands (#99), one kind each, from what their own pages say: the bone people geese (goose-fat candles), the chalk people sheep (spun wool, cheese), the lashed ships' people hens (the bird their yards already had), the giant's people goats, every one tied down, the cone people the black goats that carry up the Stair, the cliff people geese, the caps' people the giant snails they herd, the grid's people the salt pans' flamingos, and the stilt people ducks. They stand where the farm's own plan put its beasts, wander and feed by day, and go back at dusk.
public sealed class FarmBeasts : Beasts
{
    public const float TiedTo = 3.6f, Wanders = 9f, SnailPace = 0.045f;

    public static AshoreKind KindOf(HomesHand hand) => System.Enum.Parse<AshoreKind>(hand.Keeps);

    static float Pace(AshoreKind k) => k switch { AshoreKind.Snail => SnailPace, AshoreKind.Hen or AshoreKind.Duck => 0.4f, AshoreKind.Flamingo => 0.5f, _ => 0.6f };

    static float Shy(AshoreKind k) => k switch { AshoreKind.Snail => 0f, AshoreKind.Hen or AshoreKind.Duck => 1.6f, AshoreKind.Goose => 1.3f, AshoreKind.Flamingo => 3f, AshoreKind.Sheep => 2.2f, _ => 0.95f };

    public readonly string keeps;

    public FarmBeasts(HomesLaid laid, Vector2 at, int day, float hour)
    {
        middle = laid.middle + at;
        var kind = KindOf(laid.hand);
        keeps = laid.home.name;
        var spots = new List<Vector2>();
        foreach (var s in laid.spots)
            if (System.Array.IndexOf(HomesLaying.Beasts, s.what) >= 0) spots.Add(s.at);
        if (spots.Count == 0) return;
        Vector2 lo = spots[0], hi = spots[0];
        foreach (var s in spots)
        {
            lo = Vector2.Min(lo, s);
            hi = Vector2.Max(hi, s);
        }
        lo -= Vector2.one * (Wanders + 1f);
        hi += Vector2.one * (Wanders + 1f);
        round = (hi - lo).magnitude * 0.5f;
        float room = kind is AshoreKind.Snail ? 1.1f : kind is AshoreKind.Goat or AshoreKind.Sheep ? 0.5f : 0.3f;
        var plan = laid.Plan();
        bool Closed(Vector2 world)
        {
            var p = world - at;
            if (laid.level(p) < 0.25f || laid.ground.Wet(p.x, p.y) && plan.DeckAt(p) < 0.15f) return true;
            foreach (var h in laid.houses)
                if (h.Outside(p) < room) return true;
            foreach (var b in laid.beds)
                if (b.Outside(p) < room * 0.6f) return true;
            foreach (var s in laid.spots)
                if (System.Array.IndexOf(HomesLaying.Beasts, s.what) < 0 && (s.at - p).magnitude < s.reach + room * 0.5f) return true;
            return false;
        }
        big = small = new YardGround(lo + at, hi + at, p => laid.level(p - at), Closed);
        float U(int k, int step, int salt) => Seeded.Unit(laid.home.Seed, day, k * 4096 + step, 9950 + salt);
        for (int k = 0; k < spots.Count; k++)
        {
            var home = big.Nearest(spots[k] + at);
            bool tied = laid.hand.TiesThem;
            var b = new Beast
            {
                kind = kind, name = "a beast of " + keeps, whose = keeps, low = true, salt = Seeded.Unit(laid.home.Seed, k, 9948), shy = Shy(kind), quick = kind == AshoreKind.Flamingo ? 2f : 1.6f,
                tint = kind == AshoreKind.Goat ? laid.hand.KeepsDark ? 0.56f : 0.01f + 0.14f * (k % 2) : Seeded.Unit(laid.home.Seed, k, 9949), size = 0.9f + 0.2f * Seeded.Unit(laid.home.Seed, k, 9947),
                day = new BeastDay(big, big.On(home), Seeded.Unit(laid.home.Seed, k, 9946) * 6.28f),
            };
            if (tied)
            {
                b.stake = big.On(home);
                b.ropeLong = TiedTo + 0.5f;
            }
            all.Add(b);
            var goes = big.Spots(home, tied ? TiedTo : kind == AshoreKind.Snail ? 2.5f : Wanders, 14, laid.home.Seed + k * 31, p => !tied || big.Clear(home, p));
            var d = b.day;
            bool fowl = kind is not (AshoreKind.Goat or AshoreKind.Sheep or AshoreKind.Snail);
            var sleeps = kind == AshoreKind.Snail ? BeastDoes.Stand : fowl ? BeastDoes.Settle : BeastDoes.Lie;
            d.Until((5.6f + 0.5f * U(k, 0, 1)) * hour, sleeps);
            int step = 0;
            while (d.Clock < 18.2f * hour && goes.Count > 0)
            {
                step++;
                d.Go(goes[(int)(U(k, step, 2) * goes.Count * 0.999f)], Pace(kind));
                bool lies = !fowl && kind != AshoreKind.Snail && U(k, step, 3) < 0.14f;
                d.For(lies ? 20f : 6f + 12f * U(k, step, 4), lies ? BeastDoes.Lie : BeastDoes.Feed, d.Facing + 1.5f * (U(k, step, 5) - 0.5f));
            }
            if (kind == AshoreKind.Snail) d.Until(21f * hour, BeastDoes.Stand);
            d.Go(home, Mathf.Max(Pace(kind), kind == AshoreKind.Snail ? SnailPace : 0.5f));
            d.Until(24f * hour, sleeps);
        }
    }

    public override AshorePose Pose(int k, float t)
    {
        var p = base.Pose(k, t);
        if (p.kind != AshoreKind.Snail) return p;
        foreach (var c in crew)
            p.own = Mathf.Max(p.own, 1f - BeastMoves.S(1.4f, 2.6f, (c.feet - p.at).magnitude));
        if (p.go > 0f) p.go = Mathf.Max(0.5f, p.go);
        p.bow = 0.4f * Mathf.Max(0f, p.bow);
        return p;
    }
}
