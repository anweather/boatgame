using System;
using System.Collections.Generic;
using UnityEngine;

// Everything that stands of the new village at a moment (#1631, D8), a list of separate things each with a key that changes only when the thing does, so whoever draws it makes again only what a hand has changed since: the camp's fire and its sails, a sail over two spars, with a mat for each sleeper; what was saved, stacked over the tide line, a stack gone as its things find a home; the timber the crew brought and nobody has used, a log at a time; each home at its step of rising (RisingHome) with its yard once it is lived in; the village's fire with its seats, the board, the stall, the loom under its roof, the gong; the hopping stones, two young palms by the oldest one's door; the shore's canoes, racks and floats; and after the last roof what comes every second day (NewHomeLife, NewLifeThings), the lamp and the plants by each home, and the years on its roof. In the plan's own metres; drawn by the kit bench and by the game (NewHomeShown) alike.
public sealed class Stood
{
    public string key, name, slot;
    public Func<KitRecipe> make;
    public Vector3 corner;
    public float turn, reach;
    public bool solid, home;
    public int hut = -1;

    public Quaternion Turn => Quaternion.Euler(0f, turn, 0f);
}

public sealed class NewHomeStands
{
    public const int SticksAPile = 5, MostSticks = 45;
    public const float HopApart = 0.62f, CommonsFrom = 0.35f;
    public const int Hops = 9;

    public readonly HomeVillagePlan plan;
    public readonly NewCamp camp;
    public readonly VillageRising rising;
    public readonly NewHomeLife life;
    public readonly List<Stood> all = new();

    float Ground(Vector2 p) => plan.Ground(p);

    static float U(int k, int salt) => HomeParts.U(1631, k, salt);

    readonly bool flames;

    NewHomeStands(NewVillagePlan laid, VillageRising rising, bool flames)
    {
        this.flames = flames;
        plan = laid.village;
        camp = laid.camp;
        this.rising = rising;
        life = NewHomeLife.On(laid);
        Camp();
        foreach (var h in plan.huts) Home(h);
        Commons();
        Shore();
        Life();
    }

    public static List<Stood> At(NewVillagePlan laid, VillageRising rising, bool flames = true) => new NewHomeStands(laid, rising, flames).all;

    void Put(string key, string name, Vector2 at, float turn, float reach, bool solid, Action<KitRecipe, Func<Vector2, float>> lay, int hut = -1, string slot = null)
    {
        float y = Ground(at);
        Vector2 z = HomeVillageSite.Compass(turn), x = new(z.y, -z.x);
        all.Add(new Stood
        {
            key = key, name = name, corner = new Vector3(at.x, y, at.y), turn = turn, reach = reach, solid = solid, hut = hut, slot = slot,
            make = () =>
            {
                var r = new KitRecipe("plain", name, BuildingRole.Street, true, 0f, 0f, 7) { floor = 0f };
                lay(r, p => Ground(at + x * p.x + z * p.y) - y);
                return r;
            },
        });
    }

    void Home(HomeHut h)
    {
        var t = rising.Thing(RisingKind.Home, h.index) ?? rising.Thing(RisingKind.CanoeShed, h.index);
        int step = RisingHome.StepOf(t);
        if (step < 0) return;
        float days = step < RisingHome.Steps ? 0f : (float)((rising.now - t.done) / RisingSettings.Default.daySeconds);
        int aged = NewHomeLife.RoofStage(days);
        all.Add(new Stood { key = aged > 0 ? $"home {h.index} {step} aged {aged}" : $"home {h.index} {step}", slot = $"home {h.index}", name = h.name, corner = new Vector3(h.at.x, h.floor, h.at.y), turn = h.doorTo, reach = Mathf.Max(h.wide, h.deep) * 0.5f + 2f, solid = true, home = true, hut = h.index, make = () => RisingHome.Make(plan, h, step, aged * NewHomeLife.RoofSteps) });
        if (step < RisingHome.Steps || h.form == HomeForm.Shed) return;
        int green = NewHomeLife.PlantStage(days);
        Put($"yard {h.index} grown {green}", "what is about " + h.name, h.at, 0f, 9f, false, (r, under) =>
        {
            var plants = life.plants[h.index];
            for (int k = 0; k < plants.Count; k++)
            {
                var at = plants[k].at - h.at;
                NewLifeThings.Plant(r, new Vector3(at.x, under(at) - 0.03f, at.y), plants[k].kind, green, h.index * 9 + k);
            }
            if (life.lamps[h.index] is { } lamp)
            {
                var at = lamp - h.at;
                NewLifeThings.Lamp(r, new Vector3(at.x, under(at), at.y), 2.1f, h.index + 90);
            }
            foreach (var y in plan.things)
            {
                if (y.hut != h.index || y.inside) continue;
                var at = y.at - h.at;
                ThingPieces.Put(r, ThingKit.Make(y.kind, y.variation, y.onWall), new Vector3(at.x, y.y - Ground(h.at), at.y), Quaternion.Euler(0f, y.turn, 0f) * Quaternion.Euler(0f, 0f, y.use is YardUse.Dropped or YardUse.Tipped && y.tipped > 0f ? 90f : y.lean));
            }
        }, h.index, $"yard {h.index}");
        if (h.index == HomeVillageData.Elders) Put("young palms", "two young palms from home", h.at + h.Front * (h.deep * 0.5f + 1.1f), h.doorTo, 2.5f, false, (r, under) =>
        {
            foreach (float s in new[] { -1f, 1f }) YoungPalm(r, new Vector3(s * 1.55f, under(new Vector2(s * 1.55f, 0f)), 0f), 1.5f + 0.25f * s, 3 + (int)s);
        });
    }

