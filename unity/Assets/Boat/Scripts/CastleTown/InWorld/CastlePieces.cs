using System.Collections.Generic;
using UnityEngine;

// The castle town cut into what the game draws and stands on (#1824): squares of ground of 40 m, each at four finenesses and a fifth of what is only seen from close by, every fineness in as few draws as its looks allow; and what a body meets in each square. Its faces are kept once and small (CastleFacesKept), and a square is cut at a fineness when it is to be hung (Cut), not all the town at all of them (582). What moves (CastleTurning) is cut apart, each about its own middle, and so is what stands in a room (CastleRoom), with what is there only by day or only by candle by itself, kept small too and cut when one comes to where it may be seen (CutRoom, 660). Plain arrays, made on a worker.
public sealed class CastlePieces
{
    public const float Wide = 40f;
    public const int Near = 0, Mid = 1, Far = 2, Sky = 3, Hand = 4, Levels = 5;
    public const int FewestInMid = 120;

    public sealed class Skin
    {
        public string look;
        public int tone;
        public readonly List<Vector3> at = new(), ways = new();
        public readonly List<Vector2> uvs = new();
        public readonly List<int> tris = new();
    }

    public sealed class Square
    {
        public readonly int x, z;
        public Vector3 low = Vector3.one * 1e9f, high = Vector3.one * -1e9f;
        public readonly List<Skin>[] skins = new List<Skin>[Levels];
        internal readonly Dictionary<(string, int), Skin>[] byLook = new Dictionary<(string, int), Skin>[Levels];
        internal CastleFacesKept faces;

        public bool Solid { get; internal set; }

        public Square(int x, int z)
        {
            (this.x, this.z) = (x, z);
            for (int k = 0; k < Levels; k++) (skins[k], byLook[k]) = (new List<Skin>(), new Dictionary<(string, int), Skin>());
        }

        public float Away(Vector3 eye) => (new Vector3(Mathf.Clamp(eye.x, low.x, high.x), Mathf.Clamp(eye.y, low.y, high.y), Mathf.Clamp(eye.z, low.z, high.z)) - eye).magnitude;

        public const float AllRound = 40f, BehindWaits = 400f;

        public float Turn(Vector3 eye, Vector3 forward)
        {
            float away = Away(eye);
            var to = (low + high) * 0.5f - eye;
            return away > AllRound && to.x * forward.x + to.z * forward.z < 0f ? away + BehindWaits : away;
        }

        public int Triangles(int level)
        {
            int sum = 0;
            foreach (var s in skins[level]) sum += s.tris.Count / 3;
            return sum;
        }
    }

    public sealed class Moving
    {
        public CastleTurning of;
        public Square cut;
        public float reach;
    }

    public sealed class Within
    {
        public byte room;
        internal readonly CastleFacesKept[] faces = new CastleFacesKept[RoomParts];
    }

    public const int Always = 0, ByDay = 1, ByCandle = 2, RoomParts = 3;

    public readonly List<Moving> moving = new();
    public readonly List<Within> within = new();
    public readonly List<CastleFace> laidBy = new();

    static readonly int[] AtHand = { Near, Hand }, Beside = { Near }, Off = { Mid }, Farther = { Far }, Farthest = { Sky };

    public static int[] Shown(float away) => away < CastleWeight.HandTo ? AtHand : away < CastleWeight.NearTo ? Beside : away < CastleWeight.MidTo ? Off : away < CastleWeight.FarTo ? Farther : Farthest;

    public readonly CastleLooks looks, roomLooks;
    static readonly Dictionary<(string, int), int> none = new();
    public readonly List<Square> squares = new();
    readonly Dictionary<(int, int), Square> found = new();

    public CastlePieces(IReadOnlyList<CastleFace> faces, System.Func<int, bool> apart = null)
    {
        looks = new CastleLooks(faces, false);
        roomLooks = new CastleLooks(faces, true);
        var held = new Dictionary<Square, List<int>>();
        var inRooms = new List<List<int>[]>();
        for (int k = 0; k < faces.Count; k++)
        {
            if (apart != null && apart(k)) continue;
            if (faces[k].room > 0) Room(inRooms, faces[k], k);
            var s = At((faces[k].a + faces[k].c) * 0.5f);
            if (!held.TryGetValue(s, out var its)) held[s] = its = new List<int>();
            its.Add(k);
        }
        var order = new List<(Square square, List<int> its)>();
        foreach (var s in squares) order.Add((s, held[s]));
        foreach (var f in faces) Known(f);
        LowWork.For(0, within.Count * RoomParts, k => within[k / RoomParts].faces[k % RoomParts] = new CastleFacesKept(faces, inRooms[k / RoomParts][k % RoomParts]));
        LowWork.For(0, order.Count, k =>
        {
            var (square, its) = order[k];
            square.faces = new CastleFacesKept(faces, its);
            foreach (var f in square.faces.All())
            {
                Reach(square, f);
                square.Solid |= IsSolid(f);
            }
        });
    }

