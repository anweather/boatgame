// The words of a talk in the air (D50, WordsShown), laid over the finished picture (OverPicture) in the eye's own space, so nothing in
// the world stands before them; colours linear, as the picture is after its tone.
// Glow: a soft dark round each word, only as dark as what is behind it asks (_Glow.x: the most light that may stand there, WordsLaid.Darkest).
// Letters: the cover of the font's picture, the word being said a little brighter. Cloth: a special moment's, unrolled to _Cloth.x (WordsCloth).
// Brightest: the most of each few dots of the picture, for the glow.
Shader "Boat/WordsInAir"
{
    Properties
    {
        _BaseColor ("Colour", Color) = (1, 1, 1, 1)
        _BaseMap ("The font's letters, or the cloth", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        ZWrite Off
        ZTest Always
        Cull Off

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "../../../Air/Shaders/Air.hlsl"

        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);
        TEXTURE2D(_WordsBehindNear);
        TEXTURE2D(_WordsBehindWide);
        float4 _BaseColor;
        float4 _Glow;
        float4 _Cloth;
        float4 _WordsPicture;

        struct LaidIn { float4 positionOS : POSITION; float4 uv : TEXCOORD0; float4 color : COLOR; };
        struct LaidOut { float4 positionCS : SV_POSITION; float4 uv : TEXCOORD0; float4 color : COLOR; };

        LaidOut LaidVert(LaidIn v)
        {
            LaidOut o;
            o.positionCS = BentClip(TransformObjectToWorld(v.positionOS.xyz));
            o.uv = v.uv;
            o.color = v.color;
            return o;
        }
        ENDHLSL

        Pass
        {
            Name "Glow"
            Blend One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex LaidVert
            #pragma fragment Frag

            half4 Frag(LaidOut i) : SV_Target
            {
                float2 at = i.positionCS.xy * _WordsPicture.xy;
                float3 near = SAMPLE_TEXTURE2D_LOD(_WordsBehindNear, sampler_LinearClamp, at, 0).rgb;
                float3 wide = SAMPLE_TEXTURE2D_LOD(_WordsBehindWide, sampler_LinearClamp, at, 0).rgb;
                float behind = max(dot(near, float3(0.2126, 0.7152, 0.0722)), dot(wide, float3(0.2126, 0.7152, 0.0722)));
                float need = behind <= _Glow.x ? 0.0 : 1.0 - _Glow.x / behind;
                float2 past = max(abs(i.uv.xy) - i.uv.zw, 0.0);
                float soft = smoothstep(1.0, 0.0, saturate(length(past) / _Glow.y));
                float much = max(need, _Glow.z) * pow(soft, lerp(2.0, 0.75, need)) * i.color.a;
                return half4(0.0, 0.0, 0.0, much);
            }
            ENDHLSL
        }

        Pass
        {
            Name "Letters"
            Blend One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex LaidVert
            #pragma fragment Frag

            half4 Frag(LaidOut i) : SV_Target
            {
                half cover = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv.xy).a * i.color.a;
                clip(_Cloth.x - i.uv.z);
                return half4(lerp(_BaseColor.rgb, 1.0, i.color.r) * cover, cover);
            }
            ENDHLSL
        }

        Pass
        {
            Name "Cloth"
            Blend One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex LaidVert
            #pragma fragment Frag

            half4 Frag(LaidOut i) : SV_Target
            {
                float roll = _Cloth.y, open = _Cloth.x, end = open * (1.0 + roll);
                clip(end - i.uv.x);
                float k = saturate((i.uv.x - (end - roll)) / roll);
                bool rolled = open < 0.999 && k > 0.0;
                half3 woven = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, rolled ? float2(0.012 + 0.02 * k, i.uv.y) : i.uv.xy).rgb;
                float light = rolled ? 0.45 + 0.75 * sqrt(saturate(1.0 - (k * 2.0 - 1.0) * (k * 2.0 - 1.0))) : 1.0 + 0.09 * i.uv.z;
                float shade = rolled || open >= 0.999 ? 1.0 : 1.0 - 0.35 * smoothstep(end - roll * 2.2, end - roll, i.uv.x);
                return half4(saturate(woven * light * shade), 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "Brightest"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            half4 Frag(Varyings i) : SV_Target
            {
                float2 apart = _BlitTexture_TexelSize.xy;
                half3 most = 0.0;
                [unroll] for (int k = 0; k < 4; k++) most = max(most, SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_LinearClamp, i.texcoord + (float2(k & 1, k >> 1) * 2.0 - 1.0) * apart, 0).rgb);
                return half4(most, 1.0);
            }
            ENDHLSL
        }
    }
}
