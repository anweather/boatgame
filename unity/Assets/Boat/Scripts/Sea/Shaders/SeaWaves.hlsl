#ifndef BOAT_SEA_WAVES_INCLUDED
#define BOAT_SEA_WAVES_INCLUDED

// The sea's waves, the same maths as SeaWaves.cs (D3, D12). Sea.cs sets these globals every frame; each
// wave's phase comes from the shared clock, worked out on the CPU in double precision, at the sea
// mesh's place: points are measured from there (the mesh's own x and z), not from the world's middle.
#define SEA_MAX_WAVES 64
float4 _SeaWaveSetA[SEA_MAX_WAVES];
float4 _SeaWaveSetB[SEA_MAX_WAVES];
float4 _SeaWaveSeam[SEA_MAX_WAVES];
float4 _SeaSeam;
int _SeaWaveCount;
float _SeaLevel;
float4 _SeaFine; // fine step, fine half-width, growth
float _SeaHs; // the sea's significant height (m)

// The ground under the sea (SeaBed.cs): its height (world y) over a square; deep water off it.
TEXTURE2D(_SeaBed);
SAMPLER(sampler_SeaBed);
float4 _SeaBedRect; // corner x, z, 1 / side, 1 when there is a bed
float _SeaBedShown;

// The sea is rougher under a storm and calmer away from one (Sea.Rough, the same maths): the waves
// at a place are this many times as high as where the view is. From the weather's storms (Sky's
// regional weather, a kilometre a texel), against the storm over the view.
TEXTURE2D(_SeaStorms);
float4 _SeaStormsRect;  // corner x, z, 1 / side; 1 when there is one
float4 _SeaRoughHere;   // the storm over the view
float _SeaRoughBy9[9];  // how many times as high, for a storm 1 less than the view's .. 1 more, by quarters
float4 _SeaOrigin;      // the sea mesh's place (x, z): the waves are measured from there
float4 _SeaBend[6];
float4 _SeaStormBend[18];

float SeaLeeOf(float4 P, float4 Q, float2 world)
{
    if (Q.y < 0.5) return 1.0;
    float2 d = world - P.xy;
    if (dot(d, d) >= Q.x * Q.x) return 1.0;
    float along = dot(d, Q.zw), across = abs(Q.z * d.y - Q.w * d.x);
    float w = P.z, u = saturate(along / P.w);
    float behind = smoothstep(-0.5 * w, 0.5 * w, along);
    float shadow = w * (1.0 - 0.5 * u), edge = 0.4 * w + 0.15 * max(along, 0.0);
    float inside = 1.0 - smoothstep(shadow - edge, shadow + edge, across);
    return 1.0 - 0.85 * (1.0 - u * u) * behind * inside;
}

float SeaBendLee(int i, float2 world)
{
    return SeaLeeOf(_SeaBend[i * 2], _SeaBend[i * 2 + 1], world);
}

float SeaStormLee(int swell, float2 world)
{
    int at = swell * 6;
    return SeaLeeOf(_SeaStormBend[at], _SeaStormBend[at + 1], world) * SeaLeeOf(_SeaStormBend[at + 2], _SeaStormBend[at + 3], world) * SeaLeeOf(_SeaStormBend[at + 4], _SeaStormBend[at + 5], world);
}

float SeaBendBent(int i, float side, float2 world)
{
    float4 P = _SeaBend[i * 2], Q = _SeaBend[i * 2 + 1];
    if (Q.y < 0.5) return 0.0;
    float2 d = world - P.xy;
    float r2 = dot(d, d);
    if (r2 >= Q.x * Q.x) return 0.0;
    float along = dot(d, Q.zw), across = side * (Q.z * d.y - Q.w * d.x);
    float r = sqrt(r2), w = P.z;
    float angle = degrees(atan2(across, along));
    float round = saturate((angle + 30.0) / 40.0) * 0.3 + saturate((angle - 10.0) / 30.0) * 0.7;
    round *= 1.0 - saturate((angle - 110.0) / 40.0);
    float reach = lerp(0.6 * P.w, Q.x, saturate(along / max(r, 1.0)));
    float off = smoothstep(0.5 * w, w, r);
    float fall = 1.0 / (1.0 + max(r - w, 0.0) / (4.0 * w));
    float fade = 1.0 - smoothstep(0.5 * reach, reach, r);
    return 0.5 * round * off * fall * fade;
}

