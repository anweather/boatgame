// The rain that hangs under the belt of a mountain in cloud (MountainCloud.cs says how much), along a look as far as what stands solid in it: it begins under the belt, so one who
// comes down out of the grey comes into it. With -low-haze (_MountainDay.y) the air before it takes it as it takes the foot it hangs before. Compiled in only as SKY_MOUNTAIN.
#ifndef BOAT_MOUNTAIN_RAIN
#define BOAT_MOUNTAIN_RAIN

static const float MountainRainThick = 0.0011, MountainRainWide = 3600.0;
static const int MountainRainSteps = 8;

float4 MountainRain(float3 d, float jitter, float upto, float3 air)
{
    [branch] if (_MountainBelt.y <= 0.0) return float4(0.0, 0.0, 0.0, 1.0);
    float2 from = _WorldSpaceCameraPos.xz - _MountainAt.xy;
    float flat = max(dot(d.xz, d.xz), 1e-6), b = dot(from, d.xz) / flat, c = (dot(from, from) - MountainRainWide * MountainRainWide) / flat, h = b * b - c;
    [branch] if (h <= 0.0) return float4(0.0, 0.0, 0.0, 1.0);
    float start = max(-b - sqrt(h), 0.0), end = min(-b + sqrt(h), upto), light = 0.0, through = 1.0;
    [branch] if (end <= start) return float4(0.0, 0.0, 0.0, 1.0);
    float3 o = float3(0.0, Earth + _WorldSpaceCameraPos.y, 0.0), fall = _RainFall.y < -0.1 ? _RainFall.xyz : float3(0.0, -8.0, 0.0);
    float ds = (end - start) / MountainRainSteps;
    [loop] for (int k = 0; k < MountainRainSteps; k++)
    {
        float t = start + ds * (k + jitter);
        float3 p = AlongRay(o, d, _WorldSpaceCameraPos, t), r = p - fall * _RainFall.w;
        float under = smoothstep(_CloudBase - 60.0, _CloudBase - 60.0 - MountainRags, p.y), away = (length(p.xz - _MountainAt.xy) - MountainRound(_CloudBase)) / MountainRainWide;
        float streak = SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, float3(r.x + fall.x / -fall.y * r.y, r.y, r.z + fall.z / -fall.y * r.y) / float3(700.0, 2600.0, 700.0), 0).r;
        float tr = exp(-_MountainBelt.y * MountainRainThick * under * saturate(1.0 - away * 1.6) * (0.3 + 0.9 * streak) * ds);
        light += through * (1.0 - tr);
        through *= tr;
    }
    float3 grey = DeckGrey(lerp(lerp(_AmbientBottom, _AmbientTop, 0.35), air, 0.5)) * 0.8;
    [branch] if (_MountainDay.y > 0.0) grey = lerp(FarHaze(d), grey, AirSeen(0.5 * (start + end)));
    return float4(grey * light, through);
}

#endif
