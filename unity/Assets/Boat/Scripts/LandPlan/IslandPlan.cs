using System.Collections.Generic;
using UnityEngine;

// One island as numbers (D13), and the kinds of island: what kind it is, where, how big, and all else that shapes its
// ground, fixed by the world's seed (D2); its ground's height at a point is plain arithmetic, so it runs on any thread.
public enum IslandKind
{
    High,
    Atoll,
    Cay,
    Islet,
    Tall,
}

public sealed class IslandPlan
{
    public const float Square = World.Square, Wander = 1000f;
    public const float WashedUpAbove = 1f;

    public IslandKind kind;
    public int seed;
    public Vector2 centre;
    public Vector2 wind { get; set; }
    public float half;
    public float radius, stretch = 1f, turn, rough = 0.3f;
    public int hills;
    public float peak, ridge;
    public float reefAt, reefWidth = 16f, reefTop = 0.45f;
    public float lagoon = 3.2f, deep = 28f;
    public float gapBearing, gapWidth = 22f, gapDepth = 2.2f;
    public int breaks = 2;
    public float beachMin = 5f, beachMax = 22f;
    public float palms = 1f;
    public int rocks = 14;
    public bool living;

    public Vector2 village, villageWay;
    public float villageRound, villageLevel;
    public Vector2 dockFrom;
    public float dockLength;
    public Vector2 DockHead => dockFrom + villageWay * (dockLength + 1.3f);
    public HillPath path;
    public bool Finished { get; set; }

    public List<WornPath> WornPaths()
    {
        var paths = new List<WornPath>();
        if (path != null && path.points.Count >= 2) paths.Add(path.AsWorn(seed));
        var village = VillageGround;
        if (village != null) paths.AddRange(village.paths);
        if (made != null)
            foreach (var p in made.WornPaths(seed))
            {
                var moved = new WornPath { wear = p.wear, ground = p.ground, seed = p.seed, steps = p.steps, stony = p.stony };
                for (int i = 0; i < p.line.Count; i++)
                {
                    moved.line.Add(p.line[i] + centre);
                    moved.halfWide.Add(p.halfWide[i]);
                    moved.wearAt.Add(p.WearAt(i));
                }
                paths.Add(moved);
            }
        if (planted != null) paths.AddRange(planted.Worn(centre));
        return paths;
    }
    public TallLand tall;
    public CayPlan cay { get; private set; }
    public GrownHome Grown { get; private set; }
    public HomePlaces Places { get; private set; }
    public float GridStep { get; private set; }

    public float Landmark { get; private set; }
    public IslandExtent Extent => Grown != null ? Grown.ExtentAt(centre) : new IslandExtent(centre, radius, stretch, turn, rough, reefAt, peak);
    public Vector2 AnchorShift { get; private set; }
    public Vector2 Anchor => centre + AnchorShift;
    public float AnchorHalf => Grown != null ? Grown.old.half : half;
    public float RaysFrom => AnchorHalf * 1.42f;
    public int RaysBeyond => Grown != null ? Mathf.Max(0, Mathf.CeilToInt(((centre - Anchor).magnitude + half * 1.42f - RaysFrom) / Laying.RayStep)) : 0;

    Vector2 noiseAt;
    IslandPlan of;
    public IMadeGround made;
    public PlantedIsland planted { get; set; }
    public PlantedIsland woodsAfar;
    public RockAsked rockAfar;
    public ILandKept kept { get; set; }
    internal HomesPalms palmsStood;
    public ILaidLand laid;
    public System.Func<Vector2, bool> bare;
    public static System.Func<IslandPlan, Vector2, float, float> VillageWorks;
    public static System.Func<IslandPlan, VillageGroundMap> VillageGroundOf;
    public static System.Func<IslandPlan, List<FineArea>> FineAreasOf;
    public static System.Func<IslandPlan, Vector2, float, float> VillageWorksDrawnFine;
    public static System.Func<IslandPlan, float> VillageReachOf;
    public static System.Func<IslandPlan, Vector2, bool> VillageStandsOn;

    public static System.Func<IslandPlan, System.Collections.Generic.List<VillageRoof>> VillageRoofsOf;

    public float VillageReach => Mathf.Max(villageRound, VillageReachOf?.Invoke(this) ?? 0f);
    [System.ThreadStatic] static bool drawingFine;
    readonly object villageGroundGate = new();
    VillageGroundMap villageGround;
    bool villageGroundAsked;

    public VillageGroundMap VillageGround
    {
        get
        {
            if (laid?.Trodden is { } given) return given;
            if (cityGround != null || laid != null) return cityGround;
            if (villageRound <= 0f || VillageGroundOf == null) return null;
            lock (villageGroundGate)
            {
                if (!villageGroundAsked)
                {
                    var g = VillageGroundOf(this);
                    if (g == null && !Finished) return null;
                    villageGroundAsked = true;
                    villageGround = g;
                }
                return villageGround;
            }
        }
    }
    public KeptGround built, taken;
    public System.Func<List<KeptRound>> spared;

    public bool Taken(Vector2 xz) => taken != null && taken.Kept(xz - centre);

    public float HeightOrShips(Vector2 xz) => Taken(xz) ? Mathf.Max(ShipsOver, Height(xz)) : Height(xz);

    public const float ShipsOver = 1.2f;

    public VillageGroundMap cityGround;
    public bool streetsByTheMetre;
    public System.Func<System.Func<Vector2, float, bool>, List<WalkedColumns.Solid>> town { get; set; }
    public bool outline, coarse;
    public int farPoints { get; set; }
    public IslandSmoke smoke { get; set; }
    public bool birdsWheel { get; set; }
    public IslandPlan own { get; private set; }
    public static IIslandSource Source
    {
        get => IslandWorld.Current.Source;
        set => IslandWorld.Current.Source = value;
    }

    public static bool SourceAlone
    {
        get => IslandWorld.Current.SourceAlone;
        set => IslandWorld.Current.SourceAlone = value;
    }

    public int Detail => outline ? 0 : coarse ? 1 : 2;

    System.Func<Vector2, float> brokenTop;

    public bool Broken => System.Threading.Volatile.Read(ref (of ?? this).brokenTop) != null;

    public void Break(System.Func<Vector2, float> topAt) => System.Threading.Volatile.Write(ref (of ?? this).brokenTop, topAt);

    public bool GroundMade => (of ?? this).made is not GroundWhenAsked { Made: false };

    public float Standing(Vector2 xz) => System.Threading.Volatile.Read(ref (of ?? this).brokenTop)?.Invoke(xz - centre) ?? Height(xz);
    public static Vector2 Focus
    {
        get => IslandWorld.Current.Focus;
        set => IslandWorld.Current.Focus = value;
    }

    public const int AnySeed = IslandWorld.AnySeed;

    public static float FocusHeight
    {
        get => IslandWorld.Current.FocusHeight;
        set => IslandWorld.Current.FocusHeight = value;
    }

    public static System.Func<float, float, float> SeenFromAfar;

    public static bool AsksWhoSmokes { get; set; }

    public static int FocusSeed
    {
        get => IslandWorld.Current.FocusSeed;
        set => IslandWorld.Current.FocusSeed = value;
    }

    public static bool InFocus(int worldSeed) => IslandWorld.Current.InFocus(worldSeed);

    public static int Changes => IslandWorld.Current.Changes;

    public static int Sources => IslandWorld.Current.Sources;

    public static void Changed() => IslandWorld.Current.Changed();

    public static int Making => IslandWorld.Current.Making;

    public static void MakingBegins() => IslandWorld.Current.MakingBegins();

    public static void MakingEnds() => IslandWorld.Current.MakingEnds();
    Vector2 moved;

    public float MovedBy => moved.x;

    public IslandPlan Original => of ?? this;

    public IslandPlan WithoutPath()
    {
        var p = (IslandPlan)MemberwiseClone();
        p.path = null;
        return p;
    }

