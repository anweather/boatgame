// The pages of numbers by which a kind of rock is laid in layers (#1660, StoneLayers), one a rock: basalt flows, chalk with flint lines, sandstone ledges, jointed granite, organ pipes, geode crust, and the valley isle's unlike flows (LayerFlows); and the same rocks broken in leaning masses, without columns (RockMasses, -no-columns), all but the chalk, which hardly has an upright edge and looks better as it is.
using UnityEngine;

public sealed class LayerPage
{
    public string name, rock, like;
    public float thick, uneven, dip, dipEast, dipNorth, swell;
    public float softLeast, softMost, softBack;
    public LayerBreak breaks;
    public float wide, standing, relief, stubs;
    public float upright, ledge, climbs, nose, noseWide, gully, gullyWide, worn, notch;
    public float softOneIn = 1f, steps, proud, cleft, cleftDeep, geo, geoDeep, runsOn, brow, round, roundFrom;
    public bool turfToTheRim, smoothScars, hollows, heldEdges;
    public float lineEvery, lineWide, lineDark, stripes, runs, threads, birds, plants;
    public Vector3 colour, softColour, growth, floor;
    public float own;
    public LayerFlows flows;
    public RockMasses masses;

    public static readonly LayerPage BasaltFlows = new()
    {
        name = "basalt flows", rock = "basalt", like = "Skaros on Santorini, the Faroes",
        thick = 15f, uneven = 0.8f, dip = 0.045f, dipEast = 0.6f, dipNorth = 0.8f, swell = 1.6f,
        softLeast = 0.9f, softMost = 2.4f, softBack = 1.6f, turfToTheRim = true,
        breaks = LayerBreak.Columns, wide = 1.6f, standing = 0.55f, relief = 0.75f, stubs = 0f,
        upright = 0.5f, ledge = 2.6f, climbs = 0.5f, nose = 3f, noseWide = 27f, gully = 3.6f, gullyWide = 0.15f, worn = 1.5f, notch = 0.8f,
        lineEvery = 0f, lineWide = 0f, lineDark = 0f, stripes = 0.34f, runs = 0.8f, threads = 1f, birds = 0f, plants = 1f,
        colour = new Vector3(0.125f, 0.114f, 0.102f), softColour = new Vector3(0.165f, 0.07f, 0.043f), own = 0.8f,
    };

    public static readonly LayerPage UnlikeFlows = new()
    {
        name = "unlike flows", rock = "basalt", like = "Kilt Rock on Skye, the walls over Seydisfjord",
        thick = 13f, uneven = 0f, dip = 0.085f, dipEast = 0.96f, dipNorth = -0.28f, swell = 3.5f,
        softLeast = 0.5f, softMost = 1.3f, softBack = 0.6f, turfToTheRim = true,
        breaks = LayerBreak.Columns, wide = 1.5f, standing = 0.82f, relief = 0.9f, stubs = 0f,
        upright = 0.5f, ledge = 1.9f, climbs = 0f, nose = 4.5f, noseWide = 31f, gully = 10.5f, gullyWide = 0.2f, worn = 0.8f, notch = 0.8f, proud = 1.6f,
        lineEvery = 0f, lineWide = 0f, lineDark = 0f, stripes = 0.34f, runs = 0.8f, threads = 1f, birds = 0f, plants = 1f,
        colour = new Vector3(0.172f, 0.152f, 0.126f), softColour = new Vector3(0.16f, 0.085f, 0.055f), own = 0.8f,
        flows = new LayerFlows(16f, 9f, 4f, 38f, 4f, 3f, 23f, 3f, 10f) { wanders = 4.5f, wandersWide = 88f, uprightMost = 4.5f, columnsFrom = 7f, fallen = 0.24f, fallenDeep = 2.4f, green = 0.45f },
    };

