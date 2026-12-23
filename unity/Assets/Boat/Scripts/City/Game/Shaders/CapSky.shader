// The test ground's sky as the kit bench draws it behind the town in the caps: a colour overhead, another at the skyline, and the
// sun's glow round where it stands, each handed by whoever holds the light (tools/measure/city/cap-walk.mjs); the game's own sky is
// not taken here, as it needs its weather and Play mode.
Shader "Boat/Cap sky"
{
    Properties
    {
        _High ("Overhead", Color) = (0.32, 0.42, 0.62, 1)
        _Low ("At the skyline", Color) = (0.95, 0.72, 0.55, 1)
        _Round ("Round the sun", Color) = (0.9, 0.5, 0.25, 1)
        _Sun ("Where the sun is", Vector) = (0, 0.3, 1, 0)
        _Disc ("Its disc", Color) = (0, 0, 0, 0)
    }
    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" "RenderPipeline" = "UniversalPipeline" }
        Cull Off
        ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "../../../Air/Shaders/Air.hlsl"

            CBUFFER_START(UnityPerMaterial)
            half4 _High;
            half4 _Low;
            half4 _Round;
            float4 _Sun;
            half4 _Disc;
            CBUFFER_END

            struct Seen { float4 positionCS : SV_POSITION; float3 way : TEXCOORD0; };

            Seen Vert(float4 positionOS : POSITION)
            {
                Seen o;
                o.positionCS = BentClip(TransformObjectToWorld(positionOS.xyz));
                o.way = positionOS.xyz;
                return o;
            }

            half4 Frag(Seen i) : SV_Target
            {
                float3 way = normalize(i.way);
                float up = saturate(way.y), sun = saturate(dot(way, normalize(_Sun.xyz)));
                half3 sky = lerp(_Low.rgb, _High.rgb, pow(up, 0.55));
                sky += _Round.rgb * (0.55 * pow(sun, 6.0) * (1.0 - 0.6 * up) + 0.6 * pow(sun, 60.0));
                sky += _Disc.rgb * smoothstep(0.99975, 0.99988, sun);
                return half4(sky, 1.0);
            }
            ENDHLSL
        }
    }
}