    static void YoungPalm(KitRecipe r, Vector3 foot, float high, int seed)
    {
        r.Begin(KitPart.Post, CityLooks.TreeBark);
        var top = foot + new Vector3(0.06f, high * 0.45f, -0.05f);
        HomeParts.Bar(r, CityLooks.TreeBark, foot - Vector3.up * 0.1f, top, 0.11f);
        var g = new Grown(r) { shown = GrownShown.Whole };
        HomeParts.Puff(r, top + Vector3.up * 0.2f, new Vector3(1.1f, 0.8f, 1.1f) * high * 0.7f, CityLooks.LeafLight, seed);
        for (int k = 0; k < 7; k++) HomeParts.Blade(g, k % 3 == 0 ? CityLooks.LeafLight : CityLooks.Leaf, top, HomeParts.Way(51f * k + 20f * U(seed + k, 8525)) + Vector3.up * (0.9f + 0.8f * U(seed + k, 8527)), high * 0.8f, high * 0.17f, 0.5f, 5);
    }

    void Camp()
    {
        if (rising.PeopleAshore > 0)
        {
            bool burns = rising.FireLit && !rising.EveryoneHoused;
            bool small = rising.deeds.fireBy != FireBy.Nobody && rising.Fire.step < FireStep.Logs, wakes = burns && flames && rising.Fire.step != FireStep.Whole;
            Put(small ? "camp fire, small wood" : burns ? "camp fire" : "camp fire, cold", "the first fire", camp.fire, 0f, 1.6f, false, (r, _) =>
            {
                if (small || wakes) HomeParts.Wakes(r, Vector3.zero, 1.35f, 11, flames ? rising.Fire : default);
                else HomeParts.Fire(r, Vector3.zero, 1.35f, 11, burns && flames, 0.8f);
            });
            for (int k = 0; k < camp.seats.Count; k++)
            {
                int n = k;
                var out_ = camp.seats[k] - camp.fire;
                Put($"camp seat {k}", "a drift log to sit on", camp.seats[k], Mathf.Atan2(out_.x, out_.y) * Mathf.Rad2Deg + 90f, 1.2f, true, (r, under) =>
                {
                    r.Begin(KitPart.Beam, CityLooks.Drift);
                    HomeParts.Bar(r, CityLooks.Drift, new Vector3(0f, under(new Vector2(0f, -0.95f)) + 0.17f, -0.95f), new Vector3(0.05f, under(new Vector2(0f, 0.95f)) + 0.17f, 0.95f), 0.36f, SolidShape.Smooth);
                    if (n == 1) HomeParts.Bar(r, CityLooks.Drift, new Vector3(0.1f, 0.2f, 0.4f), new Vector3(0.62f, 0.42f, 0.7f), 0.1f);
                });
            }
        }
        for (int k = 0; k < camp.sails.Count; k++)
        {
            var s = camp.sails[k];
            int own = k;
            int step = rising.SailStep(rising.Under(s.huts[0]));
            if (step > 0) Put(step == VillageRising.SailSteps ? $"sail {k}" : $"sail {k} {step}", "a sail over two spars", s.at, s.turn, 4.5f, true, (r, under) => Sail(r, step == VillageRising.SailSteps ? s : s.Raised((float)step / VillageRising.SailSteps), own, under));
        }
        for (int k = 0; k < camp.sails.Count; k++)
        {
            var s = camp.sails[k];
            int own = k;
            if (rising.UnderLeaves(rising.Under(s.huts[0]))) Put($"leaves {k}", "palm leaves over two spars", s.at, s.turn, 4.5f, true, (r, under) => Sail(r, s, own, under, true), slot: $"sail {k}");
        }
        foreach (var s in camp.stacks)
        {
            if (!rising.deeds.Saved(s.thing) || Taken(s.thing) || !rising.Stacked(s.thing)) continue;
            var stack = s;
            Put($"saved {s.thing}", NewCamp.Words(s.thing), s.at, s.turn, 1.6f, true, (r, under) => Saved(r, stack.thing));
        }
        int sticks = Mathf.Min(MostSticks, rising.pile * SticksAPile);
        if (sticks > 0) Put($"timber {sticks}", "the timber the crew brought", camp.timber, camp.facing + 90f, 2.6f, true, (r, under) => RisingHome.Heap(r, Vector3.zero, sticks, under, 90, 3.4f));
    }

