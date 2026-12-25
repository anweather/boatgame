// A hand-shaped island as the sea bench draws it for one eye (#1625, tools/sea-bench --land): the ground fine near the eye and coarser out, the stone vault, what grows and lies on it, the falls, streams and pools, the ship at her anchor and people for size, all one mesh (place, normal, colour packed in one number, what it is), with the ground's colours and covers as two pictures and the sea's bed and shore way by the game's own ShoreField. Stand-ins, said in the study: the ground's and the water's shading.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public sealed class LandDrawn
{
    public const float Ground = 0f, Leaf = 1f, Plain = 2f, Falling = 3f, Blown = 3.5f, Water = 4f, Bare = 5f, Mist = 6f, Smoke = 7f, Flame = 8f, Rock = 9f;
    public static readonly Vector2 Centre = new(30000f, 9000f);
    const int BedCells = 600;

    readonly SongIsland land;
    readonly Vector3 eye;
    readonly Vector2 flat, toward;
    readonly bool peopled, ship;
    readonly DoorHome lived;
    readonly DoorRock rock;
    readonly int rockLevel = -1;
    readonly float high;
    Vector3 fire;
    readonly List<float> vertices = new();
    readonly List<uint> triangles = new();

    readonly float yaw, pitch;

    public LandDrawn(SongIsland land, Vector3 stood, Vector3 seen, string with)
    {
        this.land = land;
        flat = new Vector2(stood.x, stood.z);
        var at = new Vector2(seen.x, seen.z);
        high = with.Contains("afloat") ? 0f : Mathf.Max(0f, land.Surface(flat));
        eye = new Vector3(stood.x, stood.y + high, stood.z);
        toward = (at - flat).normalized;
        yaw = Mathf.Atan2(toward.x, toward.y) * Mathf.Rad2Deg;
        pitch = Mathf.Atan2(seen.y - eye.y, (at - flat).magnitude) * Mathf.Rad2Deg;
        peopled = with.Contains("people");
        ship = with.Contains("ship");
        Shapes.AsGame = with.Contains("asgame");
        lived = DoorHome.Of(land, with);
        foreach (var word in with.Split(' '))
            if (word.StartsWith("rock:"))
            {
                var n = word.Substring(5).Split(',');
                rock = DoorRock.Read(n[0]);
                if (n.Length > 1) rockLevel = int.Parse(n[1], CultureInfo.InvariantCulture);
            }
        Grounds();
        if (rock == null) Vault();
        else Rocks();
        if (rock != null && !with.Contains("still")) Moving(with);
        Waters();
        Grows();
        if (with.Contains("asgame birds")) ColonyBirds();
        if (ship) Ship(with);
        if (lived != null) Lived();
        if (peopled)
            foreach (var p in with.Split(' '))
                if (p.StartsWith("people:"))
                {
                    var xz = p.Substring(7).Split(',');
                    Person(new Vector2(float.Parse(xz[0], CultureInfo.InvariantCulture), float.Parse(xz[1], CultureInfo.InvariantCulture)));
                }
    }

    int Vertex(Vector3 p, Vector3 n, float a, float kind)
    {
        int at = vertices.Count / 8;
        vertices.Add(p.x + Centre.x);
        vertices.Add(p.y);
        vertices.Add(p.z + Centre.y);
        vertices.Add(n.x);
        vertices.Add(n.y);
        vertices.Add(n.z);
        vertices.Add(a);
        vertices.Add(kind);
        return at;
    }

    void Face(int a, int b, int c)
    {
        triangles.Add((uint)a);
        triangles.Add((uint)b);
        triangles.Add((uint)c);
    }

    static float Packed(Color c)
    {
        int B(float v) => Mathf.RoundToInt(Mathf.Sqrt(Mathf.Clamp01(v)) * 255f);
        return B(c.r) * 65536 + B(c.g) * 256 + B(c.b);
    }

    public static float Smooth(SongIsland land, Vector2 p)
    {
        int n = SongIsland.Cells;
        float fx = (p.x + SongIsland.HalfSide) / SongIsland.Cell - 0.5f, fy = (p.y + SongIsland.HalfSide) / SongIsland.Cell - 0.5f;
        int i = Mathf.FloorToInt(fx), j = Mathf.FloorToInt(fy);
        if (i < 1 || j < 1 || i > n - 3 || j > n - 3) return land.Height(p);
        float u = fx - i, v = fy - j;
        static float Four(float a, float b, float c, float d, float t) => b + 0.5f * t * (c - a + t * (2f * a - 5f * b + 4f * c - d + t * (3f * (b - c) + d - a)));
        float Row(int r)
        {
            int k = (j + r) * n + i;
            return Four(land.heights[k - 1], land.heights[k], land.heights[k + 1], land.heights[k + 2], u);
        }
        int here = j * n + i;
        float a = land.heights[here], b = land.heights[here + 1], c = land.heights[here + n], d = land.heights[here + n + 1];
        float low = Mathf.Min(Mathf.Min(a, b), Mathf.Min(c, d)), high = Mathf.Max(Mathf.Max(a, b), Mathf.Max(c, d)), over = 0.12f * (high - low) * Mathf.Clamp01(2f - 0.25f * (high - low));
        return Mathf.Clamp(Four(Row(-1), Row(0), Row(1), Row(2), v), low - over, high + over);
    }

    bool Rocky(Vector2 p) => rock != null && rock.Ground(p, out _, out bool rocky) && rocky;

    void Rocks()
    {
        var clock = 0;
        void Put(DoorRockSkin skin, int fineness = DoorRock.Levels)
        {
            var shell = DoorRock.Shell(skin, fineness);
            int first = vertices.Count / 8;
            for (int k = 0; k < shell.vertices.Length; k++) Vertex(shell.vertices[k], shell.normals[k], shell.marks[k] + 0.9f * shell.open[k] / 255f, Rock);
            foreach (int t in shell.triangles) triangles.Add((uint)(first + t));
            foreach (int t in shell.curtain) triangles.Add((uint)(first + t));
            clock += skin.Faces;
        }
        if (rockLevel == DoorRock.Levels || rockLevel < 0 && rock.FarOnly(eye)) Put(rock.far);
        else
            foreach (var c in rock.cubes)
            {
                int level = rockLevel >= 0 ? rockLevel : DoorRock.LevelAt(c, eye);
                if (c.levels[level].Faces > 0) Put(c.levels[level], level);
            }
        Console.WriteLine($"rock: {clock} faces");
        foreach (var s in rock.stones)
        {
            if (!DoorRock.Shows(s, eye)) continue;
            var corners = rock.shapes[s.shape];
            var faces = rock.shapeFaces[s.shape];
            float look = (s.fresh ? 3 : 0) + 4 * (int)(7.9f * Shaping.Unit(Mathf.RoundToInt(s.at.x * 9f), Mathf.RoundToInt(s.at.z * 9f), 1211)) + 0.72f;
            for (int t = 0; t < faces.Length; t += 3)
            {
                Vector3 a = s.at + s.turn * corners[faces[t]] * s.size, b = s.at + s.turn * corners[faces[t + 1]] * s.size, c = s.at + s.turn * corners[faces[t + 2]] * s.size, n = Vector3.Cross(b - a, c - a).normalized;
                Face(Vertex(a, n, look, Rock), Vertex(b, n, look, Rock), Vertex(c, n, look, Rock));
            }
        }
    }

    void Moving(string with)
    {
        const float Clock = 1234f;
        var wind = new Vector3(3.2f, 0f, 2.1f);
        foreach (var word in with.Split(' '))
            if (word.StartsWith("wind:")) wind = Array.ConvertAll(word.Substring(5).Split(','), s => float.Parse(s, CultureInfo.InvariantCulture)) is var n ? new Vector3(n[0], 0f, n[1]) : wind;
        var wings = new Vector3[CliffBirds.Each];
        var white = Packed(new Color(0.8f, 0.8f, 0.77f));
        if ((eye - Vector3.zero).magnitude < CliffBirds.ShownWithin && !with.Contains("nobirds"))
            foreach (var b in CliffBirds.Of(rock))
            {
                CliffBirds.Wings(b, Clock, eye, wings);
                int first = vertices.Count / 8;
                foreach (var w in wings) Vertex(w, (eye - w).normalized, white, Plain);
                for (int t = 0; t < CliffBirds.Faces.Length; t += 3) Face(first + CliffBirds.Faces[t], first + CliffBirds.Faces[t + 1], first + CliffBirds.Faces[t + 2]);
            }
        foreach (var t in BlownFalls.Threads)
        {
            var outward = new Vector3(t.outward.x, 0f, t.outward.y);
            int before = -1;
            foreach (var r in BlownFalls.Fallen(rock, t))
            {
                var at = r.at + BlownFalls.Carried(wind, outward, r.age);
                float left = BlownFalls.Left(wind.magnitude, r.age), wide = BlownFalls.Narrow + BlownFalls.Widens * r.age;
                var across = Vector3.Cross(Vector3.up, eye - at).normalized * wide;
                int first = Vertex(at - across, new Vector3(-1f, r.age * 0.1f, left), r.along, Blown);
                Vertex(at, new Vector3(0f, r.age * 0.1f, left), r.along, Blown);
                Vertex(at + across, new Vector3(1f, r.age * 0.1f, left), r.along, Blown);
                if (before >= 0)
                    for (int k = 0; k < 2; k++)
                    {
                        Face(before + k, first + k, before + k + 1);
                        Face(before + k + 1, first + k, first + k + 1);
                    }
                before = left > 0.02f ? first : -1;
                if (r.strikes && left > 0.1f)
                    for (int k = 0; k < (r.age > 2f ? 7 : 3); k++) Puff(at + new Vector3(Shaping.Unit(k, first, 1741) - 0.5f, 0.6f * Shaping.Unit(k, first, 1742), Shaping.Unit(k, first, 1743) - 0.5f) * (1.5f + 1.4f * r.age), 0.8f + 0.7f * r.age, Mist, 0.6f * left);
                else if (r.age > 1.6f && (first / 3 & 1) == 0) Puff(at + wind * (1.6f * Shaping.Unit(first, 3, 1744)), 1.4f + 1.3f * r.age, Mist, 0.42f * Mathf.Clamp01(wind.magnitude * r.age / BlownFalls.HoldsFor));
            }
        }
    }

    float Drawn(Vector2 p, float step)
    {
        float h = Smooth(land, p);
        if (rock != null && rock.Ground(p, out float changed, out _)) return changed;
        if (lived != null && lived.Laid(p, out float floor)) return floor;
        if (step > 2.5f) return h;
        float slope = land.Slope(p), stony = Shaping.Between(0.7f, 1.5f, slope);
        h += stony * 1.1f * Shaping.Rough(p, 5f, 2, 501);
        if (step < 1f && h > 0.4f) h += (1f - stony) * (0.05f * Shaping.Rough(p, 1.7f, 2, 503) + 0.03f * Shaping.Rough(p, 6f, 1, 504));
        return h;
    }

    void Grounds()
    {
        foreach (var (from, to, step, under) in new[] { (0f, 16f, 0.25f, 0f), (15.5f, 60f, 0.75f, 0.02f), (59f, 420f, 2f, 0.06f), (416f, 2600f, 4f, 0.25f), (2590f, 20000f, 8f, 1f) })
        {
            float most = SongIsland.HalfSide - 12f;
            int i0 = Mathf.CeilToInt(Mathf.Max(-most, flat.x - to) / step), i1 = Mathf.FloorToInt(Mathf.Min(most, flat.x + to) / step), j0 = Mathf.CeilToInt(Mathf.Max(-most, flat.y - to) / step), j1 = Mathf.FloorToInt(Mathf.Min(most, flat.y + to) / step);
            if (i1 <= i0 || j1 <= j0) continue;
            int wide = i1 - i0 + 1, deep = j1 - j0 + 1;
            var h = new float[wide * deep];
            Parallel.For(0, deep, j =>
            {
                for (int i = 0; i < wide; i++) h[j * wide + i] = Drawn(new Vector2((i0 + i) * step, (j0 + j) * step), step) - under;
            });
            var tucked = rock == null ? null : DoorCliffs.Tuck((x, z) => Rocky(new Vector2(x, z)), h, wide, deep, i0 * step, j0 * step, step);
            var index = new int[wide * deep];
            Array.Fill(index, -1);
            int At(int i, int j)
            {
                int k = j * wide + i;
                if (index[k] >= 0) return index[k];
                int l = Mathf.Max(i - 1, 0), r = Mathf.Min(i + 1, wide - 1), d = Mathf.Max(j - 1, 0), u = Mathf.Min(j + 1, deep - 1);
                var n = new Vector3(-(h[j * wide + r] - h[j * wide + l]) / ((r - l) * step), 1f, -(h[u * wide + i] - h[d * wide + i]) / ((u - d) * step)).normalized;
                return index[k] = Vertex(new Vector3((i0 + i) * step, h[k], (j0 + j) * step), n, 0f, Ground);
            }
            for (int j = 0; j < deep - 1; j++)
                for (int i = 0; i < wide - 1; i++)
                {
                    int k = j * wide + i;
                    if (Mathf.Max(Mathf.Max(h[k], h[k + 1]), Mathf.Max(h[k + wide], h[k + wide + 1])) < -18f) continue;
                    var middle = new Vector2((i0 + i + 0.5f) * step, (j0 + j + 0.5f) * step);
                    float off = (middle - flat).magnitude;
                    if (off < from || off > to) continue;
                    if (rock != null && Rocky(new Vector2(i0 + i, j0 + j) * step) && Rocky(new Vector2(i0 + i + 1, j0 + j) * step) && Rocky(new Vector2(i0 + i, j0 + j + 1) * step) && Rocky(new Vector2(i0 + i + 1, j0 + j + 1) * step)) continue;
                    if (rock != null && DoorCliffs.Flap(tucked, h, wide, k, step)) continue;
                    int a = At(i, j), b = At(i + 1, j), c = At(i, j + 1), d2 = At(i + 1, j + 1);
                    if (Mathf.Abs(h[k] - h[k + wide + 1]) < Mathf.Abs(h[k + 1] - h[k + wide]))
                    {
                        Face(a, d2, b);
                        Face(a, c, d2);
                    }
                    else
                    {
                        Face(a, c, b);
                        Face(b, c, d2);
                    }
                }
        }
    }

    void Vault()
    {
        land.Vault(out var under, out var over);
        if (under == null) return;
        Sheet(under, Bare, false);
        Sheet(over, Bare, true);
    }

    void Sheet(Vector3[,] at, float kind, bool upward)
    {
        int m = at.GetLength(0), n = at.GetLength(1);
        var index = new int[m, n];
        for (int j = 0; j < m; j++)
            for (int i = 0; i < n; i++)
            {
                Vector3 across = at[Mathf.Min(j + 1, m - 1), i] - at[Mathf.Max(j - 1, 0), i], along = at[j, Mathf.Min(i + 1, n - 1)] - at[j, Mathf.Max(i - 1, 0)];
                var normal = Vector3.Cross(across, along).normalized;
                if (normal.y > 0f != upward) normal = -normal;
                index[j, i] = Vertex(at[j, i], normal, 0f, upward && normal.y > 0.6f ? Ground : kind);
            }
        for (int j = 0; j < m - 1; j++)
            for (int i = 0; i < n - 1; i++)
            {
                Face(index[j, i], index[j + 1, i], index[j, i + 1]);
                Face(index[j, i + 1], index[j + 1, i], index[j + 1, i + 1]);
            }
    }

    void Waters()
    {
        foreach (var s in land.streams)
        {
            if (rock != null) break;
            int before = -1;
            for (int k = 0; k < s.line.Count; k++)
            {
                var way = (s.line[Mathf.Min(k + 1, s.line.Count - 1)] - s.line[Mathf.Max(k - 1, 0)]).normalized;
                var side = new Vector2(-way.y, way.x) * (s.wide * 0.5f + 0.5f);
                int next = Mathf.Min(k + 1, s.level.Count - 1);
                float steep = Mathf.Clamp01((s.level[k] - s.level[next]) / Mathf.Max((s.line[next] - s.line[k]).magnitude, 0.5f) * 3f);
                float up = Mathf.Max(s.level[k] - 0.12f, -0.4f);
                int a = Vertex(new Vector3(s.line[k].x - side.x, up, s.line[k].y - side.y), Vector3.up, steep, Water), b = Vertex(new Vector3(s.line[k].x + side.x, up, s.line[k].y + side.y), Vector3.up, steep, Water);
                if (before >= 0)
                {
                    Face(before, a, before + 1);
                    Face(before + 1, a, b);
                }
                before = a;
            }
        }
        if (rock != null)
        {
            WaterFollowed();
            return;
        }
        foreach (var l in land.pools)
        {
            int middle = Vertex(new Vector3(l.at.x, l.level, l.at.y), Vector3.up, 0f, Water), first = -1, last = -1;
            for (int k = 0; k <= 32; k++)
            {
                float a = k * Mathf.PI / 16f;
                int at = Vertex(new Vector3(l.at.x + Mathf.Cos(a) * l.radius * 1.15f, l.level, l.at.y + Mathf.Sin(a) * l.radius * 1.15f), Vector3.up, 0f, Water);
                if (first < 0) first = at;
                else Face(middle, at, last);
                last = at;
            }
        }
        foreach (var f in land.falls) Fell(f);
    }

    FallingWater falling;

    void WaterFollowed()
    {
        const float Step = 4f;
        int n = Mathf.RoundToInt(2f * EveningDoorPlace.Half / Step) + 1;
        var heights = new float[n * n];
        Parallel.For(0, heights.Length, k => heights[k] = Drawn(new Vector2(k % n * Step - EveningDoorPlace.Half, k / n * Step - EveningDoorPlace.Half), Step));
        var cliffs = new DoorCliffs(rock, heights, n, Step, EveningDoorPlace.Half);
        falling = FallingWater.Of(DoorFallWater.Place(), (x, z, from) => cliffs.TopAt(x, z, from));
        Console.WriteLine($"falling: {falling.strands.Count} strands, {falling.struck.Count} times struck, lands at {falling.lands}, {falling.seconds:0.00} s in the air, {falling.highest:0.0} s from the lip; triangles {falling.falling.tris.Count / 3} strands, {falling.mist.tris.Count / 3} mist, {falling.pool.tris.Count / 3} water");
    }

    static void Piece(string folder, string name, FallPiece piece)
    {
        var all = new float[piece.corners.Count * 14];
        for (int k = 0; k < piece.corners.Count; k++)
        {
            var c = piece.corners[k];
            new[] { c.at.x + Centre.x, c.at.y, c.at.z + Centre.y, c.run.x, c.run.y, c.run.z, c.along.x, c.along.y, c.along.z, c.along.w, c.own.x, c.own.y, c.own.z, c.own.w }.CopyTo(all, k * 14);
        }
        Raw(Path.Combine(folder, $"falls-{name}-vertices.bin"), all);
        var bytes = new byte[piece.tris.Count * 4];
        Buffer.BlockCopy(piece.tris.ToArray(), 0, bytes, 0, bytes.Length);
        File.WriteAllBytes(Path.Combine(folder, $"falls-{name}-triangles.bin"), bytes);
    }

    void ColonyBirds()
    {
        int count = TrueSize.On ? 420 : 84;
        for (int k = 0; k < count; k++)
        {
            float U(int n) => Shaping.Unit(k, n, 1745);
            float round = 14f + 34f * U(1), a = U(2) * Mathf.PI * 2f, span = BirdKind.Booby.span;
            var middle = new Vector3(-392f - 20f * U(3), 26f + 175f * U(4) * U(5), -290f + 580f * U(6));
            var at = middle + new Vector3(Mathf.Cos(a) * round, 5f * Mathf.Sin(a * 2f), Mathf.Sin(a) * round);
            float larger = TrueSize.On ? 1f : 1.7f * (1f + Mathf.Clamp((at - eye).magnitude - 150f, 0f, 1400f) / 600f);
            var ahead = new Vector3(-Mathf.Sin(a), 0f, Mathf.Cos(a));
            var side = new Vector3(ahead.z, 0f, -ahead.x);
            float lift = 0.5f * (U(7) - 0.3f), s = span * larger, tone = Packed(new Color(0.75f, 0.75f, 0.73f));
            int nose = Vertex(at + ahead * (0.25f * s), Vector3.up, tone, Plain), tail = Vertex(at - ahead * (0.25f * s), Vector3.up, tone, Plain);
            int left = Vertex(at - side * (0.5f * s) + Vector3.up * (lift * s) - ahead * (0.08f * s), Vector3.up, tone, Plain), right = Vertex(at + side * (0.5f * s) + Vector3.up * (lift * s) - ahead * (0.08f * s), Vector3.up, tone, Plain);
            int front = Vertex(at + ahead * (0.06f * s), Vector3.up, tone, Plain), back = Vertex(at - ahead * (0.07f * s), Vector3.up, tone, Plain), under = Vertex(at - Vector3.up * (0.07f * s), Vector3.up, tone, Plain);
            foreach (var (p, q, r) in new[] { (left, front, back), (right, front, back), (nose, under, tail) })
            {
                Face(p, q, r);
                Face(p, r, q);
            }
        }
    }

    void Fell(Fall f)
    {
        var way = f.foot - f.lip;
        float reach = way.magnitude, drop = f.top - f.bottom;
        way = way.normalized;
        var side = new Vector2(-way.y, way.x);
        for (int sheet = 0; sheet < 4; sheet++)
        {
            int before = -1;
            const int Cuts = 48, Across = 6;
            for (int k = 0; k <= Cuts; k++)
            {
                float t = k / (float)Cuts, down = t * t * 0.25f + t * 0.75f;
                float wide = f.wide * (0.8f + 0.8f * t) * (1f - 0.14f * sheet);
                float outward = -2f + (reach * 0.55f + 2f) * Mathf.Sqrt(down) + sheet * (0.35f + 1.4f * t);
                int first = vertices.Count / 8;
                for (int i = 0; i <= Across; i++)
                {
                    float u = i / (float)Across - 0.5f;
                    var p = f.lip + way * outward + side * (u * wide + 0.5f * Shaping.Noise(t * 5f, sheet * 3.3f, 601));
                    Vertex(new Vector3(p.x, Mathf.Lerp(f.top + 0.15f, f.bottom, down), p.y), new Vector3(way.x, 0.3f, way.y).normalized, sheet + 0.98f * Mathf.Abs(2f * u), Falling);
                }
                if (before >= 0)
                    for (int i = 0; i < Across; i++)
                    {
                        Face(before + i, first + i, before + i + 1);
                        Face(before + i + 1, first + i, first + i + 1);
                    }
                before = first;
            }
        }
        var foot = f.lip + way * reach * 0.6f;
        for (int k = 0; k < 9; k++)
        {
            float a = k * 2.4f, r = drop * (0.03f + 0.012f * k);
            var at = new Vector3(foot.x + Mathf.Cos(a) * r * 0.7f + way.x * r, f.bottom + drop * (0.03f + 0.03f * (k % 4)), foot.y + Mathf.Sin(a) * r * 0.7f + way.y * r);
            Puff(at, drop * (0.07f + 0.012f * (k % 5)));
        }
    }

    void Puff(Vector3 at, float size, float kind = Mist, float thick = 1f)
    {
        var to = (at - eye).normalized;
        var right = Vector3.Cross(Vector3.up, to).normalized;
        var up = Vector3.Cross(to, right);
        int first = vertices.Count / 8;
        Vertex(at, new Vector3(0f, 1f, 0f), thick, kind);
        for (int k = 0; k <= 16; k++)
        {
            float a = k * Mathf.PI / 8f;
            Vertex(at + (right * Mathf.Cos(a) + up * Mathf.Sin(a)) * size, new Vector3(0f, 1f, 0f), 0f, kind);
            if (k > 0) Face(first, first + k, first + k + 1);
        }
    }

    void Put(Solid s, Vector3 foot, float high, float turn, float tone, Color tint, Matrix4x4? placed = null)
    {
        float c = Mathf.Cos(turn) * high, n = Mathf.Sin(turn) * high, cu = Mathf.Cos(turn), su = Mathf.Sin(turn);
        int first = vertices.Count / 8;
        for (int k = 0; k < s.at.Length; k++)
        {
            var v = s.at[k];
            var m = s.normal[k];
            var col = s.colour[k];
            Vertex(placed is { } by ? by.MultiplyPoint3x4(v) : foot + new Vector3(v.x * c + v.z * n, v.y * high, v.z * c - v.x * n), new Vector3(m.x * cu + m.z * su, m.y, m.z * cu - m.x * su), Packed(new Color(col.r * tint.r * tone, col.g * tint.g * tone, col.b * tint.b * tone)), s.leaf[k] ? Leaf : Plain);
        }
        foreach (int t in s.tris) triangles.Add((uint)(first + t));
    }

    bool Shown(Vector2 p, float round)
    {
        var to = p - flat;
        float off = to.magnitude;
        return off < 160f + round || Vector2.Dot(to, toward) > off * 0.55f;
    }

    void Grows()
    {
        foreach (var g in land.Key == "door" ? DoorHome.Grows(land, lived) : Woods.Of(land))
        {
            var p = new Vector2(g.foot.x, g.foot.z);
            if (!Shown(p, 20f) || Rocky(p) || rock != null && !DoorFall.Grows(p)) continue;
            float off = (g.foot - eye).magnitude, far = off / Mathf.Max(g.high, 3f);
            if (off < 2.2f + 0.12f * g.high || off > g.shownTo) continue;
            Put(Shapes.Of(g.plant, g.shape, far < (g.plant == Plant.Palm ? 7f : 10f) ? 0 : far < 45f ? 1 : 2), g.foot, g.high, g.turn, g.tone, g.plant == Plant.Stone ? land.Stone : Leafed(g.plant), g.placed);
        }
        if (rock != null)
            foreach (var g in LedgePlants.On(rock))
            {
                float off = (g.at - eye).magnitude;
                if (!Shown(new Vector2(g.at.x, g.at.z), 20f)) continue;
                Put(Shapes.Of(Plant.Bush, 0, off < 60f ? 0 : off < 300f ? 1 : 2), g.at, g.size.y, g.turn, g.kind == InlandPlants.Kind.Fern ? 1.1f : 0.8f, Leafed(Plant.Bush));
            }
        if (eye.y > 60f + land.Height(flat) || (flat.magnitude > SongIsland.HalfSide)) return;
        foreach (var g in Woods.Under(land, flat, toward))
            if (!Rocky(new Vector2(g.foot.x, g.foot.z)) && (rock == null || DoorFall.Grows(new Vector2(g.foot.x, g.foot.z))) && (lived == null || lived.Wild(new Vector2(g.foot.x, g.foot.z)))) Put(Shapes.Of(g.plant, g.shape, (g.foot - eye).magnitude < 34f ? 0 : 1), g.foot, g.high, g.turn, g.tone, Leafed(g.plant));
        Blades();
    }

    Color Bed => rock == null ? land.Stone : CliffLook.Door.old;

    static Color Leafed(Plant plant) => plant switch
    {
        Plant.Broadleaf => new Color(2.6f, 2.5f, 2.1f),
        Plant.Bush => new Color(0.62f, 0.68f, 0.7f),
        Plant.Tuft => new Color(0.8f, 0.9f, 0.7f),
        _ => new Color(1f, 1f, 1f),
    };

    void Blades()
    {
        const float Reach = 38f;
        int n = Mathf.CeilToInt(Reach / 0.17f);
        for (int j = -n; j <= n; j++)
            for (int i = -n; i <= n; i++)
            {
                var p = new Vector2(Mathf.Round(flat.x / 0.17f) + i + Shaping.Unit(i + (int)flat.x * 6, j, 701), Mathf.Round(flat.y / 0.17f) + j + Shaping.Unit(i, j + (int)flat.y * 6, 702)) * 0.17f;
                float off = (p - flat).magnitude;
                if (off < 0.8f || off > Reach || Shaping.Unit(i, j, 703) < off / Reach * 1.05f - 0.05f || !Shown(p, -150f)) continue;
                if (Rocky(p)) continue;
                bool vault = land.Vaulted(p, out _, out float over);
                float h = vault ? over : Drawn(p, 0.25f);
                if (h < 2.2f || land.WaterOff(p) < 0.4f || lived != null && lived.scene.Trodden(p) > 0.35f + 0.5f * Shaping.Unit(i, j, 711)) continue;
                var look = vault ? Looks.Turf : Looks.At(land, p);
                if (Shaping.Unit(i, j, 704) > look.grass * (1f - look.stone)) continue;
                float turn = Shaping.Unit(i, j, 705) * 6.283f, high = (0.12f + 0.22f * Shaping.Unit(i, j, 706)) * (0.6f + 0.8f * Shaping.Between(-0.3f, 0.4f, Shaping.Rough(p, 9f, 2, 707))) * (1f + off * 0.012f), wide = 0.012f * (1f + off * 0.09f);
                var side = new Vector3(Mathf.Cos(turn), 0f, Mathf.Sin(turn)) * wide;
                var lean = new Vector3(-side.z, 0f, side.x) * (high / wide * (0.2f + 0.5f * Shaping.Unit(i, j, 708)));
                float light = 1.1f + 0.7f * Shaping.Unit(i, j, 709);
                float foot = Packed(look.soft * 0.8f), tip = Packed(new Color(look.soft.r * light * 1.25f, look.soft.g * light * 1.15f, look.soft.b * light));
                var at = new Vector3(p.x, h - 0.02f, p.y);
                int a = Vertex(at - side, Vector3.up, tip, Leaf);
                Vertex(at + side, Vector3.up, foot, Leaf);
                Vertex(at + lean + Vector3.up * high, Vector3.up, tip, Leaf);
                Face(a, a + 1, a + 2);
            }
    }

    void Box(Vector3[] c, Color colour)
    {
        foreach (var (a, b, d, e) in new[] { (0, 2, 6, 4), (1, 5, 7, 3), (0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6) })
        {
            var n = Vector3.Cross(c[b] - c[a], c[d] - c[a]).normalized;
            var middle = (c[0] + c[7]) * 0.5f;
            if (Vector3.Dot(n, c[a] - middle) < 0f) n = -n;
            int first = Vertex(c[a], n, Packed(colour), Plain);
            Vertex(c[b], n, Packed(colour), Plain);
            Vertex(c[d], n, Packed(colour), Plain);
            Vertex(c[e], n, Packed(colour), Plain);
            Face(first, first + 1, first + 2);
            Face(first, first + 2, first + 3);
        }
    }

    void Ship(string with)
    {
        var turn = Quaternion.Euler(0f, land.HomeBearing + 24f, 0f);
        var at = new Vector3(land.Anchorage.x, -ShipPlan.Waterline, land.Anchorage.y);
        foreach (var word in with.Split(' '))
        {
            if (!word.StartsWith("ship:")) continue;
            var n = Array.ConvertAll(word.Substring(5).Split(','), s => float.Parse(s, CultureInfo.InvariantCulture));
            turn = Quaternion.Euler(0f, n[0], 0f);
            at = n.Length == 3 ? new Vector3(n[1], -ShipPlan.Waterline, n[2]) : eye - turn * new Vector3(n[1], n[2], n[3]);
        }
        foreach (var p in ShipParts.All)
        {
            var c = p.Corners();
            for (int k = 0; k < c.Length; k++) c[k] = at + turn * c[k];
            if (c.Length == 8) Box(c, Timber(p.look));
        }
    }

    void Lived()
    {
        var by = new Vector3(lived.scene.shift.x, 0f, lived.scene.shift.y);
        void Skin(List<Vector3> v, List<Vector3> n, List<int> tri, Color c)
        {
            int first = vertices.Count / 8;
            for (int k = 0; k < v.Count; k++) Vertex(v[k] - by, n[k], Packed(c), Plain);
            foreach (int t in tri) triangles.Add((uint)(first + t));
        }
        var mesh = lived.scene.Near();
        foreach (var s in mesh.skins) Skin(s.vertices, s.normals, s.triangles, KitMesh.ColourOf(KitMesh.Outdoors(s.look)).linear);
        Skin(mesh.thatch.vertices, mesh.thatch.normals, mesh.thatch.triangles, new Color(0.55f, 0.44f, 0.25f).linear);
        foreach (var (foot, tall, sitting, facing, seed) in lived.scene.People()) Person(new Vector2(foot.x - by.x, foot.z - by.z), foot.y - (sitting ? 0.45f : 0f), tall / 1.77f);
        fire = lived.Fire;
        Flames(fire);
        Smoking(fire + Vector3.up * 1.2f);
    }

    void Flames(Vector3 at)
    {
        for (int k = 0; k < 9; k++)
        {
            float a = k * 2.4f, r = 0.1f + 0.035f * k, tall = 1.25f - 0.1f * k;
            var foot = at + new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);
            for (int s = 0; s < 3; s++)
            {
                float b = a + s * 2.0944f;
                var side = new Vector3(Mathf.Cos(b), 0f, Mathf.Sin(b)) * 0.17f;
                int first = Vertex(foot - side, Vector3.up, 0.15f, Flame);
                Vertex(foot + side, Vector3.up, 0.15f, Flame);
                Vertex(foot + Vector3.up * tall + side * 0.4f, Vector3.up, 1f, Flame);
                Face(first, first + 1, first + 2);
            }
        }
    }

    void Smoking(Vector3 from)
    {
        for (int k = 0; k < 70; k++)
        {
            float t = k / 69f, up = 1f + 105f * t * (0.65f + 0.35f * t), size = 0.5f + 9f * Mathf.Pow(t, 0.8f);
            var at = from + new Vector3(34f * t * t + size * 0.5f * Shaping.Noise(k * 0.37f, 1.7f, 611), up, 9f * t * t + size * 0.5f * Shaping.Noise(k * 0.41f, 5.1f, 612));
            Puff(at, size, Smoke, 0.75f * (1f - 0.75f * t));
        }
    }

    static Color Timber(KitLook look) => look switch
    {
        KitLook.Sealed => new Color(0.32f, 0.17f, 0.06f).linear,
        KitLook.FreshPlank => new Color(0.5f, 0.42f, 0.32f).linear,
        KitLook.WornPlank => new Color(0.56f, 0.49f, 0.4f).linear,
        KitLook.Rope => new Color(0.5f, 0.38f, 0.24f).linear,
        KitLook.Cloth or KitLook.Sail => new Color(0.93f, 0.87f, 0.74f).linear,
        KitLook.Opening => new Color(0.07f, 0.055f, 0.04f).linear,
        KitLook.Pole => new Color(0.55f, 0.44f, 0.32f).linear,
        _ => new Color(0.42f, 0.33f, 0.24f).linear,
    };

    void Turned(Vector3 at, (float up, float round)[] rings, Color colour, float lean)
    {
        const int Round = 12;
        int before = -1;
        foreach (var (up, round) in rings)
        {
            int first = vertices.Count / 8;
            for (int k = 0; k <= Round; k++)
            {
                float a = k * 2f * Mathf.PI / Round;
                var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a) * 0.7f);
                Vertex(at + way * round + new Vector3(lean * up, up, 0f), way.normalized, Packed(colour), Plain);
            }
            if (before >= 0)
                for (int k = 0; k < Round; k++)
                {
                    Face(before + k, first + k, before + k + 1);
                    Face(before + k + 1, first + k, first + k + 1);
                }
            before = first;
        }
    }

    void Person(Vector2 p) => Person(p, land.Surface(p), 1f);

    void Person(Vector2 p, float up, float tall)
    {
        var at = new Vector3(p.x, up, p.y);
        (float, float)[] Tall(params (float up, float round)[] rings) => Array.ConvertAll(rings, r => (r.up * tall, r.round * tall));
        var skin = new Color(0.45f, 0.27f, 0.17f).linear;
        var cloth = (Shaping.Unit((int)p.x, (int)p.y, 801) > 0.5f ? new Color(0.72f, 0.6f, 0.42f) : new Color(0.62f, 0.25f, 0.16f)).linear;
        Turned(at + new Vector3(0.1f * tall, 0f, 0f), Tall((0f, 0.06f), (0.45f, 0.07f), (0.86f, 0.1f)), skin, -0.02f);
        Turned(at - new Vector3(0.1f * tall, 0f, 0f), Tall((0f, 0.06f), (0.45f, 0.07f), (0.86f, 0.1f)), skin, 0.02f);
        Turned(at, Tall((0.55f, 0.21f), (0.95f, 0.17f), (1.36f, 0.23f), (1.48f, 0.08f)), cloth, 0f);
        Turned(at + new Vector3(0.27f * tall, 0f, 0f), Tall((0.78f, 0.04f), (1.1f, 0.045f), (1.42f, 0.06f)), skin, -0.04f);
        Turned(at - new Vector3(0.27f * tall, 0f, 0f), Tall((0.78f, 0.04f), (1.1f, 0.045f), (1.42f, 0.06f)), skin, 0.04f);
        Turned(at, Tall((1.45f, 0.06f), (1.56f, 0.1f), (1.68f, 0.1f), (1.77f, 0.04f)), skin, 0f);
        Turned(at, Tall((1.66f, 0.3f), (1.72f, 0.2f), (1.84f, 0.02f)), new Color(0.74f, 0.62f, 0.4f).linear, 0f);
    }

    public void Write(string folder)
    {
        Directory.CreateDirectory(folder);
        Raw(Path.Combine(folder, "land-vertices.bin"), vertices.ToArray());
        var bytes = new byte[triangles.Count * 4];
        Buffer.BlockCopy(triangles.ToArray(), 0, bytes, 0, bytes.Length);
        File.WriteAllBytes(Path.Combine(folder, "land-triangles.bin"), bytes);
        Pictures(folder, out int mips);
        var beds = new float[BedCells * BedCells];
        const int Each = SongIsland.Cells / BedCells;
        for (int j = 0; j < BedCells; j++)
            for (int i = 0; i < BedCells; i++)
            {
                float sum = 0f;
                for (int b = 0; b < Each; b++)
                    for (int a = 0; a < Each; a++) sum += land.heights[(j * Each + b) * SongIsland.Cells + i * Each + a];
                beds[j * BedCells + i] = sum / (Each * Each);
            }
        if (rock != null) beds = RockShoals.Laid(beds, BedCells, SongIsland.Cell * Each, SongIsland.HalfSide, rock);
        var (cells, ways) = ShoreField.Make(beds, BedCells, SongIsland.Cell * Each, true);
        Raw(Path.Combine(folder, "bed.f32"), Laid(cells));
        Raw(Path.Combine(folder, "ways.f32"), Laid(ways));
        string N(float v) => v.ToString("R", CultureInfo.InvariantCulture);
        if (falling != null)
        {
            Piece(folder, "pool", falling.pool);
            Piece(folder, "strands", falling.falling);
            Piece(folder, "mist", falling.mist);
        }
        string falls = falling == null ? "" : $" \"falls\": {{ \"pool\": {falling.pool.tris.Count}, \"strands\": {falling.falling.tris.Count}, \"mist\": {falling.mist.tris.Count} }}, \"fallsFacing\": [{N(DoorFall.Out.x)}, {N(DoorFall.Out.y)}, 0, 0], \"fallsShade\": [{string.Join(", ", falling.shade.Select(N))}],";
        string C(Color c) => $"[{N(c.r)}, {N(c.g)}, {N(c.b)}, 1]";
        File.WriteAllText(Path.Combine(folder, "land.json"), $"{{{falls} \"triangles\": {triangles.Count}, \"cells\": {SongIsland.Cells}, \"mips\": {mips}, \"bed\": {BedCells},\n  \"corner\": [{N(Centre.x - SongIsland.HalfSide)}, {N(Centre.y - SongIsland.HalfSide)}], \"side\": {N(2f * SongIsland.HalfSide)}, \"x\": {N(Centre.x + eye.x)}, \"z\": {N(Centre.y + eye.z)}, \"eye\": {N(eye.y)}, \"yaw\": {N(yaw)}, \"pitch\": {N(pitch)},\n  \"stone\": [{N(Bed.r)}, {N(Bed.g)}, {N(Bed.b)}, {N(land.Clinging)}], \"stoneDark\": {C(rock == null ? land.StoneDark : Bed * 0.5f)}, \"fire\": [{N(Centre.x + fire.x)}, {N(fire.y + 0.7f)}, {N(Centre.y + fire.z)}, {(lived != null ? 1 : 0)}] }}\n");
    }

    void Pictures(string folder, out int mips)
    {
        int n = SongIsland.Cells;
        var soft = new float[n * n * 4];
        var cover = new float[n * n * 4];
        Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                var p = SongIsland.Middle(i, j);
                var l = land.Height(p) < 1f && land.Vaulted(p, out _, out _) ? Looks.Turf : Looks.At(land, p);
                int k = (j * n + i) * 4;
                if (lived != null) l = lived.Worn(p, l);
                soft[k] = l.soft.r;
                soft[k + 1] = l.soft.g;
                soft[k + 2] = l.soft.b;
                soft[k + 3] = land.Open(p);
                cover[k] = l.stone;
                cover[k + 1] = l.sand;
                cover[k + 2] = l.grass;
                cover[k + 3] = Shaping.Between(9f, 1f, land.WaterOff(p));
            }
        });
        mips = 5;
        Halved(Path.Combine(folder, "soft.f32"), soft, n, mips);
        Halved(Path.Combine(folder, "cover.f32"), cover, n, mips);
    }

    static void Halved(string file, float[] top, int n, int mips)
    {
        using var f = File.Create(file);
        for (int m = 0; m < mips; m++)
        {
            var bytes = new byte[top.Length * 4];
            Buffer.BlockCopy(top, 0, bytes, 0, bytes.Length);
            f.Write(bytes);
            int half = n / 2;
            var next = new float[half * half * 4];
            for (int j = 0; j < half; j++)
                for (int i = 0; i < half; i++)
                    for (int c = 0; c < 4; c++) next[(j * half + i) * 4 + c] = 0.25f * (top[(2 * j * n + 2 * i) * 4 + c] + top[(2 * j * n + 2 * i + 1) * 4 + c] + top[((2 * j + 1) * n + 2 * i) * 4 + c] + top[((2 * j + 1) * n + 2 * i + 1) * 4 + c]);
            top = next;
            n = half;
        }
    }

    static float[] Laid(Unity.Mathematics.float4[] v)
    {
        var f = new float[v.Length * 4];
        for (int k = 0; k < v.Length; k++)
        {
            f[k * 4] = v[k].x;
            f[k * 4 + 1] = v[k].y;
            f[k * 4 + 2] = v[k].z;
            f[k * 4 + 3] = v[k].w;
        }
        return f;
    }

    static void Raw(string file, float[] data)
    {
        var bytes = new byte[data.Length * 4L];
        Buffer.BlockCopy(data, 0, bytes, 0, bytes.Length);
        File.WriteAllBytes(file, bytes);
    }
}
