using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using UnityEngine;

// The walk page's maker: one place from the list of places (PlaceList) as files a browser can walk in. `walkmaker <key> <folder>` writes facts.json (what stands where, the looks, the lamps, the caps, the rooms, the people by the hour) and a .bin for each stream of the shapes and the ground; tools/walk-page/make.mjs packs them for the page. Shapes come from the game's own plain code (KitMesh), thinned (Thinner) to three levels: near, plain past some 35 m, and the town seen from the sea.
public static partial class Program
{
    sealed class Part
    {
        public KitRecipe recipe, also;
        public Vector3 corner;
        public Quaternion turn;
        public bool mirrored, building, fine;
        public string name = "";
        public Soup[] levels;
        public int shape;
        public float size = 1f;
    }

    const float NearShare = 0.006f, NearLeast = 0.0025f, NearMost = 0.014f, SmallThing = 2f;
    const float PlainShare = 0.045f, PlainLeast = 0.03f, PlainMost = 0.11f, PlainDrops = 0.7f;
    const float FarShare = 0.03f, FarLeast = 0.08f, FarMost = 0.16f, FarDrops = 1.6f;
    static readonly System.Text.RegularExpressions.Regex Leafy = new(@"^(kit\.leaf|kit\.dryleaf|stilt\.(young)?leaf|cone\.fern|salt\.(date|grey)palm|salt\.dryfrond)");
    const float CellAcross = 24f, Beyond = 26f, RockThin = 26f, RockPlain = 0.16f, RockFar = 0.7f, RockAcross = 20f;
    const string WornRock = "worn rock";

    static readonly Dictionary<string, int> lookOf = new();
    static readonly List<object> looks = new();

    public static int Look(string name, Color? own = null)
    {
        lock (lookOf)
        {
            if (lookOf.TryGetValue(name, out int i)) return i;
            var c = own ?? (painted ? Paint.Coloured(name) : KitMesh.ColourOf(name));
            var glow = GlowsOf.Where(g => name.StartsWith(g.look)).OrderByDescending(g => g.look.Length).FirstOrDefault();
            lookOf[name] = i = looks.Count;
            if (glow.share > 0f) glowing.Add(i);
            looks.Add(new { name, colour = new[] { c.r, c.g, c.b }, paint = own != null ? "" : name == "the thatch" ? "Thatch" : KitMesh.PaintOf(name), glow = glow.share, burns = glow.burns });
            return i;
        }
    }

    static readonly HashSet<int> glowing = new();
    static bool shipped, inside, painted, slanted, slantedFar;
    static float villageThin = 1f;

    public static IEnumerable<PlaceGlow> GlowsOf => PlaceList.All.SelectMany(p => p.glows).Concat(ShipScene.Glows);

    static bool Glows(string name) => GlowsOf.Any(g => name.StartsWith(g.look));

    static Soup SoupOf(KitMesh m)
    {
        var s = new Soup();
        foreach (var k in m.skins)
        {
            bool within = k.look.EndsWith(KitMesh.Indoors) && !Glows(k.look);
            s.Add(k.vertices, k.normals, k.triangles, Look(KitMesh.Outdoors(k.look)), within ? Soup.Indoors : (byte)0);
        }
        var straw = m.thatch;
        if (straw.triangles.Count > 0) s.Add(straw.vertices, straw.normals, straw.triangles, Look("the thatch", new Color(0.62f, 0.52f, 0.34f)), 0);
        return s;
    }

    static float stoneLeast = 0.12f, laidLeast, stonesTo, thin = 1f, thinSmall = 1f, thinRooms = 1f, plainDrops = PlainDrops;

    static Soup Near(Soup whole, float k) => Thinner.Thinned(whole, NearShare * k, NearLeast * k, NearMost * Mathf.Sqrt(k));

    static float Shaded(Soup s, int t)
    {
        if ((s.kinds[t] & Soup.Indoors) == 0) return 0f;
        Vector3 a = s.corners[s.triangles[t * 3]], b = s.corners[s.triangles[t * 3 + 1]], c = s.corners[s.triangles[t * 3 + 2]];
        return Vector3.Cross(b - a, c - a).magnitude * 0.5f > 0.2f ? 0.8f : 0f;
    }

