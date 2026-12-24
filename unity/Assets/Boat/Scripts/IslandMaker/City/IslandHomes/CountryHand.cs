using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What the six later peoples of the ordinary islands share (CountryHand, a HomesHand): the order in which a farmstead's, a hamlet's or a small village's yard is laid (the well, the odd thing, the one lamp at the landing, the boats, the gate over the way up, the fire and its benches, the stall, the racks, the beds, the beasts, what stands by each house, the thing to find, the jetty, and on an inland farmstead the thing on the brow), each piece made by its own people's hand; a people says its pieces and adds what nobody else has (Own). The trade a place sells by is its first household's, so what is on the stall is seen being made in the first house.
public abstract class CountryHand : HomesHand
{
    protected const float Round = 2f * Mathf.PI;

    protected static float U(int seed, int k, int salt) => HomesHands.U(seed, k, salt);

    protected static Vector3 V(float x, float y, float z) => new(x, y, z);

    protected abstract string[] Planks { get; }
    protected abstract string Beast { get; }
    protected virtual string Edging => "a rope fence";
    protected virtual int Herd => 6;
    protected virtual float BoatReach => 1.7f;
    protected virtual bool BoatNearWays => true;

    protected abstract void Well(KitRecipe r, int seed);
    protected abstract void Lamp(KitRecipe r, int seed, float high);
    protected abstract void Boat(KitRecipe r, int seed);
    protected abstract void Fire(KitRecipe r, int seed);
    protected abstract void Bench(KitRecipe r, int seed);
    protected abstract void Stall(KitRecipe r, int seed, string goods);
    protected abstract void Rack(KitRecipe r, int seed, float length);
    protected abstract void Row(KitRecipe r, int seed, float wide, int crop);
    protected abstract void Edge(KitRecipe r, int seed, Vector3 to);
    protected abstract void Animal(KitRecipe r, int seed);
    protected abstract void Fuel(KitRecipe r, int seed);
    protected abstract void Line(KitRecipe r, int seed);
    protected abstract void Find(KitRecipe r, int seed);
    protected abstract void Restuffed(KitRecipe r, string biome);
    protected virtual (string name, float half, float high)? Gate => null;
    protected virtual void GateMade(KitRecipe r, int seed, float half, float high) { }

    void GateLaid(HomesLaying l, Action<KitRecipe, int> make, float half)
    {
        var laid = l.laid;
        var spots = new List<(Vector2 at, Vector2 facing)>();
        foreach (var (line, _) in laid.ways)
            for (int k = 1; k < line.Length; k++)
                for (float t = 0f; t < 1f; t += Mathf.Max(0.1f, 0.5f / Vector2.Distance(line[k - 1], line[k])))
                    if (Vector2.Lerp(line[k - 1], line[k], t) is var p && Vector2.Distance(p, laid.landing) is > 5f and < 24f) spots.Add((p, (line[k] - line[k - 1]).normalized));
        foreach (var (at, facing) in spots.Where(s => Mathf.Abs(Vector2.Dot(s.facing, laid.seaward)) > 0.6f).OrderBy(s => Mathf.Abs(Vector2.Distance(s.at, laid.landing) - 12f)))
        {
            var side = new Vector2(-facing.y, facing.x);
            var posts = new[] { at + side * (half + 0.2f), at - side * (half + 0.2f) };
            if (Mathf.Abs(l.High(posts[0]) - l.High(posts[1])) > 0.6f || posts.Any(p => l.High(p) < 0.4f || laid.ToWays(p) < 0.45f || laid.houses.Any(h => h.Outside(p) < 1f) || laid.houses.Any(h => Vector2.Distance(h.Door(this) + h.front, p) < 1.8f) || l.taken.Any(t => Vector2.Distance(t.at, p) < t.reach + 0.8f) || laid.beds.Any(b => b.Outside(p) < 0.8f))) continue;
            foreach (var p in posts) l.taken.Add((p, 0.8f, "", 0f));
            l.Put(Gate.Value.name, at, HomesLaying.Heading(facing), make);
            return;
        }
    }

    protected virtual void Own(HomesLaying l, Func<Action<KitRecipe, int>, Action<KitRecipe, int>> own) { }
    protected virtual void ByTheHouse(HomesLaying l, HomesHouse h, float side, Func<Action<KitRecipe, int>, Action<KitRecipe, int>> own) { }

