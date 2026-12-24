// The water that is the floor of a bell of air in the city under the sea (brief 361): from the air a dark, moving pane with threads of light and the lamp in it, from below a round of
// silver. It stands at the bell's own height, on a disc whose corners say how far they lie from its middle; _DeepLampHere is the bell's lamp and _DeepSkyHere how much of the sky's light
// comes up through the water there.
Shader "Boat/Deep Bell Water"
{
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.5
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "../../../Air/Shaders/Air.hlsl"
            #include "DeepLit.hlsl"

            float4 _DeepLampHere;
            float _DeepSkyHere;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 round : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 at : TEXCOORD0;
                float2 round : TEXCOORD1;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                o.at = TransformObjectToWorld(input.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(WorldBent(o.at));
                o.round = input.round;
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float3 v = normalize(input.at - _WorldSpaceCameraPos), lamp = _DeepLampHere.rgb;
                float2 leans = SAMPLE_TEXTURE2D_LOD(_SeaSmall0, sampler_SeaSmall0, input.at.xz / 9.0 + _EffectTime * EffectTurns(0.02), 1.0).xy * 0.1;
                float3 n = normalize(float3(-leans.x, 1.0, -leans.y));
                float3 day = SampleSH(half3(0.0, 1.0, 0.0)) * DeepLeft(_SeaLevel - input.at.y) * max(_DeepSkyHere, 0.45);
                float threads = pow(saturate(UnderNets(input.at.xz * 1.5 + leans, _EffectTime) * 0.32), 2.2), rim = length(input.round);
                [branch] if (_WorldSpaceCameraPos.y > input.at.y)
                {
                    float3 r = reflect(v, n);
                    float glance = 0.03 + 0.97 * pow(saturate(1.0 + dot(v, n)), 5.0);
                    float3 c = lamp * (0.02 + 0.05 * saturate(r.y) + 2.0 * pow(saturate(r.y), 60.0)) + day * float3(0.55, 1.0, 0.8) * (0.42 + 1.1 * threads);
                    return half4(c * _DeepGain.rgb, saturate(glance + 0.55 + 0.5 * threads));
                }
                float facing = saturate(dot(v, n)), open = smoothstep(0.63, 0.71, facing), thread = smoothstep(0.955, 0.985, rim);
                float3 silver = day * (0.5 + 1.3 * threads + 0.75 * pow(1.0 - facing, 1.6)) * float3(0.86, 1.0, 1.02) + lamp * 0.06;
                float3 seen = lerp(silver, day * 1.7 + lamp * 0.1, thread);
                return half4(DeepSeen(seen, input.at), lerp(0.95, 0.25, open * (1.0 - thread)));
            }
            ENDHLSL
        }
    }
}
