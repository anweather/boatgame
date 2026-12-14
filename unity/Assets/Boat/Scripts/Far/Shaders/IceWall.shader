// The ice wall in the north (W03, IceWallDrawn): its face weathered white ice grained in blocks and roughened as if lit from above, fresh breaks glassy blue-white, old ice deep blue in its crevasses and its sea-cut notch, thin dirty layers folded across the old blocks and dirty basal ice by the water, darker fracture columns and meltwater streaks, bluer in shade; its tops and ledges snow; the brash at its foot white over blue; its shade bluer than its sunlit faces; lit by the sun and the sky, shaded by the clouds, sunk by the curve of the world, left out behind the sea and thinned by the air (Air.hlsl), so from far off it stands as a pale line on the horizon; where a slab is about to calve (W05, _IceCalveBox) a dark crack opens round it, and where one has gone the face is fresh blue (_IceCalveState).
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
        #include "IceFace.hlsl"

        float4 _IceCalveBox, _IceCalveState;

        half3 IceCalved(float3 p, half3 colour)
        {
            float4 box = _IceCalveBox;
            float y = p.y - ICE_SEA_LEVEL;
            float wobble = (IceNoise(y * 0.35 + box.x) - 0.5) * 3.0, sag = (IceNoise(p.x * 0.3 + box.z) - 0.5) * 2.5;
            float left = p.x - box.x + wobble, right = box.y - p.x + wobble, above = y - box.z + sag;
            if (above < -2.0 || left < -2.0 || right < -2.0 || y > box.w + 6.0) return colour;
            float edge = min(min(abs(left), abs(right)), abs(above));
            float seen = length(fwidth(p));
            float width = max(0.15 + 1.4 * _IceCalveState.x, seen * (1.2 + 2.0 * _IceCalveState.x) * saturate(_IceCalveState.x * 4.0));
            float crack = (1.0 - smoothstep(width * 0.4, width, edge)) * saturate(_IceCalveState.x * 3.0);
            float leaning = left > 0.0 && right > 0.0 && above > 0.0 ? saturate(1.0 - (box.w - y) / max(box.w - box.z, 1.0)) * _IceCalveState.x * _IceCalveState.x : 0.0;
            colour *= 1.0 - 0.35 * leaning;
            bool inside = left > 0.0 && right > 0.0 && above > 0.0;
            half3 fresh = colour * half3(0.5, 0.86, 1.05) + half3(0.0, 0.05, 0.1);
            colour = lerp(colour, fresh, inside ? _IceCalveState.y * 0.85 : 0.0);
            return lerp(colour, half3(0.02, 0.07, 0.13), crack);
        }

        float3 IceRocked(float3 w, float2 uv, float2 look)
        {
            if (uv.y > -0.5) return w;
            float3 middle = float3(uv.x, 0.0, look.x);
            float phase = IceHash(floor(uv.x * 3.0) + floor(look.x)) * 6.2832;
            float size = max(look.y, 0.5);
            float period = 6.0 + 0.6 * sqrt(size);
            float t = _Time.y * 6.2832 / period + phase - (middle.z * 0.012 + middle.x * 0.004);
            float tilt = 0.09 / sqrt(size);
            float2 lean = float2(sin(t), cos(t * 0.83 + 1.1)) * tilt;
            float3 d = w - middle;
            d.y += d.x * lean.x + d.z * lean.y;
            d.y += sin(t + 1.3) * 0.25 / sqrt(size);
            return middle + d;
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
                float2 look : TEXCOORD1;
                float3 shelter : TEXCOORD2;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float3 trueWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
                float2 look : TEXCOORD3;
                float3 shelter : TEXCOORD4;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                float3 w = IceRocked(TransformObjectToWorld(input.positionOS.xyz), input.uv, input.look);
                o.trueWS = w;
                o.positionCS = TransformWorldToHClip(EarthBent(w));
                o.normalWS = TransformObjectToWorldNormal(input.normalOS);
                o.uv = input.uv;
                o.look = input.look;
                o.shelter = input.shelter;
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                ClipBehindTheSea(input.trueWS);
                float3 p = input.trueWS;
                float3 n = normalize(input.normalWS);
                bool brash = input.uv.y < -0.5;
                float deep = brash ? 0.0 : saturate(input.look.x / 28.0);
                half3 colour;
                if (brash)
                {
                    float y = p.y - ICE_SEA_LEVEL;
                    float grain = IceNoise2(p.xz * 0.7 + y) * 0.5 + IceNoise2(float2(p.x + p.z, y) * 2.3) * 0.5;
                    float3 bent = normalize(n + 0.35 * (float3(IceNoise2(p.xz * 0.9), 0.0, IceNoise2(p.zx * 0.9 + 3.0)) - 0.5));
                    colour = IceLit(p, bent, BrashColour(y, input.look.y, -input.uv.y - 1.0) * lerp(0.9, 1.05, grain), 0.0, 0.0);
                }
                else
                {
                    IceSurface s = IceShaped(input.uv.x, p.y - ICE_SEA_LEVEL, n, input.uv.y);
                float sheltered = IceSheltered(input.shelter);
                    colour = IceLit(p, s.n, FaceColour(input.uv.x, p.y - ICE_SEA_LEVEL, deep, input.look.y, n, s, input.uv.y), deep, s.hollow, s.sun * sheltered, s.sky * IceTucked(input.shelter), saturate(s.groove + 0.4 * saturate(1.0 - (p.y - ICE_SEA_LEVEL) / 25.0) + 0.2)) + IceGlint(p, s.n, s.gloss * (1.0 - deep) * sheltered) ;
                    [branch] if (s.sparkle > 0.0) colour += IceSparkle(p, s.n, s.grit, s.sparkle * (1.0 - deep) * (1.0 - s.slab), s.sun * sheltered);
                    [branch] if (_IceCalveState.x + _IceCalveState.y > 0.0) colour = IceCalved(p, colour);
                    [branch] if (_IceBiteCount > 0.0)
                    {
                        float deep;
                        float fresh = IceBitten(p.x, deep) * saturate(1.0 - abs(n.y) * 1.4);
                        colour = lerp(colour, colour * half3(0.5, 0.86, 1.05) + half3(0.0, 0.05, 0.1), fresh * 0.85);
                    }
                }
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

            DepthVaryings Vert(float4 positionOS : POSITION, float2 uv : TEXCOORD0, float2 look : TEXCOORD1)
            {
                DepthVaryings o;
                o.trueWS = IceRocked(TransformObjectToWorld(positionOS.xyz), uv, look);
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
                float belowEye : SV_ClipDistance0;
            };

            NormalVaryings Vert(float4 positionOS : POSITION, float3 normalOS : NORMAL, float2 uv : TEXCOORD0, float2 look : TEXCOORD1)
            {
                NormalVaryings o;
                o.trueWS = IceRocked(TransformObjectToWorld(positionOS.xyz), uv, look);
                o.positionCS = TransformWorldToHClip(EarthBent(o.trueWS));
                o.belowEye = _WorldSpaceCameraPos.y + 2.0 - o.trueWS.y;
                o.normalWS = TransformObjectToWorldNormal(normalOS);
                return o;
            }

            half4 Frag(NormalVaryings input) : SV_Target
            {
                ClipBehindTheSea(input.trueWS);
                return half4(normalize(input.normalWS), 0.0);
            }
            ENDHLSL
        }
    }
}
