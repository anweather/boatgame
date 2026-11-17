using UnityEngine;

// Storms of their own (B50, D11's "As built"): the storms a place meets about every so many days (the pace's
// stormDays), whatever the fronts are doing. Each storm stands over a site of a triangular lattice fixed in the
// world (Spacing apart, each site nudged by the seed), and each site storms once in each of its periods, at a
// moment in the period fixed by the seed; neighbouring sites take their turns a third of a period apart. A place
// belongs most to its nearest site: a site's storm is over it wholly well inside the site's own ground (the places
// nearer it than any other), half at that ground's edge, and fades out over Edge beyond it, so every place has
// one storm overhead (over half) a period, from its own site, and its neighbours' storms only come near. Each storm keeps its shape in time whatever the period: its
// signs in order from signMinutes before (cirrus, the high veil, the grey veil, its towers building), then
// stormMinutes overhead, then it fades. None is overhead in the quiet start (quietDays). Each storm has a size
// from the seed, 0 to 1 (Size): one in greatShare is great (0.8 and up, never on a beat), the rest mostly light,
// all scaled by stormDial; what it does follows the size (Sky.FeltStrength, Local.Dark, the rain, its lightning,
// Flash), and its signs say it: a great one's towers stand taller and wider, it flashes from its towers before it
// comes, and its signs begin earlier (up to half as long again). The stormy seas (Seas): one region, its middle
// seasKm from the home island's the way the seed says, seasWideKm across, where a site's storms come so close
// together and stay so long that a storm is overhead seasShare of the time, most of them great (seasGreat); a site
// is the more of it the nearer it is, fading out over SeasThin beyond its edge, so the storms thin out. The home
// waters (Home, B55) the other way: within homeKm of the home island's middle a site storms only homeShare as often as
// anywhere (none by default), fading back to the world's rate over homeFadeKm beyond; which of its storms are kept is
// fixed by the seed. Their storms are not there to be seen, so the sky over home has only the fronts' weather, and the
// storms of the sites beyond stand on its horizon. There the fronts' own wind is eased too (Calmed): over HomeKnee it
// rises ever more slowly toward HomeCeiling (wind level 3.7), so a squall at a cold front never blows a gale at home.
// Its clock is the
// weather's time over the weather's pace, so neither the weather's pace nor the day's length changes how long
// a storm lasts, and the weather's start moves storms as it moves the rest. A pure function of the seed, the
// clock, the place and the settings (D2).
public static class Storms
{
    public const float Spacing = 8000f;
    const float RowSpacing = Spacing * 0.8660254f;
    const float Nudge = 0.15f * Spacing;
    const float Edge = 2000f;
    public const float CloudRadius = 0.65f * Spacing;
    const float Reach = 2f * Spacing;
    const float StormRamp = 90f, VeilRamp = 100f, CirrusRamp = 160f, CirrusStays = 240f, VeilsStay = 150f, TowersStay = 180f;

    public struct Site
    {
        public Vector2 at;
        public float storm, cirrus, high, mid, towers, size, flash;
        public int key;
        public double overheadAt;
    }

    public static double Clock(double weather, PaceSettings pace) => weather / pace.weatherPace;

    public static float Life(PaceSettings pace) => pace.signMinutes * 60f * EarlierAtMost + CirrusRamp - 10f + pace.stormMinutes * 60f + CirrusStays;

    const float EarlierAtMost = 1.5f;

    const float SeasThin = 4000f, SeasOverhead = 960f, SeasEdges = 80f;

    public static Vector2 SeasMiddle(int seed, PaceSettings pace)
    {
        float a = H(seed, 0, 0, 0, 77) * Mathf.PI * 2f;
        return IslandPlan.Home(seed).centre + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (pace.seasKm * 1000f);
    }

    public static float SeasRadius(PaceSettings pace) => pace.seasWideKm * 500f;

    public static float Seas(Vector2 at, Vector2 middle, PaceSettings pace)
    {
        if (pace.seasShare <= 0f || pace.seasWideKm <= 0f) return 0f;
        float r = SeasRadius(pace);
        return S(r + SeasThin, r, (at - middle).magnitude);
    }

