// A stream inland as gravel and clear water (#1819, -gravel-streams, GRAVEL_STREAMS), on StreamBanks.hlsl: a bed of stones by size, the large ones where the water has washed the small away, wet
// and darker under the water and at its edge; and over it shallow water by the sums of the river to follow (#1756): ripples that run downhill along the stream's own line, a low look
// mirroring the sky, glints, the sun dancing on the bed, and a little white where it is steep. It is drawn on the ground itself, so no sheet of water can stand off it or show an edge.
#ifndef BOAT_STREAM_WATER
#define BOAT_STREAM_WATER

struct StreamFlow
{
    float2 lean, still, moved, movedNext;
    float deep, share, high, hump, quick, seen;
};

float3 StreamSloped(float2 p)
{
    float2 i = floor(p), f = p - i, u = f * f * (3.0 - 2.0 * f), du = 6.0 * f * (1.0 - f);
    float a = Hash(i), b = Hash(i + float2(1.0, 0.0)), c = Hash(i + float2(0.0, 1.0)), d = Hash(i + 1.0), both = a - b - c + d;
    return float3(a + (b - a) * u.x + (c - a) * u.y + both * u.x * u.y, du * (float2(b - a, c - a) + both * u.yx));
}

float3 StreamSwell(float2 p, float blur)
{
    float3 broad = StreamSloped(p * float2(2.6, 1.15)), middle = StreamSloped(p * float2(6.1, 2.9) + 7.0), small_ = StreamSloped(p * float2(12.0, 7.2) + 3.0);
    float2 holds = saturate(1.0 - blur * float2(1.5, 3.2));
    return float3(broad.x * 0.5 + middle.x * 0.32 + small_.x * 0.18, broad.yz * float2(1.3, 0.575) + middle.yz * float2(1.952, 0.928) * holds.x + small_.yz * float2(2.16, 1.296) * holds.y);
}

StreamFlow StreamFlows(StreamHere here, float2 q, float pixel, float clock)
{
    StreamFlow f;
    float2 ahead;
    float even;
    float2 on = StreamLine(here.dots, ahead, even);
    f.still = even > 0.5 ? float2(on.y, on.x) : q;
    ahead = even > 0.5 ? ahead : float2(0.0, 1.0);
    float rests = Noise(on.rr * 0.11 + 5.0);
    f.quick = saturate(here.quick * lerp(0.45, 1.3, rests));
    float pool = (1.0 - f.quick) * smoothstep(0.35, 0.75, Noise(float2(on.r * 0.16, 9.0)));
    f.deep = max(here.within, 0.0);
    f.deep = 0.5 * (1.0 - exp(-f.deep * 0.9)) * (1.0 + 0.7 * pool) * lerp(1.0, 0.6, f.quick) + 0.03 * saturate(f.deep * 8.0);
    float turn = clock * 0.42, first = frac(turn), second = frac(turn + 0.5), gone = lerp(0.6, 1.7, f.quick) * 2.38;
    f.share = abs(first * 2.0 - 1.0);
    f.moved = f.still - float2(0.0, gone * first);
    f.movedNext = f.still - float2(0.0, gone * second) + 31.7;
    f.seen = saturate(1.35 - pixel * 3.2) * abs(even * 2.0 - 1.0);
    float2 lean = float2(0.0, 0.0);
    f.high = f.hump = 0.5;
    [branch] if (f.seen > 0.0)
    {
        float3 swell = lerp(StreamSwell(f.moved, 0.04 + pixel * 0.5), StreamSwell(f.movedNext, 0.04 + pixel * 0.5), f.share), hump = StreamSloped(f.still * float2(2.1, 1.6));
        f.high = swell.x;
        f.hump = hump.x;
        lean = (swell.yz * lerp(0.1, 0.17, f.quick) + hump.yz * float2(0.21, 0.16) * f.quick) * f.seen;
    }
    f.lean = (float2(ahead.y, -ahead.x) * lean.x + ahead * lean.y) * smoothstep(0.0, 0.05, f.deep);
    return f;
}

struct StreamStone
{
    float4 on;
    float tint;
};

StreamStone StreamStoneAt(float2 q, float size, float salt, float share, float pixel, inout float open)
{
    StreamStone s;
    s.on = float4(0.0, 0.0, 0.0, 0.0);
    s.tint = 0.0;
    [branch] if (open > 0.0 && pixel < size * 0.75)
    {
        float2 p = TroddenTurned(q, float2(0.8, 0.6)) / size + salt, cell = floor(p);
        [branch] if (TroddenHash(cell + 3.7) <= share) s.on = TroddenPebbles(q, size, salt, share, pixel, s.tint);
        open = s.on.x >= 1.0 ? 0.0 : open;
    }
    return s;
}

void StreamLaid(inout half3 color, inout float2 lean, half3 stone, StreamStone s)
{
    float kind = frac(s.tint * 7.3);
    half3 own = stone * lerp(0.72, 1.3, s.tint) * (kind < 0.16 ? half3(0.62, 0.6, 0.6) : lerp(half3(1.05, 1.0, 0.92), half3(0.95, 1.0, 1.04), kind));
    color = lerp(color * (1.0 - 0.45 * s.on.y * (1.0 - s.on.x)), own, s.on.x);
    lean = lerp(lean, s.on.zw * 1.25, s.on.x);
}

