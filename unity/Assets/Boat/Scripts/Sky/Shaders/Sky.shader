// The sky (Sky.cs): a blue dome with the sun, cirrus high up, and the clouds marched through per pixel,
// after Guerrilla's Nubis clouds (docs/design/IDEAS.md). Two maps say where cloud is:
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
            #pragma use_dxc metal
            #pragma target 3.5
            #pragma multi_compile_fragment _ SKY_FLUFF SKY_LOW_SUN SKY_SEA SKY_COMBED SKY_GLOW SKY_HEAPS SKY_ALL SKY_MIXED
            #pragma multi_compile_fragment _ SKY_KEPT SKY_KEPT_RAYS SKY_KEPT_STARS SKY_KEPT_RAYS_STARS SKY_STARS_HELD
            #pragma multi_compile_fragment _ SKY_STORM
            #pragma multi_compile_fragment _ SKY_CIRRUS_SHEET
            #pragma multi_compile_fragment _ SKY_CLEAR_EVENING

            #include "SkyCommon.hlsl"
            #include "StarField.hlsl"
            #include "SkyOver.hlsl"
            #include "InTheGrey.hlsl"
            #include "SunSeen.hlsl"

            TEXTURE2D(_CloudsTex); SAMPLER(sampler_CloudsTex);
            TEXTURE2D(_CloudRaysTex); SAMPLER(sampler_CloudRaysTex);

            float RaysAgainstAround(float3 d, float rays)
            {
                if (!RaysInIt || rays >= 0.999) return 1.0;
                float3 across = normalize(cross(d, float3(0.0, 1.0, 0.0)) + float3(1e-5, 0.0, 0.0));
                float3 along = cross(across, d);
                float3x3 view = float3x3(_CloudViewRight, _CloudViewUp, _CloudViewForward);
                float3 straight = mul(view, d), sideways = mul(view, across), upwards = mul(view, along), lifted = float3(_CloudViewRight.y, _CloudViewUp.y, _CloudViewForward.y);
                float2 half_ = 0.5 / _CloudViewTan;
                float sum = 0.0;
                [unroll] for (int k = 0; k < 12; k++)
                {
                    float a = k * (PI / 6.0), away = RaysAround * (k % 2 == 0 ? 1.0 : 2.0), size = sqrt(1.0 + away * away);
                    float2 off = away * float2(cos(a), sin(a));
                    float3 n = straight + off.x * sideways + off.y * upwards + max(0.01 * size - d.y - off.y * along.y, 0.0) * lifted;
                    float2 uv = saturate(n.xy / max(n.z, 1e-4 * size) * half_ + 0.5);
                    sum += SAMPLE_TEXTURE2D_LOD(_CloudRaysTex, sampler_CloudRaysTex, uv, 0).r;
                }
                return min(1.0, rays * 12.0 / max(sum, 1e-4));
            }

            float3 _TrueSun;
            float4 _MoonSmall;
            float3 _MoonLight;

            float3 StarSheet(float2 uv, float face, float cells, float share, float bright, float size)
            {
                float2 off;
                float3 h;
                if (!StarInCell(uv, face, cells, share, off, h)) return 0.0;
                float glow = exp(-dot(off, off) / (size * size));
                float how = h.z / share;
                float3 tint = lerp(float3(0.75, 0.85, 1.0), float3(1.0, 0.85, 0.65), frac(h.x * 71.0));
                return tint * (bright * (0.12 + 0.88 * pow(1.0 - how, 5.0)) * glow);
            }

            static const float WayBright = 0.09, WayWide = 0.035, WayHeart = 0.006, WayDust = 0.8, WayPutOut = 4.0;

            float InStars(float3 s, float often, float apart)
            {
                return SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, s * often + apart, 1.0).r;
            }

            float3 MilkyWay(float3 s, float band)
            {
                float fine = InStars(s, 4.1, 0.19), torn = InStars(s, 1.9, 0.59) * 0.6 + fine * 0.4;
                float cloudy = InStars(s, 0.8, 0.31) * 0.4 + InStars(s, 1.9, 0.73) * 0.3 + fine * 0.3;
                float off = band + (InStars(s, 0.7, 0.13) - 0.45) * 0.16 + (torn - 0.45) * 0.14;
                float dust = exp(-off * off / WayHeart) * smoothstep(0.25, 0.65, torn);
                float glow = exp(-band * band / WayWide) * (0.2 + 1.2 * cloudy) * (1.0 - WayDust * dust);
                return lerp(float3(0.62, 0.72, 1.0), float3(1.0, 0.88, 0.75), 0.6 * saturate(exp(-band * band / 0.008) * cloudy)) * WayBright * glow;
            }

            static const float3 WayAxis = normalize(float3(0.45, 0.35, 0.82));

            float StarHeld(float size)
            {
                float share = min(StarSeenWide / size, 1.0);
                return StarsHeld ? share * share : 1.0;
            }

            static const float3 MoonSpread = float3(0.0408, 0.0399, 0.0390);

            float3 MoonGives()
            {
                return StarsHeld ? MoonSpread * _Night.w : 0.0;
            }