    public static readonly LayerPage ChalkWithFlints = new()
    {
        name = "chalk with flint lines", rock = "chalk", like = "Møns Klint, the Seven Sisters",
        thick = 9f, uneven = 0.6f, dip = 0.02f, dipEast = -0.8f, dipNorth = 0.6f, swell = 1.1f,
        softLeast = 0f, softMost = 0f, softBack = 0f, turfToTheRim = true, smoothScars = true,
        breaks = LayerBreak.Plates, wide = 9.5f, standing = 1f, relief = 0.8f, stubs = 0f,
        upright = 0f, ledge = 0f, climbs = 0f, nose = 5f, noseWide = 21f, gully = 3.4f, gullyWide = 0.1f, worn = 0f, notch = 1.1f,
        lineEvery = 1.45f, lineWide = 0.09f, lineDark = 0.62f, stripes = 0f, runs = 0.36f, threads = 0f, birds = -0.6f, plants = 0.25f,
        colour = new Vector3(0.58f, 0.56f, 0.495f), softColour = new Vector3(0.4f, 0.375f, 0.285f), own = 0.9f,
    };

    public static readonly LayerPage SandstoneLedges = new()
    {
        name = "sandstone ledges", rock = "sandstone", like = "the Noup of Noss, Kalbarri",
        thick = 4.2f, uneven = 0.95f, dip = 0.03f, dipEast = -0.6f, dipNorth = 0.8f, swell = 0.8f,
        softLeast = 0.6f, softMost = 1.2f, softBack = 1.9f, softOneIn = 3.5f, runsOn = 0.65f, brow = 5.5f, turfToTheRim = true,
        breaks = LayerBreak.Buttresses, wide = 6.4f, standing = 1f, relief = 3f, stubs = 0f, proud = 0.75f,
        cleft = 1.2f, cleftDeep = 3.6f, geo = 3.6f, geoDeep = 8.5f,
        upright = 0.6f, ledge = 0.3f, climbs = 0.05f, nose = 3f, noseWide = 23f, gully = 0f, gullyWide = 0.13f, worn = 0f, notch = 1f,
        lineEvery = 0f, lineWide = 1f, lineDark = 0f, stripes = 0.3f, runs = 0.5f, threads = 0f, birds = 0.7f, plants = 0.5f,
        colour = new Vector3(0.36f, 0.215f, 0.125f), softColour = new Vector3(0.2f, 0.115f, 0.07f), own = 0.85f,
    };

    public static readonly LayerPage JointedGranite = new()
    {
        name = "jointed granite", rock = "granite", like = "Lundy, Land's End",
        thick = 8f, uneven = 0.95f, dip = 0.09f, dipEast = 0.7f, dipNorth = -0.7f, swell = 3f,
        softLeast = 0f, softMost = 0f, softBack = 0f, turfToTheRim = true,
        breaks = LayerBreak.Buttresses, wide = 5.4f, standing = 1f, steps = 0.5f, relief = 4.2f, stubs = 0f, proud = 0.5f,
        cleft = 1.3f, cleftDeep = 4f, geo = 4.4f, geoDeep = 9f, brow = 8f, round = 1.5f, roundFrom = 1.5f,
        upright = 0.3f, ledge = 0.8f, climbs = 0.12f, nose = 4.5f, noseWide = 31f, gully = 0f, gullyWide = 0.13f, worn = 0f, notch = 0.8f,
        lineEvery = 0f, lineWide = 0f, lineDark = 0f, stripes = 0.05f, runs = 0.6f, threads = 0f, birds = 0f, plants = 0.8f,
        colour = new Vector3(0.29f, 0.26f, 0.22f), softColour = new Vector3(0.23f, 0.15f, 0.09f), own = 0.8f,
    };

    public static readonly LayerPage OrganPipes = new()
    {
        name = "organ pipes", rock = "dolerite", like = "Cape Raoul, Tasmania",
        thick = 90f, uneven = 0.5f, dip = 0.02f, dipEast = 0.6f, dipNorth = 0.8f, swell = 1.5f,
        softLeast = 0f, softMost = 0f, softBack = 0f, turfToTheRim = true,
        breaks = LayerBreak.Columns, wide = 2.5f, standing = 1f, relief = 2.6f, stubs = 0f,
        upright = 0.35f, ledge = 0f, climbs = 0f, nose = 5f, noseWide = 24f, gully = 6f, gullyWide = 0.2f, worn = 0f, notch = 0.5f,
        lineEvery = 0f, lineWide = 0f, lineDark = 0f, stripes = 0f, runs = 0.7f, threads = 0f, birds = 0.2f, plants = 0.5f,
        colour = new Vector3(0.2f, 0.165f, 0.13f), softColour = new Vector3(0.24f, 0.13f, 0.065f), own = 0.8f,
    };

