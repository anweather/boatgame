// The white water round a rock at sea (-sea-on-the-way; Rocks/SeaRockFoam.cs lays its sheet): a sheet that lies on the sea's own surface, each corner carried by the very waves the sea is
// drawn with (SeaWaves.hlsl), so it rises and falls with the swell. How far off the stone is and how high it stands under the water is read from the rock's own map (_RockPlan): foam is
// broad and torn where a swell stands high against the stone, thin where it has fallen away, white over a shelf it runs across, and is drawn out to the lee. A ring of the sheet stands up
// at the stone, where the swell throws itself up as it strikes. Where the water is torn at night it shines with the sea's own light (SeaGlow).
Shader "Boat/Sea Rock Foam"
{
    Properties
    {
        [NoScaleOffset] _RockPlan ("How far off the stone is, how high it stands", 2D) = "black" {}
        _RockLies ("Its place on the sea's sheet, its map's half side, its turn", Vector) = (0, 0, 20, 0)
        _RockTide ("The sea's height, the way of the swell, how the air shows it", Vector) = (0.5, 0, 1, 1)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-15" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ LOW_HAZE
            #pragma target 4.5
            #define AIR_LOOKS
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "../../Sea/Shaders/SeaWaves.hlsl"
            #include "../../Air/Shaders/CloudShadow.hlsl"
            #include "../../Air/Shaders/Air.hlsl"
            #include "../../World/Shaders/EffectClock.hlsl"

            TEXTURE2D(_RockPlan);
            CBUFFER_START(UnityPerMaterial)
            float4 _RockLies, _RockTide;
            CBUFFER_END
            float4 _SeaGlow, _Night;

            static const float PlanFar = 8.0, PlanLow = -1.4, PlanHigh = 2.6;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 look : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 trueWS : TEXCOORD0;
                float4 more : TEXCOORD1;
            };

            float2 Turned(float2 v, float turn)
            {
                float s = sin(turn), c = cos(turn);
                return float2(v.x * c + v.y * s, v.y * c - v.x * s);
            }

            float2 PlanAt(float2 fromRock)
            {
                float2 at = Turned(fromRock, -_RockLies.w) / (2.0 * _RockLies.z) + 0.5;
                float2 seen = SAMPLE_TEXTURE2D_LOD(_RockPlan, sampler_LinearClamp, at, 0).rg;
                return float2(seen.x * PlanFar, lerp(PlanLow, PlanHigh, seen.y));
            }

            float FoamHash(float2 p)
            {
                float3 q = frac(p.xyx * float3(0.1031, 0.1030, 0.0973));
                q += dot(q, q.yzx + 33.33);
                return frac((q.x + q.y) * q.z);
            }

            float FoamNoise(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(FoamHash(i), FoamHash(i + float2(1, 0)), f.x), lerp(FoamHash(i + float2(0, 1)), FoamHash(i + float2(1, 1)), f.x), f.y);
            }

            Varyings Vert(Attributes input)
            {
                Varyings o;
                float2 out_ = Turned(input.positionOS.xz, _RockLies.w);
                float2 rest = _RockLies.xy + out_;
                float3 offset, normal;
                float jacobian;
                SeaDisplace(rest, 1.5, offset, normal, jacobian);
                float2 toRock = -normalize(out_ + 1e-4);
                float2 plan = PlanAt(out_);
                float held = saturate(plan.x / 2.5);
                float3 middle = TransformObjectToWorld(float3(0.0, 0.0, 0.0));
                float3 p = float3(middle.x + out_.x + offset.x * held, _SeaLevel + offset.y + 0.1, middle.z + out_.y + offset.z * held);
                float swell = offset.y / max(_RockTide.x, 0.15), strikes = 0.5 + 0.5 * dot(toRock, _RockTide.yz);
                float wall = input.positionOS.y;
                float along = input.look.r;
                if (wall > 0.0)
                {
                    float own = FoamNoise(float2(along * 41.0, floor(_EffectTime * 0.12) * 7.3));
                    float burst = saturate(swell * 1.2 - 0.1) * strikes * strikes * smoothstep(0.15, 0.6, own);
                    float high = 0.3 + _RockTide.x * 4.6 * burst;
                    p.xz -= toRock * (0.1 + 0.16 * high) * wall;
                    p.y += wall * high - 0.15;
                    o.more = float4(swell, strikes, wall, burst);
                }
                else o.more = float4(swell, strikes, 0.0, 0.0);
                o.trueWS = p;
                float3 toEye = _WorldSpaceCameraPos - p;
                o.positionCS = TransformWorldToHClip(WorldBent(p) + toEye * min(0.008, 0.6 / max(length(toEye), 1.0)));
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float3 p = input.trueWS;
                float3 middle = TransformObjectToWorld(float3(0.0, 0.0, 0.0));
                float2 out_ = p.xz - middle.xz, plan = PlanAt(out_), still = out_;
                float t = _EffectTime, pixel = max(length(ddx(still)), length(ddy(still)));
                float swell = input.more.x, strikes = input.more.y, wall = input.more.z, alpha, fresh;
                float broad = FoamNoise(still / 2.6 + float2(0.06, -0.05) * t), middleSize = FoamNoise(still / 0.8 - float2(0.05, 0.08) * t + 7.0), fine = FoamNoise(still / 0.23 + 3.0);
                float near = saturate(0.35 / max(pixel, 0.01) - 0.3);
                float bubbles = FoamNoise(still / 0.07 + 11.0), nearer = saturate(0.1 / max(pixel, 0.003) - 0.3);
                float torn = 0.36 * broad + 0.3 * middleSize + 0.22 * lerp(0.5, fine, near) + 0.12 * lerp(0.5, bubbles, nearer);
                if (wall > 0.0)
                {
                    float burst = input.more.w;
                    float2 round_ = float2(dot(still, float2(0.8, 0.6)), dot(still, float2(-0.6, 0.8)));
                    float great = FoamNoise(float2(round_.x / 0.6 + round_.y, p.y / 0.8 - t * 1.4));
                    float lesser = FoamNoise(float2(round_.y / 0.27 - round_.x, p.y / 0.35 - t * 2.1));
                    float least = FoamNoise(float2((round_.x + round_.y) / 0.11, p.y / 0.13 - t * 3.0));
                    float rags = 0.42 * great + 0.34 * lesser + 0.24 * least;
                    alpha = smoothstep(0.3 + 0.5 * wall, 0.62 + 0.45 * wall, rags + 0.25 * burst) * saturate(burst * 3.0) * saturate((1.0 - wall) * 3.0) * 0.85;
                    fresh = burst;
                }
                else
                {
                    float stands = p.y - _SeaLevel - plan.y, over = plan.x <= 0.02 ? 1.0 : 0.0;
                    float wash = saturate(0.55 + 0.4 * swell), lee = saturate(1.0 - strikes);
                    float reach = 1.3 + (3.6 + 2.0 * lee) * wash * wash * min(1.6, 0.6 + _RockTide.x);
                    float close = 1.0 - saturate(plan.x / reach), trail = (1.0 - saturate(plan.x / 7.0)) * (0.2 + 0.26 * lee) * (0.6 + 0.6 * wash);
                    float runs = over * saturate(1.25 - stands / 0.9) * step(0.0, stands);
                    float cover = max(max(sqrt(close) * (0.56 + 0.38 * wash), trail), (0.62 + 0.3 * wash) * runs);
                    float thin = step(0.0, stands) * saturate(1.0 - stands / 0.75);
                    cover = max(cover, 0.8 * thin);
                    float cut = 1.0 - cover;
                    alpha = smoothstep(cut - 0.02, cut + 0.34, torn) * saturate(cover * 3.0);
                    float veins = 1.0 - abs(2.0 * FoamNoise(still / 1.1 + 0.4 * middleSize + float2(-0.03, 0.05) * t) - 1.0);
                    alpha = max(alpha, 0.55 * smoothstep(0.86, 0.97, veins) * near * saturate(cover * 2.2));
                    alpha *= saturate((PlanFar - 0.6 - plan.x) / 1.5) * 0.94;
                    fresh = saturate(close * (0.22 + wash * wash * (0.4 + 0.9 * strikes)) + max(runs * 0.7, 0.4 * thin));
                }
                clip(alpha - 0.01);
                Light light = GetMainLight();
                half3 sky = SampleSH(float3(0.0, 1.0, 0.0));
                half3 colour = half3(0.9, 0.94, 0.95) * (0.55 + 0.62 * torn) * (light.color * (saturate(light.direction.y) * 0.75 + 0.12) * CloudShadow(p.xz) + sky);
                float moon = saturate(2.0 * (1.0 - _Night.y)), dark = _SeaGlow.x * _Night.x * _Night.x * (1.0 - _SeaGlow.y * moon);
                colour += half3(0.012, 0.27, 0.95) * (0.9 * dark * fresh * (0.25 + 0.75 * fresh) * (0.4 + 1.2 * torn));
                return half4(AiredToward(DulledFar(colour, p, 0.0), p), alpha);
            }
            ENDHLSL
        }
    }
}
