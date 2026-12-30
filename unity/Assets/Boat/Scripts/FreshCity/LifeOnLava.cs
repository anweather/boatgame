using System.Collections.Generic;
using UnityEngine;

// What grows on a volcano before its city (#1807). It rests on how lava is grown over in Hawaii: a new flow bears lichen first, then sword fern and a few ohia in its cracks, and only where rain and hundreds of years have made soil a wood of ohia with tree ferns under it; a flow leaves islands of the old wood standing that it went round (kipuka). So the ground's age is asked first (Aged: tongues of young lava from the top down), then rain that runs together, lee and height. Goats keep the level ash open; geese crop it by the water. The few great old things are ohia trees the lava went round. What people do with it is Kona's: breadfruit on the lower slopes, low walls of field stones between the plots.
public sealed class LifeOnLava : LandLife
{
    public const float TongueWide = 58f, Follows = 0.13f, RoundTheTop = 235f, YoungFrom = 0.46f, YoungTo = 0.62f, CinderFrom = 0.62f, CinderTo = 0.85f;
    public const float FaceSlope = 0.85f, WoodFrom = 0.44f, FernFrom = 0.3f, AshSlope = 0.3f, GoatsKeep = 0.34f, SedgeWet = 0.92f, SedgeSlope = 0.1f, OldFrom = 0.72f;

    public override Grows WorksBy => Grows.Wood;

    public override float WorksWant => 3f;

    public override string WorksBecause => "by the ohia wood, for forges eat charcoal";

    public override string OldName => "the old ohia";

    public override string OldStreet => "Ohia Street";

    public override string OldWhy => "from the market to the great ohia the lava went round: ";

    public override string Beaten => ", where goats had trodden it";

    public override string MeadowIs => "the old ash, deep and grown with grass, which no lava has covered since";

    public override string Spares => "the tallest of the ohia wood the terraces were cleared from, spared for its flowers";

    public override int OfAReason => 4;

    public override float OldApart => 70f;

    public override float TrackNoWorse => 1.3f;

    public override float TrackNoSteeper => 0.05f;

    public override float TrackFollowed => 0.5f;

    public override float SteepestTrack => 0.52f;

    public override float SaltKills => 0.7f;

    public override void Readied(LivingLand l)
    {
        int top = 0;
        for (int c = 0; c < l.Land.v.Length; c++)
            if (l.Land.v[c] > l.Land.v[top]) top = c;
        Vector2 summit = l.Land.At(top);
        float peak = l.Land.v[top];
        l.own = l.Land.Like();
        for (int c = 0; c < l.own.v.Length; c++)
        {
            var off = l.Land.At(c) - summit;
            if (l.Land.v[c] <= 0f) continue;
            float young = IslandShape.Edge(YoungFrom, YoungTo, GrownLand.Drift(l.Seed + 11, off.normalized * RoundTheTop + off * Follows, TongueWide));
            l.own.v[c] = (1f - young) * (1f - IslandShape.Edge(CinderFrom, CinderTo, l.Land.v[c] / peak));
        }
    }

    static float Worth(LivingLand l, int c) => l.own.v[c] * 0.42f + l.wet.v[c] * 0.3f + l.read.shelter.v[c] * 0.2f + (l.Drift(l.Land.At(c)) - 0.5f) * 0.3f - l.salt.v[c] * 0.45f - Mathf.Max(0f, l.read.ridge.v[c]) * 0.01f - Mathf.Max(0f, l.read.slope.v[c] - 0.5f) * 0.4f;

    public override Grows Best(LivingLand l, int c)
    {
        float slope = l.read.slope.v[c], old = l.own.v[c];
        if (slope > FaceSlope || old < 0.12f && l.wet.v[c] < 0.62f) return Grows.Bare;
        if (slope < SedgeSlope && l.wet.v[c] > SedgeWet && l.salt.v[c] < 0.7f) return Grows.Reed;
        float wood = Worth(l, c) - l.herds.v[c] * GoatsKeep;
        if (wood > WoodFrom) return Grows.Wood;
        return old > 0.5f && slope < AshSlope ? Grows.Meadow : wood > FernFrom || slope > AshSlope ? Grows.Scrub : Grows.Meadow;
    }