#ifdef STARS_MANY
            static float DotWide = 0.0;
#endif

            float3 Stars(float3 d)
            {
                float3 s = ToStars(d);
#ifdef STARS_MANY
                return ManyStars(s, d.y, DotWide) + MilkyWay(s, dot(s, WayAxis)) * (StarThroughAir(d.y).g * exp(-WayPutOut * _StarLook.x));
#else
                float2 uv;
                float face;
                StarFace(s, uv, face);
                float size = max(StarSmallest, SkyPixelSpread * 1.2);
                float held = StarHeld(size);
                float3 col = (StarSheet(uv, face, StarCellsCoarse, StarShareCoarse, 3.0, size * StarCoarseLarger) + StarSheet(uv, face, StarCellsFine, StarShareFine, 0.7, size)) * held;
                float band = dot(s, WayAxis);
                [branch] if (_CloudFluff > 0.0) return col + MilkyWay(s, band) + FigureStars(s, size) * held;
                col += float3(0.6, 0.7, 1.0) * 0.05 * exp(-band * band / 0.025) * (0.35 + 0.65 * Noise2(s.xz * 7.0 + s.y * 3.0, 0.37));
                col += FigureStars(s, size) * held;
                return col;
#endif
            }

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

            static const float StarsNeedClear = 0.8, StarsLeast = 0.12, StarsLeastNear = 1.6, StarsNearFalls = 5.0, StarsFainter = 0.45;

            float3 SilverStars(float3 d, float3 stars, float clear)
            {
                float least = StarsLeast + StarsLeastNear * exp(-acos(clamp(dot(d, _MoonDir.xyz), -1.0, 1.0)) * StarsNearFalls);
                float bright = max(stars.r, max(stars.g, stars.b));
                float kept = saturate(1.0 - least / max(bright, 1e-4)) * StarsFainter * smoothstep(StarsNeedClear, 1.0, clear);
                return stars * lerp(1.0, kept, Silver);
            }

            float3 Night(float3 d, float3 sky, float bodiesShown, float clear)
            {
                float4 moon = Body(d, _MoonDir.xyz, _MoonDir.w, _TrueSun, 0.0);
                float4 small = Body(d, _MoonSmall.xyz, abs(_MoonSmall.w), _TrueSun, 5.0);
                if (_MoonSmall.w < 0.0) small.a *= 1.0 - moon.a;
                else moon.a *= 1.0 - small.a;
                float bodies = saturate(moon.a + small.a);
                moon.a *= bodiesShown;
                small.a *= bodiesShown;
                float3 col = sky;
#ifdef STARS_MANY
                float open = bodiesShown * (1.0 - bodies);
                [branch] if (_Night.x > 0.001) col = SilverSky(d, normalize(_SunDirection), col + NightGlowAt(d)) + SilverStars(d, Stars(d), clear) * (open * _Night.y * _Night.x);
                [branch] if (_EveningStar.w > 0.0) col += EveningStarSeen(d, DotWide) * open;
#else
                if (_Night.x > 0.001) col = SilverSky(d, normalize(_SunDirection), col + NightGlowAt(d)) + (SilverStars(d, Stars(d), clear) * _Night.y + MoonGives()) * bodiesShown
                    * saturate(d.y * 6.0 + 0.1) * (1.0 - bodies) * _Night.x;
#endif
                col += (moon.rgb * moon.a + small.rgb * float3(1.0, 0.85, 0.75) * small.a) * _MoonLight;
                return col;
            }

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
                SkyPixelSpread = length(fwidth(d));
