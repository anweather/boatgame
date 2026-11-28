using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// The city's own scene (C38; the user, 2026-11-26: "Let's get it in a dedicated scene first"): one great city on its island and the sea round it, with the game's own sky, sea, islands, boats and player, and no other island, no village and no start. On waking it has the game (its faces, CityFaces: T114, the scene an assembly of its own that names none of the game's classes) hand the islands' plan only the city's island on its seed (Seed, the city of bone on seed 13: the core's CityPlanTests' own); first the raft is put just off the island with the player aboard (OffshoreOff past its reach), as the island maker makes only what lies near the view; once its plan is made (asked for each frame until it is) it puts the raft alongside the quay's end and stands the player (CityFaces.Crew) at the quay's middle facing the city, so the island is raised round them; once raised it lays the city from its plan a few streets and plots a frame (CityPaving: streets, squares and the quay; CityBlocks and CityHouses: every building a plain shape, every main and side street's name signs; how much of the buildings lies on a street counted on a worker, OnStreets) and stands the player on the quay again, the quay now under them (Ready says so to anyone listening); and the try-works smoke from its chimney's sooted top (Smoke, C53: the guide's "black smoke leaning off the tail end where the try-works boil", what the city shows from the sea; since C54 grey-brown and thin at the chimney, spreading, paling and fading as it rises and leaning downwind, as a black column read as a mass over the street), in the village fire's smoke shader, leaning downwind. Started by -city (CityStart) or the Debug page's row; another city by -city-at <theme>:<seed> (or BOAT_CITY_AT in the Editor's environment, C61: the inn's evening where it has company).
[DefaultExecutionOrder(-900)]
public class CityScene : MonoBehaviour
{
    public const int Seed = 13, StreetsAFrame = 12, PlotsAFrame = 40;
    public const float OffshoreOff = 150f, ReadyAfter = 0.5f, FrameLong = 16.6f, LineWithin = 0.05f, HitchOver = 33f;
    public const int HitchesKept = 200;
    public const string Theme = "bone", SceneName = "City";

    public static CityScene Instance { get; private set; }

    public static System.Action<CityScene> Ready;

    public string theme = Theme;
    public int seed = Seed;
    public Material letters;
    public Shader smoke;
    public Shader fade;
    public Shader doorwayDark;
    public Material glow;

    public CityPlan Plan { get; private set; }
    public Vector2 Centre { get; private set; }
    public bool Laid { get; private set; }
    public bool Placed { get; private set; }
    public bool Arrived { get; private set; }
    public CityPaving Paving { get; private set; }
    public int LaidFrames { get; private set; }
    public CityBlocks Blocks { get; private set; }
    public int SignsLaid { get; private set; }
    public string Waterfront { get; private set; } = "";
    public System.Threading.Tasks.Task<float> OnStreets { get; private set; }

    bool begun, laying, offshore;
    float reach;
    long[] costSince = new long[0];
    int lastCollections;

    public float SlowestArrivingMs { get; private set; }
    public float SlowestSinceMs { get; private set; }
    public string SlowestArriving { get; private set; } = "";
    public string SlowestSince { get; private set; } = "";
    public int FramesOver { get; private set; }
    public readonly List<string> Hitches = new();
    Transform root;

    public const string AskedFlag = "-city-at", AskedVariable = "BOAT_CITY_AT";

    public static void Asked(string[] args, string variable, ref string theme, ref int seed)
    {
        int i = System.Array.IndexOf(args, AskedFlag);
        string at = i >= 0 && i + 1 < args.Length ? args[i + 1] : variable;
        if (string.IsNullOrEmpty(at)) return;
        var parts = at.Split(':');
        if (parts.Length != 2 || !int.TryParse(parts[1], out int asked)) return;
        theme = parts[0];
        seed = asked;
    }