    static void Weathered(Soup s, float wide, float deep)
    {
        const float skin = 0.14f, faces = 0.7f;
        for (int t = 0; t < s.Triangles; t++)
        {
            if ((s.kinds[t] & Soup.Indoors) == 0) continue;
            Vector3 a = s.corners[s.triangles[t * 3]], b = s.corners[s.triangles[t * 3 + 1]], c = s.corners[s.triangles[t * 3 + 2]], at = (a + b + c) / 3f, way = Vector3.Cross(b - a, c - a).normalized;
            if (at.x < skin && way.x < -faces || at.x > wide - skin && way.x > faces || at.z < skin && way.z < -faces || at.z > deep - skin && way.z > faces) s.kinds[t] = (byte)(s.kinds[t] & ~Soup.Indoors);
        }
    }

    static Soup[] Levels(Soup whole, bool building = false, float more = 1f, bool low = false)
    {
        float thin = Program.thin * more;
        Soup near;
        if (building)
        {
            near = Near(whole.Where(t => (whole.kinds[t] & Soup.Indoors) == 0), thin * 0.5f);
            near.Add(Near(whole.Where(t => (whole.kinds[t] & Soup.Indoors) != 0), thin * thinRooms));
        }
        else near = Near(whole, low ? thin * thinSmall : thin);
        HashSet<int> glows, leaves;
        lock (lookOf) (glows, leaves) = (new HashSet<int>(glowing), lookOf.Where(l => Leafy.IsMatch(l.Key)).Select(l => l.Value).ToHashSet());
        var plain = slanted ? Outside(near, plainDrops) : Thinner.Thinned(Panels.Of(near, plainDrops, leaves.Contains, glows.Contains), PlainShare, PlainLeast, PlainMost);
        var far = slantedFar ? plain : slanted ? Outside(near, plainDrops * 2.6f) : Thinner.Thinned(Panels.Of(near, FarDrops, leaves.Contains, glows.Contains, true), FarShare, FarLeast, FarMost);
        return new[] { near.Split(t => Shaded(near, t)), plain, far };
    }

    static Soup[] Rocks(Soup whole)
    {
        var near = Near(whole, thin * RockThin);
        var plain = Thinner.Thinned(near, 1f, RockPlain, RockPlain);
        var far = Thinner.Thinned(plain, 1f, RockFar, RockFar);
        return new[] { near, plain, far };
    }

    static IEnumerable<Part> Broken(Part p)
    {
        (int, int, int) Cell(Soup s, int t)
        {
            var m = (s.corners[s.triangles[t * 3]] + s.corners[s.triangles[t * 3 + 1]] + s.corners[s.triangles[t * 3 + 2]]) / 3f + p.corner;
            return (Mathf.FloorToInt(m.x / RockAcross), Mathf.FloorToInt(m.y / 34f), Mathf.FloorToInt(m.z / RockAcross));
        }
        var made = new Dictionary<(int, int, int), Soup[]>();
        for (int l = 0; l < 3; l++)
        {
            var s = p.levels[l];
            var cells = Enumerable.Range(0, s.Triangles).Select(t => Cell(s, t)).ToArray();
            var touched = new Dictionary<int, HashSet<(int, int, int)>>();
            for (int k = 0; k < s.triangles.Count; k++)
            {
                if (!touched.TryGetValue(s.triangles[k], out var on)) touched[s.triangles[k]] = on = new HashSet<(int, int, int)>();
                on.Add(cells[k / 3]);
            }
            for (int t = 0; t < s.Triangles; t++)
                foreach (var cell in Enumerable.Range(0, 3).SelectMany(k => touched[s.triangles[t * 3 + k]]).Distinct())
                {
                    if (!made.TryGetValue(cell, out var levels)) made[cell] = levels = new[] { new Soup(), new Soup(), new Soup() };
                    var from = p.corner - Middle(cell);
                    levels[l].Add(s.corners[s.triangles[t * 3]] + from, s.corners[s.triangles[t * 3 + 1]] + from, s.corners[s.triangles[t * 3 + 2]] + from, s.looks[t], (byte)(s.kinds[t] | (cell == cells[t] ? 0 : Soup.Ghost)));
                }
        }
        foreach (var (cell, levels) in made)
            if (levels[0].kinds.Any(k => (k & Soup.Ghost) == 0)) yield return new Part { recipe = p.recipe, corner = Middle(cell), turn = Quaternion.identity, name = p.name, levels = levels };
    }

    static Vector3 Middle((int x, int y, int z) c) => new((c.x + 0.5f) * RockAcross, (c.y + 0.5f) * 34f, (c.z + 0.5f) * RockAcross);

