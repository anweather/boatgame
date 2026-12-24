using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using UnityEngine;

// The ordinary islands' farmsteads, hamlets and small villages in the sailing world, behind -island-homes, off. The islands' plan already has them laid in their ground (HomesLand, by the island maker's worker). Every LookEvery it looks which such islands are within From: each one's places are made on a low worker (SmallPlace), and from then on their homes smoke by day (SmallPlaceSmokes) and one block of them and the landing's one lamp stand beside the island's far shape (FarShapes.Beside); while the island is raised its places are drawn on it (SmallPlaceShown), shown or hidden as the island is, and within PeopleWithin of one its people live there (HomesPeople). Past LetGoPast it is all let go. With the switch off none of this is begun.
public sealed class HomesInWorld : MonoBehaviour
{
    public const float LookEvery = 0.5f, BoatsEvery = 1f, From = 4400f, LetGoPast = 5200f, FadesOver = 500f, PeopleWithin = 650f, PeopleLetGo = 900f, LampsComeOn = 0.3f;

    public static HomesInWorld Instance { get; private set; }

    public static readonly List<Vector2> Afloat = new();
    public static readonly List<Vector3> Ears = new(), Asking = new();

    sealed class Isle
    {
        public HomesLand land;
        public IslandPlan plan;
        public Task<List<SmallPlace>> making;
        public double makingFrom;
        public List<SmallPlace> places;
        public GameObject root;
        public RaisedIsland raised;
        public readonly List<SmallPlaceShown> shown = new();
        public readonly Dictionary<HomesLaid, HomesPeople> people = new();
        public bool beside, wanted;
        public Vector2 besideAt;
    }

