// The forest island's waterfall's spray and mist (B151, WaterfallStep): soft puffs that rise from where the fall strikes its pool, grow and thin out, each on its own turn of the world's clock (so a still shows them as a film would), lit like smoke by the sky and the sun; and where a puff stands between 40 and 42.5 degrees from the point straight away from the sun, the colours of a rainbow, red outside, strongest in a low bright sun at the eye's back.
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
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "../../Air/Shaders/Air.hlsl"

            struct Attributes { float4 positionOS : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; float4 more : TEXCOORD1; };
            struct Varyings { float4 positionCS : SV_POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; float3 world : TEXCOORD1; };

            float _FallsClock;
            float4 _SunDirection;

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float phase = v.more.x, size = v.more.y, life = v.more.z, rise = v.more.w;
                float age = frac(_FallsClock / life + phase);
                float3 home = TransformObjectToWorld(v.positionOS.xyz);
                float3 centre = home + float3(0, rise * sqrt(age), 0);
                float grown = size * (0.45 + 0.9 * age);
                float3 right = UNITY_MATRIX_V[0].xyz, up = UNITY_MATRIX_V[1].xyz;
                o.world = centre + (right * v.uv.x + up * v.uv.y) * grown;
                o.positionCS = TransformWorldToHClip(WorldBent(o.world));
                o.color = v.color;
                o.color.a *= sin(age * PI) * saturate(age * 6.0);
                o.uv = v.uv;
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
                float far = length(i.world - _WorldSpaceCameraPos);
                float3 view = (i.world - _WorldSpaceCameraPos) / max(far, 1e-3);
                float3 sun = normalize(_SunDirection.xyz);
                half3 lit = half3(0.9, 0.93, 0.95) * (SampleSH(half3(0, 1, 0)) * 1.1 + _MainLightColor.rgb * 0.5);
                float fromAway = degrees(acos(clamp(dot(view, -sun), -1.0, 1.0)));
                float t = saturate((fromAway - 40.0) / 2.5);
                float band = smoothstep(39.4, 40.4, fromAway) * (1.0 - smoothstep(42.2, 43.2, fromAway));
                float bright = saturate(dot(_MainLightColor.rgb, half3(0.3, 0.5, 0.2)) * 0.8) * smoothstep(-0.02, 0.06, sun.y);
                half3 bow = Bow(t) * band * bright;
                half3 c = lit + bow * 1.6;
                float a = i.color.a * puff * (1.0 + 1.5 * band * bright);
                return half4(AiredBy(c, far), saturate(a));
            }
            ENDHLSL
        }
    }
}
