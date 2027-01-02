using System.Collections.Generic;
using UnityEngine;

// A building or a piece of furniture as a building kit recipe (C31, D18): the parts it is made of, each as plain shapes with their looks, in a plot's frame (x along the street from the plot's left corner, z back from the street, y up from the ground); the whole thing near, a block with its roof's shape and wall's colour for the middle distance, and for an open building its inside (floor, inner walls, what stands in it); its door leaves (C62, KitLeaf: each settled on its jamb the first time they are asked for), its rooms (C59: the floor a person stands on inside, walled or open, each reached from a door by its threshold), what is drawn of them only near (within: the floor, the hanging) and, for a kind no one enters, why (shut); its doors on the street side, where one sits or lies, its window parts where its light shows at night (F53, windows: CityWindows) and its glows (F55, glows: a lived-in house's light through its kelp sides, a hut's smoke hole), the light each of its rooms is lit by (KitStorey, storeys: its box, its doorways, its hearth, its lamp, where a fire burns that no shape of it shows (flame), its windows and its small lights, as World/IndoorLight wants them; where a person must be able to stand in it, the floor left clear, the line its wall's inside runs on, and what it should hold and does not, wanting), the stairs grown or carved in it that no part says (KitClimb, climbs: each tread's middle from the foot up, for the body that walks the town, core/Islands/TownWalk.cs), where a hand rail stands that is too thin to be a shape for feet and must stop them all the same (rails: along its foot, and how high), its ladders (foot, head and width), the things in it a hand can strike or take (KitMark, marks: Handled measures whatever is drawn while it runs), and the house's seeded variety. Unity's kit draws what it lists; the recipe knows nothing of Unity. What gives way to a body unless it is as tall as one (small growth) is soft. A recipe may say its own plain shapes (Plain: a boarded wall as one box, a window as two) and mark the solids they stand for (Fine to FineTo), which the plain level then leaves out.
public readonly struct KitDoor
{
    public readonly Vector3 at;
    public readonly float wide, high;

    public KitDoor(Vector3 at, float wide, float high)
    {
        this.at = at;
        this.wide = wide;
        this.high = high;
    }
}

public readonly struct KitRoom
{
    public readonly Vector3 lo, hi;
    public readonly bool walled;
    public readonly float face, roof;

    public KitRoom(Vector3 lo, Vector3 hi, bool walled, float face = float.NaN, float roof = float.PositiveInfinity)
    {
        this.lo = lo;
        this.hi = hi;
        this.walled = walled;
        this.face = face;
        this.roof = roof;
    }

    public float Face => float.IsNaN(face) ? lo.z : face;

    public Vector3 Middle => new Vector3((lo.x + hi.x) * 0.5f, lo.y, (lo.z + hi.z) * 0.5f);

    public KitRoom Moved(Vector3 by) => new(lo + by, hi + by, walled, face + by.z, roof + by.y);

    public bool Holds(float x, float z, float slack = 0f) => x >= lo.x - slack && x <= hi.x + slack && z >= lo.z - slack && z <= hi.z + slack;
}

public sealed class KitHinge
{
    public readonly Vector3 at, axis, restsOn;

    public KitHinge(Vector3 at, Vector3 axis, Vector3 restsOn)
    {
        this.at = at;
        this.axis = axis;
        this.restsOn = restsOn;
    }
}

public sealed class KitStorey
{
    public const float Out = 0.5f, OutUp = 0.08f;

    public Vector3 lo, hi;
    public readonly List<Vector3> doors = new();
    public readonly List<(Vector3 at, float size, string look)> windows = new(), small = new();
    public Vector3? fire, lamp, flame;
    public float fireMost = float.MaxValue, underfoot;
    public bool faces;
    public readonly List<(string what, Vector3 at)> stands = new();
    public readonly List<string> wanting = new();
    public readonly List<KitRoom> clear = new();
    public readonly List<Vector2> outline = new();

    public void Open((Vector3 at, float size) window) => windows.Add((window.at, window.size, null));

    public void Windowed(System.Func<float, float> size)
    {
        for (int k = 0; k < windows.Count; k++) windows[k] = (windows[k].at, size(windows[k].size), windows[k].look);
    }

