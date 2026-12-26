// The water's own small waves round the view (Wake.cs, D12): ripples that hulls, oar blades and
// things falling in push into the sea, kept in a texture that follows the camera. For looks only:
// they never move a boat (D3).
//   The wake texture: r height (m), g the height a step ago, b foam, a how much of the water a body
//   took up a step ago.
//   The bodies texture (drawn fresh each frame, from above): r how much of the water a body takes up
//   (0 none .. 1 a hand's width under), g a splash's push down (m).
Shader "Hidden/Boat/Wake"
{
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        ZTest Always
        ZWrite Off
        Cull Off

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "SeaWaves.hlsl"
        #include "WakeLaid.hlsl"

        float4 _WakeRect;

        float4 Clip(float2 uv)
        {
            float2 c = uv * 2.0 - 1.0;
            #if UNITY_UV_STARTS_AT_TOP
            c.y = -c.y;
            #endif
            return float4(c, 0.5, 1.0);
        }
        ENDHLSL

        Pass
        {
            Name "Step"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            TEXTURE2D(_WakePrev);
            TEXTURE2D(_WakeBodies);
            TEXTURE2D(_WakeBurstPrev);
            float4 _WakeStep3;
            float4 _WakeStep;
            float4 _WakeStep2;

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings Vert(uint id : SV_VertexID)
            {
                Varyings o;
                o.uv = float2((id << 1) & 2, id & 2);
                o.positionCS = Clip(o.uv);
                return o;
            }

            static const float FoamSpreads = 0.03;

            float2 HeightAndFoam(float2 uv)
            {
                return SAMPLE_TEXTURE2D_LOD(_WakePrev, sampler_PointClamp, uv, 0).rb;
            }

            float Pushed(float2 uv, float2 before, float2 off)
            {
                return abs(SAMPLE_TEXTURE2D_LOD(_WakeBodies, sampler_PointClamp, uv + off, 0).r - SAMPLE_TEXTURE2D_LOD(_WakePrev, sampler_PointClamp, before + off, 0).a);
            }

            struct Stepped
            {
                float4 wake : SV_Target0;
                float2 burst : SV_Target1;
            };

            Stepped Frag(Varyings input)
            {
                float2 pu = input.uv + _WakeStep.xy;
                bool had = all(pu > 0.0) && all(pu < 1.0);
                float4 p = had ? SAMPLE_TEXTURE2D_LOD(_WakePrev, sampler_PointClamp, pu, 0) : 0.0;
                float2 burstWas = had ? SAMPLE_TEXTURE2D_LOD(_WakeBurstPrev, sampler_PointClamp, pu, 0).rg : 0.0;
                float t = _WakeStep2.x;
                float2 around = had ? HeightAndFoam(pu + float2(t, 0)) + HeightAndFoam(pu - float2(t, 0)) + HeightAndFoam(pu + float2(0, t)) + HeightAndFoam(pu - float2(0, t)) : 0.0;
                float h = p.r + (p.r - p.g) * (1.0 - _WakeStep.w) + _WakeStep.z * (around.x - 4.0 * p.r);

                float4 body = SAMPLE_TEXTURE2D_LOD(_WakeBodies, sampler_PointClamp, input.uv, 0);
                float change = had ? body.r - p.a : 0.0;
                h += _WakeStep2.y * change - body.g * _WakeStep2.w;
                h *= 1.0 - 0.3 * body.r;
                float2 e = min(input.uv, 1.0 - input.uv);
                h *= saturate(min(e.x, e.y) / (12.0 * t));

                h = clamp(h, -0.2, 0.2);
                float churnedIn = saturate((abs(change) - 0.1) * 0.15);
                float foam = lerp(p.b, 0.25 * around.y, FoamSpreads) * _WakeStep2.z + churnedIn * body.a;
                foam = max(foam, body.b);
                float burst = burstWas.x * _WakeStep3.x + churnedIn * (1.0 - body.a) + saturate((abs(h) - 0.15) * 4.0) * 0.015 + body.g * _WakeStep2.w * 4.0;
                Stepped o;
                o.wake = float4(h, p.r, saturate(foam), body.r);
                float stirred = 0.0;
                [branch] if (_WakeStep3.z > 0.0)
                {
                    float2 wide = float2(2.0 * t, 0.0);
                    float spread = had ? SAMPLE_TEXTURE2D_LOD(_WakeBurstPrev, sampler_PointClamp, pu + wide, 0).g
                        + SAMPLE_TEXTURE2D_LOD(_WakeBurstPrev, sampler_PointClamp, pu - wide, 0).g
                        + SAMPLE_TEXTURE2D_LOD(_WakeBurstPrev, sampler_PointClamp, pu + wide.yx, 0).g
                        + SAMPLE_TEXTURE2D_LOD(_WakeBurstPrev, sampler_PointClamp, pu - wide.yx, 0).g : 0.0;
                    float beside = had ? max(max(Pushed(input.uv, pu, 1.5 * wide), Pushed(input.uv, pu, -1.5 * wide)),
                        max(Pushed(input.uv, pu, 1.5 * wide.yx), Pushed(input.uv, pu, -1.5 * wide.yx))) : 0.0;
                    float torn = 0.7 * saturate(sqrt(max(abs(change), 0.7 * beside)) - 0.12) + saturate((abs(h) - 0.06) * 8.0) * 0.045 + body.g * _WakeStep2.w * 6.0;
                    stirred = lerp(burstWas.y, 0.25 * spread, 0.12) * _WakeStep3.y + torn * _WakeStep3.z;
                }
                o.burst = saturate(float2(burst, stirred));
                return o;
            }
            ENDHLSL
        }

        Pass
        {
            Name "Body"
            BlendOp Max
            Blend One One
            ColorMask RBA
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            float _WakeChurn;
            float _WakeBody;
            float _WakeLasts;
            float4 _WakeHull;
            float4 _WakeHullWay;

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float below : TEXCOORD0;
                float2 fromHull : TEXCOORD1;
            };

            Varyings Vert(float3 positionOS : POSITION)
            {
                Varyings o;
                float3 world = TransformObjectToWorld(positionOS);
                float3 offset, n;
                float jacobian;
                SeaDisplace(world.xz - _SeaOrigin.xy, 1.0, offset, n, jacobian);
                o.below = _SeaLevel + offset.y - world.y;
                o.fromHull = world.xz - _WakeHull.xy;
                o.positionCS = Clip((world.xz - _WakeRect.xy) * _WakeRect.z);
                return o;
            }

            float4 Frag(Varyings input) : SV_Target
            {
                float under = saturate(input.below * 6.0);
                float churned = 0.0;
                [branch] if (_WakeChurn > 0.0)
                    churned = under * _WakeChurn * WakeLaid(dot(input.fromHull, float2(_WakeHullWay.y, -_WakeHullWay.x)), dot(input.fromHull, _WakeHullWay.xy) + _WakeHull.w, _WakeHull.z);
                return float4(under * _WakeBody, 0, churned, under * _WakeLasts);
            }
            ENDHLSL
        }

        Pass
        {
            Name "Splash"
            Blend One One
            ColorMask G
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            float _WakeSplash;

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings Vert(float3 positionOS : POSITION, float2 uv : TEXCOORD0)
            {
                Varyings o;
                float3 world = TransformObjectToWorld(positionOS);
                o.positionCS = Clip((world.xz - _WakeRect.xy) * _WakeRect.z);
                o.uv = uv;
                return o;
            }

            float4 Frag(Varyings input) : SV_Target
            {
                float r = saturate(1.0 - dot(input.uv - 0.5, input.uv - 0.5) * 4.0);
                return float4(0, _WakeSplash * r * r, 0, 0);
            }
            ENDHLSL
        }
    }
}
