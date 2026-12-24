// The dinosaurs (K44, BeastMesh): bodies made once and moved here by their bones, many animals in one draw. _Bones holds, for each
// animal, one row of its own (its paint's tint and how wet it is) and then its bones; a corner names four of them. The hide is cut
// sharp from the marks each corner carries (bars, flecks, folds) and given its scales and creases from its place on the animal at rest,
// so nothing swims as it walks; a feathered coat gets strands along the body, a vane its barbs, an eye its slit and its glint.
Shader "Boat/Beast"
{
    Properties
    {
        _BonesEach ("Rows an animal has in _Bones", Float) = 41
        _BarColour ("The bars", Color) = (0.3, 0.29, 0.27, 1)
        _FleckColour ("The flecks", Color) = (1.75, 1.65, 1.35, 1)
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }
        Cull Off

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "../../../Air/Shaders/CloudShadow.hlsl"
        #include "../../../Air/Shaders/Air.hlsl"

        StructuredBuffer<float4x4> _Bones;
        float _BonesEach;
        float4 _BarColour;
        float4 _FleckColour;
        float4 _Island;

        float4x4 Carried(float4 bones, float4 weights, uint id)
        {
            uint from = id * (uint)_BonesEach + 1;
            return _Bones[from + (uint)bones.x] * weights.x + _Bones[from + (uint)bones.y] * weights.y + _Bones[from + (uint)bones.z] * weights.z + _Bones[from + (uint)bones.w] * weights.w;
        }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ AIR_LOOKS
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fragment _ AIR_LOOKS
            #include "../../../World/Shaders/FireLight.hlsl"
            #include "BeastHide.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 color : COLOR;
                float4 mark : TEXCOORD0;
                float4 bones : TEXCOORD1;
                float4 weights : TEXCOORD2;
                uint id : SV_InstanceID;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float3 rest : TEXCOORD2;
                float3 restNormal : TEXCOORD3;
                float4 mark : TEXCOORD4;
                float4 color : TEXCOORD5;
                nointerpolation float4 own : TEXCOORD6;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                float4x4 m = Carried(input.bones, input.weights, input.id);
                o.positionWS = mul(m, float4(input.positionOS.xyz, 1.0)).xyz + _Island.xyz;
                o.positionCS = TransformWorldToHClip(WorldBent(o.positionWS));
                o.normalWS = normalize(mul((float3x3)m, input.normalOS));
                o.rest = input.positionOS.xyz;
                o.restNormal = input.normalOS;
                o.mark = input.mark;
                o.color = input.color;
                o.own = _Bones[input.id * (uint)_BonesEach]._m00_m01_m02_m03;
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float3 p = input.positionWS, view = normalize(_WorldSpaceCameraPos - p), n = normalize(input.normalWS);
                float away = length(_WorldSpaceCameraPos - p);
                Hide h = HideAt(input.rest, normalize(input.restNormal), input.mark, input.color.rgb * input.own.rgb, away, input.own.w);
                n = HideBump(n, p, h.height);
                n = normalize(n - 2.0 * min(0.0, dot(n, view)) * view);
                Light light = GetMainLight(TransformWorldToShadowCoord(p));
                half3 sun = light.color * light.shadowAttenuation * CloudShadow(p.xz);
                float facing = dot(n, light.direction), open = input.color.a * h.open;
                float edge = pow(1.0 - saturate(dot(n, view)), 4.0);
                float3 between = normalize(light.direction + view);
                float shine = pow(saturate(dot(n, between)), h.tight) * h.gloss * saturate(facing * 4.0);
                half3 through = h.thin * saturate(-facing) * half3(1.0, 0.75, 0.45) * 0.45;
                half3 lit = sun * (saturate(facing * 0.93 + 0.07) * lerp(0.55, 1.0, open) + through) + SampleSH(n) * open + FireLightOn(p, n, 0.5, _EffectTime);
                half3 seen = h.colour * lit + (shine * sun + edge * h.gloss * 0.35 * SampleSH(reflect(-view, n)) * open);
                return half4(Aired(seen, p), 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ZWrite On
            ColorMask 0

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;
            float3 _LightPosition;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 bones : TEXCOORD1;
                float4 weights : TEXCOORD2;
                uint id : SV_InstanceID;
            };

            float4 Vert(Attributes input) : SV_POSITION
            {
                float4x4 m = Carried(input.bones, input.weights, input.id);
                float3 positionWS = mul(m, float4(input.positionOS.xyz, 1.0)).xyz + _Island.xyz, normalWS = normalize(mul((float3x3)m, input.normalOS));
                #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
                float3 toLight = normalize(_LightPosition - positionWS);
                #else
                float3 toLight = _LightDirection;
                #endif
                return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, toLight)));
            }

            half4 Frag() : SV_Target
            {
                return 0;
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

            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 bones : TEXCOORD1;
                float4 weights : TEXCOORD2;
                uint id : SV_InstanceID;
            };

            float4 Vert(Attributes input) : SV_POSITION
            {
                return TransformWorldToHClip(WorldBent(mul(Carried(input.bones, input.weights, input.id), float4(input.positionOS.xyz, 1.0)).xyz + _Island.xyz));
            }

            half4 Frag() : SV_Target
            {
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

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 bones : TEXCOORD1;
                float4 weights : TEXCOORD2;
                uint id : SV_InstanceID;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                float4x4 m = Carried(input.bones, input.weights, input.id);
                o.positionWS = mul(m, float4(input.positionOS.xyz, 1.0)).xyz + _Island.xyz;
                o.positionCS = TransformWorldToHClip(WorldBent(o.positionWS));
                o.normalWS = normalize(mul((float3x3)m, input.normalOS));
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float3 n = normalize(input.normalWS), view = normalize(_WorldSpaceCameraPos - input.positionWS);
                return half4(normalize(n - 2.0 * min(0.0, dot(n, view)) * view), 0.0);
            }
            ENDHLSL
        }
    }
}
