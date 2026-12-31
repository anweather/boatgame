using System.Collections.Generic;
using UnityEngine;

// The great cities' looks (C31, D18, D37): each a building kit look named for one entry of its own biome (a stone or a plant in Natures, a ground in Biomes, a good the biome trades, or a thing its people make from them: the bone city's split drying fish and soot, the user's 2026-11-27), painted as one of the kit's looks (Paint, a KitLook's name); and the kit's few looks every city shares (a doorway's dark, rope, cloth, sail, the planks and stone). A city builds only from its own looks and the shared ones; a part its kit does not have yet is drawn in Missing (C109: the material library's magenta-and-black checker). Since M04 (round 4 of docs/design/studies/materials/) each look's colour is the material library's: the kit look it is painted as, in its kind where its entry is one (the chalk city's flint, chalk, sarsen, oak, ash and wool, the salt city's date palm), under the city's own layer where the city's colour is not the kit's (a ratio, landing on the entry's colour exactly, so a change to the substance moves the look); the entry's colour in Natures stays, and the look lands on it.
public enum LookSource { Stone, Ground, Plant, Good, Made }

public readonly struct AgedTint
{
    readonly Color colour;
    readonly bool scales;

    AgedTint(Color colour, bool scales)
    {
        this.colour = colour;
        this.scales = scales;
    }

    public static AgedTint Times(float r, float g, float b) => new(new Color(r, g, b, 1f), true);

    public static AgedTint To(float r, float g, float b) => new(new Color(r, g, b, 1f), false);

    public Color On(Color c) => scales ? new Color(c.r * colour.r, c.g * colour.g, c.b * colour.b, c.a) : new Color(colour.r, colour.g, colour.b, c.a);
}

public sealed class CityLook
{
    public readonly string id, city, biome, entry, paint;
    public readonly LookSource source;
    public readonly SubstanceKind kind;
    public readonly SwatchLayer layer;
    public KitMesh.Bone Bone { get; private set; }
    public AgedTint? WornTint { get; private set; }
    public AgedTint? FineTint { get; private set; }
    public WetStuff Stuff { get; private set; }
    public KitStuff Grain { get; private set; }
    public string DrawnWith { get; private set; }
    public bool KeptRound { get; private set; }
    Swatch? swatch;

    public CityLook(string city, string name, string biome, LookSource source, string entry, string paint, SubstanceKind kind = null, TintRatio? layer = null)
    {
        id = city + "." + name;
        this.city = city;
        this.biome = biome;
        this.source = source;
        this.entry = entry;
        this.paint = paint;
        this.kind = kind;
        this.layer = new SwatchLayer(layer ?? TintRatio.Same);
    }

    public string Name => id.Substring(city.Length + 1);

    public KitLook Painted => (KitLook)System.Enum.Parse(typeof(KitLook), paint);

    public Swatch Swatch => swatch ??= KitPalette.SwatchOf(Painted, kind).Under(layer);

    public Color Colour => Swatch.colour;

    public CityLook DrawnAs(KitMesh.Bone bone)
    {
        Bone = bone;
        return this;
    }

    public CityLook Worn(AgedTint tint)
    {
        WornTint = tint;
        return this;
    }

    public CityLook Wets(WetStuff stuff)
    {
        Stuff = stuff;
        return this;
    }

    public CityLook Grained(KitStuff grain)
    {
        Grain = grain;
        return this;
    }

    public CityLook With(string look)
    {
        DrawnWith = city + "." + look;
        return this;
    }

    public CityLook RoundFromAfar()
    {
        KeptRound = true;
        return this;
    }

    public CityLook Fine(AgedTint tint)
    {
        FineTint = tint;
        return this;
    }
}

