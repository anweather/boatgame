// The gulls that keep company at sea (-sea-on-the-way; Rocks/GullShape.cs says what a corner's colour means), many in one draw: the wings beat from the shoulder with the
// tips a little behind, hang bent while the bird glides, and lie along its back when it stands, its legs down (_BirdWings: the beat, how deep, how far it stands). White,
// with a grey back, black wing tips and a yellow bill; the sun comes through a wing held against it.
Shader "Boat/Sea Gull"
{
    Properties
    {
        _Back ("Its back, as light", Vector) = (0.34, 0.38, 0.43, 1)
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
            #pragma multi_compile_fragment _ LOW_HAZE
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "../../Air/Shaders/Air.hlsl"

            CBUFFER_START(UnityPerMaterial)
            float4 _Back;
            CBUFFER_END

            UNITY_INSTANCING_BUFFER_START(Props)
            UNITY_DEFINE_INSTANCED_PROP(float4, _BirdWings)
            UNITY_INSTANCING_BUFFER_END(Props)

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 look : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                half4 look : TEXCOORD2;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(input);
                float4 wings = UNITY_ACCESS_INSTANCED_PROP(Props, _BirdWings);
                float3 p = input.positionOS.xyz, n = input.normalOS;
                float out_ = input.look.r, leg = 1.0 - input.look.a, stands = saturate(wings.z), side = p.x < 0.0 ? -1.0 : 1.0, along = abs(p.x);
                float lift = sin(wings.x - out_ * 0.9) * 0.62 * wings.y + 0.16 * (1.0 - wings.y), droops = 0.22 * out_ * out_ * (1.0 - 0.7 * wings.y);
                float3 flies = float3(p.x * (1.0 - 0.12 * abs(lift) * out_), p.y + along * lift - along * droops, p.z);
                float3 lies = float3(side * (0.05 - 0.032 * out_), 0.046 - 0.02 * out_ + 0.35 * (p.y - 0.02), 0.07 - 0.62 * along + 0.42 * (p.z - 0.06));
                p = out_ > 0.0 ? lerp(flies, lies, stands) : p;
                n = out_ > 0.0 ? normalize(lerp(float3(-side * lift, 1.0, n.z), float3(side * 0.8, 0.6, 0.0), stands)) : n;
                p = lerp(p, float3(p.x, -0.03, -0.02), leg * (1.0 - stands));
                float3 world = TransformObjectToWorld(p);
                o.positionCS = BentClip(world);
                o.normalWS = TransformObjectToWorldNormal(n);
                o.positionWS = world;
                o.look = input.look;
                return o;
            }

            half4 Frag(Varyings input, bool front : SV_IsFrontFace) : SV_Target
            {
                float3 n = normalize(input.normalWS), view = normalize(_WorldSpaceCameraPos - input.positionWS);
                float wing = saturate(input.look.r * 20.0), over = dot(n, view);
                n = wing > 0.5 && over < 0.0 ? -n : n;
                half grey = wing * step(0.0, over);
                half3 colour = lerp(half3(0.84, 0.85, 0.86), _Back.rgb, grey);
                colour = lerp(colour, half3(0.03, 0.03, 0.035), smoothstep(0.35, 0.65, input.look.g));
                colour = lerp(colour, half3(0.62, 0.36, 0.05), saturate(input.look.b * 2.0 - 1.0));
                Light light = GetMainLight();
                float facing = dot(n, light.direction);
                half3 lit = light.color * (saturate(facing) + 0.3 * wing * saturate(-facing)) + SampleSH(n);
                return half4(AiredByAt(colour * lit, input.positionWS), 1.0);
            }
            ENDHLSL
        }
    }
}
