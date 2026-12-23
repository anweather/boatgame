// The one function of URP's Random.hlsl the sky's shaders read, by its published sum.
#ifndef SKY_BENCH_RANDOM
#define SKY_BENCH_RANDOM

float InterleavedGradientNoise(float2 pixel, int frame) { return frac(52.9829189 * frac(dot(pixel + frame * 5.588238, float2(0.06711056, 0.00583715)))); }

#endif
