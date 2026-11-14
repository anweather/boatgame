// The sky's shared code (Sky.shader, the skybox; CloudPass.shader, the clouds traced at low resolution
// and kept from frame to frame): the air (Atmosphere.cs, after Hillaire 2020), the cloud density (two
// maps: the seeded cloud map and the regional weather round the camera), the march toward the sun, rain
// and cirrus. See Sky.shader for what each part draws.
#ifndef BOAT_SKY_COMMON
#define BOAT_SKY_COMMON

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

TEXTURE3D(_CloudShape); SAMPLER(sampler_CloudShape);
TEXTURE3D(_CloudDetail); SAMPLER(sampler_CloudDetail);
TEXTURE2D(_CloudRegion); SAMPLER(sampler_CloudRegion);
TEXTURE2D(_AtmoTransmittance); SAMPLER(sampler_AtmoTransmittance);
TEXTURE2D(_AtmoMulti); SAMPLER(sampler_AtmoMulti);
float _SkyExposure;
// How many steps the cloud march takes, as a share: the cloud pass (CloudPass.shader) traces at full
// count at low resolution; the skybox's own march (reflection probes, the Scene view) takes fewer.
float _CloudStepScale;

float4 _CloudRegionRect;  // x0, z0, 1 / size (round the camera, in the world)
float2 _CloudWindDir;     // the way the clouds drift (x, z), for their tops leaning downwind
float4 _CloudWind;        // x, z: how far the clouds have drifted (m); y: how far they've boiled; w: time (s)
float _CloudBase, _CloudTop, _CloudCoverage, _CloudDensity, _CloudLight, _CirrusCover;
float3 _SunDirection, _SunColor;
float3 _HorizonColor, _AmbientTop, _AmbientBottom;

static const float Earth = 6371000.0;
static const float MaxDistance = 60000.0;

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

// A 2D noise: a slice of the tiling shape noise (its scales divide the 120 km the clouds wrap at).
float Noise2(float2 xz, float slice)
{
    return SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, float3(xz.x, slice, xz.y), 0).r;
}

// Altocumulus: a thin, patchy sheet of small puffs in the middle sky, in patches tens of km across.
float MidLayer(float3 p, float3 q)
{
    const float bottom = 5000.0, thick = 350.0;
    float h = (p.y - bottom) / thick;
    if (h < 0.0 || h > 1.0) return 0.0;
    float amount = saturate((Noise2(q.xz / 40000.0, 0.91) - 0.55) * 4.0);
    if (amount < 0.01) return 0.0;
    float profile = saturate(h / 0.3) * saturate((1.0 - h) / 0.4);
    float n = SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, q / 2000.0, 0).r * 0.6
            + SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, q / 4000.0, 0).r * 0.4;
    return saturate(Rescale(n, 1.0 - amount * profile * 0.8, 1.0, 0.0, 1.0)) * 0.6;
}

// A grey sheet of low cloud, lumpy underneath: nimbostratus round a storm.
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

