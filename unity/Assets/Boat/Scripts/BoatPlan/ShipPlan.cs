using System.Collections.Generic;
using UnityEngine;

// The ship's plan (B260, D21; the user: "three layers of decks: the inside base where the rowers are, the main deck above that where you've got the masts, stairs that go up to the back upper deck where the wheel is, and the front has a cabin with beds inside and portholes, and an upper deck on the front with a bowsprit"): her hull's lines, each level as plain shapes (the lower deck with the oar ports and the rowing places, the main deck with the masts and the hatch down, the stern room under the wheel deck with the windows in the flat stern, the cabin under the fore deck with its beds and portholes), the stairs, doors, rails, masts, yards, crow's nest, rope ladders, the pole over the bow and the wheel, and her weight part by part; BoatDesign.Ship takes its hull, weight and masts from it. In the hull's frame (HullPlan): +z forward, +x to starboard, +y up, the gunwale's middle at y = 0. ShipPlanTests (core) hold its rules; tools/measure/boats/ship-plan.py draws it.
public static class ShipPlan
{
    public const float Length = 28f, Breadth = 7f, Depth = 4.6f, KeelDepth = 0.5f, KeelLength = 0.8f, Squareness = 3.4f, Ends = 1.2f, Sheer = 0.4f, Transom = 0.25f;
    public const float Wall = 0.15f, DeckThick = 0.2f, Rail = 1f, Tall = 1.8f, Eye = 1.62f, Headroom = 1.95f, Walkway = 0.9f;
    public const float MainDeck = -0.6f, LowerDeck = MainDeck - DeckThick - 2f, ForeDeck = MainDeck + 2f + DeckThick, WheelDeck = MainDeck + 2.6f + DeckThick;
    public const float Waterline = -2.9f, Draft = Depth + KeelDepth + Waterline;
    public const float Stern = -Length * 0.5f, Bow = Length * 0.5f, Break = -8.5f, Forecastle = 8.4f, CabinEnd = 12.5f, ForeDeckEnd = 13.2f;
    public const float LowerAft = Break, LowerFore = Forecastle, BilgeBelow = 0.3f;
    public const float Rise = 0.2f, Going = 0.22f, Steepest = 40f, StairWidth = 0.9f, DoorHigh = 2f;
    public const float SeaAhead = 140f, SightFan = 15f, LadderLean = 30f;
    public const float GangwayPort = 2.5f, GangwayPortHalf = 0.45f;
    public const float PortHigh = 0.3f, PortWide = 0.25f, PortsFrom = -6.6f, PortSpacing = 1.2f, OarLength = 5.4f;
    public const int PortsASide = 12;
    public const float WheelAt = -11f, WheelAxle = 1.1f, WheelDiameter = 0.9f, HelmBehind = 0.65f, WheelTurnsOver = 1.25f, WheelHeldAt = 30f, WheelFace = 0.05f;
    public const int WheelSpokes = 8;
    public const float NestHigh = 18.3f, NestRadius = 1.3f, NestMast = 0.45f, SailFoot = 2.6f, MastSpread = 6f, MastForward = 0.75f;
    public const float Water = 1025f, Wood = 600f;

    public enum Deck { Lower, Main, Wheel, Fore, Nest }

    public readonly struct Box
    {
        public readonly float xMin, zMin, xMax, zMax;

        public Box(float xMin, float zMin, float xMax, float zMax)
        {
            this.xMin = xMin;
            this.zMin = zMin;
            this.xMax = xMax;
            this.zMax = zMax;
        }

        public float MiddleX => (xMin + xMax) * 0.5f;
        public float MiddleZ => (zMin + zMax) * 0.5f;
        public float Narrow => Mathf.Min(xMax - xMin, zMax - zMin);
        public bool Holds(float x, float z) => x >= xMin && x <= xMax && z >= zMin && z <= zMax;
    }

    public sealed class Room
    {
        public string name;
        public Deck deck;
        public float floor, ceiling, aft, fore;
        public bool Open => float.IsPositiveInfinity(ceiling);
        public float Clear => ceiling - floor;
        public readonly List<Box> blocks = new List<Box>();
        public readonly List<Vector3> rounds = new List<Vector3>();
        public readonly List<(string name, Vector3 at)> places = new List<(string, Vector3)>();
    }

