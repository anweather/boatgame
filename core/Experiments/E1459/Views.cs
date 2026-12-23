using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// The drawn views for experiment #1459: rays from an eye over a flat-lit sea bent to the world's radius, the forest island and the home island from their real plans and the made islands as domes, the clear air's sky, and the fog laid over them as today's (no top) or the trial's; and how much of each frame is the fog's own grey.
public sealed class Views
{
    public const float WorldRadius = 2000000f;
    const int W = 480, H = 270;
    const float FieldOfView = 60f, Same = 3f, Exposure = 14f, SunIntensity = 1.25f, FarMost = 40000f, GreyAs = 0.55f;

    readonly IslandPlan home, forest;
    readonly (Vector2 at, float radius, float peak)[] domes;
    readonly Vector3 sun = new Vector3(0.5f, 0.62f, -0.6f).normalized, grey;
    readonly Vector3[] skyRing = new Vector3[361 * 91];

    readonly struct Eye
    {
        public readonly string name;
        public readonly Vector3 at;
        public readonly float bearing, pitch;

        public Eye(string name, Vector3 at, float bearing, float pitch)
        {
            this.name = name;
            this.at = at;
            this.bearing = bearing;
            this.pitch = pitch;
        }
    }

    readonly Eye[] eyes;
    readonly Vector2 bankMiddle;

    public Views(int seed)
    {
        home = IslandPlan.Home(seed);
        forest = IslandPlan.Forest(seed);
        domes = IslandLayout.All(seed).Select(p => (p.centre, p.recipe.radius, p.recipe.peak)).Where(d => (d.centre - forest.centre).magnitude < FarMost).ToArray();
        for (int e = 0; e <= 90; e++)
            for (int b = 0; b <= 360; b++) skyRing[e * 361 + b] = ClearSky(Way(b, e)) * (Exposure * SunIntensity);
        var ring = Vector3.zero;
        for (int b = 0; b < 360; b++) ring += skyRing[b] / 360f;
        var g = Air.Grey(new Color(ring.x, ring.y, ring.z));
        float eased = GreyAs / g.g;
        for (int i = 0; i < skyRing.Length; i++) skyRing[i] *= eased;
        grey = new Vector3(g.r, g.g, g.b) * eased;

        bankMiddle = forest.tall.top;
        var toForest = forest.tall.top - home.path.Top;
        float bearing = Mathf.Atan2(toForest.x, toForest.y) * Mathf.Rad2Deg;
        eyes = new[]
        {
            new Eye("raft's deck, 1.8 m", new Vector3(home.DockHead.x + 60f, Program.RaftEye, home.DockHead.y), bearing, 0f),
            new Eye("home hill, 23 m", new Vector3(home.path.Top.x, home.path.top.y + Program.Standing, home.path.Top.y), bearing, 0f),
            On(80f, bearing),
            On(150f, bearing),
        };
    }

    Eye On(float height, float bearing)
    {
        var way = -new Vector2(Mathf.Sin(bearing * Mathf.Deg2Rad), Mathf.Cos(bearing * Mathf.Deg2Rad));
        var p = forest.tall.top;
        while (forest.Height(p) + Program.Standing > height && (p - forest.tall.top).magnitude < 2f * forest.half) p += way * 2f;
        return new Eye(FormattableString.Invariant($"forest island, {height:0} m"), new Vector3(p.x, Mathf.Max(forest.Height(p) + Program.Standing, height), p.y), bearing + 180f, -2f);
    }

    static Vector3 Way(float bearing, float up)
    {
        float b = bearing * Mathf.Deg2Rad, u = up * Mathf.Deg2Rad;
        return new Vector3(Mathf.Sin(b) * Mathf.Cos(u), Mathf.Sin(u), Mathf.Cos(b) * Mathf.Cos(u));
    }

    Vector3 ClearSky(Vector3 d) => Atmosphere.Sky(d, sun);

    Vector3 SkyAt(Vector3 d)
    {
        float up = Mathf.Clamp(Mathf.Asin(Mathf.Clamp(d.y, 0f, 1f)) * Mathf.Rad2Deg, 0f, 89.99f), b = Mathf.Repeat(Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, 360f);
        int e = (int)up, k = Mathf.Min((int)b, 359);
        return Vector3.Lerp(Vector3.Lerp(skyRing[e * 361 + k], skyRing[e * 361 + k + 1], b - k), Vector3.Lerp(skyRing[(e + 1) * 361 + k], skyRing[(e + 1) * 361 + k + 1], b - k), up - e);
    }

    float Ground(Vector2 p)
    {
        float h = -5f;
        if (Mathf.Abs(p.x - home.centre.x) < home.half && Mathf.Abs(p.y - home.centre.y) < home.half) h = Mathf.Max(h, home.Height(p));
        if (Mathf.Abs(p.x - forest.centre.x) < forest.half && Mathf.Abs(p.y - forest.centre.y) < forest.half) h = Mathf.Max(h, forest.Height(p));
        foreach (var (at, radius, peak) in domes)
        {
            float r = (p - at).sqrMagnitude / (radius * radius);
            if (r < 1f) h = Mathf.Max(h, peak * Mathf.Pow(1f - r, 1.5f));
        }
        return h;
    }

