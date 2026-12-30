// The kit bench's meshes: a building kind's recipes made by the game's own plain code (KitBuildings, KitBlueprints, SettlementGrounds, KitMesh) and written as raw vertices and triangles with each skin's look, colour, paint and rendering layers, as KitDrawn (Unity's half) hands them to the kit's shader; the paintings made at run time (the plait, the checker, the straw's palette) beside them. Usage: kitmeshes <folder> scene:<key> eye=x,up,z at=x,up,z [reach=metres] [whole=metres] [plain=metres] [hour=18.6 (on the clock)] [film=frames,a second,from (seconds after the hour)] [in=a building's name[+another ...]] [cut=metres] [rock=degrees] [time=seconds] [hovers=1] [figure=x,z[,up[,turn[,pose]]] ...], a whole place from an eye in it (Scene.cs), the key a place's of the list (PlaceList), a ship's (ShipScene.cs) or the new village's at a moment (new-village:<seed>:<days since the landing>[:<crew>], NewVillageScene), kitmeshes <folder> raft <spec.json>, the raft on her sea (RaftScene.cs), kitmeshes <folder> thin:<key> <eye>:<at> ..., a town laid light once for many eyes (ThinKept.cs), or kitmeshes <folder> <city | village:<key>> <type> <type|furniture> <seed> <count> <variants a,b,c | ->.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

public static class Program
{
    const string VillagePrefix = "village:", ScenePrefix = "scene:", ThinPrefix = "thin:";
    const float PlaitMetres = 0.6f;
    const uint OnDefault = 1u, UnlitByLamps = 1u << 1, IndoorNear = 1u << 8, IndoorFar = 1u << 9, IndoorFarthest = 1u << 10, Washed = 1u << 11, Sheltered = 1u << 12, Roomed = 1u << 13;

    internal static AfarSheet sheet;

    internal sealed class Thing
    {
        public string what;
        public KitMesh mesh;
        public float frontage, depth;
        public string door;
        public bool paletted, metred, bare;
    }

    public static int Main(string[] args)
    {
        HomesHand.OneLight = true;
        if (args.Length > 1 && args[1].StartsWith(ScenePrefix)) return Scened(args[0], args[1].Substring(ScenePrefix.Length), args.Skip(2).ToArray());
        if (args.Length > 2 && args[1].StartsWith(ThinPrefix)) return ThinKept.Made(args[0], args[1].Substring(ThinPrefix.Length), args.Skip(2).Select(a => a.Split(':')).Select(a => (Point(a[0]), Point(a[1]))).ToList(), Handed(args[1].Substring(ThinPrefix.Length)));
        if (args.Length > 2 && args[1] == "wetting") return Wetting(args.Skip(2).Select(Number).ToArray());
        if (args.Length > 3 && args[1] == "wet") return Wetted(args.Skip(2).ToArray());
        if (args.Length > 2 && args[1] == "dark") return DarkKept.Made(args[0], args.Skip(2).ToArray());
        if (args.Length == 3 && args[1] == "raft") return RaftScene.Made(args[0], args[2]);
        if (args.Length == 3 && args[1] == "levels") return LevelsScene.Made(args[0], args[2]);
        if (args.Length != 7)
        {
            Console.Error.WriteLine("kitmeshes <folder> <city | village:<key>> <type> <type|furniture> <seed> <count> <variants a,b,c | ->");
            return 2;
        }
        string folder = args[0], place = args[1], kind = args[2];
        bool furniture = args[3] == "furniture";
        int seed = int.Parse(args[4], CultureInfo.InvariantCulture), count = int.Parse(args[5], CultureInfo.InvariantCulture);
        var variants = args[6] == "-" ? null : args[6].Split(',').Select(v => int.Parse(v, CultureInfo.InvariantCulture)).ToArray();
        List<Thing> things;
        try { things = place.StartsWith(VillagePrefix) ? Houses(place.Substring(VillagePrefix.Length), kind, variants, count) : Recipes(place, kind, furniture, seed, count, variants); }
        catch (ArgumentException e)
        {
            Console.Error.WriteLine(e.Message);
            return 1;
        }
        Directory.CreateDirectory(folder);
        Write(folder, things);
        return 0;
    }

    static float Number(string n) => float.Parse(n, CultureInfo.InvariantCulture);

    static Vector3 Point(string said)
    {
        var n = said.Split(',').Select(Number).ToArray();
        return new Vector3(n[0], n[1], n[2]);
    }

    static PlacePerson Figure(string said, int number)
    {
        var f = said.Split(',');
        string pose = f.Length > 4 ? f[4] : "stand";
        bool child = pose is "child" or "splash" || pose is "run" or "swing" or "swim";
        var as_ = pose == "child" ? PlacePose.Stand : pose == "splash" ? PlacePose.Play : Enum.Parse<PlacePose>(pose, true);
        return new PlacePerson(new Vector3(Number(f[0]), f.Length > 2 ? Number(f[2]) : 0f, Number(f[1])), f.Length > 3 ? Number(f[3]) : number * 137 % 360, as_, number, child ? 1.06f + 0.1f * (number % 4) : 1.6f + 0.05f * (number % 4));
    }

    static MadePlace Handed(string key)
    {
        TrailsToViews.On |= Environment.GetEnvironmentVariable("BENCH_TRAILS") == "1";
        if (key.StartsWith(TrailScene.Prefix) && PlaceList.Find(key) == null) return TrailScene.Of(key);
        if (key == PeakWhole.Key) PlaceList.Hand(PeakWhole.Place());
        if (PlaceList.Find(key) == null) IslandHomesHanded.Fill();
        if (PlaceList.Find(key) == null) HomeIslandGround.Fill();
        if (PlaceList.Find(key) == null) NearIsleGround.Fill();
        var found = PlaceList.Find(key);
        if (TrailsToViews.On && found != null) TrailScene.LayTheSail(found);
        if (WallScene.Asked != null && key is HomeVillageMade.Key or HomeVillageAfter.Key) WallScene.Builds(found);
        return found;
    }

