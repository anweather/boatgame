// Four places asked of the clouds' maps and noises side by side (#1647, for HeapsTogether.hlsl and CloudsTogether.hlsl), written for Unity's older shader compiler, whose time grows faster than
// the square of what is written: where to read is worked out for the four in one sum (a float4 holds a number of each), only the read itself is written four times, and what is made of the
// answers stands once, in a loop that takes one place's numbers out by a mask of its turn (Of) and puts its own back (Put, where there was a nought; Change, where there was a number). Nothing is an array: an array asked by a loop's number is slow memory
// on a card. And what stands still in a loop is worked out before it (StandingStill, LightOnRayOf): that compiler carries such a sum up to the loop's top past one branch at a time and reads the
// whole shader again at each, which was three quarters of its ten minutes; a storm's loop makes a number its own by StormsOne, always 1.
#ifndef BOAT_READS_TOGETHER
#define BOAT_READS_TOGETHER

#define STEPS_IN_TURN [loop] for (int turned = 0; turned < 4; turned++)
#define LIGHTS_IN_TURN [loop] for (int lit_ = 0; lit_ < 6; lit_++)
#define EACH_ROW [unroll] for (int row = 0; row < 2; row++)

#define FLAT_FOUR(map, sampler_, u, v, lod, channel) float4(SAMPLE_TEXTURE2D_LOD(map, sampler_, float2((u).x, (v).x), lod).channel, SAMPLE_TEXTURE2D_LOD(map, sampler_, float2((u).y, (v).y), lod).channel, \
    SAMPLE_TEXTURE2D_LOD(map, sampler_, float2((u).z, (v).z), lod).channel, SAMPLE_TEXTURE2D_LOD(map, sampler_, float2((u).w, (v).w), lod).channel)
#define FLAT_ROWS(map, sampler_, u, v, lod) float4x4(SAMPLE_TEXTURE2D_LOD(map, sampler_, float2((u).x, (v).x), lod), SAMPLE_TEXTURE2D_LOD(map, sampler_, float2((u).y, (v).y), lod), \
    SAMPLE_TEXTURE2D_LOD(map, sampler_, float2((u).z, (v).z), lod), SAMPLE_TEXTURE2D_LOD(map, sampler_, float2((u).w, (v).w), lod))
#define FIRST_OF(rows) (rows)._m00_m10_m20_m30
#define SECOND_OF(rows) (rows)._m01_m11_m21_m31
#define THIRD_OF(rows) (rows)._m02_m12_m22_m32
#define FOURTH_OF(rows) (rows)._m03_m13_m23_m33

struct Flats
{
    float4 x, y;
};

struct Places
{
    float4 x, y, z;
};

float4 ByStep(int k) { return float4(k == 0, k == 1, k == 2, k == 3); }

float2x4 ByEight(int j) { return float2x4(j == 0, j == 1, j == 2, j == 3, j == 4, j == 5, j == 6, j == 7); }

float Of(float4 four, float4 at) { return four.x * at.x + four.y * at.y + four.z * at.z + four.w * at.w; }

float2 Of(Flats four, float4 at) { return float2(Of(four.x, at), Of(four.y, at)); }

float3 Of(Places four, float4 at) { return float3(Of(four.x, at), Of(four.y, at), Of(four.z, at)); }

float4 Of(float4x4 four, float4 at) { return four[0] * at.x + four[1] * at.y + four[2] * at.z + four[3] * at.w; }

float Of(float2x4 eight, float2x4 at) { return Of(eight[0], at[0]) + Of(eight[1], at[1]); }

void Put(inout float4 four, float one, float4 at) { four += one * at; }

void Put(inout float2x4 eight, float one, float2x4 at) { EACH_ROW eight[row] += one * at[row]; }

void Change(inout float4 four, float one, float4 at) { four = at > 0.5 ? one : four; }

void Change(inout float2x4 eight, float one, float2x4 at) { EACH_ROW eight[row] = at[row] > 0.5 ? one : eight[row]; }

struct FlatsEight
{
    float2x4 x, y;
};

void Put(inout Flats four, float2 one, float4 at)
{
    four.x += one.x * at;
    four.y += one.y * at;
}

void Put(inout FlatsEight eight, float2 one, float2x4 at)
{
    Put(eight.x, one.x, at);
    Put(eight.y, one.y, at);
}

Flats FlatsOf(float4 x, float4 y)
{
    Flats f;
    f.x = x;
    f.y = y;
    return f;
}

