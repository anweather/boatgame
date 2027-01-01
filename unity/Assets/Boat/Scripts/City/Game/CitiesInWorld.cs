using System.Collections;
using UnityEngine;

// The great cities standing in the sailing world (C68, the study's way A, docs/design/studies/C65/): with the island maker's islands on (MadeIslandsInPlay.On) and outside the city's own scene, every LookEvery it looks among the islands raised (Islands.Raised) for a great city's island (MadeIslands.CityAt) and lays that city round it, a CityScene of its own laid in the world (InTheWorld: nothing seeded, installed, moved or left out, and the player never moved) with this object's letters, smoke, fading, doorways' dark and lamp glow, as the city's own scene does with its part's; the city is drawn only once laid and only while its island itself is shown (DrawnAsItsIsland, F44: every renderer under it but the smoke kept from drawing otherwise, as Islands hides an island's parts), so across the island's hand-over it comes in under the far shape fading out over the island (F40) and no house appears in a frame on the way in, and Islands.Ready waits for a shown city island's city to be laid (Unlaid); beyond the hand-over, from CitySkyline.From in, the nearest great city whose plan is made (MadeIslands.CityPlanOf: planned with its island's coarse shape) is drawn as its skyline beside its island's far shape (Skyline, F46, D53: made on a worker and handed to FarShapes.Beside, let go past SkylineLetGoPast; -no-skyline leaves it out, for a measure before and after; it stays over the shown island until the city there is seen whole, SkylineHeld, #1820), its lamps and fires lit by the hour as the near city's are (its city's night, C111: NightOf, the hours of its people's day and its night's colours); once the island is dropped (no longer among the islands raised, Reach.DropBeyond off it) it lets the city go: its meshes destroyed (CityScene.LetGo) and its object with its people, doors and furnished rooms. The sailing in (SailIn, the Debug page's row, which begins the start first in a game begun aboard, or -sail-in <theme>:<seed> at the start, the world's islands and sky put on that seed at once on every machine started so (a joiner's too, as the host does not send it) and the host jumping: the user's testing jump, never the game's way there): the crew and the boat the host is aboard (the raft when aboard none; -sail-in-ship boards the ship first, for a measure) jumped as the start's other jumps (Castaway.SkipTo; every crew machine follows the host's jump aboard the host's boat), first off the city's island, inside the line it is shown from (SailInWait.Off), until the whole city is drawn there (SailInWait, #1820: SailInWords on the screen meanwhile, PauseMenu; given up after SailInWait.Longest), then SailInSeconds of the boat's pace off its quay's end (BoatPace's fair-weather pace; the ship's as measured sailing in on the fair wind, ShipInTheFairWind, C71: 3.0 m/s where BoatPace says 4.8) on its open-water way in (CityApproach.Fair), heading at the quay, the sail set, with a fair wind on the quarter for Castaway.FairWindFor (C71, the user: "teleport sets a fair wind"), the world's own weather after it. One city at a time (the great cities lie 30 km apart and more, WorldSites.CitiesApartKm; an island is raised within Reach.BuildWithin). Off (or with -no-cities, the generated islands without their cities, for a measure before and after), it does nothing: a run a tool drives ignores the kept switch (MadeIslandsSwitch), so the scripted run, the bench and the views never lay a city. Once its island is shown the city's parts are turned on ShownAFrame a frame, nearest the eye first (B529), so the graphics card never draws the whole city new in one frame.
public class CitiesInWorld : MonoBehaviour
{
    public const int SailInRows = 200;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void PlaceRows() => MenuRows.Place(SailInRows, true, add =>
    {
        var cast = Castaway.Instance;
        var cities = Instance;
        if (cast != null && cities != null && cities.isActiveAndEnabled && !cities.SailingIn && GameClock.SourceKind != GameClock.Kind.Host && (cast.CanSkip || !cast.Begun))
        {
            add(cities.SailInLabel(), () => cities.SailIn());
            foreach (var (theme, says) in NamedOnTheDebugPage) add("Sail in to " + says, () => cities.SailIn(theme));
        }
    });

    public static readonly (string theme, string says)[] NamedOnTheDebugPage = { ("cliff", "the cliff city"), ("giant", "the giant's city") };

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public const float LookEvery = 0.5f;
    public const string OffFlag = "-no-cities";

    public static CitiesInWorld Instance { get; private set; }

    public Material letters;
    public Shader smoke;
    public Shader fade;
    public Shader doorwayDark;
    public Shader windows;
    public Material glow;
    public Shader farLights;

    public CityScene Laid { get; private set; }
    public int Lays { get; private set; }
    public int LetGoes { get; private set; }

