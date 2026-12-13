// The ice wall in the north (W03, IceWallDrawn): its face blue-white ice, bluer and darker low where the sea washes it and in its clefts, banded by old layers, streaked down by meltwater, its top and ledges snow; lit by the sun and the sky, shaded by the clouds, sunk by the curve of the world, left out behind the sea and thinned by the air (Air.hlsl), so from far off it stands as a pale line on the horizon.
Shader "Boat/IceWall"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "../../Air/Shaders/CloudShadow.hlsl"
        #include "../../Air/Shaders/Air.hlsl"

        #define ICE_SEA_LEVEL 0.0

        void ClipBehindTheSea(float3 trueWS)
        {
            float2 flat = trueWS.xz - _WorldSpaceCameraPos.xz;
            float away = length(flat);
            float eye = EyeOver(ICE_SEA_LEVEL);
            float bentY = trueWS.y - WorldDrop(away);
            float below = (_WorldSpaceCameraPos.y - bentY) / max(away, 1.0);
            float met = SeaMetBy(below, eye);
            clip(met > 0.0 && met < away ? -1.0 : 1.0);
        }

        float IceHash(float i)
        {
            return frac(sin(fmod(i, 997.0) * 12.9898 + floor(i / 997.0) * 78.233) * 43758.5453);
        }

        float IceNoise(float x)
        {
            float i = floor(x), f = frac(x);
            return lerp(IceHash(i), IceHash(i + 1.0), f * f * (3.0 - 2.0 * f));
        }

        float IceNoise2(float2 at)
        {
            float2 i = floor(at), f = frac(at);
            f = f * f * (3.0 - 2.0 * f);
            float a = IceHash(i.x + i.y * 57.0), b = IceHash(i.x + 1.0 + i.y * 57.0);
            float c = IceHash(i.x + (i.y + 1.0) * 57.0), d = IceHash(i.x + 1.0 + (i.y + 1.0) * 57.0);
            return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
        }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Cull Back

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float3 trueWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                float3 w = TransformObjectToWorld(input.positionOS.xyz);
                o.trueWS = w;
                o.positionCS = TransformWorldToHClip(EarthBent(w));
                o.normalWS = TransformObjectToWorldNormal(input.normalOS);
                o.uv = input.uv;
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                ClipBehindTheSea(input.trueWS);
                float3 p = input.trueWS;
                float3 n = normalize(input.normalWS);
                float x = input.uv.x, y = p.y - ICE_SEA_LEVEL;
                float2 face = float2(x, y);
                float blocks = IceNoise2(face / float2(34.0, 22.0)) * 0.6 + IceNoise2(face / float2(11.0, 7.0)) * 0.4;
                float cleft = smoothstep(0.72, 0.9, IceNoise(x / 41.0 + IceNoise(y / 30.0) * 0.4)) * (0.6 + 0.4 * IceNoise2(face / 6.0));
                float strata = smoothstep(0.55, 0.9, IceNoise(y / 5.5 + IceNoise(x / 90.0) * 3.0));
                float streak = smoothstep(0.8, 1.0, IceNoise(x / 3.1 + 7.0)) * saturate(1.0 - y / 60.0) * IceNoise2(face / float2(4.0, 30.0));
                float low = saturate(1.0 - y / 20.0);
                half3 ice = lerp(half3(0.58, 0.75, 0.84), half3(0.88, 0.93, 0.96), saturate(y / 140.0 + (blocks - 0.5) * 0.5));
                ice = lerp(ice, half3(0.2, 0.42, 0.58), saturate(cleft * 0.8 + low * 0.4));
                ice = lerp(ice, half3(0.66, 0.7, 0.72), strata * 0.35);
                ice = lerp(ice, half3(0.45, 0.58, 0.64), streak * 0.5);
                float washed = saturate(1.0 - abs(y - 0.8) / 1.5);
                ice = lerp(ice, half3(0.16, 0.32, 0.38), washed * 0.6);
                float snow = smoothstep(0.45, 0.8, n.y);
                ice = lerp(ice, half3(0.93, 0.95, 0.97), snow);
                Light light = GetMainLight();
                float sunHere = CloudShadow(p.xz);
                float wrap = saturate((dot(n, light.direction) + 0.3) / 1.3);
                half3 lit = light.color * (wrap * sunHere) + SampleSH(n) * 1.1 + 0.015;
                half3 through = half3(0.1, 0.25, 0.32) * (1.0 - snow) * saturate(dot(-n, light.direction) + 0.4) * light.color * sunHere;
                return half4(AiredToward(DulledFar(ice * lit + through, p, 0.0), p), 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            struct DepthVaryings
            {
                float4 positionCS : SV_POSITION;
                float3 trueWS : TEXCOORD0;
            };

            DepthVaryings Vert(float4 positionOS : POSITION)
            {
                DepthVaryings o;
                o.trueWS = TransformObjectToWorld(positionOS.xyz);
                o.positionCS = TransformWorldToHClip(EarthBent(o.trueWS));
                return o;
            }

            half4 Frag(DepthVaryings input) : SV_Target
            {
                ClipBehindTheSea(input.trueWS);
                return 0;
            }
            ENDHLSL
        }
    }
}
