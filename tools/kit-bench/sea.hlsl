// The kit bench's stand-in sea for the raft's pictures (raft.mjs): a face of the waves RaftScene lays, with small ripples and rain's rings over them, the sky and the raft mirrored in it, what lies under it seen bent and dimmed by the water it is seen through, the sun's and the lamp's glitter, foam where it breaks and where it touches; and from below, the round window of sky and the dark mirror outside it. The game's own sea is Sea.shader.
#include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
#include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"

TEXTURE2D(_BenchScene);
TEXTURE2D(_BenchFacings);
TEXTURE2D(_BenchMirror);
float4 _BenchForward;
float4 _BenchSea;

float3 Ripple(float2 at, float far)
{
    float2 lean = 0.0;
    float size = 2.6, high = 0.062;
    for (int k = 0; k < 5; k++)
    {
        float2 p = at * size + k * 13.7, e = float2(0.02, 0.0);
        float fade = saturate(1.6 - far * size / 130.0);
        float here = BenchNoise(p);
        lean += fade * high * float2(BenchNoise(p + e.xy) - here, BenchNoise(p + e.yx) - here) / e.x;
        at = float2(at.x * 0.86 + at.y * 0.5, -at.x * 0.5 + at.y * 0.86);
        size *= 2.1;
        high *= 0.62;
    }
    return float3(-lean.x, 0.0, -lean.y);
}

float3 Rings(float2 at, float much)
{
    float2 sum = 0.0;
    for (int k = 0; k < 3; k++)
    {
        float2 p = at * (5.0 + 2.0 * k) + 31.0 * k, cell = floor(p);
        float age = BenchHash(cell + 0.7);
        float2 off = frac(p) - 0.5 - 0.4 * (float2(BenchHash(cell + 2.3), BenchHash(cell + 4.1)) - 0.5);
        float r = length(off), ring = age * 0.34;
        sum += off / max(r, 1e-3) * sin((r - ring) * 60.0) * exp(-pow((r - ring) * 22.0, 2.0)) * (1.0 - age) * step(BenchHash(cell + 8.8), 0.8);
    }
    return float3(-sum.x, 0.0, -sum.y) * much;
}