float SeaShare(float tag, float2 world)
{
    if (tag < 0.5) return 1.0;
    if (tag < 1.5) return SeaBendLee(0, world) * SeaBendLee(1, world) * SeaBendLee(2, world);
    if (tag > 7.5) return SeaStormLee(min((int)(tag + 0.5) - 8, 5) / 2, world);
    int n = (int)(tag + 0.5) - 2;
    int island = n / 2;
    return island < 3 ? SeaBendBent(island, (n & 1) == 0 ? 1.0 : -1.0, world) : 0.0;
}

float SeaStorm(float2 world)
{
    return SAMPLE_TEXTURE2D_LOD(_SeaStorms, sampler_LinearClamp, (world - _SeaStormsRect.xy) * _SeaStormsRect.z, 0).b;
}

float SeaRough(float2 world)
{
    if (_SeaStormsRect.w < 0.5) return 1.0;
    float d = clamp((SeaStorm(world) - _SeaRoughHere.x) * 4.0 + 4.0, 0.0, 7.999);
    int i = (int)d;
    return lerp(_SeaRoughBy9[i], _SeaRoughBy9[i + 1], d - i);
}

float4 _SeaSurf;
float4 _SeaSurfPhase;
float4 _SeaSurfWash;
TEXTURE2D(_SeaShoreWay);

float4 SeaBedAt(float2 world)
{
    float4 open = float4(-100.0, 1000.0, 100.0, 1000.0);
    if (_SeaBedRect.w < 0.5) return open;
    float2 uv = (world - _SeaBedRect.xy) * _SeaBedRect.z;
    if (any(uv < 0.0) || any(uv > 1.0)) return open;
    return SAMPLE_TEXTURE2D_LOD(_SeaBed, sampler_SeaBed, uv, 0);
}

float2 SeaShoreWayAt(float2 world)
{
    if (_SeaBedRect.w < 0.5) return 0.0;
    float2 uv = (world - _SeaBedRect.xy) * _SeaBedRect.z;
    if (any(uv < 0.0) || any(uv > 1.0)) return 0.0;
    float2 way = SAMPLE_TEXTURE2D_LOD(_SeaShoreWay, sampler_SeaBed, uv, 0).xy;
    float size = sqrt(dot(way, way));
    return size > 1e-6 ? way / size : 0.0;
}

float SeaShelterAt(float2 world)
{
    if (_SeaBedRect.w < 0.5) return 1.0;
    float2 uv = (world - _SeaBedRect.xy) * _SeaBedRect.z;
    if (any(uv < 0.0) || any(uv > 1.0)) return 1.0;
    return SAMPLE_TEXTURE2D_LOD(_SeaShoreWay, sampler_SeaBed, uv, 0).z;
}

float SurfLee(float2 shoreward)
{
    return lerp(0.35, 1.0, smoothstep(-0.3, 0.6, dot(shoreward, _SeaSurfPhase.zw)));
}

float SeaDepth(float2 xz)
{
    return _SeaLevel - SeaBedAt(xz).x;
}

float SurfHeight0(float rough)
{
    return min(_SeaHs * rough, 4.0);
}

void SurfEnvelope(float4 bed, float h0, out float high, out float presence, out float broken)
{
    float depth = _SeaLevel - bed.x;
    float incoming = clamp(bed.z / 1.69, 0.0, h0);
    float breakDepth = max(1.69 * incoming, 0.05);
    presence = smoothstep(2.5 * breakDepth, 1.4 * breakDepth, depth);
    float shoaled = incoming * (1.0 + 0.3 * smoothstep(2.5 * breakDepth, breakDepth, depth));
    float most = max(depth, 0.0) / 1.3;
    broken = smoothstep(0.85, 1.0, shoaled / max(most, 1e-3));
    high = min(shoaled, most) * lerp(1.0, 0.65, broken) * presence;
}

