using System.Threading.Tasks;
using UnityEngine;

// The crew's chart as a sheet in the world (H11; the user: "an item on the ship and in the village, held up to read"): a bark-cloth sheet lying on a lectern beside the ship's wheel and another in the village, both showing the crew's chart; an empty hand closed looking at one takes it up and holds it before the eyes in both hands, 4 by 3, filling most of the view; a hand closed again stows it. The picture is ChartDrawing.Draw's, drawn on a worker from a copy of the chart's text when it changes (in a scripted run shown ScriptedShownAfter of the game's time after it began, waited for then if not done, so the run is the same every time, B400), at most every DrawsEvery (the whole chart, Chart.Whole, when the debug row unlocks it); at a redraw the new drawing is inked over the last from the middle out over the chart's easing time, with a soft brush heard, and any other change is swapped in at once. Another player holding it is seen holding it (NetSailor's chart flag).
public class ChartSheet : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    public const float DrawsEvery = 3f, ScriptedShownAfter = 10f, Wide = 0.6f, High = 0.45f, HeldAt = 0.42f, HeldDown = 0.03f, Reach = 1.4f, LecternHigh = 1.05f, LecternTilt = 25f, VillageOut = 5f, VillageTurn = 120f;

    public static ChartSheet Instance { get; private set; }

    public bool Held { get; private set; }
    public int Drawings { get; private set; }
    public bool Drawing => task != null;

    static readonly int OldId = Shader.PropertyToID("_Old"), NewId = Shader.PropertyToID("_New"), BlendId = Shader.PropertyToID("_Blend"), LightId = Shader.PropertyToID("_Light");

    Material material;
    Texture2D older, newer;
    Task<ChartPicture> task;
    int drawnChange = -1, redrawsHeard;
    float nextDraw, shownAt;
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
        if (task == null && chart.Changes != drawnChange && (GameClock.Reached(nextDraw) || chart.Redraws != redrawsHeard))
        {
            nextDraw = GameClock.Next(DrawsEvery);
            drawnChange = chart.Changes;
            string text = chart.Text;
            int seed = chart.Chart.worldSeed;
            var settings = chart.Chart.settings;
            bool whole = settings.wholeChartUnlocked;
            System.Func<ChartPicture> draw = () =>
            {
                Chart copy;
                if (whole) copy = Chart.Whole(seed, settings);
                else ChartSaved.Parse(text, seed, settings, out copy);
                return copy != null ? ChartDrawing.Draw(copy) : null;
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
            if (picture != null) Show(picture, chart.Redraws != redrawsHeard);
            redrawsHeard = chart.Redraws;
        }
        if (blend < 1f)
        {
            blend = Mathf.Min(1f, blend + GameClock.Step / Mathf.Max(0.5f, chart.Chart.settings.easeSeconds));
            material.SetFloat(BlendId, blend);
        }
        material.SetFloat(LightId, Daylight());
        Hands();
    }

    byte[] flipped;

    void Show(ChartPicture p, bool redrawn)
    {
        (older, newer) = (newer, older);
        if (newer.width != p.width || newer.height != p.height) newer.Reinitialize(p.width, p.height);
        if (flipped == null || flipped.Length != p.rgb.Length) flipped = new byte[p.rgb.Length];
        int row = p.width * 3;
        for (int y = 0; y < p.height; y++) System.Buffer.BlockCopy(p.rgb, y * row, flipped, (p.height - 1 - y) * row, row);
        newer.LoadRawTextureData(flipped);
        newer.Apply(false);
        material.SetTexture(OldId, older);
        material.SetTexture(NewId, newer);
        blend = redrawn ? 0f : 1f;
        material.SetFloat(BlendId, blend);
        Drawings++;
        if (redrawn)
        {
            var at = held != null && Held ? held.position : Camera.main != null ? Camera.main.transform.position : transform.position;
            Sounds.Once("Chart: inked", at, 0.5f, 1f, 1f, 12f);
        }
    }

    static float Daylight()
    {
        var sky = SkyInScene.Handed;
        if (!sky.Here) return 1f;
        float day = Mathf.Clamp01(Mathf.InverseLerp(5.5f, 7.5f, sky.Hour) * Mathf.InverseLerp(18.5f, 16.5f, sky.Hour));
        return Mathf.Lerp(0.18f, 1f, day);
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
            var middle = new Vector3(plan.village.x, plan.villageLevel, plan.village.y);
            float facing = Mathf.Atan2(plan.villageWay.x, plan.villageWay.y) * Mathf.Rad2Deg;
            var foot = middle + Quaternion.Euler(0f, facing + VillageTurn, 0f) * Vector3.forward * VillageOut;
            var toFire = middle - foot;
            village = Lectern("Village chart", Village.Instance.transform, Village.Instance.transform.InverseTransformPoint(foot), Quaternion.Inverse(Village.Instance.transform.rotation) * Quaternion.LookRotation(new Vector3(-toFire.x, 0f, -toFire.z)));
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
            var to = sheet.position - cam.transform.position;
            float t = Vector3.Dot(to, cam.transform.forward);
            if (t < 0f || t > s.ArmsReach + Reach || (cam.transform.position + cam.transform.forward * t - sheet.position).magnitude > High) continue;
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
