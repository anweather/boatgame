// A sea bird (Birds.cs, BirdShape.cs): many drawn at once, each with its own wing beat. The mesh's
// colour says how far out along the wing a point is (r), and the wings are bent up and down by it:
// a beat that runs out along the wing, shallow when the bird glides, and folded in to the body when it
// sits. Pale or dark above and below by its kind, lit by the sun and the sky.
Shader "Boat/Bird"
{
    Properties
    {
        _Top ("Above", Color) = (0.9, 0.9, 0.9, 1)
        _Under ("Below", Color) = (1, 1, 1, 1)
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "ForwardLit"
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
            half4 _Top, _Under;
            CBUFFER_END

            // Each bird's wings: x where the beat is (radians), y how deep it is (1 flapping, a little when
            // gliding), z how far the wings are folded (1 sitting).
            UNITY_INSTANCING_BUFFER_START(Props)
            UNITY_DEFINE_INSTANCED_PROP(float4, _BirdWings)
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
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(input);
                float4 wings = UNITY_ACCESS_INSTANCED_PROP(Props, _BirdWings);
                float3 p = input.positionOS.xyz;
                float out_ = input.color.r;
                // The beat lifts and drops the wing, the tip a little behind the root; folded, the wing lies
                // along the body.
                float lift = sin(wings.x - out_ * 0.9) * 0.62 * wings.y + 0.1 * (1.0 - wings.y);
                float along = abs(p.x);
                p.y += along * lift * (1.0 - wings.z);
                p.x *= lerp(1.0, 0.16, wings.z * saturate(out_ * 3.0)) * (1.0 - 0.12 * abs(lift) * out_);
                p.z -= along * 0.5 * wings.z;
                float3 world = TransformObjectToWorld(p);
                o.positionCS = TransformWorldToHClip(world);
                o.normalWS = TransformObjectToWorldNormal(input.normalOS);
                o.airDist = length(world - _WorldSpaceCameraPos);
                return o;
            }

            half4 Frag(Varyings input, bool front : SV_IsFrontFace) : SV_Target
            {
                float3 n = normalize(input.normalWS) * (front ? 1.0 : -1.0);
                half3 color = n.y > 0.0 ? _Top.rgb : _Under.rgb;
                Light light = GetMainLight();
                half3 lit = light.color * (saturate(dot(n, light.direction)) * 0.8 + 0.1) + SampleSH(n);
                return half4(AiredBy(color * lit, input.airDist), 1.0);
            }
            ENDHLSL
        }
    }
}
