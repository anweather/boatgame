// The high veil's ring, sun dogs and overhead arc as they would be (experiments #1289, #1290): SkyCommon.hlsl's Veils with the ring's red inner edge, the darker sky inside it, the dogs and the arc, the same sums as HaloTrial.cs; draw.mjs lays it over Veils in a throwaway copy of the shaders, HALO_DOGS and HALO_ARC say which of them it draws, HALO_HERE that the ice is lit by the veil over the eye wherever the veil that way is thinner.
static const float HaloInsideDims = 0.25, HaloRingBright = 0.28, HaloDogBright = 0.8, HaloArcBright = 0.3, HaloByMoon = 5.0;
static const float3 HaloIce = float3(1.307, 1.311, 1.317), HaloEdges = float3(21.75, 22.1, 22.45);

float3 HaloRing(float angle)
{
    float3 past = max(angle - HaloEdges, 0.0);
    return smoothstep(HaloEdges - 0.9, HaloEdges + 0.5, angle) * (0.8 * exp(-past / 1.6) + 0.2 * exp(-past / 6.0));
}

float HaloInside(float angle)
{
    return (1.0 - smoothstep(20.8, 22.6, angle)) * smoothstep(5.0, 14.0, angle);
}

float3 HaloDogs(float at, float across, float up)
{
    float shown = 1.0 - smoothstep(25.0, 40.0, up);
    if (shown <= 0.0 || up < -1.0) return 0.0;
    float sinUp = sin(radians(up)), cosUp = cos(radians(up));
    float3 away = degrees(2.0 * asin(min(sqrt(HaloIce * HaloIce - sinUp * sinUp) / cosUp * 0.5, 1.0))) - 60.0;
    float3 past = max(across - away, 0.0);
    float tall = (at - up) / 1.9;
    return smoothstep(away - 1.1, away + 0.9, across) * (0.8 * exp(-past / 1.8) + 0.2 * exp(-past / 5.0)) * (exp(-tall * tall) * shown);
}

float3 HaloArc(float at, float toward, float up)
{
    float shown = smoothstep(3.0, 8.0, up) * (1.0 - smoothstep(27.0, 32.0, up));
    if (shown <= 0.0) return 0.0;
    float cosUp = cos(radians(up));
    float3 off = (at - degrees(asin(min(sqrt(HaloIce * HaloIce - cosUp * cosUp), 1.0))) - float3(-0.3, 0.0, 0.3)) / 0.55;
    return exp(-off * off) * (smoothstep(0.35, 0.8, toward) * shown);
}

float3 Veils(float3 d, float3 sun, float3 sky)
{
    if (d.y < 0.005) return sky;
    float mu = dot(d, sun);
    float3 camera = _WorldSpaceCameraPos;
    float fade = smoothstep(0.0, 0.03, d.y);

    float2 xz = camera.xz + d.xz * ((9000.0 - camera.y) / d.y);
    float4 w = Region2Soft(xz);
    float2 dr = xz + _CloudWind.xz * 2.0 + _CloudBy.xz;
    float3 lit = SunAt(9000.0, sun);
    float3 white = lit * 0.75 * (0.6 + 0.4 * Phase(mu, 0.5)) + _AmbientTop * 0.5;
    float angle = acos(clamp(mu, -1.0, 1.0)) * 57.29578, open = w.r * (1.0 - w.g);
#ifdef HALO_HERE
    float4 here = Region2(camera.xz);
    open = max(open, here.r * (1.0 - here.g));
#endif
    if (w.r > 0.01)
    {
        float streak = Noise2Lod(dr / float2(40000.0, 15000.0), 0.52, SheetLod(9000.0, d, 15000.0 / 64.0));
        sky = lerp(sky, white * (1.0 - HaloInsideDims * HaloInside(angle) * open), saturate(w.r * (0.7 + 0.3 * streak) * 0.5) * fade);
        float thin = saturate(w.r * 5.0) * saturate((0.5 - w.r) * 5.0) * saturate((Noise2Lod(dr / 20000.0, 0.9, SheetLod(9000.0, d, 20000.0 / 64.0)) - 0.4) * 4.0);
        if (thin > 0.01)
        {
            float n = SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, float3(dr.x / 2400.0, 0.3, dr.y / 2400.0), SheetLod(9000.0, d, 2400.0 / 32.0)).r;
            sky = lerp(sky, white, saturate((n - 0.4) * 3.0) * thin * 0.75 * fade);
        }
    }
    if (open > 0.01)
    {
        float3 ice = HaloRing(angle) * HaloRingBright;
        float at = degrees(asin(clamp(d.y, -1.0, 1.0))), up = degrees(asin(clamp(sun.y, -1.0, 1.0)));
        float toward = dot(normalize(d.xz + float2(1e-6, 0.0)), normalize(sun.xz + float2(1e-6, 0.0)));
#ifdef HALO_DOGS
        ice += HaloDogs(at, degrees(acos(clamp(toward, -1.0, 1.0))), up) * HaloDogBright;
#endif
#ifdef HALO_ARC
        ice += HaloArc(at, toward, up) * HaloArcBright;
#endif
        sky += lit * ice * (open * fade * lerp(HaloByMoon, 1.0, _SunDisc));
    }

    float2 xz2 = camera.xz + d.xz * ((4500.0 - camera.y) / d.y);
    float mid = Region2Soft(xz2).g;
    if (mid > 0.01)
    {
        float lumps = Noise2Lod((xz2 + _CloudWind.xz + _CloudBy.xz) / 12000.0, 0.44, SheetLod(4500.0, d, 12000.0 / 64.0));
        float cover = saturate(mid * (0.8 + 0.4 * lumps) * 1.15);
        float3 grey = _AmbientTop * (0.45 + 0.15 * lumps) + SunAt(4500.0, sun) * (0.06 + 0.5 * pow(saturate(mu), 24.0));
        sky = lerp(sky, grey, min(cover, 0.985) * fade);
    }
    return sky;
}