    public IslandPlan WithOwnShape(IslandPlan seenAs)
    {
        var p = (IslandPlan)MemberwiseClone();
        p.own = seenAs;
        if (seenAs != null) p.smoke = seenAs.smoke;
        return p;
    }

    public IslandPlan AsSeenFromAfar => own == null ? this : own.Moved(centre - own.centre);

    public const int FarStandIn = 0, FarOwn = 1, FarCoarse = 2, FarWhole = 3;

    public int FarDetail => outline ? own == null ? FarStandIn : FarOwn : coarse ? FarCoarse : FarWhole;

    public IslandPlan Moved(float by) => Moved(new Vector2(by, 0f));

    public IslandPlan Moved(Vector2 by)
    {
        if (by == Vector2.zero) return this;
        var p = (IslandPlan)MemberwiseClone();
        p.of = of ?? this;
        p.moved = moved + by;
        p.centre += by;
        p.village += by;
        p.dockFrom += by;
        p.path = path?.Moved(by);
        p.tall = tall?.Moved(by);
        return p;
    }

    public static IslandPlan Home(int worldSeed) => IslandWorld.Current.Home(worldSeed);

    public static IslandPlan MakeKeptHome(int worldSeed)
    {
        {
            var p = new IslandPlan
            {
                kind = IslandKind.High,
                seed = worldSeed,
                centre = World.HomeCentre,
                radius = 118f,
                rough = 0.3f,
                hills = 3,
                peak = 27f,
                ridge = Seeded.Unit(worldSeed, 0, 0, 40) * Mathf.PI,
                reefAt = 190f,
                gapBearing = 131f,
            };
            p.Finish();
            p.Settle();
            p.path = HillPathKept.Of(worldSeed, HillPathKept.Today, () => HillPath.Find(p));
            p.Finished = true;
            return p;
        }
    }

    public static IslandPlan MakeHome(int worldSeed, bool places = false, bool planted = false)
    {
        var p = MakeKeptHome(worldSeed);
        p.Finished = false;
        var g = new GrownHome((IslandPlan)p.MemberwiseClone());
        p.Grown = g;
        p.centre = g.centre;
        p.half = g.half;
        p.AnchorShift = g.origin - g.centre;
        p.GridStep = GrownHome.Step;
        p.path = HillPathKept.Of(worldSeed, HillPathKept.Again, () => HillPath.FoundAgain(p, p.path, g.old) ?? p.path);
        if (places) p.Places = HomePlaces.Of(g);
        if (planted) p.planted = HomePlanted.For(p);
        p.Finished = true;
        return p;
    }

    public const float WreckAway = 650f;
    public const float WreckBearing = 35f;
    public const float BreezeStrength = 1.6f;


    public static IslandPlan Wreck(int worldSeed) => IslandWorld.Current.Wreck(worldSeed);

    public static IslandPlan MakeWreck(int worldSeed, IslandPlan home, bool made = false)
    {
        {
            var to = home.DockHead;
            var from = new Vector2(Mathf.Sin(WreckBearing * Mathf.Deg2Rad), Mathf.Cos(WreckBearing * Mathf.Deg2Rad));
            var p = new IslandPlan
            {
                kind = IslandKind.Cay,
                seed = worldSeed * 31 + 17,
                centre = to + from * (WreckAway + 46f),
                radius = 46f,
                rough = 0.2f,
                hills = 0,
                reefAt = 0f,
                lagoon = 2.4f,
                palms = 0.5f,
                rocks = 3,
            };
            p.Finish();
            var way = (to - p.centre).normalized;
            if (made) p.cay = new CayPlan(p.centre, way, p.seed);
            float s = p.radius * 1.9f;
            while (s > 4f && p.Height(p.centre + way * s) < -1f) s -= 0.5f;
            p.dockFrom = p.centre + way * s;
            while (s > 4f && p.Height(p.centre + way * s) < 1f) s -= 0.5f;
            p.village = made ? p.cay.World(CayPlan.Wakes) : p.centre + way * s;
            p.villageWay = way;
            return p;
        }
    }

    public const float ForestAway = 6000f, ForestBearing = 160f, ForestClear = 2000f, ForestHalf = 600f;


    public static Vector2 Compass(float bearing) => new Vector2(Mathf.Sin(bearing * Mathf.Deg2Rad), Mathf.Cos(bearing * Mathf.Deg2Rad));

    public static float BearingOf(Vector2 way) => Mathf.Repeat(Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg, 360f);

    public static Vector2 ForestCentre(int worldSeed) => IslandWorld.Current.ForestCentre(worldSeed);

    public static Vector2 ForestCentreFrom(IslandPlan home) => home.DockHead + Compass(ForestBearing) * ForestAway;

    public static IslandPlan Forest(int worldSeed) => IslandWorld.Current.Forest(worldSeed);

    public static IslandPlan MakeForest(int worldSeed, IslandPlan home)
    {
        {
            var weather = -WeatherSteering.Of(worldSeed);
            var along = new Vector2(weather.y, -weather.x);
            float turn = Mathf.Atan2(along.y, along.x);
            var p = new IslandPlan
            {
                kind = IslandKind.Tall,
                seed = worldSeed * 53 + 29,
                centre = ForestCentreFrom(home),
                wind = PrevailingWind.From(worldSeed, ForestCentreFrom(home)),
                radius = TallLand.Wide * 0.5f,
                stretch = TallLand.Long / TallLand.Wide,
                turn = turn,
                rough = 0.06f,
                hills = 1,
                peak = TallLand.Peak,
                ridge = turn,
                reefAt = 0f,
                lagoon = 4f,
                deep = TallLand.Deep,
                breaks = 0,
                beachMin = 0f,
                beachMax = TallLand.BeachRun,
                palms = 0f,
                rocks = 0,
            };
            p.Finish();
            p.half = ForestHalf;
            p.tall = new TallLand(p, weather);
            p.tall.shrineOutward = OldShrine.OutwardFrom(p, World.HomeCentre);
            return p;
        }
    }

    public static bool Crowds(Vector2 forestCentre, IslandPlan p) => (p.centre - forestCentre).magnitude - p.half - ForestHalf < ForestClear;

    public const float ValleyAway = 12250f, ValleyBearing = 315f, ValleyHalf = 1296f, ValleyReach = 1840f, ValleyClear = 250f, ValleyLanding = 135f;

    public static readonly Vector2 ValleyCentre = World.HomeCentre + Compass(ValleyBearing) * ValleyAway;

    public static IslandPlan MakeValley(int worldSeed, IMadeGround ground)
    {
        var p = new IslandPlan
        {
            kind = IslandKind.High,
            seed = worldSeed * 59 + 31,
            centre = ValleyCentre,
            radius = ValleyHalf * 0.9f,
            hills = 1,
            peak = ground.Peak,
            reefAt = 0f,
            breaks = 0,
            palms = 0f,
            rocks = 0,
            made = ground,
        };
        p.Finish();
        p.half = ValleyHalf;
        return p;
    }

    public static bool CrowdsValley(IslandPlan p) => (p.centre - ValleyCentre).magnitude - p.half - ValleyReach < ValleyClear;

    public static IslandPlan Valley(int worldSeed) => IslandWorld.Current.Valley(worldSeed);

    public const float NearIsleAway = 7400f, NearIsleBearing = 335f, NearIsleHalf = 330f, NearIsleReach = 330f, NearIsleClear = 250f;

    public static readonly Vector2 NearIsleCentre = World.HomeCentre + Compass(NearIsleBearing) * NearIsleAway;

    public static IslandPlan MakeNearIsle(int worldSeed, IMadeGround ground)
    {
        var p = new IslandPlan
        {
            kind = IslandKind.High,
            seed = worldSeed * 61 + 37,
            centre = NearIsleCentre,
            radius = NearIsleHalf * 0.5f,
            hills = 1,
            peak = ground.Peak,
            reefAt = 0f,
            breaks = 0,
            palms = 0f,
            rocks = 0,
            made = ground,
        };
        p.Finish();
        p.half = NearIsleHalf;
        p.laid = ground as ILaidLand;
        if (p.laid != null) p.bare = p.laid.Bare;
        return p;
    }