    void Awake()
    {
        Instance = this;
        Asked(System.Environment.GetCommandLineArgs(), System.Environment.GetEnvironmentVariable(AskedVariable), ref theme, ref seed);
        var isles = CityFaces.Islands;
        if (isles == null || !isles.Begin(seed, theme, out var centre, out reach))
        {
            Debug.LogWarning("CITY no " + theme + " city on seed " + seed);
            return;
        }
        begun = true;
        Centre = centre;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY the city of {0} on seed {1}: its island at ({2:0}, {3:0}), the only island", theme, seed, Centre.x, Centre.y));
    }

    void OnDestroy()
    {
        if (Instance != this) return;
        Instance = null;
        if (begun) CityFaces.Islands?.End();
    }

    void Update()
    {
        using var cost = Cost.Of("CityScene.Update");
        Watch();
        if (!begun) return;
        if (!offshore && GameClock.Time > ReadyAfter)
        {
            offshore = true;
            CityFaces.Boats?.LayRaft(World(new Vector3(0f, 0f, reach + OffshoreOff)), Quaternion.LookRotation(Vector3.back));
            Arrive();
            return;
        }
        if (Plan == null)
        {
            var plan = CityFaces.Islands.PlanOf();
            if (plan == null) return;
            Plan = plan;
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY {0}'s plan: {1} streets, {2} plots, {3} squares ({8} areas), the quay from ({4:0}, {5:0}) to ({6:0}, {7:0}); {9}", Plan.name, Plan.streets.Count, Plan.plots.Count, Plan.areas.FindAll(CityPaving.Paved).Count, Plan.quay.x, Plan.quay.y, Plan.quayEnd.x, Plan.quayEnd.y, Plan.areas.Count, SlipSaid()));
            Place();
            return;
        }
        if (!CityFaces.Islands.Made) return;
        if (!laying && CityFaces.Islands.Raised)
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

    public float Line => (Plan.reach > float.NegativeInfinity ? Plan.reach : CityFaces.SeaLevel) + CityShore.Margin - LineWithin;

    public float GroundLocal(Vector2 local)
    {
        var isles = CityFaces.Islands;
        if (isles == null || !isles.Made) return 0f;
        float h = isles.Height(local + Centre);
        var shape = isles.Shape;
        return shape != null ? Mathf.Max(h, shape.banks.Masonry(local)) : h;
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
        foreach (var a in Plan.areas)
            if (a.kind == "market") Paving.Earth(a, GroundLocal, CityPaving.Reach(Plan, a, GroundLocal, CityFaces.SeaLevel));
            else Paving.Square(a, GroundLocal);
        foreach (var e in Plan.waterfront) Paving.DoorQuay(e, GroundLocal);
        Paving.Open(Plan, GroundLocal);
        LaidFrames++;
        yield return null;
        foreach (var k in Paving.skins.Values) CityGround.Draw(root, k, Plan.theme.id);
        LaidFrames++;
        yield return null;
        CityGround.Quay(root, Plan, CityFaces.SeaLevel, GroundLocal);
        Waterfront = CityGround.Waterfront(root, Plan, CityFaces.SeaLevel, GroundLocal);
        LaidFrames++;
        yield return null;
        Blocks = new CityBlocks();
        float sea = CityFaces.SeaLevel;
        n = 0;
        foreach (var p in Plan.plots)
        {
            Blocks.Add(p, GroundLocal, sea, Plan.slip);
            if (++n % PlotsAFrame == 0) { LaidFrames++; yield return null; }
        }
        Blocks.Market(Plan, GroundLocal);
        Paving.MarketFloor(Plan.market, Blocks.marketFront, Blocks.marketWide, Blocks.marketDeep, GroundLocal);
        if (Paving.skins.TryGetValue(CityPaving.Surface.Square, out var floorSkin)) CityGround.Draw(root, floorSkin, Plan.theme.id);
        Paving.DoorPaths(Plan, Blocks.Doors(), GroundLocal);
        if (Paving.skins.TryGetValue(CityPaving.Surface.Path, out var pathSkin)) CityGround.Draw(root, pathSkin, Plan.theme.id);
        Fronts = new CityFronts();
        Fronts.Lay(Plan, Blocks, GroundLocal, sea, Paving.paths);
        Debug.Log("CITY fronts: " + Fronts.Said());
        LaidFrames++;
        yield return null;
        CityHouses.Blocks(root, Plan, Blocks);
        LaidFrames++;
        yield return null;
        SignsLaid = CityHouses.Signs(root, Plan, GroundLocal, letters);
        LaidFrames++;
        yield return null;
        Furniture = new CityFurniture();
        Furniture.Lay(Plan, GroundLocal, Blocks.kept, Blocks.stallsHeld, Blocks.Doors());
        Furniture.Draw(root);
        Lamps = gameObject.AddComponent<CityLamps>();
        Lamps.Lay(root, Furniture.placed, GroundLocal, glow);
        Smokes = Smoke();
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
        People = gameObject.AddComponent<CityPeople>();
        People.Begin(this);
        Debug.Log("CITY hulls stepping: " + (CityFaces.Boats != null ? CityFaces.Boats.Stepping() : "none"));
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY laid: {0} streets ({1:0} m, {4:0} m of them under the plan's line, {9:0} m laid by the plan over the ground as drawn), the waterfront ({8}), {2} squares, the quay, {5} buildings ({6} open over water) and {7} street signs over {3} frames; {10} door quays paved; the yard's cradle {11} blocks and {12} shores", Paving.streets, Paving.metres, Paving.squares, LaidFrames, Paving.wet, Blocks.blocks.Count, Blocks.open, SignsLaid, Waterfront, Paving.raised, Paving.doorQuays, Blocks.cradles, Blocks.shores));
    }

    public CityFurniture Furniture { get; private set; }
    public CityLamps Lamps { get; private set; }
    public CityPeople People { get; private set; }

    public const string SmokesFrom = "try-works";
    public const float SmokeLife = 50f, SmokeRise = 3.2f, SmokeWide = 34f, SmokeRate = 5f, SmokeLean = 3.6f;
    public const int SmokeMost = 360;
    public static readonly Color SmokeBrown = new(0.3f, 0.26f, 0.21f), SmokeGrey = new(0.46f, 0.44f, 0.41f), SmokePale = new(0.62f, 0.61f, 0.59f);

    public int Smokes { get; private set; }

    public static Vector3 ChimneyTop(KitRecipe r, Vector3 corner, Quaternion turn, bool mirrored)
    {
        var fwd = turn * Vector3.forward;
        var front = new Vector2(-fwd.x, -fwd.z);
        float best = float.MinValue;
        var at = Vector3.zero;
        foreach (var sd in r.near)
        {
            if (sd.look != "bone.soot") continue;
            float top = sd.at.y + sd.size.y * 0.5f;
            if (top <= best) continue;
            best = top;
            at = sd.at;
        }
        if (best == float.MinValue) return new Vector3(float.NaN, 0f, 0f);
        var p = CityBlocks.Placed(r, corner, front, mirrored, at.x, at.z);
        return new Vector3(p.x, corner.y + best, p.y);
    }

    int Smoke()
    {
        if (smoke == null || Blocks == null) return 0;
        int n = 0;
        foreach (var k in Blocks.kits)
        {
            if (k.recipe.type != SmokesFrom) continue;
            var top = ChimneyTop(k.recipe, k.corner, k.turn, k.mirrored);
            if (float.IsNaN(top.x)) continue;
            var go = new GameObject("Smoke of the " + SmokesFrom);
            go.transform.SetParent(root, false);
            go.transform.localPosition = top;
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ps.useAutoRandomSeed = false;
            ps.randomSeed = (uint)(seed * 7919 + n);
            var main = ps.main;
            main.startLifetime = SmokeLife;
            main.startSpeed = new ParticleSystem.MinMaxCurve(SmokeRise * 0.85f, SmokeRise * 1.1f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.9f, 1.4f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, 6.28f);
            main.startColor = Color.white;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = SmokeMost;
            main.prewarm = true;
            var emission = ps.emission;
            emission.rateOverTime = SmokeRate;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 6f;
            shape.radius = 0.25f;
            shape.rotation = new Vector3(-90f, 0f, 0f);
            var grow = ps.sizeOverLifetime;
            grow.enabled = true;
            grow.size = new ParticleSystem.MinMaxCurve(SmokeWide, new AnimationCurve(new Keyframe(0f, 0.025f), new Keyframe(0.08f, 0.07f), new Keyframe(0.35f, 0.35f), new Keyframe(1f, 1f)));
            var fade = ps.colorOverLifetime;
            fade.enabled = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(SmokeBrown, 0f), new GradientColorKey(SmokeGrey, 0.25f), new GradientColorKey(SmokePale, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.42f, 0.02f), new GradientAlphaKey(0.32f, 0.2f), new GradientAlphaKey(0.16f, 0.6f), new GradientAlphaKey(0f, 1f) });
            fade.color = g;
            var carried = ps.velocityOverLifetime;
            carried.enabled = true;
            carried.space = ParticleSystemSimulationSpace.World;
            var lee = -Plan.wind.normalized * SmokeLean;
            var rise = new AnimationCurve(new Keyframe(0f, 0.25f), new Keyframe(0.25f, 0.85f), new Keyframe(1f, 1f));
            carried.x = new ParticleSystem.MinMaxCurve(lee.x, rise);
            carried.y = new ParticleSystem.MinMaxCurve(0f, rise);
            carried.z = new ParticleSystem.MinMaxCurve(lee.y, rise);
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = new Material(smoke) { hideFlags = HideFlags.DontSave };
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.sortMode = ParticleSystemSortMode.Distance;
            ps.Play();
            n++;
        }
        Debug.Log("CITY smoke: " + n + " from the " + SmokesFrom + "' chimneys");
        return n;
    }

