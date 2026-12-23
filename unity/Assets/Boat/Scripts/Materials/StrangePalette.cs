using UnityEngine;

// The colours of what grows, lies and stands on the strange islands (#202), on every beach and on the steep banks, a swatch each as it is seen in fair light; read in linear light by the shapes (IslandPlantShapes); and the strange kinds' ground patches, last, as an inspector shows them (IslandGroundCoversStrange).
public static class StrangePalette
{
    static Color C(int rgb)
    {
        var c = new Color((rgb >> 16 & 255) / 255f, (rgb >> 8 & 255) / 255f, (rgb & 255) / 255f).linear;
        c.a = 0f;
        return c;
    }

    public static readonly Color
        SaltShade = C(0xC9BCC6), SaltWhite = C(0xFBF8F4), SaltPink = C(0xEFC4C6), SaltCrest = C(0xFFFFFF), SaltDead = C(0x8E7C70), SaltDeadTop = C(0xB9A89A),
        WortRed = C(0xC2263E), WortPink = C(0xF0647A), WortGreen = C(0x8FA048), BushGrey = C(0x7E8E76), BushPale = C(0xC4CDB4), BushCore = C(0x66735E),
        DateBark = C(0x8A6C4C), DateDeep = C(0x4E7A44), DateLit = C(0xA9C070), DateFruit = C(0xE08A2A), GypsumLow = C(0xB9B2BE), GypsumHigh = C(0xFFF6EA), RoseSand = C(0xD8A98C), RosePale = C(0xF6DCC4);

    public static readonly Color
        IceDeep = C(0x4E94BE), IceMid = C(0x8FC8E0), IcePale = C(0xE6F6FC), SnowShade = C(0xC4D4E4), SnowWhite = C(0xFCFDFF), RockDark = C(0x3C3E46), RockPale = C(0x7A7E88),
        WillowRed = C(0xB8402E), WillowGold = C(0xE0A03A), WillowStem = C(0x6A4A3A), FoamPale = C(0xD8DCB4), FoamDeep = C(0x9CA878);

    public static readonly Color
        CrustSand = C(0xA8947A), CrustPale = C(0xD9CDB4), GlassGreen = C(0x6FBFA8), GlassPale = C(0xD6FBEF), GlassEdge = C(0x3E8C7A), SlabTop = C(0xA9BFA8), SlabSide = C(0x4F8A74),
        ObsidianLow = C(0x121216), ObsidianHigh = C(0x4A4C58), CactusDeep = C(0x2C5A54), CactusLit = C(0x6E9E88), CactusBud = C(0xF3E2C2), CactusRose = C(0xD88AA8), Scorch = C(0x2A2624);

    public static readonly Color
        RingRed = C(0xE0301E), RingOrange = C(0xF57A1C), RingGold = C(0xFBC92C), RingWhite = C(0xFBF6E8), RingViolet = C(0x7A56D8), RingLeaf = C(0x7C8A5C), RingEye = C(0x5A2A1A),
        WeedSpire = C(0xD9409C), WeedSpirePale = C(0xF59ACB), WeedLeaf = C(0x7E9450), VentGrey = C(0x8C8478), VentSulphur = C(0xFAC81E), VentPale = C(0xFFEC9A), VentDark = C(0x1C1614),
        OhiaBark = C(0x8E8074), OhiaDeep = C(0x4E6A3C), OhiaLit = C(0x9CB468), OhiaRed = C(0xE8321E), PoolRim = C(0xF6EAD0), PoolSide = C(0xD9B68A), PoolRust = C(0xC98A4E), PoolWater = C(0x4FC8CC), PoolDeep = C(0x1E92A8);

    public static readonly Color
        ShellLow = C(0x8E8678), ShellPale = C(0xE4DDCB), ShellViolet = C(0xA48C98), LidGrey = C(0x5C5A5E), HairDeep = C(0x2F4028), HairMid = C(0x5E7038), HairTip = C(0xA89A4A), HideDark = C(0x4C5254), HidePale = C(0x8E9894),
        HideRim = C(0xC4CCC0), HideFold = C(0x646C6C), HideWarm = C(0x9A7E78), PoreDark = C(0x141012), LidLash = C(0x221E20), ThicketWood = C(0x5A4A3A), ThicketDeep = C(0x3E4E2C), ThicketLit = C(0x8A9850);

    public static readonly Color
        BoneLow = C(0xA8977A), BoneMid = C(0xDCD0B4), BoneHigh = C(0xF8F2E0), BoneHole = C(0x3A322A), KelpDark = C(0x3A2C16), KelpBrown = C(0x7A5A22), KelpGold = C(0xC89A34), KelpFloat = C(0xE8B848),
        CrustOrange = C(0xE88A24), CrustGold = C(0xF4C04A), CrustRed = C(0xC0301E), CrustRedPale = C(0xE8684A);

