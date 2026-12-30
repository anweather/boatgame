// A stream's signs on the water (#784, -find-the-way; StreamSigns.cs says where): bluer water within, green and slow just outside, a torn line of foam
// with weed in it where it begins, and within it foam and weed lying along it. What drifts there is dragged by its heavy end, which hangs in the slower
// water below, so every patch is thick where the water comes from and thin where it goes: the thin end says which way it runs. _SeaStream is the
// middle's place, slope and bend, _SeaStreamRun how far the inside and the line have drifted, the way it runs along x and how strongly it shows.
// Compiled in (SEA_MET, LooksCompiled) only while a stream is near.
#ifndef BOAT_SEA_STREAM
#define BOAT_SEA_STREAM

#ifdef SEA_MET
float4 _SeaStream, _SeaStreamRun;

static const float StreamHalf = 1500.0, StreamFade = 1000.0, StreamLine = 2000.0, StreamPeriod = 8000.0;
static const half3 StreamBlue = half3(0.5, 0.72, 1.1), StreamGreen = half3(1.12, 1.16, 0.92), StreamWeedLit = half3(0.085, 0.066, 0.018);
static const float StreamGreenWide = 420.0, StreamMirrors = 0.22, StreamSeenTo = 420.0, StreamFoamWhite = 0.8, StreamWeedHides = 0.88;

struct StreamSea
{
    float share, slow, foam, weed;
};

float StreamOff(float2 xz)
{
    float dx = xz.x - _SeaStream.x;
    return xz.y - _SeaStream.y - dx * (_SeaStream.z + dx * _SeaStream.w);
}

float StreamCover(float off, float half_, float pixel)
{
    return saturate((min(off + pixel * 0.5, half_) - max(off - pixel * 0.5, -half_)) / pixel);
}

float StreamCell(float along, float off, float2 cell, float seed, out float2 at, out float2 made)
{
    float row = floor(off / cell.y);
    along += cell.x * WashHash(float2(row, seed), 3.0);
    float column = floor(along / cell.x), turns = round(StreamPeriod / cell.x);
    float2 id = float2(column - turns * floor(column / turns), row);
    made = float2(WashHash(id, seed), WashHash(id, seed + 7.0));
    at = float2(along - column * cell.x, off - (row + 0.5) * cell.y);
    return WashHash(id, seed + 13.0);
}

float StreamLace(float along, float off, float2 pixel, float seed)
{
    float broad = WashNoise(float2(along / 3.1, off / 0.42), seed), fine = WashNoise(float2(along / 0.8, off / 0.13), seed + 1.0), finest = WashNoise(float2(along / 0.27, off / 0.07), seed + 2.0);
    float lace = smoothstep(-0.12, 0.42, 0.5 * broad + 0.45 * fine + 0.25 * finest);
    return lerp(lace, 0.42, saturate(pixel.y * 2.5 - 0.1));
}

float StreamCombed(float along, float off, float2 pixel)
{
    float2 at, made;
    float there = StreamCell(along, off, float2(40.0, 6.25), 21.0, at, made), long_ = lerp(16.0, 36.0, made.x), t = at.x / long_;
    float aside = at.y - (made.y - 0.5) * 3.2 - 0.3 * WashNoise(float2(along / 5.3, made.x * 50.0), 9.0) - 0.12 * WashNoise(float2(along / 1.3, made.x * 90.0), 10.0);
    float wide = 0.46 * smoothstep(0.0, 0.06, t) * pow(saturate(1.0 - t), 1.4) * lerp(0.6, 1.2, made.y), soft = max(pixel.y, 0.05);
    float body = StreamCover(aside, wide, soft + wide * 0.5);
    return step(0.42, there) * saturate(body * 1.7 * StreamLace(along, off, pixel, 5.0));
}