    public static float Home(Vector2 at, Vector2 middle, PaceSettings pace)
    {
        if (pace.homeShare >= 1f) return 0f;
        float r = pace.homeKm * 1000f;
        return S(r + Mathf.Max(pace.homeFadeKm * 1000f, 1f), r, (at - middle).magnitude);
    }

    public static float Kept(float home, PaceSettings pace) => Mathf.Lerp(1f, pace.homeShare, home);

    public const float HomeKnee = 13f, HomeCeiling = 18f;

    public static float Calm(Vector2 at, WeatherCells.Systems s) => Home(at, s.homeAt, s.pace) * (1f - s.pace.homeShare);

    public static Vector2 Calmed(Vector2 wind, Vector2 at, WeatherCells.Systems s)
    {
        float v = wind.magnitude;
        if (v <= HomeKnee) return wind;
        float calm = Calm(at, s);
        if (calm <= 0f) return wind;
        float x = (v - HomeKnee) / (HomeCeiling - HomeKnee), eased = HomeKnee + (HomeCeiling - HomeKnee) * (1f - 2f / (1f + Mathf.Exp(2f * x)));
        return wind * (Mathf.Lerp(v, eased, calm) / v);
    }

    public static float Size(int seed, long i, long j, long g, PaceSettings pace, float seas = 0f)
    {
        float great = Mathf.Lerp(pace.greatShare, pace.seasGreat, seas);
        float raw = H(seed, i, j, g, 4) < great ? 0.8f + 0.2f * H(seed, i, j, g, 5) : 0.65f * H(seed, i, j, g, 5) * H(seed, i, j, g, 5);
        return Mathf.Clamp01(raw * pace.stormDial);
    }

    public static float Lead(float size, PaceSettings pace) => pace.signMinutes * 60f * Mathf.Lerp(1f, EarlierAtMost, size);

    public static float Flash(float size, float storm, float towers) =>
        S(1f / 3f, 0.75f, size) * Mathf.Max(storm, towers * S(0.55f, 1f, size));

    public static string Kind(float size) => size < 1f / 3f ? "light" : size < 0.75f ? "middling" : "great";

    public static float Spread(PaceSettings pace) => Mathf.Clamp(1f - Life(pace) / (float)pace.StormSeconds, 0f, 0.6f);

