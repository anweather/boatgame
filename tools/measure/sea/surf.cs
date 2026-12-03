// The surf drawn against the surf floated on (B06, D3), in Play mode with the view by the starting island (node tools/measure/sea/surf.mjs does it all): at twenty places in the island's surf, half where the waves have broken and half where they are standing up, the graphics card works out the drawn surface (SeaWaves.hlsl's SeaSurface, through Editor/SurfCheck.compute) and the CPU is asked for the water's height where each drawn point lands (Sea.Sample, what boats and swimmers float on), for a wind of 1 m waves and one of 3 m, blowing onshore at the beach where the raft is built; and how far out from that beach the waves stand up and break. The drawn and the floated-on must agree to 5 cm.
var sea = SeaInScene.Handed.InScene;
var islands = Islands.Instance;
if (sea == null || islands == null || !UnityEngine.Application.isPlaying) return "start Play mode first";
var cs = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.ComputeShader>("Assets/Boat/Editor/SurfCheck.compute");
if (cs == null) return "no SurfCheck.compute";
var plan = IslandPlan.Wreck(islands.seed);
var bed = islands.BedAt(plan.centre);
if (!bed.present) return "the starting island is not built";
var drawnRect = UnityEngine.Shader.GetGlobalVector("_SeaBedRect");
if (UnityEngine.Mathf.Abs(drawnRect.x - bed.corner.x) > 0.01f || UnityEngine.Mathf.Abs(drawnRect.y - bed.corner.y) > 0.01f) return "the sea draws another island's bed: bring the view to the starting island";
var r = new System.Text.StringBuilder();
var sky = SkyInScene.Handed.InScene;
bool drove = sky != null && sky.driveSea;
if (sky != null) sky.driveSea = false;
var past = sea.past;
sea.past = null;
var keep = sea.weather;
double t = GameClock.Now;
GameClock.AskSource("surf.cs", GameClock.Rank.Measurer, () => t);
var publish = typeof(Sea).GetMethod("Publish", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
int kernel = cs.FindKernel("Surface");
var restBuffer = new UnityEngine.ComputeBuffer(20, 8);
var drawnBuffer = new UnityEngine.ComputeBuffer(20, 16);
float worstAll = 0f;
foreach (float strength in new[] { 2.1f, 3.6f })
{
    var weather = keep;
    weather.windStrength = strength;
    weather.swellHeight = 0f;
    weather.windToward = -plan.villageWay;
    sea.weather = weather;
    t += 5.0;
    publish.Invoke(sea, null);
    var surf = sea.Waves.SurfNow(sea.level);
    float h0 = Surf.Height0(surf.hs, sea.Rough(new UnityEngine.Vector3(plan.centre.x, 0f, plan.centre.y)));
    var (ox, oz) = sea.Origin;
    var rest = new UnityEngine.Vector2[20];
    var wanted = new float[20];
    for (int i = 0; i < 20; i++)
    {
        float a = i * 18f * UnityEngine.Mathf.Deg2Rad;
        var way = new Unity.Mathematics.float2(UnityEngine.Mathf.Cos(a), UnityEngine.Mathf.Sin(a));
        var centre = new Unity.Mathematics.float2(plan.centre.x, plan.centre.y);
        float want = (i % 2 == 0 ? 0.6f : 1.6f) * Surf.BreakDepthPerHeight * h0;
        wanted[i] = want;
        var at = centre;
        for (float d = 0f; d < plan.half; d += 0.25f)
        {
            at = centre + way * d;
            if (sea.level - bed.At(at).x >= want) break;
        }
        rest[i] = new UnityEngine.Vector2((float)(at.x - ox), (float)(at.y - oz));
    }
    restBuffer.SetData(rest);
    cs.SetBuffer(kernel, "_Rest", restBuffer);
    cs.SetBuffer(kernel, "_Drawn", drawnBuffer);
    cs.SetFloat("_Spacing", sea.fineStep);
    cs.SetInt("_Count", 20);
    cs.Dispatch(kernel, 1, 1, 1);
    var drawn = new UnityEngine.Vector4[20];
    drawnBuffer.GetData(drawn);
    float worst = 0f, sumSq = 0f, rollers = 0f, mostRoller = 0f;
    int broken = 0;
    for (int i = 0; i < 20; i++)
    {
        var p = drawn[i];
        var xz = new Unity.Mathematics.float2(p.x, p.z);
        float cpu = sea.HeightAt(new UnityEngine.Vector3(p.x, 0f, p.z));
        float off = UnityEngine.Mathf.Abs(cpu - p.y);
        worst = UnityEngine.Mathf.Max(worst, off);
        sumSq += off * off;
        float here = h0 * Surf.Lee(bed.WayAt(xz), surf.toward);
        float roller = Surf.Roller(bed.At(xz), xz, here, surf, 0f);
        rollers += UnityEngine.Mathf.Abs(roller);
        mostRoller = UnityEngine.Mathf.Max(mostRoller, UnityEngine.Mathf.Abs(roller));
        Surf.Envelope(bed.At(xz), sea.level, here, out _, out _, out float b);
        if (b > 0.5f) broken++;
    }
    worstAll = UnityEngine.Mathf.Max(worstAll, worst);
    float standing = 0f, breaking = 0f;
    var beach = new Unity.Mathematics.float2(plan.dockFrom.x, plan.dockFrom.y);
    var outward = new Unity.Mathematics.float2(plan.villageWay.x, plan.villageWay.y);
    for (float d = -20f; d < 150f; d += 0.25f)
    {
        var at = beach + outward * d;
        var cell = bed.At(at);
        if (cell.w < 0f) continue;
        Surf.Envelope(cell, sea.level, h0 * Surf.Lee(bed.WayAt(at), surf.toward), out float high, out float presence, out float breaks);
        if (presence > 0.5f && high > 0.05f) standing = UnityEngine.Mathf.Max(standing, cell.w);
        if (breaks > 0.5f && high > 0.05f) breaking = UnityEngine.Mathf.Max(breaking, cell.w);
    }
    r.Append($"sea {surf.hs:0.00} m (the surf's {h0:0.00} m), waves {surf.periodA:0.0} s and {surf.periodB:0.0} s ({surf.blend:0.00} of the second): 20 places {wanted[0]:0.0} and {wanted[1]:0.0} m deep, {broken} broken; the surf there {rollers / 20f:0.00} m on average, {mostRoller:0.00} m at most; drawn and floated on apart by {UnityEngine.Mathf.Sqrt(sumSq / 20f) * 100f:0.0} cm as a rule, {worst * 100f:0.0} cm at worst; off the raft's beach, the wind onshore, the waves stand up {standing:0} m out and break {breaking:0} m out\n");
}
restBuffer.Release();
drawnBuffer.Release();
sea.weather = keep;
sea.past = past;
if (sky != null) sky.driveSea = drove;
GameClock.GiveUpSource("surf.cs");
r.Append(worstAll <= 0.05f ? "agree to 5 cm\n" : "DISAGREE by more than 5 cm\n");
return r.ToString();
