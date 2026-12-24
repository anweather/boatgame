// The soft shade things throw away from a lamp that has no shadow map (-shade-by-lamplight, #1739), the same sums as World/LampShade.cs and compiled in only while the shade is on (LAMP_SHADE, LooksCompiled): up to four lamps, each with its few shapes that hide most of it (LampShades), a limb with round ends or a box, a flame's place moved a little by its flicker (_ShadeLampOf.yzw) so its shades stir, and each lamp's own light dimmed by the share of it they hide, so two lamps throw two shades and a shade goes with a swinging lamp and lies right on a slope, a deck, a stair and a wall. Which shapes lie in each of 256 ways out from a lamp is worked out once a frame (_ShadeWays), so a pixel works out only those in its own way, one or two and mostly none. The shade is worked out once a pixel, before it is lit (ShadeByLamps), for the two lamps that light it most, at most three shapes a lamp and nothing past ShadeSeen metres; each light then finds its own by where it stands (LampShadeAt). Included before URP's lighting, which then asks LampShadeKept where it would ask a point light's shadow map.
#ifndef BOAT_LAMP_SHADE
#define BOAT_LAMP_SHADE

#if defined(LAMP_SHADE)

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

#define SHADE_LAMPS 4
#define SHADE_SHAPES 8
#ifndef SHADE_MOST
#define SHADE_MOST 3
#endif
#ifndef SHADE_PICKED
#define SHADE_PICKED 2
#endif
#define SHADE_WAYS 16

static const float ShadeWide = 0.12, ShadeCrispest = 0.012, ShadeThins = 5.0, ShadeDarkest = 0.85, ShadeNears = 0.15, ShadeAtFoot = 0.03, ShadeFlatHalf = 0.05, ShadeMeets = 0.5, ShadeMeetsWithin = 0.12, ShadeSame = 0.2, ShadeSeen = 12.0, ShadeWraps = 0.4, ShadeFaint = 0.03;

float4 _ShadeLampAt[SHADE_LAMPS];
float4 _ShadeLampOf[SHADE_LAMPS];
float4 _ShadeLampBright;
float4 _ShadeShapeA[SHADE_LAMPS * SHADE_SHAPES];
float4 _ShadeShapeB[SHADE_LAMPS * SHADE_SHAPES];
float4 _ShadeShapeC[SHADE_LAMPS * SHADE_SHAPES];
float4 _ShadeWays[SHADE_LAMPS * SHADE_WAYS * SHADE_WAYS / 4];

float ShadeEdge(float off, float reaches, float a, float b)
{
    float across = sqrt(a * a + b * b);
    return across < 0.02 ? -1e3 : (abs(off) - reaches) / across;
}

float ShadeLeft(float3 p, float3 way, float far, float4 a, float4 b, float4 c)
{
    float3 o = a.xyz - p;
    float along, hides, within, foot, apart, stands = 1.0;
    [branch] if (c.w <= 0.0)
    {
        float dd = max(dot(b.xyz, b.xyz), 1e-6), da = dot(b.xyz, way), oa = dot(o, way), od = dot(o, b.xyz);
        float k = saturate((oa * da - od) / max(dd - da * da, 1e-4 * dd));
        along = clamp(oa + k * da, 0.0, far);
        float off = length(o + b.xyz * k - way * along), wide = max(ShadeWide * along / far, ShadeCrispest);
        hides = saturate((min(off + a.w, wide) - max(off - a.w, -wide)) / (2.0 * wide));
        within = length(o + b.xyz * saturate(-od / dd)) / a.w;
        foot = c.x;
        apart = (within - 1.0) * a.w;
    }
    else
    {
        float3 y = cross(c.xyz, b.xyz), l = float3(dot(way, b.xyz), dot(way, y), dot(way, c.xyz)), at = float3(dot(o, b.xyz), dot(o, y), dot(o, c.xyz)), s = abs(l), hold = float3(a.w, b.w, c.w);
        float oa = dot(at, l), deep = dot(s, hold);
        along = clamp(saturate((oa - deep) / ShadeNears) * (oa - deep * 0.4), 0.0, far);
        float past = max(ShadeEdge(at.y * l.z - at.z * l.y, s.z * hold.y + s.y * hold.z, s.y, s.z), max(ShadeEdge(at.z * l.x - at.x * l.z, s.x * hold.z + s.z * hold.x, s.z, s.x), ShadeEdge(at.x * l.y - at.y * l.x, s.y * hold.x + s.x * hold.y, s.x, s.y)));
        float wide = max(ShadeWide * along / far, ShadeCrispest);
        float3 leaves = (float3(l.x < 0.0 ? -at.x : at.x, l.y < 0.0 ? -at.y : at.y, l.z < 0.0 ? -at.z : at.z) + hold) / max(s, 1e-4);
        hides = saturate((wide - past) / (2.0 * wide)) * saturate(min(leaves.x, min(leaves.y, leaves.z)) / ShadeCrispest) * saturate((far - oa + deep) / ShadeCrispest);
        float3 q = abs(at) / hold;
        within = max(q.x, max(q.y, q.z));
        apart = length(max(abs(at) - hold, 0.0));
        stands = saturate((b.w - ShadeFlatHalf) / ShadeAtFoot);
        foot = a.y - abs(b.y) * a.w - abs(y.y) * b.w - abs(c.y) * c.w;
    }
    float left = 1.0 - ShadeDarkest * smoothstep(0.0, 1.0, hides) * max(saturate((within - 0.9) * 10.0), saturate((foot + 2.0 * ShadeAtFoot - p.y) / ShadeAtFoot)) * saturate(2.0 - 2.0 * along / ShadeThins);
    return left * (1.0 - ShadeMeets * stands * saturate(1.5 - abs(p.y - foot) / ShadeAtFoot) * (1.0 - smoothstep(0.0, ShadeMeetsWithin, apart)));
}

