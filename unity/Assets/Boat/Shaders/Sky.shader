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
            #include "StarField.hlsl"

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
            float3 _NightGlow;      // the night sky's own faint light
            float3 _TrueSun;        // where the sun is, though the light may be the moon's
            float4 _MoonDir;        // the way to the moon; its radius (radians)
            float4 _MoonSmall;      // the way to its small moon; its radius; negative when it is behind the moon
            float3 _MoonLight;      // the lit moon's brightness

            // One sheet of stars on a cube's face: a star in some of its cells, each with its own place,
            // brightness and colour, fixed by the seed.
            float3 StarSheet(float2 uv, float face, float cells, float share, float bright, float size)
            {
                float2 off;
                float3 h;
                if (!StarInCell(uv, face, cells, share, off, h)) return 0.0;
                float glow = exp(-dot(off, off) / (size * size));
                float how = h.z / share; // 0 to 1: a few bright, most faint
                float3 tint = lerp(float3(0.75, 0.85, 1.0), float3(1.0, 0.85, 0.65), frac(h.x * 71.0));
                return tint * (bright * (0.12 + 0.88 * pow(1.0 - how, 5.0)) * glow);
            }

            float3 Stars(float3 d)
            {
                float3 s = ToStars(d);
                float2 uv;
                float face;
                StarFace(s, uv, face);
                // (A star is never smaller than a pixel or two: it would flicker as the view turns.)
                float size = max(StarSmallest, length(fwidth(d)) * 1.2);
                float3 col = StarSheet(uv, face, StarCellsCoarse, StarShareCoarse, 3.0, size * StarCoarseLarger) + StarSheet(uv, face, StarCellsFine, StarShareFine, 0.7, size);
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

            float3 Night(float3 d, float3 sky, float bodiesShown)
            {
                float above = smoothstep(-0.01, 0.03, d.y);
                float4 moon = Body(d, _MoonDir.xyz, _MoonDir.w, _TrueSun, 0.0);
                float4 small = Body(d, _MoonSmall.xyz, abs(_MoonSmall.w), _TrueSun, 5.0);
                if (_MoonSmall.w < 0.0) small.a *= 1.0 - moon.a; // behind the moon
                else moon.a *= 1.0 - small.a;
                float bodies = saturate(moon.a + small.a);
                moon.a *= bodiesShown;
                small.a *= bodiesShown;
                float3 col = sky;
                if (_Night.x > 0.001) col += (Stars(d) * bodiesShown * _Night.y * saturate(d.y * 6.0 + 0.1) * (1.0 - bodies) + _NightGlow * (1.0 - 0.5 * saturate(d.y))) * _Night.x * above;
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
            float _SeaLevel;
            static const float MurkDepth = 0.4;
            static const float UnderSeaFrom = 0.0005, UnderSeaTo = 0.008, HazeSeenAt = 0.004, OverSeaSeenAt = 0.0005;
            static const int RainToHorizonSteps = 12;
            static const float SeaHiddenShade = 0.55;
            static const float DryDeckHaze = 0.12, WetDeckHazeFull = 0.3;

            float SeaHeight() { return max(_WorldSpaceCameraPos.y - _SeaLevel, 0.5); }

            bool UnderSeaHorizon(float3 d)
            {
                float dip = sqrt(2.0 * SeaHeight() * WorldBend());
                return _CloudsFromPass > 0.5 && d.y < -dip - UnderSeaFrom && d.y > -dip - UnderSeaTo;
            }

            float4 AirToSeaHorizon(float3 d, float2 uv, bool inside, float3 air)
            {
                float4 rain = RainWithin(d, 0.5, sqrt(2.0 * SeaHeight() * Earth), RainToHorizonSteps, air);
                if (inside) rain.a *= RaysAgainstAround(d, SAMPLE_TEXTURE2D_LOD(_CloudRaysTex, sampler_CloudRaysTex, uv, 0).r);
                return rain;
            }
            static const float BreakHazeInFront = 0.6, BreakHazePhase = 0.8;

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
                bool hazeOnly = UnderSeaHorizon(d);
                if (_CloudsFromPass > 0.5 && d.y < _SeaHidesBelow && !hazeOnly) return half4(unity_FogColor.rgb * SeaHiddenShade, 1.0);
                if (hazeOnly) d = normalize(float3(normalize(d.xz + float2(1e-6, 0.0)), HazeSeenAt).xzy);
                else if (_CloudsFromPass > 0.5 && d.y < OverSeaSeenAt) d = normalize(float3(normalize(d.xz + float2(1e-6, 0.0)), OverSeaSeenAt).xzy);
                float3 sun = normalize(_SunDirection);
                // Under a storm or a grey sheet the whole sky is duller.
                float4 here = Region(_WorldSpaceCameraPos.xz);
                float4 sheets = Region2(_WorldSpaceCameraPos.xz);
                float gloom = max(max(here.b, here.a * 0.6), max(sheets.b * 0.8, sheets.a * 0.7));
                float under, near, beyond;
                float deck = DeckAlong(d, under, near, beyond);
                float breaks = SunBreaksThrough(sun);
                float open = breaks * TowardSunLobe(d, sun) * (1.0 - beyond);
                float shut = 1.0 - open;
                float3 atmos = Atmosphere(normalize(float3(d.x, max(d.y, 0.0), d.z)), sun, hazeOnly ? 0.0 : _SunDisc);
                float3 air = ShadedByDeck(atmos, under * shut);
                float3 sky = lerp(Veils(d, sun, Cirrus(d, sun, Night(d, air, hazeOnly ? 0.0 : 1.0))) * lerp(1.0, 0.55, gloom * shut), DeckGrey(atmos), deck * shut);
                float4 c;
                float bands = 1.0;
                bool inside;
                float2 uv = ViewUV(d, _CloudViewRight, _CloudViewUp, _CloudViewForward, _CloudViewTan, inside);
                [branch] if (hazeOnly)
                {
                    c = AirToSeaHorizon(d, uv, inside, air);
                    if (inside)
                    {
                        float4 far = SAMPLE_TEXTURE2D_LOD(_CloudsTex, sampler_CloudsTex, uv, 0);
                        c = float4(c.rgb + c.a * far.rgb, c.a * far.a);
                    }
                }
                else if (_CloudsFromPass > 0.5 && inside)
                {
                    c = SAMPLE_TEXTURE2D_LOD(_CloudsTex, sampler_CloudsTex, uv, 0); // traced at low res, kept over frames
                    bands = RaysAgainstAround(d, SAMPLE_TEXTURE2D_LOD(_CloudRaysTex, sampler_CloudRaysTex, uv, 0).r);
                    c.a *= bands;
                }
                else
                {
                    // No cloud pass for this camera (a reflection probe, the Scene view): march here, fewer steps.
                    float jitter = frac(sin(dot(i.positionCS.xy, float2(12.9898, 78.233))) * 43758.5453);
                    c = CloudsAndRain(d, sun, i.positionCS.xy, jitter, air);
                }
                sky = lerp(sky, unity_FogColor.rgb, smoothstep(0.0, MurkShieldFull, _StormMurk));
                float wet = saturate(max(here.b, sheets.b) / WetDeckHazeFull);
                float3 seen = HazeUnderDeck(c.rgb + sky * c.a, d, atmos, near * shut * lerp(DryDeckHaze, 1.0, wet));
                [branch] if (breaks > 0.0 && !hazeOnly)
                    seen += SunAt(0.0, sun) * (BreakHazeInFront * breaks * saturate(1.0 - c.a) * bands * Phase(dot(d, sun), BreakHazePhase) / Phase(1.0, BreakHazePhase));
                if (_FogLook.z > 0.0)
                {
                    float through = exp(-_FogLook.z / max(d.y, 0.02));
                    seen = lerp(unity_FogColor.rgb, seen, through);
                }
                if (_StormMurk > 0.0)
                {
                    float far = MurkDepth * _StormMurk / max(d.y, 0.02);
                    seen = lerp(unity_FogColor.rgb, seen, exp(-far * far));
                }
                return half4(seen, 1.0);
            }
            ENDHLSL
        }
    }
}
