// The great cities' nights as data (C111; the study docs/design/studies/city-kind/, round 5): each night look by its id, the id a city kind's record names (CityKind.night). Today one, warm-windows: the warm oil light of the windows, lamps and fires, its colours as they were in CityWindows, CityLamps and CitySkyline, which every city has until its own night is made (chalk's in its round 15). Unlit is the night of a city laid with no day handed (the workbench): never dark. WarmFlame is the scene builder's lamp glow (its flames' material). Own (#1671; docs/research/experiments/1671-town-lights/) is each kind's night as its own guide's "By night" says it (docs/design/cities/<kind>/README.md), with its rows of lights (NightRow), used only with the switch -town-nights (OwnNights, off): the first row is what the town is known by, the row marked onlyHere the one light no other town has.
using System;
using UnityEngine;

public static class CityNights
{
    public const string WarmWindows = "warm-windows", OwnFlag = "-town-nights";

    public static readonly bool OwnNights = CommandLine.Has(OwnFlag);

    public static readonly Color HomeLamp = new(1f, 0.68f, 0.36f);

    public static readonly NightLook Warm = new(WarmWindows, window: new Color(1f, 0.52f, 0.2f), flame: new Color(1f, 0.72f, 0.36f), light: new Color(1f, 0.62f, 0.3f), farLamp: new Color(1f, 0.72f, 0.36f), farFire: new Color(1.4f, 0.7f, 0.3f), wisp: new Color(0.95f, 0.5f, 0.22f));

    public static readonly NightLook[] All = { Warm };

    static readonly NightMove Torch = new(0.45f, 1.5f, apart: true), Fire = new(0.6f, 2.4f, apart: true), Embers = new(0.7f, 8f, apart: true),
        Swings = new(0.3f, 3f, ripple: 0.031f), Breath = new(0.75f, 25f), Swell = new(0.25f, 8f, ripple: 0.014f, lift: 1.1f), Climbs = new(0f, 60f, climbs: true);

    const float OwnNear = 0.3f;

    static NightLook Look(string kind, Color lamp, float window, params NightRow[] rows) => Lit(kind, lamp, lamp, Color.Lerp(HomeLamp, lamp, OwnNear), window, rows);

    static NightLook Paned(string kind, Color lamp, Color pane, float window, params NightRow[] rows) => Lit(kind, lamp, pane, lamp, window, rows);

    static NightLook Lit(string kind, Color lamp, Color pane, Color near, float window, params NightRow[] rows) =>
        new(kind, window: pane, flame: near, light: near, farLamp: lamp, farFire: lamp, wisp: Times(lamp, 0.8f), Array.ConvertAll(rows, Dimmed)) { farWindows = window * Unburnt };

    static NightRow Dimmed(NightRow r)
    {
        r.colour = Times(r.colour, Unburnt);
        r.size *= 1.2f;
        return r;
    }

    const float Unburnt = 0.42f;

    static Color Times(Color c, float by) => new(c.r * by, c.g * by, c.b * by, 1f);

    static readonly Color Tallow = new(1f, 0.93f, 0.84f), ThroughHorn = new(1f, 0.52f, 0.2f), Torchlight = new(1f, 0.2f, 0.04f), Amber = new(1f, 0.4f, 0.04f), WhaleOil = new(1f, 0.7f, 0.33f), Pearl = new(1f, 0.8f, 0.56f),
        Honey = new(1f, 0.62f, 0.12f), Moss = new(0.2f, 1f, 0.34f), BirdOil = new(1f, 0.86f, 0.06f), MastLantern = new(1f, 0.24f, 0.045f), Red = new(1f, 0.08f, 0.05f);

    static readonly NightLook AmongCaps = Lit("among caps", Honey, new Color(1f, 0.55f, 0.2f), HomeLamp, 0.4f,
        new NightRow { name = "the queen, amber through her cap", onlyHere = true, from = NightFrom.Great, along = 3, over = 8f, size = 2.4f, colour = Times(Honey, 1.8f) },
        new NightRow { name = "the lantern caps along the lanes and at the bridges' ends", from = NightFrom.Ways, of = new[] { nameof(CityStreetKind.Main), nameof(CityStreetKind.Lane), nameof(CityStreetKind.Bridge) }, every = 22f, over = 2.4f, colour = Honey, most = 200 },
        new NightRow { name = "a little glow moss low on the stems", from = NightFrom.Ways, of = new[] { nameof(CityStreetKind.Lane) }, every = 60f, over = 0.8f, size = 0.7f, colour = Times(Moss, 0.3f), most = 60 });

    public static CityNight In(CityPlan plan, CityNight own) => plan?.above == null || own == Unlit ? own : new CityNight(AmongCaps, own.litFrom, own.litUntil, own.outEarliest, own.outLatest);

