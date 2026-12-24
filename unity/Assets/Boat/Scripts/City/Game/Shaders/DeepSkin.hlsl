// How the people of the city under the sea are painted, written by tools/deep-page/skin.mjs from the page's own words (tools/reef-people/page/skin.js and reef.js); change them there.
#ifndef BOAT_DEEP_SKIN
#define BOAT_DEEP_SKIN

static float skinWide;
static float3 hues[8];
static float3 eyeRest, irisHue;
static float2 gaze;
static float lid, dusk;

float DeepSkinHash(float3 p) { p = frac(p * float3(0.1031, 0.1130, 0.0973)); p += dot(p, p.yzx + 33.33); return frac((p.x + p.y) * p.z); }
float DeepSkinNoise(float3 p) {
    float3 i = floor(p), f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    return lerp(lerp(lerp(DeepSkinHash(i), DeepSkinHash(i + float3(1, 0, 0)), f.x), lerp(DeepSkinHash(i + float3(0, 1, 0)), DeepSkinHash(i + float3(1, 1, 0)), f.x), f.y),
        lerp(lerp(DeepSkinHash(i + float3(0, 0, 1)), DeepSkinHash(i + float3(1, 0, 1)), f.x), lerp(DeepSkinHash(i + float3(0, 1, 1)), DeepSkinHash(i + float3(1, 1, 1)), f.x),
            f.y), f.z);
}
float2 DeepSkinCells(float3 p) {
    float3 i = floor(p), f = frac(p);
    float a = 9.0, b = 9.0;
    for (int x = -1; x <= 1; x++) for (int y = -1; y <= 1; y++) for (int z = -1; z <= 1; z++) {
        float3 g = float3(x, y, z), c = i + g, o = float3(DeepSkinHash(c), DeepSkinHash(c + 17.3), DeepSkinHash(c + 41.7));
        float d = length(g + 0.12 + 0.76 * o - f);
        if (d < a) { b = a; a = d; } else b = min(b, d);
    }
    return float2(a, b);
}

