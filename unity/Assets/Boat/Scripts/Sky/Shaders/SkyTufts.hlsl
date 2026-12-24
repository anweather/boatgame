// The small high clouds as soft tufts under -cloud-fluff (#1546), in place of the thin sheet MidLayer cuts out of a repeating texture
// (SkyCommon.hlsl): each cell of a grid laid along the wind aloft (_CirrusGrid, whose 360 km every cell's size divides) holds one tuft or
// none, its place, size, height and thickness its own by the cell's hash, gathered in patches with clear sky between and in faint rows
// that wander; a tuft is thin at its edge, domed above and flatter below. Three texture reads a sample at most, as the sheet takes.
static const float TuftBottom = 5000.0, TuftThick = 350.0, TuftGridPeriod = 360000.0;
static const float TuftAlong = 480.0, TuftRow = 600.0, TuftStray = 0.45;
static const float TuftSmallest = 90.0, TuftLargest = 430.0, TuftLonger = 1.15;
static const float TuftClump = 5000.0, TuftGrain = 12000.0, TuftBow = 15000.0, TuftBowReach = 2400.0, TuftBand = 2000.0, TuftBandWander = 8000.0, TuftBanded = 0.85, TuftFull = 3.2, TuftFades = 5.0;
static const float TuftWhole = 1.15, TuftTorn = 0.85, TuftFrayed = 0.9, TuftThin = 0.42, TuftPeak = 0.12, TuftBaseLit = 0.22, TuftTopLit = 0.7, TuftPatch = 40000.0;
static const float TuftPatchFrom = 0.44, TuftMelt = 0.35;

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
    float clumped = smoothstep(0.25, 0.6, TuftNoise(at, TuftClump, 11.3)), grain = lerp(0.65, 1.2, TuftNoise(at, TuftGrain, 29.7));
    float band = 0.5 + 0.5 * sin(6.2831853 * (at.y / TuftBand + TuftNoise(at, TuftBandWander, 47.1) * 0.9));
    float full = saturate(amount * TuftFull) * clumped * lerp(1.0, band, TuftBanded);
    float sum = 0.0, most = 0.0, weighed = 0.0;
    float2 cells = TuftGridPeriod / float2(TuftAlong, TuftRow);
    float row = floor(at.y / TuftRow);
    [loop] for (int r = -1; r <= 1; r++)
    {
        float rowAt = row + r, rowKey = rowAt - cells.y * floor(rowAt / cells.y);
        float rowOwn = TuftHash(float2(rowKey, 71.3));
        float along = at.x / TuftAlong + rowOwn * 7.0, cell = floor(along);
        [loop] for (int c = -1; c <= 1; c++)
        {
            float cellAt = cell + c;
            float2 key = float2(cellAt - cells.x * floor(cellAt / cells.x), rowKey);
            float h = TuftHash(key + 0.37), k = TuftHash(key.yx + 19.1);
            float here = saturate((full - h) * TuftFades);
            if (here <= 0.0) continue;
            float big = frac(k * 97.1), size = lerp(TuftSmallest, TuftLargest, big * big) * grain;
            float2 stray = (float2(frac(k * 13.7), frac(k * 41.3)) - 0.5) * 2.0 * TuftStray;
            float2 off = float2((along - cellAt - 0.5 - stray.x) * TuftAlong / TuftLonger, (at.y / TuftRow - rowAt - 0.5 - stray.y) * TuftRow);
            float tall = saturate(size / TuftLargest * 1.2 + 0.25), foot = (1.0 - tall) * frac(k * 173.9);
            float rise = (up - foot) / tall - 0.3;
            float v = saturate(1.0 - (dot(off, off) / (size * size) + (rise > 0.0 ? rise * rise * 2.0 : rise * rise * 11.0)) * 0.6) * here;
            float own = lerp(0.35, 1.0, frac(k * 57.7));
            sum += v;
            most = max(most, v);
            weighed += v * own;
        }
    }
    thick = weighed / max(sum, 1e-4);
    return most + (min(sum, 1.0) - most) * TuftMelt;
}

float TuftAmount(float3 q)
{
    return saturate((SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, float3(q.x / TuftPatch, 0.91, q.z / TuftPatch), 0).r - TuftPatchFrom) * 4.0);
}

float TuftWholeAt(float3 q, float up, float amount, out float thick)
{
    float2 flat = q.xz - _CloudWind.xz - _CloudBy.xz, way = _CirrusGrid.zw;
    return TuftField(float2(dot(flat, way) + _CirrusGrid.x, dot(flat, float2(-way.y, way.x)) + _CirrusGrid.y), up, amount, thick);
}

float TuftTornOf(float v, float thick, float torn, float frayed)
{
    v = saturate(v * TuftWhole + (torn - 0.3) * TuftTorn + (frayed - 0.5) * TuftFrayed - TuftThin);
    return v * sqrt(v) * thick * TuftPeak;
}

float TuftTornAt(float v, float thick, float3 q, float lod)
{
    float torn = SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, q / 1200.0 + 0.19, max(lod - 1.0, 0.0)).r;
    float frayed = SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, q / 500.0 + 0.43, max(lod - 0.5, 0.0)).r;
    return TuftTornOf(v, thick, torn, frayed);
}

float Tufts(float3 p, float3 q, float lod)
{
    float up = (p.y - TuftBottom) / TuftThick;
    if (up < 0.0 || up > 1.0) return 0.0;
    float amount = TuftAmount(q);
    if (amount < 0.01) return 0.0;
    float thick, v = TuftWholeAt(q, up, amount, thick);
    if (v <= 0.02) return 0.0;
    return TuftTornAt(v, thick, q, lod);
}

float TuftLit(float y)
{
    return lerp(TuftBaseLit, TuftTopLit, saturate((y - TuftBottom) / TuftThick));
}