    static int Shipped(string folder, string key, Vector3 eye, Vector3 at, float hour, float[] seconds)
    {
        var ship = new ShipScene(key, eye, hour, seconds);
        (eye, at) = (ship.Rides(eye), ship.Rides(at));
        float[] A(Vector3 p) => new[] { p.x, p.y, p.z };
        Directory.CreateDirectory(folder);
        var halves = ShipMesh.HullHalves(ShipPlan.Lines, out float most);
        File.WriteAllBytes(Path.Combine(folder, "halves.f32"), halves.SelectMany(BitConverter.GetBytes).ToArray());
        Write(folder, ship.Built.Select((m, i) => new Thing { what = $"part {i}", mesh = m, door = "" }).ToList(), ship, new
        {
            eye = A(eye), at = A(at), water = ShipPlan.Waterline, lo = A(ship.Lo), hi = A(ship.Hi), canopies = Array.Empty<float[]>(), smokes = Array.Empty<float[]>(), rooms = Array.Empty<object>(),
            lamps = LampsOf(ship.Lamps.Select(l => (l.at, l.size, l.look, 1f))).Concat(ship.Embers.Select(e => (object)new { at = A(e.at), size = 0.3f, look = CityLooks.Glow, much = e.much, colour = new[] { 1f, 0.42f, 0.13f }, e.frame })).ToArray(), row = false, cut = false,
            hull = new { wide = ShipMesh.HullAlong, high = ShipMesh.HullUp, most, size = new[] { ShipPlan.Lines.length, ShipMesh.HullBottom(ShipPlan.Lines), ShipMesh.HullTop(ShipPlan.Lines), 1f } },
        }, ShipScene.Glows);
        Console.WriteLine(ship.Said);
        return 0;
    }

    static int Bare(string folder, IScene scene, KitMesh whole, Vector3 eye, Vector3 at, List<(Vector3 at, float size, string look, float much)> lamps, string said, (Vector3 middle, float half)? shaded = null)
    {
        float[] A(Vector3 p) => new[] { p.x, p.y, p.z };
        Directory.CreateDirectory(folder);
        var (middle, wide) = shaded ?? (eye, 90f);
        var half = new Vector3(wide, 45f, wide);
        Write(folder, new List<Thing> { new() { what = "near", mesh = whole, door = "", bare = true } }, scene, new
        {
            eye = A(eye), at = A(at), water = 0f, lo = A(middle - half), hi = A(middle + half), canopies = Array.Empty<float[]>(), smokes = Array.Empty<float[]>(), rooms = Array.Empty<object>(), lamps = LampsOf(lamps), row = false, cut = false,
        }, new PlaceGlow[] { new(CityLooks.WarmPane, 0.8f) });
        Console.WriteLine(said);
        return 0;
    }

    static object Said(WetWeather w) => new { ground = VillageWet.Ground(w) is var g ? new[] { g.x, g.y, g.z } : null, w.spots, w.soak, w.film, w.pool, w.steam, drying = w.Drying };

    static int Wetting(float[] fallen)
    {
        var w = new WetWeather();
        var all = new List<object>();
        for (int k = 0; k < fallen.Length; k++)
        {
            w = w.Then(new WetWeather.Air(1f, 0f, Vector2.zero), 0f, fallen[k] - (k > 0 ? fallen[k - 1] : 0f));
            all.Add(Said(w));
        }
        Console.WriteLine(JsonSerializer.Serialize(all));
        return 0;
    }

    static int Wetted(string[] said)
    {
        var f = said.Select(Number).ToArray();
        float seconds = f[0], rain = f[1], after = f.Length > 2 ? f[2] : 0f, sun = f.Length > 3 ? f[3] : 0f, wind = f.Length > 4 ? f[4] : 0f;
        var w = new WetWeather();
        for (float t = 0f; t < seconds; t++) w = w.Then(new WetWeather.Air(rain, 0f, Vector2.zero), 0f, Mathf.Min(1f, seconds - t));
        for (float t = 0f; t < after; t++) w = w.Then(new WetWeather.Air(0f, sun, Vector2.right * wind), PatchRules.Default.Drying(sun, wind), Mathf.Min(1f, after - t));
        Console.WriteLine(JsonSerializer.Serialize(Said(w)));
        return 0;
    }

    static int Slipped(string folder, string key, Vector3 eye, Vector3 at, float? time)
    {
        var slip = new SlipScene(key, eye, at, time);
        float[] A(Vector3 p) => new[] { p.x, p.y, p.z };
        Directory.CreateDirectory(folder);
        Write(folder, slip.Built.Select((m, i) => new Thing { what = $"part {i}", mesh = m, door = "" }).ToList(), slip, new
        {
            eye = A(slip.Eye), at = A(slip.At), water = 0f, lo = A(slip.Lo), hi = A(slip.Hi), canopies = Array.Empty<float[]>(), smokes = Array.Empty<float[]>(), rooms = Array.Empty<object>(),
            lamps = LampsOf(slip.Lamps.Select(l => (l.at, l.size, l.look, 1f))), row = false, cut = false,
        }, ShipScene.Glows);
        Console.WriteLine(slip.Said);
        return 0;
    }