static float3 famBase, famMark, famEdge, famLight;
static float4 famHow;
static float famGloved, famSeed;
static float feel[5];
static float skinClock;
static const float3 Heart = float3(0.0, 1.27, 0.05);
float armed(float3 o) { return smoothstep(0.15, 0.22, abs(o.x)) * smoothstep(1.16, 1.26, o.y); }
float lineOf(float v, float w) { float f = max(skinWide, 0.045); return smoothstep(w + f, w - f, v); }
float2 marks(float3 o, float warp) {
    float arm = armed(o), onHead = step(1.485 + 0.10 * o.z, o.y) * (1.0 - arm), size = famHow.y * (1.0 - 0.40 * onHead), along = lerp(o.y, 1.4 + abs(o.x), arm);
    float3 w = (float3(DeepSkinNoise(o * 7.0 + famSeed), DeepSkinNoise(o * 7.0 + famSeed + 31.0), DeepSkinNoise(o * 7.0 + famSeed + 57.0)) - 0.5) * (famHow.z + warp);
    int kind = int(famHow.x + 0.5);
    float m = 0.0, e = 0.0;
    [branch] if (kind == 0) {
        float s = abs(frac((along + w.x * 0.10) * 9.0 / size) - 0.5) * 2.0;
        m = lineOf(s, 0.42);
        e = lineOf(abs(s - 0.42), 0.07);
    } else [branch] if (kind == 1) {
        float3 p = arm > 0.5 ? float3(o.y, o.z, o.x * 0.10) : float3(o.x, o.z, o.y * 0.10);
        float n = DeepSkinNoise((p + w * 0.05) * 34.0 / size), s = abs(n - 0.5) * 2.0;
        m = lineOf(s, 0.26);
        e = lineOf(abs(s - 0.32), 0.05);
    } else [branch] if (kind == 2) {
        float2 c = DeepSkinCells((o + w * 0.05) * 21.0 / size);
        m = lineOf(c.x, 0.37);
        e = lineOf(abs(c.x - 0.40), 0.05);
    } else [branch] if (kind == 3) {
        float2 c = DeepSkinCells((o + w * 0.05) * 17.0 / size);
        m = 1.0 - lineOf(c.y - c.x, 0.13);
        e = lineOf(c.x, 0.13);
    } else [branch] if (kind == 4) {
        float3 p = (o + w * 0.16) * 30.0 / size;
        float n = sin(p.x * 1.7 + 2.2 * sin(p.y * 0.7)) + sin(p.y * 1.5 + 2.0 * sin(p.z * 0.9 + 1.0)) + sin(p.z * 1.7 + 2.1 * sin(p.x * 0.8 + 2.0));
        m = lineOf(abs(n), 0.42);
        e = lineOf(abs(abs(n) - 0.60), 0.13);
    } else [branch] if (kind == 5) {
        float s = abs(frac((along + w.x * 0.22) * 3.1 / size + 0.12) - 0.5) * 2.0;
        m = lineOf(s, 0.44);
        e = lineOf(abs(s - 0.49), 0.055);
    } else {
        float2 c = DeepSkinCells((o + w * 0.04) * 8.5 / size), f = DeepSkinCells(o * 46.0);
        m = max(lineOf(abs(c.x - 0.27), 0.065), lineOf(c.x, 0.13));
        e = max(lineOf(abs(c.x - 0.18), 0.045), lineOf(f.x, 0.22) * step(0.40, c.x));
    }
    return float2(clamp(m, 0.0, 1.0), clamp(e, 0.0, 1.0));
}
float3 DeepSkinned(float3 o, float3 n, float lips, float fin, float3 eye, out float shine) {
    float t = skinClock, from = distance(o, Heart), arm = armed(o);
    float calm = feel[0], glad = feel[1], afraid = feel[2], angry = feel[3], joke = feel[4];
    float ends = max(smoothstep(0.42, 0.86, abs(o.x)) * arm, smoothstep(0.42, 0.02, o.y));
    float2 m = marks(o, afraid * 0.9);
    float belly = smoothstep(-0.15, 0.75, n.z) * (1.0 - arm) * smoothstep(0.35, 0.8, o.y);
    float sole = smoothstep(0.3, 0.8, -n.y) * max(ends * arm, 0.0);
    float3 base = lerp(famBase, lerp(famBase, float3(0.86, 0.80, 0.68), 0.62), belly * 0.55);
    base *= (0.80 + 0.34 * DeepSkinNoise(o * 11.0) + 0.10 * DeepSkinNoise(o * 46.0)) * lerp(1.0, 0.62, smoothstep(0.1, -0.9, n.z) * (1.0 - arm));
    float face = smoothstep(0.045, 0.10, o.z - 0.02) * smoothstep(1.50, 1.56, o.y) * smoothstep(0.075, 0.03, abs(o.x)), quiet = 1.0 - 0.28 * max(face, max(belly * 0.7, sole));
    float3 c = lerp(base, famMark * (0.75 + 0.5 * DeepSkinNoise(o * 17.0 + 9.0)), m.x * 0.92 * quiet);
    c = lerp(c, famEdge, m.y * 0.75 * quiet);
    float front = smoothstep(eye.z - 0.075, eye.z - 0.045, o.z) * step(1.46, o.y), off = abs(abs(o.x) - eye.x), down = o.y - eye.y;
    float bar = smoothstep(0.004, -0.004, off - 0.013 * smoothstep(-0.115, -0.02, down) * smoothstep(0.075, 0.02, down) - 0.002) * step(-0.115, down) * step(down, 0.075) * front;
    float streak = smoothstep(0.003, -0.003, abs(down + 0.12 * (eye.z - o.z)) - 0.012 * smoothstep(eye.z - 0.16, eye.z - 0.04, o.z)) * step(eye.x + 0.018,
        abs(o.x)) * step(eye.z - 0.16, o.z) * step(1.46, o.y);
    float band = lerp(streak, bar, famHow.w);
    c = lerp(c, famMark * 0.55, band * 0.8);
    c = lerp(c, lerp(famLight, famBase, 0.25), ends * famGloved * 0.6 * (1.0 - m.x * 0.75));
    c = lerp(c, float3(0.88, 0.72, 0.58), sole * 0.6);
    c = lerp(c, famLight * float3(0.75, 0.5, 0.5), lips * 0.55);
    if (fin > 0.0) c = lerp(c, lerp(famLight * 0.8, famBase, 0.35), fin * 0.6);
    shine = 0.0;
    float breath = sin(t * 1.05 - from * 3.4);
    c *= 1.0 + calm * 0.13 * breath;
    if (glad > 0.01) {
        float ring = pow(max(0.5 + 0.5 * sin(t * 4.2 - from * 13.0), 0.0), 5.0);
        c = lerp(c, lerp(lerp(c, famLight * 0.6, 0.45), famLight * float3(1.35, 1.12, 0.9) + 0.03, 0.05 + 0.95 * ring), glad * 0.94);
        shine += glad * ring * 0.30;
    }
    if (afraid > 0.01) {
        float grey = dot(c, float3(0.35, 0.5, 0.15)), blot = smoothstep(0.42, 0.60, DeepSkinNoise(o * 13.0 + 4.0) * 0.65 + DeepSkinNoise(o * 31.0) * 0.35);
        float3 wan = lerp(float3(0.66, 0.68, 0.64), float3(0.30, 0.33, 0.34), blot * 0.55) * (0.90 + 0.35 * grey) * (0.96 + 0.04 * sin(t * 31.0 + o.y * 60.0));
        c = lerp(c, wan, afraid * 0.95);
    }
    if (angry > 0.01) {
        float beat = step(0.42, frac(t * 2.4 - from * 1.9)), hot = max(m.x, max(band, ends * 0.8));
        float3 ink = float3(0.022, 0.010, 0.016) + c * 0.05;
        c = lerp(c, lerp(ink, float3(0.95, 0.10, 0.025) * (0.45 + 0.85 * beat), max(hot, fin * 0.85)), angry * 0.96);
        shine += angry * hot * beat * 0.35;
    }
    if (joke > 0.01) {
        float hops = t * 2.4 - o.y * 1.6, hop = frac(hops), high = abs(sin(3.1416 * hop));
        float3 q = float3(o.x, o.y - 0.035 * high, o.z) * 8.5;
        float2 dots = DeepSkinCells(q + 3.0);
        float round_ = 0.20 + 0.17 * high, dot_ = smoothstep(round_ + 0.03, round_ - 0.03, dots.x);
        c = lerp(c, c * 0.8 + 0.03, joke * 0.5);
        c = lerp(c, lerp(famLight * float3(1.1, 0.95, 0.9), float3(0.62, 0.56, 0.36), high * 0.55), joke * dot_ * 0.96);
        shine += joke * dot_ * 0.10 * high;
    }
    return c;
}
#ifdef _DEEP_BEATS
static float3 beats;
float3 beaten(float3 c, float3 o, inout float shine) {
    float runs = 0.5 + 0.5 * sin(6.2832 * beats.x - distance(o, Heart) * 24.0), band = smoothstep(0.50, 0.92, runs) * beats.y;
    c = lerp(c, famLight * float3(1.35, 1.15, 0.95) + 0.03, max(band * 0.85, beats.z * 0.78));
    shine += band * 0.22 + beats.z * 0.30;
    return c;
}
#endif

