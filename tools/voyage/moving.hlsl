// What moves in the voyage's towns (prepare.mjs lays it into a kit bench's water.hlsl): the clock, and small waves that run over still water.
#ifndef VOYAGE_MOVING
#define VOYAGE_MOVING
float4 _BenchClock;

float2 VoyageWaves(float2 p, float far)
{
    float2 slope = 0.0;
    float turn = 0.55, wide = 6.5, high = 0.021;
    for (int k = 0; k < 7; k++)
    {
        float2 way = float2(cos(turn), sin(turn));
        float runs = 1.25 * sqrt(wide);
        float at = (dot(p, way) - runs * _BenchClock.x * 0.55) * 6.2832 / wide + 1.5 * sin(dot(p, float2(-way.y, way.x)) * 6.2832 / (wide * 2.3) + k * 1.9 + _BenchClock.x * 0.21) + k * 2.4;
        slope += way * cos(at) * high * saturate(wide * 90.0 / max(far, 1.0));
        turn += 2.17;
        wide *= 0.64;
        high *= 0.93;
    }
    return slope * _BenchClock.y;
}
#endif
