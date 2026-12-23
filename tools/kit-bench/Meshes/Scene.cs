// A whole settlement on its worked test ground as one thing for the bench to picture from an eye in it: its buildings, walls, fences, racks and works by the game's own drawing (QuarterPieces.Village: whole near the eye, plain past it, its far shapes past that), the ground as the core works it (its heights, looks and palette laid as coloured faces, fine near the eye and coarser out), the fjord's walls past the ground's edge at a coarse step, the grass blades and scattered stones round the eye, and the water as a plane. Stand-ins, no game code: the ground's shading (one colour a face, no ground shader), the stones (boxes), the trees (a trunk and cards of leaves; a palm on its own lean with its fronds, a breadfruit for the home island's forest; a mangrove on its prop roots, in the plant kit's own colours for it) and the water (a glossy face with a few standing ripples, how deep it lies under each point beside it).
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
        public bool twoSided;
        public readonly List<Vector3> vertices = new(), normals = new();
        public readonly List<int> triangles = new();
        public readonly List<float> deeps = new();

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
    readonly SettlementPlan plan;
    readonly Dictionary<string, Plain> plain = new();
    public readonly List<KitMesh> built = new();
    public Vector3 lo, hi;

    public readonly List<(Vector3 at, float reach)> canopies = new();
    public readonly List<(Vector3 at, float size, string look)> lamps = new();

    public IEnumerable<Plain> Plains => plain.Values;

    public float WaterLevel => ground.Water;

    void Lit(KitRecipe r, Vector3 corner, Quaternion turn, bool mirrored)
    {
        Vector3 W(Vector3 p) => corner + turn * (mirrored ? new Vector3(r.frontage - p.x, p.y, p.z) : p);
        foreach (var c in r.canopies) canopies.Add((W(c.at), c.reach));
        foreach (var g in r.glows) lamps.Add((W(g.at), Mathf.Max(g.size.x, g.size.z), g.look));
    }

    public Scene(string key, Vector2 eye, Vector2 at, float reach, float wholeTo = WholeAtLeast, float plainTo = QuarterPieces.MiddleTo, FolkHour hour = FolkHour.Day)
    {
        if (key == HomeVillageMade.Key) HomeIslandGround.Fill();
        plan = TestGroundVillages.Plan(key);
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
        var mid = new KitLevel(0f, 0f, QuarterPieces.Furniture, QuarterPieces.Yards, true);
        built.Add(KitMesh.LaidAs(mid, () => QuarterPieces.Village(Part(p => Off(p) > wholeTo && Off(p) <= Mathf.Min(reach, plainTo)), ground.Height)));
        var far = new KitLevel(0f, 0f, QuarterPieces.Furniture, QuarterPieces.Yards, true, QuarterPieces.SkylineLeast);
        if (reach > plainTo) built.Add(KitMesh.LaidAs(far, () => QuarterPieces.Village(Part(p => Off(p) > Mathf.Max(wholeTo, plainTo) && Off(p) <= reach), ground.Height)));
        var middle = Vector2.Lerp(eye, at, 0.5f);
        float half = Mathf.Min(reach, 40f + Vector2.Distance(eye, at));
        lo = new Vector3(middle.x - half, -4f, middle.y - half);
        hi = new Vector3(middle.x + half, 45f, middle.y + half);
        foreach (var b in plan.buildings) _ = TestGrounds.LookAt(ground, b.at.x, b.at.y);
        foreach (var b in plan.buildings.Where(b => b.kit != null)) Lit(SettlementKinds.Make(b, CottageDress.Below(b, ground.Height)), new Vector3(CottageDress.Corner(b).x, b.floor, CottageDress.Corner(b).y), Quaternion.Euler(0f, b.Turn, 0f), b.mirrored);
        foreach (var (recipe, corner, turn) in plan.pieces) Lit(recipe, corner, Quaternion.Euler(0f, turn, 0f), false);
        Ground(eye);
        if (key.StartsWith("fjord")) Beyond();
        Water(eye);
        Scattered(eye);
        Blades(eye);
        Glows(eye, reach);
        if (key != HomeVillageMade.Key) return;
        var site = HomeVillageMade.Plan.site;
        int n = 0;
        foreach (var f in HomeVillageFolk.At(hour))
        {
            var foot = site.At(f.at.x, f.at.y);
            new FolkDrawn(Skin, foot.x * 7.3f + n++).Draw(new Vector3(foot.x, FloorAt(foot.x, foot.y) + f.up, foot.y), f.turn + site.Facing, f);
        }
    }

    void Glows(Vector2 eye, float reach)
    {
        var lamps = Skin("lamp glow", "", new Color(1f, 0.66f, 0.27f), 0f, true);
        var panes = Skin("window glow", "", new Color(1f, 0.6f, 0.25f), 0f, true);
        void Lit(KitRecipe r, Vector3 corner, Quaternion turn, float mirror)
        {
            foreach (var g in r.glows)
            {
                if (g.look == CityLooks.HomeFlameHigh) continue;
                var at = g.at;
                if (!float.IsNaN(mirror)) at.x = mirror - at.x;
                at = corner + turn * at;
                if (Vector2.Distance(eye, new Vector2(at.x, at.z)) > reach) continue;
                if (g.shape != SolidShape.Box) Ball(lamps, at, g.size * 0.62f, 8);
                else
                {
                    Vector3 up = Vector3.up * (g.size.y * 0.5f), side = turn * (g.size.x > g.size.z ? Vector3.right * (g.size.x * 0.5f) : Vector3.forward * (g.size.z * 0.5f)), n = Vector3.Cross(side, up).normalized;
                    panes.Face(at - side - up, at + side - up, at + side + up, n, n, n);
                    panes.Face(at - side - up, at + side + up, at - side + up, n, n, n);
                }
            }
        }
        foreach (var (recipe, corner, turn) in plan.pieces) Lit(recipe, corner, Quaternion.Euler(0f, turn, 0f), float.NaN);
        foreach (var h in plan.buildings)
            if (h.kit != null) Lit(SettlementKinds.Make(h, CottageDress.Below(h, ground.Height)), new Vector3(CottageDress.Corner(h).x, h.floor, CottageDress.Corner(h).y), Quaternion.Euler(0f, h.Turn, 0f), h.mirrored ? h.wide : float.NaN);
    }

    public Scene(ITestGround ground, KitMesh near, IEnumerable<GrownPalm> palms, IEnumerable<(Vector3 foot, float high, bool sitting, float turn, int seed)> people, Vector2 eye, Vector2 at, float reach, bool fromAbove)
    {
        this.ground = ground;
        built.Add(near);
        foreach (var p in palms) Palm(p);
        foreach (var p in people) Person(p.foot, p.high, p.sitting, p.turn, p.seed);
        var middle = Vector2.Lerp(eye, at, Mathf.Clamp01(1f - reach * 0.5f / Mathf.Max(1f, Vector2.Distance(eye, at))));
        float half = Mathf.Min(reach, 40f + Vector2.Distance(eye, at));
        lo = new Vector3(middle.x - half, -4f, middle.y - half);
        hi = new Vector3(middle.x + half, 45f, middle.y + half);
        Ground(fromAbove ? at : eye, fromAbove);
        Water(eye);
        if (!fromAbove) Turf(eye);
    }

    void Person(Vector3 foot, float high, bool sitting, float turn, int seed)
    {
        var skin = Skin($"skin {seed % 3}", "", new Color(0.42f, 0.27f, 0.17f) * (0.85f + 0.15f * (seed % 3)), 0.25f);
        var cloths = new[] { new Color(0.72f, 0.62f, 0.44f), new Color(0.55f, 0.25f, 0.16f), new Color(0.82f, 0.78f, 0.66f), new Color(0.3f, 0.36f, 0.4f) };
        var cloth = Skin($"cloth {seed % 4}", "", cloths[seed % 4], 0.05f);
        var hair = Skin("hair", "", new Color(0.1f, 0.08f, 0.07f), 0.2f);
        float s = high / 1.72f;
        var ahead = Quaternion.Euler(0f, turn, 0f) * Vector3.forward;
        var across = Quaternion.Euler(0f, turn, 0f) * Vector3.right;
        void Round(Plain p, Vector3 at, float wide, float tall) => Ball(p, foot + at * s, new Vector3(wide, tall, wide) * s, 10);
        float hip = sitting ? 0.18f : 0.86f;
        if (sitting) foreach (int k in new[] { -1, 1 }) Round(skin, ahead * 0.32f + across * (0.13f * k) + Vector3.up * 0.22f, 0.13f, 0.2f);
        else foreach (int k in new[] { -1, 1 }) Round(skin, across * (0.09f * k) + Vector3.up * 0.42f, 0.075f, 0.44f);
        Round(cloth, Vector3.up * (hip - (sitting ? 0f : 0.08f)), 0.18f, sitting ? 0.2f : 0.34f);
        Round(cloth, Vector3.up * (hip + 0.34f), 0.17f, 0.32f);
        foreach (int k in new[] { -1, 1 }) Round(skin, across * (0.23f * k) + ahead * 0.08f + Vector3.up * (hip + 0.3f), 0.055f, 0.28f);
        Round(skin, Vector3.up * (hip + 0.75f), 0.1f, 0.13f);
        Round(hair, Vector3.up * (hip + 0.79f) - ahead * 0.02f, 0.112f, 0.115f);
    }

    void Palm(GrownPalm p)
    {
        var way = Quaternion.Euler(0f, p.leanTurn, 0f) * Vector3.forward;
        Vector3 top = p.foot + Vector3.up * p.height + way * p.lean, bend = p.foot + Vector3.up * (p.height * 0.5f) + way * (p.lean * 0.3f);
        int seed = Mathf.RoundToInt(p.foot.x * 13f + p.foot.z * 7f);
        float U(int k, int n) => 0.5f + 0.5f * TestGround.Hash(seed, k * 9 + n, 9611);
        var bark = Shade("palm bark", "", new Color(0.5f, 0.43f, 0.34f) * (0.85f + 0.3f * U(0, 8)), 0.05f);
        void Stem(Vector3 a, Vector3 b, float wideA, float wideB)
        {
            for (int k = 0; k < 6; k++)
            {
                Vector3 D(int i) => new(Mathf.Cos(i * 1.0472f), 0f, Mathf.Sin(i * 1.0472f));
                Vector3 u = D(k), v = D(k + 1);
                bark.Face(a + u * wideA, a + v * wideA, b + v * wideB, u, v, v);
                bark.Face(a + u * wideA, b + v * wideB, b + u * wideB, u, v, u);
            }
        }
        Stem(p.foot, bend, 0.17f, 0.13f);
        Stem(bend, top, 0.13f, 0.1f);
        for (int k = 0; k < 15; k++)
        {
            float a = k * 137.5f + 20f * U(k, 1), up = k < 6 ? 38f + 22f * U(k, 2) : 2f + 26f * U(k, 2), lng = 1.5f + 0.5f * U(k, 3), tone = 0.8f + 0.45f * U(k, 4);
            var leaf = Shade("leaf", "", new Color(0.25f * tone, 0.36f * tone, 0.12f * tone), 0.12f, true);
            var last = top;
            float wide = 0.12f;
            for (int j = 0; j < 3; j++)
            {
                var turn = Quaternion.Euler(-(up - j * 34f), a, 0f);
                var next = last + turn * new Vector3(0f, 0f, lng);
                float then = j == 0 ? 0.5f : j == 1 ? 0.4f : 0.04f;
                Vector3 across = Quaternion.Euler(0f, a, 0f) * Vector3.right, sag = Vector3.down * 0.35f, n = (turn * Vector3.up + Vector3.up * 0.3f).normalized;
                foreach (int s in new[] { -1, 1 })
                {
                    Vector3 l0 = last + across * (s * wide) + sag * wide, l1 = next + across * (s * then) + sag * then;
                    leaf.Face(last, next, l1, n, n, n);
                    leaf.Face(last, l1, l0, n, n, n);
                }
                last = next;
                wide = then;
            }
        }
    }

    void Turf(Vector2 eye)
    {
        const float every = 0.17f, to = 30f;
        int n = Mathf.CeilToInt(to / every), ox = Mathf.FloorToInt(eye.x / every), oz = Mathf.FloorToInt(eye.y / every);
        for (int i = ox - n; i <= ox + n; i++)
            for (int j = oz - n; j <= oz + n; j++)
            {
                float u = 0.5f + 0.5f * TestGround.Hash(i, j, 9501), v = 0.5f + 0.5f * TestGround.Hash(i, j, 9502), x = (i + u) * every, z = (j + v) * every, d = Vector2.Distance(eye, new Vector2(x, z));
                if (d > to || u * 0.8f > 1.1f - d / to || x < 0f || z < 0f || x > ground.Size || z > ground.Size) continue;
                var look = TestGrounds.LookAt(ground, x, z);
                if (look.Grass < 0.55f + 0.4f * v) continue;
                float a = 6.283f * v, high = 0.1f + 0.16f * u, wide = 0.012f + d * 0.0009f;
                Vector3 side = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * wide, foot = new Vector3(x, ground.Height(x, z) - 0.01f, z), tip = foot + new Vector3(-side.z, 0f, side.x) * (4f * u) + Vector3.up * high;
                var c = Color.Lerp(ground.Palette.dry, ground.Palette.lush, u) * (1.05f + 0.3f * v);
                Shade("blade", "", c, 0.1f, true).Face(foot - side, foot + side, tip, Vector3.up, Vector3.up, Vector3.up);
            }
    }

    Plain Skin(string look, string paint, Color colour, float smoothness, bool twoSided = false)
    {
        if (!plain.TryGetValue(look, out var p)) plain[look] = p = new Plain { look = look, paint = paint, colour = colour, smoothness = smoothness, twoSided = twoSided };
        return p;
    }

    Plain Shade(string what, string paint, Color c, float smoothness, bool twoSided = false)
    {
        int R(float v) => Mathf.RoundToInt(Mathf.Clamp01(v) * Shades * 2f);
        int r = R(c.r), g = R(c.g), b = R(c.b);
        return Skin($"{what} {r} {g} {b}", paint, new Color(r / (Shades * 2f), g / (Shades * 2f), b / (Shades * 2f)), smoothness, twoSided);
    }

    void Ground(Vector2 eye, bool fromAbove = false)
    {
        var rings = fromAbove ? new (float from, float to, float step, float under)[] { (0f, 40f, 0.22f, 0f), (39.5f, 100f, 0.5f, 0.02f), (99f, 260f, 1.5f, 0.05f), (257f, 1200f, 5f, 0.15f) } : new (float from, float to, float step, float under)[] { (0f, 11f, 0.12f, 0f), (10.8f, 34f, 0.35f, 0.01f), (33f, 120f, 1f, 0.03f), (118f, 1200f, 4f, 0.15f), (1190f, 2300f, 15f, 0.6f) };
        foreach (var (from, to, step, under) in rings)
        {
            int i0 = Mathf.Max(0, Mathf.FloorToInt((eye.x - to) / step)), i1 = Mathf.Min(Mathf.FloorToInt(ground.Size / step) - 1, Mathf.CeilToInt((eye.x + to) / step));
            int j0 = Mathf.Max(0, Mathf.FloorToInt((eye.y - to) / step)), j1 = Mathf.Min(Mathf.FloorToInt(ground.Size / step) - 1, Mathf.CeilToInt((eye.y + to) / step));
            if (i1 < i0 || j1 < j0) continue;
            var heights = new float[i1 - i0 + 4, j1 - j0 + 4];
            _ = ground.Height(eye.x, eye.y);
            System.Threading.Tasks.Parallel.For(0, heights.GetLength(0), i =>
            {
                for (int j = 0; j < heights.GetLength(1); j++) heights[i, j] = ground.Height(Mathf.Clamp((i0 + i - 1) * step, 0f, ground.Size), Mathf.Clamp((j0 + j - 1) * step, 0f, ground.Size));
            });
            var colours = new Color[i1 - i0 + 1, j1 - j0 + 1];
            bool Laid(int i, int j)
            {
                float d = Vector2.Distance(eye, new Vector2((i + 0.5f) * step, (j + 0.5f) * step));
                return d >= from && d <= to && Mathf.Max(heights[i - i0 + 1, j - j0 + 1], heights[i - i0 + 2, j - j0 + 2]) > ground.Water - 1.5f;
            }
            System.Threading.Tasks.Parallel.For(i0, i1 + 1, i =>
            {
                for (int j = j0; j <= j1; j++)
                {
                    if (!Laid(i, j)) continue;
                    float x = (i + 0.5f) * step, z = (j + 0.5f) * step;
                    bool flats = ground.Palette.wet.g <= ground.Palette.wet.r && ground.Height(x, z) < ground.Water + 0.7f;
                    float jog = flats ? 0f : Mathf.Min(0.45f, step * 1.5f);
                    var c = ground.Palette.Of(TestGrounds.LookAt(ground, x + jog * TestGround.Hash(i, j, 9105), z + jog * TestGround.Hash(i, j, 9107)));
                    float grain = 1f + 0.1f * TestGround.Noise(x / 3f, z / 3f, 9101) + 0.08f * TestGround.Noise(x / 0.35f, z / 0.35f, 9102) + (flats ? 0.012f : 0.05f) * TestGround.Hash(i, j, 9103);
                    colours[i - i0, j - j0] = new Color(c.r * grain, c.g * grain, c.b * grain);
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
                    if (!Laid(i, j)) continue;
                    bool gleams = ground.Palette.wet.g <= ground.Palette.wet.r && heights[i - i0 + 1, j - j0 + 1] < ground.Water + 0.32f + 0.2f * TestGround.Noise(i * step / 2.5f, j * step / 2.5f, 9111);
                    var s = Shade(gleams ? "wet ground" : "ground", "Earth", colours[i - i0, j - j0], gleams ? 0.62f : 0.05f);
                    s.Face(P(i, j), P(i + 1, j), P(i + 1, j + 1), N(i, j), N(i + 1, j), N(i + 1, j + 1));
                    s.Face(P(i, j), P(i + 1, j + 1), P(i, j + 1), N(i, j), N(i + 1, j + 1), N(i, j + 1));
                }
        }
    }

    void Beyond()
    {
        const float step = 14f, west = -420f, east = 1330f, south = -1400f, north = 1840f;
        int w = Mathf.RoundToInt((east - west) / step), l = Mathf.RoundToInt((north - south) / step);
        var heights = new float[w + 1, l + 1];
        System.Threading.Tasks.Parallel.For(0, w + 1, i =>
        {
            for (int j = 0; j <= l; j++) heights[i, j] = FjordGround.Shape(west + i * step, south + j * step, out _) - 0.6f;
        });
        Vector3 P(int i, int j) => new(west + i * step, heights[i, j], south + j * step);
        var palette = ground.Palette;
        for (int i = 0; i < w; i++)
            for (int j = 0; j < l; j++)
            {
                Vector3 a = P(i, j), b = P(i + 1, j), c = P(i + 1, j + 1), d = P(i, j + 1);
                if (Mathf.Max(Mathf.Max(a.y, b.y), Mathf.Max(c.y, d.y)) < ground.Water - 1f) continue;
                if (a.x > 0f && c.x < ground.Size && a.z > 0f && c.z < ground.Size) continue;
                var n = Vector3.Cross(c - a, b - a).normalized;
                if (n.y < 0f) n = -n;
                float grain = 1f + 0.12f * TestGround.Hash(i, j, 9109);
                var col = Color.Lerp(palette.rock, Color.Lerp(palette.dry, palette.lush, 0.5f), Mathf.Clamp01((n.y - 0.62f) * 4f));
                var skin = Shade("ground", "Earth", new Color(col.r * grain, col.g * grain, col.b * grain), 0.05f);
                skin.Face(a, b, c, n, n, n);
                skin.Face(a, c, d, n, n, n);
            }
    }

    void Water(Vector2 eye)
    {
        var s = Skin("water", "", new Color(0.17f, 0.25f, 0.28f), 0.9f);
        foreach (var (from, to, step) in new[] { (0f, 66f, 0.5f), (57f, 1800f, 5f) })
        {
            int n = Mathf.CeilToInt(to / step), ox = Mathf.FloorToInt(eye.x / step), oz = Mathf.FloorToInt(eye.y / step);
            Vector3 P(int i, int j) => new(i * step, ground.Water - (step > 1f ? 0.03f : 0f), j * step);
            Vector3 N(int i, int j)
            {
                float x = i * step, z = j * step, d = Vector2.Distance(eye, new Vector2(x, z)), calm = 0.035f / (1f + d / 60f) * Mathf.Clamp01(1.4f - d / 180f);
                float a = Mathf.Cos(x * 1.9f + z * 0.7f + 2f * TestGround.Noise(x / 6f, z / 6f, 9201)), b = Mathf.Cos(z * 2.3f - x * 0.6f + 2f * TestGround.Noise(x / 5f, z / 5f, 9203));
                return new Vector3(a * calm, 1f, b * calm).normalized;
            }
            for (int i = ox - n; i <= ox + n; i++)
                for (int j = oz - n; j <= oz + n; j++)
                {
                    float x = (i + 0.5f) * step, z = (j + 0.5f) * step, d = Vector2.Distance(eye, new Vector2(x, z));
                    if (d < from || d > to) continue;
                    if (x > 0f && z > 0f && x < ground.Size && z < ground.Size && step < 1f && ground.Height(x, z) > ground.Water + 0.6f) continue;
                    s.Face(P(i, j), P(i + 1, j), P(i + 1, j + 1), N(i, j), N(i + 1, j), N(i + 1, j + 1));
                    s.Face(P(i, j), P(i + 1, j + 1), P(i, j + 1), N(i, j), N(i + 1, j + 1), N(i, j + 1));
                    for (int k = s.deeps.Count; k < s.vertices.Count; k++) s.deeps.Add(Deep(s.vertices[k].x, s.vertices[k].z));
                }
        }
    }

    float Deep(float x, float z) => x < 0f || z < 0f || x > ground.Size || z > ground.Size ? 9f : ground.Water - ground.Height(x, z);

    void Scattered(Vector2 eye)
    {
        var scatter = ground.Scatter();
        var r = new KitRecipe("plain", "scatter", BuildingRole.Street, true, 1f, 1f, 1);
        string[] looks = { CityLooks.Damp, CityLooks.Dulled, CityLooks.Rubble };
        int n = 0;
        foreach (var s in scatter.stones)
        {
            float d = Vector2.Distance(eye, new Vector2(s.at.x, s.at.z));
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
            float far = Vector2.Distance(eye, new Vector2(t.foot.x, t.foot.z));
            if (far > (t.species == TestSpecies.Breadfruit ? 1500f : 700f) || t.kind is TestTreeKind.Log or TestTreeKind.Mat) continue;
            Tree(t, far);
        }
        if (wood.near.Count == 0) return;
        var limbs = new KitMesh();
        limbs.Add(wood, Vector3.zero, Quaternion.identity);
        built.Add(limbs);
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

    static float Of(float lo, float hi, int k, TestTree t, int salt) => Mathf.Lerp(lo, hi, 0.5f + 0.5f * TestGround.Hash(k, Mathf.RoundToInt(t.foot.x * 11f + t.foot.z * 5f), salt));

    readonly KitRecipe wood = new("plain", "mangroves", BuildingRole.Street, true, 1f, 1f, 1);

    void Limb(Vector3 a, Vector3 b, float thick)
    {
        var d = b - a;
        wood.near.Add(new KitSolid(SolidShape.Round, d.magnitude > 0f && thick > 0.1f ? "stilt.mangrove" : "stilt.blackwood", -1, (a + b) * 0.5f, new Vector3(thick, d.magnitude * 1.04f, thick), Quaternion.FromToRotation(Vector3.up, d.normalized), 0));
    }

    void Mangrove(TestTree t, float far)
    {
        var pal = FloraPalette.Of(FloraKind.RedMangrove);
        float high = t.height;
        Color Lit(float light) { var c = pal.Leaf(light); return new Color(FloraPalette.Srgb(c.r), FloraPalette.Srgb(c.g), FloraPalette.Srgb(c.b)); }
        var top = t.foot + Vector3.up * (high * 0.42f) + new Vector3(Of(-0.4f, 0.4f, 1, t, 9501), 0f, Of(-0.4f, 0.4f, 2, t, 9501));
        if (far < 230f)
        {
            Limb(t.foot + Vector3.up * (high * 0.13f), top, t.girth * 1.25f);
            int roots = far < 90f ? 9 : 5;
            for (int k = 0; k < roots; k++)
            {
                float a = 6.283f * (k + Of(0f, 0.8f, k, t, 9503)) / roots, reach = high * Of(0.13f, 0.3f, k, t, 9505), from = high * Of(0.1f, 0.27f, k, t, 9507);
                var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                Vector3 p0 = t.foot + Vector3.up * from, p1 = p0 + way * (reach * 0.6f) + Vector3.down * (from * 0.18f), p2 = t.foot + way * reach;
                p2.y = Mathf.Min(p2.y, ground.Height(p2.x, p2.z)) - 0.15f;
                Limb(p0, p1, t.girth * 0.42f);
                Limb(p1, p2, t.girth * 0.36f);
            }
            for (int k = 0; k < 4; k++)
            {
                float a = 1.6f * k + t.turn;
                Limb(top + Vector3.down * 0.2f, top + new Vector3(Mathf.Cos(a) * t.crown * 0.27f, high * 0.22f, Mathf.Sin(a) * t.crown * 0.27f), t.girth * 0.55f);
            }
        }
        int heads = far < 230f ? 7 : 4, leaves = far < 45f ? 420 : far < 110f ? 150 : far < 230f ? 54 : 26;
        float leaf = t.crown * (far < 45f ? 0.026f : far < 110f ? 0.044f : far < 230f ? 0.075f : 0.15f);
        for (int k = 0; k < heads; k++)
        {
            float a = 2.4f * k + t.turn, off = t.crown * (k == 0 ? 0f : 0.3f), up = high * (k == 0 ? 0.8f : Of(0.5f, 0.72f, k, t, 9509));
            var at = t.foot + new Vector3(Mathf.Cos(a) * off, up, Mathf.Sin(a) * off);
            var size = new Vector3(t.crown * Of(0.2f, 0.3f, k, t, 9511), high * Of(0.11f, 0.17f, k, t, 9513), t.crown * Of(0.2f, 0.3f, k + 9, t, 9511));
            if (far >= 30f) Ball(Shade("mangrove heart", "", Lit(0.12f), 0.05f), at, size * (far < 110f ? 0.7f : 0.86f), far < 110f ? 8 : 6);
            for (int j = 0; j < 3; j++) Leaves(Shade("mangrove leaf", "", Lit(Mathf.Clamp01(0.2f + 0.25f * j + 0.12f * t.tone)), 0.18f, true), at + Vector3.up * (size.y * 0.13f * (j - 1)), size * (1f + 0.04f * j), leaves / 3, leaf, 100 * k + 31 * j);
        }
    }

    void Breadfruit(TestTree t, float far)
    {
        int heads = far < 200f ? 6 : far < 600f ? 3 : 1;
        float light = 0.75f + 0.5f * t.tone;
        for (int k = 0; k < heads; k++)
        {
            float a = 2.4f * k + t.turn, off = heads == 1 ? 0f : t.crown * 0.24f;
            var at = t.foot + new Vector3(Mathf.Cos(a) * off, t.height * (heads == 1 ? 0.62f : Of(0.52f, 0.78f, k, t, 9611)), Mathf.Sin(a) * off);
            var size = new Vector3(t.crown, t.height * 0.5f, t.crown) * (heads == 1 ? 0.62f : 0.36f);
            var c = Shade("canopy", "", new Color(0.13f * light, 0.27f * light, 0.08f * light), 0.05f, true);
            Ball(c, at, size, far < 200f ? 10 : 6);
            if (far < 200f) Leaves(Shade("leaf", "", new Color(0.2f * light, 0.37f * light, 0.11f * light), 0.1f, true), at, size * 1.06f, far < 90f ? 420 : 110, far < 90f ? 0.2f : 0.42f, 700 * k);
        }
        if (far < 200f) Tapered(Skin("bark", "", new Color(0.62f, 0.6f, 0.55f), 0.05f), t.foot, t.foot + Vector3.up * (t.height * 0.6f), Mathf.Max(0.12f, t.girth * 0.5f), 0.1f, 7);
    }

    void Palm(TestTree t, float far)
    {
        var way = new Vector3(Mathf.Sin(t.turn * Mathf.Deg2Rad), 0f, Mathf.Cos(t.turn * Mathf.Deg2Rad));
        Vector3 On(float s) => t.foot + way * (t.lean * (1f - (1f - s) * (1f - s))) + Vector3.up * (t.height * s);
        var bark = Skin("palm bark", "", new Color(0.56f, 0.49f, 0.4f), 0.05f);
        int parts = far < 60f ? 9 : far < 200f ? 5 : 2;
        for (int k = 0; k < parts; k++)
        {
            float a = (float)k / parts, b = (k + 1f) / parts, round = 0.15f + 0.012f * t.height;
            Tapered(bark, On(a), On(b), round * (1.35f - 0.75f * Mathf.Sqrt(a)), round * (1.35f - 0.75f * Mathf.Sqrt(b)) * (far < 60f ? 0.92f : 1f), far < 60f ? 9 : 5);
        }
        var top = On(1f);
        int fronds = far < 200f ? 19 : 11, pairs = far < 60f ? 20 : far < 200f ? 9 : 4;
        for (int f = 0; f < fronds; f++)
        {
            float a = 6.283f * (f * 0.382f) + t.tone, up = Mathf.Lerp(1.25f, -0.35f, (float)f / fronds), reach = t.crown * Of(0.95f, 1.2f, f, t, 9621);
            var out_ = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            var side = new Vector3(-out_.z, 0f, out_.x);
            Vector3 Rib(float s) => top + out_ * (reach * (s - 0.16f * s * s)) + Vector3.up * (reach * (up * s * 0.62f - 0.86f * s * s));
            float young = Mathf.Clamp01(1f - (float)f / fronds), light = 0.8f + 0.35f * young;
            var green = f > fronds - 3 ? new Color(0.5f, 0.4f, 0.2f) : new Color(0.24f * light, 0.42f * light, 0.12f * light);
            var s0 = Shade("frond", "", green, 0.22f, true);
            for (int k = 0; k < pairs; k++)
            {
                float s = 0.1f + 0.9f * k / pairs, wide = reach * 0.27f * Mathf.Sin(Mathf.PI * Mathf.Pow(Mathf.Min(1f, s * 0.95f + 0.04f), 0.8f)) + 0.05f, each = 0.9f / pairs;
                Vector3 p = Rib(s), q = Rib(s + each * 0.75f), n = Vector3.Cross(q - p, side).normalized;
                if (n.y < 0f) n = -n;
                foreach (float e in new[] { -1f, 1f })
                {
                    var tip = p + side * (e * wide) + (q - p).normalized * (wide * 0.55f) + Vector3.down * (wide * 0.42f);
                    s0.Face(p, q, tip, (n + side * (e * 0.35f)).normalized, (n + side * (e * 0.35f)).normalized, (n + side * (e * 0.6f)).normalized);
                }
                if (far < 60f) Tapered(Shade("rib", "", new Color(0.5f, 0.5f, 0.22f), 0.2f), p, Rib(s + each), 0.028f, 0.02f, 4);
            }
        }
        if (far < 120f && t.height > 5f)
            for (int k = 0; k < 4; k++) Ball(Skin("coconut", "", new Color(0.42f, 0.36f, 0.16f), 0.2f), top + new Vector3(Mathf.Cos(1.7f * k), -0.75f, Mathf.Sin(1.7f * k)) * 0.24f, Vector3.one * 0.14f, 6);
    }

    public static void Tapered(Plain s, Vector3 a, Vector3 b, float ra, float rb, int sides)
    {
        var y = (b - a).normalized;
        var x = Vector3.Cross(y, Mathf.Abs(y.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
        var z = Vector3.Cross(x, y);
        for (int i = 0; i < sides; i++)
        {
            float p = 6.2832f * i / sides, q = 6.2832f * (i + 1f) / sides;
            Vector3 np = x * Mathf.Cos(p) + z * Mathf.Sin(p), nq = x * Mathf.Cos(q) + z * Mathf.Sin(q);
            s.Face(a + np * ra, b + np * rb, b + nq * rb, np, np, nq);
            s.Face(a + np * ra, b + nq * rb, a + nq * ra, np, nq, nq);
        }
    }

    void Tree(TestTree t, float far)
    {
        if (t.species == TestSpecies.Mangrove)
        {
            Mangrove(t, far);
            return;
        }
        if (t.species == TestSpecies.Palm)
        {
            Palm(t, far);
            return;
        }
        if (t.species == TestSpecies.Breadfruit)
        {
            Breadfruit(t, far);
            return;
        }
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

    void Blades(Vector2 eye)
    {
        var palette = ground.Palette;
        foreach (var b in TestGroundBlades.Around(eye, BladesTo))
        {
            float a = b.turn * Mathf.Deg2Rad;
            Vector3 side = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)), lean = new Vector3(-side.z, 0f, side.x) * (b.high * b.lean);
            var c = Color.Lerp(palette.dry, palette.lush, b.lush);
            float light = 1.15f + 0.25f * TestGround.Hash(Mathf.RoundToInt(b.foot.x * 31f), Mathf.RoundToInt(b.foot.z * 31f), 9401);
            var s = Shade("blade", "", new Color(c.r * light, c.g * light, c.b * light), 0.1f, true);
            Vector3 up = Vector3.up;
            s.Face(b.foot - side * b.wide * 0.5f, b.foot + side * b.wide * 0.5f, b.foot + lean + up * b.high, up, up, up);
        }
    }

    public float FloorAt(float x, float z) => Mathf.Max(plan.DeckAt(new Vector2(x, z)), x < 0f || z < 0f || x > ground.Size || z > ground.Size ? ground.Water : Mathf.Max(ground.Water, ground.Height(x, z)));
}
