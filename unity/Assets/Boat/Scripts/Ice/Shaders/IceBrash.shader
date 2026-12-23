// The brash at the ice wall's foot (W06, IceBrashDrawn): chips of broken ice packed on the water, as many as IceBrash.Cover gives at the place's distance off the face (uv.x) and in streaks along the wall, two sizes in cells from the world's place so every machine draws them alike; each chip snow-white on top, blue and glassy at its edge, some dark clear ice; since W27 each chip a lump, its slope falling away from its middle to a glassy blue side and a dark wet rim at the water, its top speckled blue-grey; at a distance where a chip is smaller than a pixel the field's share of ice shows instead; a calving's spot (_IceCalved: x, z, the slab's width, seconds since it fell) spreading a disc of fresh brash and a ring of foam on its wave; drawn after the sea and blended over it, hidden only by what is solid (the scene's depth before the sea) and kept off anything afloat close behind its place, so the swell's small waves never cut it, lit as the wall is, sunk by the curve of the world and thinned by the air.
Shader "Boat/IceBrash"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-60" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off
            ZWrite Off
            ZTest Always
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ AIR_LOOKS
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "../../Air/Shaders/CloudShadow.hlsl"
            #include "../../Air/Shaders/Air.hlsl"
            #include "IceWall.hlsl"
            #include "IceFace.hlsl"

            float4 _IceCalved;

            float IceBrashCover(float off)
            {
                if (off < 0.0 || off > 700.0) return 0.0;
                return 0.03 + 0.72 * exp(-off / 160.0) * saturate((700.0 - off) / 80.0);
            }

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 trueWS : TEXCOORD0;
                float off : TEXCOORD1;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                float3 w = TransformObjectToWorld(input.positionOS.xyz);
                w.y += 0.06;
                o.trueWS = w;
                o.positionCS = TransformWorldToHClip(EarthBent(w));
                o.off = input.uv.x;
                return o;
            }

            struct Chip
            {
                float inside, edge, tone, clear, share, halo, rise;
                float2 dir;
            };

            Chip ChipsOf(float2 xz, float cell, float cover, float seed, float footprint)
            {
                Chip c;
                float2 at = xz / cell;
                float2 i = floor(at);
                float best = 9.0, second = 9.0;
                float2 bestId = i, bestMid = i, secondMid = i;
                for (int y = -1; y <= 1; y++)
                    for (int x = -1; x <= 1; x++)
                    {
                        float2 id = i + float2(x, y);
                        float2 mid = id + 0.1 + 0.8 * IceHash2(id + seed);
                        float dist = dot(at - mid, at - mid);
                        if (dist < best) { second = best; secondMid = bestMid; best = dist; bestId = id; bestMid = mid; }
                        else if (dist < second) { second = dist; secondMid = mid; }
                    }
                float2 across = secondMid - bestMid;
                float edgeAway = dot(at - 0.5 * (bestMid + secondMid), -normalize(across));
                float own = IceHash(bestId.x * 7.0 + bestId.y * 131.0 + seed * 3.0);
                float present = step(own, saturate(cover * 1.6));
                float gap = lerp(0.42, 0.05, saturate(cover * 1.3)) * lerp(0.7, 1.3, IceHash(bestId.x * 11.0 + bestId.y * 5.0 + seed));
                float wobble = (IceNoise2(xz * 3.0 / cell + seed) - 0.5) * 0.12;
                float into = edgeAway - gap * 0.5 + wobble;
                float aa = max(fwidth(edgeAway) * 1.2, 1e-4);
                c.inside = present * smoothstep(-aa, aa, into);
                c.edge = 1.0 - saturate(into / 0.14);
                c.halo = present * (1.0 - smoothstep(0.0, 0.12, -into)) * (1.0 - c.inside);
                c.tone = IceHash(bestId.x * 13.0 + bestId.y * 7.0 + seed);
                float2 fromMid = at - bestMid;
                c.dir = fromMid / max(length(fromMid), 1e-4);
                c.rise = saturate(into / lerp(0.25, 0.45, IceHash(bestId.x * 5.0 + bestId.y * 17.0 + seed)));
                c.clear = step(0.82, IceHash(bestId.x * 3.0 + bestId.y * 29.0 + seed * 5.0));
                float far = saturate(footprint / cell * 2.5 - 0.5);
                c.share = lerp(c.inside, min(cover, 0.8), far);
                c.halo *= 1.0 - far;
                return c;
            }

            void Field(float2 xz, float cover, float footprint, out Chip c, out float share, out float halo)
            {
                Chip small = ChipsOf(xz, 1.1, cover, 0.0, footprint);
                Chip big = ChipsOf(xz, 2.6, cover * 0.4, 17.0, footprint);
                Chip tiny = small;
                tiny.share = 0.0;
                tiny.halo = 0.0;
                tiny.inside = -1.0;
                [branch] if (footprint < 0.25) tiny = ChipsOf(xz, 0.45, cover * 0.7, 31.0, footprint);
                c = small;
                if (tiny.inside > c.inside) c = tiny;
                if (big.inside > c.inside) c = big;
                share = saturate(max(max(small.share, big.share), tiny.share * 0.8));
                halo = max(max(small.halo, big.halo), tiny.halo) * 0.18;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float3 p = input.trueWS;
                float2 screen = GetNormalizedScreenSpaceUV(input.positionCS);
                float solid = LinearEyeDepth(SampleSceneDepth(screen), _ZBufferParams);
                clip(solid - input.positionCS.w * 1.04 - 0.6);
                [branch] if (distance(p.xz, _WorldSpaceCameraPos.xz) > 1500.0) ClipBehindTheSea(p);
                float footprint = length(fwidth(p.xz));
                float streak = IceNoise2(float2(p.x * 0.012, p.z * 0.05)) * 0.7 + IceNoise2(p.xz * 0.04 + 3.0) * 0.3;
                float cover = IceBrashCover(input.off) * lerp(0.35, 1.6, streak);
                float calved = 0.0, foam = 0.0;
                [branch] if (_IceCalved.w >= 0.0)
                {
                    float t = _IceCalved.w, d = distance(p.xz, _IceCalved.xy);
                    float reach = _IceCalved.z * 0.6 + 26.0 * sqrt(t);
                    float fade = saturate(1.0 - t / 85.0);
                    calved = 0.75 * fade * (1.0 - smoothstep(reach * 0.6, reach, d));
                    float ring = 7.0 * t / (1.0 + t * 0.025) + _IceCalved.z * 0.4;
                    foam = (1.0 - smoothstep(0.0, 4.0 + 0.08 * t, abs(d - ring))) * saturate(1.0 - t / 70.0) * (0.55 + 0.45 * IceNoise2(p.xz * 0.3));
                    foam += (1.0 - smoothstep(0.0, ring * 0.9, d)) * saturate(1.0 - t / 45.0) * 0.6 * IceNoise2(p.xz * 0.15 + t * 0.05);
                }
                cover = saturate(max(cover, calved));
                Chip c;
                float share, halo;
                Field(p.xz, cover, footprint, c, share, halo);
                float sideways = 0.0;
                float eyeOver = max(_WorldSpaceCameraPos.y - p.y, 0.3);
                [branch] if (distance(p, _WorldSpaceCameraPos) < 45.0)
                {
                    float2 lifted = p.xz + (_WorldSpaceCameraPos.xz - p.xz) * (lerp(0.1, 0.28, c.tone) / eyeOver);
                    Chip top;
                    float topShare, topHalo;
                    Field(lifted, cover, footprint, top, topShare, topHalo);
                    sideways = saturate(share - topShare) * saturate(1.0 - distance(p, _WorldSpaceCameraPos) / 45.0);
                    if (topShare > 0.0) { c = top; }
                    share = max(share, topShare);
                    halo = max(halo, topHalo);
                }
                float near = saturate(1.0 - footprint * 4.0);
                half3 snow = lerp(half3(0.7, 0.78, 0.84), half3(0.88, 0.91, 0.94), c.tone);
                snow = lerp(snow, half3(0.62, 0.76, 0.84), smoothstep(0.55, 0.8, IceNoise2(p.xz * 2.3 + c.tone * 9.0)) * 0.5 * near);
                half3 glass = lerp(half3(0.24, 0.5, 0.62), half3(0.36, 0.64, 0.72), c.tone);
                half3 ice = lerp(snow, glass, smoothstep(0.15, 0.95, 1.0 - c.rise) * 0.85 * near);
                ice = lerp(ice, half3(0.12, 0.3, 0.38), saturate(1.0 - c.rise * 6.0) * 0.6 * near);
                ice = lerp(ice, half3(0.2, 0.44, 0.54), c.clear * 0.85 * near);
                ice = lerp(half3(0.8, 0.86, 0.9), ice, near);
                ice = lerp(ice, half3(0.3, 0.5, 0.58), sideways * 0.85);
                float slope = (1.0 - c.rise) * (1.0 - c.rise) * 2.2 + 0.15;
                float3 n = normalize(float3((c.dir.x * slope + (c.tone - 0.5) * 0.6 + (IceNoise2(p.xz * 3.1) - 0.5) * 0.6) * near, 1.0, (c.dir.y * slope + (frac(c.tone * 7.3) - 0.5) * 0.6 + (IceNoise2(p.xz * 3.1 + 9.0) - 0.5) * 0.6) * near));
                float shadow = MainLightRealtimeShadow(TransformWorldToShadowCoord(p));
                Light sun = GetMainLight();
                float sunny = saturate(dot(sun.color, half3(0.3, 0.4, 0.3)) * CloudShadow(p.xz) * shadow);
                ice *= lerp(1.0, 0.4, sunny);
                float chips = saturate(share);
                float haloShare = halo * (1.0 - chips);
                float foamShare = saturate(foam) * (1.0 - chips - haloShare);
                float alpha = saturate(chips + haloShare + foamShare);
                float whole = max(alpha, 1e-3);
                half3 albedo = (ice * chips + half3(0.2, 0.5, 0.52) * haloShare + half3(0.9, 0.93, 0.95) * lerp(1.0, 0.45, sunny) * foamShare) / whole;
                float onChips = chips / whole;
                float3 lightN = normalize(lerp(float3(0.0, 1.0, 0.0), n, onChips));
                half3 colour = IceLit(p, lightN, albedo, 0.3 * haloShare / whole, 0.0, lerp(1.0, lerp(0.35, 1.0, shadow), onChips), 1.0);
                clip(alpha - 0.003);
                return half4(AiredToward(DulledFar(colour, p, 0.0), p), alpha);
            }
            ENDHLSL
        }
    }
}