    readonly struct Hit
    {
        public readonly bool any;
        public readonly Vector3 at, colour;

        public Hit(Vector3 at, Vector3 colour)
        {
            any = true;
            this.at = at;
            this.colour = colour;
        }
    }

    Hit Cast(Vector3 eye, Vector3 d)
    {
        float flat = Mathf.Sqrt(d.x * d.x + d.z * d.z), t = 0.5f, last = 0f;
        while (t < FarMost)
        {
            var p = eye + d * t;
            float over = p.y + Curve(t * flat), ground = Ground(new Vector2(p.x, p.z));
            if (over <= Mathf.Max(ground, 0f))
            {
                float lo = last, hi = t;
                for (int i = 0; i < 12; i++)
                {
                    float mid = 0.5f * (lo + hi);
                    var q = eye + d * mid;
                    if (q.y + Curve(mid * flat) <= Mathf.Max(Ground(new Vector2(q.x, q.z)), 0f)) hi = mid;
                    else lo = mid;
                }
                var at = eye + d * hi;
                at.y += Curve(hi * flat);
                return new Hit(at, Shade(at, d));
            }
            last = t;
            float room = over - Mathf.Max(ground, 0f);
            t += Mathf.Clamp(Mathf.Max(room * 0.6f, t * 0.004f), 0.3f, 60f);
        }
        return default;
    }

    static float Curve(float flat) => flat * flat / (2f * WorldRadius);

    Vector3 Shade(Vector3 at, Vector3 d)
    {
        var xz = new Vector2(at.x, at.z);
        float h = Ground(xz);
        var ambient = grey * 0.55f;
        if (h <= 0.05f)
        {
            float wave = 0.05f * Mathf.Sin(at.x * 0.7f + 1.3f * Mathf.Sin(at.z * 0.31f)) * Mathf.Sin(at.z * 0.9f), facing = Mathf.Clamp01(-d.y + 0.12f + wave), f = 0.02f + 0.98f * Mathf.Pow(1f - facing, 5f);
            return Vector3.Lerp(new Vector3(0.02f, 0.09f, 0.13f), SkyAt(new Vector3(d.x, Mathf.Abs(d.y) + 0.15f, d.z).normalized), f * 0.8f);
        }
        const float step = 4f;
        var n = new Vector3(Ground(xz - Vector2.right * step) - Ground(xz + Vector2.right * step), 2f * step, Ground(xz - Vector2.up * step) - Ground(xz + Vector2.up * step)).normalized;
        var albedo = h < 1.5f ? new Vector3(0.55f, 0.48f, 0.34f) : new Vector3(0.10f, 0.17f, 0.06f);
        return Vector3.Scale(albedo, Vector3.one * (2f * Mathf.Max(0f, Vector3.Dot(n, sun))) + ambient);
    }

    Vector3 Seen(Vector3 eye, Vector3 d, Hit hit, FogTopTrial fog)
    {
        if (!hit.any) return Vector3.Lerp(grey, SkyAt(d), fog.SkyLeft(eye.y, d.y));
        var ring = SkyAt(new Vector3(d.x, 0f, d.z).normalized);
        var aired = Vector3.Lerp(ring, hit.colour, Mathf.Exp(-(hit.at - eye).magnitude / Air.ClearReach));
        return Vector3.Lerp(grey, aired, fog.Left(fog.Along(eye, hit.at)));
    }

    static float Srgb(float v)
    {
        v = Mathf.Clamp01(v);
        return 255f * (v <= 0.0031308f ? 12.92f * v : 1.055f * Mathf.Pow(v, 1f / 2.4f) - 0.055f);
    }

    static Vector3 Srgb(Vector3 c) => new(Srgb(c.x), Srgb(c.y), Srgb(c.z));

    struct Frame
    {
        public Vector3[] pixels;
        public float greyAll, greyOver;
    }

    Hit[] Cast(Eye e, out Vector3[] ways)
    {
        var hits = new Hit[W * H];
        var dirs = new Vector3[W * H];
        var forward = Way(e.bearing, e.pitch);
        var right = Vector3.Cross(Vector3.up, forward).normalized;
        var up = Vector3.Cross(forward, right);
        float tan = Mathf.Tan(FieldOfView * 0.5f * Mathf.Deg2Rad);
        Parallel.For(0, H, y =>
        {
            for (int x = 0; x < W; x++)
            {
                float u = (2f * (x + 0.5f) / W - 1f) * tan * W / H, v = (1f - 2f * (y + 0.5f) / H) * tan;
                var d = (forward + right * u + up * v).normalized;
                dirs[y * W + x] = d;
                hits[y * W + x] = Cast(e.at, d);
            }
        });
        ways = dirs;
        return hits;
    }

