// The kit bench's ground: a place's painting (its looks and palette, Scene.Painting) with the wet foot of its shore told a pixel at a time by its height over the water, never a mesh square at a time, and with -trodden-ground the game's own TroddenGround.hlsl over it from the place's own map. It lights as the kit does (LitInput.hlsl); the game's Land.shader lights by its own sums, with its own turf, sand and paths under the trodden earth.
#include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
#include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"
#include "../../unity/Assets/Boat/Scripts/Paths/Shaders/TroddenGround.hlsl"
#include "../../unity/Assets/Boat/Scripts/Look/Shaders/Underfoot.hlsl"

float4 _BenchGround;
float4 _TroddenRect;
float4 _TroddenWet;
half4 _TroddenEarth;
half4 _TroddenSand;
half4 _TroddenStone;

float4 GroundFace(Varyings input) : SV_Target
{
    SurfaceData s;
    InitializeStandardLitSurfaceData(input.uv, s);
    InputData i;
    InitializeInputData(input, s.normalTS, i);
    float2 q = input.positionWS.xz;
    float pixel = max(length(ddx(q)), length(ddy(q))) * 0.7, ownWet = _BenchCounts.w;
    float above = input.positionWS.y - _BenchGround.y - 0.32 - 0.2 * (BenchNoise(q / 2.5) - 0.5) - 0.12 * (BenchNoise(q / 0.4) - 0.5);
    float gleams = _BenchGround.z * (1.0 - smoothstep(-0.1, 0.1, above));
    s.smoothness = lerp(s.smoothness, 0.62, gleams);
    float pool = 0.0;
    if (_BenchGround.w > 0.0)
    {
        BenchOwnWet = 1.0;
        s.albedo *= lerp(1.0, 0.62, _TroddenWet.x * (1.0 - _BenchGround.x));
        float grass = smoothstep(0.02, 0.2, (s.albedo.g - max(s.albedo.r, s.albedo.b)) / max(s.albedo.g, 0.01));
        s.smoothness = max(s.smoothness, FloorTown(q, grass, i.normalWS.y, distance(input.positionWS, _WorldSpaceCameraPos), pixel, s.albedo, i.normalWS));
    }
    if (_BenchGround.x > 0.0)
    {
        BenchOwnWet = 1.0;
        float3 a = TroddenNoise(q * 0.5 + 7.0), b = TroddenNoise(q * 3.3 + 2.0), c = TroddenNoise(q * 19.0), d = TroddenNoise(q * 63.0);
        half3 under = s.albedo * (0.7 + 0.12 * a.x + 0.12 * b.x + 0.16 * c.x * TroddenSeen(0.05, pixel) + 0.24 * d.x * TroddenSeen(0.016, pixel)) * lerp(1.0, 0.62, _TroddenWet.x);
        half4 map = TroddenMapAt(q, _TroddenRect);
        TroddenHere here = TroddenAt(q, map, under, _TroddenEarth.rgb, _TroddenSand.rgb, _TroddenStone.rgb, _TroddenWet.xyz, pixel, i.normalWS.y);
        s.albedo = here.color;
        s.smoothness = max(here.gloss, gleams * 0.5);
        i.normalWS = normalize(i.normalWS + float3(here.slope.x, 0.0, here.slope.y));
        i.normalWS = normalize(lerp(i.normalWS, float3(0.0, 1.0, 0.0), here.pool));
        pool = here.pool;
    }
    InitializeBakedGIData(input, i);
    float4 lit = UniversalFragmentPBR(i, s);
    if (pool > 0.0)
    {
        float facing = saturate(dot(i.normalWS, i.viewDirectionWS)), mirror = 0.02 + 0.98 * pow(1.0 - facing, 5.0);
        lit.rgb = lerp(lit.rgb, BenchAir(reflect(-i.viewDirectionWS, i.normalWS)), mirror * pool);
    }
    return lit;
}