// The cloud's density at a point (x, z flat; y height above the sea), how far up its own cloud the point
// is (0 its base, 1 its top), and how stormy it is there (darker, denser). After Guerrilla's Nubis (2017,
// 2022), the clouds are fields, not puffs:
//   - coverage: smooth and large, the air mass (the regional humidity) varied by broad 6 km footprints;
//     the clouds themselves are the 3D noise times the height profile, cut at one minus the coverage
//     (Nubis 2017): dry air leaves the noise's peaks, round cumulus in clusters; damp air lets nearly all
//     of it through, a deck with holes;
//   - type, 0 stratus to 1 cumulus: decks (where it's overcast) are thin with flat tops, cumulus taller
//     and domed; a building weather cell lifts its thickest footprints into towers, a storm's core goes
//     all the way up to the anvil;
//   - towers and storms are solid masses that the noise only shapes outside; tops lean downwind (wind
//     shear), so towers aren't upright columns.
// Level of detail: dist is the distance along the view ray (m), or below 0 for the march toward the sun,
// which needs no edge detail. Overhead the edges get a second, finer octave of billows; far off the edge
// detail fades out (it's smaller than a pixel there).
float Density(float3 p, float dist, out float local, out float storm)
{
    local = 0.0;
    storm = 0.0;
    float layer = (p.y - _CloudBase) / (_CloudTop - _CloudBase);
    if (layer < 0.0 || layer > 1.0) return 0.0;
    // Higher up, the cloud is found downwind of its base: up to 2.5 km at the top of the sky.
    float2 lean = _CloudWindDir * layer * 2500.0;
    float3 q = float3(p.x + _CloudWind.x - lean.x, p.y - _CloudWind.y * 0.3, p.z + _CloudWind.z - lean.y);
    // The weather looked up a few kilometres off, by large slow noise: storms and towers aren't
    // circles. (24 km divides the clouds' 120 km.)
    float2 warp = float2(Noise2(q.xz / 24000.0, 0.21), Noise2(q.xz / 24000.0, 0.71)) - 0.5;
    float4 rg = Region(p.xz - lean + warp * 9000.0);
    storm = max(rg.b, rg.a * 0.5); // darker under a storm, greyer under a sheet
    float sheets = max(MidLayer(p, q), LowSheet(p, q, rg.a));
    sheets = max(sheets, Anvil(q, layer, rg.b));
    float boost = 1.0 + 1.5 * storm;

    // Coverage is smooth and large: the air mass (the regional humidity), varied by broad 6 km
    // footprints. The clouds themselves come from the 3D noise (Nubis 2017): noise times the height
    // profile, cut where it falls below one minus the coverage. Low coverage leaves the noise's peaks
    // in the middle of the layer, round cumulus; high coverage lets nearly all of it through, a deck.
    float broad = Noise2(q.xz / 6000.0, 0.13);
    float air = saturate(rg.r * _CloudCoverage);
    float cover = saturate(air * (0.35 + 0.8 * broad));
    // Type: cumulus by default, varying over tens of km; toward stratocumulus where it's overcast.
    float type = saturate(0.7 + (Noise2(q.xz / 20000.0, 0.77) - 0.5) * 0.6 - rg.a * 0.5);
    // Heights, as shares of the sky's cloud layer (1.5 to 11 km): decks under 1 km thick, cumulus
    // about 2 km; a building cell's towers rise from its broadest footprints; a storm's core to the top.
    float top = lerp(0.07, 0.2, type);
    // Soft ramps, not steps: a hard edge in the weather becomes a wall in the sky.
    float tower = rg.g * smoothstep(0.3, 0.75, broad);
    float core = smoothstep(0.05, 0.85, rg.b);
    top = max(max(top, tower), saturate(core * 2.5));
    cover = max(cover, max(saturate(tower * 1.6), core) * 0.85);
    local = layer / max(top, 0.03);
    if (cover < 0.02 || local >= 1.0)
    {
        local = 1.0;
        return sheets * boost;
    }
    // The height profile: a flat base, then flat-topped (a deck) or domed (cumulus); tall clouds keep
    // their width high up.
    float bottom = saturate(local / lerp(0.15, 0.06, type));
    float roof = pow(saturate(1.0 - local), lerp(lerp(0.35, 1.0, type), 0.5, saturate((top - 0.25) * 3.0)));
    float gradient = bottom * roof;
    // Big lumps (4 km) and smaller ones (1.5 km), shaped by the profile, cut by the coverage.
    float n = SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, q / 4000.0, 0).r * 0.6
            + SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, q / 1500.0 + 0.31, 0).r * 0.4;
    float tall = saturate((top - 0.25) * 3.0);
    float dens = saturate(Rescale(n * gradient, 1.0 - cover, 1.0, 0.0, 1.0)) * cover * 3.0;
    float detail = dist < 0.0 ? 0.0 : 1.0 - smoothstep(25000.0, 50000.0, dist);
    if (detail <= 0.0 || dens <= 0.0) return max(dens, sheets) * boost;
    // Edges: wispy underneath, billowing on top. Near, a finer octave (150 m) on top of the 600 m one.
    float3 dq = q + float3(0, _CloudWind.y, 0);
    float dn = SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, dq / 600.0, 0).r;
    float fine = 1.0 - smoothstep(3000.0, 12000.0, dist);
    if (fine > 0.0)
        dn = lerp(dn, dn * 0.65 + SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, dq / 150.0 + 0.37, 0).r * 0.35, fine);
    float erode = lerp(1.0 - dn, dn, saturate(local * 3.0 + tall));
    return max(saturate(Rescale(dens, erode * lerp(0.2, 0.1, tall) * detail, 1.0, 0.0, 1.0)), sheets) * boost;
}

