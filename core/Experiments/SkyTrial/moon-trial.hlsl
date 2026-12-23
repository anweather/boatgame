// The moon's body as it would be (experiment #1347): Sky.shader's Body with the earth's light on its dark part growing as the crescent thins and the air reddening it near the line, the same sums as E1347's trial; draw.mjs lays it over Body in a throwaway copy of the shaders, its light rising from sunset on is the scene's _MoonLight.
float4 Body(float3 d, float3 m, float r, float3 sun, float mottle)
{
    float c = dot(d, m);
    if (c < cos(r * 1.1)) return 0.0;
    float3 side = normalize(cross(m, float3(0.0, 1.0, 0.0))), up = cross(side, m);
    float2 q = float2(dot(d, side), dot(d, up)) / sin(r);
    float rr = dot(q, q);
    float3 n = q.x * side + q.y * up - sqrt(saturate(1.0 - rr)) * m;
    float lit = saturate(dot(n, sun) * 4.0);
    float tone = 0.72 + 0.28 * Noise2(q * 2.3 + mottle, 0.61) - 0.18 * Noise2(q * 6.0 + mottle, 0.13);
    float thin = 0.5 * (1.0 + dot(m, sun));
    float ash = 0.012 + 0.09 * pow(thin, 8.0) * saturate((_MoonLight.x - 0.3) / 0.8) * tone;
    float3 through = AirTransmittance(AtmoGround + 0.002, max(m.y, 0.0)) / AirTransmittance(AtmoGround + 0.002, 1.0);
    return float4((lit * tone + ash) * through, saturate((1.0 - sqrt(rr)) * 14.0));
}
