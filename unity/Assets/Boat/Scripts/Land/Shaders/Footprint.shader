// Footprints in the sand (Footprints.cs, B94): each print a quad laid on the ground, its foot drawn from numbers (heel, ball and toes; u across the foot, mirrored for the left, v from heel to toe), multiplied into the ground already drawn: the hollow darker, its rim of pushed-up sand a little lighter, fading with the print's age and as the sea takes it (the vertex colour's a, its sand, faded here by the print's made and taken times in its second uv against _PrintNow, as FootprintBook.Shown, T86; smoothed over by blown sand, the vertex colour's r how much had blown when it was laid, against _PrintBlown, #1731) and into the fog.
Shader "Boat/Footprint"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "AlphaTest+30" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }

        Pass
        {
            Name "Prints"
            Tags { "LightMode" = "UniversalForward" }
            Blend DstColor Zero
            ZWrite Off
            Cull Off
            Offset -1, -1

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "../../Air/Shaders/Air.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float2 times : TEXCOORD1;
                float4 color : COLOR;
            };

            float4 _BeachLook;
            float _PrintNow, _PrintLife, _PrintFades, _PrintWashes, _PrintBlown, _PrintSmoothedIn;

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
                float airDist : TEXCOORD1;
                float3 positionWS : TEXCOORD2;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                float3 p = TransformObjectToWorld(input.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(WorldBent(p));
                o.uv = input.uv;
                o.positionWS = p;
                o.color = input.color;
                float aged = saturate((_PrintNow - input.times.x - _PrintLife) / _PrintFades);
                float washed = input.times.y < 0.0 ? 0.0 : saturate((_PrintNow - input.times.y) / _PrintWashes);
                float smoothed = saturate((_PrintBlown - input.color.r) / max(_PrintSmoothedIn, 1.0));
                o.color.a = input.color.a * (1.0 - aged) * (1.0 - washed) * (1.0 - smoothed);
                o.airDist = length(p - _WorldSpaceCameraPos);
                return o;
            }

            float Blob(float2 p, float2 centre, float2 size)
            {
                return length((p - centre) / size) - 1.0;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 p = float2(input.uv.x - 0.5, input.uv.y);
                float heel = Blob(p, float2(0.02, 0.17), float2(0.3, 0.16));
                float arch = Blob(p, float2(0.1, 0.42), float2(0.24, 0.2));
                float ball = Blob(p, float2(0.02, 0.68), float2(0.42, 0.17));
                float big = Blob(p, float2(-0.26, 0.9), float2(0.13, 0.075));
                float toes = min(Blob(p, float2(-0.03, 0.89), float2(0.09, 0.06)), min(Blob(p, float2(0.15, 0.86), float2(0.08, 0.055)), Blob(p, float2(0.3, 0.81), float2(0.07, 0.05))));
                float sole = min(min(heel, arch), ball);
                float foot = min(sole, min(big, toes));
                float hollow = smoothstep(0.15, -0.25, foot);
                float rim = smoothstep(0.1, 0.25, foot) * smoothstep(0.75, 0.3, foot);
                float deep = smoothstep(0.0, -0.6, sole) * 0.5 + 0.5;
                half shade = 1.0 - hollow * 0.36 * deep + rim * 0.07;
                float2 slope = float2(ddx(foot), ddy(foot));
                float3 alongX = ddx(input.positionWS), alongY = ddy(input.positionWS);
                [branch] if (_BeachLook.x > 0.0)
                {
                    float3 toward = slope.x * alongX / max(dot(alongX, alongX), 1e-8) + slope.y * alongY / max(dot(alongY, alongY), 1e-8);
                    float3 sun = _MainLightPosition.xyz;
                    float wall = smoothstep(0.3, 0.0, abs(foot + 0.05)), facing = dot(normalize(toward + 1e-5), sun) / max(sun.y, 0.25);
                    float lit = 1.0 - hollow * 0.3 * deep + rim * 0.1 - wall * clamp(facing, -0.8, 1.4) * 0.34;
                    shade = lerp(shade, lit, saturate(_BeachLook.x));
                }
                shade = lerp(1.0, shade, input.color.a);
                shade = lerp(1.0, shade, AirSeen(input.airDist));
                return half4(shade, shade, shade, 1.0);
            }
            ENDHLSL
        }
    }
}
