// A hull the sea is not drawn inside (B301, SeaKeptOut.cs): its half-width table in its own frame, and whether a world point is inside it; read by the sea and by the wind's lines in the air (B413).
#ifndef BOAT_SEA_KEPT_OUT
#define BOAT_SEA_KEPT_OUT

float4x4 _SeaKeptOutToLocal;
float4 _SeaKeptOutSize;
float _SeaKeptOutHalfMost;
TEXTURE2D(_SeaKeptOutHalf); SAMPLER(sampler_SeaKeptOutHalf);

bool InsideAHull(float3 p)
{
    float3 l = mul(_SeaKeptOutToLocal, float4(p, 1.0)).xyz;
    float2 uv = float2(l.z / _SeaKeptOutSize.x + 0.5, (l.y - _SeaKeptOutSize.y) / (_SeaKeptOutSize.z - _SeaKeptOutSize.y));
    if (any(uv <= 0.0) || any(uv >= 1.0)) return false;
    return abs(l.x) < SAMPLE_TEXTURE2D_LOD(_SeaKeptOutHalf, sampler_SeaKeptOutHalf, uv, 0).r * _SeaKeptOutHalfMost;
}

bool KeptOutOfAHull(float3 p)
{
    return _SeaKeptOutSize.w > 0.5 && InsideAHull(p);
}

#endif
