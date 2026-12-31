using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The rules of the other grounds a city is made on that had their life before it (#1807), beside the green downs' (PlantRulesLiving): each kind's own plants, laid where the land is said to grow them in place of by drifts. A volcano: ohia with tree ferns under it on old ground, fern and a few young trees on newer lava, lichen and cinders on the newest, grass on old ash. Tide flats: tall mangroves on the banks and small ones out on the mud, nipa in the sweet creeks, hibiscus on the first dry land. Salt flats: palms at the wells, saltbush round them, glasswort on the wet flats, dry grass over the sand. A whale shore: air kelp and the greenest rye where bones feed the ground, marram on the rest. A bird cliff: tussock and burrows behind the brow, mallow in the lee, short turf farther in. A hide: thickets, hair and weed, bare where it is warm. A mushroom wood: glow moss and shelves in the great caps' shade, young caps and rings of little ones at its edge, puffballs and fern in the open.
public static partial class PlantRules
{
    static readonly Dictionary<string, PlantRule[]> livingKinds = new()
    {
        [ConeBiome] = Whole(LivingLava(), ConeBiome),
        ["mangrove"] = Whole(LivingMud(), "mangrove"),
        [SaltBiome] = Whole(LivingSalt(), SaltBiome),
        ["whalefall"] = Whole(LivingBones(), "whalefall"),
        ["birdmount"] = Whole(LivingBirds(), "birdmount"),
        [GiantBiome] = Beached(LivingHide(), GiantBiome),
        ["fungus"] = Whole(LivingCaps(), "fungus"),
    };

    public static IEnumerable<string> LivingBiomes
    {
        get
        {
            yield return LivingBiome;
            foreach (string biome in livingKinds.Keys) yield return biome;
        }
    }

    static PlantRule[] Gated(PlantRule[] own, params (IslandPlant kind, Func<PlantPlace, float> where)[] by)
    {
        var all = new List<PlantRule>();
        foreach (var rule in own)
            foreach (var (kind, where) in by)
                if (rule.kind == kind)
                {
                    rule.where = where ?? rule.where;
                    all.Add(rule);
                    break;
                }
        return all.ToArray();
    }

    static PlantRule[] Beached(PlantRule[] own, string biome) => own.Concat(PlantBeaches.Of(biome)).ToArray();

    static PlantRule[] With(PlantRule[] own, params PlantRule[] more)
    {
        var all = new List<PlantRule>();
        foreach (var rule in more)
            if (rule.crown > 0f) all.Add(rule);
        foreach (var rule in own)
            if (rule.crown > 0f) all.Add(rule);
        foreach (var rule in own)
            if (rule.crown <= 0f) all.Add(rule);
        foreach (var rule in more)
            if (rule.crown <= 0f) all.Add(rule);
        return all.ToArray();
    }

    static PlantRule[] Thinned(PlantRule[] own, IslandPlant kind, float every)
    {
        foreach (var rule in own)
            if (rule.kind == kind) rule.every = every;
        return own;
    }

    static LivingHere Beyond(string biome, PlantPlace at)
    {
        float wood = at.wide + 0.15f * at.sheltered + 0.1f * at.hollow;
        bool dry = biome == SaltBiome;
        var grows = wood > (dry ? 0.7f : 0.52f) ? Grows.Wood : wood > (dry ? 0.62f : 0.46f) ? Grows.Scrub : Grows.Meadow;
        return new LivingHere { any = true, grows = grows, left = 1f, grazed = S(0.4f, 0.7f, at.glade) };
    }

    static float Wood(PlantPlace at) => at.living.Of(Grows.Wood);

    static float Scrub(PlantPlace at) => at.living.Of(Grows.Scrub);

    static float Open(PlantPlace at) => at.living.Of(Grows.Meadow);

    static float Bared(PlantPlace at) => at.living.Of(Grows.Bare);

    static float Rooted(PlantPlace at) => PlantFields.Band(-1.15f, -0.95f, 1.4f, 2.4f, at.height);

    static float CutOver(PlantPlace at) => at.living.grows == Grows.Wood ? 1f - at.living.left : 0f;

    static PlantRule Grass(float every, float share, float small, float large, Func<PlantPlace, float> where) => new() { kind = IslandPlant.MeadowGrass, shapes = 3, every = every, share = share, size = new Vector2(small, large), withSlope = 0.6f, fromAWay = 0.25f, steepest = 0.9f, where = where };

    static PlantRule[] LivingLava() => With(Gated(Cone(),
            (IslandPlant.TreeFern, at => Mathf.Max(Wood(at) * (0.25f + 0.75f * S(0.36f, 0.52f, at.glade + 0.2f * at.hollow + 0.2f * at.wet)), 0.12f * Scrub(at))),
            (IslandPlant.DeadThorn, at => 0.35f * Bared(at) * S(0.44f, 0.6f, at.glade) + 0.16f * Scrub(at)),
            (IslandPlant.CinderStones, at => at.Beach ? 0.12f : Mathf.Max(Bared(at) * S(0.34f, 0.5f, at.bed), 0.18f * Scrub(at))),
            (IslandPlant.FireLily, at => (Scrub(at) * 0.8f + 0.4f * Bared(at)) * S(0.48f, 0.6f, at.glade) * S(0.3f, 0.44f, at.bed)),
            (IslandPlant.Bracken, at => Mathf.Max(Mathf.Max(Scrub(at), 0.6f * CutOver(at)) * S(0.3f, 0.44f, at.bed), 0.45f * Wood(at) * S(0.42f, 0.54f, at.bed)))),
        new PlantRule { kind = IslandPlant.Ohia, shapes = 3, every = 6.2f, share = 0.92f, room = 1.5f, crown = 3.9f, stem = 0.36f, size = new Vector2(0.45f, 0.95f), steepest = 0.9f, fromAWay = 1.8f, sunk = 0.08f, where = Wood },
        new PlantRule { kind = IslandPlant.Ohia, shapes = 3, every = 11f, share = 0.5f, room = 1.3f, crown = 3.9f, stem = 0.32f, size = new Vector2(0.24f, 0.42f), steepest = 0.9f, fromAWay = 1.6f, sunk = 0.06f, where = Scrub },
        new PlantRule { kind = IslandPlant.SwordGrass, shapes = 3, every = 1.2f, share = 0.9f, room = 0.2f, size = new Vector2(0.5f, 0.85f), combed = true, fromAWay = 0.5f, where = at => at.living.Of(Grows.Reed) * S(0.2f, 0.4f, at.bed) },
        new PlantRule { kind = IslandPlant.FoamLichen, shapes = 2, every = 2.4f, share = 0.8f, size = new Vector2(0.8f, 1.7f), withSlope = 1f, fromAWay = 0.2f, sunk = 0f, steepest = 1.1f, where = at => at.Green ? Bared(at) * S(0.5f, 0.62f, at.glade) * S(0.4f, 0.52f, at.bed) : 0f },
        Grass(1.6f, 0.8f, 0.6f, 1.05f, at => Open(at) * (1f - 0.75f * at.living.grazed) * S(0.32f, 0.48f, at.bed)));

    static PlantRule[] LivingMud() => With(Gated(Thinned(Mangrove(), IslandPlant.StiltTree, 7.6f),
            (IslandPlant.StiltTree, at => Rooted(at) * Wood(at)),
            (IslandPlant.Nipa, at => at.living.Of(Grows.Reed) * PlantFields.Band(-0.8f, -0.6f, 2.4f, 3.4f, at.height)),
            (IslandPlant.TideLily, at => PlantFields.Band(-1f, -0.7f, 0.2f, 0.6f, at.height) * (Bared(at) * 0.7f + Scrub(at)) * S(0.5f, 0.6f, at.glade)),
            (IslandPlant.BreathingRoots, at => PlantFields.Band(-0.9f, -0.7f, 0.7f, 1.2f, at.height) * Mathf.Max(0.55f * Scrub(at), 0.5f * Wood(at)) * S(0.36f, 0.5f, at.bed)),
            (IslandPlant.Taro, at => at.Green ? (Open(at) * 0.6f + Wood(at) * 0.7f) * S(0.46f, 0.58f, at.bed) : 0f),
            (IslandPlant.Tussock, at => at.Green ? Open(at) * S(0.5f, 0.38f, at.bed) * S(1f, 1.6f, at.height) : 0f)),
        new PlantRule { kind = IslandPlant.StiltTree, shapes = 3, every = 7.4f, share = 0.75f, room = 1.1f, crown = 2f, stem = 0.1f, size = new Vector2(0.35f, 0.65f), steepest = 0.6f, fromAWay = 1.8f, sunk = 0.08f, lowest = -1f, inWater = true, where = at => Rooted(at) * Mathf.Max(Scrub(at), 0.4f * CutOver(at)) },
        new PlantRule { kind = IslandPlant.Hibiscus, shapes = 2, every = 4.8f, share = 0.85f, room = 1.1f, crown = 1.7f, stem = 0.12f, size = new Vector2(0.9f, 1.8f), steepest = 0.8f, fromAWay = 1.4f, sunk = 0.06f, where = at => at.Green && at.height > 1.3f ? Mathf.Max(Wood(at), 0.5f * Scrub(at)) : 0f },
        Grass(1.7f, 0.75f, 0.7f, 1.15f, at => at.Green ? Open(at) * S(1f, 1.6f, at.height) * S(0.34f, 0.5f, at.bed) : 0f));

    static PlantRule[] LivingSalt() => With(Gated(SaltPans(),
            (IslandPlant.DatePalm, Wood),
            (IslandPlant.CrustedThorn, at => at.Green ? 0.25f * Open(at) + 0.3f * Bared(at) : 0f),
            (IslandPlant.SaltPillar, at => at.Green ? Bared(at) * S(0.5f, 0.62f, at.glade) : 0f),
            (IslandPlant.Gypsum, at => at.Green ? Bared(at) * S(0.44f, 0.56f, at.bed) : 0f),
            (IslandPlant.Saltbush, at => at.Green ? Mathf.Max(Scrub(at), 0.2f * Open(at)) : 0f),
            (IslandPlant.SaltRidges, at => at.Green ? Bared(at) * S(0.28f, 0.36f, at.bed) : 0f),
            (IslandPlant.Glasswort, at => Mathf.Max(at.living.Of(Grows.Reed) * S(0.3f, 0.44f, at.bed), at.Green ? 0.25f * Scrub(at) : 0f))),
        new PlantRule { kind = IslandPlant.DryGrass, shapes = 2, every = 1.7f, share = 0.8f, size = new Vector2(0.6f, 1f), withSlope = 0.6f, fromAWay = 0.2f, where = at => at.Green ? Open(at) * (1f - 0.6f * at.living.grazed) * S(0.36f, 0.5f, at.bed) : 0f });

    static PlantRule[] LivingBones() => With(Gated(Whalefall(),
            (IslandPlant.AirKelp, Wood),
            (IslandPlant.Backbone, at => at.Beach ? 0.25f : 0.12f * Scrub(at) + 0.4f * Bared(at)),
            (IslandPlant.KelpHeap, at => at.Beach ? 0.6f * at.weather * S(0.48f, 0.58f, at.bed) : 0f),
            (IslandPlant.Marram, at => at.Green ? Scrub(at) * S(0.32f, 0.46f, at.bed) : 0f),
            (IslandPlant.BoneCrust, at => at.Green ? Bared(at) * S(0.38f, 0.5f, at.bed) + 0.15f * Scrub(at) * S(0.5f, 0.6f, at.glade) : 0f),
            (IslandPlant.SeaKale, at => at.Beach ? S(1f, 1.5f, at.height) * S(0.5f, 0.6f, at.glade) : 0f)),
        new PlantRule { kind = IslandPlant.SwordGrass, shapes = 3, every = 1.2f, share = 0.92f, room = 0.2f, size = new Vector2(0.6f, 1f), combed = true, inWater = true, lowest = 0.3f, fromAWay = 0.5f, where = at => at.living.Of(Grows.Reed) * S(0.2f, 0.38f, at.bed) },
        Grass(1.45f, 0.88f, 0.85f, 1.4f, at => (Open(at) + 0.5f * Wood(at)) * (1f - 0.6f * at.living.grazed) * S(0.26f, 0.42f, at.bed)));

    static PlantRule[] LivingBirds() => With(Gated(BirdMountain(),
            (IslandPlant.TreeMallow, at => at.Green && at.height > 12f ? Scrub(at) : 0f),
            (IslandPlant.WhiteStones, at => at.Beach ? 0.3f * S(0.45f, 0.6f, at.bed) : Mathf.Max(Bared(at), 0.12f * Open(at)) * S(0.44f, 0.58f, at.bed)),
            (IslandPlant.Burrow, at => at.Green ? Wood(at) * S(0.46f, 0.56f, at.glade) * S(0.03f, 0.1f, at.slope) : 0f),
            (IslandPlant.Tussock, at => at.Green ? Mathf.Max(Wood(at) * S(0.22f, 0.36f, at.bed), 0.35f * Scrub(at)) : Spilt(at)),
            (IslandPlant.Thrift, at => at.Green ? (Open(at) + 0.6f * Bared(at)) * S(0.44f, 0.58f, at.glade) * S(0.35f, 0.5f, at.bed) : 0f),
            (IslandPlant.ScurvyGrass, null)),
        Grass(1.8f, 0.7f, 0.4f, 0.7f, at => at.Green ? Open(at) * S(0.5f, 0.38f, at.glade) : 0f),
        new PlantRule { kind = IslandPlant.Daisy, shapes = 2, every = 1.9f, share = 0.6f, size = new Vector2(0.7f, 1.1f), withSlope = 0.6f, fromAWay = 0.1f, where = at => at.Green ? Open(at) * S(0.44f, 0.34f, at.glade) * S(0.42f, 0.56f, at.bed) : 0f });

    static float Hung(PlantPlace at) => (at.Green || at.Steep) && at.living.grows == Grows.Reed ? S(0.42f, 0.62f, at.slope) * S(2f, 6f, at.ashore) : 0f;

    static PlantRule[] LivingHide() => With(Gated(SleepingGiant(),
            (IslandPlant.BackThicket, at => Mathf.Max(Wood(at), 0.3f * Scrub(at)) * (at.Green ? 1f : 0f)),
            (IslandPlant.BreathingHole, null),
            (IslandPlant.HideScale, at => at.Green ? Mathf.Max(0.8f * Bared(at), 0.16f) * S(0.42f, 0.54f, at.glade) : 0f),
            (IslandPlant.Barnacle, null),
            (IslandPlant.GiantHair, at => at.Green ? Mathf.Max(Scrub(at), 0.4f * CutOver(at)) * S(0.3f, 0.42f, at.bed) : 0f),
            (IslandPlant.HideWeed, at => at.Green ? (Open(at) * (1f - 0.55f * at.living.grazed) + 0.5f * Scrub(at)) * S(0.28f, 0.42f, at.bed) : 0f),
            (IslandPlant.Daisy, at => at.Green ? Open(at) * S(0.46f, 0.36f, at.glade) * S(0.46f, 0.6f, at.bed) : 0f)),
        new PlantRule { kind = IslandPlant.OldThicket, shapes = 2, every = 13f, share = 0.55f, room = 1.6f, crown = 3f, stem = 0.45f, size = new Vector2(0.55f, 0.95f), grained = true, steepest = 0.6f, fromAWay = 2.2f, sunk = 0.08f, where = at => at.Green ? Wood(at) * S(0.44f, 0.56f, at.glade) : 0f },
        new PlantRule { kind = IslandPlant.ManeWeed, shapes = 2, every = 2.1f, share = 0.95f, size = new Vector2(0.9f, 1.9f), withSlope = 1f, downhill = true, onBanks = true, steepest = 2.3f, fromAWay = 1.4f, sunk = 0f, where = at => Hung(at) * S(0.2f, 0.32f, at.Drift(13, 26f)) },
        new PlantRule { kind = IslandPlant.ManeWeed, shapes = 2, every = 4.4f, share = 0.8f, size = new Vector2(0.55f, 1.2f), withSlope = 1f, downhill = true, onBanks = true, steepest = 1.4f, fromAWay = 1.4f, sunk = 0f, where = at => (at.Green || at.Steep) && at.living.grows != Grows.Reed && at.slope > 0.3f ? S(0.3f, 0.5f, at.slope) * S(0.58f, 0.68f, at.Drift(13, 19f)) : 0f });

    static PlantRule[] LivingCaps() => With(Gated(MushroomWood(),
            (IslandPlant.Puffball, at => at.Green ? Open(at) * (0.12f + 0.88f * S(0.5f, 0.62f, at.glade)) : 0f),
            (IslandPlant.ShelfStump, at => at.Green ? 0.6f * Wood(at) : 0f),
            (IslandPlant.SmallCaps, at => at.Green ? Mathf.Max(Scrub(at), 0.35f * Wood(at) * S(0.5f, 0.62f, at.glade)) * S(0.34f, 0.48f, at.bed) : 0f),
            (IslandPlant.GlowMoss, at => at.Green ? Wood(at) * S(0.28f, 0.42f, at.bed) + 0.3f * Scrub(at) : 0f),
            (IslandPlant.Bracken, at => at.Green ? Open(at) * S(0.5f, 0.4f, at.glade) * S(0.4f, 0.52f, at.bed) : 0f)),
        new PlantRule { kind = IslandPlant.GiantCap, shapes = 3, every = 9f, share = 0.6f, room = 1.4f, crown = 2f, stem = 0.25f, size = new Vector2(0.3f, 0.7f), steepest = 0.8f, fromAWay = 2.2f, sunk = 0.1f, where = at => at.Green ? Scrub(at) : 0f },
        new PlantRule { kind = IslandPlant.MossCushion, shapes = 2, every = 2f, share = 0.8f, size = new Vector2(0.7f, 1.6f), withSlope = 1f, fromAWay = 0.3f, sunk = 0.02f, where = at => at.Green ? 0.8f * Open(at) * S(0.46f, 0.34f, at.bed) : 0f });
}