public static class CityLooks
{
    public const string Opening = "kit.opening", Window = "kit.window", Glow = "kit.glow", SmokeHole = "kit.smokehole", Rope = "kit.rope", Cloth = "kit.cloth", SailLook = "kit.sail";
    public const string WornPlank = "kit.wornplank", Tarred = "kit.tarred", FreshPlank = "kit.freshplank";
    public const string Stone = "kit.stone";
    public const string Thatch = "kit.thatch", Pole = "kit.pole", Log = "kit.log", Mat = "kit.mat", Plait = "kit.plait", OldPlait = "kit.oldplait", Rubble = "kit.rubble", Net = "kit.net", Damp = "kit.damp", Mossed = "kit.mossed", Dulled = "kit.dulled", Spattered = "kit.splash", Slate = "kit.slate", Turf = "kit.turf", Limewash = "kit.limewash", OldLimewash = "kit.oldlimewash", Cob = "kit.cob", OldThatch = "kit.oldthatch", OldLog = "kit.oldlog", Ember = "kit.ember", EarthFloor = "kit.earthfloor", Lining = "kit.lining", OldPlank = "kit.oldplank", Soot = "kit.soot", Linen = "kit.linen", Madder = "kit.madder", Woad = "kit.woad", Smoked = "kit.smoked", Stockfish = "kit.stockfish";
    public const string RedBoard = "kit.redboard", OchreBoard = "kit.ochreboard", WhiteBoard = "kit.whiteboard", GreyLog = "kit.greylog", BlueBoard = "kit.blueboard", GreenBoard = "kit.greenboard", RustBoard = "kit.rustboard", GoldBoard = "kit.goldboard", StoodBlue = "kit.stoodblue", StoodGreen = "kit.stoodgreen", FarTurf = "kit.farturf";
    public const string CapSkin = "kit.capskin", CapCrown = "kit.capcrown", CapRim = "kit.caprim", CapGill = "kit.capgill", CapFoot = "kit.capfoot", MilkPool = "kit.milkpool", CapBrown = "kit.capbrown", FreshWater = "kit.freshwater";
    public const string HomeStraw = "kit.homestraw", HomeThatch = "kit.homethatch", HomeGrey = "kit.homegrey", HomeDark = "kit.homedark", Drift = "kit.drift", DarkWood = "kit.darkwood", Coral = "kit.coral", OldCoral = "kit.oldcoral", Saffron = "kit.saffron", Pandanus = "kit.pandanus", Indigo = "kit.indigo", Flame = "kit.flame", FlameDeep = "kit.flamedeep", FlameGold = "kit.flamegold", Leaf = "kit.leaf", LeafLight = "kit.leaflight", LeafDeep = "kit.leafdeep", TreeBark = "kit.treebark", GourdSkin = "kit.gourdskin", HomeFlameLow = "kit.homeflamelow", HomeFlameHigh = "kit.homeflamehigh", Tidepool = "kit.tidepool";
    public const string HullSkinTar = "kit.hullskintar", HullSkinOldTar = "kit.hullskinoldtar", HullSkinBrown = "kit.hullskinbrown", HullSkinBleached = "kit.hullskinbleached", DeckSkin = "kit.deckskin", StreetSkin = "kit.streetskin", CaskSkin = "kit.caskskin", CaskSkinDark = "kit.caskskindark", RopeSkin = "kit.ropeskin", LampPanes = "kit.oiledlamp panes";
    public const string HullTar = "kit.hulltar", HullOldTar = "kit.hulloldtar", HullBleached = "kit.hullbleached", HullBrown = "kit.hullbrown", HullWeed = "kit.hullweed", OldRed = "kit.oldred", Gilding = "kit.gilding", OiledLamp = "kit.oiledlamp", OldSail = "kit.oldsail", TanSail = "kit.tansail", OldRope = "kit.oldrope", TroddenPlank = "kit.troddenplank", Grass = "kit.grass", Leafage = "kit.leafage";
    public const string Hide = "kit.hide", HideDark = "kit.hidedark", HidePale = "kit.hidepale", Dulse = "kit.dulse", PearlLit = "kit.pearllit", OldScale = "kit.oldscale", ScaleEdge = "kit.scaleedge", ScaleInner = "kit.scaleinner", GreatRope = "kit.greatrope", RopeLay = "kit.ropelay", DriedWeed = "kit.driedweed", OldWeed = "kit.oldweed", Bleached = "kit.bleached", DulseWeave = "kit.dulseweave";
    public const string CliffStreak = "kit.cliffstreak", CliffBare = "kit.cliffbare", CliffDeep = "kit.cliffdeep", CliffTurf = "kit.cliffturf", CliffWorn = "kit.cliffworn", Yolk = "kit.yolk", LampFlame = "kit.lampflame", OilPane = "kit.oilpane";
    public const string WetLog = "kit.wetlog", SeaWeed = "kit.seaweed", Barnacle = "kit.barnacle", MarkRed = "kit.markred", MarkBlack = "kit.markblack", WornMat = "kit.wornmat", DeckMat = "kit.deckmat", PalmLeaf = "kit.palmleaf", DryLeaf = "kit.dryleaf", LampGlass = "kit.lampglass", BlackGlass = "kit.blackglass", OldBone = "kit.oldbone", Bronze = "kit.bronze", SaltWhite = "kit.saltwhite", Clay = "kit.clay";
    public const string ShipTar = "kit.shiptar", ShipOak = "kit.shipoak", ShipOakDark = "kit.shipoakdark", ShipOakPale = "kit.shipoakpale", ShipGrey = "kit.shipgrey", ShipGreyDark = "kit.shipgreydark", ShipCream = "kit.shipcream", BillOrange = "kit.billorange", ShipBeam = "kit.shipbeam", ShipBoard = "kit.shipboard", ShipTrodden = "kit.shiptrodden", ShipCanvas = "kit.shipcanvas", ShipCanvasOld = "kit.shipcanvasold", SunMark = "kit.sunmark", Moss = "kit.moss", Herb = "kit.herb", SaltLamp = "kit.saltlamp", FireGlass = "kit.fireglass", GrownLamp = "kit.grownlamp", WarmPane = "kit.warmpane", Copper = "kit.copper", FireLight = "kit.firelight", Russet = "kit.russet", ScalePearl = "kit.scalepearl", ScaleGrey = "kit.scalegrey", BarkCord = "kit.barkcord", HoneyWax = "kit.honeywax", EggShell = "kit.eggshell", WhiteFeather = "kit.whitefeather";
    public const string LavaSheen = "kit.lavasheen", LavaRust = "kit.lavarust", AshStone = "kit.ashstone", PumiceWarm = "kit.pumicewarm", Travertine = "kit.travertine", BreadCrust = "kit.breadcrust", GlassBlue = "kit.glassblue", GlassGreen = "kit.glassgreen", GlassAmber = "kit.glassamber", GlassRuby = "kit.glassruby", GlassClear = "kit.glassclear", SpringWater = "kit.springwater";
    public const string BoneIvory = "kit.boneivory", BoneHoney = "kit.bonehoney", BoneGrey = "kit.bonegrey", BoneMoss = "kit.bonemoss", Ochre = "kit.ochre", OldOchre = "kit.oldochre", BoneHide = "kit.bonehide", DarkHide = "kit.darkhide", PaleHide = "kit.palehide", GutPane = "kit.gutpane", OilFlame = "kit.oilflame", BoneTurf = "kit.boneturf", KelpThatch = "kit.kelpthatch", DarkKelp = "kit.darkkelp", Fur = "kit.fur";
    public const string StiltBoards = "kit.stiltboards", StiltBoardsPale = "kit.stiltboardspale", StiltLeaf = "kit.stiltleaf", StiltPost = "kit.stiltpost", StiltLime = "kit.stiltlime", StiltLimeFresh = "kit.stiltlimefresh", StiltMudWall = "kit.stiltmudwall", StiltPlait = "kit.stiltplait";
    public const string LappedWhite = "kit.lappedwhite", LappedRed = "kit.lappedred", LappedOchre = "kit.lappedochre", LappedTar = "kit.lappedtar", LappedWorn = "kit.lappedworn", StoodRed = "kit.stoodred", StoodTar = "kit.stoodtar", StoodWorn = "kit.stoodworn", StoodOld = "kit.stoodold", StoodWhite = "kit.stoodwhite", StoodOchre = "kit.stoodochre", LogWallFresh = "kit.logwallfresh", LogWallOld = "kit.logwallold", LogWallGrey = "kit.logwallgrey", SlateRoof = "kit.slateroof", DryStone = "kit.drystone", QuayBoards = "kit.quayboards", LogEnds = "kit.logends";
    public const string GillSkin = "kit.gillskin", TuffCourses = "kit.tuffcourses", ScaleSkin = "kit.scaleskin", WovenWeed = "kit.wovenweed", WovenGreen = "kit.wovengreen", LaidRope = "kit.laidrope", ShelfBoards = "kit.shelfboards", WhiteBlocks = "kit.whiteblocks", Flagstones = "kit.flagstones", BirdRock = "kit.birdrock", CliffRock = "kit.cliffrock", WetRock = "kit.wetrock";
    public const string HomeStrands = "kit.homestrands", HomeBands = "kit.homebands", DriftBoards = "kit.driftboards", WreckPlank = "kit.wreckplank", DeadCoral = "kit.deadcoral", HomeFire = "kit.homefire", HomeSpring = "kit.homespring";
    public const string LaidLine = "kit.laidline", RaftLog = "kit.raftlog", RaftLogWet = "kit.raftlogwet", RaftPole = "kit.raftpole", RoofLeaf = "kit.roofleaf", RoofHem = "kit.roofhem", RoofThatch = "kit.roofthatch", RoofUnder = "kit.roofunder", SplitFish = "kit.splitfish", RaftMat = "kit.raftmat", RaftMatWorn = "kit.raftmatworn", ThrownClay = "kit.thrownclay", SackCloth = "kit.sackcloth", WrapRed = "kit.wrapred", WrapBlue = "kit.wrapblue", WaterCask = "kit.watercask", DeckWood = "kit.deckwood", DeckWoodTrod = "kit.deckwoodtrod";
    public const string Knapped = "kit.knapped", KnappedDark = "kit.knappeddark", KnappedPale = "kit.knappedpale", ChalkBlocks = "kit.chalkblocks", SarsenFoot = "kit.sarsenfoot", CombedNew = "kit.combednew", Combed = "kit.combed", CombedOld = "kit.combedold", RidgeStraw = "kit.ridgestraw", LeadedPane = "kit.leadedpane", AgedOak = "kit.agedoak", RoughOak = "kit.roughoak";
    public const string ChalkCourse = "kit.chalkcourse", ChalkStep = "kit.chalkstep", DyedCloth = "kit.dyedcloth", BushMat = "kit.bushmat";
    public const string DaubWarm = "kit.daubwarm", Daub = "kit.daub", DaubPale = "kit.daubpale", RindYoung = "kit.rindyoung", Rind = "kit.rind", RindOld = "kit.rindold", TuffCourse = "kit.tuffcourse", ShelfBoard = "kit.shelfboard", ShelfDark = "kit.shelfdark";
    public const string SporeEarth = "kit.sporeearth", PuffSkin = "kit.puffskin", BlackCourse = "kit.blackcourse", LedgeRock = "kit.ledgerock", RustCourse = "kit.rustcourse", AshCourse = "kit.ashcourse", PumiceCourse = "kit.pumicecourse", ClinkerBlocks = "kit.clinkerblocks", FernNew = "kit.fernnew", FernOld = "kit.fernold";
    public const string FernGrey = "kit.ferngrey", LimedWhite = "kit.limedwhite", LimedCream = "kit.limedcream", LimedGrey = "kit.limedgrey", BasaltBlocks = "kit.basaltblocks", TussockNew = "kit.tussocknew", TussockOld = "kit.tussockold", HideBrown = "kit.hidebrown", HideGrey = "kit.hidegrey";
    public const string HideGreen = "kit.hidegreen", ShellNew = "kit.shellnew", ShellOld = "kit.shellold", HempCord = "kit.hempcord", PalmTan = "kit.palmtan", PalmRed = "kit.palmred", PalmGrey = "kit.palmgrey", LeafNew = "kit.leafnew", LeafGrey = "kit.leafgrey";
    public const string LeafOld = "kit.leafold", RedPost = "kit.redpost", ShellLime = "kit.shelllime", LimeFresh = "kit.limefresh", LimeRose = "kit.limerose", LimeWeld = "kit.limeweld", LimeWoad = "kit.limewoad", SaltCourse = "kit.saltcourse", SaltRose = "kit.saltrose", SaltGrey = "kit.saltgrey", SaltPlastered = "kit.saltplastered", SaltPillar = "kit.saltpillar", SaltFloor = "kit.saltfloor", DressedCourse = "kit.dressedcourse", RoughCourse = "kit.roughcourse";
    public const string TarBlack = "kit.tarblack", TarBrown = "kit.tarbrown", BareGrey = "kit.baregrey", BareWarm = "kit.barewarm", BarePale = "kit.barepale", SailPatched = "kit.sailpatched", SailRed = "kit.sailred", DoorMat = "kit.doormat", ScrapedSkin = "kit.scrapedskin";
    public const string QuayStone = "kit.quaystone", MarketBoards = "kit.marketboards";
    public const string CrownTop = "kit.crowntop", CrownUnder = "kit.crownunder", CutSpray = "kit.cutspray", CutGreen = "kit.cutgreen", CutShore = "kit.cutshore", CutPalms = "kit.cutpalms";
    public static readonly string[] CutSheets = { CutSpray, CutGreen, CutShore, CutPalms };
    public const string Missing = "kit.missing";
    public const string OldChalk = "kit.oldchalk", GreyChalk = "kit.greychalk", ChalkCut = "kit.chalkcut", LipTurf = "kit.lipturf";
    public const string FlaxBlue = "kit.flaxblue", PanClay = "kit.panclay", PanSky = "kit.pansky", PanPale = "kit.panpale", PanMilk = "kit.panmilk";
    public const string CoinGold = "kit.coingold", CoinSilver = "kit.coinsilver", CoinBronze = "kit.coinbronze", FlaxLeaf = "kit.flaxleaf", ResinLump = "kit.resinlump", FishSkin = "kit.fishskin";
    public static readonly string[] Shared = HollowLookPaint.Beside(new[] { Opening, Knapped, KnappedDark, KnappedPale, ChalkBlocks, ChalkCourse, ChalkStep, LedgeRock, SarsenFoot, CombedNew, Combed, CombedOld, RidgeStraw, LeadedPane, AgedOak, RoughOak, HomeFire, HomeSpring, LaidLine, RaftLog, RaftLogWet, RaftPole, RoofLeaf, RoofHem, RoofThatch, RoofUnder, SplitFish, RaftMat, RaftMatWorn, ThrownClay, SackCloth, WrapRed, WrapBlue, WaterCask, DeckWood, DeckWoodTrod, CrownTop, CrownUnder, CutSpray, CutGreen, CutShore, CutPalms, QuayStone, MarketBoards, HomeStrands, HomeBands, DriftBoards, WreckPlank, DeadCoral, GillSkin, TuffCourses, ScaleSkin, WovenWeed, WovenGreen, LaidRope, ShelfBoards, WhiteBlocks, Flagstones, BirdRock, CliffRock, WetRock, LappedWhite, LappedRed, LappedOchre, LappedTar, LappedWorn, StoodRed, StoodTar, StoodWorn, StoodOld, StoodWhite, StoodOchre, LogWallFresh, LogWallOld, LogWallGrey, SlateRoof, DryStone, QuayBoards, LogEnds, StiltBoards, StiltBoardsPale, StiltLeaf, StiltPost, StiltLime, StiltLimeFresh, StiltMudWall, StiltPlait, HullSkinTar, HullSkinOldTar, HullSkinBrown, HullSkinBleached, DeckSkin, StreetSkin, CaskSkin, CaskSkinDark, RopeSkin, LampPanes, Rope, Cloth, SailLook, WornPlank, Tarred, FreshPlank, Stone, Thatch, Pole, Log, Mat, Plait, OldPlait, Rubble, Net, Damp, Mossed, Dulled, Spattered, Slate, Turf, Limewash, OldLimewash, Cob, OldThatch, OldLog, Ember, EarthFloor, Lining, OldPlank, Soot, Linen, Madder, Woad, Smoked, Stockfish, RedBoard, OchreBoard, WhiteBoard, CapSkin, CapCrown, CapRim, CapGill, CapFoot, MilkPool, CapBrown, FreshWater, GreyLog, FarTurf, HomeStraw, HomeThatch, HomeGrey, HomeDark, Drift, DarkWood, Coral, OldCoral, Saffron, Pandanus, Indigo, Flame, FlameDeep, FlameGold, Leaf, LeafLight, LeafDeep, TreeBark, GourdSkin, HomeFlameLow, HomeFlameHigh, Tidepool, HullTar, HullOldTar, HullBleached, HullBrown, HullWeed, OldRed, Gilding, OiledLamp, OldSail, TanSail, OldRope, TroddenPlank, Grass, Leafage, Hide, HideDark, HidePale, Dulse, PearlLit, OldScale, ScaleEdge, ScaleInner, GreatRope, RopeLay, DriedWeed, OldWeed, Bleached, DulseWeave, CliffStreak, CliffBare, CliffDeep, CliffTurf, CliffWorn, Yolk, LampFlame, OilPane, WetLog, SeaWeed, Barnacle, MarkRed, MarkBlack, WornMat, DeckMat, PalmLeaf, DryLeaf, LampGlass, BlackGlass, OldBone, Bronze, SaltWhite, Clay, ShipTar, ShipOak, ShipOakDark, ShipOakPale, ShipGrey, ShipGreyDark, ShipCream, BillOrange, ShipBeam, ShipBoard, ShipTrodden, ShipCanvas, ShipCanvasOld, SunMark, Moss, Herb, SaltLamp, FireGlass, GrownLamp, WarmPane, Copper, FireLight, Russet, ScalePearl, ScaleGrey, BarkCord, HoneyWax, EggShell, WhiteFeather, LavaSheen, LavaRust, AshStone, PumiceWarm, Travertine, BreadCrust, GlassBlue, GlassGreen, GlassAmber, GlassRuby, GlassClear, SpringWater, BoneIvory, BoneHoney, BoneGrey, BoneMoss, Ochre, OldOchre, BoneHide, DarkHide, PaleHide, GutPane, OilFlame, BoneTurf, KelpThatch, DarkKelp, Fur, FlaxBlue, PanClay, PanSky, PanPale, PanMilk, CoinGold, CoinSilver, CoinBronze, FlaxLeaf, ResinLump, FishSkin, StoodBlue, StoodGreen, BlueBoard, GreenBoard, RustBoard, GoldBoard, OldChalk, GreyChalk, ChalkCut, LipTurf, DyedCloth, BushMat, DaubWarm, Daub, DaubPale, RindYoung, Rind, RindOld, TuffCourse, ShelfBoard, ShelfDark, SporeEarth, PuffSkin, BlackCourse, RustCourse, AshCourse, PumiceCourse, ClinkerBlocks, FernNew, FernOld, FernGrey, LimedWhite, LimedCream, LimedGrey, BasaltBlocks, TussockNew, TussockOld, HideBrown, HideGrey, HideGreen, ShellNew, ShellOld, HempCord, PalmTan, PalmRed, PalmGrey, LeafNew, LeafGrey, LeafOld, RedPost, ShellLime, LimeFresh, LimeRose, LimeWeld, LimeWoad, SaltCourse, SaltRose, SaltGrey, SaltPlastered, SaltPillar, SaltFloor, TarBlack, TarBrown, BareGrey, BareWarm, BarePale, SailPatched, SailRed, DoorMat, ScrapedSkin, DressedCourse, RoughCourse });