    static int Scened(string folder, string key, string[] said)
    {
        var set = said.Where(v => v.Contains('=')).Select(v => v.Split('=', 2)).ToLookup(v => v[0], v => v[1]);
        if (SlipScene.Has(key)) return Slipped(folder, key, Point(set["eye"].First()), Point(set["at"].First()), set["time"].FirstOrDefault() is { } since ? Number(since) : null);
        if (ShipScene.Has(key)) return Shipped(folder, key, Point(set["eye"].First()), Point(set["at"].First()), set["hour"].FirstOrDefault() is { } clock ? Number(clock) : 12f, set["film"].FirstOrDefault()?.Split(',').Select(Number).ToArray() is { } many ? Enumerable.Range(0, (int)many[0]).Select(i => many[2] + i / many[1]).ToArray() : new[] { set["time"].FirstOrDefault() is { } when ? Number(when) : 0f });
        if (key == CityWallsScene.Key && new CityWallsScene() is var walls) return Bare(folder, walls, walls.whole, walls.eye, walls.at, new(), "a city's wall in each substance, over its swatch");
        if (CityStreetScene.Has(key) && new CityStreetScene(key) is var city) return Bare(folder, city, city.whole, city.eye, city.at, city.lamps, city.said, city.seen);
        if (WallScene.Asked != null && key.StartsWith(NewVillageScene.Prefix)) WallScene.Treads(NewVillageScene.LaidOnTheDoor);
        var newVillage = key.StartsWith(NewVillageScene.Prefix) ? NewVillageScene.Of(key) : null;
        if (newVillage == null && Handed(key) == null)
        {
            Console.Error.WriteLine($"no settlement {key}: one of {string.Join(", ", PlaceList.Keys)}");
            return 1;
        }
        CutLeaves.On = set["cut-leaves"].Any();
        var flames = set["flames"].FirstOrDefault()?.Split(',');
        HearthFlames.On = flames != null;
        var ask = new Scene.Ask { key = key, eye = Point(set["eye"].First()), at = Point(set["at"].First()) };
        if (set["reach"].FirstOrDefault() is { } reach) ask.reach = Number(reach);
        if (set["whole"].FirstOrDefault() is { } whole) ask.whole = Number(whole);
        if (set["plain"].FirstOrDefault() is { } plain) ask.plain = Number(plain);
        if (set["in"].FirstOrDefault() is { } within) ask.rooms = within.Split('+');
        if (set["cut"].FirstOrDefault() is { } cut) ask.cut = Number(cut);
        if (set["rock"].FirstOrDefault() is { } rock) ask.rock = Number(rock);
        if (set["hour"].FirstOrDefault() is { } hour) ask.hour = Number(hour);
        if (set["film"].FirstOrDefault()?.Split(',').Select(Number).ToArray() is { } film) ask.seconds = Enumerable.Range(0, (int)film[0]).Select(i => film[2] + i / film[1]).ToArray();
        if (set["time"].FirstOrDefault() is { } time) ask.time = Number(time);
        if (set["rain"].FirstOrDefault() is { } rain)
        {
            var f = rain.Split(',').Select(Number).ToArray();
            ask.rain = f[0];
            ask.fall = new Vector3(f[1], -8.5f, f[2]).normalized;
        }
        if (set["storm"].FirstOrDefault() is { } storm)
        {
            var f = storm.Split(',').Select(Number).ToArray();
            ask.storm = FolkLaid.Storms(f[0], f.Length > 1 ? f[1] : 600f);
        }
        if (set["weather"].FirstOrDefault() is { } weather)
            ask.lived = FolkLaid.Lived(ask.hour, ask.storm, weather);
        ask.hovers = set["hovers"].Any();
        ask.thin = set["thin"].Any();
        ask.afar = set["afar"].Any();
        ask.shade = set["shade"].Any();
        ask.trodden = set["trodden"].Any();
        ask.trade = set["trade"].FirstOrDefault();
        if (set["rope"].FirstOrDefault() is { } moment)
        {
            ask.rope = RopePictured.At(moment);
            (ask.eye, ask.at) = (ask.rope.eye, ask.rope.look);
            Console.Error.WriteLine($"rope {moment}: {ask.rope.said}");
        }
        if (set["brought"].FirstOrDefault() is { } brought)
        {
            ask.rope = new RopePictured.Drawn();
            var laid = BroughtPictured.Of(brought, "PeakFolk");
            ask.rope.things.AddRange(laid.things);
            ask.rope.people.AddRange(laid.people);
        }
        if (WallScene.Asked != null && newVillage != null) WallScene.Builds(newVillage);
        if (WallScene.Asked != null && (newVillage != null || key is HomeVillageMade.Key or HomeVillageAfter.Key)) (ask.rope ??= new RopePictured.Drawn()).things.AddRange(WallScene.Things());
        ask.beasts = set["beasts"].FirstOrDefault();
        ask.figures.AddRange(set["figure"].Select(Figure));
        var scene = new Scene(ask, newVillage);
        Directory.CreateDirectory(folder);
        if (scene.wet != null) File.WriteAllBytes(Path.Combine(folder, "wetground.bin"), System.Runtime.InteropServices.MemoryMarshal.AsBytes<float>(scene.wet.Picture()).ToArray());
        float[] A(Vector3 p) => new[] { p.x, p.y, p.z };
        Vector3 eye = scene.Row ? ask.eye : scene.Seen(ask.eye), at = scene.Row ? ask.at : scene.Seen(ask.at);
        Write(folder, scene.built.Select((m, i) => new Thing { what = i == 0 ? "near" : i == 1 ? "farther" : "stones", mesh = m, door = "" }).ToList(), scene, new
        {
            eye = A(eye), at = A(at), water = scene.WaterLevel, lo = A(scene.lo), hi = A(scene.hi),
            canopies = scene.canopies.Select(c => new[] { c.at.x, c.at.y, c.at.z, c.reach }).ToArray(),
            lamps = LampsOf(scene.lamps), smokes = scene.smokes.Select(k => new[] { k.at.x, k.at.y, k.at.z, k.size }).ToArray(), row = scene.Row, cut = !float.IsNaN(ask.cut), column = scene.Column is { } m ? new[] { m.at.x, m.at.y, m.at.z, m.reach, m.rise, m.lean, m.pale, m.fire } : null, wetGround = scene.wet == null ? null : new { from = new[] { scene.wet.from.x, scene.wet.from.y }, across = scene.wet.Across, scene.wet.size },
            rooms = scene.storeys.GroupBy(r => r.building).Select(b => (storeys: b.ToList(), far: b.Min(r => Vector3.Distance(r.world((r.room.lo + r.room.hi) * 0.5f), eye)))).Where(b => scene.Row || b.far < LitTo).OrderBy(b => ask.rooms.Length > 0 && b.storeys[0].building == 1 ? -1f : b.far).SelectMany(b => b.storeys).Take(Rooms).Select(r => RoomSaid(r.room, r.world, r.turn)).ToArray(),
            flames = flames == null ? null : FlamesSaid(folder, scene, eye, flames[0] == "soft", Number(flames[1])), rock = scene.rock == null ? null : RockSaid(folder, scene.rock, scene.Lights), gleams = scene.Gleams, trodden = scene.trodden == null ? null : TroddenSaid(folder, scene),
        }, scene.Shines, ask.thin && Environment.GetEnvironmentVariable("BENCH_SHEET") == "1");
        return 0;
    }

