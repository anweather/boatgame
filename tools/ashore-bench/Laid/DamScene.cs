// The island with the dam (702) for the ashore bench: raised by the game's own steps as an island of its world, with its broken cliffs; and what the game lays on it as its own shaders are handed it (dam.mjs): the built pieces, the wheel and the beam, the hulls, the trodden ground and the lake's bed, the plants before each eye, the three sheets of water and what falls, for a lake that stands at a level with its gate so far open.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using UnityEngine;

public static class DamScene
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    static string folder;
    static readonly List<string> told = new();

    public static readonly Dictionary<string, string> Places = new()
    {
        ["foot"] = "@-11.5:7.5:-153>-3:20:-121", ["crest"] = "@-30:33.7:-124.4>10:30.5:-113", ["landing"] = "@66:34.6:-30>-20:24:14", ["street"] = "@-16:26.6:0.5>-46:26.2:7", ["boat"] = "@12:2.2:-330>1:24:-120",
        ["wheel"] = "@3.4:33.65:-117.6>4.9:33.3:-113.8", ["stair"] = "@-20.5:25.5:-126.6>2:21:-125", ["overflow"] = "@7:9:-163>21:20:-126", ["lookout"] = "@-70:55.2:-10>10:26:-30", ["bed"] = "@8:26.4:-4>-30:24.6:14",
        ["rock"] = "@-13:4.7:-196>-36:14:-172", ["ways"] = "@-13.5:4.4:-203>-10:9:-150", ["offshore"] = "@10:3:-620>1:30:-120", ["above"] = "@10:150:-330>0:20:-60", ["jets"] = "@-13:14:-160>6:14:-134", ["shore"] = "@46:32.6:44>-24:28:0", ["spring"] = "@30:27.4:30>-24:26:10",
    };

    static (Vector3, Vector3) Eye(string name) => RiverLaid.Told(Places.TryGetValue(name, out string at) ? at : name);

    static void Kept<T>(string name, IEnumerable<T> all) where T : struct => File.WriteAllBytes(Path.Combine(folder, name), MemoryMarshal.AsBytes<T>(all.ToArray()).ToArray());

    static string N(float v) => v.ToString("0.#####", Inv);

    static void Mesh(string kind, IReadOnlyList<Vector3> at, IReadOnlyList<Vector3> up, Func<int, IEnumerable<float>> more, IReadOnlyList<int> tris, string own = "")
    {
        string file = $"dam{told.Count}";
        Kept(file + ".bin", Enumerable.Range(0, at.Count).SelectMany(k => new[] { at[k].x, at[k].y, at[k].z, up[k].x, up[k].y, up[k].z }.Concat(more(k))));
        Kept(file + "-tris.bin", tris);
        Vector3 low = at.Aggregate(Vector3.Min), high = at.Aggregate(Vector3.Max);
        told.Add($"{{\"kind\":\"{kind}\",\"file\":\"{file}\",\"count\":{tris.Count},\"low\":[{N(low.x)},{N(low.y)},{N(low.z)}],\"high\":[{N(high.x)},{N(high.y)},{N(high.z)}]{own}}}");
    }

    static void Built(string name, CastleShape shape, Vector3 origin, Quaternion turn)
    {
        var p = CastleIslePieces.Cut(name, shape);
        Mesh("built", p.at.ConvertAll(v => origin + turn * v), p.up.ConvertAll(v => turn * v), k => new[] { p.colour[k].r, p.colour[k].g, p.colour[k].b, p.colour[k].a, p.laid[k].x, p.laid[k].y, p.laid[k].z }, p.tris);
    }

    static void Sheet(string kind, DamSheets.Sheet s) => Mesh(kind, s.at, s.up, k => new[] { s.laid[k].x, s.laid[k].y, s.colour[k].r, s.colour[k].g, s.colour[k].b, s.colour[k].a }, s.tris);

    static void Falling(string kind, DamFalls.Fall f, FallPiece p, float seen) =>
        Mesh(kind, p.corners.ConvertAll(c => c.at), p.corners.ConvertAll(c => c.run), k => new[] { p.corners[k].along, p.corners[k].own }.SelectMany(v => new[] { v.x, v.y, v.z, v.w }), p.tris, $",\"way\":[{N(f.way.x)},{N(f.way.y)}],\"seen\":{N(seen)}");

    public static void Write(string into, int seed, string[] asked, View view, bool plants, float level, float opened, float flood)
    {
        folder = into;
        var clock = System.Diagnostics.Stopwatch.StartNew();
        IslandPlantsSwitch.On = plants;
        MadeIslands.Use();
        var handed = new DamIslesHanded(IslandWorld.Current);
        handed.HandIn();
        var plan = IslandWorld.Current.Spires(seed).Single(p => handed.Under(p.made) != null);
        var island = new RaisedIsland(plan, seed);
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        MadeWhole.Fill(island);
        Console.WriteLine($"the dam's island raised in {clock.Elapsed.TotalSeconds:0.0} s, {World.Distance(plan.centre, World.HomeCentre) / 1000f:0.0} km from home");
        Told(asked, view.fov, view.aspect, level, opened, flood);
        Scene.Written(folder, seed, new Scene.Subject { plan = plan, island = island, stands = Stands.Today(island), eyes = Eye, kind = "dam" }, asked, view, clock, clock.Elapsed.TotalSeconds);
    }

    public static int Again(string into, string[] asked, float fov, float aspect, float[] lies)
    {
        folder = into;
        Told(asked, fov, aspect, lies[0], lies[1], lies[2]);
        return 0;
    }

    static void Told(string[] asked, float fov, float aspect, float level, float opened, float flood)
    {
        Lays(level, opened, flood);
        Stood(asked, fov, aspect);
        File.WriteAllText(Path.Combine(folder, "dam.json"), $"{{\"level\":{N(level)},\"flood\":{N(flood)},\"drinks\":{{\"lake\":{Four(DamWatersLook.Lake)},\"stream\":{Four(DamWatersLook.Stream)}}},\"over\":{N(DamFalls.Seen(-1, level, DamWater.Over(level), 0f))},\"sheet\":[{IslandSprayPaint.Wide},{IslandSprayPaint.CastleHigh},{IslandSprayPaint.Mips}],\"meshes\":[{string.Join(",\n", told)}],\"kinds\":[{string.Join(",\n", kinds)}],\"eyes\":[{string.Join(",\n", eyes)}]}}");
    }

    static string Four(Vector4 v) => $"[{N(v.x)},{N(v.y)},{N(v.z)},{N(v.w)}]";

    static void Lays(float level, float opened, float flood)
    {
        var isle = DamIslesHanded.Whole;
        foreach (var (name, shape) in isle.InGame()) Built(name, shape, Vector3.zero, Quaternion.identity);
        var turn = Quaternion.Euler(0f, -isle.gate.degrees, 0f);
        Built("wheel", isle.gate.wheel, isle.gate.wheelAt, turn * Quaternion.Euler(0f, 0f, DamWheel.Angle(opened)));
        Built("beam", isle.gate.beam, isle.gate.beamAt + Vector3.up * (opened * DamGatehouse.Lifts), turn);
        var below = new DamBelow(isle.StreamNumbers(), DamIsle.BargeLies);
        below.Step(0f, 0f);
        below.At(below.barge);
        Built("barge", isle.barge, new Vector3(below.x, below.bargeHigh, below.z), Quaternion.Euler(0f, Mathf.Atan2(below.wayX, below.wayZ) * Mathf.Rad2Deg + 14f, 5f));
        var moored = new Vector2(DamSite.Shingle.x - 3.4f, DamSite.Shingle.y + 2f);
        Built("boat", isle.boat, new Vector3(moored.x, Mathf.Max(level, isle.land.Height(moored) + 0.16f), moored.y), Quaternion.Euler(0f, 205f, 0f));
        foreach (var p in new DamGround(isle).pieces) Mesh(p.bed ? "bed" : "trod", p.at, p.up, k => new[] { p.cover[k].r / 255f, p.cover[k].g / 255f, p.cover[k].b / 255f, p.cover[k].a / 255f, p.more[k].x, p.more[k].y, p.more[k].z }, p.tris);
        Sheet("lake", DamSheets.Lake(isle.land));
        Sheet("stream", DamSheets.Stream(isle.land));
        Sheet("overflow", DamSheets.Overflow());
        foreach (var f in new DamFalls(isle).all)
        {
            float seen = DamFalls.Seen(f.head, level, DamWater.Over(level), DamWater.Through(level, opened));
            if (seen <= 0.02f) continue;
            Falling("falling", f, f.water.falling, seen);
            Falling("mist", f, f.water.mist, seen);
        }
    }

    static readonly List<string> kinds = new(), eyes = new();

    static void Stood(string[] asked, float fov, float aspect)
    {
        var stands = new CastleStands(DamIslesHanded.Whole.woods.all, new List<Vector3>());
        foreach (var kind in stands.kinds)
            foreach (var (level, l) in kind.levels.Select((x, l) => (x, l)))
            {
                if (level.plant.tris.Count == 0) continue;
                string file = $"damplant{kinds.Count}";
                Kept(file + ".bin", Enumerable.Range(0, level.plant.at.Count).SelectMany(k =>
                {
                    Vector3 a = level.plant.at[k], b = level.plant.up[k];
                    Color c = level.tint[k];
                    Vector4 u = level.cut[k], w = level.sway[k];
                    return new[] { a.x, a.y, a.z, b.x, b.y, b.z, c.r, c.g, c.b, c.a, u.x, u.y, u.z, u.w, w.x, w.y, w.z, w.w };
                }));
                Kept(file + "-tris.bin", level.plant.tris);
                kinds.Add($"{{\"name\":\"{kind.tree}{kind.form}-{l}\",\"file\":\"{file}\",\"count\":{level.plant.tris.Count},\"shades\":{(l < 2 ? 1 : 0)}}}");
            }
        using (var sheet = File.Create(Path.Combine(folder, "damsheet.f32")))
            foreach (var mip in IslandSprayPaint.CastleSheet()) sheet.Write(MemoryMarshal.AsBytes<Color>(mip));
        float up = Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad), corner = Mathf.Atan(up * Mathf.Sqrt(1f + aspect * aspect)) * Mathf.Rad2Deg;
        for (int e = 0; e < asked.Length; e++)
        {
            var (eye, at) = Eye(asked[e]);
            stands.Pick(eye, (at - eye).normalized, corner, Mathf.Tan(31f * Mathf.Deg2Rad) / up);
            var drawn = new List<string>();
            int n = 0;
            float triangles = 0f;
            foreach (var level in stands.kinds.SelectMany(k => k.levels).Where(l => l.plant.tris.Count > 0))
            {
                if (level.places.Count > 0)
                {
                    Kept($"dameye{e}-{n}.places", level.places);
                    drawn.Add($"[{n},{level.places.Count}]");
                    triangles += level.places.Count * level.plant.tris.Count / 3f;
                }
                n++;
            }
            eyes.Add($"{{\"name\":\"{asked[e]}\",\"plants\":[{string.Join(",", drawn)}],\"triangles\":{N(triangles)}}}");
        }
    }
}
