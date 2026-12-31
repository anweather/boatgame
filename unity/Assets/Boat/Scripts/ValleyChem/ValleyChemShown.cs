using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

// The valley isle's chemistry in play, drawn (I26b, D41): read on a worker when a player first comes within MakesBeyond of the isle (its file and the game's rules, from StreamingAssets; #1647), made on the main thread, which steps it, as it is begun within WakeBeyond, then stepped TicksASecond times a second of the game clock with the players' places as its characters (and a measurer's Watched place), none of it while nothing burns, flows or dries and nobody stirs it or walks into another chunk (ValleyRest), a tick a part at a time (the plan, a chunk woken, a slice) within StepBudgetMs a frame, or StepShare of the last frame's time when frames are slow (I26c), never more than StepMostMs (I32: the valley's worst frame inside its budget, at the cost of its pace when frames are slow) ( at most MostOwedTicks owed, the rest dropped), none while Held; a part starts only if the dearest of its kind's last Remembered (a slice's kind its stage) fits what is left of the budget, or nothing has run yet this frame (I32); only on the host or a lone player (a joiner makes, steps and draws nothing, and drops a world it made alone; sharing is I27); after each step the chunks that may have changed are marked and packed (ValleyCellLook) a chunk at a time in what the step left of the budget (at least LookLeastMs), and only the changed chunks sent, SentAFrame a frame, into a texture of the whole isle's cells that the ground and its grass read (GroundCells, ValleyCells.hlsl, with the isle's place); flames and smoke at the burning and smoking cells near the eye, a few at a time every EmitsEvery, standing on the isle file's heights (the cells carry none), and one light at the fire's middle (the flame's and smoke's looks from FireLooks). The Debug page lights a fire here, wets the ground here and douses every fire (MenuRows.Debug, alone only). One a scene, made as the scene loads, wherever the valley isle is handed in.
public class ValleyChemShown : MonoBehaviour
{
    public const float TicksASecond = 6f, EmitsEvery = 0.1f, WakeBeyond = 600f, MakesBeyond = 1800f, HereAhead = 5f;
    public const double StepBudgetMs = 3.0, StepMostMs = 4.0, StepShare = 0.15, LongestFrameMs = 200.0, LookLeastMs = 0.5;
    public const int Remembered = 16, Stages = 11, MostOwedTicks = 2, FiveMinutes = 1800, SentAFrame = 24, WetReach = 5, WetPower = 6;

    public static ValleyChemShown Instance { get; private set; }

    public ValleyChemistry Valley { get; private set; }

    public ValleyCellLook Look { get; private set; }

    public Vector2? Watched { get; set; }

    public bool Held { get; set; }

    public int FlamesShown => fire != null ? fire.Shown : 0;

    public Bounds FlamesSpan => fire != null ? fire.Span : default;

    public double MadeSeconds { get; private set; }

    public int Steps { get; private set; }

    public int Characters => places.Count;

    readonly List<Vector2> places = new();
    readonly Queue<(int cx, int cy)> owed = new();
    readonly HashSet<(int cx, int cy)> owing = new();
    readonly List<Texture2D> staging = new();
    Texture2D cells;
    ValleyFlames fire;
    ValleyRest rest;
    float due, nextEmit;
    double sliceFrom, lastSlices, budgetMs = StepBudgetMs, lookFrom, lookBudgetMs, lastPack;
    readonly double[,] took = new double[Kinds + 1, Remembered];
    readonly int[] tookAt = new int[Kinds + 1];
    bool saidJoiner;
    System.Func<bool> lookOver;

    static readonly string[] PartNames = { "ValleyChemShown.Plan", "ValleyChemShown.Climb", "ValleyChemShown.Wake", "ValleyChemShown.Grass", "ValleyChemShown.Wake", "ValleyChemShown.CatchUp", "ValleyChemShown.Begin", "ValleyChemShown.Slice" };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        SceneManager.sceneLoaded -= Loaded;
        SceneManager.sceneLoaded += Loaded;
        MenuRows.Debug.Remove(LightRow);
        MenuRows.Debug.Remove(WetRow);
        MenuRows.Debug.Remove(DouseRow);
        MenuRows.Debug.Add(LightRow);
        MenuRows.Debug.Add(WetRow);
        MenuRows.Debug.Add(DouseRow);
        Loaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    static void Loaded(Scene scene, LoadSceneMode mode)
    {
        if (Instance != null || IslandWorld.Current.ValleyGround == null) return;
        var go = new GameObject("Valley chemistry");
        SceneManager.MoveGameObjectToScene(go, scene);
        go.AddComponent<ValleyChemShown>();
    }

