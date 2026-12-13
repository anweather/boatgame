// The ice wall in the north (W03, IceWallDrawn): its face weathered white ice grained in blocks and roughened as if lit from above, fresh breaks glassy blue-white, old ice deep blue in its crevasses and its sea-cut notch, thin dirty layers folded across the old blocks and dirty basal ice by the water, darker fracture columns and meltwater streaks, bluer in shade; its tops and ledges snow; the brash at its foot white over blue; its shade bluer than its sunlit faces; lit by the sun and the sky, shaded by the clouds, sunk by the curve of the world, left out behind the sea and thinned by the air (Air.hlsl), so from far off it stands as a pale line on the horizon.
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

        #include "IceWall.hlsl"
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
                float2 look : TEXCOORD1;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float3 trueWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
                float2 look : TEXCOORD3;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                float3 w = TransformObjectToWorld(input.positionOS.xyz);
                o.trueWS = w;
                o.positionCS = TransformWorldToHClip(EarthBent(w));
                o.normalWS = TransformObjectToWorldNormal(input.normalOS);
                o.uv = input.uv;
                o.look = input.look;
                return o;
            }

            half3 FaceColour(float x, float y, float deep, float fresh, float3 n)
            {
                float2 face = float2(x, y);
                float grain = IceNoise2(face / float2(1.7, 1.3)) * 0.4 + IceNoise2(face / float2(5.0, 4.0)) * 0.3 + IceNoise2(face / float2(17.0, 13.0)) * 0.3;
                half3 white = half3(0.9, 0.92, 0.93);
                half3 oldBlue = half3(0.2, 0.45, 0.64);
                half3 glass = half3(0.68, 0.84, 0.92);
                half3 ice = white * lerp(0.86, 1.04, grain);
                float isFresh = smoothstep(0.72, 0.82, fresh);
                ice = lerp(ice, glass, isFresh * (0.35 + 0.3 * grain));
                float weathered = smoothstep(0.4, 0.1, fresh);
                ice = lerp(ice, half3(0.76, 0.77, 0.76), weathered * (0.3 + 0.3 * IceNoise2(face / float2(30.0, 50.0))));
                float blotch = IceNoise2(face / float2(11.0, 19.0) + fresh * 17.0) * 0.6 + IceNoise2(face / float2(3.5, 6.0)) * 0.4;
                ice *= lerp(0.84, 1.06, blotch);
                float relief = IceNoise2(face / float2(2.6, 3.4)) * 0.8 + IceNoise2(face / float2(0.9, 1.1)) * 0.2;
                float reliefUp = IceNoise2((face + float2(0.0, 0.8)) / float2(2.6, 3.4)) * 0.8 + IceNoise2((face + float2(0.0, 0.8)) / float2(0.9, 1.1)) * 0.2;
                ice *= 1.0 + (reliefUp - relief) * 0.9 + (relief - 0.5) * 0.08;
                float warp = IceNoise(x / 60.0 + fresh * 9.0) * 4.0 + IceNoise(x / 300.0) * 9.0;
                float layer = IceNoise(y / 7.0 + warp);
                float band = smoothstep(0.78, 0.9, layer) * smoothstep(0.45, 0.75, IceNoise2(face / float2(90.0, 30.0)));
                ice = lerp(ice, half3(0.5, 0.48, 0.44), band * 0.5 * (1.0 - isFresh));
                float basal = saturate(1.0 - y / 22.0) * smoothstep(0.3, 0.7, IceNoise2(face / float2(9.0, 3.0)));
                ice = lerp(ice, half3(0.42, 0.43, 0.42), basal * 0.55);
                float streak = smoothstep(0.9, 1.0, IceNoise(x / 2.3 + 7.0)) * smoothstep(0.5, 0.8, IceNoise(y / 40.0 + x / 90.0)) * IceNoise2(face / float2(3.0, 25.0)) * saturate(1.0 - y / 90.0);
                ice = lerp(ice, half3(0.6, 0.66, 0.7), streak * 0.35);
                ice = lerp(ice, oldBlue * lerp(0.75, 1.05, grain), saturate(deep));
                float notch = saturate(1.0 - abs(y - 3.8) / 3.6);
                ice = lerp(ice, half3(0.08, 0.24, 0.36), notch * 0.75);
                float washed = saturate(1.0 - abs(y - 0.2) / 0.8);
                ice = lerp(ice, half3(0.12, 0.22, 0.25), washed * 0.5);
                float snow = smoothstep(0.5, 0.8, n.y) * saturate((y - 12.0) / 6.0);
                return lerp(ice, half3(0.95, 0.96, 0.98), snow);
            }

            half3 BrashColour(float y, float fresh)
            {
                half3 side = lerp(half3(0.42, 0.62, 0.74), half3(0.66, 0.78, 0.84), fresh);
                return lerp(side, half3(0.86, 0.89, 0.9), smoothstep(0.0, 0.6, y));
            }

            half4 Frag(Varyings input) : SV_Target
            {
                ClipBehindTheSea(input.trueWS);
                float3 p = input.trueWS;
                float3 n = normalize(input.normalWS);
                bool brash = input.uv.y < -0.5;
                float deep = saturate(input.look.x / 28.0);
                half3 ice = brash ? BrashColour(p.y - ICE_SEA_LEVEL, input.look.y) : FaceColour(input.uv.x, p.y - ICE_SEA_LEVEL, deep, input.look.y, n);
                Light light = GetMainLight();
                float sunHere = CloudShadow(p.xz);
                float wrap = saturate((dot(n, light.direction) + 0.2) / 1.2);
                float sunLit = wrap * sunHere * lerp(1.0, 0.35, deep);
                half3 shade = lerp(half3(0.82, 0.92, 1.03), half3(1.0, 1.0, 1.0), sunLit);
                half3 sky = SampleSH(n);
                sky = lerp(sky, dot(sky, half3(0.3, 0.4, 0.3)).xxx, 0.35);
                float facing = saturate(0.6 + 0.4 * n.y + 0.25 * dot(n.xz, normalize(light.direction.xz + 1e-4)));
                half3 lit = light.color * sunLit + sky * 1.1 * shade * facing * lerp(1.0, 0.6, deep) + 0.012;
                half3 through = half3(0.08, 0.24, 0.34) * saturate(1.0 - n.y) * saturate(dot(-n, light.direction) + 0.4) * light.color * sunHere;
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
