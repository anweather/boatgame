// An island's run-off after rain (#1748, LandPlan/RunOffShape.cs, whose rows say how much runs now): thin white falls in the gullies of its cliffs,
// each a ribbon turned to the eye that runs down in strands, wider where water has joined it, never thinner on the screen than a dot but fainter
// instead, blown off the rock and coming apart in the wind the longer it has fallen; and its streams, brown and quick, as high as they stand now,
// torn white where they are steep. Both are lit by the sky and by the sun as it stands to their slope, so they are dull in the shade and dark at
// night. One mesh, one draw, no texture.
Shader "Boat/Run Off"
{
    SubShader
    {
        Tags { "Queue" = "Transparent-5" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #define AIR_LOOKS
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "../../Air/Shaders/Air.hlsl"

            struct Attributes { float4 positionOS : POSITION; float3 way : NORMAL; float4 corner : TEXCOORD0; float4 more : TEXCOORD1; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 world : TEXCOORD0; float4 corner : TEXCOORD1; float4 own : TEXCOORD2; float3 facing : TEXCOORD3; };

            static const float Takes = 0.3, HoldsLeast = 7.0, HoldsMore = 7.5, Pulls = 0.7, PullsMore = 0.006, LeastDots = 0.75;

            float4 _RunOff[108];
            float4 _RunOffWind;
            float _RunOffSpan;

            float Hash(float2 p) { p = frac(p * float2(0.1031, 0.1030)); p += dot(p, p.yx + 33.33); return frac((p.x + p.y) * p.y); }

            float Noise(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), f.x), lerp(Hash(i + float2(0, 1)), Hash(i + 1.0), f.x), f.y);
            }

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float3 at = TransformObjectToWorld(v.positionOS.xyz);
                float4 row = _RunOff[(int)(v.more.x + 0.5)];
                float dots = 1.0;
                o.corner = v.corner;
                [branch] if (v.corner.w < 0.5)
                {
                    float3 wind = float3(_RunOffWind.x, 0.0, _RunOffWind.y);
                    wind -= v.way * min(0.0, dot(wind, v.way));
                    float age = v.corner.z, heavy = 1.0 + 0.45 * row.y, blows = length(wind.xz) / heavy;
                    float3 carried = wind * ((age - (1.0 - exp(-Takes * age)) / Takes) * 0.55 / heavy);
                    at += carried + v.way * (0.35 * length(carried));
                    at.xz += float2(-v.way.z, v.way.x) * (0.05 * age * sin(1.3 * _RunOffWind.w + 9.0 * v.more.z - 0.12 * v.corner.y));
                    float halfWide = 0.5 * row.y * (0.45 + 0.55 * sqrt(v.more.y)) * (1.0 + 0.015 * age * blows), away = length(at - _WorldSpaceCameraPos);
                    float uneven = Noise(float2(0.06 * v.corner.y, 53.0 * v.more.z)), lands = smoothstep(0.9, 1.0, v.more.y);
                    halfWide *= (0.55 + 0.95 * uneven) * (1.0 + 2.2 * lands);
                    float drawn = max(halfWide, LeastDots * _RunOffSpan * away);
                    dots = pow(halfWide / drawn, 0.7);
                    float holds = HoldsLeast + HoldsMore * row.y, left = 1.0 - saturate(((2.0 + blows * heavy) * age - 0.3 * holds) / (1.4 * holds));
                    float3 across = normalize(cross(float3(0.0, 1.0, 0.0), _WorldSpaceCameraPos - at));
                    at += across * (v.corner.x * drawn);
                    at += normalize(_WorldSpaceCameraPos - at) * min(Pulls + PullsMore * away, 0.5 * away);
                    o.own = float4(row.x * dots * saturate(v.more.y * 12.0) * (1.0 - 0.45 * lands), left, halfWide, v.more.z);
                    o.facing = normalize(v.way + float3(0.0, 0.35, 0.0));
                }
                else
                {
                    float stands = row.y * smoothstep(0.0, 0.25, row.x), halfWide = v.more.w * (0.7 + 0.6 * saturate(row.y)) * (0.8 + 0.4 * Noise(float2(0.09 * v.corner.y, 5.0 * v.corner.x)));
                    at += v.way * (v.corner.x * halfWide);
                    at.y += 0.06 + stands;
                    float away = length(at - _WorldSpaceCameraPos);
                    at += normalize(_WorldSpaceCameraPos - at) * min(0.0035 * away, 0.5 * away);
                    o.own = float4(row.x, row.z, halfWide, v.more.z);
                    o.facing = float3(0.0, 1.0, 0.0);
                }
                o.world = at;
                o.positionCS = TransformWorldToHClip(WorldBent(at));
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float clock = _RunOffWind.w, thick, sheen = 0.0;
                half3 water;
                float footprint = max(length(fwidth(i.world)), 1e-3);
                [branch] if (i.corner.w < 0.5)
                {
                    float age = i.corner.z, across = i.corner.x * i.own.z, run = i.corner.y - 6.0 * clock, fine = saturate(1.3 - 0.5 * footprint);
                    float strands = 0.55 * Noise(float2(1.7 * across + 40.0 * i.own.w, 0.11 * run)) + 0.45 * Noise(float2(4.3 * across, 0.37 * run + 11.0 * i.own.w));
                    float torn = lerp(0.1, 0.62, 1.0 - i.own.y * exp2(-0.05 * age));
                    float shreds = lerp(1.0 - 0.8 * torn, smoothstep(torn, torn + 0.32, strands), fine);
                    float2 gaps = float2(23.0 * i.own.w, 0.045 * i.corner.y - 0.12 * clock), small = float2(71.0 * i.own.w, 0.16 * i.corner.y - 0.5 * clock);
                    float broken = lerp(0.8, smoothstep(0.2, 0.6, 0.65 * Noise(gaps) + 0.35 * Noise(small)), 0.8 - 0.45 * i.own.y);
                    float body = lerp(1.0 - 0.35 * i.corner.x * i.corner.x, 1.0 - i.corner.x * i.corner.x, fine);
                    thick = 0.96 * i.own.x * shreds * broken * body * saturate(2.2 * i.own.y);
                    water = half3(0.95, 0.97, 0.98);
                }
                else
                {
                    float along = i.corner.y - i.own.y * clock, across = i.corner.x * i.own.z, steep = i.corner.z, fine = saturate(1.4 - 2.2 * footprint);
                    float ripple = 0.6 * Noise(float2(1.9 * across, 0.5 * along)) + 0.4 * Noise(float2(5.1 * across, 1.7 * along));
                    float edge = 1.0 - abs(i.corner.x) - 0.26 * Noise(float2(0.55 * i.corner.y, 3.0 * sign(i.corner.x))) - 0.1 * Noise(float2(2.3 * i.corner.y, 7.0 * sign(i.corner.x)));
                    float foamy = saturate(3.0 * steep), foam = smoothstep(0.62 - 0.4 * foamy, 0.9 - 0.25 * foamy, lerp(0.55, ripple, fine)) * saturate(0.35 + 4.0 * steep) * saturate(0.5 * i.own.y);
                    water = lerp(half3(0.21, 0.12, 0.05) * (0.45 + 1.1 * lerp(0.5, ripple, fine)) * (1.25 - 0.5 * saturate(edge)), half3(0.72, 0.66, 0.56), saturate(0.8 * foam + 0.5 * (1.0 - smoothstep(0.03, 0.16, edge)) * lerp(0.6, ripple, fine)));
                    float down = saturate(normalize(_WorldSpaceCameraPos - i.world).y);
                    sheen = (0.03 + 0.4 * pow(1.0 - down, 4.0)) * smoothstep(0.35, 0.75, lerp(0.5, ripple, fine)) * 1.6 * (1.0 - foam);
                    thick = i.own.x * saturate(edge * 9.0) * 0.95 * (1.0 - smoothstep(0.35, 0.8, steep));
                }
                Light light = GetMainLight();
                float sunlit = saturate(0.25 + 0.75 * dot(i.facing, light.direction)) * saturate(light.direction.y * 8.0);
                half3 sky = SampleSH(half3(0, 1, 0)), lit = lerp(water * (sky + light.color * (0.68 * sunlit)), sky, sheen);
                return half4(Aired(lit, i.world), saturate(thick));
            }
            ENDHLSL
        }
    }
}