    public long Kept
    {
        get
        {
            long sum = 0;
            foreach (var s in squares) sum += s.faces.Bytes;
            foreach (var w in within)
                foreach (var part in w.faces) sum += part.Bytes;
            return sum;
        }
    }

    public List<Skin> Cut(Square of, int level)
    {
        var cut = new Square(of.x, of.z);
        var many = level == Mid ? Many(of) : none;
        foreach (var f in of.faces.All()) Lay(cut, f, looks, many, level);
        return cut.skins[level];
    }

    public List<Skin> Cut(IReadOnlyList<Square> of, int level)
    {
        var all = new List<Skin>();
        foreach (var s in of) all.AddRange(Cut(s, level));
        return all;
    }

    Dictionary<(string, int), int> Many(Square of)
    {
        var many = new Dictionary<(string, int), int>();
        foreach (var f in of.faces.All())
            if ((f.seen & CastleSeen.Mid) != 0 && CastleLooks.SeenWell(f.stuff)) many[Key(f)] = many.GetValueOrDefault(Key(f)) + 1;
        return many;
    }

    public static Skin Together(IReadOnlyList<Skin> skins)
    {
        var one = new Skin();
        foreach (var skin in skins)
        {
            int first = one.at.Count;
            one.at.AddRange(skin.at);
            one.ways.AddRange(skin.ways);
            foreach (int t in skin.tris) one.tris.Add(first + t);
        }
        return one;
    }

    public static (List<Vector3> at, List<int> tris) SolidOf(Square of)
    {
        List<Vector3> at = new();
        List<int> tris = new();
        foreach (var f in of.faces.All()) Stand(at, tris, f);
        return (at, tris);
    }

    public CastlePieces(IReadOnlyList<CastleFace> faces, CastlePlan plan, bool lit = false) : this(faces, Apart(faces.Count, plan))
    {
        if (lit)
            foreach (var f in faces)
                if (plan.rooms.Exists(r => r.laid && r.Lights(f))) laidBy.Add(f);
        foreach (var t in plan.turning)
        {
            var one = new Moving { of = t, cut = new Square(0, 0) };
            for (int k = t.first; k < t.last; k++)
                if ((faces[k].seen & CastleSeen.Near) != 0) Lay(one.cut, About(faces[k], t.at), looks, none);
            one.reach = Mathf.Max(one.cut.low.magnitude, one.cut.high.magnitude);
            moving.Add(one);
        }
    }

    static System.Func<int, bool> Apart(int many, CastlePlan plan)
    {
        var apart = new bool[many];
        foreach (var t in plan.turning)
            for (int k = t.first; k < t.last; k++) apart[k] = true;
        foreach (var b in plan.beasts)
            for (int k = b.first; k < b.last; k++) apart[k] = true;
        return k => apart[k];
    }

    static CastleFace About(CastleFace f, Vector3 middle)
    {
        (f.a, f.b, f.c, f.d) = (f.a - middle, f.b - middle, f.c - middle, f.d - middle);
        f.seen = CastleSeen.Near;
        return f;
    }

    void Known(in CastleFace f)
    {
        var colour = CastleLooks.Worn(f);
        var its = f.room > 0 ? roomLooks : looks;
        its.InPalette(colour);
        if (CastleLooks.Of(f.stuff) is var look && look != CastleLooks.Plain) its.ToneOf(look, colour);
    }

    (string, int) Key(in CastleFace f) => (CastleLooks.Of(f.stuff), looks.ToneOf(CastleLooks.Of(f.stuff), CastleLooks.Worn(f)));

    Square At(Vector3 p)
    {
        var key = (Mathf.FloorToInt(p.x / Wide), Mathf.FloorToInt(p.z / Wide));
        if (found.TryGetValue(key, out var known)) return known;
        var made = found[key] = new Square(key.Item1, key.Item2);
        squares.Add(made);
        return made;
    }

    void Room(List<List<int>[]> inRooms, in CastleFace f, int k)
    {
        byte room = f.room;
        int one = within.FindIndex(w => w.room == room);
        if (one < 0)
        {
            one = within.Count;
            within.Add(new Within { room = room });
            inRooms.Add(new[] { new List<int>(), new List<int>(), new List<int>() });
        }
        inRooms[one][f.seen == CastleSeen.Day ? ByDay : f.seen == CastleSeen.Night ? ByCandle : Always].Add(k);
    }

    public List<Skin>[] CutRoom(Within of)
    {
        var cut = new List<Skin>[RoomParts];
        for (int part = 0; part < RoomParts; part++)
        {
            var into = new Square(0, 0);
            foreach (var kept in of.faces[part].All())
            {
                var f = kept;
                (f.seen, f.solid) = (CastleSeen.Near, false);
                Lay(into, f, roomLooks, none);
            }
            cut[part] = into.skins[Near];
        }
        return cut;
    }

