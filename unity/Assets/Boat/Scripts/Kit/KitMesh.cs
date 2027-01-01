using System;
using System.Collections.Generic;
using UnityEngine;

// A building kit recipe (KitRecipe, C31) as mesh data (C45, for C44 too): every shape of its near list (a box, a gable's prism, a pyramid or four-sided thatch, a round post, a cone or round thatch, a dome) laid as flat-shaded faces, outward, each face its own corners and normal, into one skin a look (KitSolid.look), its colour the look's own (ColourOf: the material library's swatch for the look, CityLooks: a city look in its kind or under its city's layer, or a shared look under the cities' layer, M04) and its paint the kit's look it is drawn as (PaintOf); many recipes add into the same skins, each placed by where its plot's corner stands and its turn about the vertical, and laid mirrored if asked (left for right across the plot's street axis, x to frontage less x, its normals and winding turned with it: the user's rule, a common building's four blueprints each also mirrored). A box or round post in a bone look (a city look drawn as a bone, CityLook.Bone: the bone city's rib and vertebra, C173; C49, the user: more curve and more taper) is drawn as that bone fitted in it: a rib a rod of BoneSides sides along its longest axis, thick at its lower end and tapering to its tip (RibTip, or the solid's course where KitParts joins it to the next, as an arch's segments, then one station and no heads), its heads swollen and long ones bowed, oval as its box; a vertebra a waisted drum with stubs of its processes; so every recipe that stands a bone changes with it and none had to; plainBones draws them as their boxes, the cheaper far form; a recipe's within (C59: its rooms' floors and what hangs in its doorways) is drawn unless leavesWithin (the far shape), in its look's skin of its own (Indoors), its colour a shade of the look's: under a roof the sky does not light a floor as it does the street, and the game's light does not know it; so too each face of the near list that faces into one of the recipe's walled rooms (C61, Indoor: within IndoorReach of the room and up to IndoorOver over its floor, turned toward its eye height, or anything standing within a body's width of it under a head's height), its walls' and roof's inner faces drawn in that look's indoor skin, not in the far shape; since C64 (the owner: "darker away from the door") an indoor skin is one of three by how far it lies from the nearest of the recipe's doorways (IndoorLook: NearShade within FarFrom, FarShade, FarthestShade from FarthestFrom), in place of one even 0.45; its door leaves (C62, KitLeaf) are drawn as leaves says (open by default, a store's barred), near only as its within, or not at all where leavesApart (C64: the city hangs each as a body of its own on its hinge); a solid may ask for its own (KitSolid.bone): a dressed block drawn plain, or a vertebra laid along one of its axes, a waisted drum of three rings with no processes, as a wall's coursed bones show only their ends, in any look (a sooted vertebra in the soot's). A city's stand-ins (F47, D53): plain draws a recipe as its plain level, its bones as their boxes, its round shapes squared (Squared: a round post a box, a cone, round thatch or dome a pyramid) and its small parts left out (Small: under PlainLeast on its longest side, or under PlainThin across, a rope, a peg or a thin pole a pixel at 150 m); AddBlock draws its block level, the recipe's block list (C31), or where it has none (the wall's parts) the box of its near list in its largest look (BoundsOf). Plain sums: the Unity half (City/KitDrawn) makes the meshes. Laid in cells (lod-r1, KitLevel: made by Made inside LaidAs), each skin is also its part (Mark) where that part is kept apart (the fine part, and apartPart; every other part in one skin a look) and the cell its recipe's middle stands in (a recipe wider than half a cell, a yard's, each solid its own), a fine part (the furniture inside) in finer cells, the thatch in each cell laid twice, fringed and bare; a recipe's furniture (its inside list) is laid only when asked (AddInside), so a settlement lays it in the part it draws only near; a face in one of a recipe's lit volumes (KitLit) seen from some corner of it at its eye's height is indoors as a walled room's is; laid plain, small solids are left off (shorter than least) and nothing within is laid.
public class KitMesh
{
    public sealed class Skin
    {
        public readonly string look, part;
        public readonly Vector2Int cell;
        public readonly List<Vector3> vertices = new(), normals = new();
        public readonly List<Vector2> uvs = new();
        public readonly List<int> triangles = new();
        public readonly List<(int from, int to)> soft = new();
        public KitPainting grain;

        public Skin(string look, string part = null, Vector2Int cell = default)
        {
            this.look = look;
            this.part = part;
            this.cell = cell;
        }

        public int Triangles => triangles.Count / 3;

        public void TrimExcess()
        {
            vertices.TrimExcess();
            normals.TrimExcess();
            uvs.TrimExcess();
            triangles.TrimExcess();
        }

        public void LetGo()
        {
            vertices.Clear();
            normals.Clear();
            uvs.Clear();
            triangles.Clear();
            TrimExcess();
        }

        public bool Painted => uvs.Count > 0;

        public Vector2 UvOf(int vertex) => vertex < uvs.Count ? uvs[vertex] : Vector2.zero;

        public void Lay(Skin k, Func<Vector3, Vector3> point = null, Func<Vector3, Vector3> way = null, bool turned = false)
        {
            int first = vertices.Count;
            foreach (var v in k.vertices) vertices.Add(point == null ? v : point(v));
            foreach (var n in k.normals) normals.Add(way == null ? n : way(n));
            for (int i = 0; i < k.uvs.Count; i++) GrownSkin.Lay(uvs, first + i, k.uvs[i]);
            for (int i = 0; i < k.triangles.Count; i += 3)
                for (int c = 0; c < 3; c++) triangles.Add(first + k.triangles[i + (turned && c > 0 ? 3 - c : c)]);
        }
    }

    public readonly List<Skin> skins = new();
    public readonly List<Vector3> hearths = new();
    readonly Dictionary<string, Skin> byLook = new();
    public int recipes, solids;
    public bool plainBones, leavesWithin, leavesApart, plain, grownWhole, slim;
    public const float PlainLeast = 0.4f, PlainThin = 0.12f, RoundUnderfoot = 0.89f;
    public KitLeaf.Drawn leaves = KitLeaf.Drawn.Open;
    public readonly GabledThatch thatch = new();
    public readonly Dictionary<string, (int outdoors, int indoors, int thatch)> parts = new();
    string marking;
    (int outdoors, int indoors, int thatch) marked;

    public void LetGo()
    {
        skins.Clear();
        byLook.Clear();
        thatchByCell.Clear();
    }

