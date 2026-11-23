// Soft sand in the land's shader (B209, SandPatch.cs): the live square's sand height over the beach (r) and the beach's ground (g). The island's ground leaves out where the sand is dug lower than it (SandCut), and the soft sand's own fine mesh (_SAND_OVERLAY) stands on the square's heights where they differ from the ground and is left out elsewhere (SandOverlayCut).
#ifndef SAND_PATCH_INCLUDED
#define SAND_PATCH_INCLUDED

TEXTURE2D(_SandPatchTex);
float4 _SandPatchRect;
float4 _SandDrawRect;
float4 _SandIslandOrigin;

#define SandShows 0.003

float2 SandPatchAt(float2 xz)
{
    float2 uv = (xz - _SandPatchRect.xy) * _SandPatchRect.z;
    return SAMPLE_TEXTURE2D_LOD(_SandPatchTex, sampler_LinearClamp, uv, 0).rg;
}

bool SandDrawn(float2 xz)
{
    float2 d = xz - _SandDrawRect.xy;
    return _SandPatchRect.w > 0.5 && all(d > 0.0) && all(d < _SandDrawRect.z);
}

void SandCut(float3 p)
{
    #if defined(_SAND_PATCH) && !defined(_SAND_OVERLAY)
    if (SandDrawn(p.xz)) clip(SandPatchAt(p.xz).r + SandShows);
    #endif
}

float3 SandOverlayWorld(float3 positionOS, out float3 normalWS)
{
    float3 p = mul(UNITY_MATRIX_M, float4(positionOS, 1.0)).xyz;
    float2 here = SandPatchAt(p.xz);
    float step = 0.4;
    float gx = SandPatchAt(p.xz + float2(step, 0.0)).g - SandPatchAt(p.xz - float2(step, 0.0)).g;
    float gz = SandPatchAt(p.xz + float2(0.0, step)).g - SandPatchAt(p.xz - float2(0.0, step)).g;
    normalWS = normalize(float3(-gx / (2.0 * step), 1.0, -gz / (2.0 * step)));
    p.y = here.g + here.r;
    return p;
}

float3 SandOverlayNormal(float3 groundNormal, float2 xz)
{
    float t = 1.0 / (_SandPatchRect.z * 1024.0);
    float dx = SandPatchAt(xz + float2(t, 0.0)).r - SandPatchAt(xz - float2(t, 0.0)).r;
    float dz = SandPatchAt(xz + float2(0.0, t)).r - SandPatchAt(xz - float2(0.0, t)).r;
    float2 slope = groundNormal.xz / max(groundNormal.y, 0.3) - float2(dx, dz) / (2.0 * t);
    return normalize(float3(slope.x, 1.0, slope.y));
}

void SandOverlayCut(float2 xz)
{
    clip(abs(SandPatchAt(xz).r) - SandShows * 0.4);
}

#endif
