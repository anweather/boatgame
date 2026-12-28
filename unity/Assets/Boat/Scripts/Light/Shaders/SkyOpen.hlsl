// How open the ground is to the sky (experiment #1536, SkyOpenness.cs, SkyOpenStep.cs): an island's map of the share of the sky's light
// each place takes, set on its ground's, rocks' and grass's blocks with its place (_SkyOpenRect: its corner, then one over its width and
// height in metres, all 0 when there is none) and read at the island's own place; the sky's light is cut by it only where a map is set
// (-sky-openness), so with none the light is the same to the bit.
#ifndef BOAT_SKY_OPEN
#define BOAT_SKY_OPEN

TEXTURE2D(_SkyOpen);
float4 _SkyOpenRect;

half SkyOpenAt(float2 local)
{
    return SAMPLE_TEXTURE2D_LOD(_SkyOpen, sampler_LinearClamp, (local - _SkyOpenRect.xy) * _SkyOpenRect.zw, 0).r;
}

void SkyOpened(inout half3 sky, float2 local)
{
    [branch] if (_SkyOpenRect.z > 0.0)
        sky *= SkyOpenAt(local);
}

void SkyClosedOff(inout half3 lit, half3 sky, float2 local)
{
    [branch] if (_SkyOpenRect.z > 0.0)
        lit -= sky * (1.0 - SkyOpenAt(local));
}

#endif