float SurfCalm(float4 bed, float h0)
{
    float high, presence, broken;
    SurfEnvelope(bed, h0, high, presence, broken);
    return 1.0 - 0.8 * presence;
}

float SurfShape(float behind, float broken)
{
    float swell = behind < 0.0 ? exp(-behind * behind / 0.009) : exp(-behind * behind / 0.05);
    float front = max(0.0, 1.0 + behind / 0.08), back = 1.0 - behind / 0.7;
    float bore = behind < 0.0 ? front * front : back * back;
    return lerp(swell, bore, broken) - lerp(0.2823, 0.26, broken);
}

float SurfShapeSlope(float behind, float broken)
{
    float swell = behind < 0.0 ? -2.0 * behind / 0.009 * exp(-behind * behind / 0.009) : -2.0 * behind / 0.05 * exp(-behind * behind / 0.05);
    float bore = behind < 0.0 ? (behind > -0.08 ? 2.0 * (1.0 + behind / 0.08) / 0.08 : 0.0) : -2.0 * (1.0 - behind / 0.7) / 0.7;
    return lerp(swell, bore, broken);
}

float SurfWobble(float2 world)
{
    return 0.06 * (sin(world.x * 0.11 + world.y * 0.05) + sin(world.y * 0.13 - world.x * 0.07));
}

float SurfBehind(float travel, float period, float phase, float wobble)
{
    return frac(travel / period + phase + wobble) - 0.3;
}

float SurfRush(float phase, float wobble)
{
    float u = frac(phase + wobble - 0.25);
    return u < 0.3 ? sin(u / 0.3 * 1.5707963) : cos((u - 0.3) / 0.7 * 1.5707963);
}

float SurfRoller(float4 bed, float2 world, float h0)
{
    float high, presence, broken;
    SurfEnvelope(bed, h0, high, presence, broken);
    if (high <= 0.0) return 0.0;
    float wobble = SurfWobble(world);
    float a = SurfShape(SurfBehind(bed.y, _SeaSurf.x, _SeaSurfPhase.x, wobble), broken);
    float b = SurfShape(SurfBehind(bed.y, _SeaSurf.y, _SeaSurfPhase.y, wobble), broken);
    return high * lerp(a, b, _SeaSurf.z);
}

#define WashLobeSpan 3.5
#define WashLobes 1.1
#define WashFringeSpan 0.7
#define WashFringeDrift 0.9

float WashHash(float2 cell, float wash)
{
    float3 q = frac(float3(cell, wash) * float3(0.1031, 0.1030, 0.0973));
    q += dot(q, q.yzx + 33.33);
    return frac((q.x + q.y) * q.z);
}

float WashNoise(float2 at, float wash)
{
    float2 i = floor(at), f = frac(at);
    float2 u = f * f * (3.0 - 2.0 * f);
    float a = WashHash(i, wash), b = WashHash(i + float2(1.0, 0.0), wash);
    float c = WashHash(i + float2(0.0, 1.0), wash), d = WashHash(i + 1.0, wash);
    return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y) * 2.0 - 1.0;
}

float WashNumber(float count, float phase, float wobble)
{
    return count + floor(phase + wobble - 0.25);
}

float SeaSeamOther(float2 world)
{
    if (_SeaSeam.w == 0.0) return 0.0;
    float t = saturate((world.x + _SeaSeam.z - _SeaSeam.x) * _SeaSeam.y);
    float s = t * t * (3.0 - 2.0 * t);
    return _SeaSeam.w > 0.0 ? s : 1.0 - s;
}

