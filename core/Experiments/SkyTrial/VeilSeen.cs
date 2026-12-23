using System;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

// How much of a ring or a pair of sun dogs the game's own weather draws (experiments #1289, #1290): the veil is read where the shader reads it, 9 km up along each way, from the seed's weather round a crew off home, and past the weather map's edge from the map's mean as Region2Soft does.
public static class VeilSeen
{
    const double Every = 60.0, Days = 12.0;
    static readonly float[] Away = { 0f, 30f, 60f, 100f, 150f };
    const float Shown = 0.3f, Half = WeatherCells.MapSize * 0.5f;
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public sealed class Moment
    {
        public int seed, place, run;
        public float km;
        public double world;
        public float hour, sunUp, high, mid;
        public string says;
        public float ring, ringHere, bare, covered, dogsWeak, dogsStrong, dogsHere;
        public Vector2 at;
        public bool named, dogsUp, decked;
    }

    static Moment[] all;

    static Moment[] All()
    {
        if (all != null) return all;
        PlanFacesFilled.Fill();
        var pace = PaceSettings.Default;
        int n = (int)(Days * pace.DaySeconds / Every);
        var made = new Moment[3 * Places * n];
        Parallel.For(0, made.Length, () => new WeatherCells.Systems(), (k, _, systems) =>
        {
            int run = k / n, place = run % Places;
            double world = 1200.0 + k % n * Every;
            made[k] = At(1 + run / Places, place, world, pace, systems);
            made[k].run = run;
            return systems;
        }, _ => { });
        return all = made;
    }

    static int Places => 1 + (Away.Length - 1) * 2;

    static Vector2 Place(int k, out float km)
    {
        km = k == 0 ? 0f : Away[(k + 1) / 2];
        return World.HomeCentre + new Vector2(k == 0 ? 0f : k % 2 == 0 ? km : -km, k == 0 ? -1.5f : 0f) * 1000f;
    }

