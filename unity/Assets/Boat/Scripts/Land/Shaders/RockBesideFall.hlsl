// The Door's rock beside its waterfall (#1707; RockColumns.hlsl includes it): dark and shining where the water runs, misted round it, moss in the drapes the mist keeps wet. FallEdge is the lip
// (DoorFall), FallOut the way the water leaves it. And dark under the three thin falls that come down the flows (LandPlan/BlownFalls.cs has the same Threads).
#ifndef BOAT_ROCK_BESIDE_FALL
#define BOAT_ROCK_BESIDE_FALL

static const float3 FallEdge = float3(134.5, 71.0, 217.0);
static const float2 FallOut = float2(-0.35506, -0.93485);

static const int Threads = 3;
static const float4 ThreadAt[Threads] = { float4(-335.0, 131.0, -1.0, 0.0), float4(-330.0, -141.0, -1.0, 0.0), float4(-112.0, 226.0, 0.3, -0.954) };
static const float2 ThreadFrom[Threads] = { float2(20.0, 152.0), float2(1.0, 140.0), float2(1.0, 145.0) };

float FlowWetted(float3 p, float footprint)
{
    int own = p.x > -200.0 ? 2 : p.z > 0.0 ? 0 : 1;
    float2 off = p.xz - ThreadAt[own].xy, outward = ThreadAt[own].zw, to = ThreadFrom[own];
    float aside = dot(off, float2(-outward.y, outward.x));
    [branch] if (abs(aside) > 9.0 || abs(dot(off, outward)) > 60.0 || p.y < to.x || p.y > to.y + 3.0) return 0.0;
    float ragged = RockNoise(float3(aside / 0.7, p.y / 11.0, own));
    return smoothstep(to.y + 3.0, to.y - 4.0, p.y) * smoothstep(6.5, 0.8, abs(aside + 1.6 * sin(p.y / 47.0 + own)) + 1.4 * ragged);
}

bool FallNear(float3 world)
{
    float2 off = world.xz - FallEdge.xz;
    return dot(off, off) < 2300.0;
}

half3 FallWetted(half3 col, float3 world, float3 n, float patch, float grain, float footprint, out float wet)
{
    float2 off = world.xz - FallEdge.xz;
    float u = abs(off.x * -FallOut.y + off.y * FallOut.x), s = dot(off, FallOut), down = saturate((FallEdge.y - world.y) / 62.0);
    float ragged = 2.6 * patch + 1.8 * RockNoise(float3(world.x / 1.4, world.y / 11.0, world.z / 1.4) + 131.0);
    float half_ = world.y > FallEdge.y ? 5.6 : 5.0 + 9.0 * down * down, near = smoothstep(26.0, 14.0, s);
    float soaked = smoothstep(half_ + 2.5, half_ - 2.0, u + ragged) * near, misted = smoothstep(half_ + 15.0, half_, u + 1.6 * ragged) * near * smoothstep(0.0, 0.35, down + 0.12);
    float drapes = RockNoise(float3(world.x / 0.55, world.y / 3.2, world.z / 0.55) + 141.0) * RockSeen(0.55, footprint);
    float tufts = 0.5 + 0.5 * RockNoise(world / 2.6 + 151.0) + 0.45 * drapes + 0.55 * grain + 0.35 * RockNoise(world / 0.21 + 161.0) * RockSeen(0.21, footprint) + 0.18 * n.y;
    float green = misted * (1.0 - 0.72 * soaked) * smoothstep(0.42, 0.78, tufts + 0.25 * misted);
    wet = saturate(max(soaked, 0.55 * misted));
    col *= lerp(1.0, 0.42, wet);
    half3 moss = lerp(half3(0.028, 0.062, 0.012), half3(0.095, 0.15, 0.026), saturate(0.45 + 0.8 * drapes + 0.6 * grain + 0.3 * n.y));
    col = lerp(col, moss, 0.9 * green);
    wet *= (1.0 - 0.8 * green) * lerp(0.6, 0.22, saturate(1.6 * n.y - 0.5)) * saturate(1.0 + 1.5 * n.y);
    return col;
}

#endif