    public (int outdoors, int indoors, int thatch) Counted()
    {
        int o = 0, i = 0, t = thatch.triangles.Count / 3;
        foreach (var k in skins)
            if (k.look.EndsWith(Indoors)) i += k.Triangles;
            else o += k.Triangles;
        foreach (var (fringed, _) in thatchByCell.Values) t += fringed.triangles.Count / 3;
        return (o, i, t);
    }

    public void Mark(string part)
    {
        var now = Counted();
        if (marking != null)
        {
            parts.TryGetValue(marking, out var p);
            parts[marking] = (p.outdoors + now.outdoors - marked.outdoors, p.indoors + now.indoors - marked.indoors, p.thatch + now.thatch - marked.thatch);
        }
        marking = part;
        marked = now;
    }

    public Skin Of(string look)
    {
        string part = marking != null && (marking == finePart || marking == apartPart) ? marking : null;
        string key = cells > 0f ? part + "|" + here.x + "," + here.y + "|" + look : look;
        if (!byLook.TryGetValue(key, out var k))
        {
            byLook[key] = k = cells > 0f ? new Skin(look, part, here) : new Skin(look);
            skins.Add(k);
        }
        return k;
    }

    public float cells, fineCells, least = PlainLeast;
    public string finePart, apartPart;
    Vector2Int here;
    public readonly Dictionary<Vector2Int, (GabledThatch fringed, GabledThatch bare)> thatchByCell = new();

    public float CellOf(string part) => part != null && part == finePart ? fineCells : cells;

    public static Vector2Int CellAt(Vector3 at, float size) => new(Mathf.FloorToInt(at.x / size), Mathf.FloorToInt(at.z / size));

    void Place(Vector3 at)
    {
        if (cells > 0f) here = CellAt(at, CellOf(marking));
    }

    [ThreadStatic] static KitLevel laying;

    public static T LaidAs<T>(KitLevel level, Func<T> make)
    {
        var was = laying;
        laying = level;
        try { return make(); }
        finally { laying = was; }
    }

    public static KitMesh Made()
    {
        var m = gathering ? new GatheringMesh() : new KitMesh();
        if (following)
        {
            m.followed = new Following();
            m.Owner(null);
        }
        if (laying == null) return m;
        m.cells = laying.cells;
        m.fineCells = laying.fineCells;
        m.finePart = laying.finePart;
        m.apartPart = laying.apartPart;
        m.plain = laying.plain;
        m.grownWhole = laying.grownWhole;
        m.leavesWithin = laying.plain && !laying.within;
        m.least = laying.least;
        return m;
    }

    public int Triangles
    {
        get
        {
            int n = 0;
            foreach (var k in skins) n += k.Triangles;
            return n;
        }
    }

    public static KitMesh Of(KitRecipe r)
    {
        var m = new KitMesh();
        m.Add(r, Vector3.zero, Quaternion.identity);
        return m;
    }

    public virtual List<(KitRecipe recipe, Vector3 corner, Quaternion turn, bool mirrored, string part)> gathered => null;

    sealed class GatheringMesh : KitMesh
    {
        readonly List<(KitRecipe recipe, Vector3 corner, Quaternion turn, bool mirrored, string part)> kept = new();

        public override List<(KitRecipe recipe, Vector3 corner, Quaternion turn, bool mirrored, string part)> gathered => kept;
    }

    public static KitMesh Gathered(System.Func<KitMesh> make)
    {
        gathering = true;
        try { return make(); }
        finally { gathering = false; }
    }

    [System.ThreadStatic] static bool gathering;

    public sealed class Owned
    {
        public string kind;
        public int index;
        public KitRecipe recipe;
        public Vector3 corner;
        public Quaternion turn;
        public bool mirrored;
        public readonly List<(int skin, int from, int to)> triangles = new();
        public readonly List<(int from, int to)> straw = new();
    }

    sealed class Following
    {
        public readonly List<Owned> owned = new();
        public readonly Dictionary<(string, int), Owned> owners = new();
        public readonly List<int> began = new();
        public Owned owner;
        public int strawBegan;
    }

    Following followed;

    public IReadOnlyList<Owned> Parted => followed?.owned;

    public static KitMesh Followed(Func<KitMesh> make)
    {
        following = true;
        try
        {
            var m = make();
            m.Owner(null);
            return m;
        }
        finally { following = false; }
    }

    [ThreadStatic] static bool following;

    public void Owner(string kind, int index = 0)
    {
        if (followed is not { } f) return;
        if (f.owner != null)
        {
            for (int k = 0; k < skins.Count; k++)
            {
                int from = k < f.began.Count ? f.began[k] : 0, to = skins[k].triangles.Count;
                if (to > from) f.owner.triangles.Add((k, from, to));
            }
            if (thatch.triangles.Count > f.strawBegan) f.owner.straw.Add((f.strawBegan, thatch.triangles.Count));
        }
        f.began.Clear();
        foreach (var k in skins) f.began.Add(k.triangles.Count);
        f.strawBegan = thatch.triangles.Count;
        if (!f.owners.TryGetValue((kind ?? "", index), out f.owner)) f.owned.Add(f.owners[(kind ?? "", index)] = f.owner = new Owned { kind = kind, index = index });
    }

    public void Add(KitRecipe r, Vector3 corner, Quaternion turn, bool mirrored = false)
    {
        if (gathered is { } into)
        {
            into.Add((r, corner, turn, mirrored, marking));
            return;
        }
        if (followed?.owner is { kind: not null, recipe: null } o) (o.recipe, o.corner, o.turn, o.mirrored) = (r, corner, turn, mirrored);
        bool was = PlaceRecipe(r, corner, turn);
        try { LaidWhole(r, corner, turn, mirrored); }
        finally { inRecipe = was; }
    }

    bool inRecipe, perSolid;

    bool PlaceRecipe(KitRecipe r, Vector3 corner, Quaternion turn)
    {
        bool was = inRecipe;
        if (cells <= 0f) return was;
        var b = r.near.Count > 0 ? BoundsOf(r) : new KitSolid(SolidShape.Box, null, -1, Vector3.zero, Vector3.zero, Quaternion.identity, 0);
        perSolid = Mathf.Max(Mathf.Abs(b.size.x), Mathf.Abs(b.size.z)) > cells * 0.5f;
        Place(corner + turn * b.at);
        inRecipe = true;
        return was;
    }