    static readonly Dictionary<string, (KitLook paint, TintRatio layer)> shared = HollowLookPaint.Beside(new Dictionary<string, (KitLook paint, TintRatio layer)>
    {
        { Opening, (KitLook.Opening, T(1.2857143, 1.4545454, 2)) },
        { Rope, (KitLook.Rope, T(1.24, 1.3157895, 1.3750001)) },
        { Cloth, (KitLook.Cloth, T(0.9247312, 0.95402296, 1)) },
        { SailLook, (KitLook.Sail, T(0.94623655, 0.9655172, 0.972973)) },
        { WornPlank, (KitLook.WornPlank, T(1.0714286, 1.122449, 1.15)) },
        { Tarred, (KitLook.Tarred, T(1.3636364, 1.1250001, 1.2380952)) },
        { FreshPlank, (KitLook.FreshPlank, T(1.48, 1.4285715, 1.3125)) },
        { Stone, (KitLook.Stone, T(1.631579, 1.6216217, 1.6)) },
        { Thatch, (KitLook.Thatch, T(0.62, 0.56, 0.46)) },
        { Pole, (KitLook.Pole, T(1, 1, 1)) },
        { Log, (KitLook.Log, T(1, 1, 1)) },
        { Mat, (KitLook.Mat, T(1, 1, 1)) },
        { Plait, (KitLook.Mat, T(1.06, 0.96, 0.7)) },
        { OldPlait, (KitLook.Mat, T(0.88, 0.84, 0.74)) },
        { Rubble, (KitLook.Stone, T(1.05, 1.02, 0.97)) },
        { Net, (KitLook.Rope, T(0.55, 0.52, 0.5)) },
        { Damp, (KitLook.Stone, T(0.78, 0.76, 0.68)) },
        { Mossed, (KitLook.Stone, T(0.62, 0.68, 0.52)) },
        { Dulled, (KitLook.Stone, T(0.78, 0.79, 0.7)) },
        { Spattered, (KitLook.Stone, T(0.92, 0.9, 0.84)) },
        { Slate, (KitLook.Stone, T(0.58, 0.62, 0.68)) },
        { Turf, (KitLook.Thatch, T(0.36, 0.4, 0.24)) },
        { Limewash, (KitLook.Stone, T(1.78, 1.74, 1.62)) },
        { OldLimewash, (KitLook.Stone, T(1.46, 1.42, 1.3)) },
        { DyedCloth, (KitLook.Cloth, T(0.505, 0.287, 0.716)) },
        { BushMat, (KitLook.Thatch, T(0.81, 1.03, 1.55)) },
        { DaubWarm, (KitLook.Stone, T(2, 1.622, 1.257)) },
        { Daub, (KitLook.Stone, T(2.105, 1.865, 1.6)) },
        { DaubPale, (KitLook.Stone, T(2.263, 2.135, 1.971)) },
        { RindYoung, (KitLook.Stone, T(1.105, 0.5405, 0.4)) },
        { Rind, (KitLook.Stone, T(1.316, 0.7568, 0.5429)) },
        { RindOld, (KitLook.Stone, T(1.579, 1.108, 0.8571)) },
        { TuffCourse, (KitLook.Stone, T(1.632, 1.514, 1.429)) },
        { ShelfBoard, (KitLook.WornPlank, T(1.125, 0.9184, 0.675)) },
        { ShelfDark, (KitLook.WornPlank, T(0.6429, 0.4694, 0.325)) },
        { SporeEarth, (KitLook.Stone, T(1.39, 1.22, 1.03)) },
        { PuffSkin, (KitLook.Cloth, T(0.914, 0.8966, 0.8784)) },
        { LedgeRock, (KitLook.Stone, T(2.3, 2.2, 2.0)) },
        { BlackCourse, (KitLook.Stone, T(0.7368, 0.7162, 0.7571)) },
        { RustCourse, (KitLook.Stone, T(0.8816, 0.7297, 0.7)) },
        { AshCourse, (KitLook.Stone, T(1.053, 1.041, 1.086)) },
        { PumiceCourse, (KitLook.Stone, T(1.842, 1.838, 1.829)) },
        { ClinkerBlocks, (KitLook.Stone, T(1.053, 0.8919, 0.8571)) },
        { FernNew, (KitLook.Thatch, T(1.081, 0.9677, 0.8611)) },
        { FernOld, (KitLook.Thatch, T(0.8378, 0.7581, 0.7778)) },
        { FernGrey, (KitLook.Thatch, T(0.6757, 0.7419, 1.028)) },
        { LimedWhite, (KitLook.Stone, T(2.368, 2.378, 2.314)) },
        { LimedCream, (KitLook.Stone, T(2.263, 2.135, 1.886)) },
        { LimedGrey, (KitLook.Stone, T(2, 2.054, 2.057)) },
        { BasaltBlocks, (KitLook.Stone, T(0.7105, 0.7297, 0.8571)) },
        { TussockNew, (KitLook.Thatch, T(0.9054, 0.9677, 1)) },
        { TussockOld, (KitLook.Thatch, T(0.6757, 0.7581, 0.9167)) },
        { HideBrown, (KitLook.Cloth, T(0.5054, 0.4253, 0.3514)) },
        { HideGrey, (KitLook.Cloth, T(0.5269, 0.5632, 0.5676)) },
        { HideGreen, (KitLook.Cloth, T(0.4194, 0.5172, 0.4054)) },
        { ShellNew, (KitLook.Stone, T(1.684, 1.892, 1.914)) },
        { ShellOld, (KitLook.Stone, T(1.447, 1.486, 1.371)) },
        { HempCord, (KitLook.Cloth, T(0.6452, 0.5632, 0.4459)) },
        { PalmTan, (KitLook.WornPlank, T(1.107, 1, 0.8)) },
        { PalmRed, (KitLook.WornPlank, T(0.9286, 0.7347, 0.625)) },
        { PalmGrey, (KitLook.WornPlank, T(0.9643, 1.02, 1.025)) },
        { LeafNew, (KitLook.Thatch, T(0.8649, 0.871, 0.8889)) },
        { LeafGrey, (KitLook.Thatch, T(0.6622, 0.7097, 0.9444)) },
        { LeafOld, (KitLook.Thatch, T(0.5405, 0.5484, 0.6667)) },
        { RedPost, (KitLook.WornPlank, T(0.9286, 0.4796, 0.3875)) },
        { ShellLime, (KitLook.Stone, T(2.158, 2.108, 2)) },
        { LimeFresh, (KitLook.Stone, T(2.25, 2.19, 2.06)) },
        { LimeRose, (KitLook.Stone, T(1.94, 1.42, 1.26)) },
        { LimeWeld, (KitLook.Stone, T(2.02, 1.76, 1.2)) },
        { LimeWoad, (KitLook.Stone, T(1.36, 1.58, 1.74)) },
        { SaltCourse, (KitLook.Stone, T(2.395, 2.405, 2.514)) },
        { SaltRose, (KitLook.Stone, T(2.368, 2.135, 2.229)) },
        { SaltGrey, (KitLook.Stone, T(2.105, 2.162, 2.314)) },
        { SaltPlastered, (KitLook.Stone, T(2.474, 2.5, 2.557)) },
        { SaltPillar, (KitLook.Stone, T(2.5, 2.541, 2.686)) },
        { SaltFloor, (KitLook.Stone, T(2.263, 2.216, 2.114)) },
        { DressedCourse, (KitLook.Stone, T(2.3, 2.2, 1.95)) },
        { RoughCourse, (KitLook.Stone, T(1.9, 1.82, 1.63)) },
        { TarBlack, (KitLook.WornPlank, T(0.2232, 0.2204, 0.24)) },
        { TarBrown, (KitLook.WornPlank, T(0.3929, 0.3163, 0.275)) },
        { BareGrey, (KitLook.WornPlank, T(0.9286, 1, 1.075)) },
        { BareWarm, (KitLook.WornPlank, T(1.018, 0.898, 0.775)) },
        { BarePale, (KitLook.WornPlank, T(1.196, 1.265, 1.325)) },
        { SailPatched, (KitLook.Cloth, T(0.7204, 0.6897, 0.6486)) },
        { SailRed, (KitLook.Cloth, T(0.5591, 0.3333, 0.2703)) },
        { DoorMat, (KitLook.Cloth, T(0.6452, 0.5517, 0.4054)) },
        { ScrapedSkin, (KitLook.Cloth, T(0.8602, 0.7356, 0.5541)) },
        { Knapped, (KitLook.Stone, T(1.25, 1.24, 1.23)) },
        { KnappedDark, (KitLook.Stone, T(1.16, 1.14, 1.11)) },
        { KnappedPale, (KitLook.Stone, T(1.29, 1.27, 1.25)) },
        { ChalkBlocks, (KitLook.Stone, T(2.26, 2.3, 2.26)) },
        { ChalkCourse, (KitLook.Stone, T(1.86, 1.83, 1.72)) },
        { ChalkStep, (KitLook.Stone, T(1.98, 1.9, 1.72)) },
        { SarsenFoot, (KitLook.Stone, T(1.42, 1.405, 1.34)) },
        { AgedOak, (KitLook.Stone, T(1.5, 1.3, 1.06)) },
        { RoughOak, (KitLook.Stone, T(1.16, 0.89, 0.63)) },
        { LeadedPane, (KitLook.Stone, T(0.71, 0.81, 0.91)) },
        { CombedNew, (KitLook.Thatch, T(1.05, 1.03, 1.0)) },
        { Combed, (KitLook.Thatch, T(0.865, 0.87, 1.0)) },
        { CombedOld, (KitLook.Thatch, T(0.7, 0.735, 0.97)) },
        { RidgeStraw, (KitLook.Thatch, T(0.81, 0.79, 0.89)) },
        { Cob, (KitLook.Stone, T(1.45, 1.28, 1.02)) },
        { OldThatch, (KitLook.Thatch, T(0.44, 0.41, 0.35)) },
        { Ember, (KitLook.Cloth, T(2.6, 1.1, 0.35)) },
        { EarthFloor, (KitLook.Stone, T(0.78, 0.66, 0.5)) },
        { Lining, (KitLook.Stone, T(1.36, 1.3, 1.18)) },
        { OldLog, (KitLook.Log, T(0.54, 0.52, 0.49)) },
        { FarTurf, (KitLook.Thatch, T(0.355, 0.458, 0.296)) },
        { GreyLog, (KitLook.Log, Swatches.VariantOf(Substance.Wood, SwatchVariant.Weathered).ratio) },
        { OldPlank, (KitLook.WornPlank, T(0.7, 0.68, 0.66)) },
        { Soot, (KitLook.Stone, T(0.17, 0.15, 0.14)) },
        { Linen, (KitLook.Cloth, T(1.22, 1.2, 1.1)) },
        { Madder, (KitLook.Cloth, T(0.95, 0.56, 0.5)) },
        { Woad, (KitLook.Cloth, T(0.62, 0.72, 0.92)) },
        { Smoked, (KitLook.Stone, T(0.6, 0.55, 0.49)) },
        { RedBoard, (KitLook.FreshPlank, T(1.22, 0.5, 0.46)) },
        { OchreBoard, (KitLook.FreshPlank, T(1.66, 1.44, 0.86)) },
        { WhiteBoard, (KitLook.FreshPlank, T(1.95, 2.3, 2.97)) },
        { BlueBoard, (KitLook.FreshPlank, T(0.62, 1.06, 1.56)) },
        { GreenBoard, (KitLook.FreshPlank, T(0.72, 1.06, 0.98)) },
        { RustBoard, (KitLook.FreshPlank, T(1.04, 0.52, 0.46)) },
        { GoldBoard, (KitLook.FreshPlank, T(1.4, 1.22, 0.7)) },
        { StoodBlue, (KitLook.FreshPlank, T(0.365, 0.643, 0.955)) },
        { StoodGreen, (KitLook.FreshPlank, T(0.43, 0.643, 0.577)) },
        { Stockfish, (KitLook.Stone, T(1.72, 1.45, 1.02)) },
        { CapSkin, (KitLook.Shell, T(0.61, 0.3, 0.235)) },
        { CapCrown, (KitLook.Shell, T(0.46, 0.205, 0.17)) },
        { CapRim, (KitLook.Shell, T(0.72, 0.43, 0.34)) },
        { CapGill, (KitLook.Earth, T(1.28, 1.16, 1.3)) },
        { CapFoot, (KitLook.Earth, T(1.06, 1.04, 1.12)) },
        { CapBrown, (KitLook.Shell, T(0.58, 0.41, 0.29)) },
        { HomeStraw, (KitLook.Thatch, T(1.08, 1.06, 1.0)) },
        { HomeThatch, (KitLook.Thatch, T(0.89, 0.855, 0.83)) },
        { HomeGrey, (KitLook.Thatch, T(0.743, 0.79, 1.055)) },
        { HomeDark, (KitLook.Thatch, T(0.486, 0.435, 0.47)) },
        { Drift, (KitLook.Log, T(1.476, 1.697, 2.0)) },
        { DarkWood, (KitLook.Log, T(0.714, 0.606, 0.54)) },
        { Coral, (KitLook.Stone, T(2.105, 2.08, 2.0)) },
        { OldCoral, (KitLook.Stone, T(1.63, 1.65, 1.57)) },
        { Saffron, (KitLook.Cloth, T(1.0, 0.713, 0.189)) },
        { Pandanus, (KitLook.Mat, T(1.333, 1.4, 1.485)) },
        { Indigo, (KitLook.Cloth, T(0.172, 0.276, 0.568)) },
        { Flame, (KitLook.Cloth, T(1.0, 0.23, 0.095)) },
        { FlameDeep, (KitLook.Cloth, T(0.796, 0.115, 0.081)) },
        { FlameGold, (KitLook.Cloth, T(1.054, 0.517, 0.162)) },
        { Leaf, (KitLook.Flax, T(1.1, 1.05, 1.0)) },
        { LeafLight, (KitLook.Flax, T(2.0, 1.474, 1.54)) },
        { LeafDeep, (KitLook.Flax, T(0.5, 0.58, 0.69)) },
        { CutSpray, (KitLook.Flax, T(1.0, 1.0, 1.0)) },
        { CutGreen, (KitLook.Flax, T(1.0, 1.0, 1.0)) },
        { CutShore, (KitLook.Flax, T(1.0, 1.0, 1.0)) },
        { CutPalms, (KitLook.Flax, T(1.0, 1.0, 1.0)) },
        { TreeBark, (KitLook.Log, T(1.095, 1.24, 1.5)) },
        { GourdSkin, (KitLook.Resin, T(1.0, 1.11, 2.5)) },
        { HomeFlameLow, (KitLook.Cloth, T(1.07, 0.9, 0.45)) },
        { HomeFlameHigh, (KitLook.Cloth, T(1.07, 0.52, 0.12)) },
        { Tidepool, (KitLook.Resin, T(0.27, 1.2, 6.6)) },
        { MilkPool, (KitLook.Resin, T(0.8, 1.44, 7.4)) },
        { FreshWater, (KitLook.Resin, T(0.2, 0.86, 6.1)) },
        { StiltBoards, (KitLook.Stone, T(0.664, 0.545, 0.465)) },
        { StiltBoardsPale, (KitLook.Stone, T(0.747, 0.627, 0.53)) },
        { StiltLeaf, (KitLook.Thatch, T(0.563, 0.592, 0.715)) },
        { StiltPost, (KitLook.Stone, T(0.928, 0.78, 0.703)) },
        { StiltLime, (KitLook.Stone, T(1.355, 1.319, 1.205)) },
        { StiltLimeFresh, (KitLook.Stone, T(1.668, 1.63, 1.516)) },
        { StiltMudWall, (KitLook.Stone, T(1.003, 0.975, 0.862)) },
        { StiltPlait, (KitLook.Mat, T(0.91, 0.843, 0.677)) },
        { LappedWhite, (KitLook.Stone, T(1.619, 1.645, 1.71)) },
        { LappedRed, (KitLook.Stone, T(0.993, 0.317, 0.218)) },
        { LappedOchre, (KitLook.Stone, T(1.369, 1.01, 0.457)) },
        { LappedTar, (KitLook.Stone, T(0.213, 0.095, 0.056)) },
        { LappedWorn, (KitLook.Stone, T(1.184, 1.112, 0.976)) },
        { StoodRed, (KitLook.Stone, T(0.993, 0.317, 0.218)) },
        { StoodTar, (KitLook.Stone, T(0.213, 0.095, 0.056)) },
        { StoodWorn, (KitLook.Stone, T(1.184, 1.112, 0.976)) },
        { StoodOld, (KitLook.Stone, T(0.762, 0.66, 0.545)) },
        { StoodWhite, (KitLook.Stone, T(1.619, 1.645, 1.71)) },
        { StoodOchre, (KitLook.Stone, T(1.369, 1.01, 0.457)) },
        { LogWallFresh, (KitLook.Stone, T(1.105, 0.892, 0.686)) },
        { LogWallOld, (KitLook.Stone, T(0.597, 0.464, 0.336)) },
        { LogWallGrey, (KitLook.Stone, T(1.184, 1.177, 1.147)) },
        { SlateRoof, (KitLook.Stone, T(0.58, 0.62, 0.68)) },
        { DryStone, (KitLook.Stone, T(0.721, 0.724, 0.643)) },
        { QuayBoards, (KitLook.WornPlank, T(0.775, 0.804, 0.813)) },
        { LogEnds, (KitLook.Stone, T(0.823, 0.664, 0.487)) },
        { GillSkin, (KitLook.Stone, T(2.021, 1.568, 1.337)) },
        { TuffCourses, (KitLook.Stone, T(1.632, 1.514, 1.429)) },
        { ScaleSkin, (KitLook.Stone, T(1.233, 1.371, 1.399)) },
        { WovenWeed, (KitLook.Stone, T(1.094, 1.158, 0.944)) },
        { WovenGreen, (KitLook.Stone, T(0.83, 0.891, 0.716)) },
        { LaidRope, (KitLook.Stone, T(1.079, 0.958, 0.698)) },
        { ShelfBoards, (KitLook.Stone, T(0.783, 0.639, 0.496)) },
        { WhiteBlocks, (KitLook.Stone, T(1.678, 1.683, 1.642)) },
        { Flagstones, (KitLook.Stone, T(0.899, 0.871, 0.835)) },
        { BirdRock, (KitLook.Stone, T(1.3, 1.24, 1.14)) },
        { CliffRock, (KitLook.Stone, T(1.325, 1.323, 1.326)) },
        { WetRock, (KitLook.Stone, T(0.778, 0.752, 0.724)) },
        { HomeStrands, (KitLook.Stone, T(1.782, 1.503, 0.86)) },
        { HomeBands, (KitLook.Stone, T(1.432, 1.216, 0.81)) },
        { DriftBoards, (KitLook.Stone, T(1.561, 1.449, 1.299)) },
        { WreckPlank, (KitLook.Stone, T(1.532, 1.428, 1.274)) },
        { LaidLine, (KitLook.Rope, T(1.025, 1.086, 1.146)) },
        { RaftLog, (KitLook.Log, T(0.932, 0.975, 1.040)) },
        { RaftLogWet, (KitLook.Log, T(0.514, 0.494, 0.472)) },
        { RaftPole, (KitLook.Pole, T(1, 1, 1)) },
        { RoofLeaf, (KitLook.Thatch, T(0.641, 0.642, 0.713)) },
        { RoofHem, (KitLook.Thatch, T(0.641, 0.642, 0.713)) },
        { RoofThatch, (KitLook.Thatch, T(0.529, 0.522, 0.540)) },
        { RoofUnder, (KitLook.Thatch, T(0.596, 0.576, 0.575)) },
        { SplitFish, (KitLook.Stone, T(1.687, 1.390, 1.035)) },
        { RaftMat, (KitLook.Mat, T(0.879, 0.858, 0.776)) },
        { RaftMatWorn, (KitLook.Mat, T(0.806, 0.779, 0.703)) },
        { ThrownClay, (KitLook.Stone, T(1.326, 0.837, 0.589)) },
        { WrapRed, (KitLook.Cloth, T(0.457, 0.195, 0.155)) },
        { WrapBlue, (KitLook.Cloth, T(0.403, 0.438, 0.514)) },
        { SackCloth, (KitLook.Cloth, T(0.442, 0.377, 0.326)) },
        { WaterCask, (KitLook.WornPlank, T(0.537, 0.549, 0.556)) },
        { DeckWood, (KitLook.WornPlank, T(0.640, 0.591, 0.523)) },
        { DeckWoodTrod, (KitLook.WornPlank, T(0.774, 0.756, 0.708)) },
        { HomeSpring, (KitLook.Resin, T(0.2, 0.5, 2.3)) },
        { HomeFire, (KitLook.Cloth, T(0.949, 0.528, 0.142)) },
        { DeadCoral, (KitLook.Stone, T(1.35, 1.284, 1.157)) },
        { QuayStone, (KitLook.Stone, T(0.825, 0.82, 0.858)) },
        { MarketBoards, (KitLook.Stone, T(0.876, 0.778, 0.63)) },
        { CrownTop, (KitLook.Stone, T(1.875, 0.389, 0.122)) },
        { CrownUnder, (KitLook.Stone, T(1.006, 0.882, 0.314)) },
        { HullSkinTar, (KitLook.Stone, T(0.397, 0.358, 0.31)) },
        { HullSkinOldTar, (KitLook.Stone, T(0.637, 0.55, 0.455)) },
        { HullSkinBrown, (KitLook.Stone, T(0.844, 0.718, 0.574)) },
        { HullSkinBleached, (KitLook.Stone, T(1.2, 1.14, 1.06)) },
        { StreetSkin, (KitLook.WornPlank, T(1.01, 1.04, 1.06)) },
        { CaskSkin, (KitLook.WornPlank, T(0.811, 0.831, 0.837)) },
        { CaskSkinDark, (KitLook.Stone, T(0.6, 0.5, 0.42)) },
        { LampPanes, (KitLook.Shell, T(0.792, 0.626, 0.365)) },
        { RopeSkin, (KitLook.Rope, T(0.886, 0.937, 0.991)) },
        { DeckSkin, (KitLook.WornPlank, T(0.95, 0.98, 0.99)) },
        { HullTar, (KitLook.Stone, T(0.27, 0.245, 0.235)) },
        { HullOldTar, (KitLook.Stone, T(0.47, 0.42, 0.385)) },
        { HullBleached, (KitLook.Stone, T(1.32, 1.27, 1.2)) },
        { HullBrown, (KitLook.Stone, T(0.82, 0.68, 0.55)) },
        { HullWeed, (KitLook.Stone, T(0.38, 0.47, 0.33)) },
        { OldRed, (KitLook.Stone, T(1.38, 0.5, 0.4)) },
        { Gilding, (KitLook.Stone, T(1.95, 1.4, 0.68)) },
        { OiledLamp, (KitLook.Shell, T(1, 0.79, 0.45)) },
        { OldSail, (KitLook.Cloth, T(0.7, 0.68, 0.66)) },
        { TanSail, (KitLook.Cloth, T(0.68, 0.52, 0.4)) },
        { TroddenPlank, (KitLook.Stone, T(1.5, 1.42, 1.26)) },
        { Grass, (KitLook.Thatch, T(0.4, 0.47, 0.25)) },
        { Leafage, (KitLook.Thatch, T(0.34, 0.5, 0.24)) },
        { OldRope, (KitLook.Stone, T(0.92, 0.76, 0.57)) },
        { Hide, (KitLook.Earth, T(0.67, 0.78, 1.07)) },
        { HideDark, (KitLook.Earth, T(0.29, 0.33, 0.46)) },
        { HidePale, (KitLook.Earth, T(0.86, 0.97, 1.3)) },
        { Dulse, (KitLook.Cloth, T(0.64, 0.18, 0.2)) },
        { PearlLit, (KitLook.Shell, T(1.075, 0.98, 0.72)) },
        { OldScale, (KitLook.Shell, T(0.47, 0.565, 0.52)) },
        { ScaleEdge, (KitLook.Shell, T(0.4, 0.5, 0.55)) },
        { ScaleInner, (KitLook.Shell, T(0.76, 0.72, 0.78)) },
        { GreatRope, (KitLook.Cloth, T(0.74, 0.68, 0.55)) },
        { DriedWeed, (KitLook.Mat, T(1.02, 1.26, 1.5)) },
        { OldWeed, (KitLook.Mat, T(0.93, 1.15, 1.34)) },
        { Bleached, (KitLook.Mat, T(1.32, 1.5, 1.95)) },
        { DulseWeave, (KitLook.Mat, T(0.98, 0.32, 0.46)) },
        { RopeLay, (KitLook.Cloth, T(0.47, 0.42, 0.34)) },
        { CliffStreak, (KitLook.Stone, T(1.98, 1.96, 1.86)) },
        { CliffBare, (KitLook.Stone, T(1.3, 1.24, 1.14)) },
        { CliffDeep, (KitLook.Stone, T(0.98, 0.95, 0.92)) },
        { OldChalk, (KitLook.Stone, T(2.1, 2.08, 1.92)) },
        { GreyChalk, (KitLook.Stone, T(1.94, 1.93, 1.76)) },
        { ChalkCut, (KitLook.Stone, T(1.27, 1.24, 1.12)) },
        { LipTurf, (KitLook.Thatch, T(0.36, 0.52, 0.33)) },
        { CliffTurf, (KitLook.Thatch, T(0.6, 0.7, 0.5)) },
        { CliffWorn, (KitLook.Stone, T(1.62, 1.5, 1.3)) },
        { Yolk, (KitLook.Cloth, T(1.06, 0.86, 0.3)) },
        { LampFlame, (KitLook.Cloth, T(1.08, 0.93, 0.6)) },
        { OilPane, (KitLook.Cloth, T(0.9, 0.78, 0.55)) },
        { WetLog, (KitLook.Log, T(0.54, 0.52, 0.5)) },
        { SeaWeed, (KitLook.Flax, T(0.92, 0.6, 0.42)) },
        { Barnacle, (KitLook.Shell, T(0.74, 0.76, 0.74)) },
        { MarkRed, (KitLook.Cloth, T(0.66, 0.2, 0.14)) },
        { MarkBlack, (KitLook.Cloth, T(0.17, 0.16, 0.17)) },
        { WornMat, (KitLook.Mat, T(0.74, 0.72, 0.68)) },
        { DeckMat, (KitLook.Mat, T(1, 0.95, 0.84)) },
        { PalmLeaf, (KitLook.Thatch, T(0.86, 0.9, 0.62)) },
        { DryLeaf, (KitLook.Thatch, T(0.98, 0.9, 0.72)) },
        { LampGlass, (KitLook.Shell, T(1, 0.78, 0.42)) },
        { BlackGlass, (KitLook.Shell, T(0.06, 0.065, 0.08)) },
        { OldBone, (KitLook.Shell, T(0.92, 0.9, 0.84)) },
        { Bronze, (KitLook.Stone, T(1.25, 0.88, 0.42)) },
        { SaltWhite, (KitLook.Shell, T(1, 1.05, 1.12)) },
        { Clay, (KitLook.Stone, T(1.45, 0.88, 0.6)) },
        { ShipTar, (KitLook.Tarred, T(0.95, 0.95, 1.0)) },
        { ShipOak, (KitLook.Tarred, T(2.15, 2.0, 1.75)) },
        { ShipOakDark, (KitLook.Tarred, T(1.55, 1.5, 1.4)) },
        { ShipOakPale, (KitLook.Tarred, T(2.9, 3.0, 2.9)) },
        { ShipGrey, (KitLook.Tarred, T(1.25, 2.0, 3.1)) },
        { ShipGreyDark, (KitLook.Tarred, T(0.85, 1.35, 2.1)) },
        { ShipCream, (KitLook.Tarred, T(3.3, 4.05, 5.2)) },
        { BillOrange, (KitLook.Tarred, T(3.75, 2.1, 0.75)) },
        { ShipBeam, (KitLook.Pole, T(0.62, 0.52, 0.42)) },
        { ShipBoard, (KitLook.WornPlank, T(0.86, 0.8, 0.72)) },
        { ShipTrodden, (KitLook.WornPlank, T(1.2, 1.18, 1.12)) },
        { ShipCanvas, (KitLook.Cloth, T(1.12, 1.07, 0.97)) },
        { ShipCanvasOld, (KitLook.Cloth, T(1.0, 0.94, 0.81)) },
        { SunMark, (KitLook.Cloth, T(0.92, 0.4, 0.14)) },
        { Moss, (KitLook.Cloth, T(0.42, 0.52, 0.28)) },
        { Herb, (KitLook.Cloth, T(0.34, 0.5, 0.22)) },
        { SaltLamp, (KitLook.Shell, T(1.0, 0.62, 0.52)) },
        { FireGlass, (KitLook.Shell, T(0.95, 0.3, 0.16)) },
        { GrownLamp, (KitLook.Shell, T(0.95, 0.85, 0.42)) },
        { WarmPane, (KitLook.Shell, T(1.0, 0.8, 0.48)) },
        { ScalePearl, (KitLook.Shell, T(0.98, 1.01, 1.06)) },
        { ScaleGrey, (KitLook.Shell, T(0.62, 0.72, 0.76)) },
        { BarkCord, (KitLook.Cloth, T(0.48, 0.28, 0.19)) },
        { HoneyWax, (KitLook.Resin, T(1.12, 1.44, 3.1)) },
        { EggShell, (KitLook.Shell, T(0.88, 0.95, 0.92)) },
        { WhiteFeather, (KitLook.Cloth, T(1.02, 1.09, 1.25)) },
        { Russet, (KitLook.Cloth, T(0.68, 0.33, 0.24)) },
        { FireLight, (KitLook.Shell, T(1.02, 0.66, 0.36)) },
        { Copper, (KitLook.Stone, T(1.5, 1.02, 0.58)) },
        { LavaSheen, (KitLook.Stone, T(0.75, 0.7162, 0.7714)) },
        { LavaRust, (KitLook.Stone, T(0.9737, 0.6081, 0.5)) },
        { AshStone, (KitLook.Stone, T(1.237, 1.203, 1.229)) },
        { PumiceWarm, (KitLook.Stone, T(1.737, 1.622, 1.543)) },
        { Travertine, (KitLook.Stone, T(2.105, 1.676, 1.257)) },
        { BreadCrust, (KitLook.Stone, T(1.737, 1.135, 0.5714)) },
        { GlassBlue, (KitLook.Resin, T(0.0641, 0.5778, 7.75)) },
        { GlassGreen, (KitLook.Resin, T(0.1154, 1.044, 4.125)) },
        { GlassAmber, (KitLook.Resin, T(1.154, 1.111, 1.25)) },
        { GlassRuby, (KitLook.Resin, T(0.9231, 0.1778, 1.125)) },
        { GlassClear, (KitLook.Resin, T(0.52, 1.36, 7.4)) },
        { SpringWater, (KitLook.Resin, T(0.141, 0.756, 4.5)) },
        { BoneIvory, (KitLook.Stone, T(2.12, 2.0, 1.78)) },
        { BoneHoney, (KitLook.Stone, T(1.72, 1.4, 0.98)) },
        { BoneGrey, (KitLook.Stone, T(1.36, 1.36, 1.36)) },
        { BoneMoss, (KitLook.Stone, T(1.22, 1.24, 0.96)) },
        { Ochre, (KitLook.Cloth, T(0.84, 0.35, 0.23)) },
        { OldOchre, (KitLook.Cloth, T(0.64, 0.38, 0.32)) },
        { BoneHide, (KitLook.Cloth, T(0.92, 0.75, 0.57)) },
        { DarkHide, (KitLook.Cloth, T(0.5, 0.41, 0.35)) },
        { PaleHide, (KitLook.Cloth, T(1.12, 1.04, 0.92)) },
        { GutPane, (KitLook.Shell, T(0.98, 0.72, 0.42)) },
        { OilFlame, (KitLook.Shell, T(1.02, 0.78, 0.42)) },
        { BoneTurf, (KitLook.Thatch, T(0.66, 0.76, 0.66)) },
        { KelpThatch, (KitLook.Thatch, T(0.58, 0.58, 0.66)) },
        { DarkKelp, (KitLook.Thatch, T(0.46, 0.48, 0.54)) },
        { Fur, (KitLook.Stone, T(0.6, 0.5, 0.42)) },
        { FlaxBlue, (KitLook.Cloth, T(0.4, 0.58, 1.22)) },
        { PanClay, (KitLook.Stone, T(1.62, 1.36, 1.1)) },
        { PanSky, (KitLook.Shell, T(0.36, 0.72, 0.98)) },
        { PanPale, (KitLook.Shell, T(0.62, 0.9, 1.06)) },
        { PanMilk, (KitLook.Shell, T(0.87, 1.0, 1.08)) },
        { CoinGold, (KitLook.Stone, T(2.5, 1.8919, 0.4571)) },
        { CoinSilver, (KitLook.Stone, T(2.2105, 2.3514, 2.6)) },
        { CoinBronze, (KitLook.Stone, T(1.5789, 0.8108, 0.3714)) },
        { FlaxLeaf, (KitLook.Flax, T(1, 1, 1)) },
        { ResinLump, (KitLook.Resin, T(1, 1, 1)) },
        { FishSkin, (KitLook.Fish, T(0.72, 0.8, 0.86)) },
    });

