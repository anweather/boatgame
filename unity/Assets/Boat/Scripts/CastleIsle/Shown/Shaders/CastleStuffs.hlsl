// What the castle island's built things look like close by (#1823), as its page draws them (tools/castle-page/page/shaders.js): each stuff (CastleIsleStuff, by number) painted by sums
// from its own metres: weathered plaster, stone in courses, field stone, tile in rolls, boards, rush mats, paper windows, banners. Noise and ripples are shared with the island's
// water.
#ifndef BOAT_CASTLE_STUFFS
#define BOAT_CASTLE_STUFFS

float CastleMod(float a, float b) { return a - b * floor(a / b); }
float CastleStep(float a, float b, float v)
{
    float t = saturate((v - a) / (b - a));
    return t * t * (3.0 - 2.0 * t);
}

float CastleGrain(float2 p) {
  uint2 q = uint2(int2(floor(p)) + 40000);
  uint h = q.x * 374761393u + q.y * 668265263u;
  h = (h ^ (h >> 13u)) * 1274126177u;
  return float((h ^ (h >> 16u)) & 65535u) / 65535.0;
}
float CastleNoise(float2 p) {
  float2 i = floor(p), f = p - i;
  f = f * f * (3.0 - 2.0 * f);
  return lerp(lerp(CastleGrain(i), CastleGrain(i + float2(1.0, 0.0)), f.x), lerp(CastleGrain(i + float2(0.0, 1.0)), CastleGrain(i + float2(1.0, 1.0)), f.x), f.y);
}
float CastleCloudy(float2 p) { return CastleNoise(p) * 0.52 + CastleNoise(p * 2.13 + 7.0) * 0.28 + CastleNoise(p * 4.41 + 19.0) * 0.14 + CastleNoise(p * 9.1 + 3.0) * 0.06; }
float2 CastleRipple(float2 q, float t) {
  float2 a = q + float2(t * 0.6, t * 0.35), b = q * 2.3 + float2(-t * 0.5, t * 0.7), c = q * 5.1 + float2(t * 0.9, -t * 0.6);
  return float2(CastleNoise(a) - CastleNoise(a + float2(0.3, 0.0)), CastleNoise(a) - CastleNoise(a + float2(0.0, 0.3))) + 0.5 * float2(CastleNoise(b) - CastleNoise(b + float2(0.3,
      0.0)), CastleNoise(b) - CastleNoise(b + float2(0.0, 0.3))) + 0.3 * float2(CastleNoise(c) - CastleNoise(c + float2(0.3, 0.0)), CastleNoise(c) - CastleNoise(c + float2(0.0, 0.3)));
}
float3 CastleBumped(float3 n, float3 p, float2 uv, float2 slope) {
  float3 dx = ddx(p), dy = ddy(p);
  float2 ux = ddx(uv), uy = ddy(uv);
  float det = ux.x * uy.y - ux.y * uy.x;
  if (abs(det) < 1e-12) return n;
  float3 t = (dx * uy.y - dy * ux.y) / det, b = (dy * ux.x - dx * uy.x) / det;
  t -= n * dot(n, t);
  b -= n * dot(n, b);
  return normalize(n - normalize(t + 1e-6) * slope.x - normalize(b + 1e-6) * slope.y);
}
float line1(float v, float wide, float soft) { return CastleStep(wide + soft, wide, abs(v)); }
float4 CastleRubble(float2 g, float loose1) {
  float2 i = floor(g), f = g - i, near = float2(0.0, 0.0);
  float one = 9.0, two = 9.0, which = 0.0;
  for (int y = -1; y <= 1; y++)
    for (int x = -1; x <= 1; x++) {
      float2 o = float2(float(x), float(y)), q = o + 0.5 + loose1 * (float2(CastleGrain(i + o), CastleGrain(i + o + 71.0)) - 0.5) - f;
      float big = 0.86 + 0.34 * CastleGrain(i + o + 29.0), d = max(max(abs(q.x), abs(q.y)), dot(abs(q), float2(0.72, 0.72))) * big;
      if (d < one) { two = one; one = d; near = q; which = CastleGrain(i + o + 13.0); }
      else if (d < two) two = d;
    }
  return float4(near, two - one, which);
}
float4 CastleCourses(float2 p) {
  p.y += 0.10 * CastleNoise(float2(p.x * 0.55, p.y * 0.4)) + 0.035 * CastleNoise(p * 2.1);
  float row = floor(p.y / 0.62), in1 = frac(p.y / 0.62) * 0.62, wide = 0.95 + 0.25 * CastleGrain(float2(row, 5.0)), x = p.x / wide + CastleGrain(float2(row,
      9.0)) * 7.0 + 0.10 * (in1 - 0.31) * (CastleGrain(float2(row, 21.0)) * 2.0 - 1.0), n = floor(x + 0.5), best = n;
  float mark = 9.0;
  for (int k = -1; k <= 1; k++) { float m = n + float(k), at1 = m + 0.62 * (CastleGrain(float2(m, row)) - 0.5); if (abs(x - at1) < mark) { mark = abs(x - at1); best = m; } }
  float at2 = best + 0.62 * (CastleGrain(float2(best, row)) - 0.5), cell = x > at2 ? best : best - 1.0, side1 = mark * wide, high = 0.62;
  float split = step(0.74, CastleGrain(float2(cell, row + 40.0))), cut1 = 0.26 + 0.12 * CastleGrain(float2(cell, row + 80.0)), part = 0.0;
  if (split > 0.5) { part = step(cut1, in1); high = part > 0.5 ? 0.62 - cut1 : cut1; in1 = part > 0.5 ? in1 - cut1 : in1; }
  float low1 = min(in1, high - in1), edge = min(side1, low1);
  edge -= 0.035 * CastleStep(0.10, 0.0, side1) * CastleStep(0.10, 0.0, low1) * 2.0;
  float2 tilt = float2(side1 < low1 ? sign(at2 - x) : 0.0, side1 < low1 ? 0.0 : sign(in1 - high * 0.5));
  return float4(tilt * CastleStep(0.085, 0.01, edge), edge, CastleGrain(float2(cell * 3.0 + part, row * 5.0)));
}
float3 CastleAged(float3 c, float2 uv, float which) {
  float3 warm = c * float3(1.05, 0.95, 0.82), cold = c * float3(0.86, 0.90, 0.92);
  c = lerp(cold, warm, which) * (0.70 + 0.42 * frac(which * 7.31));
  float bloom1 = CastleStep(0.62, 0.80, CastleCloudy(uv * 3.1 + which * 9.0));
  c = lerp(c, float3(0.40, 0.41, 0.36), bloom1 * 0.38);
  return c * (0.80 + 0.36 * CastleCloudy(uv * 2.2 + 5.0));
}
float3 CastleBlossom(float2 p, float3 ground, float3 ink) {
  float a = atan2(p.x, p.y), r = length(p), petal = 0.34 + 0.13 * abs(cos(a * 2.5)) - 0.05 * CastleStep(0.93, 1.0, abs(cos(a * 2.5)));
  float in1 = CastleStep(petal + 0.015, petal - 0.015, r) * CastleStep(0.055, 0.075, r) * CastleStep(0.0, 0.03, abs(sin(a * 2.5)) * r - 0.004), ring = CastleStep(0.015, 0.0, abs(r - 0.47) - 0.018);
  return lerp(ground, ink, max(in1, ring));
}
#if defined(DAM_STONE)
float _DamLevel;