    static Moment At(int seed, int place, double world, PaceSettings pace, WeatherCells.Systems systems)
    {
        var at = Place(place, out float km);
        double now = pace.Weather(world);
        var toward = WeatherCells.Steering(seed) * 8f;
        var drift = new Vector2((float)(toward.x * now), (float)(toward.y * now));
        WeatherCells.Now(seed, now, pace, at, systems);
        var here = WeatherCells.At(seed, at, drift, systems).Seen;
        var m = new Moment { seed = seed, place = place, km = km, at = at, world = world, hour = pace.HourAt(world, 0f, at), high = here.high, mid = here.mid };
        m.says = WeatherHere.Summary(here, at, systems, false);
        m.named = m.says.StartsWith("a milky veil", StringComparison.Ordinal);
        m.decked = here.overcast > 0.4f || here.humidity >= 0.8f;
        var sun = Sky.SunDirection(m.hour, Warmth.Latitude(at.y));
        m.sunUp = Mathf.Asin(sun.y) * Mathf.Rad2Deg;
        if (m.sunUp < 2f || !m.named && here.high < 0.05f && m.sunUp > 40f) return m;
        float meanHigh = 0f, meanMid = 0f;
        const int g = 10;
        for (int j = 0; j < g; j++)
            for (int i = 0; i < g; i++)
            {
                var l = WeatherCells.At(seed, at + new Vector2((i + 0.5f) / g - 0.5f, (j + 0.5f) / g - 0.5f) * WeatherCells.MapSize, drift, systems).Seen;
                meanHigh += l.high / (g * g);
                meanMid += l.mid / (g * g);
            }
        float over = here.high * (1f - here.mid);
        float Open(Vector3 d, out float grey, out float own)
        {
            grey = own = 0f;
            if (d.y < 0.02f) return float.NaN;
            var off = new Vector2(d.x, d.z) * (9000f / d.y);
            float past = Mathf.Clamp01((Mathf.Max(Mathf.Abs(off.x), Mathf.Abs(off.y)) - Half) / (WeatherCells.MapSize * 0.25f));
            var l = past < 1f ? WeatherCells.At(seed, at + off, drift, systems).Seen : default;
            float high = Mathf.Lerp(l.high, meanHigh, past);
            float under = Mathf.Lerp(l.mid, meanMid, past);
            var near = new Vector2(d.x, d.z) * (4500f / d.y);
            grey = Mathf.Max(Mathf.Abs(near.x), Mathf.Abs(near.y)) < Half ? WeatherCells.At(seed, at + near, drift, systems).Seen.mid : meanMid;
            grey = Mathf.Clamp01(grey * 1.15f);
            own = high * (1f - under);
            return own * (1f - grey);
        }
        var side = Vector3.Cross(Vector3.up, sun).normalized;
        var up = Vector3.Cross(sun, side);
        int seen = 0, drawn = 0, withHere = 0, bare = 0, covered = 0;
        for (int i = 0; i < 24; i++)
        {
            float r = i * 15f * Mathf.Deg2Rad, a = 22.3f * Mathf.Deg2Rad;
            float open = Open(sun * Mathf.Cos(a) + (side * Mathf.Cos(r) + up * Mathf.Sin(r)) * Mathf.Sin(a), out float grey, out float own);
            if (float.IsNaN(open)) continue;
            seen++;
            if (open >= Shown) drawn++;
            else if (own < Shown) bare++;
            else covered++;
            if (Mathf.Max(own, over) * (1f - grey) >= Shown) withHere++;
        }
        seen = Mathf.Max(seen, 1);
        m.ring = drawn / (float)seen;
        m.ringHere = withHere / (float)seen;
        m.bare = bare / (float)seen;
        m.covered = covered / (float)seen;
        if (m.sunUp > 32f) return m;
        m.dogsUp = true;
        float bearing = Mathf.Atan2(sun.x, sun.z) * Mathf.Rad2Deg, away = HaloTrial.DogAway(m.sunUp, HaloTrial.Ice.y) + 0.5f;
        float left = Open(SkySum.View(bearing - away, m.sunUp), out float greyLeft, out _), right = Open(SkySum.View(bearing + away, m.sunUp), out float greyRight, out _);
        m.dogsWeak = Mathf.Min(left, right);
        m.dogsStrong = Mathf.Max(left, right);
        m.dogsHere = Mathf.Max(m.dogsStrong, over * (1f - Mathf.Min(greyLeft, greyRight)));
        return m;
    }

    static float Share(System.Collections.Generic.IEnumerable<Moment> of, Func<Moment, bool> that)
    {
        var list = of.ToList();
        return list.Count == 0 ? 0f : list.Count(that) / (float)list.Count * 100f;
    }

    static string Row(System.Collections.Generic.List<Moment> b) => string.Format(Inv, " {0:0}% | {1:0}% | {2:0}% | {3:0}% | {4:0}% | {5:0}% | {6:0}% |\n", Share(b, m => m.ring > 0.99f), Share(b, m => m.ring >= 0.5f), Share(b, m => m.ring <= 0f),
        b.Count == 0 ? 0f : b.Average(m => m.bare) * 100f, b.Count == 0 ? 0f : b.Average(m => m.covered) * 100f, Share(b, m => m.ringHere > 0.99f), Share(b, m => m.ringHere >= 0.5f));

    public static Moment Usual(float lowest, float highest, Func<Moment, bool> that)
    {
        var some = All().Where(m => m.named && m.sunUp >= lowest && m.sunUp < highest && that(m)).OrderBy(m => m.ring).ToList();
        return some[some.Count / 2];
    }