    public readonly struct Stair
    {
        public readonly string name;
        public readonly Room below, above;
        public readonly Vector3 foot, head;
        public readonly int risers;
        public readonly float width;

        public Stair(string name, Room below, Room above, Vector3 foot, Vector3 head, int risers, float width = StairWidth)
        {
            this.name = name;
            this.below = below;
            this.above = above;
            this.foot = foot;
            this.head = head;
            this.risers = risers;
            this.width = width;
        }

        public float Rise => (head.y - foot.y) / risers;
        public float Run => Flat(head - foot).magnitude;
        public float Going => Run / (risers - 1);
        public float Pitch => Mathf.Atan2(Rise, Going) * Mathf.Rad2Deg;
        public Vector3 Way => Flat(head - foot).normalized;
        public Vector3 Below => foot - Way * 0.5f;
        public Vector3 Above => head + Way * 0.5f;
        public Vector3 Tread(int k) => foot + Way * (Going * k) + Vector3.up * (Rise * (k + 1));
        public Box Footprint
        {
            get
            {
                var side = new Vector3(Way.z, 0f, -Way.x) * (width * 0.5f);
                var a = foot + side; var b = foot - side; var c = head + side; var d = head - side;
                return new Box(Mathf.Min(Mathf.Min(a.x, b.x), Mathf.Min(c.x, d.x)), Mathf.Min(Mathf.Min(a.z, b.z), Mathf.Min(c.z, d.z)),
                    Mathf.Max(Mathf.Max(a.x, b.x), Mathf.Max(c.x, d.x)), Mathf.Max(Mathf.Max(a.z, b.z), Mathf.Max(c.z, d.z)));
            }
        }
    }

    public readonly struct Door
    {
        public readonly string name;
        public readonly Room one, other;
        public readonly float x, z, width, high;

        public Door(string name, Room one, Room other, float x, float z, float width, float high)
        {
            this.name = name;
            this.one = one;
            this.other = other;
            this.x = x;
            this.z = z;
            this.width = width;
            this.high = high;
        }

        public Vector3 Side(Room r) => new Vector3(x, r.floor, z + (r.aft >= z - 0.01f ? 0.5f : -0.5f));
    }

    public sealed class Mast
    {
        public string name;
        public int index;
        public float z, diameter, truck, shrouds, bracedShort;
        public float Foot => HullPlan.BottomAt(Lines, z) + 0.3f;
        public (float high, float length)[] yards;
        public float Deck => MainDeck;
        public float Height => truck - MainDeck;
        public float Cap => yards[1].high + CapOverYard;
        public float TopZ => z - diameter * TopSet;
        public float TopDiameter => diameter * TopSet;

        public bool RoundAt(float y, out float at, out float across)
        {
            bool low = y < Cap;
            at = low ? z : TopZ;
            across = low ? diameter : TopDiameter;
            return y < truck;
        }
    }

    public readonly struct Ladder
    {
        public readonly Mast mast;
        public readonly float side;
        public readonly Vector3 foot, head, stand;

        public Ladder(Mast mast, float side, Vector3 foot, Vector3 head, Vector3 stand)
        {
            this.mast = mast;
            this.side = side;
            this.foot = foot;
            this.head = head;
            this.stand = stand;
        }

        public float Lean => Vector3.Angle(head - foot, Vector3.up);
    }

    public readonly struct Opening
    {
        public readonly string name;
        public readonly Vector3 middle;
        public readonly float wide, high;
        public readonly bool round;

        public Opening(string name, Vector3 middle, float wide, float high, bool round)
        {
            this.name = name;
            this.middle = middle;
            this.wide = wide;
            this.high = high;
            this.round = round;
        }

        public float Sill => middle.y - high * 0.5f;
    }

    public readonly struct Part
    {
        public readonly string name;
        public readonly float mass, high;

        public Part(string name, float mass, float high)
        {
            this.name = name;
            this.mass = mass;
            this.high = high;
        }
    }