    public CityFronts Fronts { get; private set; }

    public Vector3 QuayMiddle()
    {
        var (from, to) = CityPaving.QuayLine(Plan);
        var m = (from + to) * 0.5f;
        return World(new Vector3(m.x, CityPaving.QuayDeck(CityFaces.SeaLevel) + 0.05f, m.y));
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

    public float ShallowestUnder(Vector2 from, Vector2 dir, float length, float beam)
    {
        float sea = CityFaces.SeaLevel, most = float.MaxValue;
        var side = new Vector2(dir.y, -dir.x);
        for (float t = -length * 0.5f; t <= length * 0.5f + 1e-3f; t += 1f)
            for (int s = -1; s <= 1; s++)
                most = Mathf.Min(most, sea - GroundLocal(from + dir * t + side * (s * beam * 0.5f)));
        return most;
    }

    void Place()
    {
        var left = CityFaces.Boats != null ? CityFaces.Boats.LeaveOut() : "";
        if (left.Length > 0) Debug.Log("CITY boats left out of the city's scene: " + left);
        var at = Berth(2.5f, out var turn);
        CityFaces.Boats?.LayRaft(at, turn);
        Placed = true;
        Debug.Log("CITY the raft laid alongside the quay");
        Arrive();
    }

    void Arrive()
    {
        var crew = CityFaces.Crew;
        if (crew != null)
        {
            if (Plan == null)
            {
                crew.Aboard();
                Debug.Log("CITY the player aboard the raft off the city's island");
            }
            else
            {
                crew.Stand(QuayMiddle(), FacingInland);
                Debug.Log("CITY the player on the quay facing the city");
            }
        }
        Ready?.Invoke(this);
    }

    public float FacingInland => Mathf.Atan2(-Plan.seaward.x, -Plan.seaward.y) * Mathf.Rad2Deg;
}