    public static void WriteMap(Moment m, string prefix)
    {
        var systems = new WeatherCells.Systems();
        var toward = WeatherCells.Steering(m.seed) * 8f;
        double now = PaceSettings.Default.Weather(m.world);
        WeatherCells.Now(m.seed, now, PaceSettings.Default, m.at, systems);
        var bake = new WeatherMapBake();
        bake.Begin(m.seed, m.at.x - Half, m.at.y - Half, WeatherCells.MapSize / WeatherMapBake.Texels, new Vector2((float)(toward.x * now), (float)(toward.y * now)), systems);
        bake.Bake();
        Packed(prefix + "_CloudRegion.f32", bake.weather);
        Packed(prefix + "_CloudRegion2.f32", bake.sheets);
    }

    static void Packed(string path, uint[] data)
    {
        int n = WeatherMapBake.Texels;
        var level = new float[n * n * 4];
        for (int i = 0; i < level.Length; i++) level[i] = ((data[i / 4] >> (8 * (i % 4))) & 255u) / 255f;
        var all = level.ToList();
        for (int m = n / 2; m >= 1; m /= 2)
        {
            var next = new float[m * m * 4];
            for (int y = 0; y < m; y++)
                for (int x = 0; x < m; x++)
                    for (int c = 0; c < 4; c++)
                    {
                        int w = m * 2;
                        next[(y * m + x) * 4 + c] = (level[(2 * y * w + 2 * x) * 4 + c] + level[(2 * y * w + 2 * x + 1) * 4 + c] + level[((2 * y + 1) * w + 2 * x) * 4 + c] + level[((2 * y + 1) * w + 2 * x + 1) * 4 + c]) / 4f;
                    }
            all.AddRange(next);
            level = next;
        }
        var bytes = new byte[all.Count * 4];
        Buffer.BlockCopy(all.ToArray(), 0, bytes, 0, bytes.Length);
        System.IO.File.WriteAllBytes(path, bytes);
    }

    public static string Ring()
    {
        var day = All().Where(m => m.sunUp >= 2f).ToList();
        var said = day.Where(m => m.named).ToList();
        var r = new StringBuilder();
        r.Append(string.Format(Inv, "Seeds 1 to 3, {0:0} days each, a look every {1:0} s, at nine places on home's latitude (1.5 km off home, and 30, 60, 100 and 150 km east and west), the sun 2 degrees up or more: {2} looks. The weather line names the halo in {3} of them ({4:0.0}% of the day). A part of the ring counts as drawn where the open veil there is {5} or more.\n\n", Days, Every, day.Count, said.Count, Share(day, m => m.named), Shown));
        r.Append("| how far from home | looks | high veil over 0.4 | grey veil over 0.4 | the line names a halo |\n|---|---|---|---|---|\n");
        foreach (float km in Away)
        {
            var b = day.Where(m => m.km == km).ToList();
            r.Append(string.Format(Inv, "| {0:0} km | {1} | {2:0.0}% | {3:0.0}% | {4:0.0}% |\n", km, b.Count, Share(b, m => m.high > 0.4f), Share(b, m => m.mid > 0.4f), Share(b, m => m.named)));
        }
        r.Append(string.Format(Inv, "\nIn {0:0}% of the looks where the line names a halo the crew stands under a deck of low cloud (overcast over 0.4 or humidity 0.8 or more), which hides the sun and most of any ring; the line is said all the same, since it asks after the deck later. Without a deck the halo is named in {1:0.0}% of the day.\n\n", Share(said, m => m.decked), Share(day, m => m.named && !m.decked)));
        r.Append("| sun's height | looks the line names a halo | ring wholly drawn | half or more drawn | none drawn | the part missing for want of veil | the part under grey veil | lit by the veil overhead: wholly | half or more |\n|---|---|---|---|---|---|---|---|---|\n");
        foreach (var (lo, hi) in new[] { (2f, 15f), (15f, 35f), (35f, 55f), (55f, 90f) })
        {
            var b = said.Where(m => m.sunUp >= lo && m.sunUp < hi).ToList();
            r.Append(string.Format(Inv, "| {0:0} to {1:0} | {2} |{3}", lo, hi, b.Count, Row(b)));
        }
        r.Append(string.Format(Inv, "| all | {0} |{1}", said.Count, Row(said)));
        var clear = said.Where(m => !m.decked).ToList();
        r.Append(string.Format(Inv, "| all, no deck | {0} |{1}", clear.Count, Row(clear)));
        r.Append(string.Format(Inv, "\nA level look (60 degrees tall) holds the lowest part of the ring only while the sun is under {0:0} degrees: {1:0}% of the looks the line names. Half a ring or more is drawn in {2:0.0}% of the looks where the line does not name it.\n", 30f + 22f, Share(said, m => m.sunUp < 52f), Share(day.Where(m => !m.named), m => m.ring >= 0.5f)));
        return r.ToString();
    }