    Frame Draw(Eye e, Hit[] hits, Vector3[] ways, FogTopTrial fog)
    {
        var f = new Frame { pixels = new Vector3[W * H] };
        var flat = Srgb(grey);
        int same = 0, over = 0, sky = 0;
        for (int i = 0; i < hits.Length; i++)
        {
            var c = f.pixels[i] = Srgb(Seen(e.at, ways[i], hits[i], fog));
            bool lost = Mathf.Abs(c.x - flat.x) <= Same && Mathf.Abs(c.y - flat.y) <= Same && Mathf.Abs(c.z - flat.z) <= Same;
            if (lost) same++;
            if (ways[i].y < 0f) continue;
            sky++;
            if (lost) over++;
        }
        f.greyAll = same / (float)hits.Length;
        f.greyOver = over / (float)Mathf.Max(sky, 1);
        return f;
    }

    FogTopTrial Fogged(float top, bool everywhere) => new(top, Program.See, bankMiddle, everywhere ? float.PositiveInfinity : Program.BankAcross);

    public void Measure(Action<string> say, float[] tops)
    {
        say("## How much of the frame is the fog's own flat grey (within 3 of 255)");
        say("");
        say("At a fog's thickest, a 60 degree view. The first number is the whole frame, the second only what lies above level (where the sky, the masts and the hills are).");
        say("");
        var cast = eyes.Select(e => (e, hits: Cast(e, out var ways), ways)).ToArray();
        say("| fog's top | " + string.Join(" | ", eyes.Select(e => e.name)) + " |");
        say("|---|" + string.Concat(eyes.Select(_ => "---|")));
        foreach (float top in tops.Prepend(float.PositiveInfinity))
            say($"| {(float.IsInfinity(top) ? "none (today)" : top.ToString("0", CultureInfo.InvariantCulture) + " m")} | " + string.Join(" | ", cast.Select(c =>
            {
                var f = Draw(c.e, c.hits, c.ways, Fogged(top, true));
                return FormattableString.Invariant($"{100f * f.greyAll:0}%, {100f * f.greyOver:0}%");
            })) + " |");
        say("");
        var high = cast[3];
        int beyond = 0;
        var disc = Draw(high.e, high.hits, high.ways, Fogged(100f, false));
        var everywhere = Draw(high.e, high.hits, high.ways, Fogged(100f, true));
        for (int y = 0; y < H; y++)
            if ((disc.pixels[y * W + W / 2] - everywhere.pixels[y * W + W / 2]).magnitude > 12f) beyond++;
        say(FormattableString.Invariant($"The bank's edge, 3.6 km off, from 150 m up over a 100 m fog: with the bank's own round edge in the sum, a band of {beyond * 1440f / H:0} pixels of a 1440 line screen shows the clear sea beyond it; with the fog laid everywhere (as one density at the camera does) there is no edge to point to."));
        say("");
    }

    void Put(Png png, Frame f, int x0, int y0)
    {
        for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++)
            {
                var c = f.pixels[y * W + x];
                png.Set(x0 + x, y0 + y, (byte)c.x, (byte)c.y, (byte)c.z);
            }
    }

    public void Sheet(string path)
    {
        const int Gap = 18;
        var png = new Png(W * 2 + 6, (H + Gap) * eyes.Length);
        for (int k = 0; k < eyes.Length; k++)
        {
            var e = eyes[k];
            var hits = Cast(e, out var ways);
            int y = k * (H + Gap);
            Font.Write(png, 4, y + 4, e.name + ": today", 2, 255, 255, 255);
            Font.Write(png, W + 10, y + 4, "a top at 100 m", 2, 255, 255, 255);
            Put(png, Draw(e, hits, ways, Fogged(float.PositiveInfinity, k < 2)), 0, y + Gap);
            Put(png, Draw(e, hits, ways, Fogged(100f, k < 2)), W + 6, y + Gap);
        }
        png.Save(path);
    }

    public void TopsSheet(string path)
    {
        const int Gap = 18;
        float[] tops = { 100f, 20f, 12f };
        var nest = new Eye("ship's crow's nest, 14.9 m", new Vector3(eyes[0].at.x + 200f, Program.NestEye, eyes[0].at.z), eyes[0].bearing, 0f);
        var some = new[] { eyes[0], nest, eyes[1] };
        var png = new Png((W + 6) * tops.Length, (H + Gap) * some.Length);
        for (int k = 0; k < some.Length; k++)
        {
            var hits = Cast(some[k], out var ways);
            for (int j = 0; j < tops.Length; j++)
            {
                Font.Write(png, j * (W + 6) + 4, k * (H + Gap) + 4, some[k].name + ": top " + tops[j].ToString("0", CultureInfo.InvariantCulture) + " m", 2, 255, 255, 255);
                Put(png, Draw(some[k], hits, ways, Fogged(tops[j], true)), j * (W + 6), k * (H + Gap) + Gap);
            }
        }
        png.Save(path);
    }
}
