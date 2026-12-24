using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// #1723's first question, asked of the core's own winds, ten worlds, a year (48 days) of moments, along every edge between two belts of the open sea: do the winds felt either side of it blow together or apart, how far do they turn, how light is it between them, how wide is that, how often has the weather taken the belts away there, and how often is each thing a crew would read from a line of cloud, or from a clear lane, wrong.
public static class Truth
{
    public static readonly float[] Off = { -4000f, -2000f, -1500f, -1000f, -750f, -500f, -250f, 0f, 250f, 500f, 750f, 1000f, 1500f, 2000f, 4000f };
    const float LandBlows = 3f;
    public static bool Breezes = true;
    const int Worlds = 10, YearDays = 48, PlacesAnEdge = 4;
    public static double Every = 700.0;

    public sealed class Look
    {
        public bool meets, storm, front;
        public float reach;
        public Vector2[] wind;
        public float[] level;
        public float ownSouth, ownNorth;

        static int I(float off) => Array.IndexOf(Off, off);

        public Vector2 W(float off) => wind[I(off)];

        public float L(float off) => level[I(off)];

        public float Together => W(-2000f).y - W(2000f).y;

        public float Turn => Vector2.Angle(W(-4000f), W(4000f));

        public float Between => Off.Select((o, i) => (o, i)).Where(p => Mathf.Abs(p.o) <= 750f).Min(p => wind[p.i].magnitude) / Mathf.Max(0.1f, 0.5f * (W(-4000f).magnitude + W(4000f).magnitude));

        public float LightWide
        {
            get
            {
                float half = 0.25f * (W(-4000f).magnitude + W(4000f).magnitude), wide = 0f;
                for (int i = 1; i < Off.Length; i++) if (Mathf.Abs(Off[i]) <= 4000f && Mathf.Abs(Off[i - 1]) <= 4000f && 0.5f * (wind[i].magnitude + wind[i - 1].magnitude) < half) wide += Off[i] - Off[i - 1];
                return wide;
            }
        }

        public bool Broken => storm || front;

        public bool NearLand => reach > 0.1f;
    }

    public static float GivesWay(Vector2 at, WeatherCells.Systems s)
    {
        float most = 0f;
        for (int i = 0; i < s.lowCount; i++)
        {
            var low = s.lows[i];
            var rel = at - low.at;
            if (rel.sqrMagnitude > 95000f * 95000f) continue;
            WeatherCells.Lines(low, rel, s.ahead, s.right, out float sw, out float dw, out float sc, out float dc);
            const float length = WeatherCells.FrontLength;
            float ww = low.depth * S(-15000f, 0f, sw) * S(length, length - 20000f, sw), wc = low.depth * S(-10000f, 0f, sc) * S(length, length - 20000f, sc);
            most = Mathf.Max(most, FrontWind.Share(low.depth, ww, wc, sw * 0.001f, dw * 0.001f, sc * 0.001f, dc * 0.001f, rel.magnitude * 0.001f));
        }
        return most;
    }