    const float GatheringWide = 1.7f, BedUp = 0.35f;

    static object FlamesSaid(string folder, Scene scene, Vector3 eye, bool soft, float t)
    {
        var fires = scene.lamps.Where(l => l.look == CityLooks.HomeFlameHigh).Select(l => (at: l.at - Vector3.up * (l.size / 1.5f * 0.6f + 0.55f), size: l.size / 1.5f / GatheringWide)).Select(f => (f.at, f.size, smoke: 1f, hiss: 0f)).Concat(scene.fires.Select(f => (at: f.at - Vector3.up * (BedUp * f.size), f.size, f.smoke, f.hiss))).OrderByDescending(f => (f.at - eye).sqrMagnitude).ToList();
        var said = new List<object>();
        var cards = new List<HearthFlames.Card>();
        foreach (HearthFlames.Kind kind in Enum.GetValues(typeof(HearthFlames.Kind)))
        {
            string name = "flames-" + kind.ToString().ToLowerInvariant();
            int count = 0;
            using var corners = new BinaryWriter(File.Create(Path.Combine(folder, name + ".bin")));
            using var faces = new BinaryWriter(File.Create(Path.Combine(folder, name + "-tris.bin")));
            foreach (var (at, size, smoke, hiss) in fires)
            {
                var bed = at + Vector3.up * (BedUp * size);
                if (size <= 0.02f && kind != HearthFlames.Kind.Smoke) continue;
                if (soft) HearthFlames.At(cards, bed, Mathf.Max(size, kind == HearthFlames.Kind.Smoke ? 0.24f * (1f + hiss) : 0f), t, 7, new Vector2(0.25f, 0.1f));
                else HearthFlames.OfTheGame(cards, bed, size, t, 7);
                foreach (var c in cards.Where(c => c.kind == kind && c.bright > 0f).OrderByDescending(c => (c.foot - eye).sqrMagnitude))
                {
                    HearthFlames.Corners(c, eye, out var side, out var up);
                    for (int k = 0; k < 4; k++)
                    {
                        float u = k % 2, v = k / 2;
                        var p = c.foot + side * ((u - 0.5f) * c.wide) + up * (v * c.high);
                        var colour = kind == HearthFlames.Kind.Smoke ? Color.Lerp(new Color(0.55f, 0.53f, 0.5f, 0.42f * Mathf.Min(1.6f, smoke) * c.bright), new Color(0.78f, 0.79f, 0.82f, Mathf.Min(0.9f, 1.1f * smoke * c.bright)), hiss) : kind == HearthFlames.Kind.Spark ? new Color(1f, 0.62f, 0.24f, c.bright) : new Color(1f, 1f, 1f, c.bright);
                        foreach (float f in new[] { p.x, p.y, p.z, colour.r, colour.g, colour.b, colour.a, u, v, c.seed, c.age }) corners.Write(f);
                    }
                    foreach (int i in new[] { 0, 2, 1, 1, 2, 3 }) faces.Write(count * 4 + i);
                    count++;
                }
            }
            said.Add(new { name, kind = kind.ToString(), count = count * 6 });
        }
        using var ramp = new BinaryWriter(File.Create(Path.Combine(folder, "fireramp.f32")));
        foreach (var c in FireHeat.LightRamp()) foreach (float f in new[] { c.r, c.g, c.b, 1f }) ramp.Write(f);
        return new { soft, t, layers = said };
    }

    static object RockSaid(string folder, RockLaid rock, TownLamps lights)
    {
        float[] V(Vector4 v) => new[] { v.x, v.y, v.z, v.w };
        var said = lights.lamps.SelectMany(l => new[] { l.at.x, l.at.y, l.at.z, l.reach }).Concat(lights.lamps.SelectMany(l => new[] { l.colour.x, l.colour.y, l.colour.z, l.Code })).ToArray();
        int wide = lights.grid.across * CanopyLampGrid.PerCell;
        Console.Error.WriteLine($"lamps {lights.lamps.Count}, cells crowded {lights.grid.crowded}");
        return new { lamps = new { width = lights.lamps.Count, height = 2, data = said }, cells = new { width = wide, height = lights.grid.along, data = lights.grid.cells.SelectMany(c => new[] { c, 0f, 0f, 0f }).ToArray() }, grid = new[] { lights.grid.corner.x, lights.grid.corner.y, lights.grid.across, (float)lights.grid.along }, lampsPerCell = CanopyLampGrid.PerCell, count = rock.Write(folder), look = new Dictionary<string, float[]> { ["_RockOld"] = V(rock.look.old), ["_RockDark"] = V(rock.look.dark), ["_RockFresh"] = V(rock.look.fresh), ["_RockSoft"] = V(rock.look.soft), ["_RockTurf"] = V(rock.look.turf) } };
    }

