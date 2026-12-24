using System.Collections.Generic;
using UnityEngine;
using static BuiltParts;

// The ship's parts (B268, D21, D18): every piece B261 draws and stands on, worked out from her plan (ShipPlan) as building-kit parts, each with its look, shape, place, size and turn in the hull's frame (+z forward, +x to starboard, +y up, the gunwale's middle at y = 0): the keel, the curved stem and the sternpost; the hull's planks in strakes that follow her lines, their top (the sheer) sweeping up toward the bow and the stern, with two wales and the castles' sides above it; the flat stern's planks round its windows and their frames; the decks' boards with a waterway along each side and a collar round each mast, the beams under them; the stairs' treads, stringers and hand rails; the hatch's coaming; turned rail posts and rails along every open edge; the walls and doors of the stern room, the cabin and the lower deck; portholes and oar ports; the masts, yards and furled sails, the crow's nest, the rope ladders' ropes and rungs, the pole over the bow, the wheel on its stand and a flag at each mast's top. Beside them, the shapes a walker meets: each floor, each wall and rail, and the openings. ShipPartsTests (core) hold its rules; tools/measure/boats/ship-plan.py parts draws it.
public static class ShipParts
{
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

    public const int Strakes = 16;
    public const float StrakeThick = 0.08f, CastlePlank = 0.3f, PortholeCut = 0.8f, CeilingThick = 0.035f;
    public const float SweepPower = 3f, SweepFrom = 0f, BulwarkHigh = 0.45f, CastleRise = 0.35f, ForeRise = 0.5f;
    public const float BoardPitch = PartsMesh.BoardPitch, BoardGap = 0.01f, BoardThick = 0.06f, BeamHigh = 0.14f;
    public const float PostThick = 0.08f, PostHigh = 0.55f, RailThick = 0.1f, CapThick = 0.05f;
    public const float StringerThick = 0.06f, CoamingHigh = 0.25f, CoamingThick = 0.1f, FrameThick = 0.08f;
    public const float RungEvery = 0.38f, LadderWide = 0.6f, RopeThick = 0.035f, RungThick = 0.03f;
    public const float Keel = 0.3f, KeelEnds = 0.25f, StemThick = 0.32f, StemDeep = 0.35f;
    public const int BudgetTriangles = 68000;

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

    static readonly KitShipLaid laid = new();
    public static readonly List<Part> All = laid.parts;
    public static readonly List<Floor> Floors = laid.floors;
    public static readonly List<Wall> Walls = laid.walls;
    public static readonly List<Opening> Openings = laid.openings;

    static ShipParts()
    {
        KitShipHull.Lay(laid);
        KitShipDecks.Lay(laid);
        KitShipRails.Lay(laid);
        KitShipRooms.Lay(laid);
        KitShipRig.Lay(laid);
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

    public static Vector2 SectionAt(float z, float g, float top)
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

    public static float InsideFace(float z, float y) => (y >= HullPlan.TopAt(D, z) ? Half(z) : HullPlan.HalfWidthAt(D, z, y)) - StrakeThick - CeilingThick;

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

    public static Vector3 AtStem(float y, float side)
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

    public static Vector3 StemLine(float t)
    {
        float keelFore = ShipPlan.Length * 0.5f * ShipPlan.KeelLength;
        var heel = new Vector3(0f, HullPlan.BottomAt(D, keelFore) - KeelEnds * 0.5f, keelFore);
        var bend = new Vector3(0f, HullPlan.BottomAt(D, keelFore) - KeelEnds * 0.5f, ShipPlan.Bow + 0.6f);
        var head = new Vector3(0f, CastleTop(ShipPlan.Bow) + 0.35f, ShipPlan.Bow + 0.25f);
        return (1f - t) * (1f - t) * heel + 2f * (1f - t) * t * bend + t * t * head;
    }

    public static float SternHalfAt(float y) => y >= HullPlan.TopAt(D, ShipPlan.Stern) ? Half(ShipPlan.Stern) : HullPlan.HalfWidthAt(D, ShipPlan.Stern, y);

    public static float CollarHalf(float diameter) => Mathf.Ceil((diameter * 0.5f + 0.05f) / BoardPitch - 1e-4f) * BoardPitch + BoardGap * 0.5f;

    public const float LanternDrop = 0.45f, LanternHigh = 0.26f;

    public static readonly Vector3[] Lanterns =
    {
        new(1.2f, ShipPlan.ForeDeck - ShipPlan.DeckThick, 10.9f),
        new(0f, ShipPlan.WheelDeck - ShipPlan.DeckThick, -11.2f),
        new(-1.5f, ShipPlan.MainDeck - ShipPlan.DeckThick, -0.9f),
        new(1.5f, ShipPlan.MainDeck - ShipPlan.DeckThick, 6.2f),
        new(1.5f, ShipPlan.MainDeck - ShipPlan.DeckThick, -5.6f),
    };

    public static Vector3 LanternGlow(Vector3 hook) => hook - Vector3.up * (LanternDrop + LanternHigh * 0.5f);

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