    public static readonly NightLook[] Own =
    {
        Lit("chalk", Tallow, ThroughHorn, HomeLamp, 0.3f,
            new NightRow { name = "the line of lamps up the one street and across it", from = NightFrom.Ways, of = new[] { nameof(CityStreetKind.Main) }, every = 13f, over = 2.1f, colour = Times(Tallow, 1.2f), most = 130 },
            new NightRow { name = "the wool hall's tall lit windows", from = NightFrom.Great, along = 5, over = 7f, size = 1.3f, colour = Times(Tallow, 1.3f), outFrom = 0.45f, outTo = 0.45f },
            new NightRow { name = "the shipyard's shed, lit late", onlyHere = true, from = NightFrom.Buildings, of = new[] { "shipyard slip" }, along = 6, over = 5f, size = 1.7f, colour = Times(Tallow, 1.6f) }),
        Look("cone", Torchlight, 0.35f,
            new NightRow { name = "the fire on the top", onlyHere = true, from = NightFrom.Great, over = 11f, size = 2.6f, colour = new Color(2.6f, 0.7f, 0.14f), move = Fire },
            new NightRow { name = "a ring of torches a terrace, out from the bottom up", from = NightFrom.Ways, of = new[] { nameof(CityStreetKind.Terrace), nameof(CityStreetKind.Street) }, every = 15f, over = 1.5f, colour = Torchlight, outFrom = 0.3f, outTo = 0.6f, most = 230, move = Torch },
            new NightRow { name = "the forge and the glass furnaces", from = NightFrom.Buildings, of = new[] { "forge", "obsidian works" }, over = 1.5f, size = 1.6f, colour = Times(Torchlight, 1.4f), outFrom = 0.4f, outTo = 0.4f, move = Embers }),
        Look("grid", Amber, 0.3f,
            new NightRow { name = "the boilers' fires, low and red", onlyHere = true, from = NightFrom.Buildings, of = new[] { "brine boiler", "salting house" }, over = 2f, size = 2f, colour = Times(Red, 2f), move = Embers },
            new NightRow { name = "the lit grid along the dikes", from = NightFrom.Ways, of = new[] { nameof(CityStreetKind.Dike) }, every = 26f, over = 1.6f, colour = Amber, most = 270 }),
        Look("bone", WhaleOil, 0.12f,
            new NightRow { name = "the rib hall, one great lantern", onlyHere = true, from = NightFrom.Great, along = 7, over = 9f, size = 1.7f, colour = Times(WhaleOil, 1.5f) },
            new NightRow { name = "the thread of oil lamps down the spine", from = NightFrom.Ways, of = new[] { nameof(CityStreetKind.Spine) }, every = 9f, over = 1.6f, size = 0.8f, colour = Times(WhaleOil, 0.9f) }),
        Paned("giant", Pearl, Pearl, 0.15f,
            new NightRow { name = "the brow house's pearl, breathing as the giant does", onlyHere = true, from = NightFrom.Great, over = 9f, size = 2.4f, colour = Times(Pearl, 2.2f), move = Breath },
            new NightRow { name = "pearl lamps swinging along the girths", from = NightFrom.Ways, of = new[] { nameof(CityStreetKind.Girth) }, every = 23f, over = 2.4f, colour = Pearl, most = 270, move = Swings }),
        Look("stilt", Honey, 0.12f,
            new NightRow { name = "the tide temple's candles and their double", onlyHere = true, from = NightFrom.Great, along = 2, over = 5f, size = 2.4f, colour = Times(Honey, 1.8f), doubled = true },
            new NightRow { name = "every lamp of the boardwalks and its double in the channel", from = NightFrom.Ways, of = new[] { nameof(CityStreetKind.Walkway) }, every = 36f, over = 2f, colour = Honey, doubled = true, most = 130 }),
        Paned("caps", Moss, Moss, 0.55f,
            new NightRow { name = "the queen cap, glowing through", onlyHere = true, from = NightFrom.Great, along = 3, over = 8f, size = 2.4f, colour = Times(Moss, 1.3f) },
            new NightRow { name = "two lanterns at each end of every rope bridge", from = NightFrom.Things, of = new[] { "lantern" }, over = 1.6f, colour = Times(Honey, 0.9f), most = 90, outFrom = 0.55f, outTo = 0.55f },
            new NightRow { name = "the glow moss of the stems and the ring road", from = NightFrom.Ways, of = new[] { nameof(CityStreetKind.Lane), nameof(CityStreetKind.Bridge) }, every = 34f, over = 3f, size = 1.3f, colour = Times(Moss, 0.8f), most = 200 }),
        Look("cliff", BirdOil, 0.2f,
            new NightRow { name = "the lift's lamp, going up and down the cliff", onlyHere = true, from = NightFrom.Great, over = 2f, size = 2.2f, colour = Times(BirdOil, 1.8f), move = Climbs },
            new NightRow { name = "the oil bowls, a row a gallery", from = NightFrom.Ways, of = new[] { nameof(CityStreetKind.Gallery), nameof(CityStreetKind.Street) }, every = 8f, over = 1.3f, size = 0.8f, colour = BirdOil, most = 270 }),
        Look("hulks", MastLantern, 0.12f,
            new NightRow { name = "the flagship's red lantern", onlyHere = true, from = NightFrom.Great, over = 15f, size = 2.6f, colour = Times(Red, 2.2f), move = new NightMove(0.1f, 8f, lift: 1.1f) },
            new NightRow { name = "rows of lanterns on the yards, rising and dipping", from = NightFrom.Buildings, of = new[] { "great hull", "middling hull" }, along = 4, every = 46f, over = 9.5f, colour = MastLantern, most = 160, move = Swell }),
    };

    public static readonly CityNight Unlit = new(Warm, 0f, 0f, 0f, 0f);

    public static Color WarmFlame => Warm.flame;

    public static NightLook Of(string id) => Array.Find(All, n => n.id == id);

    public static NightLook OwnOf(string kind) => Array.Find(Own, n => n.id == kind);
}