    static (string, System.Action) LightRow() => Instance != null && Instance.Valley != null ? ("Light a fire here (the valley isle)", () => Instance.Deed(Instance.LightHere)) : (null, null);

    static (string, System.Action) WetRow() => Instance != null && Instance.Valley != null ? ("Wet the ground here (the valley isle)", () => Instance.Deed(Instance.WetHere)) : (null, null);

    static (string, System.Action) DouseRow() => Instance != null && Instance.Valley != null && Instance.Look.BurningCount > 0 ? ("Put the valley isle's fires out", () => Instance.Deed(() => Instance.Valley.DouseAll())) : (null, null);

    void OnEnable() => Instance = this;

    void OnDisable()
    {
        if (Instance == this) Instance = null;
    }

    void OnDestroy()
    {
        GroundCells.Hide();
        if (cells != null) Destroy(cells);
        foreach (var t in staging) Destroy(t);
    }

    static Vector2 Flat(Vector3 p) => new(p.x, p.z);

    void Gather()
    {
        places.Clear();
        foreach (var s in Crews.Shared)
            if (Crews.Alive(s) && s.IsSpawned) places.Add(Flat(s.Feet));
        if (places.Count == 0 && Crews.Here is { } here) places.Add(Flat(here.transform.position));
        if (Watched is { } w) places.Add(w);
        if (Valley == null) return;
        Valley.Wind = WindOverLand.Now;
        Valley.HomeHour = Warmth.HomeHour;
    }

    bool AnyNear(float beyond)
    {
        foreach (var p in places)
            if ((p - IslandPlan.ValleyCentre).magnitude < IslandPlan.ValleyReach + beyond) return true;
        return false;
    }

    void Update()
    {
        using var cost = Cost.Of("ValleyChemShown.Update");
        if (!ValleyChemistry.SteppedHere(Peers.Net.Together, Peers.Net.Hosting))
        {
            Joiner();
            return;
        }
        Gather();
        if (Valley == null)
        {
            if (!AnyNear(MakesBeyond) || !MadeAhead() || !AnyNear(WakeBeyond)) return;
            Begun();
        }
        if (!Held) Slices();
        Looks();
        Send();
        if (GameClock.Reached(nextEmit))
        {
            nextEmit = GameClock.Next(EmitsEvery);
            using (Cost.Of("ValleyChemShown.Emit")) fire?.Emit(places.Count > 0 ? places[0] : IslandPlan.ValleyCentre);
        }
    }

    void Joiner()
    {
        if (!saidJoiner)
        {
            saidJoiner = true;
            Debug.Log("VALLEY CHEM a joiner: no world here, nothing stepped or drawn (the host steps the valley isle's chemistry; its cells are not sent yet)");
        }
        if (Valley != null) Drop();
    }

    void Drop()
    {
        Valley = null;
        Look = null;
        owed.Clear();
        owing.Clear();
        due = 0f;
        GroundCells.Hide();
        fire?.PutOut();
        Debug.Log("VALLEY CHEM dropped: this copy joined another's game");
    }

    static double Since(double from) => (GameClock.WorkerSeconds - from) * 1000.0;

    void Slices()
    {
        using var cost = Cost.Of("ValleyChemShown.Step");
        due = Mathf.Min(due + GameClock.Step * TicksASecond, MostOwedTicks);
        sliceFrom = GameClock.WorkerSeconds;
        budgetMs = lastSlices > 0.0 ? System.Math.Clamp(StepShare * System.Math.Min((sliceFrom - lastSlices) * 1000.0, LongestFrameMs), StepBudgetMs, StepMostMs) : StepBudgetMs;
        lastSlices = sliceFrom;
        double stepBudget = budgetMs - LookLeastMs;
        bool did = false;
        while (true)
        {
            if (!Valley.Busy && due < 1f) break;
            if (rest.Rests(places))
            {
                due -= 1f;
                continue;
            }
            int part = (int)Valley.Coming, kind = part == (int)ValleyChemistry.Part.Slice ? part + Valley.world.TickStageNumber : part;
            if (did && Since(sliceFrom) + Dearest(kind) > stepBudget) break;
            if (!Valley.Busy) due -= 1f;
            double from = GameClock.WorkerSeconds;
            bool ticked;
            using (Cost.Of(PartNames[part])) ticked = Valley.StepOne(places);
            Took(kind, Since(from));
            did = true;
            if (ticked) Stepped();
        }
        lookBudgetMs = System.Math.Max(LookLeastMs, budgetMs - Since(sliceFrom));
    }

