// The clouds in front of the mountain and of the sea under it (brief 312): the sky's own march, stopped where the solid thing at a pixel stands, laid over the picture the sea bench has drawn; and the mist that hangs from the cloud's foot into the wood. What the game has not: its clouds are drawn on the sky behind all land.
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "SkyCommon.hlsl"

TEXTURE2D(_PeakLit);
TEXTURE2D(_PeakDeep);
TEXTURE2D(_PeakBehind); SAMPLER(sampler_PeakBehind);
float4 _PeakMist;
float4 _PeakSize;

float MistAt(float3 p)
{
    float2 off = p.xz - _PeakAt.xy;
    float out_ = length(off) - PeakRound(p.y);
    if (out_ > 900.0 || p.y < 1000.0) return 0.0;
    float torn = PeakNoise(p + float3(_CloudWind.x, 0.0, _CloudWind.z), 640.0) - 0.5;
    float up = smoothstep(_PeakMist.x, _PeakMist.y, p.y + 420.0 * torn) * (1.0 - smoothstep(_PeakMist.z, _PeakMist.z + 90.0, p.y + 160.0 * torn));
    return up * saturate(1.0 - out_ / 900.0) * lerp(0.35, 1.0, saturate(torn + 0.75));
}

float4 PeakOver(float4 at : SV_POSITION) : SV_Target
{
    int3 pixel = int3(at.xy, 0);
    float3 lit = _PeakLit.Load(pixel).rgb;
    float deep = _PeakDeep.Load(pixel).r;
    float2 uv = at.xy / _PeakSize.xy;
    float3 d = normalize(_CloudViewForward + _CloudViewRight * (uv.x * 2.0 - 1.0) * _CloudViewTan.x + _CloudViewUp * (1.0 - uv.y * 2.0) * _CloudViewTan.y);
    Silver = _MoonSilver;
    SkyPixelSpread = 2.0 * _CloudViewTan.y / _PeakSize.y;
    float met = deep > 1e-9 ? 0.1 / deep / max(dot(d, _CloudViewForward), 0.05) : 1.0e8;
    bool solid = met < 9.0e7;
    float3 eye = _WorldSpaceCameraPos, sun = normalize(_SunDirection);
    float2 seed = at.xy;
    float grain = frac(52.9829189 * frac(dot(seed, float2(0.06711056, 0.00583715))));
    if (solid && _PeakAt.z > 0.0)
    {
        float top = eye.y + d.y * met;
        if (max(top, eye.y) > _CloudBase - 60.0)
        {
            DeckOnRay over;
            float3 air = UnderDeck(d, Atmosphere(d, sun), sun, false, over);
            float4 sum = 0.0;
            PeakStop = top < 20.0 ? 1.0e9 : met;
            for (int k = 0; k < 5; k++) sum += Clouds(d, sun, at.xy, frac(grain + 0.2 * k), air, over.deck, over.breaks);
            sum *= 0.2;
            PeakStop = 1.0e9;
            lit = sum.rgb + lit * sum.a;
float hidden = smoothstep(0.86, 0.99, 1.0 - sum.a);
            if (eye.y > _CloudBase && top < 20.0) hidden = max(smoothstep(0.35, 0.9, 1.0 - sum.a), smoothstep(-0.09, -0.02, d.y));
            lit = lerp(lit, SAMPLE_TEXTURE2D_LOD(_PeakBehind, sampler_PeakBehind, uv, 0).rgb, hidden);
        }
    }
    [branch] if (_PeakMist.w > 0.0)
    {
        float reach = min(met, 2600.0), through = 1.0, last = 0.0;
        float3 light = 0.0;
        for (int k = 0; k < 28; k++)
        {
            float t = reach * pow((k + grain) / 28.0, 2.0), ds = t - last;
            last = t;
            float3 p = eye + d * t;
            float thick = MistAt(p) * _PeakMist.w;
            if (thick <= 0.0) continue;
            float open = saturate((p.y - _PeakMist.x) / max(_PeakMist.z - _PeakMist.x, 1.0));
            float3 sky = lerp(_AmbientBottom, _AmbientTop, 0.25 + 0.75 * open);
            sky = lerp(sky, dot(sky, float3(0.2126, 0.7152, 0.0722)) * float3(0.97, 1.0, 1.02), 0.8);
            float3 glow = sky * lerp(0.45, 1.15, open) + SunAt(p.y, sun) * _SunDim * (0.05 + 0.34 * open * open) * (0.6 + 0.9 * Phase(dot(d, sun), 0.6));
            float tr = exp(-thick * ds);
            light += through * glow * (1.0 - tr);
            through *= tr;
        }
        lit = light + lit * through;
    }
    return float4(lit, 1.0);
}