    public static readonly Color
        CapStalk = C(0xEDE0C6), CapStalkLow = C(0xB49C7E), CapGill = C(0xF2D6B0), CapGillDark = C(0xB07C5C), CapRust = C(0xB8402C), CapRustPale = C(0xE88A5C), CapOchre = C(0xD09A3C), CapOchrePale = C(0xF4D88C), CapViolet = C(0x7E4C94), CapVioletPale = C(0xD8B4DC),
        CapWart = C(0xFFF6E0), SafeCap = C(0x8A5C38), SafeCapPale = C(0xC89A64), SafeFlesh = C(0xFFF4DC), SafeTrail = C(0xE4EEF0), FairCap = C(0x5A48C8), FairCapPale = C(0xE05AC0), FairFrill = C(0xFFF0F8), PuffLow = C(0xB89C7A), PuffHigh = C(0xFBF0DC), PuffStar = C(0x6A4C34),
        ShelfOrange = C(0xE0782A), ShelfPale = C(0xFAD48C), GlowDeep = C(0x2E9C7C), GlowLit = C(0x9CF8C8), GlowTip = C(0xE4FFE8), LanternBark = C(0x4A4644), LanternBarkTop = C(0x6E6A60), LanternDeep = C(0x1E5A54), LanternLit = C(0x5EA88C), LanternCore = C(0x1C4A48), LanternCord = C(0x7AA890), LanternGlow = C(0xF2FFC8), LanternRim = C(0xA8F0B0);

    public static readonly Color
        CulmGreen = C(0x5E8E34), CulmLit = C(0xB4CC54), CulmNode = C(0xE4E4A8), CulmGrey = C(0xA89C80), CulmPale = C(0xE6DCB8), CulmHole = C(0x241C14), SprayDeep = C(0x4E8430), SprayLit = C(0xC4DC5C), BananaStalk = C(0x9AA048), BananaDeep = C(0x3E8430), BananaLit = C(0xB4DC54), BananaFruit = C(0xF4D03C), BananaBud = C(0x9C2C4C),
        GingerStem = C(0x6E9440), GingerRed = C(0xE4342C), GingerPink = C(0xF88C7C), LitterStraw = C(0xD8C080), LitterBrown = C(0xA07C4A), TeaDeep = C(0x33602C), TeaLit = C(0x7EA446), TeaTip = C(0xDCEC84), TeaBloom = C(0xFFFBEC), LimeLow = C(0x7C7E78), LimeHigh = C(0xD8D8CC), LimeMoss = C(0x6E8E44);

    public static readonly Color
        IronBark = C(0x4A3430), IronBarkTop = C(0x7A4A38), IronLeafDeep = C(0x8E3A1C), IronLeafLit = C(0xE8923C), IronCore = C(0x7A3420), BeardDark = C(0x1E1A1E), BeardTip = C(0x8A8088), ScrubTwig = C(0x6A3C2C), ScrubDeep = C(0x9A4E24), ScrubLit = C(0xE0A050),
        BandRed = C(0xA8402A), BandBlack = C(0x2C2226), BandPale = C(0xC87850), LodeLow = C(0x1C1A20), LodeHigh = C(0x5A5862), NailRust = C(0xC0683C), NailBright = C(0xF0E4D4);

    public static readonly Color
        ReefShade = C(0xB8A48C), ReefWhite = C(0xFBF4E6), ReefPink = C(0xF4A8A0), ReefRose = C(0xE4607C), BrainGold = C(0xD8B064), BrainGroove = C(0x8C6A40), BrainGreen = C(0xA8B070), FanViolet = C(0x7C3E90), FanVioletLit = C(0xC878C8), FanOchre = C(0xD08428), FanOchreLit = C(0xF4C060), FanRed = C(0xB02C34), FanRedLit = C(0xEC6C54),
        ClamOut = C(0xC8BCA4), ClamIn = C(0xFFFBF4), ClamLipA = C(0x2E6AC8), ClamLipB = C(0x38C8B4), ClamWater = C(0x8ED8EC);

    public static readonly Color
        GemPaleLow = C(0xB8A4C8), GemPaleHigh = C(0xFBF0FF), GemMidLow = C(0x7A4CB4), GemMidHigh = C(0xDCB0FA), GemDeepLow = C(0x34126A), GemDeepHigh = C(0xA45CF0), EggOut = C(0x6A6668), EggPale = C(0x9A969A), EggRind = C(0xE4DCE8), EggBand = C(0x5C4A7C), LilacLow = C(0x6E5C84), LilacMid = C(0xB49AD0), LilacTip = C(0xE8D4F4);

