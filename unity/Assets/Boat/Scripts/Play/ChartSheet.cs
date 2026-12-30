using System.Threading.Tasks;
using UnityEngine;

// The crew's chart as a sheet in the world (H11; the user: "an item on the ship and in the village, held up to read"): a bark-cloth sheet lying on a lectern beside the ship's wheel and another in the village, both showing the crew's chart; an empty hand closed looking at one takes it up and holds it before the eyes in both hands, 4 by 3, filling most of the view; a hand closed again stows it. The picture is ChartDrawing.Draw's, drawn on a worker from a copy of the chart's text when it changes (in a scripted run shown ScriptedShownAfter of the game's time after it began, waited for then if not done, so the run is the same every time, B400), at most every DrawsEvery and only while somebody here can see a sheet (held, or lying open in sight: OpenSheet.InSight) or the brush is due (the whole chart, Chart.Whole, when the debug row unlocks it); at a redraw the new drawing is inked over the last from the middle out over the chart's easing time, with a soft brush heard, and any other change is swapped in at once. The arrow is the way of whoever holds it (CrewChart.ArrowOf, asked every ArrowsEvery). The marks handed in to be drawn on it (ChartInPlay.Asked) are drawn as anything else that changes. Another player holding it is seen holding it (NetSailor's chart flag). With -no-arrow-at-sea it is drawn as its holder's company knows it (ChartCrewSaved.Seen), and when they know where they are again it is inked over as at a redraw, the brush heard where the sheet lies or is held.
public class ChartSheet : MonoBehaviour
{
    public const float DrawsEvery = 3f, ArrowsEvery = 1f, ScriptedShownAfter = 10f, Wide = 0.6f, High = 0.45f, HeldAt = 0.42f, HeldDown = 0.03f, Reach = 1.4f, LecternHigh = 1.05f, LecternTilt = 25f, VillageOut = 5f, VillageTurn = 120f;

    public static ChartSheet Instance { get; private set; }

    public bool Held { get; private set; }
    public int Drawings { get; private set; }
    public bool Drawing => task != null;

    static readonly int OldId = Shader.PropertyToID("_Old"), NewId = Shader.PropertyToID("_New"), BlendId = Shader.PropertyToID("_Blend"), LightId = Shader.PropertyToID("_Light");

    Material material;
    Texture2D older, newer;
    Task<ChartPicture> task;
    readonly ChartRoom room = new();
    int drawnChange = -1, redrawsHeard;
    float nextDraw, nextArrow, shownAt;
    (string of, bool afoot) arrow, drawnArrow;
    string holder, drawnHolder;
    System.Collections.Generic.IReadOnlyList<AskedMark> drawnAsked;
    long found, foundNow, drawnFound;
    float blend = 1f;
    Transform village, ship, held;
    Boat shipBoat;
    bool pointed;

    void OnEnable() => Instance = this;

    void OnDisable()
    {
        if (Instance == this) Instance = null;
    }

    void Start()
    {
        var shader = BuildingKit.Instance != null && BuildingKit.Instance.chartSheet != null ? BuildingKit.Instance.chartSheet : Shader.Find("Boat/ChartSheet");
        if (shader == null) return;
        material = new Material(shader) { hideFlags = HideFlags.DontSave };
        older = Blank();
        newer = Blank();
        material.SetTexture(OldId, older);
        material.SetTexture(NewId, newer);
        material.SetFloat(BlendId, 1f);
    }

    static Texture2D Blank()
    {
        var t = new Texture2D(4, 3, TextureFormat.RGB24, false) { hideFlags = HideFlags.DontSave, wrapMode = TextureWrapMode.Clamp };
        var c = new Color32[12];
        for (int i = 0; i < c.Length; i++) c[i] = new Color32(196, 170, 128, 255);
        t.SetPixels32(c);
        t.Apply(false);
        return t;
    }

