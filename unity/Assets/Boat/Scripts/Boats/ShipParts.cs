using System.Collections.Generic;
using UnityEngine;

// The ship's parts (B268, D21, D18): every piece B261 draws and stands on, worked out from her plan (ShipPlan) as building-kit parts, each with its look, shape, place, size and turn in the hull's frame (+z forward, +x to starboard, +y up, the gunwale's middle at y = 0): the keel, the curved stem and the sternpost; the hull's planks in strakes that follow her lines, their top (the sheer) sweeping up toward the bow and the stern, with two wales and the castles' sides above it; the flat stern's planks round its windows and their frames; the decks' boards with a waterway along each side and a collar round each mast, the beams under them; the stairs' treads, stringers and hand rails; the hatch's coaming; turned rail posts and rails along every open edge; the walls and doors of the stern room, the cabin and the lower deck; portholes and oar ports; the masts, yards and furled sails, the crow's nest, the rope ladders' ropes and rungs, the pole over the bow, the wheel on its stand and a flag at each mast's top. Beside them, the shapes a walker meets: each floor, each wall and rail, and the openings. ShipPartsTests (core) hold its rules; tools/measure/boats/ship-plan.py parts draws it.
public static class ShipParts
{
    public enum Kind
    {
        Keel, Stem, Sternpost, Strake, Wale, CastleSide, Transom, Board, Waterway, Collar, Beam, Tread, Stringer, HandRail, Coaming,
        Post, Rail, Cap, Wall, DoorFrame, Door, Window, WindowFrame, Porthole, PortholeFrame, OarPort, OarPortFrame,
        Mast, Yard, FurledSail, NestFloor, NestRim, Bowsprit, LadderRope, Rung, WheelStand, Wheel, Spoke, Flag, Oar, Blade,
        BedFrame, Mattress, Blanket, Pillow, Lantern,
        Chest, Cask, Hoop, Table, Bench, Coil, Sack, Hammock, Deadeye, Lanyard, Block, Lashing, Ceiling, Frame, Strap,
    }

    public enum Shape { Box, Round, Turned, Ring, Cloth, Tapered, Pointed, Band, Hewn, Torus, Blade, Cask }

    public readonly struct Part
    {
        public readonly Kind kind;
        public readonly KitLook look;
        public readonly Shape shape;
        public readonly Vector3 at, size;
        public readonly Quaternion turn;
        public readonly string owner;
        readonly Vector3[] cut;
        public readonly bool backButted, foreButted;

        public Part(Kind kind, KitLook look, Shape shape, Vector3 at, Vector3 size, Quaternion turn, string owner, Vector3[] cut = null, bool backButted = false, bool foreButted = false)
        {
            this.cut = cut;
            this.backButted = backButted;
            this.foreButted = foreButted;
            this.kind = kind;
            this.look = look;
            this.shape = shape;
            this.at = at;
            this.size = size;
            this.turn = turn;
            this.owner = owner;
        }

        public Vector3 Right => turn * Vector3.right;
        public Vector3 Up => turn * Vector3.up;
        public Vector3 Forward => turn * Vector3.forward;

        public int Triangles => Cost(shape);

        public bool Cut => cut != null;

        public Part Butted(bool back, bool fore) => new Part(kind, look, shape, at, size, turn, owner, cut, backButted || back, foreButted || fore);

        public Vector3[] Corners()
        {
            if (cut != null) return (Vector3[])cut.Clone();
            var c = new Vector3[8];
            var r = Right * (size.x * 0.5f);
            var u = Up * (size.y * 0.5f);
            var f = Forward * (size.z * 0.5f);
            for (int i = 0; i < 8; i++) c[i] = at + ((i & 1) == 0 ? -r : r) + ((i & 2) == 0 ? -u : u) + ((i & 4) == 0 ? -f : f);
            return c;
        }
    }

    public sealed class Floor
    {
        public string name;
        public ShipPlan.Deck deck;
        public float y, aft, fore, centreZ = float.NaN, radius;
        public System.Func<float, float> half;
        public readonly List<ShipPlan.Box> holes = new List<ShipPlan.Box>();
        public bool Round => !float.IsNaN(centreZ);
        public float HalfAt(float z) => Round ? Mathf.Sqrt(Mathf.Max(0f, radius * radius - (z - centreZ) * (z - centreZ))) : half(z);
        public bool Holds(float x, float z)
        {
            if (z < aft || z > fore || Mathf.Abs(x) > HalfAt(z)) return false;
            foreach (var h in holes) if (h.Holds(x, z)) return false;
            return true;
        }
    }