    static object TroddenSaid(string folder, Scene scene)
    {
        var m = scene.trodden;
        File.WriteAllBytes(Path.Combine(folder, "trodden.rgba"), m.rgba);
        float[] C(Color c) => new[] { c.r, c.g, c.b };
        var p = scene.Colours;
        return new { width = m.wide, height = m.deep, rect = new[] { m.Rect.x, m.Rect.y, m.Rect.z, m.Rect.w }, earth = C(p.earth), sand = C(p.sand), stone = C(TroddenColours.Stone(p.shingle, p.earth)) };
    }

    const float LitTo = 40f;
    const int Rooms = 16, Panes = 4;

    static object RoomSaid(KitStorey l, Func<Vector3, Vector3> world, Quaternion turn)
    {
        float[] A(Vector3 p) => new[] { p.x, p.y, p.z };
        var middle = world(new Vector3((l.lo.x + l.hi.x) * 0.5f, l.lo.y, (l.lo.z + l.hi.z) * 0.5f));
        var across = turn * Vector3.right;
        float wide = l.faces ? KitStorey.Out : 0f, high = l.faces ? KitStorey.OutUp : 0f;
        return new
        {
            at = new[] { middle.x, middle.y, middle.z, across.x }, size = new[] { (l.hi.x - l.lo.x) * 0.5f + wide, l.hi.y - l.lo.y + high, (l.hi.z - l.lo.z) * 0.5f + wide, across.z },
            doors = l.doors.Take(2).Select(d => A(world(d))).ToArray(), fire = l.fire is { } f ? A(world(f)) : null, fireMost = Mathf.Min(99f, l.fireMost), lamp = l.lamp is { } p ? A(world(p)) : null,
            panes = l.windows.Where(w => w.look == null).OrderByDescending(w => w.size).Take(Panes).Select(w => A(world(w.at)).Append(w.size).ToArray()).ToArray(), skins = LampsOf(l.windows.Where(w => w.look != null).Select(w => (world(w.at), w.size, w.look, 1f))), small = LampsOf(l.small.Select(w => (world(w.at), w.size, w.look, 1f))),
        };
    }

    static readonly Color Flame = new(1f, 0.6f, 0.25f);

    static object[] LampsOf(IEnumerable<(Vector3 at, float size, string look, float much)> lamps) => lamps.Select(l =>
    {
        var c = l.look == CityLooks.Glow || l.look.StartsWith(Scene.OwnFlame) ? Flame : KitMesh.ColourOf(l.look);
        return (object)new { at = new[] { l.at.x, l.at.y, l.at.z }, l.size, l.look, l.much, colour = new[] { c.r, c.g, c.b } };
    }).ToArray();

    static List<Thing> Recipes(string cityName, string kind, bool furniture, int seed, int count, int[] variants)
    {
        var city = KitBuildings.City(cityName) ?? throw new ArgumentException($"no city {cityName}: one of {string.Join(", ", KitBuildings.All.Select(c => c.id))}, or village:<key>");
        if (furniture)
        {
            var pieces = city.id == "bone" && BoneWall.Part(kind) != null ? Enumerable.Range(seed, count).Select(n => BoneWall.Make(kind, 0f, n)).ToList() : KindPicture.One(city, kind);
            if (pieces.Count == 0) throw new ArgumentException($"no piece {kind} in {city.id}: one of {string.Join(", ", city.furniture.Select(f => f.name))}");
            return pieces.Select(Of).ToList();
        }
        var t = Array.Find(city.types, k => k.name == kind) ?? KitBuildings.HinterlandKind(city.id, kind);
        if (t == null) throw new ArgumentException($"no type {kind} in {city.id}: one of {string.Join(", ", city.types.Select(k => k.name))}");
        if (KitBlueprints.Has(kind) && variants == null)
            return Enumerable.Range(0, count).Select(v =>
            {
                int b = v % KitBlueprints.Count;
                var plot = KitBlueprints.PlotFor(kind, b, t.frontage, t.depth);
                return Of(KitBlueprints.Make(city.id, kind, plot.x, plot.y, seed + v, b));
            }).ToList();
        var laid = variants ?? KitBuildings.Variants(seed, count);
        return laid.Select((v, i) => Of(KitBuildings.Make(city, t, seed + i, v))).ToList();
    }

    static Thing Of(KitRecipe r)
    {
        var f = KindPicture.FactsOf(r, 1);
        string door = string.Join("; ", f.doors.Select(d => string.Format(CultureInfo.InvariantCulture, "{0:0.00} by {1:0.00} m", d.wide, d.high)));
        return new Thing { what = f.what, mesh = KitMesh.Of(r), frontage = r.frontage, depth = r.depth, door = door };
    }