    void Update()
    {
        using var cost = Cost.Of("ChartSheet.Update");
        var chart = CrewChart.Instance;
        if (material == null || chart == null) return;
        Lecterns();
        if (GameClock.Reached(nextArrow))
        {
            nextArrow = GameClock.Next(ArrowsEvery);
            arrow = chart.ArrowOf();
            if (KnownInSight.On) holder = chart.HolderOf();
            foundNow = chart.FoundBy(holder);
            if (foundNow == 0L && task == null) drawnFound = 0L;
        }
        if (task == null && (chart.Changes != drawnChange || arrow != drawnArrow || holder != drawnHolder || ChartInPlay.Here.Asked != drawnAsked) && (GameClock.Reached(nextDraw) || chart.Redraws != redrawsHeard) && Wanted(chart))
        {
            nextDraw = GameClock.Next(DrawsEvery);
            drawnChange = chart.Changes;
            var way = drawnArrow = arrow;
            var asked = drawnAsked = ChartInPlay.Here.Asked;
            string text = chart.Text, by = drawnHolder = holder;
            int seed = chart.Chart.worldSeed;
            var settings = chart.Chart.settings;
            bool whole = settings.wholeChartUnlocked;
            System.Func<ChartPicture> draw = () =>
            {
                Chart copy;
                if (whole) copy = Chart.Whole(seed, settings);
                else ChartSaved.Parse(text, seed, settings, out copy);
                if (copy == null) return null;
                var mark = by != null && !whole ? ChartCrewSaved.Seen(text, copy, by) : null;
                found = mark?.found ?? 0L;
                var drawn = ChartDrawing.Draw(copy, way.of, way.afoot, mark, room, asked);
                flipped = ChartSheetPlan.Flipped(drawn.rgb, drawn.width, drawn.height, flipped);
                return drawn;
            };
            task = Task.Run(draw);
            shownAt = GameClock.Time + ScriptedShownAfter;
        }
        if (task != null && (GameClock.Scripted ? GameClock.Reached(shownAt) : task.IsCompleted))
        {
            ((System.IAsyncResult)task).AsyncWaitHandle.WaitOne();
            var picture = task.IsCompletedSuccessfully ? task.Result : null;
            if (task.IsFaulted) Debug.LogWarning("CHART drawing failed: " + task.Exception?.GetBaseException().Message);
            task = null;
            bool knownAgain = found != 0L && found != drawnFound;
            if (picture != null) Show(picture, chart.Redraws != redrawsHeard || knownAgain, knownAgain);
            drawnFound = found;
            redrawsHeard = chart.Redraws;
        }
        if (blend < 1f)
        {
            blend = ChartSheetPlan.Eased(blend, GameClock.Step, chart.Chart.settings.easeSeconds);
            material.SetFloat(BlendId, blend);
        }
        material.SetFloat(LightId, Daylight());
        Hands();
    }

    byte[] flipped;

    bool Wanted(CrewChart chart) => drawnChange < 0 || Held || chart.Redraws != redrawsHeard || foundNow != drawnFound || InSight();