float DamBand(float y, float at, float thick, float2 along)
{
  float edge = y - at + 0.9 * (CastleNoise(along) - 0.5) + 0.25 * (CastleNoise(along * 4.3 + 9.0) - 0.5);
  return CastleStep(thick, 0.0, abs(edge));
}

void DamStone(float2 uv, float far, inout float3 c, inout float3 n, inout float shine, float3 p)
{
  float close = saturate(1.0 - far / 34.0), nearer = saturate(1.0 - far / 9.0), around = p.x + p.z * 0.35, wet = saturate((c.g / max(c.r, 1e-3) - 0.98) * 7.0);
  float2 wall = float2(around, p.y), hung = float2(around * 1.3, p.y * 0.075), thin = float2(around * 4.7, p.y * 0.16);
  float big = CastleCloudy(uv * 0.55 + 3.0), mid = CastleCloudy(uv * 2.1 + 17.0), grain = CastleNoise(uv * 31.0) * 0.6 + CastleNoise(uv * 77.0) * 0.4;
  c *= 0.74 + 0.36 * big + 0.24 * mid;
  c *= lerp(1.0, 0.74 + 0.52 * grain, close);
  float pits = CastleStep(0.70, 0.84, CastleNoise(uv * 9.0 + 5.0)) * CastleStep(0.45, 0.65, CastleNoise(uv * 2.3));
  c *= 1.0 - 0.42 * pits * close;
  float white = 0.0, dark = 0.0;
  for (int k = 0; k < 4; k++)
  {
    float at = 8.5 + 6.1 * float(k) + 2.4 * CastleGrain(float2(float(k), 7.0)), much = CastleStep(0.30, 0.62, CastleCloudy(float2(around * 0.09 + float(k) * 5.0, float(k))));
    white = max(white, much * DamBand(p.y, at, 1.15, float2(around * 0.22, float(k) * 3.0)));
    dark = max(dark, much * DamBand(p.y, at - 1.7, 1.5, float2(around * 0.17, float(k) * 7.0)));
  }
  float runs = CastleStep(0.52, 0.74, CastleCloudy(hung + 21.0)) * 0.7 + CastleStep(0.56, 0.80, CastleNoise(thin + 3.0)) * 0.45;
  c = lerp(c, float3(0.42, 0.40, 0.34) * (0.7 + 0.5 * mid), saturate(white * (0.35 + 0.65 * mid)) * 0.55);
  c *= lerp(float3(1.0, 1.0, 1.0), float3(0.52, 0.47, 0.42), saturate(dark * 0.55 + runs * 0.75) * 0.85);
  c = lerp(c, c * float3(1.22, 0.92, 0.62), CastleStep(0.58, 0.80, CastleCloudy(wall * float2(0.33, 0.12) + 50.0)) * 0.6);
  float grown = CastleStep(0.46, 0.70, CastleCloudy(uv * 1.1 + 40.0) + 0.45 * wet + 0.25 * n.y - 0.18);
  c = lerp(c, lerp(float3(0.050, 0.066, 0.024), float3(0.115, 0.128, 0.048), mid) * (0.6 + 0.8 * grain), grown * saturate(wet * 1.3 + 0.55 * saturate(n.y) + 0.10));
  float crust = CastleStep(0.62, 0.76, CastleNoise(uv * 5.1 + 2.0 * CastleNoise(uv * 1.7)) * 0.75 + 0.25 * grain) * (1.0 - wet);
  c = lerp(c, float3(0.40, 0.405, 0.35) * (0.75 + 0.4 * grain), crust * 0.42 * close);
  shine = 0.55 * wet;
  float2 q = uv * 5.0, q2 = uv * 17.0;
  n = CastleBumped(n, p, uv, (float2(CastleNoise(q) - CastleNoise(q + float2(0.35, 0.0)), CastleNoise(q) - CastleNoise(q + float2(0.0, 0.35))) * 1.3 +
    float2(CastleNoise(q2) - CastleNoise(q2 + float2(0.4, 0.0)), CastleNoise(q2) - CastleNoise(q2 + float2(0.0, 0.4))) * 0.7 * nearer) * close);
}
#endif