    bool CommonsStand => rising.things[0].Whole;

    bool LoomStands => rising.Thing(RisingKind.LoomShelter).Whole;

    bool Taken(SavedThing thing) => thing switch
    {
        SavedThing.Loom => LoomStands,
        SavedThing.Cloth => rising.Housed(HomeVillageData.Weaver),
        SavedThing.SeedNuts => rising.Housed(HomeVillageData.Kept),
        SavedThing.Nets => rising.Housed(HomeVillageData.FisherFamily),
        SavedThing.Chest => CommonsStand,
        SavedThing.Food => rising.EveryoneHoused,
        _ => true,
    };

    static void Leaves(Grown g, Func<int, int, Vector3> on, int n, int m, int seed)
    {
        for (int row = 0; row < m; row++)
            for (int i = 0; i < n; i++)
            {
                int across = i, down = row;
                float droops = 0.05f + 0.07f * U(seed * 40 + i, 8541 + row), aside = 0.3f * (U(seed * 40 + i, 8551 + row) - 0.5f);
                g.Leaf(1, 2, (e, j) =>
                {
                    Vector3 a = on(across, Mathf.Min(m, down + (j == 2 ? 1 : 0))), b = on(across + 1, Mathf.Min(m, down + (j == 2 ? 1 : 0)));
                    if (j == 1) (a, b) = ((on(across, down) + on(across, down + 1)) * 0.5f, (on(across + 1, down) + on(across + 1, down + 1)) * 0.5f);
                    return Vector3.LerpUnclamped(a, b, e + aside * j * 0.5f) + Vector3.up * (0.03f * (row % 2) + (j == 1 ? 0.05f : 0f) - (j == 2 ? droops : 0f));
                }, (i + row) % 4 == 0 ? CityLooks.LeafLight : (i + row) % 4 == 2 ? CityLooks.OldPlait : CityLooks.Leaf);
            }
    }

