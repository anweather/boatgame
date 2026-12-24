// The test ground's surface (C143's overnight rounds): the ground's picture (its colour, and in its alpha how much of it is grass) grained by a fixed
// hash of the place at every scale from a blade to a hundred metres, each scale faded out where a pixel spans it so nothing shimmers; grass speckled
// with dark gaps and pale tips, its hue wandering between green, olive and straw; bare earth gritted with clods; the turf's normal bumped by the fine
// grain; and grass lit through by a low sun in front of the eye; a steep bare face grained in its own plane (not the picture from above, which smears
// down it), its value kept from the picture (darker at its foot and at the water's mark), sediment in beds, thin layers and joints, or granite
// (_TestGroundGranite) in curved sheets with their cracks, sparse cross joints and lichen, both streaked dark down the fall line and stained. a sandy
// shore (the green and blue of _TestGroundDepth, where the ground says it is rippled) in wind ripples a hand apart, wider swash ripples, runnels and a
// sheen where it is wet. Leaves (_Leafy, set on the leaves alone) broken by a fixed 3D hash into leaf and spray shades and cut away toward a lump's
// silhouette, so a crown's edge is ragged with sky through it; pale bark (_Bark: a birch's) marked with dark dashes and bands; bare ground strewn with
// fallen leaves (_TestGroundLitter). Past the square the ground's own look at its place (_TestGroundFar, a coarser picture), met by the square's picture
// folded back over the first 30 m (_TestGroundFold, set on the ground alone), never a band of the edge mirrored out to the haze. TestGroundPassFragment
// is LitForwardPass.hlsl's LitPassFragment with the grain before the lighting and the glow after it.
#ifndef BOAT_TEST_GROUND_SURFACE_INCLUDED
#define BOAT_TEST_GROUND_SURFACE_INCLUDED

#include "../../../Air/Shaders/AiredLit.hlsl"
#include "../../../World/Shaders/CanopyLight.hlsl"
#if defined(GROUND_UNDERFOOT)
#include "../../../Paths/Shaders/TroddenGround.hlsl"
#include "../../../Look/Shaders/Underfoot.hlsl"
#endif

float _Grain;
float _Glow;
float _TestGroundGranite;
float _TestGroundLitter;
float _TestGroundTrodden;
float _Leafy;
float _Bark;
float4 _TestGroundPlace;
float _TestGroundWet;
float4 _TestGroundFold;
float4 _TestGroundFarArea;
TEXTURE2D(_TestGroundFar);
SAMPLER(sampler_TestGroundFar);
float4 _TestGroundDepthArea;
TEXTURE2D(_TestGroundDepth);
SAMPLER(sampler_TestGroundDepth);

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

float TGHash3(float3 p)
{
    p = frac(p * 0.1031);
    p += dot(p, p.zyx + 31.32);
    return frac((p.x + p.y) * p.z);
}

