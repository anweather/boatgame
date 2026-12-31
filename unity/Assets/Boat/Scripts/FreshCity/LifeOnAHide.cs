using System.Collections.Generic;
using UnityEngine;

// What grows on the body that sleeps in the sea before its city (#1807). Nothing true grows so, but it rests on what settles on turtles and whales: barnacles where the water runs by, weed over the back in belts, thickest where nothing rubs, and the skin kept clean where it moves and breathes. Down the steep neck and behind the crown it hangs in locks as long as a boat (Reed here). So where the hide is warm with breath (Readied) it is bare; thickets root in the folds and out of the wind; the rest is weed, open where goats graze. Goats, left by the first boats, walk from the well of its breath along the back. The few great old things are thickets whose roots have grown through a fold. People tie their ropes round them and cut poles from the young ones.
public sealed class LifeOnAHide : LandLife
{
    public const float WarmFrom = 0.63f, ThicketFrom = 0.53f, YoungFrom = 0.45f, FlankSlope = 0.7f, ManeSlope = 0.5f, WellRound = 26f, ShoreHigh = 2.2f, BesideTheBack = 9f;

    public override Grows WorksBy => Grows.Wood;

    public override float WorksWant => 1.0f;

    public override string WorksBecause => "by the thickets the racks and posts are cut from";

    public override float FlatEnough => 0.3f;

    public override float WalkToOld => 900f;

    public override string OldName => "the old thicket";

    public override string OldStreet => "Thicket Walk";

    public override string OldWhy => "from the well to the oldest thicket, the one thing on the back that never lets go: ";

    public override string Beaten => ", where goats had trodden the weed";

    public override string MeadowIs => "the weed, thick and open";

    public override string Spares => null;

    public override bool Marshes => false;

    public override bool ReedFloods => false;

    public override float SteepestTrack => 0.5f;

    public override float SaltKills => 2f;

    public override float SquareRound => 7.5f;

    public override void Readied(LivingLand l)
    {
        l.own = l.Land.Like();
        for (int c = 0; c < l.own.v.Length; c++) l.own.v[c] = SleepingBody.Warmth(l.read.land.shape.recipe, l.Land.At(c));
    }

    public override bool Strand(LivingLand l, int c) => l.Land.v[c] < ShoreHigh;

    public override Grows Best(LivingLand l, int c)
    {
        if (l.own.v[c] > WarmFrom) return Grows.Bare;
        var p = l.Land.At(c);
        if (SleepingFolds.Holds(l.read.land.shape.recipe, p)) return l.read.slope.v[c] > ManeSlope ? Grows.Reed : Grows.Scrub;
        if (l.read.slope.v[c] > ManeSlope && SleepingBody.OnTheMane(l.read.land.shape.recipe, p)) return Grows.Reed;
        if (l.read.slope.v[c] > FlankSlope) return Grows.Bare;
        if (SleepingFolds.KeptLow(l.read.land.shape.recipe, p)) return Grows.Meadow;
        float thicket = GrownLand.Drift(l.Seed + 3, p, 46f) * 0.6f + 0.2f + Mathf.Clamp01(-l.read.ridge.v[c] / 6f) * 0.2f + l.read.shelter.v[c] * 0.22f - l.herds.v[c] * 0.16f - l.salt.v[c] * 0.1f;
        return thicket > ThicketFrom ? Grows.Wood : thicket > YoungFrom ? Grows.Scrub : Grows.Meadow;
    }

    public override bool Bears(LivingLand l, int c, Vector2 p) => l.Land.v[c] > 8f && l.read.slope.v[c] < 0.3f && l.own.v[c] < WarmFrom - 0.04f && OffTheBack(l, p) > BesideTheBack && l.grows[c] is Grows.Wood or Grows.Scrub or Grows.Meadow;

    static float OffTheBack(LivingLand l, Vector2 p)
    {
        float best = float.MaxValue;
        var back = SleepingBody.BackOn(l.read.land.shape.recipe);
        for (int k = 1; k < back.Length; k++) best = Mathf.Min(best, FreshLines.Off(p, back[k - 1], back[k]));
        return best;
    }

    public override void Oldest(LivingLand l, OldBy of)
    {
        var read = l.read;
        of("rooted in a fold, where the hide holds it as it breathes", p => read.ridge[p] < -0.4f ? 0.5f + Mathf.Min(1f, -read.ridge[p] / 6f) : 0f);
        of("beside warm hide, green in every winter", p => l.own[p] > WarmFrom - 0.1f ? 0.6f + l.own[p] : 0f);
        of("high on the back, where nothing ever rubbed it off", p => read.ridge[p] > 1.5f ? 0.6f + Mathf.Min(0.5f, read.ridge[p] / 10f) : 0f);
    }

    public override GreatTree Great(Vector2 at, float size, string why) => new() { kind = IslandPlant.OldThicket, shapes = 2, at = at, size = size * 0.9f, crown = 2f * size, stem = 0.45f * size, why = why };

    public override HauntRow Drinks(LivingLand l)
    {
        var well = SleepingBody.OnTheIsland(l.read.land.shape.recipe, SleepingBody.Blowhole);
        return Row(Haunt.Drink, 1, 60f, 8f, "the well of its breath, all the sweet water there is", c => (l.Land.At(c) - well).magnitude is var off && off > 8f && off < WellRound && l.read.slope.v[c] < 0.3f ? 2f - off / WellRound : 0f);
    }

    public override IEnumerable<HauntRow> Haunts(LivingLand l, HauntShares s)
    {
        yield return Row(Haunt.Graze, 8, 85f, 30f, "open weed on the broad of the back", c => l.grows[c] == Grows.Meadow && s.meadow.v[c] > 0.5f && l.read.slope.v[c] < 0.35f && s.fromWater.v[c] < LivingHerds.Walks ? s.meadow.v[c] + 0.4f : 0f);
        yield return Row(Haunt.Lie, 6, 95f, 9f, "warm hide out of the wind, where goats lie at night", c => l.grows[c] == Grows.Bare && l.own.v[c] > WarmFrom && l.read.slope.v[c] < 0.35f && s.fromWater.v[c] < LivingHerds.Walks ? 1f + l.read.shelter.v[c] : 0f);
        yield return Row(Haunt.Gulls, 5, 120f, 12f, "steep hide over the sea, where gulls ride along", c => l.grows[c] == Grows.Bare && l.read.slope.v[c] > FlankSlope && l.Land.v[c] > 6f ? 1f + l.Land.v[c] / 40f : 0f);
    }

    public override float Soil(Grows grows) => grows switch { Grows.Meadow => 1f, Grows.Scrub => 0.6f, Grows.Wood => 0.3f, _ => 0f };

    public override float Through(Grows grows) => grows switch { Grows.Wood => 1.12f, Grows.Scrub => 1.05f, _ => 1f };

    public override PeoplePlant Stump => null;

    public override PeoplePlant Hedge => null;

    public override PeoplePlant Orchard => null;
}
