using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using UnityEngine;

// The near isle in the sailing world (#1571, D61), behind -near-isle, off: handed to the islands' plan as the game loads, as the valley isle is (its shape and no more), so the sea, the far view, the chart and the raising have it with every other island. Every LookEvery it looks how near the isle is: within the far lights' reach its village is made on a worker (NearIsleMade), its sign and lamps stood beside the isle's far shape (FarShapes.Beside); while the isle is raised the village is drawn on it (NearVillageShown), as shown or hidden as its isle; past the isle's reach the village is let go, and past LetGoPast its far shape too. On the machine that decides, its people are there without it while somebody of the crew is by the isle and this player is not (Unseen), so that a raised hand is answered, and its plan is there for its board and its stall (Laid). With the switch off none of this is begun.
public sealed class NearIsleInWorld : MonoBehaviour
{
    public const float LookEvery = 0.5f, LetGoPast = NearIsleMade.From + 2000f, WholeWithin = 3500f, WholeLetGoPast = 5000f, LampsComeOn = 0.3f;

    public static NearIsleInWorld Instance { get; private set; }

    static NearIsleLaid laid;

    public NearVillageShown Village { get; private set; }

    NearIsleFar far;
    Task<NearIsleFar> reading;
    bool lookedFor;
    NearIsleMade made;
    Task<NearIsleMade> making;
    double makingFrom;
    RaisedIsland raised;
    float nextLook;
    Material lights;
    bool beside;
    Vector2 besideAt;
    NearPeople unseen;
    Task<HomeVillagePlan> laying;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void HandIn()
    {
        laid = null;
        if (!NearIsleLaid.On) return;
        double began = GameClock.WorkerSeconds;
        laid = NearIsleHanded.HandInLaid(IslandWorld.Current);
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NEAR ISLE handed in, its village not made yet: {0:0.00} s", GameClock.WorkerSeconds - began));
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (laid == null) return;
        var go = new GameObject("Near isle in the world");
        DontDestroyOnLoad(go);
        go.AddComponent<NearIsleInWorld>();
    }

    System.Func<IslandPlan, bool> unlaidBefore;

    void Awake()
    {
        Instance = this;
        unlaidBefore = Islands.UnlaidIsle;
        Islands.UnlaidIsle = Unlaid;
    }

    void OnDestroy()
    {
        if (Instance != this) return;
        Instance = null;
        if (Islands.UnlaidIsle == Unlaid) Islands.UnlaidIsle = unlaidBefore;
        if (beside) FarShapes.NotBeside(besideAt);
        if (lights != null) Destroy(lights);
    }

    bool Unlaid(IslandPlan plan) => unlaidBefore != null && unlaidBefore(plan) || plan.made == laid && (Village == null || !Village.Ready);

    static float LitAt(float hour) => Mathf.Clamp01(Mathf.Max((hour - VillageLights.DaylightTo) / LampsComeOn, (VillageLights.DaylightFrom - hour) / LampsComeOn));

    float LampsLit()
    {
        var sky = SkyInScene.Handed;
        return sky.Here ? LitAt(sky.HourAt(GameClock.World, IslandPlan.NearIsleCentre)) : 0f;
    }

    void Update()
    {
        using var cost = Cost.Of("NearIsleInWorld.Update");
        var isles = Islands.Instance;
        if (Village != null) Village.ShowAll(isles != null && raised != null && isles.ShowsNear(raised.plan));
        Made();
        if (!GameClock.Reached(nextLook)) return;
        nextLook = GameClock.Next(LookEvery);
        var cam = Camera.main;
        if (cam == null || isles == null || IslandPlan.SourceAlone) return;
        var centre = IslandPlan.NearIsle(isles.seed).centre;
        Unseen(centre);
        float away = World.Distance(centre, new Vector2(cam.transform.position.x, cam.transform.position.z));
        if (away > LetGoPast)
        {
            if (beside) FarShapes.NotBeside(besideAt);
            beside = false;
        }
        else if (away < NearIsleMade.From + IslandPlan.NearIsleHalf && !lookedFor)
        {
            lookedFor = true;
            reading = LowWork.OutOfSight(NearIsleFar.Kept);
        }
        if (Village == null && away > WholeLetGoPast + IslandPlan.NearIsleHalf) made = null;
        bool coming = away < WholeWithin + IslandPlan.NearIsleHalf, none = lookedFor && reading == null && far == null;
        if ((coming || none) && made == null && making == null)
        {
            makingFrom = GameClock.WorkerSeconds;
            making = LowWork.OutOfSight(Whole);
        }
        if (far != null && away <= LetGoPast && !FarShapes.HasBeside(centre)) StandBeside(centre);
        if (Village != null)
        {
            if (!StillRaised(isles)) LetGo();
            return;
        }
        if (made == null) return;
        foreach (var b in isles.Raised)
        {
            if (b.root == null || b.plan.made != laid) continue;
            Raise(b);
            return;
        }
    }

    static NearIsleMade Whole()
    {
        var m = new NearIsleMade(laid);
        m.Solids();
        if (NearIsleFar.Kept() == null) m.far.Keep();
        return m;
    }

