using UnityEngine;

// The colours of what grows, lies and stands on the ordinary islands (#202), a swatch each as it is seen in fair light, by the kind of island it is on; read in linear light by the shapes (IslandPlantShapes); and the ground's own patches, last, as an inspector shows them (IslandGroundCovers).
public static partial class IslandPlantPalette
{
    static Color C(int rgb)
    {
        var c = new Color((rgb >> 16 & 255) / 255f, (rgb >> 8 & 255) / 255f, (rgb & 255) / 255f).linear;
        c.a = 0f;
        return c;
    }

    public static readonly Color
        OakBark = C(0x8C7658), OakBarkTop = C(0xA8916C), OakDeep = C(0x48692A), OakLit = C(0xA9C250),
        OakCore = C(0x3A5722), ThornBark = C(0x5C4F44), ThornDeep = C(0x466A36), ThornLit = C(0x9CBC5A),
        May = C(0xF1EDE4), MayShade = C(0xD5D6C4), GorseDeep = C(0x2C4322), GorseLit = C(0x61803A),
        GorseGold = C(0xF2C21E), GorseOrange = C(0xD9930F), FernStem = C(0x7C7238), FernDeep = C(0x3F6A24),
        FernLit = C(0x8DB04A), FernRust = C(0xA8753A), HayLow = C(0x7E8A3E), HayMid = C(0xB3AE5C),
        HaySeed = C(0xD9C684), HayRed = C(0xB98F62), BellDeep = C(0x5560CC), BellLit = C(0x96A0F4),
        BellLeaf = C(0x47702F), BellLeafLit = C(0x6F9A45), GloveDeep = C(0x9C2F76), GloveLit = C(0xDF7DB8),
        GloveLeaf = C(0x5F8A48), VaneStem = C(0x8C6A4C), VaneFoot = C(0x4F7A52), VanePale = C(0xFBF5B4),
        VaneMid = C(0xBCE070), VaneComb = C(0xC8402E), VaneCombTip = C(0xF08A4A), HillEarth = C(0x6E6A3C),
        HillTurf = C(0x7FA04A), Thyme = C(0xA46FB8), ThymeLit = C(0xC79AD6), MarramLow = C(0x7F9160),
        MarramTip = C(0xC9CB96), MarramDead = C(0xCDB98A), Kale = C(0x7FA39A), KaleLit = C(0xB8CFC2),
        KaleRib = C(0xA78BA6), KaleBloom = C(0xF3F1E6), DeadWood = C(0x8D8470), DeadWoodDark = C(0x5A5040),
        Moss = C(0x6F8E35), MossLit = C(0x9DB84E), SarsenLow = C(0x77756B), SarsenHigh = C(0xB5B2A4),
        LichenGold = C(0xC79A3C), LichenPale = C(0xB9C29E), FlintBlack = C(0x3C3B42), FlintGrey = C(0x6C6A70),
        FlintRind = C(0xDCD8CA), MeadowGrassTouchA = C(0x6F8A42), MeadowGrassTouchB = C(0x5E8038), MeadowGrassTouchC = C(0x2A1416),
        MeadowGrassTouchD = C(0xD8321E), MeadowGrassTouchE = C(0xEE5A32), MeadowGrassTouchF = C(0xEDB72A), MeadowGrassTouchG = C(0xF6F4EA),
        MeadowGrassTouchH = C(0xEFEDE4), BoughTouchA = C(0xC9B083), BoughTouchB = C(0xA98F62);

