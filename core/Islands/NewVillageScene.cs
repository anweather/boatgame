// The new village on its new home at a moment, as the kit bench can picture it (S09; tools/kit-bench/README.md, scene): key new-village:<seed>:<days since the landing>[:<crew>], a crew of NewVillageTool.Crew's. The ground is the island's own with the pads of the homes begun, its trodden places and its palms (none on what is laid, and fewer about the homes and the way as they rise: felled for these pictures only); the camp, the timber, and each home at its stage of rising (its footing, its posts, its frame, its thatch) are made here of the kit's plain parts for these pictures alone, as Unity's half that draws the huts cannot build here. The ground's own frame is the island's, moved so that none of it is below nought (Shift).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public sealed class NewVillageScene : ITestGround
{
    public const string Prefix = "new-village:";
    const float PalmsWithin = 330f, FringeWide = 0.6f;

    public readonly NewHome home;
    public readonly NewVillagePlan plan;
    public readonly VillageRising rising;
    public readonly Vector2 shift;
    readonly ISettlementGround ground;
    readonly TestPalette palette;
    HomeVillagePlan V => plan.village;

    public static NewVillageScene Of(string key)
    {
        var parts = key.Substring(Prefix.Length).Split(':');
        return new NewVillageScene(int.Parse(parts[0], CultureInfo.InvariantCulture), double.Parse(parts[1], CultureInfo.InvariantCulture), parts.Length > 2 ? parts[2].Replace('_', ' ') : "brings timber");
    }

    static NewHome Found(int seed)
    {
        IslandWorld.Current.GrowHome(true);
        return NewVillageTool.HomeOf(seed);
    }

    public NewVillageScene(int seed, double days, string crew) : this(Found(seed), null, days, crew)
    {
    }

    public NewVillageScene(NewHome home, ISettlementGround on, double days, string crew)
    {
        this.home = home;
        var deeds = NewVillageTool.Crew(crew);
        ground = on ?? NewVillage.Ground(home);
        plan = NewVillage.Lay(ground, deeds.works);
        rising = VillageRising.At(days * 1200.0, deeds, null, plan.places);
        shift = Vector2.one * (Size * 0.5f) - (V.site.middle + home.landing.shore) * 0.5f;
        var b = home.shape.recipe.biome;
        Color c(IslandGround g) => b.Look(g).colour;
        var low = c(IslandGround.Low);
        palette = new TestPalette(low * 0.85f, Color.Lerp(low, c(IslandGround.Mid), 0.5f), low, new Color(0.47f, 0.37f, 0.25f), new Color(0.6f, 0.52f, 0.38f), c(IslandGround.Beach) * 0.8f, new Color(0.5f, 0.55f, 0.45f), c(IslandGround.High), Color.white, c(IslandGround.Beach));
    }

    public string Key => "new-village";
    public float Size => 1600f;
    public float Water => 0f;
    public TestPalette Palette => palette;
    public float WaterAt(float x, float z) => Height(x, z) < 0f ? 0f : float.NegativeInfinity;
    public float Folded(float v) => v;
    public TestGroundScatter Scatter() => new();

    bool Raising(int hut) => rising.Home(hut) >= RisingStage.Ground;

    public float Height(float x, float z)
    {
        var p = new Vector2(x, z) - shift;
        foreach (var pad in V.pads)
            if (pad.pad.Outside(p) < 5f) return Raising(pad.hut) ? V.Ground(p) : ground.Height(p.x, p.y);
        return ground.Height(p.x, p.y);
    }

    public float Trodden(Vector2 p)
    {
        float most = 0f;
        void At(float outside, float share) => most = Mathf.Max(most, Mathf.Clamp01(1f - outside / FringeWide) * share);
        At((p - plan.camp.fire).magnitude - 3.2f, 0.9f);
        foreach (var h in V.huts)
            if (Raising(h.index)) At(h.Outside(p) - 0.7f, 1f);
        bool begun = rising.things[0].Begun;
        foreach (var w in V.ways)
        {
            bool worn = w.hut >= 0 ? Raising(w.hut) : w.kind is HomeWayKind.Landing ? begun : w.kind is HomeWayKind.Work or HomeWayKind.Shed && rising.PeopleHoused > 12;
            if (worn) At(w.Distance(p) - w.wide * 0.5f, 0.6f + 0.4f * w.worn);
        }
        if (begun) At((p - V.site.middle).magnitude - 5.5f, 0.95f);
        return most;
    }

    public TestLook Look(float x, float z, float height, float slope, float hollow)
    {
        var p = new Vector2(x, z) - shift;
        float bare = Trodden(p);
        var g = home.shape.GroundAt(p);
        float sand = g == IslandGround.Beach || height < 2f ? 1f : 0f;
        if (height < 0.12f) return new TestLook(0f, height > -0.4f ? 1f : 0f, 0f, 0f, 0f, sand: height > -0.4f ? 0f : 1f);
        var look = g is IslandGround.High or IslandGround.Cliff ? SettlementLooks.Of(g) : default;
        if (g == IslandGround.Road) bare = Mathf.Max(bare, 0.85f);
        float keep = 1f - bare;
        return new TestLook(0f, 0f, 0f, bare * (1f - sand * 0.7f), look.lush + 0.5f + 0.5f * TestGround.Noise(x / 9f, z / 9f, 9601), 0f, look.rock * keep, 0f, sand * (1f - bare * 0.3f));
    }

    static KitRecipe Recipe(string what, int seed) => new("plain", what, BuildingRole.PoorHouse, false, 1f, 1f, seed);

    static Vector3 Flat(Vector2 p, float y) => new(p.x, y, p.y);

    float Natural(Vector2 p) => ground.Height(p.x, p.y);

    public KitMesh Near()
    {
        var mesh = new KitMesh();
        foreach (var h in V.huts) Home(mesh, h, rising.Home(h.index));
        Camp(mesh);
        Pieces(mesh);
        var standing = V.Yard().Where(t => t.home >= 0 && rising.Home(t.home) == RisingStage.Whole);
        ThingPieces.Yard(mesh, standing, V.Ground, V.site.seed);
        Moved(mesh);
        return mesh;
    }

    public IEnumerable<GrownPalm> Palms()
    {
        var middle = (V.site.middle + home.landing.shore) * 0.5f;
        var growth = IslandGrowth.For(home.shape, home.sites, home.worldSeed, WorldSites.WeatherFrom(home.worldSeed));
        foreach (var tile in growth.Near(middle, PalmsWithin))
            foreach (var palm in tile.palms)
                if ((palm.Foot - middle).magnitude < PalmsWithin && Clear(palm.Foot) && !Felled(palm.Foot))
                    yield return new GrownPalm { foot = palm.foot + Flat(shift, 0f), height = palm.height, lean = palm.lean, leanTurn = palm.leanTurn, coastal = palm.coastal };
    }

    public IEnumerable<(Vector3 foot, float high, bool sitting, float turn, int seed)> People()
    {
        var on = rising.things.Find(t => t.kind == RisingKind.Home && t.Begun && !t.Whole);
        int n = 0;
        foreach (var s in plan.camp.Sleepers())
        {
            if (!rising.Landed(s.hut)) continue;
            int k = n++;
            float U(int salt) => 0.5f + 0.5f * TestGround.Hash(k, salt, 9641);
            Vector2 at, look;
            bool sits = false;
            if (rising.Housed(s.hut))
            {
                var h = V.huts[s.hut];
                bool out_ = k % 3 != 0;
                at = out_ ? h.DoorOut + h.Front * (0.8f + 2f * U(1)) + h.Across * (3f * U(2) - 1.5f) : V.site.middle + HomeVillageSite.Compass(k * 47f) * 3.4f;
                look = out_ ? h.at : V.site.middle;
                sits = !out_;
            }
            else if (on != null && s.age == HomeAge.Grown)
            {
                var h = V.huts[on.which];
                at = h.at + HomeVillageSite.Compass(h.doorTo + k * 53f) * (Mathf.Max(h.wide, h.deep) * 0.5f + 0.7f + U(1));
                look = h.at;
            }
            else if (k % 4 == 3)
            {
                var stack = plan.camp.stacks[k / 4 % plan.camp.stacks.Count];
                at = stack.at + (stack.at - plan.camp.fire).normalized * 1.1f;
                look = stack.at;
            }
            else
            {
                at = plan.camp.fire + HomeVillageSite.Compass(k * 360f / 14f + 12f * U(1)) * (2.7f + 0.9f * U(2));
                look = plan.camp.fire;
                sits = k % 5 != 1;
            }
            var d = look - at;
            yield return (Flat(at + shift, V.Ground(at)), s.age == HomeAge.Child ? 1.15f : s.age == HomeAge.Old ? 1.58f : 1.72f, sits, Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg, k);
        }
    }

    public bool Stands(Vector2 p) => Clear(p) && !Felled(p);

    bool Felled(Vector2 p)
    {
        if (!rising.things[0].Begun) return false;
        float home = Mathf.Clamp01(1.6f - (p - V.site.middle).magnitude / 60f), way = Mathf.Clamp01(1.5f - HomeWay.Segment(p, V.site.middle, this.home.landing.shore) / 12f);
        float share = Mathf.Max(home, way) * (0.62f + 0.3f * rising.PeopleHoused / 24f);
        return 0.5f + 0.5f * TestGround.Hash(Mathf.RoundToInt(p.x * 7f), Mathf.RoundToInt(p.y * 7f), 9631) < share;
    }

    bool Clear(Vector2 p)
    {
        foreach (var h in V.huts)
            if (h.Outside(p) < 3f) return false;
        foreach (var w in V.ways)
            if (w.Distance(p) < 1.6f) return false;
        foreach (var piece in V.pieces)
            if (piece.keep > 0f && piece.Outside(p) < 1.5f) return false;
        foreach (var s in V.shore)
            if (s.Outside(p) < 1f) return false;
        return (p - plan.camp.fire).magnitude > NewCamp.Round && (p - V.site.middle).magnitude > 8f;
    }

    void Moved(KitMesh mesh)
    {
        var by = Flat(shift, 0f);
        foreach (var s in mesh.skins)
            for (int i = 0; i < s.vertices.Count; i++) s.vertices[i] += by;
        for (int i = 0; i < mesh.thatch.vertices.Count; i++) mesh.thatch.vertices[i] += by;
    }

    void Home(KitMesh mesh, HomeHut h, RisingStage stage)
    {
        if (stage == RisingStage.NotBegun) return;
        var r = Recipe(h.name, h.index);
        var turn = Quaternion.Euler(0f, h.doorTo, 0f);
        var origin = Flat(h.at, h.floor);
        if (stage is RisingStage.Timber or RisingStage.Ground) Logs(r, new Vector3(h.wide * 0.5f + 1.2f, Natural(h.World(new Vector2(h.wide * 0.5f + 1.2f, 0f))) - h.floor, 0f), 7, 3.2f, h.index);
        if (stage >= RisingStage.Ground)
        {
            float under = V.Ground(h.at) - h.floor;
            if (h.Round) KitParts.RoundFloor(r, CityLooks.Rubble, Vector3.up * (h.groundLow - h.floor - 0.15f), h.Radius + 0.25f, h.floor - h.groundLow + 0.15f);
            var posts = Posts(h);
            foreach (var p in posts)
            {
                float foot = V.Ground(h.World(p)) - h.floor - 0.2f, top = h.wall;
                if (stage == RisingStage.Ground)
                {
                    if (!h.Round) KitParts.Post(r, CityLooks.Pole, new Vector3(p.x, foot, p.y), 0.7f, 0.06f);
                    continue;
                }
                KitParts.Post(r, CityLooks.Pole, new Vector3(p.x, foot, p.y), top - foot, 0.14f);
            }
            if (!h.Round && h.form != HomeForm.Shed && stage >= RisingStage.Frame) KitParts.Decking(r, CityLooks.WornPlank, new Vector3(-h.wide * 0.5f, -0.08f, -h.deep * 0.5f), h.wide, h.deep, 0.07f, 0.24f, true);
            if (stage >= RisingStage.Frame) Frame(r, h, posts);
            if (stage >= RisingStage.Roof) Roof(r, h);
            if (stage == RisingStage.Whole && h.form != HomeForm.Shed) Walls(r, h);
            if (h.raise == HomeRaise.Stilts && stage >= RisingStage.Frame) KitParts.Beam(r, CityLooks.Log, new Vector3(0f, -0.05f, h.deep * 0.5f), new Vector3(h.Local(h.stepFoot).x, h.stepFootHigh - h.floor, h.Local(h.stepFoot).y), 0.26f);
        }
        mesh.Add(r, origin, turn);
    }

    static List<Vector2> Posts(HomeHut h)
    {
        var posts = new List<Vector2>();
        if (h.Round)
        {
            for (int k = 0; k < 12; k++)
            {
                float a = (k + 0.5f) * 30f * Mathf.Deg2Rad;
                posts.Add(new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * (h.Radius - 0.08f));
            }
            return posts;
        }
        float w = h.wide * 0.5f - 0.08f, d = h.deep * 0.5f - 0.08f;
        int n = Mathf.Max(2, Mathf.RoundToInt(h.wide / 1.6f)), m = Mathf.Max(2, Mathf.RoundToInt(h.deep / 1.6f));
        for (int i = 0; i <= n; i++)
            for (int j = 0; j <= m; j++)
                if (i == 0 || j == 0 || i == n || j == m) posts.Add(new Vector2(Mathf.Lerp(-w, w, i / (float)n), Mathf.Lerp(-d, d, j / (float)m)));
        return posts;
    }

    static void Frame(KitRecipe r, HomeHut h, List<Vector2> posts)
    {
        float wall = h.wall, peak = h.peak;
        if (h.Round)
        {
            for (int k = 0; k < posts.Count; k++)
            {
                var a = posts[k];
                var b = posts[(k + 1) % posts.Count];
                KitParts.Beam(r, CityLooks.Pole, new Vector3(a.x, wall, a.y), new Vector3(b.x, wall, b.y), 0.1f);
                KitParts.Beam(r, CityLooks.Pole, new Vector3(a.x * 1.12f, wall - 0.12f, a.y * 1.12f), new Vector3(0f, peak - 0.1f, 0f), 0.08f);
            }
            return;
        }
        float w = h.wide * 0.5f, d = h.deep * 0.5f, ridge = Ridge(h);
        bool along = h.wide >= h.deep;
        Vector3 P(float l, float y, float a) => along ? new Vector3(l, y, a) : new Vector3(a, y, l);
        float lng = along ? w : d, wide = along ? d : w;
        for (int s = -1; s <= 1; s += 2)
        {
            KitParts.Beam(r, CityLooks.Pole, P(-lng, wall, s * wide), P(lng, wall, s * wide), 0.11f);
            KitParts.Beam(r, CityLooks.Pole, P(s * lng, wall, -wide), P(s * lng, wall, wide), 0.11f);
        }
        KitParts.Beam(r, CityLooks.Log, P(-ridge, peak - 0.12f, 0f), P(ridge, peak - 0.12f, 0f), 0.13f);
        int n = Mathf.Max(2, Mathf.RoundToInt(2f * ridge / 0.9f));
        for (int k = 0; k <= n; k++)
            for (int s = -1; s <= 1; s += 2)
                KitParts.Beam(r, CityLooks.Pole, P(Mathf.Lerp(-ridge, ridge, k / (float)n), h.eaves, s * (wide + 0.35f)), P(Mathf.Lerp(-ridge, ridge, k / (float)n), peak - 0.12f, 0f), 0.08f);
        for (int e = -1; e <= 1; e += 2)
            for (int s = -1; s <= 1; s += 2) KitParts.Beam(r, CityLooks.Pole, P(e * lng, wall, s * wide), P(e * ridge, peak - 0.12f, 0f), 0.08f);
    }

    static float Ridge(HomeHut h) => Mathf.Max(0.4f, Mathf.Abs(h.wide - h.deep) * 0.5f + 0.5f);

    static void Roof(KitRecipe r, HomeHut h)
    {
        const float over = 0.55f, thick = 0.26f;
        if (h.Round)
        {
            float reach = h.Radius + 0.6f, rise = h.peak - h.eaves;
            const int courses = 7;
            for (int k = 0; k < courses; k++)
            {
                float f = k / (float)courses, low = h.eaves + rise * f, round = reach * (1f - f) + 0.12f;
                KitParts.Pitch(r, k % 3 == 1 ? CityLooks.OldThatch : CityLooks.Thatch, new Vector3(0f, low - 0.05f, 0f), 2f * round, 2f * round, rise * (1f - f) * (k == courses - 1 ? 1.25f : 0.97f) + 0.1f, true);
            }
            return;
        }
        bool along = h.wide >= h.deep;
        float lng = (along ? h.wide : h.deep) * 0.5f + over, wide = (along ? h.deep : h.wide) * 0.5f + over, ridge = Ridge(h), high = h.peak - h.eaves;
        var slope = new Vector2(wide, high);
        float run = slope.magnitude, pitch = Mathf.Atan2(high, wide) * Mathf.Rad2Deg;
        const int strips = 6;
        for (int s = -1; s <= 1; s += 2)
            for (int k = 0; k < strips; k++)
            {
                float f = (k + 0.5f) / strips, half = Mathf.Lerp(lng, ridge, f) + 0.12f;
                var at = new Vector3(0f, h.eaves + high * f + 0.03f, s * wide * (1f - f));
                var turn = Quaternion.Euler(s * (pitch - 4f), 0f, 0f);
                if (!along) { at = new Vector3(at.z, at.y, 0f); turn = Quaternion.Euler(0f, 90f, 0f) * turn; }
                Slab(r, k, at, new Vector3(2f * half, thick, run / strips * 1.35f), turn);
            }
        float endRun = new Vector2(lng - ridge, high).magnitude, endPitch = Mathf.Atan2(high, lng - ridge) * Mathf.Rad2Deg;
        for (int e = -1; e <= 1; e += 2)
            for (int k = 0; k < strips; k++)
            {
                float f = (k + 0.5f) / strips, half = wide * (1f - f) + 0.1f;
                var at = new Vector3(e * Mathf.Lerp(lng, ridge, f), h.eaves + high * f + 0.03f, 0f);
                var turn = Quaternion.Euler(0f, 90f, 0f) * Quaternion.Euler(e * (endPitch - 4f), 0f, 0f);
                if (!along) { at = new Vector3(0f, at.y, -at.x); turn = Quaternion.Euler(0f, 90f, 0f) * turn; }
                Slab(r, k + 1, at, new Vector3(2f * half, thick, endRun / strips * 1.35f), turn);
            }
        var a = along ? new Vector3(-ridge - 0.2f, h.peak + 0.05f, 0f) : new Vector3(0f, h.peak + 0.05f, -ridge - 0.2f);
        KitParts.Beam(r, CityLooks.OldThatch, a, new Vector3(-a.x, a.y, -a.z), 0.34f);
    }

    static void Slab(KitRecipe r, int k, Vector3 at, Vector3 size, Quaternion turn)
    {
        string look = k % 3 == 1 ? CityLooks.OldThatch : CityLooks.Thatch;
        r.Begin(KitPart.Pitch, look);
        r.Add(SolidShape.Box, look, at, size, turn);
    }

    static void Walls(KitRecipe r, HomeHut h)
    {
        const float door = 0.5f;
        string look = h.walls == HomeWalls.Reed ? CityLooks.Mat : CityLooks.Plait;
        r.Begin(KitPart.Panel, look);
        if (h.Round)
        {
            const int n = 28;
            for (int k = 0; k < n; k++)
            {
                float a = (k + 0.5f) * 360f / n;
                if (Mathf.Abs(Mathf.DeltaAngle(a, 0f)) * Mathf.Deg2Rad * h.Radius < door + 0.05f) continue;
                var turn = Quaternion.Euler(0f, a, 0f);
                r.Add(SolidShape.Box, look, turn * new Vector3(0f, h.wall * 0.5f, h.Radius), new Vector3(2f * Mathf.PI * h.Radius / n + 0.05f, h.wall, 0.08f), turn);
            }
            r.Add(SolidShape.Box, CityLooks.Opening, new Vector3(0f, h.wall * 0.45f, h.Radius - 0.5f), new Vector3(2f * door, h.wall * 0.9f, 0.02f), Quaternion.identity);
            return;
        }
        float w = h.wide * 0.5f, d = h.deep * 0.5f;
        void Wall(Vector3 lo, Vector3 hi) => r.Box(look, lo, hi);
        Wall(new Vector3(-w, 0f, -d), new Vector3(w, h.wall, -d + 0.07f));
        Wall(new Vector3(-w, 0f, -d), new Vector3(-w + 0.07f, h.wall, d));
        Wall(new Vector3(w - 0.07f, 0f, -d), new Vector3(w, h.wall, d));
        Wall(new Vector3(-w, 0f, d - 0.07f), new Vector3(-door, h.wall, d));
        Wall(new Vector3(door, 0f, d - 0.07f), new Vector3(w, h.wall, d));
        r.Box(CityLooks.Opening, new Vector3(-door, 0f, d - 0.5f), new Vector3(door, h.wall, d - 0.48f));
    }

    static void Logs(KitRecipe r, Vector3 at, int count, float lng, int seed)
    {
        for (int k = 0; k < count; k++)
        {
            int row = k < 4 ? 0 : k < 7 ? 1 : 2;
            float x = (k - (row == 0 ? 1.5f : row == 1 ? 5f : 7.5f)) * 0.24f, y = 0.11f + row * 0.2f, off = 0.25f * TestGround.Hash(seed, k, 9621);
            KitParts.Beam(r, CityLooks.Log, at + new Vector3(x, y, -lng * 0.5f + off), at + new Vector3(x, y, lng * 0.5f + off), 0.2f);
        }
    }

    void Camp(KitMesh mesh)
    {
        var camp = plan.camp;
        if (rising.FireLit)
        {
            Fire(mesh, camp.fire, Natural(camp.fire), 1f, rising.SmokeOverTheCamp);
            var seats = Recipe("seats", 3);
            foreach (var s in camp.seats)
            {
                var along = (s - camp.fire).normalized;
                var side = new Vector2(along.y, -along.x) * 0.8f;
                KitParts.Beam(seats, CityLooks.OldLog, Flat(s - side, Natural(s - side) + 0.15f), Flat(s + side, Natural(s + side) + 0.15f), 0.3f);
            }
            mesh.Add(seats, Vector3.zero, Quaternion.identity);
        }
        for (int k = 0; k < camp.sails.Count; k++)
        {
            int under = rising.Under(camp.sails[k].huts[0]);
            if (rising.SailUp(under)) Sail(mesh, camp.sails[k], k);
        }
        if (rising.PeopleHoused < rising.PeopleAshore)
            foreach (var s in camp.stacks)
                if (rising.deeds.Saved(s.thing)) Stack(mesh, s);
        if (rising.pile > 0)
        {
            var r = Recipe("timber", 5);
            Logs(r, Vector3.zero, Mathf.Min(rising.pile * 2, 9), 3f, 11);
            mesh.Add(r, Flat(camp.timber, Natural(camp.timber)), Quaternion.Euler(0f, camp.facing, 0f));
        }
        foreach (var s in V.shore)
            if (s.kind == HomeShoreKind.Canoe ? s.hut < 0 || Raising(s.hut) : rising.PeopleHoused > 0) Shore(mesh, s);
    }

    void Sail(KitMesh mesh, CampSail s, int seed)
    {
        var r = Recipe("a sail over two spars", seed);
        Vector3 On(Vector2 p, float up) => Flat(p, Natural(p) + up);
        Vector3 left = On(s.Spar(-1), s.high), right = On(s.Spar(1), s.high), leftLow = On(s.Peg(-1), s.low), rightLow = On(s.Peg(1), s.low);
        foreach (int side in new[] { -1, 1 })
        {
            KitParts.Beam(r, CityLooks.Pole, On(s.Spar(side), -0.25f), On(s.Spar(side), s.high + 0.45f), 0.1f);
            var peg = s.World(side * (s.wide * 0.5f + 0.7f), s.deep * 0.5f + 1.1f);
            KitParts.Beam(r, CityLooks.Rope, On(s.Spar(side), s.high), On(peg, 0.05f), 0.025f);
            KitParts.Beam(r, CityLooks.Pole, On(s.Peg(side), -0.2f), On(s.Peg(side), s.low + 0.12f), 0.06f);
        }
        const int rows = 5, columns = 6;
        r.Begin(KitPart.Panel, CityLooks.SailLook);
        Vector3 Cloth(float u, float v)
        {
            var p = Vector3.Lerp(Vector3.Lerp(left, right, u), Vector3.Lerp(leftLow, rightLow, u), v);
            return p + Vector3.down * (0.3f * Mathf.Sin(Mathf.PI * u) * (1f - 0.5f * v) * Mathf.Sin(Mathf.PI * (0.25f + 0.6f * v)));
        }
        for (int i = 0; i < columns; i++)
            for (int j = 0; j < rows; j++)
            {
                Vector3 a = Cloth(i / (float)columns, j / (float)rows), b = Cloth((i + 1f) / columns, j / (float)rows), c = Cloth(i / (float)columns, (j + 1f) / rows), d = Cloth((i + 1f) / columns, (j + 1f) / rows);
                Vector3 along = (b - a + d - c) * 0.5f, down = (c - a + d - b) * 0.5f;
                r.Add(SolidShape.Box, CityLooks.SailLook, (a + b + c + d) * 0.25f, new Vector3(along.magnitude + 0.03f, 0.02f, down.magnitude + 0.03f), Quaternion.LookRotation(down.normalized, Vector3.Cross(down, along).normalized));
            }
        foreach (var p in s.sleepers) Mat(r, p);
        mesh.Add(r, Vector3.zero, Quaternion.identity);
    }

    void Mat(KitRecipe r, CampSleeper p)
    {
        r.Begin(KitPart.Panel, CityLooks.Plait);
        var ahead = HomeVillageSite.Compass(p.facing);
        float front = Natural(p.at + ahead * 0.8f), back = Natural(p.at - ahead * 0.8f);
        r.Add(SolidShape.Box, CityLooks.Plait, Flat(p.at, (front + back) * 0.5f + 0.04f), new Vector3(0.56f, 0.03f, p.age == HomeAge.Child ? 1.4f : 1.85f), Quaternion.Euler(-Mathf.Atan2(front - back, 1.6f) * Mathf.Rad2Deg, p.facing, 0f));
    }

    void Stack(KitMesh mesh, CampStack s)
    {
        var r = Recipe("what was saved", (int)s.thing);
        void Box(string look, Vector3 lo, Vector3 hi) => r.Box(look, lo, hi);
        switch (s.thing)
        {
            case SavedThing.Chest:
                Box(CityLooks.OldPlank, new Vector3(-0.45f, 0f, -0.28f), new Vector3(0.45f, 0.42f, 0.28f));
                Box(CityLooks.WornPlank, new Vector3(-0.48f, 0.42f, -0.31f), new Vector3(0.48f, 0.5f, 0.31f));
                break;
            case SavedThing.Nets:
                for (int k = 0; k < 5; k++) r.Add(SolidShape.Dome, CityLooks.Net, new Vector3((k % 3 - 1) * 0.35f, 0.14f + 0.12f * (k / 3), (k / 3 - 0.5f) * 0.4f), new Vector3(0.75f, 0.32f, 0.6f), Quaternion.Euler(0f, k * 40f, 0f));
                break;
            case SavedThing.Loom:
                for (int e = -1; e <= 1; e += 2) KitParts.Post(r, CityLooks.Pole, new Vector3(e * 0.75f, 0f, 0f), 1.5f, 0.08f);
                KitParts.Beam(r, CityLooks.Pole, new Vector3(-0.8f, 1.4f, 0f), new Vector3(0.8f, 1.4f, 0f), 0.08f);
                KitParts.Beam(r, CityLooks.Pole, new Vector3(-0.8f, 0.4f, 0f), new Vector3(0.8f, 0.4f, 0f), 0.08f);
                Box(CityLooks.SailLook, new Vector3(-0.55f, 0.42f, -0.01f), new Vector3(0.55f, 0.95f, 0.01f));
                break;
            case SavedThing.Cloth:
                for (int k = 0; k < 4; k++) KitParts.Beam(r, CityLooks.SailLook, new Vector3(-0.5f, 0.12f + 0.2f * (k / 2), (k % 2 - 0.5f) * 0.26f), new Vector3(0.5f, 0.12f + 0.2f * (k / 2), (k % 2 - 0.5f) * 0.26f), 0.23f);
                break;
            default:
                for (int k = 0; k < 6; k++) r.Add(SolidShape.Round, s.thing == SavedThing.Food ? CityLooks.OldPlait : CityLooks.Mat, new Vector3((k % 3 - 1) * 0.42f, 0.17f, (k / 3 - 0.5f) * 0.44f), new Vector3(0.38f, 0.34f + 0.08f * (k % 2), 0.38f), Quaternion.identity);
                break;
        }
        mesh.Add(r, Flat(s.at, Natural(s.at)), Quaternion.Euler(0f, s.turn, 0f));
    }

    static void Fire(KitMesh mesh, Vector2 at, float y, float size, bool burning)
    {
        var r = Recipe("fire", 2);
        r.Begin(KitPart.Footing, CityLooks.Stone);
        for (int k = 0; k < 11; k++)
        {
            float a = k * 32.7f * Mathf.Deg2Rad;
            r.Add(SolidShape.Smooth, CityLooks.Stone, new Vector3(Mathf.Cos(a), 0.1f, Mathf.Sin(a)) * (0.8f * size) + Vector3.up * 0.04f, new Vector3(0.34f, 0.24f, 0.28f), Quaternion.Euler(0f, k * 51f, 0f));
        }
        r.Add(SolidShape.Smooth, CityLooks.Soot, Vector3.up * 0.03f, new Vector3(1.3f, 0.05f, 1.3f) * size, Quaternion.identity);
        for (int k = 0; k < 5; k++) KitParts.Beam(r, CityLooks.OldLog, Quaternion.Euler(0f, k * 72f, 0f) * new Vector3(0f, 0.06f, 0.65f), new Vector3(0f, 0.42f, 0f), 0.11f);
        if (burning)
            for (int k = 0; k < 7; k++) r.Add(SolidShape.Cone, CityLooks.Ember, new Vector3(0.16f * Mathf.Cos(k * 2.4f), 0.3f + 0.06f * (k % 3), 0.16f * Mathf.Sin(k * 2.4f)), new Vector3(0.24f, 0.5f + 0.12f * (k % 3), 0.24f), Quaternion.Euler(0f, k * 40f, 0f));
        mesh.Add(r, Flat(at, y), Quaternion.identity);
    }

    void Shore(KitMesh mesh, HomeShore s)
    {
        var r = Recipe(s.name, 1);
        float half = s.lng * 0.5f;
        if (s.kind == HomeShoreKind.Canoe)
        {
            const int n = 9;
            for (int k = 0; k < n; k++)
            {
                float a = -1f + 2f * k / n, b = -1f + 2f * (k + 1f) / n, m = (a + b) * 0.5f, wide = 0.62f * Mathf.Sqrt(Mathf.Max(0.05f, 1f - m * m)), lift = 0.26f + 0.32f * m * m * m * m;
                r.Begin(KitPart.Plank, CityLooks.OldLog);
                r.Add(SolidShape.Box, CityLooks.OldLog, new Vector3(0f, lift, m * half), new Vector3(wide, 0.4f, (b - a) * half + 0.05f), Quaternion.identity);
                if (!s.upturned && Mathf.Abs(m) < 0.75f) r.Add(SolidShape.Box, CityLooks.Opening, new Vector3(0f, lift + 0.2f, m * half), new Vector3(wide - 0.12f, 0.02f, (b - a) * half + 0.05f), Quaternion.identity);
            }
            if (!s.upturned)
            {
                KitParts.Beam(r, CityLooks.Log, new Vector3(1.6f, 0.18f, -half * 0.55f), new Vector3(1.6f, 0.18f, half * 0.55f), 0.2f);
                foreach (float z in new[] { -0.3f, 0.3f }) KitParts.Beam(r, CityLooks.Pole, new Vector3(-0.3f, 0.52f, z * half), new Vector3(1.62f, 0.3f, z * half), 0.07f);
            }
        }
        else if (s.kind == HomeShoreKind.NetRack)
        {
            for (int k = -1; k <= 1; k++) KitParts.Post(r, CityLooks.Pole, new Vector3(0f, -0.2f, k * half), 1.8f, 0.09f);
            KitParts.Beam(r, CityLooks.Pole, new Vector3(0f, 1.5f, -half - 0.2f), new Vector3(0f, 1.5f, half + 0.2f), 0.08f);
            r.Box(CityLooks.Net, new Vector3(-0.02f, 0.45f, -half + 0.2f), new Vector3(0.02f, 1.5f, half - 0.3f));
        }
        else
            for (int k = 0; k < 7; k++) r.Add(SolidShape.Smooth, CityLooks.Log, new Vector3(0.3f * Mathf.Cos(k * 2.4f), 0.1f + 0.1f * (k % 2), 0.3f * Mathf.Sin(k * 2.4f)), Vector3.one * 0.22f, Quaternion.identity);
        var ahead = s.Along * half;
        float tilt = -Mathf.Atan2(V.Ground(s.at + ahead) - V.Ground(s.at - ahead), s.lng) * Mathf.Rad2Deg;
        mesh.Add(r, Flat(s.at, (V.Ground(s.at + ahead) + V.Ground(s.at - ahead)) * 0.5f), Quaternion.Euler(tilt, s.turn, 0f));
    }

    void Pieces(KitMesh mesh)
    {
        bool commons = rising.things[0].Whole, housed = rising.PeopleHoused > 0;
        foreach (var p in V.pieces)
        {
            var r = Recipe(p.name, (int)p.kind);
            float y = V.Ground(p.at);
            switch (p.kind)
            {
                case HomePieceKind.Fire when rising.things[0].Begun:
                    Fire(mesh, p.at, y, 1.15f, housed);
                    continue;
                case HomePieceKind.Seat when commons:
                    KitParts.Beam(r, CityLooks.OldLog, new Vector3(0f, 0.17f, -p.half.y), new Vector3(0f, 0.17f, p.half.y), 0.34f);
                    break;
                case HomePieceKind.AskBoard when commons:
                    for (int e = -1; e <= 1; e += 2) KitParts.Post(r, CityLooks.Pole, new Vector3(e * 0.8f, -0.3f, 0f), 2.3f, 0.12f);
                    r.Box(CityLooks.WornPlank, new Vector3(-0.85f, 0.8f, -0.03f), new Vector3(0.85f, 1.75f, 0.03f));
                    break;
                case HomePieceKind.Stall when commons:
                    Shelter(r, p.half, 2.1f);
                    r.Box(CityLooks.WornPlank, new Vector3(-p.half.x, 0.75f, p.half.y - 0.5f), new Vector3(p.half.x, 0.82f, p.half.y));
                    break;
                case HomePieceKind.Shelter when rising.Thing(RisingKind.LoomShelter).Whole:
                    Shelter(r, p.half - Vector2.one * 0.4f, 2.3f);
                    break;
                case HomePieceKind.Gong or HomePieceKind.TorchRack when housed:
                    for (int e = -1; e <= 1; e += 2) KitParts.Post(r, CityLooks.Pole, p.half.x > p.half.y ? new Vector3(e * p.half.x, -0.2f, 0f) : new Vector3(0f, -0.2f, e * p.half.y), 1.9f, 0.1f);
                    KitParts.Beam(r, CityLooks.Pole, p.half.x > p.half.y ? new Vector3(-p.half.x, 1.6f, 0f) : new Vector3(0f, 1.6f, -p.half.y), p.half.x > p.half.y ? new Vector3(p.half.x, 1.6f, 0f) : new Vector3(0f, 1.6f, p.half.y), 0.09f);
                    break;
                default:
                    continue;
            }
            mesh.Add(r, Flat(p.at, y), Quaternion.Euler(0f, p.turn, 0f));
        }
    }

    static void Shelter(KitRecipe r, Vector2 half, float high)
    {
        foreach (int a in new[] { -1, 1 })
            foreach (int b in new[] { -1, 1 }) KitParts.Post(r, CityLooks.Pole, new Vector3(a * half.x, -0.4f, b * half.y), high + 0.4f, 0.12f);
        for (int s = -1; s <= 1; s += 2) Slab(r, s, new Vector3(0f, high + 0.35f, s * half.y * 0.55f), new Vector3(2f * half.x + 0.8f, 0.2f, half.y * 1.5f), Quaternion.Euler(s * 32f, 0f, 0f));
        KitParts.Beam(r, CityLooks.OldThatch, new Vector3(-half.x - 0.4f, high + 0.35f + half.y * 0.4f, 0f), new Vector3(half.x + 0.4f, high + 0.35f + half.y * 0.4f, 0f), 0.28f);
    }
}
