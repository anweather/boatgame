using System;
using System.Collections.Generic;
using UnityEngine;

// The Evening Door (#1625, D64), the island the old song leads to: the same in every world, its ground its island file's (handed in as sums, for this module knows no file), its arch the arch's own data (DoorArch), its sand, stone and what may grow on it the island maker's by one fixed recipe and a biome of its own. The marks are where things are on it: the landing inside the ring, the camp, the village's fire and as much ground again, the glade between them and the water, fresh water, the ship's anchorage, the high place on top of the arch and the way up to it. Home gives them as the new home the search would have found, so the village is laid on it by the same maker (NewVillage) as on any other. Metres round the island's middle, x east and y north; where it stands in the world is EveningDoorPlace's.
public sealed class EveningDoorIsle
{
    public const int RecipeSeed = 1625;
    public const float SeawayNorth = -10f, GateSea = -372f, GateBay = -262f, Peak = 299f, Deep = 40f, GridStep = 4f, Edge = 8f;
    public const float SpringFrom = 14f, StreamHalf = 2.3f, GladeTrees = 0.08f, ClippedFrom = 40f, ClippedTo = 130f, ClippedLeft = 0.24f;

    public static readonly Vector2 Landing = new(222f, 6f), Camp = new(268f, 34f), VillageFire = new(300f, -12f), Growing = new(412f, -12f), Shoreside = new(262f, -34f), WaterDrawn = new(272f, 96f), High = new(-312f, -8f), Anchorage = new(20f, -10f), Pool = new(121.9f, 185.7f);
    public static readonly Vector3 FallLip = new(142.4f, 117.8f, 237.8f), FallFoot = new(121.9f, 7.1f, 185.7f);

    public static readonly Vector2[] WayUp =
    {
        new(268f, 34f), new(270f, 18f), new(269.3f, -126.4f), new(274.8f, -146.9f), new(276.2f, -157.1f), new(292.3f, -182.4f), new(303.5f, -209.6f), new(304.1f, -218.9f), new(299.9f, -230.4f), new(308.3f, -260.6f), new(309f, -269.5f), new(306.3f, -272.5f), new(301.8f, -274.4f), new(284.3f, -273.6f), new(279.9f, -274.6f), new(269.6f, -283.3f),
        new(256.6f, -280.4f), new(251.4f, -281.6f), new(233.6f, -294.8f), new(223.4f, -298.4f), new(214.1f, -303.4f), new(206f, -303.8f), new(194f, -299.7f), new(184.7f, -298.9f), new(179.4f, -300.2f), new(162.1f, -314.5f), new(156.2f, -325.1f), new(153f, -336.5f), new(149.1f, -341.1f), new(143.7f, -344.1f), new(124.2f, -347.8f), new(105.1f, -354.9f),
        new(90.1f, -357.9f), new(17.9f, -358.1f), new(-5.9f, -361.9f), new(-22.4f, -361.5f), new(-31.2f, -357.1f), new(-34.4f, -352.6f), new(-40f, -330f), new(-45.2f, -327.9f), new(-68.3f, -326.4f), new(-107.3f, -311.8f), new(-117.6f, -305.7f), new(-122f, -304.7f), new(-138f, -307.7f), new(-144.2f, -306.8f), new(-158f, -299.9f), new(-176.6f, -297.9f),
        new(-192.3f, -292.1f), new(-228.6f, -238.9f), new(-232.6f, -227.4f), new(-235.9f, -208.6f), new(-239f, -203.4f), new(-256.2f, -188.1f), new(-261.4f, -181.6f), new(-271.4f, -162.1f), new(-278.6f, -152.8f), new(-302.9f, -137.9f), new(-312.3f, -128.6f), new(-313.7f, -123.4f), new(-311.9f, -110f), new(-302.2f, -67.4f), new(-304.7f, -62.4f),
        new(-312.2f, -54f), new(-311.3f, -40.6f), new(-313.9f, -22f), new(-312f, -8f),
    };

    public static readonly Vector2[] Stream =
    {
        new(134.9f, 181.7f), new(145.8f, 175.8f), new(153.7f, 167.8f), new(172.4f, 159.2f), new(183.5f, 148.3f), new(195.8f, 144f), new(211.3f, 133.6f), new(231.7f, 122.9f), new(246.4f, 119.9f), new(257.5f, 115.4f), new(270.8f, 113.1f), new(275.7f, 110f), new(278.5f, 104.3f), new(277.8f, 98.6f), new(273.9f, 88.4f), new(269.6f, 82.3f), new(256.8f, 70.3f), new(239.3f, 63.8f), new(220.4f, 62f), new(196f, 58f),
    };

