// The spray and powder of a calving (W06, IceCalvings and MeteorLooks.IceBurst, Dome, IceCloud): each particle a puff of fine powder torn into wisps and falling streaks by a noise in the world (W27: not round cotton balls), thin at its edges, lit softly from the sun with light coming through it toward the sun and grey-blue beneath, so a burst reads against the white face of the wall; thinned by the air as anything far is, never faded out by the village smoke's near fog.
Shader "Boat/IceSpray"
{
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
            #include "../../Air/Shaders/Air.hlsl"
            #include "../../World/Shaders/EffectClock.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
                float3 world : TEXCOORD1;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.world = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = BentClip(o.world);
                o.color = v.color;
                o.uv = v.uv;
                return o;
            }

            float SprayHash(float3 c)
            {
                return frac(sin(dot(c, float3(12.9898, 78.233, 37.719))) * 43758.5453);
            }

            float SprayHashOn(float3 i, float3 cells)
            {
                return SprayHash(EffectTile(i, cells));
            }

            float SprayNoise(float3 at, float3 rate)
            {
                float3 cells = EffectCells(rate);
                at += EffectDrift(rate);
                float3 i = floor(at), f = frac(at);
                f = f * f * (3.0 - 2.0 * f);
                float a = lerp(lerp(SprayHashOn(i, cells), SprayHashOn(i + float3(1, 0, 0), cells), f.x), lerp(SprayHashOn(i + float3(0, 1, 0), cells), SprayHashOn(i + float3(1, 1, 0), cells), f.x), f.y);
                float b = lerp(lerp(SprayHashOn(i + float3(0, 0, 1), cells), SprayHashOn(i + float3(1, 0, 1), cells), f.x), lerp(SprayHashOn(i + float3(0, 1, 1), cells), SprayHashOn(i + float3(1, 1, 1), cells), f.x), f.y);
                return lerp(a, b, f.z);
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float2 c = i.uv * 2.0 - 1.0;
                float r2 = dot(c, c);
                float puff = saturate(1.0 - r2);
                float edge = puff * puff * (3.0 - 2.0 * puff);
                float3 falls = float3(0.0, -0.6, 0.0);
                float wisp = SprayNoise(i.world * 0.16, falls * 0.16) * 0.6 + SprayNoise(i.world * 0.47 + 7.0, falls * 0.5) * 0.4;
                float streak = SprayNoise(float3(i.world.x * 0.9, i.world.y * 0.12, i.world.z * 0.9) + 3.0, float3(0.0, 0.5, 0.0));
                float density = saturate((wisp - 0.7 + 0.6 * edge) * 2.2) * lerp(0.55, 1.0, streak);
                float3 toEye = normalize(_WorldSpaceCameraPos - i.world);
                float3 right = normalize(cross(float3(0.0, 1.0, 0.0), toEye) + 1e-4);
                float3 up = cross(toEye, right);
                float3 n = normalize((c.x * right + c.y * up) * 0.45 + toEye * sqrt(puff) + float3(0.0, 0.3, 0.0));
                Light sun = GetMainLight();
                float facing = saturate(dot(n, sun.direction) * 0.6 + 0.4);
                float through = pow(saturate(dot(-toEye, sun.direction)), 6.0) * 0.5;
                half3 sky = SampleSH(half3(0.0, 1.0, 0.0));
                half grey = dot(sky, half3(0.3, 0.5, 0.2));
                sky = lerp(grey.xxx, sky, 0.6);
                float under = saturate(-n.y * 0.6 + 0.25) * (1.0 - density * 0.3);
                half3 lit = i.color.rgb * (sky * lerp(1.0, 0.62, under) + sun.color * (facing * 0.55 + through));
                lit = lerp(lit, lit * half3(0.86, 0.94, 1.0), 1.0 - density);
                lit = min(lit, 0.92);
                return half4(AiredByAt(lit, i.world), i.color.a * edge * density * 0.6);
            }
            ENDHLSL
        }
    }
}