    protected static int Good(int seed, int of) => HomesHands.Pick(seed, 1, 9951, of);

    protected static void Mark(KitRecipe r, string look) => r.Begin(KitPart.Post, look);

    public override KitRecipe Piece(string type, int seed)
    {
        var r = new KitRecipe(People, type, BuildingRole.Street, true, 0f, 0f, seed);
        Mark(r, Planks[0]);
        return r;
    }

    public override void Lay(HomesLaying l)
    {
        var laid = l.laid;
        if (laid.houses.Count == 0) return;
        int seed = laid.home.Seed;
        string biome = laid.home.island.recipe.biome.id;
        bool farm = laid.home.kind == HomesKind.Farmstead, village = laid.home.kind == HomesKind.Village;
        Vector2 shore = laid.landing, sea = laid.seaward, along = new(-sea.y, sea.x);
        Func<Action<KitRecipe, int>, Action<KitRecipe, int>> ours = make => (r, s) =>
        {
            make(r, s);
            Restuffed(r, biome);
        };
        l.taken.Add((laid.well, 1.6f, "the well", 0f));
        l.Put("the well", laid.well, HomesLaying.Heading(laid.well - laid.middle), ours(Well));
        if (laid.odd != null)
        {
            l.taken.Add((laid.oddAt, laid.odd.reach, laid.odd.name, 0f));
            l.Put(laid.odd.name, laid.oddAt, HomesLaying.Heading(laid.odd.place == HomesPlace.Heart ? laid.oddAt - laid.middle : -sea), ours(laid.odd.make));
        }
        if (!farm && Gate is { } gate) GateLaid(l, ours((r, s) => GateMade(r, s, gate.half, village ? gate.high : gate.high * 0.82f)), gate.half);
        l.Loose("the landing's lamp", shore - sea * 6.5f + along * 2.6f, HomesLaying.Heading(sea) - 90f, 0.8f, ours((r, s) => Lamp(r, s, 4.6f)), false, true, 60);
        Boats(l, farm, village, shore, sea, along, ours, seed);
        FireAndBenches(l, laid, farm, village, ours);
        string goods = HomesReason.Of(laid).good.shown;
        var market = farm ? laid.middle + (laid.byTheShore ? (shore - laid.middle).normalized : sea) * 7f : shore - sea * 15f + along * -3f;
        l.Loose("the stall", market, HomesLaying.Heading(farm ? laid.middle - market : sea) + (farm ? 180f : 0f), 1.5f, ours((r, s) => Stall(r, s, goods)), false, true, 60, 0.8f);
        for (int k = 0; k < (farm ? 1 : village ? 4 : 2); k++)
        {
            float length = village ? 5.2f : 3.4f;
            var at = farm ? laid.houses[0].Spot(-laid.houses[0].lot.wide, -2f) : shore - sea * (9f + 3f * (k % 2)) + along * (k % 2 == 0 ? 1f : -1f) * (7f + 4.5f * (k / 2));
            l.Long(k % 2 == 0 ? "a fish rack" : "a kelp rack", at, HomesLaying.Heading(along), length, 1f, ours((r, s) => Rack(r, s, length)));
        }
        Beds(l, laid, ours);
        Own(l, ours);
        for (int k = 0; k < Herd; k++) l.Loose(Beast, laid.middle + IslandShape.Compass(137.5f * k + seed % 360) * (5f + 1.6f * k), 77f * k + seed % 97, 0.55f, ours(Animal), true, true, 12, 1f);
        foreach (var h in laid.houses) Beside(l, h, ours);
        var last = laid.houses.OrderByDescending(h => Vector2.Distance(h.at, laid.landing)).First();
        l.Loose("the thing to find", last.Spot(last.lot.wide * 0.4f, -last.lot.deep * 0.5f - 1.6f), 40f, 0.5f, ours(Find), true, false, 60);
        if (village) HomesJetty.Lay(l, Planks[0], Planks[1], Planks[2], r => Restuffed(r, biome));
    }