    void Stepped()
    {
        Steps++;
        Look.Ticked();
        if (Steps % FiveMinutes == 0) Debug.Log("VALLEY CHEM " + Said(false));
    }

    static int Kinds => PartNames.Length + Stages;

    static int Packing => Kinds;

    void Took(int part, double ms)
    {
        took[part, tookAt[part]] = ms;
        tookAt[part] = (tookAt[part] + 1) % Remembered;
    }

    double Dearest(int part)
    {
        double most = 0.0;
        for (int i = 0; i < Remembered; i++) most = System.Math.Max(most, took[part, i]);
        return most;
    }

    bool LookOver()
    {
        double now = GameClock.WorkerSeconds;
        Took(Packing, (now - lastPack) * 1000.0);
        lastPack = now;
        return (now - lookFrom) * 1000.0 + Dearest(Packing) > lookBudgetMs;
    }

    void Looks()
    {
        using var cost = Cost.Of("ValleyChemShown.Look");
        if (Look == null || Look.Marked == 0) return;
        if (Held) lookBudgetMs = StepBudgetMs;
        lookFrom = lastPack = GameClock.WorkerSeconds;
        lookOver ??= LookOver;
        Owe(Look.LookSome(lookOver));
    }

    void LookAll() => Owe(Look.LookSome(() => false));

    public string Said(bool hashed = true) => string.Format(CultureInfo.InvariantCulture, "step {0} (tick {1}): rng {2} (seed {3}), dice sites {4}; {5} chunks awake, {6} kept by fire (at most {7}), {8} cells burning{9}",
        Steps, Valley.world.Tick, Valley.Rng, ValleyChemistry.Seed, Valley.DiceSites(), Valley.Awake, Valley.KeptByFire, ValleyChemistry.FireKeepsChunks, Look.BurningCount, hashed ? ", hash " + Valley.Hash() : "");

    void Finish()
    {
        if (Valley.Finish()) Stepped();
    }

    sealed class Worked
    {
        public ValleyChemistry.Ahead ahead;
        public byte[] blank;
        public double seconds;
    }

    Task<Worked> working;
    Worked worked;
    int laid;

    static Worked Work(string rules, string isle)
    {
        double began = GameClock.WorkerSeconds;
        var o = new Worked { ahead = ValleyChemistry.Ahead.Read(rules, isle, stands: IslandWorld.Current.ValleyGround) };
        o.blank = new byte[o.ahead.W * o.ahead.H * ValleyCellLook.Channels];
        o.seconds = GameClock.WorkerSeconds - began;
        return o;
    }

    static string Rules => Path.Combine(Application.streamingAssetsPath, "Chemistry");

    static string Isle => Path.Combine(Application.streamingAssetsPath, "ValleyIsle");

    bool MadeAhead()
    {
        if (worked == null)
        {
            if (working == null)
            {
                string rules = Rules, isle = Isle;
                working = LowWork.Run(() => Work(rules, isle));
            }
            if (GameClock.Scripted) working.Wait();
            if (!working.IsCompleted) return false;
            worked = working.GetAwaiter().GetResult();
            working = null;
            laid = 0;
        }
        do
            if (Lay()) return true;
        while (GameClock.Scripted);
        return false;
    }

    bool Lay()
    {
        if (laid >= 3) return true;
        using var cost = Cost.Of("ValleyChemShown.Lay");
        switch (laid++)
        {
            case 0:
                if (cells != null) break;
                int w = worked.ahead.W, h = worked.ahead.H;
                cells = new Texture2D(w, h, TextureFormat.RGBA32, false, true) { name = "Valley cells", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave };
                cells.SetPixelData(worked.blank, 0);
                unsent = true;
                break;
            case 1:
                if (unsent) cells.Apply(false, true);
                else Graphics.CopyTexture(Blank(cells.width, cells.height), cells);
                unsent = false;
                break;
            default:
                fire ??= new ValleyFlames(transform);
                break;
        }
        return false;
    }

    bool unsent;

    public void Make()
    {
        using var cost = Cost.Of("ValleyChemShown.Make");
        working = null;
        worked = Work(Rules, Isle);
        laid = 0;
        while (!Lay()) { }
        Begun();
    }

