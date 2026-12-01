// A great city's night lights seen from far off (F46, D53; FarShapes.Beside, CitiesInWorld): each lamp or fire a point a few pixels across at its place (its four corners spread on the screen by _Size, shrinking past _SizeTo to _Least so a far city's lamps stay apart), its colour the light's own, added to what is behind it, thinned by the air (Air.hlsl's AirSeen), sunk by the curve of the world and left out behind the sea as the far island is, lit by _Lit (the hour's, times the skyline's fading in) and pulled toward the eye by _Pull across the island's hand-over.
Shader "Boat/Far Lights"
{
    Properties
    {
        [HideInInspector] _Lit ("", Float) = 0
        [HideInInspector] _Pull ("", Float) = 0
        _Size ("Half its size, in pixels, at _SizeTo or nearer", Float) = 2.5
        _SizeTo ("Where it begins to shrink, in metres", Float) = 2500
        _Least ("Half its least size, in pixels", Float) = 0.75
        _Bright ("Brightness", Float) = 3
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Blend One One
            ZWrite Off
            ZTest LEqual
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Air.hlsl"

            float _SeaLevel;
            float _Lit, _Pull, _Size, _SizeTo, _Least, _Bright;

            struct Attributes
            {
                float4 positionOS : POSITION;
                half4 color : COLOR;
                float2 corner : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 color : COLOR;
                float2 corner : TEXCOORD0;
                float3 trueWS : TEXCOORD1;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                float3 w = TransformObjectToWorld(input.positionOS.xyz);
                o.trueWS = w;
                float3 bent = EarthBent(w);
                float4 clip = TransformWorldToHClip(_WorldSpaceCameraPos + (bent - _WorldSpaceCameraPos) * (1.0 - _Pull));
                float size = clamp(_Size * _SizeTo / max(length(w - _WorldSpaceCameraPos), 1.0), _Least, _Size);
                clip.xy += input.corner * size * 2.0 / _ScreenParams.xy * clip.w;
                o.positionCS = clip;
                o.color = input.color;
                o.corner = input.corner;
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 flat = input.trueWS.xz - _WorldSpaceCameraPos.xz;
                float away = length(flat);
                float eye = EyeOver(_SeaLevel);
                float below = (_WorldSpaceCameraPos.y - (input.trueWS.y - WorldDrop(away))) / max(away, 1.0);
                float met = SeaMetBy(below, eye);
                clip(met > 0.0 && met < away ? -1.0 : 1.0);
                float soft = saturate(1.0 - dot(input.corner, input.corner));
                half seen = AirSeen(length(input.trueWS - _WorldSpaceCameraPos));
                return half4(input.color.rgb * (soft * soft * _Bright * _Lit * seen), 0.0);
            }
            ENDHLSL
        }
    }
}
