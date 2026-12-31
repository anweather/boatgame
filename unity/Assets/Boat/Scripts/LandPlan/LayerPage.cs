// The pages of numbers by which a kind of rock is laid in layers (#1660, StoneLayers), one a rock: basalt flows, chalk with flint lines, sandstone ledges, jointed granite, organ pipes, geode crust, and the valley isle's unlike flows (LayerFlows).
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
    public bool turfToTheRim, smoothScars, hollows;
    public float lineEvery, lineWide, lineDark, stripes, runs, threads, birds, plants;
    public Vector3 colour, softColour, growth;
    public float own, grown = 1f;
    public LayerFlows flows;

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

    static LayerPage Fallen(string name, string rock, string like, Vector3 colour, Vector3 softColour, float dip, float brow, float grown = 1f, float stripes = 0.3f, float upright = 0.5f, float nose = 3.4f, float noseWide = 24f) => new()
    {
        name = name, rock = rock, like = like,
        thick = FallBeds.Pack * grown, grown = grown, uneven = 0f, dip = dip, dipEast = -0.6f, dipNorth = 0.8f, swell = 1.4f, turfToTheRim = true,
        breaks = LayerBreak.Fallen, wide = 3f, standing = 1f, upright = upright, nose = nose, noseWide = noseWide, gully = 4.5f, gullyWide = 0.13f, notch = 0.9f, brow = brow,
        runs = 0.55f, plants = 0.7f, birds = 0.4f, stripes = stripes, colour = colour, softColour = softColour, own = 0.85f,
    };

    public static readonly LayerPage FallenSandstone = Fallen("the fall's sandstone", "sandstone", "the walls round Sgwd yr Eira", new Vector3(0.37f, 0.225f, 0.135f), new Vector3(0.19f, 0.108f, 0.068f), 0.06f, 4f);

    public static readonly LayerPage FallenGrit = Fallen("the fall's grit", "sandstone", "the walls round Sgwd yr Eira", new Vector3(0.262f, 0.234f, 0.186f), new Vector3(0.115f, 0.104f, 0.092f), 0.09f, 2f);

    public static readonly LayerPage FallenMountain = Fallen("the fall's grit in a mountain", "sandstone", "the walls round Sgwd yr Eira", new Vector3(0.235f, 0.212f, 0.172f), new Vector3(0.165f, 0.142f, 0.114f), 0.2f, 2f, 1.7f, 0.12f, 0.2f, 5.5f, 12f);

    public static readonly LayerPage[] All = { BasaltFlows, ChalkWithFlints, SandstoneLedges, JointedGranite, OrganPipes, GeodeCrust, UnlikeFlows };

    public static readonly LayerPage[] AsTheFalls = { FallenSandstone, FallenGrit, FallenMountain };

    public bool GrowsItsOwn => growth != Vector3.zero;

    public static LayerPage Of(string name)
    {
        foreach (var p in All)
            if (p.name == name) return p;
        return null;
    }

    public const float WholeSize = 70f, LeastSize = 0.45f, MostSize = 1.2f;

    public float SizeFor(float tall) => breaks == LayerBreak.Columns ? Mathf.Clamp(tall / WholeSize, softMost > 0f ? LeastSize : 1f, softMost > 0f ? MostSize : 1f) : 1f;
}
