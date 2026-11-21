using UnityEngine;

// The village builds the canoe (B153): a yard of two trestles on the dry sand beside the village's dock (CanoeBuild.Yard). On the keeper of the loose things it takes the timber logs landed at the village and the lumps of resin let go on its shore, two and five, and marks when the last of each came in; every machine shows the step the clock has reached from those (CanoeBuild.At): the logs waiting on the trestles, a log hollowing, a hull taking shape, sealed dark, and then gone from the trestles and the village canoe afloat off the yard, the crew's to sail. CANOE lines in the log.
public class CanoeYard : MonoBehaviour
{
    public static CanoeYard Instance { get; private set; }

    public const string CanoeName = "Village canoe";
    const float HullLength = 5.2f, LogThick = 0.6f, TrestleHigh = 0.7f;

    public int LogsIn { get; private set; }
    public int LumpsIn { get; private set; }
    public double LogsAt { get; private set; } = double.NaN;
    public double LumpsAt { get; private set; } = double.NaN;
    public CanoeBuild.Step Step { get; private set; }
    public float Share { get; private set; }
    public Vector3 Water { get; private set; }
    public Vector3 Way { get; private set; }

    Transform[] logs;
    Transform hollow, hull;
    MeshRenderer hullDrawn;
    Material wood, sealedWood;
    CanoeBuild.Step shown = (CanoeBuild.Step)(-1);
    Boat canoe;

    public static CanoeYard Make(IslandPlan plan, Material bark)
    {
        if (!CanoeBuild.Yard(plan, out var yard, out var water, out var toSea)) return null;
        var go = new GameObject("Canoe yard");
        var at = yard - toSea * 3f;
        at.y = plan.Height(new Vector2(at.x, at.z));
        var across = new Vector3(toSea.z, 0f, -toSea.x);
        go.transform.SetPositionAndRotation(at, Quaternion.LookRotation(across, Vector3.up));
        var y = go.AddComponent<CanoeYard>();
        y.Water = water;
        y.Way = toSea;
        y.Build(bark);
        return y;
    }

    void Awake() => Instance = this;

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Build(Material bark)
    {
        wood = bark;
        sealedWood = BuildingKit.Of(KitLook.Sealed) ?? bark;
        for (int i = -1; i <= 1; i += 2)
        {
            float z = i * HullLength * 0.3f, bar = TrestleHigh - 0.07f;
            BuildingKit.Beam(transform, transform.TransformPoint(new Vector3(-0.75f, bar, z)), transform.TransformPoint(new Vector3(0.75f, bar, z)), 0.14f, name: "Trestle bar");
            for (int leg = -1; leg <= 1; leg += 2)
            {
                for (int splay = -1; splay <= 1; splay += 2)
                    BuildingKit.Post(transform, transform.TransformPoint(new Vector3(leg * 0.62f, 0f, z + splay * 0.3f)), transform.TransformPoint(new Vector3(leg * 0.55f, bar + 0.06f, z)), 0.1f);
                BuildingKit.Lashing(transform, transform.TransformPoint(new Vector3(leg * 0.55f, bar, z)), transform.TransformDirection(Vector3.right), 0.14f);
            }
        }
        logs = new Transform[CanoeBuild.Logs];
        for (int i = 0; i < logs.Length; i++)
        {
            var l = Cylinder("Timber on the trestles", new Vector3((i - 0.5f) * (LogThick + 0.1f), TrestleHigh + LogThick * 0.5f, 0f), LogThick, Haul.TimberLength);
            logs[i] = l;
        }
        hollow = Cylinder("Log being hollowed", new Vector3(0f, TrestleHigh + LogThick * 0.5f, 0f), LogThick * 1.3f, Haul.TimberLength);
        var scoop = GameObject.CreatePrimitive(PrimitiveType.Cube);
        scoop.name = "Hollow";
        Destroy(scoop.GetComponent<Collider>());
        scoop.transform.SetParent(hollow, false);
        scoop.transform.localPosition = new Vector3(0f, 0.36f, 0f);
        scoop.transform.localScale = new Vector3(0.6f, 0.2f, 1f);
        scoop.GetComponent<MeshRenderer>().sharedMaterial = sealedWood;
        var h = new GameObject("Canoe taking shape");
        h.transform.SetParent(transform, false);
        h.transform.localPosition = new Vector3(0f, TrestleHigh + BoatDesign.Canoe.depth, 0f);
        var (verts, tris) = HullPlan.Shell(BoatDesign.Canoe);
        var mesh = new Mesh { name = "Canoe on the trestles", hideFlags = HideFlags.DontSave };
        mesh.SetVertices(verts);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        h.AddComponent<MeshFilter>().sharedMesh = mesh;
        hullDrawn = h.AddComponent<MeshRenderer>();
        hullDrawn.sharedMaterial = wood;
        hull = h.transform;
        Show(CanoeBuild.Step.Waiting, 0f);
    }

    Transform Cylinder(string name, Vector3 local, float thick, float length)
    {
        var c = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        c.name = name;
        Destroy(c.GetComponent<Collider>());
        c.transform.SetParent(transform, false);
        c.transform.localPosition = local;
        c.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        c.transform.localScale = new Vector3(thick, length * 0.5f, thick);
        if (wood != null) c.GetComponent<MeshRenderer>().sharedMaterial = wood;
        return c.transform;
    }