void SeaSeamTurn(int i, float other, inout float c, inout float s)
{
    float2 turn = _SeaWaveSeam[i].xy;
    float cc = 1.0 - other + other * turn.x, ss = other * turn.y;
    float sinNow = cc * s + ss * c;
    c = cc * c - ss * s;
    s = sinNow;
}

float WashTongues(float2 world, float wash)
{
    float2 at = (world - _SeaBedRect.xy) / WashLobeSpan;
    return 0.6 * WashNoise(at, wash) + 0.25 * WashNoise(at * 2.3 + 17.0, wash + 101.0) + 0.15 * WashNoise(at * 5.1 + 3.0, wash + 211.0);
}

float WashReach(float2 world, float wobble)
{
    float a = WashTongues(world, WashNumber(_SeaSurfWash.x, _SeaSurfPhase.x, wobble));
    float b = WashTongues(world, WashNumber(_SeaSurfWash.y, _SeaSurfPhase.y, wobble) + 2048.0);
    float n = lerp(a, b, _SeaSurf.z);
    return max(1.0 + WashLobes * sign(n) * sqrt(abs(n)), 0.1);
}

float WashFringe(float2 world)
{
    float washes = lerp(_SeaSurfWash.x + _SeaSurfPhase.x, _SeaSurfWash.y + _SeaSurfPhase.y, step(0.5, _SeaSurf.z));
    float2 at = (world - _SeaBedRect.xy) / WashFringeSpan;
    float2 drift = float2(0.83, 0.56) * washes * WashFringeDrift;
    return 0.35 * WashNoise(at + drift, 7.0) + 0.3 * WashNoise(at * 2.7 + 5.0 - drift.yx * 2.1, 13.0)
        + 0.35 * WashNoise(at * 7.9 + 11.0 + drift * 5.3, 19.0);
}

float WashRising(float wobble)
{
    float a = frac(_SeaSurfPhase.x + wobble - 0.25), b = frac(_SeaSurfPhase.y + wobble - 0.25);
    float risingA = smoothstep(0.42, 0.2, a), risingB = smoothstep(0.42, 0.2, b);
    return lerp(risingA, risingB, _SeaSurf.z);
}

float SurfSheet(float4 bed, float2 world, float h0)
{
    float incoming = clamp(bed.z / 1.69, 0.0, h0);
    float runUp = min(0.4 * incoming, 1.2);
    float wobble = SurfWobble(world);
    float rush = lerp(SurfRush(_SeaSurfPhase.x, wobble), SurfRush(_SeaSurfPhase.y, wobble), _SeaSurf.z);
    float ashore = saturate((bed.x - _SeaLevel + 0.15) / 0.3);
    float reach = lerp(1.0, WashReach(world, wobble), ashore);
    return runUp * rush * reach - 4.0 * max(bed.w, 0.0) - 0.2 * max(-bed.w - 15.0, 0.0);
}

