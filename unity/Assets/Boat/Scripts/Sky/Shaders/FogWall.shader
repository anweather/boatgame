// The grey wall of a fog coming over the water (Sky's FogWall, B66): a band standing on the sea where the fog lies, in the fog's own grey, thick at the water and thinning over its upper two thirds into ragged tops (only where it stands well off the eye and over it, FogWallLook, F36: close round the eye or under it the wall thins by height alone), its ends fading over a way or two and wherever it turns toward the eye (SkyFog.SideFaded, B352), hazed with distance less than a shape is (_FogWallHazed of its fog factor), as a bank of fog stands out of the haze before it.
Shader "Boat/Fog Wall"
{
    SubShader
    {
        Tags { "Queue" = "Transparent-50" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "../../Air/Shaders/Air.hlsl"

            float _FogWallHazed, _FogWallBright;
            static const float FootSoftTo = 0.55;
            static const half3 FogWallTint = half3(0.98, 1.0, 1.02);

            struct Attributes { float4 positionOS : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float4 color : COLOR; float3 uvFog : TEXCOORD0; float3 toward : TEXCOORD1; };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float3 world = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = BentClip(world);
                o.color = v.color;
                o.uvFog = float3(v.uv, length(world - _WorldSpaceCameraPos));
                o.toward = world - _WorldSpaceCameraPos;
                return o;
            }

            float Ragged(float x)
            {
                return 0.5 + 0.25 * sin(x * 6.2832 * 11.0);
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float y = i.uvFog.y, top = 0.75 + 0.25 * lerp(0.5, Ragged(i.uvFog.x), i.color.r);
                float a = smoothstep(0.0, 1.0, saturate(i.color.a * 1.25)) * (1.0 - smoothstep(top * 0.35, top, y)) * lerp(1.0, smoothstep(0.0, FootSoftTo, y), i.color.g);
                half3 haze = FarHaze(i.toward);
                half3 wall = dot(haze, half3(0.2126, 0.7152, 0.0722)) * FogWallTint * _FogWallBright;
                return half4(lerp(haze, wall, AirSeen(i.uvFog.z * _FogWallHazed)), a);
            }
            ENDHLSL
        }
    }
}