uint ShadeInTheWay(int i, float3 way)
{
    way /= abs(way.x) + abs(way.y) + abs(way.z);
    float2 at = way.y < 0.0 ? (1.0 - abs(way.zx)) * float2(way.x < 0.0 ? -1.0 : 1.0, way.z < 0.0 ? -1.0 : 1.0) : way.xz;
    uint2 cell = (uint2)clamp((at * 0.5 + 0.5) * SHADE_WAYS, 0.0, SHADE_WAYS - 1.0);
    uint which = (uint)i * SHADE_WAYS * SHADE_WAYS + cell.y * SHADE_WAYS + cell.x;
    return (uint)_ShadeWays[which >> 2][which & 3u];
}

static float4 shadeLeftOf = 1.0;

float ShadeOf(int i, float3 p)
{
    float3 way = _ShadeLampAt[i].xyz + _ShadeLampOf[i].yzw - p;
    float far = max(length(way), 1e-3), left = 1.0;
    uint there = ShadeInTheWay(i, p - _ShadeLampAt[i].xyz);
    for (int k = 0; k < SHADE_MOST; k++)
    {
        if (there == 0u) break;
        uint at = (uint)i * SHADE_SHAPES + firstbitlow(there);
        there &= there - 1u;
        left *= ShadeLeft(p, way / far, far, _ShadeShapeA[at], _ShadeShapeB[at], _ShadeShapeC[at]);
    }
    return left;
}

float ShadeLit(int i, float3 p, float3 n)
{
    float3 way = _ShadeLampAt[i].xyz - p;
    float far2 = max(dot(way, way), 1e-4), reach = _ShadeLampOf[i].x;
    return _ShadeLampAt[i].w > 0.0 && far2 < reach * reach && dot(n, way) > -ShadeWraps * sqrt(far2) ? _ShadeLampBright[i] / far2 : 0.0;
}

void ShadeByLamps(float3 p, float3 n)
{
    float seen = saturate((ShadeSeen - distance(p, _WorldSpaceCameraPos)) * 0.5);
    [branch] if (seen <= 0.0) return;
    float4 lit = float4(ShadeLit(0, p, n), ShadeLit(1, p, n), ShadeLit(2, p, n), ShadeLit(3, p, n));
    for (int picked = 0; picked < SHADE_PICKED; picked++)
    {
        float most = max(max(lit.x, lit.y), max(lit.z, lit.w));
        if (most <= ShadeFaint) break;
        int i = lit.x == most ? 0 : lit.y == most ? 1 : lit.z == most ? 2 : 3;
        float4 it = float4(i == 0, i == 1, i == 2, i == 3);
        float left = lerp(1.0, ShadeOf(i, p), seen * _ShadeLampAt[i].w * saturate(most / ShadeFaint - 1.0));
        shadeLeftOf = lerp(shadeLeftOf, left.xxxx, it);
        lit *= 1.0 - it;
    }
}

half LampShadeAt(float3 lamp, float3 p)
{
    float left = 1.0;
    [unroll] for (int i = 0; i < SHADE_LAMPS; i++)
    {
        float3 off = _ShadeLampAt[i].xyz - lamp;
        if (dot(off, off) < ShadeSame * ShadeSame) left = shadeLeftOf[i];
    }
    return left;
}

#if defined(_ADDITIONAL_LIGHTS)
half LampShadeKept(int lightIndex, float3 positionWS, half3 lightDirection, half4 shadowMask, half4 occlusionProbeChannels)
{
    half open = AdditionalLightShadow(lightIndex, positionWS, lightDirection, shadowMask, occlusionProbeChannels);
#if USE_STRUCTURED_BUFFER_FOR_LIGHT_DATA
    float3 there = _AdditionalLightsBuffer[lightIndex].position.xyz;
#else
    float3 there = _AdditionalLightsPosition[lightIndex].xyz;
#endif
    return open * LampShadeAt(there, positionWS);
}

#define AdditionalLightShadow LampShadeKept
#endif

#endif

#endif
