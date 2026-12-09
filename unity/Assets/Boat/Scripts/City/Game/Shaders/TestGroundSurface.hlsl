// The test ground's surface (C143's overnight rounds): the ground's picture (its colour, and in its alpha how much of it is grass) grained by a fixed hash of the place at every scale from a blade to a hundred metres, each scale faded out where a pixel spans it so nothing shimmers; grass speckled with dark gaps and pale tips, its hue wandering between green, olive and straw; bare earth gritted with clods; the turf's normal bumped by the fine grain; and grass lit through by a low sun in front of the eye; a steep bare face grained in its own plane (its beds, thin layers, joints and stains along and up the face, not the picture from above, which smears down it). TestGroundPassFragment is LitForwardPass.hlsl's LitPassFragment with the grain before the lighting and the glow after it.
#ifndef BOAT_TEST_GROUND_SURFACE_INCLUDED
#define BOAT_TEST_GROUND_SURFACE_INCLUDED

float _Grain;
float _Glow;

float TGHash(float2 p)
{
    float3 q = frac(float3(p.xyx) * 0.1031);
    q += dot(q, q.yzx + 33.33);
    return frac((q.x + q.y) * q.z);
}

float TGNoise(float2 p)
{
    float2 i = floor(p);
    float2 f = frac(p);
    float2 u = f * f * (3.0 - 2.0 * f);
    return lerp(lerp(TGHash(i), TGHash(i + float2(1, 0)), u.x), lerp(TGHash(i + float2(0, 1)), TGHash(i + float2(1, 1)), u.x), u.y);
}

float TGSeen(float scale, float footprint)
{
    return saturate(1.5 - 2.0 * footprint / scale);
}

float TGOctave(float2 p, float scale, float footprint, float salt)
{
    return (TGNoise(p / scale + salt) - 0.5) * TGSeen(scale, footprint);
}

half3 TGFace(float2 face, half3 albedo)
{
    float onFace = max(length(fwidth(face)), 1e-4);
    float beds = (TGNoise(float2(face.x / 40.0, face.y / 1.4) + 5.1) - 0.5) * TGSeen(1.4, onFace);
    float thin = (TGNoise(float2(face.x / 11.0, face.y / 0.45) + 9.3) - 0.5) * TGSeen(0.45, onFace);
    float joint = abs(TGNoise(float2(face.x / 1.3, face.y / 9.0) + 2.4) - 0.5);
    float jointDark = (1.0 - smoothstep(0.0, 0.02, joint)) * TGSeen(1.3, onFace);
    float stain = saturate((TGNoise(float2(face.x / 3.5, face.y / 45.0) + 7.7) - 0.5) * 2.5);
    float grit = (TGNoise(face / 0.25 + 1.9) - 0.5) * TGSeen(0.25, onFace);
    half3 even = lerp(albedo, normalize(albedo + 1e-3) * 0.48, 0.6);
    half3 rock = even * (1.0 + 1.1 * beds + 0.6 * thin + 0.45 * grit);
    return rock * (1.0 - 0.5 * jointDark) * (1.0 - 0.45 * stain);
}