#ifdef STARS_MANY
                DotWide = max(length(ddx(d)), length(ddy(d)));
#endif
                bool under = UnderTheHorizon(d);
                half3 haze = 0.0;
                [branch] if (under || _StormMurk > 0.0 || _FogLook.z > 0.0 || _FogDrifts * _AirAloft.x > 0.0) haze = HazeToward(d);
                [branch] if (_MoonSilver > 0.0 && !CloudsFromPass) haze = lerp(haze, (half3)(_HorizonColor * (dot(haze, Lum) / max(dot(_HorizonColor, Lum), 1e-6))), (half)_MoonSilver);
                if (under) return half4(haze, 1.0);
                float3 sun = normalize(_SunDirection);
                [branch] if (_FogDrifts * _FogLook.x > 0.0) haze = (half3)(haze * lerp(1.0, FogLit(d, sun) / FogLit(normalize(float3(d.x, 0.0, d.z)), sun),
                    smoothstep(FogOneWithTheLine, FogItsOwnFrom, d.y)));
                SkyAir a = SkyAirAt(d, sun);
                float4 c;
                float bands = 1.0;
                if (CloudsFromPass)
                {
                    bool inside;
                    float2 uv = saturate(ViewUV(d, _CloudViewRight, _CloudViewUp, _CloudViewForward, _CloudViewTan, inside));
                    Silver = _MoonSilver;
                    c = SAMPLE_TEXTURE2D_LOD(_CloudsTex, sampler_CloudsTex, uv, 0);
                    [branch] if (c.a < 0.0) return half4(HazeToward(d), 1.0);
                    if (RaysInIt)
                    {
                        [branch] if (max(c.a, a.breaks) > 0.0) bands = RaysAgainstAround(d, SAMPLE_TEXTURE2D_LOD(_CloudRaysTex, sampler_CloudRaysTex, uv, 0).r);
                    }
                    c.a *= bands;
                }
                else
                {
                    float jitter = frac(sin(dot(i.positionCS.xy, float2(12.9898, 78.233))) * 43758.5453);
                    c = CloudsAndRain(d, sun, i.positionCS.xy, jitter, a.air, a.deck, a.breaks);
                }
                float3 night = 0.0;
                float curtains = 1.0;
                float3 behind = a.air;
                [branch] if (_SunDisc > 0.0 && dot(d, sun) > SunSeenFrom) behind = WithTheSun(behind, d, sun, c);
                [branch] if (c.a > 0.0) night = Night(d, behind, 1.0, c.a);
                [branch] if (a.near > 0.0) curtains = RainCurtains(d);
                half3 seen = SkySeen(a, d, sun, night, c, bands, haze, curtains);
                float within = EyeWithinBelt();
                [branch] if (within > 0.0) seen = (half3)lerp(seen, c.rgb, within * (1.0 - c.a));
                [branch] if (_FogDrifts * _AirAloft.x > 0.0) seen = lerp(haze, seen, SkyThroughFog(d.y));
                return half4(seen, 1.0);
            }
            ENDHLSL
        }
    }
}
