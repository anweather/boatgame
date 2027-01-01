// A made island and what is before each eye on it, written for bench.mjs.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public static class Scene
{
    public static bool Shown, Whole;
    public static float Rained, RainedSide = -1f;
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static string Fall;

    public sealed class Subject
    {
        public IslandPlan plan;
        public RaisedIsland island;
        public List<Stand> stands;
        public Func<string, (Vector3 eye, Vector3 at)> eyes;
        public Eyes own;
        public FallsShape falls;
        public string kind;
        public IslandShape shape;
        public IslandSites sites;
        public string lamps, stuffs;
    }

    public static void Write(string folder, int seed, PlacedIsland placed, string[] asked, View view, bool plants, Film film = null)
    {
        var clock = System.Diagnostics.Stopwatch.StartNew();
        IslandPlantsSwitch.On = plants;
        DinosaurSwitch.On = plants;
        WildWoods.Settles = DinosaurIsle.Settle;
        var source = MadeIslands.Use();
        source.Only = placed.key;
        source.rivered = IslandWorld.Current.RiversToFollow = PlaceScene.River;
        MadeIslands.Planted = film != null ? LegendIsle.KeepTheLedge : null;
        var into = new List<IslandPlan>();
        source.In(seed, placed.i, placed.j, into);
        var plan = into[0];
        var sites = source.SitesOf(seed, placed.key);
        var ground = HomesLand.Under(plan.made);
        var island = new RaisedIsland(plan, seed);
        foreach (var step in RaisingStep.ByMake)
        {
            double from = clock.Elapsed.TotalSeconds;
            step.Make(island);
            if (GorgeSwitch.On && clock.Elapsed.TotalSeconds - from > 0.3) Console.WriteLine($"{step.GetType().Name} {clock.Elapsed.TotalSeconds - from:0.0} s");
        }
        MadeWhole.Fill(island);
        double made = clock.Elapsed.TotalSeconds;
        if (GorgeSwitch.On) Console.WriteLine($"island made {made:0.0} s");
        var growth = IslandGrowth.For(ground.shape, sites, seed, GroundLayers.WeatherFrom(seed), ground);
        var stands = Stands.Today(island);
        var eyes = new Eyes(plan, growth, island, stands, view.sunWay) { also = name => StreamsSeen.Eye(ground.shape, p => plan.Height(plan.centre + p), name) };
        film?.Begin(seed, placed, ground.shape, sites, island, view);
        Written(folder, seed, new Subject { plan = plan, island = island, stands = stands, eyes = name => StoneEyes.Is(name) ? StoneEyes.Eye(name, island) : FeetEyes.Is(name) ? FeetEyes.Eye(name, island) : name[0] == '@' ? RiverLaid.Told(name) : plan.made is BrookGround brook && name[0] == 'k' && char.IsDigit(name[1]) ? RiverLaid.Eye(name, brook.land) : RiverGround.In(plan.made) is { } river && RiverLaid.Is(name) ? RiverLaid.Eye(name, river.land) : eyes.Of(name), own = eyes, kind = ground.shape.recipe.biome.id, shape = ground.shape, sites = sites }, asked, view, clock, made, film);
    }

    public static void Written(string folder, int seed, Subject of, string[] asked, View view, System.Diagnostics.Stopwatch clock, double made, Film film = null)
    {
        var plan = of.plan;
        var island = of.island;
        var stands = of.stands;
        var named = of.eyes;
        of.eyes = name => name[0] == '@' ? RiverLaid.Told(name) : named(name);
        var roads = view.paving != null ? PavingScene.Laid(folder, of, view, asked) : null;
        if (roads != null) of.eyes = roads.Eye;
        var ships = view.city != null && of.sites?.city?.ships != null ? new ShipsStood(folder, of, view, asked) : null;
        var city = view.city != null && ships == null ? new CityLaid(folder, of, of.shape, of.sites, view, asked) : null;
        if (island.Of<UnderfootStep.Made>().bits is { } bits)
            foreach (var where in asked.Select(a => FarScene.Eye(a, of.plan, of.eyes).Item1).Select(e => new Vector2(e.x, e.z)).Distinct())
            {
                var lying = new Stand("Underfoot", (bits.Round(where), UnderfootBits.Reach * 2f)) { foot = 1f, tint = new Vector4(0f, 0f, 1f, 1f), alike = true, leafed = true, near = new Vector3(where.x, 0f, where.y) };
                lying.places.Add(Matrix4x4.TRS(Vector3.zero, Quaternion.identity, Vector3.one));
                if (lying.levels[0].shape.tris.Count > 0) stands.Add(lying);
            }
        var json = new StringBuilder("{");
        void Field(string name, string value) => json.Append(json.Length > 1 ? "," : "").Append('"').Append(name).Append("\":").Append(value);
        string N(params float[] v) => "[" + string.Join(",", v.Select(x => x.ToString("G9", Inv))) + "]";

        StoneEyes.Listed(island);
        int n = island.n;
        var corners = new List<float>(n * n * 22);
        for (int k = 0; k < n * n; k++) Corner(corners, island.verts[k], island.normals[k], island.colors[k], island.looks != null ? island.looks[k] : Vector4.zero, island.overs != null ? island.overs[k] : Vector4.zero, Vector4.zero);
        var tris = new List<int>();
        var stood = Shown && asked.Length > 0 && film == null && view.animals == null && view.beasts == null ? of.eyes(asked[0]).eye : (Vector3?)null;
        var behind = stood is { } here ? new BehindHills(island.Of<LandShownStep.Made>().hills.near, here) : null;
        int At(LandLevels square) => stood is not { } eye ? 0 : behind.Hides(square.lo, square.hi) ? -1 : square.At(square.Away(eye), 0);
        if (behind != null && island.Of<GroundStep.Made>().squares is { } squares)
            foreach (var square in squares)
            {
                if (At(square) is not (>= 0 and var l)) continue;
                foreach (int t in square.levels[l].tris) tris.Add(square.levels[l].corners[t]);
            }
        else tris.AddRange(island.Of<GroundStep.Made>().tris);
        if (island.Of<GroundStep.Made>().skin is { } skin)
        {
            int began = corners.Count / 22;
            var g = island.Of<GroundStep.Made>();
            for (int k = 0; k < skin.verts.Length; k++) Corner(corners, skin.Drawn[k], skin.normals[k], skin.colors[k], g.skinLooks != null ? g.skinLooks[k] : Vector4.zero, g.skinOvers != null ? g.skinOvers[k] : Vector4.zero, Vector4.zero);
            foreach (int t in skin.tris) tris.Add(began + t);
            Console.WriteLine($"the ground's fine skin: {skin.tris.Length / 3} triangles");
        }
        var steps = PathStepsLaid.Written(folder, island, asked.Select(a => FarScene.Eye(a, plan, of.eyes).Item1).ToList(), corners, tris);
        int groundTris = tris.Count / 3;
        int nearCount = NearFirst(tris, corners, island, asked.Select(a => FarScene.Eye(view.animals == "lion" || view.animals != null && a.StartsWith("see", StringComparison.Ordinal) ? "landing" : a, plan, of.eyes).Item1).ToList());
        Shadeless(corners, tris, island.Of<RocksStep.Made>().cut?.Where(p => At(p.square) >= 0).Select(p => AsTheCardReads(p.levels[At(p.square)])).Select(c => (c.verts, c.normals, c.colors, c.looks, c.lichens, c.tris)), out int rocks, island.Of<RocksStep.Made>().cut?.Where(p => At(p.square) >= 0).Select(p => (p.levels[At(p.square)].edges, p.levels[At(p.square)].turns, p.levels[At(p.square)].inner)));
        Shadeless(corners, tris, island.Of<LedgesStep.Made>().quarters?.Select(q => q.levels[asked.Min(a => q.square.At(q.square.Away(FarScene.Eye(a, plan, of.eyes).Item1), 0))]).Select(c => (c.verts, c.normals, c.colors, c.looks, c.lichens, c.tris)), out int ledges);
        rocks += ledges;
        int stonesFrom = tris.Count;
        Shadeless(corners, tris, island.Of<PathStonesStep.Made>().pieces?.Where(p => At(p.square) >= 0).Select(p => p.levels[At(p.square)]).Select(c => (c.verts, c.normals, c.colors, (Vector4[])null, (Vector4[])null, c.tris)), out int stones);
        Console.WriteLine($"ground {groundTris}, rocks {rocks}, stones {stones} triangles{(behind != null ? ", as the game shows them to the first eye" : "")}");
        Bytes.Write(Path.Combine(folder, "ground.bin"), corners);
        Bytes.Write(Path.Combine(folder, "ground-tris.bin"), tris);
        Field("groundCount", stonesFrom.ToString());
        Field("pathSteps", steps.ToString());
        Field("nearCount", nearCount.ToString());
        Field("streamCount", byStreams.ToString());
        Field("streams", island.Of<UnderfootStep.Made>().gravel != null ? "true" : "false");
        Field("left", plan.made is ILeftByWater { Left: true } ? "true" : "false");
        Field("stonesCount", (tris.Count - stonesFrom).ToString());
        Field("rocks", rocks.ToString());

        var maps = new List<string>();
        void Map(string name, int w, int h, byte[] cells, int channels, string filter = "linear")
        {
            var v = new float[w * h * 4];
            for (int i = 0; i < w * h; i++)
                for (int c = 0; c < channels; c++) v[i * 4 + c] = cells[i * channels + c] / 255f;
            Bytes.Write(Path.Combine(folder, name + ".map"), v);
            maps.Add($"{{\"name\":\"{name}\",\"width\":{w},\"height\":{h},\"filter\":\"{filter}\"}}");
        }
        var globals = new List<string>();
        void Global(string name, params float[] v) => globals.Add($"\"{name}\":{N(v)}");
        void Paint(string name, Color c)
        {
            var l = c.linear;
            Global(name, l.r, l.g, l.b, 1f);
        }
        void Plain(string name, Color c) => Global(name, c.r, c.g, c.b, c.a);
        var layers = island.layers;
        Map("_GroundLayers", layers.width, layers.height, layers.rgba, 4);
        Global("_GroundLayersRect", layers.corner.x, layers.corner.y, layers.Per.x, layers.Per.y);
        if (island.shade != null)
        {
            Map("_PalmShade", island.shade.width, island.shade.height, island.shade.rg, 2);
            Global("_PalmShadeRect", island.shade.corner.x, island.shade.corner.y, island.shade.Per.x, island.shade.Per.y);
        }
        var path = island.Of<GroundLookStep.Made>().pathNear;
        if (path != null)
        {
            Map("_PathNear", path.wide, path.deep, path.cells, 4);
            Global("_PathNearRect", path.Rect.x, path.Rect.y, path.Rect.z, path.Rect.w);
            Map("_PathKinds", PathNear.Kinds, PathEarthLook.Rows, PathEarthLook.Bytes(), 4, "nearest");
            Global("_PathFarLook", PathFar.From, PathFar.Till, PathFar.Over, PathFar.Soft);
        }
        if (island.Of<UnderfootStep.Made>().gravel is { } gravel)
        {
            Map("_StreamDots", GravelFine.Across * GravelFine.Side, gravel.rows * GravelFine.Side, gravel.dots, 4);
            Map("_StreamTurf", GravelFine.Across * GravelFine.Side, gravel.rows * GravelFine.Side, gravel.turf, 4);
            Map("_StreamAt", gravel.wide, gravel.wide, gravel.at, 4, "nearest");
            var lines = new float[gravel.lines.Length * 2];
            for (int k = 0; k < gravel.lines.Length; k++) lines[k / 2 * 4 + k % 2] = gravel.lines[k];
            Bytes.Write(Path.Combine(folder, "_StreamLines.map"), lines);
            maps.Add($"{{\"name\":\"_StreamLines\",\"width\":{GravelFine.Across * GravelFine.Side},\"height\":{gravel.rows * GravelFine.Side},\"filter\":\"nearest\"}}");
            Global("_StreamRect", gravel.Rect.x, gravel.Rect.y, gravel.Rect.z, 0f);
            Global("_StreamSize", gravel.Size.x, gravel.Size.y, gravel.Size.z, gravel.Size.w);
            ((IStreamBanks)plan.made).Looks(out var pebbles, out _);
            Plain("_StreamGravel", pebbles);
            Console.WriteLine($"gravel along the streams: {gravel.squares} squares, {(gravel.dots.Length + gravel.at.Length + gravel.lines.Length * 4) / 1024} KB");
        }
        if (island.Of<UnderfootStep.Made>().runnels is { } runnels)
        {
            Map("_MudRunnels", MudRunnels.Across * MudRunnels.Side, runnels.rows * MudRunnels.Side, runnels.dots, 4);
            Map("_MudRunnelsAt", runnels.wide, runnels.deep, runnels.at, 4, "nearest");
            Global("_MudRunnelsRect", runnels.Rect.x, runnels.Rect.y, runnels.Rect.z, 0f);
            Global("_MudRunnelsSize", runnels.Size.x, runnels.Size.y, runnels.Size.z, runnels.Size.w);
            Console.WriteLine($"runnels: {runnels.lines.Count} stretches, {(runnels.dots.Length + runnels.at.Length) / 1024} KB");
        }
        if (island.Of<UnderfootStep.Made>().leftFine is { } fine)
        {
            Map("_LeftFine", LeftFine.Across * LeftFine.Side, fine.rows * LeftFine.Side, fine.dots, 4);
            Map("_LeftFineAt", fine.wide, fine.wide, fine.at, 4, "nearest");
            Global("_LeftFineRect", fine.Rect.x, fine.Rect.y, fine.Rect.z, 0f);
            Global("_LeftFineSize", fine.Size.x, fine.Size.y, fine.Size.z, fine.Size.w);
            ((ILeftByWater)plan.made).OpenLooks(out var shingle, out var mud, out var water);
            Global("_LeftGravel", shingle.r, shingle.g, shingle.b, 1f);
            Global("_LeftMud", mud.r, mud.g, mud.b, 1f);
            Global("_LeftWater", water.r, water.g, water.b, 1f);
            Console.WriteLine($"what the water left, finely: {(fine.dots.Length + fine.at.Length) / 1024} KB");
        }
        if (TroddenLook.Shown) Global("_TroddenWet", 0f, 0f, 0f, 1f);
        var village = island.Of<GroundLookStep.Made>().villageMap;
        if (village != null)
        {
            Map("_VillageGround", village.width, village.height, village.rgba, 4);
            Global("_VillageGroundRect", village.Rect.x, village.Rect.y, village.Rect.z, village.Rect.w);
            if (village.trodden is { } trodden)
            {
                Map("_TroddenMap", trodden.wide, trodden.deep, trodden.rgba, 4);
                Global("_TroddenRect", trodden.Rect.x, trodden.Rect.y, trodden.Rect.z, trodden.Rect.w);
            }
        }
        if ((plan.built ?? village?.bare) is { } kept)
        {
            Map("_GrassOff", kept.wide, kept.deep, kept.cells, 1);
            Global("_GrassOffRect", kept.from.x - kept.cell * 0.5f, kept.from.y - kept.cell * 0.5f, 1f / (kept.cell * kept.wide), 1f / (kept.cell * kept.deep));
            Global("_GrassOffRagged", plan.built == null || plan.cityGround != null ? 1f : 0f);
        }
        var p = plan.made != null ? GroundPalette.Of(plan.made) : plan.cay != null ? GroundPalette.Cay : HomeScene.Palette(plan);
        foreach (var (name, c) in new[] { ("_Grass", p.grass), ("_Lush", p.lush), ("_Dry", p.dry), ("_Earth", p.earth), ("_Rock", p.rock), ("_Worn", p.worn), ("_Litter", p.litter) }) Paint(name, c);
        var sand = BeachSands.For(plan);
        Global("_Sand", sand.linear.r, sand.linear.g, sand.linear.b, sand.a);
        var floor = UnderfootFloor.Of(plan);
        Global("_FloorStrewn", floor.needles, floor.leaves, floor.moss, floor.roots);
        Global("_FloorOpen", floor.stones, floor.mud, floor.shells, floor.dust);
        Paint("_FloorLitter", floor.litter);
        Paint("_FloorPale", floor.pale);
        Paint("_FloorGreen", floor.green);
        Paint("_FloorEarth", floor.earth);
        Paint("_Reef", new Color(0.42f, 0.33f, 0.24f));
        Global("_Wet", p.wet);
        Global("_Columns", p.columns);
        bool own = IslandPlantsStep.Plants(plan);
        Global("_WaysWorn", own && plan.made != null ? 1f : 0f);
        Global("_LitterShare", p.litterShare);
        Global("_LitterUnder", p.litterUnder);
        Global("_GrassLook", p.grassTall * (own ? PlantRules.GrassTall(plan.planted.biome) : 1f), p.grassCover * (own ? PlantRules.GrassCover(plan.planted.biome) : 1f), own && plan.made != null ? 1f : 0f, 0f);
        var lichen = FloraPalette.Of(FloraKind.Lichen);
        Plain("_Lichen", lichen.mid);
        Plain("_LichenPale", lichen.sunlit);
        Plain("_LichenBright", lichen.Form(0f));
        var grown = GrownGroundLook.Of(plan);
        Global("_GrownLook", grown.x, grown.y, grown.z, grown.w);
        Global("_MadeLook", plan.made != null ? 1f : 0f);
        var leaf = LeafLight.Shown(view.leaf, view.sunUp, WoodsAtDusk.On);
        Global("_LeafLight", leaf.x, leaf.y, leaf.z, leaf.w);
        var dusk = LeafLight.Dusked(view.leaf, view.sunUp, WoodsAtDusk.On);
        Global("_LeafDusk", dusk.x, dusk.y, dusk.z, dusk.w);
        var sway = SwayPlan.At(view.clock, view.wind);
        Global("_SwayBend", sway.Bend.x, sway.Bend.y, sway.Bend.z, 0f);
        Global("_SwayFlap", sway.Flap.x, sway.Flap.y, 0f, 0f);
        Global("_SwayPhase", sway.Phases.x, sway.Phases.y, sway.Phases.z, sway.Phases.w);
        var flash = PlantStand.FlashOf(sway);
        Global("_LeafFlash", flash.x, flash.y, 0f, 0f);
        var (b0, b1, b2, b3) = GrassPlan.Bands(view.clock);
        Global("_GrassBands", b0, b1, b2, b3);
        Global("_GrassSway", GrassPlan.Flutter(view.clock), GrassPlan.Tall, GrassPlan.FadeFrom, GrassPlan.Reach);
        var from = GroundLayers.WeatherFrom(seed);
        Global("_SeaWind", -from.x, -from.y, 0f, view.wind);

        var shapes = new List<string>();
        foreach (var (stand, s) in stands.Select((x, i) => (x, i)))
            for (int l = 0; l < stand.levels.Count; l++)
            {
                var crown = LeafGrowth.Of(stand.levels[0].shape, stand.leaves.lets, stand.leaves.wax, stand.leaves.twoFaced);
                var shape = stand.levels[l].shape;
                var v = new List<float>(shape.verts.Count * 18);
                var second = shape.Second();
                for (int i = 0; i < shape.verts.Count; i++)
                {
                    Vector3 a = shape.verts[i], b = shape.normals[i];
                    Color c = shape.colors[i];
                    var u = second[i];
                    var w = i < shape.sway.Count ? shape.sway[i] : Vector4.zero;
                    v.AddRange(new[] { a.x, a.y, a.z, b.x, b.y, b.z, c.r, c.g, c.b, Mathf.Min(c.a, PlantStand.Glossiest), u.x, u.y, u.z, 0f, w.x, w.y, w.z, w.w });
                }
                Bytes.Write(Path.Combine(folder, $"shape-{s}-{l}.bin"), v);
                Bytes.Write(Path.Combine(folder, $"shape-{s}-{l}-tris.bin"), shape.tris);
                shapes.Add($"{{\"palm\":{(stand.palm is { } head ? N(head.x, head.y, head.z, 0f) : "null")},\"cut\":{(shape.Cut ? "true" : "false")},\"cutFrom\":{shape.CutFrom},\"sheet\":{(stand.leafed ? Stand.OwnSheet + stand.more : shape.cutSheet)},\"aloneFrom\":{(stand.leafed ? IslandLeaves.AloneFrom : CutLeaves.AloneOn(shape.cutSheet))},\"id\":\"{s}-{l}\",\"name\":\"{stand.name}\",\"tris\":{shape.tris.Count},\"tint\":{N(stand.tint.x, stand.tint.y, stand.tint.z, stand.tint.w)},\"undersides\":{stand.undersides.ToString(Inv)},\"foot\":{stand.foot.ToString(Inv)},\"crown\":{N(crown.at.x, crown.at.y, crown.at.z, crown.at.w)},\"lets\":{N(crown.lets.x, crown.lets.y, crown.lets.z, crown.lets.w)},\"alike\":{(stand.alike || l > 0 && (stand.by == StandBy.Plants || stand.by == StandBy.Forest) ? 1 : 0)},\"barked\":{(stand.barked && l < 2 ? 1 : 0)},\"shadow\":{(stand.shadow ? "true" : "false")}}}");
            }

        var seen = new List<string>();
        bool farAsked = false;
        var gorge = GorgeLaid.Of(folder, island);
        var animals = view.animals != null ? new Animals(plan, island, seed, view, of.own) : null;
        var beasts = view.beasts != null ? new Beasts(view, of.own, folder, island) : null;
        foreach (var name in asked)
        for (int frame = 0; frame < view.film; frame++)
        {
            var (eye, at) = film != null ? film.Eye(seen.Count) : animals != null ? animals.Eye(name, frame) : gorge is { Any: true } && name[0] == 'g' ? gorge.Eye(name) : Looked(word => FarScene.Eye(word, plan, of.eyes), name, p => BeachPlants.GroundAt(island.heights, n, island.step, plan.half, p));
            string id = "eye" + seen.Count;
            bool bare = name.EndsWith(FarScene.None, StringComparison.Ordinal), far = bare || FarScene.Afar(plan, name, eye);
            float left = far ? 0f : FarScene.Left(plan, name, eye);
            farAsked |= far && !bare || left > 0f;
            beasts?.Pose(Nth(view.beasts, seen.Count / view.film), eye, at, frame);
            string look = Nth(view.look, seen.Count / view.film);
            if (beasts != null) (eye, at) = view.beasts.StartsWith("life") ? beasts.Lives(view.beasts, look, frame, (eye, at)) : beasts.Eye(eye, at, look);
            if (beasts != null && frame % 10 == 0) System.Console.WriteLine($"{name} {look} {frame}: {beasts.said}");
            var forward = (at - eye).normalized;
            float half = Mathf.Atan(Mathf.Tan(view.fov * 0.5f * Mathf.Deg2Rad) * Mathf.Sqrt(1f + view.aspect * view.aspect));
            float cos = Mathf.Cos(half);
            var drawn = new List<string>();
            var triangles = new float[3];
            float dots = 0f, each = 1080f / (2f * Mathf.Tan(view.fov * 0.5f * Mathf.Deg2Rad));
            var played = new Played();
            var byKind = new Dictionary<string, float[]>();
            for (int s = 0; s < stands.Count; s++)
            {
                var stand = stands[s];
                if (far || name.EndsWith(FarScene.Ground, StringComparison.Ordinal)) continue;
                if (stand.eye is { } mine && mine != seen.Count / view.film) continue;
                if (stand.near is { } by && (new Vector2(by.x - eye.x, by.z - eye.z)).sqrMagnitude > 1f) continue;
                var lists = stand.levels.Select(_ => new List<Matrix4x4>()).ToArray();
                float size = 0f;
                foreach (var v in stand.levels[0].shape.verts) size = Mathf.Max(size, v.magnitude);
                foreach (var m in stand.places)
                {
                    var foot = new Vector3(m.m03, m.m13, m.m23);
                    float big = size * Mathf.Max(new Vector3(m.m00, m.m10, m.m20).magnitude, Mathf.Max(new Vector3(m.m01, m.m11, m.m21).magnitude, new Vector3(m.m02, m.m12, m.m22).magnitude));
                    var off = foot - eye;
                    float away = stand.near != null ? 0f : off.magnitude;
                    if (stand.near == null && (away > 60f + big || !stand.shadow && away > big + 2f))
                    {
                        float angle = Mathf.Acos(Mathf.Clamp(Vector3.Dot(off / away, forward), -1f, 1f));
                        if (angle - Mathf.Asin(Mathf.Clamp01(big / away)) > half) continue;
                    }
                    int l = stand.levels.FindIndex(x => away < x.to);
                    if (l < 0) continue;
                    if (Whole) l = 0;
                    var place = m;
                    place.m30 = place.m31 = 0f;
                    lists[l].Add(place);
                    int band = away < 30f ? 0 : away < 300f ? 1 : 2;
                    triangles[band] += stand.levels[l].shape.Tris;
                    played.Add(stand, l, away, new Vector3(m.m01, m.m11, m.m21).magnitude);
                    if (away > 1f && size > 0f) dots += 0.5f * AreaOf(stand.levels[l].shape) * big / size * big / size * each * each / (away * away);
                    string kindOf = stand.name.Split(' ')[0];
                    if (!byKind.TryGetValue(kindOf, out var sums)) byKind[kindOf] = sums = new float[3];
                    sums[band] += stand.levels[l].shape.Tris;
                }
                for (int l = 0; l < lists.Length; l++)
                {
                    if (lists[l].Count == 0) continue;
                    Bytes.Write(Path.Combine(folder, $"{id}-{s}-{l}.places"), lists[l]);
                    drawn.Add($"{{\"shape\":\"{s}-{l}\",\"count\":{lists[l].Count}}}");
                }
            }
            var patch = GrassPlan.Near(plan, island.heights, island.colorBytes, n, island.step, plan.centre + new Vector2(eye.x, eye.z), GrassPlan.Reach + 2f, island.Of<RocksStep.Made>().sheltered, island.Of<BrokenCliffsStep.Made>().bare, plan.made is RiverGround or BrookGround ? island.fine : null);
            var blades = new List<float>();
            for (int k = 0; k < patch.verts.Length; k++)
            {
                Vector3 a = patch.verts[k], b = patch.normals[k];
                Color c = patch.colors[k];
                var m = patch.looks != null && patch.looks.Length > k ? patch.looks[k] : Vector4.zero;
                blades.AddRange(new[] { a.x, a.y, a.z, b.x, b.y, b.z, c.r, c.g, c.b, c.a, m.x, m.y, m.z, m.w });
            }
            Bytes.Write(Path.Combine(folder, id + "-grass.bin"), blades);
            Bytes.Write(Path.Combine(folder, id + "-grass-tris.bin"), patch.tris);
            int sea = Sea(folder, id, island, eye);
            int ashore = animals?.Write(folder, id, eye, at) ?? 0;
            var feet = island.Of<UnderfootStep.Made>().feet?.Round(new Vector2(eye.x, eye.z));
            if (feet != null) Map($"_StoneFeet{seen.Count}", FootMap.Wide, FootMap.Wide, feet.rgba, 4);
            seen.Add($"{{\"name\":\"{(view.film > 1 ? $"{name}{seen.Count / view.film}-{frame:000}" : asked.Count(x => x == name) > 1 ? name + seen.Count : name)}\",\"id\":\"{id}\",\"planks\":{(!far && PlankLaid.Any(island) ? PlankLaid.Write(folder, id, island, eye) : 0)},\"far\":{(far ? "true" : "false")},\"bare\":{(bare ? "true" : "false")},\"left\":{left.ToString("0.000", Inv)},\"feet\":{(feet == null ? "null" : $"{{\"map\":\"_StoneFeet{seen.Count}\",\"rect\":{N(feet.Rect.x, feet.Rect.y, feet.Rect.z, feet.Rect.w)}}}")},\"eye\":{N(eye.x, eye.y, eye.z)},\"at\":{N(at.x, at.y, at.z)},\"gorge\":{gorge?.Before(eye) ?? "[]"},\"played\":{played.Json()},\"grass\":{patch.tris.Length},\"sea\":{sea},\"ashore\":{ashore},\"beasts\":{beasts?.Write(id) ?? "[]"},\"said\":\"{animals?.said}\",\"triangles\":{N(triangles)},{film?.Fields(folder, id, seen.Count, eye)}\"dear\":{{{string.Join(",", byKind.OrderByDescending(x => x.Value.Sum()).Take(9).Select(x => $"\"{x.Key}\":{N(x.Value)}"))}}},\"draws\":{drawn.Count},\"dots\":{dots.ToString("0", Inv)},\"drawn\":[{string.Join(",", drawn)}]}}");
        }
        if (farAsked) FarScene.Write(folder, plan, seed);
        if (film != null)
        {
            Field("said", $"\"{film.Said}\"");
            Field("marksCount", film.MarksCount.ToString());
            if (File.Exists(Path.Combine(folder, "_GreatShadowTex.map"))) maps.Add($"{{\"name\":\"_GreatShadowTex\",\"width\":{RocSquare.Wide},\"height\":{RocSquare.Deep},\"filter\":\"linear\"}}");
        }
        if (gorge != null)
        {
            if (gorge.Any) Field("gorge", gorge.Counts());
            Field("gorgeLook", gorge.Globals());
        }
        if (of.falls is { } falls)
        {
            foreach (var (name, piece) in new[] { ("sheet", falls.sheet), ("pool", falls.pool), ("stream", falls.stream) }) GorgeLaid.Written(folder, "falls", name, piece);
            Field("falls", $"{{\"sheet\":{falls.sheet.tris.Count},\"pool\":{falls.pool.tris.Count},\"stream\":{falls.stream.tris.Count},\"foot\":{N(falls.strikes.x, falls.strikes.z, FallsShape.WhiteWater, falls.strikes.y)}}}");
        }
        if (RiverLaid.Write(folder, island, asked.Select(a => FarScene.Eye(a, plan, of.eyes).Item1).ToList()) is { } river) Field("river", river);
        if (roads != null) Field("paving", roads.Said);
        if (city != null) Field("paving", city.Said);
        else if (ships != null) Field("paving", "[]");
        if ((city?.Lamps ?? ships?.Lamps ?? of.lamps) is { } lit) Field("lamps", lit);
        if ((city?.Stuffs ?? ships?.Stuffs ?? of.stuffs) is { } stuffed) Field("stuffs", stuffed);
        if (Rained > 0f) Field("runoff", RunOffLaid.Write(folder, plan, Rained, RainedSide));
        Field("biome", $"\"{of.kind}\"");
        Field("made", made.ToString("0.0", Inv));
        Field("seconds", clock.Elapsed.TotalSeconds.ToString("0.0", Inv));
        Field("stands", "{" + string.Join(",", stands.GroupBy(s => s.name).Select(g => $"\"{g.Key}\":{g.Sum(s => s.places.Count)}")) + "}");
        Field("maps", "[" + string.Join(",", maps) + "]");
        Field("globals", "{" + string.Join(",", globals) + "}");
        Field("shapes", "[" + string.Join(",", shapes) + "]");
        Field("beasts", beasts?.Shapes ?? "[]");
        if (Fall != null) Field("fall", Fall);
        Field("eyes", "[" + string.Join(",", seen) + "]");
        File.WriteAllText(Path.Combine(folder, "scene.json"), json.Append('}').ToString());
    }

    static readonly System.Collections.Concurrent.ConcurrentDictionary<ForestShapes.Shape, float> areas = new();

    public static float AreaOf(ForestShapes.Shape s)
    {
        if (areas.TryGetValue(s, out float known)) return known;
        float area = 0f;
        for (int t = 0; t < s.tris.Count; t += 3) area += Vector3.Cross(s.verts[s.tris[t + 1]] - s.verts[s.tris[t]], s.verts[s.tris[t + 2]] - s.verts[s.tris[t]]).magnitude * 0.5f;
        return areas[s] = area;
    }

    const float Feet = 0.55f;

    static int byStreams;

    static int NearFirst(List<int> tris, List<float> corners, RaisedIsland island, List<Vector3> eyes)
    {
        if (!UnderfootLook.On) return 0;
        if (Environment.GetEnvironmentVariable("BENCH_ALL_NEAR") == "1") return tris.Count;
        var all = tris.ToArray();
        var gravel = island.Of<UnderfootStep.Made>().gravel;
        var cells = UnderfootCells.Sort(Enumerable.Range(0, corners.Count / 22).Select(k => new Vector3(corners[k * 22], corners[k * 22 + 1], corners[k * 22 + 2])).ToArray(), all, null, gravel == null ? null : gravel.Near);
        var near = new int[all.Length / 3];
        foreach (var eye in eyes)
        {
            cells.Look(eye, true, false, island.plan.made is ILeftByWater { Left: true } ? UnderfootNear.LeftFurther : 0f);
            foreach (var run in cells.Runs.Where(r => r.near)) Array.Fill(near, run.streams ? 2 : 1, run.first / 3, run.count / 3);
        }
        var order = Enumerable.Range(0, near.Length).ToLookup(t => near[t]);
        tris.Clear();
        tris.AddRange(order[2].Concat(order[1]).Concat(order[0]).SelectMany(t => new[] { all[t * 3], all[t * 3 + 1], all[t * 3 + 2] }));
        Console.WriteLine($"near the eye {order[1].Count() + order[2].Count()} ({order[2].Count()} by a stream) of {near.Length} triangles of ground");
        byStreams = order[2].Count() * 3;
        return (order[1].Count() + order[2].Count()) * 3;
    }

    static (Vector3 eye, Vector3 at) Looked(Func<string, (Vector3 eye, Vector3 at)> eyes, string name, Func<Vector2, float> ground)
    {
        var words = name.Split('~');
        var (eye, at) = eyes(words[0]);
        if (words.Length < 2 || words[1] != "feet" && !float.TryParse(words[1], NumberStyles.Float, Inv, out _)) return (eye, at);
        var way = new Vector2(at.x - eye.x, at.z - eye.z).normalized * (words[1] == "feet" ? Feet : float.Parse(words[1], Inv));
        var on = new Vector2(eye.x, eye.z) + way;
        return (eye, new Vector3(on.x, Mathf.Max(ground(on), 0f), on.y));
    }

    static string Nth(string words, int n) => words?.Split('+') is { } all ? all[n % all.Length] : null;

    internal static void Corner(List<float> into, Vector3 p, Vector3 n, Color c, Vector4 look, Vector4 over, Vector4 lichen)
    {
        into.Add(p.x); into.Add(p.y); into.Add(p.z);
        into.Add(n.x); into.Add(n.y); into.Add(n.z);
        into.Add(c.r); into.Add(c.g); into.Add(c.b); into.Add(c.a);
        into.Add(look.x); into.Add(look.y); into.Add(look.z); into.Add(look.w);
        into.Add(over.x); into.Add(over.y); into.Add(over.z); into.Add(over.w);
        into.Add(lichen.x); into.Add(lichen.y); into.Add(lichen.z); into.Add(lichen.w);
    }

    static RocksStep.Level AsTheCardReads(RocksStep.Level l)
    {
        if (Environment.GetEnvironmentVariable("BENCH_ROCKS_WHOLE") == "1") return l;
        var c = RocksStep.Corners(l);
        return new RocksStep.Level { verts = Array.ConvertAll(c, k => k.position), normals = Array.ConvertAll(c, k => k.WaySeen), colors = Array.ConvertAll(c, k => k.ColourSeen), looks = l.looks == null ? null : Array.ConvertAll(RocksStep.LookedCorners(l), k => k.LookSeen), lichens = Array.ConvertAll(c, k => k.LichenSeen), tris = l.tris };
    }

    static void Shadeless(List<float> corners, List<int> tris, IEnumerable<(Vector3[] v, Vector3[] n, Color[] c, Vector4[] looks, Vector4[] lichens, int[] tris)> pieces, out int count, IEnumerable<(Vector4[] edges, Vector2[] turns, float[] inner)> edges = null)
    {
        count = 0;
        if (pieces == null) return;
        var told = edges?.GetEnumerator();
        foreach (var p in pieces)
        {
            var near = told != null && told.MoveNext() ? told.Current : default;
            int from = corners.Count / 22;
            for (int k = 0; k < p.v.Length; k++) Corner(corners, p.v[k], p.n[k], near.inner != null ? NearRockCorner.Colour(p.c[k], near.inner[k], near.turns[k]) : p.c[k], near.turns != null ? NearRockCorner.Look(p.looks != null ? p.looks[k] : Vector4.zero, near.turns[k]) : p.looks != null ? p.looks[k] : Vector4.zero, near.edges != null ? near.edges[k] : new Vector4(RockEdges.Nothing, RockEdges.Nothing, RockEdges.Nothing, RockEdges.Nothing), p.lichens != null ? p.lichens[k] : Vector4.zero);
            foreach (int t in p.tris) tris.Add(from + t);
            count += p.tris.Length / 3;
        }
    }

    static readonly Color SeaSand = new(0.42f, 0.38f, 0.25f, 0f);

    static int Sea(string folder, string id, RaisedIsland island, Vector3 eye)
    {
        var plan = island.plan;
        float high = float.TryParse(Environment.GetEnvironmentVariable("BENCH_SEA_HIGH"), NumberStyles.Float, CultureInfo.InvariantCulture, out float asked) ? asked : 0f;
        var told = SeaLand.Told(island, plan.made);
        bool ended = GravelFine.OverTheSea(plan.made, island.heights, island.n, island.step, plan.half).Count > 0;
        var v = new List<float>();
        var t = new List<int>();
        const int around = 144;
        float r = 1.5f;
        int rings = 0;
        for (; r < 60000f; r *= 1.055f, rings++)
            for (int k = 0; k < around; k++)
            {
                float a = 2f * Mathf.PI * k / around;
                var at = new Vector2(eye.x + Mathf.Cos(a) * r, eye.z + Mathf.Sin(a) * r);
                float none = 0f, h = Mathf.Abs(at.x) < plan.half && Mathf.Abs(at.y) < plan.half ? plan.Height(plan.centre + at) : -30f;
                if (ended && Mathf.Abs(at.x) < plan.half - island.step && Mathf.Abs(at.y) < plan.half - island.step) h = Mathf.Max(h, IslandRocks.GroundAt(told, island.n, island.step, plan.half, at));
                var under = plan.made is ILeftByWater { Left: true } left && Mathf.Abs(at.x) < plan.half && Mathf.Abs(at.y) < plan.half ? left.LeftOver(at, MadeLook.Sea, SeaSand, ref none, out _) : SeaSand;
                under = Color.Lerp(SeaSand, under, under.a);
                v.Add(at.x); v.Add(high); v.Add(at.y); v.Add(high - h); v.Add(under.r); v.Add(under.g); v.Add(under.b);
            }
        for (int j = 0; j + 1 < rings; j++)
            for (int k = 0; k < around; k++)
            {
                int a = j * around + k, b = j * around + (k + 1) % around;
                t.AddRange(new[] { a, b, a + around, b, b + around, a + around });
            }
        Bytes.Write(Path.Combine(folder, id + "-sea.bin"), v);
        Bytes.Write(Path.Combine(folder, id + "-sea-tris.bin"), t);
        return t.Count;
    }
}
