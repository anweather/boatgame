// The cliff relief's pictures (C171): cliff-relief <folder> [seed] draws, for each rock kind (bedded, granite, basalt), <rock>.png: a 1 km sea cliff 40 m high seen square-on from a boat's eye 3 m up at 50, 200 and 800 m, at noon (the first two rows) and in a low sun (the last two), both raking from the left, beside a plain drawing of the user's reading; the first row of each as the game draws shade (the sun's shadows only at 50 m, the face's own shading at every distance), the second (a yellow dot) with the sun's shade read from the relief function in eight steps at every distance, as a painted face could; and relief.png, each rock's depth over 200 m of its face with a section through it; and prints each face's clefts, ledges, blocks and the time.
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class CliffReliefTool
{
    const float Long = 1000f, High = 40f, Eye = 3f, Field = 60f;
    const int Wide = 480, Tall = 320, Gap = 8, Samples = 3;
    static readonly float[] Distances = { 50f, 200f, 800f };
    static readonly CliffRock[] Rocks = { CliffRock.Bedded, CliffRock.Granite, CliffRock.Basalt };

    sealed class Sun
    {
        public Vector3 toward;
        public Color light, sky, ambient;
    }

    static readonly Sun Noon = new() { toward = Toward(55f, 25f), light = new Color(1f, 0.97f, 0.9f) * 2.1f, sky = new Color(0.55f, 0.7f, 0.92f), ambient = new Color(0.34f, 0.4f, 0.5f) * 0.75f };
    static readonly Sun Low = new() { toward = Toward(9f, 20f), light = new Color(1f, 0.72f, 0.48f) * 2.0f, sky = new Color(0.75f, 0.68f, 0.62f), ambient = new Color(0.3f, 0.32f, 0.42f) * 0.6f };

    static Vector3 Toward(float elevation, float fromFront)
    {
        float e = elevation * Mathf.Deg2Rad, a = fromFront * Mathf.Deg2Rad;
        return new Vector3(-Mathf.Cos(e) * Mathf.Cos(a), Mathf.Sin(e), -Mathf.Cos(e) * Mathf.Sin(a)).normalized;
    }

    public static int Run(string[] args)
    {
        string folder = args.Length > 1 ? args[1] : "cliff-relief";
        int seed = args.Length > 2 ? int.Parse(args[2]) : 1;
        Directory.CreateDirectory(folder);
        var timer = Stopwatch.StartNew();
        foreach (var rock in Rocks)
        {
            var face = new CliffRelief(rock, seed, Long, High);
            float proud = 0f, deepest = 0f;
            for (float x = 100f; x < 300f; x += 0.25f)
                for (float y = 0.1f; y < High; y += 0.25f)
                {
                    proud = Mathf.Max(proud, -face.Blocks(x, y));
                    deepest = Mathf.Max(deepest, face.Depth(x, y));
                }
            Console.WriteLine($"{rock}: {face.clefts.Count} clefts in {Long:0} m ({string.Join(", ", face.clefts.Select(c => $"{c.along:0} m {c.depth:0.0} deep {2f * c.half:0.0} wide{(c.from > 0f ? $" from {c.from:0} m up" : "")}"))}); ledges out {proud:0.00} m at most, the face in {deepest:0.0} m at most; {face.fallen.Count} fallen blocks; {face.bedBottoms.Count} beds");
            Sheet(face, Path.Combine(folder, $"{rock.ToString().ToLowerInvariant()}.png"));
            Console.WriteLine($"  drawn at {timer.Elapsed.TotalSeconds:0} s");
        }
        Relief(seed, Path.Combine(folder, "relief.png"));
        Console.WriteLine($"done in {timer.Elapsed.TotalSeconds:0.0} s");
        return 0;
    }

    static void Sheet(CliffRelief face, string path)
    {
        var picture = new Picture(4 * Wide + 5 * Gap, 4 * Tall + 5 * Gap);
        for (int j = 0; j < picture.height; j++)
            for (int i = 0; i < picture.width; i++) picture.Set(i, j, 0.12f, 0.12f, 0.12f);
        float middle = face.clefts.OrderBy(c => Mathf.Abs(c.along - Long / 2f)).First().along;
        middle += 10f;
        var suns = new[] { Noon, Noon, Low, Low };
        for (int row = 0; row < 4; row++)
        {
            int top = Gap + row * (Tall + Gap);
            bool coarse = row % 2 == 1;
            Reading(picture, Gap, top, suns[row]);
            for (int k = 0; k < 3; k++)
            {
                int left = Gap + (k + 1) * (Wide + Gap);
                View(face, picture, left, top, middle, Distances[k], suns[row], !coarse && Distances[k] <= 50f, coarse);
                picture.Number(left + 6, top + 6, (int)Distances[k], 3);
                if (coarse) picture.Dot(left + Wide - 14, top + 13, 6, 1f, 0.85f, 0.2f);
            }
        }
        picture.Save(path);
    }

    static void View(CliffRelief face, Picture picture, int left, int top, float middle, float distance, Sun sun, bool shadows, bool coarse)
    {
        var eye = new Vector3(middle, Eye, -distance);
        float pitch = Mathf.Atan2((distance <= 50f ? High * 0.32f : High * 0.5f) - Eye, distance);
        float half = Mathf.Tan(Field * 0.5f * Mathf.Deg2Rad);
        var forward = new Vector3(0f, Mathf.Sin(pitch), Mathf.Cos(pitch));
        var up = new Vector3(0f, Mathf.Cos(pitch), -Mathf.Sin(pitch));
        var right = new Vector3(1f, 0f, 0f);
        float footprint = distance * 2f * half / Wide;
        Parallel.For(0, Tall, j =>
        {
            for (int i = 0; i < Wide; i++)
            {
                var sum = Color.black;
                for (int sj = 0; sj < Samples; sj++)
                    for (int si = 0; si < Samples; si++)
                    {
                        float u = ((i + (si + 0.5f) / Samples) / Wide * 2f - 1f) * half;
                        float v = (1f - (j + (sj + 0.5f) / Samples) / Tall * 2f) * half * Tall / Wide;
                        var ray = (forward + right * u + up * v).normalized;
                        sum = Add(sum, Trace(face, eye, ray, sun, shadows, coarse, footprint));
                    }
                var c = sum * (1f / (Samples * Samples));
                picture.Set(left + i, top + j, Tone(c.r), Tone(c.g), Tone(c.b));
            }
        });
    }

    static float Tone(float x) => Mathf.Pow(Mathf.Clamp01(x / (1f + 0.35f * x)), 1f / 2.2f);

    static Color Trace(CliffRelief face, Vector3 eye, Vector3 ray, Sun sun, bool shadows, bool coarse, float footprint)
    {
        float hitBlock = float.MaxValue;
        Vector3 blockNormal = Vector3.zero;
        foreach (var f in face.fallen)
        {
            if (Box(f, eye, ray, out float t, out var n) && t < hitBlock)
            {
                hitBlock = t;
                blockNormal = n;
            }
        }
        float tWater = ray.y < 0f ? -eye.y / ray.y : float.MaxValue;
        float tFace = FaceHit(face, eye, ray);
        float nearest = Mathf.Min(hitBlock, Mathf.Min(tWater, tFace));
        Color c;
        if (nearest == float.MaxValue) c = Sky(sun, ray);
        else if (nearest == hitBlock)
        {
            var p = eye + ray * hitBlock;
            c = Lit(Albedo(face, p.x, Mathf.Max(0f, p.y)) * 0.9f, blockNormal, sun, 0.85f, 1f);
            if (p.y < 0.4f) c *= 0.7f;
        }
        else if (nearest == tFace)
        {
            var p = eye + ray * tFace;
            c = Shade(face, p, sun, shadows, coarse, footprint);
        }
        else
        {
            var p = eye + ray * tWater;
            float fresnel = 0.04f + 0.96f * Mathf.Pow(1f - Mathf.Abs(ray.y), 5f);
            var below = new Color(0.04f, 0.12f, 0.15f);
            c = Color.Lerp(below, Sky(sun, new Vector3(ray.x, -ray.y, ray.z)) * 0.8f, fresnel * 0.6f);
            if (Mathf.Abs(p.z - face.Depth(p.x, 0f)) < 0.6f + 0.3f * Mathf.Sin(p.x * 1.7f)) c = Color.Lerp(c, new Color(0.85f, 0.88f, 0.9f), 0.5f);
            nearest = tWater;
        }
        float haze = 1f - Mathf.Exp(-nearest / 7000f);
        return nearest == float.MaxValue ? c : Color.Lerp(c, Sky(sun, new Vector3(0f, 0.02f, 1f)), haze);
    }

    static Color Add(Color a, Color b) => new(a.r + b.r, a.g + b.g, a.b + b.b);

    static Color Times(Color a, Color b) => new(a.r * b.r, a.g * b.g, a.b * b.b);

    static Color Sky(Sun sun, Vector3 ray) => Color.Lerp(sun.sky * 1.2f, sun.sky * 0.75f, Mathf.Clamp01(ray.y * 3f));

    static float FaceHit(CliffRelief face, Vector3 eye, Vector3 ray)
    {
        const float near = -CliffRelief.MostOut - 0.5f, far = CliffRelief.MostIn + 0.5f;
        if (ray.z <= 0f) return float.MaxValue;
        float t0 = (near - eye.z) / ray.z, t1 = (far - eye.z) / ray.z;
        float step = 0.08f / ray.z;
        float last = t0;
        for (float t = t0; t <= t1; t += step)
        {
            var p = eye + ray * t;
            if (Inside(face, p))
            {
                float a = last, b = t;
                for (int k = 0; k < 8; k++)
                {
                    float m = 0.5f * (a + b);
                    if (Inside(face, eye + ray * m)) b = m; else a = m;
                }
                return b;
            }
            last = t;
        }
        return float.MaxValue;
    }

    static bool Inside(CliffRelief face, Vector3 p) => p.x >= 0f && p.x <= Long && p.y >= -0.5f && p.y <= face.Top(p.x) && p.z >= face.Depth(p.x, Mathf.Max(0f, p.y));

    static Color Shade(CliffRelief face, Vector3 p, Sun sun, bool shadows, bool coarse, float footprint)
    {
        float y = Mathf.Max(0f, p.y);
        float h = Mathf.Max(0.04f, footprint * 0.5f);
        float dx = (face.Depth(p.x + h, y) - face.Depth(p.x - h, y)) / (2f * h);
        float dy = (face.Depth(p.x, y + h) - face.Depth(p.x, Mathf.Max(0f, y - h))) / (2f * h);
        var normal = new Vector3(dx, dy, -1f).normalized;
        float here = face.Depth(p.x, y);
        float near = 0f, wide = 0f;
        for (int k = 0; k < 6; k++)
        {
            float a = k * Mathf.PI / 3f;
            near += face.Depth(p.x + 1.2f * Mathf.Cos(a), Mathf.Max(0f, y + 1.2f * Mathf.Sin(a)));
            wide += face.Depth(p.x + 4f * Mathf.Cos(a), Mathf.Max(0f, y + 4f * Mathf.Sin(a)));
        }
        float open = Mathf.Clamp01(1f - 0.3f * Mathf.Max(0f, here - near / 6f) - 0.18f * Mathf.Max(0f, here - wide / 6f));
        float lit = 1f;
        if (shadows)
        {
            for (float s = 0.15f; s < 14f; s += 0.15f)
            {
                var q = p + sun.toward * s;
                if (q.y > High || q.z < -CliffRelief.MostOut) break;
                if (Inside(face, q))
                {
                    lit = 0f;
                    break;
                }
            }
        }
        if (coarse)
        {
            foreach (float s in Coarse)
            {
                var q = p + sun.toward * s;
                if (q.y <= High && Inside(face, q))
                {
                    lit = 0f;
                    break;
                }
            }
        }
        return Lit(Albedo(face, p.x, y), normal, sun, open, lit);
    }

    static readonly float[] Coarse = { 0.3f, 0.6f, 1f, 1.6f, 2.5f, 4f, 6f, 9f };

    static Color Lit(Color albedo, Vector3 normal, Sun sun, float open, float lit)
    {
        float direct = Mathf.Max(0f, Vector3.Dot(normal, sun.toward)) * lit;
        float sky = open * (0.6f + 0.4f * Mathf.Max(0f, normal.y));
        var c = Add(Times(albedo, sun.light) * direct, Times(albedo, sun.ambient) * sky);
        return new Color(c.r, c.g, c.b);
    }

    static Color Albedo(CliffRelief face, float along, float up)
    {
        Color baseColor = face.rock switch
        {
            CliffRock.Bedded => new Color(0.5f, 0.42f, 0.32f),
            CliffRock.Granite => new Color(0.46f, 0.42f, 0.4f),
            _ => new Color(0.17f, 0.17f, 0.18f),
        };
        int bed = face.BedAt(face.rock == CliffRock.Granite ? face.SheetAt(along, up) : up);
        float tone = 1f + (face.rock == CliffRock.Bedded ? 0.16f : 0.06f) * (Seeded.Unit(face.seed, bed, 500) - 0.5f);
        float mark = up < 1.6f ? 0.55f + 0.45f * up / 1.6f : 1f;
        float foot = 0.85f + 0.15f * Mathf.Clamp01(up / 15f);
        return baseColor * (tone * mark * foot);
    }

    static bool Box(FallenBlock f, Vector3 eye, Vector3 ray, out float hit, out Vector3 normal)
    {
        hit = 0f;
        normal = Vector3.zero;
        var centre = new Vector3(f.along, f.size.y * 0.1f, -f.off);
        float turn = f.turn * Mathf.Deg2Rad, cs = Mathf.Cos(turn), sn = Mathf.Sin(turn);
        var o = eye - centre;
        var lo = new Vector3(cs * o.x - sn * o.z, o.y, sn * o.x + cs * o.z);
        var ld = new Vector3(cs * ray.x - sn * ray.z, ray.y, sn * ray.x + cs * ray.z);
        var half = f.size * 0.5f;
        float tNear = float.MinValue, tFar = float.MaxValue;
        int axis = 0;
        float sign = 0f;
        for (int a = 0; a < 3; a++)
        {
            float oa = a == 0 ? lo.x : a == 1 ? lo.y : lo.z, da = a == 0 ? ld.x : a == 1 ? ld.y : ld.z, ha = a == 0 ? half.x : a == 1 ? half.y : half.z;
            if (Mathf.Abs(da) < 1e-8f)
            {
                if (Mathf.Abs(oa) > ha) return false;
                continue;
            }
            float t1 = (-ha - oa) / da, t2 = (ha - oa) / da;
            float s = -1f;
            if (t1 > t2)
            {
                (t1, t2) = (t2, t1);
                s = 1f;
            }
            if (t1 > tNear)
            {
                tNear = t1;
                axis = a;
                sign = s;
            }
            tFar = Mathf.Min(tFar, t2);
            if (tNear > tFar) return false;
        }
        if (tNear <= 0f) return false;
        hit = tNear;
        var local = axis == 0 ? new Vector3(sign, 0f, 0f) : axis == 1 ? new Vector3(0f, sign, 0f) : new Vector3(0f, 0f, sign);
        normal = new Vector3(cs * local.x + sn * local.z, local.y, -sn * local.x + cs * local.z);
        return true;
    }

    static void Reading(Picture picture, int left, int top, Sun sun)
    {
        bool low = sun == Low;
        var sky = Sky(sun, new Vector3(0f, 0.3f, 1f));
        var lit = low ? new Color(0.86f, 0.62f, 0.42f) : new Color(0.78f, 0.7f, 0.58f);
        var shade = low ? new Color(0.2f, 0.16f, 0.16f) : new Color(0.27f, 0.23f, 0.2f);
        var ledge = low ? new Color(0.97f, 0.76f, 0.52f) : new Color(0.92f, 0.86f, 0.74f);
        var sea = new Color(0.1f, 0.22f, 0.27f);
        int foot = Tall - 50, lip = 60;
        int[] clefts = { 70, 205, 330, 420 };
        int[] cleftWide = { 22, 30, 18, 26 };
        for (int j = 0; j < Tall; j++)
            for (int i = 0; i < Wide; i++)
            {
                float step = 12f * Mathf.Floor(3f * Mathf.Abs(Mathf.Sin(i * 0.031f)) + 0.5f * Mathf.Abs(Mathf.Sin(i * 0.11f)));
                int edge = lip + (int)step;
                Color c;
                if (j >= foot) c = sea;
                else if (j < edge - 18) c = sky;
                else if (j < edge) c = (i / 7 + j / 5) % 3 == 0 ? new Color(0.16f, 0.26f, 0.12f) : sky;
                else
                {
                    c = lit;
                    int bed = (j - lip) / 14;
                    if ((j - lip) % 14 == 0) c = shade;
                    if (bed % 4 == 1 && (j - lip) % 14 < 3) c = ledge;
                    if (((i + 9 * bed) % 37) == 0) c = Color.Lerp(lit, shade, 0.6f);
                    for (int k = 0; k < clefts.Length; k++)
                    {
                        int off = Mathf.Abs(i - clefts[k]);
                        if (off < cleftWide[k] / 2) c = shade;
                        else if (off < cleftWide[k] / 2 + 3 && i < clefts[k]) c = Color.Lerp(shade, lit, 0.4f);
                    }
                    if (j > foot - 14) c *= 0.6f;
                }
                picture.Set(left + i, top + j, c.r, c.g, c.b);
            }
        for (int k = 0; k < clefts.Length; k++)
            for (int b = 0; b < 3; b++)
            {
                int cx = clefts[k] + (b - 1) * 14, w = 10 + (k + b) % 3 * 4, h = 8 + (k * 3 + b) % 3 * 3;
                for (int j = foot - h / 2; j < foot + 3; j++)
                    for (int i = cx - w / 2; i < cx + w / 2; i++)
                    {
                        var c = j < foot - h / 2 + 2 ? ledge : i < cx - w / 4 ? lit : Color.Lerp(lit, shade, 0.5f);
                        picture.Set(left + i, top + j, c.r, c.g, c.b);
                    }
            }
    }

    static void Relief(int seed, string path)
    {
        const float from = 100f, span = 200f, scale = 4f;
        int w = (int)(span * scale), h = (int)(High * scale), section = 70;
        var picture = new Picture(w + 2 * Gap, 3 * (h + section + Gap) + Gap);
        for (int j = 0; j < picture.height; j++)
            for (int i = 0; i < picture.width; i++) picture.Set(i, j, 1f, 1f, 1f);
        for (int r = 0; r < Rocks.Length; r++)
        {
            var face = new CliffRelief(Rocks[r], seed, Long, High);
            int top = Gap + r * (h + section + Gap);
            Parallel.For(0, h, j =>
            {
                float y = High - (j + 0.5f) / scale;
                for (int i = 0; i < w; i++)
                {
                    float x = from + (i + 0.5f) / scale;
                    if (y > face.Top(x))
                    {
                        picture.Set(Gap + i, top + j, 0.8f, 0.9f, 1f);
                        continue;
                    }
                    float d = face.Depth(x, y);
                    float g = Mathf.Clamp01(0.55f - d / 9f);
                    picture.Set(Gap + i, top + j, g, g * 0.97f, g * 0.92f);
                }
            });
            float at = High * 0.55f;
            for (int i = 0; i < w; i++)
            {
                float x = from + (i + 0.5f) / scale;
                float d = face.Depth(x, at);
                int line = top + h + 10 + (int)((d + 2f) * 7f);
                for (int k = top + h + 10 + 14; k <= line; k++) picture.Set(Gap + i, k, 0.75f, 0.75f, 0.75f);
                picture.Set(Gap + i, line, 0.1f, 0.1f, 0.1f);
                picture.Set(Gap + i, top + h - (int)(at * scale), 1f, 0.3f, 0.2f);
            }
        }
        picture.Save(path);
    }
}
