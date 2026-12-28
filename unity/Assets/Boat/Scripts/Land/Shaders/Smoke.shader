// A puff of smoke (Land/Village): a billowing cloud in its particle's colour, its edge torn by billows of its own that slowly
// turn over (X31), lit by the sky and the sun as they are now (so it is pale by day and
// all but gone at night: by night no brighter than the haze behind it,
// NightSmoke for the pale and never over NightPalest for the white, #1689), glowing where the eye looks toward the sun and the smoke is pale, darker on
// its underside, soft where it meets the ground, and hazed with distance; with _Glow 1 its
// colour is its own, unlit (F55: a kelp hut's smoke lit from its smoke hole at night). Lit warm from below by the fires near it
// (X32, FireLight.hlsl); with _Sheet 1 its billows are soft and its edge wide, so many puffs run together into one sheet,
// and it fades away within a few metres of the eye; with _Column 1 it is a tall sheet of smoke (a stretched particle)
// billowing by noise rising through the world, narrow at its foot and widening up, lit warm from below at night.
Shader "Boat/Smoke"
{
    Properties
    {
        [HideInInspector] _Glow ("", Float) = 0
        [HideInInspector] _Sheet ("", Float) = 0
        [HideInInspector] _Column ("", Float) = 0
        [HideInInspector] _SheetFrom ("", Float) = 6
        [HideInInspector] _SheetTo ("", Float) = 20
        [HideInInspector] _LitLow ("", Float) = 0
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
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "../../Air/Shaders/Air.hlsl"
            #include "../../Air/Shaders/BesideCrown.hlsl"
            #include "../../Light/Shaders/FireLight.hlsl"

            struct Attributes { float4 positionOS : POSITION; float4 color : COLOR; float3 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float4 color : COLOR; float3 uv : TEXCOORD0; float3 world : TEXCOORD1; float4 screen : TEXCOORD2; half3 above : TEXCOORD3; };

            float4 _FogLook;
            float4 _Night;
            static const half NightSmoke = 1.9, NightPalest = 0.85, SunThrough = 1.5;
            float _Glow;
            float _Sheet;
            float _Column;
            float _SheetFrom;
            float _SheetTo;
            float _LitLow;

            float SmokeHash(float3 p)
            {
                p = frac(p * 0.3183099 + 0.1);
                p *= 17.0;
                return frac(p.x * p.y * p.z * (p.x + p.y + p.z));
            }

            float SmokeHashOn(float3 i, float3 cells)
            {
                return SmokeHash(EffectTile(i, cells));
            }

            float SmokeNoise(float3 x, float3 cells)
            {
                float3 i = floor(x), f = frac(x);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(lerp(SmokeHashOn(i, cells), SmokeHashOn(i + float3(1, 0, 0), cells), f.x), lerp(SmokeHashOn(i + float3(0, 1, 0), cells), SmokeHashOn(i + float3(1, 1, 0), cells), f.x), f.y),
                            lerp(lerp(SmokeHashOn(i + float3(0, 0, 1), cells), SmokeHashOn(i + float3(1, 0, 1), cells), f.x), lerp(SmokeHashOn(i + float3(0, 1, 1), cells), SmokeHashOn(i + float3(1, 1, 1), cells), f.x), f.y), f.z);
            }

            float SmokeNoiseMoving(float3 at, float3 rate)
            {
                return SmokeNoise(at + EffectDrift(rate), EffectCells(rate));
            }

            float SmokeBillows(float3 at, float3 rate, float2 scales, float3 offsets, float3 weights)
            {
                return SmokeNoiseMoving(at, rate) * weights.x + SmokeNoiseMoving(at * scales.x + offsets.y, rate * scales.x) * weights.y + SmokeNoiseMoving(at * scales.y + offsets.z, rate * scales.y) * weights.z;
            }

            float SmokeSoft(Varyings i, float metres)
            {
                float2 suv = i.screen.xy / i.screen.w;
                float scene = LinearEyeDepth(SampleSceneDepth(suv), _ZBufferParams);
                return saturate((scene - LinearEyeDepth(i.positionCS.z, _ZBufferParams)) / metres);
            }

            static const float LitHigh = 2.5;

            float Night()
            {
                return saturate(1.0 - dot(_MainLightColor.rgb, float3(0.3, 0.59, 0.11)) * 1.5);
            }

            float FireByNight()
            {
                return lerp(0.2, 1.0, Night());
            }

            half4 SmokeColumn(Varyings i)
            {
                float t = _EffectTime;
                float x = (i.uv.x - 0.5) * 2.0;
                float y = i.uv.y;
                float n = SmokeBillows(i.world * 0.08, float3(0.0, -0.3, 0.0), float2(2.3, 5.4), float3(0.0, 3.1, -1.7), float3(0.5, 0.3, 0.2));
                float wide = lerp(0.4, 0.95, y);
                float edge = saturate((1.0 - abs(x) / wide) * 1.5 + (n - 0.5) * 1.6);
                float along = smoothstep(0.0, 0.2, y) * (1.0 - smoothstep(0.5, 1.0, y + (n - 0.5) * 0.35));
                float a = i.color.a * edge * edge * along * saturate(0.35 + 1.1 * n) * smoothstep(14.0, 40.0, i.uv.z);
                clip(a - 0.004);
                half3 fire = min(FireLightOn(i.world, float3(0.0, -1.0, 0.0), 1.0, t) * 4.0, 1.5) * half3(1.0, 0.5, 0.3) * (1.0 - y) * (1.0 - y) * FireByNight();
                fire = lerp(fire, min(FireLightUnder(i.world, LitHigh, t) * 6.0, 2.0) * half3(1.0, 0.34, 0.1) * FireByNight(), _LitLow);
                half3 lit = i.color.rgb * (i.above + _MainLightColor.rgb * 0.45 * (0.6 + 0.5 * n) + fire) * (0.75 + 0.45 * n);
                return half4(lerp(lit, AiredByAt(lit, i.world), 0.5), a * SmokeSoft(i, 2.0));
            }

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float3 world = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = LaidBesideCrown(BentClip(world), world, v.uv.z);
                float far = _FogLook.y * distance(world, _WorldSpaceCameraPos);
                o.color = v.color;
                o.color.a *= exp(-far * far);
                [branch] if (_SmokeHearth.z > 0.0) o.color.a *= 1.0 - smoothstep(_SmokeHearth.z, _SmokeHearth.w, distance(_WorldSpaceCameraPos.xz, _SmokeHearth.xy));
                o.uv = float3(v.uv.xy, length(world - _WorldSpaceCameraPos));
                o.world = world;
                o.screen = ComputeScreenPos(o.positionCS);
                half palest = max(max(v.color.r, v.color.g), max(v.color.b, 0.01));
                o.above = SkyLightBy(SampleSH(half3(0, 1, 0)) * 1.1, min(NightSmoke, NightPalest / palest), world, _Night.x);
                float toward = saturate(dot(normalize(world - _WorldSpaceCameraPos), _MainLightPosition.xyz) * 0.5 + 0.5);
                o.above += _MainLightColor.rgb * (SunThrough * palest * palest * pow(toward, 12.0));
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                [branch] if (_Column > 0.5) return SmokeColumn(i);
                float d = length(i.uv.xy - 0.5) * 2.0;
                float puff = saturate(1.0 - d);
                puff = lerp(puff * puff * (3.0 - 2.0 * puff), puff * puff, _Sheet);
                puff *= lerp(1.0, smoothstep(_SheetFrom, _SheetTo, i.uv.z), _Sheet);
                clip(puff - 1e-3);
                float2 dux = ddx(i.uv.xy), duy = ddy(i.uv.xy);
                float3 dwx = ddx(i.world), dwy = ddy(i.world);
                float det = dux.x * duy.y - dux.y * duy.x;
                det = abs(det) < 1e-12 ? 1e-12 : det;
                float3 alongU = (dwx * duy.y - dwy * dux.y) / det;
                float3 alongV = (dwy * dux.x - dwx * duy.x) / det;
                float metres = clamp(length(alongU), 0.3, 12.0);
                float3 centre = i.world - alongU * (i.uv.x - 0.5) - alongV * (i.uv.y - 0.5);
                float3 own = centre * float3(0.9, 0.2, 0.9);
                float t = _EffectTime;
                float billow = SmokeBillows(float3((i.uv.xy - 0.5) * 2.4, 0.0) + own, float3(0.0, -0.12, 0.18), float2(2.3, 5.1), float3(0.0, 4.1, -2.7), float3(0.55, 0.3, 0.15));
                float thick = lerp(saturate(puff * 1.4 + (billow - 0.5) * 1.0 - 0.1) * saturate(puff * 2.0), saturate(puff * (0.35 + 1.3 * billow) - 0.12), _Sheet);
                float under = saturate(0.55 + (i.uv.y - 0.5) * 0.7) * (0.7 + 0.6 * billow);
                half3 fire = min(FireLightOn(i.world, float3(0.0, -1.0, 0.0), 1.0, t) * lerp(1.6, 3.5, _Sheet), lerp(0.6, 1.4, _Sheet)) * half3(1.0, 0.55, 0.33) * lerp(1.0, FireByNight(), _Sheet);
                fire = lerp(fire, min(FireLightUnder(i.world, LitHigh, t) * 6.0, 2.0) * half3(1.0, 0.34, 0.1) * FireByNight(), _LitLow);
                half3 lit = lerp(i.color.rgb * (i.above + _MainLightColor.rgb * 0.45 * under + fire) * (0.8 + 0.4 * billow), i.color.rgb, _Glow);
                float2 suv = i.screen.xy / i.screen.w;
                float scene = LinearEyeDepth(SampleSceneDepth(suv), _ZBufferParams);
                float soft = saturate((scene - LinearEyeDepth(i.positionCS.z, _ZBufferParams)) / min(1.5, metres * 0.5));
                return half4(lerp(lit, AiredByAt(lit, i.world), 0.5), i.color.a * thick * soft);
            }
            ENDHLSL
        }
    }
}