    bool InSight()
    {
        var cam = Camera.main;
        if (cam == null) return true;
        var eye = cam.transform;
        if (Open(village, eye) || Open(ship, eye)) return true;
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && !c.IsOwner && c is IMate { ChartUp: true } && OpenSheet.InSight(c.Eyes, eye.position, eye.forward)) return true;
        return false;
    }

    static bool Open(Transform sheet, Transform eye) => sheet != null && sheet.gameObject.activeInHierarchy && OpenSheet.InSight(sheet.position, eye.position, eye.forward);

    void Show(ChartPicture p, bool redrawn, bool knownAgain)
    {
        (older, newer) = (newer, older);
        if (newer.width != p.width || newer.height != p.height) newer.Reinitialize(p.width, p.height);
        newer.LoadRawTextureData(flipped);
        newer.Apply(false);
        material.SetTexture(OldId, older);
        material.SetTexture(NewId, newer);
        blend = redrawn ? 0f : 1f;
        material.SetFloat(BlendId, blend);
        Drawings++;
        if (redrawn)
        {
            var at = held != null && Held ? held.position : knownAgain && ship != null ? ship.position : Camera.main != null ? Camera.main.transform.position : transform.position;
            Sounds.Once("Chart: inked", at, 0.5f, 1f, 1f, 12f);
        }
    }

    static float Daylight()
    {
        var sky = SkyInScene.Handed;
        return ChartSheetPlan.Daylight(sky.Here, sky.Here ? sky.Hour : 0f);
    }

    Transform Sheet(string name, Transform parent)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
        go.name = name;
        Destroy(go.GetComponent<Collider>());
        go.transform.SetParent(parent, false);
        go.transform.localScale = new Vector3(Wide, High, 1f);
        var r = go.GetComponent<MeshRenderer>();
        r.sharedMaterial = material;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return go.transform;
    }

    Transform Lectern(string name, Transform parent, Vector3 foot, Quaternion turn)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.SetLocalPositionAndRotation(foot, turn);
        BuildingKit.Post(go.transform, go.transform.position, go.transform.position + go.transform.up * (LecternHigh - 0.05f), 0.08f, look: KitLook.Pole);
        var top = Sheet("Chart", go.transform);
        top.localPosition = Vector3.up * LecternHigh;
        top.localRotation = Quaternion.Euler(90f - LecternTilt, 0f, 0f);
        return top;
    }

    void Lecterns()
    {
        if (village == null && Village.Instance != null)
        {
            var plan = IslandPlan.Home(Islands.Instance != null ? Islands.Instance.seed : 1);
            var foot = ChartSheetPlan.VillageLectern(plan, VillageTurn, VillageOut, out var facing);
            village = Lectern("Village chart", Village.Instance.transform, Village.Instance.transform.InverseTransformPoint(foot), Quaternion.Inverse(Village.Instance.transform.rotation) * Quaternion.LookRotation(facing));
        }
        var berth = OwnRafts.Instance;
        if (ship == null && berth != null && berth.ship != null && !berth.ship.Stowed)
        {
            shipBoat = berth.ship;
            var foot = ShipPlan.ChartTable;
            ship = Lectern("Ship's chart", shipBoat.transform, foot, Quaternion.Euler(0f, 180f, 0f));
        }
    }

    void Hands()
    {
        var s = Sailor.Mine;
        if (pointed && s != null) s.LooseAt = null;
        pointed = false;
        var cam = Camera.main;
        if (s == null || cam == null) return;
        bool closed = s.HandClosed;
        if (Held)
        {
            if (closed || !s.HandsEmpty) Hold(false);
            return;
        }
        if (!s.HandsEmpty) return;
        foreach (var sheet in new[] { village, ship })
        {
            if (sheet == null || !sheet.gameObject.activeInHierarchy) continue;
            if (!ChartSheetPlan.LookedAt(sheet.position, cam.transform.position, cam.transform.forward, s.ArmsReach + Reach, High)) continue;
            s.LooseAt = sheet.position;
            pointed = true;
            if (closed) Hold(true);
            return;
        }
    }

    public void Hold(bool on)
    {
        var cam = Camera.main;
        if (on && cam != null)
        {
            if (held == null) held = Sheet("Chart held", cam.transform);
            held.localPosition = new Vector3(0f, -HeldDown, HeldAt);
            held.localRotation = Quaternion.identity;
            held.gameObject.SetActive(true);
        }
        else if (held != null) held.gameObject.SetActive(false);
        if (Held != on) Debug.Log("CHART " + (on ? "taken up and held" : "stowed"));
        Held = on;
        if (Sailor.Mine != null) Sailor.Mine.ChartUp = on;
    }

    public Material Material => material;
}