    RaisedIsland raised;
    float nextLook;
    bool drawn = true;
    int drawnCount = -1;
    readonly System.Collections.Generic.List<Renderer> parts = new();

    void Awake()
    {
        Instance = this;
        enabled = Wanted;
        if (Wanted)
        {
            CityHouses.WarmLetters();
            KitDrawn.WarmLooks();
        }
        Shared.IslandsHere = () => IslandsSent.Pack(MadeIslandsInPlay.On, GroundHere.Now?.Seed ?? 0);
        Shared.IslandsFollow = asked => FollowTheHost(IslandsSent.Made(asked), IslandsSent.Seed(asked));
        Islands.Unlaid = Unlaid;
    }

    bool Unlaid(IslandPlan plan)
    {
        if (!enabled || !(IslandPlan.Source is MadeIslands made) || GroundHere.Now == null) return false;
        if (Laid != null && raised != null && raised.plan == plan) return !Laid.Laid || showing.Count > 0 || hidden.Count > 0;
        return made.CityAt(GroundHere.Now.Seed, plan.centre, out _) != null;
    }

    public static bool Drawn(bool laid, bool islandShown) => laid && islandShown;

    public bool DrawnWhole => Laid != null && Laid.Laid && drawn && drawnCount >= 0 && showing.Count == 0 && hidden.Count == 0;

    bool StandsAt(Vector2 centre) => Laid != null && raised != null && World.Distance(raised.plan.centre, centre) < 1f;

    public const string AllAtOnceFlag = "-city-all-at-once";
    static readonly bool allAtOnce = CommandLine.Has(AllAtOnceFlag);
    readonly System.Collections.Generic.List<Renderer> hidden = new();
    bool among;
    float nextAmong;

    void WhileLaid(Islands isles)
    {
        bool shown = isles != null && raised != null && isles.ShowsNear(raised.plan);
        if (GameClock.Reached(nextAmong) && Camera.main != null)
        {
            nextAmong = GameClock.Next(LookEvery);
            var eye = Camera.main.transform.position - new Vector3(Laid.Centre.x, 0f, Laid.Centre.y);
            among = !allAtOnce && Laid.Pieces != null && SkylineHeld.Among(Laid.Pieces, eye);
        }
        bool draw = !allAtOnce && SkylineHeld.Shows(shown, among, Laid.SeenWhole);
        foreach (var r in Laid.Fresh)
        {
            if (r == null || r is ParticleSystemRenderer) continue;
            if (draw) continue;
            r.forceRenderingOff = true;
            hidden.Add(r);
        }
        Laid.Fresh.Clear();
        if (!draw && drawn)
        {
            Laid.GetComponentsInChildren(true, parts);
            hidden.Clear();
            showing.Clear();
            showingNext = 0;
            foreach (var r in parts)
                if (!(r is ParticleSystemRenderer))
                {
                    r.forceRenderingOff = true;
                    hidden.Add(r);
                }
            parts.Clear();
        }
        else if (draw && hidden.Count > 0)
        {
            showing.AddRange(hidden);
            hidden.Clear();
            showingNext = 0;
            NearestFirst(Camera.main);
        }
        drawn = draw;
        drawnCount = -1;
        ShowSome();
        if (among) HousesForTheSkyline();
    }

    CitySkyline skylineMade;
    SkylineHeld held;

    void HousesForTheSkyline()
    {
        if (skylineMade == null || Laid.Pieces == null || !OfTheLaid) return;
        held ??= new SkylineHeld(skylineMade.mids, Laid.Pieces);
        if (held.Again(Laid.Stands, Laid.PlainStand)) FarShapes.BesideLeft(skylineAt, skylineMade.Without(held.Stands));
    }

    bool OfTheLaid => StandsAt(skylineAt);

    bool SkylineHolds() => !allAtOnce && SkylineHeld.Holds(true, true, OfTheLaid && Laid.SeenWhole, showing.Count > 0 || hidden.Count > 0);

    void LateUpdate()
    {
        using var cost = Cost.Of("CitiesInWorld.LateUpdate");
        if (Laid == null) return;
        if (!Laid.Laid) WhileLaid(Islands.Instance);
        else Laid.Fresh.Clear();
    }

    void DrawnAsItsIsland(Islands isles)
    {
        if (!Laid.Laid) return;
        hidden.Clear();
        bool draw = Drawn(Laid.Laid, isles != null && raised != null && isles.ShowsNear(raised.plan));
        int count = Laid.transform.hierarchyCount;
        if (draw != drawn || count != drawnCount)
        {
            drawn = draw;
            drawnCount = count;
            Laid.GetComponentsInChildren(true, parts);
            showing.Clear();
            showingNext = 0;
            foreach (var r in parts)
            {
                if (r is ParticleSystemRenderer) continue;
                if (!draw) r.forceRenderingOff = true;
                else if (r.forceRenderingOff) showing.Add(r);
            }
            parts.Clear();
            if (showing.Count > 0) NearestFirst(Camera.main);
        }
        ShowSome();
    }