Places PlacesOf(float4 x, float4 y, float4 z)
{
    Places p;
    p.x = x;
    p.y = y;
    p.z = z;
    return p;
}

float2 RegionPlace(float2 xz, float mip) { return Smooth((xz - _CloudRegionRect.xy) * _CloudRegionRect.z, 128.0 / exp2(mip)); }

float2 FootPlace(float2 xz, float size) { return Smooth(xz / size, 256.0); }

float2 SlicePlace(float2 xz, float size) { return Smooth(xz / size, 64.0); }

float4 EasedFour(float4 u, float n)
{
    float4 f = frac(u * n - 0.5);
    return u + f * (f * (3.0 - 2.0 * f) - 1.0) * (1.0 / n);
}

float4x4 RegionFour(float4 x, float4 z, float mip)
{
    float n = 128.0 / exp2(mip);
    float4 u = EasedFour((x - _CloudRegionRect.x) * _CloudRegionRect.z, n), v = EasedFour((z - _CloudRegionRect.y) * _CloudRegionRect.z, n);
    return FLAT_ROWS(_CloudRegion, sampler_CloudRegion, u, v, mip);
}

float4 SheetsFour(float4 x, float4 z)
{
    float4 u = (x - _CloudRegionRect.x) * _CloudRegionRect.z, v = (z - _CloudRegionRect.y) * _CloudRegionRect.z;
    return FLAT_FOUR(_CloudRegion2, sampler_CloudRegion2, u, v, 0, b);
}

Flats FootprintsFour(float4 x, float4 z, float size)
{
    float4 u = EasedFour(x / size, 256.0), v = EasedFour(z / size, 256.0);
    float4x4 rows = FLAT_ROWS(_CloudFoot, sampler_CloudFoot, u, v, 0);
    return FlatsOf(FIRST_OF(rows), SECOND_OF(rows));
}

float4 FootprintFour(float4 x, float4 z, float size)
{
    float4 u = EasedFour(x / size, 256.0), v = EasedFour(z / size, 256.0);
    return FLAT_FOUR(_CloudFoot, sampler_CloudFoot, u, v, 0, r);
}

Flats StrayFour(float4 x, float4 z, float size)
{
    float4 u = EasedFour(x / size, 64.0), v = EasedFour(z / size, 64.0);
    float4x4 rows = FLAT_ROWS(_CloudWarp, sampler_CloudFoot, u, v, 0);
    return FlatsOf(THIRD_OF(rows) - 0.5, FOURTH_OF(rows) - 0.5);
}

float4x4 PushedFour(float4 x, float4 z, float size)
{
    float4 u = EasedFour(x / size, 64.0), v = EasedFour(z / size, 64.0);
    return FLAT_ROWS(_CloudPush, sampler_CloudFoot, u, v, 0);
}

float4 ShapeFour(float4 x, float4 y, float4 z, float4 lod)
{
    return float4(SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, float3(x.x, y.x, z.x), lod.x).r, SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, float3(x.y, y.y, z.y), lod.y).r,
        SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, float3(x.z, y.z, z.z), lod.z).r, SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, float3(x.w, y.w, z.w), lod.w).r);
}

float4 DetailFour(float4 x, float4 y, float4 z, float4 lod)
{
    return float4(SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, float3(x.x, y.x, z.x), lod.x).r, SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, float3(x.y, y.y, z.y), lod.y).r,
        SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, float3(x.z, y.z, z.z), lod.z).r, SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, float3(x.w, y.w, z.w), lod.w).r);
}

float4 ShapeFour(Places q, float size, float shift, float4 lod) { return ShapeFour(q.x / size + shift, q.y / size + shift, q.z / size + shift, lod); }

float4 DetailFour(Places q, float size, float shift, float4 lod) { return DetailFour(q.x / size + shift, q.y / size + shift, q.z / size + shift, lod); }

float4 HeadsFour(float4 x, float4 y, float4 z, float size, float4 pixel)
{
    return DetailFour(x / size, y / size, z / size, max(log2(pixel * AfarTexels / size), 0.0)) - AfarHeadsMiddle;
}

float4 LooseFour(float4 x, float4 y, float z, float size, float4 pixel)
{
    return ShapeFour(x, y, z, max(log2(pixel * 64.0 / size), 0.0)) - 0.4;
}

float4 ShownFour(float4 stepLong, float size) { return saturate(2.0 - stepLong * FluffSteps / size); }

