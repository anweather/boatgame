using System.Collections.Generic;
using UnityEngine;

// What grows on a cold shore of whale bones before its city (#1807). It rests on how northern dunes are grown over in belts, sea kale on the wrack, marram on moving sand, beach rye behind it, lichen heath on old leached sand, wet slacks between; and on what is seen in the Arctic round old whale bones, that they feed the ground for hundreds of years and stand in the greenest grass of the whole shore. So the bones are asked first (Readied): the whales the sea laid here (WhalesFirst, before the harbour is chosen, for the harbour is chosen by them) are this ground's great old things, and grass, air kelp and beasts gather round them. Sea lions haul out on the quiet shores and lie between the ribs, by the same tracks. At the head of each whale but the city's own its jaw still stands. People dig the green ground first and bank their plots with kelp.
public sealed class LifeAmongBones : LandLife
{
    public const float FeedsTo = 19f, Fed = 0.34f, KelpFrom = 0.5f, KelpWide = 15f, BlownRidge = 2.6f, FaceSlope = 0.45f, RyeSoil = 0.5f, RyeWide = 52f, RyeFrom = 0.6f;

    public override Grows WorksBy => Grows.Wood;

    public override float WorksWant => 3f;

    public override string WorksBecause => "among the air kelp of old bones, which burns under the try-pots";

    public override string OldName => "the old jaw";

    public override string OldStreet => "Jaw Street";

    public override string OldWhy => "from the market to the jaw of the next whale, which still stands: ";

    public override string Beaten => ", where sea lions had dragged it smooth";

    public override string MeadowIs => "the greenest rye of the shore, fed by old bones";

    public override float OldApart => 90f;

    public override float WalkToOld => 640f;

    public override float TrackNoWorse => 1.3f;

    public override float TrackFollowed => 0.5f;

    public override float SaltKills => 2f;

    public override string Spares => null;

    public override void Readied(LivingLand l)
    {
        l.own = l.Land.Like();
        foreach (var w in l.read.land.whales)
        {
            foreach (var p in w.spine) Feed(l.own, p, FeedsTo);
            foreach (var r in w.ribs)
            {
                Feed(l.own, r.Foot(1), FeedsTo);
                Feed(l.own, r.Foot(-1), FeedsTo);
            }
        }
    }

    static void Feed(LandField f, Vector2 at, float round)
    {
        int c = f.CellOf(at), r = Mathf.CeilToInt(round * 2f / f.cell), x = c % f.wide, y = c / f.wide;
        for (int j = Mathf.Max(0, y - r); j <= Mathf.Min(f.wide - 1, y + r); j++)
            for (int i = Mathf.Max(0, x - r); i <= Mathf.Min(f.wide - 1, x + r); i++)
                f.v[j * f.wide + i] = Mathf.Max(f.v[j * f.wide + i], Mathf.Exp(-(f.At(j * f.wide + i) - at).magnitude / round));
    }

    public override Grows Best(LivingLand l, int c)
    {
        float slope = l.read.slope.v[c], fed = l.own.v[c];
        var p = l.Land.At(c);
        bool byStream = l.read.toStream.v[c] < LivingLand.ReedTo && l.read.overStream.v[c] < LivingLand.ReedOver;
        if (slope < LivingLand.ReedSlope && l.wet.v[c] > LivingLand.ReedWet && (byStream || l.wet.v[c] > 0.9f)) return Grows.Reed;
        if (slope > FaceSlope) return Grows.Bare;
        if (fed > KelpFrom && GrownLand.Drift(l.Seed + 3, p, KelpWide) > 0.5f) return Grows.Wood;
        if (fed > Fed) return Grows.Meadow;
        if (l.read.ridge.v[c] > BlownRidge && l.read.shelter.v[c] < 0.2f) return Grows.Bare;
        float rye = GrownLand.Drift(l.Seed + 5, p, RyeWide) + (l.soil.v[c] - RyeSoil) * 0.5f + l.wet.v[c] * 0.1f - l.salt.v[c] * 0.15f;
        return rye > RyeFrom ? Grows.Meadow : Grows.Scrub;
    }

