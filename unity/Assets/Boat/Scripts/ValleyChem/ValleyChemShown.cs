using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

// The valley isle's chemistry in play, drawn (I26b, D41): made when a player first comes within WakeBeyond of the isle (its file and the game's rules read from StreamingAssets), then stepped TicksASecond times a second of the game clock with the players' places as its characters (and a measurer's Watched place), a tick a part at a time (the plan, a chunk woken, a slice) within StepBudgetMs a frame, or StepShare of the last frame's time when frames are slow (I26c), never more than StepMostMs (I32: the valley's worst frame inside its budget, at the cost of its pace when frames are slow) ( at most MostOwedTicks owed, the rest dropped), none while Held; a part starts only if the dearest of its kind's last Remembered (a slice's kind its stage) fits what is left of the budget, or nothing has run yet this frame (I32); only on the host or a lone player (a joiner makes, steps and draws nothing, and drops a world it made alone; sharing is I27); after each step the chunks that may have changed are marked and packed (ValleyCellLook) a chunk at a time in what the step left of the budget (at least LookLeastMs), and only the changed chunks sent, SentAFrame a frame, into a texture of the whole isle's cells that the ground and its grass read (GroundCells, ValleyCells.hlsl, with the isle's place); flames and smoke at the burning and smoking cells near the eye, a few at a time every EmitsEvery, standing on the isle file's heights (the cells carry none), and one light at the fire's middle (the flame's and smoke's looks from FireLooks). The Debug page lights a fire here, wets the ground here and douses every fire (MenuRows.Debug, alone only). One a scene, made as the scene loads, wherever the valley isle is handed in.
public class ValleyChemShown : MonoBehaviour
{
    public const float TicksASecond = 6f, EmitsEvery = 0.1f, FlamesWithin = 300f, WakeBeyond = 600f, HereAhead = 5f;
    public const double StepBudgetMs = 3.0, StepMostMs = 4.0, StepShare = 0.15, LongestFrameMs = 200.0, LookLeastMs = 0.5;
    public const int Remembered = 16, Stages = 11, MostOwedTicks = 2, FiveMinutes = 1800, FlamesAtOnce = 70, SmokesAtOnce = 5, SentAFrame = 24, WetReach = 5, WetPower = 6;

    public static ValleyChemShown Instance { get; private set; }

    public ValleyChemistry Valley { get; private set; }

    public ValleyCellLook Look { get; private set; }

    public Vector2? Watched { get; set; }

    public bool Held { get; set; }

    public int FlamesShown => (flames != null ? flames.particleCount : 0) + (blaze != null ? blaze.particleCount : 0);

    public Bounds FlamesSpan => blaze != null ? blaze.GetComponent<ParticleSystemRenderer>().bounds : default;

    public double MadeSeconds { get; private set; }

    public int Steps { get; private set; }

    public int Characters => places.Count;

    readonly List<Vector2> places = new();
    readonly Queue<(int cx, int cy)> owed = new();
    readonly HashSet<(int cx, int cy)> owing = new();
    readonly List<(int x, int y)> picked = new();
    readonly List<(int x, int y)> pickedNear = new();
    readonly List<Vector3> feet = new();
    readonly List<Texture2D> staging = new();
    Texture2D cells;
    ParticleSystem flames, blaze, smoke, columns;
    float nextColumn;
    Light glow;
    float due, nextEmit;
    double sliceFrom, lastSlices, budgetMs = StepBudgetMs, lookFrom, lookBudgetMs, lastPack;
    readonly double[,] took = new double[Kinds + 1, Remembered];
    readonly int[] tookAt = new int[Kinds + 1];
    int turn;
    bool saidJoiner;
    System.Func<bool> lookOver;

    static readonly string[] PartNames = { "ValleyChemShown.Plan", "ValleyChemShown.Wake", "ValleyChemShown.Wake", "ValleyChemShown.CatchUp", "ValleyChemShown.Begin", "ValleyChemShown.Slice" };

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

