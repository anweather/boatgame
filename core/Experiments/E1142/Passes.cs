using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// Every storm that rains on a set of places over the open sea in the seed's own weather, timed at each place: when the wind rises and turns and when the rain begins, today and with the trial gust front at several leads, and when the front's dark line is first seen from a deck.
public static class Passes
{
    public const double Coarse = 20.0, Fine = 4.0, Before = 1100.0, After = 300.0;
    public const float RainFrom = 0.35f, Half = 0.5f;
    public static readonly float[] Leads = { 300f, 600f, 1000f, 1500f, 2000f };

    public sealed class Pass
    {
        public string kind;
        public float size, today, todayRise, ownTurn;
        public bool cameAcross;
        public float[] ahead = new float[Leads.Length], turn = new float[Leads.Length];
        public float[,] seen = new float[Leads.Length, Program.Eyes.Length];
    }

    public sealed class Blown
    {
        public long samples, wet, todayBlown, homeSamples;
        public long[] front = new long[Leads.Length], home = new long[Leads.Length];
        public int[] onsets = new int[Leads.Length], dry = new int[Leads.Length];
        public void Add(Blown o)
        {
            samples += o.samples;
            wet += o.wet;
            todayBlown += o.todayBlown;
            homeSamples += o.homeSamples;
            for (int i = 0; i < Leads.Length; i++)
            {
                front[i] += o.front[i];
                home[i] += o.home[i];
                onsets[i] += o.onsets[i];
                dry[i] += o.dry[i];
            }
        }
    }

    public static Vector2[] Places()
    {
        var list = new List<Vector2>();
        foreach (float km in new[] { 25f, 50f })
            for (int k = 0; k < 8; k++)
            {
                float a = (k * 45f + (km > 30f ? 22.5f : 0f)) * Mathf.Deg2Rad;
                list.Add(World.HomeCentre + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * km * 1000f);
            }
        return list.ToArray();
    }

    static bool Strongest(Vector2 at, WeatherCells.Systems s, float lead, out GustFrontTrial.Front front, out GustFrontTrial.Blow blow)
    {
        front = default;
        blow = new GustFrontTrial.Blow { toEdge = float.NegativeInfinity };
        bool any = false;
        for (int i = 0; i < Storms.Count(s); i++)
            for (int k = 0; k < 2; k++)
            {
                if (!GustFrontTrial.Of(k == 0 ? s.sites[i].Own : s.sites[i].other, lead, out var f)) continue;
                if ((f.at - at).sqrMagnitude > 14000f * 14000f) continue;
                var b = GustFrontTrial.At(f, at);
                if (any && (b.share < blow.share || b.share == blow.share && b.toEdge <= blow.toEdge)) continue;
                any = true;
                front = f;
                blow = b;
            }
        return any;
    }

    public static (List<Pass> passes, Blown blown) Run(int seed, double from, double span)
    {
        var places = Places();
        var pace = PaceSettings.Default;
        var found = new List<Pass>[places.Length];
        var counts = new Blown[places.Length];
        Parallel.For(0, places.Length, p =>
        {
            var s = new WeatherCells.Systems();
            var at = places[p];
            var ringed = World.HomeCentre + (at - World.HomeCentre).normalized * (pace[Storms.HomeKm] * 1000f);
            var list = new List<Pass>();
            var c = new Blown();
            var blew = new bool[Leads.Length];
            var began = Enumerable.Repeat(double.NaN, Leads.Length).ToArray();
            bool was = true;
            double lastWet = double.NegativeInfinity;
            for (double t = from; t < from + span; t += Coarse)
            {
                WeatherCells.Now(seed, pace.Weather(t), pace, at, s, WeatherAhead.Near);
                float storm = Storms.StormAt(at, s);
                c.samples++;
                bool wet = storm >= Half;
                if (wet)
                {
                    c.wet++;
                    lastWet = t;
                }
                if (Mathf.SmoothStep(0f, 1f, storm / 0.75f) >= Half) c.todayBlown++;
                for (int l = 0; l < Leads.Length; l++)
                {
                    bool blows = Strongest(at, s, Leads[l], out _, out var b) && b.share >= Half;
                    if (blows) c.front[l]++;
                    if (blows && !blew[l])
                    {
                        c.onsets[l]++;
                        began[l] = t;
                    }
                    if (!blows && blew[l] && lastWet < began[l]) c.dry[l]++;
                    blew[l] = blows;
                }
                if (wet && !was) list.Add(Time(seed, at, t, pace));
                was = wet;
                if ((int)(t / Coarse) % 6 != 0) continue;
                WeatherCells.Now(seed, pace.Weather(t), pace, ringed, s, WeatherAhead.Near);
                c.homeSamples++;
                for (int l = 0; l < Leads.Length; l++)
                    if (Strongest(ringed, s, Leads[l], out _, out var b) && b.share >= Half) c.home[l]++;
            }
            found[p] = list.Where(x => x != null).ToList();
            counts[p] = c;
        });
        var sum = new Blown();
        foreach (var c in counts) sum.Add(c);
        return (found.SelectMany(x => x).ToList(), sum);
    }

