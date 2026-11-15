#ifndef BOAT_SEA_WAVES_INCLUDED
#define BOAT_SEA_WAVES_INCLUDED

// The sea's waves, the same maths as SeaWaves.cs (D3, D12). Sea.cs sets these globals every frame; each
// wave's phase comes from the shared clock, worked out on the CPU in double precision, at the sea
// mesh's place: points are measured from there (the mesh's own x and z), not from the world's middle.
//   _SeaWaveSetA[i] = (dir.x, dir.z, k, a)      _SeaWaveSetB[i] = (Q, phase, omega, 0)
#define SEA_MAX_WAVES 64
float4 _SeaWaveSetA[SEA_MAX_WAVES];
float4 _SeaWaveSetB[SEA_MAX_WAVES];
int _SeaWaveCount;
float _SeaLevel;
float4 _SeaFine; // fine step, fine half-width, growth
float _SeaHs; // the sea's significant height (m)

// The ground under the sea (SeaBed.cs): its height (world y) over a square; deep water off it.
TEXTURE2D(_SeaBed);
SAMPLER(sampler_SeaBed);
float4 _SeaBedRect; // corner x, z, 1 / side, 1 when there is a bed

// The sea is rougher under a storm and calmer away from one (Sea.Rough, the same maths): the waves
// at a place are this many times as high as where the view is. From the weather's storms (Sky's
// regional weather, a kilometre a texel), against the storm over the view.
TEXTURE2D(_SeaStorms);
float4 _SeaStormsRect;  // corner x, z, 1 / side; 1 when there is one
float4 _SeaRoughHere;   // the storm over the view
float _SeaRoughBy9[9];  // how many times as high, for a storm 1 less than the view's .. 1 more, by quarters
float4 _SeaOrigin;      // the sea mesh's place (x, z): the waves are measured from there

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

// The water's depth at a point (m).
float SeaDepth(float2 xz)
{
    if (_SeaBedRect.w < 0.5) return 100.0;
    float2 uv = (xz - _SeaBedRect.xy) * _SeaBedRect.z;
    if (any(uv < 0.0) || any(uv > 1.0)) return 100.0;
    return _SeaLevel - SAMPLE_TEXTURE2D_LOD(_SeaBed, sampler_SeaBed, uv, 0).r;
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
    for (int i = 0; i < _SeaWaveCount; i++)
    {
        float4 A = _SeaWaveSetA[i];
        float4 B = _SeaWaveSetB[i];
        float2 d = A.xy;
        float k = A.z;
        float wavelength = 6.2831853 / k;
        float fade = saturate((wavelength / spacing - 2.0) * 0.5);
        float a = A.w * fade;
        float q = B.x;
        float f = k * dot(d, x0) - B.y;
        float c = cos(f), s = sin(f);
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

// The mesh's spacing at a point (object space from its middle), as Sea.Stops lays it.
float SeaSpacing(float2 local)
{
    float r = max(abs(local.x), abs(local.y));
    return _SeaFine.x + max(0.0, r - _SeaFine.y) * (_SeaFine.z - 1.0);
}

#endif
