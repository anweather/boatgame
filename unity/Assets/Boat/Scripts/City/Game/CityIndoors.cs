using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What the city knows of its buildings' insides in play (C64, the owner: "doors on the houses that opens if you interact and it's unlocked ... interior furniture"), as plain sums: each laid building's door leaves (KitLeaf, C62) gathered by their doorway and matched to its door in the people's town (CityDoors: a home's by its plot, a shop's, the inn's, a works' or a store's by its building), each walled room furnished (BoneRooms.Furnish, C63) for the household that lives there (HouseholdOf, from the townsfolk at the plot) or the trade that works there, its pieces that stop a walker (Solid: beds, tables, benches, chests, casks, hearths and the trades' benches and stock; never a mat, a stool or a hanging thing) as boxes in its building's frame (none in a room too small to stand in clear of them: a kelp hut's metre), and its places at a piece; and each doorway's state now: what the people's day says (Under), or, once a hand has swung it, the way it was swung until the people's day next changes (Swing, Swung, Open: the host's to decide, sent as Code). What of a room is seen from an eye: all of it from inside its building (InsideOf), else only what is seen through an open doorway's opening (SeenThrough). A locked door rattles to a push from its street side and is not opened; from inside it opens, so nobody is shut in.
public sealed class CityIndoors
{
    public const float SolidUnder = 0.05f, SolidLeast = 0.25f, OutsideBy = 0.05f, StandClear = 0.35f, InsideBy = 0.3f, PassClear = 0.25f, StandEvery = 0.1f;

    public static readonly HashSet<string> Solid = SolidOfEveryKit();

    static HashSet<string> SolidOfEveryKit()
    {
        var solid = new HashSet<string>();
        foreach (IKit kit in KitBuildings.All) solid.UnionWith(kit.SolidIndoors);
        return solid;
    }

    public readonly struct Kit
    {
        public readonly KitRecipe recipe;
        public readonly Vector3 corner;
        public readonly Quaternion turn;
        public readonly bool mirrored;
        public readonly CityPlot plot;

        public Kit(KitRecipe recipe, Vector3 corner, Quaternion turn, bool mirrored, CityPlot plot)
        {
            this.recipe = recipe;
            this.corner = corner;
            this.turn = turn;
            this.mirrored = mirrored;
            this.plot = plot;
        }

        public Vector2 Front
        {
            get
            {
                var f = turn * Vector3.forward;
                return new Vector2(-f.x, -f.z);
            }
        }

        public Vector2 Placed(float x, float z)
        {
            var front = Front;
            var side = new Vector2(front.y, -front.x);
            return new Vector2(corner.x, corner.z) - side * (mirrored ? recipe.frontage - x : x) - front * z;
        }

        public Vector3 Local(Vector3 town)
        {
            var front = Front;
            var side = new Vector2(front.y, -front.x);
            var d = new Vector2(town.x - corner.x, town.z - corner.z);
            float x = -Vector2.Dot(d, side), z = -Vector2.Dot(d, front);
            return new Vector3(mirrored ? recipe.frontage - x : x, town.y - corner.y, z);
        }
    }

    public sealed class Doorway
    {
        public int index, kit, of;
        public readonly List<KitLeaf> leaves = new();
        public CityDoor door;
        public bool store, outward;
        public float face, middle;
        public Vector2 at;

        public bool Outside(Vector3 local) => outward ? local.z < face - OutsideBy : local.z < face + (Hinge - face) * 0.5f;

        public float Hinge => leaves.Count > 0 ? leaves[0].hinge.z : face;
    }

    public sealed class Room
    {
        public int kit;
        public KitFurnished furnished;
        public readonly List<(Vector3 lo, Vector3 hi, string piece)> solid = new();
    }

    public readonly List<Kit> kits;
    public readonly List<Doorway> doorways = new();
    public readonly List<Room> rooms = new();
    public readonly CityDoors rules;
    public System.Func<DaySky> sky = () => null;
    public int matched, furnishedPieces, solidPieces;
    readonly Dictionary<int, (bool open, int under)> swung = new();