    void LaidWhole(KitRecipe r, Vector3 corner, Quaternion turn, bool mirrored)
    {
        if (plain && r.nearOnly) return;
        recipes++;
        underLids = r.canopies.Count > 0;
        sown = r.seed;
        rooms = leavesWithin ? null : r.rooms.FindAll(x => x.walled);
        if (rooms != null && rooms.Count == 0) rooms = null;
        storeys = leavesWithin ? null : r.storeys.FindAll(x => x.faces);
        if (storeys != null && storeys.Count == 0) storeys = null;
        doorsAt = rooms == null && storeys == null ? null : DoorsOf(r);
        if (plain && leavesWithin && r.plain.Count > 0)
        {
            PlainAs(r, corner, turn, mirrored ? r.frontage : float.NaN);
            rooms = null;
            storeys = null;
            return;
        }
        foreach (var s in r.near) Add(s, corner, turn, mirrored ? r.frontage : float.NaN);
        foreach (var g in r.grown)
            if (!g.within && g.Drawn(plain && !grownWhole)) Grow(g, corner, turn, mirrored ? r.frontage : float.NaN);
        if (!plain) foreach (var t in r.thatches) Thatched(t, corner, turn, mirrored ? r.frontage : float.NaN);
        rooms = null;
        storeys = null;
        if (leavesWithin) return;
        doorsAt = DoorsOf(r);
        foreach (var s in r.within) Add(s.Looked(IndoorLook(s.look, FromADoor(doorsAt, s.at))), corner, turn, mirrored ? r.frontage : float.NaN);
        foreach (var g in r.grown)
            if (g.within && g.Drawn(plain && !grownWhole)) Grow(g, corner, turn, mirrored ? r.frontage : float.NaN);
        doorsAt = null;
        if (leavesApart) return;
        foreach (var l in r.Leaves)
            foreach (var s in l.As(leaves)) Add(s, corner, turn, mirrored ? r.frontage : float.NaN);
    }

    static Vector3 MiddleOf(GrownSkin g, int i)
    {
        int other = i / 3 % 2 == 0 ? i + 3 : i - 3, shared = 0;
        Vector3 whole = Vector3.zero, both = Vector3.zero;
        for (int c = 0; c < 3; c++)
        {
            int v = g.triangles[i + c];
            whole += g.vertices[v];
            if (other >= g.triangles.Count || v != g.triangles[other] && v != g.triangles[other + 1] && v != g.triangles[other + 2]) continue;
            both += g.vertices[v];
            shared++;
        }
        return shared == 2 ? both * 0.5f : whole / 3f;
    }

    void Grow(GrownSkin g, Vector3 corner, Quaternion turn, float mirrorFrontage)
    {
        bool mirrored = !float.IsNaN(mirrorFrontage);
        var laid = new Dictionary<string, int[]>();
        var began = underLids && g.shown == GrownShown.Whole ? new Dictionary<Skin, int>() : null;
        for (int i = 0; i < g.triangles.Count; i += 3)
        {
            string look = g.within ? IndoorLook(g.look, FromADoor(doorsAt, MiddleOf(g, i))) : g.look;
            var k = Of(look);
            if (began != null && !began.ContainsKey(k)) began[k] = k.triangles.Count;
            if (!laid.TryGetValue(look, out var at)) laid[look] = at = new int[g.vertices.Count];
            for (int c = 0; c < 3; c++)
            {
                int v = g.triangles[i + (mirrored && c > 0 ? 3 - c : c)];
                if (at[v] == 0)
                {
                    var p = g.vertices[v];
                    var n = g.normals[v];
                    if (mirrored)
                    {
                        p.x = mirrorFrontage - p.x;
                        n.x = -n.x;
                    }
                    k.vertices.Add(corner + turn * p);
                    k.normals.Add(turn * n);
                    at[v] = k.vertices.Count;
                    if (g.uvs.Count > 0) GrownSkin.Lay(k.uvs, at[v] - 1, g.UvOf(v));
                }
                k.triangles.Add(at[v] - 1);
            }
        }
        if (began == null) return;
        foreach (var (k, from) in began) k.soft.Add((from, k.triangles.Count));
    }

    bool underLids;

    void PlainAs(KitRecipe r, Vector3 corner, Quaternion turn, float mirrorFrontage)
    {
        bool far = least > PlainLeast;
        if (!far)
            for (int i = 0; i < r.near.Count; i++)
                if (!r.FineIn(i)) Add(r.near[i], corner, turn, mirrorFrontage);
        foreach (var s in far && r.block.Count > 0 ? r.block : r.plain)
            if (!far || r.block.Count > 0 || !Small(s, least)) Add(s, corner, turn, mirrorFrontage, true);
    }

    void Thatched(GabledThatch.Laid t, Vector3 corner, Quaternion turn, float mirrorFrontage)
    {
        if (cells <= 0f)
        {
            thatch.Add(GabledThatch.Standing(t), corner, turn, mirrorFrontage);
            return;
        }
        if (!thatchByCell.TryGetValue(here, out var both)) thatchByCell[here] = both = (new GabledThatch(), new GabledThatch());
        both.fringed.Add(GabledThatch.Standing(t), corner, turn, mirrorFrontage);
        both.bare.Add(GabledThatch.Standing(t, false), corner, turn, mirrorFrontage);
    }

    public void AddBlock(KitRecipe r, Vector3 corner, Quaternion turn, bool mirrored = false)
    {
        bool was = PlaceRecipe(r, corner, turn);
        try
        {
            recipes++;
            float m = mirrored ? r.frontage : float.NaN;
            if (r.block.Count > 0)
            {
                foreach (var s in r.block) Add(s, corner, turn, m);
                return;
            }
            if (r.near.Count > 0) Add(BoundsOf(r), corner, turn, m);
        }
        finally { inRecipe = was; }
    }

    public static KitSolid BoundsOf(KitRecipe r)
    {
        var lo = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
        var hi = -lo;
        var most = new Dictionary<string, float>();
        string look = null;
        foreach (var s in r.near)
        {
            s.Bounds(out var a, out var b);
            lo = Vector3.Min(lo, a);
            hi = Vector3.Max(hi, b);
            most.TryGetValue(s.look, out float v);
            v += Mathf.Abs(s.size.x * s.size.y * s.size.z);
            most[s.look] = v;
            if (look == null || v > most[look]) look = s.look;
        }
        return new KitSolid(SolidShape.Box, look, -1, (lo + hi) * 0.5f, hi - lo, Quaternion.identity, 0, 0f, BoneForm.Plain);
    }