    public static bool CrowdsNearIsle(IslandPlan p) => (p.centre - NearIsleCentre).magnitude - p.half - NearIsleReach < NearIsleClear;

    public static IslandPlan MakeEveningDoor(int worldSeed, IMadeGround ground)
    {
        var p = new IslandPlan
        {
            kind = IslandKind.High,
            seed = worldSeed * 67 + 41,
            centre = EveningDoorPlace.Centre,
            radius = EveningDoorPlace.LandReach,
            hills = 1,
            peak = ground.Peak,
            reefAt = 0f,
            breaks = 0,
            palms = 0f,
            rocks = 0,
            made = ground,
        };
        p.Finish();
        p.half = EveningDoorPlace.Half;
        return p;
    }

    public static IslandPlan MakeSpireIsle(SpireStood stood, int worldSeed)
    {
        var p = new IslandPlan
        {
            kind = IslandKind.High,
            seed = worldSeed * 73 + stood.seed,
            centre = stood.centre,
            radius = stood.reach,
            hills = 1,
            peak = stood.peak,
            reefAt = 0f,
            breaks = 0,
            palms = 0f,
            rocks = 0,
            made = stood.ground,
        };
        p.Finish();
        p.half = stood.half;
        p.GridStep = stood.step;
        p.Landmark = stood.seenTo;
        p.planted = stood.planted;
        p.built = stood.bare;
        p.spared = stood.spared;
        if (stood.lamp is { } lamp) p.smoke = new IslandSmoke(Vector2.zero, 0f, 0f, 0f, 0f, false, new[] { lamp });
        return p;
    }

    public static bool CrowdsEveningDoor(IslandPlan p) => EveningDoorPlace.Crowded(p.centre, p.half);

    public static IslandPlan EveningDoor(int worldSeed) => IslandWorld.Current.EveningDoor(worldSeed);

    public static IslandPlan NearIsle(int worldSeed) => IslandWorld.Current.NearIsle(worldSeed);

    public const float CapsIsleHalf = 300f, CapsIsleClear = 250f, CapsIsleRound = 205f, CapsIsleStep = 1.034f;

    public static readonly Vector2 CapsIsleCentre = new Vector2(-3500f, -3500f);

    public static IslandPlan MakeCapsIsle(int worldSeed, IMadeGround ground)
    {
        var p = new IslandPlan
        {
            kind = IslandKind.Islet,
            seed = worldSeed * 61 + 37,
            centre = CapsIsleCentre,
            radius = CapsIsleRound,
            hills = 1,
            peak = ground.Peak,
            reefAt = 0f,
            breaks = 0,
            palms = 0f,
            rocks = 0,
            made = ground,
            bare = _ => true,
        };
        p.Finish();
        p.half = CapsIsleHalf;
        p.GridStep = CapsIsleStep;
        return p;
    }

    public static bool CrowdsCapsIsle(IslandPlan p) => (p.centre - CapsIsleCentre).magnitude - p.half - CapsIsleHalf < CapsIsleClear;

    public static IslandPlan CapsIsle(int worldSeed) => IslandWorld.Current.CapsIsle(worldSeed);

    public static IslandPlan MakeTownIsle(TownSpot spot, int worldSeed, IMadeGround ground)
    {
        var p = new IslandPlan
        {
            kind = IslandKind.Islet,
            seed = worldSeed * 61 + 37,
            centre = spot.centre,
            radius = spot.Half * TownSpot.RoundShare,
            hills = 1,
            peak = ground.Peak,
            reefAt = 0f,
            breaks = 0,
            palms = 0f,
            rocks = 0,
            made = ground,
            bare = _ => true,
        };
        p.Finish();
        p.half = spot.Half;
        p.GridStep = spot.Step;
        return p;
    }

    public static IslandPlan MakeStanding(StandingIsle isle)
    {
        var p = new IslandPlan
        {
            kind = IslandKind.High,
            seed = isle.seed,
            centre = isle.centre,
            radius = isle.reach,
            hills = 1,
            peak = isle.peak,
            reefAt = 0f,
            breaks = 0,
            palms = 0f,
            rocks = 0,
            made = new GroundWhenAsked(isle.ground, isle.openings),
        };
        p.Finish();
        p.half = isle.half;
        p.GridStep = isle.step;
        p.smoke = isle.smoke;
        return p;
    }

    public const float ValleyShoreStep = 1f, ValleyOff = 300f, ValleyApproachNear = 40f, ValleyApproachDepth = 1.6f, ValleyApproachMost = 60f;

    public static Vector2 ValleyShore(IslandPlan valley)
    {
        var way = Compass(ValleyLanding);
        var shore = valley.centre;
        bool afloat = false;
        for (float t = valley.half - 6f; t > 0f; t -= ValleyShoreStep)
        {
            var at = valley.centre + way * t;
            if (valley.Height(at) > 0f)
            {
                if (afloat) shore = at;
                afloat = false;
            }
            else if (valley.made.GroundAt(at - valley.centre) == MadeLook.Sea) afloat = true;
        }
        return shore;
    }

    public static float ValleyApproach(IslandPlan valley, Vector2 shore)
    {
        for (float turn = 0f; turn <= ValleyApproachMost; turn += 1f)
        {
            if (ClearWayIn(valley, shore, ValleyLanding - turn)) return ValleyLanding - turn;
            if (ClearWayIn(valley, shore, ValleyLanding + turn)) return ValleyLanding + turn;
        }
        return ValleyLanding;
    }

    static bool ClearWayIn(IslandPlan valley, Vector2 shore, float bearing)
    {
        var way = Compass(bearing);
        for (float r = ValleyApproachNear; r <= ValleyOff; r += ValleyShoreStep)
            if (valley.Height(shore + way * r) > -ValleyApproachDepth) return false;
        return true;
    }

    void Settle()
    {
        float best = 1e9f, level = 3f;
        Vector2 at = default, way = default;
        for (float b = gapBearing - 60f; b <= gapBearing + 60f; b += 4f)
        {
            var dir = new Vector2(Mathf.Sin(b * Mathf.Deg2Rad), -Mathf.Cos(b * Mathf.Deg2Rad));
            float s = radius * 1.7f;
            while (s > 30f && Height(centre + dir * s) < 0.5f) s -= 1f;
            if (s <= 30f) continue;
            var c = centre + dir * (s - 40f);
            float sum = 0f, lo = 1e9f, hi = -1e9f;
            for (int i = 0; i < 13; i++)
            {
                var p = i == 0 ? c : c + new Vector2(Mathf.Cos(i * 0.5236f), Mathf.Sin(i * 0.5236f)) * 15f;
                float h = Shape(p, out _, out float rock, out _);
                sum += h;
                lo = Mathf.Min(lo, h);
                hi = Mathf.Max(hi, h + rock * 10f);
            }
            float mean = sum / 13f;
            float cost = hi - lo + Mathf.Abs(mean - 3f) * 0.5f + Mathf.Abs(Mathf.DeltaAngle(b, gapBearing)) * 0.03f + (lo < 1.2f ? 10f : 0f);
            if (cost < best)
            {
                best = cost;
                at = c;
                way = dir;
                level = Mathf.Clamp(mean, 2.4f, 5f);
            }
        }
        if (best > 1e8f) return;
        village = at;
        villageWay = way;
        villageLevel = level;
        villageRound = 18f;
        float t = 0f;
        while (t < 120f && Height(at + way * t) > 0.9f) t += 0.5f;
        dockFrom = at + way * (t - 1.5f);
        float length = 4f;
        while (length < 60f && Height(dockFrom + way * length) > -1.8f) length += 0.5f;
        dockLength = length + 1f;
    }

