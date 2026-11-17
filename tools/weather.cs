// The weather at one place over time, as a table (D11): run with
//   unity command eval --result-only -- "$(cat ../tools/weather.cs)"
// Every 30 s of clock for 45 minutes at the start (x 0, z 0), seed 1: the fields the sky draws, the
// fronts' distances (km, + still to come), and the wind (from where, m/s, wind level).
// Then how the map's sky divides up over many places and times, and the most storms near one place.
int seed = 1;
var at = new UnityEngine.Vector2(0f, 0f);
double from = 0, step = 30, until = 2700;
var s = new WeatherCells.Systems();
var r = new System.Text.StringBuilder();
string[] names = { "N", "NNE", "NE", "ENE", "E", "ESE", "SE", "SSE", "S", "SSW", "SW", "WSW", "W", "WNW", "NW", "NNW" };
r.Append(" min  hum storm ovc tops | cirr high  mid rain strat | warm  cold |  wind      m/s str  cells\n");
for (double t = from; t <= until; t += step)
{
    var drift = WeatherCells.Steering(seed) * (float)(8.0 * t);
    WeatherCells.Now(seed, t, at, s);
    var l = WeatherCells.At(seed, at, drift, s);
    var w = WeatherCells.Wind(seed, at, s);
    WeatherCells.Fronts(at, s, out float warm, out float cold);
    float bearing = UnityEngine.Mathf.Repeat(UnityEngine.Mathf.Atan2(-w.x, -w.y) * UnityEngine.Mathf.Rad2Deg, 360f);
    int storms = 0, towers = 0;
    for (int i = 0; i < s.cellCount; i++)
    {
        var c = s.cells[i];
        if ((c.at - at).magnitude > 40000f) continue;
        if (c.storm * c.intensity > 0.3f) storms++;
        else if (c.intensity > 0.3f) towers++;
    }
    r.Append($"{t / 60.0,4:0.0} {l.humidity,4:0.00} {l.storm,5:0.00} {l.overcast,4:0.00} {l.tops,4:0.00} | {l.cirrus,4:0.00} {l.high,4:0.00} {l.mid,4:0.00} {l.rainSheet,4:0.00} {l.stratus,5:0.00} | "
        + $"{(float.IsNaN(warm) ? "   - " : (warm / 1000f).ToString("0.0").PadLeft(5))} {(float.IsNaN(cold) ? "   - " : (cold / 1000f).ToString("0.0").PadLeft(5))} | "
        + $"{names[UnityEngine.Mathf.RoundToInt(bearing / 22.5f) % 16],-4} {w.magnitude,4:0.0} {WeatherCells.Strength(w.magnitude),4:0.0}  {towers}t {storms}s\n");
}

// The map's sky: share of places and times by what's overhead, over 200 places 30 km apart and 40 times.
int n = 0, clear = 0, fair = 0, deck = 0, veil = 0, rain = 0, stratus = 0, storm = 0, most = 0;
var sw = System.Diagnostics.Stopwatch.StartNew();
for (int k = 0; k < 40; k++)
{
    double t = 5000 + k * 977;
    var drift = WeatherCells.Steering(seed) * (float)(8.0 * t);
    for (int gx = 0; gx < 20; gx++)
        for (int gz = 0; gz < 10; gz++)
        {
            var p = new UnityEngine.Vector2(gx * 30000f - 300000f, gz * 30000f - 150000f);
            WeatherCells.Now(seed, t, p, s, 40000f);
            var l = WeatherCells.At(seed, p, drift, s);
            n++;
            if (l.storm > 0.3f) storm++;
            else if (l.rainSheet > 0.4f) rain++;
            else if (l.stratus > 0.4f) stratus++;
            else if (l.mid > 0.4f || l.high > 0.4f) veil++;
            else if (l.humidity >= 0.8f || l.overcast > 0.4f) deck++;
            else if (l.humidity >= 0.25f) fair++;
            else clear++;
            int near = 0;
            for (int i = 0; i < s.cellCount; i++)
                if ((s.cells[i].at - p).magnitude < 40000f && s.cells[i].storm * s.cells[i].intensity > 0.3f) near++;
            most = System.Math.Max(most, near);
        }
}
float pc(int v) => 100f * v / n;
r.Append($"\nmap: clear {pc(clear):0}%  fair cumulus {pc(fair):0}%  deck {pc(deck):0}%  veil {pc(veil):0}%  rain {pc(rain):0}%  stratus {pc(stratus):0}%  storm {pc(storm):0}%;  most storms within 40 km {most}\n");

// The cost of one bake (128 x 128 places round the start), the second of two.
var d0 = WeatherCells.Steering(seed) * 4800f;
for (int k = 0; k < 2; k++)
{
    sw.Restart();
    WeatherCells.Now(seed, 600, at, s);
    for (int j = 0; j < 128; j++) for (int i = 0; i < 128; i++) WeatherCells.At(seed, new UnityEngine.Vector2(i * 937.5f - 60000f, j * 937.5f - 60000f), d0, s);
}
r.Append($"bake: {sw.Elapsed.TotalMilliseconds:0} ms, {s.lowCount} lows, {s.highCount} highs, {s.cellCount} cells gathered\n");
return r.ToString();
