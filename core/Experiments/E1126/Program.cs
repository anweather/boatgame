using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// Experiment #1126: do the seed's stars (NightStars.All) give a crew bright, recognisable stars rising and setting all round the horizon through the night, at home, the ice wall and the sand coast, and how many placed figures would it take if not; `<folder> many` asks it of the many stars (ManyStars, #1713) with the sixteen groups drawn.
public static class Program
{
    const int Top = 20;
    const float StandOut = 1.5f, StandOutWithin = 10f, PairWithin = 2f, PairShare = 0.3f, Amber = 0.8f;
    const float LowFrom = 3f, LowTo = 20f, Step = 0.02f, DarkNight = 0.5f;
    static readonly int[] Seeds = { 1, 2, 3 };
    static readonly (string, float)[] Places = { ("home", Warmth.HomeLatitude), ("ice-wall", Warmth.WallLatitude), ("sand-coast", Warmth.CoastLatitude) };
    static readonly string[] Quarters = { "N", "E", "S", "W" };

    sealed class Star
    {
        public Vector3 place;
        public float shine, warm, standOut, pairApart, pairShare;
        public string kind;
        public bool known, named;
    }

    struct Crossing
    {
        public float hour, bearing;
        public bool rising, dark;
    }

    public static int Main(string[] args)
    {
        string outDir = args.Length > 0 ? args[0] : "out";
        Directory.CreateDirectory(outDir);
        if (args.Length > 1 && args[1] == "compass") return CompassSheet.Draw(outDir, Seeds);
        var (darkFrom, darkTo) = DarkHours(Warmth.HomeLatitude);
        Console.WriteLine($"dark (the stars at half strength or more) at home: {darkFrom:F2} h to {darkTo:F2} h, {Hours(darkFrom, darkTo):F2} h");
        foreach (int seed in Seeds)
        {
            var all = args.Length > 1 && args[1] == "many" ? Many(seed) : Stars(seed, NightStars.All(seed));
            var known = Judge(all);
            Console.WriteLine();
            Console.WriteLine($"## seed {seed}: {all.Count} stars; the {Top} brightest, {known.Count(s => s.known)} stand out, {known.Count(s => s.named)} told apart; shine {known.Where(s => s.kind == "bright sheet").Min(s => s.shine):F2} to {known.Where(s => s.kind == "bright sheet").Max(s => s.shine):F2} in the scatter's (stands out x{StandOut} within {StandOutWithin} deg, or a pair within {PairWithin} deg at {PairShare} of its light, or amber)");
            Console.WriteLine("rank | kind | shine | x next within 10 | nearest bright | amber | rises (h, bearing; * in the dark) | sets | recognisable");
            int rank = 1;
            foreach (var s in known)
            {
                var c = Crossings(s, Warmth.HomeLatitude);
                string rise = string.Join(" ", c.Where(x => x.rising).Select(x => $"{x.hour:F1}h {x.bearing:F0}{(x.dark ? "*" : "")}"));
                string set = string.Join(" ", c.Where(x => !x.rising).Select(x => $"{x.hour:F1}h {x.bearing:F0}{(x.dark ? "*" : "")}"));
                Console.WriteLine($"{rank++} | {s.kind} | {s.shine:F2} | {s.standOut:F2} | {s.pairApart:F1} deg at {s.pairShare:F2} | {s.warm:F2} | {(rise == "" ? "never" : rise)} | {(set == "" ? "never" : set)} | {(s.named ? "told apart" : s.known ? "stands out" : "no")}");
            }
            foreach (var (place, lat) in Places) Report(place, lat, known.Where(s => s.known).ToList(), "the seed's stars that stand out");
            foreach (var (place, lat) in Places) Report(place, lat, known.Where(s => s.named).ToList(), "only those told apart (amber, a pair, the pole's figure)");
            if (seed == Seeds[0])
            {
                Horizon(known, Path.Combine(outDir, $"stars-horizon-seed{seed}.png"));
                LowSky(all, known, 0f, Path.Combine(outDir, $"stars-low-sky-seed{seed}.png"));
            }
            foreach (int figures in new[] { 6, 12, 16 })
            {
                var added = Figures(seed, figures);
                var with = known.Where(s => s.named).Concat(added).ToList();
                foreach (var (place, lat) in Places) Report(place, lat, with, $"with {figures} placed figures");
                if (seed == Seeds[0] && figures == 6) LowSky(all.Concat(added).ToList(), known.Concat(added).ToList(), 0f, Path.Combine(outDir, $"stars-low-sky-seed{seed}-6-figures.png"));
            }
        }
        return 0;
    }