    bool AnyNear()
    {
        foreach (var p in places)
            if ((p - IslandPlan.ValleyCentre).magnitude < IslandPlan.ValleyReach + WakeBeyond) return true;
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
            if (!AnyNear()) return;
            Make();
        }
        if (!Held) Slices();
        Looks();
        Send();
        if (GameClock.Reached(nextEmit))
        {
            nextEmit = GameClock.Next(EmitsEvery);
            Emit();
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
        if (flames != null) flames.Clear();
        if (blaze != null) blaze.Clear();
        if (smoke != null) smoke.Clear();
        if (columns != null) columns.Clear();
        if (glow != null) glow.enabled = false;
        picked.Clear();
        feet.Clear();
        FrontLights(0);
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

    public void Make()
    {
        using var cost = Cost.Of("ValleyChemShown.Make");
        double began = GameClock.WorkerSeconds;
        Valley = ValleyChemistry.Read(Path.Combine(Application.streamingAssetsPath, "Chemistry"), Path.Combine(Application.streamingAssetsPath, "ValleyIsle"));
        Look = new ValleyCellLook(Valley);
        int w = Valley.cells.W, h = Valley.cells.H;
        if (cells == null)
        {
            cells = new Texture2D(w, h, TextureFormat.RGBA32, false, true) { name = "Valley cells", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave };
            cells.SetPixelData(new byte[w * h * ValleyCellLook.Channels], 0);
            cells.Apply(false, true);
        }
        else Graphics.CopyTexture(Blank(w, h), cells);
        owed.Clear();
        owing.Clear();
        float m = Valley.CellMetres;
        var west = IslandPlan.ValleyCentre.x - w * m * 0.5f;
        var north = IslandPlan.ValleyCentre.y + h * m * 0.5f;
        GroundCells.Show(cells, west, north, w * m, h * m);
        if (flames == null) Parts();
        flames.Clear();
        blaze.Clear();
        smoke.Clear();
        columns.Clear();
        MadeSeconds = GameClock.WorkerSeconds - began;
        Steps = 0;
        due = 0f;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "VALLEY CHEM made: {0} x {1} cells, {2} chunks, in {3:0.00} s; copy texture {4}", w, h, Valley.world.ChunkCoords.Count, MadeSeconds, SystemInfo.copyTextureSupport));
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

