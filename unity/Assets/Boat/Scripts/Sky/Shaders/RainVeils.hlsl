// The rain seen far off under the fluffy heaps (-cloud-fluff): broad soft veils in place of curtains whose noise was finer than a pixel at
// 15 km and stood as torn ticks on the line. SkyOver.hlsl asks it (RainCurtains, RainCurtainsOnTheLine).
#ifndef BOAT_RAIN_VEILS
#define BOAT_RAIN_VEILS

static const float VeilsWide = 40000.0, VeilsNarrow = 24000.0, VeilsStreak = 5000.0;
static const float VeilsTopLow = 0.035, VeilsTopHigh = 0.13, VeilsDark = 0.34, VeilsGapLight = 0.07, VeilsStreaked = 0.1;

float VeilsOfRain(float2 far)
{
    float2 bent = (float2(Noise2(far / 24000.0, 0.41), Noise2(far / 24000.0, 0.87)) - 0.5) * 6000.0;
    return smoothstep(0.3, 0.75, Noise2((far + bent) / VeilsWide, 0.53) * 0.7 + Noise2((far + bent) / VeilsNarrow, 0.11) * 0.3);
}

float SoftCurtains(float3 d)
{
    [branch] if (_SkyHere.y <= 0.0 || d.y >= VeilsTopHigh) return 1.0;
    float2 far = CurtainsFar(d);
    float top = lerp(VeilsTopLow, VeilsTopHigh, Noise2(far / VeilsWide, 0.19));
    float hangs = 1.0 - smoothstep(top * 0.1, top, d.y);
    float streaked = (Noise2(far / VeilsStreak, 0.29) - 0.5) * VeilsStreaked * smoothstep(0.0, 0.02, d.y);
    return lerp(1.0, lerp(1.0 + VeilsGapLight, 1.0 - VeilsDark, VeilsOfRain(far)) + streaked, hangs * saturate(_SkyHere.y));
}

#endif
