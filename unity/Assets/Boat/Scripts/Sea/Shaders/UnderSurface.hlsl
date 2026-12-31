// The sea's surface from below with -under-clear (UnderClear.hlsl): the underside of the very waves one floats in. Within the window, where a small slope faces the eye
// enough, the whole sky bent and pressed into it with the sun broken in it; outside it a mirror of the deep and, near the shore, of the lit bottom; the foam and the wake's
// bubbles pale against the light. Called by Sea.shader.
#ifndef BOAT_UNDER_SURFACE
#define BOAT_UNDER_SURFACE

static const float WindowFaces = 0.6614, UnderUnseenKept = 0.85, WindowBright = 2.6, MirrorDeep = 0.68;

half3 UnderSurfaceSeen(float3 p, float3 waveNormal, float2 local, float2 rest, float bedUnder)
{
    float3 toward = p - _WorldSpaceCameraPos;
    float away = max(length(toward), 1e-3);
    float3 dir = toward / away;
    float whole = _Ripple * _Ripple * (0.003 + 0.00512 * _SeaWind.w), steep = sqrt(0.85 * whole), seen = 0.0;
    float2 slope = 0.0;
    if (_SeaSmallSize.w > 0.5)
    {
        float2 fx = ddx(local), fy = ddy(local);
        float major = max(length(fx), length(fy)), minor = min(length(fx), length(fy));
        float lod = log2(max(sqrt(major * max(minor, major / 8.0)) * 256.0, 1e-4));
        float3 left = saturate(1.0 - max(lod - log2(_SeaSmallSize.xyz), 0.0) / _SeaSmallOctaves.xyz);
        seen = dot(left, _SeaSmallOctaves.xyz) / _SeaSmallOctaves.w;
        slope = (SAMPLE_TEXTURE2D(_SeaSmall0, sampler_SeaSmall0, local / _SeaSmallSize.x + _SeaSmallShiftA.xy).xy
            + SAMPLE_TEXTURE2D(_SeaSmall1, sampler_SeaSmall0, local / _SeaSmallSize.y + _SeaSmallShiftA.zw).xy
            + SAMPLE_TEXTURE2D(_SeaSmall2, sampler_SeaSmall0, local / _SeaSmallSize.z + _SeaSmallShiftB.xy).xy) * steep;
    }
    float unseen = max(whole * (1.0 - UnderUnseenKept * seen), 0.0002);
    float wakeFoam;
    slope += Wake(p.xz, wakeFoam);
    float3 up = waveNormal.y < 0.0 ? -waveNormal : waveNormal;
    float3 n = normalize(up - float3(slope.x, 0.0, slope.y));

    float faces = dot(dir, n), facing = max(faces, 0.02), soft = clamp(sqrt(unseen) * 0.8, 0.006, 0.3);
    float open = smoothstep(WindowFaces - soft, WindowFaces + soft * 1.6, facing);
    float out_ = sqrt(max(1.0 - SunBent * SunBent * (1.0 - facing * facing), soft * soft * 0.5));
    float across = (SunBent * facing - out_) / (SunBent * facing + out_), over = (facing - SunBent * out_) / (facing + SunBent * out_);
    float through = open * (1.0 - saturate(0.5 * (across * across + over * over)));
    float3 bent = normalize(SunBent * dir + (out_ - SunBent * facing) * n);
    bent.y = max(bent.y, 0.02);

    Light light = GetMainLight();
    float3 sunWay = UnderSunWay(light.direction);
    UnderWay way = UnderWayToward(dir.xz);
    half3 window = 0.0;
    [branch] if (through > 0.0)
    {
        half3 sky = GlossyEnvironmentReflection(normalize(bent), p, sqrt(sqrt(unseen)) * 0.7, 1.0, 0.0);
        float wide = 0.0016 + unseen * 1.6, off = 1.0 - saturate(dot(normalize(bent), light.direction));
        window = (sky + light.color * (_UnderClear.z * min(0.11 / wide, 26.0) * exp(-off / wide))) * WindowBright;
    }

    float3 back = reflect(dir, n);
    back.y = min(back.y, -0.03);
    back = normalize(back);
    float3 day = UnderDayLight(light);
    float bottom = max(bedUnder, 0.2) / -back.y;
    float3 spread = way.lost - way.falls * back.y;
    float3 mirrored = MirrorDeep * way.sent * way.lost * (1.0 - exp(-spread * bottom)) / spread * ((day + SampleSH(half3(0.0, 1.0, 0.0)) * (SkySent - 1.0)) * lerp(1.0, 0.42,
        smoothstep(0.0, 0.9, -back.y)) + UnderSunLight(light) * 1.6 * pow(0.5 + 0.5 * dot(back, sunWay), 4.0));
    float2 there = p.xz + back.xz * bottom, wideX = ddx(there), wideY = ddy(there);
    [branch] if (bedUnder < 14.0)
    {
        mirrored += _Sand.rgb * day * UnderLit(way, bedUnder) * exp(-way.lost * bottom) * lerp(1.0, UnderGathered(there, bedUnder, sunWay.xz / sunWay.y, max(length(wideX), length(wideY))), 0.6);
    }
    half3 surface = lerp(mirrored, window, through);

    float foam = 0.0;
    if (_SeaFoamRect.w > 0.5)
    {
        float2 square = (rest - _SeaFoamRect.xy) * _SeaFoamRect.z, edge = min(square, 1.0 - square);
        foam = SAMPLE_TEXTURE2D(_SeaFoamTex, sampler_LinearClamp, square).r * saturate(min(edge.x, edge.y) * 12.0);
    }
    float bubbles = saturate(max(foam, wakeFoam) * 1.2);
    float2 near = SeaNear(local), nearX = ddx(near), nearY = ddy(near);
    [branch] if (bubbles > 0.0)
    {
        bubbles = saturate(bubbles * 1.25 - Bubbles(near, nearX, nearY, 0.7) * 0.75 + 0.05) * smoothstep(0.0, 0.35, bubbles);
        surface = lerp(surface, max(surface * 0.55, day * half3(0.3, 0.38, 0.42)), bubbles * 0.7);
    }
    return surface * exp(-way.lost * away) + UnderAlong(dir, away, way);
}

#endif