    public const int ShownAFrame = 48;

    readonly System.Collections.Generic.List<Renderer> showing = new();
    float[] showingAway = new float[0];
    int showingNext;

    void NearestFirst(Camera eye)
    {
        if (eye == null) return;
        var at = eye.transform.position;
        if (showingAway.Length < showing.Count) showingAway = new float[showing.Count];
        for (int i = 0; i < showing.Count; i++) showingAway[i] = (showing[i].bounds.center - at).sqrMagnitude;
        var order = showing.ToArray();
        System.Array.Sort(showingAway, order, 0, order.Length);
        showing.Clear();
        showing.AddRange(order);
    }

    void ShowSome()
    {
        int shown = 0;
        while (showingNext < showing.Count && shown < ShownAFrame)
        {
            var r = showing[showingNext++];
            if (r == null || !r.forceRenderingOff) continue;
            r.forceRenderingOff = false;
            shown++;
        }
        if (showingNext < showing.Count) return;
        showing.Clear();
        showingNext = 0;
    }

    public const string SkylineOffFlag = "-no-skyline";
    static readonly int HourId = Shader.PropertyToID("_Hour"), DuskId = Shader.PropertyToID("_Dusk");
    public const float SkylineLetGoPast = CitySkyline.From + 2000f;

    public static CityNight NightOf(CityTheme theme) => theme != null && CityFaces.Nights != null ? CityFaces.Nights.Of(theme) : CityNights.Unlit;

    public string SkylineSaid { get; private set; } = "";
    public int Skylines { get; private set; }

    static readonly bool skylineOff = CommandLine.Has(SkylineOffFlag);
    int skylineKey = -1, skylineSeed;
    Vector2 skylineAt;
    string skylineOf;
    System.Threading.Tasks.Task<CitySkyline> skylineMaking;
    double skylineFrom;
    float nextSkylineLook;
    Material farLightsMaterial;
    CityNight skylineNight = CityNights.Unlit;

    void Skyline()
    {
        if (skylineMaking != null)
        {
            if (!skylineMaking.IsCompleted) return;
            var done = skylineMaking;
            skylineMaking = null;
            if (done.IsFaulted) Debug.LogException(done.Exception);
            else if (GroundHere.Now != null && GroundHere.Now.Seed == skylineSeed) Hand(done.Result);
        }
        if (skylineOff || !GameClock.Reached(nextSkylineLook) || !(IslandPlan.Source is MadeIslands made) || GroundHere.Now == null || Camera.main == null) return;
        nextSkylineLook = GameClock.Next(LookEvery);
        int seed = GroundHere.Now.Seed;
        var eye = new Vector2(Camera.main.transform.position.x, Camera.main.transform.position.z);
        if (skylineKey >= 0 && (seed != skylineSeed || World.Distance(skylineAt, eye) > SkylineLetGoPast))
        {
            FarShapes.NotBeside(skylineAt);
            skylineKey = -1;
        }
        if (skylineKey >= 0 && FarShapes.HasBeside(skylineAt)) return;
        made.CityNameNear(seed, eye, CitySkyline.From, out int key);
        if (key < 0) return;
        var plan = made.CityPlanOf(seed, key, out var shape);
        if (plan == null || shape == null) return;
        skylineKey = key;
        skylineSeed = seed;
        skylineAt = made.CentreOf(seed, key);
        skylineOf = plan.name;
        skylineFrom = GameClock.WorkerSeconds;
        float sea = theSea.Level;
        var night = skylineNight = CityNights.In(plan, NightOf(plan.theme));
        skylineMaking = System.Threading.Tasks.Task.Run(() => CitySkyline.Of(plan, p => shape.Height(p), sea, !CityWindowsShown.Off, night));
    }