    public static readonly Color
        AcaciaBark = C(0x6A4C38), AcaciaBarkTop = C(0x8C6A4C), AcaciaDeep = C(0x738A3A), AcaciaLit = C(0xC6CE66),
        AcaciaCore = C(0x667C36), JarFoot = C(0x8A4A34), JarSide = C(0xC4785A), JarRib = C(0x9C5440),
        JarNeck = C(0xD9A084), JarLeaf = C(0x5F9468), JarLeafLit = C(0xA9D48C), JarBloom = C(0xFFF3D8),
        TwigDark = C(0x6E5644), TwigPale = C(0xA98F74), ThornLeaf = C(0x7F8E44), ThornLeafLit = C(0xB3B866),
        SpurgeDeep = C(0x3F6B50), SpurgeLit = C(0x86B27C), SpurgeTip = C(0xD9584A), AloeDeep = C(0x4C7A66),
        AloeLit = C(0x9CC3A0), AloeRust = C(0xC8785A), PokerLow = C(0xF0A43A), PokerTop = C(0xDE3E24),
        StrawLow = C(0x94783C), StrawMid = C(0xD3AE58), StrawTip = C(0xF2DC98), MatLeaf = C(0x7FA06A),
        MatLeafRed = C(0xA85A4C), FlowerPink = C(0xF0529A), FlowerOrange = C(0xF98A2C), FlowerCream = C(0xFFF0C4),
        RedLow = C(0x7E3E28), RedHigh = C(0xD08A5C), QuartzPale = C(0xEADFCF), JarTreeTouchA = C(0xF0B030),
        DeadThornLow = C(0x8B7E70), DeadThornHigh = C(0xCFC4B2);

    public static readonly Color
        TussockRoot = C(0x7C6844), TussockLow = C(0x6C9A42), TussockLit = C(0xC0D866), TussockDry = C(0xD8C47C),
        MallowStem = C(0x8E7656), MallowDeep = C(0x5C8440), MallowLit = C(0xB0CC72), MallowPink = C(0xF29ACB),
        MallowEye = C(0xC04A92), CradleRib = C(0xB08A5A), CradleTip = C(0xE6D09A), CradleWeave = C(0x8A9A56),
        EggPale = C(0xF3EFE2), EggBlue = C(0xBFD8D6), CradleDown = C(0xFFFDF4), ThriftLeaf = C(0x5F8A44),
        ThriftLeafLit = C(0x7FA05A), ThriftPink = C(0xF08CB4), ThriftPale = C(0xFBC4D6), CradleTouchA = C(0xF2B45A),
        ScurvyGrassLeaf = C(0x3F7A3C), ScurvyGrassLit = C(0x86B858), ScurvyGrassWhite = C(0xFBFBF2), ScurvyGrassTouchA = C(0xF4E48C),
        BurrowDark = C(0x1A120C), BurrowEarth = C(0x7A5A3E), BurrowPale = C(0xA98462), BurrowTurf = C(0x7E9A48),
        WhiteStonesLow = C(0x6E6A62), WhiteStonesHigh = C(0xA9A498), WhiteStonesWhite = C(0xF6F4EA);

    public static readonly Color
        PineBarkLow = C(0x6E4E3E), PineBarkTop = C(0xD08450), PineDeep = C(0x2F5A40), PineLit = C(0x7FA85E),
        PineCore = C(0x2C523A), BirchBark = C(0xF0ECE2), BirchScar = C(0x4A443E), BirchTwig = C(0x7A5A4A),
        BirchDeep = C(0x7E9A34), BirchLit = C(0xDCDC5E), HeatherStem = C(0x5E5A36), HeatherDeep = C(0x8C4A8E),
        HeatherLit = C(0xD68CC8), LampStem = C(0x4E7A56), LampLeaf = C(0x5E9468), LampRim = C(0xFFF4B8),
        LampBell = C(0xE8F6E0), LampThroat = C(0xFFD25A), RedPineTouchA = C(0x8C7A6A), HeatherTouchA = C(0x9AA452),
        BilberryDeep = C(0x4C7A3A), BilberryLit = C(0x9CC45C), BilberryRed = C(0xC8604A), BilberryBerry = C(0x3A3E82),
        CottonGrassLow = C(0x7A8A44), CottonGrassWhite = C(0xFFFEF8), CottonGrassTouchA = C(0xB07A44), MossCushionDeep = C(0x4A6E26),
        MossCushionLit = C(0xB4D44C), MossCushionTouchA = C(0xC07038), MossLogBark = C(0x5E4A3C), MossLogMoss = C(0x43562A),
        MossLogMossLit = C(0x86984A), MossLogTouchA = C(0xD8A868), MossLogTouchB = C(0xA87848), MossLogTouchC = C(0xD9C29A),
        MossLogTouchD = C(0xA8683E), GreyStonesLow = C(0x5C5E5E), GreyStonesHigh = C(0xA2A6A2), GreyStonesMoss = C(0x7E9A3C),
        GreyStonesTouchA = C(0xD8CFA0), GreyStonesTouchB = C(0xC8C29A);