    public CityIndoors(List<Kit> kits, Folk folk, bool furnish = true)
    {
        this.kits = kits;
        var leafed = new HashSet<string>();
        var stores = new HashSet<string>();
        for (int k = 0; k < kits.Count; k++) Gathered(k, leafed, stores);
        if (folk != null)
        {
            rules = new CityDoors(folk, leafed.Contains, stores.Contains);
            Matched();
        }
        if (!furnish) return;
        for (int k = 0; k < kits.Count; k++) Furnished(k, folk);
    }

    void Gathered(int k, HashSet<string> leafed, HashSet<string> stores)
    {
        var r = kits[k].recipe;
        if (r.role == BuildingRole.Furniture || r.Doorways == 0) return;
        var byDoorway = new SortedDictionary<int, Doorway>();
        foreach (var l in r.Leaves)
        {
            if (!byDoorway.TryGetValue(l.doorway, out var d)) byDoorway[l.doorway] = d = new Doorway { kit = k, of = l.doorway, face = l.face, outward = l.swing < 0 };
            d.leaves.Add(l);
            d.store |= l.store;
        }
        foreach (var d in byDoorway.Values)
        {
            float lo = float.MaxValue, hi = float.MinValue;
            foreach (var l in d.leaves)
            {
                lo = Mathf.Min(lo, Mathf.Min(l.hinge.x, l.hinge.x + l.side * l.wide));
                hi = Mathf.Max(hi, Mathf.Max(l.hinge.x, l.hinge.x + l.side * l.wide));
            }
            d.middle = (lo + hi) * 0.5f;
            d.at = kits[k].Placed(d.middle, d.face);
            d.index = doorways.Count;
            doorways.Add(d);
            if (r.type != null) leafed.Add(r.type);
            if (d.store && r.type != null) stores.Add(r.type);
        }
    }

    void Matched()
    {
        var homes = new Dictionary<(int, int), CityDoor>();
        var spots = new Dictionary<(int, int), CityDoor>();
        foreach (var d in rules.doors)
        {
            if (d.keeping == DoorKeeping.Home) foreach (var h in d.homes) homes[Key(h.at)] = d;
            else if (d.spot != null) spots[Key(d.spot.at)] = d;
        }
        foreach (var d in doorways)
        {
            var p = kits[d.kit].plot;
            if (p == null) continue;
            if (homes.TryGetValue(Key(p.at), out var home)) d.door = home;
            else if (spots.TryGetValue(Key(p.Building), out var spot)) d.door = spot;
            if (d.door != null) matched++;
        }
    }

    void Furnished(int k, Folk folk)
    {
        var kit = kits[k];
        var r = kit.recipe;
        var furnisher = KitBuildings.Own(r.city, c => c.rooms);
        if (r.type == null || !r.Walled || furnisher == null || !furnisher.furnished(r.type)) return;
        var h = furnisher.home(r.type) && kit.plot != null && folk != null
            ? HouseholdOf(kit.plot, r, folk.people, kit.plot.households != null && kit.plot.households.Length > 1 ? 1 : 0)
            : new KitHousehold { standing = kit.plot != null ? kit.plot.standing : Standing.Middle, seed = KitHousehold.SeedOf(r.seed, 0) };
        var f = furnisher.furnish(r, h);
        var room = new Room { kit = k, furnished = f };
        foreach (var p in f.placed)
        {
            furnishedPieces++;
            if (!Solid.Contains(p.piece) || p.recipe == null) continue;
            float top = 0f;
            foreach (var s in p.recipe.near)
            {
                s.Bounds(out _, out var b);
                top = Mathf.Max(top, b.y);
            }
            if (top < SolidLeast) continue;
            room.solid.Add((new Vector3(p.lo.x, p.at.y + SolidUnder, p.lo.y), new Vector3(p.hi.x, p.at.y + top, p.hi.y), p.piece));
            solidPieces++;
        }
        rooms.Add(room);
        foreach (var q in r.rooms)
            if (q.walled && !Clear(k, StandIn(k, q)))
            {
                solidPieces -= room.solid.Count;
                room.solid.Clear();
                break;
            }
    }

