// A great whale (#1502; Whales draws her, WhaleSkin.hlsl hangs her on her backbone): slate dark above and torn into white beneath, her throat pleated, knobs on her head,
// barnacles at her chin and the edges of her flippers and tail, old scars, and beneath her tail a white pattern that is hers alone (_WhaleMore.y). Out of the water she is
// wet: the sky and the sun lie on her in long wavering streaks and the water runs down her; under it the light's net moves over her back and the sea itself (Sea.shader,
// which sees her through its water) takes her colours. Her eye turns to whoever watches (_WhaleSees).
Shader "Boat/Whale"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }

        HLSLINCLUDE
        #define _MAIN_LIGHT_SHADOWS_CASCADE 1
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "../../Air/Shaders/Air.hlsl"
        #include "../../World/Shaders/EffectClock.hlsl"
        #include "WhaleSkin.hlsl"

        struct Attributes
        {
            float3 positionOS : POSITION;
            float3 normalOS : NORMAL;
            float2 uv : TEXCOORD0;
        };

        struct Varyings
        {
            float4 positionCS : SV_POSITION;
            float3 world : TEXCOORD0;
            float3 normal : TEXCOORD1;
            float3 own : TEXCOORD2;
            float2 part : TEXCOORD3;
        };

        Varyings Vert(Attributes input)
        {
            Varyings o;
            WhalePoint p = WhaleHung(input.positionOS, input.normalOS, input.uv);
            o.positionCS = BentClip(p.world);
            o.world = p.world;
            o.normal = p.normal;
            o.own = input.positionOS;
            o.part = input.uv;
            return o;
        }

        half4 FragDepth(Varyings input) : SV_Target
        {
            return input.positionCS.z;
        }

        half4 FragDepthNormals(Varyings input) : SV_Target
        {
            return half4(normalize(input.normal), 0.0);
        }
        ENDHLSL

        Pass
        {
            Name "Whale"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ LOW_HAZE
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BLENDING
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BOX_PROJECTION

            static const float3 WhaleSlate = float3(0.021, 0.025, 0.030), WhaleWhite = float3(0.42, 0.43, 0.41), WhaleShell = float3(0.30, 0.28, 0.23), WhaleScar = float3(0.17, 0.18, 0.18);

            float WhaleHash(float3 p)
            {
                p = frac(p * float3(0.1031, 0.1030, 0.0973));
                p += dot(p, p.yzx + 33.33);
                return frac((p.x + p.y) * p.z);
            }

            float WhaleNoise(float3 p)
            {
                float3 i = floor(p), f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                float a = lerp(lerp(WhaleHash(i), WhaleHash(i + float3(1, 0, 0)), f.x), lerp(WhaleHash(i + float3(0, 1, 0)), WhaleHash(i + float3(1, 1, 0)), f.x), f.y);
                float b = lerp(lerp(WhaleHash(i + float3(0, 0, 1)), WhaleHash(i + float3(1, 0, 1)), f.x), lerp(WhaleHash(i + float3(0, 1, 1)), WhaleHash(i + float3(1, 1, 1)), f.x), f.y);
                return lerp(a, b, f.z);
            }

            float WhaleKnobs(float3 p, float cell, float share, float round_, out float3 toward)
            {
                float3 at = p / cell, base = floor(at);
                float best = 9.0;
                toward = 0.0;
                [loop] for (int k = 0; k < 8; k++)
                {
                    float3 c = floor(at - 0.5) + float3(k & 1, (k >> 1) & 1, k >> 2);
                    if (WhaleHash(c + 7.7) > share) continue;
                    float3 q = c + 0.25 + 0.5 * float3(WhaleHash(c), WhaleHash(c + 3.1), WhaleHash(c + 5.3));
                    float d = length(at - q) / (round_ * (0.6 + 0.8 * WhaleHash(c + 9.1)));
                    if (d >= best) continue;
                    best = d;
                    toward = at - q;
                }
                return best;
            }

            float WhaleRake(float3 p, float own)
            {
                float marks = 0.0;
                [loop] for (int k = 0; k < 7; k++)
                {
                    float3 r = float3(WhaleHash(float3(own, k, 1.0)), WhaleHash(float3(own, k, 2.0)), WhaleHash(float3(own, k, 3.0)));
                    float3 at = float3((r.x - 0.5) * 2.4, 0.2 + 0.9 * r.y, 2.0 + 10.0 * r.z);
                    float turn = r.x * 6.28;
                    float2 way = float2(cos(turn), sin(turn));
                    float2 d = float2(p.x + p.y * 0.6 - at.x, p.z - at.z);
                    float along = dot(d, way), across = dot(d, float2(-way.y, way.x)) + 0.12 * along * along * (r.y - 0.5);
                    float long_ = 0.35 + 1.1 * r.y;
                    if (abs(along) > long_) continue;
                    float teeth = k < 3 ? abs(frac(across / 0.055) - 0.5) * 0.055 + (abs(across) > 0.14 ? 1.0 : 0.0) : abs(across);
                    marks = max(marks, (1.0 - smoothstep(0.004, 0.013, teeth)) * smoothstep(long_, long_ * 0.6, abs(along)));
                }
                return marks;
            }

            float NetTurns(float rate)
            {
                return 10.0 * EffectTurns(rate * 0.1);
            }

            float LightNet(float2 xz, float time)
            {
                float2 a = xz * 0.62 + float2(NetTurns(0.31), -NetTurns(0.17)) * time, b = float2(xz.y, -xz.x) * 0.83 + float2(-NetTurns(0.23), NetTurns(0.29)) * time;
                float2 bent = float2(sin(a.y * 2.1 + time * EffectTurns(0.9)) + sin(b.x * 1.3), sin(a.x * 1.9 - time * EffectTurns(0.8)) + sin(b.y * 1.7)) * 0.42;
                a += bent;
                b += bent.yx * 0.7;
                float one = 1.0 - abs(sin(a.x * 2.6) * sin(a.y * 2.6 + a.x)), two = 1.0 - abs(sin(b.x * 3.1 + b.y) * sin(b.y * 2.7));
                return pow(saturate(one * two), 5.0);
            }

            half4 Frag(Varyings input, bool front : SV_IsFrontFace) : SV_Target
            {
                float3 p = input.own, world = input.world, n = normalize(input.normal);
                float3 v = normalize(_WorldSpaceCameraPos - world);
                if (dot(n, v) < 0.0 && !front) n = -n;
                float away = length(_WorldSpaceCameraPos - world), own = _WhaleMore.y, near = saturate(1.5 - away / 40.0), finer = saturate(1.4 - away / 16.0);
                int part = (int)(input.part.x + 0.5);
                float mottle = WhaleNoise(p * 1.1 + own), fine = WhaleNoise(p * 5.3 + own), grain = WhaleNoise(p * 23.0);
                float under = 0.0, shells = 0.0, ridge = 0.0;
                float3 bump = 0.0;
                float underside = -dot(n, _WhaleUp[part == 3 ? 12 : 4].xyz);
                [branch] if (part == 0)
                {
                    float edge = lerp(-0.72, -0.95, smoothstep(5.0, 9.0, p.z)) - 1.4 * smoothstep(9.0, 12.5, p.z) + (WhaleHash(float3(own, 3.0, 1.0)) - 0.5) * 0.35;
                    under = 1.0 - smoothstep(-0.08, 0.08, p.y - edge + (mottle - 0.5) * 0.9 + (fine - 0.5) * 0.35);
                    float throat = (1.0 - smoothstep(-0.42, -0.3, p.y + 0.05 * p.z)) * smoothstep(0.35, 0.9, p.z) * (1.0 - smoothstep(6.6, 7.8, p.z));
                    float pleat = atan2(p.x, -p.y) * 15.0;
                    ridge = throat * near;
                    bump += float3(cos(pleat) * 0.5 * ridge, 0.0, 0.0);
                    under *= 1.0 - 0.45 * ridge * smoothstep(0.2, 0.9, 0.5 - 0.5 * sin(pleat));
                    float jaw = abs(p.y - (-0.16 - 0.055 * p.z - 0.3 * smoothstep(2.6, 3.5, p.z))), jawed = (1.0 - smoothstep(0.012, 0.045, jaw)) * step(p.z, 3.45) * step(0.1, p.z);
                    ridge += jawed * 0.8;
                    float3 toward;
                    float knob = WhaleKnobs(p, 0.42, 0.62, 0.17, toward), headed = (1.0 - smoothstep(2.3, 3.0, p.z)) * step(-0.75, p.y);
                    if (knob < 1.0) bump += toward * 2.6 * headed * near;
                    shells = headed * (1.0 - smoothstep(0.35, 0.6, knob)) * step(0.5, WhaleHash(floor(p / 0.42))) * 0.5;
                    float chin = (1.0 - smoothstep(0.7, 1.7, p.z)) * smoothstep(-0.05, -0.3, p.y);
                    float shell = WhaleKnobs(p, 0.06, 0.75 * saturate(chin * 1.2 + mottle - 0.6), 0.42, toward);
                    if (shell < 1.0) bump += toward * 2.2 * finer;
                    shells = max(shells, 1.0 - smoothstep(0.7, 1.0, shell));
                    float hole = length(float2(abs(p.x) - 0.075 - 0.09 * (p.z - 2.45), (p.z - 2.62) * 0.42)) + step(p.y, 0.3);
                    ridge += (1.0 - smoothstep(0.03, 0.075, hole)) * lerp(0.95, 0.35, _WhaleBody.y);
                }
                else if (part < 3)
                {
                    float white = WhaleHash(float3(own, 5.0, 2.0));
                    under = saturate(step(0.0, underside) + smoothstep(0.85, 0.75, white + (mottle - 0.5) * 0.8 + 0.5 * (1.0 - input.part.y)));
                    float3 toward;
                    float shell = WhaleKnobs(p, 0.09, 0.5 * step(p.z, 0.0) * smoothstep(0.3, 0.8, input.part.y), 0.4, toward);
                    shells = 1.0 - smoothstep(0.7, 1.0, shell);
                }
                else if (part == 3)
                {
                    float across = p.x / 2.45, back = p.z - 14.2;
                    float field = WhaleNoise(float3(across * 3.1 + own, back * 2.7, own * 1.7)) * 0.65 + WhaleNoise(float3(across * 8.0, back * 7.0, own)) * 0.35;
                    float centre = exp(-across * across * 18.0) * 0.35, white = lerp(0.36, 0.66, WhaleHash(float3(own, 6.0, 4.0)));
                    under = step(0.0, underside) * smoothstep(-0.03, 0.03, field - white + 0.16 * abs(across) - centre) * (1.0 - smoothstep(0.86, 0.95, abs(across)));
                    float3 toward;
                    shells = 0.7 * (1.0 - smoothstep(0.7, 1.0, WhaleKnobs(p, 0.09, 0.45 * smoothstep(0.8, 1.0, abs(across)), 0.4, toward)));
                }
                float3 skin = lerp(WhaleSlate * (0.75 + 0.5 * mottle), WhaleWhite * (0.72 + 0.4 * fine), under);
                skin = lerp(skin, WhaleScar, WhaleRake(p, own) * near * (part == 0 ? 0.75 : 0.0));
                skin *= (0.9 + 0.2 * grain * finer) * (1.0 - 0.75 * saturate(ridge));
                skin = lerp(skin, WhaleShell * (0.7 + 0.6 * grain), shells * 0.85);
                float eyed = 0.0;
                if (part == 4)
                {
                    float3 middle = float3(input.part.y * 1.2, -0.3, 3.45);
                    float3 at, right, up, along;
                    WhaleFrame(middle.z, at, right, up, along);
                    float3 outward = right * input.part.y, looks = normalize(lerp(outward, _WhaleSees.xyz, 0.55 * _WhaleSees.w));
                    float pupil = dot(n, looks);
                    skin = lerp(float3(0.16, 0.15, 0.14), float3(0.12, 0.06, 0.025), smoothstep(0.78, 0.84, pupil));
                    skin = lerp(skin, 0.002, smoothstep(0.925, 0.945, pupil));
                    eyed = 1.0;
                }
                else if (part == 0)
                {
                    float lid = length(float2(p.z - 3.45, (p.y + 0.3) * 1.35));
                    skin = lerp(skin, WhaleScar * 0.75, (1.0 - smoothstep(0.3, 0.62, lid)) * 0.8);
                    skin = lerp(skin, WhaleSlate * 0.4, 1.0 - smoothstep(0.13, 0.22, lid));
                    float fold = (1.0 - smoothstep(0.012, 0.03, abs(lid - 0.19))) + (1.0 - smoothstep(0.012, 0.03, abs(lid - 0.27)));
                    skin *= 1.0 + 0.9 * fold * finer;
                }

                float3 bumped = _WhaleAlong[4].xyz * -bump.z + _WhaleUp[4].xyz * bump.y + cross(_WhaleUp[4].xyz, _WhaleAlong[4].xyz) * bump.x;
                float sea = _WhaleMore.w, wet = smoothstep(-0.05, 0.12, world.y - sea);
                float2 runs = float2(p.z * 2.3 + 0.9 * sin(p.y * 2.0 + mottle * 5.0) + mottle * 2.0, p.y * 1.3 + fine * 0.8 + _EffectTime * 0.7);
                float film = WhaleNoise(float3(runs, own)), film2 = WhaleNoise(float3(runs * float2(2.7, 1.4) + 5.0, own));
                bumped += (cross(_WhaleUp[5].xyz, _WhaleAlong[5].xyz) * (film - 0.5) + _WhaleAlong[5].xyz * (film2 - 0.5)) * 0.2 * wet * near;
                n = normalize(n + bumped * 0.6);
                Light light = GetMainLight(TransformWorldToShadowCoord(world));
                half3 sun = light.color * light.shadowAttenuation;
                float nl = saturate(dot(n, light.direction)), deep = max(sea - world.y, 0.0);
                float2 slant = world.xz + light.direction.xz * (deep / max(light.direction.y, 0.25)) * 0.75;
                float net = LightNet(slant, _EffectTime) * saturate(deep * 1.6) * exp(-deep / 9.0) * saturate(light.direction.y * 2.5);
                half3 lit = SampleSH(n) + sun * nl * lerp(1.0, 0.7 + 3.4 * net, 1.0 - wet);
                half3 color = skin * lerp(lerp(2.4, 0.85, saturate(dot(skin, 1.1))), 1.0, wet) * lit;
                float nv = saturate(dot(n, v)), rough = lerp(0.24, 0.42, shells) * lerp(1.15, 0.75, film) * (eyed > 0.5 ? 0.3 : 1.0);
                float glaze = 0.03 + 0.97 * pow(1.0 - nv, 5.0) * (1.0 - 0.55 * rough);
                half3 sky = GlossyEnvironmentReflection(reflect(-v, n), world, rough, 1.0, GetNormalizedScreenSpaceUV(input.positionCS));
                float3 h = normalize(v + light.direction);
                float a2 = pow(rough, 4.0), nh = saturate(dot(n, h)), d = nh * nh * (a2 - 1.0) + 1.0;
                half3 spark = sun * min(a2 / (3.14159 * d * d) * 0.25 * glaze * nl * 4.0, 14.0);
                float shines = max(wet, eyed * 0.35);
                color = lerp(color, color * (1.0 - glaze) + sky * glaze + spark, shines);
                color += wet * near * 0.55 * smoothstep(0.74, 0.86, film2) * smoothstep(0.5, 0.75, film) * exp(-max(world.y - sea, 0.0) * 1.3) * (SampleSH(float3(0, 1, 0)) + sun * 0.4) * 0.6;
                return half4(AiredByAt(color, world), 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            Cull Off
            ColorMask R

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment FragDepth
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment FragDepthNormals
            ENDHLSL
        }
    }
}