    public static readonly LayerPage GeodeCrust = new()
    {
        name = "geode crust", rock = "basalt", like = "the amethyst geodes of Ametista do Sul, grown to the size of a room",
        thick = 11f, uneven = 0.9f, dip = 0.05f, dipEast = 0.6f, dipNorth = 0.8f, swell = 3f,
        softLeast = 0f, softMost = 0f, softBack = 0f, turfToTheRim = true, hollows = true,
        breaks = LayerBreak.Buttresses, wide = 9f, standing = 1f, steps = 0.6f, relief = 2.4f, stubs = 0f, proud = 0.8f,
        cleft = 1.2f, cleftDeep = 4f, geo = 3.4f, geoDeep = 9f, brow = 5f, round = 0.8f, roundFrom = 1.1f,
        upright = 0.4f, ledge = 1f, climbs = 0.15f, nose = 5f, noseWide = 33f, gully = 0f, gullyWide = 0.13f, worn = 0f, notch = 0.8f,
        lineEvery = 0f, lineWide = 0f, lineDark = 1f, stripes = 0.08f, runs = 0.7f, threads = 0f, birds = 0f, plants = 0.4f,
        colour = new Vector3(0.115f, 0.107f, 0.104f), softColour = new Vector3(0.15f, 0.09f, 0.06f), growth = new Vector3(0.148f, 0.138f, 0.106f), own = 0.9f,
    };

    public static readonly LayerPage BrokenLava = new()
    {
        name = "broken lava", rock = "basalt", like = "the sea cliffs of Molokai, the walls at Hana",
        thick = 13f, uneven = 0.8f, dip = 0.17f, dipEast = 0.8f, dipNorth = -0.6f, swell = 2.6f, turfToTheRim = true,
        breaks = LayerBreak.Masses, wide = 15f, standing = 1f, nose = 4.5f, noseWide = 33f, gully = 5f, gullyWide = 0.16f, notch = 0.9f, brow = 3f,
        stripes = 0.16f, runs = 0.85f, threads = 1f, birds = 0f, plants = 1.5f,
        colour = new Vector3(0.118f, 0.108f, 0.096f), softColour = new Vector3(0.13f, 0.075f, 0.05f), own = 0.8f,
        masses = new RockMasses { wide = 25f, deep = 21f, tall = 14f, lean = 0.42f, leanAside = -0.36f, lesser = 0.31f, split = 0.46f, unlike = 0.55f, slack = 2.4f, stands = 4.4f, standsLess = 1.1f, turned = 0.24f, tipped = 0.3f, upright = 0.75f },
    };

    public static readonly LayerPage SandstoneBeds = new()
    {
        name = "sandstone beds", rock = "sandstone", like = "Grand View Point in Canyonlands, the cliffs of Kalbarri",
        thick = 2.9f, uneven = 0.95f, dip = 0.055f, dipEast = -0.6f, dipNorth = 0.8f, swell = 1f, turfToTheRim = true,
        softLeast = 0f, softMost = 0f, softBack = 0f, brow = 5f,
        breaks = LayerBreak.Masses, wide = 13f, standing = 1f, nose = 4f, noseWide = 29f, gully = 4f, gullyWide = 0.14f, notch = 1f,
        lineWide = 1f, stripes = 0.3f, runs = 0.5f, threads = 0f, birds = 0.7f, plants = 0.6f,
        colour = new Vector3(0.36f, 0.215f, 0.125f), softColour = new Vector3(0.2f, 0.115f, 0.07f), own = 0.85f,
        masses = new RockMasses { bedded = true, wide = 24f, deep = 19f, tall = 21f, lean = 0.3f, leanAside = -0.34f, lesser = 0.8f, split = 1f, unlike = 0.4f, slack = 1.9f, stands = 3f, standsLess = 0.55f, turned = 0.1f, tipped = 0.06f, eaten = 1.7f, caves = 11f, upright = 0.85f },
    };