    public static bool Small(KitSolid s, float longest = PlainLeast)
    {
        float a = Mathf.Abs(s.size.x), b = Mathf.Abs(s.size.y), c = Mathf.Abs(s.size.z);
        float most = Mathf.Max(a, Mathf.Max(b, c)), least = Mathf.Min(a, Mathf.Min(b, c));
        return most < longest || a + b + c - most - least < PlainThin * longest / PlainLeast;
    }

    public static SolidShape Squared(SolidShape shape) => shape switch
    {
        SolidShape.Round or SolidShape.Smooth => SolidShape.Box,
        SolidShape.Cone or SolidShape.RoundThatch or SolidShape.Dome => SolidShape.Pyramid,
        _ => shape,
    };

    public void Add(KitSolid s, Vector3 corner, Quaternion turn, float mirrorFrontage = float.NaN, bool given = false)
    {
        if (plain && !given && Small(s, least)) return;
        if (plain && !given && !leavesWithin && (s.shape is SolidShape.Round or SolidShape.Smooth)) s = new KitSolid(s.shape, s.look, s.part, s.at, new Vector3(s.size.x * RoundUnderfoot, s.size.y, s.size.z * RoundUnderfoot), s.turn, s.tris, s.course, s.bone);
        if (plain && slim && !given) s = Slimmed(s);
        if (!inRecipe || perSolid) Place(corner + turn * s.at);
        solids++;
        var k = Of(s.look);
        var form = plainBones || plain || Flat(s.bone) ? Bone.None : s.bone == BoneForm.Rib ? Bone.Rib : s.bone != BoneForm.Fitted ? Bone.Vertebra : BoneOf(s.look);
        if (form != Bone.None && (s.shape == SolidShape.Box || s.shape == SolidShape.Round))
        {
            if (s.bone is BoneForm.AlongX or BoneForm.AlongY or BoneForm.AlongZ) Laid(k, s, (int)s.bone - (int)BoneForm.AlongX, corner, turn, mirrorFrontage);
            else if (form == Bone.Rib) Rib(k, s, corner, turn, mirrorFrontage);
            else Vertebra(k, s, corner, turn, mirrorFrontage);
            return;
        }
        if (!plain && s.shape == SolidShape.Box && PartHidden(s.bone))
        {
            foreach (var face in Faces(SolidShape.Box))
                if (Shows(s, face)) Face(k, face, s, corner, turn, mirrorFrontage);
            return;
        }
        foreach (var face in !plain ? s.shape == SolidShape.Round ? Rounds(s) : Faces(s.shape) : slim && KeptRound(s) ? lowDome : Faces(Squared(s.shape))) Face(k, face, s, corner, turn, mirrorFrontage);
    }

    static bool PartHidden(BoneForm form) => form is BoneForm.InARow or BoneForm.OverARow or BoneForm.InTheGround;

    static bool Flat(BoneForm form) => form == BoneForm.Plain || PartHidden(form);

    public const float PoleLong = 5f;

    static readonly Vector3[][][] rounds = { Round(5), Round(6), Round(Sides) };

    static Vector3[][] Rounds(KitSolid s)
    {
        float thick = Mathf.Max(Mathf.Abs(s.size.x), Mathf.Abs(s.size.z));
        int sides = Mathf.Abs(s.size.y) < PoleLong * thick ? Sides : SidesOf(thick);
        return rounds[sides == 5 ? 0 : sides == 6 ? 1 : 2];
    }

    static Vector3[][] Round(int sides)
    {
        var f = new List<Vector3[]>();
        Vector3[] low = Ring(-0.5f, 0.5f, sides), high = Ring(0.5f, 0.5f, sides);
        f.Add(low);
        f.Add(high);
        for (int i = 0; i < sides; i++) f.Add(new[] { low[i], low[(i + 1) % sides], high[(i + 1) % sides], high[i] });
        return f.ToArray();
    }

    static bool Shows(KitSolid s, Vector3[] face)
    {
        var way = (face[0] + face[2]) * 0.5f;
        if (s.bone == BoneForm.InARow) return Mathf.Abs(way.z) > 0.4f;
        if (s.bone == BoneForm.OverARow) return Mathf.Abs(way.x) < 0.4f && way.z > -0.4f;
        return way.y > -0.4f;
    }

    public const int LowDomeSides = 8, LowDomeRings = 2;
    static readonly Vector3[][] lowDome = Dome(LowDomeRings, LowDomeSides).ToArray();

    static bool KeptRound(KitSolid s) => s.shape == SolidShape.Dome && CityLooks.Of(Unworn(Outdoors(s.look))) is { KeptRound: true };

    static KitSolid Slimmed(KitSolid s)
    {
        var bone = Flat(s.bone) || s.shape is not (SolidShape.Box or SolidShape.Round) ? Bone.None : s.bone == BoneForm.Rib ? Bone.Rib : s.bone != BoneForm.Fitted ? Bone.Vertebra : BoneOf(s.look);
        float share = bone == Bone.Rib ? (1f + RibTip) * 0.5f : bone == Bone.Vertebra ? VertebraBody * 0.95f : s.shape is SolidShape.Round or SolidShape.Smooth ? RoundUnderfoot : 1f;
        int along = bone == Bone.None || s.size.y >= s.size.x && s.size.y >= s.size.z ? 1 : s.size.x >= s.size.z ? 0 : 2;
        var size = s.size * share;
        size[along] = s.size[along];
        return new KitSolid(s.shape, s.look, s.part, s.at, size, s.turn, s.tris, s.course, s.bone);
    }

    List<KitRoom> rooms;
    List<KitStorey> storeys;
    int sown;

    public void LitFor(KitRecipe r)
    {
        sown = r?.seed ?? 0;
        rooms = r?.rooms.FindAll(x => x.walled);
        if (rooms != null && rooms.Count == 0) rooms = null;
        storeys = r?.storeys.FindAll(x => x.faces);
        if (storeys != null && storeys.Count == 0) storeys = null;
        doorsAt = rooms == null && storeys == null ? null : DoorsOf(r);
    }

    public bool LaidPlain(KitSolid s) => plainBones || Flat(s.bone) || s.bone == BoneForm.Fitted && BoneOf(s.look) == Bone.None;

    public const float IndoorReach = 1.2f, IndoorOver = 8f, IndoorEye = 1f;

