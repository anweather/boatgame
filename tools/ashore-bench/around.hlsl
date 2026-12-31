// What stands round the island in the ashore bench: the sky as the sky bench drew it (five faces round the eye) and a plain sea, a stand-in for the game's: the sky mirrored in small ripples over sand seen through the water by its depth, ended where the game's own sea is told of ground (SurfStep). Its foam is a guess: judge no white by it.
#define AIR_LOOKS
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
#include "Air.hlsl"
#include "GreatShadow.hlsl"

TEXTURE2D(_BenchSky);
float4 _BenchRight, _BenchUp, _BenchForward;

float3 SkyToward(float3 way)
{
    float3 a = abs(way);
    float face, x, y;
    if (way.y > max(a.x, a.z)) { face = 4.0; x = way.x / way.y; y = -way.z / way.y; }
    else if (a.z >= a.x) { face = way.z > 0.0 ? 0.0 : 2.0; x = way.x / way.z; y = way.y / a.z; }
    else { face = way.x > 0.0 ? 1.0 : 3.0; x = -way.z / way.x; y = way.y / a.x; }
    float2 uv = float2(x, -y) * 0.5 + 0.5;
    uv = clamp(uv, 0.002, 0.998);
    return SAMPLE_TEXTURE2D_LOD(_BenchSky, sampler_LinearClamp, float2((uv.x + face) / 5.0, uv.y), 0).rgb;
}

struct Seen
{
    float4 positionCS : SV_POSITION;
    float3 at : TEXCOORD0;
    float deep : TEXCOORD1;
    float3 bed : TEXCOORD2;
};

Seen SkyVert(uint corner : SV_VertexID)
{
    Seen o;
    float2 p = float2((corner << 1) & 2, corner & 2) * 2.0 - 1.0;
    o.positionCS = float4(p, 0.0, 1.0);
    o.at = _BenchForward.xyz + _BenchRight.xyz * p.x - _BenchUp.xyz * p.y;
    o.deep = 0.0;
    o.bed = 0.0;
    return o;
}

TEXTURE2D(_BlitTexture);

float4 TakenVert(uint corner : SV_VertexID) : SV_POSITION { return float4(float2((corner << 1) & 2, corner & 2) * 2.0 - 1.0, 0.0, 1.0); }

float4 TakenFrag(float4 at : SV_POSITION) : SV_Target { return _BlitTexture.Load(int3(at.xy, 0)); }

float4 SkyFrag(Seen i) : SV_Target { return float4(SkyToward(normalize(i.at)), 1.0); }

Seen SeaVert(float3 p : POSITION, float deep : TEXCOORD0, float3 bed : TEXCOORD1)
{
    Seen o;
    o.at = TransformObjectToWorld(p);
    o.deep = deep;
    o.bed = bed;
    o.positionCS = TransformWorldToHClip(WorldBent(o.at));
    return o;
}

float SeaHash(float2 p) { p = frac(p * float2(0.1031, 0.1030)); p += dot(p, p.yx + 33.33); return frac((p.x + p.y) * p.y); }

float SeaNoise(float2 p)
{
    float2 i = floor(p), f = frac(p), u = f * f * (3.0 - 2.0 * f);
    return lerp(lerp(SeaHash(i), SeaHash(i + float2(1, 0)), u.x), lerp(SeaHash(i + float2(0, 1)), SeaHash(i + float2(1, 1)), u.x), u.y);
}

float4 SeaFrag(Seen i) : SV_Target
{
    clip(i.deep);
    float3 toward = i.at - _WorldSpaceCameraPos;
    float far = length(toward);
    toward /= far;
    float2 q = i.at.xz;
    float fine = saturate(1.0 - far / 400.0);
    float2 slope = (float2(SeaNoise(q * 0.7), SeaNoise(q * 0.7 + 31.0)) - 0.5) * 0.16 + (float2(SeaNoise(q * 2.9 + 7.0), SeaNoise(q * 2.9 + 53.0)) - 0.5) * 0.14 * fine;
    float3 n = normalize(float3(slope.x, 1.0, slope.y));
    float mirrored = 0.02 + 0.98 * pow(1.0 - saturate(dot(n, -toward)), 5.0);
    float3 up = reflect(toward, n);
    up.y = abs(up.y) + 0.02;
    float3 deepBlue = float3(0.012, 0.06, 0.085), sand = i.bed;
    float down = max(i.deep, 0.0) * (1.0 + 0.4 / max(-toward.y, 0.12));
    float past = GreatShadow(i.at);
    float3 under = lerp(deepBlue, sand * exp(-down * float3(0.75, 0.16, 0.12)), exp(-down * 0.16)) * (_BenchSunLight.rgb * past * _BenchSunWay.y + _BenchSkyMean.rgb);
    float foam = 0.5 * smoothstep(0.32, 0.02, i.deep + (SeaNoise(q * 1.1) - 0.5) * 0.3) * smoothstep(0.35, 0.6, SeaNoise(q * 3.0 + 9.0) * 0.6 + SeaNoise(q * 0.6) * 0.4);
    float3 c = lerp(under, SkyToward(normalize(up)), min(mirrored, 0.75));
    c += _BenchSunLight.rgb * past * pow(saturate(dot(normalize(up), _BenchSunWay.xyz)), 400.0) * 2.0;
    c = lerp(c, (_BenchSunLight.rgb * past * _BenchSunWay.y + _BenchSkyMean.rgb) * 0.7, foam * 0.8);
    return float4(Aired(c, i.at), 1.0);
}

struct Thing
{
    float4 positionCS : SV_POSITION;
    float3 at : TEXCOORD0;
    float3 normal : TEXCOORD1;
    float4 colour : TEXCOORD2;
};

Thing ThingVert(float3 p : POSITION, float3 n : NORMAL, float4 c : COLOR)
{
    Thing o;
    o.at = TransformObjectToWorld(p);
    o.normal = n;
    o.colour = c;
    o.positionCS = TransformWorldToHClip(WorldBent(o.at));
    return o;
}

float4 ThingFrag(Thing i, bool front : SV_IsFrontFace) : SV_Target
{
    float3 n = normalize(i.normal) * (front || i.colour.a > 0.5 ? 1.0 : -1.0);
    Light light = GetMainLight(TransformWorldToShadowCoord(i.at));
    float3 lit = light.color * (saturate(dot(n, light.direction)) * light.shadowAttenuation * GreatShadow(i.at)) + SampleSH(n);
    return float4(Aired(i.colour.rgb * lit, i.at), 1.0);
}