    static void Sail(KitRecipe r, CampSail s, int seed, Func<Vector2, float> under, bool leaves = false)
    {
        float half = s.wide * 0.5f, deep = s.deep * 0.5f, lean = 0.12f * (U(seed, 8531) - 0.5f);
        Vector3 On(float x, float z, float up) => new(x, under(new Vector2(x, z)) + up, z);
        Vector3 a = On(-half, deep, s.high), b = On(half, deep, s.high + lean), c = On(-half, -deep, s.low), d = On(half, -deep, s.low);
        r.Begin(KitPart.Post, CityLooks.ShipOak);
        foreach (float e in new[] { -1f, 1f })
        {
            var head = e < 0f ? a : b;
            HomeParts.Bar(r, CityLooks.ShipOakPale, On(e * half, deep, -0.4f), head + new Vector3(e * 0.03f, 0.5f, 0.04f), 0.1f);
            r.Add(SolidShape.Round, CityLooks.Rope, head, new Vector3(0.16f, 0.13f, 0.16f), Quaternion.identity);
            var peg = On(e * (half + 0.75f), deep + 1.15f, 0.04f);
            HomeParts.Bar(r, CityLooks.Rope, head, peg, 0.022f, SolidShape.Box);
            HomeParts.Bar(r, CityLooks.Drift, peg - Vector3.up * 0.2f, peg + new Vector3(e * 0.08f, 0.16f, 0.08f), 0.05f);
            HomeParts.Bar(r, CityLooks.Drift, On(e * half, -deep, -0.2f), On(e * half, -deep, s.low + 0.12f), 0.06f);
        }
        const int n = 10, m = 7;
        Vector3 P(int i, int j)
        {
            float u = (float)i / n, v = (float)j / m, belly = 0.34f * Mathf.Sin(Mathf.PI * u) * Mathf.Sin(Mathf.PI * (0.22f + 0.62f * v)) + 0.035f * KitNoise.Noise(u * 4f + seed, v * 4f, 8533);
            return Vector3.Lerp(Vector3.Lerp(a, b, u), Vector3.Lerp(c, d, u), v) + Vector3.down * belly;
        }
        var g = new Grown(r);
        if (leaves) Leaves(g, P, n, m, seed);
        else g.Leaf(n, m, P, seed % 2 == 0 ? CityLooks.ShipCanvasOld : CityLooks.ShipCanvas);
        for (int i = 2; i < n && !leaves; i += 3)
        {
            int at = i;
            g.Leaf(1, m, (e, j) => Vector3.Lerp(P(at, j), P(at + 1, j), 0.1f * e) + Vector3.up * 0.012f, CityLooks.ShipCanvasOld);
        }
        r.Begin(KitPart.Lashing, CityLooks.Rope);
        for (int i = 0; i < n; i++) HomeParts.Bar(r, CityLooks.Rope, P(i, 0), P(i + 1, 0), 0.03f, SolidShape.Box);
        r.canopies.Add(new KitCanopy(new Vector3(0f, 1.2f, 0f), Mathf.Max(half, deep)));
        foreach (var p in s.sleepers)
        {
            var off = p.at - s.at;
            float x = Vector2.Dot(off, s.Across), lng = p.age == HomeAge.Child ? 1.35f : 1.85f;
            int own = p.hut * 7 + Mathf.RoundToInt(x * 10f);
            string cloth = (own & 3) switch { 0 => CityLooks.Indigo, 1 => CityLooks.Linen, 2 => CityLooks.Saffron, _ => CityLooks.Pandanus };
            g.Leaf(2, 4, (i, j) => On(x + (i - 1) * 0.29f, (j / 4f - 0.5f) * lng, 0.035f), CityLooks.Pandanus, CityLooks.OldPlait);
            g.Leaf(3, 1, (i, j) => On(x + (i / 3f - 0.5f) * 0.56f, -lng * 0.5f + 0.34f * j, 0.06f + 0.035f * U(own + i, 8535)), cloth);
        }
    }

    static void Saved(KitRecipe r, SavedThing thing)
    {
        r.Begin(KitPart.Tub, CityLooks.DarkWood);
        switch (thing)
        {
            case SavedThing.Chest:
                HomeVillageKit.Chest(r, Vector3.zero, 0f);
                break;
            case SavedThing.Nets:
                for (int k = 0; k < 7; k++) r.Add(SolidShape.Dome, k % 3 == 1 ? CityLooks.OldPlait : CityLooks.Net, new Vector3((k % 3 - 1) * 0.36f, 0.12f + 0.13f * (k / 3), (k / 3 - 0.8f) * 0.32f), new Vector3(0.72f, 0.3f, 0.6f), Quaternion.Euler(0f, k * 40f, 0f));
                for (int k = 0; k < 9; k++) r.Add(SolidShape.Round, k % 3 == 0 ? CityLooks.Saffron : CityLooks.Drift, new Vector3(0.75f * (U(k, 8541) - 0.5f) * 1.6f, 0.24f + 0.16f * U(k, 8543), 0.7f * (U(k, 8545) - 0.5f)), new Vector3(0.12f, 0.17f, 0.12f), Quaternion.Euler(90f * U(k, 8547), 70f * k, 0f));
                break;
            case SavedThing.Loom:
                Loom(r, Vector3.zero, 0.35f);
                break;
            case SavedThing.Cloth:
                for (int k = 0; k < 6; k++) HomeParts.Bar(r, (k % 3) switch { 0 => CityLooks.Saffron, 1 => CityLooks.Pandanus, _ => CityLooks.Linen }, new Vector3(-0.55f + 0.05f * k, 0.12f + 0.2f * (k / 3), (k % 3 - 1f + 0.5f * (k / 3)) * 0.25f), new Vector3(0.5f + 0.04f * k, 0.12f + 0.2f * (k / 3), (k % 3 - 1f + 0.5f * (k / 3)) * 0.25f), 0.23f);
                break;
            case SavedThing.SeedNuts:
                HomeParts.Coconuts(r, Vector3.zero, 15, 21);
                HomeParts.Basket(r, new Vector3(0.62f, 0f, 0.1f), 0.5f, 0.36f, CityLooks.TreeBark, 22);
                break;
            default:
                HomeParts.Jar(r, new Vector3(-0.5f, 0f, 0f), 0.44f, 0.62f, CityLooks.OldPlait, 31);
                HomeParts.Basket(r, new Vector3(0f, 0f, 0.12f), 0.52f, 0.4f, CityLooks.LeafLight, 32);
                HomeParts.Basket(r, new Vector3(0.55f, 0f, -0.08f), 0.46f, 0.34f, CityLooks.Stockfish, 33);
                HomeParts.Jar(r, new Vector3(0.18f, 0f, -0.42f), 0.36f, 0.5f, CityLooks.GourdSkin, 34);
                break;
        }
    }

