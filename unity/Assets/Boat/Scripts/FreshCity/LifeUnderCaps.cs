using System.Collections.Generic;
using UnityEngine;

// What grows in a mushroom wood before its city (#1807). It rests on what mushrooms truly ask: damp, still, shaded ground that nothing has disturbed for long, dead wood, and that many come up in rings round where the first one was. The great caps are this ground's greatest old things and come first (CapsFirst, before the harbour is chosen, for the city wants them behind it), by the sum they always had, so none stands elsewhere than without this step (GreatCap.Grown). Their shade is asked next (Readied): glow moss and shelves under them, rings of little caps at the edge of the shade, bracken and moss in the light, a few rings so old that nobody saw them begin, puffballs on the dry hills, wet hollows open. Boars root for what lies under the caps and tread the same ways to the water. People keep the caps, clear the little ones from their doors, and sow their own in rows on cut stems.
public sealed class LifeUnderCaps : LandLife
{
    public const float ShadeFrom = 0.42f, FaceSlope = 0.62f, HollowWet = 0.86f, RingRoom = 15f;

    public override Grows WorksBy => Grows.Scrub;

    public override float WorksWant => 5f;

    public override string WorksBecause => "among the rings of little caps the dye is made from";

    public override string OldName => "the old ring";

    public override string OldStreet => "Ring Way";

    public override string OldWhy => "from the market to the ring of little caps that was there before the first house: ";

    public override float WalkToOld => 520f;

    public override int OfAReason => 5;

    public override float OldApart => 80f;

    public override string Beaten => ", where boars had rooted it open";

    public override string MeadowIs => "the open moss between the caps";

    public override string Spares => null;

    public override bool Marshes => false;

    public override bool ReedFloods => false;

    public override float SaltKills => 2f;

    public override void Readied(LivingLand l)
    {
        l.own = l.Land.Like();
        foreach (var cap in l.read.caps)
        {
            float reach = cap.tree.reach;
            int c = l.own.CellOf(cap.At), r = Mathf.CeilToInt(reach * 1.5f / l.own.cell), x = c % l.own.wide, y = c / l.own.wide;
            for (int j = Mathf.Max(0, y - r); j <= Mathf.Min(l.own.wide - 1, y + r); j++)
                for (int i = Mathf.Max(0, x - r); i <= Mathf.Min(l.own.wide - 1, x + r); i++)
                    l.own.v[j * l.own.wide + i] = Mathf.Max(l.own.v[j * l.own.wide + i], Mathf.Clamp01(1.4f - (l.own.At(j * l.own.wide + i) - cap.At).magnitude / reach));
        }
    }

    public override Grows Best(LivingLand l, int c)
    {
        float slope = l.read.slope.v[c];
        if (slope > FaceSlope) return Grows.Bare;
        if (l.own.v[c] > ShadeFrom) return Grows.Wood;
        if (slope < 0.1f && l.wet.v[c] > HollowWet) return Grows.Reed;
        float ring = l.own.v[c] * 0.8f + (GrownLand.Drift(l.Seed + 3, l.Land.At(c), 30f) - 0.5f) * 0.9f + l.wet.v[c] * 0.2f;
        return ring > 0.24f ? Grows.Scrub : Grows.Meadow;
    }

    public override bool Bears(LivingLand l, int c, Vector2 p) => l.Land.v[c] > 2.5f && l.read.Dry(p) && l.read.slope.v[c] < 0.16f && l.own.v[c] < 0.3f && l.grows[c] is Grows.Meadow or Grows.Scrub && l.read.toStream[p] > 8f && GreatCap.Off(l.read.caps, p) > RingRoom;

    public override void Oldest(LivingLand l, OldBy of)
    {
        of("it has gone outward a step a year from where one cap stood, and nothing in it was ever dug", p => Untouched(l, p) * 0.6f + l.read.shelter[p] * 0.4f + 0.1f);
        of("in the one hollow the light comes down into", p => l.read.ridge[p] < -0.5f ? 0.6f + Mathf.Min(0.6f, -l.read.ridge[p] / 5f) : 0f);
    }

    public override GreatTree Great(Vector2 at, float size, string why) => new() { kind = IslandPlant.Puffball, shapes = 2, at = at, size = size * 1.3f, crown = 2.6f, stem = 0.7f * size, why = why };

    public override IEnumerable<HauntRow> Haunts(LivingLand l, HauntShares s)
    {
        yield return Row(Haunt.Graze, 8, 110f, 16f, "open moss at the edge of the shade, where boars root", c => l.grows[c] is Grows.Meadow or Grows.Scrub && s.wood.v[c] is > 0.1f and < 0.6f && l.read.slope.v[c] < 0.25f && s.fromWater.v[c] < LivingHerds.Walks ? 0.6f + s.wood.v[c] + l.soil.v[c] * 0.4f : 0f);
        yield return Row(Haunt.Lie, 7, 120f, 9f, "dry litter under the thickest caps, where boars lie by day", c => l.grows[c] == Grows.Wood && s.wood.v[c] > 0.7f && l.wet.v[c] < 0.7f && s.fromWater.v[c] < LivingHerds.Walks ? s.wood.v[c] + l.read.shelter.v[c] * 0.3f : 0f);
        yield return Row(Haunt.Gulls, 4, 140f, 12f, "open hills where puffballs blow their dust", c => l.grows[c] == Grows.Meadow && l.read.ridge.v[c] > 2f ? 1f + l.read.ridge.v[c] / 10f : 0f);
    }

    public override float Soil(Grows grows) => grows switch { Grows.Meadow => 1f, Grows.Scrub => 0.8f, Grows.Wood => 0.35f, _ => 0f };

    public override float Through(Grows grows) => 1f;

    public override PeoplePlant RoundTheOld => new() { kind = IslandPlant.SmallCaps, shapes = 2, small = 1.6f, large = 2.6f, stem = 0.12f, sunk = 0.02f, apart = 1.15f, rows = 6.6f };

    public override PeoplePlant Stump => null;

    public override PeoplePlant Hedge => null;

    public override PeoplePlant Orchard => new() { kind = IslandPlant.SmallCaps, shapes = 2, small = 1.2f, large = 1.9f, stem = 0.1f, sunk = 0.02f, apart = 1.6f, rows = 3.4f };
}
