// The ice wall's mist (W03, IceWallDrawn, IceMist.Mist): curtains standing on the water before the face, as thick and tall as the mist lies along it (IceMist.Thick, the vertex colour's red), each layer fainter the further it stands out (its second texture coordinate) and the further the mist reaches the thicker it lies, taller seen from far off, ragged at their tops, white in the sky's light, greyer at their foot and brighter toward their sunlit tops, faded where the eye stands in them, sunk by the curve of the world and thinned by the air (Air.hlsl) as if a third as far, so the mist is seen from far off as a white bank at the wall's foot.
Shader "Boat/IceMist"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-10" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ LOW_HAZE
            #define AIR_LOOKS
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "../../Air/Shaders/CloudShadow.hlsl"
            #include "../../Air/Shaders/Air.hlsl"
            #include "IceWall.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 trueWS : TEXCOORD0;
                float2 uv : TEXCOORD1;
                float2 mist : TEXCOORD2;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                float3 w = TransformObjectToWorld(input.positionOS.xyz);
                o.trueWS = w;
                o.positionCS = TransformWorldToHClip(EarthBent(w));
                o.uv = input.uv;
                o.mist = input.color.rg;
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                ClipBehindTheSea(input.trueWS);
                float3 p = input.trueWS;
                float thick = input.mist.x;
                float standsOut = input.uv.y;
                float x = input.uv.x + standsOut * 1.733, y = p.y - ICE_SEA_LEVEL;
                float away = length(p - _WorldSpaceCameraPos);
                float tall = (50.0 + 260.0 * thick) * lerp(1.0, 1.8, saturate((away - 2000.0) / 8000.0));
                float ragged = IceNoise2(float2(x / 240.0, y / 60.0)) * 0.6 + IceNoise2(float2(x / 70.0, y / 25.0)) * 0.4;
                float high = saturate(y / tall + (ragged - 0.5) * 0.6);
                float body = 1.0 - smoothstep(0.2, 1.0, high);
                float nearFade = saturate((away - 60.0) / 300.0);
                float reach = exp(-standsOut / (300.0 + 3500.0 * thick));
                float alpha = pow(saturate(thick), 1.1) * 0.85 * reach * body * nearFade * lerp(0.7, 1.0, ragged);
                Light light = GetMainLight();
                float sunHere = CloudShadow(p.xz);
                half3 c = SampleSH(float3(0.0, 1.0, 0.0)) * 1.1 + light.color * (0.35 + 0.3 * saturate(light.direction.y)) * sunHere;
                c = lerp(c, dot(c, half3(0.33, 0.34, 0.33)).xxx, 0.6);
                c *= lerp(0.8, 1.12, smoothstep(0.0, 0.8, high)) * lerp(0.92, 1.05, ragged);
                float3 seenAt = _WorldSpaceCameraPos + (p - _WorldSpaceCameraPos) * 0.35;
                return half4(AiredToward(DulledFar(c, seenAt, 0.0), seenAt), saturate(alpha));
            }
            ENDHLSL
        }
    }
}