    static void Loom(KitRecipe r, Vector3 at, float woven)
    {
        r.Begin(KitPart.Beam, CityLooks.DarkWood);
        foreach (float x in new[] { -0.85f, 0.85f }) KitParts.Post(r, CityLooks.DarkWood, at + new Vector3(x, -0.25f, 0f), 2.15f, 0.1f);
        foreach (float y in new[] { 0.45f, 1.85f }) HomeParts.Bar(r, CityLooks.DarkWood, at + new Vector3(-1f, y, 0f), at + new Vector3(1f, y, 0f), 0.09f);
        float top = 0.5f + 1.2f * woven;
        var g = new Grown(r);
        g.Leaf(6, 5, (i, j) => at + new Vector3(Mathf.Lerp(-0.74f, 0.74f, i / 6f), Mathf.Lerp(0.5f, top, j / 5f), 0.01f), CityLooks.Pandanus);
        g.Leaf(6, 1, (i, j) => at + new Vector3(Mathf.Lerp(-0.74f, 0.74f, i / 6f), Mathf.Lerp(0.5f, top, 0.45f) + 0.1f * j, 0.03f), CityLooks.Saffron);
        for (int k = 0; k < 22; k++) HomeParts.Bar(r, CityLooks.Linen, at + new Vector3(-0.73f + 0.0695f * k, top, 0.01f), at + new Vector3(-0.73f + 0.0695f * k, 1.84f, 0.01f), 0.012f, SolidShape.Box);
    }

    void Commons()
    {
        var t = rising.things[0];
        if (!t.Begun) return;
        bool whole = t.Whole, lived = rising.SmokeOverTheVillage;
        var fire = plan.Piece(HomePieceKind.Fire);
        Put(lived ? "hearth lit" : "hearth", "the village's fire", fire.at, plan.site.Facing, 1.8f, false, (r, _) =>
        {
            HomeParts.Fire(r, Vector3.zero, 1.7f, 3, lived && flames);
            if (!lived) return;
            foreach (float s in new[] { -1f, 1f }) HomeParts.Bar(r, CityLooks.TreeBark, new Vector3(s * 1.05f, -0.1f, 0.1f), new Vector3(s * 0.95f, 1.35f, 0f), 0.08f);
            HomeParts.Bar(r, CityLooks.TreeBark, new Vector3(-1.15f, 1.32f, 0f), new Vector3(1.15f, 1.32f, 0f), 0.07f);
            for (int k = 0; k < 4; k++) StiltParts.Fish(r, new Vector3(-0.55f + 0.36f * k, 1.3f, 0f), 0.36f, 90f, CityLooks.Stockfish);
        });
        int seat = 0, old = Older(t), older = Older(rising.Thing(RisingKind.LoomShelter));
        foreach (var p in plan.pieces)
        {
            int n = seat;
            switch (p.kind)
            {
                case HomePieceKind.Seat when whole:
                    seat++;
                    Put($"seat {n}", "a log seat", p.at, p.turn, 1.4f, true, (r, _) => HomeParts.Seat(r, Vector3.zero, 0f, HomeVillageSite.LogHalf, 0.4f, n));
                    break;
                case HomePieceKind.Bench when lived:
                    Put("bench", "the bench", p.at, p.turn, 1.4f, true, (r, _) =>
                    {
                        StiltParts.Slat(r, CityLooks.ShipOak, new Vector3(0f, 0.42f, -1.15f), new Vector3(0f, 0.42f, 1.15f), 0.36f, 0.07f, Vector3.up);
                        r.Rest(Vector3.up * 0.46f, 90f, RestPose.Seat, 2);
                        foreach (float z in new[] { -0.8f, 0.8f }) HomeParts.Stone(r, new Vector3(0f, 0.12f, z), new Vector3(0.2f, 0.26f, 0.2f), 40f * z, 71, CityLooks.OldCoral);
                    });
                    break;
                case HomePieceKind.AskBoard when Begun(t, 0.05f):
                    int step = whole ? 3 : 1 + (int)(t.share * 2.9f);
                    Put($"board {step} {old}", "the board", p.at, p.turn, 1.6f, true, (r, _) => Board(r, step, Aged(old)), slot: "board");
                    break;
                case HomePieceKind.Stall when Begun(t, CommonsFrom):
                    int up = whole ? 3 : 1 + (int)((t.share - CommonsFrom) / (1f - CommonsFrom) * 1.99f);
                    Put($"stall {up} {old}", "the stall", p.at, p.turn, 3f, true, (r, under) => Stall(r, p.half, up, under, Aged(old)), slot: "stall");
                    break;
                case HomePieceKind.Shelter:
                    var l = rising.Thing(RisingKind.LoomShelter);
                    if (!Begun(l, 0f)) break;
                    int s = l.Whole ? 4 : 1 + (int)(l.share * 2.99f);
                    Put($"loom shelter {s} {older}", "the loom under its roof", p.at, p.turn, 4f, true, (r, under) => Shelter(r, p.half - Vector2.one * 0.4f, s, under, Aged(older)), slot: "loom shelter");
                    break;
                case HomePieceKind.Gong when lived:
                    Put("gong", "the gong", p.at, p.turn, 1.4f, false, (r, _) => Gong(r));
                    break;
            }
        }
        if (rising.PeopleHoused >= 12) HoppingStones();
    }

