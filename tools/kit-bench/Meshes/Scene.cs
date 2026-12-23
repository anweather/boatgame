// A whole settlement on its worked test ground as one thing for the bench to picture from an eye in it: its buildings, walls, fences, racks and works by the game's own drawing (QuarterPieces.Village: whole near the eye, plain past it), the ground as the core works it (its heights, looks and palette laid as coloured faces, fine near the eye and coarser out), the grass blades and scattered stones round the eye, and the water as a plane. Stand-ins, no game code: the ground's shading (one colour a face, no ground shader), the stones (boxes), the trees (a trunk and cards of leaves) and the water (a glossy face with a few standing ripples).
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class Scene
{
    public sealed class Plain
    {
        public string look, paint;
        public Color colour;
        public float smoothness = -1f;
        public bool twoSided, shade;
        public readonly List<Vector3> vertices = new(), normals = new();
        public readonly List<int> triangles = new();

        public void Face(Vector3 a, Vector3 b, Vector3 c, Vector3 na, Vector3 nb, Vector3 nc)
        {
            int at = vertices.Count;
            bool turned = Vector3.Dot(Vector3.Cross(b - a, c - a), na) < 0f;
            vertices.Add(a);
            vertices.Add(turned ? c : b);
            vertices.Add(turned ? b : c);
            normals.Add(na);
            normals.Add(turned ? nc : nb);
            normals.Add(turned ? nb : nc);
            for (int i = 0; i < 3; i++) triangles.Add(at + i);
        }
    }

    public const float WholeAtLeast = 75f;
    const float StonesTo = 90f, BladesTo = 42f;
    const int Shades = 32;

    readonly ITestGround ground;
    readonly Dictionary<string, Plain> plain = new();
    public readonly List<KitMesh> built = new();
    public Vector3 lo, hi;

    public readonly List<(Vector3 at, float reach)> canopies = new();
    public readonly List<(Vector3 at, float size, string look)> lamps = new();

    public readonly List<(KitStorey room, Vector3 corner, Quaternion turn, float mirrored)> rooms = new();
    readonly bool home, filmed;
    WalkLine walk;

    public IEnumerable<Plain> Plains => plain.Values;

    void Lit(KitRecipe r, Vector3 corner, Quaternion turn, bool mirrored)
    {
        foreach (var l in r.storeys) rooms.Add((l, corner, turn, mirrored ? r.frontage : float.NaN));
        foreach (var l in r.lits) rooms.Add((Storey(l, r.glows), corner, turn, mirrored ? r.frontage : float.NaN));
        Vector3 W(Vector3 p) => corner + turn * (mirrored ? new Vector3(r.frontage - p.x, p.y, p.z) : p);
        foreach (var c in r.canopies) canopies.Add((W(c.at), c.reach));
        foreach (var g in r.glows)
        {
            bool box = g.shape == SolidShape.Box;
            if (g.look == CityLooks.Glow && !box) Ball(Skin("lamp glow", "", new Color(1f, 0.66f, 0.27f), 0f, true), W(g.at), g.size * 0.62f, 8);
            if (g.look == CityLooks.Glow && box) Pane(W(g.at), turn * g.turn, g.size);
            lamps.Add((W(g.at), g.look != CityLooks.Glow ? Mathf.Max(g.size.x, g.size.z) : box ? 0.3f : g.size.x < 0.08f ? 0.26f : 0.28f + g.size.x, g.look));
        }
    }

    public Scene(string key, Vector2 eye, Vector2 at, float reach, float wholeTo = WholeAtLeast, int hour = 0, bool home = false)
    {
        this.home = home;
        var plan = TestGroundVillages.Plan(key);
        ground = TestGrounds.Use(key);
        SettlementPlan Part(Func<Vector2, bool> holds)
        {
            var p = new SettlementPlan(key);
            p.buildings.AddRange(plan.buildings.Where(b => holds(b.at)));
            p.bounds.AddRange(plan.bounds.Where(b => holds(b.line[0])));
            p.gates.AddRange(plan.gates.Where(g => holds(g.at)));
            p.racks.AddRange(plan.racks.Where(r => holds(r.from)));
            p.boats.AddRange(plan.boats.Where(b => holds(b.at)));
            p.things.AddRange(plan.things.Where(t => holds(t.at)));
            p.pieces.AddRange(plan.pieces.Where(t => holds(new Vector2(t.corner.x, t.corner.z))));
            return p;
        }
        float Off(Vector2 p) => Vector2.Distance(p, eye);
        built.Add(QuarterPieces.Village(Part(p => Off(p) <= wholeTo), ground.Height));
        var mid = new KitLevel(0f, 0f, QuarterPieces.Furniture, QuarterPieces.Yards, false);
        built.Add(KitMesh.LaidAs(mid, () => QuarterPieces.Village(Part(p => Off(p) > wholeTo && Off(p) <= reach), ground.Height)));
        var middle = Vector2.Lerp(eye, at, 0.5f);
        float half = Mathf.Min(reach, 40f + Vector2.Distance(eye, at));
        lo = new Vector3(middle.x - half, -4f, middle.y - half);
        hi = new Vector3(middle.x + half, 45f, middle.y + half);
        Around(key, plan, new WalkLine(eye), hour);
    }

    public Scene(string key, WalkLine walk, int hour)
    {
        filmed = true;
        ground = TestGrounds.Use(key);
        Around(key, TestGroundVillages.Plan(key), walk, hour);
    }

    void Around(string key, SettlementPlan plan, WalkLine line, int hour)
    {
        walk = line;
        foreach (var b in plan.buildings) _ = TestGrounds.LookAt(ground, b.at.x, b.at.y);
        foreach (var b in plan.buildings.Where(b => b.kit != null)) Lit(QuarterPieces.Kinds(b), new Vector3(CottageDress.Corner(b).x, b.floor, CottageDress.Corner(b).y), Quaternion.Euler(0f, b.Turn, 0f), b.mirrored);
        foreach (var (recipe, corner, turn) in plan.pieces) Lit(recipe, corner, Quaternion.Euler(0f, turn, 0f), false);
        Ground();
        Water();
        Scattered();
        Blades();
        if (hour > 0 && key == CapLanding.Key) People((CapHour)(hour - 1), plan);
    }

    void People(CapHour hour, SettlementPlan plan)
    {
        foreach (var f in new CapTown(CapLanding.Plan, plan).Folk(hour, plan))
        {
            if (walk.Off(new Vector2(f.at.x, f.at.z)) < (filmed ? 0.9f : 2.2f)) continue;
            Folk(filmed ? Stilled(f) : f);
        }
    }

    static KitStorey Storey(KitLit l, List<KitSolid> glows)
    {
        var o = new KitStorey { lo = l.lo - new Vector3(KitLit.Out, 0f, KitLit.Out), hi = l.hi + new Vector3(KitLit.Out, KitLit.OutUp, KitLit.Out), fire = l.fire, lamp = l.lamp };
        if (l.door is { } a) o.doors.Add(a);
        if (l.doorTwo is { } b) o.doors.Add(b);
        foreach (var p in l.panes) o.windows.Add((new Vector3(p.x, p.y, p.z), 0.35f * p.w, CityLooks.Linen));
        foreach (var g in glows.Where(g => g.shape != SolidShape.Box && l.Holds(g.at))) o.small.Add((g.at + Vector3.up * 0.1f, g.size.x < 0.08f ? 0.3f : 0.5f, CityLooks.Glow));
        if (l.fire is { } fire) o.small.Add((fire + Vector3.up * 0.2f, 0.4f, CityLooks.Glow));
        return o;
    }

    void Pane(Vector3 at, Quaternion turn, Vector3 size)
    {
        var s = Skin("window glow", "", new Color(1f, 0.74f, 0.36f), 0f, true);
        Vector3 u = turn * new Vector3(size.x > 0.05f ? size.x * 0.5f : 0f, 0f, size.x > 0.05f ? 0f : size.z * 0.5f), v = turn * new Vector3(0f, size.y * 0.5f, 0f), n = Vector3.Cross(u, v).normalized;
        s.Face(at - u - v, at + u - v, at + u + v, n, n, n);
        s.Face(at - u - v, at + u + v, at - u + v, n, n, n);
    }

    public void Folk(CapFolk f)
    {
        foreach (var g in Person.Of(f).grown)
        {
            var s = Skin("folk " + g.look, "", Person.Colours[g.look], 0.12f);
            var turn = Quaternion.Euler(0f, f.turn, 0f);
            for (int i = 0; i < g.triangles.Count; i += 3)
            {
                int a = g.triangles[i], b = g.triangles[i + 1], c = g.triangles[i + 2];
                s.Face(f.at + turn * g.vertices[a], f.at + turn * g.vertices[b], f.at + turn * g.vertices[c], turn * g.normals[a], turn * g.normals[b], turn * g.normals[c]);
            }
        }
    }

    public float WaterDeep(Vector3 p) => p.x < 0f || p.z < 0f || p.x > ground.Size || p.z > ground.Size ? 3f : Mathf.Max(0f, ground.Water - ground.Height(p.x, p.z));

    static CapFolk Stilled(CapFolk f) => f.pose is CapPose.Walk ? new CapFolk(f.at, f.turn, CapPose.Stand, f.child, f.number) : f;

    Plain Skin(string look, string paint, Color colour, float smoothness, bool twoSided = false)
    {
        if (!plain.TryGetValue(look, out var p)) plain[look] = p = new Plain { look = look, paint = paint, colour = colour, smoothness = smoothness, twoSided = twoSided };
        return p;
    }

    Plain Shade(string what, string paint, Color c, float smoothness, bool twoSided = false)
    {
        int R(float v) => Mathf.RoundToInt(Mathf.Clamp01(v) * Shades * 2f);
        int r = R(c.r), g = R(c.g), b = R(c.b);
        var s = Skin($"{what} {r} {g} {b}", paint, new Color(r / (Shades * 2f), g / (Shades * 2f), b / (Shades * 2f)), smoothness, twoSided);
        s.shade = true;
        return s;
    }

    public Color Worked(int i, int j, float step)
    {
        float x = (i + 0.5f) * step, z = (j + 0.5f) * step;
        float jog = Mathf.Min(0.45f, step * 1.5f);
        var c = ground.Palette.Of(TestGrounds.LookAt(ground, x + jog * TestGround.Hash(i, j, 9105), z + jog * TestGround.Hash(i, j, 9107)));
        float grain = 1f + 0.1f * TestGround.Noise(x / 3f, z / 3f, 9101) + 0.08f * TestGround.Noise(x / 0.35f, z / 0.35f, 9102) + 0.05f * TestGround.Hash(i, j, 9103);
        return new Color(c.r * grain, c.g * grain, c.b * grain);
    }

    void Ground()
    {
        var rings = new (float from, float to, float step, float under)[] { (0f, 11f, 0.12f, 0f), (10.8f, 34f, 0.35f, 0.01f), (33f, 120f, 1f, 0.03f), (118f, 1200f, 3f, 0.1f) }.Take(home ? 3 : 4);
        foreach (var (from, to, step, under) in rings)
        {
            int i0 = Mathf.Max(0, Mathf.FloorToInt((walk.Lo.x - to) / step)), i1 = Mathf.Min(Mathf.FloorToInt(ground.Size / step) - 1, Mathf.CeilToInt((walk.Hi.x + to) / step));
            int j0 = Mathf.Max(0, Mathf.FloorToInt((walk.Lo.y - to) / step)), j1 = Mathf.Min(Mathf.FloorToInt(ground.Size / step) - 1, Mathf.CeilToInt((walk.Hi.y + to) / step));
            if (i1 < i0 || j1 < j0) continue;
            var heights = new float[i1 - i0 + 4, j1 - j0 + 4];
            _ = ground.Height(walk.Middle.x, walk.Middle.y);
            System.Threading.Tasks.Parallel.For(0, heights.GetLength(0), i =>
            {
                for (int j = 0; j < heights.GetLength(1); j++) heights[i, j] = ground.Height(Mathf.Clamp((i0 + i - 1) * step, 0f, ground.Size), Mathf.Clamp((j0 + j - 1) * step, 0f, ground.Size));
            });
            var colours = new Color[i1 - i0 + 1, j1 - j0 + 1];
            var laid = new bool[i1 - i0 + 1, j1 - j0 + 1];
            bool Laid(int i, int j)
            {
                float d = walk.Off(new Vector2((i + 0.5f) * step, (j + 0.5f) * step));
                return d >= from && d <= to && Mathf.Max(heights[i - i0 + 1, j - j0 + 1], heights[i - i0 + 2, j - j0 + 2]) > ground.Water - 1.5f;
            }
            System.Threading.Tasks.Parallel.For(i0, i1 + 1, i =>
            {
                for (int j = j0; j <= j1; j++)
                {
                    if (!(laid[i - i0, j - j0] = Laid(i, j))) continue;
                    colours[i - i0, j - j0] = Worked(i, j, step);
                }
            });
            Vector3 P(int i, int j) => new(i * step, heights[i - i0 + 1, j - j0 + 1] - under, j * step);
            Vector3 N(int i, int j)
            {
                int a = i - i0 + 1, b = j - j0 + 1;
                float dx = heights[Mathf.Min(a + 1, heights.GetLength(0) - 1), b] - heights[a - 1, b], dz = heights[a, Mathf.Min(b + 1, heights.GetLength(1) - 1)] - heights[a, b - 1];
                return new Vector3(-dx, 2f * step, -dz).normalized;
            }
            for (int i = i0; i <= i1; i++)
                for (int j = j0; j <= j1; j++)
                {
                    if (!laid[i - i0, j - j0]) continue;
                    var s = Shade("ground", "Earth", colours[i - i0, j - j0], 0.05f);
                    s.Face(P(i, j), P(i + 1, j), P(i + 1, j + 1), N(i, j), N(i + 1, j), N(i + 1, j + 1));
                    s.Face(P(i, j), P(i + 1, j + 1), P(i, j + 1), N(i, j), N(i + 1, j + 1), N(i, j + 1));
                }
        }
    }

    void Water()
    {
        var s = Skin("water", "", new Color(0.17f, 0.25f, 0.28f), 0.9f);
        foreach (var (from, to, step) in new[] { (0f, 60f, 0.5f), (50f, 1400f, 5f) }.Take(home ? 0 : 2))
        {
            int i0 = Mathf.FloorToInt((walk.Lo.x - to) / step), i1 = Mathf.FloorToInt((walk.Hi.x + to) / step), j0 = Mathf.FloorToInt((walk.Lo.y - to) / step), j1 = Mathf.FloorToInt((walk.Hi.y + to) / step);
            Vector3 P(int i, int j) => new(i * step, ground.Water - (step > 1f ? 0.03f : 0f), j * step);
            Vector3 N(int i, int j)
            {
                float x = i * step, z = j * step, d = walk.Off(new Vector2(x, z)), calm = 0.035f / (1f + d / 60f) * Mathf.Clamp01(1.4f - d / 180f);
                float a = Mathf.Cos(x * 1.9f + z * 0.7f + 2f * TestGround.Noise(x / 6f, z / 6f, 9201)), b = Mathf.Cos(z * 2.3f - x * 0.6f + 2f * TestGround.Noise(x / 5f, z / 5f, 9203));
                return new Vector3(a * calm, 1f, b * calm).normalized;
            }
            for (int i = i0; i <= i1; i++)
                for (int j = j0; j <= j1; j++)
                {
                    float x = (i + 0.5f) * step, z = (j + 0.5f) * step, d = walk.Off(new Vector2(x, z));
                    if (d < from || d > to) continue;
                    if (x > 0f && z > 0f && x < ground.Size && z < ground.Size && step < 1f && ground.Height(x, z) > ground.Water + 0.6f) continue;
                    s.Face(P(i, j), P(i + 1, j), P(i + 1, j + 1), N(i, j), N(i + 1, j), N(i + 1, j + 1));
                    s.Face(P(i, j), P(i + 1, j + 1), P(i, j + 1), N(i, j), N(i + 1, j + 1), N(i, j + 1));
                }
        }
    }

    void Scattered()
    {
        var scatter = ground.Scatter();
        var r = new KitRecipe("plain", "scatter", BuildingRole.Street, true, 1f, 1f, 1);
        string[] looks = { CityLooks.Damp, CityLooks.Dulled, CityLooks.Rubble };
        int n = 0;
        foreach (var s in scatter.stones)
        {
            float d = walk.Off(new Vector2(s.at.x, s.at.z));
            if (d > (s.laid ? 220f : StonesTo) || (!s.laid && s.size < 0.05f + d * 0.002f)) continue;
            n++;
            string look = looks[Mathf.Clamp((int)(s.tone * 3f), 0, 2)];
            float deep = s.deep > 0f ? s.deep : 0.85f;
            r.near.Add(new KitSolid(s.laid ? SolidShape.Box : SolidShape.Dome, look, -1, s.at + Vector3.up * (s.laid ? 0f : s.size * s.flat * 0.25f), new Vector3(s.size, s.size * s.flat, s.size * deep), Quaternion.Euler(s.tilt, s.turn, 0f), 0));
        }
        var mesh = new KitMesh();
        mesh.Add(r, Vector3.zero, Quaternion.identity);
        built.Add(mesh);
        foreach (var t in scatter.trees)
        {
            float far = walk.Off(new Vector2(t.foot.x, t.foot.z));
            if (far > (home ? 80f : 700f) || t.kind is TestTreeKind.Log or TestTreeKind.Mat) continue;
            Tree(t, far);
        }
    }

    void Ball(Plain s, Vector3 at, Vector3 size, int sides)
    {
        Vector3 On(int i, int j)
        {
            float a = 2f * Mathf.PI * i / sides, u = Mathf.PI * j / (sides / 2) - Mathf.PI * 0.5f;
            return new Vector3(Mathf.Cos(a) * Mathf.Cos(u), Mathf.Sin(u), Mathf.Sin(a) * Mathf.Cos(u));
        }
        for (int i = 0; i < sides; i++)
            for (int j = 0; j < sides / 2; j++)
            {
                Vector3 a = On(i, j), b = On(i + 1, j), c = On(i + 1, j + 1), d = On(i, j + 1);
                Vector3 W(Vector3 v) => at + Vector3.Scale(v * (0.85f + 0.2f * TestGround.Hash(Mathf.RoundToInt(v.x * 9f + at.x * 7f), Mathf.RoundToInt(v.y * 9f + v.z * 23f + at.z * 7f), 9301)), size);
                if (j > 0) s.Face(W(a), W(b), W(c), a, b, c);
                if (j < sides / 2 - 1) s.Face(W(a), W(c), W(d), a, c, d);
            }
    }

    void Leaves(Plain s, Vector3 at, Vector3 size, int count, float leaf, int salt)
    {
        for (int k = 0; k < count; k++)
        {
            float U(int n) => 0.5f + 0.5f * TestGround.Hash(salt + k * 5 + n, Mathf.RoundToInt(at.x * 13f + at.z * 7f), 9303);
            float a = 2f * Mathf.PI * U(0), y = 2f * U(1) - 1f, r = Mathf.Sqrt(Mathf.Max(0f, 1f - y * y)), deep = 0.62f + 0.42f * U(2);
            var way = new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r);
            var p = at + Vector3.Scale(way, size) * deep;
            var turn = Quaternion.Euler(360f * U(3), 360f * U(4), 77f * k);
            Vector3 u = turn * Vector3.right * leaf, v = turn * Vector3.forward * (leaf * 0.7f), n = (way + Vector3.up * 0.4f).normalized;
            s.Face(p - u, p + v, p + u, n, n, n);
            s.Face(p - u, p + u, p - v, n, n, n);
        }
    }

    void Tree(TestTree t, float far)
    {
        float tone = 0.85f + 0.5f * t.tone;
        bool conifer = t.kind == TestTreeKind.Conifer;
        var green = conifer ? new Color(0.13f * tone, 0.2f * tone, 0.1f * tone) : new Color(0.27f * tone, 0.36f * tone, 0.13f * tone);
        var leaves = Shade("leaf", "", green, 0.05f, true);
        int most = far < 60f ? 1800 : far < 160f ? 260 : 40;
        float leaf = t.crown * (far < 60f ? 0.017f : far < 160f ? 0.045f : 0.13f);
        if (t.kind == TestTreeKind.Shrub)
        {
            Leaves(leaves, t.foot + Vector3.up * (t.height * 0.4f), new Vector3(t.crown * 0.5f, t.height * 0.55f, t.crown * 0.5f), most / 2, leaf * 1.4f, 3);
            return;
        }
        if (far < 160f) Ball(Skin("bark", "", new Color(0.62f, 0.6f, 0.55f), 0.05f), t.foot + Vector3.up * (t.height * 0.4f), new Vector3(Mathf.Max(0.05f, t.girth * 0.5f), t.height * 0.5f, Mathf.Max(0.05f, t.girth * 0.5f)), 6);
        if (t.kind == TestTreeKind.Snag) return;
        for (int k = 0; k < 4; k++)
        {
            float a = 2.4f * k + t.turn, up = conifer ? 0.3f + 0.19f * k : 0.48f + 0.13f * k, wide = t.crown * 0.5f * (conifer ? 1f - 0.22f * k : k == 0 || k == 3 ? 0.62f : 0.85f);
            var off = conifer ? Vector3.zero : new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (t.crown * 0.17f);
            Leaves(leaves, t.foot + Vector3.up * (t.height * up) + off, new Vector3(wide, t.height * 0.16f, wide), most / 4, leaf, 1000 * k);
        }
    }

    void Blades()
    {
        var palette = ground.Palette;
        foreach (var from in walk.Every)
        foreach (var b in TestGroundBlades.Around(from, filmed ? 26f : BladesTo))
        {
            if (filmed && walk.Nearest(new Vector2(b.foot.x, b.foot.z)) != from) continue;
            float a = b.turn * Mathf.Deg2Rad;
            Vector3 side = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)), lean = new Vector3(-side.z, 0f, side.x) * (b.high * b.lean);
            var c = Color.Lerp(palette.dry, palette.lush, b.lush);
            float light = 1.15f + 0.25f * TestGround.Hash(Mathf.RoundToInt(b.foot.x * 31f), Mathf.RoundToInt(b.foot.z * 31f), 9401);
            var s = Shade("blade", "", new Color(c.r * light, c.g * light, c.b * light), 0.1f, true);
            Vector3 up = Vector3.up;
            s.Face(b.foot - side * b.wide * 0.5f, b.foot + side * b.wide * 0.5f, b.foot + lean + up * b.high, up, up, up);
        }
    }

    public float FloorAt(float x, float z) => x < 0f || z < 0f || x > ground.Size || z > ground.Size ? ground.Water : Mathf.Max(ground.Water, ground.Height(x, z));
}