    public readonly struct Wall
    {
        public readonly string name;
        public readonly Vector2 a, b;
        public readonly float bottom, top;
        public readonly bool rail;

        public Wall(string name, Vector2 a, Vector2 b, float bottom, float top, bool rail)
        {
            this.name = name;
            this.a = a;
            this.b = b;
            this.bottom = bottom;
            this.top = top;
            this.rail = rail;
        }

        public float Distance(Vector2 p)
        {
            var ab = b - a;
            float t = ab.sqrMagnitude > 1e-8f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) : 0f;
            return (p - (a + ab * t)).magnitude;
        }
    }

    public enum OpeningKind { Door, Hatch, Window, Porthole, OarPort, Gangway }

    public readonly struct Opening
    {
        public readonly string name;
        public readonly OpeningKind kind;
        public readonly Vector3 middle;
        public readonly float wide, high;

        public Opening(string name, OpeningKind kind, Vector3 middle, float wide, float high)
        {
            this.name = name;
            this.kind = kind;
            this.middle = middle;
            this.wide = wide;
            this.high = high;
        }
    }

    public const int Strakes = 16, WaleLow = 10, WaleHigh = 13;
    public const float StrakeThick = 0.08f, WaleThick = 0.2f, WaleProud = 0.1f, PlankStep = 1f, CastlePlank = 0.3f;
    public const float SweepPower = 3f, SweepFrom = 0f, BulwarkHigh = 0.45f, CastleRise = 0.35f, ForeRise = 0.5f;
    public const float BoardPitch = 0.2f, BoardGap = 0.01f, BoardThick = 0.06f, BoardLongest = 6f, WaterwayWide = 0.3f, WaterwayThick = 0.085f, WaterwayStep = 0.012f, RimProud = 0.01f, RimStep = 0.008f, TransomInto = 0.008f, Inset = 0.008f, JambSunk = 0.006f, SashIn = 0.01f;
    public const float BeamHigh = 0.14f, BeamWide = 0.18f, BeamEvery = 1f;
    public const float PostEvery = 0.3f, PostThick = 0.08f, PostHigh = 0.55f, RailThick = 0.1f, CapWide = 0.14f, CapThick = 0.05f, RailFloorHigh = 0.9f;
    public const float TreadThick = 0.05f, StringerDeep = 0.25f, StringerThick = 0.06f, CoamingHigh = 0.25f, CoamingThick = 0.1f;
    public const float CeilingThick = 0.035f, RibWide = 0.15f, RibProud = 0.07f, RibStep = 0.6f;
    public static readonly ShipPlan.Room[] Lined = { ShipPlan.LowerDeckRoom, ShipPlan.SternRoom, ShipPlan.Cabin };
    public const float WallBoard = 0.25f, WallThick = 0.05f, DoorThick = 0.05f, FrameThick = 0.08f;
    public const float RungEvery = 0.38f, LadderWide = 0.6f, RopeThick = 0.035f, RungThick = 0.03f;
    public const float FlagLong = 1.4f, FlagHigh = 0.8f, Keel = 0.3f, KeelEnds = 0.25f, StemThick = 0.32f, StemDeep = 0.35f;
    public const int BudgetTriangles = 68000;

    public static int Cost(Shape s) => s switch
    {
        Shape.Box => 12,
        Shape.Round => 28,
        Shape.Turned => 44,
        Shape.Ring => 128,
        Shape.Cloth => 16,
        Shape.Tapered => 92,
        Shape.Pointed => 76,
        Shape.Band => 32,
        Shape.Hewn => 176,
        Shape.Torus => 120,
        Shape.Blade => 92,
        Shape.Cask => 72,
        _ => 12,
    };

    static BoatDesign D => ShipPlan.Lines;

    public static float Half(float z) => HullPlan.HalfWidth(D, z);

    public static float Sheer(float z)
    {
        float low = ShipPlan.MainDeck + BulwarkHigh;
        float end = z < SweepFrom ? ShipPlan.WheelDeck + 0.3f : ShipPlan.ForeDeck + 0.3f;
        float reach = z < SweepFrom ? SweepFrom - ShipPlan.Stern : ShipPlan.Bow - SweepFrom;
        float t = Mathf.Clamp01(Mathf.Abs(z - SweepFrom) / reach);
        return low + (end - low) * Mathf.Pow(t, SweepPower);
    }

    public static float CastleTop(float z)
    {
        if (z <= ShipPlan.Break)
        {
            float t = (ShipPlan.Break - z) / (ShipPlan.Break - ShipPlan.Stern);
            return ShipPlan.WheelDeck + BulwarkHigh + CastleRise * t * t;
        }
        if (z >= ShipPlan.Forecastle)
        {
            float t = (z - ShipPlan.Forecastle) / (ShipPlan.Bow - ShipPlan.Forecastle);
            return ShipPlan.ForeDeck + BulwarkHigh + ForeRise * t * t;
        }
        return Sheer(z);
    }

    public static float SideTop(float z) => Mathf.Max(Sheer(z), CastleTop(z));

    public static float RailTop(float z) => SideTop(z) + PostHigh;

    public static readonly List<Part> All = new List<Part>();
    public static readonly List<Floor> Floors = new List<Floor>();
    public static readonly List<Wall> Walls = new List<Wall>();
    public static readonly List<Opening> Openings = new List<Opening>();

    static ShipParts()
    {
        Hull();
        Ribs();
        SternFace();
        Decks();
        StairsAndHatch();
        Rails();
        RoomWalls();
        Ports();
        Beds();
        LanternsHung();
        Rig();
        Nest();
        Ladders();
        WheelAndPole();
        All.AddRange(StoresAboard.Parts());
        ButtEnds();
    }

    static void ButtEnds()
    {
        var backs = new Dictionary<string, int>();
        for (int i = 0; i < All.Count; i++)
            if (All[i].Cut) backs[EndKey(All[i].Corners(), 0)] = i;
        for (int i = 0; i < All.Count; i++)
        {
            if (!All[i].Cut || !backs.TryGetValue(EndKey(All[i].Corners(), 4), out int j) || j == i) continue;
            All[i] = All[i].Butted(false, true);
            All[j] = All[j].Butted(true, false);
        }
    }

    static string EndKey(Vector3[] c, int from)
    {
        var keys = new List<string>();
        for (int k = from; k < from + 4; k++) keys.Add(Mathf.RoundToInt(c[k].x * 1000f) + "," + Mathf.RoundToInt(c[k].y * 1000f) + "," + Mathf.RoundToInt(c[k].z * 1000f));
        keys.Sort(string.CompareOrdinal);
        return string.Join(";", keys);
    }

    static void Add(Kind kind, KitLook look, Shape shape, Vector3 at, Vector3 size, Quaternion turn, string owner) =>
        All.Add(new Part(kind, look, shape, at, size, turn, owner));

    static void Between(Kind kind, KitLook look, Shape shape, Vector3 a, Vector3 b, float wide, float high, string owner, Vector3 up, bool inset = false)
    {
        if (inset) { wide -= Inset; high -= Inset; }
        var along = b - a;
        if (along.sqrMagnitude < 1e-6f) return;
        var way = along.normalized;
        if (Mathf.Abs(Vector3.Dot(way, up.normalized)) > 0.99f) up = Mathf.Abs(way.z) < 0.9f ? Vector3.forward : Vector3.right;
        Add(kind, look, shape, (a + b) * 0.5f, new Vector3(wide, high, along.magnitude), Quaternion.LookRotation(way, up), owner);
    }

    static Vector2 SectionAt(float z, float g, float top)
    {
        const int n = 48;
        float bottom = HullPlan.BottomAt(D, z), hullTop = HullPlan.TopAt(D, z);
        var pts = new Vector2[n + 1];
        for (int i = 0; i <= n; i++)
        {
            float s = i / (float)n, y = bottom + (top - bottom) * (1f - (1f - s) * (1f - s));
            pts[i] = new Vector2(y >= hullTop ? Half(z) : HullPlan.HalfWidthAt(D, z, y), y);
        }
        pts[0] = new Vector2(0f, bottom);
        float total = 0f;
        var run = new float[n + 1];
        for (int i = 1; i <= n; i++) run[i] = total += (pts[i] - pts[i - 1]).magnitude;
        float want = g * total;
        for (int i = 1; i <= n; i++)
            if (run[i] >= want)
            {
                float k = (want - run[i - 1]) / Mathf.Max(run[i] - run[i - 1], 1e-6f);
                return Vector2.Lerp(pts[i - 1], pts[i], k);
            }
        return pts[n];
    }

    static IEnumerable<(float z0, float z1)> Steps(float from, float to, float step)
    {
        int n = Mathf.Max(1, Mathf.CeilToInt((to - from) / step));
        for (int i = 0; i < n; i++) yield return (from + (to - from) * i / n, from + (to - from) * (i + 1) / n);
    }

    static IEnumerable<(float z0, float z1, bool castle)> Spans(float from, float to, float step)
    {
        foreach (var (z0, z1) in Steps(from, ShipPlan.Break, step)) yield return (z0, z1, true);
        foreach (var (z0, z1) in Steps(ShipPlan.Break, ShipPlan.Forecastle, step)) yield return (z0, z1, false);
        foreach (var (z0, z1) in Steps(ShipPlan.Forecastle, to, step)) yield return (z0, z1, true);
    }

    public const float PortholeCut = 0.8f;

    static void Plank(Kind kind, float side, Vector2 lo0, Vector2 hi0, float z0, Vector2 lo1, Vector2 hi1, float z1, float thick, float proud, string owner)
    {
        float line = ShipPlan.Waterline + ShipMesh.WetAbove;
        float wa = Mathf.Clamp01((line - lo0.y) / Mathf.Max(hi0.y - lo0.y, 1e-6f)), wb = Mathf.Clamp01((line - lo1.y) / Mathf.Max(hi1.y - lo1.y, 1e-6f));
        if ((wa > 0.02f && wa < 0.98f) || (wb > 0.02f && wb < 0.98f))
        {
            Vector2 ma = Vector2.Lerp(lo0, hi0, wa), mb = Vector2.Lerp(lo1, hi1, wb);
            if (wa > 0.02f || wb > 0.02f) Plank(kind, side, lo0, ma, z0, lo1, mb, z1, thick, proud, owner);
            if (wa < 0.98f || wb < 0.98f) Plank(kind, side, ma, hi0, z0, mb, hi1, z1, thick, proud, owner);
            return;
        }
        foreach (var o in ShipPlan.Portholes)
        {
            if (Mathf.Sign(o.middle.x) != side) continue;
            float half = o.wide * 0.5f * PortholeCut;
            float za = Mathf.Max(z0, o.middle.z - half), zb = Mathf.Min(z1, o.middle.z + half);
            if (zb <= za) continue;
            float ta = (za - z0) / (z1 - z0), tb = (zb - z0) / (z1 - z0);
            Vector2 loA = Vector2.Lerp(lo0, lo1, ta), hiA = Vector2.Lerp(hi0, hi1, ta), loB = Vector2.Lerp(lo0, lo1, tb), hiB = Vector2.Lerp(hi0, hi1, tb);
            float yLo = o.middle.y - half, yHi = o.middle.y + half;
            if (Mathf.Max(hiA.y, hiB.y) <= yLo || Mathf.Min(loA.y, loB.y) >= yHi) continue;
            if (za > z0 + 1e-3f) Plank(kind, side, lo0, hi0, z0, loA, hiA, za, thick, proud, owner);
            float SAt(Vector2 lo, Vector2 hi, float y) => Mathf.Clamp01((y - lo.y) / Mathf.Max(hi.y - lo.y, 1e-4f));
            float aLo = SAt(loA, hiA, yLo), bLo = SAt(loB, hiB, yLo), aHi = SAt(loA, hiA, yHi), bHi = SAt(loB, hiB, yHi);
            if (aLo > 0.02f || bLo > 0.02f) PlankPiece(kind, side, loA, Vector2.Lerp(loA, hiA, aLo), za, loB, Vector2.Lerp(loB, hiB, bLo), zb, thick, proud, owner);
            if (aHi < 0.98f || bHi < 0.98f) PlankPiece(kind, side, Vector2.Lerp(loA, hiA, aHi), hiA, za, Vector2.Lerp(loB, hiB, bHi), hiB, zb, thick, proud, owner);
            if (zb < z1 - 1e-3f) Plank(kind, side, loB, hiB, zb, lo1, hi1, z1, thick, proud, owner);
            return;
        }
        PlankPiece(kind, side, lo0, hi0, z0, lo1, hi1, z1, thick, proud, owner);
    }

    static void PlankPiece(Kind kind, float side, Vector2 lo0, Vector2 hi0, float z0, Vector2 lo1, Vector2 hi1, float z1, float thick, float proud, string owner)
    {
        PlankEnds(kind, side, new Vector3(side * lo0.x, lo0.y, z0), new Vector3(side * hi0.x, hi0.y, z0), new Vector3(side * lo1.x, lo1.y, z1), new Vector3(side * hi1.x, hi1.y, z1), thick, proud, owner);
    }

    static void PlankEnds(Kind kind, float side, Vector3 a0, Vector3 b0, Vector3 a1, Vector3 b1, float thick, float proud, string owner)
    {
        var m0 = (a0 + b0) * 0.5f;
        var m1 = (a1 + b1) * 0.5f;
        var forward = (m1 - m0).normalized;
        var across = ((b0 - a0) + (b1 - a1)) * 0.5f;
        var outward = Vector3.Cross(across, forward).normalized;
        if (outward.x * side < 0f) outward = -outward;
        var up = Vector3.Cross(forward, outward).normalized;
        if (Vector3.Dot(up, across) < 0f) up = -up;
        var at = (m0 + m1) * 0.5f + outward * (proud - thick * 0.5f);
        var turn = Quaternion.LookRotation(forward, up);
        float outer = Vector3.Dot(turn * Vector3.right, outward) > 0f ? 1f : -1f;
        var n0 = SkinOut(a0, b0, side);
        var n1 = SkinOut(a1, b1, side);
        var cut = new Vector3[8];
        for (int i = 0; i < 8; i++)
        {
            bool fore = (i & 4) != 0, high = (i & 2) != 0, isOuter = ((i & 1) != 0 ? 1f : -1f) == outer;
            var p = fore ? (high ? b1 : a1) : (high ? b0 : a0);
            cut[i] = p + (fore ? n1 : n0) * (isOuter ? proud : proud - thick);
        }
        All.Add(new Part(kind, kind == Kind.Ceiling ? KitLook.FreshPlank : KitLook.Tarred, Shape.Box, at, new Vector3(thick, across.magnitude, (m1 - m0).magnitude), turn, owner, cut));
        if (kind != Kind.Ceiling && LinedTo(a0, b0, a1, b1) is float top)
        {
            if (Mathf.Max(b0.y, b1.y) > top + 0.005f) (b0, b1) = (Clipped(a0, b0, top), Clipped(a1, b1, top));
            PlankEnds(Kind.Ceiling, side, a0, b0, a1, b1, CeilingThick, proud - thick, "the hull's ceiling");
        }
    }

    static Vector3 Clipped(Vector3 low, Vector3 high, float top) => high.y <= top || high.y - low.y < 1e-4f ? high : Vector3.Lerp(low, high, Mathf.Clamp01((top - low.y) / (high.y - low.y)));

    static float? LinedTo(Vector3 a0, Vector3 b0, Vector3 a1, Vector3 b1)
    {
        float z = (a0.z + a1.z) * 0.5f, low = Mathf.Min(Mathf.Min(a0.y, b0.y), Mathf.Min(a1.y, b1.y)), high = Mathf.Max(Mathf.Max(a0.y, b0.y), Mathf.Max(a1.y, b1.y));
        foreach (var r in Lined)
        {
            float top = r.ceiling + ShipPlan.DeckThick;
            if (z > r.aft && z < r.fore && high > r.floor && Mathf.Max(a0.y, a1.y) < top - 0.02f) return top;
        }
        return null;
    }

    public static float InsideFace(float z, float y) => (y >= HullPlan.TopAt(D, z) ? Half(z) : HullPlan.HalfWidthAt(D, z, y)) - StrakeThick - CeilingThick;

    static void Ribs()
    {
        foreach (var r in Lined)
        {
            float first = ShipPlan.PortsFrom + (r == ShipPlan.LowerDeckRoom ? 0.5f : 0f) * ShipPlan.PortSpacing;
            for (float z = first + Mathf.Ceil((r.aft + 0.3f - first) / ShipPlan.PortSpacing) * ShipPlan.PortSpacing; z < r.fore - 0.3f; z += ShipPlan.PortSpacing)
                foreach (float side in new[] { -1f, 1f })
                {
                    int n = Mathf.Max(1, Mathf.CeilToInt((r.ceiling - r.floor) / RibStep));
                    for (int i = 0; i < n; i++)
                    {
                        float y0 = r.floor + (r.ceiling - r.floor) * i / n, y1 = r.floor + (r.ceiling - r.floor) * (i + 1) / n;
                        var a = new Vector3(side * (InsideFace(z, y0) - RibProud * 0.5f), y0, z);
                        var b = new Vector3(side * (InsideFace(z, y1) - RibProud * 0.5f), y1, z);
                        Between(Kind.Frame, KitLook.Tarred, Shape.Box, a - (b - a).normalized * 0.02f, b + (b - a).normalized * 0.02f, RibWide, RibProud, "the hull's frames", Vector3.right * side, i % 2 == 1);
                    }
                }
        }
    }

    public static Vector2[] Skin(float z)
    {
        if (z < ShipPlan.Stern || z > ShipPlan.Bow - 0.35f) return null;
        float top = Sheer(z);
        var points = new Vector2[Strakes + 1];
        for (int k = 0; k <= Strakes; k++) points[k] = SectionAt(z, k / (float)Strakes, top);
        return points;
    }

    public static float SkinHalf(Vector2[] skin, float y)
    {
        if (skin == null || y < skin[0].y || y > skin[skin.Length - 1].y) return float.NaN;
        for (int k = 1; k < skin.Length; k++)
            if (skin[k].y >= y)
            {
                float t = (y - skin[k - 1].y) / Mathf.Max(skin[k].y - skin[k - 1].y, 1e-6f);
                return Mathf.Lerp(skin[k - 1].x, skin[k].x, t);
            }
        return float.NaN;
    }

    static Vector3 AtStem(float y, float side)
    {
        const int n = 64;
        var prev = StemLine(0f);
        if (y <= prev.y) return new Vector3(side * StemThick * 0.5f, y, prev.z - StemDeep * 0.4f);
        for (int i = 1; i <= n; i++)
        {
            var next = StemLine(i / (float)n);
            if (next.y >= y)
            {
                float k = (y - prev.y) / Mathf.Max(next.y - prev.y, 1e-6f);
                return new Vector3(side * StemThick * 0.5f, y, Mathf.Lerp(prev.z, next.z, k) - StemDeep * 0.4f);
            }
            prev = next;
        }
        return new Vector3(side * StemThick * 0.5f, y, prev.z - StemDeep * 0.4f);
    }

    static Vector3 StemLine(float t)
    {
        float keelFore = ShipPlan.Length * 0.5f * ShipPlan.KeelLength;
        var heel = new Vector3(0f, HullPlan.BottomAt(D, keelFore) - KeelEnds * 0.5f, keelFore);
        var bend = new Vector3(0f, HullPlan.BottomAt(D, keelFore) - KeelEnds * 0.5f, ShipPlan.Bow + 0.6f);
        var head = new Vector3(0f, CastleTop(ShipPlan.Bow) + 0.35f, ShipPlan.Bow + 0.25f);
        return (1f - t) * (1f - t) * heel + 2f * (1f - t) * t * bend + t * t * head;
    }

    static Vector3 SkinOut(Vector3 lo, Vector3 hi, float side)
    {
        var n = new Vector3(hi.y - lo.y, lo.x - hi.x, 0f);
        if (n.sqrMagnitude < 1e-10f) return new Vector3(side, 0f, 0f);
        n.Normalize();
        return n.x * side - n.y < 0f ? -n : n;
    }

    static void Hull()
    {
        const string owner = "the hull";
        float end = ShipPlan.Bow - 0.35f;
        foreach (float side in new[] { -1f, 1f })
            foreach (var (z0, z1, castle) in Spans(ShipPlan.Stern, end, PlankStep))
            {
                float t0 = Sheer(z0), t1 = Sheer(z1);
                for (int k = 0; k < Strakes; k++)
                {
                    var lo0 = SectionAt(z0, k / (float)Strakes, t0);
                    var hi0 = SectionAt(z0, (k + 1) / (float)Strakes, t0);
                    var lo1 = SectionAt(z1, k / (float)Strakes, t1);
                    var hi1 = SectionAt(z1, (k + 1) / (float)Strakes, t1);
                    bool wale = k == WaleLow || k == WaleHigh;
                    if (z1 >= end - 0.01f)
                    {
                        PlankEnds(wale ? Kind.Wale : Kind.Strake, side, new Vector3(side * lo0.x, lo0.y, z0), new Vector3(side * hi0.x, hi0.y, z0), AtStem(lo1.y, side), AtStem(hi1.y, side), wale ? WaleThick : StrakeThick, wale ? WaleProud : 0f, owner);
                        continue;
                    }
                    Plank(wale ? Kind.Wale : Kind.Strake, side, lo0, hi0, z0, lo1, hi1, z1, wale ? WaleThick : StrakeThick, wale ? WaleProud : 0f, owner);
                }
                for (int j = 0; castle; j++)
                {
                    float l0 = t0 + j * CastlePlank, l1 = t1 + j * CastlePlank;
                    float u0 = Mathf.Min(l0 + CastlePlank, CastleTop(z0)), u1 = Mathf.Min(l1 + CastlePlank, CastleTop(z1));
                    if (u0 - l0 < 0.02f && u1 - l1 < 0.02f) break;
                    u0 = Mathf.Max(u0, l0 + 0.02f);
                    u1 = Mathf.Max(u1, l1 + 0.02f);
                    Plank(Kind.CastleSide, side, new Vector2(Half(z0), l0), new Vector2(Half(z0), u0), z0, new Vector2(Half(z1), l1), new Vector2(Half(z1), u1), z1, StrakeThick, 0f, owner);
                }
            }

        float keelAft = -ShipPlan.Length * 0.5f * ShipPlan.KeelLength, keelFore = -keelAft;
        int keelPiece = 0;
        foreach (var (z0, z1) in Steps(keelAft, keelFore, PlankStep))
        {
            float d0 = KeelDepthAt(z0, keelFore), d1 = KeelDepthAt(z1, keelFore);
            var a = new Vector3(0f, HullPlan.BottomAt(D, z0) - d0 * 0.5f, z0);
            var b = new Vector3(0f, HullPlan.BottomAt(D, z1) - d1 * 0.5f, z1);
            Between(Kind.Keel, KitLook.Tarred, Shape.Box, a, b + (b - a).normalized * 0.02f, Keel, (d0 + d1) * 0.5f, owner, Vector3.up, keelPiece++ % 2 == 1);
        }

        Vector3 Bez(float t) => StemLine(t);
        const int stemPieces = 10;
        for (int i = 0; i < stemPieces; i++) Between(Kind.Stem, KitLook.Tarred, Shape.Box, Bez(i / (float)stemPieces), Bez((i + 1) / (float)stemPieces) + (Bez((i + 1) / (float)stemPieces) - Bez(i / (float)stemPieces)).normalized * 0.03f, StemThick, StemDeep, owner, Vector3.right, i % 2 == 1);

        var sternFoot = new Vector3(0f, HullPlan.BottomAt(D, keelAft) - KeelEnds * 0.5f, keelAft);
        var sternBottom = new Vector3(0f, HullPlan.BottomAt(D, ShipPlan.Stern), ShipPlan.Stern - 0.05f);
        Between(Kind.Sternpost, KitLook.Tarred, Shape.Box, sternFoot, sternBottom, StemThick, StemDeep, owner, Vector3.right);
    }

    static float KeelDepthAt(float z, float keelFore)
    {
        float t = Mathf.Clamp01(Mathf.Abs(z) / keelFore);
        return Mathf.Lerp(ShipPlan.KeelDepth, KeelEnds, t * t);
    }

    public static float SternHalfAt(float y) => y >= HullPlan.TopAt(D, ShipPlan.Stern) ? Half(ShipPlan.Stern) : HullPlan.HalfWidthAt(D, ShipPlan.Stern, y);

    static void SternFace()
    {
        const string owner = "the flat stern";
        float z = ShipPlan.Stern - 0.04f, bottom = HullPlan.BottomAt(D, ShipPlan.Stern), top = CastleTop(ShipPlan.Stern);
        const float high = 0.25f;
        int row = 0;
        for (float y = bottom; y < top - 0.01f; y += high, row++)
        {
            float into = (row % 2) * TransomInto;
            float y1 = Mathf.Min(y + high, top), mid = (y + y1) * 0.5f;
            float half = SternHalfAt(Mathf.Min(mid, y1));
            var cuts = new List<(float from, float to)>();
            foreach (var w in ShipPlan.SternWindows)
                if (mid > w.middle.y - w.high * 0.5f - FrameThick && mid < w.middle.y + w.high * 0.5f + FrameThick)
                    cuts.Add((w.middle.x - w.wide * 0.5f - (FrameThick - SashIn) + into, w.middle.x + w.wide * 0.5f + (FrameThick - SashIn) - into));
            cuts.Sort((p, q) => p.from.CompareTo(q.from));
            float at = -half + into;
            foreach (var (from, to) in cuts)
            {
                if (from > at) Add(Kind.Transom, KitLook.Tarred, Shape.Box, new Vector3((at + from) * 0.5f, mid, z), new Vector3(from - at, y1 - y, StrakeThick), Quaternion.identity, owner);
                at = Mathf.Max(at, to);
            }
            if (half - into > at) Add(Kind.Transom, KitLook.Tarred, Shape.Box, new Vector3((at + half - into) * 0.5f, mid, z), new Vector3(half - into - at, y1 - y, StrakeThick), Quaternion.identity, owner);
        }
        Between(Kind.Sternpost, KitLook.Tarred, Shape.Box, new Vector3(0f, bottom, ShipPlan.Stern - 0.1f), new Vector3(0f, top + 0.2f, ShipPlan.Stern - 0.1f), StemThick, 0.12f, owner, Vector3.forward);
        foreach (var w in ShipPlan.SternWindows)
        {
            var m = new Vector3(w.middle.x, w.middle.y, z);
            Add(Kind.Window, KitLook.Opening, Shape.Box, m, new Vector3(w.wide + SashIn, w.high + SashIn, 0.02f), Quaternion.identity, owner);
            float side = FrameThick - SashIn, hw = w.wide * 0.5f + side * 0.5f, hh = w.high * 0.5f + FrameThick * 0.5f;
            Add(Kind.WindowFrame, KitLook.FreshPlank, Shape.Box, m + new Vector3(0f, hh, -0.03f), new Vector3(w.wide + side * 2f, FrameThick, 0.1f), Quaternion.identity, owner);
            Add(Kind.WindowFrame, KitLook.FreshPlank, Shape.Box, m + new Vector3(0f, -hh, -0.03f), new Vector3(w.wide + side * 2f, FrameThick, 0.1f), Quaternion.identity, owner);
            Add(Kind.WindowFrame, KitLook.FreshPlank, Shape.Box, m + new Vector3(-hw, 0f, -0.03f), new Vector3(side, w.high, 0.1f), Quaternion.identity, owner);
            Add(Kind.WindowFrame, KitLook.FreshPlank, Shape.Box, m + new Vector3(hw, 0f, -0.03f), new Vector3(side, w.high, 0.1f), Quaternion.identity, owner);
            Add(Kind.WindowFrame, KitLook.FreshPlank, Shape.Box, m + new Vector3(0f, 0f, -0.03f), new Vector3(0.04f, w.high, 0.06f), Quaternion.identity, owner);
            Openings.Add(new Opening(w.name, OpeningKind.Window, w.middle, w.wide, w.high));
        }
    }

    public static float CollarHalf(float diameter) => Mathf.Ceil((diameter * 0.5f + 0.05f) / BoardPitch - 1e-4f) * BoardPitch + BoardGap * 0.5f;

    static Floor HullFloor(string name, ShipPlan.Deck deck, float y, float aft, float fore) => new Floor
    {
        name = name,
        deck = deck,
        y = y,
        aft = aft,
        fore = fore,
        half = z => y >= HullPlan.TopAt(D, z) ? Half(z) - ShipPlan.Wall : ShipPlan.Inside(z, y),
    };

    static void Decks()
    {
        var lower = HullFloor("lower deck", ShipPlan.Deck.Lower, ShipPlan.LowerDeck, ShipPlan.LowerAft, ShipPlan.LowerFore);
        var main = HullFloor("main deck", ShipPlan.Deck.Main, ShipPlan.MainDeck, ShipPlan.Stern + ShipPlan.Wall, ShipPlan.CabinEnd);
        main.holes.Add(new ShipPlan.Box(-ShipPlan.HatchHalf, ShipPlan.HatchAft, ShipPlan.HatchHalf, ShipPlan.HatchFore));
        var wheel = HullFloor("wheel deck", ShipPlan.Deck.Wheel, ShipPlan.WheelDeck, ShipPlan.Stern + ShipPlan.Wall, ShipPlan.Break);
        var fore = HullFloor("fore deck", ShipPlan.Deck.Fore, ShipPlan.ForeDeck, ShipPlan.Forecastle, ShipPlan.ForeDeckEnd);
        var nest = new Floor { name = "crow's nest", deck = ShipPlan.Deck.Nest, y = ShipPlan.NestFloor, centreZ = ShipPlan.MainMast.z, radius = ShipPlan.NestRadius, aft = ShipPlan.MainMast.z - ShipPlan.NestRadius, fore = ShipPlan.MainMast.z + ShipPlan.NestRadius };
        Floors.AddRange(new[] { lower, main, wheel, fore, nest });
        foreach (var f in Floors)
        {
            var collars = new List<ShipPlan.Box>();
            foreach (var m in ShipPlan.Masts)
                if (m.z > f.aft && m.z < f.fore && (f.deck == ShipPlan.Deck.Lower || f.deck == ShipPlan.Deck.Main || (f.Round && m == ShipPlan.MainMast)))
                {
                    float h = CollarHalf(m.diameter);
                    var box = new ShipPlan.Box(-h, m.z - h, h, m.z + h);
                    collars.Add(box);
                    Add(Kind.Collar, KitLook.Sealed, Shape.Box, new Vector3(0f, f.y - BoardThick * 0.5f + 0.01f, m.z), new Vector3(h * 2f, BoardThick + 0.02f, h * 2f), Quaternion.identity, m.name);
                }
            Boards(f, collars);
            if (!f.Round)
            {
                Waterways(f);
                BeamsUnder(f);
            }
        }
    }

    static void Boards(Floor f, List<ShipPlan.Box> collars)
    {
        string owner = f.name;
        float widest = 0f;
        for (float z = f.aft; z <= f.fore; z += 0.1f) widest = Mathf.Max(widest, f.HalfAt(z));
        int lanes = Mathf.CeilToInt(widest / BoardPitch);
        var cutsBy = new List<ShipPlan.Box>(f.holes);
        cutsBy.AddRange(collars);
        for (int lane = -lanes; lane < lanes; lane++)
        {
            float x0 = lane * BoardPitch, x1 = x0 + BoardPitch;
            float inner = Mathf.Min(Mathf.Abs(x0), Mathf.Abs(x1)), outer = Mathf.Max(Mathf.Abs(x0), Mathf.Abs(x1));
            const float dz = 0.01f;
            float runFrom = float.NaN;
            var runs = new List<(float from, float to)>();
            for (float z = f.aft; z <= f.fore + dz * 0.5f; z += dz)
            {
                float zc = Mathf.Min(z, f.fore), h = f.HalfAt(zc);
                bool fits = f.Round ? inner <= h : inner <= h - WaterwayWide + 0.05f && outer <= h + 0.02f;
                foreach (var c in cutsBy) if (c.zMin < zc && c.zMax > zc && c.xMin < x1 - BoardGap && c.xMax > x0 + BoardGap) fits = false;
                if (fits && float.IsNaN(runFrom)) runFrom = zc;
                if (!fits && !float.IsNaN(runFrom)) { runs.Add((runFrom, zc - dz)); runFrom = float.NaN; }
            }
            if (!float.IsNaN(runFrom)) runs.Add((runFrom, f.fore));
            foreach (var (from, to) in runs)
            {
                float a = SnapToCut(from, cutsBy, x0, x1, f.aft, true), b = SnapToCut(to, cutsBy, x0, x1, f.fore, false);
                float stagger = ((lane % 3) + 3) % 3 * 2f;
                var joints = new List<float> { a };
                for (float j = f.aft + stagger + BoardLongest; j < b - 0.5f; j += BoardLongest) if (j > a + 0.5f) joints.Add(j);
                joints.Add(b);
                for (int k = 0; k + 1 < joints.Count; k++)
                {
                    float s = joints[k] + (k > 0 ? BoardGap * 0.5f : 0f), e = joints[k + 1] - (k + 2 < joints.Count ? BoardGap * 0.5f : 0f);
                    if (e - s < 0.02f) continue;
                    Add(Kind.Board, KitLook.WornPlank, Shape.Box, new Vector3((x0 + x1) * 0.5f, f.y - BoardThick * 0.5f, (s + e) * 0.5f), new Vector3(BoardPitch - BoardGap, BoardThick, e - s), Quaternion.identity, owner);
                }
            }
        }
    }

    static float SnapToCut(float z, List<ShipPlan.Box> cuts, float x0, float x1, float end, bool start)
    {
        if (Mathf.Abs(z - end) < 0.015f) return end;
        foreach (var c in cuts)
        {
            if (!(c.xMin < x1 - BoardGap && c.xMax > x0 + BoardGap)) continue;
            if (start && Mathf.Abs(z - c.zMax) < 0.015f) return c.zMax;
            if (!start && Mathf.Abs(z - c.zMin) < 0.015f) return c.zMin;
        }
        return z;
    }

    static void Waterways(Floor f)
    {
        foreach (float side in new[] { -1f, 1f })
        {
            int piece = 0;
            foreach (var (z0, z1) in Steps(f.aft, f.fore, 0.5f))
            {
                float h0 = f.HalfAt(z0), h1 = f.HalfAt(z1);
                float mid0 = h0 - WaterwayWide * 0.5f + 0.015f, mid1 = h1 - WaterwayWide * 0.5f + 0.015f;
                float thick = WaterwayThick - (piece % 2) * WaterwayStep, lower = (piece++ % 2) * WaterwayStep * 0.5f;
                var a = new Vector3(side * mid0, f.y - thick * 0.5f + 0.01f - lower, z0);
                var b = new Vector3(side * mid1, f.y - thick * 0.5f + 0.01f - lower, z1);
                var way = (b - a).normalized;
                float stretch = 0.02f + (WaterwayWide + 0.03f) * Mathf.Abs(mid1 - mid0) / Mathf.Max(z1 - z0, 1e-3f);
                Add(Kind.Waterway, KitLook.Sealed, Shape.Box, (a + b) * 0.5f, new Vector3(WaterwayWide + 0.03f, thick, (b - a).magnitude + stretch), Quaternion.LookRotation(way, Vector3.up), f.name);
            }
        }
    }

    static void BeamsUnder(Floor f)
    {
        foreach (var (z0, _) in Steps(f.aft + 0.3f, f.fore - 0.3f, BeamEvery))
        {
            float z = z0, half = f.HalfAt(z), y = f.y - BoardThick - BeamHigh * 0.5f;
            var cuts = new List<(float, float)>();
            foreach (var h in f.holes) if (z > h.zMin - BeamWide && z < h.zMax + BeamWide) cuts.Add((h.xMin, h.xMax));
            foreach (var m in ShipPlan.Masts) if (Mathf.Abs(z - m.z) < m.diameter * 0.5f + BeamWide) cuts.Add((-m.diameter * 0.5f - 0.02f, m.diameter * 0.5f + 0.02f));
            float at = -half;
            cuts.Sort();
            foreach (var (from, to) in cuts)
            {
                if (from > at) Add(Kind.Beam, KitLook.Pole, Shape.Box, new Vector3((at + from) * 0.5f, y, z), new Vector3(from - at, BeamHigh, BeamWide), Quaternion.identity, f.name);
                at = Mathf.Max(at, to);
            }
            if (half > at) Add(Kind.Beam, KitLook.Pole, Shape.Box, new Vector3((at + half) * 0.5f, y, z), new Vector3(half - at, BeamHigh, BeamWide), Quaternion.identity, f.name);
        }
    }

    static void StairsAndHatch()
    {
        foreach (var s in ShipPlan.Stairs)
        {
            var side = new Vector3(s.Way.z, 0f, -s.Way.x);
            for (int k = 0; k + 1 < s.risers; k++)
            {
                var t = s.Tread(k);
                Add(Kind.Tread, KitLook.FreshPlank, Shape.Box, t - Vector3.up * (TreadThick * 0.5f) + s.Way * 0.02f, new Vector3(s.width, TreadThick, s.Going + 0.04f), Quaternion.LookRotation(s.Way, Vector3.up), s.name);
            }
            foreach (float k in new[] { -1f, 1f })
            {
                var off = side * (k * (s.width * 0.5f + StringerThick * 0.5f));
                Between(Kind.Stringer, KitLook.FreshPlank, Shape.Box, s.foot + off + Vector3.up * (StringerDeep * 0.3f), s.head + off + Vector3.up * (StringerDeep * 0.3f - 0.05f), StringerThick, StringerDeep, s.name, Vector3.up);
                var railOff = side * (k * (s.width * 0.5f + StringerThick * 0.5f));
                var lowTop = s.foot + railOff + Vector3.up * (s.Rise + ShipPlan.Rail);
                var highTop = s.head + railOff + Vector3.up * ShipPlan.Rail;
                Between(Kind.HandRail, KitLook.Sealed, Shape.Round, lowTop, highTop, RailThick * 0.7f, RailThick * 0.7f, s.name, Vector3.up);
                Between(Kind.Post, KitLook.FreshPlank, Shape.Turned, s.foot + railOff + Vector3.up * s.Rise, lowTop, PostThick, PostThick, s.name, Vector3.forward);
                int posts = Mathf.Max(1, Mathf.FloorToInt(s.Run / 1.2f));
                for (int i = 1; i < posts; i++)
                {
                    float u = i / (float)posts;
                    var foot = Vector3.Lerp(s.foot + Vector3.up * s.Rise, s.head, u) + railOff;
                    Between(Kind.Post, KitLook.FreshPlank, Shape.Turned, foot, foot + Vector3.up * ShipPlan.Rail, PostThick, PostThick, s.name, Vector3.forward);
                }
            }
        }
        float y = ShipPlan.MainDeck, h = ShipPlan.HatchHalf, a = ShipPlan.HatchAft, f = ShipPlan.HatchFore;
        const string hatch = "the hatch down";
        Add(Kind.Coaming, KitLook.Sealed, Shape.Box, new Vector3(-h - CoamingThick * 0.5f, y + CoamingHigh * 0.5f, (a + f) * 0.5f), new Vector3(CoamingThick, CoamingHigh, f - a), Quaternion.identity, hatch);
        Add(Kind.Coaming, KitLook.Sealed, Shape.Box, new Vector3(h + CoamingThick * 0.5f, y + CoamingHigh * 0.5f, (a + f) * 0.5f), new Vector3(CoamingThick, CoamingHigh, f - a), Quaternion.identity, hatch);
        Add(Kind.Coaming, KitLook.Sealed, Shape.Box, new Vector3(0f, y + CoamingHigh * 0.5f, f + CoamingThick * 0.5f), new Vector3(h * 2f + CoamingThick * 2f, CoamingHigh, CoamingThick), Quaternion.identity, hatch);
        Openings.Add(new Opening(hatch, OpeningKind.Hatch, new Vector3(0f, y, (a + f) * 0.5f), h * 2f, f - a));
    }

    static void RailRun(string name, IList<Vector3> feet, IList<float> tops, float floor, bool posts = true, float skipNearX = -1f, bool endPosts = true)
    {
        for (int i = 0; i + 1 < feet.Count; i++)
        {
            var a = feet[i];
            var b = feet[i + 1];
            var ta = new Vector3(a.x, tops[i], a.z);
            var tb = new Vector3(b.x, tops[i + 1], b.z);
            var ext = (tb - ta).normalized * 0.03f;
            Between(Kind.Rail, KitLook.Sealed, Shape.Box, ta - ext, tb + ext, RailThick, RailThick * 0.8f, name, Vector3.up, i % 2 == 1);
            Walls.Add(new Wall(name, new Vector2(a.x, a.z), new Vector2(b.x, b.z), floor, Mathf.Min(tops[i], tops[i + 1]), true));
            if (!posts) continue;
            float len = new Vector2(b.x - a.x, b.z - a.z).magnitude;
            int n = Mathf.Max(1, Mathf.CeilToInt(len / PostEvery));
            for (int k = i == 0 ? 0 : 1; k <= n; k++)
            {
                float u = k / (float)n;
                var foot = Vector3.Lerp(a, b, u);
                if (skipNearX >= 0f && Mathf.Abs(foot.x) < skipNearX) continue;
                if (!endPosts && ((i == 0 && k == 0) || (i + 2 == feet.Count && k == n))) continue;
                float top = Mathf.Lerp(tops[i], tops[i + 1], u) - RailThick * 0.4f;
                if (top - foot.y < 0.05f) continue;
                Between(Kind.Post, KitLook.FreshPlank, Shape.Turned, foot, new Vector3(foot.x, top, foot.z), PostThick, PostThick, name, Vector3.forward);
            }
        }
    }

    static void Rails()
    {
        float end = ShipPlan.Bow - 0.45f;
        foreach (float side in new[] { -1f, 1f })
        {
            string name = side < 0f ? "the port rail" : "the starboard rail";
            SideRun(name, side, ShipPlan.Stern + 0.06f, ShipPlan.Break, ShipPlan.WheelDeck, CastleTop);
            SideRun(name, side, ShipPlan.Break, ShipPlan.Forecastle, ShipPlan.MainDeck, Sheer);
            SideRun(name, side, ShipPlan.Forecastle, end, ShipPlan.ForeDeck, CastleTop);
        }

        float sternHalf = Half(ShipPlan.Stern) - 0.05f, sternZ = ShipPlan.Stern + 0.06f, sternTop = CastleTop(ShipPlan.Stern);
        Add(Kind.Cap, KitLook.Sealed, Shape.Box, new Vector3(0f, sternTop + CapThick * 0.5f, sternZ - 0.06f), new Vector3(sternHalf * 2f + 0.1f, CapThick, CapWide), Quaternion.identity, "the stern rail");
        RailRun("the stern rail", new[] { new Vector3(-sternHalf, sternTop + CapThick, sternZ), new Vector3(sternHalf, sternTop + CapThick, sternZ) }, new[] { sternTop + PostHigh, sternTop + PostHigh }, ShipPlan.WheelDeck, endPosts: false);

        Across("the wheel deck's rail", ShipPlan.Break, ShipPlan.WheelDeck, ShipPlan.WheelStairs());
        Across("the fore deck's rail", ShipPlan.Forecastle, ShipPlan.ForeDeck, ShipPlan.ForeStairs());
        float frontHalf = Half(ShipPlan.ForeDeckEnd) - 0.05f;
        RailRun("the fore deck's front rail", new[] { new Vector3(-frontHalf, ShipPlan.ForeDeck, ShipPlan.ForeDeckEnd), new Vector3(frontHalf, ShipPlan.ForeDeck, ShipPlan.ForeDeckEnd) },
            new[] { ShipPlan.ForeDeck + ShipPlan.Rail, ShipPlan.ForeDeck + ShipPlan.Rail }, ShipPlan.ForeDeck, true, ShipPlan.BowspritDiameter * 0.5f + 0.1f);

        float y = ShipPlan.MainDeck + CoamingHigh, top = ShipPlan.MainDeck + ShipPlan.Rail, hh = ShipPlan.HatchHalf + CoamingThick * 0.5f;
        RailRun("the hatch's rail", new[] { new Vector3(-hh, y, ShipPlan.HatchAft), new Vector3(-hh, y, ShipPlan.HatchFore + CoamingThick * 0.5f), new Vector3(hh, y, ShipPlan.HatchFore + CoamingThick * 0.5f), new Vector3(hh, y, ShipPlan.HatchAft) },
            new[] { top, top, top, top }, ShipPlan.MainDeck);
    }

    static void SideRun(string name, float side, float from, float to, float floor, System.Func<float, float> top)
    {
        var feet = new List<Vector3>();
        var tops = new List<float>();
        foreach (var (z0, _) in Steps(from, to, 0.5f)) { feet.Add(new Vector3(side * (Half(z0) - 0.05f), top(z0) + CapThick, z0)); tops.Add(top(z0) + PostHigh); }
        feet.Add(new Vector3(side * (Half(to) - 0.05f), top(to) + CapThick, to));
        tops.Add(top(to) + PostHigh);
        for (int i = 0; i + 1 < feet.Count; i++)
        {
            var a = feet[i] - Vector3.up * (CapThick * 0.5f);
            var b = feet[i + 1] - Vector3.up * (CapThick * 0.5f);
            Between(Kind.Cap, KitLook.Sealed, Shape.Box, a, b + (b - a).normalized * 0.02f, CapWide, CapThick, name, Vector3.up, i % 2 == 1);
        }
        if (floor != ShipPlan.MainDeck) { RailRun(name, feet, tops, floor); return; }
        int k = 0;
        var runFeet = new List<Vector3>();
        var runTops = new List<float>();
        for (; k < feet.Count; k++)
        {
            bool inPort = Mathf.Abs(feet[k].z - ShipPlan.GangwayPort) < ShipPlan.GangwayPortHalf;
            if (!inPort) { runFeet.Add(feet[k]); runTops.Add(tops[k]); continue; }
            if (runFeet.Count >= 2) RailRun(name, runFeet, runTops, floor);
            runFeet.Clear();
            runTops.Clear();
        }
        if (runFeet.Count >= 2) RailRun(name, runFeet, runTops, floor);
        Openings.Add(new Opening(side < 0f ? "the port gangway's port" : "the starboard gangway's port", OpeningKind.Gangway, new Vector3(side * Half(ShipPlan.GangwayPort), top(ShipPlan.GangwayPort), ShipPlan.GangwayPort), 0.3f, ShipPlan.GangwayPortHalf * 2f));
    }

    static void Across(string name, float z, float floor, IEnumerable<ShipPlan.Stair> gaps)
    {
        float half = Half(z) - 0.05f, top = floor + ShipPlan.Rail;
        var cuts = new List<(float from, float to)>();
        foreach (var s in gaps) cuts.Add((s.head.x - s.width * 0.5f - StringerThick, s.head.x + s.width * 0.5f + StringerThick));
        cuts.Sort((p, q) => p.from.CompareTo(q.from));
        float at = -half;
        foreach (var (from, to) in cuts)
        {
            RailRun(name, new[] { new Vector3(at, floor, z), new Vector3(from, floor, z) }, new[] { top, top }, floor);
            at = to;
        }
        RailRun(name, new[] { new Vector3(at, floor, z), new Vector3(half, floor, z) }, new[] { top, top }, floor);
    }

    static void Bulkhead(string name, float z, float bottom, float top, ShipPlan.Door? door, float face)
    {
        float lowest = float.MaxValue;
        for (float y = bottom; y <= top; y += 0.1f) lowest = Mathf.Min(lowest, y >= HullPlan.TopAt(D, z) ? Half(z) - ShipPlan.Wall : ShipPlan.Inside(z, y));
        float half = lowest;
        float doorFrom = door is { } d0 ? d0.x - d0.width * 0.5f : 0f, doorTo = door is { } d1 ? d1.x + d1.width * 0.5f : 0f, doorTop = door is { } d2 ? bottom + d2.high : 0f;
        int n = Mathf.CeilToInt(half * 2f / WallBoard);
        float w = half * 2f / n;
        for (int i = 0; i < n; i++)
        {
            float x0 = -half + i * w, x1 = x0 + w, xm = (x0 + x1) * 0.5f;
            if (door != null && x1 > doorFrom + 1e-3f && x0 < doorTo - 1e-3f)
            {
                float l = Mathf.Max(x0, doorFrom), r = Mathf.Min(x1, doorTo);
                if (l - x0 - FrameThick > 0.01f) Add(Kind.Wall, KitLook.WornPlank, Shape.Box, new Vector3((x0 + l) * 0.5f - FrameThick * 0.5f, (bottom + top) * 0.5f, z + face * WallThick * 0.5f), new Vector3(l - x0 - FrameThick, top - bottom, WallThick), Quaternion.identity, name);
                if (x1 - r - FrameThick > 0.01f) Add(Kind.Wall, KitLook.WornPlank, Shape.Box, new Vector3((r + x1) * 0.5f + FrameThick * 0.5f, (bottom + top) * 0.5f, z + face * WallThick * 0.5f), new Vector3(x1 - r - FrameThick, top - bottom, WallThick), Quaternion.identity, name);
                if (top - doorTop - FrameThick > 0.01f) Add(Kind.Wall, KitLook.WornPlank, Shape.Box, new Vector3((l + r) * 0.5f, (doorTop + FrameThick + top) * 0.5f, z + face * WallThick * 0.5f), new Vector3(r - l, top - doorTop - FrameThick, WallThick), Quaternion.identity, name);
                continue;
            }
            Add(Kind.Wall, KitLook.WornPlank, Shape.Box, new Vector3(xm, (bottom + top) * 0.5f, z + face * WallThick * 0.5f), new Vector3(w - 0.005f, top - bottom, WallThick), Quaternion.identity, name);
        }
        if (door is { } d)
        {
            Walls.Add(new Wall(name, new Vector2(-half, z), new Vector2(doorFrom, z), bottom, top, false));
            Walls.Add(new Wall(name, new Vector2(doorTo, z), new Vector2(half, z), bottom, top, false));
            Walls.Add(new Wall(name, new Vector2(doorFrom, z), new Vector2(doorTo, z), doorTop, top, false));
            float jz = z + face * WallThick * 0.5f;
            Add(Kind.DoorFrame, KitLook.Sealed, Shape.Box, new Vector3(doorFrom - FrameThick * 0.5f, bottom + (d.high - JambSunk) * 0.5f, jz), new Vector3(FrameThick, d.high + JambSunk, FrameThick * 1.5f), Quaternion.identity, d.name);
            Add(Kind.DoorFrame, KitLook.Sealed, Shape.Box, new Vector3(doorTo + FrameThick * 0.5f, bottom + (d.high - JambSunk) * 0.5f, jz), new Vector3(FrameThick, d.high + JambSunk, FrameThick * 1.5f), Quaternion.identity, d.name);
            Add(Kind.DoorFrame, KitLook.Sealed, Shape.Box, new Vector3(d.x, doorTop + FrameThick * 0.5f, jz), new Vector3(d.width + FrameThick * 2f, FrameThick, FrameThick * 1.5f), Quaternion.identity, d.name);
            float leafZ = z - face * (DoorThick * 0.5f + 0.02f);
            Add(Kind.Door, KitLook.Sealed, Shape.Box, new Vector3(doorTo + FrameThick + d.width * 0.5f, bottom + d.high * 0.5f, leafZ), new Vector3(d.width, d.high - 0.02f, DoorThick), Quaternion.identity, d.name);
            Openings.Add(new Opening(d.name, OpeningKind.Door, new Vector3(d.x, bottom + d.high * 0.5f, z), d.width, d.high));
        }
        else Walls.Add(new Wall(name, new Vector2(-half, z), new Vector2(half, z), bottom, top, false));
    }

    static void RoomWalls()
    {
        float under = ShipPlan.DeckThick;
        Bulkhead("the stern room's wall", ShipPlan.Break, ShipPlan.MainDeck, ShipPlan.WheelDeck - under, ShipPlan.Doors[0], 1f);
        Bulkhead("the cabin's wall", ShipPlan.Forecastle, ShipPlan.MainDeck, ShipPlan.ForeDeck - under, ShipPlan.Doors[1], -1f);
        Bulkhead("the cabin's fore wall", ShipPlan.CabinEnd, ShipPlan.MainDeck, ShipPlan.ForeDeck - under, null, 1f);
        Bulkhead("the lower deck's aft wall", ShipPlan.LowerAft, ShipPlan.LowerDeck, ShipPlan.MainDeck - under, null, 1f);
        Bulkhead("the lower deck's fore wall", ShipPlan.LowerFore, ShipPlan.LowerDeck, ShipPlan.MainDeck - under, null, -1f);
        Walls.Add(new Wall("the flat stern", new Vector2(-Half(ShipPlan.Stern), ShipPlan.Stern + ShipPlan.Wall), new Vector2(Half(ShipPlan.Stern), ShipPlan.Stern + ShipPlan.Wall), ShipPlan.MainDeck, ShipPlan.WheelDeck - under, false));
        foreach (var r in ShipPlan.Rooms)
        {
            if (r.Open) continue;
            foreach (float side in new[] { -1f, 1f })
                foreach (var (z0, z1) in Steps(r.aft, r.fore, 0.5f))
                {
                    float y = r.floor + 0.5f;
                    float x0 = y >= HullPlan.TopAt(D, z0) ? Half(z0) - ShipPlan.Wall : ShipPlan.Inside(z0, y);
                    float x1 = y >= HullPlan.TopAt(D, z1) ? Half(z1) - ShipPlan.Wall : ShipPlan.Inside(z1, y);
                    Walls.Add(new Wall($"the {r.name}'s side", new Vector2(side * x0, z0), new Vector2(side * x1, z1), r.floor, r.ceiling, false));
                }
        }
    }

    static void Ports()
    {
        foreach (var p in ShipPlan.OarPorts())
        {
            float side = Mathf.Sign(p.x);
            var turn = Quaternion.LookRotation(Vector3.right * side, Vector3.up);
            var at = p + Vector3.right * (side * 0.03f);
            Add(Kind.OarPort, KitLook.Opening, Shape.Box, at, new Vector3(ShipPlan.PortWide, ShipPlan.PortHigh, 0.02f), turn, "an oar port");
            Add(Kind.OarPortFrame, KitLook.FreshPlank, Shape.Box, at + Vector3.up * (ShipPlan.PortHigh * 0.5f + 0.03f), new Vector3(ShipPlan.PortWide + 0.14f, 0.06f, 0.05f), turn, "an oar port");
            Add(Kind.OarPortFrame, KitLook.FreshPlank, Shape.Box, at - Vector3.up * (ShipPlan.PortHigh * 0.5f + 0.03f), new Vector3(ShipPlan.PortWide + 0.14f, 0.06f, 0.05f), turn, "an oar port");
            Openings.Add(new Opening("an oar port", OpeningKind.OarPort, p, ShipPlan.PortWide, ShipPlan.PortHigh));
        }
        foreach (var o in ShipPlan.Portholes)
        {
            float side = Mathf.Sign(o.middle.x);
            var turn = Quaternion.LookRotation(Vector3.right * side, Vector3.up);
            var at = o.middle + Vector3.right * (side * 0.02f);
            Add(Kind.Porthole, KitLook.Sealed, Shape.Ring, o.middle - Vector3.right * (side * 0.06f), new Vector3(o.wide + 0.06f, o.wide + 0.06f, 0.26f), turn, o.name);
            Add(Kind.PortholeFrame, KitLook.FreshPlank, Shape.Ring, at + Vector3.right * (side * 0.03f), new Vector3(o.wide + 0.12f, o.wide + 0.12f, 0.06f), turn, o.name);
            Openings.Add(new Opening(o.name, OpeningKind.Porthole, o.middle, o.wide, o.wide));
        }
    }

    public const float BedBoard = 0.05f, BedSide = 0.04f, BedSideHigh = 0.16f, BedPost = 0.08f, MattressThick = 0.12f, BedPostProud = 0.03f, BedPostOut = 0.01f, BlanketShare = 0.62f;
    public const int BlanketFolds = 4;

    static void Beds()
    {
        float y = ShipPlan.MainDeck + ShipPlan.BedLow;
        foreach (var b in ShipPlan.Beds)
        {
            float side = Mathf.Sign(b.MiddleX), inner = side > 0f ? b.xMin : b.xMax, wide = b.xMax - b.xMin, longer = b.zMax - b.zMin;
            const string owner = "a bed";
            Add(Kind.BedFrame, KitLook.WornPlank, Shape.Box, new Vector3(b.MiddleX + side * BedPostOut, y - BedBoard * 0.5f, b.MiddleZ), new Vector3(wide - 2f * BedPostOut, BedBoard, longer - BedSide), Quaternion.identity, owner);
            Add(Kind.BedFrame, KitLook.WornPlank, Shape.Box, new Vector3(inner + side * BedSide * 0.5f, y - BedBoard + BedSideHigh * 0.5f, b.MiddleZ), new Vector3(BedSide, BedSideHigh, longer - 2f * BedSide), Quaternion.identity, owner);
            foreach (float z in new[] { b.zMin, b.zMax })
            {
                float zi = z + (z < b.MiddleZ ? 1f : -1f) * BedSide * 0.5f;
                Add(Kind.BedFrame, KitLook.WornPlank, Shape.Box, new Vector3(b.MiddleX - side * BedPostOut, y - BedBoard + BedSideHigh * 0.75f, zi), new Vector3(wide - 2f * BedPostOut, BedSideHigh * 1.5f, BedSide), Quaternion.identity, owner);
                float top = y - BedBoard + BedSideHigh * 1.5f + BedPostProud, foot = ShipPlan.MainDeck;
                Add(Kind.BedFrame, KitLook.WornPlank, Shape.Box, new Vector3(inner + side * (BedPost * 0.5f - BedPostOut), (top + foot) * 0.5f, z + (z < b.MiddleZ ? 1f : -1f) * (BedPost * 0.5f - BedPostOut)), new Vector3(BedPost, top - foot, BedPost), Quaternion.identity, owner);
            }
            float mw = wide - 0.1f, ml = longer - 0.1f, mx = b.MiddleX - side * 0.01f;
            Add(Kind.Mattress, KitLook.Cloth, Shape.Box, new Vector3(mx, y + MattressThick * 0.5f, b.MiddleZ), new Vector3(mw, MattressThick, ml), Quaternion.identity, owner);
            float bl = ml * BlanketShare;
            float blanketFoot = b.zMin + 0.07f, strip = (mw + 0.03f) / BlanketFolds;
            for (int f = 0; f < BlanketFolds; f++)
            {
                float x = mx - side * 0.02f - (mw + 0.03f) * 0.5f + strip * (f + 0.5f), lift = 0.012f + 0.018f * Mathf.Abs(Mathf.Sin(f * 2.3f + side));
                Add(Kind.Blanket, KitLook.Mat, Shape.Box, new Vector3(x, y + MattressThick + lift, blanketFoot + bl * 0.5f), new Vector3(strip + 0.02f, 0.03f, bl - f * 0.03f), Quaternion.Euler(f * 0.8f - 1.5f, 0f, side * (f % 2 == 0 ? 4f : -3f)), owner);
            }
            Add(Kind.Blanket, KitLook.Cloth, Shape.Round, new Vector3(mx - side * 0.02f, y + MattressThick + 0.03f, blanketFoot + bl), new Vector3(0.07f, 0.06f, mw + 0.02f), Quaternion.Euler(0f, 90f, 0f), owner);
            Add(Kind.Blanket, KitLook.Mat, Shape.Box, new Vector3(inner + side * 0.035f, y + MattressThick * 0.4f, blanketFoot + bl * 0.5f), new Vector3(0.025f, MattressThick * 0.9f + 0.05f, bl), Quaternion.Euler(0f, 0f, side * -4f), owner);
            Add(Kind.Pillow, KitLook.Cloth, Shape.Round, new Vector3(mx, y + MattressThick + 0.05f, b.zMax - 0.25f), new Vector3(0.3f, 0.1f, mw * 0.7f), Quaternion.Euler(0f, 90f, 0f), owner);
        }
    }

    public const float LanternDrop = 0.45f, LanternWide = 0.16f, LanternHigh = 0.26f;

    public static readonly Vector3[] Lanterns =
    {
        new(1.2f, ShipPlan.ForeDeck - ShipPlan.DeckThick, 10.9f),
        new(0f, ShipPlan.WheelDeck - ShipPlan.DeckThick, -11.2f),
        new(-1.5f, ShipPlan.MainDeck - ShipPlan.DeckThick, -0.9f),
        new(1.5f, ShipPlan.MainDeck - ShipPlan.DeckThick, 6.2f),
        new(1.5f, ShipPlan.MainDeck - ShipPlan.DeckThick, -5.6f),
    };

    public static Vector3 LanternGlow(Vector3 hook) => hook - Vector3.up * (LanternDrop + LanternHigh * 0.5f);

    static void LanternsHung()
    {
        const string owner = "a lantern";
        foreach (var hook in Lanterns)
        {
            var body = LanternGlow(hook);
            Add(Kind.Lantern, KitLook.Rope, Shape.Round, hook - Vector3.up * (LanternDrop * 0.5f), new Vector3(0.015f, 0.015f, LanternDrop), Quaternion.Euler(90f, 0f, 0f), owner);
            Add(Kind.Lantern, KitLook.Resin, Shape.Round, body, new Vector3(LanternWide * 0.8f, LanternWide * 0.8f, LanternHigh * 0.8f), Quaternion.Euler(90f, 0f, 0f), owner);
            foreach (float y in new[] { -1f, 1f })
                Add(Kind.Lantern, KitLook.Sealed, Shape.Box, body + Vector3.up * (y * LanternHigh * 0.5f), new Vector3(LanternWide, 0.03f, LanternWide), Quaternion.identity, owner);
            for (int k = 0; k < 4; k++)
            {
                var off = Quaternion.Euler(0f, 45f + 90f * k, 0f) * Vector3.forward * (LanternWide * 0.48f);
                Add(Kind.Lantern, KitLook.Sealed, Shape.Box, body + off, new Vector3(0.02f, LanternHigh, 0.02f), Quaternion.identity, owner);
            }
            Add(Kind.Lantern, KitLook.Sealed, Shape.Ring, body + Vector3.up * (LanternHigh * 0.5f + 0.05f), new Vector3(0.08f, 0.08f, 0.015f), Quaternion.identity, owner);
        }
    }

    static void Rig()
    {
        foreach (var m in ShipPlan.Masts)
        {
            float split = m.yards[1].high - 1.2f;
            var foot = new Vector3(0f, m.Foot, m.z);
            var cap = new Vector3(0f, split + 1.6f, m.z);
            Between(Kind.Mast, KitLook.Pole, Shape.Round, foot, cap, m.diameter, m.diameter, m.name, Vector3.forward);
            Between(Kind.Mast, KitLook.Pole, Shape.Round, new Vector3(0f, split, m.z - m.diameter * 0.6f), new Vector3(0f, m.truck, m.z - m.diameter * 0.6f), m.diameter * 0.6f, m.diameter * 0.6f, m.name, Vector3.forward);
            Add(Kind.Mast, KitLook.Sealed, Shape.Box, new Vector3(0f, split + 1.6f, m.z - m.diameter * 0.3f), new Vector3(m.diameter * 1.3f, 0.2f, m.diameter * 2.2f), Quaternion.identity, m.name);
            foreach (var (high, length) in m.yards)
            {
                float d = m.diameter * 0.45f;
                float z = m.z + m.diameter * 0.5f + d * 0.5f;
                Between(Kind.Yard, KitLook.Pole, Shape.Round, new Vector3(-length * 0.5f, high, z), new Vector3(length * 0.5f, high, z), d, d, m.name, Vector3.up);
                float bundle = Mathf.Lerp(0.35f, 0.5f, length / 13f);
                Between(Kind.FurledSail, KitLook.Sail, Shape.Round, new Vector3(-length * 0.44f, high - d * 0.5f - bundle * 0.4f, z + 0.05f), new Vector3(length * 0.44f, high - d * 0.5f - bundle * 0.4f, z + 0.05f), bundle, bundle, m.name, Vector3.up);
            }
            var flagAt = new Vector3(0f, m.truck - FlagHigh * 0.5f - 0.1f, m.z - m.diameter * 0.6f - FlagLong * 0.5f - 0.03f);
            Add(Kind.Flag, KitLook.Cloth, Shape.Cloth, flagAt, new Vector3(0.01f, FlagHigh, FlagLong), Quaternion.identity, m.name);
        }
    }

    static void Nest()
    {
        const string owner = "the crow's nest";
        var m = ShipPlan.MainMast;
        float y = ShipPlan.NestFloor, r = ShipPlan.NestRadius;
        var centre = new Vector3(0f, y, m.z);
        const int rim = 16;
        for (int k = 0; k < rim; k++)
        {
            float a = k / (float)rim * Mathf.PI * 2f, b = (k + 1) / (float)rim * Mathf.PI * 2f;
            float proud = RimProud + (k % 2) * RimStep;
            var pa = centre + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (r + 0.04f) - Vector3.up * (0.12f - proud);
            var pb = centre + new Vector3(Mathf.Cos(b), 0f, Mathf.Sin(b)) * (r + 0.04f) - Vector3.up * (0.12f - proud);
            Between(Kind.NestRim, KitLook.Sealed, Shape.Box, pa, pb + (pb - pa).normalized * 0.02f, 0.1f, 0.24f, owner, Vector3.up);
        }
        foreach (float x in new[] { -0.5f, 0.5f })
            Add(Kind.NestFloor, KitLook.Sealed, Shape.Box, new Vector3(x, y - BoardThick - 0.08f, m.z), new Vector3(0.14f, 0.16f, r * 2f - 0.1f), Quaternion.identity, owner);
        var heads = new List<float>();
        foreach (var l in ShipPlan.Ladders) if (l.mast == m) heads.Add(Mathf.Atan2(l.head.z - m.z, l.head.x));
        const int ring = 32;
        var run = new List<Vector3>();
        var tops = new List<float>();
        void Flush()
        {
            if (run.Count >= 2) RailRun("the crow's nest's rail", run.ToArray(), tops.ToArray(), y);
            run.Clear();
            tops.Clear();
        }
        float gap = 0.45f / r;
        int startAt = 0;
        for (int k = 0; k < ring; k++)
        {
            float a = k / (float)ring * Mathf.PI * 2f;
            bool free = true;
            foreach (float h in heads) if (Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, h * Mathf.Rad2Deg)) * Mathf.Deg2Rad < gap) free = false;
            if (!free) { startAt = k; break; }
        }
        for (int i = 1; i <= ring; i++)
        {
            int k = (startAt + i) % ring;
            float a = k / (float)ring * Mathf.PI * 2f;
            bool free = true;
            foreach (float h in heads) if (Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, h * Mathf.Rad2Deg)) * Mathf.Deg2Rad < gap) free = false;
            if (!free) { Flush(); continue; }
            run.Add(centre + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (r - 0.03f));
            tops.Add(y + ShipPlan.Rail);
        }
        Flush();
    }

    static void Ladders()
    {
        foreach (var l in ShipPlan.Ladders)
        {
            string owner = $"the {l.mast.name}'s rope ladder";
            var foot = new Vector3(l.foot.x, RailTop(l.foot.z), l.foot.z);
            var along = l.head - foot;
            var across = Vector3.Cross(along, Vector3.up).normalized;
            if (across.sqrMagnitude < 0.5f) across = Vector3.forward;
            var half = across * (LadderWide * 0.5f);
            Between(Kind.LadderRope, KitLook.Rope, Shape.Round, foot - half, l.head - half, RopeThick, RopeThick, owner, Vector3.up);
            Between(Kind.LadderRope, KitLook.Rope, Shape.Round, foot + half, l.head + half, RopeThick, RopeThick, owner, Vector3.up);
            int rungs = Mathf.FloorToInt(along.magnitude / RungEvery);
            for (int k = 1; k < rungs; k++)
            {
                var at = foot + along * (k / (float)rungs);
                Between(Kind.Rung, KitLook.Rope, Shape.Round, at - half, at + half, RungThick, RungThick, owner, Vector3.up);
            }
        }
    }

    static void WheelAndPole()
    {
        const string wheel = "the wheel";
        var w = ShipPlan.Wheel;
        float deck = ShipPlan.WheelDeck;
        foreach (float x in new[] { -0.22f, 0.22f })
            Add(Kind.WheelStand, KitLook.Sealed, Shape.Box, new Vector3(x, (deck + w.y + 0.1f) * 0.5f, w.z + 0.12f), new Vector3(0.12f, w.y + 0.1f - deck, 0.3f), Quaternion.identity, wheel);
        Add(Kind.WheelStand, KitLook.Sealed, Shape.Box, new Vector3(0f, w.y + 0.12f, w.z + 0.12f), new Vector3(0.6f, 0.12f, 0.28f), Quaternion.identity, wheel);
        Add(Kind.Wheel, KitLook.Sealed, Shape.Ring, w - Vector3.forward * 0.05f, new Vector3(ShipPlan.WheelDiameter, ShipPlan.WheelDiameter, 0.07f), Quaternion.identity, wheel);
        Add(Kind.Spoke, KitLook.Sealed, Shape.Round, w - Vector3.forward * 0.05f, new Vector3(0.16f, 0.16f, 0.14f), Quaternion.identity, wheel);
        for (int k = 0; k < ShipPlan.WheelSpokes; k++)
        {
            float a = k / (float)ShipPlan.WheelSpokes * Mathf.PI * 2f;
            var way = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
            Between(Kind.Spoke, KitLook.Sealed, Shape.Round, w - Vector3.forward * 0.05f, w - Vector3.forward * 0.05f + way * (ShipPlan.WheelDiameter * 0.5f + 0.14f), 0.04f, 0.04f, wheel, Vector3.forward);
        }
        Between(Kind.Bowsprit, KitLook.Pole, Shape.Round, ShipPlan.BowspritHeel, ShipPlan.BowspritTip, ShipPlan.BowspritDiameter, ShipPlan.BowspritDiameter, "the pole over the bow", Vector3.up);
    }

    public static int TrianglesAll
    {
        get
        {
            int n = 0;
            foreach (var p in All) n += p.Triangles;
            return n;
        }
    }

    public static SortedDictionary<Kind, int> CountByKind()
    {
        var d = new SortedDictionary<Kind, int>();
        foreach (var p in All) d[p.kind] = d.TryGetValue(p.kind, out int n) ? n + 1 : 1;
        return d;
    }
}
