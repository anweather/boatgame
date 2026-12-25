// B515 (#1350), after experiment #1327: the scripted run's forced storm (Castaway.Storm: the wind at level 5.4 and a 6 m swell 260 m long down it, the sea built at once from them) measured as #1327 measured the real storm discs (trough to crest, length and steepness along the wind over three 600 m lines, the share past a breaking slope), beside forced storms that would match the greatest real disc's heart (about 9.8 m, 148 m, 1 in 15); and in each the raft adrift beam-on for five minutes from twelve starts, nobody aboard and one on her middle, with her greatest heel and whether she goes over.
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public static class Program
{
    const int Seed = QuickRun.Seed;
    const float Dt = CoreBody.PhysicsStep, Transect = 600f, TransectStep = 2f, BreakingSlope = 0.45f, RaftFor = 300f, Over = 90f;
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    static readonly Vector3 StormAt = new Vector3(2600f, 0f, -2600f);

    sealed class Hand : ICrew
    {
        public Vector3 Place { get; set; }
        public bool HasTiller => false;
        public float Steer => 0f;
        public float Throttle => 0f;
        public float OarPort => 0f;
        public float OarStarboard => 0f;
        public bool Bailing => false;
        public float Anchoring => 0f;
        public float High { get; set; } = BoatWeight.CrewHigh;
    }

    sealed class Forced
    {
        public string name;
        public float wind, swell, length;
    }

    static SeaWeather Weather(Forced f)
    {
        QuickRun.SwellSaid(out var w);
        w.windToward = new Vector2(-0.6f, -0.8f);
        w.windStrength = f.wind;
        w.gusts = 1f;
        if (f.swell >= 0f)
        {
            w.swellHeight = f.swell;
            w.swellLength = f.length;
            w.swellToward = w.windToward;
        }
        return w;
    }

    static OpenSea SeaOf(SeaWeather w)
    {
        var waves = new SeaWaves();
        waves.Build(Seed, w);
        return new OpenSea(waves) { strength = w.windStrength };
    }

    static (float height, float length, float steep, float breaking) Measure(OpenSea sea, SeaWeather w, Vector3 at)
    {
        var along = new Vector3(w.windToward.x, 0f, w.windToward.y).normalized;
        var side = new Vector3(-along.z, 0f, along.x);
        int n = (int)(Transect / TransectStep) + 1;
        var h = new float[n];
        float height = 0f, length = 0f;
        int breaking = 0;
        foreach (float off in new[] { -150f, 0f, 150f })
        {
            float mean = 0f;
            for (int i = 0; i < n; i++)
            {
                h[i] = sea.HeightAt(at + side * off + along * (i * TransectStep - Transect * 0.5f));
                mean += h[i];
            }
            mean /= n;
            float lo = float.MaxValue, hi = float.MinValue;
            int crossings = 0;
            for (int i = 0; i < n; i++)
            {
                lo = Mathf.Min(lo, h[i]);
                hi = Mathf.Max(hi, h[i]);
                if (i == 0) continue;
                if (Mathf.Abs(h[i] - h[i - 1]) / TransectStep > BreakingSlope) breaking++;
                if ((h[i] - mean) * (h[i - 1] - mean) < 0f) crossings++;
            }
            height += Mathf.Max(hi - lo, 0.01f) / 3f;
            length += (crossings > 0 ? 2f * Transect / crossings : 2f * Transect) / 3f;
        }
        return (height, length, length / height, breaking * 100f / (3 * (n - 1)));
    }

    static float Tipped(CoreBody b)
    {
        var down = b.InverseTransformDirection(Vector3.down);
        float a = Mathf.Asin(Mathf.Clamp01(new Vector2(down.x, down.z).magnitude)) * Mathf.Rad2Deg;
        return down.y > 0f ? 180f - a : a;
    }

    static (float most, bool over) Adrift(SeaWeather w, double start, int aboard)
    {
        var sea = SeaOf(w);
        var at = StormAt;
        at.y = 0f;
        sea.waves.Advance(start);
        var wind = new Vector3(w.windToward.x, 0f, w.windToward.y).normalized;
        var boat = new CoreBoat(BoatDesign.Raft, sea, at, Mathf.Atan2(wind.x, wind.z) * Mathf.Rad2Deg + 90f);
        for (int i = 0; i < aboard; i++) boat.crew.Add(new Hand { Place = Vector3.zero });
        boat.time = start;
        boat.LayOnSea();
        boat.wind = w.Wind;
        float most = 0f;
        for (float t = 0f; t < RaftFor; t += Dt)
        {
            boat.Tick(Dt);
            float heel = Tipped(boat.body);
            most = Mathf.Max(most, heel);
            if (heel > Over) return (most, true);
        }
        return (most, false);
    }

    public static void Main(string[] args)
    {
        var cases = args.Length > 0 && args[0] == "match" ? new[]
        {
            new Forced { name = "level 4.8, a 4 m swell 300 m long", wind = 4.8f, swell = 4f, length = 300f },
            new Forced { name = "level 4.8, a 5 m swell 300 m long", wind = 4.8f, swell = 5f, length = 300f },
            new Forced { name = "level 5.0, a 4 m swell 300 m long", wind = 5.0f, swell = 4f, length = 300f },
            new Forced { name = "level 4.6, a 5 m swell 350 m long", wind = 4.6f, swell = 5f, length = 350f },
            new Forced { name = "level 4.5, a 6 m swell 300 m long", wind = 4.5f, swell = 6f, length = 300f },
            new Forced { name = "level 4.4, a 6 m swell 320 m long", wind = 4.4f, swell = 6f, length = 320f },
            new Forced { name = "level 4.3, a 6.5 m swell 330 m long", wind = 4.3f, swell = 6.5f, length = 330f },
            new Forced { name = "level 4.4, a 5.5 m swell 340 m long", wind = 4.4f, swell = 5.5f, length = 340f },
        } : new[]
        {
            new Forced { name = "as the run forces it: level 5.4, a 6 m swell 260 m long", wind = 5.4f, swell = 6f, length = 260f },
            new Forced { name = "level 5.4, the forced swell left out (the day's own swell)", wind = 5.4f, swell = -1f },
            new Forced { name = "level 5.4, a 3 m swell 260 m long", wind = 5.4f, swell = 3f, length = 260f },
            new Forced { name = "level 5.0, the day's own swell", wind = 5.0f, swell = -1f },
            new Forced { name = "level 5.9 (the greatest disc's), the day's own swell", wind = 5.9f, swell = -1f },
            new Forced { name = "level 4.8, the day's own swell", wind = 4.8f, swell = -1f },
        };
        var o = new StringBuilder();
        o.AppendLine("| forced storm | Hs (m) | trough to crest along 600 m (m) | length (m) | steepness (1 in) | past a breaking slope (%) | rafts over, nobody aboard | most heel, median | rafts over, one aboard | most heel, median |");
        o.AppendLine("|---|---|---|---|---|---|---|---|---|---|");
        var starts = Enumerable.Range(0, 12).Select(k => QuickRun.TourClock + 600.0 + k * 97.0).ToArray();
        foreach (var c in cases)
        {
            var w = Weather(c);
            var sea = SeaOf(w);
            float hh = 0f, ll = 0f, br = 0f;
            int m = 0;
            foreach (double t in starts)
            {
                sea.waves.Advance(t);
                var at = StormAt;
                at.y = 0f;
                var r = Measure(sea, w, at);
                hh += r.height;
                ll += r.length;
                br += r.breaking;
                m++;
            }
            var fates = new (float, bool)[2, starts.Length];
            Parallel.For(0, 2 * starts.Length, new ParallelOptions { MaxDegreeOfParallelism = 6 }, j => fates[j / starts.Length, j % starts.Length] = Adrift(w, starts[j % starts.Length], j / starts.Length));
            string Fates(int a)
            {
                var heels = Enumerable.Range(0, starts.Length).Select(k => fates[a, k].Item1).OrderBy(x => x).ToArray();
                int over = Enumerable.Range(0, starts.Length).Count(k => fates[a, k].Item2);
                return string.Format(Inv, "{0} of {1} | {2:0}", over, starts.Length, heels[heels.Length / 2]);
            }
            o.AppendLine(string.Format(Inv, "| {0} | {1:0.0} | {2:0.0} | {3:0} | {4:0.0} | {5:0.00} | {6} | {7} |", c.name, sea.waves.SignificantHeight, hh / m, ll / m, ll / hh, br / m, Fates(0), Fates(1)));
            System.Console.Error.WriteLine(c.name + ": done");
        }
        System.Console.Write(o.ToString());
    }
}
