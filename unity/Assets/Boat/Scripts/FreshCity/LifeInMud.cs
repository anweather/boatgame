using System.Collections.Generic;
using UnityEngine;

// What grows on tide flats before their city (#1807). It rests on how mangroves stand in belts by how long the tide covers the mud and how firm it is: the red ones on their stilts along the banks of the creeks, where each tide leaves new mud; young ones and black ones with breathing roots out on the flats where the waves are broken; nipa palms where sweet water comes down the creeks; the soft low mud bare; ferns and grass on the first dry ground. The planner stands on boards one level over all of it, so the mud itself is asked (LandField own). Monkeys cross at low water where roots hold the mud, and a crocodile lies at a creek's turn. The few great old things are the first mangroves, on banks that never moved. People leave them, for they hold the bank and the bees live in them, cut the rest for poles and plant nipa for thatch.
public sealed class LifeInMud : LandLife
{
    public const float DryFrom = 0.9f, BetweenTides = -0.18f, InTheCreek = 0.6f, BankTo = 17f, SweetTo = 26f, SweetIn = 105f, BrokenFrom = 48f, YoungFrom = 0.5f, YoungWide = 44f, InnerWood = 0.56f;

    public override float WalkToOld => 560f;

    public override Grows WorksBy => Grows.Wood;

    public override float WorksWant => 1.0f;

    public override string WorksBecause => "by the thickest mangroves, whose bark tans the nets and whose wood smokes the fish";

    public override string OldName => "the first mangrove";

    public override string OldStreet => "Mother Walk";

    public override string OldWhy => "from the market to the first mangrove, which held this bank before anybody drove a post: ";

    public override string Beaten => ", where roots hold the mud and monkeys crossed at low water";

    public override string MeadowIs => "the first dry clearing behind the mangroves";

    public override string Spares => "the tallest of the mangroves cut for posts, left for its bees";

    public override string SoughtFor => "to the thickest of the mangroves, where the bees hang their combs";

    public override bool Marshes => false;

    public override bool ReedFloods => false;

    public override float SaltKills => 2f;

    public override void Readied(LivingLand l)
    {
        l.own = l.Land.Like();
        for (int c = 0; c < l.own.v.Length; c++) l.own.v[c] = l.read.land.bed.v[c];
    }

    public override bool Strand(LivingLand l, int c) => l.own.v[c] is > 0.3f and < 1.5f && l.read.land.shape.BeachAt(l.Land.At(c)) > IslandShape.BeachFrom;

    public override Grows Best(LivingLand l, int c)
    {
        float mud = l.own.v[c], creek = l.read.toStream.v[c];
        var p = l.Land.At(c);
        if (creek < InTheCreek) return Grows.Bed;
        if (mud > DryFrom) return OnLand(l, c);
        bool inland = l.toSea.v[c] > SweetIn;
        if (creek < SweetTo && inland && GrownLand.Drift(l.Seed + 3, p, 30f) > 0.52f) return Grows.Reed;
        if (creek < BankTo && l.toSea.v[c] > 12f) return Grows.Wood;
        if (mud > BetweenTides) return Grows.Wood;
        float young = GrownLand.Drift(l.Seed + 5, p, YoungWide) + Mathf.Clamp01(l.toSea.v[c] / 260f) * 0.12f;
        if (l.toSea.v[c] > BrokenFrom && young > InnerWood) return Grows.Wood;
        return l.toSea.v[c] > BrokenFrom * 0.5f && young > YoungFrom ? Grows.Scrub : Grows.Bare;
    }

    static Grows OnLand(LivingLand l, int c)
    {
        float wood = l.WoodWorth(c) - l.herds.v[c] * 0.3f;
        return wood > 0.8f ? Grows.Wood : wood > 0.74f ? Grows.Scrub : Grows.Meadow;
    }

    public override bool Bears(LivingLand l, int c, Vector2 p) => l.grows[c] == Grows.Wood && l.own.v[c] is > -1f and < 1.6f && l.toSea.v[c] > 26f && l.read.toStream[p] > 4f;

    public override void Oldest(LivingLand l, OldBy of)
    {
        var read = l.read;
        List<Vector2> forks = new(), heads = new();
        foreach (var c in read.land.flats?.creeks ?? new())
        {
            if (c.half[0] < TideFlats.WidestHalf * 0.8f) forks.Add(c.line[0]);
            heads.Add(c.line[c.line.Count - 1]);
        }
        of("where a creek forks, on the point both of them built", p => LivingLand.Near(forks, p, 12f, 40f));
        of("at a creek's head, where its water is the sweetest", p => LivingLand.Near(heads, p, 6f, 34f));
        of("on the bank it made itself, one tide's mud on another", p => read.toStream[p] is > 11f and < 24f ? 0.7f + read.shelter[p] * 0.3f : 0f);
        of("at the edge of the dry land, the first that rooted", p => l.own[p] is > 0f and < 1.2f ? 0.7f : 0f);
    }

    public override GreatTree Great(Vector2 at, float size, string why) => new() { kind = IslandPlant.StiltTree, shapes = 3, at = at, size = size, crown = 3.2f * size, stem = 0.3f * size, why = why };

    public override HauntRow Drinks(LivingLand l) => Row(Haunt.Drink, 9, 120f, 6f, "a creek's bank where the mud slopes in, a crossing at low water", c => l.read.toStream.v[c] is > 0.8f and < 7f && l.toSea.v[c] > 50f ? 1f + l.read.shelter.v[c] * 0.3f + Mathf.Clamp01(l.toSea.v[c] / 200f) * 0.4f : 0f);

    public override IEnumerable<HauntRow> Haunts(LivingLand l, HauntShares s)
    {
        yield return Row(Haunt.Graze, 8, 110f, 30f, "young leaves at the wood's edge, where monkeys eat", c => l.grows[c] is Grows.Scrub or Grows.Wood && s.wood.v[c] is > 0.25f and < 0.7f && s.fromWater.v[c] < LivingHerds.Walks ? 1f + s.wood.v[c] : 0f);
        yield return Row(Haunt.Lie, 7, 120f, 9f, "the thick of the mangroves, where monkeys sleep over the water", c => l.grows[c] == Grows.Wood && s.wood.v[c] > 0.75f && s.fromWater.v[c] < LivingHerds.Walks ? 0.6f + s.wood.v[c] + l.read.shelter.v[c] * 0.4f : 0f);
        yield return Row(Haunt.Geese, 3, 150f, 14f, "open mud beside the roots, where herons stand", c => l.grows[c] == Grows.Bare && s.wood.v[c] > 0.1f && l.read.toStream.v[c] < 40f ? 1f + s.wood.v[c] : 0f);
    }

    public override float Soil(Grows grows) => grows switch { Grows.Meadow => 1f, Grows.Scrub => 0.6f, Grows.Wood => 0.35f, _ => 0f };

    public override float Through(Grows grows) => grows switch { Grows.Wood => 1.08f, Grows.Reed => 1.12f, Grows.Bare => 1.15f, _ => 1f };

    public override PeoplePlant Stump => new() { kind = IslandPlant.BreathingRoots, shapes = 2, small = 0.7f, large = 1.1f, stem = 0.1f, sunk = 0.05f };

    public override PeoplePlant Hedge => null;

    public override PeoplePlant Orchard => new() { kind = IslandPlant.Nipa, shapes = 2, small = 0.75f, large = 1.1f, stem = 0.2f, sunk = 0.1f, crown = 1.4f, apart = 4.4f, rows = 5f };
}