    public void WetHere()
    {
        if (!Here(out var cell)) return;
        int wet = Valley.Wet(cell.x, cell.y, WetReach, WetPower);
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "VALLEY CHEM wet here: cell ({0}, {1}), {2} cells", cell.x, cell.y, wet));
    }

    public Vector3 Ground(int x, int y)
    {
        var at = Valley.MetresOf(x, y);
        return new Vector3(at.x, Mathf.Max(0f, Valley.cells.ground.HeightOf(x, y)), at.y);
    }

    public Vector3 Drawn(int x, int y)
    {
        var at = ValleyCellLook.DrawnAt(Valley.MetresOf(x, y));
        var (cx, cy) = Valley.CellOf(at);
        cx = Mathf.Clamp(cx, 0, Valley.cells.W - 1);
        cy = Mathf.Clamp(cy, 0, Valley.cells.H - 1);
        return new Vector3(at.x, Mathf.Max(0f, Valley.cells.ground.HeightOf(cx, cy)), at.y);
    }

    void Parts()
    {
        flames = Particles("Valley flames", 1400, false);
        blaze = Particles("Valley blaze", BlazeMost, false);
        smoke = Particles("Valley smoke", 500, true);
        columns = Columns();
        var lightGo = new GameObject("Valley fire's light");
        lightGo.transform.SetParent(transform, false);
        glow = lightGo.AddComponent<Light>();
        glow.type = LightType.Point;
        glow.color = new Color(1f, 0.55f, 0.2f);
        glow.shadows = LightShadows.None;
        glow.enabled = false;
    }

    static bool Dressed(ParticleSystem ps, Shader shader)
    {
        var r = ps.GetComponent<ParticleSystemRenderer>();
        if (r.sharedMaterial != null || shader == null) return false;
        r.sharedMaterial = new Material(shader) { hideFlags = HideFlags.DontSave };
        return true;
    }

    ParticleSystem Particles(string name, int most, bool isSmoke)
    {
        var go = new GameObject(name);
        go.transform.SetParent(transform, false);
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ps.useAutoRandomSeed = false;
        ps.randomSeed = (uint)(name.Length * 7919 + 3);
        var main = ps.main;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = most;
        main.playOnAwake = false;
        var emission = ps.emission;
        emission.rateOverTime = 0f;
        var shape = ps.shape;
        shape.enabled = false;
        var fade = ps.colorOverLifetime;
        fade.enabled = true;
        var g = new Gradient();
        if (isSmoke)
            g.SetKeys(new[] { new GradientColorKey(new Color(0.62f, 0.6f, 0.58f), 0f), new GradientColorKey(new Color(0.88f, 0.87f, 0.85f), 0.3f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.9f, 0.08f), new GradientAlphaKey(0.7f, 0.35f), new GradientAlphaKey(0.3f, 0.75f), new GradientAlphaKey(0f, 1f) });
        else
            g.SetKeys(new[] { new GradientColorKey(new Color(1f, 0.92f, 0.62f), 0f), new GradientColorKey(new Color(1f, 0.55f, 0.15f), 0.3f), new GradientColorKey(new Color(0.75f, 0.18f, 0.05f), 0.75f), new GradientColorKey(new Color(0.3f, 0.06f, 0.02f), 1f) },
                FlameLife.Fades);
        fade.color = g;
        var grow = ps.sizeOverLifetime;
        grow.enabled = true;
        grow.size = isSmoke
            ? new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.6f), new Keyframe(0.3f, 1.6f), new Keyframe(1f, 3.4f)))
            : FlameLife.Size;
        var r = go.GetComponent<ParticleSystemRenderer>();
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        if (!isSmoke)
        {
            r.renderMode = ParticleSystemRenderMode.Stretch;
            r.velocityScale = 0.04f;
            r.lengthScale = 1.5f;
            r.maxParticleSize = FlameScreenMost;
            var noise = ps.noise;
            noise.enabled = true;
            noise.strength = 0.6f;
            noise.frequency = 1.2f;
            noise.scrollSpeed = 0.8f;
            noise.quality = ParticleSystemNoiseQuality.Low;
        }
        ps.Play();
        return ps;
    }

    public const int WallFlames = 4, FrontLightsHeld = 3;
    public const float FarFrom = 40f, FarDoubles = 140f, TongueShare = 0.32f, SmokeLean = 2.4f, SmokeFrom = 2.6f, FrontLightUp = 1.2f, FrontReach = 30f, FrontBrightEach = 11f, FrontBrightMost = 34f, FrontLightWide = 3f;
    static readonly Color SmokeColour = new(0.74f, 0.7f, 0.64f, 0.75f), FrontGlow = new(1f, 0.42f, 0.12f);
    static readonly int[] FrontSlots = { FireLights.Valley, 6, 7 };
    Vector4 farHeld;
    readonly Vector3[] spots = new Vector3[FrontLightsHeld];

    public static float FrontWidth(int near, int picked, float cell) => Mathf.Clamp(cell * (0.9f + 0.3f * Mathf.Sqrt(Mathf.Max(1f, near / (float)Mathf.Max(1, picked)))), 0.45f, 1.3f);

    public static float FarWider(Vector3 at, Vector3 eye) => 1f + Mathf.Max(0f, Vector3.Distance(at, eye) - FarFrom) / FarDoubles;

    static float Frac(float x) => x - Mathf.Floor(x);

    void FrontLights(int burning)
    {
        int held = 0;
        if (burning > 0 && feet.Count > 0)
        {
            var cam = Camera.main;
            var eye = cam != null ? cam.transform.position : feet[0];
            for (; held < FrontLightsHeld; held++)
            {
                Vector3 best = Vector3.zero;
                float bestScore = float.MinValue;
                foreach (var p in feet)
                {
                    float score = held == 0 ? -(p - eye).sqrMagnitude : float.MaxValue;
                    for (int s = 0; s < held; s++) score = Mathf.Min(score, (p - spots[s]).sqrMagnitude);
                    if (score > bestScore) { bestScore = score; best = p; }
                }
                if (held > 0 && bestScore < 36f) break;
                spots[held] = best;
            }
            float each = Mathf.Min(FrontBrightEach + burning * 0.04f, FrontBrightMost) / Mathf.Sqrt(held);
            for (int s = 0; s < held; s++) FireLights.Hold(FrontSlots[s], spots[s] + Vector3.up * FrontLightUp, FrontReach, FrontGlow, each, FrontLightWide);
            spotsHeld = held;
            var mid = Vector3.zero;
            for (int s = 0; s < held; s++) mid += spots[s];
            farHeld = new Vector4(mid.x / held, mid.y / held + 1f, mid.z / held, Mathf.Min(1f + burning * 0.002f, 4f));
            FireLooks.Far = farHeld;
        }
        else if (farHeld.w > 0f)
        {
            if (FireLooks.Far == farHeld) FireLooks.Far = Vector4.zero;
            farHeld = Vector4.zero;
        }
        if (held == 0) spotsHeld = 0;
        for (int s = held; s < FrontLightsHeld; s++) FireLights.Drop(FrontSlots[s]);
    }

    public const float ColumnsEvery = 1.3f, ColumnLean = 1.6f, ColumnLong = 3f;
    public const int ColumnsMost = 90;
    public const float FlameScreenMost = 0.04f, FlameCover = 0.35f;
    public const int FlamesQueue = 3010;
    static readonly Color ColumnColour = new(0.7f, 0.67f, 0.62f, 0.9f);
    int spotsHeld;

    ParticleSystem Columns()
    {
        var go = new GameObject("Valley smoke columns");
        go.transform.SetParent(transform, false);
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ps.useAutoRandomSeed = false;
        ps.randomSeed = 71;
        var main = ps.main;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = ColumnsMost;
        main.playOnAwake = false;
        var emission = ps.emission;
        emission.rateOverTime = 0f;
        var shape = ps.shape;
        shape.enabled = false;
        var fade = ps.colorOverLifetime;
        fade.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.2f), new GradientAlphaKey(0.8f, 0.6f), new GradientAlphaKey(0f, 1f) });
        fade.color = g;
        var grow = ps.sizeOverLifetime;
        grow.enabled = true;
        grow.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.6f), new Keyframe(1f, 1.6f)));
        var r = go.GetComponent<ParticleSystemRenderer>();
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.renderMode = ParticleSystemRenderMode.Stretch;
        r.velocityScale = 0f;
        r.lengthScale = ColumnLong;
        ps.Play();
        return ps;
    }

    void RaiseColumns(Vector3 drift)
    {
        if (spotsHeld == 0 || !GameClock.Reached(nextColumn)) return;
        nextColumn = GameClock.Next(ColumnsEvery);
        var ep = new ParticleSystem.EmitParams();
        for (int s = 0; s < spotsHeld; s++)
        {
            uint h = (uint)(turn * 2654435761u) ^ (uint)(s * 40503);
            float u = (h & 1023) / 1023f, v = ((h >> 10) & 1023) / 1023f;
            ep.position = spots[s] + new Vector3((u - 0.5f) * 6f, 3f, (v - 0.5f) * 6f);
            ep.velocity = Vector3.up * (0.9f + 0.4f * v) + drift * ColumnLean;
            ep.startSize = 9f + 5f * u;
            ep.startLifetime = 14f + 5f * v;
            ep.startColor = ColumnColour;
            columns.Emit(ep, 1);
        }
    }

    public const float FrontPivot = 0.44f, FrontScreenMost = 0.35f, BandWide = 1.6f, BandHigh = 1.5f, BandLife = 1.3f;
    public const float TongueHigh = 1.25f, TongueLeast = 0.6f, TongueMost = 1.4f, TongueThin = 0.8f, TongueLife = 1.3f, HeadTaller = 1.2f, LeanMost = 28f, TongueCard = 1.08f, TongueDepth = 1.4f, TongueDimmest = 0.6f;
    public const float WallNear = 30f, WallSpread = 3.2f;
    public const int TongueEvery = 2, BandEvery = 8, BlazeMost = 1600, LineSmokes = 3;
    public const float LineSmokeFrom = 1.6f, LineSmokeLean = 3.2f;

    void Tongue(ParticleSystem.EmitParams ep, int x, int y, Vector3 foot, int stride, Vector3 drift, Vector3 right, bool wall = false)
    {
        uint h = (uint)(x * 73856093) ^ (uint)(y * 19349663);
        int gate = wall ? 1 : Mathf.Max(1, TongueEvery / Mathf.Max(1, stride));
        var (dx, dy) = Look.Unburnt(x, y);
        var ahead = Drawn(x + dx, y + dy) - foot;
        ahead.y = 0f;
        float wind = drift.magnitude;
        float head = wind > 0.05f && ahead.sqrMagnitude > 1e-4f ? Mathf.Clamp01(Vector3.Dot(ahead.normalized, drift / wind)) * Mathf.Clamp01(wind / 1.5f) : 0f;
        float lean = Mathf.Clamp(-Vector3.Dot(drift, right) * 14f, -LeanMost, LeanMost);
        if ((h + (uint)turn) % (uint)gate == 0)
        {
            uint e = h ^ (uint)(turn * 2654435761u);
            float u = (e & 1023) / 1023f, v = ((e >> 10) & 1023) / 1023f, k = ((e >> 20) & 1023) / 1023f;
            float high = TongueHigh * Mathf.Lerp(TongueLeast, TongueMost, k) * (1f + HeadTaller * head);
            float wide = high * TongueThin * (0.8f + 0.4f * u);
            float back = ((e >> 5) & 1023) / 1023f;
            var side = new Vector3(-ahead.z, 0f, ahead.x).normalized;
            float spread = wall ? WallSpread : 0.9f;
            ep.position = foot + side * ((u - 0.5f) * spread) + ahead.normalized * ((v - 0.5f) * 0.5f) + Vector3.up * 0.02f - ahead.normalized * back * TongueDepth;
            ep.velocity = Vector3.up * 0.25f + drift * 0.5f;
            ep.startSize3D = new Vector3(wide, high * TongueCard, 1f);
            ep.rotation = lean * (0.7f + 0.6f * v);
            ep.startLifetime = TongueLife * (0.75f + 0.5f * v);
            ep.startColor = new Color(1f, 1f, 1f, Mathf.Lerp(TongueDimmest, 1f, k));
            blaze.Emit(ep, 1);
        }
        if ((h / 7u + (uint)turn) % (uint)Mathf.Max(1, BandEvery / Mathf.Max(1, stride)) == 0)
        {
            uint e = (h * 40503u) ^ (uint)(turn * 2246822519u);
            float u = (e & 1023) / 1023f, v = ((e >> 10) & 1023) / 1023f;
            float wide = BandWide * (0.8f + 0.4f * u);
            ep.position = foot + new Vector3((v - 0.5f) * 0.4f, 0.02f, (u - 0.5f) * 0.4f);
            ep.velocity = Vector3.up * 0.15f + drift * 0.3f;
            ep.startSize3D = new Vector3(wide, wide * BandHigh / BandWide * (0.8f + 0.4f * v) * (1f + 0.5f * head), 1f);
            ep.rotation = lean * 0.5f;
            ep.startLifetime = BandLife * (0.8f + 0.4f * v);
            ep.startColor = Color.white;
            flames.Emit(ep, 1);
        }
    }

    static Vector3 Drift
    {
        get
        {
            var w = Vector2.ClampMagnitude(WindOverLand.Now * 0.35f, 2.5f);
            return new Vector3(w.x, 0f, w.y);
        }
    }

    void Emit()
    {
        using var cost = Cost.Of("ValleyChemShown.Emit");
        if (Look == null || flames == null) return;
        if (Dressed(flames, FireLooks.Flame))
        {
            var fr = flames.GetComponent<ParticleSystemRenderer>();
            var fm = fr.sharedMaterial;
            fm.SetFloat("_Cover", FlameCover);
            fm.renderQueue = FlamesQueue;
            fr.sharedMaterial = FireOption.For(fm, "meadow");
            FireOption.Streams(fr);
            if (FireOption.Big)
            {
                var fmain = flames.main;
                fmain.startSize3D = true;
                fr.maxParticleSize = FrontScreenMost;
                fr.pivot = new Vector3(0f, FrontPivot, 0f);
            }
        }
        if (Dressed(blaze, FireLooks.Flame))
        {
            var br = blaze.GetComponent<ParticleSystemRenderer>();
            var bm = br.sharedMaterial;
            bm.SetFloat("_Cover", FlameCover);
            bm.renderQueue = FlamesQueue;
            br.sharedMaterial = FireOption.For(bm, "blaze");
            FireOption.Streams(br);
            var bmain = blaze.main;
            bmain.startSize3D = true;
            br.maxParticleSize = FrontScreenMost;
            br.pivot = new Vector3(0f, FrontPivot, 0f);
        }
        if (Dressed(smoke, FireLooks.Smoke))
        {
            var sm = smoke.GetComponent<ParticleSystemRenderer>().sharedMaterial;
            sm.SetFloat("_Sheet", 1f);
            sm.SetFloat("_LitLow", 1f);
        }
        if (Dressed(columns, FireLooks.Smoke))
        {
            var cm = columns.GetComponent<ParticleSystemRenderer>().sharedMaterial;
            cm.SetFloat("_Column", 1f);
            cm.SetFloat("_LitLow", 1f);
        }
        var cam = Camera.main;
        var eye = cam != null ? Flat(cam.transform.position) : places.Count > 0 ? places[0] : IslandPlan.ValleyCentre;
        var ep = new ParticleSystem.EmitParams();
        float m = Valley.CellMetres;
        int near = FireOption.Big ? Look.PickEdge(eye, FlamesWithin, FlamesAtOnce, turn, picked) : Look.PickBurning(eye, FlamesWithin, FlamesAtOnce, turn, picked);
        int stride = ValleyCellLook.Stride(near, FlamesAtOnce);
        var right = cam != null ? cam.transform.right : Vector3.right;
        float across = FrontWidth(near, picked.Count, m);
        var drift = Drift;
        GroundCells.Wind(WindOverLand.Now);
        var eye3 = cam != null ? cam.transform.position : new Vector3(eye.x, 0f, eye.y);
        feet.Clear();
        foreach (var (x, y) in picked)
        {
            uint hash = (uint)(x * 73856093) ^ (uint)(y * 19349663) ^ (uint)(turn * 40503);
            float u = (hash & 1023) / 1023f, v = ((hash >> 10) & 1023) / 1023f, k = ((hash >> 20) & 1023) / 1023f;
            var foot = Drawn(x, y);
            feet.Add(foot);
            float wide = across * FarWider(foot, eye3);
            if (FireOption.Big)
            {
                Tongue(ep, x, y, foot, stride, drift, right);
                continue;
            }
            for (int j = 0; j < WallFlames; j++)
            {
                float a = Frac(u + j * 0.618f), b = Frac(v + j * 0.382f);
                ep.position = foot + new Vector3((a - 0.5f) * wide, 0.05f, (b - 0.5f) * wide);
                ep.velocity = Vector3.up * (0.8f + 0.6f * Frac(k + j * 0.29f)) + drift * 0.25f;
                ep.startSize = wide * (0.75f + 0.35f * Frac(a + b));
                ep.startLifetime = 0.45f + 0.35f * b;
                ep.startColor = Color.white;
                flames.Emit(ep, 1);
            }
            if (k > TongueShare) continue;
            ep.position = foot + new Vector3((v - 0.5f) * m, 0.05f, (u - 0.5f) * m);
            ep.velocity = Vector3.up * (1.8f + 1f * u) + drift * 0.4f;
            ep.startSize = wide * (1.3f + 0.6f * v);
            ep.startLifetime = 0.5f + 0.3f * u;
            ep.startColor = Color.white;
            flames.Emit(ep, 1);
        }
        if (FireOption.Big)
        {
            int close = Look.PickEdge(eye, WallNear, FlamesAtOnce, turn, pickedNear);
            int closeStride = ValleyCellLook.Stride(close, FlamesAtOnce);
            foreach (var (x, y) in pickedNear) Tongue(ep, x, y, Drawn(x, y), closeStride, drift, right, true);
        }
        ep.ResetRotation();
        FrontLights(Look.BurningCount);
        RaiseColumns(drift);
        if (FireOption.Big && feet.Count > 0)
        {
            for (int k = 0; k < LineSmokes; k++)
            {
                uint hash = (uint)(turn * 2654435761u) ^ (uint)(k * 83492791);
                float u = (hash & 1023) / 1023f, v = ((hash >> 10) & 1023) / 1023f;
                var foot = feet[(int)(hash >> 20) % feet.Count];
                ep.position = foot + new Vector3((u - 0.5f) * 2f, LineSmokeFrom, (v - 0.5f) * 2f) + drift * 0.5f;
                ep.velocity = Vector3.up * (1.3f + 0.6f * v) + drift * LineSmokeLean;
                ep.startSize = 6f + 4f * u;
                ep.startLifetime = 8f + 3f * v;
                ep.startColor = SmokeColour;
                smoke.Emit(ep, 1);
            }
        }
        else
        {
            Look.PickSmoking(eye, FlamesWithin, SmokesAtOnce, turn, picked);
            foreach (var (x, y) in picked)
            {
                uint hash = (uint)(x * 83492791) ^ (uint)(y * 2654435761u) ^ (uint)(turn * 7919);
                float u = (hash & 1023) / 1023f, v = ((hash >> 10) & 1023) / 1023f;
                ep.position = Drawn(x, y) + new Vector3((u - 0.5f) * m, SmokeFrom, (v - 0.5f) * m) + drift * 0.8f;
                ep.velocity = Vector3.up * (1.0f + 0.6f * v) + drift * SmokeLean;
                ep.startSize = 3f + 2f * u;
                ep.startLifetime = 6f + 2f * v;
                ep.startColor = SmokeColour;
                smoke.Emit(ep, 1);
            }
        }
        turn++;
        int burning = Look.BurningCount;
        glow.enabled = burning > 0;
        if (burning > 0)
        {
            var mid = Look.Middle();
            var (cx, cy) = Valley.CellOf(mid);
            glow.transform.position = Ground(Mathf.Clamp(cx, 0, Valley.cells.W - 1), Mathf.Clamp(cy, 0, Valley.cells.H - 1)) + Vector3.up * 3f;
            glow.intensity = Mathf.Min(1.2f + burning * 0.004f, 4f);
            glow.range = Mathf.Min(14f + burning * 0.05f, 60f);
        }
    }
}
