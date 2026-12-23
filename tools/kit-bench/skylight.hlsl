// The kit bench's own soft light of the sky, for a place of white walls and deep shade (no game code): every pixel's place and facing drawn first (BenchPlaced), then the sky cut into some tens of small far lights, each with its own shadow map of the whole scene, added up one after another (SkyAdded): so a court, a doorway, a lane and a room are as bright as the sky they see. The last channel is how much of the sky is seen at all.
#include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
#include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"

TEXTURE2D(_BenchPlaces);
TEXTURE2D(_BenchFaced);
TEXTURE2D(_BenchSkySum);
TEXTURE2D(_BenchSkyMap);
float4 _BenchWay;
float4 _BenchWayLight;
float4x4 _BenchWayMap;

struct Whole
{
    float4 positionCS : SV_POSITION;
};

struct Placed
{
    float4 place : SV_Target0;
    float4 facing : SV_Target1;
};

Placed BenchPlaced(Varyings input)
{
    Placed o;
    o.place = float4(input.positionWS, 1.0);
    o.facing = float4(normalize(input.normalWS), _BenchSkyLit.x);
    return o;
}

float4 SkyAdded(Whole input) : SV_Target
{
    float2 uv = input.positionCS.xy / _ScreenParams.xy;
    float4 sum = SAMPLE_TEXTURE2D_LOD(_BenchSkySum, sampler_PointClamp, uv, 0);
    float4 place = SAMPLE_TEXTURE2D_LOD(_BenchPlaces, sampler_PointClamp, uv, 0);
    if (place.w <= 0.0) return sum;
    float3 facing = SAMPLE_TEXTURE2D_LOD(_BenchFaced, sampler_PointClamp, uv, 0).xyz;
    float toward = dot(facing, _BenchWay.xyz);
    float2 turn = frac(52.9829189 * frac(dot(floor(input.positionCS.xy) + _BenchWay.w * 7.0, float2(0.06711056, 0.00583715)))) * float2(6.2831853, 1.0);
    float3 at = place.xyz + facing * _BenchWayLight.w + _BenchWay.xyz * 0.03;
    float3 map = mul(_BenchWayMap, float4(at, 1.0)).xyz;
    map.xy += float2(cos(turn.x), sin(turn.x)) * (1.4 / 2048.0);
    float seen = any(map <= 0.0) || any(map >= 1.0) ? 1.0 : SAMPLE_TEXTURE2D_SHADOW(_BenchSkyMap, sampler_LinearClampCompare, map);
    return sum + float4(_BenchWayLight.rgb * (max(toward, 0.0) * seen), seen * _BenchSkyLit.y);
}