    public static readonly Color
        MeadowGold = new Color(0.62f, 0.62f, 0.28f), WoodFloor = new Color(0.30f, 0.30f, 0.15f), CloseTurf = new Color(0.46f, 0.63f, 0.27f),
        ThinChalk = new Color(0.72f, 0.72f, 0.44f), GoldGrass = new Color(0.90f, 0.74f, 0.36f), CrackedEarth = new Color(0.80f, 0.42f, 0.24f),
        PalePan = new Color(0.93f, 0.70f, 0.47f), DarkEarth = new Color(0.45f, 0.24f, 0.15f), FedGreen = new Color(0.40f, 0.60f, 0.28f),
        BurrowGround = new Color(0.56f, 0.42f, 0.30f), Splashed = new Color(0.93f, 0.92f, 0.86f), SaltTurf = new Color(0.66f, 0.68f, 0.40f),
        NeedleFloor = new Color(0.52f, 0.36f, 0.22f), DeepMoss = new Color(0.36f, 0.50f, 0.20f), HeatherGround = new Color(0.44f, 0.40f, 0.30f),
        FellGrass = new Color(0.60f, 0.60f, 0.34f), RedTrack = new Color(0.74f, 0.46f, 0.29f);

    public static readonly Color
        FanTrunk = C(0x8A7458), FanStalk = C(0xB8B060), FanLeaf = C(0x3F7A34), FanLeafLit = C(0xA4C850),
        HibiscusWood = C(0x7A6248), HibiscusDeep = C(0x2F6430), HibiscusLit = C(0x86B848), HibiscusRed = C(0xE8382E),
        HibiscusGold = C(0xF7B832), HibiscusEye = C(0x8A1A34), TaroStalk = C(0x8A9A54), TaroRib = C(0xC8D88C),
        TaroDeep = C(0x3A7238), TaroLit = C(0x8EC45A), LilyDeep = C(0x3E7A3A), LilyLit = C(0x9CC860),
        LilyWhite = C(0xFFFFF6), HuskDark = C(0x5E4630), HuskPale = C(0xB08A5C), HuskGreen = C(0x8EA048),
        CupStalk = C(0xA86A7A), CupDeep = C(0x2E6A58), CupLeaf = C(0x4E9A70), CupLeafLit = C(0xA8DC8C),
        CupRim = C(0xF0A8B8), CupWater = C(0x9AD8F0), GiantBarkLow = C(0x6E6250), GiantBark = C(0xA09078), TornBark = C(0xA8845C), RubbedBark = C(0x8C7A66),
        GiantMoss = C(0x7A9440), GiantDeep = C(0x2C5C2C), GiantLit = C(0x8CB844), GiantVine = C(0x6A7A3A),
        GiantVineLit = C(0xA8CC54), FernTrunk = C(0x5A4232), OrchidViolet = C(0xB45AE0), OrchidGold = C(0xFFC23A),
        OrchidThroat = C(0xFFF2F8), HarpWood = C(0x7E6A5C), HarpLeaf = C(0x3C6E5A), HarpLeafLit = C(0x84BC94),
        HarpThread = C(0xDCE8EC), HarpDrop = C(0xFFFFFF), StiltBark = C(0x8A6A56), StiltRoot = C(0xB8906C),
        StiltDeep = C(0x2E5A34), StiltLit = C(0x8CAE4A), NipaRib = C(0xB8A45C), NipaDeep = C(0x3E6E34),
        NipaLit = C(0xA4C054), TideStalk = C(0x5E8A6A), TideLeaf = C(0x3A7A64), TideLeafLit = C(0x8CD0A4),
        TidePetal = C(0xFFD8EC), TidePetalTwo = C(0xF6A8D0), TideThroat = C(0xFFD84A), ColumnLow = C(0x34363C),
        ColumnHigh = C(0x5C606A), ColumnTop = C(0x7A7E86), CinderLow = C(0x1E1A1C), CinderHigh = C(0x4A4042),
        CinderRust = C(0x7A3A2A), FireStem = C(0x5A7A3C), FireLeafLit = C(0x9CB454), FireThroat = C(0xFFE05A),
        FirePetal = C(0xF0361E), FirePetalTwo = C(0xFA7A1E);