    Skin Lit(Skin k, Vector3 at, Vector3 normal)
    {
        if (rooms == null && storeys == null || k.look.EndsWith(Indoors)) return k;
        if (rooms != null)
            foreach (var room in rooms)
                if (Indoor(room, at, normal)) return Of(IndoorLook(k.look, FromADoor(doorsAt, at)));
        if (storeys != null)
            foreach (var lit in storeys)
                if (Indoor(lit, at, normal)) return Of(IndoorLook(k.look, FromADoor(doorsAt, at)));
        return k;
    }

    List<Vector3> doorsAt;

    public static List<Vector3> DoorsOf(KitRecipe r)
    {
        var at = new List<Vector3>();
        foreach (var t in r.thresholds) at.Add(new Vector3((t.lo.x + t.hi.x) * 0.5f, t.lo.y + 1f, t.Face));
        return at;
    }

    public static float FromADoor(List<Vector3> doors, Vector3 at)
    {
        if (doors == null || doors.Count == 0) return 0f;
        float near = float.MaxValue;
        foreach (var d in doors) near = Mathf.Min(near, new Vector2(at.x - d.x, at.z - d.z).magnitude);
        return near;
    }

    public const string Far = " far", Farthest = " farthest";
    public const float FarFrom = 2f, FarthestFrom = 4f, NearShade = 0.6f, FarShade = 0.4f, FarthestShade = 0.25f;

    public static string IndoorLook(string look, float fromDoor) => Outdoors(look) + (fromDoor >= FarthestFrom ? Farthest : fromDoor >= FarFrom ? Far : "") + Indoors;

    public static float ShadeOf(string look) => look.EndsWith(Farthest + Indoors) ? FarthestShade : look.EndsWith(Far + Indoors) ? FarShade : NearShade;

    public static bool Indoor(KitRoom room, Vector3 at, Vector3 normal)
    {
        if (at.y < room.lo.y - 0.1f || at.y > room.lo.y + IndoorOver || at.y > room.roof) return false;
        float b = KitRecipe.Body;
        if (at.x > room.lo.x - b && at.x < room.hi.x + b && at.z > room.lo.z - b && at.z < room.hi.z + b && at.y < room.lo.y + KitRecipe.HeadRoom) return true;
        if (at.x < room.lo.x - IndoorReach || at.x > room.hi.x + IndoorReach || at.z < room.lo.z - IndoorReach || at.z > room.hi.z + IndoorReach) return false;
        var eye = new Vector3(Mathf.Clamp(at.x, room.lo.x, room.hi.x), room.lo.y + IndoorEye, Mathf.Clamp(at.z, room.lo.z, room.hi.z));
        return Vector3.Dot(normal, eye - at) > 0f;
    }

    public const float LitSlack = 0.03f, LitRoofSlack = 0.2f;

    public static bool Indoor(KitStorey lit, Vector3 at, Vector3 normal)
    {
        float eye = lit.lo.y + IndoorEye;
        if (!lit.Holds(at, at.y > lit.lo.y + KitRecipe.HeadRoom ? LitRoofSlack : LitSlack)) return false;
        if (at.y < eye) return true;
        var to = new Vector3((lit.lo.x + lit.hi.x) * 0.5f, eye, (lit.lo.z + lit.hi.z) * 0.5f) - at;
        if (Vector3.Dot(normal, to) > 0f) return true;
        if (normal.y > 0.16f && at.y > lit.lo.y + KitRecipe.HeadRoom) return false;
        if (normal.x * to.x + normal.z * to.z > 0f) return true;
        if (normal.y > 0.16f) return false;
        for (int k = 0; k < 4; k++)
            if (Vector3.Dot(normal, new Vector3(k % 2 == 0 ? lit.lo.x : lit.hi.x, eye, k < 2 ? lit.lo.z : lit.hi.z) - at) > 0f) return true;
        return false;
    }

    public void AddInside(KitRecipe r, Vector3 corner, Quaternion turn, bool mirrored = false)
    {
        if (leavesWithin || r.inside.Count == 0) return;
        bool was = PlaceRecipe(r, corner, turn), apart = perSolid;
        perSolid = true;
        try
        {
            doorsAt = DoorsOf(r);
            foreach (var s in r.inside) Add(s.Looked(IndoorLook(s.look, FromADoor(doorsAt, s.at))), corner, turn, mirrored ? r.frontage : float.NaN);
            doorsAt = null;
        }
        finally
        {
            inRecipe = was;
            perSolid = apart;
        }
    }

    public enum Bone { None, Rib, Vertebra }

    public static Bone BoneOf(string look) => CityLooks.Of(look)?.Bone ?? Bone.None;

    public const int BoneSides = 8;
    public const float StoutBone = 0.6f, SlightBone = 0.3f;

    public static int SidesOf(float thick) => thick >= StoutBone ? BoneSides : thick >= SlightBone ? 6 : 5;

    public const float RibTip = 0.62f, RibHead = 0.12f, RibBow = 0.25f, RibStation = 0.3f, SlightStation = 0.5f, VertebraWaist = 0.74f, VertebraBody = 0.78f, ProcessThick = 0.28f;

    void Rib(Skin k, KitSolid s, Vector3 corner, Quaternion turn, float mirrorFrontage)
    {
        var size = s.size;
        int along = size.x >= size.y && size.x >= size.z ? 0 : size.y >= size.z ? 1 : 2;
        int u = (along + 1) % 3, v = (along + 2) % 3;
        var axes = new[] { s.turn * Vector3.right, s.turn * Vector3.up, s.turn * Vector3.forward };
        var ea = axes[along];
        float len = size[along];
        bool footFirst = (s.at - ea * len * 0.5f).y <= (s.at + ea * len * 0.5f).y + 1e-4f;
        if (!footFirst) ea = -ea;
        bool joined = s.course > 0f && s.course <= 1f;
        float tip = joined ? s.course : RibTip;
        var eu = axes[u];
        var ev = axes[v];
        float ru = size[u] * 0.5f, rv = size[v] * 0.5f;
        int sides = SidesOf(Mathf.Max(size[u], size[v]));
        int stations = joined ? 1 : Mathf.Clamp(Mathf.CeilToInt(len / (sides == BoneSides ? RibStation : SlightStation)), 2, 8);
        float bow = len > 1.2f ? Mathf.Min(ru, rv) * RibBow : 0f;
        var rings = new Vector3[stations + 1][];
        for (int i = 0; i <= stations; i++)
        {
            float t = i / (float)stations;
            float r = Mathf.Lerp(1f, tip, t) * (joined ? 1f : 1f - RibHead + RibHead * Mathf.Max(Head(t), Head(1f - t))) * (1f - bow / Mathf.Max(Mathf.Min(ru, rv), 1e-4f));
            var c = s.at + ea * (t - 0.5f) * len + eu * bow * Mathf.Sin(Mathf.PI * t);
            rings[i] = new Vector3[sides];
            for (int j = 0; j < sides; j++)
            {
                float a = 2f * Mathf.PI * (j + 0.5f) / sides;
                rings[i][j] = c + eu * (Mathf.Cos(a) * ru * r) + ev * (Mathf.Sin(a) * rv * r);
            }
        }
        Tube(k, rings, corner, turn, mirrorFrontage, joined ? Ends.Last : Ends.Both);
    }