void CastleStuffed(int s, float2 uv, float far, inout float3 c, inout float3 n, inout float shine, inout float3 gives, inout float open, float3 p)
{
  float close = clamp(1.0 - far / 40.0, 0.0, 1.0), nearer = clamp(1.0 - far / 14.0, 0.0, 1.0);
#if defined(DAM_STONE)
  if (s == 23) {
    DamStone(uv, far, c, n, shine, p);
    return;
  }
#endif
  if (s == 0) {
    c *= 0.88 + 0.14 * CastleCloudy(uv * float2(0.7, 0.35)) + 0.07 * close * (CastleNoise(uv * 21.0) - 0.5);
    float run1 = CastleStep(0.50, 0.78, CastleCloudy(float2(uv.x * 2.7, uv.y * 0.20) + 5.0)), thin = CastleStep(0.62, 0.9, CastleNoise(float2(uv.x * 9.0, uv.y * 0.35) + 31.0));
    c *= lerp(float3(1.0, 1.0, 1.0), float3(0.72, 0.69, 0.62), clamp(run1 * 0.55 + thin * 0.35, 0.0, 0.8));
    c = lerp(c, float3(0.30, 0.285, 0.25), CastleStep(0.70, 0.86, CastleCloudy(uv * 1.9 + 60.0)) * 0.35);
  } else if (s == 1 || s == 23) {
    float fade = clamp(1.0 - far / 210.0, 0.0, 1.0);
    float4 g = s == 1 ? CastleCourses(uv) : float4(0.0, 0.0, 0.3, CastleGrain(floor(p.xz * 0.6) + floor(p.y * 1.6)));
    float joint = CastleStep(0.004, 0.030, g.z), worn = CastleStep(0.0, 0.16, g.z);
    c = CastleAged(c, uv, lerp(0.5, g.w, fade)) * lerp(1.0, lerp(0.20, 1.0, joint) * lerp(0.80, 1.05, worn), fade);
    c *= lerp(1.0, 0.82 + 0.36 * CastleNoise(uv * 23.0), close);
    float low2 = CastleStep(5.0, 0.0, p.y - 40.0) * CastleStep(0.35, 0.65, CastleCloudy(uv * float2(0.8, 0.5) + 3.0));
    c = lerp(c, float3(0.075, 0.092, 0.036) * (0.7 + 0.6 * CastleNoise(uv * 13.0)), clamp(low2 * 0.55 + (1.0 - joint) * CastleStep(0.5, 0.75, CastleCloudy(uv * 0.4 + 8.0)) * 0.7, 0.0, 0.8));
    c *= lerp(float3(1.0, 1.0, 1.0), float3(0.74, 0.70, 0.66), CastleStep(0.52, 0.8, CastleCloudy(float2(uv.x * 2.4, uv.y * 0.22) + 40.0)) * 0.6);
    n = CastleBumped(n, p, uv, (-g.xy * 0.55 + (float2(CastleNoise(uv * 7.0), CastleNoise(uv * 7.0 + 31.0)) - 0.5) * 0.7 * close) * fade);
  } else if (s == 21) {
    float fade = clamp(1.0 - far / 120.0, 0.0, 1.0);
    float2 q = uv + 0.05 * float2(CastleNoise(uv * 4.0), CastleNoise(uv * 4.0 + 17.0));
    float4 g = CastleRubble(q / float2(0.40, 0.25), 0.72);
    float joint = CastleStep(0.02, 0.20, g.z), dome = clamp(1.0 - dot(g.xy, g.xy) * 1.5, 0.0, 1.0);
    c = CastleAged(c, uv, lerp(0.5, g.w, fade)) * lerp(1.0, lerp(0.13, 1.0, joint) * (0.70 + 0.38 * dome), fade) * lerp(1.0, 0.8 + 0.4 * CastleNoise(uv * 26.0), close);
    float grown = CastleStep(0.50, 0.70, CastleCloudy(uv * 1.3 + 13.0));
    c = lerp(c, float3(0.085, 0.105, 0.034) * (0.6 + 0.8 * CastleNoise(uv * float2(31.0, 11.0))), clamp(grown * 0.62 + (1.0 - joint) * 0.42, 0.0, 0.85) * fade);
    n = CastleBumped(n, p, uv, (g.xy * float2(-1.7, -1.5) * joint + (float2(CastleNoise(uv * 9.0), CastleNoise(uv * 9.0 + 31.0)) - 0.5) * 0.6 * close) * fade);
  } else if (s == 22) {
    float tuft = CastleNoise(uv * float2(26.0, 26.0)) * 0.6 + CastleNoise(uv * 61.0) * 0.4, green1 = CastleStep(-0.02, 0.03, c.g - c.r * 0.92);
    c *= (0.74 + 0.5 * CastleCloudy(uv * 1.1)) * lerp(1.0, 0.5 + tuft, close);
    c = lerp(c, float3(0.115, 0.083, 0.050) * (0.7 + 0.6 * tuft), CastleStep(0.50, 0.68, CastleCloudy(uv * 0.9 + 27.0)) * 0.6);
    c = lerp(c, c * float3(1.18, 1.05, 0.7), CastleStep(0.5, 0.8, CastleCloudy(uv * 0.33 + 7.0)) * 0.6 * green1);
    float2 q = uv * 11.0;
    n = CastleBumped(n, p, uv, float2(CastleNoise(q) - CastleNoise(q + float2(0.4, 0.0)), CastleNoise(q) - CastleNoise(q + float2(0.0, 0.4))) * close * 1.1);
  } else if (s == 2) {
    float a = uv.x / 0.31, fold = frac(a) - 0.5, course = frac(uv.y / 0.30), fade = clamp(1.0 - far / 120.0, 0.0, 1.0), round1 = CastleStep(0.26, 0.20, abs(fold));
    c *= 0.86 + 0.24 * CastleGrain(float2(floor(a), floor(uv.y / 0.30))) * fade + 0.16 * CastleCloudy(uv * 0.5);
    c *= lerp(1.0, lerp(0.52, 1.10, round1) * lerp(0.72, 1.0, CastleStep(0.0, 0.14, course)), fade);
    n = CastleBumped(n, p, uv, float2(round1 * -fold * 4.2, (course - 0.5) * 0.24) * fade * -1.0);
    shine = 0.30;
  } else if (s == 3 || s == 9) {
    float wide = s == 9 ? 0.24 : 0.5, b = uv.y / wide, row = floor(b), edge = min(frac(b), 1.0 - frac(b)) * wide;
    float grainy = CastleNoise(float2(uv.x * 2.2 + row * 7.0, uv.y * 42.0)) * 0.6 + CastleNoise(float2(uv.x * 6.0, uv.y * 90.0)) * 0.4;
    c *= 0.82 + 0.26 * CastleGrain(float2(row, 3.0)) + 0.34 * close * (grainy - 0.5);
    if (s == 9) c *= lerp(1.0, 0.45 + 0.55 * CastleStep(0.0, 0.012, edge), close);
  } else if (s == 4) {
    c *= 0.92 + 0.12 * CastleCloudy(uv * 1.3);
    shine = 0.22;
  } else if (s == 5) {
    shine = 1.6;
    c *= 0.8 + 0.3 * CastleNoise(uv * 9.0);
  } else if (s == 6) {
    float2 g = float2(uv.x / 1.82, uv.y / 0.91), i = floor(g), f = g - i;
    f = min(f, 1.0 - f) * float2(1.82, 0.91);
    float rush = CastleNoise(float2(uv.x * 160.0, uv.y * 3.0));
    c *= 0.86 + 0.16 * CastleMod(i.x + i.y, 2.0) + 0.16 * nearer * (rush - 0.5);
    c = lerp(float3(0.045, 0.055, 0.035), c, CastleStep(0.022, 0.03, f.y));
  } else if (s == 7) {
    float2 g = float2(uv.x / 0.23, uv.y / 0.31), f = min(frac(g), 1.0 - frac(g)) * float2(0.23, 0.31);
    float bar = max(CastleStep(0.014, 0.010, f.x), CastleStep(0.014, 0.010, f.y));
    gives = float3(1.0, 0.56, 0.24) * _CastleNight * 0.75 * (1.0 - bar);
    c = lerp(c, float3(0.16, 0.10, 0.06), bar);
  } else if (s == 8) {
    float row = floor(uv.y * 5.0);
    float2 f = float2(uv.x - 0.5, frac(uv.y * 5.0) - 0.5);
    float3 ink = float3(0.86, 0.83, 0.74);
    if (row > 0.5) c = CastleBlossom(f * float2(1.05, 1.3), c, ink);
    c = lerp(ink, c, CastleStep(0.0, 0.01, min(abs(uv.y - 0.12), abs(uv.y - 0.17)) - 0.012));
    c *= 0.9 + 0.16 * CastleNoise(float2(uv.x * 5.0, uv.y * 3.0));
  } else if (s == 10) {
    c *= 0.8 + 0.4 * CastleCloudy(uv * 2.0);
  } else if (s == 11) {
    c *= 0.62 + 0.42 * CastleNoise(float2(uv.x * 17.0, uv.y * 1.5)) + 0.35 * close * (CastleNoise(float2(uv.x * 70.0, uv.y * 4.0)) - 0.5);
  } else if (s == 12) {
    float f = (frac(uv.x / 0.31) - 0.5) * 0.31, y = uv.y - floor(uv.y / 0.5) * 0.5;
    float fade = clamp(1.0 - far / 70.0, 0.0, 1.0), disc = CastleStep(0.075, 0.062, length(float2(f, frac(uv.y / 0.13) * 0.13 - 0.065)));
    c *= lerp(1.05, lerp(0.5, 1.5, disc), fade);
    shine = 0.2;
  } else if (s == 20) {
    float joint = abs(frac(uv.x / 0.34) - 0.5), lap = frac(uv.y / 0.105), fade = clamp(1.0 - far / 60.0, 0.0, 1.0);
    c *= 0.90 + 0.14 * CastleGrain(float2(floor(uv.x / 0.34), 2.0));
    c *= lerp(1.0, lerp(0.62, 1.0, CastleStep(0.5, 0.44, joint)) * lerp(0.72, 1.08, CastleStep(0.0, 0.35, lap)), fade);
    shine = 0.22;
  } else if (s == 13) {
    c *= 0.55 + 0.6 * CastleStep(0.1, 0.5, abs(frac(uv.x * 9.0 + uv.y * 14.0) - 0.5));
  } else if (s == 14) {
    c = lerp(c, float3(0.16, 0.30, 0.24), CastleStep(0.45, 0.7, CastleCloudy(uv * 4.0)) * 0.7);
    shine = 0.6;
  } else if (s == 15) {
    float gold = CastleStep(0.42, 0.62, CastleCloudy(uv * float2(1.1, 2.3) + 11.0));
    float3 leaf = float3(0.62, 0.43, 0.13) * (0.88 + 0.14 * CastleMod(floor(uv.x / 0.12) + floor(uv.y / 0.12), 2.0));
    float2 h = float2(uv.x, uv.y - 0.55 - 0.3 * sin(uv.x * 1.7 + 0.8));
    c = lerp(float3(0.07, 0.17, 0.11), leaf, CastleStep(-0.03, 0.03, h.y + 0.25 * (CastleNoise(uv * 5.0) - 0.5)));
    c = lerp(leaf * 1.06, c, CastleStep(0.55, 0.45, gold));
    float trunk = CastleStep(0.05, 0.03, abs(frac(uv.x / 2.3) * 2.3 - 1.1 - 0.22 * sin(uv.y * 3.1)));
    c = lerp(c, float3(0.06, 0.04, 0.03), trunk * step(0.2, uv.y));
    float puff = CastleStep(0.36, 0.30, length(float2(frac(uv.x / 2.3) * 2.3 - 1.1 + 0.32 * sign(sin(uv.y * 6.0)), (frac(uv.y / 0.62) - 0.5) * 1.3)));
    c = lerp(c, float3(0.80, 0.55, 0.54), puff * step(0.75, uv.y) * step(0.45, CastleNoise(uv * 26.0)));
    shine = 0.25;
  } else if (s == 16) {
    float3 side3 = abs(n) + 0.18 * float3(CastleNoise(p.yz * 5.0), CastleNoise(p.xz * 5.0), CastleNoise(p.xy * 5.0));
    uv = side3.y > max(side3.x, side3.z) ? p.xz : side3.x > side3.z ? p.zy : p.xy;
    float2 e = uv + 0.10 * float2(CastleNoise(uv * 3.1), CastleNoise(uv * 3.1 + 40.0)), q = uv * 3.0, q2 = uv * 11.0;
    float band = abs(frac(dot(e, float2(0.42, 0.91)) / 0.47 + 0.35 * CastleNoise(e * 1.3)) - 0.5) * 0.47, seam = CastleStep(0.002, 0.018, band + 0.05 * CastleStep(0.40, 0.55,
        CastleNoise(e * 1.9 + 5.0))), coarse = CastleNoise(uv * 34.0), sharp = CastleNoise(uv * 95.0);
    c *= 0.62 + 0.62 * CastleCloudy(uv * 1.6);
    c *= lerp(1.0, 0.70 + 0.34 * coarse + 0.26 * sharp, close);
    c = lerp(c, float3(0.055, 0.052, 0.047), CastleStep(0.52, 0.74, CastleCloudy(float2(uv.x * 2.1, uv.y * 0.7) + 14.0)) * 0.5);
    c *= lerp(1.0, lerp(0.45, 1.0, seam), close);
    float crust = CastleStep(0.56, 0.72, CastleNoise(uv * 6.3 + 2.0 * CastleNoise(uv * 2.0)) * 0.75 + 0.25 * coarse);
    c = lerp(c, lerp(float3(0.36, 0.37, 0.31), float3(0.29, 0.24, 0.13), CastleStep(0.55, 0.7, CastleNoise(uv * 2.7 + 71.0))) * (0.75 + 0.4 * sharp), crust * 0.32);
    c = lerp(c, float3(0.075, 0.105, 0.030) * (0.55 + 0.9 * sharp), CastleStep(0.42, 0.62, CastleCloudy(uv * 1.4 + 21.0) + 0.12 * (coarse - 0.5)) * CastleStep(0.35, 0.85, n.y) * 0.85);
    n = CastleBumped(n, p, uv, (float2(CastleNoise(q) - CastleNoise(q + float2(0.3, 0.0)), CastleNoise(q) - CastleNoise(q + float2(0.0,
        0.3))) * 1.5 + float2(CastleNoise(q2) - CastleNoise(q2 + float2(0.4, 0.0)), CastleNoise(q2) - CastleNoise(q2 + float2(0.0, 0.4))) * 0.8) * close);
  } else if (s == 18) {
    c *= 0.72 + 0.5 * CastleCloudy(uv * 3.0);
  }
}

#endif
