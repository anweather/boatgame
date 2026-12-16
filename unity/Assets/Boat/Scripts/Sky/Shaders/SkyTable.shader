// The sky's small table (experiment #1106, SkyTable.cs, the default since X47; -sky-march marches instead): the air's colour for sunlight of 1 marched as AirSky marches it, from the eye's height, by bearing from the sun across (its square root, fine near the sun) and by height above the line down (bunched at the line), above the line only, where the sky reads it.
Shader "Hidden/Boat/Sky Table"
{
    SubShader
    {
        ZTest Always
        ZWrite Off
        Cull Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.5

            #include "SkyCommon.hlsl"

            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings { float4 positionCS : SV_POSITION; };

            float _SkyTableEye;
            float2 _SkyTableSize;

            Varyings Vert(Attributes a)
            {
                Varyings o;
                o.positionCS = float4(a.positionOS.xy * 2.0 - 1.0, 0.5, 1.0);
                return o;
            }

            float4 Frag(Varyings i) : SV_Target
            {
                float3 sun = normalize(_SunDirection);
                float3 through;
                return float4(AirSkyAt(AtmoGround + max(_SkyTableEye * 0.001, 0.001), SkyTableView(i.positionCS.xy / _SkyTableSize, sun), sun, through), 1.0);
            }
            ENDHLSL
        }
    }
}