    static float Head(float t) => Mathf.Clamp01(1f - t * 6f);

    const int StubSides = 3;
    const float OnTheGround = 0.06f;
    static readonly float[] StoutAt = { 0f, 0.2f, 0.5f, 0.8f, 1f }, StoutWaist = { 0.92f, 1f, VertebraWaist, 1f, 0.92f };

    void Vertebra(Skin k, KitSolid s, Vector3 corner, Quaternion turn, float mirrorFrontage)
    {
        var up = s.turn * Vector3.up;
        var ex = s.turn * Vector3.right;
        var ez = s.turn * Vector3.forward;
        float h = s.size.y, rx = s.size.x * 0.5f * VertebraBody, rz = s.size.z * 0.5f * VertebraBody;
        int sides = SidesOf(Mathf.Max(s.size.x, s.size.z));
        bool stout = sides == BoneSides;
        float[] at = stout ? StoutAt : LaidAt, w = stout ? StoutWaist : LaidWaist;
        var rings = new Vector3[at.Length][];
        for (int i = 0; i < at.Length; i++)
        {
            var c = s.at + up * (at[i] - 0.5f) * h;
            rings[i] = new Vector3[sides];
            for (int j = 0; j < sides; j++)
            {
                float a = 2f * Mathf.PI * (j + 0.5f) / sides;
                rings[i][j] = c + ex * (Mathf.Cos(a) * rx * w[i]) + ez * (Mathf.Sin(a) * rz * w[i]);
            }
        }
        Tube(k, rings, corner, turn, mirrorFrontage, up.y > 0.7f && s.at.y - h * 0.5f < OnTheGround ? Ends.Last : Ends.Both);
        if (s.size.x < SlightBone && s.size.z < SlightBone) return;
        float pr = Mathf.Min(s.size.x, s.size.z) * 0.5f * ProcessThick, py = h * ProcessThick * 0.5f;
        foreach (var side in new[] { ex * (s.size.x * 0.5f), -ex * (s.size.x * 0.5f), -ez * (s.size.z * 0.5f) })
        {
            var outward = side.normalized;
            var across = Vector3.Cross(outward, up).normalized;
            var root = s.at + side * (VertebraBody * 0.8f);
            var end = s.at + side - outward * pr * 0.1f;
            var stub = new Vector3[2][];
            for (int i = 0; i < 2; i++)
            {
                var c = i == 0 ? root : end;
                float r = i == 0 ? 1f : 0.6f;
                stub[i] = new Vector3[StubSides];
                for (int j = 0; j < StubSides; j++)
                {
                    float a = 2f * Mathf.PI * (j + 0.5f) / StubSides;
                    stub[i][j] = c + across * (Mathf.Cos(a) * pr * r) + up * (Mathf.Sin(a) * py * r);
                }
            }
            Tube(k, stub, corner, turn, mirrorFrontage, Ends.Last);
        }
    }

    public static readonly float[] LaidAt = { 0f, 0.5f, 1f }, LaidWaist = { 1f, VertebraWaist, 1f };

    static readonly float[] BuriedAt = { 0f, 1f }, BuriedWaist = { 1f, 1f };

    void Laid(Skin k, KitSolid s, int along, Vector3 corner, Quaternion turn, float mirrorFrontage)
    {
        int u = (along + 1) % 3, v = (along + 2) % 3;
        var axes = new[] { s.turn * Vector3.right, s.turn * Vector3.up, s.turn * Vector3.forward };
        float len = s.size[along], ru = s.size[u] * 0.5f * VertebraBody, rv = s.size[v] * 0.5f * VertebraBody;
        int sides = SidesOf(Mathf.Sqrt(Mathf.Abs(s.size[u] * s.size[v])));
        bool buried = along == 1 && s.at.y < 0f;
        float[] at = buried ? BuriedAt : LaidAt, waist = buried ? BuriedWaist : LaidWaist;
        var rings = new Vector3[at.Length][];
        for (int i = 0; i < at.Length; i++)
        {
            var c = s.at + axes[along] * (at[i] - 0.5f) * len;
            rings[i] = new Vector3[sides];
            for (int j = 0; j < sides; j++)
            {
                float a = 2f * Mathf.PI * (j + 0.5f) / sides;
                rings[i][j] = c + axes[u] * (Mathf.Cos(a) * ru * waist[i]) + axes[v] * (Mathf.Sin(a) * rv * waist[i]);
            }
        }
        Tube(k, rings, corner, turn, mirrorFrontage, buried ? Ends.None : Ends.Both);
    }

    enum Ends { Both, Last, None }

    void Tube(Skin k, Vector3[][] rings, Vector3 corner, Quaternion turn, float mirrorFrontage, Ends ends = Ends.Both)
    {
        int n = rings[0].Length;
        var centres = new Vector3[rings.Length];
        for (int i = 0; i < rings.Length; i++)
        {
            var c = Vector3.zero;
            foreach (var p in rings[i]) c += p;
            centres[i] = c / n;
        }
        for (int i = 0; i + 1 < rings.Length; i++)
            for (int j = 0; j < n; j++)
            {
                int jj = (j + 1) % n;
                Plotted(k, new[] { rings[i][j], rings[i][jj], rings[i + 1][jj], rings[i + 1][j] }, (centres[i] + centres[i + 1]) * 0.5f, corner, turn, mirrorFrontage);
            }
        if (ends == Ends.None) return;
        if (ends == Ends.Both) Plotted(k, rings[0], centres[1], corner, turn, mirrorFrontage);
        Plotted(k, rings[rings.Length - 1], centres[rings.Length - 2], corner, turn, mirrorFrontage);
    }

