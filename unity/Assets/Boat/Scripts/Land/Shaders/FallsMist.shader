// The forest island's waterfall's spray and mist (B151, WaterfallStep): soft, clumped puffs that rise from where the fall strikes its pool, grow and thin out, each on its own turn of the world's clock (so a still shows them as a film would), lit like smoke by the sky (by night by the haze, #1689) and the sun and brighter with the sun behind them; a veil of them drifts back into the hollow behind the fall; and where a puff stands between 40 and 42.5 degrees from the point straight away from the sun, the colours of a rainbow, red outside, strongest in a low bright sun at the eye's back. _HOME_FALL (#1709): the wind carries each puff off as it ages, and there is less of it in the dry hours.
Shader "Boat/Falls Mist"
{
    Properties
    {
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ LOW_HAZE
            #pragma multi_compile_local _ _HOME_FALL
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #define PEAK_CLOUD
            #include "../../Air/Shaders/Air.hlsl"

            struct Attributes { float4 positionOS : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; float4 more : TEXCOORD1; };
            struct Varyings { float4 positionCS : SV_POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; float3 world : TEXCOORD1; float seed : TEXCOORD2; half3 above : TEXCOORD3; };

            float _FallsClock;
            float4 _SunDirection;
            float4 _Night;
            #if defined(_HOME_FALL)
            float _FallFlow;
            float4 _SeaWind;
            #endif

            float Hash(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }

            float Noise(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), f.x), lerp(Hash(i + float2(0, 1)), Hash(i + 1.0), f.x), f.y);
            }

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float phase = v.more.x, size = v.more.y, life = v.more.z, rise = v.more.w;
                float age = frac(_FallsClock / life + phase);
                float3 home = TransformObjectToWorld(v.positionOS.xyz);
                float3 centre = home + float3(0, rise * sqrt(age), 0);
                float grown = size * (0.45 + 0.9 * age);
                #if defined(_HOME_FALL)
                centre += float3(_SeaWind.x, 0.0, _SeaWind.y) * (min(_SeaWind.w, 14.0) * 0.09 * life * age * age);
                #endif
                float3 right = UNITY_MATRIX_V[0].xyz, up = UNITY_MATRIX_V[1].xyz;
                o.world = centre + (right * v.uv.x + up * v.uv.y) * grown;
                o.positionCS = TransformWorldToHClip(WorldBent(o.world));
                #if defined(_HOME_FALL)
                float3 toEye = _WorldSpaceCameraPos - o.world;
                float4 nearer = TransformWorldToHClip(WorldBent(o.world + toEye * min(0.5, 1.1 * grown / max(length(toEye), 0.1))));
                o.positionCS.z = nearer.z / nearer.w * o.positionCS.w;
                #endif
                o.color = v.color;
                o.above = SkyLightBy(SampleSH(half3(0, 1, 0)) * 1.1, 1.0, o.world, _Night.x);
                o.color.a *= sin(age * PI) * saturate(age * 6.0);
                #if defined(_HOME_FALL)
                o.color.a *= lerp(0.35, 1.0, _FallFlow);
                #endif
                o.uv = v.uv;
                o.seed = phase + floor(_FallsClock / life + phase) * 0.137;
                return o;
            }

            half3 Bow(float t)
            {
                float h = (1.0 - t) * 0.78;
                return saturate(abs(frac(h + float3(0.0, 2.0 / 3.0, 1.0 / 3.0)) * 6.0 - 3.0) - 1.0);
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float d = length(i.uv);
                float puff = saturate(1.0 - d);
                puff = puff * puff * (3.0 - 2.0 * puff);
                float2 q = i.uv * 1.7 + frac(i.seed * 7.31) * 61.0;
                float clump = Noise(q) * 0.55 + Noise(q * 2.6 + 5.0) * 0.3 + Noise(q * 6.1 + 9.0) * 0.15;
                puff *= saturate(0.2 + 1.3 * clump);
                float far = length(i.world - _WorldSpaceCameraPos);
                float3 view = (i.world - _WorldSpaceCameraPos) / max(far, 1e-3);
                float3 sun = normalize(_SunDirection.xyz);
                half3 lit = half3(0.9, 0.93, 0.95) * (i.above + _MainLightColor.rgb * 0.5);
                float fromAway = degrees(acos(clamp(dot(view, -sun), -1.0, 1.0)));
                float t = saturate((fromAway - 40.0) / 2.5);
                float band = smoothstep(39.4, 40.4, fromAway) * (1.0 - smoothstep(42.2, 43.2, fromAway));
                float bright = saturate(dot(_MainLightColor.rgb, half3(0.3, 0.5, 0.2)) * 0.8) * smoothstep(-0.02, 0.06, sun.y);
                half3 bow = Bow(t) * band * bright;
                #if defined(_HOME_FALL)
                bow *= 0.2;
                band *= 0.45;
                #endif
                float through = pow(saturate(dot(view, sun)), 5.0) * saturate(sun.y * 4.0 + 0.2);
                half3 c = lit + _MainLightColor.rgb * through * 0.35 + bow * 1.6;
                float a = i.color.a * puff * (1.0 + 1.5 * band * bright) * smoothstep(1.5, 6.0, far);
                return half4(AiredByAt((half3)PeakClouded(c, i.world), i.world), saturate(a));
            }
            ENDHLSL
        }
    }
}