    public static readonly Color
        GroveFloor = new Color(0.46f, 0.5f, 0.22f), LitterGold = new Color(0.66f, 0.52f, 0.3f), SunGrass = new Color(0.5f, 0.66f, 0.24f),
        LeafMould = new Color(0.34f, 0.26f, 0.16f), JungleMoss = new Color(0.28f, 0.46f, 0.16f), WetMud = new Color(0.38f, 0.32f, 0.24f),
        AlgaeMud = new Color(0.42f, 0.44f, 0.22f), PaleSilt = new Color(0.6f, 0.54f, 0.42f), BasaltGround = new Color(0.36f, 0.37f, 0.4f),
        CrackTurf = new Color(0.46f, 0.6f, 0.3f), BlackCinder = new Color(0.24f, 0.21f, 0.21f), RustCinder = new Color(0.5f, 0.28f, 0.2f),
        AshPale = new Color(0.62f, 0.59f, 0.55f), FernGround = new Color(0.3f, 0.44f, 0.2f), MoorHeather = new Color(0.48f, 0.36f, 0.42f),
        PeatDark = new Color(0.3f, 0.24f, 0.17f), MoorGrass = new Color(0.58f, 0.58f, 0.34f);

    public static readonly Color PalmPale = new(0.27f, 0.205f, 0.13f, 0f), PalmScar = new(0.155f, 0.112f, 0.068f, 0f), CocoGreen = new(0.17f, 0.23f, 0.035f, 0f), CocoBrown = new(0.3f, 0.14f, 0.035f, 0f);

    public static readonly Color SpruceDeep = new(0.027f, 0.058f, 0.042f), SpruceLit = new(0.092f, 0.172f, 0.112f), SpruceFresh = new(0.135f, 0.22f, 0.12f), SpruceTwig = new(0.036f, 0.028f, 0.017f),
        TallPineDeep = new(0.024f, 0.05f, 0.026f), TallPineLit = new(0.085f, 0.14f, 0.066f), TallLeafDeep = new(0.02f, 0.045f, 0.014f), TallLeafLit = new(0.075f, 0.14f, 0.036f), TallLeafFresh = new(0.13f, 0.2f, 0.05f), TallTwig = new(0.05f, 0.042f, 0.032f),
        AspenDeep = new(0.07f, 0.13f, 0.025f), AspenLit = new(0.18f, 0.28f, 0.055f), AspenFresh = new(0.28f, 0.36f, 0.08f), UnderwoodDeep = new(0.025f, 0.055f, 0.016f), UnderwoodLit = new(0.09f, 0.17f, 0.045f),
        TallBarkLow = new(0.03f, 0.029f, 0.025f), TallBarkTop = new(0.175f, 0.17f, 0.15f), FirBarkLow = new(0.03f, 0.019f, 0.014f), FirBarkTop = new(0.2f, 0.125f, 0.088f), PaleBark = new(0.5f, 0.5f, 0.44f), PaleBarkScar = new(0.05f, 0.05f, 0.044f), TrunkMoss = new(0.07f, 0.12f, 0.03f);
}
