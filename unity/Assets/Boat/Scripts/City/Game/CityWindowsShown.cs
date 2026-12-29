using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// A great city's lit windows in play (F53; the user, 2026-11-30: "Lamps and lit windows"): once its doors and rooms are made (CityIndoorsShown), every window part of its buildings (KitRecipe.windows) is one mesh of panes (Boat/City Windows, faded out from PanesFadeFrom to PanesGoneBy) and every building with one a point of light at its front window (Boat/Far Lights, fading in over the same distances), so a house's light reads from the street and from the sea alike; each building's light is its people's (CityWindows.Near: who is in, by its first doorway's state and its hearth, CityRoomsLit.Burning; a building with no doorway the far rule, CityWindows.Far), read again every StepEvery of the game clock, a share of the buildings a frame (InTurns; all at once the first time, in a scripted run and when the hour has jumped), and the colours sent only when one changed, once a round; the hours and the colour are its city's night's (C111: CityScene.Night, its people's day's hours in its night look's window colour, the wisps lit in its wisp colour). -no-windows leaves the layer out, near and on the skyline (before and after). A house's glows (F55; the user, 2026-12-01: "Add side light", "Smoke-hole glow"; KitRecipe.glows) are drawn in the same mesh: a lit rib house's light through its kelp sides at CityWindows.SidesBright of its windows' at their foot, fading up them to SideTopShare of that (SideWeight), a kelp hut's at its smoke hole at HoleBright, by CityWindows.Glow (fainter while all sleep), and from each hut someone is awake in within WispsWithin a lit wisp of smoke rises from its smoke hole (one particle system for the city, the smoke's shader unlit, _Glow); CityLamps.NightShown off (-no-night-lights) leaves the glows and wisps out.
public class CityWindowsShown : MonoBehaviour
{
    public const string OffFlag = "-no-windows";
    public const float StepEvery = 0.5f, PanesFadeFrom = CityLamps.FadesFrom, PanesGoneBy = CityLamps.GoneBy, WispsWithin = 150f, WispEvery = 0.45f, WispLife = 7f, WispRise = 0.45f, WispSize = 0.35f, WispGrows = 5f, WispLean = 0.5f, WispOver = 0.15f, SideTopShare = 0.1f;
    public const int WispsMost = 600;
    public static readonly Color WispDark = new(0.07f, 0.065f, 0.06f);

    static readonly int GlowId = Shader.PropertyToID("_Glow"), LitId = Shader.PropertyToID("_Lit"), NearFromId = Shader.PropertyToID("_NearFrom"), NearToId = Shader.PropertyToID("_NearTo"), LeadedId = Shader.PropertyToID("_Leaded"), FadeId = Shader.PropertyToID("_Fade");

    public static bool Off => CommandLine.Has(OffFlag);

    public static CityWindowsShown Instance { get; private set; }

    sealed class Lit
    {
        public int seed, doorway = -1, paneFrom, paneTo, sideFrom, sideTo, holeFrom, holeTo, point = -1;
        public float now = -1f, glow = -1f, wispDue;
        public bool windows, smokes, smoking, always;
        public Vector3 hole;
    }

    bool lanterned;
    readonly List<Lit> lit = new();
    CityIndoorsShown indoors;
    CityNight night = CityNights.Unlit;
    Mesh panes, points;
    Material paneMaterial, pointMaterial, wispMaterial;
    Color[] paneColours, pointColours;
    readonly List<float> sideWeights = new();
    readonly List<Color> paneWeights = new();
    float nextStep;
    int sidesAt;
    ParticleSystem wisps;
    Vector2 lee;

    public int Buildings => lit.Count;
    public int Panes { get; private set; }
    public int LitNow { get; private set; }
    public int GlowingNow { get; private set; }
    public int SmokingNow { get; private set; }
    public string Said { get; private set; } = "not made";