    public KitStorey Moved(Vector3 by)
    {
        var s = new KitStorey { lo = lo + by, hi = hi + by, fire = fire + by, lamp = lamp + by, flame = flame + by, fireMost = fireMost, faces = faces };
        foreach (var d in doors) s.doors.Add(d + by);
        foreach (var w in windows) s.windows.Add((w.at + by, w.size, w.look));
        foreach (var l in small) s.small.Add((l.at + by, l.size, l.look));
        foreach (var t in stands) s.stands.Add((t.what, t.at + by));
        foreach (var o in outline) s.outline.Add(o + new Vector2(by.x, by.z));
        foreach (var c in clear) s.clear.Add(c.Moved(by));
        s.wanting.AddRange(wanting);
        return s;
    }

    public bool Holds(Vector3 p, float slack = 0f) => p.x >= lo.x - slack && p.x <= hi.x + slack && p.y >= lo.y - slack && p.y <= hi.y + slack && p.z >= lo.z - slack && p.z <= hi.z + slack;
}

public sealed class KitClimb
{
    public readonly string what;
    public readonly bool crawled;
    public readonly List<Vector3> treads = new();

    public KitClimb(string what, IEnumerable<Vector3> treads, bool crawled = false)
    {
        this.crawled = crawled;
        this.what = what;
        this.treads.AddRange(treads);
    }
}

public readonly struct KitMark
{
    public readonly string what;
    public readonly Vector3 at, size;
    public readonly Quaternion turn;

    public KitMark(string what, Vector3 at, Vector3 size, Quaternion turn)
    {
        this.what = what;
        this.at = at;
        this.size = size;
        this.turn = turn;
    }

    public KitMark Moved(Quaternion by, Vector3 to) => new(what, to + by * at, size, by * turn);
}

public enum RestPose { Seat, Floor, Edge, Astride, Slung, Lean, Lying }

public readonly struct KitRest
{
    public readonly Vector3 at;
    public readonly float facing;
    public readonly bool lying;
    public readonly int takes;
    public readonly string piece;
    public readonly RestPose pose;

    public KitRest(Vector3 at, float facing, bool lying, int takes, string piece) : this(at, facing, lying ? RestPose.Lying : RestPose.Seat, takes, piece) { }

    public KitRest(Vector3 at, float facing, RestPose pose, int takes, string piece)
    {
        this.at = at;
        this.facing = facing;
        this.pose = pose;
        lying = pose == RestPose.Lying;
        this.takes = takes;
        this.piece = piece;
    }

    public static float Lowest(RestPose pose) => pose switch
    {
        RestPose.Floor or RestPose.Lying => 0f,
        RestPose.Edge => 0.2f,
        RestPose.Lean => 0.6f,
        _ => 0.3f,
    };

    public static float Highest(RestPose pose) => pose switch
    {
        RestPose.Floor => 0.3f,
        RestPose.Lean => 1.3f,
        RestPose.Lying => 1.6f,
        RestPose.Slung or RestPose.Astride => 1f,
        _ => 0.8f,
    };

    public Vector3 Way => Quaternion.Euler(0f, facing, 0f) * Vector3.forward;

    public static float Bearing(Quaternion turn, float facing = 0f)
    {
        var way = turn * (Quaternion.Euler(0f, facing, 0f) * Vector3.forward);
        return Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;
    }
}

public readonly struct KitVariant
{
    public const int Talls = 2, DoorSides = 3, Extras = 2, Ages = 4;
    public const int Count = Talls * DoorSides * Extras * Ages;

    public readonly int tall, door, extra, age;

    public KitVariant(int index)
    {
        index = ((index % Count) + Count) % Count;
        age = index % Ages;
        index /= Ages;
        extra = index % Extras;
        index /= Extras;
        door = index % DoorSides;
        tall = index / DoorSides;
    }

    public int Index => ((tall * DoorSides + door) * Extras + extra) * Ages + age;

    public float DoorAt(float from, float to, float wide) => door switch
    {
        0 => from + wide * 0.5f + 0.4f,
        2 => to - wide * 0.5f - 0.4f,
        _ => (from + to) * 0.5f,
    };

    public override string ToString() => $"{(tall == 1 ? "tall" : "low")}, door {(door == 0 ? "left" : door == 1 ? "middle" : "right")}, {(extra == 1 ? "with its lean-to" : "plain")}, roof age {age}";
}