    readonly Dictionary<HomesLand, Isle> isles = new();
    readonly List<IslandPlan> near = new();
    readonly List<HomesLand> gone = new();
    System.Func<IslandPlan, bool> unlaidBefore;
    float nextLook, nextBoats;
    Material lights;
    VillagePeople bodies;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        Afloat.Clear();
        Ears.Clear();
        Asking.Clear();
        if (!HomesLand.On) return;
        var go = new GameObject("Homes of the ordinary islands");
        DontDestroyOnLoad(go);
        go.AddComponent<HomesInWorld>();
        Debug.Log("HOMES the ordinary islands are lived on");
    }

    void Awake()
    {
        Instance = this;
        unlaidBefore = Islands.UnlaidIsle;
        Islands.UnlaidIsle = Unlaid;
    }

    void OnDestroy()
    {
        foreach (var isle in isles.Values) LetGo(isle);
        isles.Clear();
        if (Islands.UnlaidIsle == Unlaid) Islands.UnlaidIsle = unlaidBefore;
        if (Instance == this) Instance = null;
        if (lights != null) Destroy(lights);
    }

    bool Unlaid(IslandPlan plan)
    {
        if (unlaidBefore != null && unlaidBefore(plan)) return true;
        if (plan.laid is not HomesLand land) return false;
        if (!isles.TryGetValue(land, out var isle) || isle.shown.Count == 0) return true;
        foreach (var s in isle.shown)
            if (!s.Ready) return true;
        return false;
    }

    static float HourAt(Vector2 at)
    {
        var sky = SkyInScene.Handed;
        return sky.Here ? sky.HourAt(GameClock.World, at) : 12f;
    }

    static float LitAt(float hour) => Mathf.Clamp01(Mathf.Max((hour - VillageLights.DaylightTo) / LampsComeOn, (VillageLights.DaylightFrom - hour) / LampsComeOn));

    void Update()
    {
        using var cost = Cost.Of("HomesInWorld.Update");
        var raised = Islands.Instance;
        foreach (var isle in isles.Values)
        {
            Made(isle);
            if (isle.root == null) continue;
            bool show = raised != null && isle.raised != null && raised.ShowsNear(isle.raised.plan);
            foreach (var s in isle.shown) s.ShowAll(show);
        }
        if (GameClock.Reached(nextBoats)) Boats();
        if (!GameClock.Reached(nextLook)) return;
        nextLook = GameClock.Next(LookEvery);
        var cam = Camera.main;
        if (cam == null || raised == null) return;
        Look(raised, new Vector2(cam.transform.position.x, cam.transform.position.z));
    }

    void Boats()
    {
        nextBoats = GameClock.Next(BoatsEvery);
        Afloat.Clear();
        Ears.Clear();
        Asking.Clear();
        bool anyone = false;
        foreach (var isle in isles.Values) anyone |= isle.people.Count > 0;
        if (!anyone) return;
        foreach (var b in FindObjectsByType<Boat>(FindObjectsSortMode.None))
            if (!b.Stowed) Afloat.Add(new Vector2(b.transform.position.x, b.transform.position.z));
        Heard(Ears, Asking);
    }

    public static void Heard(List<Vector3> ears, List<Vector3> asking)
    {
        if (Camera.main != null)
        {
            ears.Add(Camera.main.transform.position);
            if (Crews.Here is { HandRaised: true }) asking.Add(ears[^1]);
        }
        foreach (var c in Crews.Shared)
        {
            if (!Crews.Alive(c) || !c.IsSpawned || c.IsOwner) continue;
            ears.Add(c.Eyes);
            if (c.HandRaised) asking.Add(c.Eyes);
        }
    }

    void Look(Islands raised, Vector2 eye)
    {
        near.Clear();
        IslandPlan.Near(raised.seed, eye, LetGoPast, near);
        foreach (var isle in isles.Values) isle.wanted = false;
        foreach (var plan in near)
        {
            if (plan.laid is not HomesLand land) continue;
            float away = Vector2.Distance(plan.centre, eye) - plan.half;
            bool known = isles.TryGetValue(land, out var isle);
            if (away > (known ? LetGoPast : From)) continue;
            if (!known) isles[land] = isle = new Isle { land = land };
            isle.wanted = true;
            isle.plan = plan;
            if (isle.places == null)
            {
                if (isle.making == null) Make(isle);
                continue;
            }
            Stand(isle, raised);
            Live(isle, eye);
        }
        gone.Clear();
        foreach (var pair in isles)
            if (!pair.Value.wanted) gone.Add(pair.Key);
        foreach (var land in gone)
        {
            LetGo(isles[land]);
            isles.Remove(land);
        }
    }

    static void Make(Isle isle)
    {
        var land = isle.land;
        isle.makingFrom = GameClock.WorkerSeconds;
        isle.making = LowWork.OutOfSight(() =>
        {
            var all = new List<SmallPlace>();
            foreach (var laid in land.places) all.Add(new SmallPlace(laid.home.name, laid.Plan(), land.HeightHere, IslandHomePlaces.SightMost(laid.home.kind)));
            return all;
        });
    }

    static void Made(Isle isle)
    {
        if (isle.making == null || !isle.making.IsCompleted) return;
        var done = isle.making;
        isle.making = null;
        isle.places = done.IsFaulted ? new List<SmallPlace>() : done.Result;
        if (done.IsFaulted) Debug.LogException(done.Exception);
        foreach (var p in isle.places) Debug.Log(string.Format(CultureInfo.InvariantCulture, "HOMES {0} made on a worker, {1:0.0} s for its island: {2} homes smoke, {3} solids, {4} lamps, {5} triangles far off", p.name, GameClock.WorkerSeconds - isle.makingFrom, p.smokes.Count, p.solids.Count, p.landing.Count + p.doors.Count + p.rooms.Count, p.triangles.Count / 3));
    }

    Vector3 Origin(Isle isle, IslandPlan plan) => new(plan.centre.x + isle.land.corner.x, 0f, plan.centre.y + isle.land.corner.y);

    void Stand(Isle isle, Islands raised)
    {
        var at = Origin(isle, isle.plan);
        if (isle.root != null && (isle.root.transform.position - at).sqrMagnitude > 1f) LetGo(isle);
        if (isle.root == null)
        {
            isle.root = new GameObject("Homes of " + isle.land.places[0].home.name);
            isle.root.transform.SetParent(transform, false);
            isle.root.transform.position = at;
            var hearths = new List<Vector3>();
            foreach (var p in isle.places) hearths.AddRange(p.smokes);
            SmallPlaceSmokes.Over(isle.root.transform, hearths, isle.plan.centre);
        }
        if (!FarShapes.HasBeside(isle.plan.centre)) StandBeside(isle);
        if (isle.raised != null && !StillRaised(raised, isle.raised)) Fell(isle);
        if (isle.raised != null) return;
        foreach (var b in raised.Raised)
        {
            if (b.root == null || b.plan.laid != isle.land) continue;
            isle.raised = b;
            foreach (var p in isle.places)
            {
                var go = new GameObject(p.name);
                go.transform.SetParent(isle.root.transform, false);
                var shown = go.AddComponent<SmallPlaceShown>();
                var centre = isle.plan.centre;
                shown.Begin(p, () => HourAt(centre));
                shown.ShowAll(false);
                isle.shown.Add(shown);
            }
            return;
        }
    }

    static bool StillRaised(Islands raised, RaisedIsland which)
    {
        if (which.root == null) return false;
        foreach (var b in raised.Raised)
            if (b == which) return true;
        return false;
    }

    void Live(Isle isle, Vector2 eye)
    {
        var corner = new Vector2(isle.root.transform.position.x, isle.root.transform.position.z);
        foreach (var laid in isle.land.places)
        {
            float away = Mathf.Min(Vector2.Distance(laid.middle + corner, eye), Vector2.Distance(laid.landing + corner, eye));
            bool lives = isle.people.TryGetValue(laid, out var people);
            if (lives && (isle.raised == null || away > PeopleLetGo))
            {
                Destroy(people.gameObject);
                isle.people.Remove(laid);
            }
            else if (!lives && isle.raised != null && away < PeopleWithin && Bodies() is { } from)
            {
                var go = new GameObject("People of " + laid.home.name);
                go.SetActive(false);
                go.transform.SetParent(isle.root.transform, false);
                go.transform.position = Vector3.zero;
                people = go.AddComponent<HomesPeople>();
                people.Like(from);
                people.laid = laid;
                people.at = corner;
                go.SetActive(true);
                if (VillageDay.On) VillageWetShown.Begin(go.transform, Islands.Instance.seed, laid.middle + corner, (x, z) => laid.level(new Vector2(x, z) - corner), System.Array.Empty<(Vector3, float)>());
                isle.people[laid] = people;
            }
        }
    }

    VillagePeople Bodies()
    {
        if (bodies != null) return bodies;
        foreach (var p in FindObjectsByType<VillagePeople>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (p.GetType() == typeof(VillagePeople)) bodies = p;
        if (bodies == null) Debug.LogWarning("HOMES no people's files in this scene: the islands' homes stand empty");
        return bodies;
    }

    static void Fell(Isle isle)
    {
        foreach (var s in isle.shown) Destroy(s.gameObject);
        foreach (var p in isle.people.Values) Destroy(p.gameObject);
        isle.shown.Clear();
        isle.people.Clear();
        isle.raised = null;
    }

    static void LetGo(Isle isle)
    {
        Fell(isle);
        if (isle.beside) FarShapes.NotBeside(isle.besideAt);
        isle.beside = false;
        if (isle.root != null) Destroy(isle.root);
        isle.root = null;
    }

    void StandBeside(Isle isle)
    {
        var vertices = new List<Vector3>();
        var normals = new List<Vector3>();
        var colours = new List<Color>();
        var triangles = new List<int>();
        var corner = new Vector3(isle.land.corner.x, 0f, isle.land.corner.y);
        float highest = 0f;
        foreach (var p in isle.places)
        {
            int first = vertices.Count;
            foreach (var v in p.vertices) vertices.Add(v + corner);
            normals.AddRange(p.normals);
            colours.AddRange(p.colours);
            foreach (int t in p.triangles) triangles.Add(first + t);
            highest = Mathf.Max(highest, p.highest);
        }
        var shape = new Mesh { name = "Homes from far off", hideFlags = HideFlags.DontSave };
        if (vertices.Count > 65000) shape.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        shape.SetVertices(vertices);
        shape.SetNormals(normals);
        shape.SetColors(colours);
        shape.SetTriangles(triangles, 0);
        if (lights == null && Shader.Find("Boat/Far Lights") is { } look) lights = new Material(look) { name = "The landings' lamps, far", hideFlags = HideFlags.DontSave };
        var lamps = Lamps(isle, corner);
        var centre = isle.plan.centre;
        isle.beside = FarShapes.Beside(centre, shape, lamps, lights, From, FadesOver, highest, () => LitAt(HourAt(centre)));
        isle.besideAt = centre;
        if (isle.beside) return;
        Destroy(shape);
        Destroy(lamps);
    }

    static Mesh Lamps(Isle isle, Vector3 corner)
    {
        var at = new List<Vector3>();
        var colours = new List<Color>();
        var corners = new List<Vector2>();
        var hours = new List<Vector2>();
        var triangles = new List<int>();
        foreach (var p in isle.places)
            foreach (var lamp in p.landing)
            {
                int first = at.Count;
                foreach (var c in new[] { new Vector2(-1f, -1f), new Vector2(1f, -1f), new Vector2(1f, 1f), new Vector2(-1f, 1f) })
                {
                    at.Add(lamp.at + corner);
                    colours.Add(CityNights.WarmFlame);
                    corners.Add(c);
                    hours.Add(Vector2.zero);
                }
                triangles.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
            }
        var mesh = new Mesh { name = "The landings' lamps, far", hideFlags = HideFlags.DontSave };
        mesh.SetVertices(at);
        mesh.SetColors(colours);
        mesh.SetUVs(0, corners);
        mesh.SetUVs(1, hours);
        mesh.SetTriangles(triangles, 0);
        return mesh;
    }
}
