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
            TEXTURE2D(_CloudRaysTex); SAMPLER(sampler_CloudRaysTex);
            float _CloudsFromPass;

            float RaysAgainstAround(float3 d, float rays)
            {
                if (rays >= 0.999) return 1.0;
                float3 across = normalize(cross(d, float3(0.0, 1.0, 0.0)) + float3(1e-5, 0.0, 0.0));
                float3 along = cross(across, d);
                float sum = 0.0;
                [unroll] for (int k = 0; k < 12; k++)
                {
                    float a = k * (PI / 6.0);
                    float3 n = normalize(d + RaysAround * (k % 2 == 0 ? 1.0 : 2.0) * (cos(a) * across + sin(a) * along));
                    n = normalize(float3(n.x, max(n.y, 0.01), n.z));
                    bool inside;
                    float2 uv = saturate(ViewUV(n, _CloudViewRight, _CloudViewUp, _CloudViewForward, _CloudViewTan, inside));
                    sum += SAMPLE_TEXTURE2D_LOD(_CloudRaysTex, sampler_CloudRaysTex, uv, 0).r;
                }
                return min(1.0, rays * 12.0 / max(sum, 1e-4));
            }

            // The night sky (D15, Sky.cs): the stars, the moon and its own small moon.
            float4 _Night;          // how much the stars show; their brightness; the seed
            float3 _StarTurnX, _StarTurnY, _StarTurnZ; // from the world to the stars' own sphere (it turns about the pole)
            float3 _StarPole;       // the pole the sky turns about (world): a star stands there
            float3 _NightGlow;      // the night sky's own faint light
            float3 _TrueSun;        // where the sun is, though the light may be the moon's
            float4 _MoonDir;        // the way to the moon; its radius (radians)
            float4 _MoonSmall;      // the way to its small moon; its radius; negative when it is behind the moon
            float3 _MoonLight;      // the lit moon's brightness

            float3 StarHash(float2 cell, float face)
            {
                float3 p = float3(cell, face * 17.0 + _Night.z);
                p = frac(p * float3(0.1031, 0.1030, 0.0973));
                p += dot(p, p.yxz + 33.33);
                return frac((p.xxy + p.yxx) * p.zyx);
            }

            // One sheet of stars on a cube's face: a star in some of its cells, each with its own place,
            // brightness and colour, fixed by the seed.
            float3 StarSheet(float2 uv, float face, float cells, float share, float bright, float size)
            {
                float2 g = (uv * 0.5 + 0.5) * cells;
                float2 cell = floor(g);
                float3 h = StarHash(cell, face);
                if (h.z > share) return 0.0;
                float2 off = (frac(g) - (0.2 + 0.6 * h.xy)) * 2.0 / cells;
                float glow = exp(-dot(off, off) / (size * size));
                float how = h.z / share; // 0 to 1: a few bright, most faint
                float3 tint = lerp(float3(0.75, 0.85, 1.0), float3(1.0, 0.85, 0.65), frac(h.x * 71.0));
                return tint * (bright * (0.12 + 0.88 * pow(1.0 - how, 5.0)) * glow);
            }

            float3 Stars(float3 d)
            {
                float3 s = float3(dot(_StarTurnX, d), dot(_StarTurnY, d), dot(_StarTurnZ, d));
                float3 a = abs(s);
                float2 uv;
                float face;
                if (a.x >= a.y && a.x >= a.z) { uv = s.yz / a.x; face = s.x > 0.0 ? 0.0 : 1.0; }
                else if (a.y >= a.z) { uv = s.xz / a.y; face = s.y > 0.0 ? 2.0 : 3.0; }
                else { uv = s.xy / a.z; face = s.z > 0.0 ? 4.0 : 5.0; }
                // (A star is never smaller than a pixel or two: it would flicker as the view turns.)
                float size = max(0.0016, length(fwidth(d)) * 1.2);
                float3 col = StarSheet(uv, face, 11.0, 0.5, 3.0, size * 1.3) + StarSheet(uv, face, 42.0, 0.55, 0.7, size);
                // The band of far stars across the sky: a faint mottled glow.
                float band = dot(s, normalize(float3(0.45, 0.35, 0.82)));
                col += float3(0.6, 0.7, 1.0) * 0.05 * exp(-band * band / 0.025) * (0.35 + 0.65 * Noise2(s.xz * 7.0 + s.y * 3.0, 0.37));
                // The star at the pole: the one that stands still.
                float away = 1.0 - dot(d, _StarPole);
                col += float3(0.9, 0.95, 1.0) * 4.0 * exp(-away * 2.0 / (size * size * 2.0));
                return col;
            }

            // A round body lit by the sun: its lit side toward where the sun is, so its phase is right.
            float4 Body(float3 d, float3 m, float r, float3 sun, float mottle)
            {
                float c = dot(d, m);
                if (c < cos(r * 1.1)) return 0.0;
                float3 side = normalize(cross(m, float3(0.0, 1.0, 0.0))), up = cross(side, m);
                float2 q = float2(dot(d, side), dot(d, up)) / sin(r);
                float rr = dot(q, q);
                float3 n = q.x * side + q.y * up - sqrt(saturate(1.0 - rr)) * m;
                float lit = saturate(dot(n, sun) * 4.0);
                float tone = 0.72 + 0.28 * Noise2(q * 2.3 + mottle, 0.61) - 0.18 * Noise2(q * 6.0 + mottle, 0.13);
                return float4(lit * tone + 0.012, lit * tone + 0.012, lit * tone + 0.012, saturate((1.0 - sqrt(rr)) * 14.0));
            }

            float3 Night(float3 d, float3 sky)
            {
                float above = smoothstep(-0.01, 0.03, d.y);
                float4 moon = Body(d, _MoonDir.xyz, _MoonDir.w, _TrueSun, 0.0);
                float4 small = Body(d, _MoonSmall.xyz, abs(_MoonSmall.w), _TrueSun, 5.0);
                if (_MoonSmall.w < 0.0) small.a *= 1.0 - moon.a; // behind the moon
                else moon.a *= 1.0 - small.a;
                float bodies = saturate(moon.a + small.a);
                float3 col = sky;
                if (_Night.x > 0.001) col += (Stars(d) * _Night.y * saturate(d.y * 6.0 + 0.1) * (1.0 - bodies) + _NightGlow * (1.0 - 0.5 * saturate(d.y))) * _Night.x * above;
                col += (moon.rgb * moon.a + small.rgb * float3(1.0, 0.85, 0.75) * small.a) * _MoonLight * above;
                return col;
            }

            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 direction : TEXCOORD0;
            };

            float4 _FogLook;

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
                if (_CloudsFromPass > 0.5 && d.y < _SeaHidesBelow) return half4(0.0, 0.0, 0.0, 1.0);
                float3 sun = normalize(_SunDirection);
                // Under a storm or a grey sheet the whole sky is duller.
                float4 here = Region(_WorldSpaceCameraPos.xz);
                float4 sheets = Region2(_WorldSpaceCameraPos.xz);
                float gloom = max(max(here.b, here.a * 0.6), max(sheets.b * 0.8, sheets.a * 0.7));
                float3 air = Atmosphere(normalize(float3(d.x, max(d.y, 0.0), d.z)), sun);
                float3 sky = Veils(d, sun, Cirrus(d, sun, Night(d, air))) * lerp(1.0, 0.55, gloom);
                float4 c;
                bool inside;
                float2 uv = ViewUV(d, _CloudViewRight, _CloudViewUp, _CloudViewForward, _CloudViewTan, inside);
                if (_CloudsFromPass > 0.5 && inside)
                {
                    c = SAMPLE_TEXTURE2D_LOD(_CloudsTex, sampler_CloudsTex, uv, 0); // traced at low res, kept over frames
                    c.a *= RaysAgainstAround(d, SAMPLE_TEXTURE2D_LOD(_CloudRaysTex, sampler_CloudRaysTex, uv, 0).r);
                }
                else
                {
                    // No cloud pass for this camera (a reflection probe, the Scene view): march here, fewer steps.
                    float jitter = frac(sin(dot(i.positionCS.xy, float2(12.9898, 78.233))) * 43758.5453);
                    c = CloudsAndRain(d, sun, i.positionCS.xy, jitter, air);
                }
                float3 seen = c.rgb + sky * c.a;
                if (_FogLook.z > 0.0)
                {
                    float through = exp(-_FogLook.z / max(d.y, 0.02));
                    seen = lerp(unity_FogColor.rgb, seen, through);
                }
                return half4(seen, 1.0);
            }
            ENDHLSL
        }
    }
}