    void Hand(CitySkyline s)
    {
        double took = GameClock.WorkerSeconds - skylineFrom;
        var shape = new Mesh { name = "City skyline, " + skylineOf, hideFlags = HideFlags.DontSave };
        shape.SetVertices(s.vertices);
        shape.SetNormals(s.normals);
        shape.SetColors(s.colours);
        shape.SetTriangles(s.triangles, 0);
        Mesh lights = null;
        if (s.lights.Count > 0)
        {
            lights = new Mesh { name = "City lights, " + skylineOf, hideFlags = HideFlags.DontSave };
            var at = new System.Collections.Generic.List<Vector3>();
            var colours = new System.Collections.Generic.List<Color>();
            var corners = new System.Collections.Generic.List<Vector2>();
            var hours = new System.Collections.Generic.List<Vector2>();
            var moves = new System.Collections.Generic.List<Vector4>();
            var tris = new System.Collections.Generic.List<int>();
            for (int i = 0; i < s.lights.Count; i++)
            {
                int first = at.Count;
                foreach (var c in new[] { new Vector2(-1f, -1f), new Vector2(1f, -1f), new Vector2(1f, 1f), new Vector2(-1f, 1f) })
                {
                    at.Add(s.lights[i]);
                    colours.Add(s.lightColours[i]);
                    corners.Add(c);
                    hours.Add(s.lightHours[i]);
                    if (s.lightMoves.Count > 0) moves.Add(s.lightMoves[i]);
                }
                tris.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
            }
            lights.SetVertices(at);
            lights.SetColors(colours);
            lights.SetUVs(0, corners);
            lights.SetUVs(1, hours);
            if (moves.Count > 0) lights.SetUVs(2, moves);
            lights.SetTriangles(tris, 0);
        }
        if (farLightsMaterial == null && farLights != null) farLightsMaterial = new Material(farLights) { name = "City lights, far", hideFlags = HideFlags.DontSave };
        if (!FarShapes.Beside(skylineAt, shape, lights, farLightsMaterial, CitySkyline.From, CitySkyline.FadesOver, s.highest, null, SkylineHolds))
        {
            Destroy(shape);
            if (lights != null) Destroy(lights);
            skylineKey = -1;
            return;
        }
        Skylines++;
        skylineMade = s;
        held = null;
        long bytes = (long)s.vertices.Count * (12 + 12 + 16) + s.triangles.Count * 2L + (lights != null ? lights.vertexCount * (12L + 16 + 8 + (s.lightMoves.Count > 0 ? 16 : 0)) + s.lights.Count * 12L : 0);
        SkylineSaid = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}: {1} buildings ({2} with walls, {3} landmarks as blocks), {4} triangles, {5} lights ({9} of them homes' windows), about {6:0.0} KB, {7} draws at night, made in {8:0} ms on a worker",
            skylineOf, s.buildings, s.crossed, s.landmarks, s.Triangles, s.lights.Count, bytes / 1024.0, lights != null ? 2 : 1, took * 1000.0, s.windows);
        Debug.Log("CITY SKYLINE " + SkylineSaid);
    }

    static bool Wanted => MadeIslandsInPlay.On && !CityStart.In && !CommandLine.Has(OffFlag);

    public void FollowTheHost(bool madeIslands, int seed)
    {
        MadeIslandsInPlay.Switch(madeIslands);
        if (!Wanted) LetGo();
        enabled = Wanted;
        if (seed != 0) OnSeed(seed);
    }

    void OnDestroy()
    {
        if (Instance != this) return;
        Instance = null;
        SailInWords = "";
        Shared.IslandsHere = null;
        Shared.IslandsFollow = null;
        if (Islands.Unlaid == Unlaid) Islands.Unlaid = null;
        if (skylineKey >= 0) FarShapes.NotBeside(skylineAt);
        if (farLightsMaterial != null) Destroy(farLightsMaterial);
    }

    void Update()
    {
        using var cost = Cost.Of("CitiesInWorld.Update");
        if (Laid != null) DrawnAsItsIsland(Islands.Instance);
        FarShapes.LightsLit = skylineNight.LitBy(CityFaces.Hour, CityLamps.ComesOnOver);
        if (farLightsMaterial != null)
        {
            farLightsMaterial.SetFloat(HourId, CityFaces.Hour);
            farLightsMaterial.SetFloat(DuskId, skylineNight.litFrom);
        }
        Skyline();
        if (!GameClock.Reached(nextLook)) return;
        nextLook = GameClock.Next(LookEvery);
        var isles = Islands.Instance;
        if (Laid != null)
        {
            Laid.Quickly = Waited;
            if (raised == null || raised.root == null) LetGo();
            else if (Laid.Laid && !PostsLaid) LayPosts();
            return;
        }
        var made = IslandPlan.Source as MadeIslands;
        if (isles == null || made == null) return;
        foreach (var b in isles.Raised)
        {
            if (b.root == null || !(b.plan.made is MadeGround)) continue;
            var placed = made.CityAt(isles.seed, b.plan.centre, out var theme);
            if (placed == null) continue;
            Lay(b, made, placed, theme, isles.seed);
            return;
        }
        LookAhead(made, isles.seed);
    }

    LayingAhead ahead;

    void LookAhead(MadeIslands made, int seed)
    {
        if (allAtOnce || Camera.main == null) return;
        var eye = new Vector2(Camera.main.transform.position.x, Camera.main.transform.position.z);
        if (ahead != null && (ahead.seed != seed || World.Distance(made.CentreOf(ahead.seed, ahead.key), eye) > MadeIslands.WholeLetGoPast)) LetAheadGo();
        if (ahead != null) return;
        made.CityNameNear(seed, eye, MadeIslands.WholeWithin + NamedWithin, out int key);
        if (key < 0 || made.WholeOf(seed, key) is not { made: MadeGround ground } island || made.SitesOf(seed, key)?.city is not { } plan) return;
        if (World.Distance(island.centre, eye) > MadeIslands.WholeLetGoPast) return;
        var shape = ground.shape;
        var centre = World.InScene(island.centre);
        var from = new Vector2(World.Near(centre.x, eye.x), centre.y);
        ahead = new LayingAhead(seed, key, CityScene.SumsOf(plan, p => Mathf.Max(island.Height(p + island.centre), shape.banks.Masonry(p)), shape), new Vector3(eye.x - from.x, Camera.main.transform.position.y, eye.y - from.y), w => LowWork.Run(w));
        Debug.Log("CITY its sums begun before its island is raised: " + plan.name);
    }

    void LetAheadGo()
    {
        ahead?.Take();
        ahead = null;
    }

    void Lay(RaisedIsland b, MadeIslands made, PlacedIsland placed, string theme, int worldSeed)
    {
        raised = b;
        var go = new GameObject("City of " + theme + ", in the world");
        go.SetActive(false);
        go.transform.SetParent(transform, false);
        var city = go.AddComponent<CityScene>();
        city.theme = theme;
        city.seed = worldSeed;
        city.letters = letters;
        city.smoke = smoke;
        city.fade = fade;
        city.doorwayDark = doorwayDark;
        city.windows = windows;
        city.farLights = farLights;
        city.glow = glow;
        city.InTheWorld(new IslandFace(made, placed, b, worldSeed));
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY plan of {0} ({1}, seed {2}, island {3}): hash {4}", made.SitesOf(worldSeed, placed.key)?.city?.name, theme, worldSeed, placed.key, PlanHash(made.SitesOf(worldSeed, placed.key)?.city)));
        if (ahead != null && ahead.seed == worldSeed && ahead.key == placed.key)
        {
            Debug.Log("CITY worked out ahead: its sums " + (ahead.summing.IsCompleted ? "done" : "under way") + ", " + ahead.Made + " pieces made ready");
            (city.Ahead, city.Summing) = ahead.Take();
            ahead = null;
        }
        else LetAheadGo();
        Laid = city;
        drawn = true;
        drawnCount = -1;
        Lays++;
        go.SetActive(true);
    }

    public const float PostHead = 0.85f, PostLooksFrom = 30f;
    public const string PostKind = "bollard";

    public bool PostsLaid { get; private set; }
    public int Posts { get; private set; }

    void LayPosts()
    {
        PostsLaid = true;
        Posts = 0;
        if (Laid.Furniture == null) return;
        var centre = new Vector3(Laid.Centre.x, 0f, Laid.Centre.y);
        var said = new System.Text.StringBuilder();
        foreach (var p in Laid.Furniture.placed)
        {
            if (p.kind != PostKind) continue;
            var at = centre + new Vector3(p.at.x, 0f, p.at.y);
            at.y = Physics.Raycast(at + Vector3.up * PostLooksFrom, Vector3.down, out var hit, PostLooksFrom * 2f, ~0, QueryTriggerInteraction.Ignore) ? hit.point.y : Laid.GroundLocal(p.at);
            var go = new GameObject("Quay post " + Posts);
            go.SetActive(false);
            go.transform.SetParent(Laid.transform, false);
            go.transform.position = at;
            var post = go.AddComponent<Bollard>();
            post.numbered = Bollard.FirstNumbered + Posts;
            post.above = PostHead;
            go.SetActive(true);
            Posts++;
            var (qf, qt) = CityPaving.QuayLine(Laid.Plan);
            var dir = (qt - qf).normalized;
            var rel = p.at - qf;
            float across = Vector2.Dot(rel, new Vector2(dir.y, -dir.x)), sea = theSea.Level;
            said.Append(CityFurniture.OnTheQuay(Laid.Plan, p.at)
                ? string.Format(System.Globalization.CultureInfo.InvariantCulture, " ({0:0.0} along, {1:0.00} across: {2:0.00} m in from the quay's edge, {3:0.00} m over the sea)", Vector2.Dot(rel, dir), across, CityPaving.QuayWide * 0.5f - Mathf.Abs(across), at.y - sea)
                : string.Format(System.Globalization.CultureInfo.InvariantCulture, " ({0:0.0} along, {1:0.0} across, off the quay: {2:0.00} m over the sea)", Vector2.Dot(rel, dir), across, at.y - sea));
        }
        Debug.Log("CITY posts to make fast to: " + Posts + " bollards at " + Laid.Plan.name + " (from the quay's landward end along and across its line:" + said + ")");
    }

    public bool Waited { get; set; }

    public bool LaidHere => Laid != null && Laid.Laid && PostsLaid;

    public void PutOnSeed(int seed) => OnSeed(seed);

    public const float NamedWithin = 6000f;

    public void Prepare(int seed, Vector3 at)
    {
        if (!enabled || !(IslandPlan.Source is MadeIslands made)) return;
        made.Prepare(seed, new Vector2(at.x, at.z), NamedWithin);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY the saved game's city island on seed {0} made ahead on a worker, in case it is loaded", seed));
    }

    public static string CityNear(int seed, Vector3 at, out int key)
    {
        key = -1;
        return IslandPlan.Source is MadeIslands made ? made.CityNameNear(seed, new Vector2(at.x, at.z), NamedWithin, out key) : null;
    }

    public string IslandSaid(int seed, int key, double since)
    {
        var made = IslandPlan.Source as MadeIslands;
        string said = made != null && key >= 0 ? made.TookSaid(seed, key, since) + "; " + made.JobsSaid(since, GameClock.WorkerSeconds) : "no made island";
        if (raised != null && raised.makingTo > 0.0) said += string.Format(System.Globalization.CultureInfo.InvariantCulture, "; its ground and plants made {0:0.0} to {1:0.0} s ({2:0.0} s)", raised.makingFrom - since, raised.makingTo - since, raised.makingTo - raised.makingFrom);
        return said;
    }

    public static string PlanHash(CityPlan plan)
    {
        if (plan == null) return "none";
        unchecked
        {
            uint h = 2166136261u;
            void Mix(float v) { h = (h ^ (uint)Mathf.RoundToInt(v * 100f)) * 16777619u; }
            foreach (var s in plan.streets) foreach (var p in s.way.points) { Mix(p.x); Mix(p.y); }
            foreach (var p in plan.plots) { Mix(p.at.x); Mix(p.at.y); Mix(p.width); Mix(p.form); }
            foreach (var f in plan.furniture) { Mix(f.at.x); Mix(f.at.y); }
            return string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:x8} ({1} streets, {2} plots, {3} pieces of furniture)", h, plan.streets.Count, plan.plots.Count, plan.furniture.Count);
        }
    }

    public void LetGo()
    {
        if (Laid == null) return;
        PostsLaid = false;
        Posts = 0;
        Laid.LetGo();
        Destroy(Laid.gameObject);
        Laid = null;
        showing.Clear();
        hidden.Clear();
        showingNext = 0;
        raised = null;
        among = false;
        if (held != null && skylineMade != null) FarShapes.BesideLeft(skylineAt, skylineMade.triangles);
        held = null;
        LetGoes++;
    }

    public const string SailInFlag = "-sail-in", ShipFlag = "-sail-in-ship", BayFlag = "-sail-in-bay";
    public const float SailInSeconds = 300f;
    public const string AtOnceFlag = "-sail-in-at-once";

    public bool SailingIn { get; private set; }
    public string SailInSaid { get; private set; } = "";
    public static string SailInWords { get; private set; } = "";
    public Vector3 QuayEnd { get; private set; }
    public float SailInMetres { get; private set; }
    public Boat SailInBoat { get; private set; }

    public static bool Asked(out string theme, out int seed)
    {
        theme = null;
        seed = 0;
        var args = CommandLine.Given;
        int i = System.Array.IndexOf(args, SailInFlag);
        var parts = i >= 0 && i + 1 < args.Length ? args[i + 1].Split(':') : null;
        if (parts == null || parts.Length != 2 || !int.TryParse(parts[1], out seed)) return false;
        theme = parts[0];
        return true;
    }

    IEnumerator Start()
    {
        if (!enabled || !Asked(out _, out int askedSeed)) yield break;
        OnSeed(askedSeed);
        float until = GameClock.Time + 120f;
        while (GameClock.Time < until && Castaway.Instance == null) yield return null;
        if (Castaway.Instance != null && !Castaway.Instance.Begun) Castaway.Instance.Begin();
        while (GameClock.Time < until && !Castaway.MaySkip) yield return null;
        if (!Castaway.MaySkip) yield break;
        if (CommandLine.Has(ShipFlag) && OwnRafts.Instance != null)
        {
            Castaway.Instance.SkipToRaft();
            OwnRafts.Instance.ShipForMe();
            float boarded = GameClock.Time + 10f;
            while (GameClock.Time < boarded && Aboard(Crews.Here) != OwnRafts.TheShip) yield return null;
        }
        SailIn();
    }

    void OnSeed(int seed)
    {
        var isles = Islands.Instance;
        if (isles == null || isles.seed == seed) return;
        LetGo();
        LetAheadGo();
        isles.seed = seed;
        if (theSky.Here) theSky.InScene.seed = seed;
        IslandPlan.Changed();
        Debug.Log("CITY SAIL IN the world's islands and sky on seed " + seed);
    }

    public string SailInLabel()
    {
        return Asked(out string theme, out int seed) ? "Sail in to the " + theme + " city of seed " + seed : "Sail in to the nearest great city";
    }

    public void SailIn(string to = null)
    {
        if (!enabled || SailingIn) return;
        StartCoroutine(SailingInTo(to));
    }

    public static Boat Aboard(IHere s)
    {
        var deck = s?.Deck;
        var b = deck != null ? deck.GetComponentInParent<Boat>() : null;
        return b != null ? b.Root : null;
    }

    public static Boat Jump(Castaway cast, Boat boat, Vector3 at, Quaternion turned, bool sailSet)
    {
        bool own = boat != null && !boat.IsTheRaft && !boat.remote && !boat.Stowed && boat.isActiveAndEnabled;
        if (!own)
        {
            cast.SkipTo(at, turned, sailSet);
            return Aboard(Crews.Here);
        }
        if (!cast.ReadyToJump()) return null;
        var sea = SeaInScene.Handed;
        boat.Afloat.Stir();
        boat.Afloat.HeldBy = null;
        var floating = boat.Afloat.Floating(sea, at);
        cast.Place(boat, floating, boat.Afloat.Level(sea, floating, turned));
        boat.Afloat.LayOnSeaAgain();
        var s = Crews.Here;
        if (s != null && s.Deck != boat) s.BoardAt(boat, boat.transform.position);
        if (sailSet) boat.SetSails(1f);
        return boat;
    }

    public const float ShipInTheFairWind = 3f;

    public static float PaceOf(Boat b) => b != null && b.design.levels ? ShipInTheFairWind : BoatPace.MetresASecond(b == null || b.design.awash ? AskBoat.Raft : AskBoat.Canoe);

    IEnumerator SailingInTo(string to)
    {
        SailingIn = true;
        var isles = Islands.Instance;
        var made = IslandPlan.Source as MadeIslands;
        var cast = Castaway.Instance;
        var boat = Aboard(Crews.Here);
        if (cast != null && !cast.Begun)
        {
            cast.Begin();
            float begun = GameClock.Time + 60f;
            while (GameClock.Time < begun && !cast.CanSkip) yield return null;
        }
        if (isles == null || made == null || cast == null || !cast.CanSkip)
        {
            SailInSaid = "not now: no generated islands, or the start cannot jump";
            Debug.Log("CITY SAIL IN " + SailInSaid);
            SailingIn = false;
            yield break;
        }
        PlacedIsland placed = null;
        string theme = null;
        if (to != null)
        {
            placed = made.CityOf(isles.seed, to);
            theme = to;
        }
        else if (Asked(out string askedTheme, out int askedSeed))
        {
            OnSeed(askedSeed);
            placed = made.CityOf(askedSeed, askedTheme);
            theme = askedTheme;
        }
        else if (new NearestCity().Find(isles.seed, World.HomeCentre, out var nearest)) placed = made.CityAt(isles.seed, nearest, out theme);
        if (placed == null)
        {
            SailInSaid = "no such city on seed " + isles.seed;
            Debug.Log("CITY SAIL IN " + SailInSaid);
            SailingIn = false;
            yield break;
        }
        int worldSeed = isles.seed;
        var centre = placed.centre;
        var home = (World.HomeCentre - centre).normalized;
        var first = centre + home * SailInWait.Off(Reach.NearWithin(new IslandSeen(MadeIslands.Outline(placed))));
        string named = CityNear(worldSeed, new Vector3(centre.x, 0f, centre.y), out _);
        SailInWords = SailInWait.Words(named);
        boat = Jump(cast, boat, new Vector3(first.x, 0f, first.y), Quaternion.LookRotation(new Vector3(-home.x, 0f, -home.y)), false);
        float waited = 0f;
        IslandSites sites;
        SailInWait.Now now;
        while (true)
        {
            sites = made.SitesOf(worldSeed, placed.key);
            now = SailInWait.After(CommandLine.Has(AtOnceFlag) ? sites?.city != null : LaidHere && DrawnWhole && StandsAt(centre), boat == null || isles.seed != worldSeed || sites != null && sites.city == null, waited);
            if (now != SailInWait.Now.Waits) break;
            waited += GameClock.FrameTookSeconds;
            yield return null;
        }
        if (now == SailInWait.Now.GivesUp || sites == null)
        {
            SailInSaid = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0} not drawn whole after {1:0} s (its plan {2}, laid {3}): given up", named ?? theme, waited, sites == null ? "not made" : sites.city == null ? "without a city" : "made", LaidHere && StandsAt(centre));
            Debug.Log("CITY SAIL IN " + SailInSaid);
            SailInWords = SailInWait.GivenUp(named);
            SailingIn = false;
            yield return GameClock.WaitReal(SailInWait.SaidFor);
            if (!SailingIn) SailInWords = "";
            yield break;
        }
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY SAIL IN waited {0:0.0} s off the island until {1} was drawn whole", waited, named));
        var plan = sites.city;
        var near = new System.Collections.Generic.List<IslandPlan>();
        IslandPlan.Near(worldSeed, centre, 1f, near);
        var island = near.Find(p => (p.centre - centre).sqrMagnitude < 1f && p.made is MadeGround);
        var shape = island != null ? ((MadeGround)island.made).shape : null;
        var quayEnd = centre + plan.quayEnd;
        System.Func<Vector2, float> height = p => shape == null ? 0f : island.Taken(p) ? IslandPlan.ShipsOver : shape.Height(p - centre);
        bool inTheBay = to == null && CommandLine.Has(BayFlag);
        float metres = inTheBay ? CityApproach.Bay : PaceOf(boat) * SailInSeconds;
        bool deep = CityApproach.Fair(quayEnd, plan.seaward, metres, height, out var at, out var heading, out var wind);
        QuayEnd = new Vector3(quayEnd.x, 0f, quayEnd.y);
        SailInMetres = metres;
        boat = Jump(cast, boat, new Vector3(at.x, 0f, at.y), Quaternion.LookRotation(new Vector3(heading.x, 0f, heading.y)), !inTheBay);
        SailInBoat = boat;
        if (!inTheBay) cast.FairWind(wind);
        SailInWords = "";
        SailInSaid = inTheBay ? string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0} ({1}, seed {2}): the {3} {4:0} m off its quay's end at ({5:0}, {6:0}){7}, her sails tucked up",
            plan.name, theme, worldSeed, boat != null ? boat.design.name : "boat", metres, at.x, at.y, deep ? "" : " (no deep way in found: straight off its mouth)") : string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0} ({1}, seed {2}): the {3} {4:0} m off its quay's end at ({5:0}, {6:0}){7}, heading at it, the sail set; a fair wind toward {8:0} degrees on the quarter for {9:0} s",
            plan.name, theme, worldSeed, boat != null ? boat.design.name : "boat", metres, at.x, at.y, deep ? "" : " (no deep way in found: straight off its mouth)",
            Mathf.Repeat(Mathf.Atan2(wind.x, wind.y) * Mathf.Rad2Deg, 360f), Castaway.FairWindFor);
        Debug.Log("CITY SAIL IN " + SailInSaid);
        SailingIn = false;
    }

    sealed class IslandFace : ICityIslands
    {
        readonly MadeIslands made;
        readonly PlacedIsland placed;
        readonly RaisedIsland island;
        readonly int worldSeed;

        public IslandFace(MadeIslands made, PlacedIsland placed, RaisedIsland island, int worldSeed)
        {
            this.made = made;
            this.placed = placed;
            this.island = island;
            this.worldSeed = worldSeed;
        }

        public bool Begin(int seed, string theme, out Vector2 centre, out float reach)
        {
            centre = island.plan.centre;
            reach = placed.recipe.Reach;
            return true;
        }

        public void End() { }

        public CityPlan PlanOf() => made.SitesOf(worldSeed, placed.key)?.city;

        public bool Made => island.plan.made != null;

        public bool Raised => island.Stands;

        public float Height(Vector2 world) => island.plan.Height(world);

        public IslandShape Shape => island.plan.made is MadeGround m ? m.shape : null;
        public (Color worn, Color lush) Ground => CityFacesFilled.GroundOf(island.plan.made);

        public int Key => placed.key;
    }
}