float4 SeaFace(Varyings input) : SV_Target
{
    float3 at = input.positionWS, to = _WorldSpaceCameraPos - at;
    float far = length(to);
    float3 toEye = to / far;
    float2 screen = input.positionCS.xy / _ScreenParams.xy;
    float3 rough = Ripple(at.xz, far) * _BenchSea.x + Rings(at.xz, _BenchSea.z * saturate(1.5 - far / 14.0));
    float3 n = normalize(normalize(input.normalWS) + rough);
    bool under = _BenchWater.z > 0.5;
    if (under)
    {
        float3 down = -n;
        float facing = saturate(dot(down, toEye)), s2 = 1.33 * 1.33 * (1.0 - facing * facing);
        float3 deep = BenchDeep(reflect(-toEye, down));
        float3 color = deep * 1.25;
        if (s2 < 1.0)
        {
            float past = sqrt(1.0 - s2), pass = 1.0 - pow(1.0 - past, 4.0);
            float3 out_ = normalize(1.33 * -toEye + (1.33 * facing - past) * down);
            float3 sky = BenchSky(out_) * 0.9 + _BenchSunLight.rgb * (6.0 * pow(saturate(dot(out_, _BenchSunWay.xyz)), 500.0) + 0.35 * pow(saturate(dot(out_, _BenchSunWay.xyz)), 12.0));
            color = lerp(color, sky * float3(0.72, 0.95, 0.97), pass);
        }
        float lace = smoothstep(0.62, 0.8, input.uv.x + BenchFbm(at.xz * 3.0) * 0.5);
        color = lerp(color, float3(0.7, 0.85, 0.85) * _BenchSunLight.g * 0.3, lace * 0.5);
        return float4(BenchThroughWater(color, far, -toEye) + BenchShafts(at, input.positionCS.xy), 1.0);
    }
    float facing = saturate(dot(n, toEye));
    float mirror = 0.02 + 0.98 * pow(1.0 - max(facing, 0.03), 5.0);
    mirror = lerp(mirror, min(mirror, 0.62), saturate(far / 60.0));
    float3 back = reflect(-toEye, n);
    back.y = abs(back.y) + 0.02 + 0.12 * saturate(far / 150.0);
    float3 sky = BenchSkyStarred(normalize(back), 0.12);
    float4 seen = SAMPLE_TEXTURE2D_LOD(_BenchMirror, sampler_PointClamp, screen + float2(n.x, -n.z) * 0.16 / max(1.0, far * 0.16), 0);
    sky = lerp(sky, seen.rgb, seen.a * saturate(1.2 - at.y * 0.0));

    float here = dot(at - _WorldSpaceCameraPos, _BenchForward.xyz);
    float2 bent = screen + (n.xz - normalize(input.normalWS).xz) * float2(0.10, -0.10) / max(1.0, far * 0.3);
    float behind = SAMPLE_TEXTURE2D_LOD(_BenchFacings, sampler_PointClamp, bent, 0).w;
    float straight = SAMPLE_TEXTURE2D_LOD(_BenchFacings, sampler_PointClamp, screen, 0).w;
    if (behind > 0.0 && behind < here) { bent = screen; behind = straight; }
    float ratio = far / max(here, 1e-3);
    float thick = behind > 0.0 ? (behind - here) * ratio : 60.0;
    float shade = lerp(1.0, MainLightRealtimeShadow(at), saturate(_BenchSunLight.g * 1.1));
    float3 left = exp(-thick * float3(0.42, 0.13, 0.10) * _BenchWaterDeep.w);
    float lift = saturate(at.y * 1.1 + 0.25) * saturate(0.3 + 0.7 * dot(-toEye.xz, _BenchSunWay.xz));
    float3 deep = _BenchWaterDeep.rgb * lerp(0.55, 1.0, shade) * (1.0 + 1.5 * lift);
    float3 low = behind > 0.0 ? SAMPLE_TEXTURE2D_LOD(_BenchScene, sampler_PointClamp, bent, 0).rgb : 0.0;
    float3 color = lerp(low * left + deep * (1.0 - left), sky, mirror);

    float3 halfway = normalize(_BenchSunWay.xyz + toEye);
    float shine = lerp(900.0, 160.0, saturate(far / 120.0));
    color += _BenchSunLight.rgb * shade * _BenchSea.y * pow(saturate(dot(n, halfway)), shine) * (0.5 + 2.4 * mirror) * (shine / 300.0);
    for (int k = 0; k < (int)_BenchCounts.y; k++)
    {
        float3 lamp = _BenchLamps[k].xyz - at;
        float d2 = dot(lamp, lamp);
        color += _BenchLampColours[k].rgb * pow(saturate(dot(n, normalize(normalize(lamp) + toEye))), 260.0) * 1.8 / (d2 * 0.12 + 1.0);
        color += _BenchLampColours[k].rgb * deep * 2.0 / (d2 + 0.6);
    }

    float touch = straight > here ? saturate(1.0 - (straight - here) * ratio * 7.0) : 0.0;
    float lace = BenchFbm(at.xz * 5.5 + 3.0), bubbles = BenchFbm(at.xz * 23.0);
    float foam = smoothstep(0.68, 1.12, input.uv.x * 0.9 + lace * 0.85 * saturate(input.uv.x * 3.0)) * (0.35 + 0.95 * bubbles);
    foam = max(foam, smoothstep(0.55, 0.9, touch * 0.55 + lace * 0.7) * 0.3 * _BenchSea.w);
    float3 white = float3(0.7, 0.75, 0.76) * (SampleSH(n) + _BenchSunLight.rgb * shade * saturate(0.35 + 0.65 * dot(n, _BenchSunWay.xyz)));
    white += BenchLampLight(at, n, float3(0.8, 0.8, 0.8));
    color = lerp(color, white, saturate(foam) * 0.92);
    if (straight > here) color = lerp(SAMPLE_TEXTURE2D_LOD(_BenchScene, sampler_PointClamp, screen, 0).rgb, color, saturate((straight - here) * ratio * 26.0));
    return float4(BenchHazed(color, at), 1.0);
}
