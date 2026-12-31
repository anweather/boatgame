// The edge of the two high sheets (Veils in SkyCommon.hlsl). The weather map holds each storm's and front's high veil and grey veil as a round, smooth disc: right for how thick the sheet is,
// but seen from below its rim is a grey oval among the clouds. Here the disc is read through a bend of some kilometres (SheetsBent), so its outline wanders, from the map's coarser levels, so
// its rim is kilometres wide and no line, and a sheet is whole only where it is thick: where it thins it goes to pieces, the high one drawn out in fibres down the wind, the middle one in torn
// flat rags. It fades out to nothing (SheetFadesOut): cut off at the least thickness worth drawing, thin cloud ended in a hard line with flat tops and square steps.
// Where the map holds no sheet round about nothing of it is read.
#ifndef BOAT_VEILS_TORN
#define BOAT_VEILS_TORN

static const float FibresLong = 26000.0, FibresWide = 5200.0, FibresFineLong = 9000.0, FibresFineWide = 1500.0, RagsWide = 5000.0, RagsFine = 1500.0;
static const float SheetsBroad = 24000.0, SheetsFine = 7500.0, SheetsBend = 17000.0, SheetsBendFine = 6000.0, SheetsLeast = 0.002, SheetsMip = 4.0, HighMip = 3.0, MiddleMip = 2.0;
static const float TornWhole = 1.5, TornFrom = 0.55, TornSoft = 1.05, SheetEnds = 0.01, SheetWholeFrom = 0.05;

static float VeilsQuiet = 0.0;
static const float QuietTorn = 0.5, QuietThins = 0.35;

float SheetFadesOut(float thick)
{
    return thick * smoothstep(SheetEnds, SheetWholeFrom, thick);
}

float4 SheetsBent(float2 xz, float2 drifted, float mip)
{
    float2 uv = (xz - _CloudRegionRect.xy) * _CloudRegionRect.z;
    float4 round = SAMPLE_TEXTURE2D_LOD(_CloudRegion2, sampler_CloudRegion2, saturate(uv), SheetsMip);
    [branch] if (max(round.r, round.g) < SheetsLeast && RegionBeyond(uv) <= 0.0) return 0.0;
    [branch] if (VeilsQuiet >= 1.0) return Region2Soft(xz, mip);
    float2 broad = float2(Noise2(drifted / SheetsBroad, 0.31), Noise2(drifted / SheetsBroad, 0.77)) - 0.5, fine = float2(Noise2(drifted / SheetsFine, 0.13), Noise2(drifted / SheetsFine, 0.59)) - 0.5;
    broad *= 1.0 - VeilsQuiet;
    fine *= 1.0 - VeilsQuiet;
    return Region2Soft(xz + broad * SheetsBend + fine * SheetsBendFine, mip);
}

float TornBy(float3 at, float3 fine, float lod, float fineLod)
{
    float n = SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, at, lod).r * 0.62 + SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, fine, fineLod).r * 0.38;
    return saturate((n - 0.18) * 1.5);
}

float TornKept(float thick, float torn)
{
    return smoothstep(0.0, TornSoft, thick * TornWhole + torn - TornFrom);
}

float FibresKept(float thick, float2 at, float3 d)
{
    [branch] if (VeilsQuiet >= 1.0) return TornKept(thick, QuietTorn);
    float2 along = float2(dot(at, _CloudWindDir), at.y * _CloudWindDir.x - at.x * _CloudWindDir.y);
    return TornKept(thick, lerp(TornBy(float3(along.x / FibresLong, 0.17, along.y / FibresWide), float3(along.x / FibresFineLong, 0.61, along.y / FibresFineWide),
        SheetLod(9000.0, d, FibresWide / 32.0), SheetLod(9000.0, d, FibresFineWide / 32.0)), QuietTorn, VeilsQuiet));
}

float RagsKept(float thick, float2 at, float3 d)
{
    [branch] if (VeilsQuiet >= 1.0) return TornKept(thick, QuietTorn);
    return TornKept(thick, lerp(TornBy(float3(at.x / RagsWide, 0.43, at.y / RagsWide), float3(at.x / RagsFine, 0.83, at.y / RagsFine), SheetLod(4500.0, d, RagsWide / 32.0),
        SheetLod(4500.0, d, RagsFine / 32.0)), QuietTorn, VeilsQuiet));
}

#endif
