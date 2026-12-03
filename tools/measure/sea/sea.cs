// The sea's cheap check (D12), in Play mode: the waves as they are, what the sea's memory of the wind
// costs, and the biggest jolt in the water's height under a point over ten minutes of the weather: the
// most its rise over a tenth of a second differs from the tenth before (waves alone give a few
// centimetres; a sea that jumped would show as much more).
//   unity command eval --result-only --timeout 300 -- "$(cat ../tools/measure/sea/sea.cs)"
var sea = SeaInScene.Handed.InScene;
var sky = SkyInScene.Handed.InScene;
var r = new System.Text.StringBuilder();
if (sea == null || !UnityEngine.Application.isPlaying) return "start Play mode first";
var w = sea.Waves;
r.Append($"driven by the weather: {sea.past != null}; wind strength {sea.weather.windStrength:0.00} toward {sea.weather.windToward}\n");
r.Append($"waves drawn {w.drawn}, floated on {w.count}, significant height {w.SignificantHeight:0.00} m ({w.FloatedHeight:0.00} m floated on)\n");
for (int i = 0; i < w.drawn && i < 8; i++)
    r.Append($"  {i}: length {2f * UnityEngine.Mathf.PI / w.waves[i].k:0.0} m, height {w.waves[i].a * 2f:0.00} m, toward {UnityEngine.Mathf.Atan2(w.waves[i].dir.y, w.waves[i].dir.x) * UnityEngine.Mathf.Rad2Deg:0}\n");
if (sea.past != null)
{
    var watch = System.Diagnostics.Stopwatch.StartNew();
    for (int i = 0; i < 200; i++) sea.past(1000.0 + i);
    r.Append($"asking the weather about another time: {watch.Elapsed.TotalMilliseconds / 200.0:0.000} ms a call ({SeaWaves.Lags.Length} a second)\n");
}
// A sea of its own on a clock of its own, fed the same weather: the height under a point over ten minutes.
double start = GameClock.Now;
double t = start;
GameClock.AskSource("sea.cs", GameClock.Rank.Measurer, () => t);
var at = UnityEngine.Camera.main.transform.position + new UnityEngine.Vector3(30f, 0f, 30f);
float last = sea.HeightAt(at), rise = 0f, step = 0f, low = 99f, high = 0f;
var cost = System.Diagnostics.Stopwatch.StartNew();
int n = 6000;
for (int i = 1; i <= n; i++)
{
    t = start + i * 0.1;
    float h = sea.HeightAt(at);
    if (i > 1) step = UnityEngine.Mathf.Max(step, UnityEngine.Mathf.Abs(h - last - rise));
    rise = h - last;
    last = h;
    if (i % 600 == 0)
    {
        float hs = sea.Waves.SignificantHeight;
        low = UnityEngine.Mathf.Min(low, hs);
        high = UnityEngine.Mathf.Max(high, hs);
        r.Append($"  +{i / 600} min: sea {hs:0.00} m ({sea.Waves.FloatedHeight:0.00} m floated on), {sea.Waves.drawn} waves\n");
    }
}
r.Append($"the sea's upkeep for a new moment: {cost.Elapsed.TotalMilliseconds / n:0.000} ms\n");
r.Append($"ten minutes: sea from {low:0.00} to {high:0.00} m; the biggest jolt {step:0.000} m\n");
cost.Restart();
for (int i = 0; i < 2000; i++) sea.HeightAt(at + new UnityEngine.Vector3(i * 0.01f, 0f, 0f));
r.Append($"a hull corner's sample: {cost.Elapsed.TotalMilliseconds / 2000.0 * 1000.0:0.0} microseconds\n");
GameClock.GiveUpSource("sea.cs");
return r.ToString();