    static float Hours(float from, float to) => Mathf.Repeat(to - from, 24f);

    static float Darkness(float hour, float latitude)
    {
        var sun = Sky.SunDirection(hour, latitude);
        return Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.04f, -0.2f, sun.y));
    }

    static bool Dark(float hour, float latitude) => Darkness(hour, latitude) >= DarkNight;

    static (float, float) DarkHours(float latitude)
    {
        float from = 0f, to = 0f;
        for (float h = 12f; h < 36f; h += 0.001f)
        {
            bool now = Dark(Mathf.Repeat(h, 24f), latitude), before = Dark(Mathf.Repeat(h - 0.001f, 24f), latitude);
            if (now && !before) from = Mathf.Repeat(h, 24f);
            if (!now && before) to = Mathf.Repeat(h, 24f);
        }
        return (from, to);
    }

    static List<Star> Stars(int seed, List<NightStars.Star> raw)
    {
        var plan = NightStars.Plan(seed);
        var list = new List<Star>();
        foreach (var s in raw)
        {
            string kind = s.place == plan.pole.place ? "pole" : plan.pointers.Any(p => p.place == s.place) ? "pointer" : s.width > 1.1f ? "bright sheet" : "faint sheet";
            list.Add(new Star { place = s.place, shine = s.Shine, warm = kind == "pole" || kind == "pointer" ? 0f : Tint(s), kind = kind });
        }
        return list;
    }

    static List<Star> Many(int seed)
    {
        var plan = NightStars.Plan(seed);
        return ManyStars.All(seed).Select(s => new Star
        {
            place = s.place, shine = s.Light, warm = s.tint.z < 0.75f ? 1f : 0f,
            kind = s.place == plan.pole.place ? "pole" : plan.pointers.Any(p => p.place == s.place) ? "pointer" : s.figure || s.Light > 1f ? "bright sheet" : "faint sheet",
        }).ToList();
    }

    static float Tint(NightStars.Star s)
    {
        float cells = s.width > 1.1f ? 11f : 42f;
        var p = s.place;
        var a = new Vector3(Mathf.Abs(p.x), Mathf.Abs(p.y), Mathf.Abs(p.z));
        float u;
        if (a.x >= a.y && a.x >= a.z) u = p.y / a.x;
        else if (a.y >= a.z) u = p.x / a.y;
        else u = p.x / a.z;
        float g = (u + 1f) * 0.5f * cells;
        float hx = (g - Mathf.Floor(g) - 0.2f) / 0.6f;
        float w = hx * 71f;
        return w - Mathf.Floor(w);
    }

    static List<Star> Judge(List<Star> all)
    {
        var top = all.OrderByDescending(s => s.shine).Take(Top).ToList();
        foreach (var s in top)
        {
            float next = 0f, pairApart = 999f, pairShare = 0f;
            foreach (var o in all)
            {
                if (o == s) continue;
                float apart = NightStars.Apart(s.place, o.place);
                if (apart <= StandOutWithin) next = Mathf.Max(next, o.shine);
                if (o.shine >= 0.1f * s.shine && apart < pairApart)
                {
                    pairApart = apart;
                    pairShare = o.shine / s.shine;
                }
            }
            s.standOut = next > 0f ? s.shine / next : 99f;
            s.pairApart = pairApart;
            s.pairShare = pairShare;
            s.named = s.kind == "pole" || s.kind == "pointer" || (pairApart <= PairWithin && pairShare >= PairShare) || s.warm >= Amber;
            s.known = s.named || s.standOut >= StandOut;
        }
        return top;
    }

    static List<Crossing> Crossings(Star s, float latitude)
    {
        var list = new List<Crossing>();
        float before = NightStars.Altitude(NightStars.ToWorld(s.place, 0f, latitude));
        for (float h = Step; h <= 24f + 1e-4f; h += Step)
        {
            var d = NightStars.ToWorld(s.place, h, latitude);
            float alt = NightStars.Altitude(d);
            if ((before < 0f) != (alt < 0f))
            {
                float at = h - Step * alt / (alt - before);
                list.Add(new Crossing { hour = Mathf.Repeat(at, 24f), bearing = NightStars.Bearing(NightStars.ToWorld(s.place, at, latitude)), rising = alt >= 0f, dark = Dark(Mathf.Repeat(at, 24f), latitude) });
            }
            before = alt;
        }
        return list;
    }

    static int Quarter(float bearing) => (int)Mathf.Repeat((bearing + 45f) / 90f, 4f) % 4;

    static void Report(string place, float latitude, List<Star> known, string what)
    {
        var bearings = new List<float>();
        foreach (var s in known)
            foreach (var c in Crossings(s, latitude))
                if (c.dark) bearings.Add(c.bearing);
        foreach (var s in known)
        {
            var d = NightStars.ToWorld(s.place, 0f, latitude);
            if (s.kind == "pole" && NightStars.Altitude(d) >= LowFrom && NightStars.Altitude(d) <= LowTo) bearings.Add(NightStars.Bearing(d));
        }
        bearings.Sort();
        float gap = 360f;
        for (int i = 0; i < bearings.Count; i++)
        {
            float next = i + 1 < bearings.Count ? bearings[i + 1] : bearings[0] + 360f;
            gap = i == 0 ? next - bearings[i] : Mathf.Max(gap, next - bearings[i]);
        }
        if (bearings.Count == 1) gap = 360f;
        var covered = new int[4];
        int samples = 0;
        for (float h = 0f; h < 24f; h += 0.05f)
        {
            if (!Dark(h, latitude)) continue;
            samples++;
            var seen = new bool[4];
            foreach (var s in known)
            {
                var d = NightStars.ToWorld(s.place, h, latitude);
                float alt = NightStars.Altitude(d);
                if (alt >= LowFrom && alt <= LowTo) seen[Quarter(NightStars.Bearing(d))] = true;
            }
            for (int q = 0; q < 4; q++) if (seen[q]) covered[q]++;
        }
        string shares = string.Join(", ", Enumerable.Range(0, 4).Select(q => $"{Quarters[q]} {100f * covered[q] / Mathf.Max(samples, 1):F0}%"));
        bool pass = gap <= 45f && Enumerable.Range(0, 4).All(q => covered[q] * 2 > samples);
        Console.WriteLine($"{place} ({latitude} deg), {what}: {known.Count} recognisable, {bearings.Count} risings and settings in the dark (and the pole star when it is low), widest gap {gap:F0} deg; dark hours with one {LowFrom}-{LowTo} deg up: {shares} => {(pass ? "PASS" : "fails")}");
    }

    static Vector3 Placed(float declination, float hourOverhead)
    {
        float lat = NightStars.HomeLatitude * Mathf.Deg2Rad, dec = declination * Mathf.Deg2Rad;
        var pole = NightStars.Pole(NightStars.HomeLatitude);
        var south = new Vector3(0f, Mathf.Cos(lat), -Mathf.Sin(lat));
        var meridian = (pole * Mathf.Sin(dec) + south * Mathf.Cos(dec)).normalized;
        return NightStars.Turn(meridian, pole, -NightStars.Turned(hourOverhead));
    }

    static float HalfArc(float declination)
    {
        float c = -Mathf.Tan(NightStars.HomeLatitude * Mathf.Deg2Rad) * Mathf.Tan(declination * Mathf.Deg2Rad);
        return Mathf.Acos(Mathf.Clamp(c, -1f, 1f)) * Mathf.Rad2Deg / NightStars.DegreesAnHour;
    }

    static List<Star> Figures(int seed, int count)
    {
        var (darkFrom, darkTo) = DarkHours(NightStars.HomeLatitude);
        float night = Hours(darkFrom, darkTo);
        var list = new List<Star>();
        int south = Mathf.Max(1, count / 6), each = (count - south) / 2;
        for (int i = 0; i < count; i++)
        {
            float jitter = (Seeded.Stars(seed, 10 + i) - 0.5f) * 0.5f;
            float spread = i * 0.618034f + 0.1f;
            float declination = 40f * ((spread - Mathf.Floor(spread)) * 2f - 1f) + 10f * (Seeded.Stars(seed, 40 + i) - 0.5f);
            float overhead;
            if (i < each) overhead = darkFrom + night * (i + 0.5f) / each + jitter + HalfArc(declination) - 0.8f;
            else if (i < each * 2) overhead = darkFrom + night * (i - each + 0.5f) / each + jitter - HalfArc(declination) + 0.8f;
            else
            {
                declination = -55f;
                overhead = darkFrom + night * (i - 2 * each + 0.5f) / (count - 2 * each) + jitter;
            }
            list.Add(new Star { place = Placed(declination, overhead), shine = 5f, warm = i % 3 == 2 ? 1f : 0f, kind = "figure", known = true, named = true, standOut = 99f });
        }
        return list;
    }

    static void Horizon(List<Star> top, string path)
    {
        const int W = 720;
        int rowH = 46;
        var png = new Png(W + 20, 30 + Places.Length * rowH);
        Font.Write(png, 4, 4, "rising (above the line) and setting (below) of the 20 brightest, by bearing; bright = in the dark", 1, 255, 255, 255);
        Font.Write(png, 4, 14, "green = told apart (amber, pair, figure), grey = not; ticks every 45 deg from N", 1, 255, 255, 255);
        int r = 0;
        foreach (var (place, lat) in Places)
        {
            int mid = 30 + r * rowH + rowH / 2;
            Font.Write(png, 4, mid - 20, place, 1, 200, 200, 200);
            for (int x = 0; x < W; x++) png.Set(10 + x, mid, 90, 90, 110);
            for (int k = 0; k <= 8; k++)
                for (int y = -4; y <= 4; y++) png.Set(10 + k * W / 8, mid + y, 160, 160, 160);
            foreach (var s in top)
                foreach (var c in Crossings(s, lat))
                {
                    int x = 10 + (int)(c.bearing / 360f * W);
                    byte g = c.dark ? (byte)255 : (byte)90;
                    for (int y = 2; y < 14; y++)
                    {
                        int yy = c.rising ? mid - y : mid + y;
                        if (s.named) png.Set(x, yy, (byte)(g / 4), g, (byte)(g / 4));
                        else png.Set(x, yy, (byte)(g * 0.6f), (byte)(g * 0.6f), (byte)(g * 0.6f));
                    }
                }
            r++;
        }
        png.Save(path);
    }

    static void LowSky(List<Star> all, List<Star> top, float hour, string path)
    {
        const int W = 360, H = 130;
        var png = new Png(W * 2 + 8, (H + 14) * 2);
        for (int q = 0; q < 4; q++)
        {
            int ox = (q % 2) * (W + 8), oy = (q / 2) * (H + 14);
            Font.Write(png, ox + 2, oy + 2, $"{Quarters[q]} quarter at {hour:F0} h, 0-30 deg up; circled = told apart", 1, 255, 255, 255);
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float up = 30f - y * 32f / H;
                    if (up < 0f) png.Set(ox + x, oy + 12 + y, 6, 12, 20);
                    else png.Set(ox + x, oy + 12 + y, (byte)(8 + 10 * (1f - up / 30f)), (byte)(12 + 12 * (1f - up / 30f)), (byte)(28 + 16 * (1f - up / 30f)));
                }
            float centre = q * 90f;
            foreach (var s in all)
            {
                var d = NightStars.ToWorld(s.place, hour, NightStars.HomeLatitude);
                float alt = NightStars.Altitude(d), off = Mathf.DeltaAngle(centre, NightStars.Bearing(d));
                if (alt < 0f || alt > 30f || Mathf.Abs(off) > 45f) continue;
                float px = (off + 45f) / 90f * W, py = (30f - alt) / 32f * H;
                float low = Mathf.Clamp01(Mathf.Sin(alt * Mathf.Deg2Rad) * 6f + 0.1f);
                var tint = Vector3.Lerp(new Vector3(0.75f, 0.85f, 1f), new Vector3(1f, 0.85f, 0.65f), s.warm);
                float bright = s.shine * low * 0.5f, sigma = 0.6f + 0.25f * Mathf.Sqrt(s.shine);
                for (int dy = -4; dy <= 4; dy++)
                    for (int dx = -4; dx <= 4; dx++)
                    {
                        float g = bright * Mathf.Exp(-(dx * dx + dy * dy) / (2f * sigma * sigma));
                        if (g < 0.05f) continue;
                        Add(png, ox + (int)px + dx, oy + 12 + (int)py + dy, tint * (255f * Mathf.Min(g, 1f)));
                    }
                if (top.Contains(s) && s.named)
                    for (int a = 0; a < 48; a++)
                    {
                        float t = a * Mathf.PI / 24f;
                        png.Set(ox + (int)(px + 8f * Mathf.Cos(t)), oy + 12 + (int)(py + 8f * Mathf.Sin(t)), 80, 220, 80);
                    }
            }
        }
        png.Save(path);
    }

    static void Add(Png png, int x, int y, Vector3 c)
    {
        var old = png.Get(x, y);
        png.Set(x, y, (byte)Mathf.Min(255f, old.x + c.x), (byte)Mathf.Min(255f, old.y + c.y), (byte)Mathf.Min(255f, old.z + c.z));
    }
}