    public static void Gather(int seed, double weather, PaceSettings pace, Vector2 around, float radius, WeatherCells.Systems into)
    {
        double clock = Clock(weather, pace);
        float span = radius + Reach;
        long j0 = (long)System.Math.Floor((around.y - span) / RowSpacing), j1 = (long)System.Math.Floor((around.y + span) / RowSpacing) + 1;
        long i0 = (long)System.Math.Floor((around.x - span) / Spacing - j1 * 0.5), i1 = (long)System.Math.Floor((around.x + span) / Spacing - j0 * 0.5) + 1;
        int ni = (int)(i1 - i0 + 1), nj = (int)(j1 - j0 + 1);
        if (into.sites == null || into.sites.Length < ni * nj) into.sites = new Site[ni * nj];
        into.siteI0 = i0;
        into.siteJ0 = j0;
        into.siteNi = ni;
        into.siteNj = nj;
        double quiet = pace.QuietSeconds;
        float earliest = Lead(1f, pace);
        var seasAt = SeasMiddle(seed, pace);
        var homeAt = IslandPlan.Home(seed).centre;
        into.pace = pace;
        into.homeAt = homeAt;
        for (int b = 0; b < nj; b++)
            for (int a = 0; a < ni; a++)
            {
                long i = i0 + a, j = j0 + b;
                var site = new Site { at = Where(seed, i, j) };
                float seas = Seas(site.at, seasAt, pace);
                float kept = Kept(Home(site.at, homeAt, pace), pace);
                float over = Mathf.Lerp(pace.stormMinutes * 60f, SeasOverhead, seas);
                double period = seas <= 0f ? pace.StormSeconds : Mathf.Lerp((float)pace.StormSeconds, (SeasOverhead + SeasEdges) / Mathf.Max(pace.seasShare, 0.05f), seas);
                float spread = seas <= 0f ? Spread(pace) : Mathf.Clamp(1f - (Life(pace) - pace.stormMinutes * 60f + over) / (float)period, 0f, 0.6f);
                double phase = (((i - j) % 3 + 3) % 3) / 3.0;
                long g0 = (long)System.Math.Floor(clock / period - phase);
                for (long g = g0 - 1; g <= g0 + 1; g++)
                {
                    double overheadAt = (g + phase + 0.5 + spread * (H(seed, i, j, g, 3) - 0.5)) * period;
                    if (overheadAt - StormRamp < quiet) continue;
                    if (kept < 1f && H(seed, i, j, g, 6) >= kept) continue;
                    float u = (float)(clock - overheadAt);
                    if (u < -(earliest + CirrusRamp) || u > over + CirrusStays) continue;
                    float size = Size(seed, i, j, g, pace, seas), lead = Lead(size, pace);
                    if (u < -(lead + CirrusRamp)) continue;
                    float storm = S(-StormRamp, 0f, u) * S(over + StormRamp, over, u);
                    float towers = S(-0.35f * lead - VeilRamp, 0f, u) * S(over + TowersStay, over, u);
                    if (storm > site.storm || (site.storm <= 0f && towers > site.towers))
                    {
                        site.key = Key(i, j, g);
                        site.overheadAt = overheadAt;
                        site.size = size;
                    }
                    site.flash = Mathf.Max(site.flash, Flash(size, storm, towers));
                    site.storm = Mathf.Max(site.storm, storm);
                    site.towers = Mathf.Max(site.towers, towers);
                    site.cirrus = Mathf.Max(site.cirrus, S(-lead - CirrusRamp, -lead + 10f, u) * S(over + CirrusStays, over + 60f, u));
                    site.high = Mathf.Max(site.high, S(-0.8f * lead - VeilRamp, -0.8f * lead, u) * S(over + VeilsStay, over, u));
                    site.mid = Mathf.Max(site.mid, S(-0.55f * lead - VeilRamp, -0.55f * lead, u) * S(over + VeilsStay, over, u));
                }
                into.sites[b * ni + a] = site;
            }
    }

    public static void Hold(int seed, Vector2 near, float size, WeatherCells.Systems into)
    {
        float fj = near.y / RowSpacing;
        long cj = (long)System.Math.Round(fj), ci = (long)System.Math.Round(near.x / Spacing - fj * 0.5f);
        const int ni = 5, nj = 5;
        if (into.sites == null || into.sites.Length < ni * nj) into.sites = new Site[ni * nj];
        into.siteI0 = ci - 2;
        into.siteJ0 = cj - 2;
        into.siteNi = ni;
        into.siteNj = nj;
        for (int b = 0; b < nj; b++)
            for (int a = 0; a < ni; a++)
                into.sites[b * ni + a] = new Site { at = Where(seed, into.siteI0 + a, into.siteJ0 + b) };
        into.sites[2 * ni + 2] = new Site
        {
            at = Where(seed, ci, cj), storm = 1f, towers = 1f, cirrus = 1f, high = 1f, mid = 1f, size = size,
            flash = Flash(size, 1f, 1f), key = Key(ci, cj, 0),
        };
    }

    public static void Add(Vector2 xz, WeatherCells.Systems s, ref WeatherCells.Local l, ref float sized, ref float sizes)
    {
        if (!Nearest(xz, s, out long ci, out long cj, out long own, out float d1, out float d2)) return;
        for (long b = cj - 1; b <= cj + 1; b++)
            for (long a = ci - 1; a <= ci + 1; a++)
            {
                long k = b * s.siteNi + a;
                var site = s.sites[k];
                if (site.cirrus <= 0f && site.towers <= 0f) continue;
                float d = (site.at - xz).magnitude;
                float w = Share(k == own, d, d1, d2);
                l.storm = Mathf.Max(l.storm, w * site.storm);
                sized += w * site.storm;
                sizes += w * site.storm * site.size;
                l.cirrus = Mathf.Max(l.cirrus, w * site.cirrus);
                l.high = Mathf.Max(l.high, w * site.high);
                l.mid = Mathf.Max(l.mid, w * site.mid);
                l.overcast = Mathf.Max(l.overcast, w * site.storm * 0.7f);
                l.humidity = Mathf.Max(l.humidity, w * site.storm);
                if (site.towers <= 0f) continue;
                float r = d / (CloudRadius * Mathf.Lerp(0.85f, 1.15f, site.size));
                l.humidity = Mathf.Max(l.humidity, Mathf.Clamp01(l.humidity + site.towers * Bump(r)));
                l.tops = Mathf.Max(l.tops, site.towers * Mathf.Lerp(0.6f, 1f, site.size) * Bump(r / 0.45f));
            }
    }