    public static readonly LayerPage PaleBeds = new()
    {
        name = "pale beds", rock = "sandstone", like = "the limestone over the Vezere, the chalk at Etretat",
        thick = 8.5f, uneven = 0.75f, dip = 0.055f, dipEast = -0.6f, dipNorth = 0.8f, swell = 1f, turfToTheRim = true,
        softLeast = 0f, softMost = 0f, softBack = 0f, brow = 5f,
        breaks = LayerBreak.Masses, wide = 13f, standing = 1f, nose = 2f, noseWide = 29f, gully = 3f, gullyWide = 0.14f, notch = 1f,
        lineWide = 2f, stripes = 0.3f, runs = 0.95f, threads = 0f, birds = 0.7f, plants = 2.2f,
        colour = new Vector3(1f, 0.94f, 0.8f), softColour = new Vector3(0.7f, 0.63f, 0.48f), floor = new Vector3(0.56f, 0.51f, 0.37f), heldEdges = true, own = 0.9f,
        masses = new RockMasses { bedded = true, wide = 42f, deep = 33f, tall = 27f, lean = 0.3f, leanAside = -0.34f, lesser = 0.8f, split = 1f, unlike = 0.4f, slack = 1.9f, stands = 2.2f, standsLess = 0.4f, turned = 0.06f, tipped = 0.04f, planed = 16f, evened = 4f, hollow = 7.5f, vault = 3.2f, bellies = 1.6f, caves = 11f, upright = 0.8f, red = 0.82f, blue = 0.82f, crack = 0.02f },
    };

    public static readonly LayerPage GraniteLumps = new()
    {
        name = "granite lumps", rock = "granite", like = "Joshua Tree, the Seychelles, Ploumanac'h",
        thick = 8f, uneven = 0.95f, dip = 0.2f, dipEast = 0.7f, dipNorth = -0.7f, swell = 3f, turfToTheRim = true,
        breaks = LayerBreak.Masses, wide = 11f, standing = 1f, nose = 5f, noseWide = 31f, gully = 4f, gullyWide = 0.15f, notch = 0.8f, brow = 8f, round = 1.5f, roundFrom = 1.5f,
        stripes = 0.05f, runs = 0.6f, threads = 0f, birds = 0f, plants = 0.8f,
        colour = new Vector3(0.29f, 0.27f, 0.24f), softColour = new Vector3(0.23f, 0.15f, 0.09f), own = 0.8f,
        masses = new RockMasses { wide = 17f, deep = 15f, tall = 25f, lean = 0.34f, leanAside = -0.4f, lesser = 0.4f, split = 0.38f, unlike = 0.55f, stands = 3.6f, standsLess = 1f, turned = 0.12f, tipped = 0.14f, upright = 0.3f, round = 3.4f, roundFrom = 4.6f },
    };

    public static readonly LayerPage DoleriteMasses = new()
    {
        name = "dolerite masses", rock = "dolerite", like = "the Hazards and Mount Wellington, Tasmania, where the pipes are broken",
        thick = 18f, uneven = 0.5f, dip = 0.13f, dipEast = 0.6f, dipNorth = 0.8f, swell = 2.5f, turfToTheRim = true,
        breaks = LayerBreak.Masses, wide = 13f, standing = 1f, nose = 5f, noseWide = 26f, gully = 6f, gullyWide = 0.2f, notch = 0.5f, brow = 3f,
        stripes = 0.12f, runs = 0.7f, threads = 0f, birds = 0.2f, plants = 0.8f,
        colour = new Vector3(0.2f, 0.165f, 0.13f), softColour = new Vector3(0.24f, 0.13f, 0.065f), own = 0.8f,
        masses = new RockMasses { wide = 19f, deep = 17f, tall = 24f, lean = 0.36f, leanAside = -0.5f, lesser = 0.36f, split = 0.36f, unlike = 0.55f, stands = 4f, standsLess = 1.1f, slack = 2.8f, turned = 0.26f, tipped = 0.2f, upright = 0.6f },
    };

