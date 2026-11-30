// The forest island seen from far off (B148, ForestBeacon): its coarse shape with the canopy on it, coloured by what it is (the dark forest, grey rock, black sand), lit by the sun and the sky, shaded by the clouds, sunk by the curve of the world and thinned by the air (Air.hlsl); past the camera's reach it is drawn nearer and smaller, so it looks the same from tens of kilometres. Across an island's hand-over (F40, FarShapes' handing-over material) it is drawn after the sea, blended, pulled toward the eye by _Pull of its distance so it lies over the island itself, its part under the sea left out, and faded by _FarLeft, leaving clear the circle _Clear (centre x and z, radius, soft edge: a great city's ground, drawn over the far shape from far off).
Shader "Boat/Far Island"
{
    Properties
    {
        [HideInInspector] _SrcBlend ("", Float) = 1
        [HideInInspector] _DstBlend ("", Float) = 0
        [HideInInspector] _ZWrite ("", Float) = 1
        [HideInInspector] _Pull ("", Float) = 0
        [HideInInspector] _FarLeft ("", Float) = 1
        [HideInInspector] _Clear ("", Vector) = (0, 0, 0, 0)
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "CloudShadow.hlsl"
        #include "Air.hlsl"

        float _SeaLevel;
        float _Pull, _FarLeft;
        float4 _Clear;

        float LeftHere(float3 trueWS)
        {
            if (_Clear.z <= 0.0) return _FarLeft;
            return _FarLeft * saturate((distance(trueWS.xz, _Clear.xy) - _Clear.z) / max(_Clear.w, 1.0));
        }

        float4 PulledClip(float3 trueWS)
        {
            float3 bent = EarthBent(trueWS);
            return TransformWorldToHClip(_WorldSpaceCameraPos + (bent - _WorldSpaceCameraPos) * (1.0 - _Pull));
        }

        void ClipBehindTheSea(float3 trueWS)
        {
            float2 flat = trueWS.xz - _WorldSpaceCameraPos.xz;
            float away = length(flat);
            float eye = EyeOver(_SeaLevel);
            float bentY = trueWS.y - WorldDrop(away);
            float below = (_WorldSpaceCameraPos.y - bentY) / max(away, 1.0);
            float met = SeaMetBy(below, eye);
            clip(met > 0.0 && met < away ? -1.0 : 1.0);
        }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Blend [_SrcBlend] [_DstBlend]
            ZWrite [_ZWrite]

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                half4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                half4 color : COLOR;
                float3 trueWS : TEXCOORD1;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                float3 w = TransformObjectToWorld(input.positionOS.xyz);
                o.trueWS = w;
                o.positionCS = PulledClip(w);
                o.normalWS = TransformObjectToWorldNormal(input.normalOS);
                o.color = input.color;
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                ClipBehindTheSea(input.trueWS);
                if (_Pull > 0.0) clip(input.trueWS.y - _SeaLevel);
                float3 n = normalize(input.normalWS);
                Light light = GetMainLight();
                float sunHere = CloudShadow(input.trueWS.xz);
                half3 lit = light.color * (saturate(dot(n, light.direction)) * sunHere) + SampleSH(n);
                return half4(AiredToward(DulledFar(input.color.rgb * lit, input.trueWS, 1.0 - input.color.a), input.trueWS), LeftHere(input.trueWS));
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
            DepthVaryings Vert(float4 positionOS : POSITION)
            {
                DepthVaryings o;
                o.trueWS = TransformObjectToWorld(positionOS.xyz);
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

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float3 trueWS : TEXCOORD1;
            };

            Varyings Vert(float4 positionOS : POSITION, float3 normalOS : NORMAL)
            {
                Varyings o;
                o.trueWS = TransformObjectToWorld(positionOS.xyz);
                o.positionCS = TransformWorldToHClip(EarthBent(o.trueWS));
                o.normalWS = TransformObjectToWorldNormal(normalOS);
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                ClipBehindTheSea(input.trueWS);
                return half4(normalize(input.normalWS), 0.0);
            }
            ENDHLSL
        }
    }
    Fallback "Boat/Far Cap"
}