    void Made()
    {
        if (reading is { IsCompleted: true })
        {
            if (reading.IsFaulted) Debug.LogException(reading.Exception);
            else far = reading.Result;
            reading = null;
        }
        if (making == null || !making.IsCompleted) return;
        var done = making;
        making = null;
        if (done.IsFaulted)
        {
            Debug.LogException(done.Exception);
            enabled = false;
            return;
        }
        made = done.Result;
        far ??= made.far;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NEAR ISLE its village made on a worker in {0:0.0} s: {1} cells, {2} homes, {3} lamps, {4} solids, {5} triangles far off", GameClock.WorkerSeconds - makingFrom, made.town.groups.Count, made.town.homes.Count, made.lamps.Count, made.solids.Count, made.far.triangles.Length / 3));
    }

    bool StillRaised(Islands isles)
    {
        if (raised == null || raised.root == null) return false;
        foreach (var b in isles.Raised)
            if (b == raised) return true;
        return false;
    }

    void Raise(RaisedIsland b)
    {
        raised = b;
        var go = new GameObject("Near village");
        go.transform.SetParent(transform, false);
        go.transform.position = new Vector3(b.plan.centre.x, 0f, b.plan.centre.y);
        Village = go.AddComponent<NearVillageShown>();
        LetTheUnseenGo();
        var bodies = Bodies();
        if (bodies == null) Debug.LogWarning("NEAR ISLE no people's files in this scene: its village stands empty");
        Village.Begin(made, bodies);
        Village.ShowAll(false);
        Debug.Log("NEAR ISLE its village laid on the isle");
    }

    static VillagePeople Bodies()
    {
        foreach (var p in FindObjectsByType<VillagePeople>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (p.GetType() == typeof(VillagePeople)) return p;
        return null;
    }

    public const float FriendWithin = 600f;

    static bool FriendBy(Vector2 centre)
    {
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && !c.IsOwner && (new Vector2(c.Feet.x, c.Feet.z) - centre).magnitude < FriendWithin) return true;
        return false;
    }

    HomeVillagePlan forAFriend;
    Vector2 middle;

    public bool Laid(out HomeVillagePlan plan, out Vector3 isle)
    {
        bool raisedHere = Village != null && Village.Ready;
        plan = raisedHere ? Village.Plan : forAFriend;
        isle = raisedHere ? Village.transform.position : new Vector3(middle.x, 0f, middle.y);
        return plan != null;
    }

    void Unseen(Vector2 centre)
    {
        middle = centre;
        bool friend = Shared.Keeper && Shared.Together && FriendBy(centre);
        if (friend) laying ??= LowWork.Run(() => laid.Plan);
        forAFriend = friend && laying.IsCompletedSuccessfully ? laying.Result : null;
        if (Village != null) return;
        if (!friend || !CommandLine.Has(VillageTalk.Flag))
        {
            LetTheUnseenGo();
            return;
        }
        if (unseen != null) return;
        if (forAFriend == null || Bodies() is not { } bodies) return;
        unseen = NearPeople.Begin(transform, forAFriend, centre, bodies);
        Debug.Log("NEAR ISLE a friend is by it and this player is not: its people are there to answer");
    }

    void LetTheUnseenGo()
    {
        if (unseen != null) Destroy(unseen.gameObject);
        unseen = null;
    }

    void LetGo()
    {
        Destroy(Village.gameObject);
        Village = null;
        raised = null;
        made = null;
        Debug.Log("NEAR ISLE its village let go with the isle");
    }

    void StandBeside(Vector2 centre)
    {
        var shape = new Mesh { name = "Near village from far off", hideFlags = HideFlags.DontSave };
        shape.SetVertices(far.vertices);
        shape.SetNormals(far.normals);
        shape.SetColors(far.colours);
        shape.SetTriangles(far.triangles, 0);
        if (lights == null && Shader.Find("Boat/Far Lights") is { } look) lights = new Material(look) { name = "Near village's lights, far", hideFlags = HideFlags.DontSave };
        var lamps = Lamps();
        beside = FarShapes.Beside(centre, shape, lamps, lights, NearIsleMade.From, NearIsleMade.FadesOver, far.highest, LampsLit);
        besideAt = centre;
        if (beside) return;
        Destroy(shape);
        Destroy(lamps);
    }

    Mesh Lamps()
    {
        var at = new List<Vector3>();
        var colours = new List<Color>();
        var corners = new List<Vector2>();
        var hours = new List<Vector2>();
        var triangles = new List<int>();
        foreach (var (lamp, _) in far.lamps)
        {
            int first = at.Count;
            foreach (var c in new[] { new Vector2(-1f, -1f), new Vector2(1f, -1f), new Vector2(1f, 1f), new Vector2(-1f, 1f) })
            {
                at.Add(lamp);
                colours.Add(CityNights.WarmFlame);
                corners.Add(c);
                hours.Add(Vector2.zero);
            }
            triangles.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
        }
        var mesh = new Mesh { name = "Near village's lamps, far", hideFlags = HideFlags.DontSave };
        mesh.SetVertices(at);
        mesh.SetColors(colours);
        mesh.SetUVs(0, corners);
        mesh.SetUVs(1, hours);
        mesh.SetTriangles(triangles, 0);
        return mesh;
    }
}