void TGGrain(float3 positionWS, inout float3 normalWS, inout half3 albedo, half grass)
{
    float2 p = positionWS.xz;
    float footprint = max(length(fwidth(p)), 1e-4);

    float broad = TGOctave(p, 140.0, footprint, 3.1) + 0.6 * TGOctave(p, 47.0, footprint, 7.7);
    float middle = TGOctave(p, 13.0, footprint, 1.3) + 0.6 * TGOctave(p, 4.1, footprint, 5.9);
    float fine = TGOctave(p, 1.1, footprint, 2.7) + 0.7 * TGOctave(p, 0.33, footprint, 8.3);
    float blade = TGOctave(p, 0.075, footprint, 4.4) + 0.6 * TGOctave(p * float2(1.0, 0.6), 0.03, footprint, 9.1);

    half3 straw = half3(0.46, 0.4, 0.22);
    half3 deep = half3(0.09, 0.17, 0.05);
    half lum = dot(albedo, half3(0.3, 0.59, 0.11));
    half3 grassy = albedo;
    grassy = lerp(grassy, straw * (0.7 + lum), saturate(1.2 * broad + 0.35 * middle) * 0.25);
    grassy = lerp(grassy, deep, saturate(-1.2 * broad - 0.4 * middle) * 0.4);
    grassy *= 1.0 + 0.3 * middle + 0.06 * fine + 0.15 * blade;
    

    half3 bare = albedo * (1.0 + 0.6 * broad + 0.5 * middle + 0.6 * fine + 0.8 * blade);
    bare *= lerp(1.0, 0.55, saturate(TGNoise(p / 0.18 + 2.2) * 3.0 - 2.1) * TGSeen(0.18, footprint));

    albedo = lerp(albedo, lerp(bare, grassy, grass), _Grain);

    float cliff = saturate((0.62 - normalWS.y) / 0.22) * (1.0 - grass);
    if (cliff > 0.0)
    {
        float2 facing = abs(normalWS.xz) + 1e-4;
        facing /= facing.x + facing.y;
        half3 rockX = TGFace(float2(positionWS.z, positionWS.y), albedo);
        half3 rockZ = TGFace(float2(positionWS.x, positionWS.y), albedo);
        half3 rock = rockX * facing.x + rockZ * facing.y;
        albedo = lerp(albedo, rock, cliff * _Grain);
    }

    float e = 0.03;
    float hx = TGNoise((p + float2(e, 0)) / 0.12) - TGNoise((p - float2(e, 0)) / 0.12);
    float hz = TGNoise((p + float2(0, e)) / 0.12) - TGNoise((p - float2(0, e)) / 0.12);
    float bump = 0.35 * _Grain * TGSeen(0.12, footprint);
    normalWS = normalize(normalWS + float3(-hx, 0, -hz) * bump);
}

half3 TGGlow(InputData inputData, half3 albedo, half grass)
{
    Light sun = GetMainLight(inputData.shadowCoord, inputData.positionWS, inputData.shadowMask);
    half facing = saturate(dot(-inputData.viewDirectionWS, sun.direction));
    half through = pow(facing, 4.0) * 0.8 + pow(facing, 24.0) * 0.8;
    half low = saturate(1.0 - sun.direction.y * 2.0);
    return albedo * sun.color * sun.shadowAttenuation * through * low * grass * _Glow;
}

void TestGroundPassFragment(
    Varyings input
    , out half4 outColor : SV_Target0
#ifdef _WRITE_RENDERING_LAYERS
    , out uint outRenderingLayers : SV_Target1
#endif
)
{
    UNITY_SETUP_INSTANCE_ID(input);
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

    SurfaceData surfaceData;
    InitializeStandardLitSurfaceData(input.uv, surfaceData);
    half grass = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv).a;
    surfaceData.alpha = 1.0;
    float3 normalWS = input.normalWS;
    TGGrain(input.positionWS, normalWS, surfaceData.albedo, grass);
    input.normalWS = normalWS;

#ifdef LOD_FADE_CROSSFADE
    LODFadeCrossFade(input.positionCS);
#endif

    InputData inputData;
    InitializeInputData(input, surfaceData.normalTS, inputData);
    SETUP_DEBUG_TEXTURE_DATA(inputData, UNDO_TRANSFORM_TEX(input.uv, _BaseMap));

#if defined(_DBUFFER)
    ApplyDecalToSurfaceData(input.positionCS, surfaceData, inputData);
#endif

    InitializeBakedGIData(input, inputData);

    half4 color = UniversalFragmentPBR(inputData, surfaceData);
    color.rgb += TGGlow(inputData, surfaceData.albedo, grass);
    color.rgb = MixFog(color.rgb, inputData.fogCoord);
    color.a = 1.0;

    outColor = color;

#ifdef _WRITE_RENDERING_LAYERS
    outRenderingLayers = EncodeMeshRenderingLayer();
#endif
}

#endif
