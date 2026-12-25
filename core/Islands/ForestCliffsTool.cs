// The forest island's cliffs' pictures (C184): forest-cliffs <folder> [seed] makes the island, runs its cliffs' model (ForestCliffs) and draws slices.png (sections through the weather cliff where it is most undercut, at its deepest cave, a gully, a dyke and two plain places, and one through the waterfall's step, coloured by bed, the height map's ground as a yellow line, the sea blue), plan.png (the weather cliff from above: how far each place's foot is cut under its face, caves red, the platform and talus by depth) and views.png (the field itself sphere-traced and lit: from a boat at 50, 200 and 800 m at noon and in a low sun, under the overhang, and behind the waterfall), and prints the model's numbers and cost.
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class ForestCliffsTool
{
    const int SliceW = 330, SliceH = 300, ViewW = 560, ViewH = 360, Gap = 6;

    public static int Run(string[] args)
    {
        string folder = args.Length > 1 ? args[1] : "forest-cliffs";
        int seed = args.Length > 2 ? int.Parse(args[2]) : 1;
        Directory.CreateDirectory(folder);
        var plan = IslandPlan.MakeForest(seed, IslandPlan.MakeKeptHome(seed));
        var timer = Stopwatch.StartNew();
        var cliffs = ForestCliffs.Of(plan);
        Console.WriteLine($"seed {seed}: made in {timer.ElapsedMilliseconds} ms: sea {cliffs.seaSteps} steps, falls {cliffs.fallsSteps}; the face {cliffs.sea.frame.length:0} m long, {cliffs.sea.blocks.Count} fallen blocks, {cliffs.sea.cuts.Count} arches or stacks, {cliffs.beds.beds.Count} beds");
        float meanMid = 0f, meanOld = 0f;
        int counted = 0;
        for (int i = 0; i < cliffs.sea.ns; i++)
            if (cliffs.sea.weight[i] > 0.99f)
            {
                meanMid += cliffs.sea.MidFront(i);
                meanOld += cliffs.sea.oldReach[i];
                counted++;
            }
        Console.WriteLine($"  the face's middle {meanMid / counted:0.0} m out (from {meanOld / counted:0.0}), still cut at {cliffs.sea.active.Count(a => a)} of {cliffs.sea.ns}");
        Console.WriteLine($"  falls: area {cliffs.fallsArea:0} m2, drop {plan.tall.FallsDrop:0.0} m, recess {cliffs.recessDepth:0.0} m deep (wanted {cliffs.recessWanted:0.0}), bench {cliffs.beds.bench:0.0}, roof {cliffs.beds.recessTop:0.0}, cap top {cliffs.beds.capTop:0.0}");
        var sea = cliffs.sea;
        int deepest = 0, cave = 0, gully = 0;
        float most = 0f, caveMost = 0f;
        for (int i = 0; i < sea.ns; i++)
        {
            if (sea.weight[i] < 0.9f) continue;
            float u = sea.Undercut(i);
            bool plain = sea.hardness[i] <= 1f && sea.weak[i] < 1.5f && i > sea.ns / 4 && i < sea.ns * 3 / 4;
            if (plain && u > most)
            {
                most = u;
                deepest = i;
            }
            float back = Neighbours(sea, i) - sea.FrontAt(i, sea.RowOf(1f));
            if (sea.weak[i] > 1.5f && back > caveMost)
            {
                caveMost = back;
                cave = i;
            }
            if (sea.lipArea[i] > sea.lipArea[gully]) gully = i;
        }
        Console.WriteLine($"  most undercut {most:0.0} m at {deepest * CliffFace.Ds:0} m; deepest cave {caveMost:0.0} m behind its neighbours at {cave * CliffFace.Ds:0} m; largest gully {sea.lipArea[gully]:0} m2 at {gully * CliffFace.Ds:0} m");
        foreach (var bed in cliffs.beds.beds.Where(b => b.top > -10f && b.bottom < 120f)) Console.Write($"{bed.kind} {bed.bottom:0.0}-{bed.top:0.0}; ");
        Console.WriteLine();
        float dykeAt = sea.dykes.Count > 0 ? sea.dykes[0].s : sea.frame.length * 0.3f;
        var at = new[] { (deepest * CliffFace.Ds, "most undercut"), (cave * CliffFace.Ds, "deepest cave"), (gully * CliffFace.Ds, "gully"), (dykeAt, "dyke"), (sea.frame.length * 0.4f, "plain"), (sea.frame.length * 0.62f, "plain") };
        Slices(cliffs, plan, at, Path.Combine(folder, "slices.png"));
        Plan(cliffs, Path.Combine(folder, "plan.png"));
        Views(cliffs, plan, deepest * CliffFace.Ds, Path.Combine(folder, "views.png"));
        Console.WriteLine($"done in {timer.Elapsed.TotalSeconds:0.0} s");
        return 0;
    }

    static float Neighbours(CliffFace sea, int i)
    {
        float sum = 0f;
        int n = 0;
        for (int j = i - 40; j <= i + 40; j += 4)
        {
            if (j < 0 || j >= sea.ns || Math.Abs(j - i) < 16) continue;
            sum += sea.FrontAt(j, sea.RowOf(1f));
            n++;
        }
        return n > 0 ? sum / n : 0f;
    }

    static Color BedColour(CliffBedKind kind) => kind switch
    {
        CliffBedKind.Colonnade => new Color(0.13f, 0.13f, 0.14f),
        CliffBedKind.Entablature => new Color(0.17f, 0.17f, 0.19f),
        CliffBedKind.Sheeted => new Color(0.21f, 0.2f, 0.2f),
        CliffBedKind.Scoria => new Color(0.3f, 0.16f, 0.12f),
        CliffBedKind.Bole => new Color(0.42f, 0.17f, 0.11f),
        _ => new Color(0.4f, 0.32f, 0.2f),
    };

    static void Slices(ForestCliffs cliffs, IslandPlan plan, (float s, string name)[] at, string path)
    {
        int cols = 4, rows = 2;
        var picture = new Picture(cols * SliceW + (cols + 1) * Gap, rows * SliceH + (rows + 1) * Gap);
        Fill(picture, 0.1f);
        var sea = cliffs.sea;
        for (int p = 0; p < at.Length + 1; p++)
        {
            int ox = Gap + (p % cols) * (SliceW + Gap), oy = Gap + (p / cols) * (SliceH + Gap);
            bool fallsCut = p == at.Length;
            var frame = fallsCut ? cliffs.falls.frame : sea.frame;
            float s = fallsCut ? ForestCliffs.FallsReach : at[p].s;
            float n0 = fallsCut ? -12f : -40f, n1 = fallsCut ? 10f : 70f, z0 = fallsCut ? plan.tall.fallsLow - 3f : -12f, z1 = fallsCut ? plan.tall.fallsHigh + 3f : 90f;
            Parallel.For(0, SliceH, j =>
            {
                float z = z1 - (z1 - z0) * j / (SliceH - 1f);
                for (int i = 0; i < SliceW; i++)
                {
                    float n = n0 + (n1 - n0) * i / (SliceW - 1f);
                    var xz = frame.World(s, n);
                    var local = new Vector3(xz.x, z, xz.y);
                    float d = cliffs.Distance(local);
                    Color c;
                    if (d < 0f) c = BedColour(cliffs.BedAt(local).kind) * (cliffs.BedAt(local).flow % 2 == 0 ? 1f : 0.88f);
                    else if (z < 0f) c = new Color(0.16f, 0.3f, 0.42f);
                    else c = new Color(0.78f, 0.84f, 0.9f);
                    float h = plan.Height(xz + cliffs.centre);
                    if (Mathf.Abs(z - h) < (z1 - z0) / SliceH * 0.8f) c = new Color(0.95f, 0.85f, 0.2f);
                    picture.Set(ox + i, oy + j, c.r, c.g, c.b);
                }
            });
            picture.Number(ox + 4, oy + 4, p, 2);
        }
        picture.Save(path);
    }

    static void Plan(ForestCliffs cliffs, string path)
    {
        var sea = cliffs.sea;
        int w = Mathf.Min(sea.ns, 2400), h = 220;
        var picture = new Picture(w, h);
        for (int x = 0; x < w; x++)
        {
            int i = x * sea.ns / w;
            float s = i * CliffFace.Ds;
            for (int y = 0; y < h; y++)
            {
                float n = 70f - y * 110f / h;
                float toe = sea.FrontAt(i, sea.RowOf(1f)), mid = sea.MidFront(i);
                Color c;
                if (n < toe && n < mid) c = new Color(0.3f, 0.3f, 0.3f) * (0.7f + 0.3f * Mathf.Clamp01((sea.TopAt(s, n) - 30f) / 60f));
                else if (n < mid) c = new Color(0.85f, 0.2f, 0.15f);
                else if (n < toe) c = new Color(0.5f, 0.45f, 0.4f);
                else
                {
                    float f = sea.FloorAt(s, n);
                    c = f > 0f ? new Color(0.62f, 0.56f, 0.45f) : Color.Lerp(new Color(0.4f, 0.65f, 0.7f), new Color(0.08f, 0.18f, 0.32f), Mathf.Clamp01(-f / 30f));
                }
                if (sea.lipArea[i] > 0f && n < toe && n > toe - 3f) c = new Color(0.2f, 0.5f, 1f);
                picture.Set(x, y, c.r, c.g, c.b);
            }
        }
        picture.Save(path);
    }

    sealed class Light
    {
        public Vector3 sun;
        public Color colour, sky, ground;
    }

    static readonly Light Noon = new() { sun = new Vector3(0.3f, 0.85f, 0.42f).normalized, colour = new Color(1f, 0.96f, 0.9f) * 1.9f, sky = new Color(0.5f, 0.62f, 0.8f) * 0.55f, ground = new Color(0.25f, 0.24f, 0.22f) * 0.4f };
    static readonly Light Low = new() { sun = new Vector3(0.6f, 0.14f, 0.79f).normalized, colour = new Color(1f, 0.7f, 0.45f) * 2f, sky = new Color(0.55f, 0.55f, 0.65f) * 0.45f, ground = new Color(0.25f, 0.2f, 0.18f) * 0.35f };

    static void Views(ForestCliffs cliffs, IslandPlan plan, float sAt, string path)
    {
        var sea = cliffs.sea;
        var foot = sea.frame.World(sAt, 0f);
        var outward = sea.frame.Out(sAt);
        var along = sea.frame.Along(sAt);
        var t = plan.tall;
        var step = t.Pool + t.FallsWay * TallLand.PoolBack - plan.centre;
        var views = new (Vector3 eye, Vector3 look, float fov, Light light)[]
        {
            (Eye(foot + outward * 50f, 3f), new Vector3(foot.x, 18f, foot.y), 70f, Noon),
            (Eye(foot + outward * 200f, 3f), new Vector3(foot.x, 25f, foot.y), 50f, Noon),
            (Eye(foot + outward * 800f, 3f), new Vector3(foot.x, 30f, foot.y), 30f, Noon),
            (Eye(foot + outward * 50f + along * 25f, 3f), new Vector3(foot.x, 12f, foot.y), 70f, Low),
            (Eye(foot + outward * 200f - along * 60f, 3f), new Vector3(foot.x, 20f, foot.y), 50f, Low),
            (Eye(foot + outward * 6f - along * 3f, 1.2f), new Vector3(foot.x - outward.x * 4f + along.x * 10f, 6f, foot.y - outward.y * 4f + along.y * 10f), 85f, Noon),
            (Eye(step - t.FallsWay * 26f + new Vector2(-t.FallsWay.y, t.FallsWay.x) * 6f, t.fallsLow + 4f), new Vector3(step.x, cliffs.beds.bench + 6f, step.y), 65f, Noon),
            (Eye(step + t.FallsWay * 3.2f - new Vector2(-t.FallsWay.y, t.FallsWay.x) * 6f, cliffs.beds.bench + 1.6f), new Vector3(step.x - t.FallsWay.x * 2f + -t.FallsWay.y * 6f, cliffs.beds.bench + 1.4f, step.y - t.FallsWay.y * 2f + t.FallsWay.x * 6f), 95f, Noon),
        };
        int cols = 3, rows = (views.Length + cols - 1) / cols;
        var picture = new Picture(cols * ViewW + (cols + 1) * Gap, rows * ViewH + (rows + 1) * Gap);
        Fill(picture, 0.1f);
        for (int v = 0; v < views.Length; v++)
        {
            int ox = Gap + (v % cols) * (ViewW + Gap), oy = Gap + (v / cols) * (ViewH + Gap);
            var (eye, look, fov, light) = views[v];
            Curtain = v >= 6 ? new Sheet(plan, cliffs) : null;
            Draw(cliffs, picture, ox, oy, eye, look, fov, light);
            picture.Number(ox + 4, oy + 4, v, 2);
        }
        picture.Save(path);
    }

    static Vector3 Eye(Vector2 xz, float y) => new(xz.x, y, xz.y);

    static Sheet Curtain;

    sealed class Sheet
    {
        readonly Vector2 lip, down, across;
        readonly float lipY, pool;
        readonly IslandPlan plan;

        public Sheet(IslandPlan plan, ForestCliffs cliffs)
        {
            this.plan = plan;
            var t = plan.tall;
            var step = t.Pool + t.FallsWay * TallLand.PoolBack - plan.centre;
            down = -t.FallsWay;
            across = new Vector2(-down.y, down.x);
            lip = step - down * 0.9f;
            lipY = t.fallsHigh - TallLand.StreamCut + TallLand.StreamDeep;
            pool = t.poolLevel;
        }

        public float Water(Vector3 p)
        {
            var xz = new Vector2(p.x, p.z);
            if (plan.tall.InPool(xz + plan.centre) && p.y < pool) return 0f;
            var d = xz - lip;
            float x = Vector2.Dot(d, down), q = Mathf.Abs(Vector2.Dot(d, across));
            if (x < -0.5f || p.y > lipY + 0.3f || p.y < pool) return 9f;
            float fall = Mathf.Max(0f, x / FallsShape.LipSpeed);
            float y = lipY - 0.5f * FallsShape.Gravity * fall * fall;
            float wide = Mathf.Lerp(FallsShape.LipWide, FallsShape.FootWide, Mathf.Clamp01((lipY - p.y) / (lipY - pool)));
            return Mathf.Max(Mathf.Abs(p.y - y) * 0.2f, q - wide);
        }
    }

    static void Fill(Picture p, float g)
    {
        for (int j = 0; j < p.height; j++)
            for (int i = 0; i < p.width; i++) p.Set(i, j, g, g, g);
    }

    static void Draw(ForestCliffs cliffs, Picture picture, int ox, int oy, Vector3 eye, Vector3 look, float fov, Light light)
    {
        var forward = (look - eye).normalized;
        var right = Vector3.Cross(Vector3.up, forward).normalized;
        var up = Vector3.Cross(forward, right);
        float tan = Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad);
        float fine = eye.y > 5f ? 0.25f : 0.8f;
        Parallel.For(0, ViewH, j =>
        {
            Fine = fine;
            for (int i = 0; i < ViewW; i++)
            {
                float u = (2f * (i + 0.5f) / ViewW - 1f) * tan, v = (1f - 2f * (j + 0.5f) / ViewH) * tan * ViewH / ViewW;
                var ray = (forward + right * u + up * v).normalized;
                var c = Shade(cliffs, eye, ray, light);
                picture.Set(ox + i, oy + j, Tone(c.r), Tone(c.g), Tone(c.b));
            }
        });
    }

    static float Tone(float x) => Mathf.Pow(Mathf.Clamp01(x / (1f + x) * 1.35f), 1f / 2.2f);

    static Color Sky(Vector3 ray, Light light) => Color.Lerp(new Color(0.75f, 0.8f, 0.86f), new Color(0.35f, 0.5f, 0.75f), Mathf.Clamp01(ray.y * 2.5f)) * 1.2f;

    static Color Shade(ForestCliffs cliffs, Vector3 eye, Vector3 ray, Light light)
    {
        float far = 2000f, water = ray.y < 0f ? -eye.y / ray.y : far;
        float t = March(cliffs, eye, ray, Mathf.Min(far, water), out bool hit);
        float veil = Curtain != null ? Veil(eye, ray, hit ? t : Mathf.Min(far, water)) : -1f;
        if (veil >= 0f)
        {
            var behind = Behind(cliffs, eye, ray, light, t, hit, water, far);
            return Color.Lerp(behind, new Color(0.85f, 0.9f, 0.95f) * 1.3f, 0.6f);
        }
        return Behind(cliffs, eye, ray, light, t, hit, water, far);
    }

    static float Veil(Vector3 eye, Vector3 ray, float limit)
    {
        for (float s = 0.2f; s < Mathf.Min(limit, 80f); s += 0.1f)
            if (Curtain.Water(eye + ray * s) < 0.08f) return s;
        return -1f;
    }

    static Color Behind(ForestCliffs cliffs, Vector3 eye, Vector3 ray, Light light, float t, bool hit, float water, float far)
    {
        if (!hit)
        {
            if (water < far)
            {
                var sky = Sky(new Vector3(ray.x, -ray.y, ray.z), light);
                float fres = 0.04f + 0.96f * Mathf.Pow(1f - Mathf.Abs(ray.y), 5f);
                return Color.Lerp(new Color(0.03f, 0.08f, 0.12f), sky * 0.7f, fres * 0.45f);
            }
            return Sky(ray, light);
        }
        var p = eye + ray * t;
        var nrm = Normal(cliffs, p);
        var bed = cliffs.BedAt(p);
        var albedo = BedColour(bed.kind) * (bed.flow % 2 == 0 ? 1f : 0.9f);
        if (nrm.y > 0.75f && p.y > 3f && !cliffs.InZone(new Vector2(p.x, p.z))) albedo = new Color(0.22f, 0.3f, 0.14f);
        if (p.y < 1.5f && p.y > -0.5f) albedo *= 0.6f;
        float sunLit = Mathf.Max(0f, Vector3.Dot(nrm, light.sun));
        if (sunLit > 0f) sunLit *= Shadow(cliffs, p + nrm * 0.1f, light.sun);
        float ao = Occlusion(cliffs, p, nrm);
        var lit = Add(light.colour * sunLit, Add(light.sky * (0.5f + 0.5f * nrm.y), light.ground * (0.5f - 0.5f * nrm.y)) * ao);
        var c = new Color(albedo.r * lit.r, albedo.g * lit.g, albedo.b * lit.b);
        if (p.y < 0f) c = Color.Lerp(c, new Color(0.03f, 0.08f, 0.12f), Mathf.Clamp01(-p.y / 3f));
        float haze = 1f - Mathf.Exp(-t / 3500f);
        return Color.Lerp(c, new Color(0.7f, 0.76f, 0.84f), haze);
    }

    static Color Add(Color a, Color b) => new(a.r + b.r, a.g + b.g, a.b + b.b);

    [ThreadStatic] static float Fine;

    static float March(ForestCliffs cliffs, Vector3 eye, Vector3 ray, float limit, out bool hit)
    {
        float t = 0.05f, before = 0f;
        for (int k = 0; k < 1500 && t < limit; k++)
        {
            float d = cliffs.Distance(eye + ray * t);
            if (d < 0.005f + t * 0.0008f)
            {
                hit = true;
                if (d >= 0f) return t;
                float lo = before, hi = t;
                for (int b = 0; b < 14; b++)
                {
                    float mid = 0.5f * (lo + hi);
                    if (cliffs.Distance(eye + ray * mid) > 0f) lo = mid;
                    else hi = mid;
                }
                return lo;
            }
            before = t;
            float stride = d * 0.8f;
            if (d < 40f) stride = Mathf.Min(stride, Fine + t * 0.004f);
            t += Mathf.Max(stride, 0.01f + t * 0.0005f);
        }
        hit = false;
        return t;
    }

    static Vector3 Normal(ForestCliffs cliffs, Vector3 p)
    {
        const float e = 0.06f;
        float dx = cliffs.Distance(p + new Vector3(e, 0f, 0f)) - cliffs.Distance(p - new Vector3(e, 0f, 0f));
        float dy = cliffs.Distance(p + new Vector3(0f, e, 0f)) - cliffs.Distance(p - new Vector3(0f, e, 0f));
        float dz = cliffs.Distance(p + new Vector3(0f, 0f, e)) - cliffs.Distance(p - new Vector3(0f, 0f, e));
        return new Vector3(dx, dy, dz).normalized;
    }

    static float Shadow(ForestCliffs cliffs, Vector3 p, Vector3 sun)
    {
        float t = 0.1f, light = 1f;
        for (int k = 0; k < 120 && t < 300f; k++)
        {
            float d = cliffs.Distance(p + sun * t);
            if (d < 0.01f) return 0f;
            light = Mathf.Min(light, 8f * d / t);
            t += Mathf.Clamp(d * 0.8f, 0.05f, 2f);
        }
        return Mathf.Clamp01(light);
    }

    static float Occlusion(ForestCliffs cliffs, Vector3 p, Vector3 n)
    {
        float o = 0f, w = 1f;
        for (int k = 1; k <= 5; k++)
        {
            float h = 0.4f * k;
            o += w * (h - cliffs.Distance(p + n * h));
            w *= 0.6f;
        }
        return Mathf.Clamp01(1f - 0.35f * o);
    }
}
