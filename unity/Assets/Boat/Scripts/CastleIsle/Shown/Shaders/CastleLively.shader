// The living things of the castle island (#1823, CastleLively): _Kind 0 a person, whose two bones a corner are read from a row of _Turns a moment and blended with the next; 1 an
// animal between two of its stands (_Share); 2 the petals in the air round the eye, only under the cherries (_Under). In the game's light, with the lamps.
Shader "Boat/Castle Lively"
{
    Properties
    {
        _Kind("Kind", Float) = 0
        _Turns("The bones' turns", 2D) = "black" {}
        _Rows("Rows", Vector) = (0, 0, 0, 1)
        _Looks("Head's turn", Float) = 0
        _Share("Share", Float) = 0
        _Under("Under the cherries", 2D) = "black" {}
        _Root("The island's middle", Vector) = (0, 0, 0, 0)
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }
        Cull Off

        HLSLINCLUDE
        #pragma target 4.5
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "../../../Air/Shaders/CloudShadow.hlsl"
        #include "../../../Air/Shaders/GreatShadow.hlsl"
        #define AIR_LOOKS
        #include "../../../Air/Shaders/Air.hlsl"
        #include "../../../World/Shaders/EffectClock.hlsl"

        CBUFFER_START(UnityPerMaterial)
        float _Kind, _Looks, _Share;
        float4 _Rows, _Root;
        CBUFFER_END
        Texture2D<float4> _Turns;
        TEXTURE2D(_Under);
        SAMPLER(sampler_Under);
        static const float IslandWide = 897.0, PetalWide = 0.02;
        static const int Neck = 21, Head = 22;

        struct Attributes
        {
            float3 at : POSITION;
            float3 up : NORMAL;
            half4 paint : COLOR;
            float3 first : TEXCOORD0;
            float3 second : TEXCOORD1;
        };

        struct Stood
        {
            float3 at, up;
        };

        float3 TurnedBy(float4 q, float3 p) { return p + 2.0 * cross(q.xyz, cross(q.xyz, p) + q.w * p); }

        void Laid(int row, float3 p, float3 n, float3 hung, out float3 at, out float3 up)
        {
            at = 0.0;
            up = 0.0;
            float3 neck = _Turns.Load(int3((int)_Rows.w - 1, row, 0)).xyz;
            for (int k = 0; k < 2; k++)
            {
                int bone = (int)((k == 0 ? hung.x : hung.y) + 0.5);
                float w = k == 0 ? hung.z : 1.0 - hung.z;
                float4 q = _Turns.Load(int3(bone * 2, row, 0));
                float3 a = TurnedBy(q, p) + _Turns.Load(int3(bone * 2 + 1, row, 0)).xyz, b = TurnedBy(q, n);
                if (bone == Neck || bone == Head)
                {
                    float t = _Looks * (bone == Head ? 1.0 : 0.4), c = cos(t), s = sin(t);
                    float3 d = a - neck;
                    a = neck + float3(d.x * c + d.z * s, d.y, d.z * c - d.x * s);
                    b = float3(b.x * c + b.z * s, b.y, b.z * c - b.x * s);
                }
                at += a * w;
                up += b * w;
            }
        }

        float3 Petal(float3 root, float2 corner)
        {
            const float3 Span = float3(26.0, 7.0, 26.0);
            float time = _EffectTime, fall = 0.16 + 0.10 * frac(root.x * 3.7);
            float3 eye = _WorldSpaceCameraPos, p = float3(root.x + sin(time * 0.5 + root.z * 5.0) * 0.5 + time * 0.12, root.y - time * fall, root.z + cos(time * 0.4 + root.x * 4.0) * 0.5);
            p += floor((eye - p) / Span + 0.5) * Span;
            float under = SAMPLE_TEXTURE2D_LOD(_Under, sampler_Under, (p.xz - _Root.xz) / IslandWide + 0.5, 0).r * 1.5, a = time * 1.6 + root.x * 9.0,
                size = frac(root.z * 17.3) < under ? PetalWide : 0.0;
            float3 right = UNITY_MATRIX_V[0].xyz, upward = UNITY_MATRIX_V[1].xyz;
            return p + (right * corner.x * cos(a) + upward * corner.y * (0.35 + 0.65 * abs(sin(a * 0.7))) + right * corner.y * 0.4 * sin(a)) * size;
        }

        Stood Stands(Attributes i)
        {
            Stood o;
            if (_Kind > 1.5)
            {
                o.at = Petal(i.at, i.first.xy);
                o.up = float3(0.0, 1.0, 0.0);
                return o;
            }
            float3 at = lerp(i.at, i.first, _Share), up = lerp(i.up, i.second, _Share);
            if (_Kind < 0.5)
            {
                float3 a, b, m, n;
                Laid((int)(_Rows.x + 0.5), i.at, i.up, i.first, a, m);
                Laid((int)(_Rows.y + 0.5), i.at, i.up, i.first, b, n);
                at = lerp(a, b, _Rows.z);
                up = lerp(m, n, _Rows.z);
            }
            o.at = TransformObjectToWorld(at);
            o.up = TransformObjectToWorldNormal(up);
            return o;
        }

        void Cut(float2 corner)
        {
            if (_Kind > 1.5) clip(length(corner * float2(1.25, 1.0)) > 1.0 || (corner.y > 0.7 && abs(corner.x) < 0.16) ? -1.0 : 1.0);
        }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ LOW_HAZE
            #define _MAIN_LIGHT_SHADOWS_CASCADE 1
            #define _SHADOWS_SOFT 1
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                half3 paint : TEXCOORD2;
                float2 corner : TEXCOORD3;
            };

            Varyings Vert(Attributes i)
            {
                Varyings o;
                Stood s = Stands(i);
                o.positionWS = s.at;
                o.positionCS = BentClip(s.at);
                o.normalWS = s.up;
                o.paint = _Kind > 1.5 ? half3(0.86, 0.60, 0.64) : pow(abs(i.paint.rgb), 2.2);
                o.corner = i.first.xy;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                Cut(i.corner);
                float3 p = i.positionWS, n = normalize(i.normalWS), view = normalize(_WorldSpaceCameraPos - p);
                if (_Kind > 0.5 && dot(n, view) < 0.0) n = -n;
                Light light = GetMainLight(TransformWorldToShadowCoord(p));
                half3 sun = light.color * (light.shadowAttenuation * CloudShadow(p.xz) * GreatShadow(p)), sky = SampleSH(n);
                half3 lit = sun * saturate(dot(n, light.direction)) + sky * (0.72 + 0.28 * saturate(n.y + 0.6)) + SampleSH(half3(0.0, 0.3, 0.0)) * (pow(1.0 - saturate(dot(view, n)), 3.0) * 0.35);
                #if defined(_ADDITIONAL_LIGHTS)
                InputData inputData = (InputData)0;
                inputData.positionWS = p;
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.positionCS);
                uint pixelLightCount = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(pixelLightCount)
                    Light lamp = GetAdditionalLight(lightIndex, p);
                    lit += lamp.color * (lamp.distanceAttenuation * saturate(dot(n, lamp.direction) * 0.75 + 0.25));
                LIGHT_LOOP_END
                #endif
                return half4(Aired(i.paint * lit, p), 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ColorMask 0

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;
            float3 _LightPosition;

            float4 Vert(Attributes i) : SV_POSITION
            {
                Stood s = Stands(i);
                #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
                float3 toLight = normalize(_LightPosition - s.at);
                #else
                float3 toLight = _LightDirection;
                #endif
                return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(s.at, s.up, toLight)));
            }

            half4 Frag() : SV_Target { return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ColorMask R

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 corner : TEXCOORD0;
            };

            Varyings Vert(Attributes i)
            {
                Varyings o;
                o.positionCS = BentClip(Stands(i).at);
                o.corner = i.first.xy;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                Cut(i.corner);
                return 0;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float2 corner : TEXCOORD1;
            };

            Varyings Vert(Attributes i)
            {
                Varyings o;
                Stood s = Stands(i);
                o.positionCS = BentClip(s.at);
                o.normalWS = s.up;
                o.corner = i.first.xy;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                Cut(i.corner);
                return half4(normalize(i.normalWS), 0.0);
            }
            ENDHLSL
        }
    }
}