    static void Reach(Square s, in CastleFace f)
    {
        (s.low, s.high) = (Vector3.Min(Vector3.Min(s.low, f.a), Vector3.Min(f.b, f.c)), Vector3.Max(Vector3.Max(s.high, f.a), Vector3.Max(f.b, f.c)));
        (s.low, s.high) = (Vector3.Min(s.low, f.d), Vector3.Max(s.high, f.d));
    }

    static void Lay(Square s, in CastleFace f, CastleLooks looks, Dictionary<(string, int), int> many, int only = -1)
    {
        Reach(s, f);
        if (only >= 0 && ((int)f.seen >> only & 1) == 0) return;
        string look = CastleLooks.Of(f.stuff);
        var colour = CastleLooks.Worn(f);
        bool painted = look != CastleLooks.Plain;
        for (int level = 0; level < Levels; level++)
        {
            if (((int)f.seen >> level & 1) == 0 || only >= 0 && level != only) continue;
            bool own = painted && (level is Near or Hand || CastleLooks.AtEveryDistance(look) || level == Mid && many.GetValueOrDefault((look, looks.ToneOf(look, colour))) >= FewestInMid);
            var skin = SkinOf(s, level, own ? look : null, own ? looks.ToneOf(look, colour) : 0);
            Put(skin, f, own ? KitGrain.StuffOf(look) : null, CastleLooks.Size(f.stuff), new Vector2((looks.InPalette(colour) + 0.5f) / CastleLooks.Palette, 0.5f));
        }
    }

    static bool IsSolid(in CastleFace f) => f.solid && (f.seen & CastleWeight.Solid) != 0;

    static void Stand(List<Vector3> at, List<int> tris, in CastleFace f)
    {
        if (!IsSolid(f)) return;
        int first = at.Count;
        at.Add(f.a);
        at.Add(f.b);
        at.Add(f.c);
        if (!f.triangle) at.Add(f.d);
        Wound(tris, first, f);
    }

    static Skin SkinOf(Square s, int level, string look, int tone)
    {
        if (s.byLook[level].TryGetValue((look ?? "", tone), out var known)) return known;
        var made = s.byLook[level][(look ?? "", tone)] = new Skin { look = look, tone = tone };
        s.skins[level].Add(made);
        return made;
    }

    static void Wound(List<int> tris, int first, in CastleFace f)
    {
        bool turned = Vector3.Dot(Vector3.Cross(f.b - f.a, f.c - f.a) + (f.triangle ? Vector3.zero : Vector3.Cross(f.c - f.a, f.d - f.a)), f.normal) < 0f;
        tris.Add(first);
        tris.Add(first + (turned ? 2 : 1));
        tris.Add(first + (turned ? 1 : 2));
        if (f.triangle) return;
        tris.Add(first);
        tris.Add(first + (turned ? 3 : 2));
        tris.Add(first + (turned ? 2 : 3));
    }

    static void Put(Skin into, in CastleFace f, KitStuff stuff, float size, Vector2 inPalette)
    {
        int first = into.at.Count;
        var (x, y) = stuff != null ? Lies(f, stuff.way) : default;
        void Corner(Vector3 p, Vector3 n)
        {
            into.at.Add(p);
            into.ways.Add(n);
            into.uvs.Add(stuff != null ? new Vector2(Vector3.Dot(p, x) / (stuff.across * size), Vector3.Dot(p, y) / (stuff.up * size)) : inPalette);
        }
        Corner(f.a, f.na);
        Corner(f.b, f.nb);
        Corner(f.c, f.nc);
        if (!f.triangle) Corner(f.d, f.nd);
        Wound(into.tris, first, f);
    }

    public const float Flat = 0.92f;

    public static (Vector3 x, Vector3 y) Lies(in CastleFace f, GrainWay way)
    {
        if (way == GrainWay.Standing && f.normal.y > Flat) return (Vector3.right, Vector3.forward);
        Vector3 n = f.normal, x = Mathf.Abs(n.y) > Flat ? Vector3.ProjectOnPlane(Vector3.right, n).normalized : new Vector3(-n.z, 0f, n.x).normalized;
        if (way == GrainWay.Along)
        {
            Vector3 one = f.b - f.a, other = f.triangle ? f.c - f.a : f.d - f.a;
            x = (one.sqrMagnitude > other.sqrMagnitude ? one : other).normalized;
        }
        var y = Vector3.Cross(n, x);
        if (y.y < 0f) y = -y;
        return way == GrainWay.Down && Mathf.Abs(n.y) <= Flat ? (y, x) : (x, y);
    }
}
