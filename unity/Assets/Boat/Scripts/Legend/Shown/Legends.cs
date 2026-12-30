using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// The creatures of legend in play (#1633, #1635), behind -legends: for each island raised that holds one, what LegendIsle works out on a worker is shown on the world's clock, the same on every machine with nothing sent. The great bird: its shadow handed to our shaders and laid on the sun's cookie for what the pipeline lights itself, its island's birds hushed, the air rushing with it, its white streak. The unicorn's tracks: their marks drawn as footprints are, the grass trodden and lit round the view. Neither creature is anywhere.
public sealed class Legends : MonoBehaviour
{
    public Shader marks;
    [Tooltip("How bright the newest hoofprint is by night, against a moonlit ground's own light.")]
    public float hoofLight = 0.8f;

    sealed class Here
    {
        public IslandPlan plan;
        public RaisedIsland raised;
        public Task<LegendIsle> making;
        public Task asking;
        public volatile RocPassing passing;
        public volatile HoofTrack track;
        public Task<PrintQuads> laying;
        public HoofTrack laid;
        public Mesh trackMesh, streakMesh;
        public float shift;
        public bool askedEver, told;
        public double askAgain;
    }

    const double AskEvery = 5.0;
    const int NightsTold = 9;

    static readonly int NowId = Shader.PropertyToID("_MarkNow"), FadesId = Shader.PropertyToID("_MarkFades"), NightId = Shader.PropertyToID("_MarkNight"), EyeSpanId = Shader.PropertyToID("_MarkEyeSpan");

    readonly Dictionary<RaisedIsland, Here> here = new();
    readonly List<RaisedIsland> gone = new();
    readonly TreadSquare tread = new();
    readonly RocCookieAhead picture = new(work => LowWork.First(work));
    Material material;
    MaterialPropertyBlock block;
    Texture2D cookie, treadShown;
    RocPassing pictured;
    Light shaded;
    double was;
    float treadAgain;
    int readying = LooksCompiled.ReadyFrames;

