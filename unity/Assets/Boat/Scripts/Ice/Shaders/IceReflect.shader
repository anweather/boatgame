// The ice wall mirrored in the water at its foot (W03, IceWallDrawn): its face drawn upside down under the sea's line, lit as the wall is (IceFace.hlsl), laid over the sea at the depth where the eye's ray meets the water so a boat before it hides it, strongest in a calm and gone by a rough sea (_IceSeaHeight, the sea's significant height through IceFaces.SeaHeight), broken into ripples along the water and fading with distance.
Shader "Boat/IceReflect"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-90" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Cull Front
            ZWrite Off
            ZTest LEqual
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ LOW_HAZE
            #define AIR_LOOKS
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "../../Air/Shaders/CloudShadow.hlsl"
            #include "../../Air/Shaders/Air.hlsl"
            #include "IceWall.hlsl"
            #define ICE_MIRROR
        #include "IceFace.hlsl"

            float _IceSeaHeight;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
                float2 look : TEXCOORD1;
                float3 shelter : TEXCOORD2;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float3 mirroredWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
                float2 look : TEXCOORD3;
                float3 shelter : TEXCOORD4;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                float3 w = TransformObjectToWorld(input.positionOS.xyz);
                float3 m = float3(w.x, 2.0 * ICE_SEA_LEVEL - w.y, w.z);
                o.mirroredWS = m;
                o.positionCS = TransformWorldToHClip(EarthBent(m));
                o.normalWS = TransformObjectToWorldNormal(input.normalOS);
                o.uv = input.uv;
                o.look = input.look;
                o.shelter = input.shelter;
                return o;
            }

            half4 Frag(Varyings input, out float depth : SV_Depth) : SV_Target
            {
                float3 m = input.mirroredWS;
                float3 p = float3(m.x, 2.0 * ICE_SEA_LEVEL - m.y, m.z);
                float3 eye = _WorldSpaceCameraPos;
                float down = eye.y - m.y;
                clip(down - 0.01);
                float3 hit = eye + (m - eye) * saturate((eye.y - ICE_SEA_LEVEL) / max(down, 1e-3));
                float4 hc = TransformWorldToHClip(EarthBent(hit));
                depth = hc.z / hc.w;
                float away = length(hit.xz - eye.xz);
                float calm = saturate(1.0 - (_IceSeaHeight - 0.25) / 1.1);
                float grazing = saturate(1.0 - (eye.y - ICE_SEA_LEVEL) / max(away, 1.0) * 6.0);
                float ripple = IceNoiseMoving(hit.xz * float2(0.04, 0.5), float2(0.0, 0.35)) * 0.6 + IceNoiseMoving(hit.xz * float2(0.15, 1.6), float2(0.0, -0.6)) * 0.4;
                float fade = 1.0 - smoothstep(5000.0, 14000.0, away);
                float alpha = calm * fade * lerp(0.3, 0.62, grazing) * lerp(0.45, 1.0, ripple) * (1.0 - 0.6 * saturate((p.y - ICE_SEA_LEVEL) / 400.0));
                clip(alpha - 0.004);
                float3 n = normalize(input.normalWS);
                float deep = saturate(input.look.x / 28.0);
                IceSurface s = IceShaped(input.uv.x, p.y - ICE_SEA_LEVEL, n, input.uv.y);
                float sheltered = IceSheltered(input.shelter);
                half3 colour = IceLit(p, s.n, FaceColour(input.uv.x, p.y - ICE_SEA_LEVEL, deep, input.look.y, n, s, input.uv.y), deep, s.hollow, s.sun * sheltered, s.sky * IceTucked(input.shelter), saturate(s.groove + 0.4 * saturate(1.0 - (p.y - ICE_SEA_LEVEL) / 25.0) + 0.2));
                colour *= half3(0.78, 0.86, 0.9) * lerp(0.85, 1.05, ripple);
                return half4(AiredToward(DulledFar(colour, m, 0.0), m), alpha);
            }
            ENDHLSL
        }
    }
}