    void Boats(HomesLaying l, bool farm, bool village, Vector2 shore, Vector2 sea, Vector2 along, Func<Action<KitRecipe, int>, Action<KitRecipe, int>> ours, int seed)
    {
        int boats = farm ? 1 : village ? 4 : 2 + (int)(1.9f * U(seed, 31, 11011));
        for (int k = 0; k < boats; k++)
        {
            float off = (k % 2 == 0 ? 1f : -1f) * (3.6f + 3.1f * (k / 2) + 0.8f * U(seed, k, 11013));
            l.Loose("a boat", shore - sea * (3.6f + 2.2f * U(seed, k, 11015)) + along * off, HomesLaying.Heading(sea) + 16f * KitNoise.Hash(seed, k, 11017), BoatReach, ours(Boat), false, BoatNearWays, 40, 0.25f);
        }
    }

    void FireAndBenches(HomesLaying l, HomesLaid laid, bool farm, bool village, Func<Action<KitRecipe, int>, Action<KitRecipe, int>> ours)
    {
        if (!farm)
        {
            l.Loose("the common fire", laid.middle + (laid.middle - laid.well).normalized * 1.4f, 0f, 1.1f, ours(Fire), false, false, 60);
            var hearth = l.taken.LastOrDefault(t => t.what == "the common fire");
            if (hearth.what != null)
                for (int k = 0; k < (village ? 4 : 3); k++)
                {
                    float a = HomesLaying.Heading(laid.ground.Weather) + 75f * (k - 1);
                    l.Loose("a bench", hearth.at + IslandShape.Compass(a) * 2.8f, a, 0.75f, ours(Bench));
                }
        }
        else
        {
            var h = laid.houses[0];
            float away = DoorOff(h) > 0f ? -1f : 1f;
            l.Loose("a bench", h.Door(this) + h.Across * (2.2f * away) + h.front * 0.7f, HomesLaying.Heading(h.front), 0.6f, ours(Bench));
        }
    }

    void Beds(HomesLaying l, HomesLaid laid, Func<Action<KitRecipe, int>, Action<KitRecipe, int>> ours)
    {
        foreach (var bed in laid.beds)
        {
            for (float b = -bed.deep * 0.5f + 0.6f; b < bed.deep * 0.5f - 0.3f; b += 0.95f) l.Put("a garden row", bed.Spot(0f, b), HomesLaying.Heading(bed.Up), ours((r, s) => Row(r, s, bed.wide - 0.8f, bed.crop % 3)), level: bed.floor, near: true);
            Vector2 c0 = bed.Spot(-bed.wide * 0.5f - 0.35f, -bed.deep * 0.5f - 0.35f), c1 = bed.Spot(bed.wide * 0.5f + 0.35f, -bed.deep * 0.5f - 0.35f), c2 = bed.Spot(bed.wide * 0.5f + 0.35f, bed.deep * 0.5f + 0.35f), c3 = bed.Spot(-bed.wide * 0.5f - 0.35f, bed.deep * 0.5f + 0.35f);
            foreach (var (a, b) in new[] { (c0, Vector2.Lerp(c0, c1, 0.35f)), (Vector2.Lerp(c0, c1, 0.5f), c1), (c1, c2), (c2, c3), (c3, c0) }) l.Run(Edging, a, b, 1.9f, (r, s, to) => ours((q, t) => Edge(q, t, to))(r, s));
        }
    }

    void Beside(HomesLaying l, HomesHouse h, Func<Action<KitRecipe, int>, Action<KitRecipe, int>> own)
    {
        int seed = h.seed;
        float side = U(seed, 1, 11021) < 0.5f ? -1f : 1f, w = h.lot.wide * 0.5f, d = h.lot.deep * 0.5f, turn = HomesLaying.Heading(h.front);
        l.Loose("a peat stack", h.Spot(side * (w + 0.8f), d * 0.2f), turn + 90f, 0.65f, own(Fuel), true, false, 10);
        ByTheHouse(l, h, side, own);
        if (h.lot.part != HomesPart.Home) return;
        if (U(seed, 2, 11023) < 0.75f) l.Loose("a drying line", h.Spot(side * 0.6f, -d - 2.1f), turn + 12f, 1.4f, own(Line), true, false, 14);
        Vector2 a = h.Spot(side * (w + 0.4f), -d - 0.2f), b = h.Spot(side * (w + 1.9f), -d - 3.5f), c = h.Spot(-side * w * 0.6f, -d - 4.3f);
        l.Run(Edging, a, b, 1.9f, (r, s, to) => own((q, t) => Edge(q, t, to))(r, s));
        l.Run(Edging, b, c, 1.9f, (r, s, to) => own((q, t) => Edge(q, t, to))(r, s));
    }
}
