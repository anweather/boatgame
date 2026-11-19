// The shells of grass near the view (B98, GrassPlan.cs, drawn by Islands): thin copies of a patch of the ground
// stacked just above it, each cut into blade tips by noise, coloured from the ground's layers, leaning and swaying
// with the wind over the grass (GrassWind.hlsl), thinning out with distance and none where the land has no grass.
Shader "Boat/Grass"
{
    Properties
    {
        _Grass ("Grass and scrub", Color) = (0.2, 0.33, 0.12, 1)
        _Lush ("Lush grass", Color) = (0.09, 0.22, 0.07, 1)
        _Dry ("Dry grass", Color) = (0.52, 0.5, 0.27, 1)
        _Earth ("Bare earth", Color) = (0.43, 0.34, 0.23, 1)
        _PalmShade ("Palm shade", 2D) = "black" {}
        _PalmShadeRect ("Palm shade's place", Vector) = (0, 0, 0, 0)
        _GroundLayers ("Ground's layers", 2D) = "black" {}
        _GroundLayersRect ("Ground's layers' place", Vector) = (0, 0, 0, 0)
        _GrassShell ("Shell's height", Float) = 0.5
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "AlphaTest" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "CloudShadow.hlsl"
            #include "GroundLayers.hlsl"
            #include "GrassWind.hlsl"

            TEXTURE2D(_PalmShade);

            CBUFFER_START(UnityPerMaterial)
            half4 _Grass, _Lush, _Dry, _Earth;
            float4 _PalmShadeRect, _GroundLayersRect;
            float _GrassShell;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                half4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float2 local : TEXCOORD1;
                half3 turf : TEXCOORD2;
                half3 ambient : TEXCOORD3;
                float4 grow : TEXCOORD4;
                half fogFactor : TEXCOORD5;
                float2 ground : TEXCOORD6;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                float3 ground = TransformObjectToWorld(input.positionOS.xyz);
                float3 n = normalize(TransformObjectToWorldNormal(input.normalOS));
                float2 q = input.positionOS.xz;
                float rough = GroundRough(q);
                float bare = GroundBare(input.color.g, n.y, rough, input.positionOS.y);
                half2 palmShade = SAMPLE_TEXTURE2D_LOD(_PalmShade, sampler_LinearClamp, (q - _PalmShadeRect.xy) * _PalmShadeRect.zw, 0).rg;
                GroundLayer layer = GroundLayersAt(q, _GroundLayersRect, n.y, palmShade.g);
                float cover = (1.0 - bare) * (1.0 - layer.earth) * (1.0 - input.color.r) * input.color.a;
                float far = distance(ground, _WorldSpaceCameraPos);
                float fade = 1.0 - smoothstep(_GrassSway.z, _GrassSway.w, far);
                GrassWindHere wind = GrassWindAt(q, ground.xz);
                float h = _GrassShell;
                float tall = _GrassSway.y * (0.55 + 0.45 * layer.lush) * (1.0 - 0.35 * layer.dry);
                float sway = sin(_GrassSway.x + dot(ground.xz, wind.way) * 0.9 + rough * 6.0) * (0.15 + 0.35 * saturate(wind.speed / 8.0));
                float lay = (0.12 + 1.1 * wind.bend + 0.25 * sway) * tall * h * h;
                float3 p = ground + n * (tall * h * (1.0 - 0.4 * wind.bend)) + float3(wind.way.x, 0.0, wind.way.y) * lay;
                o.positionWS = p;
                o.positionCS = TransformWorldToHClip(p);
                o.local = q;
                half3 turf = GroundTurf(layer, _Grass.rgb, _Lush.rgb, _Dry.rgb, _Earth.rgb, rough);
                o.turf = GrassBent(turf, wind.bend * h) * (1.0 - palmShade.r);
                Light light = GetMainLight();
                o.ambient = SampleSH(half3(0, 1, 0)) * (1.0 - palmShade.g);
                o.grow = float4(cover * fade, h, saturate(dot(normalize(n + half3(0, 1.5, 0)), light.direction)) * CloudShadow(ground.xz), 0.0);
                o.fogFactor = ComputeFogFactor(o.positionCS.z);
                o.ground = float2(input.positionOS.y, n.y);
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 cell = input.local * 19.0;
                float2 id = floor(cell);
                float r = GroundHash(id);
                float s = GroundHash(id + 71.3);
                float h = input.grow.y;
                float top = 0.3 + 0.7 * r;
                clip(top - h);
                clip(input.grow.x - s);
                float turn = GroundHash(id + 5.7) * 6.2832;
                float2 at = frac(cell) - 0.5 - (float2(GroundHash(id + 13.1), GroundHash(id + 29.7)) - 0.5) * 0.45;
                at = float2(at.x * cos(turn) + at.y * sin(turn), (at.y * cos(turn) - at.x * sin(turn)) * 2.6);
                clip(0.48 * (1.0 - h / top) + 0.03 - length(at));
                float2 q = input.local;
                clip(GroundGreen(input.ground.x, input.ground.y, GroundRough(q), GroundNoise(q * 0.06)) - 0.25 - s * 0.75);
                float3 p = input.positionWS;
                Light light = GetMainLight(TransformWorldToShadowCoord(p));
                half3 c = input.turf * (0.85 + 0.3 * s) * lerp(0.68, 1.12, h / top);
                half3 lit = light.color * (input.grow.z * light.shadowAttenuation) + input.ambient;
                return half4(MixFog(c * lit, input.fogFactor), 1.0);
            }
            ENDHLSL
        }
    }
}