    int Older(RisingThing t) => t.Whole ? NewHomeLife.RoofStage((float)((rising.now - t.done) / RisingSettings.Default.daySeconds)) : 0;

    static float Aged(int stage) => 0.1f + NewHomeLife.RoofAge(stage * NewHomeLife.RoofSteps, 0);

    static bool Begun(RisingThing t, float share) => t.Whole || t.stage >= RisingStage.Ground && t.share > share;

    static void Board(KitRecipe r, int step, float age)
    {
        foreach (float x in new[] { -0.82f, 0.82f }) if (x < 0f || step > 1) KitParts.Post(r, CityLooks.Drift, new Vector3(x, -0.4f, 0f), 2.6f, 0.14f);
        if (step < 2) return;
        for (int k = 0; k < (step > 2 ? 4 : 2); k++) StiltParts.Slat(r, k == 1 ? CityLooks.ShipOakPale : CityLooks.WornPlank, new Vector3(-0.95f, 0.85f + 0.25f * k, 0.06f), new Vector3(0.95f, 0.86f + 0.25f * k, 0.06f), 0.23f, 0.05f, Vector3.forward);
        if (step < 3) return;
        VillageLayer.LittleRoof(r, new Vector3(0f, 2.05f, 0f), 0f, 1.25f, 0.55f, 0.55f, 5, age);
        for (int k = 0; k < 5; k++) r.Add(SolidShape.Box, k % 2 == 0 ? CityLooks.Pandanus : CityLooks.Linen, new Vector3(-0.66f + 0.33f * k, 1.2f + 0.2f * (k % 2), 0.1f), new Vector3(0.2f, 0.26f, 0.015f), Quaternion.Euler(0f, 0f, 8f * (U(k, 8551) - 0.5f)));
    }

    static void Stall(KitRecipe r, Vector2 half, int step, Func<Vector2, float> under, float age)
    {
        foreach (float x in new[] { -half.x, half.x })
            foreach (float z in new[] { -half.y, half.y })
            {
                float g = under(new Vector2(x, z));
                KitParts.Post(r, CityLooks.Drift, new Vector3(x, g - 0.35f, z), 2.45f - g, 0.13f);
            }
        if (step < 2) return;
        foreach (float z in new[] { half.y - 0.45f, half.y - 0.2f, half.y + 0.05f }) StiltParts.Slat(r, CityLooks.WornPlank, new Vector3(-half.x, 0.82f, z), new Vector3(half.x, 0.82f, z), 0.24f, 0.05f, Vector3.up);
        if (step < 3) return;
        VillageLayer.LittleRoof(r, new Vector3(0f, 2.05f, 0f), 0f, half.x + 0.55f, half.y + 0.55f, 1f, 6, age);
        HomeParts.Basket(r, new Vector3(-0.8f, 0.85f, half.y - 0.2f), 0.46f, 0.24f, CityLooks.LeafLight, 8);
        HomeParts.Basket(r, new Vector3(-0.15f, 0.85f, half.y - 0.2f), 0.42f, 0.22f, CityLooks.Coral, 9);
        HomeParts.Coconuts(r, new Vector3(half.x * 0.6f, under(new Vector2(half.x * 0.6f, -0.2f)), -0.2f), 8, 5);
        HomeVillageKit.Chest(r, new Vector3(-half.x * 0.45f, 0.02f, -half.y * 0.45f), 8f);
    }