    static Pass Time(int seed, Vector2 at, double wetAt, PaceSettings pace)
    {
        var s = new WeatherCells.Systems();
        int n = (int)((Before + After) / Fine) + 1;
        double rain = double.NaN, todayHalf = double.NaN, low = double.NaN, high = double.NaN;
        var pass = new Pass();
        var front = Enumerable.Repeat(double.NaN, Leads.Length).ToArray();
        var line = new double[Leads.Length, Program.Eyes.Length];
        for (int l = 0; l < Leads.Length; l++)
            for (int e = 0; e < Program.Eyes.Length; e++) line[l, e] = double.NaN;
        for (int i = n - 1; i >= 0; i--)
        {
            double t = wetAt - Before + i * Fine;
            WeatherCells.Now(seed, pace.Weather(t), pace, at, s, WeatherAhead.Near);
            float storm = Storms.StormAt(at, s);
            if (t <= wetAt && storm < RainFrom && double.IsNaN(rain))
            {
                rain = t + Fine;
                WeatherCells.Now(seed, pace.Weather(rain), pace, at, s, WeatherAhead.Near);
                float best = 0f;
                for (int k = 0; k < Storms.Count(s); k++)
                    foreach (var d in new[] { s.sites[k].Own, s.sites[k].other })
                    {
                        float w = Storms.Rain((d.at - at).magnitude, d.size) * d.storm;
                        if (w <= best) continue;
                        best = w;
                        pass.size = d.size;
                        pass.cameAcross = d.storm >= 0.9f;
                    }
                WeatherCells.Now(seed, pace.Weather(t), pace, at, s, WeatherAhead.Near);
            }
            float share = Mathf.SmoothStep(0f, 1f, storm / 0.75f);
            if (t <= wetAt + 200.0 && share >= Half && double.IsNaN(low)) todayHalf = t;
            if (t <= wetAt + 200.0 && share >= 0.9f && double.IsNaN(low)) high = t;
            if (!double.IsNaN(rain) && share < 0.1f && double.IsNaN(low)) low = t + Fine;
            if (double.IsNaN(rain)) continue;
            for (int l = 0; l < Leads.Length; l++)
            {
                bool any = Strongest(at, s, Leads[l], out var f, out var b);
                bool blows = any && b.share >= Half;
                if (blows && (double.IsNaN(front[l]) ? t >= rain - 30.0 : t >= front[l] - 1.5 * Fine))
                {
                    front[l] = t;
                    var own = WeatherCells.Wind(seed, at, s);
                    pass.turn[l] = Vector2.Angle(own, b.toward);
                }
                if (double.IsNaN(front[l]) || blows) continue;
                for (int e = 0; e < Program.Eyes.Length; e++)
                {
                    bool sees = any && f.storm >= Half && -b.toEdge <= Program.SeenFrom(Program.Eyes[e].up, Leads[l], 1f);
                    if (sees && (double.IsNaN(line[l, e]) ? t >= front[l] - 30.0 : t >= line[l, e] - 1.5 * Fine)) line[l, e] = t;
                }
            }
        }
        if (double.IsNaN(rain) || double.IsNaN(low) || double.IsNaN(high)) return null;
        pass.kind = Storms.Kind(pass.size);
        pass.today = (float)(rain - todayHalf);
        pass.todayRise = (float)(high - low);
        for (int l = 0; l < Leads.Length; l++)
        {
            pass.ahead[l] = double.IsNaN(front[l]) ? 0f : (float)(rain - front[l]);
            for (int e = 0; e < Program.Eyes.Length; e++) pass.seen[l, e] = double.IsNaN(line[l, e]) || double.IsNaN(front[l]) ? 0f : (float)(front[l] - line[l, e]);
        }
        return pass;
    }
}