    static List<Thing> Houses(string key, string kind, int[] chosen, int count)
    {
        _ = Handed(key);
        SettlementPlan plan;
        try { plan = TestGroundVillages.Plan(key); }
        catch (KeyNotFoundException) { throw new ArgumentException($"no village {key}: one of {string.Join(", ", TestGroundVillages.Keys)}"); }
        if (plan.buildings.Any(b => b.kit == kind)) chosen ??= SettlementKinds.Shown(plan, kind, count).ToArray();
        chosen ??= Enumerable.Range(0, Math.Min(count, plan.buildings.Count)).ToArray();
        return chosen.Select(i =>
        {
            if (i < 0 || i >= plan.buildings.Count) throw new ArgumentException($"{key} has houses 0 to {plan.buildings.Count - 1}");
            var h = plan.buildings[i];
            var alone = new SettlementPlan(key);
            var (floor, under) = h.kit == null ? (0f, 0f) : PlaceList.KitOf(h.kit).alone(h);
            alone.buildings.Add(new SettlementBuilding(new Vector2(h.wide * 0.5f, h.deep * 0.5f), new Vector2(0f, -1f), h.wide, h.deep, floor, h.eaves, h.rise, h.wall, h.roof, h.lean, h.chimney, h.seed, h.household, h.walling, h.kit, h.mirrored, h.sideOn, h.doorOff, h.porch));
            if (h.kit != null)
            {
                var facts = Of(SettlementKinds.Make(alone.buildings[0]));
                return new Thing { what = $"{h.kit} {i}, {SettlementKinds.Said(h)}", mesh = QuarterPieces.Village(alone, (x, z) => under), frontage = h.wide, depth = h.deep, door = facts.door };
            }
            return new Thing { what = $"house {i}: {h.walling} walls, {h.roof.Replace("kit.", "")} roof", mesh = QuarterPieces.Village(alone, (x, z) => under), frontage = h.wide, depth = h.deep, door = "" };
        }).ToList();
    }

    static uint LayersOf(string look)
    {
        if (look.EndsWith(KitMesh.Indoors))
        {
            float shade = KitMesh.ShadeOf(look);
            return UnlitByLamps | (shade >= KitMesh.NearShade ? IndoorNear : shade >= KitMesh.FarShade ? IndoorFar : IndoorFarthest);
        }
        if (look is CityLooks.Limewash or CityLooks.OldLimewash or CityLooks.Cob) return OnDefault | Washed;
        return look == CityLooks.Lining || KitMesh.IsSheltered(look) ? OnDefault | Sheltered : OnDefault;
    }

    static KitPainting PaintedAs(KitMesh.Skin k) => KitPaintings.Of(k.look) ?? k.grain;

    static Vector2 Metred(Vector3 p, Vector3 n)
    {
        var along = new Vector3(-n.z, 0f, n.x);
        return Mathf.Abs(n.y) > 0.7f || along.sqrMagnitude < 1e-6f ? new Vector2(p.x, p.z) / PlaitMetres : new Vector2(Vector3.Dot(p, along.normalized), p.y) / PlaitMetres;
    }

    static Vector2 Checked(Vector3 p, Vector3 n)
    {
        float x = Mathf.Abs(n.x), y = Mathf.Abs(n.y), z = Mathf.Abs(n.z), period = Swatches.MissingCheck * 2f;
        return (y >= x && y >= z ? new Vector2(p.x, p.z) : x >= z ? new Vector2(p.z, p.y) : new Vector2(p.x, p.y)) / period;
    }