    void Plotted(Skin k, Vector3[] plot, Vector3 inside, Vector3 corner, Quaternion turn, float mirrorFrontage)
    {
        bool mirrored = !float.IsNaN(mirrorFrontage);
        var mid = Vector3.zero;
        foreach (var p in plot) mid += p;
        mid /= plot.Length;
        var n = Vector3.Cross(plot[1] - plot[0], plot[2] - plot[0]);
        if (n.sqrMagnitude < 1e-14f) return;
        bool outward = Vector3.Dot(n, mid - inside) >= 0f;
        var normalPlot = (outward ? n : -n).normalized;
        k = Lit(k, mid, normalPlot);
        if (mirrored) normalPlot.x = -normalPlot.x;
        var normal = (turn * normalPlot).normalized;
        bool flip = outward == mirrored;
        int first = k.vertices.Count;
        foreach (var p in plot)
        {
            var q = p;
            if (mirrored) q.x = mirrorFrontage - q.x;
            k.vertices.Add(corner + turn * q);
            k.normals.Add(normal);
        }
        for (int i = 1; i + 1 < plot.Length; i++)
        {
            k.triangles.Add(first);
            k.triangles.Add(flip ? first + i + 1 : first + i);
            k.triangles.Add(flip ? first + i : first + i + 1);
        }
    }

    void Face(Skin k, Vector3[] local, KitSolid s, Vector3 corner, Quaternion turn, float mirrorFrontage)
    {
        bool mirrored = !float.IsNaN(mirrorFrontage);
        var a = local[0];
        var n = Vector3.Cross(local[1] - a, local[2] - a);
        var mid = Vector3.zero;
        foreach (var p in local) mid += p;
        mid /= local.Length;
        bool outward = Vector3.Dot(n, mid) >= 0f;
        var scaled = new Vector3(Inverse(s.size.x), Inverse(s.size.y), Inverse(s.size.z));
        var inPlot = s.turn * Vector3.Scale(outward ? n : -n, scaled);
        k = Lit(k, s.at + s.turn * Vector3.Scale(mid, s.size), inPlot);
        var laying = KitPaintings.Of(k.look)?.laying ?? default;
        var facing = inPlot;
        if (mirrored) inPlot.x = -inPlot.x;
        var normal = (turn * inPlot).normalized;
        bool flip = outward == mirrored, turned = Turned(plain ? Squared(s.shape) : s.shape, mid);
        int first = k.vertices.Count;
        Vector3 RoundNormal(Vector3 p)
        {
            var way = s.turn * Vector3.Scale(Roundness(s.shape, p), scaled);
            if (mirrored) way.x = -way.x;
            return (turn * way).normalized;
        }
        foreach (var p in local)
        {
            var q = s.at + s.turn * Vector3.Scale(p, s.size);
            if (mirrored) q.x = mirrorFrontage - q.x;
            k.vertices.Add(corner + turn * q);
            k.normals.Add(turned ? RoundNormal(p) : normal);
            if (laying.ByTheMetre) GrownSkin.Lay(k.uvs, k.vertices.Count - 1, laying.On(s.at + s.turn * Vector3.Scale(p, s.size), facing, s.turn, sown));
        }
        for (int i = 1; i + 1 < local.Length; i++)
        {
            k.triangles.Add(first);
            k.triangles.Add(flip ? first + i + 1 : first + i);
            k.triangles.Add(flip ? first + i : first + i + 1);
        }
    }

    static bool Turned(SolidShape shape, Vector3 mid) => shape is SolidShape.Round or SolidShape.Smooth or SolidShape.Dome && Mathf.Abs(mid.x) + Mathf.Abs(mid.z) > 1e-3f;

    static Vector3 Roundness(SolidShape shape, Vector3 p) => shape == SolidShape.Dome ? new Vector3(4f * p.x, p.y + 0.5f, 4f * p.z) : new Vector3(p.x, 0f, p.z);

    static float Inverse(float v) => Mathf.Abs(v) > 1e-6f ? 1f / v : 0f;

    public const int Sides = KitCost.RoundSides, DomeSides = KitCost.DomeSides, DomeRings = KitCost.DomeRings;

    static readonly Dictionary<SolidShape, Vector3[][]> faces = new();

    public static Vector3[][] Faces(SolidShape shape)
    {
        lock (faces)
        {
            if (!faces.TryGetValue(shape, out var f)) faces[shape] = f = Make(shape);
            return f;
        }
    }

    static Vector3 P(float x, float y, float z) => new Vector3(x, y, z);

    static List<Vector3[]> Dome(int high, int sides)
    {
        var rings = new Vector3[high][];
        for (int r = 0; r < high; r++)
        {
            float up = Mathf.PI * 0.5f * r / high;
            rings[r] = Ring(-0.5f + Mathf.Sin(up), 0.5f * Mathf.Cos(up), sides);
        }
        var f = new List<Vector3[]> { rings[0] };
        for (int r = 0; r + 1 < high; r++)
            for (int i = 0; i < sides; i++)
            {
                int j = (i + 1) % sides;
                f.Add(new[] { rings[r][i], rings[r][j], rings[r + 1][j], rings[r + 1][i] });
            }
        for (int i = 0; i < sides; i++) f.Add(new[] { rings[high - 1][i], rings[high - 1][(i + 1) % sides], P(0f, 0.5f, 0f) });
        return f;
    }