    public void Follow(int logsIn, int lumpsIn, double logsAt, double lumpsAt)
    {
        LogsIn = logsIn;
        LumpsIn = lumpsIn;
        LogsAt = logsAt;
        LumpsAt = lumpsAt;
    }

    public void Load(int logsIn, int lumpsIn, double logsAt, double lumpsAt)
    {
        Follow(logsIn, lumpsIn, logsAt, lumpsAt);
        shown = (CanoeBuild.Step)(-1);
        if (canoe != null && CanoeBuild.At(LogsAt, LumpsAt, GameClock.World, HourSeconds, out _) != CanoeBuild.Step.Launched) canoe.Stow(true);
    }

    static double HourSeconds => Pace.Settings.DaySeconds / 24.0;

    public Boat LaunchNow()
    {
        if (canoe == null) canoe = FindCanoe();
        if (canoe == null) return null;
        if (Step != CanoeBuild.Step.Launched)
        {
            double built = GameClock.World - (CanoeBuild.HollowHours + CanoeBuild.ShapeHours + CanoeBuild.SealHours) * HourSeconds - 1.0;
            Follow(CanoeBuild.Logs, CanoeBuild.Lumps, built, built);
            Step = CanoeBuild.At(LogsAt, LumpsAt, GameClock.World, HourSeconds, out float share);
            Share = share;
            Launch();
        }
        return canoe.Stowed ? null : canoe;
    }

    void Update()
    {
        using var cost = Cost.Of("CanoeYard.Update");
        if (canoe == null) canoe = FindCanoe();
        bool keeper = LooseThings.Keeper;
        if (keeper) Take();
        Step = CanoeBuild.At(LogsAt, LumpsAt, GameClock.World, HourSeconds, out float share);
        Share = share;
        Show(Step, share);
        if (keeper) Launch();
    }

    static Boat FindCanoe()
    {
        foreach (var b in FindObjectsByType<Boat>(FindObjectsSortMode.None))
            if (b.name == CanoeName) return b;
        return null;
    }

    void Take()
    {
        var things = LooseThings.Instance;
        var sea = Sea.Instance;
        if (things == null || sea == null) return;
        for (int i = things.All.Count - 1; i >= 0; i--)
        {
            var x = things.All[i];
            if (x == null || x.State != LooseState.Free) continue;
            if (x.IsTimber && LogsIn < CanoeBuild.Logs && things.Landed(x.Id))
            {
                things.Remove(x);
                LogsIn++;
                if (LogsIn == CanoeBuild.Logs) LogsAt = GameClock.World;
                Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CANOE the village takes timber log {0}: {1} of {2} at {3:0.0} s of the world's clock", x.Id, LogsIn, CanoeBuild.Logs, GameClock.World));
            }
            else if (x.IsResin && LumpsIn < CanoeBuild.Lumps)
            {
                var p = x.transform.position;
                if (!Haul.AtTheVillage(p, transform.position, sea.HeightAt(p)) || (!x.Body.isKinematic && x.Body.linearVelocity.sqrMagnitude > 0.04f)) continue;
                things.Remove(x);
                LumpsIn++;
                if (LumpsIn == CanoeBuild.Lumps) LumpsAt = GameClock.World;
                Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CANOE the village takes a lump of resin: {0} of {1} at {2:0.0} s of the world's clock", LumpsIn, CanoeBuild.Lumps, GameClock.World));
            }
        }
    }

    void Show(CanoeBuild.Step step, float share)
    {
        for (int i = 0; i < logs.Length; i++) logs[i].gameObject.SetActive(step == CanoeBuild.Step.Waiting && i < LogsIn);
        hollow.gameObject.SetActive(step == CanoeBuild.Step.Hollowing);
        if (step == CanoeBuild.Step.Hollowing) hollow.GetChild(0).localScale = new Vector3(0.6f, 0.2f, Mathf.Max(0.05f, share));
        bool shaped = step == CanoeBuild.Step.Shaping || step == CanoeBuild.Step.Sealing;
        hull.gameObject.SetActive(shaped);
        if (step == CanoeBuild.Step.Shaping) hull.localScale = new Vector3(Mathf.Lerp(0.6f, 1f, share), 1f, 1f);
        if (shaped) hullDrawn.sharedMaterial = step == CanoeBuild.Step.Sealing ? sealedWood : wood;
        if (step == shown) return;
        shown = step;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CANOE {0} at {1:0.0} s of the world's clock (timber {2}, resin {3})", step, GameClock.World, LogsIn, LumpsIn));
    }

    void Launch()
    {
        if (canoe == null) return;
        bool launched = Step == CanoeBuild.Step.Launched;
        if (!launched)
        {
            if (!canoe.Stowed) canoe.Stow(true);
            return;
        }
        if (!canoe.Stowed) return;
        canoe.Stow(false);
        var sea = Sea.Instance;
        var at = sea != null ? canoe.Floating(sea, Water) : Water;
        var turn = Quaternion.LookRotation(Way, Vector3.up);
        if (sea != null) turn = canoe.Level(sea, at, turn);
        canoe.Body.position = at;
        canoe.Body.rotation = turn;
        canoe.transform.SetPositionAndRotation(at, turn);
        canoe.Body.linearVelocity = canoe.Body.angularVelocity = Vector3.zero;
        canoe.LayOnSeaAgain();
        if (canoe.TryGetComponent(out NetBoat shared) && shared.IsSpawned) shared.Jump(at, turn);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CANOE launched at ({0:0.0}, {1:0.0}) at {2:0.0} s of the world's clock", at.x, at.z, GameClock.World));
    }
}