    public static bool On { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
    static void Begin()
    {
        On = LegendSwitch.On(CommandLine.Given, MadeIslandsSwitch.On(CommandLine.Given, Settings.MadeIslandsKept), IslandPlantsSwitch.On);
        MadeIslands.Planted = On ? LegendIsle.KeepTheLedge : null;
        Hushes.Answer = null;
        Colony.Crowds = On ? Crowd : null;
        crowded = null;
        Unshaded();
        TreadShown.Untrodden();
    }

    static HashSet<int> crowded;
    static MadeIslands crowdedFrom;

    static int Crowd(IslandPlan island)
    {
        if (IslandPlan.Source is not MadeIslands source || Islands.Instance == null) return 1;
        if (crowded == null || crowdedFrom != source)
        {
            crowded = LegendIsle.BirdMountains(source.PlacedIn(Islands.Instance.seed));
            crowdedFrom = source;
        }
        return crowded.Contains(island.seed) ? LegendSettings.Default.birdsCrowd : 1;
    }

    void OnEnable()
    {
        if (!On || marks == null) return;
        material = new Material(marks) { hideFlags = HideFlags.DontSave };
        block = new MaterialPropertyBlock();
        Hushes.Answer = Hushed;
        GreatShadowShown.Outline();
        cookie = new Texture2D(RocCookie.Size, RocCookie.Size, TextureFormat.R8, false, true) { name = "Great shadow on the sun", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave };
        treadShown = new Texture2D(TreadSquare.Size, TreadSquare.Size, TextureFormat.RG16, false, true) { name = "Tracks trodden", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave };
        was = GameClock.World;
    }

    void OnDisable()
    {
        if (material == null) return;
        Hushes.Answer = null;
        Unshaded();
        TreadShown.Untrodden();
        TheSunBare();
        LooksCompiled.Legend(false);
        foreach (var h in here.Values) Drop(h);
        here.Clear();
        Destroy(material);
        Destroy(cookie);
        Destroy(treadShown);
        material = null;
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("Legends.LateUpdate");
        var isles = Islands.Instance;
        var cam = Camera.main;
        if (material == null || isles == null || cam == null || IslandPlan.Source is not MadeIslands source) return;
        double now = GameClock.World;
        var eye = cam.transform.position;
        Raised(isles, source);
        Here shadowed = null, trodden = null;
        foreach (var h in here.Values)
        {
            if (!Ready(h, now)) continue;
            Streak(h);
            if (h.passing != null && now > h.passing.begins && now < h.passing.ends) shadowed = h;
            else if (shadowed == null && RocCookieAhead.Due(h.passing, now)) Picture(h, now);
            if (h.track != null && now >= h.track.begins && now < h.track.ends) trodden = h;
            Heard(h, now, eye);
        }
        if (shadowed != null) Shadow(shadowed, now);
        else
        {
            Unshaded();
            TheSunBare();
        }
        LooksCompiled.Legend(shadowed != null || trodden != null || readying-- > 0);
        if (trodden != null) Tracks(trodden, now, cam);
        else TreadShown.Untrodden();
        was = now;
    }

    void Raised(Islands isles, MadeIslands source)
    {
        gone.Clear();
        foreach (var r in here.Keys) gone.Add(r);
        foreach (var r in isles.Raised)
        {
            if (gone.Remove(r) || r.root == null || r.raising != null || HomesLand.Under(r.plan.made) is not { } ground) continue;
            var h = here[r] = new Here { plan = r.plan, raised = r, shift = SkyInScene.Handed.HourShift };
            Make(h, source, isles.seed, ground.shape);
        }
        foreach (var r in gone)
        {
            Drop(here[r]);
            here.Remove(r);
        }
    }

    static void Make(Here h, MadeIslands source, int seed, IslandShape shape)
    {
        var pace = Pace.Settings;
        float shift = h.shift;
        string biome = shape.recipe.biome.id;
        if (biome != "birdmount" && biome != "glowmoss") return;
        h.making = Task.Run(() =>
        {
            var placed = source.PlacedIn(seed);
            var p = placed.Find(q => World.Distance(q.centre, h.plan.centre) < 2f);
            return p != null && LegendIsle.Holds(placed, q => source.GrantOf(seed, q), p, LegendSettings.Default) ? LegendIsle.Of(seed, p, shape, source.SitesOf(seed, p.key), h.raised, pace, shift, LegendSettings.Default) : null;
        });
    }

    bool Ready(Here h, double now)
    {
        if (h.making == null || !h.making.IsCompleted) return false;
        if (h.making.IsFaulted)
        {
            Debug.LogException(h.making.Exception);
            h.making = null;
            return false;
        }
        var isle = h.making.Result;
        if (isle == null) return false;
        float shift = SkyInScene.Handed.HourShift;
        if (Mathf.Abs(Mathf.DeltaAngle(shift * 15f, h.shift * 15f)) > 0.01f && IslandPlan.Source is MadeIslands source)
        {
            h.shift = shift;
            h.passing = null;
            h.track = null;
            h.askedEver = false;
            Make(h, source, Islands.Instance.seed, ((MadeGround)h.plan.made).shape);
            return false;
        }
        if ((h.asking == null || h.asking.IsCompleted) && (!h.askedEver || now >= h.askAgain || now < h.askAgain - AskEvery * 2.0))
        {
            h.askedEver = true;
            h.askAgain = now + AskEvery;
            bool tells = !h.told && isle.unicorn != null;
            h.told |= tells;
            h.asking = Task.Run(() =>
            {
                h.passing = isle.roc?.Held(now);
                h.track = isle.unicorn?.On(isle.unicorn.NightOf(now + AskEvery));
                if (tells) LowWork.Run(() => Told(isle, isle.unicorn.NightOf(now)));
            });
        }
        return true;
    }

    static void Told(LegendIsle isle, long from)
    {
        int nights = 0;
        for (int k = 0; k < NightsTold; k++)
            if (isle.unicorn.On(from + k) != null) nights++;
        Debug.Log($"UNICORN: island {isle.unicorn.key}, its ground goes round {isle.solids.Count} solids, tracks on {nights} of the next {NightsTold} nights");
    }

    static void Drop(Here h)
    {
        if (h.trackMesh != null) Destroy(h.trackMesh);
        if (h.streakMesh != null) Destroy(h.streakMesh);
    }

    ColonyHush? Hushed(IslandPlan island, double now)
    {
        foreach (var h in here.Values)
        {
            var p = h.passing;
            if (p == null || now < p.silent || now > p.rises + 600.0 || (h.plan.centre - island.centre).sqrMagnitude > 4f) continue;
            return new ColonyHush { silent = p.silent, flat = p.flat, rises = p.rises };
        }
        return null;
    }

    void Shadow(Here h, double now)
    {
        var p = h.passing;
        var atSea = p.CentreAtSea(now);
        float strength = p.Strength(now);
        GreatShadowShown.Lies(p.Numbers(now, h.plan.centre));
        var drawn = LegendIsle.Drawn(h.raised);
        var onGround = OnGround(h, now, drawn);
        TreadShown.Rushes(h.plan.centre + onGround, strength, p.way, new Vector3(p.rushWide, p.rushAhead, p.rushBehind));
        var light = RenderSettings.sun;
        if (light == null) return;
        if (shaded != light)
        {
            TheSunBare();
            if (light.cookie != null) return;
            shaded = light;
        }
        var t = light.transform;
        if (picture.Look(p, now, SeenAt(p, drawn, onGround), t.right, t.up, GameClock.Scripted))
        {
            cookie.SetPixelData(picture.Cells, 0);
            cookie.Apply(false, false);
            pictured = p;
        }
        if (pictured != p)
        {
            light.cookie = null;
            return;
        }
        var data = light.GetUniversalAdditionalLightData();
        data.lightCookieSize = Vector2.one * RocCookie.Width(p);
        data.lightCookieOffset = RocCookie.Offset(new Vector3(h.plan.centre.x + atSea.x, 0f, h.plan.centre.y + atSea.y), t.position, t.right, t.up);
        light.cookie = cookie;
    }

    static Vector2 OnGround(Here h, double now, System.Func<Vector2, float> drawn) => h.passing.CentreOnGround(now, at => Mathf.Abs(at.x) < h.plan.half && Mathf.Abs(at.y) < h.plan.half ? drawn(at) : 0f);

    static float SeenAt(RocPassing p, System.Func<Vector2, float> drawn, Vector2 onGround) => Mathf.Clamp(drawn(onGround), 0f, p.birdHigh * 0.5f);

    void Picture(Here h, double now)
    {
        var light = RenderSettings.sun;
        if (light == null) return;
        var p = h.passing;
        var drawn = LegendIsle.Drawn(h.raised);
        double begins = System.Math.Max(now, p.begins);
        if (!picture.Look(p, begins, SeenAt(p, drawn, OnGround(h, begins, drawn)), light.transform.right, light.transform.up, GameClock.Scripted)) return;
        cookie.SetPixelData(picture.Cells, 0);
        cookie.Apply(false, false);
        pictured = p;
    }

    static void Unshaded()
    {
        GreatShadowShown.Lies(default);
        TreadShown.Still();
    }

    void TheSunBare()
    {
        if (shaded != null && shaded.cookie == cookie) shaded.cookie = null;
        shaded = null;
    }

    void Streak(Here h)
    {
        var signs = h.making.Result.signs;
        if (signs == null) return;
        if (h.streakMesh == null) h.streakMesh = MeshOf(GroundMarks.Of(signs, LegendIsle.Drawn(h.raised)), "Great streak");
        Drawn(h, h.streakMesh, 0f, 1f, 1f);
    }

    void Tracks(Here h, double now, Camera cam)
    {
        var track = h.track;
        var unicorn = h.making.Result.unicorn;
        if (h.laid != track)
        {
            h.laid = track;
            var drawn = LegendIsle.Drawn(h.raised);
            var fresh = h.making.Result.fresh;
            h.laying = Task.Run(() => GroundMarks.Of(track, drawn, fresh, LegendSettings.Default.trackPace));
        }
        if (h.laying != null && h.laying.IsCompleted)
        {
            if (h.trackMesh != null) Destroy(h.trackMesh);
            h.trackMesh = h.laying.IsFaulted ? null : MeshOf(h.laying.Result, "Hoofprints");
            h.laying = null;
        }
        float night = unicorn.Shown(now);
        TreadShown.Lit(hoofLight * night);
        float eyeSpan = 2f * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) / Mathf.Max(PictureDrawn.Rows(cam), 1f);
        Shader.SetGlobalFloat(EyeSpanId, eyeSpan);
        if (h.trackMesh != null) Drawn(h, h.trackMesh, (float)(now - track.begins), LegendSettings.Default.glowSeconds, night);
        var eye = new Vector2(cam.transform.position.x, cam.transform.position.z) - h.plan.centre;
        bool moved = (eye - tread.corner - Vector2.one * (TreadSquare.Side * 0.5f)).magnitude > TreadSquare.MovedBy;
        if (moved || GameClock.Reached(treadAgain))
        {
            treadAgain = GameClock.Next(TreadSquare.Every);
            if (moved) tread.Middle(eye);
            tread.Lay(track, unicorn, now);
            treadShown.SetPixelData(tread.cells, 0);
            treadShown.Apply(false, false);
        }
        TreadShown.Trodden(treadShown, h.plan.centre + tread.corner, TreadSquare.Side);
    }