float TGNoise3(float3 p)
{
    float3 i = floor(p);
    float3 f = frac(p);
    float3 u = f * f * (3.0 - 2.0 * f);
    float a = lerp(lerp(TGHash3(i), TGHash3(i + float3(1, 0, 0)), u.x), lerp(TGHash3(i + float3(0, 1, 0)), TGHash3(i + float3(1, 1, 0)), u.x), u.y);
    float b = lerp(lerp(TGHash3(i + float3(0, 0, 1)), TGHash3(i + float3(1, 0, 1)), u.x), lerp(TGHash3(i + float3(0, 1, 1)), TGHash3(i + float3(1, 1, 1)), u.x), u.y);
    return lerp(a, b, u.z);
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
    half lum = dot(albedo, half3(0.3, 0.59, 0.11));
    half3 even = lerp(albedo, half3(lum, lum, lum), 0.55) * 0.9;
    float grit = (TGNoise(face / 0.25 + 1.9) - 0.5) * TGSeen(0.25, onFace);
    float broad = TGNoise(face / 23.0 + 6.6) - 0.5;

    float beds = (TGNoise(float2(face.x / 40.0, face.y / 1.4) + 5.1) - 0.5) * TGSeen(1.4, onFace);
    float thin = (TGNoise(float2(face.x / 11.0, face.y / 0.45) + 9.3) - 0.5) * TGSeen(0.45, onFace);
    float joint = abs(TGNoise(float2(face.x / 1.3, face.y / 9.0) + 2.4) - 0.5);
    float jointDark = (1.0 - smoothstep(0.0, 0.02, joint)) * TGSeen(1.3, onFace);
    float layered = (1.0 + 1.1 * beds + 0.6 * thin) * (1.0 - 0.5 * jointDark);

    float bend = TGNoise(face / 55.0 + 3.3) * 9.0 + TGNoise(face / 13.0 + 6.1) * 2.0;
    float along = face.y + 0.3 * face.x + bend;
    float spacing = 3.0 + 4.0 * TGNoise(face / 70.0 + 1.7);
    float sheet = frac(along / spacing);
    float sheetSeen = TGSeen(spacing * 0.25, onFace);
    float crack = (1.0 - smoothstep(0.0, 0.05, sheet)) * sheetSeen * step(0.6, TGNoise(face / 9.0 + 4.2));
    float slab = (sheet - 0.5) * sheetSeen;
    float cross = abs(TGNoise(float2(face.x / 3.0 + 2.0 * TGNoise(face / 20.0 + 0.7), face.y / 30.0) + 5.5) - 0.5);
    float crossDark = (1.0 - smoothstep(0.0, 0.018, cross)) * TGSeen(3.0, onFace) * step(0.5, TGNoise(face / 17.0 + 9.9));
    float granite = (1.0 + 0.4 * slab + 0.2 * broad) * (1.0 - 0.7 * crack) * (1.0 - 0.6 * crossDark);

    half3 rock = even * lerp(layered, granite, _TestGroundGranite) * (1.0 + 0.45 * grit + 0.35 * broad);

    float lichen = smoothstep(0.66, 0.74, TGNoise(face / 0.9 + 3.7)) * TGSeen(0.9, onFace) * _TestGroundGranite;
    rock = lerp(rock, half3(0.62, 0.62, 0.55) * (lum + 0.1), lichen * 0.45);

    float streakAt = TGNoise(float2(face.x / 1.7 + 1.5 * TGNoise(face / 15.0 + 2.2), face.y / 70.0) + 4.4);
    float streak = smoothstep(0.5, 0.72, streakAt) * (0.5 + 0.5 * TGNoise(face / 30.0 + 8.8)) * TGSeen(1.7, onFace);
    float stain = saturate((TGNoise(float2(face.x / 6.0, face.y / 45.0) + 7.7) - 0.5) * 2.5);
    return rock * (1.0 - 0.7 * streak) * (1.0 - 0.35 * stain);
}

half2 TGShore(float2 p)
{
    float2 uv = (p - _TestGroundDepthArea.xy) / _TestGroundDepthArea.zw;
    float inside = step(0.0, uv.x) * step(uv.x, 1.0) * step(0.0, uv.y) * step(uv.y, 1.0);
    return SAMPLE_TEXTURE2D_LOD(_TestGroundDepth, sampler_TestGroundDepth, saturate(uv), 0).gb * inside * step(0.95, _Grain);
}

float TGRipples(float2 p, float wave, float salt, out float slope)
{
    float2 wind = float2(0.8, 0.6);
    float2 q = p + 1.2 * float2(TGNoise(p / 3.1 + 1.1 + salt), TGNoise(p / 3.1 + 7.3 + salt)) + 0.3 * float2(TGNoise(p / 1.1 + 2.6 + salt), TGNoise(p / 1.1 + 4.8 + salt));
    float crest = frac(dot(q, wind) / wave + 0.6 * TGNoise(p / 1.3 + 4.0 + salt));
    slope = crest < 0.7 ? 1.0 / 0.7 : -1.0 / 0.3;
    return crest;
}