    public override bool Bears(LivingLand l, int c, Vector2 p) => l.Land.v[c] >= 3f && l.read.Dry(p) && l.read.slope.v[c] <= 0.32f && l.own.v[c] >= OldFrom && l.salt.v[c] <= 0.5f && l.read.toStream[p] >= 6f;

    public override void Oldest(LivingLand l, OldBy of)
    {
        var read = l.read;
        of("lava ran down on both sides of it and left it standing", p => Ringed(l, p));
        of("by a spring, where the lava stays wet", p => LivingLand.Near(read.springs, p, 8f, 45f));
        of("in the lee, where the most rain comes down", p => read.shelter[p] > 0.3f ? read.shelter[p] + l.wet[p] * 0.4f : 0f);
        of("alone in the ash grass, with the goats in its shade", p => l.At(p) == Grows.Meadow && l.Round(p, 24f, Grows.Meadow) > 0.8f ? 0.5f + l.herds[p] * 0.5f : 0f);
        of("on the brink over a stream, with its roots down the bank", p => read.toStream[p] is > 7f and < 24f && read.overStream[p] is > 1.4f and < 9f ? 0.8f : 0f);
    }

    static float Ringed(LivingLand l, Vector2 p)
    {
        int young = 0;
        for (int k = 0; k < 12; k++)
        {
            float a = k * Mathf.PI / 6f;
            if (l.own[p + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 52f] < 0.4f) young++;
        }
        return young >= 5 ? 0.5f + young / 12f : 0f;
    }

    public override GreatTree Great(Vector2 at, float size, string why) => new() { kind = IslandPlant.BrushTree, shapes = 2, at = at, size = size * 1.5f, crown = 1.7f * size * 1.5f, stem = 0.16f * size * 1.5f, why = why };

    public override IEnumerable<HauntRow> Haunts(LivingLand l, HauntShares s)
    {
        yield return Row(Haunt.Graze, LivingHerds.MostGraze, LivingHerds.GrazeApart, LivingHerds.GrazeReach, "grass on old ash within a walk of water", c => l.grows[c] == Grows.Meadow && s.meadow.v[c] > 0.5f && l.read.slope.v[c] < 0.3f && s.fromWater.v[c] < LivingHerds.Walks ? l.herds.v[c] + s.meadow.v[c] - l.salt.v[c] * 0.5f : 0f);
        yield return Row(Haunt.Lie, LivingHerds.MostLie, LivingHerds.LieApart, 9f, "a warm ledge of lava over the grass, where goats see who comes", c => l.grows[c] is Grows.Bare or Grows.Scrub && s.meadow.v[c] > 0.1f && l.read.slope.v[c] < 0.4f && s.fromWater.v[c] < LivingHerds.Walks ? 0.6f + l.sun.v[c] + Mathf.Max(0f, l.read.ridge.v[c]) * 0.08f : 0f);
        yield return LicksSalt(l, "black sand out of the wind, where goats lick the salt");
        yield return Row(Haunt.Geese, 3, 180f, 14f, "short grass by the water, where lava geese walk", c => l.grows[c] == Grows.Meadow && l.read.toStream.v[c] is > 3f and < 22f && l.read.slope.v[c] < 0.2f ? s.meadow.v[c] + 1f - l.read.slope.v[c] * 2f : 0f);
        yield return Row(Haunt.Gulls, 5, 140f, 12f, "old lava tubes high up, where petrels come home by night", c => l.grows[c] == Grows.Bare && l.Land.v[c] > 40f && l.read.slope.v[c] > 0.35f ? 1f + l.read.shelter.v[c] : 0f);
    }

    public override PeoplePlant Stump => null;

    public override PeoplePlant Hedge => new() { kind = IslandPlant.CinderStones, shapes = 3, small = 0.7f, large = 1.15f, stem = 0.3f, sunk = 0.08f };

    public override PeoplePlant Orchard => new() { kind = IslandPlant.Breadfruit, small = 0.8f, large = 1.1f, stem = 0.22f, sunk = 0.1f, crown = 3f, apart = 8f, rows = 8.5f };
}