// Moves a point resting at x0 (xz on the flat sea, from the sea mesh's place) by the waves: its offset, the surface's slope
// (dy/dx, dy/dz), the Jacobian of the sideways motion (under ~0.4 the crest is folding: foam) and
// the crest's height as a share of the sea's (for light through the crests). Waves too short for
// the mesh's spacing there fade out so they don't alias.
void SeaDisplace(float2 x0, float spacing, out float3 offset, out float3 normal, out float jacobian)
{
    offset = 0;
    float2 slope = 0;
    float jxx = 1, jzz = 1, jxz = 0;
    float2 world = x0 + _SeaOrigin.xy;
    float other = SeaSeamOther(world);
    for (int i = 0; i < _SeaWaveCount; i++)
    {
        float4 A = _SeaWaveSetA[i];
        float4 B = _SeaWaveSetB[i];
        float2 d = A.xy;
        float k = A.z;
        float wavelength = 6.2831853 / k;
        float fade = saturate((wavelength / spacing - 2.0) * 0.5);
        float a = A.w * fade * SeaShare(B.w, world);
        float q = B.x;
        float f = k * dot(d, x0) - B.y;
        float c = cos(f), s = sin(f);
        if (other > 0.0) SeaSeamTurn(i, other, c, s);
        offset.xz += q * a * d * c;
        offset.y += a * s;
        slope += d * a * k * c;
        float qaks = q * a * k * s;
        jxx -= qaks * d.x * d.x;
        jzz -= qaks * d.y * d.y;
        jxz -= qaks * d.x * d.y;
    }
    // Rougher or calmer here than where the view is: every wave that many times as high.
    float rough = SeaRough(x0 + _SeaOrigin.xy);
    if (_SeaSurf.w > 0.5) rough *= lerp(1.0, SurfCalm(SeaBedAt(x0 + _SeaOrigin.xy), SurfHeight0(rough) * SurfLee(SeaShoreWayAt(x0 + _SeaOrigin.xy)) * SeaShelterAt(x0 + _SeaOrigin.xy)) * SeaShelterAt(x0 + _SeaOrigin.xy), _SeaBedShown);
    offset *= rough;
    slope *= rough;
    jxx = 1.0 - rough * (1.0 - jxx);
    jzz = 1.0 - rough * (1.0 - jzz);
    jxz *= rough;
    jacobian = jxx * jzz - jxz * jxz;
    // The slope at the moved point: the height's change over the moved position's change.
    float3 dx = float3(jxx, slope.x, jxz);
    float3 dz = float3(jxz, slope.y, jzz);
    normal = normalize(cross(dz, dx));
}

float3 SeaLongSlope(float2 x0, float shortest)
{
    float3 slopeAndBend = 0;
    float other = SeaSeamOther(x0 + _SeaOrigin.xy);
    for (int i = 0; i < _SeaWaveCount; i++)
    {
        float4 A = _SeaWaveSetA[i];
        if (A.z > 6.2831853 / shortest) continue;
        float a = A.w * SeaShare(_SeaWaveSetB[i].w, x0 + _SeaOrigin.xy);
        float f = A.z * dot(A.xy, x0) - _SeaWaveSetB[i].y;
        float c = cos(f), s = 0.0;
        if (other > 0.0)
        {
            s = sin(f);
            SeaSeamTurn(i, other, c, s);
        }
        slopeAndBend.xy += A.xy * a * A.z * c;
        slopeAndBend.z += a * A.z * A.z;
    }
    return slopeAndBend * SeaRough(x0 + _SeaOrigin.xy);
}

float3 SeaSurface(float2 local, float2 restWorld, float spacing, out float3 offset, out float3 normal, out float jacobian, out float4 bed)
{
    SeaDisplace(local, spacing, offset, normal, jacobian);
    float3 p = float3(restWorld.x + offset.x, _SeaLevel + offset.y, restWorld.y + offset.z);
    bed = SeaBedAt(p.xz);
    if (_SeaSurf.w < 0.5) return p;
    float h0 = SurfHeight0(SeaRough(p.xz)) * SurfLee(SeaShoreWayAt(p.xz)) * SeaShelterAt(p.xz);
    float wavelength = lerp(_SeaSurf.x, _SeaSurf.y, _SeaSurf.z) * sqrt(9.81 * clamp(_SeaLevel - bed.x, 0.4, 14.0));
    float fade = saturate((wavelength / spacing - 3.0) * 0.5);
    p.y = _SeaLevel + lerp(offset.y, max(offset.y + SurfRoller(bed, p.xz, h0) * fade, SurfSheet(bed, p.xz, h0) - 10.0 * (1.0 - fade)), _SeaBedShown);
    return p;
}

// The mesh's spacing at a point (object space from its middle), as Sea.Stops lays it.
float4 _SeaFar;

float SeaSpacing(float2 local)
{
    float r = max(abs(local.x), abs(local.y));
    float seen = sqrt(r * r + _SeaFine.w * _SeaFine.w);
    return _SeaFine.x + max(0.0, seen - _SeaFine.y) * (_SeaFine.z - 1.0) + max(0.0, r - _SeaFar.x) * _SeaFar.y;
}

#endif
