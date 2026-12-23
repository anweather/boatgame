// The great storm in the raft bench's sky for the voyage (prepare.mjs lays it into LitInput.hlsl), after docs/research/weather/storm-shape: from outside a cliff of rain as wide as the sea's edge with a rolled rim and a white foot and lightning in it, from inside a ring of bright cloud round blue.
float4 _VoyageWall;
float4 _VoyageFlash;

half3 VoyageStorm(half3 sky, float3 way)
{
    if (_VoyageWall.x <= 0.0) return sky;
    float flat = max(length(way.xz), 1e-3), e = way.y / flat, round = atan2(way.x, way.z), clock = _VoyageWall.w;
    float off = round - _VoyageWall.y;
    off -= 6.2831853 * floor(off / 6.2831853 + 0.5);
    if (_VoyageWall.z < 1.5)
    {
        float shape = _VoyageWall.x * (0.35 + 0.65 * exp(-off * off * 0.55));
        float2 p = float2(off * 3.2, e * 4.0);
        float roll = BenchFbm(float2(p.x * 1.4 + clock * 0.05, p.y * 1.8 - clock * 0.09)) - 0.5, fine = BenchFbm(p * 5.0 + float2(clock * 0.12, -clock * 0.16)) - 0.5;
        float rim = shape * (1.0 + 0.5 * roll + 0.16 * fine), inside = smoothstep(0.02, -0.05, e - rim), up = saturate(e / max(rim, 1e-3));
        float streak = BenchFbm(float2(off * 34.0 + e * 5.0 + clock * 0.4, e * 2.2 + clock * 0.55)), broad = BenchFbm(float2(off * 6.0 + 9.0, e * 1.4 + clock * 0.06));
        half3 dark = half3(0.034, 0.048, 0.062) * (0.55 + 0.75 * broad + 0.55 * streak);
        float shelf = smoothstep(0.6, 0.86, up) * (0.45 + 1.1 * saturate(0.5 + 1.6 * roll + 0.7 * fine));
        dark = lerp(dark, half3(0.125, 0.15, 0.165), shelf * 0.75);
        dark *= lerp(1.0, 0.45, smoothstep(0.45, 0.62, up) * smoothstep(0.76, 0.62, up));
        float foot = exp(-max(e, 0.0) * 42.0) * (0.45 + 0.75 * BenchFbm(float2(off * 22.0 + clock * 0.3, e * 30.0 - clock * 0.9)));
        dark = lerp(dark, half3(0.3, 0.35, 0.36), saturate(foot) * 0.7);
        if (_VoyageFlash.x > 0.0)
        {
            float2 to = float2(off - _VoyageFlash.y, (e - _VoyageFlash.z) * 1.2);
            float cloudy = 0.35 + 1.3 * BenchFbm(p * 2.6 + 20.0);
            dark += half3(0.5, 0.6, 0.78) * _VoyageFlash.x * exp(-dot(to, to) * 9.0) * cloudy;
            float bend = 0.10 * (BenchNoise(float2(e * 11.0, _VoyageFlash.w)) - 0.5) + 0.045 * (BenchNoise(float2(e * 37.0, _VoyageFlash.w + 5.0)) - 0.5) + 0.016 * (BenchNoise(float2(e * 110.0, _VoyageFlash.w + 9.0)) - 0.5);
            float bolt = abs(off - _VoyageFlash.y - bend), wide = 0.0011;
            float fork = abs(off - _VoyageFlash.y - bend - (0.16 - e) * 0.42 - 0.05 * (BenchNoise(float2(e * 45.0, _VoyageFlash.w + 31.0)) - 0.5));
            float down = smoothstep(rim * 0.8, rim * 0.62, e);
            dark += half3(1.6, 1.8, 2.2) * _VoyageFlash.x * down * (exp(-pow(bolt / wide, 2.0)) * 3.0 + exp(-bolt * 95.0) * 0.32 + (e < 0.16 ? 1.0 : 0.0) * exp(-pow(fork / 0.0008, 2.0)) * 1.4);
        }
        return lerp(sky, dark, inside);
    }
    float2 p = float2(off * 5.0 + clock * 0.02, e * 5.0);
    float heap = BenchFbm(p) * 0.65 + BenchFbm(p * 3.1 + 7.0) * 0.35, top = _VoyageWall.x * (0.72 + 0.75 * heap), inside = smoothstep(0.03, -0.05, e - top);
    float sun = 0.5 - 0.5 * cos(round - atan2(_BenchSunWay.x, _BenchSunWay.z)), lit = saturate(0.35 + 2.4 * (BenchFbm(p * 1.7 + float2(0.0, 0.35)) - BenchFbm(p * 1.7)) + 0.4 * sun), up = saturate(e / max(top, 1e-3));
    half3 cloud = lerp(half3(0.36, 0.43, 0.52), half3(1.0, 0.97, 0.91), saturate(0.25 + 0.85 * lit) * smoothstep(0.0, 0.7, up));
    cloud = lerp(half3(0.17, 0.225, 0.28), cloud, smoothstep(0.0, 0.42, up));
    return lerp(sky, cloud, inside * 0.96);
}
