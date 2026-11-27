using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// The city's own scene (C38; the user, 2026-11-26: "Let's get it in a dedicated scene first"): one great city on its island and the sea round it, with the game's own sky, sea, islands, boats and player, and no other island, no village and no start. On waking it has the island maker hand the islands' plan only the city's island (MadeIslands.Only, IslandPlan.SourceAlone) on its seed (Seed, the city of bone on seed 13: the core's CityPlanTests' own); first the raft is put just off the island with the player aboard (OffshoreOff past its reach), as the island maker makes only what lies near the view; once its plan is made (asked for each frame until it is) it puts the raft alongside the quay's end and stands the player (LandCrew, the face the player fills for the land) at the quay's middle facing the city, so the island is raised round them; once raised it lays the city from its plan a few streets and plots a frame (CityPaving: streets, squares and the quay; CityBlocks and CityHouses: every building a plain shape, every main and side street's name signs; how much of the buildings lies on a street counted on a worker, OnStreets) and stands the player on the quay again, the quay now under them (Ready says so to anyone listening). Started by -city (CityStart) or the Debug page's row.
[DefaultExecutionOrder(-900)]
public class CityScene : MonoBehaviour
{
    public const int Seed = 13, StreetsAFrame = 12, PlotsAFrame = 40;
    public const float OffshoreOff = 150f, ReadyAfter = 0.5f, QuayRoom = 0.4f, FrameLong = 16.6f, YardDeepest = 2.5f, LineWithin = 0.05f, HitchOver = 33f;
    public const int HitchesKept = 200;
    public const string Theme = "bone", SceneName = "City";

    public static CityScene Instance { get; private set; }

    public static System.Action<CityScene> Ready;

    public string theme = Theme;
    public int seed = Seed;
    public Material letters;

    public CityPlan Plan { get; private set; }
    public Vector2 Centre { get; private set; }
    public IslandPlan Island { get; private set; }
    public bool Laid { get; private set; }
    public bool Placed { get; private set; }
    public bool Arrived { get; private set; }
    public CityPaving Paving { get; private set; }
    public int LaidFrames { get; private set; }
    public CityBlocks Blocks { get; private set; }
    public int SignsLaid { get; private set; }
    public string Waterfront { get; private set; } = "";
    public System.Threading.Tasks.Task<float> OnStreets { get; private set; }

    MadeIslands made;
    PlacedIsland placed;
    bool laying, offshore, installed;
    long[] costSince = new long[0];
    int lastCollections;

    public float SlowestArrivingMs { get; private set; }
    public float SlowestSinceMs { get; private set; }
    public string SlowestArriving { get; private set; } = "";
    public string SlowestSince { get; private set; } = "";
    public int FramesOver { get; private set; }
    public readonly List<string> Hitches = new();
    Transform root;

    void Awake()
    {
        Instance = this;
        if (Islands.Instance != null) Islands.Instance.seed = seed;
        else
        {
            var islands = FindFirstObjectByType<Islands>();
            if (islands != null) islands.seed = seed;
        }
        installed = !(IslandPlan.Source is MadeIslands);
        var sky = Sky.Instance != null ? Sky.Instance : FindFirstObjectByType<Sky>();
        if (sky != null) sky.seed = seed;
        made = IslandPlan.Source as MadeIslands ?? MadeIslands.Use(true);
        placed = made.CityOf(seed, theme);
        if (placed == null)
        {
            Debug.LogWarning("CITY no " + theme + " city on seed " + seed);
            return;
        }
        made.Only = placed.key;
        IslandPlan.SourceAlone = true;
        IslandPlan.Changed();
        Centre = placed.centre;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY the city of {0} on seed {1}: its island {2} at ({3:0}, {4:0}), the only island", theme, seed, placed.key, Centre.x, Centre.y));
    }

    void OnDestroy()
    {
        if (Instance != this) return;
        Instance = null;
        if (made != null) made.Only = -1;
        IslandPlan.SourceAlone = false;
        if (installed) MadeIslands.Stop();
        IslandPlan.Changed();
    }