void TGRipple(float2 p, float footprint, half sand, half wet, inout float3 normalWS, inout half3 albedo)
{
    float2 wind = float2(0.8, 0.6);
    float patchy = smoothstep(0.2, 0.6, TGNoise(p / 4.0 + 9.4));
    float flat = sand * patchy * saturate(normalWS.y * 4.0 - 3.0);
    float drySlope, wetSlope;
    float dry = TGRipples(p, 0.11, 0.0, drySlope);
    float swash = TGRipples(p, 0.3, 17.0, wetSlope);
    float drySeen = TGSeen(0.055, footprint) * flat * (1.0 - wet);
    float wetSeen = TGSeen(0.15, footprint) * flat * wet;
    normalWS = normalize(normalWS - float3(wind.x, 0, wind.y) * 0.12 * (drySlope * drySeen + wetSlope * wetSeen));
    albedo *= 1.0 - 0.14 * (drySeen * smoothstep(0.55, 0.85, dry) + wetSeen * smoothstep(0.55, 0.85, swash));
    float runnel = TGNoise(float2(dot(p, wind) / 6.0, dot(p, float2(-wind.y, wind.x)) / 1.6) + 2.9);
    albedo *= 1.0 - 0.2 * wet * smoothstep(0.55, 0.75, runnel) * TGSeen(1.6, footprint);
}

void TGLeaves(float3 positionWS, float3 normalWS, inout half3 albedo)
{
    float footprint = max(length(fwidth(positionWS)), 1e-4);
    float3 viewDir = normalize(GetWorldSpaceViewDir(positionWS + _TestGroundPlace.xyz));
    float3 facet = normalize(cross(ddy(positionWS), ddx(positionWS)));
    float edge = 1.0 - saturate(abs(dot(facet, viewDir)));
    float fine = TGSeen(0.12, footprint), sprays = TGSeen(0.5, footprint);
    float leaf = lerp(0.5, TGNoise3(positionWS / 0.12), fine);
    float spray = lerp(0.5, TGNoise3(positionWS / 0.5 + 3.1), sprays);
    float leaves = leaf * 0.45 + spray * 0.55;
    clip(leaves - _Leafy * (0.15 + 0.95 * edge * edge) * sprays);
    albedo *= lerp(1.0, 0.45 + 1.1 * leaves, sprays);
}

void TGBark(float3 positionWS, inout half3 albedo)
{
    half lum = dot(albedo, half3(0.3, 0.59, 0.11));
    float pale = smoothstep(0.15, 0.25, lum);
    float footprint = max(length(fwidth(positionWS)), 1e-4);
    float around = positionWS.x * 0.7 + positionWS.z * 0.7;
    float dash = TGNoise(float2(around / 0.06, positionWS.y / 0.025) + 1.7);
    float band = TGNoise(float2(around / 0.5, positionWS.y / 0.35) + 6.3);
    float marks = smoothstep(0.72, 0.8, dash) * TGSeen(0.06, footprint) + smoothstep(0.75, 0.85, band) * 0.8 * TGSeen(0.35, footprint);
    albedo = lerp(albedo, albedo * 0.18, saturate(marks) * pale);
}

void TGGrain(float3 positionWS, inout float3 normalWS, inout half3 albedo, half grass)
{
    float2 p = positionWS.xz;
    float footprint = max(length(fwidth(p)), 1e-4);
    half2 shore = TGShore(p);
    if (shore.x + shore.y > 0.0) TGRipple(p, footprint, shore.x * (1.0 - grass), shore.y, normalWS, albedo);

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
    if (_TestGroundLitter > 0.0)
    {
        float2 r = p + 0.04 * float2(TGNoise(p / 0.07 + 3.3), TGNoise(p / 0.07 + 5.1));
        float leaf = TGNoise(r / 0.045 + 7.7);
        float kind = TGNoise(r / 0.11 + 1.9);
        half3 tint = kind < 0.4 ? half3(1.35, 0.85, 0.5) : kind < 0.65 ? half3(1.25, 1.1, 0.55) : half3(0.55, 0.5, 0.45);
        float strewn = smoothstep(0.45, 0.6, leaf) * TGSeen(0.045, footprint) * _TestGroundLitter * (0.6 + 0.4 * TGNoise(p / 3.0 + 2.0));
        bare = lerp(bare, bare * tint, strewn);
        bare *= 1.0 - 0.35 * smoothstep(0.75, 0.9, TGNoise(r / 0.6 + 8.8)) * TGSeen(0.6, footprint) * _TestGroundLitter;
    }
    bare = lerp(bare, albedo * (1.0 + 0.25 * broad + 0.12 * middle + 0.2 * fine), shore.x * (1.0 - grass));
    float grit = TGOctave(p, 0.014, footprint, 2.2);
    bare = lerp(bare, albedo * (1.0 + 0.55 * broad + 0.4 * middle + 0.08 * fine + 0.12 * blade + 0.16 * grit), _TestGroundTrodden);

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
    float bump = 0.35 * _Grain * TGSeen(0.12, footprint) * (1.0 - 0.85 * _TestGroundTrodden * (1.0 - grass));
    normalWS = normalize(normalWS + float3(-hx, 0, -hz) * bump);
}