    public static string Dogs()
    {
        var low = All().Where(m => m.dogsUp).ToList();
        var r = new StringBuilder();
        r.Append(string.Format(Inv, "The same looks with the sun 2 to 32 degrees up: {0}. A dog counts as drawn where the open veil at its place is {1} or more.\n\n", low.Count, Shown));
        r.Append("| sun's height | how far off the veil is read | looks | both dogs | one or both | the line names a halo | of those, one or both dogs | dogs with no veil named | with the veil overhead too: one or both | of the named |\n|---|---|---|---|---|---|---|---|---|---|\n");
        foreach (var (lo, hi) in new[] { (2f, 8f), (8f, 15f), (15f, 25f), (25f, 32f) })
        {
            var b = low.Where(m => m.sunUp >= lo && m.sunUp < hi).ToList();
            var said = b.Where(m => m.named).ToList();
            r.Append(string.Format(Inv, "| {0:0} to {1:0} | {2:0} to {3:0} km | {4} | {5:0.0}% | {6:0.0}% | {7:0.0}% | {8:0}% | {9:0.0}% | {10:0.0}% | {11:0}% |\n", lo, hi, 9f / Mathf.Tan(hi * Mathf.Deg2Rad), 9f / Mathf.Tan(lo * Mathf.Deg2Rad), b.Count,
                Share(b, m => m.dogsWeak >= Shown), Share(b, m => m.dogsStrong >= Shown), Share(b, m => m.named), Share(said, m => m.dogsStrong >= Shown), Share(b, m => !m.named && m.dogsStrong >= Shown), Share(b, m => m.dogsHere >= Shown), Share(said, m => m.dogsHere >= Shown)));
        }
        return r.ToString();
    }

    public static (int days, int with, double seconds) DogDays()
    {
        var low = All().Where(m => m.dogsUp).ToList();
        double day = PaceSettings.Default.DaySeconds;
        var dogs = low.Where(m => m.dogsStrong >= Shown).ToList();
        return ((int)(3 * Places * Days), dogs.Select(m => (m.run, (int)(m.world / day))).Distinct().Count(), dogs.Count * Every);
    }

    public static (int followed, int of) Followed(double within) => Followed(within, m => m.dogsStrong >= Shown);

    public static (int followed, int of) FollowedOverhead(double within) => Followed(within, m => m.high * (1f - m.mid) >= Shown);

    public static (int followed, int of) Usually(double within) => Followed(within, _ => true);

    static (int followed, int of) Followed(double within, Func<Moment, bool> that)
    {
        var by = All();
        int followed = 0, of = 0;
        for (int i = 0; i < by.Length; i++)
        {
            if (!by[i].dogsUp || Bad(by[i]) || !that(by[i])) continue;
            of++;
            for (int j = i + 1; j < by.Length && by[j].run == by[i].run && by[j].world - by[i].world <= within; j++)
                if (Bad(by[j]))
                {
                    followed++;
                    break;
                }
        }
        return (followed, of);
    }

    static bool Bad(Moment m) => m.mid > 0.4f || m.says.Contains("rain") || m.says.Contains("storm</b>");
}
