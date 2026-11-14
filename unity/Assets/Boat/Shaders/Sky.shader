// The sky (Sky.cs): a blue dome with the sun, cirrus high up, and the clouds marched through per pixel,
// after Guerrilla's Nubis clouds (docs/IDEAS.md). Two maps say where cloud is:
//   - the cloud map (_CloudWeather, from the seed): where each cumulus puff is and how tall it is, and
//     patches of altocumulus;
//   - the regional weather (_CloudRegion, WeatherCells, round the camera): r how damp the air is (more,
//     bigger clouds), g how tall clouds grow (towers where a cell is building), b how stormy (one huge
//     dark cumulonimbus with an anvil, rain under it), a a grey sheet of low cloud (stratocumulus,
//     nimbostratus round a storm).
// Each step into a cloud measures the cloud between it and the sun, so tops facing the sun are bright and
// bases grey; far clouds fade into the haze, and the layers curve with the earth. It's a skybox: always
// behind the island and the boats.
//
// The sky itself is the air (Atmosphere.cs, after Hillaire 2020): marched per pixel through Earth's
// Rayleigh, Mie and ozone with the transmittance and multiple-scattering tables, so it's deep blue
// overhead, pale at the horizon, and gold, pink and violet at dusk. The sun reaching each cloud is the
// sun through the air above it: an anvil 11 km up is still gold when the sea is in shadow.
Shader "Boat/Sky"
{
    Properties
    {
        _CloudBase ("Cloud base (m)", Float) = 1500
        _CloudTop ("Tallest cloud top (m)", Float) = 11000
        _CloudCoverage ("Coverage", Float) = 0.85
        _CloudDensity ("Extinction per metre", Float) = 0.03
        _CloudLight ("Sunlight on clouds", Float) = 1.0
        _CirrusCover ("Cirrus", Float) = 0.4
    }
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
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE3D(_CloudShape); SAMPLER(sampler_CloudShape);
            TEXTURE3D(_CloudDetail); SAMPLER(sampler_CloudDetail);
            TEXTURE2D(_CloudWeather); SAMPLER(sampler_CloudWeather);
            TEXTURE2D(_CloudRegion); SAMPLER(sampler_CloudRegion);
            TEXTURE2D(_AtmoTransmittance); SAMPLER(sampler_AtmoTransmittance);
            TEXTURE2D(_AtmoMulti); SAMPLER(sampler_AtmoMulti);
            float _SkyExposure;

            float4 _CloudWeatherRect; // x0, z0, 1 / size
            float4 _CloudRegionRect;  // x0, z0, 1 / size (round the camera, in the world)
            float4 _CloudWind;        // x, z: how far the clouds have drifted (m); y: how far they've boiled; w: time (s)
            float _CloudBase, _CloudTop, _CloudCoverage, _CloudDensity, _CloudLight, _CirrusCover;
            float3 _SunDirection, _SunColor;
            float3 _HorizonColor, _AmbientTop, _AmbientBottom;

            static const float Earth = 6371000.0;
            static const float MaxDistance = 60000.0;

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

            float Rescale(float v, float lo, float hi, float a, float b) { return a + (v - lo) / max(hi - lo, 1e-4) * (b - a); }

            // Where a ray from inside a sphere (centred at the origin) leaves it.
            float Exit(float3 o, float3 d, float r)
            {
                float b = dot(o, d);
                float c = dot(o, o) - r * r;
                return -b + sqrt(max(b * b - c, 0.0));
            }

            // Henyey-Greenstein, scaled so scattering the same way in every direction is 1.
            float Phase(float mu, float g)
            {
                float g2 = g * g;
                return (1.0 - g2) / pow(max(1.0 + g2 - 2.0 * g * mu, 1e-4), 1.5);
            }

            float4 Region(float2 xz)
            {
                return SAMPLE_TEXTURE2D_LOD(_CloudRegion, sampler_CloudRegion, (xz - _CloudRegionRect.xy) * _CloudRegionRect.z, 0);
            }

            // ---- The air (km, 1/km): the same numbers and tables as Atmosphere.cs ----
            static const float AtmoGround = 6360.0, AtmoTop = 6460.0;
            static const float3 RayleighScattering = float3(0.005802, 0.013558, 0.0331);
            static const float3 OzoneAbsorption = float3(0.00065, 0.001881, 0.000085);

            void Air(float h, out float3 rayleigh, out float mie, out float3 extinction)
            {
                float r = exp(-h / 8.0), m = exp(-h / 1.2);
                float ozone = max(0.0, 1.0 - abs(h - 25.0) / 15.0);
                rayleigh = RayleighScattering * r;
                mie = 0.003996 * m;
                extinction = rayleigh + 0.00444 * m + OzoneAbsorption * ozone;
            }

            float ToSphere(float r, float mu, float radius)
            {
                float b = r * mu, c = r * r - radius * radius;
                float disc = b * b - c;
                return disc < 0.0 ? -1.0 : -b + sqrt(disc);
            }

            float ToGround(float r, float mu)
            {
                float b = r * mu, c = r * r - AtmoGround * AtmoGround;
                float disc = b * b - c;
                return (mu >= 0.0 || disc < 0.0) ? -1.0 : -b - sqrt(disc);
            }

            // Sunlight let through from the top of the air to radius r (km) at sun cosine mu.
            float3 AirTransmittance(float r, float mu)
            {
                if (ToGround(r, mu) > 0.0) return 0.0;
                float H = sqrt(AtmoTop * AtmoTop - AtmoGround * AtmoGround);
                float rho = sqrt(max(0.0, r * r - AtmoGround * AtmoGround));
                float d = max(0.0, ToSphere(r, mu, AtmoTop));
                float dmin = AtmoTop - r, dmax = rho + H;
                float2 uv = float2(saturate((d - dmin) / max(dmax - dmin, 1e-4)), saturate(rho / H));
                return SAMPLE_TEXTURE2D_LOD(_AtmoTransmittance, sampler_AtmoTransmittance, uv, 0).rgb;
            }

            float3 AirMulti(float r, float muS)
            {
                float2 uv = float2(saturate(muS * 0.5 + 0.5), saturate((r - AtmoGround) / (AtmoTop - AtmoGround)));
                return SAMPLE_TEXTURE2D_LOD(_AtmoMulti, sampler_AtmoMulti, uv, 0).rgb;
            }

            // The sky's radiance in a direction, for sunlight of 1, marched through the air; and how
            // much of the view gets through (for the sun's disc).
            float3 AirSky(float3 view, float3 sun, out float3 through)
            {
                float r = AtmoGround + max(_WorldSpaceCameraPos.y * 0.001, 0.001);
                float mu = view.y;
                float tg = ToGround(r, mu), tt = ToSphere(r, mu, AtmoTop);
                float len = tg > 0.0 ? tg : tt;
                through = 1.0;
                if (len <= 0.0) return 0.0;
                float nu = dot(view, sun);
                float phaseR = 3.0 / (16.0 * PI) * (1.0 + nu * nu);
                const float g = 0.8;
                float phaseM = 3.0 / (8.0 * PI) * (1.0 - g * g) * (1.0 + nu * nu) / ((2.0 + g * g) * pow(max(1.0 + g * g - 2.0 * g * nu, 1e-4), 1.5));
                float3 T = 1.0, L = 0.0;
                float last = 0.0;
                const int steps = 24;
                for (int s = 0; s < steps; s++)
                {
                    float f = (s + 1.0) / steps, t = len * f * f, dt = t - last;
                    float tm = last + dt * 0.5;
                    last = t;
                    float3 p = float3(0.0, r, 0.0) + view * tm;
                    float pr = length(p);
                    float3 ray, ext;
                    float mie;
                    Air(pr - AtmoGround, ray, mie, ext);
                    float muS = dot(p / pr, sun);
                    float3 single = (ray * phaseR + mie * phaseM) * AirTransmittance(pr, muS);
                    float3 multiple = (ray + mie) * AirMulti(pr, muS);
                    float3 step = exp(-ext * dt);
                    L += T * (single + multiple) * (1.0 - step) / max(ext, 1e-6);
                    T *= step;
                }
                through = tg > 0.0 ? 0.0 : T;
                return L;
            }

            float3 Atmosphere(float3 d, float3 sun)
            {
                float3 through;
                float3 col = AirSky(d, sun, through) * _SkyExposure * _SunColor;
                col += _SunColor * through * smoothstep(0.99955, 0.9998, dot(d, sun)) * 20.0; // the disc
                return col;
            }

            // The sun reaching a height above the sea (m): through the air above it.
            float3 SunAt(float y, float3 sun)
            {
                return _SunColor * AirTransmittance(AtmoGround + y * 0.001, sun.y);
            }

            // Altocumulus: a thin, patchy sheet of small puffs in the middle sky.
            float MidLayer(float3 p, float3 q, float amount)
            {
                const float bottom = 5000.0, thick = 350.0;
                float h = (p.y - bottom) / thick;
                if (h < 0.0 || h > 1.0 || amount < 0.01) return 0.0;
                float profile = saturate(h / 0.3) * saturate((1.0 - h) / 0.4);
                float n = SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, q / 2000.0, 0).r * 0.6
                        + SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, q / 4000.0, 0).r * 0.4;
                return saturate(Rescale(n, 1.0 - amount * profile * 0.8, 1.0, 0.0, 1.0)) * 0.6;
            }

            // A grey sheet of low cloud, lumpy underneath: stratocumulus, or nimbostratus round a storm.
            float LowSheet(float3 p, float3 q, float amount)
            {
                float h = (p.y - _CloudBase - 200.0) / 1000.0;
                if (h < 0.0 || h > 1.0 || amount < 0.01) return 0.0;
                float profile = saturate(h / 0.25) * saturate((1.0 - h) / 0.5);
                float n = SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, q / 1500.0 + 0.6, 0).r * 0.6
                        + SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, q / 600.0 + 0.2, 0).r * 0.4;
                return saturate(Rescale(n, 1.0 - saturate(amount * profile * 1.2), 1.0, 0.0, 1.0)) * 0.6;
            }

            // A storm's anvil: where the tower meets the top of the weather it spreads out flat and wide.
            float Anvil(float3 q, float layer, float storm)
            {
                float band = saturate((layer - 0.78) / 0.05) * saturate((0.95 - layer) / 0.06);
                float amount = saturate(storm * 2.4 - 0.25) * band;
                if (amount < 0.01) return 0.0;
                float n = SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, q / 4000.0 + 0.4, 0).r;
                return saturate(Rescale(n, 1.0 - amount, 1.0, 0.0, 1.0));
            }

            // The cloud's density at a point (x, z flat; y height above the sea), how far up its own cloud
            // the point is (0 its base, 1 its top), and how stormy it is there (darker, denser).
            float Density(float3 p, bool detail, out float local, out float storm)
            {
                local = 0.0;
                storm = 0.0;
                float layer = (p.y - _CloudBase) / (_CloudTop - _CloudBase);
                if (layer < 0.0 || layer > 1.0) return 0.0;
                float2 uv = (p.xz + _CloudWind.xz - _CloudWeatherRect.xy) * _CloudWeatherRect.z;
                float4 w = SAMPLE_TEXTURE2D_LOD(_CloudWeather, sampler_CloudWeather, uv, 0);
                float3 q = float3(p.x + _CloudWind.x, p.y - _CloudWind.y * 0.3, p.z + _CloudWind.z);
                // The weather looked up a few kilometres off, by large slow noise: storms and towers
                // aren't circles. (24 km divides the cloud map's 120 km.)
                float2 warp = float2(SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, float3(q.x / 24000.0, 0.21, q.z / 24000.0), 0).r,
                                     SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, float3(q.x / 24000.0, 0.71, q.z / 24000.0), 0).r) - 0.5;
                float4 rg = Region(p.xz + warp * 9000.0);
                storm = max(rg.b, rg.a * 0.5); // darker under a storm, greyer under a sheet
                float sheets = max(MidLayer(p, q, w.b), LowSheet(p, q, rg.a));
                sheets = max(sheets, Anvil(q, layer, rg.b));

                // Damp air: more and bigger cumulus. A building cell: a mass of towers in its middle. A
                // storm's core: one cloud all the way up to the anvil, narrowing as it rises.
                float core = saturate(rg.b * 2.2 - 0.2) * lerp(1.0, 0.6, layer);
                float tower = saturate(rg.g * 2.2 - 0.15);
                float cover = max(saturate(w.r * _CloudCoverage * lerp(0.25, 1.5, rg.r)), max(core, tower));
                float top = max(w.g * lerp(0.7, 1.4, rg.r), max(tower > 0.01 ? rg.g : 0.0, saturate(rg.b * 2.5)));
                top = max(top, 0.03);
                local = layer / top;
                float boost = 1.0 + 1.5 * storm;
                if (cover < 0.01 || local >= 1.0)
                {
                    local = 1.0;
                    return sheets * boost;
                }
                // A flat base, rounding in fast, then a dome: narrowing toward the top. Tall clouds keep
                // straighter sides (towers), small ones are rounder.
                float profile = saturate(local / 0.04) * (1.0 - pow(saturate(local), lerp(1.6, 4.0, top)));
                // Big lumps (4 km) and smaller ones (1.5 km): both divide the cloud map's 120 km, so the drift wraps unseen.
                float n = SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, q / 4000.0, 0).r * 0.5
                        + SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, q / 1500.0 + 0.31, 0).r * 0.5;
                // Never quite solid: the billows always carve the outline.
                float dens = saturate(Rescale(n, 1.0 - min(cover * profile * 1.1, 0.8), 1.0, 0.0, 1.0)) * 1.5;
                if (!detail || dens <= 0.0) return max(dens, sheets) * boost;
                // Edges: wispy underneath, billowing on top.
                float dn = SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, (q + float3(0, _CloudWind.y, 0)) / 600.0, 0).r;
                float erode = lerp(1.0 - dn, dn, saturate(local * 3.0));
                return max(saturate(Rescale(dens, erode * 0.35, 1.0, 0.0, 1.0)), sheets) * boost;
            }

            // How much cloud lies between a point and the sun (optical depth), in steps that grow outward.
            float TowardSun(float3 p, float3 sun)
            {
                float depth = 0.0, step = 60.0, t = 0.0;
                [unroll] for (int j = 0; j < 6; j++)
                {
                    t += step;
                    float l, s;
                    depth += Density(p + sun * t, false, l, s) * step;
                    step *= 1.9;
                }
                return depth * _CloudDensity;
            }

            float4 Clouds(float3 d, float3 sun, float2 pixel, float jitter, float3 behind)
            {
                if (d.y <= 0.0) return float4(0, 0, 0, 1);
                float3 camera = _WorldSpaceCameraPos;
                float3 o = float3(0.0, Earth + camera.y, 0.0);
                float start = Exit(o, d, Earth + _CloudBase);
                if (start > MaxDistance) return float4(0, 0, 0, 1);
                float end = min(Exit(o, d, Earth + _CloudTop), MaxDistance);
                int steps = (int)clamp((end - start) / 70.0, 48.0, 180.0);
                float ds = (end - start) / steps;
                float t = start + ds * jitter;

                float mu = dot(d, sun);
                float phase = lerp(Phase(mu, -0.15), Phase(mu, 0.7), 0.45);
                float transmit = 1.0;
                float3 light = 0.0;
                float weighted = 0.0, weight = 0.0;
                for (int i = 0; i < 180; i++)
                {
                    if (i >= steps || transmit < 0.01) break;
                    float3 pc = o + d * t;
                    float3 p = float3(camera.x + d.x * t, length(pc) - Earth, camera.z + d.z * t);
                    float local, storm;
                    float dens = Density(p, true, local, storm);
                    if (dens > 0.001)
                    {
                        float od = TowardSun(p, sun);
                        // Sunlight through the cloud, the light scattered round inside it (the slower
                        // fall-off), and the sky's light from above, dimmer at the base and under a storm.
                        float sunlit = max(exp(-od), 0.65 * exp(-0.22 * od));
                        float3 ambient = lerp(_AmbientBottom, _AmbientTop, saturate(local * 1.2)) * lerp(1.0, 0.45, storm);
                        float3 l = SunAt(p.y, sun) * _CloudLight * sunlit * phase + ambient;
                        float sigma = dens * _CloudDensity;
                        float tr = exp(-sigma * ds);
                        light += transmit * l * (1.0 - tr);
                        weighted += transmit * (1.0 - tr) * t;
                        weight += transmit * (1.0 - tr);
                        transmit *= tr;
                    }
                    t += ds;
                }
                // Near clouds stay crisp; the far ones low on the horizon melt into the haze.
                float far = weight > 0.0 ? weighted / weight : start;
                float haze = smoothstep(12000.0, 58000.0, far) * 0.92;
                light = lerp(light, behind * (1.0 - transmit), haze);
                return float4(light, transmit);
            }

            // Rain under a storm: grey curtains from the cloud base to the sea, streaking down.
            float4 Rain(float3 d, float jitter)
            {
                float3 camera = _WorldSpaceCameraPos;
                float upto = d.y > 0.001 ? min((_CloudBase - camera.y) / d.y, 50000.0) : 50000.0;
                const int steps = 24;
                float ds = upto / steps;
                float t = ds * jitter;
                float transmit = 1.0;
                float3 light = 0.0;
                for (int i = 0; i < steps; i++)
                {
                    float3 p = camera + d * t;
                    float rain = saturate((Region(p.xz).b - 0.35) * 2.5);
                    if (rain > 0.0)
                    {
                        float3 q = float3(p.x + _CloudWind.x, p.y + _CloudWind.w * 8.0, p.z + _CloudWind.z);
                        float streak = SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, q / float3(1200.0, 3000.0, 1200.0), 0).r;
                        float sigma = rain * (0.4 + 0.6 * streak) * 0.0003;
                        float tr = exp(-sigma * ds);
                        float3 col = lerp(_AmbientBottom * 0.55, _HorizonColor * 0.8, smoothstep(5000.0, 45000.0, t) * 0.6);
                        light += transmit * col * (1.0 - tr);
                        transmit *= tr;
                    }
                    t += ds;
                }
                return float4(light, transmit);
            }

            // Cirrus: a thin sheet high up, streaked along the wind.
            float3 Cirrus(float3 d, float3 sun, float3 sky)
            {
                if (d.y < 0.01 || _CirrusCover <= 0.0) return sky;
                float t = (11500.0 - _WorldSpaceCameraPos.y) / d.y;
                float2 xz = _WorldSpaceCameraPos.xz + d.xz * t + _CloudWind.xz * 2.0;
                float3 q = float3(xz.x / 30000.0, 0.37, xz.y / 10000.0);
                float n = SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, q, 0).r * 0.7
                        + SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, q * float3(5, 1, 3), 0).r * 0.3;
                float c = saturate((n - (1.0 - _CirrusCover * 0.6)) * 3.0) * smoothstep(0.02, 0.2, d.y);
                float3 col = SunAt(11500.0, sun) * 0.75 * (0.6 + 0.4 * Phase(dot(d, sun), 0.5)) + _AmbientTop * 0.5;
                return lerp(sky, col, c * 0.55);
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 d = normalize(i.direction);
                float3 sun = normalize(_SunDirection);
                float jitter = frac(sin(dot(i.positionCS.xy, float2(12.9898, 78.233))) * 43758.5453);
                // Under a storm or a grey sheet the whole sky is duller.
                float4 here = Region(_WorldSpaceCameraPos.xz);
                float gloom = max(here.b, here.a * 0.6);
                float3 air = Atmosphere(normalize(float3(d.x, max(d.y, 0.0), d.z)), sun);
                float3 sky = Cirrus(d, sun, air) * lerp(1.0, 0.55, gloom);
                float4 c = Clouds(d, sun, i.positionCS.xy, jitter, air);
                float3 col = sky * c.a + c.rgb;
                float4 rain = Rain(d, jitter);
                return half4(rain.rgb + rain.a * col, 1.0);
            }
            ENDHLSL
        }
    }
}