    static float S(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    static IEnumerable<(int seed, float x, int edge)> Places()
    {
        for (int seed = 1; seed <= Worlds; seed++)
        {
            var belts = WindBelts.For(seed, PaceSettings.Default);
            for (int e = -12; e <= 12; e++)
                for (int k = 0; k < PlacesAnEdge; k++)
                {
                    float x = World.West + (k + Seeded.Cell(seed, e, k, 17230)) / PlacesAnEdge * World.Around, y = belts.offset + belts.Edge(x) + e * belts.width;
                    if (y - 8000f < World.South || y + 8000f > World.North) continue;
                    if (WindBelts.EdgeShare(new Vector2(x, y - 8000f)) > 0.05f || WindBelts.EdgeShare(new Vector2(x, y + 8000f)) > 0.05f) continue;
                    yield return (seed, x, e);
                }
        }
    }

    static Look At(int seed, float x, int edge, double world, PaceSettings pace, WeatherCells.Systems s)
    {
        var belts = WindBelts.For(seed, pace);
        var on = new Vector2(x, belts.offset + belts.Edge(x) + edge * belts.width);
        double weather = pace.Weather(world);
        WeatherCells.Now(seed, weather, pace, on, s, 10000f);
        var drift = WeatherCells.Steering(seed) * 8f;
        var by = new Vector2((float)(drift.x * weather), (float)(drift.y * weather));
        var look = new Look { meets = !belts.Trade(on - new Vector2(0f, 500f)), wind = new Vector2[Off.Length], level = new float[Off.Length] };
        for (int i = 0; i < Off.Length; i++)
        {
            var at = on + new Vector2(0f, Off[i]);
            var l = WeatherCells.At(seed, at, by, s);
            var own = WeatherCells.Wind(seed, at, s, out float still);
            var breeze = LandAndSeaBreeze.At(seed, at, pace.HourAt(world, 0f, at), pace, l.overcast);
            look.wind[i] = Breezes ? LandAndSeaBreeze.Blow(own, RuiningStorm.Hushes(l.storm, at, s.ruin), breeze, still) : own;
            look.level[i] = WeatherHere.FeltStrength(look.wind[i], l, still);
            if (Mathf.Abs(Off[i]) > 4000f) continue;
            look.storm |= l.storm > 0.1f;
            look.front |= GivesWay(at, s) > 0.25f;
            look.reach = Mathf.Max(look.reach, LandAndSeaBreeze.At(seed, at, LandBlows, pace).share);
        }
        var trade = WindBelts.Toward(WindBelts.TradeFrom);
        look.ownSouth = Vector2.Angle(look.W(-4000f), look.meets ? -trade : trade);
        look.ownNorth = Vector2.Angle(look.W(4000f), look.meets ? trade : -trade);
        return look;
    }

    static float Of(IEnumerable<float> all, float share)
    {
        var v = all.OrderBy(x => x).ToArray();
        return v.Length == 0 ? 0f : v[Mathf.RoundToInt(share * (v.Length - 1))];
    }

    static ((int seed, float x, int edge)[] places, int moments, Look[] all) Looks(PaceSettings pace, double every, double later)
    {
        var places = Places().ToArray();
        int moments = (int)(YearDays * pace.DaySeconds / every);
        var all = new Look[places.Length * moments];
        Parallel.For(0, places.Length, () => new WeatherCells.Systems(), (p, _, s) =>
        {
            for (int m = 0; m < moments; m++)
                all[p * moments + m] = At(places[p].seed, places[p].x, places[p].edge, pace.DaySeconds + (m + Seeded.Cell(places[p].seed, p, m, 17231)) * every + later, pace, s);
            return s;
        }, _ => { });
        return (places, moments, all);
    }

    static string Percent(int some, int of) => of == 0 ? "-" : $"{100f * some / of:0}%";

    static bool Meets(Look l) => l.meets ? l.Together > 0f : l.Together < 0f;

    static string Wrong(IEnumerable<Look> looks, bool meets)
    {
        var v = looks.Where(l => l.meets == meets).ToArray();
        return $"{Percent(v.Count(l => !Meets(l)), v.Length)} / {Percent(v.Count(l => l.Turn < 90f), v.Length)}";
    }

    public static void SayMore(string folder)
    {
        using var file = new StreamWriter(Path.Combine(folder, "more.md")) { NewLine = "\n" };
        void Line(string s) { Console.WriteLine(s); file.WriteLine(s); }
        var pace = PaceSettings.Default;
        pace[Calm.CalmDays] = 0f;
        pace[Fog.FogDays] = 0f;
        const double every = 1900.0;
        var (places, moments, now) = Looks(pace, every, 0.0);
        Line("Every cell: the winds do not blow as the sign says (together under the line, apart under the clear lane) / they turn by less than 90 degrees from 4 km south to 4 km north.");
        Line("");
        Line("## World by world, no storm or front there");
        Line("");
        Line("| world | the line | the clear lane |");
        Line("|---|---|---|");
        for (int seed = 1; seed <= Worlds; seed++)
        {
            var these = now.Where((l, i) => places[i / moments].seed == seed && !l.Broken).ToArray();
            Line($"| {seed} | {Wrong(these, true)} | {Wrong(these, false)} |");
        }
        Line("");
        Line("## Seen now with no storm or front over it: is it true when the boat is there?");
        Line("");
        Line("| after | the line | the clear lane | the line, no breezes | the clear lane, no breezes |");
        Line("|---|---|---|---|---|");
        Breezes = false;
        var still = Looks(pace, every, 0.0).all;
        foreach (int minutes in new[] { 0, 5, 10, 30, 60, 120 })
        {
            string Row(Look[] from) { var then = Looks(pace, every, minutes * 60.0).all.Where((_, i) => !from[i].Broken).ToArray(); return $"{Wrong(then, true)} | {Wrong(then, false)}"; }
            Breezes = true;
            string felt = Row(now);
            Breezes = false;
            Line($"| {minutes} min | {felt} | {Row(still)} |");
        }
        Breezes = true;
        Line("");
        Line("## Were the belts stronger, or the breezes shorter");
        Line("");
        Line("| | the line, all hours | the line, no storm or front there | the clear lane, all hours | the clear lane, no storm or front there |");
        Line("|---|---|---|---|---|");
        foreach (var (share, reach) in new[] { (0.65f, 6f), (0.8f, 6f), (1f, 6f), (0.65f, 4f), (0.65f, 3f), (0.65f, 2f), (0.65f, 0f) })
        {
            pace[WindBelts.Share] = share;
            pace[LandAndSeaBreeze.BreezeKm] = reach;
            var all = Looks(pace, every, 0.0).all;
            var alone = all.Where(l => !l.Broken).ToArray();
            Line($"| belts take {share:0.00}, breezes reach {reach:0} km{(share == 0.65f && reach == 6f ? " (the game)" : "")} | {Wrong(all, true)} | {Wrong(alone, true)} | {Wrong(all, false)} | {Wrong(alone, false)} |");
        }
        int calm = 0, asked = 0;
        var asItIs = PaceSettings.Default;
        Parallel.For(0, places.Length, () => new WeatherCells.Systems(), (p, _, s) =>
        {
            if (p % 5 != 0) return s;
            var (seed, x, edge) = places[p];
            var belts = WindBelts.For(seed, asItIs);
            var on = new Vector2(x, belts.offset + belts.Edge(x) + edge * belts.width);
            for (int m = 0; m < 20; m++)
            {
                double weather = asItIs.Weather(asItIs.DaySeconds + (m + Seeded.Cell(seed, p, m, 17232)) * YearDays * asItIs.DaySeconds / 20.0);
                WeatherCells.Now(seed, weather, asItIs, on, s, 1000f);
                WeatherCells.Wind(seed, on, s, out float stilled);
                System.Threading.Interlocked.Increment(ref asked);
                if (stilled > 0.5f) System.Threading.Interlocked.Increment(ref calm);
            }
            return s;
        }, _ => { });
        Line("");
        Line($"A calm or a fog stills the wind on the edge in {Percent(calm, asked)} of {asked} looks; every table leaves them out (they weaken the wind and never turn it).");
    }

    public static void Say(string folder)
    {
        using var file = new StreamWriter(Path.Combine(folder, Breezes ? "truth.md" : "truth-no-breezes.md")) { NewLine = "\n" };
        void Line(string s) { Console.WriteLine(s); file.WriteLine(s); }
        var pace = PaceSettings.Default;
        pace[Calm.CalmDays] = 0f;
        pace[Fog.FogDays] = 0f;
        var (places, moments, all) = Looks(pace, Every, 0.0);
        Line($"{Worlds} worlds, {places.Length} places on the belts' edges ({places.Count(p => (p.edge & 1) == 0)} and {places.Count(p => (p.edge & 1) != 0)} of the two sorts), {moments} moments of {YearDays} days each: {all.Length} looks across an edge, {(Breezes ? "the islands' breezes on the wind" : "the islands' breezes left out")}. {Percent(places.Select((_, i) => all[i * moments]).Count(l => !l.NearLand), places.Length)} of the places have no island's breeze within 4 km of the edge at any hour.");
        foreach (bool meets in new[] { true, false })
        {
            Line("");
            Line(meets ? "## Where two belts blow together" : "## Where they blow apart");
            Line("");
            Line("| | all hours | no storm or front there | a storm or front there |");
            Line("|---|---|---|---|");
            var these = all.Where(l => l.meets == meets).ToArray();
            var sets = new[] { these, these.Where(l => !l.Broken).ToArray(), these.Where(l => l.Broken).ToArray() };
            void Row(string name, Func<Look[], string> of) => Line($"| {name} | {string.Join(" | ", sets.Select(of))} |");
            void Share(string name, Func<Look, bool> f) => Row(name, v => $"{100f * v.Count(f) / Mathf.Max(1, v.Length):0.0}%");
            void Spread(string name, Func<Look, float> f, string form) => Row(name, v => $"{Of(v.Select(f), 0.1f).ToString(form)} / {Of(v.Select(f), 0.5f).ToString(form)} / {Of(v.Select(f), 0.9f).ToString(form)}");
            Row("share of the hours", v => $"{100f * v.Length / these.Length:0.0}%");
            Share("of them a storm", l => l.storm);
            Share("of them a front or the air between two", l => l.front);
            Share("of them near such an island", l => l.NearLand);
            Spread("the north part of the wind 2 km south less that 2 km north, m/s (one in ten, middle, nine in ten)", l => l.Together, "0.0");
            Share(meets ? "do NOT blow together" : "do NOT blow apart", l => meets ? l.Together <= 0f : l.Together >= 0f);
            Share("by less than 0.5 m/s, or not", l => (meets ? l.Together : -l.Together) < 0.5f);
            Spread("the turn from 4 km south to 4 km north, degrees", l => l.Turn, "0");
            Share("turns by less than 90", l => l.Turn < 90f);
            Share("turns by less than 45", l => l.Turn < 45f);
            Share("the wind 4 km south is over 90 from its belt's", l => l.ownSouth > 90f);
            Share("the wind 4 km north is over 90 from its belt's", l => l.ownNorth > 90f);
            Share("either side over 45 from its belt's", l => Mathf.Max(l.ownNorth, l.ownSouth) > 45f);
            Spread("the wind's speed at its least within 750 m, as a share of the sides'", l => l.Between, "0.00");
            Spread("how wide it is under half the sides', m", l => l.LightWide, "0");
            Spread("the wind level 4 km off", l => 0.5f * (l.L(-4000f) + l.L(4000f)), "0.0");
            Spread("the wind level on the edge", l => l.L(0f), "0.0");
        }
    }
}
