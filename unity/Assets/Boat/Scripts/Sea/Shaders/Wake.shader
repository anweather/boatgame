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

        float4 _WakeRect; // the square's corner x, z; 1 / its side; 1 when there is one

        // A place in the square (0..1) to clip space, so that a texel drawn at uv is read back at uv.
        float4 Clip(float2 uv)
        {
            float2 c = uv * 2.0 - 1.0;
            #if UNITY_UV_STARTS_AT_TOP
            c.y = -c.y;
            #endif
            return float4(c, 0.5, 1.0);
        }
        ENDHLSL

        // 0: a step of the ripples.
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
            float4 _WakeStep; // how far the square moved (uv); (speed dt / texel)^2; damping a step
            float4 _WakeStep2; // a texel (uv); a body's push (m); how much foam is kept a step; 1 on a frame's first step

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

            float Height(float2 uv)
            {
                return SAMPLE_TEXTURE2D_LOD(_WakePrev, sampler_PointClamp, uv, 0).r;
            }

            struct Stepped
            {
                float4 wake : SV_Target0;
                float burst : SV_Target1;
            };

            Stepped Frag(Varyings input)
            {
                // Where this water was in the texture before the square moved.
                float2 pu = input.uv + _WakeStep.xy;
                bool had = all(pu > 0.0) && all(pu < 1.0);
                float4 p = had ? SAMPLE_TEXTURE2D_LOD(_WakePrev, sampler_PointClamp, pu, 0) : 0.0;
                float burstWas = had ? SAMPLE_TEXTURE2D_LOD(_WakeBurstPrev, sampler_PointClamp, pu, 0).r : 0.0;
                float t = _WakeStep2.x;
                float around = had ? Height(pu + float2(t, 0)) + Height(pu - float2(t, 0)) + Height(pu + float2(0, t)) + Height(pu - float2(0, t)) : 0.0;
                // The wave equation: the height carries on as it was going, pulled toward its neighbours'.
                float h = p.r + (p.r - p.g) * (1.0 - _WakeStep.w) + _WakeStep.z * (around - 4.0 * p.r);

                float4 body = SAMPLE_TEXTURE2D_LOD(_WakeBodies, sampler_PointClamp, input.uv, 0);
                // A body coming into the water heaps it up; one leaving lets it fall; a splash knocks it down.
                float change = had ? body.r - p.a : 0.0;
                h += _WakeStep2.y * change - body.g * _WakeStep2.w;
                // Under a body the water is held; at the square's edge the ripples die out.
                h *= 1.0 - 0.3 * body.r;
                float2 e = min(input.uv, 1.0 - input.uv);
                h *= saturate(min(e.x, e.y) / (12.0 * t));

                // Foam where a body churns the water and where the ripples are steep; it fades.
                // (The height is kept within a hand's breadth or two: a thin deep body would else throw up a wall.)
                h = clamp(h, -0.2, 0.2);
                float churnedIn = saturate((abs(change) - 0.1) * 0.15);
                float foam = p.b * _WakeStep2.z + churnedIn * body.a;
                foam = max(foam, body.b);
                float burst = burstWas * _WakeStep3.x + churnedIn * (1.0 - body.a) + saturate((abs(h) - 0.15) * 4.0) * 0.015 + body.g * _WakeStep2.w * 4.0;
                Stepped o;
                o.wake = float4(h, p.r, saturate(foam), body.r);
                o.burst = saturate(burst);
                return o;
            }
            ENDHLSL
        }

        // 1: a body from above: how far under the sea's surface it reaches.
        Pass
        {
            Name "Body"
            BlendOp Max
            Blend One One
            ColorMask RBA
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            float _WakeChurn; // how white a hull leaves the water it passes over (by its speed)
            float _WakeBody; // how much of the water this body counts for (a hull 1, a thin blade less)
            float _WakeLasts;

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float below : TEXCOORD0;
            };

            Varyings Vert(float3 positionOS : POSITION)
            {
                Varyings o;
                float3 world = TransformObjectToWorld(positionOS);
                float3 offset, n;
                float jacobian;
                // The sea's height here (the waves' sideways push left out: near enough for a waterline).
                SeaDisplace(world.xz - _SeaOrigin.xy, 1.0, offset, n, jacobian);
                o.below = _SeaLevel + offset.y - world.y;
                o.positionCS = Clip((world.xz - _WakeRect.xy) * _WakeRect.z);
                return o;
            }

            float4 Frag(Varyings input) : SV_Target
            {
                float under = saturate(input.below * 6.0);
                return float4(under * _WakeBody, 0, under * _WakeChurn, under * _WakeLasts);
            }
            ENDHLSL
        }

        // 2: a splash: a round push down.
        Pass
        {
            Name "Splash"
            Blend One One
            ColorMask G
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            float _WakeSplash; // the push at the middle (m)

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