    public static KitLook SharedPaint(string id) => shared[id].paint;

    public static Swatch SharedSwatch(string id) => KitPalette.SwatchOf(shared[id].paint).Under(new SwatchLayer(shared[id].layer));

    const LookSource St = LookSource.Stone, Gr = LookSource.Ground, Pl = LookSource.Plant, Gd = LookSource.Good, Md = LookSource.Made;

    static readonly SubstanceKind Flint = SubstanceKind.Flint, Chalk = SubstanceKind.Chalk, Sarsen = SubstanceKind.Sarsen, Oak = SubstanceKind.Oak, Ash = SubstanceKind.Ash, Wool = SubstanceKind.Wool, Palm = SubstanceKind.Palm;

    static TintRatio T(double r, double g, double b) => new(r, g, b);

    static CityLook L(string city, string name, string biome, LookSource source, string entry, string paint, SubstanceKind kind = null, TintRatio? layer = null) => new CityLook(city, name, biome, source, entry, paint, kind, layer);

    public static readonly CityLook[] All =
    {
        L("chalk", "flint", "downs", St, "flint nodules", "Stone", Flint).Grained(GrainPaint.Flint),
        L("chalk", "chalk", "downs", St, "chalk", "Stone", Chalk).Grained(GrainPaint.Chalk),
        L("chalk", "sarsen", "downs", St, "sarsen stones", "Stone", Sarsen).Grained(GrainPaint.Stone),
        L("chalk", "oak", "downs", Pl, "oak", "FreshPlank", Oak).Grained(GrainPaint.Timber),
        L("chalk", "ash", "downs", Pl, "ash", "Pole", Ash, T(0.9090909, 0.9545454, 1)).Grained(GrainPaint.Timber),
        L("chalk", "straw", "downs", Gr, "wheat", "Thatch", null, T(1.0810811, 1.0967742, 0.9444444)).Grained(GrainPaint.Straw),
        L("chalk", "roofstraw", "downs", Md, "weathered wheat thatch", "Thatch", null, T(0.9324, 0.9435, 0.8111)).Grained(GrainPaint.Straw),
        L("chalk", "wool", "downs", Gd, "wool", "Cloth", Wool),
        L("chalk", "hedge", "downs", Gr, "meadow", "Thatch", null, T(0.54054054, 0.9354838, 0.6111111)),
        L("chalk", "greens", "downs", Gr, "green crop", "Thatch", null, T(0.4864865, 0.8709678, 0.55555554)),

        L("cone", "lava", "cone", St, "ropy lava", "Stone", null, T(0.57894737, 0.54054054, 0.5714286)).Grained(GrainPaint.Lava),
        L("cone", "clinker", "cone", St, "clinker lava", "Stone", null, T(0.7894737, 0.64864863, 0.62857144)).Grained(GrainPaint.Lava),
        L("cone", "pumice", "cone", St, "pumice", "Stone", null, T(1.8421053, 1.8378378, 1.8285714)).Grained(GrainPaint.Lava),
        L("cone", "ohia", "cone", Pl, "ohia", "FreshPlank", null, T(1, 0.6428572, 0.62500002)).Grained(GrainPaint.Timber),
        L("cone", "treefern", "cone", Pl, "tree fern", "Log", null, T(0.7142858, 0.66666664, 0.62500004)).Grained(GrainPaint.Bark),
        L("cone", "fern", "cone", Pl, "pioneer fern", "Thatch", null, T(0.75675675, 0.6935484, 0.6944444)),
        L("cone", "sulphur", "cone", St, "sulphur crust", "Resin", null, T(1.1282052, 1.7777779, 3.7500002)),
        L("cone", "obsidian", "cone", Gd, "obsidian", "Shell", null, T(0.0860215, 0.09090909, 0.125)),

        L("salt", "saltblock", "salt", St, "salt crust", "Stone", null, T(2.4210527, 2.4324323, 2.5714285)).Grained(GrainPaint.Salt),
        L("salt", "pillar", "salt", St, "salt pillars", "Stone", null, T(2.5, 2.5405405, 2.6857143)).Grained(GrainPaint.Salt),
        L("salt", "gypsum", "salt", St, "gypsum crystals", "Shell", null, T(0.94623655, 1, 1.15)),
        L("salt", "saltsand", "salt", St, "white salt sand", "Earth", null, T(1.5666666, 1.84, 2.4444443)).Wets(WetStuff.Sand).Grained(GrainPaint.Plaster),
        L("salt", "datepalm", "salt", Pl, "date palm", "Log", Palm, T(1.2765958, 1.175, 0.967742)).Grained(GrainPaint.Timber),
        L("salt", "saltbush", "salt", Pl, "saltbush", "Mat", null, T(1, 1.28, 1.6969696)),
        L("salt", "pink", "salt", Gd, "pink pigment", "Cloth", null, T(0.9247312, 0.52873564, 0.75675675)).Grained(GrainPaint.Cloth),
        L("salt", "oldblock", "salt", Md, "weathered salt block", "Stone", null, T(2.05, 2.05, 2.24)).Grained(GrainPaint.Salt),
        L("salt", "roseblock", "salt", Md, "salt block stained by brine", "Stone", null, T(2.3, 1.86, 1.98)).Grained(GrainPaint.Salt),
        L("salt", "blueglaze", "salt", Md, "blue glazed tile", "Shell", null, T(0.075, 0.27, 0.78)),
        L("salt", "greypalm", "salt", Md, "weathered palm wood", "Log", null, T(1.13, 1.2, 1.35)).Grained(GrainPaint.Timber),
        L("salt", "dryfrond", "salt", Md, "dry palm fronds", "Mat", null, T(1.12, 1.12, 1.1)).Grained(GrainPaint.Straw),
        L("salt", "deeppink", "salt", Md, "cloth twice dyed in the pink", "Cloth", null, T(0.76, 0.24, 0.46)).Grained(GrainPaint.Cloth),
        L("salt", "glass", "salt", Md, "glass of glasswort ash", "Shell", null, T(0.6, 0.86, 0.94)),
        L("salt", "brinepale", "salt", Md, "new brine", "Shell", null, T(0.98, 0.8, 0.86)),
        L("salt", "brinerose", "salt", Md, "rose brine", "Shell", null, T(0.97, 0.64, 0.75)),
        L("salt", "brinepink", "salt", Md, "pink brine", "Shell", null, T(0.95, 0.5, 0.65)),
        L("salt", "brinedeep", "salt", Md, "old brine", "Shell", null, T(0.9, 0.36, 0.54)),
        L("salt", "sweetwater", "salt", Md, "sweet water over blue tile", "Shell", null, T(0.16, 0.5, 0.95)),

        L("bone", "rib", "whalefall", St, "rib arches", "Shell", null, T(0.9032258, 0.9318182, 0.925)).DrawnAs(KitMesh.Bone.Rib).Fine(AgedTint.Times(0.97f, 0.84f, 0.6f)).Grained(GrainPaint.Bone),
        L("bone", "vertebra", "whalefall", St, "vertebra boulders", "Stone", null, T(2.1052632, 2.108108, 2)).DrawnAs(KitMesh.Bone.Vertebra).Fine(AgedTint.Times(0.97f, 0.84f, 0.6f)).Grained(GrainPaint.Bone),
        L("bone", "bonesand", "whalefall", St, "bone sand", "Earth", null, T(1.4666666, 1.72, 2.1666665)).Wets(WetStuff.Sand).Grained(TownStuffPaint.Trodden),
        L("bone", "shingle", "whalefall", St, "grey shingle", "Stone", null, T(1.5789475, 1.5675675, 1.5428572)).Grained(GrainPaint.Stone),
        L("bone", "baleen", "whalefall", Gd, "baleen", "Mat", null, T(0.23333333, 0.26, 0.36363634)).Worn(AgedTint.To(0.34f, 0.32f, 0.3f)).Fine(AgedTint.To(0.05f, 0.05f, 0.06f)).Grained(GrainPaint.Bone),
        L("bone", "kelp", "whalefall", Pl, "kelp forest", "Thatch", null, T(0.4864865, 0.516129, 0.4444444)).Fine(AgedTint.Times(0.8f, 0.85f, 0.7f)).Grained(GrainPaint.Straw),
        L("bone", "rye", "whalefall", Pl, "beach rye", "Mat", null, T(1.21666665, 1.34, 1.3636363)).Fine(AgedTint.To(0.5f, 0.27f, 0.15f)).Grained(GrainPaint.Straw),
        L("bone", "fish", "whalefall", Md, "split drying fish", "Shell", null, T(0.7956989, 0.86363636, 0.95)),
        L("bone", "soot", "whalefall", Md, "soot", "Earth", null, T(0.08333333, 0.1, 0.13888889)),

        L("giant", "scale", "giant", Gd, "giant's scale", "Shell", null, T(0.6236559, 0.7159091, 0.7625)),
        L("giant", "pearl", "giant", Gd, "barnacle pearl", "Shell", null, T(0.97849464, 1.0113636, 1.0625)),
        L("giant", "weed", "giant", Pl, "weed meadow", "Mat", null, T(0.56666665, 0.86, 0.8181818)),
        L("giant", "thicket", "giant", Pl, "back thicket", "Pole", null, T(0.7636363, 0.81818186, 0.8125)).Grained(GrainPaint.Bark),
        L("giant", "barnacle", "giant", St, "barnacle shore", "Stone", null, T(1.5789475, 1.5675675, 1.4857143)).Grained(GrainPaint.Stone),

        L("stilt", "mangrove", "mangrove", Pl, "red mangrove", "Log", null, T(1.2380952, 0.8787878, 0.83333336)).Grained(GrainPaint.Timber),
        L("stilt", "blackwood", "mangrove", Pl, "black mangrove", "WornPlank", null, T(0.5178571, 0.46938775, 0.475)).Grained(GrainPaint.Timber),
        L("stilt", "nipa", "mangrove", Pl, "nipa palm", "Thatch", null, T(0.8243243, 0.8548387, 0.9166667)).Grained(GrainPaint.Straw),
        L("stilt", "greynipa", "mangrove", Md, "weathered nipa thatch", "Thatch", null, T(0.63513514, 0.67741933, 0.8611111)).Grained(GrainPaint.Straw),
        L("stilt", "oldnipa", "mangrove", Md, "old nipa thatch", "Thatch", null, T(0.51351351, 0.54032258, 0.69444444)).Grained(GrainPaint.Straw),
        L("stilt", "greypole", "mangrove", Md, "weathered mangrove poles", "Log", null, T(0.95238099, 1, 1.12500006)).Grained(GrainPaint.Timber),
        L("stilt", "leaf", "mangrove", Md, "garden leaf", "Cloth", null, T(0.22580644, 0.41379312, 0.18918918)).Wets(WetStuff.Leaf),
        L("stilt", "youngleaf", "mangrove", Md, "young garden leaf", "Cloth", null, T(0.4516129, 0.6551724, 0.33783785)).Wets(WetStuff.Leaf),
        L("stilt", "mud", "mangrove", St, "grey mud", "Earth", null, T(0.66666665, 0.76, 0.8888888)).Grained(GrainPaint.Plaster),
        L("stilt", "shell", "mangrove", St, "shell banks", "Shell", null, T(0.8817204, 0.8863636, 0.875)),
        L("stilt", "tannin", "mangrove", Gd, "tannin bark", "Cloth", null, T(0.48387095, 0.27586206, 0.18918919)).Grained(GrainPaint.Cloth),
        L("stilt", "wax", "mangrove", Gd, "honey", "Resin", null, T(1.1153847, 1.4444444, 3.125)),

        L("cap", "capflesh", "fungus", Pl, "giant cap", "Earth", null, T(1.3333333, 1.4, 1.611111)).Wets(WetStuff.CapFlesh).Grained(GrainPaint.Fungus),
        L("cap", "capskin", "fungus", Md, "giant cap skin", "Earth", null, T(0.733333, 0.55, 0.569444)).Wets(WetStuff.CapFlesh).Grained(GrainPaint.Fungus).With("capflesh").RoundFromAfar(),
        L("cap", "youngskin", "fungus", Md, "young cap skin", "Earth", null, T(0.633333, 0.46, 0.472222)).Wets(WetStuff.CapFlesh).Grained(GrainPaint.Fungus).With("capflesh").RoundFromAfar(),
        L("cap", "oldskin", "fungus", Md, "old cap skin", "Earth", null, T(0.816667, 0.65, 0.694444)).Wets(WetStuff.CapFlesh).Grained(GrainPaint.Fungus).With("capflesh").RoundFromAfar(),
        L("cap", "shelf", "fungus", Pl, "shelf fungus", "FreshPlank", null, T(1.26, 1.0714286, 0.84375005)).Wets(WetStuff.CapFlesh),
        L("cap", "puffball", "fungus", Pl, "puffball", "Cloth", null, T(0.9139785, 0.908046, 0.9054054)).Wets(WetStuff.CapFlesh),
        L("cap", "glowmoss", "fungus", Pl, "glow moss", "Mat", null, T(0.9333333, 1.72, 1.8484848)).Wets(WetStuff.Leaf),
        L("cap", "tuff", "fungus", St, "soft tuff", "Stone", null, T(1.631579, 1.5135135, 1.4285715)),
        L("cap", "lilac", "fungus", St, "lilac sand", "Earth", null, T(1.2, 1.28, 2)).Wets(WetStuff.Sand),
        L("cap", "dye", "fungus", Gd, "dye", "Cloth", null, T(0.50537634, 0.28735632, 0.7162162)),
        L("cap", "lantern", "fungus", Gd, "lantern cap", "Shell", null, T(1, 0.80681816, 0.4625)),

        L("rookery", "guano", "birdmount", St, "guano-white rock", "Stone", null, T(2.368421, 2.3783783, 2.2857144)).Grained(GrainPaint.Chalk),
        L("rookery", "basalt", "birdmount", St, "basalt boulders", "Stone", null, T(0.7894737, 0.8108108, 0.9142857)).Grained(GrainPaint.Stone),
        L("rookery", "burrow", "birdmount", St, "burrow earth", "Earth", null, T(0.9, 1, 1.1111111)).Grained(GrainPaint.Plaster),
        L("rookery", "tussock", "birdmount", Pl, "tussock grass", "Thatch", null, T(0.9054054, 0.983871, 1.08333325)).Grained(GrainPaint.Straw),
        L("rookery", "scrub", "birdmount", Pl, "low scrub", "Pole", null, T(0.7454545, 0.8409091, 0.84375005)).Grained(GrainPaint.Timber),
        L("rookery", "feather", "birdmount", Gd, "feathers", "Cloth", null, T(1.02150536, 1.091954, 1.25675675)).Grained(GrainPaint.Cloth),
        L("rookery", "egg", "birdmount", Gd, "seabird egg", "Shell", null, T(0.8817204, 0.9545454, 0.925)),
    };

    static readonly Dictionary<string, CityLook> byId = Index();

    static Dictionary<string, CityLook> Index()
    {
        var d = new Dictionary<string, CityLook>();
        foreach (var l in All) d[l.id] = l;
        return d;
    }

    public static CityLook Of(string id) => byId.TryGetValue(id, out var l) ? l : null;

    public static string In(string biome, string name) => System.Array.Find(All, l => l.biome == biome && l.Name == name)?.id ?? throw new System.ArgumentException($"the {biome} has no look {name}");

    public static IEnumerable<string> Coloured => shared.Keys;

    public static bool IsShared(string id) => System.Array.IndexOf(Shared, id) >= 0;

    public static bool Known(string id) => IsShared(id) || byId.ContainsKey(id);

    public static List<CityLook> For(string city) => new List<CityLook>(System.Array.FindAll(All, l => l.city == city));
}