    static Mesh MeshOf(PrintQuads quads, string name)
    {
        var mesh = new Mesh { name = name, hideFlags = HideFlags.DontSave, indexFormat = IndexFormat.UInt32 };
        mesh.SetVertices(quads.verts);
        mesh.SetNormals(quads.normals);
        mesh.SetColors(quads.colors);
        mesh.SetUVs(0, quads.uvs);
        mesh.SetUVs(1, quads.times);
        mesh.SetUVs(2, quads.corners);
        mesh.SetTriangles(quads.tris, 0, true);
        var bounds = mesh.bounds;
        bounds.Expand(4f);
        mesh.bounds = bounds;
        return mesh;
    }

    void Drawn(Here h, Mesh mesh, float now, float fades, float night)
    {
        block.SetFloat(NowId, now);
        block.SetFloat(FadesId, fades);
        block.SetFloat(NightId, night);
        var at = new Vector3(h.plan.centre.x, 0f, h.plan.centre.y);
        var bounds = mesh.bounds;
        bounds.center += at;
        var rp = new RenderParams(material) { worldBounds = bounds, matProps = block, shadowCastingMode = ShadowCastingMode.Off, receiveShadows = false, layer = gameObject.layer };
        Graphics.RenderMesh(rp, mesh, 0, Matrix4x4.Translate(at));
    }

    void Heard(Here h, double now, Vector3 eye)
    {
        var ear = new Vector2(eye.x, eye.z) - h.plan.centre;
        var isle = h.making.Result;
        if (h.passing != null)
            foreach (var s in LegendHeard.Of(h.passing, isle.roc, ear))
                Say(s, h, now);
        if (h.track != null)
            foreach (var s in LegendHeard.Of(h.track, ear, LegendSettings.Default.trackPace))
                Say(s, h, now);
    }

    void Say(in LegendHeard.Heard s, Here h, double now)
    {
        if (!LegendMoment.Passed(was, now, s.moment)) return;
        float high = Mathf.Max(0f, Mathf.Abs(s.at.x) < h.plan.half && Mathf.Abs(s.at.y) < h.plan.half ? LegendIsle.Drawn(h.raised)(s.at) : 0f) + 1.5f;
        Sounds.Once(s.name, new Vector3(h.plan.centre.x + s.at.x, high, h.plan.centre.y + s.at.y), s.volume, 1f, s.near, s.far);
    }
}