    void Update()
    {
        using var cost = Cost.Of("CityScene.Update");
        Watch();
        if (placed == null) return;
        if (!offshore && GameClock.Time > ReadyAfter)
        {
            offshore = true;
            LayRaft(World(new Vector3(0f, 0f, placed.recipe.Reach + OffshoreOff)), Quaternion.LookRotation(Vector3.back));
            Arrive();
            return;
        }
        if (Plan == null)
        {
            var near = new List<IslandPlan>();
            IslandPlan.Near(seed, Centre, 1f, near);
            var sites = made.SitesOf(seed, placed.key);
            if (sites == null || sites.city == null) return;
            Plan = sites.city;
            Island = near.Find(p => (p.centre - Centre).sqrMagnitude < 1f && p.made != null);
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY {0}'s plan: {1} streets, {2} plots, {3} squares ({8} areas), the quay from ({4:0}, {5:0}) to ({6:0}, {7:0}); {9}", Plan.name, Plan.streets.Count, Plan.plots.Count, Plan.areas.FindAll(CityPaving.Paved).Count, Plan.quay.x, Plan.quay.y, Plan.quayEnd.x, Plan.quayEnd.y, Plan.areas.Count, SlipSaid()));
            Place();
            return;
        }
        if (Island == null || Island.made == null)
        {
            var near = new List<IslandPlan>();
            IslandPlan.Near(seed, Centre, 1f, near);
            Island = near.Find(p => (p.centre - Centre).sqrMagnitude < 1f && p.made != null);
            return;
        }
        if (!laying && Islands.Instance != null && Islands.Instance.Ready && Raised())
        {
            laying = true;
            StartCoroutine(Lay());
        }
        if (Laid && !Arrived)
        {
            Debug.Log("CITY the slowest frame arriving: " + SlowestArriving + "; frames over 16.6 ms so far " + FramesOver);
            Arrived = true;
            Arrive();
        }
    }

    public string Phase => Plan == null ? "waiting for its plan" : !laying ? "raising its island" : !Laid ? "laying its streets" : "arrived";

