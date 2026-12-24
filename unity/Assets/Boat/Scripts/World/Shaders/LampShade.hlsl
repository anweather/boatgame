// The soft shade things throw away from a lamp that has no shadow map (-shade-by-lamplight, #1739), the same sums as World/LampShade.cs and compiled in only while the shade is on (LAMP_SHADE, LooksCompiled): up to four lamps, each with its few shapes that hide most of it (LampShades), a limb with round ends or a box, a flame's place moved a little by its flicker (_ShadeLampOf.yzw) so its shades stir, and each lamp's own light dimmed by the share of it they hide, so two lamps throw two shades and a shade goes with a swinging lamp and lies right on a slope, a deck, a stair and a wall. Which shapes lie in each of 256 ways out from a lamp is worked out once a frame (_ShadeWays), so a pixel works out only those in its own way, one or two and mostly none. A light finds its shapes by where it stands. Included before URP's lighting, which then asks LampShadeKept where it would ask a point light's shadow map.
#ifndef BOAT_LAMP_SHADE
#define BOAT_LAMP_SHADE

#if defined(LAMP_SHADE)

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

#define SHADE_LAMPS 4
#define SHADE_SHAPES 16
#define SHADE_WAYS 16

static const float ShadeWide = 0.12, ShadeCrispest = 0.012, ShadeThins = 5.0, ShadeDarkest = 0.85, ShadeNears = 0.15, ShadeAtFoot = 0.03, ShadeFlatHalf = 0.05, ShadeMeets = 0.5, ShadeMeetsWithin = 0.12, ShadeSame = 0.2;

float4 _ShadeLampAt[SHADE_LAMPS];
float4 _ShadeLampOf[SHADE_LAMPS];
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

half LampShadeAt(float3 lamp, float3 p)
{
    float left = 1.0;
    [loop] for (int i = 0; i < SHADE_LAMPS; i++)
    {
        float3 off = _ShadeLampAt[i].xyz - lamp;
        [branch] if (_ShadeLampAt[i].w <= 0.0 || dot(off, off) > ShadeSame * ShadeSame) continue;
        float3 way = lamp + _ShadeLampOf[i].yzw - p;
        float far = max(length(way), 1e-3);
        uint there = far < _ShadeLampOf[i].x ? ShadeInTheWay(i, p - lamp) : 0u;
        [loop] while (there != 0u)
        {
            uint k = firstbitlow(there);
            there &= there - 1u;
            uint at = (uint)i * SHADE_SHAPES + k;
            left *= ShadeLeft(p, way / far, far, _ShadeShapeA[at], _ShadeShapeB[at], _ShadeShapeC[at]);
        }
        return lerp(1.0, left, _ShadeLampAt[i].w);
    }
    return 1.0;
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
