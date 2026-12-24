// An island of spires (brief 406) for the sea bench, the game's own: its ground as its plan holds it (MadeGround's heights and looks), its spires as SpireCliffs cuts them, coarse far off and fine by the eye, a stand-in wood near by; and its numbers: `spires <size> <seed>` prints them, `spires-land <folder> <size> <seed> <x> <z> <eye x> <eye up> <eye z>` writes what is drawn for one eye (metres from the island's middle), `spires-outline <file.pgm> <size> <seed> <degrees from the landing>` its outline by plain light in a few seconds.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine;

public sealed class SpiresDrawn
{
    const int Cells = 1024, Bed = 512;

    readonly SpireIsle isle;
    readonly MadeGround ground;
    readonly float step, side;
    readonly int n;
    readonly float[] heights;
    readonly SpireCliffs rock;
    readonly Vector2 centre;
    readonly List<float> vertices = new();
    readonly List<uint> triangles = new();

    public SpiresDrawn(SpireSize size, int seed, Vector2 centre)
    {
        this.centre = centre;
        isle = new SpireIsle(seed, size);
        step = SpireLand.Step(isle);
        ground = new MadeGround(SpireLand.Shape(isle), isle.half, step);
        var plan = IslandPlan.MakeSpireIsle(new SpireStood { ground = ground, half = isle.half, reach = isle.reach, step = step, peak = isle.peak }, 1);
        n = plan.GridPoints(out step);
        side = isle.half * 2f;
        heights = new float[n * n];
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) heights[j * n + i] = ground.Shape(new Vector2(i * step - isle.half, j * step - isle.half), out _, out _, out _);
        });
        rock = new SpireCliffs(isle, heights, n, step, isle.half);
    }

    public static int Numbers(SpireSize size, int seed)
    {
        var made = new SpiresDrawn(size, seed, Vector2.zero);
        var isle = made.isle;
        Console.WriteLine($"{size} {seed}: peak {isle.peak:0} m, land to {isle.reach:0} m, square {isle.half * 2f:0} m in steps of {made.step:0.0}, massif {isle.massif:0} m, landing {isle.landingBearing:0} at {isle.landing.magnitude:0} m, ridges {isle.longBearing:0} and {isle.steepBearing:0}");
        foreach (var g in isle.spires.GroupBy(s => s.stand)) Console.WriteLine($"  {g.Key}: {g.Count()}, high {string.Join(" ", g.Select(s => s.High.ToString("0")).OrderByDescending(s => float.Parse(s)))}, times as high as thick {g.Min(s => s.Ratio):0.0} to {g.Max(s => s.Ratio):0.0}");
        long kept = 0, tris = 0;
        for (int level = 0; level < CliffKey.Levels; level++)
        {
            var keys = made.rock.Chunks.At(level);
            if (level > made.rock.Chunks.KeptTo)
            {
                Console.WriteLine($"  {CliffKey.CellOf(level)} m: {keys.Count} pieces, made when near");
                continue;
            }
            var pieces = new CliffPiece[keys.Count];
            LowWork.For(0, keys.Count, k => pieces[k] = made.rock.Piece(keys[k], out _));
            long bytes = pieces.Sum(p => (long)p.Bytes), t = pieces.Sum(p => (long)p.Triangles);
            (kept, tris) = (kept + bytes, tris + t);
            Console.WriteLine($"  {CliffKey.CellOf(level)} m: {keys.Count} pieces, {t} triangles, {bytes / 1048576.0:0.0} MB, most corners {pieces.Max(p => p.rock.corners.Length)}");
        }
        Console.WriteLine($"  ground {made.n} a side, {made.n * (long)made.n * 22 / 1048576.0:0.0} MB kept; rock kept {kept / 1048576.0:0.0} MB");
        return 0;
    }

    void Vertex(Vector3 at, Vector3 way, float more, float kind) => vertices.AddRange(new[] { at.x + centre.x, at.y, at.z + centre.y, way.x, way.y, way.z, more, kind });

    float High(float x, float z) => rock.Drawn(x, z);

    void Ground(Vector3 eye)
    {
        uint first = (uint)(vertices.Count / 8);
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                int l = Mathf.Max(i - 1, 0), r = Mathf.Min(i + 1, n - 1), d = Mathf.Max(j - 1, 0), u = Mathf.Min(j + 1, n - 1);
                var way = new Vector3(-(heights[j * n + r] - heights[j * n + l]) / ((r - l) * step), 1f, -(heights[u * n + i] - heights[d * n + i]) / ((u - d) * step)).normalized;
                var p = new Vector2(i * step - isle.half, j * step - isle.half);
                float h = heights[j * n + i], wood = (p - new Vector2(eye.x, eye.z)).magnitude > 850f ? Wood(p, h) : 0f;
                Vertex(new Vector3(p.x, h + wood * (6f + 7f * Shaping.Unit(i, j, 5)), p.y), way, 0f, 0f);
            }
        for (int j = 0; j < n - 1; j++)
            for (int i = 0; i < n - 1; i++)
            {
                int k = j * n + i;
                if (Mathf.Max(Mathf.Max(heights[k], heights[k + 1]), Mathf.Max(heights[k + n], heights[k + n + 1])) < -14f) continue;
                foreach (int t in new[] { k, k + n, k + 1, k + 1, k + n, k + n + 1 }) triangles.Add(first + (uint)t);
            }
    }

    void Rock(Vector3 eye)
    {
        var shown = new List<CliffKey>();
        void Take(CliffKey key)
        {
            var under = rock.Chunks.Under(key);
            if (under.Length > 0 && key.Away(eye) < rock.Chunks.Within(under[0]))
                foreach (var u in under) Take(u);
            else shown.Add(key);
        }
        foreach (var key in rock.Chunks.At(CliffKey.Coarsest)) Take(key);
        var pieces = new CliffPiece[shown.Count];
        LowWork.For(0, shown.Count, k => pieces[k] = rock.Piece(shown[k], out _));
        foreach (var piece in pieces)
        {
            uint first = (uint)(vertices.Count / 8);
            for (int k = 0; k < piece.rock.corners.Length; k++)
            {
                var c = piece.rock.corners[k];
                Vertex(c.at, piece.rock.Way(k), RealPeak.LookKept(c.look.r / 255f, c.look.g / 255f, c.look.b / 255f, c.look.a / 255f), RealPeak.Rock);
            }
            foreach (int t in piece.rock.tris) triangles.Add(first + (uint)t);
        }
    }

    float Wood(Vector2 p, float h)
    {
        float slope = Slope(p), up = h / isle.massif, bent = 0.12f * PeakRock.Noise(p.x / 170f, 0f, p.y / 170f, 31);
        return Mathf.Clamp01((h - 3f) / 8f) * (1f - Mathf.Clamp01((slope - 1.5f) / 0.7f)) * (1f - Mathf.Clamp01((up + bent - 0.72f) / 0.2f));
    }

    float Slope(Vector2 p)
    {
        float e = Mathf.Max(step, 4f), x = High(p.x + e, p.y) - High(p.x - e, p.y), z = High(p.x, p.y + e) - High(p.x, p.y - e);
        return Mathf.Sqrt(x * x + z * z) / (2f * e);
    }

    static float Packed(Color c)
    {
        static int B(float v) => Mathf.RoundToInt(Mathf.Sqrt(Mathf.Clamp01(v)) * 255f);
        return B(c.r) * 65536 + B(c.g) * 256 + B(c.b);
    }

    bool KeptOpen(Vector2 p, List<(Vector2 at, float reach)> felled) => isle.way != null && (isle.way.Nearest(p, out float off, out _) && off < 2.4f || felled.Exists(f => (f.at - p).magnitude < f.reach));

    float Trodden(Vector2 p) => isle.way != null && isle.way.Nearest(p, out float off, out _) ? Mathf.Clamp01(1.9f - off) : 0f;

    void Trees(Vector3 eye)
    {
        var felled = isle.way != null ? SpireFinds.Felled(isle, FindsToward).ToList() : new List<(Vector2 at, float reach)>();
        const float apart = 7f, reach = 900f;
        int m = Mathf.CeilToInt(reach / apart), ei = Mathf.RoundToInt(eye.x / apart), ej = Mathf.RoundToInt(eye.z / apart);
        for (int j = ej - m; j <= ej + m; j++)
            for (int i = ei - m; i <= ei + m; i++)
            {
                float U(int k) => Shaping.Unit(i, j, 1000 + k);
                var p = new Vector2(i + 0.8f * U(0), j + 0.8f * U(1)) * apart;
                float off = (p - new Vector2(eye.x, eye.z)).magnitude, h = High(p.x, p.y);
                if (off > reach || off < 9f || Mathf.Abs(p.x) > isle.half - 20f || Mathf.Abs(p.y) > isle.half - 20f || h < 2.5f || U(2) > Wood(p, h) || rock.Changed(p.x, p.y) || KeptOpen(p, felled)) continue;
                var plant = U(3) < 0.5f ? Plant.Broadleaf : U(3) < 0.72f ? Plant.Dome : U(3) < 0.88f ? Plant.Tiers : Plant.Spreading;
                float high = plant == Plant.Broadleaf ? Mathf.Lerp(12f, 23f, U(4)) : Mathf.Lerp(7f, 13f, U(4));
                Put(Shapes.Of(plant, plant is Plant.Tiers or Plant.Spreading ? (U(6) < 0.6f ? 0 : 1) : 0, off < 45f ? 0 : off < 170f ? 1 : 2), new Vector3(p.x, h - 0.5f, p.y), high, U(7) * 6.283f, (plant == Plant.Broadleaf ? new Color(3.4f, 3.5f, 2.6f) : new Color(1.7f, 1.8f, 1.4f)) * (0.75f + 0.5f * U(5)));
            }
    }

    void Put(Solid s, Vector3 foot, float high, float turn, Color tint)
    {
        float c = Mathf.Cos(turn), z = Mathf.Sin(turn);
        uint first = (uint)(vertices.Count / 8);
        for (int k = 0; k < s.at.Length; k++)
        {
            Vector3 v = s.at[k], m = s.normal[k];
            var col = s.colour[k];
            Vertex(foot + new Vector3(v.x * c + v.z * z, v.y, v.z * c - v.x * z) * high, new Vector3(m.x * c + m.z * z, m.y, m.z * c - m.x * z), Packed(new Color(col.r * tint.r, col.g * tint.g, col.b * tint.b)), s.leaf[k] ? 1f : 2f);
        }
        foreach (int t in s.tris) triangles.Add(first + (uint)t);
    }

    static readonly Vector2 RaftOff = new(4f, 30f);

    Vector3 RaftAt()
    {
        var way = IslandShape.Compass(isle.landingBearing);
        var at = isle.landing + way * RaftOff.y + new Vector2(way.y, -way.x) * RaftOff.x;
        return new Vector3(at.x, 0.25f, at.y);
    }

    static KitRecipe Crew(Vector3 deck)
    {
        var r = new KitRecipe("plain", "two people", BuildingRole.Street, true, 1f, 1f, 5);
        r.Begin(KitPart.Post, CityLooks.Linen);
        foreach (var (at, look) in new[] { (new Vector3(-0.6f, 0f, 2.4f), CityLooks.Linen), (new Vector3(0.9f, 0f, -1.2f), CityLooks.FlameDeep) })
        {
            HomeParts.Bar(r, CityLooks.DarkWood, deck + at, deck + at + Vector3.up * 0.85f, 0.26f);
            HomeParts.Bar(r, look, deck + at + Vector3.up * 0.8f, deck + at + Vector3.up * 1.45f, 0.4f);
            HomeParts.Ball(r, CityLooks.TreeBark, deck + at + Vector3.up * 1.62f, new Vector3(0.21f, 0.26f, 0.23f));
        }
        return r;
    }

    void Finds()
    {
        float Height(Vector2 p) => High(p.x, p.y);
        var plan = isle.way != null ? SpireFinds.Of(isle, FindsToward, Height) : new SettlementPlan("the great one's raft");
        var raft = RaftAt();
        var hull = new KitRecipe("plain", TrailPieces.Wreck, BuildingRole.Street, true, 1f, 1f, 6);
        TrailPieces.Raft(hull, new Vector3(0f, raft.y, 0f), isle.landingBearing + 160f, 0f, isle.landingBearing + 60f, 5, CityLooks.FlameDeep, false);
        plan.pieces.Add((hull, new Vector3(raft.x, 0f, raft.z), 0f));
        plan.pieces.Add((Crew(Vector3.up * (raft.y + TrailPieces.RaftDeck)), new Vector3(raft.x, 0f, raft.z), 0f));
        var place = new SmallPlace("finds", plan, (px, pz) => High(px, pz), 24000);
        foreach (var g in place.town.groups)
            foreach (var skin in g.Laid(0))
            {
                float colour = Packed(KitMesh.ColourOf(KitMesh.Outdoors(skin.look)).linear);
                uint first = (uint)(vertices.Count / 8);
                for (int k = 0; k < skin.vertices.Count; k++) Vertex(skin.vertices[k], skin.normals[k], colour, 2f);
                foreach (int t in skin.triangles) triangles.Add(first + (uint)t);
            }
    }

    const float FindsToward = 40f;

    const float Span = 1.15f;
    const int Flock = 260;

    void Birds()
    {
        float dark = Packed(new Color(0.05f, 0.05f, 0.055f));
        var perch = isle.Tallest.blades[^1];
        for (int k = 0; k < Flock; k++)
        {
            float U(int c) => Shaping.Unit(k, c, 4061);
            float a = 6.283f * U(0), off = perch.thick * 0.5f + (12f + 0.25f * perch.High * U(1) * U(1)), up = perch.summit - perch.High * 0.4f * U(2), turn = a + 1.57f + 0.5f * (U(3) - 0.5f);
            var at = new Vector3(perch.heart.x + Mathf.Cos(a) * off, up, perch.heart.y + Mathf.Sin(a) * off);
            Vector3 ahead = new(Mathf.Cos(turn), 0f, Mathf.Sin(turn)), aside = new(-ahead.z, 0f, ahead.x), lift = Vector3.up * (0.22f * Span * (U(4) * 1.6f - 0.5f));
            foreach (float s in new[] { -1f, 1f })
            {
                uint first = (uint)(vertices.Count / 8);
                foreach (var p in new[] { ahead * 0.14f, ahead * -0.12f, aside * (s * Span * 0.5f) + lift }) Vertex(at + p, Vector3.up, dark, 2f);
                foreach (uint t in new uint[] { 0, 1, 2, 0, 2, 1 }) triangles.Add(first + t);
            }
        }
    }

    void Lamp()
    {
        if (SpireFinds.LampAt(isle) is not { } at) return;
        uint first = (uint)(vertices.Count / 8);
        var way = IslandShape.Compass(isle.landingBearing);
        Vector3 aside = new Vector3(way.y, 0f, -way.x) * 6f, up = Vector3.up * 6f;
        foreach (var corner in new[] { -aside - up, aside - up, aside + up, -aside + up }) Vertex(at + corner, Vector3.up, 0f, RealPeak.Lamps);
        foreach (uint t in new uint[] { 0, 1, 2, 0, 2, 3 }) triangles.Add(first + t);
    }

    (Vector3 eye, Vector3 at)? Stood(float where)
    {
        if (isle.way == null || where > -2f) return null;
        Vector3 Up(Vector2 p) => new(p.x, High(p.x, p.y) + 1.65f, p.y);
        var stone = SpireFinds.StoneAt(isle);
        var toward = IslandShape.Compass(FindsToward);
        if (where > -2.5f)
        {
            var raft = RaftAt();
            var saddle = new Vector2(isle.way.Saddle.x, isle.way.Saddle.z);
            var best = (open: -1, eye: Up(saddle));
            for (int k = 0; k < 400; k++)
            {
                var p = saddle + IslandShape.Compass(29f * k) * (0.2f * k);
                var eye = Up(p);
                int open = 0;
                for (int s = 1; s < 60; s++)
                {
                    var on = Vector3.Lerp(eye, raft + Vector3.up * 3f, s / 60f);
                    if (High(on.x, on.z) + Wood(new Vector2(on.x, on.z), High(on.x, on.z)) * (s > 3 ? 14f : 0f) < on.y && isle.Rock(on) < 0f) open++;
                }
                if (open > best.open && isle.Rock(eye) < -1f) best = (open, eye);
            }
            Console.WriteLine($"looking down on the raft from {best.eye}, {best.open} of 59 open");
            return (best.eye, raft);
        }
        if (where > -3.5f) return (Up(stone - toward * 4.2f), Up(stone + toward * 30f) + Vector3.down * 4f);
        var end = new Vector2(isle.way.Top.x, isle.way.Top.z);
        if (isle.rope == null) return (Up(end), new Vector3(isle.Tallest.blades[0].heart.x, isle.Tallest.top * 0.5f, isle.Tallest.blades[0].heart.y));
        var beside = new Vector2(isle.rope.Flat.y, -isle.rope.Flat.x).normalized;
        return (Up(end - isle.rope.Flat.normalized * 2f + beside * 9f), isle.rope.At(0.62f));
    }

    public static int Write(string folder, SpireSize size, int seed, float x, float z, Vector3 eye, bool night = false)
    {
        var made = new SpiresDrawn(size, seed, new Vector2(x, z));
        var stands = made.Stood(eye.y);
        if (stands is { } from) eye = from.eye;
        else if (eye.y < 0f)
        {
            var way = IslandShape.Compass(made.isle.landingBearing);
            var stood = eye.x > 0f ? way * (eye.x * 1000f) : made.isle.landing;
            eye = new Vector3(stood.x, eye.x > 0f ? 2.5f : Mathf.Max(made.High(stood.x, stood.y), 0.3f) + 1.65f, stood.y);
        }
        made.Ground(eye);
        made.Rock(eye);
        if (new Vector2(eye.x, eye.z).magnitude < made.isle.half + 900f) made.Trees(eye);
        made.Finds();
        made.Birds();
        if (night) made.Lamp();
        Directory.CreateDirectory(folder);
        PeakDrawn.Raw(Path.Combine(folder, "land-vertices.bin"), made.vertices.ToArray());
        File.WriteAllBytes(Path.Combine(folder, "land-triangles.bin"), MemoryMarshal.AsBytes<uint>(made.triangles.ToArray()).ToArray());
        made.Pictures(folder);
        var beds = new float[Bed * Bed];
        float cell = made.side / Bed;
        Parallel.For(0, Bed, j =>
        {
            for (int i = 0; i < Bed; i++) beds[j * Bed + i] = made.High((i + 0.5f) * cell - made.isle.half, (j + 0.5f) * cell - made.isle.half);
        });
        var (cells, ways) = ShoreField.Make(beds, Bed, cell, true);
        PeakDrawn.Raw(Path.Combine(folder, "bed.f32"), PeakDrawn.Laid(cells));
        PeakDrawn.Raw(Path.Combine(folder, "ways.f32"), PeakDrawn.Laid(ways));
        var look = CliffLook.Peak;
        var looks = stands is { } to ? to.at - eye : -eye;
        string N(float v) => v.ToString("R", CultureInfo.InvariantCulture);
        string V(Vector4 v) => $"[{N(v.x)}, {N(v.y)}, {N(v.z)}, {N(v.w)}]";
        File.WriteAllText(Path.Combine(folder, "land.json"), $"{{ \"triangles\": {made.triangles.Count}, \"cells\": {Cells}, \"mips\": 5, \"bed\": {Bed}, \"top\": {N(made.isle.peak + 50f)}, \"corner\": [{N(x - made.isle.half)}, {N(z - made.isle.half)}], \"side\": {N(made.side)}, \"x\": {N(x + eye.x)}, \"z\": {N(z + eye.z)}, \"eye\": {N(eye.y)}, \"yaw\": {N(Mathf.Repeat(Mathf.Atan2(looks.x, looks.z) * Mathf.Rad2Deg, 360f))},{(stands != null ? $" \"pitch\": {N(Mathf.Atan2(looks.y, new Vector2(looks.x, looks.z).magnitude) * Mathf.Rad2Deg)}," : "")} \"stone\": [0.31, 0.25, 0.17, 0.1], \"stoneDark\": [0.12, 0.105, 0.085, 1], \"fire\": [0, 0, 0, 0], \"rock\": {{ \"_LandRockOld\": {V(look.old)}, \"_LandRockDark\": {V(look.dark)}, \"_LandRockFresh\": {V(look.fresh)}, \"_LandRockSoft\": {V(look.soft)}, \"_LandRockTurf\": {V(look.turf)} }} }}\n");
        return 0;
    }

    public static int Outline(string file, SpireSize size, int seed, float turned)
    {
        var made = new SpiresDrawn(size, seed, Vector2.zero);
        made.Ground(new Vector3(1e5f, 0f, 1e5f));
        made.Rock(new Vector3(1e5f, 0f, 1e5f));
        const int wide = 900, high = 460;
        float scale = Mathf.Min(wide / made.side, (high - 30f) / (made.isle.peak * 1.05f));
        var from = IslandShape.Compass(made.isle.landingBearing + turned);
        var right = new Vector2(-from.y, from.x);
        var deep = new float[wide * high];
        var lit = new byte[wide * high];
        Array.Fill(deep, float.MinValue);
        Array.Fill(lit, (byte)235);
        var sun = new Vector3(right.x * 0.7f + from.x * 0.4f, 0.55f, right.y * 0.7f + from.y * 0.4f).normalized;
        var v = made.vertices;
        for (int t = 0; t < made.triangles.Count; t += 3)
        {
            var p = new Vector3[3];
            float light = 0f, rocky = 0f;
            for (int c = 0; c < 3; c++)
            {
                int o = (int)made.triangles[t + c] * 8;
                var at = new Vector2(v[o], v[o + 2]);
                p[c] = new Vector3(wide * 0.5f + Vector2.Dot(at, right) * scale, high - 24f - v[o + 1] * scale, Vector2.Dot(at, from));
                light += Mathf.Clamp01(v[o + 3] * sun.x + v[o + 4] * sun.y + v[o + 5] * sun.z) / 3f;
                rocky = v[o + 7];
            }
            var tone = (byte)Mathf.RoundToInt((rocky > 1f ? 60f : 40f) + (rocky > 1f ? 130f : 75f) * light);
            float area = (p[1].x - p[0].x) * (p[2].y - p[0].y) - (p[1].y - p[0].y) * (p[2].x - p[0].x);
            if (Mathf.Abs(area) < 1e-6f) continue;
            int x0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(p[0].x, Mathf.Min(p[1].x, p[2].x)))), x1 = Mathf.Min(wide - 1, Mathf.CeilToInt(Mathf.Max(p[0].x, Mathf.Max(p[1].x, p[2].x)))), y0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(p[0].y, Mathf.Min(p[1].y, p[2].y)))), y1 = Mathf.Min(high - 24, Mathf.CeilToInt(Mathf.Max(p[0].y, Mathf.Max(p[1].y, p[2].y))));
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    float a = ((p[1].x - x) * (p[2].y - y) - (p[1].y - y) * (p[2].x - x)) / area, b = ((p[2].x - x) * (p[0].y - y) - (p[2].y - y) * (p[0].x - x)) / area, c = 1f - a - b;
                    if (a < 0f || b < 0f || c < 0f) continue;
                    float z = a * p[0].z + b * p[1].z + c * p[2].z;
                    if (z <= deep[y * wide + x]) continue;
                    deep[y * wide + x] = z;
                    lit[y * wide + x] = tone;
                }
        }
        using var f = File.Create(file);
        f.Write(System.Text.Encoding.ASCII.GetBytes($"P5 {wide} {high} 255\n"));
        f.Write(lit);
        return 0;
    }

    public static MountainCloud InClouds(SpireSize size, int seed, Vector2 at)
    {
        var isle = new SpireIsle(seed, size);
        return MountainCloud.Of(at, isle.reach, isle.Highest);
    }

    void Pictures(string folder)
    {
        var soft = new float[Cells * Cells * 4];
        var cover = new float[Cells * Cells * 4];
        float cell = side / Cells;
        Parallel.For(0, Cells, j =>
        {
            for (int i = 0; i < Cells; i++)
            {
                var p = new Vector2((i + 0.5f) * cell - isle.half, (j + 0.5f) * cell - isle.half);
                float h = High(p.x, p.y), wood = Wood(p, h), slope = Slope(p);
                var c = Color.Lerp(new Color(0.15f, 0.145f, 0.06f), new Color(0.06f, 0.1f, 0.03f), wood) * (1f + 0.3f * PeakRock.Noise(p.x / 60f, 0f, p.y / 60f, 33));
                c = Color.Lerp(c, new Color(0.23f, 0.17f, 0.1f), 0.85f * Trodden(p));
                if (h < 2.2f) c = new Color(0.3f, 0.25f, 0.17f);
                int k = (j * Cells + i) * 4;
                (soft[k], soft[k + 1], soft[k + 2], soft[k + 3]) = (c.r, c.g, c.b, Mathf.Lerp(0.95f, 0.55f, wood));
                (cover[k], cover[k + 1], cover[k + 2], cover[k + 3]) = (Mathf.Clamp01((slope - 0.95f) / 0.8f) * (1f - 0.7f * wood), h < 2.2f ? 1f : 0f, 1f - wood, 0f);
            }
        });
        PeakDrawn.Halved(Path.Combine(folder, "soft.f32"), soft);
        PeakDrawn.Halved(Path.Combine(folder, "cover.f32"), cover);
    }
}
