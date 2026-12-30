using System.Collections.Generic;
using UnityEngine;

// What grows on a bird cliff's island before its city (#1807). It rests on how the plants of seabird islands follow the birds, for their droppings feed the ground and burn it: bare white rock on the ledges, tall tussock on the deep burrowed ground behind the brow, tree mallow in the lee hollows, short thrift and fescue turf farther in where few land. How near the brow a place lies is asked first (Readied). Puffins dig behind the brow and tread lanes between the tussocks from their burrows to the edge they fly from and to the green they stand about on. The few great old things are thorns the wind has bent, each in the one place it could stand. People stretch their ropes and grow their greens on the turf, never where a foot goes through into a burrow, and shelter the plots with rows of mallow.
public sealed class LifeOfBirds : LandLife
{
    public const float FaceSlope = 0.75f, FaceHigh = 26f, BurrowsTo = 60f, TussockFrom = 0.5f, MallowFrom = 0.62f, RushWet = 0.88f, EdgeOff = 5f;

    public override string KeepsBecause => "no gallery is cut through the gannets' ledges, for the city lives by them";

    public override float KeepsRound => 17f;

    public override PeoplePlant KeepsMark => new() { kind = IslandPlant.WhiteStones, shapes = 3, small = 0.5f, large = 1.3f, sunk = 0.25f };

    public override FieldsWanted FieldsHigh => new() { over = FaceHigh, under = 140f, slope = 0.2f, walk = 4000f, lee = 0.6f };

    public override bool OldByTheFields => true;

    public override float WalkToOld => 340f;

    public override float FlatEnough => 0.24f;

    public override string OldName => "the bent thorn";

    public override string OldStreet => "Thorn Way";

    public override string OldWhy => "from where the ropes are stretched to the one thorn that stands on the top, bent by every wind there was: ";

    public override string Beaten => ", by the lane puffins had trodden to the edge";

    public override string MeadowIs => "firm turf with no burrow under it";

    public override string Spares => null;

    public override bool Marshes => false;

    public override float SteepestTrack => 0.6f;

    public override float SquareRound => 7.5f;

    public override float OldApart => 90f;

    public override float SaltKills => 2f;

    public override void Readied(LivingLand l)
    {
        var starts = new List<(int, float)>();
        for (int c = 0; c < l.Land.v.Length; c++)
            if (l.Land.v[c] > FaceHigh && l.read.slope.v[c] > FaceSlope) starts.Add((c, 0f));
        l.own = l.Land.Walked(starts, (a, b, step) => l.Land.v[b] > FaceHigh ? step : float.MaxValue, null, 400f);
    }

    public override Grows Best(LivingLand l, int c)
    {
        float slope = l.read.slope.v[c], brow = l.own.v[c];
        var p = l.Land.At(c);
        if (slope > FaceSlope) return Grows.Bare;
        if (l.Land.v[c] < FaceHigh * 0.5f) return slope > 0.4f ? Grows.Bare : Grows.Scrub;
        if (slope < 0.1f && l.wet.v[c] > RushWet) return Grows.Reed;
        float tussock = Mathf.Clamp01(1.25f - brow / BurrowsTo) * 0.6f + (GrownLand.Drift(l.Seed + 3, p, 34f) - 0.5f) * 0.7f + Mathf.Clamp01(-l.read.ridge.v[c] / 6f) * 0.1f + 0.1f;
        if (tussock > TussockFrom && brow > EdgeOff) return Grows.Wood;
        float mallow = l.read.shelter.v[c] * 0.6f + Mathf.Clamp01(-l.read.ridge.v[c] / 5f) * 0.3f + (GrownLand.Drift(l.Seed + 5, p, 26f) - 0.5f) * 0.8f + 0.3f;
        return mallow > MallowFrom ? Grows.Scrub : Grows.Meadow;
    }

    public override bool Bears(LivingLand l, int c, Vector2 p) => l.Land.v[c] > FaceHigh && l.read.slope.v[c] < 0.3f && l.own.v[c] > 24f && l.grows[c] is Grows.Meadow or Grows.Scrub && l.read.toStream[p] > 5f;

    public override void Oldest(LivingLand l, OldBy of)
    {
        var read = l.read;
        of("in the lee of the last rise, where salt never burned it", p => read.shelter[p] > 0.12f ? 0.4f + read.shelter[p] : 0f);
        of("in a hollow of the turf, as high as the hollow is deep", p => read.ridge[p] < -0.6f ? 0.5f + Mathf.Min(1f, -read.ridge[p] / 5f) : 0f);
        of("at the head of the only stream", p => LivingLand.Near(read.springs, p, 6f, 40f));
    }

    public override GreatTree Great(Vector2 at, float size, string why) => new() { kind = IslandPlant.Hawthorn, shapes = 2, at = at, size = size * 0.8f, crown = 2.2f * size * 0.8f, stem = 0.2f * size, why = why };

    public override HauntRow Drinks(LivingLand l) => Row(Haunt.Drink, 9, 95f, 6f, "the brow, where puffins stand and fly from", c => l.Land.v[c] > FaceHigh && l.own.v[c] is > 5f and < 14f && l.read.slope.v[c] < 0.5f ? 1f + l.Land.v[c] / 100f - l.read.slope.v[c] : 0f);

    public override IEnumerable<HauntRow> Haunts(LivingLand l, HauntShares s)
    {
        yield return Row(Haunt.Lie, 9, 80f, 14f, "deep ground under tussock, full of burrows", c => l.grows[c] == Grows.Wood && s.wood.v[c] > 0.5f && l.read.slope.v[c] < 0.5f ? s.wood.v[c] + l.soil.v[c] * 0.3f : 0f);
        yield return Row(Haunt.Graze, 6, 110f, 12f, "short turf, where puffins stand about in the evening", c => l.grows[c] == Grows.Meadow && s.meadow.v[c] > 0.5f && l.own.v[c] is > 30f and < 200f && l.read.slope.v[c] < 0.25f ? s.meadow.v[c] + 0.4f : 0f);
        yield return Row(Haunt.Gulls, 14, 62f, 14f, "the ledges of the face, white with gannets", c => l.grows[c] == Grows.Bare && l.Land.v[c] > 18f && l.toSea.v[c] < 90f ? 1f + Vector2.Dot(l.Land.Rises(l.Land.At(c), 30f).normalized, -l.read.land.weatherFrom) * 0.6f + l.Land.v[c] / 200f : 0f);
    }

    public override float Soil(Grows grows) => grows switch { Grows.Meadow => 1f, Grows.Scrub => 0.7f, Grows.Wood => 0.15f, _ => 0f };

    public override float Through(Grows grows) => grows switch { Grows.Wood => 1.12f, Grows.Scrub => 1.05f, _ => 1f };

    public override PeoplePlant Stump => null;

    public override PeoplePlant Hedge => new() { kind = IslandPlant.TreeMallow, shapes = 3, small = 0.6f, large = 0.9f, stem = 0.08f, sunk = 0.06f };

    public override PeoplePlant Orchard => null;
}