    public static readonly BoatDesign Lines = new BoatDesign
    {
        name = "Ship's lines",
        length = Length,
        beam = Breadth,
        depth = Depth,
        sectionSquareness = Squareness,
        endSharpness = Ends,
        sheer = Sheer,
        transom = Transom,
        keelDepth = KeelDepth,
        keelLength = KeelLength,
        deckBelow = -MainDeck,
    };

    public static float Inside(float z, float y) => HullPlan.HalfWidthAt(Lines, z, y) - Wall;

    public static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);

    public static readonly Room LowerDeckRoom = new Room { name = "lower deck", deck = Deck.Lower, floor = LowerDeck, ceiling = MainDeck - DeckThick, aft = LowerAft, fore = LowerFore };
    public static readonly Room MainDeckRoom = new Room { name = "main deck", deck = Deck.Main, floor = MainDeck, ceiling = float.PositiveInfinity, aft = Break, fore = Forecastle };
    public static readonly Room SternRoom = new Room { name = "stern room", deck = Deck.Main, floor = MainDeck, ceiling = WheelDeck - DeckThick, aft = Stern + Wall, fore = Break };
    public static readonly Room Cabin = new Room { name = "cabin", deck = Deck.Main, floor = MainDeck, ceiling = ForeDeck - DeckThick, aft = Forecastle, fore = CabinEnd };
    public static readonly Room WheelDeckRoom = new Room { name = "wheel deck", deck = Deck.Wheel, floor = WheelDeck, ceiling = float.PositiveInfinity, aft = Stern + Wall, fore = Break };
    public static readonly Room ForeDeckRoom = new Room { name = "fore deck", deck = Deck.Fore, floor = ForeDeck, ceiling = float.PositiveInfinity, aft = Forecastle, fore = ForeDeckEnd };

    public static readonly Room[] Rooms = { LowerDeckRoom, MainDeckRoom, SternRoom, Cabin, WheelDeckRoom, ForeDeckRoom };

    public static readonly Mast[] Masts =
    {
        new Mast { name = "main mast", index = 0, z = MastForward, diameter = 0.65f, shrouds = -2.2f, bracedShort = 37f, truck = MainDeck + 21f, yards = new[] { (MainDeck + 10f, 13f), (MainDeck + 17.5f, 9.5f) } },
        new Mast { name = "fore mast", index = 1, z = MastForward + MastSpread, diameter = 0.6f, shrouds = -2.0f, bracedShort = 37f, truck = MainDeck + 18.5f, yards = new[] { (MainDeck + 8.8f, 11.6f), (MainDeck + 15.4f, 8.6f) } },
        new Mast { name = "mizzen mast", index = 2, z = MastForward - MastSpread, diameter = 0.55f, shrouds = -1.3f, bracedShort = 28f, truck = MainDeck + 16f, yards = new[] { (MainDeck + 7.8f, 10.2f), (MainDeck + 13.6f, 7.6f) } },
    };

    public static Mast MainMast => Masts[0];
    public const float CapOverYard = 0.4f, TopSet = 0.6f, NestLean = 0.95f, UnderTheNest = 0.5f;
    public static float NestFloor => MainDeck + NestHigh;
    public static Vector3 NestEye => new Vector3(0f, NestFloor + Eye, MainMast.z + NestLean);

    public static float MadeFastAt(Mast m, float high) => m == MainMast ? Mathf.Min(high, NestFloor - UnderTheNest) : high;

    public static readonly Vector3[] RowingPlaces = { new Vector3(0f, LowerDeck, 2.4f), new Vector3(0f, LowerDeck, 4.9f), new Vector3(0f, LowerDeck, -7.4f) };
    public const float SeatWide = 1.6f, SeatDeep = 0.9f;

    public static readonly Vector3 Wheel = new Vector3(0f, WheelDeck + WheelAxle, WheelAt);
    public static readonly Vector3 Helm = new Vector3(0f, WheelDeck, WheelAt - HelmBehind);
    public static readonly Vector3 ChartTable = Helm + new Vector3(1.3f, 0f, -0.6f);
    public static readonly Vector3 Navigator = ChartTable + new Vector3(0f, 0f, 1.1f);
    public static readonly Vector3 WheelHub = Wheel - Vector3.forward * WheelFace;
    public static readonly Vector3 Peg = new Vector3(0.42f, WheelDeck + WheelAxle - 0.35f, WheelAt + 0.12f);

    public const float BlockInboard = 0.12f;

    public static Vector3 SheetBlock(BoatDesign d, Vector3 clew)
    {
        float z = Mathf.Clamp(clew.z, Break + 0.5f, Forecastle - 0.5f), top = MainDeck + Rail;
        float half = HullPlan.HalfWidthAt(d, z, top) - BlockInboard;
        return new Vector3(clew.x < 0f ? -half : half, top, z);
    }

    public static float WheelTurn(float rudder, float most) => -rudder / most * WheelTurnsOver * 360f;

    public static Vector3 WheelGrip(float turn)
    {
        float a = WheelHeldAt * Mathf.Deg2Rad;
        return WheelHub + new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * (WheelDiameter * 0.5f);
    }

    public static Vector3 WheelGripBy(Vector3 shoulder)
    {
        var at = WheelGrip(0f);
        return shoulder.x < 0f ? new Vector3(-at.x, at.y, at.z) : at;
    }

    public static Vector3 HelmEye => Helm + Vector3.up * Eye;

    public static readonly Vector3 BowspritHeel = new Vector3(0f, ForeDeck + 0.3f, 12.2f);
    public static readonly Vector3 BowspritTip = BowspritHeel + Quaternion.Euler(-14f, 0f, 0f) * Vector3.forward * 9f;
    public const float BowspritDiameter = 0.35f;

    public const float HatchAft = -3.9f, HatchHalf = 0.6f;
    public static readonly Stair Hatch = new Stair("the hatch down", LowerDeckRoom, MainDeckRoom, new Vector3(0f, LowerDeck, HatchAft + 2.42f), new Vector3(0f, MainDeck, HatchAft), 12);
    public static float HatchFore => Hatch.foot.z + 0.4f;

    public static readonly Stair[] Stairs = MakeStairs();

    public static readonly Door[] Doors =
    {
        new Door("the stern room's door", MainDeckRoom, SternRoom, 0f, Break, 0.9f, DoorHigh),
        new Door("the cabin's door", MainDeckRoom, Cabin, 0f, Forecastle, 0.9f, DoorHigh),
    };

    public static readonly Ladder[] Ladders = MakeLadders();

    public static readonly Opening[] SternWindows =
    {
        new Opening("stern window", new Vector3(-1.35f, MainDeck + 1.4f, Stern), 0.55f, 0.8f, false),
        new Opening("stern window", new Vector3(-0.45f, MainDeck + 1.4f, Stern), 0.55f, 0.8f, false),
        new Opening("stern window", new Vector3(0.45f, MainDeck + 1.4f, Stern), 0.55f, 0.8f, false),
        new Opening("stern window", new Vector3(1.35f, MainDeck + 1.4f, Stern), 0.55f, 0.8f, false),
    };

    public static readonly Opening[] Portholes = MakePortholes();

    public static readonly Box[] Beds = { Bed(-1f), Bed(1f) };

    static Box Bed(float side)
    {
        float wall = Inside(BedFore, MainDeck + BedLow), near = wall - BedWide;
        return side < 0f ? new Box(-wall, BedFore - BedLong, -near, BedFore) : new Box(near, BedFore - BedLong, wall, BedFore);
    }

    public const float BedLow = 0.45f, BedHigh = 1.35f, BedFore = 11.3f, BedLong = 1.9f, BedWide = 0.8f;

    public static IEnumerable<Vector3> OarPorts()
    {
        for (int k = 0; k < PortsASide; k++)
        {
            float z = PortsFrom + k * PortSpacing, y = LowerDeck + PortRise;
            float x = HullPlan.HalfWidthAt(Lines, z, y);
            yield return new Vector3(-x, y, z);
            yield return new Vector3(x, y, z);
        }
    }

    public const float OarInboard = 1.6f, BladeDeep = 0.25f, BladeArea = 0.2f, BladeHigh = 0.5f, PlacePower = 24000f;

    public static IEnumerable<Vector3> OarBlades()
    {
        foreach (var p in OarPorts())
        {
            float outboard = OarLength - OarInboard, drop = p.y - (Waterline - BladeDeep);
            float reach = Mathf.Sqrt(Mathf.Max(0f, outboard * outboard - drop * drop));
            yield return new Vector3(p.x + Mathf.Sign(p.x) * reach, Waterline - BladeDeep, p.z);
        }
    }

    public static IEnumerable<(Vector3 a, Vector3 b)> Rails()
    {
        foreach (var r in Sides(Break, Forecastle, MainDeck + Rail)) yield return r;
        foreach (var r in Sides(Stern, Break, WheelDeck + Rail)) yield return r;
        foreach (var r in Sides(Forecastle, Bow, ForeDeck + Rail)) yield return r;
        float sternHalf = HullPlan.HalfWidth(Lines, Stern);
        yield return (new Vector3(-sternHalf, WheelDeck + Rail, Stern), new Vector3(sternHalf, WheelDeck + Rail, Stern));
        foreach (var r in Across(Break, WheelDeck + Rail, WheelStairs())) yield return r;
        foreach (var r in Across(Forecastle, ForeDeck + Rail, ForeStairs())) yield return r;
        float top = MainDeck + Rail;
        yield return (new Vector3(-HatchHalf, top, HatchAft), new Vector3(-HatchHalf, top, HatchFore));
        yield return (new Vector3(HatchHalf, top, HatchAft), new Vector3(HatchHalf, top, HatchFore));
        yield return (new Vector3(-HatchHalf, top, HatchFore), new Vector3(HatchHalf, top, HatchFore));
        for (int k = 0; k < 16; k++)
        {
            float a = k / 16f * Mathf.PI * 2f, b = (k + 1) / 16f * Mathf.PI * 2f;
            var m = new Vector3(0f, NestFloor + Rail, MainMast.z);
            yield return (m + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * NestRadius, m + new Vector3(Mathf.Cos(b), 0f, Mathf.Sin(b)) * NestRadius);
        }
    }

    static IEnumerable<(Vector3 a, Vector3 b)> Sides(float from, float to, float top)
    {
        const int n = 8;
        for (int k = 0; k < n; k++)
        {
            float z0 = Mathf.Lerp(from, to, k / (float)n), z1 = Mathf.Lerp(from, to, (k + 1) / (float)n);
            float w0 = HullPlan.HalfWidth(Lines, z0), w1 = HullPlan.HalfWidth(Lines, z1);
            yield return (new Vector3(-w0, top, z0), new Vector3(-w1, top, z1));
            yield return (new Vector3(w0, top, z0), new Vector3(w1, top, z1));
        }
    }

    static IEnumerable<(Vector3 a, Vector3 b)> Across(float z, float top, IEnumerable<Stair> gaps)
    {
        float half = HullPlan.HalfWidth(Lines, z);
        var cuts = new List<(float from, float to)>();
        foreach (var s in gaps) cuts.Add((s.head.x - s.width * 0.5f, s.head.x + s.width * 0.5f));
        cuts.Sort((p, q) => p.from.CompareTo(q.from));
        float at = -half;
        foreach (var (from, to) in cuts)
        {
            yield return (new Vector3(at, top, z), new Vector3(from, top, z));
            at = to;
        }
        yield return (new Vector3(at, top, z), new Vector3(half, top, z));
    }

    public static IEnumerable<Stair> WheelStairs()
    {
        foreach (var s in Stairs) if (s.above == WheelDeckRoom) yield return s;
    }

    public static IEnumerable<Stair> ForeStairs()
    {
        foreach (var s in Stairs) if (s.above == ForeDeckRoom) yield return s;
    }

    static Stair[] MakeStairs()
    {
        var list = new List<Stair> { Hatch };
        foreach (float side in new[] { -1f, 1f })
        {
            string name = side < 0f ? "port" : "starboard";
            list.Add(new Stair($"the {name} stair to the wheel deck", MainDeckRoom, WheelDeckRoom, new Vector3(side * WheelStairOut, MainDeck, WheelStairFoot), new Vector3(side * WheelStairOut, WheelDeck, Break), 15));
            list.Add(new Stair($"the {name} stair to the fore deck", MainDeckRoom, ForeDeckRoom, new Vector3(side * 1.85f, MainDeck, Forecastle - 2.75f), new Vector3(side * 1.85f, ForeDeck, Forecastle), 12));
        }
        return list.ToArray();
    }

    static Ladder[] MakeLadders()
    {
        var list = new List<Ladder>();
        foreach (var m in Masts)
            foreach (float side in new[] { -1f, 1f })
            {
                float z = m.z + m.shrouds;
                float half = HullPlan.HalfWidth(Lines, z);
                var foot = new Vector3(side * half, MainDeck + Rail, z);
                var head = m == MainMast ? NestHead(side, z) : MastHead(m, foot);
                float standZ = z < WheelStairFoot && z > Break ? WheelStairFoot + StandOffTheStair : z;
                list.Add(new Ladder(m, side, foot, head, new Vector3(side * (Inside(standZ, MainDeck) - 0.5f), MainDeck, standZ)));
            }
        return list.ToArray();
    }

    public const float LadderUnderTop = 0.12f, LadderOnMast = 0.04f, LadderUnderYard = 0.4f, WheelStairOut = 1.85f, WheelStairFoot = Break + 3.5f, StandOffTheStair = 0.5f;

    static Vector3 NestHead(float side, float footZ)
    {
        var m = MainMast;
        var way = new Vector2(side * 1f, (footZ - m.z) * 0.6f).normalized;
        float r = NestRadius - 0.05f;
        return new Vector3(way.x * r, NestFloor - LadderUnderTop, m.z + way.y * r);
    }

    static Vector3 MastHead(Mast m, Vector3 foot)
    {
        var way = new Vector2(foot.x, foot.z - m.z).normalized;
        float r = m.diameter * 0.5f + LadderOnMast;
        return new Vector3(way.x * r, m.yards[0].high - LadderUnderYard, m.z + way.y * r);
    }

    static Opening[] MakePortholes()
    {
        var list = new List<Opening>();
        foreach (float z in new[] { 9.6f, 10.8f })
            foreach (float side in new[] { -1f, 1f })
                list.Add(new Opening("porthole", new Vector3(side * HullPlan.HalfWidthAt(Lines, z, MainDeck + 1.45f), MainDeck + 1.45f, z), 0.35f, 0.35f, true));
        return list.ToArray();
    }

    static ShipPlan()
    {
        foreach (var m in Masts)
        {
            LowerDeckRoom.rounds.Add(new Vector3(0f, m.diameter * 0.5f, m.z));
            MainDeckRoom.rounds.Add(new Vector3(0f, m.diameter * 0.5f, m.z));
        }
        foreach (var s in Stairs)
        {
            var f = s.Footprint;
            if (s.below == LowerDeckRoom) LowerDeckRoom.blocks.Add(f);
            else s.below.blocks.Add(f);
            s.below.places.Add((s.name + ", its foot", s.Below));
            s.above.places.Add((s.name + ", its head", s.Above));
        }
        MainDeckRoom.blocks.Add(new Box(-HatchHalf, HatchAft, HatchHalf, HatchFore));
        foreach (var d in Doors)
        {
            d.one.places.Add((d.name, d.Side(d.one)));
            d.other.places.Add((d.name, d.Side(d.other)));
        }
        foreach (var p in RowingPlaces)
        {
            LowerDeckRoom.blocks.Add(new Box(-SeatWide * 0.5f, p.z - SeatDeep * 0.5f, SeatWide * 0.5f, p.z + SeatDeep * 0.5f));
            LowerDeckRoom.places.Add(("a rowing place's side", new Vector3(SeatWide * 0.5f + 0.5f, LowerDeck, p.z)));
        }
        WheelDeckRoom.blocks.Add(new Box(-0.3f, WheelAt - 0.15f, 0.3f, WheelAt + 0.35f));
        WheelDeckRoom.places.Add(("the wheel", Helm));
        WheelDeckRoom.places.Add(("the navigator's place", Navigator));
        foreach (var l in Ladders) MainDeckRoom.places.Add(($"the {l.mast.name}'s rope ladder", l.stand));
        foreach (var b in Beds)
        {
            Cabin.blocks.Add(b);
            Cabin.places.Add(("a bed", new Vector3(b.MiddleX > 0f ? b.xMin - 0.5f : b.xMax + 0.5f, MainDeck, b.MiddleZ)));
        }
        ForeDeckRoom.blocks.Add(new Box(-0.25f, BowspritHeel.z - 0.3f, 0.25f, ForeDeckEnd));
        ForeDeckRoom.places.Add(("the pole over the bow", new Vector3(0f, ForeDeck, BowspritHeel.z - 0.8f)));
        SternRoom.places.Add(("the stern windows", new Vector3(0f, MainDeck, Stern + 1f)));
        foreach (var p in Portholes) Cabin.places.Add(("under a porthole", new Vector3(0f, MainDeck, p.middle.z)));
    }

    public static float SailArea(Mast m)
    {
        var (courseHigh, course) = m.yards[0];
        var (topHigh, top) = m.yards[1];
        return course * (courseHigh - (MainDeck + SailFoot)) + (course + top) * 0.5f * (topHigh - courseHigh);
    }

    public static float SailCentre(Mast m)
    {
        var (courseHigh, course) = m.yards[0];
        var (topHigh, top) = m.yards[1];
        float foot = MainDeck + SailFoot, h = topHigh - courseHigh;
        float a1 = course * (courseHigh - foot), a2 = (course + top) * 0.5f * h;
        float y1 = (courseHigh + foot) * 0.5f, y2 = courseHigh + h * (course + 2f * top) / (3f * (course + top));
        return (a1 * y1 + a2 * y2) / (a1 + a2);
    }

    public static float SailAreaAll
    {
        get
        {
            float sum = 0f;
            foreach (var m in Masts) sum += SailArea(m);
            return sum;
        }
    }

    public static float SailHeight
    {
        get
        {
            float sum = 0f, moment = 0f;
            foreach (var m in Masts)
            {
                sum += SailArea(m);
                moment += SailArea(m) * SailCentre(m);
            }
            return moment / sum;
        }
    }

    static float Spar(float length, float diameter, float taper) => Wood * Mathf.PI * diameter * diameter * 0.25f * length * taper;

    public const float Mass = 143000f, MassOf247 = 14000f, WaveDragOf247 = 0.008f;

    public static readonly Part[] Weights = MakeWeights();

    static Part[] MakeWeights()
    {
        var list = new List<Part>
        {
            new Part("hull: planking, frames and keel", 46000f, -2.3f),
            new Part("the lower deck's floor and beams", 6000f, LowerDeck - 0.1f),
            new Part("the main deck and its beams", 13500f, MainDeck - 0.1f),
            new Part("bulwarks and rails", 2500f, MainDeck + 0.5f),
            new Part("the stern room, the cabin and the decks over them", 8000f, MainDeck + 1.6f),
            new Part("beds, doors, windows, the wheel", 1500f, MainDeck + 1f),
            new Part("rigging, rope ladders and the furled sails", 3000f, MainDeck + 9f),
            new Part("stores, water, anchors and their cable", 6000f, LowerDeck - 0.6f),
        };
        foreach (var m in Masts)
        {
            float length = m.truck - m.Foot;
            list.Add(new Part(m.name, Spar(length, m.diameter, 0.75f), m.Foot + length * 0.42f));
            foreach (var (high, l) in m.yards) list.Add(new Part($"the {m.name}'s yard at {high - MainDeck:0.0} m", Spar(l, m.diameter * 0.45f, 0.8f), high));
        }
        list.Add(new Part("the pole over the bow", Spar((BowspritTip - BowspritHeel).magnitude, BowspritDiameter, 0.8f), (BowspritHeel.y + BowspritTip.y) * 0.5f));
        list.Add(new Part("one of the crew, counted in the design", BoatWeight.CrewMass, MainDeck + BoatWeight.CrewHigh));
        float rest = 0f;
        foreach (var p in list) rest += p.mass;
        list.Add(new Part("ballast: stone along the bottom", Mass - rest, HullPlan.BottomAt(Lines, 0f) + 0.35f));
        return list.ToArray();
    }

    public static float CentreOfMass
    {
        get
        {
            float sum = 0f, moment = 0f;
            foreach (var p in Weights)
            {
                sum += p.mass;
                moment += p.mass * p.high;
            }
            return moment / sum;
        }
    }

    public static BoatDesign Lined(BoatDesign d)
    {
        d.length = Length;
        d.beam = Breadth;
        d.depth = Depth;
        d.sectionSquareness = Squareness;
        d.endSharpness = Ends;
        d.sheer = Sheer;
        d.transom = Transom;
        d.keelDepth = KeelDepth;
        d.keelLength = KeelLength;
        d.deckBelow = -MainDeck;
        d.levels = true;
        d.summedInWater = true;
        d.mass = Mass;
        d.centreOfMassHeight = CentreOfMass + Depth;
        d.sailArea = SailAreaAll * SailCut;
        d.sailHeight = SailHeight;
        d.masts = Masts.Length;
        d.mastForward = MastForward;
        d.mastSpread = MastSpread;
        d.planingDrag = WaveDragOf247 * MassOf247 / Mass;
        d.slipsAcross = SlipsAcross;
        d.rudderArea = RudderArea;
        d.seaAnchorArea = SeaAnchorArea;
        d.seaAnchorLine = SeaAnchorLine;
        d.windage = Windage;
        d.windageAhead = WindageAhead;
        d.pumpStroke = PumpStroke;
        d.centreOfMassHeight -= BallastLower;
        d.sailLean = SailLean;
        d.ports = new List<Vector3>(PortSills()).ToArray();
        d.portArea = PortHigh * PortWide;
        d.portLeak = PortLeak;
        d.portsShutThemselves = PortsShutThemselves;
        d.mastStrength = d.MastStrength * MastHolds;
        d.waterline = WaterlineOf(d);
        d.speedWall = SpeedWall;
        d.oarBlades = new List<Vector3>(OarBlades()).ToArray();
        d.bladeArea = BladeArea;
        d.bladeHigh = BladeHigh;
        d.placePower = PlacePower;
        d.fins = LateralPlane(d);
        return d;
    }

    public const int PlaneStrips = 14;
    public const float BallastLower = 0.6f, PortLeak = 1f, MastHolds = 1f;
    public const float SailLean = 0.55f, PortRise = 1.4f, SailCut = 0.96f;
    public static readonly float[] PlannedKnots = { 13.5f, 13.9f, 14.2f };
    public const float PlannedWithin = 0.05f;
    public const bool PortsShutThemselves = true;

    public static IEnumerable<Vector3> PortSills()
    {
        foreach (var p in OarPorts()) yield return p + Vector3.down * PortHigh * 0.5f;
    }
    public const float SpeedWall = 0.2f;

    public static float WaterlineOf(BoatDesign d)
    {
        float aft = 0f, fore = 0f;
        for (float z = -d.length * 0.5f; z <= d.length * 0.5f; z += 0.05f)
            if (Waterline > HullPlan.BottomAt(d, z))
            {
                if (aft == 0f) aft = z;
                fore = z;
            }
        return fore - aft;
    }
    public const float SlipsAcross = 1f;
    public const float RudderArea = 2.4f, SeaAnchorArea = 14f, SeaAnchorLine = 70f, Windage = 120f, PumpStroke = 0.12f;
    public const float WindageAhead = Windage * Breadth / Length;

    public static float UnderAt(BoatDesign d, float z) => Fin.UnderAt(d, Waterline, z);

    public static Fin[] LateralPlane(BoatDesign d) => Fin.LateralPlane(d, Waterline, PlaneStrips);
}