float StreamWeedOf(float along, float off, float2 pixel)
{
    float2 at, made;
    float there = StreamCell(along, off, float2(20.0, 12.5), 41.0, at, made), long_ = lerp(5.5, 10.0, made.x), a = at.x - 2.0, soft = max(pixel.y, 0.05);
    float aside = at.y - (made.y - 0.5) * 7.0 - 0.35 * WashNoise(float2(a / 3.0, made.x * 60.0), 12.0), ragged = 0.09 * WashNoise(float2(along, off) * 3.3, 14.0);
    float head = StreamCover(length(float2((a - 0.5) * 0.8, aside)) + ragged, 0.42, max(max(pixel.x, pixel.y), 0.08));
    float t = (a - 0.6) / long_, spread = 0.95 * smoothstep(0.0, 0.4, t), gap = max(spread * 0.4, 0.02), blade = clamp(round(aside / gap), -2.0, 2.0);
    float own = WashHash(float2(blade + 9.0, floor(made.x * 97.0)), 11.0), tip = 0.55 + 0.45 * own;
    float thin = 0.15 * smoothstep(0.0, 0.1, t) * pow(saturate(1.0 - t / tip), 0.6) * lerp(0.7, 1.2, own);
    float blades = StreamCover(aside - blade * gap - 0.2 * t * sin(a * lerp(0.8, 1.7, own) + own * 20.0) + ragged * 0.7, thin, soft);
    return step(0.3, there) * max(head, blades * smoothstep(-0.05, 0.02, t));
}

StreamSea StreamSeaAt(float2 xz, float2 pixel, float away)
{
    StreamSea s;
    s.share = s.slow = s.foam = s.weed = 0.0;
    float off = StreamOff(xz), past = abs(off) - StreamLine, way = _SeaStreamRun.z;
    s.share = _SeaStreamRun.w * (1.0 - smoothstep(0.0, 1.0, (abs(off) - StreamHalf) / StreamFade));
    s.slow = _SeaStreamRun.w * smoothstep(-30.0, 30.0, past) * (1.0 - smoothstep(60.0, StreamGreenWide, past));
    float along = (xz.x - _SeaStream.x) * way;
    [branch] if (abs(past) < 60.0)
    {
        float line_ = along + _SeaStreamRun.y;
        float e = past + 15.0 * WashNoise(float2(line_ / 170.0, 2.0), 1.0) + 4.0 * WashNoise(float2(line_ / 31.0, 5.0), 2.0);
        float wide = 3.0 + 1.9 * WashNoise(float2(line_ / 23.0, 9.0), 4.0) + 0.8 * WashNoise(float2(line_ / 6.1, 3.0), 4.0), dense = saturate(1.0 - abs(e) / wide);
        float clump = 0.5 + 0.5 * WashNoise(float2(line_ / 4.3, e / 1.7), 6.0), afar = saturate(pixel.y / 4.0);
        s.foam = saturate(smoothstep(0.0, 0.55, dense) * lerp(1.9 * StreamLace(line_, e * 0.6, pixel, 15.0) * lerp(0.35, 1.0, clump), 0.8, afar)) * min(1.0, wide * 2.0 / max(pixel.y, 0.1));
        float mat = 0.6 * WashNoise(float2(line_ / 2.4, e / 0.7), 8.0) + 0.4 * WashNoise(float2(line_ / 0.7, e / 0.22), 18.0);
        s.weed = smoothstep(0.28, 0.42, mat) * smoothstep(0.15, 0.4, dense) * (1.0 - saturate(pixel.y / 8.0));
    }
    [branch] if (s.share > 0.02 && away < StreamSeenTo)
    {
        float inside = along + _SeaStreamRun.x, near = 1.0 - smoothstep(StreamSeenTo * 0.5, StreamSeenTo, away);
        float much = lerp(0.8, 1.0, smoothstep(0.98, 0.6, s.share)) * smoothstep(0.02, 0.3, s.share);
        s.foam = max(s.foam, StreamCombed(inside, off, pixel) * near * much);
        s.weed = max(s.weed, StreamWeedOf(inside, off, pixel) * near * smoothstep(0.02, 0.3, s.share));
    }
    s.foam *= StreamFoamWhite * _SeaStreamRun.w;
    s.weed *= _SeaStreamRun.w * StreamWeedHides;
    return s;
}

half3 StreamWater(half3 color, StreamSea s)
{
    return color * lerp(1.0, StreamBlue, s.share) * lerp(1.0, StreamGreen, s.slow);
}
#endif

#endif