    public static bool InsideOf(KitRecipe r, Vector3 local)
    {
        foreach (var q in r.rooms)
            if (local.x > q.lo.x - InsideBy && local.x < q.hi.x + InsideBy && local.z > q.lo.z - InsideBy && local.z < q.hi.z + InsideBy) return true;
        foreach (var t in r.thresholds)
            if (local.x > t.lo.x && local.x < t.hi.x && local.z > t.Face && local.z < t.hi.z) return true;
        return false;
    }

    public static bool SeenThrough(KitRoom t, Vector3 eye, Vector3 at)
    {
        float face = t.Face;
        if (eye.z >= face || at.z <= face) return false;
        float u = (face - eye.z) / (at.z - eye.z);
        var p = eye + (at - eye) * u;
        return p.x > t.lo.x && p.x < t.hi.x && p.y > t.lo.y && p.y < t.lo.y + Mathf.Min(t.hi.y - t.lo.y, KitRecipe.HeadRoom);
    }

    public Room RoomOf(int kit) => rooms.Find(r => r.kit == kit);

    public int DoorwayOf(int kit, float x)
    {
        int best = -1;
        float near = float.MaxValue;
        if (!DoorwaysByKit().TryGetValue(kit, out var its)) return best;
        foreach (var d in its)
            if (Mathf.Abs(d.middle - x) < near)
            {
                near = Mathf.Abs(d.middle - x);
                best = d.index;
            }
        return best;
    }

    Dictionary<int, List<Doorway>> byKit;
    int byKitOf;

    Dictionary<int, List<Doorway>> DoorwaysByKit()
    {
        if (byKit != null && byKitOf == doorways.Count) return byKit;
        var made = new Dictionary<int, List<Doorway>>();
        foreach (var d in doorways)
        {
            if (!made.TryGetValue(d.kit, out var its)) made[d.kit] = its = new List<Doorway>();
            its.Add(d);
        }
        byKitOf = doorways.Count;
        return byKit = made;
    }

    public bool Clear(int kit, Vector3 at, float by = StandClear)
    {
        var room = RoomOf(kit);
        if (room == null) return true;
        foreach (var (lo, hi, _) in room.solid)
            if (at.x > lo.x - by && at.x < hi.x + by && at.z > lo.z - by && at.z < hi.z + by) return false;
        return true;
    }

    public bool ClearTo(int kit, Vector3 from, Vector3 to, float by = PassClear)
    {
        float length = new Vector2(to.x - from.x, to.z - from.z).magnitude;
        int n = Mathf.Max(1, Mathf.CeilToInt(length / StandEvery));
        for (int i = 0; i <= n; i++)
            if (!Clear(kit, Vector3.Lerp(from, to, i / (float)n), by)) return false;
        return true;
    }

    public Vector3 StandIn(int kit, KitRoom q) => StandIn(kit, q, null);

    public Vector3 StandIn(int kit, KitRoom q, Vector3? from)
    {
        var mid = (q.lo + q.hi) * 0.5f;
        mid.y = q.lo.y;
        bool Fits(Vector3 at) => Clear(kit, at) && (from == null || ClearTo(kit, from.Value, at));
        if (Fits(mid)) return mid;
        var best = mid;
        float near = float.MaxValue;
        for (float x = q.lo.x; x <= q.hi.x + 1e-3f; x += StandEvery)
            for (float z = q.lo.z; z <= q.hi.z + 1e-3f; z += StandEvery)
            {
                var at = new Vector3(x, q.lo.y, z);
                float d = (at - mid).sqrMagnitude;
                if (d < near && Fits(at))
                {
                    near = d;
                    best = at;
                }
            }
        return best;
    }

