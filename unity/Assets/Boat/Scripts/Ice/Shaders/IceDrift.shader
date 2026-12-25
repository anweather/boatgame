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
            float2 bob = IceBob(period, phase - (middle.z * 0.012 + middle.x * 0.004));
            float t = bob.x;
            float tilt = 0.07 / sqrt(size);
            float2 lean = float2(sin(t), cos(bob.y + 1.1)) * tilt;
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
            #pragma multi_compile_fragment _ AIR_LOOKS
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH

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
                o.piece = float4(input.look.x, input.look.y, sunk * (0.6 * input.look.x + 1.5) - IceRideOf(input.ride.x), input.ride.y);
                return o;
            }

            float Snowed(float3 p, float shade, float sharp)
            {
                float2 along = float2(p.x * 0.8 + p.z * 0.6, p.z * 0.8 - p.x * 0.6);
                float drift = IceNoise2(along * float2(0.18, 0.9) + shade * 7.0);
                float ripple = IceNoise2(along * float2(0.7, 3.2) + 3.1);
                float grain = lerp(0.5, IceNoise2(p.xz * 6.0 + 1.7) * 0.6 + IceNoise2(p.xz * 17.0) * 0.4, sharp);
                float broad = IceNoise2(p.xz * 0.05 + shade * 3.0);
                return 0.55 * drift + 0.25 * ripple + 0.2 * grain + 0.35 * (broad - 0.5);
            }

            half3 DriftColour(float3 p, float3 n, float size, float kind, float shade, float y, float inward, float sharp, out float deep)
            {
                deep = 0.0;
                bool berg = kind > 2.5 && kind < 3.5, bergy = kind > 1.5 && kind < 2.5, floe = kind > 0.5 && kind < 1.5, growler = kind < 0.5, brash = kind > 3.5;
                float grain = IceNoise2(p.xz * 0.8 + y * 1.3) * 0.5 + IceNoise2(float2(p.x - p.z, y) * 2.7) * 0.5;
                float fine = lerp(0.5, IceNoise2(float2(p.x + p.z, y) * 9.0) * 0.5 + IceNoise2(p.xz * 13.0 + y * 7.0) * 0.5, sharp);
                half3 ice = lerp(half3(0.78, 0.86, 0.9), half3(0.86, 0.91, 0.93), shade) * lerp(0.9, 1.04, grain) * lerp(0.96, 1.03, fine);
                float up = saturate((n.y - 0.5) / 0.35);
                float scallop = IceNoise2(float2(p.x + p.z * 0.6, y * 1.6) * 0.9 + shade * 5.0);
                ice = lerp(ice, ice * half3(0.82, 0.92, 0.98), smoothstep(0.55, 0.8, scallop) * (1.0 - up));
                if (berg || bergy)
                {
                    float vein = abs(IceNoise2(float2(p.x + p.z * 0.7, y * 0.35) * 0.45) - 0.5);
                    float crack = (1.0 - smoothstep(0.0, 0.022, vein)) * smoothstep(0.5, 0.75, IceNoise2(p.xz * 0.11 + y * 0.05 + shade * 9.0));
                    float band = IceNoise(y * 0.7 + shade * 11.0);
                    ice = lerp(ice, half3(0.45, 0.72, 0.86), 0.35 * smoothstep(0.6, 0.85, band) * (1.0 - up));
                    ice = lerp(ice, half3(0.16, 0.48, 0.7), crack * 0.6 * (1.0 - up));
                    deep = crack * 0.4;
                    if (bergy) ice = lerp(ice, half3(0.5, 0.76, 0.87), 0.35 * shade * (1.0 - up));
                }
                if (growler || brash)
                {
                    half3 clear = lerp(half3(0.3, 0.56, 0.64), half3(0.6, 0.78, 0.84), grain);
                    float white = smoothstep(0.4, 0.85, IceNoise2(p.xz * 1.7 + y * 2.0 + shade * 4.0));
                    ice = lerp(clear, ice, brash ? lerp(0.55, 1.0, white) : white * 0.8);
                    deep = brash ? 0.1 : 0.3;
                }
                float snow = Snowed(p, shade, sharp);
                half3 snowColour = lerp(half3(0.7, 0.76, 0.82), half3(0.9, 0.92, 0.93), saturate(snow)) * lerp(0.95, 1.02, fine);
                float onTop = up * (floe ? 1.0 : berg ? 0.9 : brash ? 0.6 : 0.75);
                if (floe)
                {
                    float rim = 1.0 - smoothstep(0.03, 0.2, inward);
                    float pond = smoothstep(0.62, 0.7, IceNoise2(p.xz * 0.16 + shade * 13.0)) * smoothstep(0.25, 0.45, inward);
                    snowColour = lerp(snowColour, half3(0.55, 0.66, 0.72) * lerp(0.9, 1.05, fine), rim * 0.75);
                    snowColour = lerp(snowColour, half3(0.32, 0.6, 0.68), pond * 0.8);
                    deep = max(deep, pond * 0.5 + rim * 0.15);
                }
                ice = lerp(ice, snowColour, onTop);
                float notchTop = berg || bergy ? 0.9 + 0.035 * size : 0.2;
                float wet = 1.0 - smoothstep(notchTop - 0.25, notchTop + 0.15, y);
                ice = lerp(ice, half3(0.2, 0.52, 0.6) * lerp(0.85, 1.1, grain), wet * (berg || bergy ? 0.8 : 0.5) * (1.0 - up));
                deep = max(deep, wet * (berg || bergy ? 0.45 : 0.2));
                float under = saturate(-y * 1.5);
                ice = lerp(ice, half3(0.55, 0.85, 0.88), under);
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
                float faceted = kind < 0.5 ? 0.3 : kind > 2.5 && kind < 3.5 ? 0.4 : kind > 3.5 ? 0.55 : 0.5;
                float3 n = normalize(lerp(smooth, flat, faceted));
                float away = distance(p, _WorldSpaceCameraPos);
                float near = saturate(1.0 - away / 60.0), sharp = saturate(1.0 - away / 35.0);
                float3 bump = float3(IceNoise2(p.xz * 1.3 + p.y), 0.0, IceNoise2(p.zx * 1.3 - p.y + 5.0)) - 0.5;
                float3 fineBump = float3(IceNoise2(p.xz * 7.0 + p.y * 3.0), 0.0, IceNoise2(p.zx * 7.0 - p.y * 3.0 + 2.0)) - 0.5;
                float3 bent = normalize(n + 0.18 * bump + 0.22 * near * fineBump * (1.0 - saturate((n.y - 0.6) / 0.3)));
                float topped = saturate((n.y - 0.6) / 0.3);
                [branch] if (kind > 1.5 && kind < 3.5)
                {
                    float3 across = normalize(cross(float3(0.0, 1.0, 0.0), n) + 1e-4);
                    float run = dot(p.xz, across.xz);
                    float y0 = p.y - ICE_SEA_LEVEL + input.piece.z;
                    float flute = IceNoise2(float2(run * 0.45, y0 * 0.05 + shade * 3.0)) - 0.5;
                    float scoop = IceNoise2(float2(run * 0.22 + 4.0, y0 * 0.25)) - 0.5;
                    bent = normalize(bent + across * (flute * 0.9 + scoop * 0.5) * (1.0 - topped) + float3(0.0, scoop * 0.4 * (1.0 - topped), 0.0));
                }
                [branch] if (near * topped > 0.0)
                {
                    float s0 = Snowed(p, shade, sharp), sx = Snowed(p + float3(0.08, 0.0, 0.0), shade, sharp), sz = Snowed(p + float3(0.0, 0.0, 0.08), shade, sharp);
                    bent = normalize(bent - float3(sx - s0, 0.0, sz - s0) * 4.0 * near * topped);
                }
                float deep;
                half3 ice = DriftColour(p, bent, size, kind, shade, y, input.piece.w, sharp, deep);
                float shadow = MainLightRealtimeShadow(TransformWorldToShadowCoord(p));
                Light sun = GetMainLight();
                float sunny = saturate(dot(sun.color, half3(0.3, 0.4, 0.3)) * CloudShadow(p.xz) * shadow);
                ice *= lerp(1.0, 0.34, sunny * saturate(max(topped, dot(bent, sun.direction) + 0.1)));
                half3 colour = IceLit(p, bent, ice, deep, 0.0, lerp(0.35, 1.0, shadow), 1.0, saturate(1.0 - y / max(size * 0.4, 1.0)) * 0.6);
                colour += IceGlint(p, bent, (kind < 0.5 ? 0.5 : 0.15) * (1.0 - topped)) * shadow;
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

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }
            ZWrite On

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            struct NormalVaryings
            {
                float4 positionCS : SV_POSITION;
                float3 trueWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
            };

            NormalVaryings Vert(float4 positionOS : POSITION, float3 normalOS : NORMAL, float2 middle : TEXCOORD0, float2 look : TEXCOORD1, float2 sink : TEXCOORD2, float2 ride : TEXCOORD3)
            {
                NormalVaryings o;
                float sunk;
                o.trueWS = IceDrifted(TransformObjectToWorld(positionOS.xyz), middle, look, sink, ride.x, sunk);
                o.positionCS = TransformWorldToHClip(EarthBent(o.trueWS));
                o.normalWS = TransformObjectToWorldNormal(normalOS);
                return o;
            }

            half4 Frag(NormalVaryings input) : SV_Target
            {
                [branch] if (distance(input.trueWS.xz, _WorldSpaceCameraPos.xz) > 1500.0) ClipBehindTheSea(input.trueWS);
                return half4(normalize(input.normalWS), 0.0);
            }
            ENDHLSL
        }
    }
}