// How much cloud lies between a point and the sun (optical depth), in steps that grow outward.
// Far clouds take fewer samples (samples 3, near 6) over the same reach.
float TowardSun(float3 p, float3 sun, int samples)
{
    float depth = 0.0, step = samples >= 6 ? 60.0 : 60.0 * 3.61 * 1.9, t = 0.0;
    for (int j = 0; j < 6; j++)
    {
        if (j >= samples) break;
        t += step;
        float l, s;
        depth += Density(p + sun * t, -1.0, l, s) * step;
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
    // Steps grow with distance (level of detail): about 30 m overhead, up to 400 m toward the horizon,
    // where a cloud is a few pixels. Fewer steps all round for the skybox's own march (_CloudStepScale).
    float scale = 1.0 / max(_CloudStepScale, 0.1);
    float ds = clamp(25.0 + start * 0.006, 25.0, 400.0) * scale;
    float t = start + ds * jitter;

    float mu = dot(d, sun);
    float phase = lerp(Phase(mu, -0.15), Phase(mu, 0.7), 0.45);
    float transmit = 1.0;
    float3 light = 0.0;
    float weighted = 0.0, weight = 0.0;
    for (int i = 0; i < 220; i++)
    {
        if (t > end || transmit < 0.01) break;
        ds = clamp(25.0 + t * 0.006, 25.0, 400.0) * scale;
        float3 pc = o + d * t;
        float3 p = float3(camera.x + d.x * t, length(pc) - Earth, camera.z + d.z * t);
        float local, storm;
        float dens = Density(p, t, local, storm);
        if (dens > 0.001)
        {
            float od = TowardSun(p, sun, t < 20000.0 ? 6 : 3);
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

// Clouds and the rain in front of them, as one: rgb the light they add, a how much of the sky behind
// shows through.
float4 CloudsAndRain(float3 d, float3 sun, float2 pixel, float jitter, float3 air)
{
    float4 c = Clouds(d, sun, pixel, jitter, air);
    float4 rain = Rain(d, jitter);
    return float4(rain.rgb + rain.a * c.rgb, rain.a * c.a);
}

// The cloud pass's view: the camera's axes and the tangents of half its field of view (x, y). A
// direction maps to a place in the pass's texture and back; the skybox looks clouds up by direction, so
// it never cares which way the texture is flipped. The previous frame's view is kept for reprojection:
// the sky is at infinity, so only the camera's turning matters, not where it is.
float3 _CloudViewRight, _CloudViewUp, _CloudViewForward;
float2 _CloudViewTan;
float3 _PrevViewRight, _PrevViewUp, _PrevViewForward;
float2 _PrevViewTan;

float3 ViewDirection(float2 uv)
{
    float2 ndc = uv * 2.0 - 1.0;
    return normalize(_CloudViewForward + ndc.x * _CloudViewTan.x * _CloudViewRight + ndc.y * _CloudViewTan.y * _CloudViewUp);
}

float2 ViewUV(float3 d, float3 right, float3 up, float3 forward, float2 tans, out bool inside)
{
    float z = dot(d, forward);
    float2 ndc = float2(dot(d, right), dot(d, up)) / max(z, 1e-4) / tans;
    inside = z > 0.0 && all(abs(ndc) <= 1.0);
    return ndc * 0.5 + 0.5;
}

#endif