float TGFolded(float v)
{
    float size = _TestGroundFold.x, band = _TestGroundFold.y;
    if (v < 0.0) return band - abs(fmod(-v, 2.0 * band) - band);
    if (v > size) return size - (band - abs(fmod(v - size, 2.0 * band) - band));
    return v;
}

half4 TGPicture(float2 p)
{
    float across = _TestGroundFold.z * _TestGroundFold.w;
    float2 uv = (float2(TGFolded(p.x), TGFolded(p.y)) / _TestGroundFold.w + 0.5) / _TestGroundFold.z;
    half4 near = SAMPLE_TEXTURE2D_GRAD(_BaseMap, sampler_BaseMap, uv, ddx(p) / across, ddy(p) / across);
    float size = _TestGroundFold.x;
    float beyond = max(max(-p.x, p.x - size), max(-p.y, p.y - size));
    if (beyond <= 0.0 || _TestGroundFold.y >= size) return near;
    float2 farUv = (p - _TestGroundFarArea.xy) / _TestGroundFarArea.zw;
    half4 far = SAMPLE_TEXTURE2D_GRAD(_TestGroundFar, sampler_TestGroundFar, farUv, ddx(p) / _TestGroundFarArea.z, ddy(p) / _TestGroundFarArea.w);
    return lerp(near, far, saturate(beyond / 30.0));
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
    float3 at = input.positionWS - _TestGroundPlace.xyz;
    if (_TestGroundFold.x > 0.0)
    {
        half4 picture = TGPicture(at.xz);
        surfaceData.albedo = picture.rgb * _BaseColor.rgb;
        grass = picture.a;
    }
    surfaceData.alpha = 1.0;
    float3 normalWS = input.normalWS;
    if (_Leafy > 0.0) TGLeaves(at, normalWS, surfaceData.albedo);
    if (_Bark > 0.0) TGBark(at, surfaceData.albedo);
    TGGrain(at, normalWS, surfaceData.albedo, grass);
    surfaceData.smoothness = lerp(surfaceData.smoothness, 0.8, TGShore(at.xz).y);
    surfaceData.albedo *= 1.0 - 0.25 * _TestGroundWet * (1.0 - smoothstep(0.1, 0.7, at.y));
    #if defined(GROUND_UNDERFOOT)
    [branch] if (_Leafy <= 0.0 && _Bark <= 0.0 && _TestGroundFold.x > 0.0)
        surfaceData.smoothness = max(surfaceData.smoothness, FloorTown(at.xz, grass, normalWS.y, distance(input.positionWS, _WorldSpaceCameraPos), max(length(ddx(at)),
            length(ddy(at))) * 0.7, surfaceData.albedo, normalWS) * (1.0 - TGShore(at.xz).x * (1.0 - grass)));
    #endif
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

    surfaceData.occlusion *= CanopyOpen(inputData.positionWS, inputData.normalWS);
    half4 color = UniversalFragmentPBR(inputData, surfaceData);
    color.rgb += surfaceData.albedo * CanopyLamps(inputData.positionWS, inputData.normalWS, 0.0);
    color.rgb += TGGlow(inputData, surfaceData.albedo, grass);
    color.rgb = AiredOrSceneFog(color.rgb, inputData.positionWS, inputData.fogCoord);
    color.a = 1.0;

    outColor = color;

#ifdef _WRITE_RENDERING_LAYERS
    outRenderingLayers = EncodeMeshRenderingLayer();
#endif
}

#endif