    public static bool Strongest(Vector2 xz, WeatherCells.Systems s, out long i, out long j)
    {
        i = j = 0;
        if (!Nearest(xz, s, out long ci, out long cj, out long own, out float d1, out float d2)) return false;
        float best = -1f;
        for (long b = cj - 1; b <= cj + 1; b++)
            for (long a = ci - 1; a <= ci + 1; a++)
            {
                long k = b * s.siteNi + a;
                var site = s.sites[k];
                float v = Share(k == own, (site.at - xz).magnitude, d1, d2) * Mathf.Max(site.storm, 0.001f * site.towers);
                if (v <= best) continue;
                best = v;
                i = a + s.siteI0;
                j = b + s.siteJ0;
            }
        return true;
    }

    static bool Nearest(Vector2 xz, WeatherCells.Systems s, out long ci, out long cj, out long own, out float d1, out float d2)
    {
        own = -1;
        d1 = d2 = float.MaxValue;
        float fj = xz.y / RowSpacing, fi = xz.x / Spacing - fj * 0.5f;
        ci = (long)System.Math.Round(fi) - s.siteI0;
        cj = (long)System.Math.Round(fj) - s.siteJ0;
        if (s.siteNi <= 0 || ci < 1 || cj < 1 || ci >= s.siteNi - 1 || cj >= s.siteNj - 1) return false;
        for (long b = cj - 1; b <= cj + 1; b++)
            for (long a = ci - 1; a <= ci + 1; a++)
            {
                long k = b * s.siteNi + a;
                float d = (s.sites[k].at - xz).magnitude;
                if (d < d1)
                {
                    d2 = d1;
                    d1 = d;
                    own = k;
                }
                else if (d < d2) d2 = d;
            }
        return true;
    }

    public static bool SiteAt(long i, long j, WeatherCells.Systems s, out Site site)
    {
        site = default;
        long a = i - s.siteI0, b = j - s.siteJ0;
        if (s.siteNi <= 0 || a < 0 || b < 0 || a >= s.siteNi || b >= s.siteNj) return false;
        site = s.sites[b * s.siteNi + a];
        return true;
    }

    public static int Count(WeatherCells.Systems s) => s.siteNi * s.siteNj;

    static float Share(bool own, float d, float d1, float d2) => own ? S(-Edge, Edge, d2 - d1) : S(-Edge, Edge, d1 - d);

    static Vector2 Where(int seed, long i, long j) => new(
        (float)((i + j * 0.5) * Spacing) + (H(seed, i, j, 0, 1) - 0.5f) * 2f * Nudge,
        (float)(j * RowSpacing) + (H(seed, i, j, 0, 2) - 0.5f) * 2f * Nudge);

    static int Key(long i, long j, long g)
    {
        unchecked { return (int)((i * 73856093L) ^ (j * 19349663L) ^ (g * 83492791L)) & 0x3fffffff | 0x40000000; }
    }

    static float H(int seed, long i, long j, long g, int salt)
    {
        unchecked
        {
            ulong h = (ulong)seed * 0x9E3779B97F4A7C15UL ^ (ulong)i * 0xC2B2AE3D27D4EB4FUL ^ (ulong)j * 0x165667B19E3779F9UL ^ (ulong)g * 0xD6E8FEB86659FD93UL ^ (ulong)(salt + 1) * 0x27D4EB2F165667C5UL;
            h ^= h >> 33;
            h *= 0xFF51AFD7ED558CCDUL;
            h ^= h >> 33;
            h *= 0xC4CEB9FE1A85EC53UL;
            h ^= h >> 33;
            return (h & 0xFFFFFF) / 16777216f;
        }
    }

    static float S(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    static float Bump(float r) => r >= 1f ? 0f : (1f - r * r) * (1f - r * r);
}