    public static IslandPlan For(int worldSeed, int i, int j) => IslandWorld.Current.For(worldSeed, i, j);

    public static IslandPlan OfSquare(int worldSeed, int i, int j)
    {
        if (Seeded.Unit(worldSeed, i, j, 0) > 0.62f) return null;
        float U(int k) => Seeded.Unit(worldSeed, i, j, k);
        var p = new IslandPlan
        {
            seed = (int)(U(1) * 1e9f),
            centre = new Vector2((i + 0.5f) * Square + (U(2) - 0.5f) * 2f * Wander - Square * 0.5f, (j + 0.5f) * Square + (U(3) - 0.5f) * 2f * Wander - Square * 0.5f),
            turn = U(4) * Mathf.PI,
            ridge = U(5) * Mathf.PI,
            gapBearing = U(6) * 360f,
        };
        float kind = U(7), size = U(8);
        if (kind < 0.4f)
        {
            p.kind = IslandKind.High;
            p.radius = Mathf.Lerp(70f, 190f, size * size);
            p.stretch = Mathf.Lerp(1f, 1.7f, U(9));
            p.rough = Mathf.Lerp(0.2f, 0.4f, U(10));
            p.hills = 2 + Mathf.FloorToInt(size * 3.99f);
            p.peak = Mathf.Min(p.radius * Mathf.Lerp(0.2f, 0.42f, U(11)), 62f);
            float reef = U(12);
            p.reefAt = reef < 0.2f ? 0f : p.radius + (reef < 0.5f ? Mathf.Lerp(34f, 50f, U(13)) : Mathf.Lerp(70f, 120f, U(13)));
            p.lagoon = p.reefAt > 0f ? Mathf.Lerp(2.2f, 5f, U(14)) : 3f;
            p.breaks = 1 + Mathf.FloorToInt(U(15) * 2.99f);
            p.palms = Mathf.Lerp(0.6f, 1.2f, U(16));
            p.rocks = 8 + Mathf.FloorToInt(U(17) * 14f);
        }
        else if (kind < 0.62f)
        {
            p.kind = IslandKind.Atoll;
            p.radius = 0f;
            p.reefAt = Mathf.Lerp(150f, 270f, size);
            p.stretch = Mathf.Lerp(1f, 1.5f, U(9));
            p.reefWidth = Mathf.Lerp(22f, 36f, U(10));
            p.lagoon = Mathf.Lerp(6f, 12f, U(11));
            p.gapWidth = Mathf.Lerp(20f, 34f, U(12));
            p.gapDepth = 3f;
            p.breaks = Mathf.FloorToInt(U(13) * 2.99f);
            p.palms = Mathf.Lerp(0.7f, 1.3f, U(14));
            p.rocks = 6;
        }
        else if (kind < 0.84f)
        {
            p.kind = IslandKind.Cay;
            p.radius = Mathf.Lerp(24f, 60f, size);
            p.stretch = Mathf.Lerp(1.2f, 2.4f, U(9));
            p.rough = 0.22f;
            p.reefAt = p.radius + Mathf.Lerp(45f, 100f, U(10));
            p.reefWidth = 20f;
            p.lagoon = Mathf.Lerp(0.9f, 1.6f, U(11));
            p.gapDepth = 1.6f;
            p.gapWidth = 16f;
            p.breaks = 1;
            p.beachMin = 8f;
            p.beachMax = 26f;
            p.palms = U(12) < 0.3f ? 0f : Mathf.Lerp(0.25f, 0.7f, U(13));
            p.rocks = 4;
        }
        else
        {
            p.kind = IslandKind.Islet;
            p.radius = Mathf.Lerp(22f, 64f, size);
            p.stretch = Mathf.Lerp(1f, 1.6f, U(9));
            p.rough = Mathf.Lerp(0.35f, 0.5f, U(10));
            p.hills = 1 + Mathf.FloorToInt(U(11) * 1.99f);
            p.peak = p.radius * Mathf.Lerp(0.7f, 1.2f, U(12));
            p.lagoon = 4f;
            p.beachMin = 1f;
            p.beachMax = 4f;
            p.palms = 0.12f;
            p.rocks = 10 + Mathf.FloorToInt(U(13) * 10f);
        }
        p.Finish();
        return p;
    }

    public static void Near(int worldSeed, Vector2 xz, float range, List<IslandPlan> into) => IslandWorld.Current.Near(worldSeed, xz, range, into);

    public static void NearInWorld(int worldSeed, Vector2 xz, float range, List<IslandPlan> into) => IslandWorld.Current.NearInWorld(worldSeed, xz, range, into);

    void Finish()
    {
        float outer = reefAt > 0f ? reefAt * 1.25f + 68f : radius * (1f + rough * 1.45f) + 75f;
        half = Mathf.Ceil((outer * stretch + 46f + 10f + 16f) / 8f) * 8f;
        noiseAt = new Vector2(Seeded.Plan(seed, 900) * 4000f, Seeded.Plan(seed, 901) * 4000f);
    }

    public float Height(Vector2 xz) => Shape(xz, out _, out _, out _);

    public float DrawnFine(Vector2 xz, out float coral, out float rock)
    {
        drawingFine = true;
        try { return Shape(xz, out coral, out rock, out _); }
        finally { drawingFine = false; }
    }

    public bool Covers(Vector2 xz)
    {
        var d = xz - centre;
        return Mathf.Abs(d.x) < half && Mathf.Abs(d.y) < half;
    }

    public static T GroundUnder<T>(IEnumerable<T> all, System.Func<T, IslandPlan> planOf, Vector2 xz) where T : class
    {
        using var each = all.GetEnumerator();
        return GroundUnder(each, planOf, xz);
    }

    public static T GroundUnder<TKey, T>(Dictionary<TKey, T>.ValueCollection all, System.Func<T, IslandPlan> planOf, Vector2 xz) where T : class => GroundUnder(all.GetEnumerator(), planOf, xz);

    static T GroundUnder<T, TEach>(TEach each, System.Func<T, IslandPlan> planOf, Vector2 xz) where T : class where TEach : IEnumerator<T>
    {
        T chosen = null;
        float highest = float.NegativeInfinity;
        bool more = false;
        while (each.MoveNext())
        {
            var one = each.Current;
            var plan = planOf(one);
            if (plan == null || !plan.Covers(xz)) continue;
            if (chosen == null) { chosen = one; continue; }
            if (!more) { highest = planOf(chosen).Height(xz); more = true; }
            float h = plan.Height(xz);
            if (h > highest) { highest = h; chosen = one; }
        }
        return chosen;
    }

    public Vector2 UnderTheReef(out Vector2 way)
    {
        var e = Extent;
        float b = (gapBearing + 180f) * Mathf.Deg2Rad;
        way = new Vector2(Mathf.Sin(b), -Mathf.Cos(b));
        var p = e.centre + way * e.radius;
        for (float r = e.radius; r < e.radius * 3f; r += 2f)
        {
            float h = Height(e.centre + way * r);
            if (h < -3f && h > -6f) return e.centre + way * r;
        }
        return p;
    }

    public int GridPoints(out float step)
    {
        return PointsOf(half, GridStep > 0f ? GridStep : half <= 330f ? 2f : half <= 480f ? 3f : 4f, out step);
    }

    public static int PointsOf(float half, float want, out float step)
    {
        int n = Mathf.CeilToInt(half * 2f / want / 4f) * 4 + 1;
        step = half * 2f / (n - 1);
        return n;
    }

    public static float Between(float a, float b, float c, float d, float u, float v) => u + v <= 1f ? a + u * (b - a) + v * (c - a) : d + (1f - u) * (c - d) + (1f - v) * (b - d);