    static Vector3[][] Make(SolidShape shape)
    {
        var f = new List<Vector3[]>();
        switch (shape)
        {
            case SolidShape.Prism:
                f.Add(new[] { P(-0.5f, -0.5f, -0.5f), P(0.5f, -0.5f, -0.5f), P(0f, 0.5f, -0.5f) });
                f.Add(new[] { P(-0.5f, -0.5f, 0.5f), P(0f, 0.5f, 0.5f), P(0.5f, -0.5f, 0.5f) });
                f.Add(new[] { P(-0.5f, -0.5f, -0.5f), P(-0.5f, -0.5f, 0.5f), P(0.5f, -0.5f, 0.5f), P(0.5f, -0.5f, -0.5f) });
                f.Add(new[] { P(-0.5f, -0.5f, -0.5f), P(0f, 0.5f, -0.5f), P(0f, 0.5f, 0.5f), P(-0.5f, -0.5f, 0.5f) });
                f.Add(new[] { P(0.5f, -0.5f, -0.5f), P(0.5f, -0.5f, 0.5f), P(0f, 0.5f, 0.5f), P(0f, 0.5f, -0.5f) });
                break;
            case SolidShape.Pyramid:
            case SolidShape.Thatch:
                var apex = P(0f, 0.5f, 0f);
                var b = new[] { P(-0.5f, -0.5f, -0.5f), P(0.5f, -0.5f, -0.5f), P(0.5f, -0.5f, 0.5f), P(-0.5f, -0.5f, 0.5f) };
                f.Add(b);
                for (int i = 0; i < 4; i++) f.Add(new[] { b[i], b[(i + 1) % 4], apex });
                break;
            case SolidShape.Round:
            case SolidShape.Smooth:
            case SolidShape.Cone:
            case SolidShape.RoundThatch:
                bool pointed = shape != SolidShape.Round && shape != SolidShape.Smooth;
                int sides = shape == SolidShape.Smooth ? KitCost.SmoothSides : Sides;
                var low = Ring(-0.5f, 0.5f, sides);
                var high = Ring(0.5f, 0.5f, sides);
                f.Add(low);
                if (!pointed) f.Add(high);
                for (int i = 0; i < sides; i++)
                {
                    int j = (i + 1) % sides;
                    f.Add(pointed ? new[] { low[i], low[j], P(0f, 0.5f, 0f) } : new[] { low[i], low[j], high[j], high[i] });
                }
                break;
            case SolidShape.Dome:
                f = Dome(DomeRings, DomeSides);
                break;
            default:
                for (int axis = 0; axis < 3; axis++)
                    for (int side = -1; side <= 1; side += 2)
                    {
                        var q = new Vector3[4];
                        for (int c = 0; c < 4; c++)
                        {
                            float u = (c == 1 || c == 2) ? 0.5f : -0.5f, v = c >= 2 ? 0.5f : -0.5f;
                            q[c] = axis == 0 ? P(side * 0.5f, u, v) : axis == 1 ? P(u, side * 0.5f, v) : P(u, v, side * 0.5f);
                        }
                        f.Add(q);
                    }
                break;
        }
        return f.ToArray();
    }

    static Vector3[] Ring(float y, float r, int sides)
    {
        var p = new Vector3[sides];
        for (int i = 0; i < sides; i++)
        {
            float a = 2f * Mathf.PI * i / sides;
            p[i] = new Vector3(r * Mathf.Cos(a), y, r * Mathf.Sin(a));
        }
        return p;
    }

    public const string Indoors = " indoors";

    public static string Outdoors(string look)
    {
        if (!look.EndsWith(Indoors)) return look;
        look = look.Substring(0, look.Length - Indoors.Length);
        if (look.EndsWith(Farthest)) return look.Substring(0, look.Length - Farthest.Length);
        return look.EndsWith(Far) ? look.Substring(0, look.Length - Far.Length) : look;
    }

    public const string Worn = " worn", Fine = " fine", Sheltered = " sheltered", Sooted = " sooted", Afar = " afar";
    public const float ShelteredShade = 0.88f, SootShare = 0.62f;
    public static readonly Color Soot = new(0.07f, 0.055f, 0.045f);

    public static bool IsSheltered(string look) => look.EndsWith(Sheltered) || look.EndsWith(Sooted);

    public static string Unsheltered(string look) => look.EndsWith(Sheltered) ? look.Substring(0, look.Length - Sheltered.Length) : look.EndsWith(Sooted) ? look.Substring(0, look.Length - Sooted.Length) : look;

    public static Color ShelteredOf(string look, Color c)
    {
        if (look.EndsWith(Sooted)) return new Color(Mathf.Lerp(c.r, Soot.r, SootShare), Mathf.Lerp(c.g, Soot.g, SootShare), Mathf.Lerp(c.b, Soot.b, SootShare), c.a);
        return new Color(c.r * ShelteredShade, c.g * ShelteredShade, c.b * ShelteredShade, c.a);
    }

    public static string Unworn(string look) => look.EndsWith(Worn) ? look.Substring(0, look.Length - Worn.Length) : look.EndsWith(Fine) ? look.Substring(0, look.Length - Fine.Length) : look;

    public static Color WornOf(string look, Color c)
    {
        float grey = (c.r + c.g + c.b) / 3f;
        var faded = Color.Lerp(c, new Color(grey, grey, grey, c.a), 0.55f);
        return CityLooks.Of(look)?.WornTint is { } tint ? tint.On(c) : new Color(faded.r * 0.78f, faded.g * 0.77f, faded.b * 0.74f, c.a);
    }

    public static Color FineOf(string look, Color c) => CityLooks.Of(look)?.FineTint is { } tint ? tint.On(c) : c;

    public static Color ColourOf(string look)
    {
        if (look.EndsWith(Indoors))
        {
            var c = ColourOf(Outdoors(look));
            float shade = ShadeOf(look);
            return new Color(c.r * shade, c.g * shade, c.b * shade, c.a);
        }
        if (look.EndsWith(Afar)) return ColourOf(look.Substring(0, look.Length - Afar.Length));
        if (IsSheltered(look)) return ShelteredOf(look, ColourOf(Unsheltered(look)));
        if (look.EndsWith(Worn)) return WornOf(Unworn(look), ColourOf(Unworn(look)));
        if (look.EndsWith(Fine)) return FineOf(Unworn(look), ColourOf(Unworn(look)));
        if (look == CityLooks.Missing) return Swatches.Missing.colour;
        if (KitPaintings.Of(look) is { } painting) return painting.Mean;
        if (CityLooks.IsShared(look)) return CityLooks.SharedSwatch(look).colour;
        var l = CityLooks.Of(look);
        return l != null ? l.Colour : new Color(1f, 0f, 1f);
    }

    public static string PaintOf(string look)
    {
        look = Outdoors(look);
        if (look.EndsWith(Afar)) look = look.Substring(0, look.Length - Afar.Length);
        look = Unworn(Unsheltered(look));
        if (CityLooks.IsShared(look)) return CityLooks.SharedPaint(look).ToString();
        var l = CityLooks.Of(look);
        return l != null ? l.paint : "Stone";
    }
}

public sealed class KitLevel
{
    public readonly float cells, fineCells, least;
    public readonly string finePart, apartPart;
    public readonly bool plain, within, grownWhole;

    public KitLevel(float cells, float fineCells, string finePart, string apartPart, bool plain, float least = KitMesh.PlainLeast, bool within = false, bool grownWhole = false)
    {
        this.within = within;
        this.grownWhole = grownWhole;
        this.apartPart = apartPart;
        this.cells = cells;
        this.fineCells = fineCells;
        this.finePart = finePart;
        this.plain = plain;
        this.least = least;
    }
}
