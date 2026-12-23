// The small high clouds as soft tufts under -cloud-fluff (#1546), in place of the thin sheet MidLayer cuts out of a repeating texture (SkyCommon.hlsl): each cell of a grid laid along the wind aloft (_CirrusGrid, whose 360 km every cell's size divides) holds one tuft or none, its place, size, height and thickness its own by the cell's hash, gathered in patches with clear sky between and in faint rows that wander; a tuft is thin at its edge, domed above and flatter below. Three texture reads a sample, as the sheet takes.
static const float TuftBottom = 5000.0, TuftThick = 350.0, TuftGridPeriod = 360000.0;
static const float TuftAlong = 900.0, TuftRow = 750.0, TuftStray = 0.32;
static const float TuftSmallest = 190.0, TuftLargest = 640.0, TuftLonger = 1.3;
static const float TuftClump = 6000.0, TuftBow = 15000.0, TuftBowReach = 2400.0;
static const float TuftRagged = 1.6, TuftPeak = 0.22, TuftBaseShade = 0.35, TuftPatch = 40000.0, TuftPatchFrom = 0.44;

float TuftHash(float2 p)
{
    p = frac(p * float2(0.1031, 0.1030));
    p += dot(p, p.yx + 33.33);
    return frac((p.x + p.y) * p.x);
}

float TuftNoise(float2 at, float size, float salt)
{
    float2 p = at / size, i = floor(p), f = p - i, s = f * f * (3.0 - 2.0 * f);
    float n = TuftGridPeriod / size;
    float2 a = i - n * floor(i / n), b = i + 1.0 - n * floor((i + 1.0) / n);
    return lerp(lerp(TuftHash(a + salt), TuftHash(float2(b.x, a.y) + salt), s.x), lerp(TuftHash(float2(a.x, b.y) + salt), TuftHash(b + salt), s.x), s.y);
}

float TuftField(float2 at, float up, float amount, out float thick)
{
    at.y += (TuftNoise(at, TuftBow, 3.7) - 0.5) * 2.0 * TuftBowReach;
    float clumped = TuftNoise(at, TuftClump, 11.3);
    float best = -1.0;
    thick = 0.0;
    float row = floor(at.y / TuftRow), rowSide = frac(at.y / TuftRow) < 0.5 ? -1.0 : 1.0;
    float2 cells = TuftGridPeriod / float2(TuftAlong, TuftRow);
    [unroll] for (int r = 0; r <= 1; r++)
    {
        float rowAt = row + r * rowSide, rowKey = rowAt - cells.y * floor(rowAt / cells.y);
        float rowOwn = TuftHash(float2(rowKey, 71.3));
        float along = at.x / TuftAlong + rowOwn * 7.0;
        float cell = floor(along), side = along - cell < 0.5 ? -1.0 : 1.0;
        [unroll] for (int c = 0; c <= 1; c++)
        {
            float cellAt = cell + c * side;
            float2 key = float2(cellAt - cells.x * floor(cellAt / cells.x), rowKey);
            float h = TuftHash(key + 0.37), k = TuftHash(key.yx + 19.1);
            float chance = saturate(amount * 1.6) * lerp(0.45, 1.0, rowOwn) * smoothstep(0.25, 0.55, clumped);
            if (h >= chance) continue;
            float2 stray = float2(frac(k * 13.7), frac(k * 41.3)) - 0.5;
            float size = lerp(TuftSmallest, TuftLargest, frac(k * 97.1) * frac(k * 97.1)) * lerp(0.7, 1.1, saturate(chance - h) );
            float2 off = float2((along - cellAt - 0.5 - stray.x * 2.0 * TuftStray) * TuftAlong / TuftLonger, (at.y / TuftRow - rowAt - 0.5 - stray.y * 2.0 * TuftStray) * TuftRow);
            float tall = saturate(size / TuftLargest * 1.3 + 0.25), foot = (1.0 - tall) * frac(k * 173.9);
            float rise = (up - foot) / tall - 0.3;
            float v = 1.0 - dot(off, off) / (size * size) - (rise > 0.0 ? rise * rise * 2.0 : rise * rise * 11.0);
            if (v > best)
            {
                best = v;
                thick = lerp(0.45, 1.0, frac(k * 57.7));
            }
        }
    }
    return best;
}

float Tufts(float3 p, float3 q, float lod)
{
    float up = (p.y - TuftBottom) / TuftThick;
    if (up < 0.0 || up > 1.0) return 0.0;
    float amount = saturate((SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, float3(q.x / TuftPatch, 0.91, q.z / TuftPatch), 0).r - TuftPatchFrom) * 4.0);
    if (amount < 0.01) return 0.0;
    float2 flat = q.xz - _CloudWind.xz - _CloudBy.xz, way = _CirrusGrid.zw;
    float thick;
    float v = TuftField(float2(dot(flat, way) + _CirrusGrid.x, dot(flat, float2(-way.y, way.x)) + _CirrusGrid.y), up, amount, thick);
    if (v < -TuftRagged * 0.5) return 0.0;
    float torn = SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, q / 1500.0 + 0.19, lod).r;
    float frayed = SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, q / 400.0 + 0.43, lod + 1.0).r;
    v = saturate(v * 0.8 + (torn * 0.6 + frayed * 0.4 - 0.6) * TuftRagged);
    return v * sqrt(v) * thick * TuftPeak;
}

float TuftLit(float y)
{
    return lerp(TuftBaseShade, 1.0, saturate((y - TuftBottom) / TuftThick));
}