    public float DrawnAt(Vector2 xz, int n, float step, Dictionary<int, float> heights)
    {
        var local = xz - centre;
        float fx = (local.x + half) / step, fz = (local.y + half) / step;
        int i = Mathf.Clamp(Mathf.FloorToInt(fx), 0, n - 2), j = Mathf.Clamp(Mathf.FloorToInt(fz), 0, n - 2);
        float u = Mathf.Clamp01(fx - i), v = Mathf.Clamp01(fz - j);
        return Between(Node(i, j, n, step, heights), Node(i + 1, j, n, step, heights), Node(i, j + 1, n, step, heights), Node(i + 1, j + 1, n, step, heights), u, v);
    }

    float Node(int i, int j, int n, float step, Dictionary<int, float> heights)
    {
        int key = j * n + i;
        if (!heights.TryGetValue(key, out float h)) heights[key] = h = Height(centre + new Vector2(-half + i * step, -half + j * step));
        return h;
    }

    public int Tunnels => reefAt > 0f ? 1 + (int)(Seeded.Plan(seed, 229) * 2.99f) : 0;

    public bool TunnelsMayReach(Vector2 xz)
    {
        if (of != null) return of.TunnelsMayReach(xz - moved);
        if (Grown != null) return Grown.TunnelsReach(xz);
        if (made != null || tall != null || reefAt <= 0f) return false;
        var bent = Bent(xz, out _);
        float bearing = Mathf.Atan2(bent.x, -bent.y) * Mathf.Rad2Deg;
        float within = TunnelReach / (ReefLeast * reefAt) * Mathf.Rad2Deg * 1.01f + 0.01f;
        for (int i = 0; i < Tunnels; i++)
            if (Mathf.Abs(Mathf.DeltaAngle(bearing, TunnelBearing(i))) < within) return true;
        return false;
    }

    const float TunnelReach = 1.55f * 6f / 2f, ReefLeast = 1f - 0.17f - 0.08f;

    float TunnelBearing(int i) => gapBearing + 130f + i * 47f + Seeded.Plan(seed, 230 + i) * 110f;

    Vector2 Bent(Vector2 xz, out Vector2 np)
    {
        var d = xz - centre;
        float ct = Mathf.Cos(turn), st = Mathf.Sin(turn);
        var local = new Vector2((d.x * ct + d.y * st) / stretch, -d.x * st + d.y * ct);
        np = xz + noiseAt;
        float size = Mathf.Max(radius, reefAt * 0.55f);
        float push = Mathf.Clamp(size * 0.48f, 10f, 46f);
        return local + new Vector2(Noise(np * 0.011f + new Vector2(11f, 3f)), Noise(np * 0.011f + new Vector2(47f, 29f))) * push
            + new Vector2(Noise(np * 0.04f + new Vector2(5f, 61f)), Noise(np * 0.04f + new Vector2(91f, 17f))) * (push * 0.22f);
    }

    public float Shape(Vector2 xz, out float coral, out float rock, out float ashore, bool tunnels = true)
    {
        if (of != null) return of.Shape(xz - moved, out coral, out rock, out ashore, tunnels);
        if (Grown != null) return Grown.Shape(xz, out coral, out rock, out ashore, tunnels, path);
        if (made != null) return made.Shape(xz - centre, out coral, out rock, out ashore);
        if (tall != null) return tall.Shape(xz, out coral, out rock, out ashore);
        if (cay != null) return cay.Shape(xz, out coral, out rock, out ashore);
        float ct = Mathf.Cos(turn), st = Mathf.Sin(turn);
        var bent = Bent(xz, out var np);
        float r = bent.magnitude;
        var way = r > 1e-3f ? bent / r : Vector2.up;
        float bearing = Mathf.Atan2(bent.x, -bent.y) * Mathf.Rad2Deg;
        var roundAt = noiseAt * 0.01f;
        float Round(float turns, float offset) => Noise(way * turns + roundAt + new Vector2(offset, offset * 0.7f)) * 2f;
        float n = Noise(np * 0.03f) * 0.6f + Noise(np * 0.11f) * 0.25f;

        float shore = radius > 0f ? radius * (1f + rough * Round(1.3f, 3f) + rough * 0.45f * Round(3.1f, 17f)) : 0f;
        ashore = radius > 0f ? shore - r : -1000f;
        coral = 0f;
        rock = 0f;
        float h, floor, open = 1f;
        float floorIn = -lagoon * (0.75f + 0.9f * (Noise(np * 0.02f + new Vector2(7f, 7f)) + 0.5f)) - n * 0.6f;
        float reefR = 0f, reefAcross = 0f;

        if (reefAt > 0f)
        {
            reefR = Mathf.Max(reefAt * (1f + 0.17f * Round(1.1f, 29f) + 0.08f * Round(2.7f, 53f)), shore + 28f);
            reefAcross = reefWidth * (0.55f + 0.95f * (Round(2.3f, 71f) * 0.5f + 0.5f));
            float reefShape = Mathf.Exp(-Mathf.Pow((r - reefR) / (reefAcross * 0.5f), 2f));
            float openDepth = gapDepth;
            for (int i = 0; i <= breaks; i++)
            {
                float at = i == 0 ? gapBearing : gapBearing + 60f + Seeded.Plan(seed, 200 + i) * 240f;
                float width = i == 0 ? gapWidth : Mathf.Lerp(11f, 17f, Seeded.Plan(seed, 210 + i));
                float o = Mathf.Clamp01(Mathf.Abs(Mathf.DeltaAngle(bearing, at)) * Mathf.Deg2Rad * reefR / width * 2f - 0.6f);
                if (o < open)
                {
                    open = o;
                    openDepth = i == 0 ? gapDepth : Mathf.Min(1.15f, gapDepth);
                }
            }
            float roofed = open;
            if (tunnels)
                for (int i = 0; i < Tunnels; i++)
                {
                    float o = Mathf.Clamp01(Mathf.Abs(Mathf.DeltaAngle(bearing, TunnelBearing(i))) * Mathf.Deg2Rad * reefR / 6f * 2f - 0.55f);
                    if (o < open)
                    {
                        open = o;
                        openDepth = 60f;
                    }
                }
            float reefDepth = Mathf.Lerp(openDepth, Mathf.Max(0.15f, reefTop + n * 0.35f + Noise(np * 0.21f) * 0.45f), open);
            float fall = 38f + 30f * (Round(1.9f, 97f) * 0.5f + 0.5f);
            float outside = Mathf.Lerp(floorIn, -deep, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((r - reefR) / fall)));
            floor = r < reefR ? floorIn : outside;
            h = Mathf.Max(floor, Mathf.Lerp(floor, -reefDepth, reefShape));
            coral = reefShape * roofed;
            open = roofed;

            if (ashore < -16f && r < reefR - reefAcross)
            {
                float head = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((Noise(np * 0.075f + new Vector2(123f, 45f)) - 0.27f) / 0.1f));
                head *= Mathf.Clamp01((-ashore - 16f) / 10f) * Mathf.Clamp01((reefR - reefAcross - r) / 10f);
                h = Mathf.Lerp(h, Mathf.Max(h, -0.9f + n * 0.5f), head);
                coral = Mathf.Max(coral, head);
            }

