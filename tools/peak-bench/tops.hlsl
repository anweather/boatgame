// The peak bench's look up through the clouds: a column of air a picture's column, a height a row, how thick the game's own cloud is there, asked of the sky's own shader as a ray toward the sun asks it.
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "SkyCommon.hlsl"

float4 _TopsLook;

float4 Tops(float4 at : SV_POSITION) : SV_Target
{
    float column = floor(at.x), across = _TopsLook.x;
    float2 place = _WorldSpaceCameraPos.xz + (float2(fmod(column, 32.0), floor(column / 32.0)) - float2(15.5, 7.5)) * across;
    float3 p = float3(place.x, lerp(_TopsLook.y, _TopsLook.z, (floor(at.y) + 0.5) / _TopsLook.w), place.y);
    float big = SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, p / 2600.0, 0).r, fine = SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, p / 420.0, 0).r;
    return float4(DensityAlone(p, true) * _CloudDensity, big, fine, 1.0);
}
