// A fish (Fish.cs, FishShape.cs): many drawn at once, each swimming with its own beat. A wave runs
// down the body from the nose to the tail, bigger toward the tail, faster the faster it swims. Dark
// on the back, pale on the belly, as fish are; lit by the sun and the sky, and lost in the water (the
// haze, which under the surface is the water's colour) with distance.
Shader "Boat/Fish"
{
    Properties
    {
        _Back ("Back", Color) = (0.16, 0.3, 0.36, 1)
        _Belly ("Belly", Color) = (0.82, 0.88, 0.9, 1)
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "../../Air/Shaders/Air.hlsl"

            CBUFFER_START(UnityPerMaterial)
            half4 _Back, _Belly;
            CBUFFER_END

            UNITY_INSTANCING_BUFFER_START(Props)
            UNITY_DEFINE_INSTANCED_PROP(float4, _FishSwim)
            UNITY_INSTANCING_BUFFER_END(Props)

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                half4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float airDist : TEXCOORD1;
                half height : TEXCOORD2;
            };

            static const float FishBendPerTurn = 0.25, FishBendMost = 0.6;

            Varyings Vert(Attributes input)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(input);
                float4 swim = UNITY_ACCESS_INSTANCED_PROP(Props, _FishSwim);
                float3 p = input.positionOS.xyz;
                float back = input.color.r;
                p.x += sin(swim.x - back * 4.5) * swim.y * (0.02 + 0.16 * back * back);
                float bendAt = back - 0.3;
                p.x += clamp(swim.z * FishBendPerTurn, -FishBendMost, FishBendMost) * bendAt * bendAt;
                o.height = input.positionOS.y;
                float3 world = TransformObjectToWorld(p);
                o.positionCS = TransformWorldToHClip(world);
                o.normalWS = TransformObjectToWorldNormal(input.normalOS);
                o.airDist = length(world - _WorldSpaceCameraPos);
                return o;
            }

            half4 Frag(Varyings input, bool front : SV_IsFrontFace) : SV_Target
            {
                float3 n = normalize(input.normalWS) * (front ? 1.0 : -1.0);
                half3 color = lerp(_Belly.rgb, _Back.rgb, smoothstep(-0.02, 0.05, input.height));
                Light light = GetMainLight();
                half3 lit = light.color * (saturate(dot(n, light.direction)) * 0.7 + 0.15) + SampleSH(n);
                return half4(AiredBy(color * lit, input.airDist), 1.0);
            }
            ENDHLSL
        }
    }
}
