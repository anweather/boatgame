// The slow, wide numbers a look at the clouds asks of the noise at one place on their map, each a flat slice of the noise's volume, drawn
// side by side into two small textures (#1647, CloudFields.cs, CloudPass.shader's Warp and Push passes): how far the weather is pulled
// about and how the sheets stray from it (_CloudWarp), the push of the lumps, the kind of cloud and how heavy a deck is (_CloudPush). A
// pair is one flat read in place of two in the volume, and the texels are the noise's own, read with its own easing, so the numbers come
// back as the noise gives them and no cloud moves. A change to the noise needs them drawn again (CloudFields.Again).
#ifndef BOAT_CLOUD_BAKES
#define BOAT_CLOUD_BAKES

TEXTURE2D(_CloudWarp);
TEXTURE2D(_CloudPush);

float4 Slices(float2 at, float4 slices)
{
    return float4(Noise2(at, slices.x), Noise2(at, slices.y), Noise2(at, slices.z), Noise2(at, slices.w));
}

float4 WarpDrawn(float2 at) { return Slices(at, float4(0.21, 0.71, 0.37, 0.91)); }

float4 PushDrawn(float2 at) { return Slices(at, float4(0.29, 0.83, 0.77, 0.53)); }

float2 WarpAt(float2 xz) { return SAMPLE_TEXTURE2D_LOD(_CloudWarp, sampler_CloudFoot, Smooth(xz / 24000.0, 64.0), 0).xy - 0.5; }

float2 StrayOver(float2 xz, float size) { return SAMPLE_TEXTURE2D_LOD(_CloudWarp, sampler_CloudFoot, Smooth(xz / size, 64.0), 0).zw - 0.5; }

float2 PushAt(float2 xz) { return SAMPLE_TEXTURE2D_LOD(_CloudPush, sampler_CloudFoot, Smooth(xz / 3000.0, 64.0), 0).xy - 0.5; }

float KindAt(float2 xz) { return SAMPLE_TEXTURE2D_LOD(_CloudPush, sampler_CloudFoot, Smooth(xz / 20000.0, 64.0), 0).z; }

float HeavyAt(float2 xz) { return SAMPLE_TEXTURE2D_LOD(_CloudPush, sampler_CloudFoot, Smooth(xz / 15000.0, 64.0), 0).w; }

#endif