    static void Shelter(KitRecipe r, Vector2 half, int step, Func<Vector2, float> under, float age)
    {
        foreach (float x in new[] { -half.x, 0f, half.x })
            foreach (float z in new[] { -half.y, half.y })
            {
                float g = under(new Vector2(x, z));
                KitParts.Post(r, CityLooks.TreeBark, new Vector3(x, g - 0.4f, z), 2.75f - g, 0.15f);
            }
        if (step < 2) return;
        foreach (float z in new[] { -half.y, half.y }) HomeParts.Bar(r, CityLooks.Drift, new Vector3(-half.x - 0.3f, 2.35f, z), new Vector3(half.x + 0.3f, 2.35f, z), 0.12f);
        foreach (float x in new[] { -half.x, 0f, half.x }) HomeParts.Bar(r, CityLooks.Drift, new Vector3(x, 2.4f, -half.y - 0.2f), new Vector3(x, 2.4f, half.y + 0.2f), 0.1f);
        if (step < 3) return;
        VillageLayer.LittleRoof(r, new Vector3(0f, 2.4f, 0f), 0f, half.x + 0.8f, half.y + 0.8f, 1.5f, 91, age);
        if (step < 4) return;
        Loom(r, Vector3.zero, 0.7f);
        HomeParts.Basket(r, new Vector3(1.35f, under(new Vector2(1.35f, 0.4f)), 0.4f), 0.42f, 0.32f, CityLooks.Saffron, 6);
    }

    static void Gong(KitRecipe r)
    {
        foreach (float z in new[] { -0.56f, 0.56f }) KitParts.Post(r, CityLooks.DarkWood, new Vector3(0f, -0.3f, z), 2.35f, 0.15f);
        HomeParts.Bar(r, CityLooks.DarkWood, new Vector3(0f, 2f, -0.68f), new Vector3(0f, 2f, 0.68f), 0.13f);
        r.Handled(HandWords.Gong, () =>
        {
            r.Add(SolidShape.Smooth, CityLooks.GourdSkin, new Vector3(0f, 1.25f, 0f), new Vector3(0.95f, 0.07f, 0.95f), Quaternion.Euler(0f, 0f, 90f));
            r.Add(SolidShape.Dome, CityLooks.GourdSkin, new Vector3(0.03f, 1.25f, 0f), new Vector3(0.34f, 0.1f, 0.34f), Quaternion.Euler(0f, 0f, -90f));
        });
        foreach (float z in new[] { -0.3f, 0.3f }) HomeParts.Bar(r, CityLooks.Rope, new Vector3(0f, 1.98f, z), new Vector3(0f, 1.6f, z), 0.03f, SolidShape.Box);
    }

    public static readonly (int across, int along)[] HopSquares = { (0, 0), (0, 1), (-1, 2), (1, 2), (0, 3), (-1, 4), (1, 4), (0, 5), (0, 6) };

    public static Vector2? HopsAt(HomeVillagePlan plan)
    {
        for (float out_ = 7.5f; out_ < 15f; out_ += 0.75f)
            for (int k = 0; k < 24; k++)
            {
                var at = plan.site.middle + HomeVillageSite.Compass(plan.site.Facing + 200f + k * 15f) * out_;
                bool free = true;
                foreach (var h in plan.huts) free &= h.Outside(at) > 3.2f;
                foreach (var p in plan.pieces) free &= p.Outside(at) > 2.6f;
                foreach (var w in plan.ways) free &= w.Distance(at) > 2.3f;
                if (free) return at;
            }
        return null;
    }

    void HoppingStones()
    {
        if (HopsAt(plan) is not { } at) return;
        Put("hopping stones", "the hopping stones", at, plan.site.Facing + 65f, 2.6f, false, (r, under) =>
        {
            r.Begin(KitPart.Footing, CityLooks.Coral);
            for (int k = 0; k < Hops; k++)
            {
                var (across, along) = HopSquares[k];
                var p = new Vector2(across * HopApart * 0.52f, (along - 3f) * HopApart);
                r.Add(SolidShape.Smooth, k % 4 == 1 ? CityLooks.OldCoral : CityLooks.Coral, new Vector3(p.x, under(p) + 0.025f, p.y), new Vector3(0.48f + 0.07f * U(k, 8561), 0.09f, 0.46f + 0.07f * U(k, 8563)), Quaternion.Euler(0f, 50f * k, 0f));
            }
        });
    }

