// The sky (Sky.cs): a blue dome with the sun, cirrus high up, and the clouds marched through per pixel,
// after Guerrilla's Nubis clouds (docs/IDEAS.md). Two maps say where cloud is:
//   - the footprints (_CloudFoot, Sky.cs): round cells a few kilometres across, where clouds stand;
//     cut by how damp the air is they're separate cumulus or join into a deck (SkyCommon.hlsl, Density);
//   - the regional weather (_CloudRegion, WeatherCells, round the camera): r how damp the air is (more,
//     bigger clouds), g how tall clouds grow (towers where a cell is building), b how stormy (one huge
//     dark cumulonimbus with an anvil, rain under it), a a grey sheet of low cloud (stratocumulus,
//     nimbostratus round a storm).
// Each step into a cloud measures the cloud between it and the sun, so tops facing the sun are bright and
// bases grey; far clouds fade into the haze, and the layers curve with the earth. It's a skybox: always
// behind the island and the boats. The clouds are traced by the cloud pass (CloudFeature,
// CloudPass.shader) at low resolution and smoothed over frames; this composites them, and marches them
// itself only for cameras the pass doesn't run for. The shared code is SkyCommon.hlsl.
//
// The sky itself is the air (Atmosphere.cs, after Hillaire 2020): marched per pixel through Earth's
// Rayleigh, Mie and ozone with the transmittance and multiple-scattering tables, so it's deep blue
// overhead, pale at the horizon, and gold, pink and violet at dusk. The sun reaching each cloud is the
// sun through the air above it: an anvil 11 km up is still gold when the sea is in shadow.
Shader "Boat/Sky"
{
    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" "RenderPipeline" = "UniversalPipeline" }
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.5

            #include "SkyCommon.hlsl"

            TEXTURE2D(_CloudsTex); SAMPLER(sampler_CloudsTex);
            float _CloudsFromPass;

            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 direction : TEXCOORD0;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.direction = v.positionOS.xyz;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 d = normalize(i.direction);
                float3 sun = normalize(_SunDirection);
                // Under a storm or a grey sheet the whole sky is duller.
                float4 here = Region(_WorldSpaceCameraPos.xz);
                float4 sheets = Region2(_WorldSpaceCameraPos.xz);
                float gloom = max(max(here.b, here.a * 0.6), max(sheets.b * 0.8, sheets.a * 0.7));
                float3 air = Atmosphere(normalize(float3(d.x, max(d.y, 0.0), d.z)), sun);
                float3 sky = Veils(d, sun, Cirrus(d, sun, air)) * lerp(1.0, 0.55, gloom);
                float4 c;
                bool inside;
                float2 uv = ViewUV(d, _CloudViewRight, _CloudViewUp, _CloudViewForward, _CloudViewTan, inside);
                if (_CloudsFromPass > 0.5 && inside)
                    c = SAMPLE_TEXTURE2D_LOD(_CloudsTex, sampler_CloudsTex, uv, 0); // traced at low res, kept over frames
                else
                {
                    // No cloud pass for this camera (a reflection probe, the Scene view): march here, fewer steps.
                    float jitter = frac(sin(dot(i.positionCS.xy, float2(12.9898, 78.233))) * 43758.5453);
                    c = CloudsAndRain(d, sun, i.positionCS.xy, jitter, air);
                }
                return half4(c.rgb + sky * c.a, 1.0);
            }
            ENDHLSL
        }
    }
}
