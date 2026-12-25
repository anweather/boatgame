using Unity.Collections;
using Unity.Mathematics;

// The surf (B06, D3) and the reef's shelter (B53): the breaking waves along a shore and the open sea's waves cut down behind a reef, one function for the CPU (Sea.Sample, SeaSampler's job) and the shader (SeaWaves.hlsl's Surf functions, the same maths).
public struct SurfBed
{
    [ReadOnly] public NativeArray<float4> cells;
    [ReadOnly] public NativeArray<float4> ways;
    public int n;
    public float2 corner;
    public float step;
    public bool present;

    public float4 At(float2 world)
    {
        if (!present) return Surf.Open;
        float2 g = (world - corner) / step - 0.5f;
        if (g.x < -0.5f || g.y < -0.5f || g.x > n - 0.5f || g.y > n - 0.5f) return Surf.Open;
        g = math.clamp(g, 0f, n - 1);
        int2 i = math.min((int2)math.floor(g), n - 2);
        float2 f = g - i;
        int k = i.y * n + i.x;
        return math.lerp(math.lerp(cells[k], cells[k + 1], f.x), math.lerp(cells[k + n], cells[k + n + 1], f.x), f.y);
    }

    public (float offshore, UnityEngine.Vector2 shoreward) ShoreAt(UnityEngine.Vector2 world)
    {
        var at = new float2(world.x, world.y);
        var way = WayAt(at);
        return (At(at).w, new UnityEngine.Vector2(way.x, way.y));
    }

    public float2 WayAt(float2 world)
    {
        if (!present) return 0f;
        float2 g = (world - corner) / step - 0.5f;
        if (g.x < -0.5f || g.y < -0.5f || g.x > n - 0.5f || g.y > n - 0.5f) return 0f;
        g = math.clamp(g, 0f, n - 1);
        int2 i = math.min((int2)math.floor(g), n - 2);
        float2 f = g - i;
        int k = i.y * n + i.x;
        float2 way = math.lerp(math.lerp(ways[k].xy, ways[k + 1].xy, f.x), math.lerp(ways[k + n].xy, ways[k + n + 1].xy, f.x), f.y);
        float length = math.length(way);
        return length > 1e-6f ? way / length : 0f;
    }

    public float ShelterAt(float2 world)
    {
        if (!present) return 1f;
        float2 g = (world - corner) / step - 0.5f;
        if (g.x < -0.5f || g.y < -0.5f || g.x > n - 0.5f || g.y > n - 0.5f) return 1f;
        g = math.clamp(g, 0f, n - 1);
        int2 i = math.min((int2)math.floor(g), n - 2);
        float2 f = g - i;
        int k = i.y * n + i.x;
        return math.lerp(math.lerp(ways[k].z, ways[k + 1].z, f.x), math.lerp(ways[k + n].z, ways[k + n + 1].z, f.x), f.y);
    }
}

public struct SurfSea
{
    public float hs, level, periodA, periodB, blend, phaseA, phaseB, washA, washB;
    public float2 toward;
    public bool on;
}

public static partial class Surf
{
    public const float Gravity = 9.81f, BreakRatio = 1.3f, BreakDepthPerHeight = 1.69f, HighestSea = 4f;
    public const float LeeShare = 0.35f, CalmInSurf = 0.8f, BoreShare = 0.65f, RunUpPerHeight = 0.4f, HighestRunUp = 1.2f, SheetFalls = 0.25f;
    public static readonly float4 Open = new float4(-100f, 1000f, 100f, 1000f);

    public static float Height0(float hs, float rough) => math.min(hs * rough, HighestSea);

    public static float Lee(float2 shoreward, float2 toward) => math.lerp(LeeShare, 1f, math.smoothstep(-0.3f, 0.6f, math.dot(shoreward, toward)));

    public static void Envelope(float4 bed, float level, float h0, out float high, out float presence, out float broken)
    {
        float depth = level - bed.x;
        float incoming = math.clamp(bed.z / BreakDepthPerHeight, 0f, h0);
        float breakDepth = math.max(BreakDepthPerHeight * incoming, 0.05f);
        presence = math.smoothstep(2.5f * breakDepth, 1.4f * breakDepth, depth);
        float shoaled = incoming * (1f + 0.3f * math.smoothstep(2.5f * breakDepth, breakDepth, depth));
        float most = math.max(depth, 0f) / BreakRatio;
        broken = math.smoothstep(0.85f, 1f, shoaled / math.max(most, 1e-3f));
        high = math.min(shoaled, most) * math.lerp(1f, BoreShare, broken) * presence;
    }

    public static float Calm(float4 bed, float level, float h0)
    {
        Envelope(bed, level, h0, out _, out float presence, out _);
        return 1f - CalmInSurf * presence;
    }

    public static float Height0Here(in SurfBed bed, float2 world, float open, float2 toward) => open * Lee(bed.WayAt(world), toward) * bed.ShelterAt(world);

    public static float OpenSeaHere(in SurfBed bed, float2 world, float level, float open, float2 toward) =>
        Calm(bed.At(world), level, Height0Here(bed, world, open, toward)) * bed.ShelterAt(world);

    public static float Shape(float behind, float broken)
    {
        float swell = behind < 0f ? math.exp(-behind * behind / 0.009f) : math.exp(-behind * behind / 0.05f);
        float front = math.max(0f, 1f + behind / 0.08f), back = 1f - behind / 0.7f;
        float bore = behind < 0f ? front * front : back * back;
        return math.lerp(swell, bore, broken) - math.lerp(0.2823f, 0.26f, broken);
    }

    public static float Wobble(float2 world) => 0.06f * (math.sin(world.x * 0.11f + world.y * 0.05f) + math.sin(world.y * 0.13f - world.x * 0.07f));

    public static float Behind(float travel, float period, float phase, float wobble) => math.frac(travel / period + phase + wobble) - 0.3f;

    public static float Rush(float phase, float wobble)
    {
        float u = math.frac(phase + wobble - 0.25f);
        return u < 0.3f ? math.sin(u / 0.3f * 1.5707963f) : math.cos((u - 0.3f) / 0.7f * 1.5707963f);
    }

    public static float Roller(float4 bed, float2 world, float h0, in SurfSea s, float ahead)
    {
        Envelope(bed, s.level, h0, out float high, out _, out float broken);
        if (high <= 0f) return 0f;
        float wobble = Wobble(world);
        float a = Shape(Behind(bed.y, s.periodA, s.phaseA + ahead / s.periodA, wobble), broken);
        float b = Shape(Behind(bed.y, s.periodB, s.phaseB + ahead / s.periodB, wobble), broken);
        return high * math.lerp(a, b, s.blend);
    }

    public static float Sheet(float4 bed, float2 world, float h0, in SurfSea s, float ahead)
    {
        float incoming = math.clamp(bed.z / BreakDepthPerHeight, 0f, h0);
        float runUp = math.min(RunUpPerHeight * incoming, HighestRunUp);
        float wobble = Wobble(world);
        float rush = math.lerp(Rush(s.phaseA + ahead / s.periodA, wobble), Rush(s.phaseB + ahead / s.periodB, wobble), s.blend);
        return runUp * rush - SheetFalls * math.max(bed.w, 0f) - 0.2f * math.max(-bed.w - 15f, 0f);
    }

    public static float Lift(float4 bed, float2 world, float h0, in SurfSea s, float open, float ahead) =>
        math.max(open + Roller(bed, world, h0, s, ahead), Sheet(bed, world, h0, s, ahead));
}