            if (kind == IslandKind.Atoll)
            {
                float along = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((Round(2.1f, 211f) + 0.12f) / 0.3f)) * open;
                float crest = Mathf.Exp(-Mathf.Pow((r - reefR + reefAcross * 0.3f) / (reefAcross * 0.42f), 2f));
                float islet = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(along * crest * 1.7f - 0.25f));
                float land = Mathf.Lerp(h, 1.5f + n * 0.7f + Noise(np * 0.05f) * 0.8f, islet);
                if (land > h)
                {
                    h = land;
                    coral *= 1f - islet;
                }
                ashore = (h - 0.85f) * 10f;
            }
        }
        else
        {
            float fall = 26f + 20f * (Round(1.9f, 97f) * 0.5f + 0.5f);
            floor = Mathf.Lerp(floorIn, -deep, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((r - shore - 6f) / fall)));
            h = floor;
        }

        if (radius > 0f && ashore > -12f)
        {
            float beach = Mathf.Lerp(beachMin, beachMax, Round(1.7f, 83f) * 0.5f + 0.5f);
            float high = 0f;
            var along = new Vector2(Mathf.Cos(ridge), Mathf.Sin(ridge));
            var across = new Vector2(-along.y, along.x);
            for (int i = 0; i < hills; i++)
            {
                float place = hills > 1 ? Mathf.Lerp(-0.55f, 0.55f, (i + Seeded.Plan(seed, 300 + i) * 0.6f + 0.2f) / hills) : (Seeded.Plan(seed, 300) - 0.5f) * 0.3f;
                var top = centre + (along * place + across * ((Seeded.Plan(seed, 310 + i) - 0.5f) * 0.35f)) * radius;
                float share = Mathf.Lerp(0.5f, 1f, Seeded.Plan(seed, 320 + i)) * (1f - 0.5f * Mathf.Abs(place));
                float wide = radius * Mathf.Lerp(0.28f, 0.44f, Seeded.Plan(seed, 330 + i)) * (hills == 1 ? 1.5f : 1f);
                float k = (xz - top).magnitude / wide;
                float hill = peak * share * Mathf.Exp(-k * k);
                high = Mathf.Max(high, hill) + 0.35f * Mathf.Min(high, hill);
            }
            float furrow = Mathf.Abs(Noise(np * 0.028f + new Vector2(31f, 77f))) * 2f;
            high = Mathf.Max(0f, high * (1f - 0.45f * furrow) + (Noise(np * 0.06f + new Vector2(5f, 9f)) * 6f + Noise(np * 0.15f) * 2f) * Mathf.Clamp01(high / 8f + 0.25f));
            if (kind == IslandKind.Islet) high += peak * 0.55f * Mathf.Abs(Noise(np * 0.075f + new Vector2(13f, 57f))) * Mathf.Clamp01(high / (peak * 0.3f));
            if (hills == 0) high = 1.1f * Mathf.Clamp01(ashore / 16f) + Noise(np * 0.09f) * 0.5f;
            float up = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((ashore - beach * 0.5f) / (beach * 0.5f + radius * 0.3f)));
            float land = Mathf.SmoothStep(floorIn, 1.15f + n * 0.5f, Mathf.Clamp01((ashore + 12f) / (12f + beach))) + high * up;
            if (hills > 0) land += 2.4f * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((ashore - beach) / 26f));
            if (kind == IslandKind.Islet) rock = Mathf.Max(rock, Mathf.Clamp01((land + 1.5f) / 2.5f));
            h = Mathf.Max(h, land);
        }

        if (villageRound > 0f)
        {
            float k = (xz - village).magnitude / villageRound;
            if (k < 1.7f) h = Mathf.Lerp(villageLevel, h, Mathf.SmoothStep(0f, 1f, (k - 1f) / 0.7f));
            if (VillageWorks != null) h = (drawingFine && VillageWorksDrawnFine != null ? VillageWorksDrawnFine : VillageWorks)(this, xz, h);
        }
        if (path != null) h = path.Graded(xz, h);

        float nearest = radius > 0f ? radius * (1f + rough) + 22f : reefAt - 60f;
        float furthest = reefAt > 0f ? reefAt + 30f : radius * (1f + rough) + 80f;
        for (int i = 0; i < rocks; i++)
        {
            float a = Seeded.Plan(seed, i) * 360f, rr = Mathf.Lerp(nearest, furthest, Seeded.Plan(seed, i + 40));
            if (reefAt > 0f && Mathf.Abs(Mathf.DeltaAngle(a, gapBearing)) < 14f) continue;
            var from = new Vector2(Mathf.Sin(a * Mathf.Deg2Rad), -Mathf.Cos(a * Mathf.Deg2Rad)) * rr;
            var at = centre + new Vector2(from.x * stretch * ct - from.y * st, from.x * stretch * st + from.y * ct);
            float across = Mathf.Lerp(3f, 7f, Seeded.Plan(seed, i + 80));
            float k = (xz - at).magnitude / across;
            if (k < 1.6f)
            {
                float t = Mathf.SmoothStep(0f, 1f, k / 1.6f);
                float top = kind == IslandKind.Islet && Seeded.Plan(seed, i + 160) < 0.5f ? 1.5f + Seeded.Plan(seed, i + 120) * 3f : -0.25f - Seeded.Plan(seed, i + 120) * 0.4f;
                h = Mathf.Max(h, Mathf.Lerp(top, floor, t));
                rock = Mathf.Max(rock, 1f - t);
            }
        }
        return h;
    }

    public static float Noise(Vector2 p)
    {
        int x = Mathf.FloorToInt(p.x), y = Mathf.FloorToInt(p.y);
        float fx = p.x - x, fy = p.y - y;
        fx = fx * fx * (3f - 2f * fx);
        fy = fy * fy * (3f - 2f * fy);
        return Mathf.Lerp(Mathf.Lerp(Corner(x, y), Corner(x + 1, y), fx), Mathf.Lerp(Corner(x, y + 1), Corner(x + 1, y + 1), fx), fy) - 0.5f;
    }

    static float Corner(int cx, int cy) => Seeded.Plan(cx * 73856093 ^ cy * 19349663, 7);
}

public sealed class TallLand
{
    public const float Long = 900f, Wide = 500f, Peak = 150f, Deep = 60f;
    public const float RidgeOff = 0.3f, PeakLong = 220f, PeakWide = 160f, RidgeWide = 150f, RidgeShare = 0.6f, GullyShare = 0.2f;
    public const float LeeCliff = 10f, WeatherCliff = 55f, LeeFoot = 6f, WeatherFoot = 30f, CliffFall = 2.5f, FloorFall = 70f, LeeReach = 140f, WeatherReach = 70f;
    public const float CoveRound = 70f, CoveBite = 90f, CoveReach = 100f, BeachRise = 0.07f, BeachRun = 22f, CoveShelf = 50f, CoveFloor = 5f;
    public const float ValleyRise = 0.16f, ValleySides = 0.012f, SpringShare = 0.78f, SpringBelow = 12f, SpringCurve = 1.8f;
    public const float StepHigh = 18f, FallsWide = 12f, FallsRamp = 2.5f, FallsShare = 0.42f;
    public const float LedgeAside = 30f, LedgeShare = 0.45f, LedgeFlat = 6f, LedgeEased = 16f;
    public const float PoolBack = 7f, PoolRound = 6.5f, PoolDeep = 2.2f, StreamHalf = 2.5f, StreamCut = 0.6f, StreamDeep = 0.3f, StreamFrom = 22f, StreamIn = 15f;
    public const float LogShortest = 60f, LogLongest = 200f, LogRise = 30f, LogHalf = 5f, LogEased = 12f, LandingAngle = 28f;

    public static readonly float[] LogAngles = { 25f, 40f, 55f };

    public Vector2 centre, along, weather;
    public Vector2 top, cove, landing, landingWater, streamMouth, spring, waterfallFoot, waterfallTop, shrineLedge, logFoot, logTop, shrineOutward;
    public float highest, fallsLow, fallsHigh, shrineLevel, poolLevel;
    public List<Vector2> stream = new();
    public List<float> streamLevel = new();
    public Vector2 FallsWay => valleyWay.x * along + valleyWay.y * weather;

    Vector2 moved;
    float peakU, peakV, valleyLength, fallsAt, springHigh, logLow, logHigh, logRun;
    int side;
    Vector2 noiseAt, coveAt, mouth, springAt, valleyWay, valleyAcross, ledgeAt, logFrom, logWay;

