// What grows where on an island's grass (B98, B149, F42), for the three that draw from it: today's shells (Grass.shader), the grass by its map (GrassMapped.hlsl) and that map
// (GrassGround, brief 605): the material's numbers, a corner's ground, how tall the tufts are and how much grows at a place. Where the grass is as it was, so are these sums, one for one.
#ifndef BOAT_GRASS_GROWS
#define BOAT_GRASS_GROWS

TEXTURE2D(_PalmShade);
TEXTURE2D(_GrassOff);

CBUFFER_START(UnityPerMaterial)
half4 _Grass, _Lush, _Dry, _Earth;
float4 _PalmShadeRect, _GroundLayersRect;
float _GrassShell, _GrassSlab;
float4 _GrassLook;
float4 _GrownLook;
float4 _GrassOffRect;
float _GrassOffRagged;
float4 _PathNearRect;
float4 _FloorStrewn;
float4 _GrassMapRect;
CBUFFER_END

static const float WoodLets = 0.07, MeadowWide = 1.2, SlopesHold = 0.85;

struct Attributes
{
    float4 positionOS : POSITION;
    float3 normalOS : NORMAL;
    half4 color : COLOR;
    float4 made : TEXCOORD1;
};

struct GrassFoot
{
    float3 ground, n;
    float2 q, asToday;
    float rough, bank, cover, clump, green, share;
    half2 palmShade;
    GroundLayer layer;
};

GrassFoot GrassFootOf(Attributes input)
{
    GrassFoot f;
    f.ground = TransformObjectToWorld(input.positionOS.xyz);
    f.n = normalize(TransformObjectToWorldNormal(input.normalOS));
    f.q = input.positionOS.xz;
    f.asToday = f.q - _GrownLook.zw;
    f.rough = GroundRough(f.asToday);
    float bare = GroundBare(input.color.g, f.n.y, f.rough, input.positionOS.y);
    f.palmShade = SAMPLE_TEXTURE2D_LOD(_PalmShade, sampler_LinearClamp, (f.q - _PalmShadeRect.xy) * _PalmShadeRect.zw, 0).rg;
    f.layer = GroundLayersAt(f.q, f.asToday, _GroundLayersRect, f.n.y, f.palmShade.g);
    f.clump = GrassClump(f.asToday);
    f.bank = smoothstep(2.0, 3.5, PathAt(f.q, _PathNearRect).from);
    #if defined(GROUND_UNDERFOOT)
    float mostSide = max(input.made.r, input.made.b);
    f.layer.earth *= 1.0 - SlopesHold * saturate(input.made.a - 1.0) * smoothstep(0.02, 0.16, (input.made.g - mostSide) / max(input.made.g, 0.01));
    #endif
    f.cover = (1.0 - bare * f.bank) * (1.0 - f.layer.earth * f.bank) * (1.0 - input.color.r) * input.color.a;
    f.green = GroundGreen(input.positionOS.y, lerp(1.0, f.n.y, f.bank), f.rough, GroundNoise(f.asToday * 0.06)) - 0.25;
    f.green = lerp(f.green, 0.75, _GrassLook.z * saturate(input.made.a - 1.0));
    f.share = smoothstep(0.1, 0.45, f.clump + 0.25 * f.cover) * saturate((f.clump - 1.0 + _GrassLook.y) * 4.0 + step(1.0, _GrassLook.y));
    return f;
}

half3 GrassTurfOf(GrassFoot f, float4 made)
{
    half3 turf = GroundTurf(f.layer, _Grass.rgb, _Lush.rgb, _Dry.rgb, _Earth.rgb, f.rough);
    return lerp(turf, MadeTurf(made.rgb, f.layer, f.rough), saturate(made.a - 1.0));
}

static const float GrassLawnWhole = 0.9999, GrassVergeTuftMost = 1.3001, GrassVergeFrom = 1.6, GrassVergeSpan = 3.6;

float GrassVergeTuft(float from)
{
    return 1.0 + 0.3 * smoothstep(0.05, 0.3, from) * (1.0 - smoothstep(0.6, 1.4, from));
}

float GrassTuftAt(float2 asToday, float tussock)
{
    return (0.55 + 0.45 * smoothstep(0.15, 0.7, GroundNoise(asToday * 1.37 + 3.1))) * lerp(0.6, 1.0, tussock);
}

float GrassRags(float2 asToday)
{
    float3 rags = float3(GroundNoise(asToday * 5.3 + 3.7), GroundNoise(asToday * 13.7 + 1.3), GroundNoise(asToday * 2.1 + 7.7));
    return (rags.x - 0.5) * 0.5 + (rags.y - 0.5) * 0.25 + (rags.z - 0.5) * 0.3;
}

float GrassOffAt(float2 q)
{
    return SAMPLE_TEXTURE2D_LOD(_GrassOff, sampler_LinearClamp, (q - _GrassOffRect.xy) * _GrassOffRect.zw, 0).r;
}

float GrassGrown(float2 q, float2 asToday, float tuft, float tussock, float lawn, float covered, float green, float wood, float off)
{
    float clump = 1.0, sprout = 1.0;
    [branch] if (lawn < GrassLawnWhole)
    {
        clump = smoothstep(0.44, 0.56, GroundNoise(asToday * 0.85 + 11.0) * 0.65 + GroundNoise(asToday * 2.7 + 1.3) * 0.35);
        sprout = smoothstep(0.46, 0.66, GroundNoise(asToday * 3.3 + 5.0) * 0.6 + GroundNoise(asToday * 7.9 + 2.0) * 0.4);
    }
    float grow = min(covered * (0.62 + 0.38 * tuft) * lerp(lerp(0.2, 0.85, lawn), 1.0, tussock), green * 1.333);
    grow = grow * lerp(lerp(0.3, 1.0, clump), 1.0, lawn) * lerp(1.0, 0.55, smoothstep(0.1, 0.6, off) * _GrassOffRagged);
    grow = lerp(min(grow * 4.0, 0.8) * sprout, grow, lawn);
    #if defined(GROUND_UNDERFOOT)
    [branch] if (lawn < GrassLawnWhole || wood > 0.0)
    {
        FloorSums floorSums = FloorSummed(q, 0.02, 0.0);
        grow *= smoothstep(0.3, 0.55, floorSums.high + 0.55 * lawn) * lerp(1.0, WoodLets, FloorGives(wood, floorSums));
    }
    #endif
    return grow;
}

#endif