    static (int, int) Key(Vector2 at) => (Mathf.RoundToInt(at.x * 10f), Mathf.RoundToInt(at.y * 10f));

    public static KitHousehold HouseholdOf(CityPlot p, KitRecipe r, IEnumerable<Person> folk, int flat = 0)
    {
        int count = 0, children = 0, old = 0;
        bool atDoor = false;
        Person grown = null;
        foreach (var x in folk)
        {
            if (x.home == null || (x.home.at - p.at).sqrMagnitude >= 0.01f || x.home.flat != flat) continue;
            count++;
            if (x.age == AgeBand.Child) children++;
            if (x.age == AgeBand.Old) old++;
            atDoor |= x.atDoor;
            if (x.age != AgeBand.Child && (grown == null || x.index < grown.index)) grown = x;
        }
        return new KitHousehold
        {
            people = Mathf.Max(1, count > 0 ? count : p.dwellers),
            children = children,
            old = old,
            craft = grown != null ? Townsfolk.HomeCraftOf(grown)?.thing : null,
            craftAtDoor = atDoor,
            standing = p.standing,
            poor = p.type.role == BuildingRole.PoorHouse,
            seed = KitHousehold.SeedOf(r.seed, flat),
        };
    }

    public static int Code(DoorNow n) => (int)n.state * 3 + (int)n.sign;

    public static DoorNow FromCode(int code) => new DoorNow((DoorState)(code / 3), (LockSign)(code % 3));

    public DoorNow Under(Doorway d, int day, float hour)
    {
        if (d.store) return new DoorNow(DoorState.Locked, LockSign.Bar);
        if (d.door == null || rules == null) return new DoorNow(DoorState.Shut, LockSign.CordOut);
        return rules.At(d.door, day, hour, sky());
    }

    public bool EmptyInn(Doorway d, int day, float hour) => d.door != null && rules != null && d.door.keeping == DoorKeeping.Inn && !rules.AnyoneIn(d.door, day, hour, sky());

    public bool Open(int doorway, DoorNow under)
    {
        if (swung.TryGetValue(doorway, out var s))
        {
            if (s.under == Code(under)) return s.open;
            swung.Remove(doorway);
        }
        return under.state == DoorState.Open;
    }

    public bool Held(int doorway) => swung.ContainsKey(doorway);

    public int HeldUnder(int doorway) => swung.TryGetValue(doorway, out var s) ? s.under : -1;

    public bool HeldAs(int doorway, bool open, int under) => swung.TryGetValue(doorway, out var s) && s.open == open && s.under == under;

    public bool Swing(int doorway, DoorNow under, bool fromOutside, out bool open)
    {
        var d = doorways[doorway];
        bool was = Open(doorway, under);
        open = was;
        if (d.store || under.Locked && fromOutside && !was) return false;
        open = !was;
        Swung(doorway, open, Code(under));
        return true;
    }

    public void Swung(int doorway, bool open, int under) => swung[doorway] = (open, under);

    public void ForgetsSwings() => swung.Clear();

    public static bool TakesTold(int under, DoorNow now) => under == Code(now);

    public List<(int doorway, bool open, int under)> StillSwung(System.Func<int, DoorNow> now)
    {
        var still = new List<(int doorway, bool open, int under)>();
        foreach (var kv in swung)
            if (TakesTold(kv.Value.under, now(kv.Key))) still.Add((kv.Key, kv.Value.open, kv.Value.under));
        if (still.Count < swung.Count)
            foreach (int doorway in swung.Keys.Where(k => !still.Exists(x => x.doorway == k)).ToList()) swung.Remove(doorway);
        return still;
    }

    public IEnumerable<(int doorway, bool open, int under)> AllSwung()
    {
        foreach (var kv in swung) yield return (kv.Key, kv.Value.open, kv.Value.under);
    }
}