    void Watch()
    {
        float ms = GameClock.FrameTookSeconds * 1000f;
        string parts = Cost.InAFrame(ref costSince, 3, 1.0, true);
        int gc = System.GC.CollectionCount(0);
        int collected = gc - lastCollections;
        lastCollections = gc;
        if (GameClock.Time < ReadyAfter) return;
        if (ms > FrameLong) FramesOver++;
        if (ms > HitchOver && Hitches.Count < HitchesKept)
        {
            Hitches.Add(string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:0} ms at {1:0.0} s {2} ({3}){4}", ms, GameClock.Time, Phase, parts, collected > 0 ? " gc " + collected : ""));
            Debug.Log("CITY HITCH " + Hitches[Hitches.Count - 1]);
        }
        string said = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:0.0} ms {1} at {2:0.0} s ({3})", ms, Phase, GameClock.Time, parts);
        if (!Arrived && ms > SlowestArrivingMs)
        {
            SlowestArrivingMs = ms;
            SlowestArriving = said;
        }
        else if (Arrived && ms > SlowestSinceMs)
        {
            SlowestSinceMs = ms;
            SlowestSince = said;
        }
    }

    bool Raised()
    {
        foreach (var p in Islands.Instance.Plans)
            if ((p.centre - Centre).sqrMagnitude < 1f && p.made != null) return true;
        return false;
    }

    public float Line => (Plan.reach > float.NegativeInfinity ? Plan.reach : (Sea.Instance != null ? Sea.Instance.level : 0f)) + CityShore.Margin - LineWithin;

    public float GroundLocal(Vector2 local)
    {
        if (Island == null) return 0f;
        float h = Island.Height(local + Centre);
        return Island.made is MadeGround m ? Mathf.Max(h, m.shape.banks.Masonry(local)) : h;
    }

    public Vector3 World(Vector3 local) => new Vector3(local.x + Centre.x, local.y, local.z + Centre.y);

    IEnumerator Lay()
    {
        root = new GameObject("City of " + Plan.name).transform;
        root.SetParent(transform, false);
        root.position = new Vector3(Centre.x, 0f, Centre.y);
        Paving = new CityPaving();
        int n = 0;
        foreach (var s in Plan.streets)
        {
            Paving.Street(s, GroundLocal, Line);
            if (++n % StreetsAFrame == 0) { LaidFrames++; yield return null; }
        }
        foreach (var a in Plan.areas) Paving.Square(a, GroundLocal);
        foreach (var e in Plan.waterfront) Paving.DoorQuay(e, GroundLocal);
        LaidFrames++;
        yield return null;
        foreach (var k in Paving.skins.Values) CityGround.Draw(root, k, Plan.theme.id);
        LaidFrames++;
        yield return null;
        CityGround.Quay(root, Plan, Sea.Instance != null ? Sea.Instance.level : 0f, GroundLocal);
        Waterfront = CityGround.Waterfront(root, Plan, Sea.Instance != null ? Sea.Instance.level : 0f, GroundLocal);
        LaidFrames++;
        yield return null;
        Blocks = new CityBlocks();
        float sea = Sea.Instance != null ? Sea.Instance.level : 0f;
        n = 0;
        foreach (var p in Plan.plots)
        {
            Blocks.Add(p, GroundLocal, sea, Plan.slip);
            if (++n % PlotsAFrame == 0) { LaidFrames++; yield return null; }
        }
        CityHouses.Blocks(root, Plan, Blocks);
        LaidFrames++;
        yield return null;
        SignsLaid = CityHouses.Signs(root, Plan, GroundLocal, letters);
        LaidFrames++;
        yield return null;
        Furniture = new CityFurniture();
        Furniture.Lay(Plan, GroundLocal);
        Furniture.Draw(root);
        LaidFrames++;
        Debug.Log("CITY street furniture: " + Furniture.Said());
        var plan = Plan;
        var counted = Blocks;
        OnStreets = System.Threading.Tasks.Task.Run(() =>
        {
            counted.CountOnStreets(plan);
            return counted.onStreets;
        });
        Laid = true;
        Debug.Log("CITY hulls stepping: " + HullsStepping());
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY laid: {0} streets ({1:0} m, {4:0} m of them under the plan's line, {9:0} m laid by the plan over the ground as drawn), the waterfront ({8}), {2} squares, the quay, {5} buildings ({6} open over water) and {7} street signs over {3} frames; {10} door quays paved; the yard's cradle {11} blocks and {12} shores", Paving.streets, Paving.metres, Paving.squares, LaidFrames, Paving.wet, Blocks.blocks.Count, Blocks.open, SignsLaid, Waterfront, Paving.raised, Paving.doorQuays, Blocks.cradles, Blocks.shores));
    }

    public int LeftOut { get; private set; }

    void LeaveOut()
    {
        var raft = Raft;
        var ship = Ship;
        var spare = new List<Boat>();
        foreach (var b in Every<Boat>.All)
            if (b != null && b != raft && b != ship && !b.ownRaft && !b.stowedAtStart && b.design.name != BoatDesign.Canoe.name && b.LashedTo == null) spare.Add(b);
        foreach (var b in spare) b.gameObject.SetActive(false);
        LeftOut = spare.Count;
        if (spare.Count > 0) Debug.Log("CITY boats left out of the city's scene: " + string.Join(", ", spare.ConvertAll(b => b.name)));
    }

    public static string HullsStepping()
    {
        var said = new List<string>();
        foreach (var h in Object.FindObjectsByType<Hull>(FindObjectsSortMode.None))
            if (h.isActiveAndEnabled)
            {
                var b = h.GetComponentInParent<Boat>();
                var rb = h.GetComponentInParent<Rigidbody>();
                said.Add(string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}{1}{2}", h.name, b != null && b.Stowed ? " (stowed)" : "", rb != null && rb.isKinematic ? " (kinematic)" : rb != null && rb.IsSleeping() ? " (asleep)" : ""));
            }
        return said.Count + ": " + string.Join(", ", said);
    }

    public CityFurniture Furniture { get; private set; }

    public Vector3 QuayMiddle()
    {
        var (from, to) = CityPaving.QuayLine(Plan);
        var m = (from + to) * 0.5f;
        float sea = Sea.Instance != null ? Sea.Instance.level : 0f;
        return World(new Vector3(m.x, CityPaving.QuayDeck(sea) + 0.05f, m.y));
    }

    public Vector3 Berth(float off, out Quaternion turn)
    {
        var (from, to) = CityPaving.QuayLine(Plan);
        var dir = (to - from).normalized;
        var side = new Vector2(dir.y, -dir.x);
        var at = to - dir * 6f + side * (CityPaving.QuayWide * 0.5f + off);
        turn = Quaternion.LookRotation(new Vector3(dir.x, 0f, dir.y));
        return World(new Vector3(at.x, 0f, at.y));
    }

    public Boat Raft
    {
        get
        {
            foreach (var b in Every<Boat>.All)
                if (b != null && b.IsTheRaft && !b.Stowed) return b;
            return null;
        }
    }

    public Boat Canoe
    {
        get
        {
            foreach (var b in Every<Boat>.All)
                if (b != null && b.design.name == BoatDesign.Canoe.name && !b.ownRaft) return b;
            return null;
        }
    }

    public Boat Ship => OwnRafts.Instance != null ? OwnRafts.Instance.ship : null;

    public float BerthOff(Boat b) => b.design.beam * 0.5f + QuayRoom;

    public void LayAtQuay(Boat b)
    {
        var at = Berth(BerthOff(b), out var turn);
        if (OwnRafts.Instance != null) OwnRafts.Instance.Lay(b, at, turn);
        else
        {
            b.Stow(false);
            b.Body.position = at;
            b.Body.rotation = turn;
            b.transform.SetPositionAndRotation(at, turn);
        }
        b.MakeFast(null, 0f);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY {0} laid alongside the quay, {1:0.0} m off its side", b.name, BerthOff(b)));
    }

    public string SlipSaid()
    {
        var slip = Plan != null ? Plan.slip : null;
        if (slip == null) return "no slip";
        if (slip.afloat) return string.Format(System.Globalization.CultureInfo.InvariantCulture, "the {0} afloat, {1:0.0} m at its end", slip.yard.type.name, slip.depth);
        return string.Format(System.Globalization.CultureInfo.InvariantCulture, "the {0}'s slip from its head {1:0.0} m up to its foot {2:0.0} m under, {3:0.0} m of water there by the plan, {4:0} m of way out{5}", slip.yard.type.name, slip.headHeight, -slip.footHeight, slip.depth, WayOutMetres(slip), slip.dredged ? ", dredged" : "");
    }

    static float WayOutMetres(CitySlip slip)
    {
        float m = 0f;
        for (int i = 1; i < slip.wayOut.Count; i++) m += (slip.wayOut[i] - slip.wayOut[i - 1]).magnitude;
        return m;
    }

    public Vector2 OffTheWays(Boat b)
    {
        var slip = Plan.slip;
        float half = b != null ? b.design.length * 0.5f : KitRecipe.ShipNeeds.z * 0.5f;
        return slip.foot + slip.along.normalized * half;
    }

    public float ShallowestUnder(Vector2 from, Vector2 dir, float length, float beam)
    {
        float sea = Sea.Instance != null ? Sea.Instance.level : 0f, most = float.MaxValue;
        var side = new Vector2(dir.y, -dir.x);
        for (float t = -length * 0.5f; t <= length * 0.5f + 1e-3f; t += 1f)
            for (int s = -1; s <= 1; s++)
                most = Mathf.Min(most, sea - GroundLocal(from + dir * t + side * (s * beam * 0.5f)));
        return most;
    }

    public bool LayInYard(Boat b)
    {
        var slip = Plan != null ? Plan.slip : null;
        if (slip == null || b == null) return false;
        if (!slip.Holds)
        {
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY the {0} does not hold her by its plan ({1:0.0} m at its foot, {2} points of way out); {3} not laid there", slip.yard.type.name, slip.depth, slip.wayOut.Count, b.name));
            return false;
        }
        var dir = slip.along.normalized;
        var mid = slip.afloat ? slip.foot + dir * (b.design.length * 0.5f) : OffTheWays(b);
        float shallowest = ShallowestUnder(mid, dir, b.design.length, b.design.beam);
        if (shallowest < YardDeepest)
        {
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY off the {0}'s ways the ground as drawn is {1:0.0} m under the sea at its shallowest under her (under {2:0.0} m wanted to float her); {3} not laid there", slip.yard.type.name, shallowest, YardDeepest, b.name));
            return false;
        }
        var at = World(new Vector3(mid.x, 0f, mid.y));
        var turn = Quaternion.LookRotation(new Vector3(dir.x, 0f, dir.y));
        if (OwnRafts.Instance != null) OwnRafts.Instance.Lay(b, at, turn);
        b.MakeFast(null, 0f);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY {0} laid off the {1}'s ways, her stern at its foot, {2:0.0} m of water under her at the shallowest", b.name, slip.yard.type.name, shallowest));
        return true;
    }

    void LayRaft(Vector3 at, Quaternion turn)
    {
        var raft = Raft;
        if (raft == null) return;
        raft.MakeFast(null, 0f);
        raft.Body.position = at;
        raft.Body.rotation = turn;
        raft.transform.SetPositionAndRotation(at, turn);
        raft.Body.linearVelocity = Vector3.zero;
        raft.Body.angularVelocity = Vector3.zero;
    }

    void Place()
    {
        LeaveOut();
        var at = Berth(2.5f, out var turn);
        LayRaft(at, turn);
        Placed = true;
        Debug.Log("CITY the raft laid alongside the quay");
        Arrive();
    }

    void Arrive()
    {
        var s = LandCrew.Mine;
        if (s != null)
        {
            if (Plan == null)
            {
                var raft = Raft;
                if (raft != null) s.BoardAt(raft, raft.transform.position);
                Debug.Log("CITY the player aboard the raft off the city's island");
            }
            else
            {
                s.Strand(QuayMiddle(), FacingInland);
                Debug.Log("CITY the player on the quay facing the city");
            }
        }
        Ready?.Invoke(this);
    }

    public float FacingInland => Mathf.Atan2(-Plan.seaward.x, -Plan.seaward.y) * Mathf.Rad2Deg;
}
