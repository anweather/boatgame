// The lagoon's calm (B53), in Play mode with the view by the home island (node tools/measure/sea/lagoon.mjs does it all): at a 1 m and a 3 m sea outside, the significant height of the water boats float on (Sea.SampleMany, four times the spread of the height over forty minutes of the shared clock) at five points across the home lagoon away from the gap, at the dock's head, in the gap and 200 m outside the reef; and at the same eight places the drawn surface (SeaWaves.hlsl's SeaSurface, through Editor/SurfCheck.compute) against the floated-on one. They must agree to 1 cm.
var sea = SeaInScene.Handed.InScene;
var islands = Islands.Instance;
if (sea == null || islands == null || !UnityEngine.Application.isPlaying) return "start Play mode first";
var cs = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.ComputeShader>("Assets/Boat/Editor/SurfCheck.compute");
if (cs == null) return "no SurfCheck.compute";
var home = IslandPlan.Home(islands.seed);
var bed = islands.BedAt(home.centre);
if (!bed.present) return "the home island is not built";
var drawnRect = UnityEngine.Shader.GetGlobalVector("_SeaBedRect");
if (UnityEngine.Mathf.Abs(drawnRect.x - bed.corner.x) > 0.01f || UnityEngine.Mathf.Abs(drawnRect.y - bed.corner.y) > 0.01f) return "the sea draws another island's bed: bring the view to the home island";
var inv = System.Globalization.CultureInfo.InvariantCulture;
UnityEngine.Vector2 Way(float bearing) => new UnityEngine.Vector2(UnityEngine.Mathf.Sin(bearing * UnityEngine.Mathf.Deg2Rad), -UnityEngine.Mathf.Cos(bearing * UnityEngine.Mathf.Deg2Rad));
float Crest(float bearing, out float shoreR)
{
    var way = Way(bearing);
    float best = -1e9f, at = 0f;
    shoreR = 0f;
    for (float r = 60f; r < 330f; r += 1f)
    {
        float h = home.Height(home.centre + way * r);
        if (h >= 0f) { shoreR = r; best = -1e9f; continue; }
        if (r > shoreR + 30f && h > best) { best = h; at = r; }
    }
    return at;
}
float gapBearing = home.gapBearing, gapHigh = 1e9f, gapR = 0f;
for (float b = home.gapBearing - 40f; b <= home.gapBearing + 40f; b += 0.5f)
{
    float r = Crest(b, out _);
    float h = home.Height(home.centre + Way(b) * r);
    if (h < gapHigh) { gapHigh = h; gapBearing = b; gapR = r; }
}
var names = new System.Collections.Generic.List<string>();
var places = new System.Collections.Generic.List<UnityEngine.Vector2>();
foreach (float turn in new[] { 100f, 150f, 200f, 250f, 300f })
{
    float b = gapBearing + turn;
    float crest = Crest(b, out float shoreR);
    float r = 0.5f * (shoreR + crest);
    names.Add($"lagoon {turn:0} deg round");
    places.Add(home.centre + Way(b) * r);
}
names.Add("the dock's head");
places.Add(home.DockHead);
names.Add("the gap");
places.Add(home.centre + Way(gapBearing) * gapR);
names.Add("200 m outside");
places.Add(home.centre + Way(gapBearing) * (gapR + 200f));
int count = places.Count;
var r2 = new System.Text.StringBuilder();
r2.Append($"the gap at {gapBearing:0.0} deg, its floor {-gapHigh:0.00} m down, {gapR:0} m from the middle\n");
var sky = SkyInScene.Handed.InScene;
bool drove = sky != null && sky.driveSea;
if (sky != null) sky.driveSea = false;
var past = sea.past;
sea.past = null;
var keep = sea.weather;
double t = GameClock.Now;
GameClock.AskSource("lagoon.cs", GameClock.Rank.Measurer, () => t);
var publish = typeof(Sea).GetMethod("Publish", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
int kernel = cs.FindKernel("Surface");
var restBuffer = new UnityEngine.ComputeBuffer(count, 8);
var drawnBuffer = new UnityEngine.ComputeBuffer(count, 16);
var at3 = new UnityEngine.Vector3[count];
for (int i = 0; i < count; i++) at3[i] = new UnityEngine.Vector3(places[i].x, 0f, places[i].y);
var height = new float[count];
var velocity = new UnityEngine.Vector3[count];
float worstAll = 0f;
var table = new float[2, count];
var seas = new float[2];
int si = 0;
foreach (float wanted in new[] { 1f, 3f })
{
    var weather = keep;
    weather.swellHeight = 0f;
    weather.windToward = -home.villageWay;
    float lo = 0.5f, hi = 6f;
    for (int k = 0; k < 30; k++)
    {
        weather.windStrength = 0.5f * (lo + hi);
        sea.weather = weather;
        t += 1.0;
        if (sea.Waves.SignificantHeight < wanted) lo = weather.windStrength; else hi = weather.windStrength;
    }
    t += 5.0;
    seas[si] = sea.Waves.SignificantHeight;
    var sum = new double[count];
    var sumSq = new double[count];
    int steps = 4800;
    for (int s = 0; s < steps; s++)
    {
        t += 0.5;
        sea.SampleMany(at3, count, height, velocity);
        for (int i = 0; i < count; i++) { sum[i] += height[i]; sumSq[i] += (double)height[i] * height[i]; }
    }
    for (int i = 0; i < count; i++)
    {
        double mean = sum[i] / steps;
        table[si, i] = 4f * (float)System.Math.Sqrt(System.Math.Max(0.0, sumSq[i] / steps - mean * mean));
    }
    float worst = 0f;
    foreach (double lag in new[] { 0.0, 1.7, 3.1 })
    {
        t += lag;
        publish.Invoke(sea, null);
        var (ox, oz) = sea.Origin;
        var rest = new UnityEngine.Vector2[count];
        for (int i = 0; i < count; i++) rest[i] = new UnityEngine.Vector2((float)(places[i].x - ox), (float)(places[i].y - oz));
        restBuffer.SetData(rest);
        cs.SetBuffer(kernel, "_Rest", restBuffer);
        cs.SetBuffer(kernel, "_Drawn", drawnBuffer);
        cs.SetFloat("_Spacing", sea.fineStep);
        cs.SetInt("_Count", count);
        cs.Dispatch(kernel, 1, 1, 1);
        var drawn = new UnityEngine.Vector4[count];
        drawnBuffer.GetData(drawn);
        for (int i = 0; i < count; i++)
        {
            var p = drawn[i];
            float cpu = sea.HeightAt(new UnityEngine.Vector3(p.x, 0f, p.z));
            worst = UnityEngine.Mathf.Max(worst, UnityEngine.Mathf.Abs(cpu - p.y));
        }
    }
    r2.Append($"at a {seas[si]:0.00} m sea (wind {weather.windStrength:0.00}): drawn and floated on at the eight places apart by {worst * 100f:0.00} cm at worst\n");
    worstAll = UnityEngine.Mathf.Max(worstAll, worst);
    si++;
}
restBuffer.Release();
drawnBuffer.Release();
sea.weather = keep;
sea.past = past;
if (sky != null) sky.driveSea = drove;
GameClock.GiveUpSource("lagoon.cs");
r2.Append($"{"place",-26} {"x",8} {"z",8} {"depth",6} {"Hs 1 m",7} {"share",6} {"Hs 3 m",7} {"share",6}   (share: of the height 200 m outside)\n");
for (int i = 0; i < count; i++)
{
    float depth = sea.level - home.Height(places[i]);
    r2.Append($"{names[i],-26} {places[i].x,8:0.0} {places[i].y,8:0.0} {depth,6:0.0} {table[0, i],7:0.00} {table[0, i] / table[0, count - 1],6:0.00} {table[1, i],7:0.00} {table[1, i] / table[1, count - 1],6:0.00}\n");
}
r2.Append(worstAll <= 0.01f ? "agree to 1 cm\n" : "DISAGREE by more than 1 cm\n");
return r2.ToString();