public sealed class KitRecipe
{
    public readonly string city, type;
    public readonly BuildingRole role;
    public readonly bool open;
    public readonly float frontage, depth;
    public readonly int seed;
    public KitVariant variant;
    public float floor;
    public bool dressed;
    public int tone;
    public string sign = "";
    public float waterline = -1f, sunk;
    public bool nearOnly, soft;
    public KitRecipe afar;
    public KitHinge hinge;
    public Vector3 shipLo, shipHi;
    public Vector3? fire;

    public bool HoldsShip => shipHi.z > shipLo.z;

    public const float ShipKeel = 0.5f, ShipRail = 1f;

    public void ShipOn(Vector3 lo, Vector3 hi)
    {
        shipLo = lo;
        shipHi = hi;
    }

    public bool Rides => waterline >= 0f;
    public readonly List<KitPart> parts = new();
    public readonly List<string> partLooks = new();
    public readonly List<KitSolid> near = new(), block = new(), inside = new(), within = new(), windows = new(), glows = new(), plain = new();
    readonly List<(int from, int to)> fine = new();
    int fineFrom, fineDeep;
    public readonly List<GabledThatch.Laid> thatches = new();
    public readonly List<GrownSkin> grown = new();

    public void LetGrownGo()
    {
        grown.Clear();
        grown.TrimExcess();
    }

    public readonly List<KitCanopy> canopies = new();
    public readonly List<KitStorey> storeys = new();
    public readonly List<(Vector3 foot, Vector3 head, float wide)> ladders = new();
    public readonly List<KitClimb> climbs = new();
    public readonly List<KitMark> marks = new();
    public readonly List<KitRoom> rooms = new(), thresholds = new(), besides = new();
    readonly List<KitLeaf> leaves = new();
    readonly List<KitLeaf.Choice> choices = new();

    public List<KitLeaf> Leaves
    {
        get
        {
            lock (choices)
            {
                foreach (var c in choices)
                {
                    foreach (var l in c.Settle(this))
                    {
                        l.doorway = doorways;
                        leaves.Add(l);
                    }
                    doorways++;
                }
                choices.Clear();
            }
            return leaves;
        }
    }

    int doorways;

    public int Doorways => doorways + choices.Count;

    public void Hang(KitLeaf.Choice choice) => choices.Add(choice);

    public int Hung => leaves.Count + choices.Count;

    public bool AllHung => choices.Count == 0;
    public string shut;
    public float coarse;

    public const float Body = 0.3f, HeadRoom = 1.9f, AtTheDoor = 0.2f;

    public bool Entered => rooms.Count > 0;

    public bool Walled => rooms.Exists(x => x.walled);

    public void Room(Vector3 lo, Vector3 hi, bool walled = true) => rooms.Add(new KitRoom(lo, hi, walled));

    public void Threshold(Vector3 lo, Vector3 hi, float face = float.NaN) => thresholds.Add(new KitRoom(lo, hi, true, face));

    public void StandsBeside(Vector3 lo, Vector3 hi) => besides.Add(new KitRoom(lo, hi, true));

    public void Shut(string why) => shut = why;
    public readonly List<KitDoor> doors = new();
    public readonly List<KitRest> rests = new();
    public readonly List<string> placed = new();
    public readonly List<(string type, Vector3 front, Vector3 faces)> placedAt = new();
    public readonly List<(string type, int from, int count)> placedInside = new();
    List<KitSolid> into;
    int current = -1;

    public static KitRecipe Thing(string city, string type, float frontage, float depth, int seed) => new(city, type, default, true, frontage, depth, seed);

    public KitRecipe(string city, string type, BuildingRole role, bool open, float frontage, float depth, int seed, KitVariant variant = default)
    {
        this.city = city;
        this.type = type;
        this.role = role;
        this.open = open;
        this.frontage = frontage;
        this.depth = depth;
        this.seed = seed;
        this.variant = variant;
        into = near;
    }

    public static KitRecipe Made(string of, string type, float wide, float deep) => new(of, type, BuildingRole.Street, true, wide, deep, 1);