    void Shore()
    {
        int n = 0;
        foreach (var s in plan.shore)
        {
            int own = n++;
            bool canoe = s.kind == HomeShoreKind.Canoe;
            if (canoe ? s.hut == HomeVillageData.Shed && !rising.Thing(RisingKind.CanoeShed, HomeVillageData.Shed).Whole || !rising.FireLit : rising.PeopleHoused == 0) continue;
            var shore = s;
            Put($"shore {own}", s.name, s.at, s.turn, s.lng * 0.5f + 0.5f, canoe, (r, under) =>
            {
                float half = shore.lng * 0.5f;
                if (canoe) HomeParts.Canoe(r, new Vector3(0f, shore.upturned ? 0.62f : 0.02f, 0f), 0f, shore.lng, own + 11, shore.upturned ? null : own % 3 == 0 ? CityLooks.Indigo : own % 3 == 1 ? CityLooks.FlameDeep : null, false, !shore.upturned && shore.hut != HomeVillageData.Shed, shore.upturned ? 180f : 0f);
                else if (shore.kind == HomeShoreKind.NetRack)
                {
                    foreach (float z in new[] { -half, 0f, half }) KitParts.Post(r, CityLooks.Drift, new Vector3(0f, under(new Vector2(0f, z)) - 0.3f, z), 2.2f, 0.1f);
                    HomeParts.Bar(r, CityLooks.Drift, new Vector3(0f, 1.8f, -half - 0.2f), new Vector3(0f, 1.8f, half + 0.2f), 0.08f);
                    HomeParts.Net(r, new Vector3(0.06f, 1.78f, -half), new Vector3(0.06f, 1.78f, half), 1.3f, 0.12f, own);
                }
                else
                    for (int k = 0; k < 14; k++) r.Add(SolidShape.Round, k % 3 == 0 ? CityLooks.Saffron : CityLooks.Drift, new Vector3(0.11f * Mathf.Sqrt(k) * Mathf.Cos(k * 2.4f), 0.06f + (k < 5 ? 0.1f : 0f), 0.11f * Mathf.Sqrt(k) * Mathf.Sin(k * 2.4f)), new Vector3(0.11f, 0.17f, 0.11f), Quaternion.Euler(90f, 47f * k, 0f));
            });
        }
    }

    void Life()
    {
        bool felled = rising.PeopleHoused > 0, planted = false;
        var fire = plan.site.middle;
        if (rising.EveryoneHoused && life.greens.Count > 0)
        {
            int grown = NewHomeLife.PlantStage((float)rising.DaysSinceLanding - NewHomeLife.From);
            Put($"greens {grown}", "what grows where nobody walks", fire, 0f, 30f, false, (r, under) =>
            {
                for (int k = 0; k < life.greens.Count * Mathf.Min(1f, 0.4f + 0.2f * grown); k++)
                {
                    var at = life.greens[k].at - fire;
                    NewLifeThings.Plant(r, new Vector3(at.x, under(at) - 0.03f, at.y), life.greens[k].kind, Mathf.Clamp(grown - k % 3, 0, 4), 300 + k);
                }
            }, slot: "greens");
        }
        var stumps = life.stumps.ConvertAll(p => p - fire);
        foreach (var n in life.Of(rising))
        {
            var t = n.Thing;
            var p = n.place;
            string own = "life " + t.kind;
            if (t.kind == LifeKind.YoungPalms && n.Whole)
            {
                planted = true;
                int grown = NewHomeLife.Stage(t.kind, n.Days);
                var palms = p.points.ConvertAll(q => q - fire);
                Put($"{own} {grown}", t.name, fire, 0f, 26f, false, (r, under) => NewLifeThings.Palms(r, palms, stumps, grown, under), slot: own);
                continue;
            }
            if (t.kind is LifeKind.YoungPalms or LifeKind.WhiteStones or LifeKind.OldBoard && !n.Whole) continue;
            if (t.kind == LifeKind.WhiteStones)
            {
                var stones = p.points.ConvertAll(q => q - fire);
                if (n.Whole) Put(own, t.name, fire, 0f, 60f, false, (r, under) => NewLifeThings.Stones(r, stones, under), slot: own);
                continue;
            }
            float reach = t.half.magnitude + 0.6f;
            if (!n.Whole)
            {
                Put(own + " begun", t.name + ", begun", p.at, p.turn, reach, t.kind != LifeKind.Garden && t.solid, (r, under) => NewLifeThings.Making(r, t, under), slot: own);
                continue;
            }
            int stage = NewHomeLife.Stage(t.kind, n.Days);
            Put($"{own} {stage}", t.name, p.at, p.turn, reach, t.solid, (r, under) => NewLifeThings.Lay(r, t, stage, under), t.kind == LifeKind.WayLamp ? t.hut : -1, own);
        }
        if (felled && !planted) Put("life YoungPalms stumps", "the stumps of the first palms", fire, 0f, 26f, false, (r, under) => NewLifeThings.Palms(r, stumps, stumps, -1, under), slot: "life " + LifeKind.YoungPalms);
    }
}