    static Soup Outside(Soup near, float drops)
    {
        var seen = near.Where(t => (near.kinds[t] & Soup.Indoors) == 0);
        var piece = seen.Pieces(out var sizes);
        return Thinner.Thinned(seen.Where(t => sizes[piece[seen.triangles[t * 3]]] > drops), 0.02f * drops / 0.3f, 0.012f, 0.05f);
    }

    static Soup Sparser(Soup s, int each, float grown)
    {
        var piece = s.Pieces(out var sizes);
        var sums = new (Vector3 at, int many)[sizes.Length];
        for (int c = 0; c < s.corners.Count; c++) sums[piece[c]] = (sums[piece[c]].at + s.corners[c], sums[piece[c]].many + 1);
        var made = new Soup();
        for (int t = 0; t < s.Triangles; t++)
        {
            int own = piece[s.triangles[t * 3]];
            bool small = sizes[own] < 1f;
            if (small && own % each != 0) continue;
            var middle = sums[own].at / Mathf.Max(1, sums[own].many);
            Vector3 At(int k) => small ? middle + (s.corners[s.triangles[t * 3 + k]] - middle) * grown : s.corners[s.triangles[t * 3 + k]];
            made.Add(At(0), At(1), At(2), s.looks[t], s.kinds[t]);
        }
        return made;
    }

    static float Across(Part p) => p.levels[0].corners.Count == 0 ? 0f : p.levels[0].corners.Max(c => new Vector2(c.x, c.z).magnitude) * p.size;

    static float[] A(Vector3 p) => new[] { R(p.x), R(p.y), R(p.z) };

    static float R(float v) => Mathf.Round(v * 1000f) / 1000f;

