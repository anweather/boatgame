// The drifting ice before the ice wall (W05, IceDriftDrawn): each piece moved west from where its mesh was made by the drift's speed and the seconds since, sunk from sight as its drift nears the face or the land, the near ones riding the sea's own swell (_IceRide) and every one rocking and bobbing, the smaller the more; faceted, white where the sun and sky reach and blue in shade, blue in its cracks and veins, snow on the floes and on the bergs' tops, a glassy blue-green notch cut at the waterline and the growlers dark clear ice; lit as the wall is, sunk by the curve of the world and thinned by the air.
Shader "Boat/IceDrift"
{
    Properties
    {
        _IceDriftSince ("Seconds since made", Float) = 0
        _IceDriftEvery ("Seconds a mesh lasts", Float) = 90
        _IceDriftSpeed ("Drift west, m/s", Float) = 0.15
        _IceRide ("Heights of the swell under the near pieces", 2D) = "black" {}
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "../../Air/Shaders/CloudShadow.hlsl"
        #include "../../Air/Shaders/Air.hlsl"

        #include "IceWall.hlsl"
        #include "IceFace.hlsl"

        float _IceDriftSince, _IceDriftEvery, _IceDriftSpeed;
        TEXTURE2D(_IceRide);
        SAMPLER(sampler_IceRide);

        float IceRideOf(float rider)
        {
            if (rider < 0.0) return 0.0;
            return SAMPLE_TEXTURE2D_LOD(_IceRide, sampler_IceRide, float2((rider + 0.5) / 512.0, 0.5), 0).r;
        }

        float3 IceDrifted(float3 w, float2 middleXZ, float2 look, float2 sink, float rider, out float sunk)
        {
            float shift = _IceDriftSpeed * _IceDriftSince;
            float size = max(look.x, 0.5);
            sunk = lerp(sink.x, sink.y, saturate(_IceDriftSince / _IceDriftEvery));
            float3 middle = float3(middleXZ.x - shift, 0.0, middleXZ.y);
            w.x -= shift;
            float phase = IceHash(floor(middleXZ.x * 0.37) + floor(middleXZ.y * 0.53)) * 6.2832;
            float period = 6.0 + 0.6 * sqrt(size);
            float t = _Time.y * 6.2832 / period + phase - (middle.z * 0.012 + middle.x * 0.004);
            float tilt = 0.07 / sqrt(size);
            float2 lean = float2(sin(t), cos(t * 0.83 + 1.1)) * tilt;
            float3 d = w - middle;
            d.y += d.x * lean.x + d.z * lean.y;
            d.y += sin(t + 1.3) * 0.2 / sqrt(size);
            d.y -= sunk * (0.6 * size + 1.5);
            return middle + d + float3(0.0, IceRideOf(rider), 0.0);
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
                float2 middle : TEXCOORD0;
                float2 look : TEXCOORD1;
                float2 sink : TEXCOORD2;
                float2 ride : TEXCOORD3;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float3 trueWS : TEXCOORD1;
                float4 piece : TEXCOORD2;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                float sunk;
                float3 w = IceDrifted(TransformObjectToWorld(input.positionOS.xyz), input.middle, input.look, input.sink, input.ride.x, sunk);
                o.trueWS = w;
                o.positionCS = TransformWorldToHClip(EarthBent(w));
                o.normalWS = TransformObjectToWorldNormal(input.normalOS);
                o.piece = float4(input.look.x, input.look.y, sunk * (0.6 * input.look.x + 1.5) - IceRideOf(input.ride.x), 0.0);
                return o;
            }

            half3 DriftColour(float3 p, float3 n, float size, float kind, float shade, float y, out float deep)
            {
                deep = 0.0;
                float grain = IceNoise2(p.xz * 0.8 + y * 1.3) * 0.5 + IceNoise2(float2(p.x - p.z, y) * 2.7) * 0.5;
                half3 ice = lerp(half3(0.86, 0.9, 0.93), half3(0.93, 0.95, 0.96), shade) * lerp(0.92, 1.04, grain);
                float up = saturate((n.y - 0.55) / 0.3);
                half3 snow = half3(0.95, 0.96, 0.97);
                if (kind > 2.5)
                {
                    float vein = abs(IceNoise2(float2(p.x + p.z * 0.7, y * 0.35) * 0.45) - 0.5);
                    float crack = (1.0 - smoothstep(0.0, 0.022, vein)) * smoothstep(0.55, 0.75, IceNoise2(p.xz * 0.11 + y * 0.05 + shade * 9.0));
                    float band = IceNoise(y * 0.7 + shade * 11.0);
                    ice = lerp(ice, half3(0.45, 0.72, 0.86), 0.35 * smoothstep(0.6, 0.85, band));
                    ice = lerp(ice, half3(0.16, 0.48, 0.7), crack * 0.6 * (1.0 - up));
                    deep = crack * 0.4;
                }
                if (kind > 1.5 && kind < 2.5)
                {
                    float vein = abs(IceNoise2(float2(p.x - p.z, y) * 0.9) - 0.5);
                    ice = lerp(ice, half3(0.22, 0.54, 0.74), (1.0 - smoothstep(0.0, 0.03, vein)) * 0.5 * (1.0 - up));
                    ice = lerp(ice, half3(0.5, 0.75, 0.86), 0.4 * shade);
                }
                if (kind < 0.5)
                {
                    half3 clear = lerp(half3(0.16, 0.42, 0.5), half3(0.5, 0.7, 0.76), grain);
                    ice = lerp(clear, ice, smoothstep(0.5, 0.95, IceNoise2(p.xz * 1.7 + y)) * 0.8);
                    deep = 0.3;
                }
                ice = lerp(ice, snow, up * (kind > 0.5 && kind < 1.5 ? 1.0 : 0.85));
                float notchTop = kind > 1.5 ? 0.9 + 0.035 * size : 0.25;
                float wet = 1.0 - smoothstep(notchTop - 0.25, notchTop + 0.15, y);
                ice = lerp(ice, half3(0.1, 0.42, 0.5) * lerp(0.85, 1.1, grain), wet * (kind > 1.5 ? 0.85 : 0.45) * (1.0 - up));
                deep = max(deep, wet * (kind > 1.5 ? 0.45 : 0.2));
                ice = lerp(ice, half3(0.05, 0.3, 0.38), saturate(-y * 0.8));
                return ice;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                [branch] if (distance(input.trueWS.xz, _WorldSpaceCameraPos.xz) > 1500.0) ClipBehindTheSea(input.trueWS);
                float3 p = input.trueWS;
                float size = input.piece.x, kind = floor(input.piece.y * 0.5), shade = frac(input.piece.y * 0.5) * 2.0;
                float y = p.y - ICE_SEA_LEVEL + input.piece.z;
                float3 view = normalize(_WorldSpaceCameraPos - p);
                float3 flat = normalize(cross(ddy(p), ddx(p)));
                if (dot(flat, view) < 0.0) flat = -flat;
                float3 smooth = normalize(input.normalWS);
                float3 n = normalize(lerp(smooth, flat, kind < 0.5 ? 0.45 : 0.85));
                float3 bent = normalize(n + 0.18 * (float3(IceNoise2(p.xz * 1.3 + p.y), 0.0, IceNoise2(p.zx * 1.3 - p.y + 5.0)) - 0.5));
                float deep;
                half3 ice = DriftColour(p, bent, size, kind, shade, y, deep);
                half3 colour = IceLit(p, bent, ice, deep, 0.0, 1.0, 1.0, saturate(1.0 - y / max(size * 0.4, 1.0)) * 0.6);
                colour += IceGlint(p, bent, kind < 0.5 ? 0.5 : 0.15);
                return half4(AiredToward(DulledFar(colour, p, 0.0), p), 1.0);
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

            DepthVaryings Vert(float4 positionOS : POSITION, float2 middle : TEXCOORD0, float2 look : TEXCOORD1, float2 sink : TEXCOORD2, float2 ride : TEXCOORD3)
            {
                DepthVaryings o;
                float sunk;
                o.trueWS = IceDrifted(TransformObjectToWorld(positionOS.xyz), middle, look, sink, ride.x, sunk);
                o.positionCS = TransformWorldToHClip(EarthBent(o.trueWS));
                return o;
            }

            half4 Frag(DepthVaryings input) : SV_Target
            {
                [branch] if (distance(input.trueWS.xz, _WorldSpaceCameraPos.xz) > 1500.0) ClipBehindTheSea(input.trueWS);
                return 0;
            }
            ENDHLSL
        }
    }
}
