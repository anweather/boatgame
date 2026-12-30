// Where gravel lies and water runs along an island's streams (#1819, -gravel-streams, GRAVEL_STREAMS), read from GravelFine.cs's map: squares of ground, a metre between dots, each dot how
// thick the gravel lies, how far inside the water it is, how quick that runs and how far inland it is, and beside it how far down the stream and across it. Every edge is broken by noise finer
// than the map. Read by the ground (Land.shader, with StreamWater.hlsl) and by the grass, which gives way to it. Below TroddenGround.hlsl.
#ifndef BOAT_STREAM_BANKS
#define BOAT_STREAM_BANKS

TEXTURE2D(_StreamDots);
TEXTURE2D(_StreamAt);
TEXTURE2D(_StreamLines);
TEXTURE2D(_StreamTurf);
float4 _StreamRect, _StreamSize, _StreamGravel;

static const float StreamDots = 16.0, StreamBank = 4.0;

struct StreamHere
{
    float gravel, within, water, quick, inland, begun;
    float2 dots, ragged;
};

float StreamNoise(float2 p)
{
    float2 i = floor(p), f = p - i, u = f * f * (3.0 - 2.0 * f);
    return lerp(lerp(TroddenHash(i), TroddenHash(i + float2(1.0, 0.0)), u.x), lerp(TroddenHash(i + float2(0.0, 1.0)), TroddenHash(i + 1.0), u.x), u.y);
}

StreamHere StreamAt(float2 q, float pixel)
{
    StreamHere here = (StreamHere)0;
    here.within = -StreamBank;
    float2 on = (q - _StreamRect.xy) * _StreamRect.z, tile = floor(on);
    [branch] if (_StreamRect.z <= 0.0 || any(tile < 0.0) || any(tile >= _StreamSize.xy)) return here;
    float4 slot = LOAD_TEXTURE2D(_StreamAt, int2(tile));
    [branch] if (slot.a < 0.5) return here;
    here.dots = floor(slot.xy * 255.0 + 0.5) * (StreamDots + 2.0) + 1.0 + (on - tile) * StreamDots;
    float4 there = SAMPLE_TEXTURE2D_LOD(_StreamDots, sampler_LinearClamp, here.dots * _StreamSize.zw, 0);
    float slow = StreamNoise(q * 0.43 + 11.0) - 0.5, middle = StreamNoise(q * 1.3 + 47.0) - 0.5, quick = 0.0, close = saturate(1.5 - pixel * 4.0);
    [branch] if (close > 0.0) quick = (StreamNoise(q * 4.1 + 5.0) - 0.5) * close;
    here.ragged = float2(slow * 0.55 + middle * 0.35 + quick * 0.25, slow * 0.5 + middle * 0.42 + quick * 0.2);
    here.gravel = there.r;
    here.within = (there.g - 0.5) * 2.0 * StreamBank + here.ragged.y;
    here.quick = there.b;
    here.inland = there.a;
    here.begun = smoothstep(0.35, 0.65, there.a + here.ragged.x * 0.5);
    here.water = smoothstep(-0.02 - pixel, 0.02 + pixel, here.within) * here.begun;
    return here;
}

float4 StreamTurfed(float2 dots)
{
    float4 root = SAMPLE_TEXTURE2D_LOD(_StreamTurf, sampler_LinearClamp, dots * _StreamSize.zw, 0);
    return float4(root.rgb * root.rgb, root.a * 2.0);
}

float StreamGravelShare(StreamHere here, float pixel)
{
    float soft = 0.2 + saturate(pixel * 0.5);
    return max(here.water, here.begun * smoothstep(0.42 - soft, 0.42 + soft, here.gravel + here.ragged.x * smoothstep(0.0, 0.2, here.gravel)));
}

float2 StreamLine(float2 dots, out float2 ahead, out float even)
{
    float2 at = dots - 0.5, low = floor(at), on = at - low;
    float2 a = LOAD_TEXTURE2D(_StreamLines, int2(low)).rg, b = LOAD_TEXTURE2D(_StreamLines, int2(low) + int2(1, 0)).rg;
    float2 c = LOAD_TEXTURE2D(_StreamLines, int2(low) + int2(0, 1)).rg, d = LOAD_TEXTURE2D(_StreamLines, int2(low) + int2(1, 1)).rg;
    float2 falls = float2(lerp(b.r - a.r, d.r - c.r, on.y), lerp(c.r - a.r, d.r - b.r, on.x));
    float fast = length(falls), wide = max(max(abs(b.g - a.g), abs(d.g - c.g)), max(abs(c.g - a.g), abs(d.g - b.g)));
    even = smoothstep(0.55, 0.85, fast) * smoothstep(1.6, 1.25, fast) * smoothstep(1.6, 1.15, wide);
    ahead = falls / max(length(falls), 1e-3);
    return lerp(lerp(a, b, on.x), lerp(c, d, on.x), on.y);
}

#endif