    void Begun()
    {
        Valley = worked.ahead.MakeWhereItIsStepped();
        Look = new ValleyCellLook(Valley);
        rest = new ValleyRest(Valley, Look);
        MadeSeconds = worked.seconds;
        worked = null;
        Gather();
        int w = Valley.cells.W, h = Valley.cells.H;
        owed.Clear();
        owing.Clear();
        float m = Valley.CellMetres;
        var west = IslandPlan.ValleyCentre.x - w * m * 0.5f;
        var north = IslandPlan.ValleyCentre.y + h * m * 0.5f;
        GroundCells.Show(cells, west, north, w * m, h * m);
        fire ??= new ValleyFlames(transform);
        fire.Begin(Valley, Look);
        Steps = 0;
        due = 0f;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "VALLEY CHEM made: {0} x {1} cells, {2} chunks, read in {3:0.00} s on a worker; copy texture {4}", w, h, Valley.world.ChunkCoords.Count, MadeSeconds, SystemInfo.copyTextureSupport));
    }

    static Texture2D Blank(int w, int h)
    {
        var t = new Texture2D(w, h, TextureFormat.RGBA32, false, true) { hideFlags = HideFlags.DontSave };
        t.SetPixelData(new byte[w * h * ValleyCellLook.Channels], 0);
        t.Apply(false, true);
        Destroy(t, 1f);
        return t;
    }

    public void Step()
    {
        Finish();
        Gather();
        Valley.Step(places);
        Stepped();
        LookAll();
    }

    void Owe(IReadOnlyList<(int cx, int cy)> changed)
    {
        foreach (var c in changed)
            if (owing.Add(c)) owed.Enqueue(c);
    }

    void Send()
    {
        using var cost = Cost.Of("ValleyChemShown.Send");
        int sent = 0;
        while (owed.Count > 0 && sent < SentAFrame)
        {
            var c = owed.Dequeue();
            owing.Remove(c);
            var bytes = Look.BytesOf(c.cx, c.cy);
            if (bytes == null) continue;
            if (staging.Count <= sent) staging.Add(new Texture2D(ValleyCellLook.ChunkSide, ValleyCellLook.ChunkSide, TextureFormat.RGBA32, false, true) { name = "Valley cells' chunk", hideFlags = HideFlags.DontSave });
            var st = staging[sent++];
            st.SetPixelData(bytes, 0);
            st.Apply(false, false);
            Graphics.CopyTexture(st, 0, 0, 0, 0, ValleyCellLook.ChunkSide, ValleyCellLook.ChunkSide, cells, 0, 0, c.cx * ValleyCellLook.ChunkSide, c.cy * ValleyCellLook.ChunkSide);
        }
    }

    public int RunAhead(float seconds)
    {
        using var cost = Cost.Of("ValleyChemShown.RunAhead");
        if (Valley == null) return 0;
        int ticks = Mathf.RoundToInt(seconds * TicksASecond);
        Finish();
        Gather();
        for (int t = 0; t < ticks; t++)
        {
            Valley.Step(places);
            Stepped();
            if ((t + 1) % ValleyCellLook.AgeingEvery == 0) LookAll();
        }
        LookAll();
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "VALLEY CHEM run ahead {0:0} s: {1}", seconds, Said()));
        return ticks;
    }

    public void Deed(System.Action deed)
    {
        if (Valley == null) return;
        Finish();
        deed();
        Look.Ticked();
        LookAll();
    }

    bool Here(out (int x, int y) cell)
    {
        var me = Crews.Here;
        var at = me != null ? me.transform.position + Vector3.ProjectOnPlane(me.transform.forward, Vector3.up).normalized * HereAhead : (Camera.main != null ? Camera.main.transform.position : Vector3.zero);
        cell = Valley.CellOf(Flat(at));
        return cell.x >= 0 && cell.y >= 0 && cell.x < Valley.cells.W && cell.y < Valley.cells.H;
    }

    public void LightHere()
    {
        if (!Here(out var cell)) return;
        int lit = Valley.Light(cell.x, cell.y);
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "VALLEY CHEM lit here: cell ({0}, {1}), {2} cells alight", cell.x, cell.y, lit));
    }

    public Vector3 Ground(int x, int y) => Look.Ground(x, y);

    public Vector3 Drawn(int x, int y) => Look.Drawn(x, y);

    public void WetHere()
    {
        if (!Here(out var cell)) return;
        int wet = Valley.Wet(cell.x, cell.y, WetReach, WetPower);
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "VALLEY CHEM wet here: cell ({0}, {1}), {2} cells", cell.x, cell.y, wet));
    }
}
