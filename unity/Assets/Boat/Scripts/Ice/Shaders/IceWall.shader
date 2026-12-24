// The ice wall in the north (W03, IceWallDrawn): its face weathered white ice grained in blocks and roughened as if lit from above, fresh breaks glassy blue-white, old ice deep blue in its crevasses and its sea-cut notch, thin dirty layers folded across the old blocks and dirty basal ice by the water, darker fracture columns and meltwater streaks, bluer in shade; its tops and ledges snow; the brash at its foot white over blue; its shade bluer than its sunlit faces; lit by the sun and the sky, shaded by the clouds, sunk by the curve of the world, left out behind the sea and thinned by the air (Air.hlsl), so from far off it stands as a pale line on the horizon; where a slab is about to calve (W05, _IceCalveBox; W27) a fracture opens round it along the face's own joints, growing from one side and branching, a hairline at first and a shadowed gap at the last, its lip lit on the sunward side, and where one has gone the face is fresh blue (_IceCalveState).
Shader "Boat/IceWall"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }

        HLSLINCLUDE
        #define AIR_LOOKS
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "../../Air/Shaders/CloudShadow.hlsl"
        #include "../../Air/Shaders/Air.hlsl"

        #include "IceWall.hlsl"
        #include "IceFace.hlsl"

        float4 _IceCalveBox, _IceCalveState;

        float IceJointShift(float y)
        {
            return (IceNoise(y / 9.0 + 41.0) - 0.5) * 3.0 + (IceNoise(y / 2.1 + 82.0) - 0.5) * 0.8 + (IceNoise(y / 0.5 + 41.0) - 0.5) * 0.15;
        }

        float IceJointBelow(float c, float x, float near)
        {
            float left = IceColumnEdge(c, 41.0);
            float tall = lerp(6.0, 26.0, IceHash(c * 5.31 + 41.0));
            float slant = (IceHash(c * 7.13 + 41.0) - 0.5) * 0.7;
            float shift = IceHash(c * 2.93 + 41.0);
            float rag = (IceNoise(x / 2.2 + c * 3.0) - 0.5) * 1.6;
            float r = round((near + slant * (x - left) + rag) / tall + shift);
            return (r - shift) * tall - slant * (x - left) - rag;
        }

        struct IceCrackNear
        {
            float d, s, w;
            float2 side;
        };

        void IceCrackTake(inout IceCrackNear k, float d, float s, float w, float2 side)
        {
            if (d - w < k.d - k.w) { k.d = d; k.s = s; k.w = w; k.side = side; }
        }

        half3 IceCalved(float3 p, float along, half3 colour)
        {
            float4 box = _IceCalveBox;
            float open = _IceCalveState.x;
            float y = p.y - ICE_SEA_LEVEL;
            if (y < box.z - 14.0 || along < box.x - 20.0 || along > box.y + 20.0 || y > box.w + 4.0) return colour;
            float xw = along + IceJointShift(y);
            float cL = round(box.x / ICE_COLUMN), cR = max(round(box.y / ICE_COLUMN), cL + 1.0);
            float eL = IceColumnEdge(cL, 41.0), eR = IceColumnEdge(cR, 41.0);
            float c = floor(xw / ICE_COLUMN);
            float left = IceColumnEdge(c, 41.0), right = IceColumnEdge(c + 1.0, 41.0);
            if (xw < left) { c -= 1.0; right = left; left = IceColumnEdge(c, 41.0); }
            else if (xw > right) { c += 1.0; left = right; right = IceColumnEdge(c + 1.0, 41.0); }
            float top = box.w, low = box.z;
            float ybL = IceJointBelow(cL, eL, low), ybR = IceJointBelow(cR - 1.0, eR, low);
            float sideL = top - ybL, sideR = top - ybR, across = eR - eL;
            float total = sideL + across + sideR;
            bool fromRight = IceHash(box.x * 0.37 + 5.0) > 0.5;
            float reveal = total * saturate(open * 1.7) + 0.5;
            float widest = 0.04 + 0.85 * open * open;
            IceCrackNear k;
            k.d = 1e6; k.s = 0.0; k.w = 0.0; k.side = 0.0;
            float rise = saturate((y - low) / max(top - low, 1.0));
            if (y >= ybL - 0.5 && y <= top + 1.0) IceCrackTake(k, abs(xw - eL), top - y, widest * lerp(0.5, 1.5, rise), float2(sign(xw - eL), 0.0));
            if (y >= ybR - 0.5 && y <= top + 1.0) IceCrackTake(k, abs(xw - eR), total - (top - y), widest * lerp(0.5, 1.5, rise), float2(sign(xw - eR), 0.0));
            bool within = c >= cL && c <= cR - 1.0;
            float yb = within ? IceJointBelow(c, xw, low) : 0.0;
            if (within) IceCrackTake(k, abs(y - yb), sideL + (xw - eL), widest * 0.8, float2(0.0, sign(y - yb)));
            if (within && c > cL)
            {
                float a = IceJointBelow(c - 1.0, left, low), b = IceJointBelow(c, left, low);
                if (y >= min(a, b) - 0.3 && y <= max(a, b) + 0.3) IceCrackTake(k, abs(xw - left), sideL + (left - eL), widest * 0.8, float2(sign(xw - left), 0.0));
                float reach = IceHash(c * 4.71 + box.x) > 0.45 ? lerp(4.0, 22.0, IceHash(c * 8.3 + box.y)) * saturate(open * 2.2 - 0.7) : 0.0;
                float from = max(a, b);
                if (y > from && y < from + reach) IceCrackTake(k, abs(xw - left), sideL + (left - eL) + (y - from), widest * 0.45 * (1.0 - (y - from) / reach), float2(sign(xw - left), 0.0));
            }
            if (within && c < cR - 1.0)
            {
                float a = IceJointBelow(c, right, low), b = IceJointBelow(c + 1.0, right, low);
                if (y >= min(a, b) - 0.3 && y <= max(a, b) + 0.3) IceCrackTake(k, abs(xw - right), sideL + (right - eL), widest * 0.8, float2(sign(xw - right), 0.0));
            }
            if (c == cL - 1.0 || c == cR)
            {
                bool atLeft = c == cL - 1.0;
                float edge = atLeft ? eL : eR;
                float seed = atLeft ? box.x : box.y;
                float jy = IceJointBelow(c, xw, lerp(low, top, lerp(0.25, 0.7, IceHash(seed * 0.71 + 3.0))));
                float reach = lerp(3.0, 11.0, IceHash(seed * 1.37 + 9.0)) * saturate(open * 2.0 - 0.8);
                float beyond = abs(xw - edge);
                float s0 = atLeft ? top - jy : total - (top - jy);
                if (beyond < reach) IceCrackTake(k, abs(y - jy), s0, widest * 0.5 * (1.0 - beyond / reach), float2(0.0, sign(y - jy)));
            }
            float s = fromRight ? total - k.s : k.s;
            float tip = saturate((reveal - s) / 10.0);
            float bridged = saturate((IceNoise(k.s / 1.7 + box.y) - 0.75 + open * 1.4) * 5.0);
            float w = k.w * tip * bridged * lerp(0.55, 1.35, IceNoise(k.s / 3.0 + box.x));
            float pixel = max(max(fwidth(along), fwidth(y)), 1e-3);
            float gap = saturate((w - k.d) / pixel + 0.5) * saturate(2.0 * w / pixel);
            float3 light = GetMainLight().direction;
            float2 lit2 = float2(light.x, light.y);
            float facing = dot(k.side, lit2);
            float lip = saturate(1.0 - abs(k.d - w - 0.35 * w) / max(0.35 * w, pixel)) * saturate(w / pixel - 0.3);
            float shade = saturate(1.0 - (k.d - w) / max(1.2 * w, pixel)) * step(w, k.d) * saturate(w / pixel);
            float across01 = saturate(k.d / max(w, 1e-3));
            half3 core = half3(0.01, 0.04, 0.08);
            half3 wall = half3(0.06, 0.3, 0.5) * (0.45 + 0.55 * saturate(-light.z + 0.4));
            half3 inGap = lerp(core, wall, across01 * across01 * saturate(w * 2.0));
            colour = lerp(colour, colour * 1.3 + half3(0.05, 0.1, 0.14), facing < 0.0 ? lip * saturate(-facing * 3.0) * 0.9 : 0.0);
            colour *= 1.0 - (facing > 0.0 ? 0.55 * shade * saturate(facing * 3.0) : 0.25 * shade);
            bool inside = xw > eL && xw < eR && y > (within ? yb : top + 10.0);
            float leaning = inside ? rise * open * open : 0.0;
            colour *= 1.0 - 0.3 * leaning;
            half3 fresh = colour * half3(0.5, 0.86, 1.05) + half3(0.0, 0.05, 0.1);
            colour = lerp(colour, fresh, inside ? _IceCalveState.y * 0.85 : 0.0);
            return lerp(colour, inGap, gap);
        }

        float3 IceRocked(float3 w, float2 uv, float2 look)
        {
            if (uv.y > -0.5) return w;
            float3 middle = float3(uv.x, 0.0, look.x);
            float phase = IceHash(floor(uv.x * 3.0) + floor(look.x)) * 6.2832;
            float size = max(look.y, 0.5);
            float period = 6.0 + 0.6 * sqrt(size);
            float2 bob = IceBob(period, phase - (middle.z * 0.012 + middle.x * 0.004));
            float t = bob.x;
            float tilt = 0.09 / sqrt(size);
            float2 lean = float2(sin(t), cos(bob.y + 1.1)) * tilt;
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
            #pragma multi_compile_fragment _ LOW_HAZE

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
                float2 look : TEXCOORD1;
                float3 shelter : TEXCOORD2;
                float4 paint : TEXCOORD3;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float3 trueWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
                float2 look : TEXCOORD3;
                float3 shelter : TEXCOORD4;
                float4 paint : TEXCOORD5;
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
                o.paint = input.paint.w < 0.0 ? input.paint : float4(w, 1.0);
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
                    float3 at = input.paint.xyz;
                    bool slab = input.paint.w < 0.0;
                    IceSurface s = IceShaped(input.uv.x, at.y - ICE_SEA_LEVEL, n, input.uv.y);
                    float sheltered = IceSheltered(input.shelter);
                    colour = IceLit(p, s.n, FaceColour(input.uv.x, at.y - ICE_SEA_LEVEL, deep, input.look.y, n, s, input.uv.y), deep, s.hollow, s.sun * sheltered, s.sky * IceTucked(input.shelter), saturate(s.groove + 0.4 * saturate(1.0 - (at.y - ICE_SEA_LEVEL) / 25.0) + 0.2)) + IceGlint(p, s.n, s.gloss * (1.0 - deep) * sheltered) ;
                    [branch] if (s.sparkle > 0.0) colour += IceSparkle(at, s.n, s.grit, s.sparkle * (1.0 - deep) * (1.0 - s.slab), s.sun * sheltered);
                    [branch] if (!slab && _IceCalveState.x + _IceCalveState.y > 0.0) colour = IceCalved(p, input.uv.x, colour);
                    [branch] if (!slab && _IceBiteCount > 0.0)
                    {
                        float deep;
                        float fresh = IceBitten(p.x, deep) * saturate(1.0 - abs(n.y) * 1.4);
                        float side = saturate(abs(n.x) * 1.8 - 0.35);
                        float streaks = IceNoise(input.uv.x * 0.9 + 3.0) * 0.6 + IceNoise(p.y * 0.15 + input.uv.x * 0.2) * 0.4;
                        half3 back = colour * lerp(half3(0.62, 0.86, 1.02), half3(0.84, 0.94, 1.0), streaks) + half3(0.0, 0.03, 0.06) * (1.0 - streaks);
                        half3 walls = colour * half3(0.36, 0.6, 0.84);
                        colour = lerp(colour, lerp(back, walls, side), fresh * 0.85);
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