    internal static void Write(string folder, List<Thing> things, IScene scene = null, object seen = null, PlaceGlow[] glows = null, bool sheeted = false)
    {
        using var vertices = new BinaryWriter(File.Create(Path.Combine(folder, "vertices.bin")));
        using var triangles = new BinaryWriter(File.Create(Path.Combine(folder, "triangles.bin")));
        int vertexAt = 0, indexAt = 0;
        var sheet = sheeted ? new KitSheet(things.SelectMany(t => t.mesh.skins).Where(k => PaintedAs(k) != null).Select(k => k.look)) : null;
        var said = new List<object>();
        var laidOn = new SortedDictionary<string, KitPainting>(StringComparer.Ordinal);
        foreach (var t in things)
        {
            var lo = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
            var hi = -lo;
            var skins = new List<object>();
            void Skin(string look, string painting, string paint, Color colour, uint layers, List<Vector3> v, List<Vector3> n, List<int> tri, Func<int, Vector2> uv)
            {
                if (v.Count == 0) return;
                for (int i = 0; i < v.Count; i++)
                {
                    lo = Vector3.Min(lo, v[i]);
                    hi = Vector3.Max(hi, v[i]);
                    var at = uv(i);
                    foreach (float f in new[] { v[i].x, v[i].y, v[i].z, n[i].x, n[i].y, n[i].z, at.x, at.y }) vertices.Write(f);
                }
                foreach (int i in tri) triangles.Write(i + vertexAt);
                var stuff = KitWetLooks.Of(look == "the thatch" ? CityLooks.Thatch : look);
                skins.Add(new { look, stuff.porous, stuff.shine, painting, paint, colour = new[] { colour.r, colour.g, colour.b }, layers, uncast = scene is Scene { ask: { shade: true } } && t.what == "near", lets = KitLeaves.Lets(look), smoothness = look == KitAfar.Look || look == AfarSheet.Look ? 0f : -1f, first = indexAt, count = tri.Count });
                vertexAt += v.Count;
                indexAt += tri.Count;
            }
            foreach (var whole in t.mesh.skins)
            {
                var k = sheeted || t.bare ? whole : KitGrain.StuffOf(whole.look) != null ? KitGrain.Laid(whole) : HomeGrain.Laid(whole);
                var painted = PaintedAs(k);
                if (painted != null) laidOn[painted.name] = painted;
                if (sheet != null && painted != null)
                {
                    var laid = sheet.Laid(new[] { k });
                    Skin(k.look, "sheet", KitMesh.PaintOf(k.look), Color.white, LayersOf(k.look), laid.vertices, laid.normals, laid.triangles, i => laid.uvs[i]);
                    continue;
                }
                if (k.look == KitAfar.Look || k.look == AfarSheet.Look)
                {
                    Skin(k.look, k.look == KitAfar.Look ? "tones" : "afarsheet", "Stone", Color.white, OnDefault, k.vertices, k.normals, k.triangles, k.UvOf);
                    continue;
                }
                if (Array.IndexOf(CityLooks.CutSheets, k.look) >= 0)
                {
                    Skin(k.look, "none", "", Color.white, OnDefault, k.vertices, k.normals, k.triangles, k.UvOf);
                    continue;
                }
                bool plait = KitMesh.Outdoors(k.look) is CityLooks.Plait or CityLooks.OldPlait, missing = k.look == CityLooks.Missing;
                bool even = t.bare && !t.paletted && KitEven.Is(k), flat = t.paletted && painted == null;
                if (flat) plait = false;
                Skin(k.look, flat || even ? "none" : plait ? "plait" : missing ? "checker" : painted?.name ?? "", flat ? "Stone" : KitMesh.PaintOf(k.look), k.grain != null && KitPaintings.Of(k.look) == null ? KitPaintings.Seen(k.look) : painted?.Mean ?? KitMesh.ColourOf(KitMesh.Outdoors(k.look)), LayersOf(k.look), k.vertices, k.normals, k.triangles,
                    i => t.metred && !k.Painted ? new Vector2(k.vertices[i].x + k.vertices[i].z, k.vertices[i].y) : plait ? Metred(k.vertices[i], k.normals[i]) : missing ? Checked(k.vertices[i], k.normals[i]) : k.UvOf(i));
            }
            var straw = t.mesh.thatch;
            Skin("the thatch", "straw", "Thatch", Color.white, OnDefault, straw.vertices, straw.normals, straw.triangles, i => straw.uvs[i]);
            said.Add(new { t.what, t.frontage, t.depth, t.door, lo = new[] { lo.x, lo.y, lo.z }, hi = new[] { hi.x, hi.y, hi.z }, triangles = t.mesh.Triangles + straw.triangles.Count / 3, skins });
        }
        if (scene != null)
        {
            var skins = new List<object>();
            if (scene is Scene { ask: { shade: true } } shaded)
            {
                var shade = new ShadeCells(things[0].mesh.skins.Where(k => k.triangles.Count > 0).Select(k => new ShadeCells.Skin(k.vertices, k.triangles, k.look.EndsWith(KitMesh.Indoors))).ToList());
                var from = shaded.Seen(shaded.ask.eye);
                int before = indexAt;
                SunStretches met = null;
                int stretch = 0;
                if (Environment.GetEnvironmentVariable("BENCH_SHADE_SUN") is { Length: > 0 } way)
                {
                    var f = Array.ConvertAll(way.Split(','), w => float.Parse(w, System.Globalization.CultureInfo.InvariantCulture));
                    stretch = (int)f[3];
                    met = new SunStretches(shade.cells, hour => Quaternion.AngleAxis((hour - 6.5f - stretch) * 15f + 7.5f / (SunStretches.WaysOf(stretch) - 1), new Vector3(0f, 0.26f, 0.97f)) * new Vector3(f[0], f[1], f[2]));
                    met.Make(stretch);
                }
                foreach (bool sheets in new[] { false, true })
                {
                    int first = indexAt;
                    for (int c = 0; c < shade.cells.Count; c++)
                    {
                        var cell = shade.cells[c];
                        int level = ShadeCells.LevelAt(cell.Away(from), 0);
                        var shape = cell.shapes[level];
                        for (int i = 0; i < shape.at.Length; i++)
                            foreach (float f in new[] { shape.at[i].x, shape.at[i].y, shape.at[i].z, shape.ways[i].x, shape.ways[i].y, shape.ways[i].z, 0f, 0f }) vertices.Write(f);
                        var own = sheets ? shape.sheets : shape.tris;
                        if (met != null) own = own.Where((_, t) => SunStretches.Has(met.Kept(stretch, shade.cells.Count, level, c, sheets).only, t / 3)).ToArray();
                        foreach (int i in own) triangles.Write(i + vertexAt);
                        vertexAt += shape.at.Length;
                        indexAt += own.Length;
                    }
                    if (indexAt > first) skins.Add(new { look = "what throws the shade", caster = true, painting = "none", paint = "", colour = new[] { 1f, 1f, 1f }, layers = OnDefault, first, count = indexAt - first, smoothness = 0f, twoSided = !sheets });
                }
                if (Environment.GetEnvironmentVariable("BENCH_SHADE_FIRE") is { Length: > 0 } thrown)
                {
                    var bed = shaded.lamps.Where(l => l.look == CityLooks.HomeFlameHigh).Select(l => l.at - Vector3.up * (l.size / 1.5f * 0.6f + 0.55f)).OrderBy(at => (at - from).sqrMagnitude).First();
                    var light = bed + Vector3.up * (BedUp + 1.4f);
                    float[] stands = { light.x, light.y, light.z, 18f };
                    void Throws(Vector3[] at, Vector3[] ways, int[] tris, bool bothSides)
                    {
                        for (int i = 0; i < at.Length; i++)
                            foreach (float f in new[] { at[i].x, at[i].y, at[i].z, ways[i].x, ways[i].y, ways[i].z, 0f, 0f }) vertices.Write(f);
                        foreach (int i in tris) triangles.Write(i + vertexAt);
                        if (tris.Length > 0) skins.Add(new { look = "what throws the fire's shade", caster = true, fire = stands, painting = "none", paint = "", colour = new[] { 1f, 1f, 1f }, layers = OnDefault, first = indexAt, count = tris.Length, smoothness = 0f, twoSided = bothSides });
                        vertexAt += at.Length;
                        indexAt += tris.Length;
                    }
                    var parts = ShadeCells.Whole(shade.cells);
                    int begins = indexAt;
                    if (thrown == "first") foreach (var piece in FireMeets.First(parts, light, 18f)) Throws(piece.at, piece.ways, piece.tris, true);
                    else for (int p = 0; p < parts.Count; p++) Throws(parts[p].at, parts[p].ways, parts[p].tris, p % 2 == 0);
                    Console.Error.WriteLine($"the fire at {light}: {(indexAt - begins) / 3} triangles of the village thrown by it, {thrown}");
                }
                Console.Error.WriteLine($"the village's shade: {things[0].mesh.Triangles} triangles whole, {(indexAt - before) / 3} as the game lays it for this eye");
            }
            foreach (var p in scene.Plains)
            {
                for (int i = 0; i < p.vertices.Count; i++)
                    foreach (float f in new[] { p.vertices[i].x, p.vertices[i].y, p.vertices[i].z, p.normals[i].x, p.normals[i].y, p.normals[i].z, p.At(i).x, p.At(i).y }) vertices.Write(f);
                foreach (int i in p.triangles) triangles.Write(i + vertexAt);
                var stuff = Scene.StuffOf(p.look, scene is Scene { Sandy: true });
                skins.Add(new { p.look, p.frame, stuff.porous, stuff.shine, painting = p.painted != null ? p.painted.name : p.paint == "" || p.even ? "none" : "", p.paint, colour = new[] { p.colour.r, p.colour.g, p.colour.b }, layers = p.look.StartsWith("person") ? OnDefault | Roomed : OnDefault, first = indexAt, count = p.triangles.Count, smoothness = p.smoothness, twoSided = p.twoSided });
                vertexAt += p.vertices.Count;
                indexAt += p.triangles.Count;
            }
            said.Add(new { what = "ground", frontage = 0f, depth = 0f, door = "", lo = new float[3], hi = new float[3], triangles = scene.Plains.Sum(p => p.triangles.Count / 3), skins });
        }
        var paintings = new Dictionary<string, object>();
        void Painted(string name, Texture2D p) => Pixels(name, p.width, p.height, p.pixels);
        void Pixels(string name, int width, int height, Color[] pixels)
        {
            using var file = new BinaryWriter(File.Create(Path.Combine(folder, name + ".rgb")));
            foreach (var c in pixels)
                foreach (float f in new[] { c.r, c.g, c.b }) file.Write((byte)Mathf.RoundToInt(Mathf.Clamp01(f) * 255f));
            paintings[name] = new { file = name + ".rgb", width, height };
        }
        Painted("plait", Paint.Plait());
        Painted("checker", Paint.Checker());
        if (Program.sheet != null) Pixels("afarsheet", Program.sheet.Wide, Program.sheet.High, Array.ConvertAll(Program.sheet.Pixels, c => new Color(c.r / 255f, c.g / 255f, c.b / 255f)));
        if (things.Any(t => t.mesh.skins.Any(k => k.look == KitAfar.Look))) Pixels("tones", Tones.Wide, Tones.High, Array.ConvertAll(Tones.Pixels(), c => new Color(c.r / 255f, c.g / 255f, c.b / 255f)));
        if (sheet != null) Pixels("sheet", KitSheet.Width, sheet.height, sheet.Pixels());
        else foreach (var p in laidOn.Values) Pixels(p.name, p.width, p.height, p.Pixels());
        Pixels("straw", GabledThatch.StrawColumns, GabledThatch.StrawRows, Enumerable.Range(0, GabledThatch.StrawColumns * GabledThatch.StrawRows).Select(i => Straw.Colour(i % GabledThatch.StrawColumns, i / GabledThatch.StrawColumns)).ToArray());
        if (scene != null)
            foreach (var p in scene.Plains.Where(p => p.painted != null).Select(p => p.painted).Distinct()) Pixels(p.name, p.size, p.size, p.pixels);
        var sprays = Enumerable.Range(0, CutLeaves.Sheets).Where(s => things.Any(t => t.mesh.skins.Any(k => k.look == CityLooks.CutSheets[s] && k.vertices.Count > 0))).ToArray();
        foreach (int s in sprays)
        {
            using var file = new BinaryWriter(File.Create(Path.Combine(folder, $"sprays{s}.f32")));
            foreach (var mip in SprayPaint.Sheet(s)) file.Write(System.Runtime.InteropServices.MemoryMarshal.AsBytes<Color>(mip));
        }
        var missingLook = Swatches.Missing;
        var facts = new
        {
            vertices = vertexAt,
            indices = indexAt,
            indoorShades = new[] { KitMesh.NearShade, KitMesh.FarShade, KitMesh.FarthestShade },
            missingGlow = Swatches.MissingGlow,
            missingGloss = missingLook.gloss,
            paintings,
            things = said,
            cutSheets = sprays.Select(s => new { sheet = s, look = CityLooks.CutSheets[s], aloneFrom = CutLeaves.AloneOn(s), width = SprayPaint.Wide, height = SprayPaint.High, mips = SprayPaint.Mips }),
            scene = seen,
            stills = PlaceList.All.SelectMany(p => p.still).GroupBy(w => w.look).ToDictionary(g => g.Key, g => new { colour = new[] { g.First().colour.r, g.First().colour.g, g.First().colour.b }, g.First().deep }),
            glows = (glows ?? Array.Empty<PlaceGlow>()).Concat(PlaceList.All.SelectMany(p => p.glows)).GroupBy(g => g.look).ToDictionary(g => g.Key, g => new { g.First().share, g.First().lights, g.First().body, g.First().burns }),
        };
        File.WriteAllText(Path.Combine(folder, "kit.json"), JsonSerializer.Serialize(facts));
    }
}