    public BoneForm Bones = BoneForm.Fitted;

    public bool Inside
    {
        get => into == inside;
        set => into = value ? inside : near;
    }

    public bool Within
    {
        get => into == within;
        set => into = value ? within : near;
    }

    public void Begin(KitPart part, string look)
    {
        parts.Add(part);
        partLooks.Add(look);
        current = parts.Count - 1;
    }

    public void Handled(string what, System.Action draw)
    {
        if (what == null)
        {
            draw();
            return;
        }
        int solids = into.Count;
        var began = new Dictionary<GrownSkin, int>();
        foreach (var g in grown) began[g] = g.vertices.Count;
        draw();
        var lo = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
        var hi = -lo;
        for (int i = solids; i < into.Count; i++)
        {
            into[i].Bounds(out var a, out var b);
            lo = Vector3.Min(lo, a);
            hi = Vector3.Max(hi, b);
        }
        foreach (var g in grown)
            for (int i = began.TryGetValue(g, out int from) ? from : 0; i < g.vertices.Count; i++)
            {
                lo = Vector3.Min(lo, g.vertices[i]);
                hi = Vector3.Max(hi, g.vertices[i]);
            }
        if (hi.x >= lo.x) marks.Add(new KitMark(what, (lo + hi) * 0.5f, hi - lo, Quaternion.identity));
    }

    public bool Extent(out Vector3 lo, out Vector3 hi)
    {
        lo = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
        hi = -lo;
        foreach (var s in near)
        {
            s.Bounds(out var a, out var b);
            lo = Vector3.Min(lo, a);
            hi = Vector3.Max(hi, b);
        }
        foreach (var g in grown)
            foreach (var v in g.vertices)
            {
                lo = Vector3.Min(lo, v);
                hi = Vector3.Max(hi, v);
            }
        return hi.x >= lo.x;
    }

    public void Ladder(Vector3 foot, Vector3 head, float wide) => ladders.Add((foot, head, wide));

    public const float Settles = 0.15f;

    public void Add(SolidShape shape, string look, Vector3 at, Vector3 size, Quaternion turn, int tris = 0, float course = 0f)
    {
        var s = new KitSolid(shape, look, current, at, size, turn, tris, course, Bones);
        s.Bounds(out var lo, out _);
        if (lo.y < 0f && lo.y > -Settles) s = new KitSolid(shape, look, current, at - new Vector3(0f, lo.y, 0f), size, turn, tris, course, Bones);
        into.Add(s);
    }

    public void Box(string look, Vector3 lo, Vector3 hi, int tris = 0, float course = 0f) =>
        Add(SolidShape.Box, look, (lo + hi) * 0.5f, hi - lo, Quaternion.identity, tris, course);

    public void Fine()
    {
        if (fineDeep++ == 0) fineFrom = near.Count;
    }

    public void FineTo()
    {
        if (--fineDeep == 0 && near.Count > fineFrom) fine.Add((fineFrom, near.Count));
    }

    public bool FineIn(int solid)
    {
        int lo = 0, hi = fine.Count - 1;
        while (lo <= hi)
        {
            int mid = (lo + hi) / 2;
            if (solid < fine[mid].from) hi = mid - 1;
            else if (solid >= fine[mid].to) lo = mid + 1;
            else return true;
        }
        return false;
    }

    public void Plain(SolidShape shape, string look, Vector3 at, Vector3 size, Quaternion turn)
    {
        if (into == near) plain.Add(new KitSolid(shape, look, -1, at, size, turn, KitCost.Of(shape), 0f, BoneForm.Plain));
    }

    public void PlainBox(string look, Vector3 lo, Vector3 hi) => Plain(SolidShape.Box, look, (lo + hi) * 0.5f, hi - lo, Quaternion.identity);

    public void Block(SolidShape shape, string look, Vector3 lo, Vector3 hi, float turnY = 0f) =>
        block.Add(new KitSolid(shape, look, -1, (lo + hi) * 0.5f, Turned(hi - lo, turnY), Quaternion.Euler(0f, turnY, 0f), KitCost.Block(shape)));