float4 LumpFour(Places q, float shift, float4 stepDoubled, float size, float4 shown, bool detail)
{
    float4 x = (q.x + shift) / size, y = (q.y + shift) / size, z = (q.z + shift) / size, lod = clamp(stepDoubled + (log2((detail ? 32.0 : 64.0) / size) - FluffSharp), 0.0, FluffMipMost);
    return lerp(0.5, detail ? DetailFour(x, y, z, lod) : ShapeFour(x, y, z, lod), shown);
}

float4 WornLodFour(float4 stepDoubled, float size) { return max(stepDoubled + (log2(32.0 / size) - FluffErodeSharp), 0.0); }

static float2 Blown = 0.0, Leant = 0.0;
static float CloudsDeep = 1.0, Sunk = 0.0;
static int StormsHere = 0;
static bool StormsThere = false, MapKnown = false;

void StandingStill()
{
    Blown = _CloudWind.xz + _CloudBy.xz;
    Leant = _CloudWindDir * 2500.0;
    CloudsDeep = _CloudTop - _CloudBase;
    Sunk = _CloudWind.y * 0.3;
    StormsHere = (int)_StormAfarWay.w;
    StormsThere = _StormAfarWay.w > 0.0;
    MapKnown = _CloudRegionRect.w > 0.5;
}

Places PlainFour(Places p, out float4 layer, out Flats column)
{
    layer = (p.y - _CloudBase) / CloudsDeep;
    float4 leanX = Leant.x * layer, leanZ = Leant.y * layer;
    column = FlatsOf(p.x - leanX, p.z - leanZ);
    return PlacesOf(p.x + Blown.x - leanX, p.y - Sunk, p.z + Blown.y - leanZ);
}

float4x4 WanderFour(Places q)
{
    return FLAT_ROWS(_CloudWander, sampler_CloudFoot, q.x / WanderSpan, q.z / WanderSpan, 0);
}

float4 WobbleFour(Places q) { return ShapeFour(q, GatherWobbleSize, 0.47, GatherWobbleLod) - 0.5; }

float4x4 FieldFour(float4 layer, Places q, float4 turns, float4 swaysX, float4 swaysZ, float4 wobbled)
{
    float4 twist = layer * GatherWobbleTurns + turns * 6.0;
    return FLAT_ROWS(_CloudFields, sampler_CloudFoot, (q.x + swaysX * 3000.0 + wobbled * cos(twist) * GatherWobble) / FieldsSpan, (q.z + swaysZ * 3000.0 + wobbled * sin(twist) * GatherWobble) / FieldsSpan, 0);
}

Flats CastBendsFour(Places q)
{
    return FlatsOf(ShapeFour(q.x / 12000.0, 0.21, q.z / 12000.0, 0.0), ShapeFour(q.x / 12000.0, 0.71, q.z / 12000.0, 0.0));
}

float4 CastTornFour(Places q, Flats bends, float tearsAt)
{
    float4 x = q.x + (bends.x - 0.3) * 2400.0, z = q.z + (bends.y - 0.3) * 2400.0;
    float4 tear = ShapeFour(x / 24000.0, 0.47, z / 24000.0, 0.0) * 0.6 + ShapeFour(x / 10000.0, 0.63, z / 10000.0, 0.0) * 0.4;
    return (tearsAt - tear) / CastTearSpan;
}

Places AlongFour(float3 o, float3 d, float3 camera, float4 t)
{
    float4 x = o.x + d.x * t, y = o.y + d.y * t, z = o.z + d.z * t;
    return PlacesOf(camera.x + d.x * t, sqrt(x * x + y * y + z * z) - Earth, camera.z + d.z * t);
}

struct StormReads
{
    Flats heads;
    float4 rag, rolled, shelves;
};

StormReads StormReadFour(Places p, float2 middle, float slice, float4 pixel)
{
    StormReads r;
    float4 x = p.x - middle.x, z = p.z - middle.y, withX = p.x + Blown.x, withZ = p.z + Blown.y;
    r.heads = FlatsOf(HeadsFour(x + slice * AfarHeads, p.y + slice * AfarHeads, z + slice * AfarHeads, AfarHeads, pixel), HeadsFour(z, x, p.y, AfarHeadsFine, pixel));
    r.rag = ShapeFour(withX / BaseRagsWide, withZ / BaseRagsWide, 0.37, 0.0);
    r.rolled = ShapeFour(withX / 4200.0, p.y * 2.0 / 4200.0, withZ / 4200.0, 0.0) - 0.5;
    r.shelves = HeadsFour(x + 700.0, p.y + 700.0, z + 700.0, 2300.0, pixel);
    return r;
}

#endif