half3 StreamBed(float2 q, StreamHere here, float quick, float pixel, out float2 lean)
{
    float broad = Noise(q * 0.7 + 3.0), middle = Noise(q * 2.9 + 17.0), fine = Noise(q * 21.0 + 5.0);
    float washed = saturate(0.25 + 0.5 * quick + 0.55 * smoothstep(-1.2, 0.3, here.within) + (broad - 0.5) * 0.9);
    half3 stone = _StreamGravel.rgb * lerp(0.9, 1.08, broad);
    half3 color = stone * (0.7 + 0.2 * middle + 0.25 * lerp(0.5, fine, saturate(1.5 - pixel * 16.0)));
    lean = float2(0.0, 0.0);
    float open = 1.0;
    StreamStone boulder = StreamStoneAt(q + 0.7, 0.42, 5.0, 0.03 + 0.34 * washed * washed, pixel, open), cobble = StreamStoneAt(q, 0.2, 17.0, 0.25 + 0.45 * washed, pixel, open);
    StreamStone pebble = StreamStoneAt(q + 0.31, 0.1, 29.0, 0.75, pixel, open), grit = StreamStoneAt(q, 0.055, 37.0, 0.85, pixel, open);
    StreamLaid(color, lean, stone, grit);
    StreamLaid(color, lean, stone, pebble);
    StreamLaid(color, lean, stone, cobble);
    StreamLaid(color, lean, stone, boulder);
    float wet = smoothstep(-0.55, 0.0, here.within + (middle - 0.5) * 0.35);
    color *= lerp(half3(1.0, 1.0, 1.0), half3(0.8, 0.77, 0.69), wet);
    float weed = smoothstep(0.55, 0.8, broad * 0.6 + middle * 0.4) * smoothstep(0.1, 0.7, here.within) * (1.0 - quick);
    color = lerp(color, color * half3(0.62, 0.72, 0.4), weed * 0.6);
    return color;
}

float StreamTufts(float2 q, StreamHere here, float pixel)
{
    float seen = TroddenSeen(0.2, pixel), bare = saturate((1.0 - here.gravel * 1.25 + here.ragged.x) * 1.5) * saturate(-here.within * 2.0 - 0.3);
    [branch] if (seen * bare <= 0.0) return 0.0;
    float clumped = smoothstep(0.42, 0.7, Noise(q * 0.8 + 31.0) * 0.6 + Noise(q * 2.3 + 8.0) * 0.4);
    float thin = bare * lerp(0.12, 1.0, clumped);
    float tufts = max(FloorTufts(q, 0.24, 0.7, thin * thin, pixel), max(FloorTufts(q + 0.37, 0.15, 2.1, thin * thin, pixel), FloorTufts(q + 0.71, 0.34, 4.0, thin * thin * 0.8, pixel)));
    return tufts * seen;
}

half3 StreamOver(half3 bed, StreamHere here, StreamFlow f, float3 view, float3 sun, half3 light, half3 sky)
{
    float3 n = normalize(float3(-f.lean.x, 1.0, -f.lean.y));
    float down = max(-view.y, 0.16), through = f.deep * (1.0 + 0.5 * (1.0 / down - 1.0));
    half3 day = sky + light * 0.6;
    half3 body = lerp(half3(0.085, 0.115, 0.075), half3(0.035, 0.075, 0.062), saturate(f.deep * 1.5)) * day;
    float web = 0.45 * abs(f.high - 0.5) + abs(Noise(f.moved * 3.1 + f.lean * 2.0) - 0.5) + abs(Noise(f.still * 5.3 + 11.0) - 0.5);
    bed += bed * light * pow(saturate(1.0 - web * 1.8), 3.0) * f.seen * smoothstep(0.03, 0.14, f.deep) * 0.7;
    half3 seen = lerp(body, bed, exp(-through * half3(1.35, 0.72, 0.95)));
    float3 bounced = reflect(view, n);
    bounced = normalize(float3(bounced.x, max(abs(bounced.y), 0.02), bounced.z));
    float facing = saturate(dot(-view, n)), mirrors = min(0.03 + 0.97 * pow(1.0 - facing, 4.0), 0.72) * smoothstep(0.0, 0.06, f.deep);
    half3 mirrored = SampleSH(bounced) * lerp(0.62, 1.15, smoothstep(0.0, 0.35, bounced.y));
    half3 c = lerp(seen, mirrored, mirrors) + light * pow(saturate(dot(bounced, sun)), 420.0) * 1.4 * f.seen * smoothstep(0.0, 0.05, f.deep);
    float breaks = f.quick * smoothstep(0.5, 0.85, f.hump);
    [branch] if (breaks <= 0.02) return c;
    float2 stretch = float2(5.4, 2.1);
    float torn = lerp(Noise(f.moved * stretch) * 0.6 + Noise(f.moved * stretch * 3.1 + 5.0) * 0.4, Noise(f.movedNext * stretch) * 0.6 + Noise(f.movedNext * stretch * 3.1 + 5.0) * 0.4, f.share);
    float lace = lerp(0.5, lerp(Noise(f.moved * float2(27.0, 17.0)), Noise(f.movedNext * float2(27.0, 17.0)), f.share), f.seen);
    float white = smoothstep(0.95 - 0.45 * breaks, 1.2 - 0.45 * breaks, torn + 0.3 + 0.4 * (lace - 0.5)) * breaks * lace;
    return lerp(c, half3(0.8, 0.84, 0.84) * (sky * 0.9 + light * 0.5), saturate(white) * smoothstep(0.02, 0.08, f.deep));
}

#endif