    public static readonly LayerPage GeodeMasses = new()
    {
        name = "geode masses", rock = "basalt", like = GeodeCrust.like,
        thick = 11f, uneven = 0.9f, dip = 0.14f, dipEast = 0.6f, dipNorth = 0.8f, swell = 3f, turfToTheRim = true, hollows = true,
        breaks = LayerBreak.Masses, wide = 17f, standing = 1f, nose = 5f, noseWide = 33f, gully = 4f, gullyWide = 0.15f, notch = 0.8f, brow = 5f,
        lineDark = 1f, stripes = 0.08f, runs = 0.7f, threads = 0f, birds = 0f, plants = 0.4f,
        colour = new Vector3(0.115f, 0.107f, 0.104f), softColour = new Vector3(0.15f, 0.09f, 0.06f), growth = new Vector3(0.148f, 0.138f, 0.106f), own = 0.9f,
        masses = new RockMasses { wide = 17f, deep = 15f, tall = 13f, lean = 0.4f, leanAside = -0.44f, lesser = 0.36f, split = 0.35f, unlike = 0.45f, slack = 2.4f, stands = 3.4f, standsLess = 0.9f, turned = 0.2f, tipped = 0.25f, upright = 0.6f },
    };

    public static readonly LayerPage LeaningPipes = new()
    {
        name = "leaning pipes", rock = "dolerite", like = "Cape Raoul where it falls down, the bent columns of Fingal's Cave",
        thick = 18f, uneven = 0.5f, dip = 0.13f, dipEast = 0.6f, dipNorth = 0.8f, swell = 2.5f, turfToTheRim = true,
        breaks = LayerBreak.Masses, wide = 3f, standing = 1f, nose = 5f, noseWide = 26f, gully = 6f, gullyWide = 0.2f, notch = 0.5f, brow = 3f,
        stripes = 0.12f, runs = 0.7f, threads = 0f, birds = 0.2f, plants = 0.6f,
        colour = new Vector3(0.2f, 0.165f, 0.13f), softColour = new Vector3(0.24f, 0.13f, 0.065f), own = 0.8f,
        masses = new RockMasses { wide = 2.7f, deep = 2.4f, tall = 19f, lean = 0.3f, leanAside = -0.17f, unlike = 0.5f, stands = 3f, turned = 0.1f, tipped = 0.06f, upright = 0.85f, broadly = 3f, slack = 2.6f },
    };

    public static readonly LayerPage[] All = { BasaltFlows, ChalkWithFlints, SandstoneLedges, JointedGranite, OrganPipes, GeodeCrust, UnlikeFlows };

    public static readonly LayerPage[] InMasses = { BrokenLava, SandstoneBeds, PaleBeds, GraniteLumps, DoleriteMasses, GeodeMasses, LeaningPipes };

    public LayerPage WithoutColumns => this == BasaltFlows ? BrokenLava : this == SandstoneLedges ? SandstoneBeds : this == JointedGranite ? GraniteLumps : this == OrganPipes ? DoleriteMasses : this == GeodeCrust ? GeodeMasses : this;

    public bool GrowsItsOwn => growth != Vector3.zero;

    public static LayerPage Of(string name)
    {
        foreach (var p in All)
            if (p.name == name) return p;
        foreach (var p in InMasses)
            if (p.name == name) return p;
        return null;
    }

    public const float WholeSize = 70f, LeastSize = 0.45f, MostSize = 1.2f;

    public float SizeFor(float tall) => breaks == LayerBreak.Columns ? Mathf.Clamp(tall / WholeSize, softMost > 0f ? LeastSize : 1f, softMost > 0f ? MostSize : 1f) : 1f;
}