    public override bool Bears(LivingLand l, int c, Vector2 p) => l.Land.v[c] > 1.8f && l.read.slope.v[c] < 0.24f && l.read.toStream[p] > 5f;

    public override void Oldest(LivingLand l, OldBy of)
    {
        var heads = new List<Vector2>();
        var own = RibRows.Main(l.read.land, l.read.harbour.shore - l.read.harbour.seaward * 10f);
        foreach (var w in l.read.land.whales)
            if (w != own) heads.Add(w.At(1f) + w.Way(1f) * 2f);
        of("its whale came ashore so long ago that rye has grown over its back", p => LivingLand.Near(heads, p, 0f, 9f));
    }

    public override int OfAReason => 12;

    public override GreatTree Great(Vector2 at, float size, string why) => new() { kind = IslandPlant.JawGate, shapes = 1, at = at, size = 1.4f, crown = 2f, stem = 1.6f, stoodAlready = true, why = why };

    public override IEnumerable<HauntRow> Haunts(LivingLand l, HauntShares s)
    {
        yield return Row(Haunt.Salt, 6, 130f, 8f, "a low quiet shore, where sea lions haul out", c => l.toSea.v[c] is > 4f and < 16f && l.read.slope.v[c] < 0.2f ? 1f + l.beasts.Quiet(l.Land.At(c)) - l.read.slope.v[c] * 2f + Mathf.Exp(-Nearest(l, l.Land.At(c)) / 90f) : 0f);
        yield return Row(Haunt.Graze, 8, 90f, 14f, "between the ribs, out of the wind, where sea lions lie", c => l.own.v[c] > 0.55f && l.read.slope.v[c] < 0.2f && l.grows[c] is Grows.Meadow or Grows.Wood ? l.own.v[c] + l.read.shelter.v[c] * 0.4f : 0f);
        yield return Row(Haunt.Lie, 6, 140f, 10f, "deep rye over old sand, where sea lions go to moult", c => l.grows[c] == Grows.Meadow && l.own.v[c] < 0.3f && s.meadow.v[c] > 0.6f && l.toSea.v[c] < 320f ? s.meadow.v[c] + 0.3f * l.read.shelter.v[c] : 0f);
        yield return Row(Haunt.Geese, 2, 200f, 14f, "short grass by the slack", c => l.grows[c] == Grows.Meadow && s.reed.v[c] > 0.12f ? s.reed.v[c] * 3f + s.meadow.v[c] : 0f);
        yield return Row(Haunt.Gulls, 6, 120f, 12f, "blown sand high over the shore, where gulls stand", c => l.grows[c] == Grows.Bare && l.toSea.v[c] < 160f ? 1f + l.Land.v[c] / 40f : 0f);
    }

    static float Nearest(LivingLand l, Vector2 p)
    {
        float best = 999f;
        foreach (var w in l.read.land.whales) best = Mathf.Min(best, (w.Tail - p).magnitude);
        return best;
    }

    public override float SoilAt(LivingLand l, int c) => Soil(l.grows[c]) * (1f + (l.grows[c] == Grows.Meadow ? l.own.v[c] * 1.6f : 0f));

    public override float Soil(Grows grows) => grows switch { Grows.Meadow => 1f, Grows.Scrub => 0.5f, Grows.Wood => 0.8f, _ => 0f };

    public override float Through(Grows grows) => grows switch { Grows.Wood => 1.08f, Grows.Scrub => 1.05f, _ => 1f };

    public override PeoplePlant Stump => null;

    public override PeoplePlant Hedge => new() { kind = IslandPlant.KelpHeap, shapes = 2, small = 0.6f, large = 0.95f, stem = 0.15f, sunk = 0.04f };

    public override PeoplePlant Orchard => null;
}
