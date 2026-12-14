// The spray and powder of a calving (W06, IceCalvings and MeteorLooks.IceBurst, Dome, IceCloud): each particle a dense round puff in its colour, lit as a ball would be, white where the sun reaches it and grey-blue beneath and in its own shade, so a burst reads against the white face of the wall; thinned by the air as anything far is, never faded out by the village smoke's near fog.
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
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "../../Air/Shaders/Air.hlsl"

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
                o.positionCS = TransformWorldToHClip(o.world);
                o.color = v.color;
                o.uv = v.uv;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float2 c = i.uv * 2.0 - 1.0;
                float r2 = dot(c, c);
                float puff = saturate(1.0 - r2);
                float edge = puff * puff * (3.0 - 2.0 * puff);
                float3 toEye = normalize(_WorldSpaceCameraPos - i.world);
                float3 right = normalize(cross(float3(0.0, 1.0, 0.0), toEye) + 1e-4);
                float3 up = cross(toEye, right);
                float3 n = normalize(c.x * right + c.y * up + toEye * sqrt(puff));
                Light sun = GetMainLight();
                float facing = saturate(dot(n, sun.direction));
                half3 sky = SampleSH(half3(0.0, 1.0, 0.0));
                half grey = dot(sky, half3(0.3, 0.5, 0.2));
                sky = lerp(grey.xxx, sky, 0.5);
                float under = saturate(-n.y * 0.7 + 0.3);
                float core = 1.0 - 0.15 * r2 * (1.0 - facing);
                half3 lit = i.color.rgb * (sky * lerp(0.95, 0.5, under) + sun.color * facing * 0.65) * core;
                lit = min(lit, 0.93);
                return half4(AiredBy(lit, distance(i.world, _WorldSpaceCameraPos)), i.color.a * edge);
            }
            ENDHLSL
        }
    }
}
