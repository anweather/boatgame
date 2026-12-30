using System.Collections.Generic;
using UnityEngine;

// What grows on salt flats before their city (#1807). It rests on how salt marshes and desert shores are sown in belts by salt and by the tide: glasswort where the flats are wetted often, bare crust where brine stands and dries, saltbush on ground a hand higher, thin grass over the dunes, and date palms only where rain has gathered as sweet water on the salt under the highest sand (a lens), far from the shore. Those wells are found first (Readied). Gazelles go between them and the grass; flamingos stand on the wet flats. The few great old things are the oldest palms, each by its well. People sow saltbush as hedges against the blowing salt and plant palms in rows.
public sealed class LifeOnSalt : LandLife
{
    public const int Wells = 5;
    public const float WellsApart = 95f, GroveRound = 21f, GroveFrom = 0.5f, EdgeFrom = 0.3f, WetTo = 0.3f, CrustTo = 0.75f, MarshWide = 64f, MarshFrom = 0.52f, GrassFrom = 0.52f, GrassWide = 60f, LensFrom = 25f, LensTo = 120f;

    public override Grows WorksBy => Grows.Reed;

    public override float WorksWant => 1.0f;

    public override string WorksBecause => "beside the glasswort, which is burned to ash for glass";

    public override float WalkToOld => 700f;

    public override string KeepsBecause => "no pan is dug where the flamingos stand";

    public override Haunt KeepsClear => Haunt.Geese;

    public override float KeepsRound => 34f;

    public override string OldName => "the old palms' well";

    public override string OldStreet => "Palm Way";

    public override string OldWhy => "to the oldest palm and the sweet water under it, the only shade there was: ";

    public override string Beaten => ", where gazelles had trodden it";

    public override string MeadowIs => "the grass over sweet water";

    public override string Spares => "the tallest palm of the grove, left for its dates";

    public override bool Marshes => false;

    public override bool ReedFloods => false;

    public override float SaltKills => 2f;

    public override float OldApart => 60f;

    static float Lens(LivingLand l, int c) => IslandShape.Edge(LensFrom, LensTo, l.toSea.v[c]) * 0.8f + Mathf.Clamp01(l.read.land.bed.v[c] / 8f) * 0.3f + l.wet.v[c] * 0.35f - l.read.slope.v[c] * 2f - Mathf.Max(0f, l.read.ridge.v[c]) * 0.05f;

    public override void Readied(LivingLand l)
    {
        var places = new List<(float worth, int c)>();
        for (int c = 0; c < l.Land.v.Length; c += 3)
            if (l.read.land.bed.v[c] > 1.5f) places.Add((Lens(l, c), c));
        places.Sort((a, b) => a.worth != b.worth ? b.worth.CompareTo(a.worth) : a.c.CompareTo(b.c));
        foreach (var (_, c) in places)
        {
            if (l.wells.Count >= Wells) break;
            var at = l.Land.At(c);
            if (!l.wells.Exists(w => (w - at).magnitude < WellsApart)) l.wells.Add(at);
        }
        l.own = l.Land.Like();
        for (int c = 0; c < l.own.v.Length; c++)
            foreach (var w in l.wells) l.own.v[c] = Mathf.Max(l.own.v[c], Mathf.Exp(-(l.Land.At(c) - w).sqrMagnitude / (2f * GroveRound * GroveRound)));
    }

    public override bool Strand(LivingLand l, int c) => l.read.land.bed.v[c] is > 0.3f and < 1.5f && l.read.land.shape.BeachAt(l.Land.At(c)) > IslandShape.BeachFrom;

    public override Grows Best(LivingLand l, int c)
    {
        float high = l.read.land.bed.v[c];
        var p = l.Land.At(c);
        float grove = l.own.v[c] + (GrownLand.Drift(l.Seed, p, 18f) - 0.5f) * 0.5f;
        if (high > 1f && grove > GroveFrom) return Grows.Wood;
        if (high > 1f && grove > EdgeFrom) return Grows.Scrub;
        if (high < WetTo) return GrownLand.Drift(l.Seed + 3, p, MarshWide) > MarshFrom ? Grows.Reed : Grows.Bare;
        if (high < CrustTo) return Grows.Scrub;
        if (l.read.slope.v[c] > 0.5f) return Grows.Bare;
        float grass = GrownLand.Drift(l.Seed + 5, p, GrassWide) + l.wet.v[c] * 0.12f + (0.5f - l.salt.v[c]) * 0.3f;
        return grass > GrassFrom ? Grows.Meadow : grass > GrassFrom - 0.09f ? Grows.Scrub : Grows.Bare;
    }

    public override bool Bears(LivingLand l, int c, Vector2 p) => l.own.v[c] > 0.75f && l.read.land.bed.v[c] > 1.5f;

    public override void Oldest(LivingLand l, OldBy of) => of("the first that found the sweet water under the sand", p => l.own[p]);

    public override int OfAReason => Wells;

    public override GreatTree Great(Vector2 at, float size, string why) => new() { kind = IslandPlant.DatePalm, shapes = 2, at = at, size = size * 0.8f, crown = 2.4f * size, stem = 0.24f * size, why = why };

    public override HauntRow Drinks(LivingLand l) => Row(Haunt.Drink, Wells, WellsApart * 0.8f, 6f, "the sweet water under the palms", c => l.own.v[c] > 0.85f && l.read.land.bed.v[c] > 1.2f ? l.own.v[c] : 0f);

    public override IEnumerable<HauntRow> Haunts(LivingLand l, HauntShares s)
    {
        yield return Row(Haunt.Graze, 8, 90f, 40f, "grass over the sand, where gazelles feed", c => l.grows[c] == Grows.Meadow && s.meadow.v[c] > 0.45f && s.fromWater.v[c] < LivingHerds.Walks ? 1f + s.meadow.v[c] : 0f);
        yield return Row(Haunt.Lie, 6, 110f, 9f, "saltbush out of the wind, where gazelles lie by day", c => l.grows[c] == Grows.Scrub && l.read.land.bed.v[c] > 0.8f && s.fromWater.v[c] < LivingHerds.Walks ? 0.6f + l.read.shelter.v[c] : 0f);
        yield return Row(Haunt.Geese, 4, 150f, 26f, "wet flats far from the shore, where flamingos stand", c => l.grows[c] == Grows.Reed && s.reed.v[c] > 0.5f ? s.reed.v[c] + Mathf.Clamp01(l.toSea.v[c] / 200f) : 0f);
    }

    public override float Soil(Grows grows) => grows switch { Grows.Meadow => 1f, Grows.Scrub => 0.6f, Grows.Wood => 0.8f, _ => 0f };

    public override float Through(Grows grows) => grows switch { Grows.Wood => 1.05f, Grows.Reed => 1.12f, _ => 1f };

    public override PeoplePlant Stump => null;

    public override PeoplePlant Hedge => new() { kind = IslandPlant.Saltbush, shapes = 2, small = 0.8f, large = 1.2f, stem = 0.1f, sunk = 0.05f };

    public override PeoplePlant Orchard => new() { kind = IslandPlant.DatePalm, shapes = 2, small = 0.7f, large = 1f, stem = 0.22f, sunk = 0.1f, crown = 2.4f, apart = 7f, rows = 7.5f };
}