    public static readonly Color
        StrandWood = C(0x9C9080), StrandWoodPale = C(0xD4CABA), StrandShell = C(0xF6EEDC), StrandPink = C(0xF0A894), StrandGold = C(0xE0B070), StrandGrey = C(0x7C7E80), StrandGreyPale = C(0xB8BAB8), StrandDark = C(0x2E3036), StrandDarkPale = C(0x5E626C),
        PebbleGreen = C(0x38A888), PebbleBlue = C(0x4C98D8), PebbleWhite = C(0xE0F6F0), PebbleAmber = C(0xD88C2C), PumiceLow = C(0x7E766E), PumiceHigh = C(0xD4CCC0), ClinkerLow = C(0x241C1C), ClinkerHigh = C(0x7A4238), NutBrown = C(0x6A4628), NutPale = C(0xB08A54), LeafScrap = C(0x9C8240),
        BankTurf = C(0x5C7E38), BankTurfLit = C(0x9CB458), BankStone = C(0x5E5A54), BankStoneHigh = C(0x9A948A), BankDry = C(0x9A7E68), BankDryHigh = C(0xD8BEA0), RootDark = C(0x4A3626), RootPale = C(0x9A7A58), BankMossDeep = C(0x38552A), BankMossLit = C(0x80A046), BankWet = C(0x2A3634), BankWater = C(0xC8E6F0), BankFern = C(0x7CB044);

    public static readonly Color
        HearthStone = C(0x6A645E), HearthStoneHigh = C(0xA8A098), HearthAsh = C(0xB8B2AA), HearthChar = C(0x1E1A18), SeatTop = C(0xB49A78), SeatEnd = C(0xE0C49A);

    static readonly Color[] scratched =
    {
        C(0xC8BEB0), C(0xBCA47E), C(0xAC8850), C(0x7C7264), C(0x34343A), C(0x16181C), C(0x9A849C), C(0x7E3424),
    };

    public static Color Scratched(int tone) => scratched[tone & 7];

    public static readonly Color
        PinkCrust = new Color(0.94f, 0.79f, 0.79f), BrineShine = new Color(0.83f, 0.78f, 0.84f), WortGround = new Color(0.74f, 0.42f, 0.44f), HardSalt = new Color(0.98f, 0.97f, 0.95f),
        BlownSnow = new Color(0.97f, 0.98f, 1f), BlueIce = new Color(0.55f, 0.77f, 0.9f), LichenFell = new Color(0.72f, 0.72f, 0.56f), BareFrost = new Color(0.5f, 0.5f, 0.53f),
        PaleDune = new Color(0.72f, 0.82f, 0.74f), FusedTan = new Color(0.74f, 0.66f, 0.5f), BlackDrift = new Color(0.2f, 0.22f, 0.24f), GreenGlass = new Color(0.4f, 0.64f, 0.58f),
        HotAsh = new Color(0.46f, 0.3f, 0.24f), SulphurAsh = new Color(0.9f, 0.72f, 0.34f), CoolAsh = new Color(0.6f, 0.58f, 0.57f), GreenAsh = new Color(0.46f, 0.52f, 0.34f),
        WeedHide = new Color(0.34f, 0.42f, 0.24f), PaleHide = new Color(0.62f, 0.64f, 0.6f), WarmHide = new Color(0.56f, 0.48f, 0.46f), DarkHide = new Color(0.32f, 0.35f, 0.35f),
        WrackGround = new Color(0.46f, 0.38f, 0.23f), BoneDust = new Color(0.88f, 0.84f, 0.74f), RyeGround = new Color(0.62f, 0.62f, 0.38f), CrustGround = new Color(0.86f, 0.6f, 0.28f),
        SporeFloor = new Color(0.46f, 0.3f, 0.24f), SporeMoss = new Color(0.5f, 0.52f, 0.28f), SporeCream = new Color(0.8f, 0.72f, 0.6f), GlowFloor = new Color(0.3f, 0.62f, 0.5f),
        TealMoss = new Color(0.2f, 0.46f, 0.38f), DarkMould = new Color(0.2f, 0.24f, 0.2f), PaleMoss = new Color(0.5f, 0.66f, 0.42f), BambooStraw = new Color(0.74f, 0.64f, 0.4f), BambooMoss = new Color(0.36f, 0.52f, 0.22f), BambooEarth = new Color(0.44f, 0.36f, 0.24f),
        IronDust = new Color(0.68f, 0.32f, 0.2f), IronBlack = new Color(0.26f, 0.2f, 0.2f), IronGold = new Color(0.78f, 0.54f, 0.3f), IronPurple = new Color(0.42f, 0.24f, 0.24f),
        ReefSand = new Color(0.94f, 0.88f, 0.78f), ReefRosy = new Color(0.88f, 0.7f, 0.64f), ReefHeath = new Color(0.6f, 0.64f, 0.42f), ReefGrey = new Color(0.68f, 0.64f, 0.58f),
        LilacDust = new Color(0.72f, 0.62f, 0.8f), EggGrey = new Color(0.5f, 0.48f, 0.5f), VioletCrust = new Color(0.46f, 0.32f, 0.62f), FrostPale = new Color(0.84f, 0.8f, 0.88f);
}