    static float HalfLong => Long * 0.5f;
    static float HalfWide => Wide * 0.5f;
    static float Sq(float x) => x * x;
    static float Smooth01(float x) => Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(x));
    static Vector2 Turned(Vector2 v, float degrees)
    {
        float r = degrees * Mathf.Deg2Rad, c = Mathf.Cos(r), s = Mathf.Sin(r);
        return new Vector2(v.x * c - v.y * s, v.x * s + v.y * c);
    }

    public TallLand(IslandPlan plan, Vector2 weatherFrom)
    {
        centre = plan.centre;
        weather = weatherFrom.normalized;
        along = new Vector2(weather.y, -weather.x);
        int s = plan.seed;
        noiseAt = new Vector2(Seeded.Plan(s, 900) * 4000f, Seeded.Plan(s, 901) * 4000f);
        peakU = (Seeded.Plan(s, 600) - 0.5f) * 180f;
        peakV = RidgeOff * HalfWide;
        float coveU = Mathf.Clamp(peakU + (Seeded.Plan(s, 601) < 0.5f ? -1f : 1f) * Mathf.Lerp(60f, 180f, Seeded.Plan(s, 602)), -230f, 230f);
        coveAt = new Vector2(coveU, -HalfWide * Mathf.Sqrt(1f - Sq(coveU / HalfLong)) + CoveBite - CoveRound);
        var peakAt = new Vector2(peakU, peakV);
        var inward = (peakAt - coveAt).normalized;
        mouth = coveAt + inward * CoveRound;
        springAt = mouth + (peakAt - mouth) * SpringShare;
        valleyLength = (springAt - mouth).magnitude;
        valleyWay = (springAt - mouth) / valleyLength;
        valleyAcross = new Vector2(-valleyWay.y, valleyWay.x);
        fallsAt = Mathf.Clamp(FallsShare * valleyLength, 90f, 140f);
        side = Seeded.Plan(s, 603) < 0.5f ? -1 : 1;
        springHigh = Base(World(springAt), out _, out _, out _) - SpringBelow;
        fallsLow = Lower(fallsAt);
        fallsHigh = fallsLow + StepHigh;
        ledgeAt = mouth + valleyWay * (fallsAt - 3f) + valleyAcross * (side * LedgeAside);
        shrineLevel = fallsLow + StepHigh * LedgeShare;
        poolLevel = Lower(fallsAt - PoolBack - PoolRound) - StreamCut * 0.5f;
        logRun = float.MaxValue;
        foreach (float angle in LogAngles)
        {
            var slope = Turned(inward, -side * angle);
            var from = coveAt + slope * (CoveRound + 14f);
            float low = Base(World(from), out _, out _, out _), run = LogShortest;
            while (run < LogLongest && Base(World(from + slope * run), out _, out _, out _) < low + LogRise) run += 2f;
            if (run >= logRun) continue;
            logRun = run;
            logWay = slope;
            logFrom = from;
            logLow = low;
        }
        logHigh = Base(World(logFrom + logWay * logRun), out _, out _, out _);

        cove = World(coveAt);
        streamMouth = World(mouth + valleyWay * 8f);
        spring = World(springAt);
        waterfallFoot = World(mouth + valleyWay * (fallsAt - 5f));
        waterfallTop = World(mouth + valleyWay * (fallsAt + 4f));
        shrineLedge = World(ledgeAt);
        logFoot = World(logFrom);
        logTop = World(logFrom + logWay * logRun);
        for (float x = valleyLength; x > 8f; x -= 4f) stream.Add(World(mouth + valleyWay * x));
        stream.Add(streamMouth);
        foreach (var at in stream)
        {
            float ground = Shaped(at, out _, out _, out _, out float cut);
            streamLevel.Add(InPool(at) ? poolLevel : ground + StreamDeep * cut / StreamCut);
        }

        highest = float.MinValue;
        for (int j = -12; j <= 12; j++)
            for (int i = -12; i <= 12; i++)
            {
                var at = World(peakAt + new Vector2(i, j) * 6f);
                float h = Shape(at, out _, out _, out _);
                if (h > highest)
                {
                    highest = h;
                    top = at;
                }
            }

        var way = Turned(inward, side * LandingAngle);
        float t = 0f;
        while (t < CoveRound * 2f && Shape(World(coveAt + way * t), out _, out _, out _) < -1f) t += 0.5f;
        landingWater = World(coveAt + way * t);
        while (t < CoveRound * 2f && Shape(World(coveAt + way * t), out _, out _, out _) < 1f) t += 0.5f;
        landing = World(coveAt + way * t);
    }

    public TallLand Moved(Vector2 x)
    {
        if (x == Vector2.zero) return this;
        var p = (TallLand)MemberwiseClone();
        p.moved = moved + x;
        p.centre += x;
        p.top += x;
        p.cove += x;
        p.landing += x;
        p.landingWater += x;
        p.streamMouth += x;
        p.spring += x;
        p.waterfallFoot += x;
        p.waterfallTop += x;
        p.shrineLedge += x;
        p.logFoot += x;
        p.logTop += x;
        p.streamLevel = new List<float>(streamLevel);
        p.stream = new List<Vector2>(stream.Count);
        foreach (var at in stream) p.stream.Add(at + x);
        return p;
    }

    public const float MouthOff = 250f, RoundClear = 200f, RoundStep = 30f, Rough = 1.2f;

    public Vector2 Mouth => landingWater - (landing - landingWater).normalized * MouthOff;

    public List<Vector2> Approach(Vector2 from)
    {
        float a = HalfLong * Rough + RoundClear, b = HalfWide * Rough + RoundClear;
        Vector2 Round(Vector2 xz)
        {
            var l = Local(xz);
            return new Vector2(l.x / a, l.y / b);
        }
        Vector2 Back(Vector2 r) => World(new Vector2(r.x * a, r.y * b));
        var way = new List<Vector2>();
        var f = Round(from);
        var m = Round(Mouth);
        var edge = m.magnitude < 1f ? m.normalized : m;
        if (f.magnitude > 1f && Crosses(f, edge))
        {
            float df = f.magnitude, at = Mathf.Atan2(f.y, f.x), touch = Mathf.Acos(1f / df);
            float toward = Mathf.Atan2(edge.y, edge.x);
            float left = at + touch, right = at - touch;
            float goLeft = Mathf.Repeat(toward - left, 2f * Mathf.PI), goRight = Mathf.Repeat(right - toward, 2f * Mathf.PI);
            float start = goLeft <= goRight ? left : right, sweep = goLeft <= goRight ? goLeft : -goRight;
            int steps = Mathf.Max(1, Mathf.CeilToInt(Mathf.Abs(sweep) * Mathf.Rad2Deg / RoundStep));
            float out1 = 1f / Mathf.Cos(Mathf.Abs(sweep) / steps * 0.5f);
            for (int i = 0; i < steps; i++)
            {
                float t = start + sweep * i / steps;
                way.Add(Back(new Vector2(Mathf.Cos(t), Mathf.Sin(t)) * out1));
            }
        }
        if (m.magnitude < 1f) way.Add(Back(edge));
        way.Add(Mouth);
        way.Add(landingWater);
        return way;
    }

    static bool Crosses(Vector2 p, Vector2 q)
    {
        var d = q - p;
        float t = Mathf.Clamp01(-Vector2.Dot(p, d) / Mathf.Max(d.sqrMagnitude, 1e-9f));
        return (p + d * t).magnitude < 0.999f;
    }

    public Vector2 World(Vector2 local) => centre + along * local.x + weather * local.y;

    public Vector2 Local(Vector2 xz)
    {
        var d = xz - centre;
        return new Vector2(Vector2.Dot(d, along), Vector2.Dot(d, weather));
    }

    public bool OnTheWeatherSide(Vector2 xz) => Local(xz).y > 0f;

    public bool InPool(Vector2 xz) => (xz - World(mouth + valleyWay * (fallsAt - PoolBack))).magnitude < PoolRound;

    public Vector2 Pool => World(mouth + valleyWay * (fallsAt - PoolBack));

    public float FallsDrop => fallsHigh - poolLevel;

    float Lower(float x) => x < BeachRun ? Mathf.Max(x, 0f) * BeachRise : BeachRun * BeachRise + (x - BeachRun) * ValleyRise;

    float Floor(float x, float q)
    {
        float start = Lower(fallsAt) + StepHigh;
        float upper = start + Mathf.Max(springHigh - start, 0f) * Mathf.Pow(Mathf.Clamp01((x - fallsAt) / (valleyLength - fallsAt)), SpringCurve);
        float ramp = 1.5f + Mathf.Max(0f, Mathf.Abs(q) - FallsWide) * FallsRamp;
        float f = Mathf.Lerp(Lower(x), Mathf.Max(upper, Lower(x)), Smooth01((x - fallsAt + ramp * 0.5f) / ramp));
        if (x > valleyLength) f += (x - valleyLength) * 1.2f;
        return f;
    }

    float Mountain(Vector2 local, Vector2 np)
    {
        float pk = Peak * Mathf.Exp(-Sq((local.x - peakU) / PeakLong) - Sq((local.y - peakV) / PeakWide));
        float ridge = RidgeShare * Peak * Mathf.Exp(-Sq((local.y - peakV) / RidgeWide)) * Mathf.Max(0f, 1f - Sq(local.x / HalfLong));
        float m = Mathf.Max(pk, ridge);
        float gully = Mathf.Abs(IslandPlan.Noise(np * 0.022f + new Vector2(31f, 77f))) * 2f;
        m *= 1f - GullyShare * gully * (1f - pk / Peak);
        return m + (IslandPlan.Noise(np * 0.018f + new Vector2(5f, 9f)) * 14f + IslandPlan.Noise(np * 0.06f) * 4f) * Mathf.Clamp01(m / 30f);
    }

    float Base(Vector2 xz, out float inside, out float inCove, out float weatherSide)
    {
        var local = Local(xz);
        var np = xz - moved + noiseAt;
        float rough = 1f + 0.12f * IslandPlan.Noise(np * 0.006f) + 0.05f * IslandPlan.Noise(np * 0.021f + new Vector2(17f, 3f));
        float hl = HalfLong * rough, hw = HalfWide * rough;
        float a = local.x / hl, b = local.y / hw, s = Mathf.Sqrt(a * a + b * b);
        float slope = Mathf.Sqrt(Sq(a / hl) + Sq(b / hw)) / Mathf.Max(s, 1e-4f);
        float shore = Mathf.Min((1f - s) / Mathf.Max(slope, 1e-6f), hw);
        float toCove = (local - coveAt).magnitude;
        inside = Mathf.Min(shore, toCove - CoveRound);
        inCove = 1f - Smooth01((toCove - CoveRound - 30f) / (CoveReach - 30f));
        weatherSide = Smooth01((local.y / HalfWide + 0.4f) / 0.9f) * (1f - inCove);
        float cliff = Mathf.Lerp(LeeCliff, WeatherCliff, weatherSide) * (1f + 0.5f * IslandPlan.Noise(np * 0.013f + new Vector2(3f, 41f)));
        if (inside >= 0f)
        {
            float m = Mountain(local, np);
            float rocky = cliff + Mathf.Max(m - cliff, 0f) * Smooth01(inside / Mathf.Lerp(LeeReach, WeatherReach, weatherSide));
            float sandy = Mathf.Min(inside, BeachRun) * BeachRise + Mathf.Max(m, 0f) * Smooth01((inside - BeachRun) / 150f);
            return Mathf.Lerp(rocky, sandy, inCove);
        }
        float off = -inside, foot = Mathf.Lerp(LeeFoot, WeatherFoot, weatherSide);
        float rockSea = off < CliffFall ? Mathf.Lerp(cliff, -foot, off / CliffFall) : Mathf.Lerp(-foot, -Deep, Smooth01((off - CliffFall) / FloorFall));
        float coveSea = off < CoveShelf ? -off * CoveFloor / CoveShelf : Mathf.Lerp(-CoveFloor, -Deep, Smooth01((off - CoveShelf) / 120f));
        return Mathf.Lerp(rockSea, coveSea, inCove);
    }

    public float Shape(Vector2 xz, out float coral, out float rock, out float ashore) => Shaped(xz, out coral, out rock, out ashore, out _);

    float Shaped(Vector2 xz, out float coral, out float rock, out float ashore, out float cut)
    {
        cut = 0f;
        float h = Base(xz, out float inside, out float inCove, out float weatherSide);
        coral = 0f;
        ashore = inside;
        rock = inside < 0f ? 1f - inCove : (1f - inCove) * Mathf.Clamp01(1f - inside / Mathf.Lerp(8f, 30f, weatherSide));
        if (inside < -5f) return h;
        var local = Local(xz);
        var rel = local - mouth;
        float x = Vector2.Dot(rel, valleyWay), q = Vector2.Dot(rel, valleyAcross);
        if (x > 0f && x < valleyLength + 80f && Mathf.Abs(q) < 90f)
        {
            float valley = Floor(x, q) + ValleySides * q * q;
            if (valley < h)
            {
                h = valley;
                if (Mathf.Abs(x - fallsAt) < 4f && Mathf.Abs(q) < FallsWide + 4f) rock = 1f;
            }
            if (Mathf.Abs(x - fallsAt) > 1.5f && x < valleyLength)
            {
                cut = StreamCut * Smooth01((x - StreamFrom) / StreamIn) * (1f - Smooth01((Mathf.Abs(q) - StreamHalf * 0.4f) / StreamHalf));
                h -= cut;
            }
            float toPool = new Vector2(x - (fallsAt - PoolBack), q).magnitude;
            if (toPool < PoolRound + 3f && x < fallsAt - 1f)
            {
                float bed = toPool < PoolRound ? poolLevel - PoolDeep * (1f - Sq(toPool / PoolRound)) : poolLevel + (toPool - PoolRound) * 0.5f;
                if (bed < h)
                {
                    h = bed;
                    rock = Mathf.Max(rock, 0.6f);
                }
            }
        }
        float toLedge = (local - ledgeAt).magnitude;
        if (toLedge < LedgeEased) h = Mathf.Lerp(shrineLevel, h, Smooth01((toLedge - LedgeFlat) / (LedgeEased - LedgeFlat)));
        var log = local - logFrom;
        float lx = Vector2.Dot(log, logWay) / logRun, lq = Mathf.Abs(log.x * logWay.y - log.y * logWay.x);
        if (lx > -0.1f && lx < 1.1f && lq < LogEased)
        {
            float w = (1f - Smooth01((lq - LogHalf) / (LogEased - LogHalf))) * Smooth01((lx + 0.1f) / 0.1f) * (1f - Smooth01((lx - 1f) / 0.1f));
            h = Mathf.Lerp(h, Mathf.Lerp(logLow, logHigh, Mathf.Clamp01(lx)), w);
        }
        return h;
    }
}

public readonly struct IslandExtent
{
    public readonly Vector2 centre;
    public readonly float radius, stretch, turn, rough, reefAt, peak;

    public IslandExtent(Vector2 centre, float radius, float stretch, float turn, float rough, float reefAt, float peak)
    {
        this.centre = centre;
        this.radius = radius;
        this.stretch = stretch;
        this.turn = turn;
        this.rough = rough;
        this.reefAt = reefAt;
        this.peak = peak;
    }

    public float ShoreRadius => radius > 0f ? radius : reefAt;

    public float LandReach => radius * stretch * (1f + rough);

    public Vector2 Local(Vector2 xz)
    {
        var d = xz - centre;
        float ct = Mathf.Cos(turn), st = Mathf.Sin(turn);
        return new Vector2((d.x * ct + d.y * st) / stretch, -d.x * st + d.y * ct);
    }
}

public struct VillageRoof
{
    public Vector2 at;
    public float turn, wide, deep, foot, eaves, top;
    public Color colour;
}