    static Vector3 Turned(Vector3 size, float turnY) => Mathf.Abs(Mathf.DeltaAngle(turnY, 90f)) < 1f ? new Vector3(size.z, size.y, size.x) : size;

    public void Rest(Vector3 at, float facing, bool lying, int takes = 1) => rests.Add(new KitRest(at, facing, lying, takes, type));

    public void Rest(Vector3 at, float facing, RestPose pose, int takes = 1) => rests.Add(new KitRest(at, facing, pose, takes, type));

    public void Window(Vector3 lo, Vector3 hi) =>
        windows.Add(new KitSolid(SolidShape.Box, CityLooks.Window, -1, (lo + hi) * 0.5f, hi - lo, Quaternion.identity, KitCost.Of(SolidShape.Box), 0f, BoneForm.Plain));

    public void Glow(SolidShape shape, string look, Vector3 at, Vector3 size, Quaternion turn) =>
        glows.Add(new KitSolid(shape, look, -1, at, size, turn, KitCost.Of(shape), 0f, BoneForm.Plain));

    public void Door(float x, float wide, float high, float z = 0f, float y = -1f) => doors.Add(new KitDoor(new Vector3(x, y < 0f ? floor : y, z), wide, high));

    public readonly List<(Vector3 from, Vector3 to, float high)> rails = new();

    public void Rail(Vector3 from, Vector3 to, float high = 1f) => rails.Add((from, to, high));

    public void Place(KitRecipe piece, float x, float z, float turnY, float y = -1f)
    {
        var by = Quaternion.Euler(0f, turnY, 0f);
        var to = new Vector3(x, y < 0f ? floor : y, z) - by * new Vector3(piece.frontage * 0.5f, 0f, piece.depth * 0.5f);
        int first = parts.Count, from = into.Count;
        parts.AddRange(piece.parts);
        partLooks.AddRange(piece.partLooks);
        foreach (var s in piece.near) into.Add(s.Moved(by, to, s.part + first));
        foreach (var g in piece.grown) Grow(g, by, to);
        foreach (var g in piece.glows) glows.Add(g.Moved(by, to, -1));
        foreach (var l in piece.rails) rails.Add((to + by * l.from, to + by * l.to, l.high));
        if (into == inside) placedInside.Add((piece.type, from, into.Count - from));
        foreach (var r in piece.rests) rests.Add(new KitRest(to + by * r.at, r.facing + turnY, r.pose, r.takes, piece.type));
        foreach (var m in piece.marks) marks.Add(m.Moved(by, to));
        foreach (var (foot, head, wide) in piece.ladders) ladders.Add((to + by * foot, to + by * head, wide));
        placed.Add(piece.type);
        placedAt.Add((piece.type, to + by * new Vector3(piece.frontage * 0.5f, 0f, 0f), by * Vector3.back));
    }

    public void Grow(GrownSkin piece, Quaternion by, Vector3 to)
    {
        var g = grown.Find(k => k.look == piece.look && k.shown == piece.shown && k.within == (into == within || piece.within));
        if (g == null) grown.Add(g = new GrownSkin(piece.look, piece.shown, into == within || piece.within));
        int first = g.vertices.Count;
        foreach (var v in piece.vertices) g.vertices.Add(to + by * v);
        foreach (var n in piece.normals) g.normals.Add(by * n);
        for (int i = 0; i < piece.uvs.Count; i++) GrownSkin.Lay(g.uvs, first + i, piece.uvs[i]);
        foreach (int i in piece.triangles) g.triangles.Add(first + i);
    }