    public static readonly Biome Biome = new()
    {
        id = "palms", name = "The Evening Door", warmth = 0.75f, wetness = 0.8f, strangeness = 0.05f, canopy = 20f, palmsBelow = 40f,
        beach = Look("pale gold sand", 0.83f, 0.76f, 0.58f), low = Look("palm grove", 0.24f, 0.42f, 0.14f), mid = Look("hanging wood", 0.2f, 0.37f, 0.14f), high = Look("green crest", 0.33f, 0.45f, 0.19f), cliff = Look("tawny stone", 0.62f, 0.54f, 0.43f), lake = Look("clear pool", 0.18f, 0.44f, 0.38f),
        growth = new[] { "strangler fig", "coconut palm", "tree fern", "flax", "orchid", "beach vine" }, roams = new[] { "land crab", "fruit bat" }, fish = new[] { "parrotfish", "reef snapper" }, goods = new[] { "coconut", "flax" },
        oddity = "a ring of cliffs with one way in, an arch a ship sails through",
    };

    public readonly DoorArch arch;
    public readonly IslandShape shape;

    static GroundLook Look(string name, float r, float g, float b) => new(name, new Color(r, g, b, 1f));

    public EveningDoorIsle(Func<float, float, float> height, Func<float, float, float> inland, Func<float, float, bool> wet, DoorArch arch)
    {
        this.arch = arch;
        shape = new IslandShape(Recipe());
        var most = Vector2.one * (EveningDoorPlace.Half - Edge);
        shape.site = new SiteGround(height, -most, most, 0f, Edge, Vector2.zero, 0f) { inland = inland, wet = wet };
        shape.clipped = new WindClipped { from = ClippedFrom, to = ClippedTo, left = ClippedLeft };
        shape.kept = new KeptLand { radius = NewHomeRules.VillageRound, treesLeft = GladeTrees };
        shape.kept.middles.Add(VillageFire);
        shape.kept.middles.Add(Growing);
        shape.kept.middles.Add(Shoreside);
    }

    public static IslandRecipe Recipe()
    {
        var r = IslandRecipe.Of(Biome, RecipeSeed, IslandScale.Large);
        r.form = Landform.Dome;
        r.radius = 500f;
        r.stretch = 1f;
        r.rough = 0f;
        r.peak = Peak;
        r.beaches = 1;
        r.beachBearing = 89f;
        r.beachArc = 110f;
        r.cliffs = 0f;
        r.reef = ReefKind.None;
        r.deep = Deep;
        return r;
    }

    public float Height(Vector2 p) => shape.Height(p);

    public float Surface(Vector2 p) => arch.StoneAt(p, out _, out float top) ? Mathf.Max(top, Height(p)) : Height(p);

    public float RoomOver(Vector2 p) => arch.Room(p);

    public float ToFreshWater(Vector2 p)
    {
        float off = (p - Pool).magnitude - SpringFrom;
        for (int k = 1; k < Stream.Length; k++) off = Mathf.Min(off, HomeWay.Segment(p, Stream[k - 1], Stream[k]) - StreamHalf);
        return off;
    }

    public NewHome Home(int worldSeed)
    {
        var ground = new NewHomeGround { fire = VillageFire, grow = Growing, height = Height(VillageFire), growHeight = Height(Growing), share = NewHomeSearch.GentleAt(shape, VillageFire), growShare = NewHomeSearch.GentleAt(shape, Growing) };
        ground.room = ground.share >= NewHomeRules.GentleShare;
        ground.roomToGrow = ground.growShare >= NewHomeRules.GentleShare;
        return new NewHome
        {
            worldSeed = worldSeed, shape = shape, ground = ground, water = "a stream", waterFrom = ToFreshWater(VillageFire), highest = Peak, km = EveningDoorPlace.Away / 1000f,
            landing = new Landing { bearing = 270f, arc = 0f, shore = Landing },
            anchorage = new Anchorage { at = Anchorage, landing = Landing, depth = -Height(Anchorage), row = (Anchorage - Landing).magnitude },
        };
    }

    public ISettlementGround VillageGround(int worldSeed) => NewVillage.Ground(shape, worldSeed, Landing, VillageFire, null, ToFreshWater);

    public NewVillagePlan LaidVillage(int worldSeed, int paidWorks = 0) => NewVillage.Lay(VillageGround(worldSeed), paidWorks);

    public bool Clear(Vector3 eye, Vector3 way, float worldRadius, float from = 1f, float step = 2f)
    {
        float flat = new Vector2(way.x, way.z).magnitude;
        if (flat < 1e-4f) return true;
        var along = new Vector2(way.x, way.z) / flat;
        float climb = way.y / flat;
        var start = new Vector2(eye.x, eye.z);
        float middle = Vector2.Dot(-start, along), half = EveningDoorPlace.Half * 1.42f;
        for (float t = Mathf.Max(from, middle - half); t <= middle + half; t += step)
        {
            var p = start + along * t;
            float up = eye.y + climb * t + t * t / (2f * worldRadius);
            if (up < Height(p)) return false;
            if (arch.StoneAt(p, out float bottom, out float top) && up > bottom && up < top) return false;
        }
        return true;
    }
}