    public static int Main(string[] args)
    {
        if (args.Length < 2)
        {
            Console.Error.WriteLine("walkmaker <place's key> <folder>");
            return 2;
        }
        float Said(string name, float usual) => args.Where(a => a.StartsWith(name + "=")).Select(a => float.Parse(a.Substring(name.Length + 1), CultureInfo.InvariantCulture)).DefaultIfEmpty(usual).First();
        thin = Said("thin", 1f);
        painted = Said("paint", 0f) > 0f;
        Paint.seen = Said("seen", 1f);
        Paint.nearer = Said("nearer", 1f);
        Paint.plainer = Said("plainer", 1f);
        stoneLeast = Said("stones", stoneLeast);
        laidLeast = Said("laid", 0f);
        stonesTo = Said("stonesto", 0f);
        thinSmall = Said("small", 1f);
        figures = args.Where(a => a.StartsWith("figure=")).Select(a => a.Substring(7)).ToArray();
        added = args.Where(a => a.StartsWith("box=")).Select(a => a.Substring(4)).ToArray();
        things = args.Where(a => a.StartsWith("thing=")).Select(a => a.Substring(6).Split(',')).Select(f => (f[0], Number(f[1]), Number(f[2]), f.Length > 3 ? Number(f[3]) : 0f, f.Length > 4 ? Number(f[4]) : 0f)).ToArray();
        thinRooms = Said("rooms", 1f);
        plainDrops = Said("drops", PlainDrops);
        slanted = Said("slanted", 0f) > 0f;
        slantedFar = Said("slanted", 0f) == 1f;
        var clock = Stopwatch.StartNew();
        void Took(string what) => Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "maker: {0}, {1:0.0} s", what, clock.Elapsed.TotalSeconds));
        string key = args[0], folder = args[1];
        if (key == "looks")
        {
            foreach (string name in JsonSerializer.Deserialize<string[]>(File.ReadAllText(folder)))
            {
                var said = name.Split(' ');
                Look(name, name == "the thatch" ? new Color(0.62f, 0.52f, 0.34f) : name.StartsWith("tree ") || name.StartsWith("rock ") ? new Color(Number(said[^3]), Number(said[^2]), Number(said[^1])) : null);
            }
            Console.WriteLine(JsonSerializer.Serialize(looks));
            return 0;
        }
        string told = args.FirstOrDefault(a => a.StartsWith("told="))?.Substring(5);
        bool strange = told != null && File.Exists(Path.Combine(told, "isle.json"));
        if (PlaceList.Find(key) == null && key != DoorKey && key != CayKey && !strange) NearIsleGround.Fill();
        if (PlaceList.Find(key) == null) HomeIslandGround.Fill();
        shipped = key == Greylag;
        villageThin = Said("village", 1f);
        inside = key == DoorKey;
        bool alone = key == CayKey;
        var place = inside ? DoorPlace(told) : alone ? CayPlace(told) : strange ? IslePlace(key, told) : PlaceList.Find(shipped ? HomeVillageMade.Key : key);
        if (place == null)
        {
            Console.Error.WriteLine($"no place {key}: one of {string.Join(", ", PlaceList.Keys)}");
            return 1;
        }
        Directory.CreateDirectory(folder);
        var plan = place.Plan;
        var ground = inside || alone || strange ? place.Ground : TestGrounds.Use(place.key);
        Took($"the plan of {key}");
        float Floor(float x, float z) => Mathf.Max(plan.DeckAt(new Vector2(x, z)), ground.Height(x, z));
        for (int i = 0; i < plan.pieces.Count; i++)
        {
            var (recipe, corner, turn) = plan.pieces[i];
            if (float.IsNaN(corner.y)) plan.pieces[i] = (recipe, new Vector3(corner.x, Floor(corner.x, corner.z), corner.z), turn);
        }
        foreach (string lamp in args.Where(a => a.StartsWith("lamp=")))
        {
            var f = lamp.Substring(5).Split(',').Select(v => float.Parse(v, CultureInfo.InvariantCulture)).ToArray();
            plan.pieces.Add((LampPost(), new Vector3(f[0], f.Length > 2 ? f[2] : Floor(f[0], f[1]), f[1]), 0f));
        }
        var parts = Parts(place, plan, ground);
        if (shipped)
        {
            var ship = ShipParts_();
            foreach (var p in ship) p.fine = true;
            parts.InsertRange(0, ship.Where(p => p.building));
            parts.AddRange(ship.Where(p => !p.building));
        }
        Parallel.ForEach(parts.OrderByDescending(p => p.recipe.grown.Sum(g => g.triangles.Count)), p =>
        {
            var m = new KitMesh();
            m.Add(p.recipe, Vector3.zero, Quaternion.identity, p.mirrored);
            m.AddInside(p.recipe, Vector3.zero, Quaternion.identity, p.mirrored);
            if (p.also != null)
            {
                m.Add(p.also, Vector3.zero, Quaternion.identity, p.mirrored);
                m.AddInside(p.also, Vector3.zero, Quaternion.identity, p.mirrored);
            }
            var s = SoupOf(m);
            if (p.fine && p.building) Roomed(s);
            if (p.building && key == global::WayUp.Key) Weathered(s, p.recipe.frontage, p.recipe.depth);
            if (p.recipe.type == WornRock) p.levels = Rocks(s);
            else if (p.recipe.type.StartsWith("stirs ")) p.levels = new[] { s, s, s };
            else p.levels = Paint.Has(p.recipe) && p.also == null && painted ? Paint.Levels(p.recipe, p.mirrored, (shipped || key == HomeHill) && !p.fine ? villageThin : 1f) : Levels(s, p.building, (shipped || key == HomeHill) && !p.fine ? villageThin : 1f, s.corners.All(c => c.y < SmallThing));
        });
        parts = parts.SelectMany(p => p.recipe?.type == WornRock ? Broken(p) : new[] { p }).ToList();
        if (key == HomeHill)
            foreach (var p in parts)
            {
                if (!painted && p.name == "flame tree") p.levels = new[] { p.levels[1], Sparser(p.levels[1], 6, 2.3f), Sparser(p.levels[1], 13, 3.3f) };
                p.levels[0] = p.levels[1];
            }
        var flocks = parts.Where(p => !p.building && p.name == "birds on the air").Select(p => new[] { R(p.corner.x), R(p.corner.y + p.levels[0].corners.Average(c => c.y)), R(p.corner.z), 16f, 14f }).ToArray();
        parts.RemoveAll(p => p.name == "birds on the air" || args.Contains("without=" + p.name));
        parts.AddRange(Rest(place.key, plan, ground));
        var middle = plan.buildings.Count == 0 ? Vector2.one * ground.Size * 0.5f : plan.buildings.Aggregate(Vector2.zero, (sum, b) => sum + b.at) / plan.buildings.Count;
        parts.AddRange(Trees.Of(ground, middle, Said("wood", 260f)).Select(t => new Part { corner = t.foot, turn = Quaternion.Euler(0f, t.turn, 0f), size = t.size, name = "trees", levels = t.levels }));
        if (key == HomeVillageMade.Key) parts.Add(RaftAshore(ground));
        Vista seen = null, coarse = null;
        if (inside)
        {
            parts.Add(DoorRaised());
            parts.AddRange(DoorShip());
            (var rocks, seen, coarse) = DoorRocks();
            parts.AddRange(rocks);
        }
        if (alone)
        {
            (var things, seen) = CayThings(ground);
            parts.AddRange(things);
        }
        if (strange)
        {
            parts.AddRange(IsleRocks(ground));
            parts.AddRange(IsleThings(key, ground));
        }
        Took($"{parts.Count} things made and thinned");
        File.WriteAllText(Path.Combine(folder, "folk.json"), JsonSerializer.Serialize(Folk(place)));
        Took("the people");

        int shut = parts.FindIndex(p => p.name == "the shut eye");
        object when = null;
        if (shut >= 0)
        {
            var open = GiantLandingWorks.Eye(q => GiantLandingGround.HeightAt(q.x, q.y), GiantBreath.EyeWide);
            var m = new KitMesh();
            m.Add(open, Vector3.zero, Quaternion.identity, false);
            when = new { shut = new[] { shut, 1 }, open = new[] { parts.Count, 1 } };
            parts.Add(new Part { recipe = open, corner = parts[shut].corner, turn = parts[shut].turn, name = "the open eye", levels = Levels(SoupOf(m)) });
        }

        var packed = new Packed();
        var later = new Packed();
        var start = new Vector2(Said("startx", 0f), Said("startz", 0f));
        float first = Said("first", 38f);
        var early = new HashSet<Soup[]>(parts.Where(p => first <= 0f || new Vector2(p.corner.x - start.x, p.corner.z - start.y).magnitude - Across(p) < first).Select(p => p.levels));
        float second = painted ? Said("second", 100f) : float.MaxValue;
        var middling = new HashSet<Soup[]>(parts.Where(p => new Vector2(p.corner.x - start.x, p.corner.z - start.y).magnitude - Across(p) < second).Select(p => p.levels));
        var late = new List<int>();
        var far = new List<int>();
        var shapes = new List<object>();
        var known = new Dictionary<ulong, int>();
        var prints = new Dictionary<Soup[], ulong>();
        foreach (var p in parts)
        {
            if (!prints.TryGetValue(p.levels, out ulong print)) prints[p.levels] = print = p.levels.Aggregate(0UL, (h, l) => h * 31 + l.Print());
            if (known.TryGetValue(print, out p.shape)) continue;
            known[print] = p.shape = shapes.Count;
            float step = Packed.StepOf(p.levels[0]);
            bool waits = !early.Contains(p.levels) && p.levels[1].Triangles > 0;
            if (waits)
            {
                late.Add(p.shape);
                later.Add(p.levels[0], step);
                packed.Add(new Soup(), step);
            }
            else packed.Add(p.levels[0], step);
            bool away = waits && !middling.Contains(p.levels) && p.levels[2].Triangles > 0;
            if (away)
            {
                far.Add(p.shape);
                later.Add(p.levels[1], step);
                packed.Add(new Soup(), step);
            }
            else packed.Add(p.levels[1], step);
            packed.Add(p.levels[2], step);
            if (painted) (waits ? later : packed).Add(p.levels.Length > 3 ? p.levels[3] : new Soup(), step);
            if (painted && waits) packed.Add(new Soup(), step);
            shapes.Add(step);
        }
        foreach (var (name, bytes) in packed.Parts()) File.WriteAllBytes(Path.Combine(folder, name + ".bin"), bytes);
        foreach (var (name, bytes) in later.Parts()) File.WriteAllBytes(Path.Combine(folder, name + ".later"), bytes);
        if (args.Contains("said"))
            foreach (var g in parts.GroupBy(p => p.building ? p.recipe.type : p.name).OrderByDescending(g => g.Sum(p => p.levels[0].Triangles)).Take(24))
            {
                int near = g.Sum(p => p.levels[0].Triangles), curved = g.Sum(p => p.levels[0].kinds.Count(k => (k & Soup.Curved) != 0)), within = g.Sum(p => p.levels[0].kinds.Count(k => (k & Soup.Indoors) != 0));
                Console.WriteLine($"maker: {g.Key}, {g.Count()}: {near:N0} near ({curved:N0} curved, {within:N0} indoors, {g.Sum(p => p.levels[0].corners.Count):N0} corners, {g.Sum(p => { p.levels[0].Pieces(out var z); return z.Length; }):N0} pieces), {g.Sum(p => p.levels[1].Triangles):N0} plain");
            }
        if (args.Contains("said"))
        {
            var covers = new Dictionary<int, float>();
            foreach (var p in parts)
                for (int t = 0; t < p.levels[0].Triangles; t++)
                {
                    var s = p.levels[0];
                    if ((s.kinds[t] & Soup.Indoors) != 0) continue;
                    Vector3 a = s.corners[s.triangles[t * 3]], b = s.corners[s.triangles[t * 3 + 1]], c = s.corners[s.triangles[t * 3 + 2]];
                    covers[s.looks[t]] = covers.GetValueOrDefault(s.looks[t]) + Vector3.Cross(b - a, c - a).magnitude * 0.5f * p.size * p.size;
                }
            var names = lookOf.ToDictionary(l => l.Value, l => l.Key);
            Console.WriteLine("maker: covers, square metres: " + string.Join(", ", covers.OrderByDescending(c => c.Value).Take(40).Select(c => $"{names[c.Key]} {c.Value:0}")));
        }
        for (int l = 0; l < 3; l++) Console.WriteLine($"maker: level {l}: {parts.Sum(p => p.levels[l].Triangles):N0} triangles laid, {parts.GroupBy(p => p.shape).Sum(g => g.First().levels[l].Triangles):N0} sent");
        Took("packed");

        var land = new Land(place, plan, ground, alone ? 78f : Beyond, shipped ? new Vector2(ShipAt.x + 34f, ShipAt.z) : inside ? door.At("landing") + new Vector2(-26f, 0f) : null, inside || key == HomeHill, parts.Where(p => p.name is not ("trees" or "stones" or "rock" or "the ship")).Select(p => (p.levels[1], p.corner, p.turn, p.size)));
        foreach (var (name, bytes) in land.Parts()) File.WriteAllBytes(Path.Combine(folder, name + ".bin"), bytes);
        Took("the ground");

        int Of(string name) => parts.FindIndex(p => p.name == name);
        object peak = key == PeakHanging.Key ? Peak.Told(folder, Of("the basket"), Of("the barrel")) : null;
        if (key == global::WayUp.Key) peak = Wayside.Told(folder, Of("the basket"));
        if (peak != null) Took("the peak's rock");

        object vista = null;
        if (place.afar != null || seen != null)
        {
            var horizon = seen ?? Vista.Of(place.afar());
            if (coarse != null) foreach (var (name, bytes) in coarse.Parts()) File.WriteAllBytes(Path.Combine(folder, "coarse-" + name + ".bin"), bytes);
            foreach (var (name, bytes) in horizon.Parts()) File.WriteAllBytes(Path.Combine(folder, name + (coarse != null ? ".later" : ".bin")), bytes);
            vista = horizon.Said;
            Took($"{horizon.Triangles} triangles on the horizon");
        }

        var light = new Light(place, plan, (shipped ? shipLit.Take(1) : Enumerable.Empty<(KitRecipe, Vector3, Quaternion, bool)>()).Concat(parts.Where(p => p.building && !p.fine).Select(p => (p.recipe, p.corner, p.turn, p.mirrored))), shipLit.Skip(1));
        var facts = new
        {
            paint = Paint.Sheet(folder, lookOf, args.Where(a => a.StartsWith("borrow=")).Select(a => a.Substring(7))), feet = painted, gives = painted ? Paint.Gives(lookOf) : null, key, size = ground.Size, water = ground.Water, looks, shapes, late, far,
            parts = parts.Select(p => new object[] { p.shape, R(p.corner.x), R(p.corner.y), R(p.corner.z), R(p.turn.x * 10f) / 10f, p.turn.y, R(p.turn.z * 10f) / 10f, p.turn.w, R(p.size) }).ToArray(),
            land = land.Said, coarse = coarse?.Said, ladders = shipped ? Ladders() : null, dry = shipped ? Dry() : null, lawn = inside ? Lawn() : null, vista, surf = place.surf?.Invoke().Select(l => new { l.wide, line = l.line.SelectMany(q => new[] { R(q.x), R(q.y) }).ToArray() }).ToArray(), flocks, when, peak, column = place.column is { } k ? A(k.at) : null, aloft = place.aloft, stirs = place.stirs?.Invoke().Select(m => new { part = parts.FindIndex(p => p.name == m.piece), m.kind, from = A(m.from), to = A(m.to), m.much, m.high }).Where(m => m.part >= 0).ToArray(), light.lamps, light.canopies, light.rooms, light.smokes, light.shines, light.glows, cell = CellAcross,
            names = parts.Where(p => p.building).Select(p => new { p.name, at = A(p.corner + p.turn * new Vector3(p.recipe.frontage * 0.5f, 0f, 0f)) }).ToArray(),
        };
        File.WriteAllText(Path.Combine(folder, "facts.json"), JsonSerializer.Serialize(facts));
        Took("done");
        return 0;
    }

    static float Number(string s) => float.Parse(s, CultureInfo.InvariantCulture);

    static List<Part> Parts(MadePlace place, SettlementPlan plan, ITestGround ground)
    {
        var parts = new List<Part>();
        foreach (var h in plan.buildings.Where(b => b.kit != null))
        {
            var (corner, turn) = place.stands(h, 0f);
            parts.Add(new Part { recipe = SettlementKinds.Make(h, CottageDress.Below(h, ground.Height)), corner = corner, turn = turn, mirrored = h.mirrored, building = true, name = h.household.name });
        }
        foreach (var (recipe, corner, turn) in plan.pieces) parts.Add(new Part { recipe = recipe, corner = corner, turn = Quaternion.Euler(0f, turn, 0f), name = recipe.type });
        string[] stones = { CityLooks.Damp, CityLooks.Dulled, CityLooks.Rubble };
        foreach (var cell in ground.Scatter().stones.Where(s => (s.laid ? s.size > laidLeast : s.size > stoneLeast) && (stonesTo <= 0f || plan.buildings.Any(b => (b.at - new Vector2(s.at.x, s.at.z)).sqrMagnitude < stonesTo * stonesTo))).GroupBy(s => KitMesh.CellAt(s.at, CellAcross)))
        {
            var r = new KitRecipe("plain", "scatter", BuildingRole.Street, true, 1f, 1f, 1);
            var foot = cell.First().at;
            foreach (var s in cell)
                r.near.Add(new KitSolid(s.laid ? SolidShape.Box : SolidShape.Dome, stones[Mathf.Clamp((int)(s.tone * 3f), 0, 2)], -1, s.at - foot + Vector3.up * (s.laid ? 0f : s.size * s.flat * 0.25f), new Vector3(s.size, s.size * s.flat, s.size * (s.deep > 0f ? s.deep : 0.85f)) * (s.laid && laidLeast > 0f ? 1.35f : 1f), Quaternion.Euler(s.tilt, s.turn, 0f), 0));
            parts.Add(new Part { recipe = r, corner = foot, turn = Quaternion.identity, name = "stones" });
        }
        parts.AddRange(Added());
        return parts;
    }

    static KitRecipe LampPost()
    {
        var r = new KitRecipe("plain", "a lamp post", BuildingRole.Street, true, 0.3f, 0.3f, 1);
        void Box(string look, float up, float wide, float high) => r.near.Add(new KitSolid(SolidShape.Box, look, -1, Vector3.up * up, new Vector3(wide, high, wide), Quaternion.identity, 0));
        Box(CityLooks.Log, 1.25f, 0.1f, 2.5f);
        Box(CityLooks.OiledLamp, 2.68f, 0.2f, 0.3f);
        Box(CityLooks.Tarred, 2.51f, 0.28f, 0.04f);
        Box(CityLooks.Tarred, 2.86f, 0.32f, 0.06f);
        Box(CityLooks.Tarred, 2.92f, 0.16f, 0.06f);
        r.glows.Add(new KitSolid(SolidShape.Box, CityLooks.OiledLamp, -1, Vector3.up * 2.68f, new Vector3(0.2f, 0.3f, 0.2f), Quaternion.identity, 0));
        return r;
    }

    static string[] added = Array.Empty<string>();

    static IEnumerable<Part> Added()
    {
        foreach (var said in added)
        {
            var f = said.Split(',');
            float N(int i) => float.Parse(f[i], CultureInfo.InvariantCulture);
            var r = new KitRecipe("plain", "added", BuildingRole.Street, true, 1f, 1f, 1);
            r.near.Add(new KitSolid(SolidShape.Box, f[0], -1, Vector3.zero, new Vector3(N(4), N(5), N(6)), Quaternion.identity, 0));
            yield return new Part { recipe = r, corner = new Vector3(N(1), N(2), N(3)), turn = Quaternion.identity, name = "a step added for the walk" };
        }
    }

    static IEnumerable<Part> Rest(string key, SettlementPlan plan, ITestGround ground)
    {
        var rest = new SettlementPlan(key);
        rest.bounds.AddRange(plan.bounds);
        rest.gates.AddRange(plan.gates);
        rest.racks.AddRange(plan.racks);
        rest.boats.AddRange(plan.boats);
        rest.things.AddRange(plan.things);
        rest.buildings.AddRange(plan.buildings.Where(b => b.kit == null));
        var mesh = KitMesh.LaidAs(new KitLevel(CellAcross, CellAcross, null, null, false), () => QuarterPieces.Village(rest, ground.Height));
        var cells = mesh.skins.Select(s => s.cell).Concat(mesh.thatchByCell.Keys).Distinct().ToList();
        var made = new Part[cells.Count];
        Parallel.For(0, cells.Count, i =>
        {
            var foot = new Vector3((cells[i].x + 0.5f) * CellAcross, 0f, (cells[i].y + 0.5f) * CellAcross);
            var s = new Soup();
            foreach (var k in mesh.skins.Where(k => k.cell == cells[i])) s.Add(k.vertices.Select(v => v - foot).ToList(), k.normals, k.triangles, Look(KitMesh.Outdoors(k.look)), k.look.EndsWith(KitMesh.Indoors) ? Soup.Indoors : (byte)0);
            if (mesh.thatchByCell.TryGetValue(cells[i], out var straw)) s.Add(straw.fringed.vertices.Select(v => v - foot).ToList(), straw.fringed.normals, straw.fringed.triangles, Look("the thatch", new Color(0.62f, 0.52f, 0.34f)), 0);
            made[i] = new Part { corner = foot, turn = Quaternion.identity, name = "the rest", levels = Levels(s) };
        });
        return made;
    }

    static object Folk(MadePlace place)
    {
        var said = new Dictionary<string, object>();
        List<PlacePerson> own = place.folk == null ? Peopled(place, figures) : null;
        foreach (var hour in new[] { PlaceHour.Noon, PlaceHour.Dusk })
            said[hour.ToString().ToLowerInvariant()] = (own ?? place.folk(hour)).Select(p => new { at = A(p.at), turn = R(p.turn), pose = p.pose.ToString(), tall = R(p.tall), p.number, p.old, cloth = p.cloth is { } c ? new[] { R(c.r), R(c.g), R(c.b) } : null }).ToArray();
        said["ways"] = place.Ways.Where(w => w.line.Length > 1).Select(w => new { w.name, w.half, line = w.line.SelectMany(v => new[] { R(v.x), R(v.y) }).ToArray() }).ToArray();
        if (place.aloft)
        {
            said["heights"] = place.Heights.Where(w => w.line.Length > 1).Select(w => new { w.name, line = w.line.Select(A).ToArray() }).ToArray();
            said["climbs"] = place.Plan.buildings.Where(b => b.kit != null).SelectMany(h =>
            {
                var (corner, turn) = place.stands(h, 0f);
                return SettlementKinds.Make(h, CottageDress.Below(h, place.Ground.Height)).climbs.Select(c => new { name = h.household.name, line = c.treads.Select(t => A(corner + turn * t)).ToArray() });
            }).ToArray();
        }
        return said;
    }

    static string[] figures = Array.Empty<string>();

    static List<PlacePerson> Peopled(MadePlace place, string[] said)
    {
        var all = new List<PlacePerson>();
        foreach (string one in said)
        {
            var f = one.Split(',');
            float N(int i) => f.Length > i && f[i] != "" ? float.Parse(f[i], CultureInfo.InvariantCulture) : 0f;
            string pose = f.Length > 4 ? f[4] : "stand";
            int n = all.Count + 1;
            bool young = pose is "child" or "run" or "swing" or "swim";
            float x = N(0), z = N(1), floor = Mathf.Max(place.Plan.DeckAt(new Vector2(x, z)), Mathf.Max(place.Ground.Water, place.Ground.Height(x, z)));
            var at = new Vector3(x, floor + N(2), z);
            if (all.Any(o => Vector3.Distance(o.at, at) < 0.6f)) continue;
            all.Add(new PlacePerson(at, f.Length > 3 ? N(3) : n * 137 % 360, pose == "child" ? PlacePose.Stand : Enum.Parse<PlacePose>(pose, true), n, young ? 1.06f + 0.1f * (n % 4) : 1.6f + 0.05f * (n % 4)));
        }
        return all;
    }
}
