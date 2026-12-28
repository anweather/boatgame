// A great city's night lights seen from far off (F46, D53; FarShapes.Beside, CitiesInWorld): each lamp or fire a point a few pixels across at its place (its four corners spread on the screen by _Size, shrinking past _SizeTo to _Least so a far city's lamps stay apart), its colour the light's own, added to what is behind it, thinned by the air (Air.hlsl's AirSeen), sunk by the curve of the world and left out behind the sea as the far island is, lit by _Lit (the hour's, times the skyline's fading in) and pulled toward the eye by _Pull across the island's hand-over; a home's lit window (F53) carries the hours after dusk it is lit from and until (TEXCOORD1, against the material's _Hour and _Dusk, set by the city), a lamp none; a town's own night (#1671, CityNightLights) has each light's size in its colour's alpha and how it moves in TEXCOORD2 (depth, period, phase, lift: BrightAt and LiftAt, the seconds the hour's, 1,200 a day), and a light under the sea's level is a lamp's double in calm water, drawn on the near side of the sea's surface and gone from _DoubleTo to _DoubleGone; the near city's own (_NearFrom, _NearTo) fades in with distance where its window panes fade out.
Shader "Boat/Far Lights"
{
    Properties
    {
        [HideInInspector] _Lit ("", Float) = 0
        [HideInInspector] _Pull ("", Float) = 0
        [HideInInspector] _Hour ("", Float) = 12
        [HideInInspector] _Dusk ("", Float) = 17.6
        _Size ("Half its size, in pixels, at _SizeTo or nearer", Float) = 2.5
        _SizeTo ("Where it begins to shrink, in metres", Float) = 2500
        _Least ("Half its least size, in pixels", Float) = 0.75
        _Bright ("Brightness", Float) = 3
        _NearFrom ("Hidden nearer than, in metres", Float) = 0
        _DoubleTo ("A light's double in the water wholly shown to, in metres", Float) = 4000
        _DoubleGone ("and gone by", Float) = 6500
        _NearTo ("Wholly shown from, in metres; 0 for always", Float) = 0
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
            #pragma multi_compile_fragment _ LOW_HAZE
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "../../../Air/Shaders/Air.hlsl"

            float _SeaLevel;
            float _Lit, _Pull, _Size, _SizeTo, _Least, _Bright, _NearFrom, _NearTo, _Hour, _Dusk, _DoubleTo, _DoubleGone;

            struct Attributes
            {
                float4 positionOS : POSITION;
                half4 color : COLOR;
                float2 corner : TEXCOORD0;
                float2 hours : TEXCOORD1;
                float4 moves : TEXCOORD2;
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
                bool moving = input.moves.y > 0.0;
                float turn = moving ? 6.2831853 * frac(_Hour * 50.0 / input.moves.y + input.moves.z) : 0.0;
                float again = moving ? 6.2831853 * frac((_Hour * 50.0 / input.moves.y + input.moves.z) * 2.7) : 0.0;
                float bright = moving ? 1.0 - input.moves.x * (0.5 + 0.5 * (sin(turn) + 0.35 * sin(again)) / 1.35) : 1.0;
                if (moving) w.y += input.moves.w * sin(turn);
                o.trueWS = w;
                float3 bent = EarthBent(w);
                float4 clip = TransformWorldToHClip(_WorldSpaceCameraPos + (bent - _WorldSpaceCameraPos) * (1.0 - _Pull));
                float under = _WorldSpaceCameraPos.y - bent.y;
                if (w.y < _SeaLevel) clip = TransformWorldToHClip(_WorldSpaceCameraPos + (bent - _WorldSpaceCameraPos) * min(1.0, 0.7 * EyeOver(_SeaLevel) / max(under, 0.01)));
                float onScreen = clamp(_Size * _SizeTo / max(length(w - _WorldSpaceCameraPos), 1.0), _Least, _Size) * input.color.a;
                float inPicture = onScreen * _ScaledScreenParams.y / _ScreenParams.y, size = max(inPicture, min(onScreen, _Least));
                clip.xy += input.corner * size * 2.0 / _ScaledScreenParams.xy * clip.w;
                bright *= inPicture * inPicture / max(size * size, 1e-6);
                o.positionCS = clip;
                float since = fmod(fmod(_Hour - _Dusk, 24.0) + 24.0, 24.0);
                float lit = input.hours.y > 0.0 ? step(input.hours.x, since) * step(since, input.hours.y) : 1.0;
                float near = _NearTo > 0.0 ? saturate((length(w - _WorldSpaceCameraPos) - _NearFrom) / max(_NearTo - _NearFrom, 1.0)) : 1.0;
                o.color = input.color * (lit * near * bright);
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
                bool doubled = input.trueWS.y < _SeaLevel;
                clip(!doubled && met > 0.0 && met < away ? -1.0 : 1.0);
                float mirrored = doubled ? saturate((_DoubleGone - away) / max(_DoubleGone - _DoubleTo, 1.0)) : 1.0;
                float soft = saturate(1.0 - dot(input.corner, input.corner));
                half seen = AirSeenAt(input.trueWS);
                return half4(input.color.rgb * (soft * soft * _Bright * _Lit * seen * mirrored), 0.0);
            }
            ENDHLSL
        }
    }
}
