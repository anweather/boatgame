using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The city's doors and furnished rooms in play (C64; the owner: "doors on the houses that opens if you interact and it's unlocked ... interior furniture"): once the city is laid and its people made, CityIndoors is made on a worker (each building's leaves settled, gathered by doorway and matched to its door in the people's town; each walled room furnished for its household), and its meshes with it; then, a few a frame, each leaf is hung as a body of its own on its hinge (its mesh, its latch cord and the doorway's bar, a box collider while it stands in its doorway and as it swings, no rigid body so the feet's wall check meets it), and each room's furnishing drawn a piece at a time with a box collider for each piece that stops a walker. Each leaf swings to where its doorway's state says (CityIndoors.Open: open to its opens, else shut), StepEvery of the game clock, at Swings degrees a second, and stops short of any player's body in its way (BodyRoom), so it pushes nobody through; the cord hangs out while it is shut and unlocked, the bar lies across a doorway locked with nobody in. No new button (D7): looked at within reach with both hands empty it shows the aim ring, and a hand closed on it reaches to it (Sailor.Touch, C66) and, once there (PushAfter, as Sailor.TouchIn), pushes it: an unlocked leaf swings open or shut, a locked one pushed from the street moves a finger's width and rattles; each with its stuff's sound. The host decides (Shared.Doors): a crew member's push is asked of it (Door) and every other machine is told (DoorSwung). A room's pieces (each its own mesh, in the indoor shade of its distance from the nearest doorway, KitMesh.IndoorLook) are drawn only when the view is inside the building, or, within RoomReach, sees the piece through one of its doorways whose leaf stands open (OpenEnough) or that has none: the line from the eye to the piece's middle or top passes through the doorway's opening (SeenThrough), so what the doorway's edges hide is not drawn and a shut door shows nothing inside (the owner, on C64); leaves within LeafReach; after dark (its city's night, CityNight.LampsLit, C111) an oil lamp burns by each door that is still unlocked, its light within LampLightWithin; the places at each piece go to the town's ground (TownGround.uses). Every SaysEvery of world time it logs its doorways' states and a hash of them (CITY DOORS), for two machines to compare.
public class CityIndoorsShown : MonoBehaviour, ISharedDoors
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    public const float RoomReach = 40f, DoorwayBy = 0.6f, OpenEnough = 25f, LampBeside = 0.45f, LampOut = 0.35f, LampHigh = 0.92f, LampRange = 4.5f, LampBright = 1.4f, LampLightWithin = 30f, LeafReach = 70f, Swings = 140f, StepEvery = 0.2f, ReachOver = 0.6f, BodyRoom = 0.34f, TouchFor = 1.1f, PushAfter = 0.25f, RattleFor = 0.35f, Rattle = 1.5f, SaysEvery = 10f, StatesNear = 60f;
    public const int MadeAFrame = 12, LitRooms = IndoorLight.Rooms;
    public const float LitReach = 32f, BoxOut = 0.7f, BoxHigh = 5f, DoorOut = 0.3f, FireOver = 0.2f, LampOver = 0.05f, FireDay = 0.9f, FireEvening = 2.4f, FireAsleep = 1.2f, FireBanked = 0.25f, LampNight = 3.6f, LampLow = 0.9f, FireFlameFrom = 1f, FireFlame = 1.5f;
    static readonly float[] EdgeAt = { 0.35f, 0.65f, 0.95f };

    public static CityIndoorsShown Instance { get; private set; }

    public CityIndoors Indoors { get; private set; }
    public bool Ready { get; private set; }
    public string Said { get; private set; } = "not made";
    public int RoomsShown { get; private set; }
    public int PiecesShown { get; private set; }
    public long TrianglesShown { get; private set; }
    public int LampsLit { get; private set; }
    public int LeavesShown { get; private set; }
    public long FurnishedTriangles { get; private set; }
    public int Pushes { get; private set; }
    public int Rattles { get; private set; }

    sealed class Leaf
    {
        public KitLeaf leaf;
        public Transform hinge;
        public GameObject cord;
        public Collider collider;
        public float angle, rattle;
        public float sign;
        public Vector3[] edge;
    }

    sealed class Hung
    {
        public CityIndoors.Doorway doorway;
        public Transform building;
        public readonly List<Leaf> leaves = new();
        public GameObject bar, lamp;
        public Light light;
        public bool open, cordOut, barred;
        public DoorNow under;
        public bool known, emptyInn;
    }

    sealed class RoomShown
    {
        public int kit, doorway = -1;
        public Vector3 at;
        public Vector4 box, size, door, doorTwo, fire, lamp;
        public bool hasFire, hasLamp;
        public readonly List<(GameObject drawn, Vector3 middle, Vector3 top)> pieces = new();
        public bool any;
    }

    sealed class PieceMesh
    {
        public KitMesh mesh;
        public Vector3 middle, top;
        public string piece;
    }

    readonly List<Hung> shown = new();
    readonly List<RoomShown> rooms = new();
    readonly Dictionary<Collider, int> leafOf = new();
    readonly List<(KitMesh leaf, KitMesh cord)> leafMeshes = new();
    readonly List<KitMesh> barMeshes = new();
    readonly List<List<PieceMesh>> roomMeshes = new();
    GameObject lampLike;
    Transform root;
    CityScene city;
    float nextStep;
    double nextSay;
    double toldAgainAt = double.NegativeInfinity;
    public const float SwungToldAgainEvery = 5f;
    bool pointed, wasClosed;

    public static void Begin(CityScene c)
    {
        if (c == null || !c.Laid || Instance != null || c.Blocks == null) return;
        c.gameObject.AddComponent<CityIndoorsShown>().city = c;
    }

    void Awake()
    {
        Instance = this;
        Shared.Doors = this;
    }

    void OnDestroy()
    {
        if (Ready && city != null && Indoors != null)
            foreach (var (doorway, open, under) in Indoors.AllSwung()) Shared.DoorsKept.Keep(city.Centre, doorway, open, under);
        IndoorLight.None();
        if (Instance == this) Instance = null;
        if (Shared.Doors == (ISharedDoors)this) Shared.Doors = null;
    }

    IEnumerator Start()
    {
        var face = CityFaces.People as CityPeopleFace;
        float until = GameClock.Time + 180f;
        while (face != null && face.Folk == null && GameClock.Time < until) yield return null;
        var folk = face?.Folk;
        var ground = face?.Ground;
        var kits = new List<CityIndoors.Kit>();
        foreach (var k in city.Blocks.kits) kits.Add(new CityIndoors.Kit(k.recipe, k.corner, k.turn, k.mirrored, k.plot));
        float began = GameClock.Time;
        var making = Task.Run(() =>
        {
            var made = new CityIndoors(kits, folk);
            foreach (var d in made.doorways)
            {
                var kit = made.kits[d.kit];
                float mf = kit.mirrored ? kit.recipe.frontage : float.NaN;
                foreach (var l in d.leaves)
                {
                    var lm = new KitMesh();
                    foreach (var s in l.At(0f, false)) lm.Add(s, Vector3.zero, Quaternion.identity, mf);
                    var cm = new KitMesh();
                    foreach (var s in l.cord) cm.Add(s, Vector3.zero, Quaternion.identity, mf);
                    lock (leafMeshes) leafMeshes.Add((lm, cm));
                }
                var bm = new KitMesh();
                foreach (var l in d.leaves)
                    foreach (var s in l.bar) bm.Add(s, Vector3.zero, Quaternion.identity, mf);
                barMeshes.Add(bm);
            }
            foreach (var room in made.rooms)
            {
                var kit = made.kits[room.kit];
                var doorsAt = KitMesh.DoorsOf(kit.recipe);
                var pieces = new List<PieceMesh>();
                foreach (var placed in room.furnished.placed)
                {
                    if (placed.recipe == null) continue;
                    var by = Quaternion.Euler(0f, placed.turn, 0f);
                    var to = placed.at - by * new Vector3(placed.recipe.frontage * 0.5f, 0f, placed.recipe.depth * 0.5f);
                    var m = new KitMesh();
                    float top = 0f;
                    string shade = KitMesh.IndoorLook("", KitMesh.FromADoor(doorsAt, placed.at));
                    foreach (var sd in placed.recipe.near)
                    {
                        sd.Bounds(out _, out var hi);
                        top = Mathf.Max(top, hi.y);
                        m.Add(sd.Moved(by, to, -1).Looked(ByStanding(KitMesh.Outdoors(sd.look), room.furnished.household.standing) + shade), kit.corner, kit.turn, kit.mirrored ? kit.recipe.frontage : float.NaN);
                    }
                    pieces.Add(new PieceMesh { mesh = m, middle = placed.at + Vector3.up * (top * 0.5f), top = placed.at + Vector3.up * top, piece = placed.piece });
                }
                roomMeshes.Add(pieces);
                if (ground != null)
                    lock (ground.uses)
                        foreach (var u in room.furnished.uses)
                        {
                            var at = kit.Placed(u.at.x, u.at.z);
                            var ahead = kit.Placed(u.at.x + Mathf.Sin(u.facing * Mathf.Deg2Rad), u.at.z + Mathf.Cos(u.facing * Mathf.Deg2Rad)) - at;
                            ground.uses.Add(new TalkThing { at = at, facing = ahead.sqrMagnitude > 1e-6f ? ahead.normalized : Vector2.up, what = u.piece + ", " + u.pose.ToString().ToLowerInvariant() });
                        }
            }
            return made;
        });
        while (!making.IsCompleted) yield return null;
        if (making.Exception != null)
        {
            Said = "failed: " + making.Exception.InnerException?.Message;
            Debug.LogWarning("CITY INDOORS " + Said + "\n" + making.Exception.InnerException?.StackTrace);
            yield break;
        }
        Indoors = making.Result;
        float worked = (GameClock.Time - began) * 1000f;
        root = new GameObject("Doors and furnished rooms").transform;
        root.SetParent(city.transform, false);
        root.position = new Vector3(city.Centre.x, 0f, city.Centre.y);
        lampLike = LampLike();
        int n = 0, leafAt = 0;
        foreach (var d in Indoors.doorways)
        {
            shown.Add(Hang(d, ref leafAt));
            if (++n % MadeAFrame == 0) yield return null;
        }
        for (int i = 0; i < Indoors.rooms.Count; i++)
        {
            rooms.Add(Furnish(Indoors.rooms[i], roomMeshes[i]));
            foreach (var pm in roomMeshes[i]) FurnishedTriangles += pm.mesh.Triangles;
            if (++n % MadeAFrame == 0) yield return null;
        }
        leafMeshes.Clear();
        barMeshes.Clear();
        roomMeshes.Clear();
        DarkDoorways();
        int leaves = 0;
        foreach (var s in shown) leaves += s.leaves.Count;
        Said = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0} doorways ({1} leaves, {2} stores; {3} matched to their doors in the town of {4}), {5} rooms furnished ({6} pieces, {7} of them solid, {8:N0} triangles); made in {9:0} ms on a worker",
            Indoors.doorways.Count, leaves, Indoors.doorways.FindAll(x => x.store).Count, Indoors.matched, Indoors.rules != null ? Indoors.rules.doors.Count : 0, Indoors.rooms.Count, Indoors.furnishedPieces, Indoors.solidPieces, FurnishedTriangles, worked);
        Debug.Log("CITY INDOORS " + Said);
        TakeKept();
        Ready = true;
        CityWindowsShown.Begin(this, city);
        nextSay = System.Math.Ceiling(GameClock.World / SaysEvery) * SaysEvery;
    }

    public const float DarkIn = 0.03f;
    public int DarkFilled { get; private set; }

    void DarkDoorways()
    {
        if (city.doorwayDark == null) return;
        var verts = new List<Vector3>();
        var tris = new List<int>();
        var o = root.position;
        foreach (var d in Indoors.doorways)
        {
            var k = Indoors.kits[d.kit];
            float x0 = float.MaxValue, x1 = float.MinValue, y0 = float.MaxValue, y1 = float.MinValue, z = d.face;
            foreach (var l in d.leaves)
            {
                l.Bounds(0f, out var lo, out var hi);
                x0 = Mathf.Min(x0, lo.x); x1 = Mathf.Max(x1, hi.x); y0 = Mathf.Min(y0, lo.y); y1 = Mathf.Max(y1, hi.y); z = Mathf.Max(z, hi.z);
            }
            if (x0 > x1)
                foreach (var door in k.recipe.doors)
                    if (Mathf.Abs(door.at.x - d.middle) < door.wide)
                    {
                        x0 = door.at.x - door.wide * 0.5f; x1 = door.at.x + door.wide * 0.5f; y0 = door.at.y; y1 = door.at.y + door.high;
                    }
            if (x0 > x1) continue;
            z += DarkIn;
            Vector3 World(float x, float y)
            {
                var w = k.Placed(x, z);
                return new Vector3(w.x + o.x, k.corner.y + y, w.y + o.z);
            }
            int at = verts.Count;
            verts.Add(World(x0, y0));
            verts.Add(World(x1, y0));
            verts.Add(World(x1, y1));
            verts.Add(World(x0, y1));
            var n = Vector3.Cross(verts[at + 1] - verts[at], verts[at + 3] - verts[at]);
            var outward = new Vector3(k.Front.x, 0f, k.Front.y);
            if (Vector3.Dot(n, outward) > 0f) tris.AddRange(new[] { at, at + 1, at + 2, at, at + 2, at + 3 });
            else tris.AddRange(new[] { at, at + 2, at + 1, at, at + 3, at + 2 });
            DarkFilled++;
        }
        var mesh = new Mesh { name = "Doorways' dark", indexFormat = verts.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
        mesh.SetVertices(verts);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateBounds();
        var go = new GameObject("Doorways' dark from afar");
        go.transform.SetParent(transform, false);
        go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var r = go.AddComponent<MeshRenderer>();
        r.sharedMaterial = new Material(city.doorwayDark) { name = "Doorways' dark" };
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;
    }

    Transform Building(int kit, string name)
    {
        var k = Indoors.kits[kit];
        var b = new GameObject(name).transform;
        b.SetParent(root, false);
        b.localPosition = k.corner;
        b.localRotation = k.turn;
        return b;
    }

    Hung Hang(CityIndoors.Doorway d, ref int leafAt)
    {
        var k = Indoors.kits[d.kit];
        var s = new Hung { doorway = d, building = Building(d.kit, "Doorway, " + k.recipe.type) };
        float Mx(float x) => k.mirrored ? k.recipe.frontage - x : x;
        foreach (var l in d.leaves)
        {
            var (lm, cm) = leafMeshes[leafAt++];
            var at = new Vector3(Mx(l.hinge.x), l.hinge.y, l.hinge.z);
            var hinge = new GameObject("Leaf").transform;
            hinge.SetParent(s.building, false);
            hinge.localPosition = at;
            var body = KitDrawn.Draw(hinge, "Its leaf", lm, false);
            body.localPosition = -at;
            l.Bounds(0f, out var lo, out var hi);
            var box = body.gameObject.AddComponent<BoxCollider>();
            float x0 = Mx(lo.x), x1 = Mx(hi.x);
            box.center = new Vector3((x0 + x1) * 0.5f, (lo.y + hi.y) * 0.5f, (lo.z + hi.z) * 0.5f);
            box.size = new Vector3(Mathf.Abs(x1 - x0), hi.y - lo.y, Mathf.Max(hi.z - lo.z, 0.04f));
            GameObject cord = null;
            if (cm.Triangles > 0)
            {
                var c = KitDrawn.Draw(hinge, "Its latch cord", cm, false);
                c.localPosition = -at;
                cord = c.gameObject;
            }
            var edge = new Vector3[EdgeAt.Length];
            for (int e = 0; e < EdgeAt.Length; e++)
            {
                var p = l.Place(new Vector3(l.wide * EdgeAt[e], l.high * 0.5f, -l.thick * 0.5f), 0f);
                edge[e] = new Vector3(Mx(p.x), p.y, p.z);
            }
            var leaf = new Leaf { leaf = l, hinge = hinge, cord = cord, collider = box, sign = (k.mirrored ? 1f : -1f) * l.side * l.swing, edge = edge };
            leafOf[box] = shown.Count;
            s.leaves.Add(leaf);
            Turn(leaf, 0f);
        }
        var bm = barMeshes[d.index];
        if (bm.Triangles > 0)
        {
            s.bar = KitDrawn.Draw(s.building, "The bar", bm, false).gameObject;
            s.bar.SetActive(false);
        }
        if (lampLike != null && !d.store)
        {
            float half = 0f;
            foreach (var l in d.leaves) half = Mathf.Max(half, Mathf.Abs(l.hinge.x - d.middle) + 0.05f);
            s.lamp = Instantiate(lampLike, s.building, false);
            s.lamp.name = "Lamp by the door";
            s.lamp.transform.localPosition = new Vector3(Mx(d.middle + half + LampBeside), d.leaves.Count > 0 ? d.leaves[0].hinge.y : 0f, d.face - LampOut);
            s.light = s.lamp.GetComponentInChildren<Light>();
            s.lamp.SetActive(false);
        }
        s.building.gameObject.SetActive(false);
        return s;
    }

    GameObject LampLike()
    {
        var piece = KitBuildings.DoorLamp(city.Plan?.theme?.kit);
        if (piece == null) return null;
        var m = new KitMesh();
        m.Add(piece, new Vector3(-piece.frontage * 0.5f, 0f, -piece.depth * 0.5f), Quaternion.identity);
        var lamp = KitDrawn.Draw(root, "Door lamp", m, false).gameObject;
        var go = new GameObject("Flame");
        go.transform.SetParent(lamp.transform, false);
        go.transform.localPosition = Vector3.up * LampHigh;
        var flame = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        Destroy(flame.GetComponent<Collider>());
        flame.transform.SetParent(go.transform, false);
        flame.transform.localScale = new Vector3(CityLamps.FlameSize, CityLamps.FlameSize * 1.6f, CityLamps.FlameSize);
        var fr = flame.GetComponent<MeshRenderer>();
        fr.sharedMaterial = city.glow;
        fr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        var light = go.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = city.Night.look.light;
        light.range = LampRange;
        light.intensity = LampBright;
        light.shadows = LightShadows.None;
        lamp.SetActive(false);
        return lamp;
    }

    void Lamps(Vector3 eye, float hour)
    {
        bool night = city.Night.LampsLit(hour);
        int lit = 0;
        foreach (var s in shown)
        {
            if (s.lamp == null) continue;
            bool on = night && s.known && !s.under.Locked && s.building.gameObject.activeSelf;
            if (s.lamp.activeSelf != on) s.lamp.SetActive(on);
            if (!on) continue;
            lit++;
            bool close = (s.lamp.transform.position - root.position - eye).sqrMagnitude < LampLightWithin * LampLightWithin;
            if (s.light != null && s.light.enabled != close) s.light.enabled = close;
        }
        LampsLit = lit;
    }

    RoomShown Furnish(CityIndoors.Room room, List<PieceMesh> pieces)
    {
        var k = Indoors.kits[room.kit];
        var holder = new GameObject("Furnished, " + k.recipe.type).transform;
        holder.SetParent(root, false);
        var shownRoom = new RoomShown { kit = room.kit };
        foreach (var pm in pieces)
        {
            var drawn = KitDrawn.Draw(holder, "Piece", pm.mesh, false);
            foreach (var r in drawn.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            drawn.gameObject.SetActive(false);
            shownRoom.pieces.Add((drawn.gameObject, pm.middle, pm.top));
        }
        if (room.solid.Count > 0)
        {
            var b = Building(room.kit, "Furniture, solid, " + k.recipe.type);
            foreach (var (lo, hi, _) in room.solid)
            {
                var c = b.gameObject.AddComponent<BoxCollider>();
                float x0 = k.mirrored ? k.recipe.frontage - hi.x : lo.x, x1 = k.mirrored ? k.recipe.frontage - lo.x : hi.x;
                c.center = new Vector3((x0 + x1) * 0.5f, (lo.y + hi.y) * 0.5f, (lo.z + hi.z) * 0.5f);
                c.size = new Vector3(x1 - x0, hi.y - lo.y, hi.z - lo.z);
            }
        }
        var f = room.furnished.room.rooms[0];
        var mid = k.Placed((f.lo.x + f.hi.x) * 0.5f, (f.lo.z + f.hi.z) * 0.5f);
        shownRoom.at = new Vector3(mid.x, k.corner.y, mid.y);
        Light(shownRoom, k, pieces);
        return shownRoom;
    }

    void Light(RoomShown r, CityIndoors.Kit k, List<PieceMesh> pieces)
    {
        var lo = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
        var hi = -lo;
        foreach (var q in k.recipe.rooms)
            if (q.walled)
            {
                lo = Vector3.Min(lo, q.lo);
                hi = Vector3.Max(hi, q.hi);
            }
        foreach (var t in k.recipe.thresholds)
        {
            lo = Vector3.Min(lo, t.lo);
            hi = Vector3.Max(hi, t.hi);
        }
        if (lo.x > hi.x) return;
        var o = root.position;
        Vector3 World(Vector3 local)
        {
            var w = k.Placed(local.x, local.z);
            return new Vector3(w.x + o.x, k.corner.y + local.y, w.y + o.z);
        }
        var middle = World(new Vector3((lo.x + hi.x) * 0.5f, lo.y, (lo.z + hi.z) * 0.5f));
        var across = k.Placed(1f, 0f) - k.Placed(0f, 0f);
        r.box = new Vector4(middle.x, middle.y, middle.z, across.x);
        r.size = new Vector4((hi.x - lo.x) * 0.5f + BoxOut, BoxHigh, (hi.z - lo.z) * 0.5f + BoxOut, across.y);
        var doors = KitMesh.DoorsOf(k.recipe);
        if (doors.Count > 0)
        {
            var d = World(new Vector3(doors[0].x, doors[0].y, doors[0].z - DoorOut));
            r.door = new Vector4(d.x, d.y, d.z, 1f);
            r.doorway = Indoors.DoorwayOf(r.kit, doors[0].x);
        }
        if (doors.Count > 1)
        {
            var d = World(new Vector3(doors[1].x, doors[1].y, doors[1].z - DoorOut));
            r.doorTwo = new Vector4(d.x, d.y, d.z, 1f);
        }
        foreach (var pm in pieces)
        {
            if (pm.piece == null) continue;
            if (!r.hasFire && pm.piece.StartsWith("hearth"))
            {
                var w = World(new Vector3(pm.middle.x, pm.middle.y * 2f - pm.top.y + FireOver, pm.middle.z));
                r.fire = new Vector4(w.x, w.y, w.z, 0f);
                r.hasFire = true;
            }
            else if (!r.hasLamp && pm.piece.StartsWith("lamp"))
            {
                var w = World(pm.top);
                r.lamp = new Vector4(w.x, w.y + LampOver, w.z, 0f);
                r.hasLamp = true;
            }
        }
    }

    readonly Vector4[] litAt = new Vector4[LitRooms], litSize = new Vector4[LitRooms], litDoor = new Vector4[LitRooms], litDoorTwo = new Vector4[LitRooms], litFire = new Vector4[LitRooms], litLamp = new Vector4[LitRooms];
    readonly List<(float far, RoomShown room)> lighting = new();
    readonly GameObject[] fireFlames = new GameObject[LitRooms], lampFlames = new GameObject[LitRooms];
    public int RoomsLit { get; private set; }

    public static (float fire, float lamp) Burning(CityNight night, DoorNow under, bool known, float hour, bool emptyInn = false)
    {
        if (!known) return (FireDay, 0f);
        if (emptyInn) return (FireBanked, night.LampsLit(hour) ? LampLow : 0f);
        if (under.Locked && under.sign == LockSign.Bar) return (FireBanked, 0f);
        if (!night.LampsLit(hour)) return (FireDay, 0f);
        return under.Locked ? (FireAsleep, 0f) : (FireEvening, LampNight);
    }

    void LightRooms(Vector3 eye, float hour)
    {
        lighting.Clear();
        foreach (var r in rooms)
        {
            if (r.size.x <= 0f) continue;
            float far = (r.at - eye).magnitude;
            if (far > LitReach) continue;
            var k = Indoors.kits[r.kit];
            var eyeL = k.Local(eye);
            bool inside = CityIndoors.InsideOf(k.recipe, eyeL);
            bool seen = inside || r.any;
            if (!seen)
                foreach (var t in k.recipe.thresholds)
                    if (eyeL.z < t.Face && OpenAt(r.kit, t))
                    {
                        seen = true;
                        break;
                    }
            if (seen) lighting.Add((inside ? -1f : far, r));
        }
        lighting.Sort((a, b) => a.far.CompareTo(b.far));
        int n = Mathf.Min(LitRooms, lighting.Count);
        for (int i = 0; i < LitRooms; i++)
        {
            bool on = i < n;
            var r = on ? lighting[i].room : null;
            float fire = 0f, lamp = 0f;
            if (on)
            {
                (fire, lamp) = r.doorway >= 0 ? Burning(city.Night, shown[r.doorway].under, shown[r.doorway].known, hour, shown[r.doorway].emptyInn) : Burning(city.Night, default, false, hour);
                if (!r.hasFire) fire = 0f;
                if (!r.hasLamp) lamp = 0f;
            }
            litAt[i] = on ? r.box : Vector4.zero;
            litSize[i] = on ? r.size : Vector4.zero;
            litDoor[i] = on ? r.door : Vector4.zero;
            litDoorTwo[i] = on ? r.doorTwo : Vector4.zero;
            litFire[i] = on ? new Vector4(r.fire.x, r.fire.y, r.fire.z, fire) : Vector4.zero;
            litLamp[i] = on ? new Vector4(r.lamp.x, r.lamp.y, r.lamp.z, lamp) : Vector4.zero;
            Flame(fireFlames, i, fire >= FireFlameFrom, litFire[i], FireFlame);
            Flame(lampFlames, i, lamp > 0f, litLamp[i], 1f);
        }
        RoomsLit = n;
        IndoorLight.Lit(litAt, litSize, litDoor, litDoorTwo, litFire, litLamp, n);
    }

    void Flame(GameObject[] pool, int i, bool on, Vector4 at, float size)
    {
        if (!on)
        {
            if (pool[i] != null && pool[i].activeSelf) pool[i].SetActive(false);
            return;
        }
        if (pool[i] == null)
        {
            pool[i] = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            pool[i].name = "Flame indoors";
            Destroy(pool[i].GetComponent<Collider>());
            var fr = pool[i].GetComponent<MeshRenderer>();
            fr.sharedMaterial = city.glow;
            fr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            pool[i].transform.SetParent(transform, false);
        }
        pool[i].transform.position = new Vector3(at.x, at.y, at.z);
        pool[i].transform.localScale = new Vector3(CityLamps.FlameSize * size, CityLamps.FlameSize * 1.6f * size, CityLamps.FlameSize * size);
        if (!pool[i].activeSelf) pool[i].SetActive(true);
    }

    public (int rooms, int pieces, long triangles) Seen(Vector3 eye, bool show)
    {
        int roomsNow = 0, piecesNow = 0;
        long trianglesNow = 0;
        var open = new List<KitRoom>();
        foreach (var r in rooms)
        {
            bool near = (r.at - eye).sqrMagnitude < RoomReach * RoomReach;
            if (!near && !(show && r.any)) continue;
            var k = Indoors.kits[r.kit];
            var eyeL = k.Local(eye);
            bool inside = near && CityIndoors.InsideOf(k.recipe, eyeL);
            open.Clear();
            if (near && !inside)
                foreach (var t in k.recipe.thresholds)
                    if (OpenAt(r.kit, t)) open.Add(t);
            bool any = false;
            foreach (var (drawn, middle, top) in r.pieces)
            {
                bool seen = inside;
                for (int i = 0; !seen && i < open.Count; i++) seen = CityIndoors.SeenThrough(open[i], eyeL, middle) || CityIndoors.SeenThrough(open[i], eyeL, top);
                if (show && drawn.activeSelf != seen) drawn.SetActive(seen);
                if (!seen) continue;
                any = true;
                piecesNow++;
                foreach (var mf in drawn.GetComponentsInChildren<MeshFilter>(true)) trianglesNow += (long)mf.sharedMesh.GetIndexCount(0) / 3;
            }
            if (show) r.any = any;
            if (any) roomsNow++;
        }
        return (roomsNow, piecesNow, trianglesNow);
    }

    bool OpenAt(int kit, KitRoom t)
    {
        float tx = (t.lo.x + t.hi.x) * 0.5f;
        int d = Indoors.DoorwayOf(kit, tx);
        if (d < 0 || Mathf.Abs(Indoors.doorways[d].middle - tx) > DoorwayBy) return true;
        var h = shown[d];
        return h.leaves.Count == 0 || h.leaves[0].angle >= OpenEnough || h.open && h.leaves[0].leaf.opens >= OpenEnough;
    }

    static void Turn(Leaf l, float degrees)
    {
        l.angle = degrees;
        l.hinge.localRotation = Quaternion.Euler(0f, l.sign * degrees, 0f);
    }

    Vector3 Local(Vector3 world) => world - root.position;

    void Update()
    {
        using var cost = Cost.Of("CityIndoorsShown.Update");
        if (!Ready) return;
        var cam = Camera.main;
        if (cam == null) return;
        var eye = Local(cam.transform.position);
        if (GameClock.Reached(nextStep))
        {
            nextStep = GameClock.Next(StepEvery);
            Near(eye);
        }
        Hands(cam);
        float dt = GameClock.Step;
        foreach (var s in shown)
        {
            if (!s.building.gameObject.activeSelf) continue;
            foreach (var l in s.leaves) Swing(s, l, dt);
        }
        if (GameClock.World >= nextSay)
        {
            Say(nextSay);
            nextSay += SaysEvery;
        }
        TellSwungAgain();
    }

    void TellSwungAgain()
    {
        if (!Ready || !Shared.Together || !Shared.Keeper) return;
        if (GameClock.Now - toldAgainAt < SwungToldAgainEvery && GameClock.Now >= toldAgainAt) return;
        toldAgainAt = GameClock.Now;
        foreach (var (doorway, open, under) in Indoors.StillSwung(UnderNow)) Shared.Send.DoorSwung(city.Centre, doorway, open, under);
    }

    void Near(Vector3 eye)
    {
        var face = CityFaces.People as CityPeopleFace;
        int day = face != null ? face.DayNow : 0;
        float hour = CityFaces.Hour;
        int leaves = 0;
        foreach (var s in shown)
        {
            var k = Indoors.kits[s.doorway.kit];
            var at = new Vector3(s.doorway.at.x, k.corner.y, s.doorway.at.y);
            bool near = (at - eye).sqrMagnitude < LeafReach * LeafReach;
            if (s.building.gameObject.activeSelf != near) s.building.gameObject.SetActive(near);
            if (!near && (at - eye).sqrMagnitude > StatesNear * StatesNear) continue;
            if (near) leaves += s.leaves.Count;
            Read(s, day, hour);
        }
        LeavesShown = leaves;
        (RoomsShown, PiecesShown, TrianglesShown) = Seen(eye, true);
        LightRooms(eye, hour);
        Lamps(eye, hour);
    }

    void Read(Hung s, int day, float hour)
    {
        s.under = Indoors.Under(s.doorway, day, hour);
        s.emptyInn = Indoors.EmptyInn(s.doorway, day, hour);
        s.known = true;
        s.open = Indoors.Open(s.doorway.index, s.under);
        bool locked = s.under.Locked && !s.open;
        s.cordOut = !s.open && !locked && !s.doorway.store;
        s.barred = locked && s.under.sign == LockSign.Bar;
        if (s.bar != null && s.bar.activeSelf != s.barred) s.bar.SetActive(s.barred);
        foreach (var l in s.leaves)
            if (l.cord != null)
            {
                bool show = s.cordOut && l.angle < 5f;
                if (l.cord.activeSelf != show) l.cord.SetActive(show);
            }
    }

    void Swing(Hung s, Leaf l, float dt)
    {
        if (l.rattle > 0f)
        {
            l.rattle -= dt;
            Turn(l, l.rattle > 0f ? Rattle * Mathf.Abs(Mathf.Sin(l.rattle / RattleFor * Mathf.PI * 3f)) : 0f);
            return;
        }
        float target = s.open ? l.leaf.opens : 0f;
        if (Mathf.Abs(target - l.angle) < 0.01f) return;
        float was = l.angle;
        Turn(l, Mathf.MoveTowards(l.angle, target, Swings * dt));
        if (InABody(s, l)) Turn(l, was);
        if (l.cord != null && l.cord.activeSelf && l.angle >= 5f) l.cord.SetActive(false);
    }

    bool InABody(Hung s, Leaf l)
    {
        var here = Crews.Here;
        foreach (var p in l.edge)
        {
            var w = s.building.TransformPoint(Rotated(l, p));
            if (here != null && Near(here.transform.position, w)) return true;
            foreach (var o in Crews.Shared)
                if (Crews.Alive(o) && !o.IsOwner && Near(o.Feet, w)) return true;
        }
        return false;
    }

    static Vector3 Rotated(Leaf l, Vector3 building)
    {
        var at = l.hinge.localPosition;
        return at + l.hinge.localRotation * (building - at);
    }

    static bool Near(Vector3 feet, Vector3 at) => at.y > feet.y - 0.2f && at.y < feet.y + 2f && new Vector2(at.x - feet.x, at.z - feet.z).sqrMagnitude < BodyRoom * BodyRoom;

    int pushing = -1;
    float pushAt;

    void Hands(Camera cam)
    {
        var s = Crews.Here;
        if (pushing >= 0 && GameClock.Time >= pushAt)
        {
            if (s != null) Push(pushing, s.transform.position);
            pushing = -1;
        }
        if (pointed && s != null) s.LooseAt = null;
        pointed = false;
        if (s == null) return;
        bool closed = s.HandClosed;
        bool afoot = !s.Aboard && !s.Hanging && !s.Diving && !s.Swimming;
        if (afoot && s.HandsEmpty && Physics.Raycast(cam.transform.position, cam.transform.forward, out var hit, s.ArmsReach + ReachOver, ~0, QueryTriggerInteraction.Ignore) && leafOf.TryGetValue(hit.collider, out int doorway))
        {
            s.LooseAt = hit.point;
            pointed = true;
            if (closed && !wasClosed && pushing < 0)
            {
                s.Touch(hit.collider.transform, hit.collider.transform.InverseTransformPoint(hit.point), TouchFor);
                pushing = doorway;
                pushAt = GameClock.Time + PushAfter;
            }
        }
        wasClosed = closed;
    }

    public int DoorwayAt(Collider c) => c != null && leafOf.TryGetValue(c, out int d) ? d : -1;

    public bool Push(int doorway, Vector3 feetWorld)
    {
        var s = shown[doorway];
        Read(s, (CityFaces.People as CityPeopleFace)?.DayNow ?? 0, CityFaces.Hour);
        var k = Indoors.kits[s.doorway.kit];
        var local = k.Local(Local(feetWorld));
        bool outside = s.doorway.Outside(local);
        Pushes++;
        if (!Indoors.Swing(doorway, s.under, outside, out bool open))
        {
            Rattles++;
            foreach (var l in s.leaves) l.rattle = RattleFor;
            Sounds.Once(s.barred ? "Door: bar" : "Door: rattle", Middle(s), 0.6f, 1f, 2f, 30f);
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY DOOR {0} of a {1} pushed from {2}: {3}, it rattles", doorway, k.recipe.type, outside ? "the street" : "inside", s.under));
            return false;
        }
        int under = CityIndoors.Code(s.under);
        if (Shared.Crew) Shared.Send.Door(city.Centre, doorway, open, under);
        else if (Shared.Together) Shared.Send.DoorSwung(city.Centre, doorway, open, under);
        Swung(s, open);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY DOOR {0} of a {1} pushed from {2}: {3}, swung {4}", doorway, k.recipe.type, outside ? "the street" : "inside", s.under, open ? "open" : "shut"));
        return true;
    }

    void Swung(Hung s, bool open)
    {
        s.open = open;
        s.cordOut = !open && !s.under.Locked;
        var stuff = KitBuildings.DoorStuff(Indoors.kits[s.doorway.kit].recipe);
        if (stuff != null) Sounds.Once("Door: " + stuff, Middle(s), 0.55f, open ? 1f : 0.92f, 2f, 30f);
    }

    Vector3 Middle(Hung s) => root.TransformPoint(new Vector3(s.doorway.at.x, Indoors.kits[s.doorway.kit].corner.y + 1f, s.doorway.at.y));

    public bool Holds(Vector2 at) => Ready && city != null && KeptDoors.SameCity(city.Centre, at);

    public int KeptTaken => TakenKept.Count;
    public readonly List<int> TakenKept = new();

    void TakeKept()
    {
        foreach (var k in Shared.DoorsKept.Take(city.Centre))
        {
            if (k.doorway < 0 || k.doorway >= Indoors.doorways.Count) continue;
            Indoors.Swung(k.doorway, k.open, k.under);
            TakenKept.Add(k.doorway);
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY DOOR {0} {1}, as swung while this machine's doors here were not made", k.doorway, k.open ? "open" : "shut"));
        }
    }

    public void AskedHere(int doorway, bool open, int under)
    {
        if (!Ready || doorway < 0 || doorway >= shown.Count) return;
        var s = shown[doorway];
        Read(s, (CityFaces.People as CityPeopleFace)?.DayNow ?? 0, CityFaces.Hour);
        if (s.doorway.store) return;
        int now = CityIndoors.Code(s.under);
        Indoors.Swung(doorway, open, now);
        Shared.Send.DoorSwung(city.Centre, doorway, open, now);
        Swung(s, open);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY DOOR {0} swung {1} by a crew member, the host's now", doorway, open ? "open" : "shut"));
    }

    public void Shown(int doorway, bool open, int under)
    {
        if (!Ready || doorway < 0 || doorway >= shown.Count || Indoors.HeldAs(doorway, open, under) || !CityIndoors.TakesTold(under, UnderNow(doorway))) return;
        Indoors.Swung(doorway, open, under);
        var s = shown[doorway];
        if (s.open != open) Swung(s, open);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY DOOR {0} swung {1} by the host", doorway, open ? "open" : "shut"));
    }

    public DoorNow UnderOf(int doorway) => shown[doorway].under;

    public void ReadAll()
    {
        int day = (CityFaces.People as CityPeopleFace)?.DayNow ?? 0;
        foreach (var s in shown) Read(s, day, CityFaces.Hour);
    }

    public bool EmptyInnNow(int doorway) => Indoors.EmptyInn(shown[doorway].doorway, (CityFaces.People as CityPeopleFace)?.DayNow ?? 0, CityFaces.Hour);

    public DoorNow UnderNow(int doorway) => Indoors.Under(shown[doorway].doorway, (CityFaces.People as CityPeopleFace)?.DayNow ?? 0, CityFaces.Hour);

    public bool Opens(int doorway) => shown[doorway].leaves.Count > 0 && shown[doorway].leaves[0].leaf.opens > 0f;

    public bool OpenOf(int doorway) => shown[doorway].open;

    public float AngleOf(int doorway) => shown[doorway].leaves.Count > 0 ? shown[doorway].leaves[0].angle : 0f;

    public Collider LeafOf(int doorway) => shown[doorway].leaves.Count > 0 ? shown[doorway].leaves[0].collider : null;

    public Vector3 DoorwayWorld(int doorway, float out_)
    {
        var s = shown[doorway];
        var k = Indoors.kits[s.doorway.kit];
        var p = k.Placed(s.doorway.middle, s.doorway.face - out_);
        return root.TransformPoint(new Vector3(p.x, k.corner.y, p.y));
    }

    void Say(double at)
    {
        var face = CityFaces.People as CityPeopleFace;
        int day = face != null ? face.DayNow : 0;
        float hour = CityFaces.Hour;
        long hash = 17;
        int open = 0, locked = 0, held = 0;
        foreach (var s in shown)
        {
            var under = Indoors.Under(s.doorway, day, hour);
            bool o = Indoors.Open(s.doorway.index, under);
            if (o) open++;
            if (under.Locked && !o) locked++;
            if (Indoors.Held(s.doorway.index)) held++;
            hash = hash * 31 + (o ? 2 : under.Locked ? 1 : 0);
        }
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY DOORS at {0:0} s, day {1} {2:0.000} h: {3} doorways, {4} open, {5} locked, {6} held by a hand, hash {7}", at, day, hour, shown.Count, open, locked, held, hash & 0x7fffffff));
    }

    static string ByStanding(string look, Standing standing) => standing == Standing.Low ? look + KitMesh.Worn : standing == Standing.High ? look + KitMesh.Fine : look;
}
