// The water in the basins of an island of pools (brief 419, PoolWaterStep): milky and turquoise by its depth (PoolWater.hlsl), so that nothing is
// seen through it and it is drawn as solid things are; mirroring the sky, lit by the sun with shadows, hazed with distance.
Shader "Boat/Pool Water"
{
    SubShader
    {
        Tags { "Queue" = "Geometry+1" "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        Cull Off

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 4.5
            #pragma multi_compile_fragment _ AIR_LOOKS
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "../../Air/Shaders/CloudShadow.hlsl"
            #include "../../Air/Shaders/Air.hlsl"
            #include "BrokenRock.hlsl"
            #include "PoolRock.hlsl"
            #include "PoolWater.hlsl"

            struct Attributes { float4 positionOS : POSITION; float4 water : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 world : TEXCOORD0; float4 water : TEXCOORD1; float2 local : TEXCOORD2; };

            float _FallsClock;

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.world = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(WorldBent(o.world));
                o.water = v.water;
                o.local = v.positionOS.xz;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 off = _WorldSpaceCameraPos - i.world;
                float far = length(off), footprint = max(length(ddx(i.local)), length(ddy(i.local)));
                float3 v = off / max(far, 1e-3), n = PoolFace(i.local, _FallsClock, footprint);
                Light light = GetMainLight(TransformWorldToShadowCoord(i.world));
                float seen = light.shadowAttenuation * CloudShadow(i.world.xz), glancing = 0.02 + 0.98 * pow(1.0 - saturate(dot(n, v)), 5.0);
                float3 above = SampleSH(float3(0, 1, 0));
                [branch] if (i.water.w > -0.5)
                {
                    float2 veil = PoolVeil(i.water.z, max(i.water.w, 0.0), _FallsClock, max(fwidth(i.water.z), fwidth(i.water.w)));
                    clip(veil.x - VeilFrom);
                    float3 run = lerp(VeilDeep, VeilTint, veil.y) * (above * 0.9 + light.color * (0.6 * lerp(0.2, 1.0, seen)));
                    return half4(AiredBy(run, far), 1.0);
                }
                float3 body = PoolAt(i.local, i.water.x, i.water.y, _FallsClock, footprint) * (above * 0.95 + light.color * (0.95 * saturate(light.direction.y) * lerp(0.25, 1.0, seen)));
                float3 mirrored = GlossyEnvironmentReflection(reflect(-v, n), i.world, 0.05, 1.0);
                float3 c = lerp(body, mirrored, glancing) + light.color * (pow(saturate(dot(reflect(-v, n), light.direction)), 400.0) * seen * 4.0);
                return half4(AiredBy(c, far), 1.0);
            }
            ENDHLSL
        }
    }
}