    public KitRecipe Restyled(System.Func<string, string> look)
    {
        var r = new KitRecipe(city, type, role, open, frontage, depth, seed, variant) { dressed = dressed, tone = tone, floor = floor, sign = sign, waterline = waterline, sunk = sunk, hinge = hinge, nearOnly = nearOnly, shipLo = shipLo, shipHi = shipHi };
        r.parts.AddRange(parts);
        foreach (var l in partLooks) r.partLooks.Add(look(l));
        foreach (var s in near) r.near.Add(s.Looked(look(s.look)));
        foreach (var s in inside) r.inside.Add(s.Looked(look(s.look)));
        foreach (var s in within) r.within.Add(s.Looked(look(s.look)));
        r.rooms.AddRange(rooms);
        r.thresholds.AddRange(thresholds);
        r.besides.AddRange(besides);
        foreach (var l in Leaves) r.leaves.Add(l.Looked(look));
        r.doorways = doorways;
        r.shut = shut;
        foreach (var s in block) r.block.Add(s.Looked(look(s.look)));
        foreach (var s in plain) r.plain.Add(s.Looked(look(s.look)));
        r.fine.AddRange(fine);
        r.windows.AddRange(windows);
        r.glows.AddRange(glows);
        r.doors.AddRange(doors);
        r.rests.AddRange(rests);
        r.placed.AddRange(placed);
        r.placedAt.AddRange(placedAt);
        r.placedInside.AddRange(placedInside);
        r.thatches.AddRange(thatches);
        foreach (var g in grown) r.grown.Add(g.Looked(look(g.look)));
        r.canopies.AddRange(canopies);
        r.storeys.AddRange(storeys);
        r.ladders.AddRange(ladders);
        r.climbs.AddRange(climbs);
        r.marks.AddRange(marks);
        return r;
    }

    public KitRecipe Shifted(Vector3 by, string type, float wide, float deep)
    {
        var r = new KitRecipe(city, type, role, open, wide, deep, seed, variant) { floor = floor, fire = fire + by, sign = sign };
        foreach (var l in Leaves) r.leaves.Add(l.Moved(by));
        r.doorways = doorways;
        r.shut = shut;
        r.parts.AddRange(parts);
        r.partLooks.AddRange(partLooks);
        foreach (var (from, to) in new[] { (near, r.near), (block, r.block), (inside, r.inside), (within, r.within), (windows, r.windows), (glows, r.glows), (plain, r.plain) })
            foreach (var s in from) to.Add(s.Moved(Quaternion.identity, by, s.part));
        foreach (var g in grown)
        {
            for (int i = 0; i < g.vertices.Count; i++) g.vertices[i] += by;
            r.grown.Add(g);
        }
        foreach (var c in canopies) r.canopies.Add(new KitCanopy(c.at + by, c.reach));
        foreach (var s in storeys) r.storeys.Add(s.Moved(by));
        foreach (var (foot, head, w) in ladders) r.ladders.Add((foot + by, head + by, w));
        foreach (var c in climbs) r.climbs.Add(new KitClimb(c.what, c.treads.ConvertAll(t => t + by), c.crawled));
        foreach (var k in rooms) r.rooms.Add(k.Moved(by));
        foreach (var k in thresholds) r.thresholds.Add(k.Moved(by));
        foreach (var k in besides) r.besides.Add(k.Moved(by));
        foreach (var d in doors) r.doors.Add(new KitDoor(d.at + by, d.wide, d.high));
        foreach (var t in rests) r.rests.Add(new KitRest(t.at + by, t.facing, t.pose, t.takes, t.piece));
        return r;
    }

    public IEnumerable<KitSolid> All
    {
        get
        {
            foreach (var s in near) yield return s;
            foreach (var s in within) yield return s;
            foreach (var s in inside) yield return s;
        }
    }

    public int Parts => parts.Count;

    public int NearTriangles
    {
        get
        {
            int t = 0;
            foreach (var s in All) t += s.tris;
            return t;
        }
    }

    public int OutsideTriangles
    {
        get
        {
            int t = 0;
            foreach (var s in near) t += s.tris;
            return t;
        }
    }

    public int InsideTriangles => NearTriangles - OutsideTriangles;

    public int BlockTriangles
    {
        get
        {
            int t = 0;
            foreach (var s in block) t += s.tris;
            return t;
        }
    }

    public HashSet<string> Looks
    {
        get
        {
            var h = new HashSet<string>();
            foreach (var s in All) h.Add(s.look);
            return h;
        }
    }

    public void Footprint(out Vector3 lo, out Vector3 hi)
    {
        lo = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
        hi = -lo;
        foreach (var s in All)
        {
            s.Bounds(out var a, out var b);
            lo = Vector3.Min(lo, a);
            hi = Vector3.Max(hi, b);
        }
    }

    public string Signature => System.FormattableString.Invariant($"{type}|{variant.Index}|{frontage:0.0}x{depth:0.0}");
}