float3 held(float3 v)
{
    return v * rsqrt(max(dot(v, v), 1e-20));
}

float3 DeepPainted(int part, int hue, float3 at, float3 normal, float3 rest, float3 restNormal, float3 ray, float3 painted, float2 uv, out float3 n, out float shine, out float sheen)
{
    float3 c = 0.5;
    n = held(normal);
    if (dot(n, _WorldSpaceCameraPos - at) < 0.0 && part != 0 && part != 3 && part != 9) n = -n;
    shine = 0.0;
    sheen = 0.0;
    [branch] if (part == 0) {
        c = DeepSkinned(rest, restNormal, uv.x, 0.0, eyeRest, shine);
        float gill = smoothstep(0.0035, 0.001, abs(frac((rest.y + abs(rest.z) * 0.6) / 0.017) - 0.5) * 0.017 * 0.5) * step(1.475, rest.y) * step(rest.y, 1.545) * step(0.030,
            abs(rest.x)) * smoothstep(-0.045, -0.02, rest.z) * smoothstep(0.05, 0.03, rest.z);
        c *= 1.0 - 0.6 * gill;
        #ifdef _DEEP_BEATS
        c = beaten(c, rest, shine);
        #endif
        sheen = 0.35;
    } else if (part == 1) {
        c = DeepSkinned(rest, restNormal, 0.0, 1.0, eyeRest, shine);
        c *= lerp(1.15, 0.72, smoothstep(0.30, 0.05, uv.x));
        #ifdef _DEEP_BEATS
        c = beaten(c, rest, shine);
        #endif
        sheen = 0.9;
    } else if (part == 2) {
        float3 d = held(ray), g = normalize(float3(sin(gaze.x), sin(gaze.y), 1.0));
        float3 r = normalize(cross(float3(0.0, 1.0, 0.0), g)), u = cross(g, r);
        float2 e = float2(dot(d, r), dot(d, u));
        float far = length(e), wide = lerp(0.40, 0.52, dusk);
        float pupil = length(e * float2(0.88, 1.18)) - wide;
        float3 iris = irisHue * 0.62 * (0.55 + 0.9 * DeepSkinNoise(float3(atan2(e.y, e.x) * 5.0, far * 6.0, 1.0))) * (1.15 - 0.7 * smoothstep(0.55, 0.80, far));
        c = lerp(float3(0.010, 0.013, 0.018), iris, smoothstep(0.0, 0.03, pupil));
        c = lerp(c, float3(0.05, 0.05, 0.06), smoothstep(0.80, 0.86, far));
        c = lerp(c, float3(0.62, 0.60, 0.54), smoothstep(0.88, 0.96, far));
        sheen = 3.0;
        c += float3(0.75, 0.85, 0.85) * smoothstep(0.985, 0.995, dot(d, normalize(float3(-0.22, 0.34, 1.0))));
        float shut = 1.05 - 2.1 * clamp(lid, 0.0, 1.0);
        if (d.y > shut) {
            c = DeepSkinned(float3(rest.x, eyeRest.y + 0.03, rest.z), float3(0.0, 0.3, 1.0), 0.0, 0.0, eyeRest, shine) * 0.8;
            sheen = 0.3;
        }
    } else if (part == 3) {
        c = float3(0.10, 0.022, 0.03);
    } else if (part == 4) {
        float3 own = hues[hue], q = rest * 420.0;
        float weave = 0.5 + 0.5 * sin(uv.y * 520.0) * sin(uv.x * 640.0), stripe = smoothstep(0.80, 0.84, uv.y) * smoothstep(0.95, 0.91, uv.y);
        c = own * (0.90 + 0.10 * weave) * (0.88 + 0.24 * DeepSkinNoise(rest * float3(16.0, 5.0, 16.0)));
        c = lerp(c, hues[hue == 0 ? 1 : 0] * 0.9, stripe * 0.75);
        float3 v = held(_WorldSpaceCameraPos - at);
        c = lerp(c, float3(0.95, 0.70, 0.34) * (0.4 + own), 0.30 * pow(max(1.0 - abs(dot(n, v)), 0.0), 2.0));
        sheen = 0.55;
    } else if (part == 5) {
        float rib = smoothstep(0.10, 0.0, abs(uv.x - 0.5)), frill = 0.5 + 0.5 * sin(uv.y * 70.0 + uv.x * 9.0);
        c = hues[hue] * (0.62 + 0.38 * DeepSkinNoise(rest * 38.0)) * (0.85 + 0.25 * frill);
        c = lerp(c, hues[hue] * 1.7 + float3(0.06, 0.05, 0.0), rib * 0.5);
        sheen = 0.8;
    } else if (part == 6) {
        float ring = 0.5 + 0.5 * sin(uv.y * 34.0), rib = 0.5 + 0.5 * cos(uv.x * 14.0 * 6.2832 * 0.5);
        c = lerp(hues[hue], hues[3], 0.35 * ring) * (0.80 + 0.25 * rib);
        float3 v = held(_WorldSpaceCameraPos - at);
        float f = abs(dot(n, v));
        c = lerp(c, 0.5 + 0.5 * cos(6.2832 * (float3(0.0, 0.33, 0.67) + f * 0.9)), 0.16);
        sheen = 1.6;
    } else if (part == 7) {
        c = hues[hue] * (0.78 + 0.35 * DeepSkinNoise(rest * float3(26.0, 26.0, 7.0)));
        sheen = hue == 5 ? 1.8 : 0.35;
    } else if (part == 8) {
        float bell = 0.5 + 0.5 * cos(uv.x * 6.2832 * 8.0);
        c = lerp(float3(0.05, 0.22, 0.24), float3(0.42, 0.92, 0.78), pow(max(bell, 0.0), 3.0) * smoothstep(0.05, 0.4, uv.y)) + float3(0.5, 0.35, 0.2) * smoothstep(0.16, 0.05,
            abs(uv.y - 0.3));
        shine = 0.30 + 0.08 * sin(skinClock * 1.3);
        if (hue == 2) { c = float3(0.16, 0.30, 0.17); shine = 0.0; }
        sheen = 2.2;
    } else {
        c = pow(max(painted, 0.0), 2.2);
    }
    return c;
}

#endif