    public static void Begin(CityIndoorsShown indoors, CityScene city)
    {
        if (Off || indoors == null || indoors.Indoors == null || city == null || city.windows == null) return;
        var go = new GameObject("Lit windows");
        go.transform.SetParent(city.transform, false);
        go.transform.position = new Vector3(city.Centre.x, 0f, city.Centre.y);
        var w = go.AddComponent<CityWindowsShown>();
        w.indoors = indoors;
        (w.night, w.lanterned) = (city.Night, city.Plan is { above: not null });
        w.Make(city);
    }

    void Awake() => Instance = this;

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
        if (paneMaterial != null) Destroy(paneMaterial);
        if (pointMaterial != null) Destroy(pointMaterial);
        if (wispMaterial != null) Destroy(wispMaterial);
        if (panes != null) Destroy(panes);
        if (points != null) Destroy(points);
    }

    sealed class Shapes
    {
        public readonly KitMesh mesh = new() { plainBones = true };
        public readonly KitMesh.Skin pane, sides, holes;
        public readonly List<Vector3> at = new();
        public readonly List<Vector2> corners = new();
        public readonly List<int> tris = new();

        public Shapes()
        {
            pane = mesh.Of(CityLooks.Window);
            sides = mesh.Of(CityLooks.Glow);
            holes = mesh.Of(CityLooks.SmokeHole);
        }
    }

    void Make(CityScene city)
    {
        var made = indoors.Indoors;
        var on = new Shapes();
        var firstDoorway = new Dictionary<int, int>();
        foreach (var d in made.doorways)
            if (!firstDoorway.ContainsKey(d.kit)) firstDoorway[d.kit] = d.index;
        for (int k = 0; k < made.kits.Count; k++) Building(on, made.kits[k], firstDoorway.TryGetValue(k, out int doorway) ? doorway : -1);
        if (city.Squares != null)
            foreach (var q in city.Squares.squares)
                foreach (var p in q.placed) Building(on, new CityIndoors.Kit(p.piece.recipe, p.corner, p.turn, false, null), -1);
        if (lanterned)
            foreach (var (recipe, corner, turn) in city.Furniture.burning) Building(on, new CityIndoors.Kit(recipe, corner, turn, false, null), -1);
        Panes = on.pane.Triangles / 12;
        sidesAt = on.pane.vertices.Count;
        int holesAt = sidesAt + on.sides.vertices.Count;
        foreach (var l in lit)
        {
            l.sideFrom += sidesAt;
            l.sideTo += sidesAt;
            l.holeFrom += holesAt;
            l.holeTo += holesAt;
        }
        MakeMeshes(on, holesAt);
        paneMaterial = new Material(city.windows) { name = "City windows", hideFlags = HideFlags.DontSave };
        paneMaterial.SetVector(FadeId, new Vector4(PanesFadeFrom, PanesGoneBy, 0f, 0f));
        paneMaterial.SetFloat(LeadedId, city.Plan != null && KitBuildings.City(city.Plan.theme.kit) is { leaded: true } ? 1f : 0f);
        Drawn("Panes", panes, paneMaterial);
        if (city.farLights != null)
        {
            pointMaterial = new Material(city.farLights) { name = "City windows, far", hideFlags = HideFlags.DontSave };
            pointMaterial.SetFloat(LitId, 1f);
            pointMaterial.SetFloat(NearFromId, PanesFadeFrom);
            pointMaterial.SetFloat(NearToId, PanesGoneBy);
            Drawn("Points", points, pointMaterial);
        }
        lee = city.Plan != null && city.Plan.wind.sqrMagnitude > 1e-6f ? -city.Plan.wind.normalized * WispLean : Vector2.zero;
        int huts = lit.FindAll(x => x.smokes).Count;
        if (huts > 0 && city.smoke != null) Wisps(city.smoke);
        Said = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0} buildings with window parts or glows, {1} panes, {2} triangles ({4} of them glows), {3} with a doorway's people, {5} smoke holes", lit.Count, Panes, (on.pane.Triangles + on.sides.Triangles + on.holes.Triangles) + on.tris.Count / 3, lit.FindAll(x => x.doorway >= 0).Count, (on.sides.triangles.Count + on.holes.triangles.Count) / 3, huts);
        Debug.Log("CITY WINDOWS " + Said);
    }

    void Lanterns(Shapes on, Lit l, CityIndoors.Kit kit, float mirror)
    {
        foreach (var (pane, weight) in CityLanterns.Burning(kit.recipe, night.look))
        {
            on.mesh.Add(pane, kit.corner, kit.turn, mirror);
            while (paneWeights.Count < on.pane.vertices.Count) paneWeights.Add(weight);
            l.always = CityLanterns.AlwaysLit(kit.recipe);
        }
    }

    void Building(Shapes on, CityIndoors.Kit kit, int doorway)
    {
        if (kit.recipe.windows.Count == 0 && kit.recipe.glows.Count == 0) return;
        var l = new Lit { paneFrom = on.pane.vertices.Count, sideFrom = on.sides.vertices.Count, holeFrom = on.holes.vertices.Count, seed = CityWindows.SeedOf(new Vector2(kit.corner.x, kit.corner.z)), windows = kit.recipe.windows.Count > 0, doorway = doorway };
        float mirror = kit.mirrored ? kit.recipe.frontage : float.NaN;
        var front = l.windows ? kit.recipe.windows[0] : kit.recipe.glows[0];
        foreach (var w in kit.recipe.windows)
        {
            int first = on.pane.vertices.Count;
            on.mesh.Add(w, kit.corner, kit.turn, mirror);
            Lamplit(on.pane.vertices, first, l.seed, first == l.paneFrom);
            if (w.at.z < front.at.z) front = w;
        }
        foreach (var g in kit.recipe.glows)
        {
            on.mesh.Add(g, kit.corner, kit.turn, mirror);
            if (g.look != CityLooks.SmokeHole) continue;
            var top = g.at + Vector3.up * (g.size.y * 0.5f + WispOver);
            if (kit.mirrored) top.x = kit.recipe.frontage - top.x;
            l.hole = kit.corner + kit.turn * top;
            l.smokes = true;
            if (!l.windows) front = g;
        }
        if (lanterned) Lanterns(on, l, kit, mirror);
        l.paneTo = on.pane.vertices.Count;
        l.sideTo = on.sides.vertices.Count;
        var glow = KitBuildings.Own(kit.recipe.city, c => c.glow);
        for (int i = l.sideFrom; i < l.sideTo; i++) sideWeights.Add(SideWeight(on.sides.vertices[i].y - kit.corner.y, glow));
        l.holeTo = on.holes.vertices.Count;
        var local = l.windows ? front.at - Vector3.forward * (front.size.z * 0.5f + CityWindows.PointOut) : front.at;
        if (kit.mirrored) local.x = kit.recipe.frontage - local.x;
        l.point = on.at.Count;
        Point(on, kit.corner + kit.turn * local);
        lit.Add(l);
    }

    void Lamplit(List<Vector3> vertices, int first, int seed, bool front)
    {
        float low = float.MaxValue, high = float.MinValue;
        for (int i = first; i < vertices.Count; i++) (low, high) = (Mathf.Min(low, vertices[i].y), Mathf.Max(high, vertices[i].y));
        for (int i = first; i < vertices.Count; i++) paneWeights.Add(CityWindows.Pane(seed, first, front, Mathf.InverseLerp(low, high, vertices[i].y)));
    }

    static void Point(Shapes on, Vector3 middle)
    {
        int first = on.at.Count;
        foreach (var c in new[] { new Vector2(-1f, -1f), new Vector2(1f, -1f), new Vector2(1f, 1f), new Vector2(-1f, 1f) })
        {
            on.at.Add(middle);
            on.corners.Add(c);
        }
        on.tris.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
    }

    void MakeMeshes(Shapes on, int holesAt)
    {
        var vertices = new List<Vector3>(on.pane.vertices);
        vertices.AddRange(on.sides.vertices);
        vertices.AddRange(on.holes.vertices);
        var normals = new List<Vector3>(on.pane.normals);
        normals.AddRange(on.sides.normals);
        normals.AddRange(on.holes.normals);
        var triangles = new List<int>(on.pane.triangles);
        foreach (int t in on.sides.triangles) triangles.Add(t + sidesAt);
        foreach (int t in on.holes.triangles) triangles.Add(t + holesAt);
        paneColours = new Color[vertices.Count];
        pointColours = new Color[on.at.Count];
        panes = new Mesh { name = "City windows, panes", hideFlags = HideFlags.DontSave, indexFormat = vertices.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
        panes.SetVertices(vertices);
        panes.SetNormals(normals);
        panes.SetColors(paneColours);
        panes.SetTriangles(triangles, 0);
        points = new Mesh { name = "City windows, points", hideFlags = HideFlags.DontSave };
        points.SetVertices(on.at);
        points.SetColors(pointColours);
        points.SetUVs(0, on.corners);
        MeshCopies.Rewritten(panes);
        MeshCopies.Rewritten(points);
        points.SetTriangles(on.tris, 0);
    }

    void Wisps(Shader smoke)
    {
        var go = new GameObject("Smoke-hole wisps");
        go.transform.SetParent(transform, false);
        wisps = go.AddComponent<ParticleSystem>();
        wisps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        wisps.useAutoRandomSeed = false;
        wisps.randomSeed = 5311;
        var main = wisps.main;
        main.startLifetime = WispLife;
        main.startSpeed = 0f;
        main.startSize = WispSize;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = WispsMost;
        main.playOnAwake = false;
        var emission = wisps.emission;
        emission.enabled = false;
        var shape = wisps.shape;
        shape.enabled = false;
        var grow = wisps.sizeOverLifetime;
        grow.enabled = true;
        grow.size = new ParticleSystem.MinMaxCurve(WispGrows, new AnimationCurve(new Keyframe(0f, 1f / WispGrows), new Keyframe(0.3f, 0.45f), new Keyframe(1f, 1f)));
        var fade = wisps.colorOverLifetime;
        fade.enabled = true;
        var g = new Gradient();
        var wispLit = night.look.wisp;
        g.SetKeys(new[] { new GradientColorKey(wispLit, 0f), new GradientColorKey(wispLit * 0.45f, 0.12f), new GradientColorKey(WispDark, 0.4f), new GradientColorKey(WispDark, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.5f, 0.04f), new GradientAlphaKey(0.3f, 0.3f), new GradientAlphaKey(0f, 1f) });
        fade.color = g;
        var r = go.GetComponent<ParticleSystemRenderer>();
        wispMaterial = new Material(smoke) { name = "Smoke-hole wisps", hideFlags = HideFlags.DontSave };
        wispMaterial.SetFloat(GlowId, 1f);
        r.sharedMaterial = wispMaterial;
        r.shadowCastingMode = ShadowCastingMode.Off;
        r.receiveShadows = false;
        r.sortMode = ParticleSystemSortMode.Distance;
        wisps.Play();
    }

    void Wisp(Vector3 eye, float dt)
    {
        if (wisps == null) return;
        int smoking = 0;
        foreach (var l in lit)
        {
            if (!l.smoking || (l.hole - eye).sqrMagnitude > WispsWithin * WispsWithin) continue;
            smoking++;
            l.wispDue -= dt;
            if (l.wispDue > 0f) continue;
            l.wispDue += WispEvery;
            if (l.wispDue < 0f) l.wispDue = WispEvery;
            wisps.Emit(new ParticleSystem.EmitParams
            {
                position = transform.TransformPoint(l.hole),
                velocity = new Vector3(lee.x, WispRise, lee.y),
                startLifetime = WispLife,
                startSize = WispSize,
                rotation = 0f,
                applyShapeToPosition = false,
            }, 1);
        }
        SmokingNow = smoking;
    }

    void Drawn(string name, Mesh mesh, Material material)
    {
        var go = new GameObject(name);
        go.transform.SetParent(transform, false);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var r = go.AddComponent<MeshRenderer>();
        r.sharedMaterial = material;
        r.shadowCastingMode = ShadowCastingMode.Off;
        r.receiveShadows = false;
        r.lightProbeUsage = LightProbeUsage.Off;
        r.reflectionProbeUsage = ReflectionProbeUsage.Off;
    }

    static WindowIn WhoIs((float fire, float lamp) burning) =>
        burning.lamp >= CityRoomsLit.LampNight || burning.fire >= CityRoomsLit.FireEvening ? WindowIn.Awake
        : burning.lamp > 0f || burning.fire >= CityRoomsLit.FireAsleep ? WindowIn.Asleep
        : WindowIn.Nobody;

    void Update()
    {
        using var cost = Cost.Of("CityWindowsShown.Update");
        if (panes == null) return;
        var cam = Camera.main;
        if (cam != null) Wisp(transform.InverseTransformPoint(cam.transform.position), GameClock.Step);
        var made = indoors != null ? indoors.Indoors : null;
        if (made == null) return;
        if (!turns.Going)
        {
            if (!GameClock.Reached(nextStep)) return;
            nextStep = GameClock.Next(StepEvery);
            turns.Begin();
            float was = hour;
            hour = CityFaces.Hour;
            whole = GameClock.Scripted || !Application.isPlaying || float.IsNaN(was) || Mathf.Abs(Mathf.DeltaAngle(was * 15f, hour * 15f)) > HourJumps * 15f;
            day = (CityFaces.People as CityPeopleFace)?.DayNow ?? 0;
            (changed, on, glowing) = (false, 0, 0);
        }
        var (from, to) = turns.Share(lit.Count, GameClock.Step, whole ? 0f : StepEvery);
        Ask(made, from, to);
        if (turns.Going) return;
        LitNow = on;
        GlowingNow = glowing;
        if (!changed) return;
        panes.SetColors(paneColours);
        points.SetColors(pointColours);
    }

    public const float HourJumps = 0.1f;

    readonly InTurns turns = new();
    float hour = float.NaN;
    int day, on, glowing;
    bool whole, changed;

    void Ask(CityIndoors made, int from, int to)
    {
        bool shown = CityLamps.NightShown;
        for (int k = from; k < to; k++)
        {
            var l = lit[k];
            float now, glow;
            l.smoking = false;
            if (l.always) now = glow = night.LitBy(hour, PostFlame.ComesOnOver);
            else if (l.doorway < 0) now = glow = CityWindows.Far(night, l.seed, hour);
            else
            {
                var d = made.doorways[l.doorway];
                var who = WhoIs(CityRoomsLit.Burning(night, made.Under(d, day, hour), true, hour, made.EmptyInn(d, day, hour)));
                now = CityWindows.Near(night, l.seed, hour, who);
                glow = CityWindows.Glow(night, l.seed, hour, who);
                l.smoking = shown && l.smokes && CityWindows.Smokes(night, l.seed, hour, who);
            }
            if (!shown) glow = 0f;
            if (now > 0f) on++;
            if (glow > 0f && l.sideTo + l.holeTo - l.sideFrom - l.holeFrom > 0) glowing++;
            if (Mathf.Approximately(now, l.now) && Mathf.Approximately(glow, l.glow)) continue;
            l.now = now;
            l.glow = glow;
            changed = true;
            PaintPanes(l, now);
            PaintSides(l, glow * CityWindows.SidesBright);
            Paint(paneColours, l.holeFrom, l.holeTo, glow * CityWindows.HoleBright);
            Paint(pointColours, l.point, l.point + 4, l.windows ? now : glow * CityWindows.HoleBright);
        }
    }

    public static float SideWeight(float high, KitGlow glow) => glow == null ? 0f : Mathf.Lerp(1f, SideTopShare, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(glow.low, glow.top, high)));

    void PaintSides(Lit l, float bright)
    {
        for (int i = l.sideFrom; i < l.sideTo; i++)
        {
            var c = night.look.window * (bright * sideWeights[i - sidesAt]);
            c.a = 1f;
            paneColours[i] = c;
        }
    }

    void PaintPanes(Lit l, float bright)
    {
        for (int i = l.paneFrom; i < l.paneTo; i++)
        {
            var c = night.look.window * paneWeights[i] * bright;
            c.a = 1f;
            paneColours[i] = c;
        }
    }

    void Paint(Color[] colours, int from, int to, float bright)
    {
        var c = night.look.window * bright;
        c.a = 1f;
        for (int i = from; i < to; i++) colours[i] = c;
    }
}
