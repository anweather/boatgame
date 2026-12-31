// The castle page's shaders: one air and one sun for everything (the fresh city page's, with an hour of its own), the ground from its heights and what covers it, the built things in their stuffs, the plants cut from a sheet, the waters and the sky. A stand-in for the game's own, which draws the same shapes.
const Head = `#version 300 es
precision highp float;
precision highp int;
precision highp sampler2D;
precision highp sampler2DShadow;
`;
const Noise = `
float grain(vec2 p) {
  uvec2 q = uvec2(ivec2(floor(p)) + 40000);
  uint h = q.x * 374761393u + q.y * 668265263u;
  h = (h ^ (h >> 13u)) * 1274126177u;
  return float((h ^ (h >> 16u)) & 65535u) / 65535.0;
}
float noise(vec2 p) {
  vec2 i = floor(p), f = p - i;
  f = f * f * (3.0 - 2.0 * f);
  return mix(mix(grain(i), grain(i + vec2(1.0, 0.0)), f.x), mix(grain(i + vec2(0.0, 1.0)), grain(i + vec2(1.0, 1.0)), f.x), f.y);
}
float cloudy(vec2 p) { return noise(p) * 0.52 + noise(p * 2.13 + 7.0) * 0.28 + noise(p * 4.41 + 19.0) * 0.14 + noise(p * 9.1 + 3.0) * 0.06; }
`;
const Air = `
uniform vec3 eye, sun, sunColour, skyTop, skyLow, glow, fromSky, fromGround;
uniform float haze, night, exposed, time;
uniform sampler2DShadow shadeNear, shadeFar;
uniform mat4 nearView, farView;
uniform vec4 lamps[12];
${Noise}
vec3 skyAt(vec3 d) {
  float up = clamp(d.y, 0.0, 1.0), low = pow(1.0 - up, 4.0), toward = max(dot(d, sun), 0.0);
  vec3 c = mix(skyTop, skyLow, low);
  float side = pow(max(0.5 + 0.5 * dot(normalize(d.xz + 1e-4), normalize(sun.xz + 1e-4)), 0.0), 2.5);
  return c + glow * (side * low * 0.75 + pow(toward, 6.0) * 0.22);
}
vec3 hazed(vec3 c, vec3 at) {
  vec3 way = at - eye;
  float far = length(way), low = exp(-max(min(at.y, eye.y), 0.0) / 160.0), much = 1.0 - exp(-far * haze * (0.35 + 0.65 * low));
  return mix(c, skyAt(vec3(way.x, 0.045 * far, way.z) / max(far, 0.001)), much);
}
vec3 toned(vec3 c) {
  c = max(c, vec3(0.0)) * exposed;
  c = c * (2.51 * c + 0.03) / (c * (2.43 * c + 0.59) + 0.14);
  return pow(clamp(c, 0.0, 1.0), vec3(1.0 / 2.2));
}
float shadeAt(sampler2DShadow map, mat4 view, vec3 p, float bias, float texel, out float inside) {
  vec3 q = (view * vec4(p, 1.0)).xyz * 0.5 + 0.5;
  vec2 edge = min(q.xy, 1.0 - q.xy);
  inside = smoothstep(0.0, 0.06, min(edge.x, edge.y)) * step(q.z, 1.0);
  float lit = 0.0;
  for (int k = 0; k < 4; k++) lit += textureLod(map, vec3(q.xy + (vec2(float(k & 1), float(k >> 1)) - 0.5) * 1.5 * texel, q.z - bias), 0.0) * 0.25;
  return lit;
}
float sunlit(vec3 p, vec3 n) {
  float inNear, inFar;
  float a = shadeAt(shadeNear, nearView, p + n * 0.05, 0.0006, 1.0 / 2048.0, inNear), b = shadeAt(shadeFar, farView, p + n * 0.6, 0.0012, 1.0 / 2048.0, inFar);
  return mix(mix(1.0, b, inFar), a, inNear);
}
vec3 lampsAt(vec3 p, vec3 n) {
  vec3 sum = vec3(0.0);
  if (night > 0.01)
    for (int k = 0; k < 12; k++) {
      vec3 d = lamps[k].xyz - p;
      float far = dot(d, d) + 0.15, reach = abs(lamps[k].w);
      sum += vec3(1.0, 0.56, 0.24) * (0.25 + 0.75 * max(dot(n, d) / sqrt(far), 0.0)) * max(0.0, 1.0 - far / (reach * reach)) * 6.5 / (1.6 + far * 0.62);
    }
  return sum * night;
}
vec3 lightOn(vec3 p, vec3 n, float open) {
  float d = max(dot(n, sun), 0.0), lit = d > 0.0 ? sunlit(p, n) : 0.0;
  d *= lit;
  vec3 bounce = sunColour * max(sun.y, 0.0) * 0.07;
  return sunColour * (d + vec3(0.062, 0.066, 0.046) * max(sun.y, 0.0) * (1.0 - lit) * open) + mix(fromGround + bounce, fromSky, n.y * 0.5 + 0.5) * open + lampsAt(p, n);
}
`;
const Heights = `
uniform sampler2D ground;
uniform float half1, sea;
float highAt(vec2 p) {
  vec2 g = clamp(p + half1, vec2(0.0), vec2(2.0 * half1 - 0.001));
  ivec2 c = ivec2(floor(g)), m = ivec2(int(2.0 * half1));
  vec2 f = g - vec2(c);
  float a = texelFetch(ground, c, 0).r, b = texelFetch(ground, min(c + ivec2(1, 0), m), 0).r, d = texelFetch(ground, min(c + ivec2(0, 1), m), 0).r, e = texelFetch(ground, min(c + ivec2(1, 1), m), 0).r;
  return mix(mix(a, b, f.x), mix(d, e, f.x), f.y);
}
`;
const Bump = `
vec3 bumped(vec3 n, vec3 p, vec2 uv, vec2 slope) {
  vec3 dx = dFdx(p), dy = dFdy(p);
  vec2 ux = dFdx(uv), uy = dFdy(uv);
  float det = ux.x * uy.y - ux.y * uy.x;
  if (abs(det) < 1e-12) return n;
  vec3 t = (dx * uy.y - dy * ux.y) / det, b = (dy * ux.x - dx * uy.x) / det;
  t -= n * dot(n, t);
  b -= n * dot(n, b);
  return normalize(n - normalize(t + 1e-6) * slope.x - normalize(b + 1e-6) * slope.y);
}
`;

const Petals = `
float petals(vec2 p, float much) {
  vec2 g = p * 25.0, i = floor(g), f = g - i - 0.5;
  float turned = grain(i + 5.0) * 6.283, c = cos(turned), s = sin(turned);
  f += (vec2(grain(i + 31.0), grain(i + 57.0)) - 0.5) * 0.5;
  f = vec2(f.x * c - f.y * s, f.x * s + f.y * c);
  return step(grain(i), much) * smoothstep(0.30, 0.22, length(f * vec2(1.5, 1.0)));
}
`;

const Pebbles = `
vec4 pebbled(vec2 g, float loose1) {
  vec2 i = floor(g), f = g - i, near = vec2(0.0);
  float one = 9.0, two = 9.0, which = 0.0;
  for (int y = -1; y <= 1; y++)
    for (int x = -1; x <= 1; x++) {
      vec2 o = vec2(float(x), float(y)), q = o + 0.5 + loose1 * (vec2(grain(i + o), grain(i + o + 71.0)) - 0.5) - f;
      float d = length(q);
      if (d < one) { two = one; one = d; near = q; which = grain(i + o + 13.0); }
      else if (d < two) two = d;
    }
  return vec4(near, two - one, which);
}
`;

export const Ground = {
  vert: `${Head}${Heights}
layout(location = 0) in vec3 place;
uniform mat4 view;
uniform vec4 tile;
out vec3 at;
void main() {
  vec2 p = tile.xy + place.xy * tile.z;
  at = vec3(p.x, highAt(p) - place.z * tile.w, p.y);
  gl_Position = view * vec4(at, 1.0);
}`,
  frag: `${Head}${Air}${Heights}${Petals}${Pebbles}
uniform sampler2D cover, cover2, normals;
uniform float people;
in vec3 at;
out vec4 colour;
void main() {
  vec2 p = at.xz, uv = (p + half1 + 0.5) / (2.0 * half1 + 1.0);
  vec3 n = normalize(texture(normals, uv).xyz * 2.0 - 1.0);
  vec4 k = texture(cover, uv);
  k.r *= people;
  k.a *= people;
  float far = length(at - eye), close = clamp(1.0 - far / 45.0, 0.0, 1.0), big = cloudy(p / 41.0), mid = cloudy(p / 6.0), fine = mix(0.5, cloudy(p * 1.9), clamp(1.0 - far / 260.0, 0.0, 1.0)), tiny = mix(0.5, noise(p * 17.0) * 0.6 + noise(p * 43.0) * 0.4, close);
  float steep = 1.0 - n.y;
  float clump = cloudy(p / 1.7 + 3.0), blade = mix(0.5, noise(vec2(p.x * 9.0 + p.y * 3.0, p.y * 27.0 - p.x * 5.0)), close);
  vec3 grass = mix(vec3(0.045, 0.070, 0.020), vec3(0.120, 0.135, 0.046), clamp(big * 0.8 + (mid - 0.5) * 0.9, 0.0, 1.0)) * (0.66 + 0.36 * fine + 0.40 * (blade - 0.4));
  grass = mix(grass, vec3(0.175, 0.150, 0.075) * (0.7 + 0.5 * blade), smoothstep(0.52, 0.74, cloudy(p / 3.1 + 40.0)) * 0.55);
  grass *= mix(0.62, 1.12, smoothstep(0.30, 0.60, clump));
  vec3 litter = mix(vec3(0.060, 0.042, 0.026), vec3(0.135, 0.098, 0.060), fine) * (0.6 + 0.8 * tiny);
  litter = mix(litter, vec3(0.036, 0.060, 0.018) * (0.7 + 0.8 * blade), smoothstep(0.42, 0.62, mid * 0.6 + clump * 0.4) * 0.8);
  vec3 c = mix(grass, litter, clamp(k.g * 1.25 - 0.1 + (mid - 0.5) * 0.35, 0.0, 1.0));
  vec2 onRock = p + at.y * vec2(0.23, 0.41);
  float nearRock = clamp(1.3 - far / 240.0, 0.0, 1.0), stain = cloudy(vec2(onRock.x * 0.31 + onRock.y * 0.1, onRock.y * 0.13 - onRock.x * 0.05) + 3.0), speck = mix(0.5, noise(onRock * 58.0), close);
  vec3 rock = mix(vec3(0.120, 0.112, 0.102), vec3(0.262, 0.240, 0.208), cloudy(onRock / 7.0)) * (0.78 + 0.44 * cloudy(onRock * 0.9 + 9.0));
  rock = mix(rock, vec3(0.235, 0.165, 0.105), smoothstep(0.55, 0.80, cloudy(onRock / 4.3 + 60.0)) * 0.45);
  rock = mix(rock, vec3(0.058, 0.057, 0.052), smoothstep(0.48, 0.70, stain) * 0.62);
  rock *= mix(1.0, 0.74 + 0.52 * speck, close);
  vec2 bent = onRock + 0.9 * vec2(noise(onRock * 0.16), noise(onRock * 0.16 + 50.0)) + 0.12 * vec2(noise(onRock * 1.7), noise(onRock * 1.7 + 50.0));
  float one = abs(fract(dot(bent, vec2(0.93, 0.36)) / 5.3) - 0.5) * 5.3, two = abs(fract(dot(bent, vec2(-0.31, 0.95)) / 2.9 + 0.3) - 0.5) * 2.9;
  one += 1.4 * smoothstep(0.50, 0.60, noise(bent * 0.17 + 5.0));
  two += 1.4 * smoothstep(0.44, 0.54, noise(bent * 0.21 + 77.0));
  float thick1 = 0.035 + far * 0.0011, crack = smoothstep(thick1 * 0.3, thick1 + 0.05, min(one, two));
  rock *= mix(1.0, mix(0.42 + 0.4 * smoothstep(0.35, 0.65, noise(onRock * 0.6 + 21.0)), 1.0, crack), nearRock);
  vec3 moss1 = mix(vec3(0.060, 0.074, 0.026), vec3(0.150, 0.142, 0.062), fine);
  rock = mix(rock, moss1 * (0.6 + 0.8 * tiny), smoothstep(0.50, 0.66, cloudy(p / 2.3 + 9.0) + 0.16 * (1.0 - crack)) * smoothstep(0.72, 0.93, n.y) * 0.8);
  float bare = smoothstep(0.24, 0.36, steep + (mid - 0.5) * 0.24 + (clump - 0.5) * 0.10 + 0.05 * smoothstep(70.0, 100.0, at.y));
  c = mix(c, rock, bare);
  vec3 sand = mix(vec3(0.58, 0.53, 0.43), vec3(0.74, 0.70, 0.60), fine) * (0.88 + 0.22 * tiny);
  c = mix(c, sand, k.b);
  float wet = smoothstep(sea + 0.55, sea + 0.05, at.y + (noise(p * 0.35) - 0.5) * 0.25);
  c *= mix(1.0, 0.56, wet);
  if (at.y < sea - 0.05) {
    vec2 q1 = p * 0.75 + time * vec2(0.10, 0.06);
    float web = 1.0 - abs(noise(q1 + 0.7 * noise(q1 * 1.9 - time * 0.13)) - noise(q1 * 1.31 + 9.0 - time * vec2(0.08, -0.05))) * 3.2;
    c *= 1.0 + 1.1 * pow(clamp(web, 0.0, 1.0), 5.0) * smoothstep(sea - 0.05, sea - 0.6, at.y) * smoothstep(sea - 6.0, sea - 1.5, at.y) * clamp(1.0 - far / 120.0, 0.0, 1.0);
  }
  float bared = smoothstep(0.55, -0.15, at.y) * k.b, bar = sin(p.y * 7.5 + p.x * 1.6 + 5.0 * noise(p * 0.35)) * 0.5 + 0.5, pool = smoothstep(0.60, 0.68, cloudy(p / 13.0 + 3.0)) * smoothstep(0.0, -0.3, at.y);
  c *= mix(1.0, mix(0.50, 0.66, mix(0.5, bar, close)), bared);
  vec3 way = mix(vec3(0.27, 0.215, 0.150), vec3(0.37, 0.305, 0.215), fine) * (0.80 + 0.28 * tiny);
  vec2 bit = p * 34.0, ib = floor(bit), fb = bit - ib - 0.5 - (vec2(grain(ib + 3.0), grain(ib + 8.0)) - 0.5) * 0.5;
  float stone1 = smoothstep(0.34, 0.22, length(fb)) * clamp(1.0 - far / 9.0, 0.0, 1.0);
  way *= mix(1.0, 0.72 + 0.75 * grain(ib), stone1 * 0.8);
  way *= mix(0.84, 1.0, smoothstep(0.55, 0.95, k.r));
  float edge = k.r + (mid - 0.5) * 0.25 + (tiny - 0.5) * 0.35 * close;
  c = mix(c, way, smoothstep(0.35, 0.62, edge));
  vec3 moss = mix(vec3(0.062, 0.094, 0.026), vec3(0.128, 0.155, 0.052), fine) * (0.8 + 0.4 * tiny);
  c = mix(c, moss, smoothstep(0.3, 0.7, k.a + (mid - 0.5) * 0.2) * (1.0 - smoothstep(0.35, 0.62, edge)));
  float brook = texture(cover2, uv).g * people;
  if (brook > 0.02) {
    vec4 g2 = pebbled(p * 4.3, 0.8), g3 = pebbled(p * 1.7 + 30.0, 0.8);
    float big2 = step(0.62, g3.w), edge2 = mix(g2.z, g3.z, big2), which = mix(g2.w, fract(g3.w * 9.0), big2);
    vec3 stone2 = mix(vec3(0.085, 0.080, 0.070), vec3(0.235, 0.215, 0.180), which) * mix(0.25, 1.0, smoothstep(0.0, 0.22, edge2)) * (0.8 + 0.4 * tiny);
    c = mix(c, mix(stone2, vec3(0.13, 0.115, 0.085), 0.25 * fine), smoothstep(0.25, 0.6, brook + (tiny - 0.5) * 0.3) * (1.0 - smoothstep(0.35, 0.62, edge)));
  }
  float fallen = texture(cover2, uv).r * people * smoothstep(0.30, 0.72, cloudy(p * 0.55 + 4.0)) * mix(0.75, 0.42, smoothstep(0.3, 0.8, k.r)), bits = mix(fallen * 0.5, max(petals(p, fallen * 0.75), petals(p.yx * 1.13 + 9.0, fallen * 0.6)), clamp(1.4 - far / 16.0, 0.0, 1.0));
  c = mix(c, vec3(0.78, 0.52, 0.55) * (0.8 + 0.3 * tiny), clamp(bits, 0.0, 1.0) * 0.9);
  float tilt = 0.5 * close;
  vec2 q = p * 5.0;
  n = normalize(n + vec3(noise(q) - noise(q + vec2(0.4, 0.0)), 0.0, noise(q) - noise(q + vec2(0.0, 0.4))) * tilt + vec3(noise(onRock * 1.3) - 0.5, 0.0, noise(onRock * 1.3 + 53.0) - 0.5) * bare * nearRock * 0.6);
  float under = clamp(1.0 - k.g * 0.20, 0.4, 1.0);
  vec3 lit = c * lightOn(at, n, under), way1 = normalize(at - eye);
  float glint = (pool * 0.9 + 0.10) * bared * (0.10 + 0.9 * pow(1.0 - max(-way1.y, 0.0), 4.0));
  lit = mix(lit, skyAt(vec3(way1.x, abs(way1.y), way1.z)), clamp(glint, 0.0, 0.85));
  colour = vec4(toned(hazed(lit, at)), 1.0);
}`,
};

const BuiltVert = `${Head}
layout(location = 0) in vec4 place;
layout(location = 1) in vec4 facing;
layout(location = 2) in vec2 laid;
layout(location = 3) in vec4 paint;
uniform mat4 view;
uniform vec4 middle;
out vec3 at;
out vec3 up;
out vec2 uv;
out vec3 own;
out float open;
flat out int stuff;
void main() {
  at = middle.xyz + place.xyz / middle.w;
  up = facing.xyz;
  open = facing.w;
  uv = laid / 100.0;
  own = pow(paint.rgb, vec3(2.2));
  stuff = int(place.w + 0.5);
  gl_Position = view * vec4(at, 1.0);
}`;

const Stuffs = `
float line1(float v, float wide, float soft) { return smoothstep(wide + soft, wide, abs(v)); }
vec4 rubble(vec2 g, float loose1) {
  vec2 i = floor(g), f = g - i, near = vec2(0.0);
  float one = 9.0, two = 9.0, which = 0.0;
  for (int y = -1; y <= 1; y++)
    for (int x = -1; x <= 1; x++) {
      vec2 o = vec2(float(x), float(y)), q = o + 0.5 + loose1 * (vec2(grain(i + o), grain(i + o + 71.0)) - 0.5) - f;
      float big = 0.86 + 0.34 * grain(i + o + 29.0), d = max(max(abs(q.x), abs(q.y)), dot(abs(q), vec2(0.72))) * big;
      if (d < one) { two = one; one = d; near = q; which = grain(i + o + 13.0); }
      else if (d < two) two = d;
    }
  return vec4(near, two - one, which);
}
vec4 courses(vec2 p) {
  p.y += 0.10 * noise(vec2(p.x * 0.55, p.y * 0.4)) + 0.035 * noise(p * 2.1);
  float row = floor(p.y / 0.62), in1 = fract(p.y / 0.62) * 0.62, wide = 0.95 + 0.25 * grain(vec2(row, 5.0)), x = p.x / wide + grain(vec2(row, 9.0)) * 7.0 + 0.10 * (in1 - 0.31) * (grain(vec2(row, 21.0)) * 2.0 - 1.0), n = floor(x + 0.5), best = n;
  float mark = 9.0;
  for (int k = -1; k <= 1; k++) { float m = n + float(k), at1 = m + 0.62 * (grain(vec2(m, row)) - 0.5); if (abs(x - at1) < mark) { mark = abs(x - at1); best = m; } }
  float at2 = best + 0.62 * (grain(vec2(best, row)) - 0.5), cell = x > at2 ? best : best - 1.0, side1 = mark * wide, high = 0.62;
  float split = step(0.74, grain(vec2(cell, row + 40.0))), cut1 = 0.26 + 0.12 * grain(vec2(cell, row + 80.0)), part = 0.0;
  if (split > 0.5) { part = step(cut1, in1); high = part > 0.5 ? 0.62 - cut1 : cut1; in1 = part > 0.5 ? in1 - cut1 : in1; }
  float low1 = min(in1, high - in1), edge = min(side1, low1);
  edge -= 0.035 * smoothstep(0.10, 0.0, side1) * smoothstep(0.10, 0.0, low1) * 2.0;
  vec2 tilt = vec2(side1 < low1 ? sign(at2 - x) : 0.0, side1 < low1 ? 0.0 : sign(in1 - high * 0.5));
  return vec4(tilt * smoothstep(0.085, 0.01, edge), edge, grain(vec2(cell * 3.0 + part, row * 5.0)));
}
vec3 aged(vec3 c, vec2 uv, float which) {
  vec3 warm = c * vec3(1.05, 0.95, 0.82), cold = c * vec3(0.86, 0.90, 0.92);
  c = mix(cold, warm, which) * (0.70 + 0.42 * fract(which * 7.31));
  float bloom1 = smoothstep(0.62, 0.80, cloudy(uv * 3.1 + which * 9.0));
  c = mix(c, vec3(0.40, 0.41, 0.36), bloom1 * 0.38);
  return c * (0.80 + 0.36 * cloudy(uv * 2.2 + 5.0));
}
vec3 blossom(vec2 p, vec3 ground, vec3 ink) {
  float a = atan(p.x, p.y), r = length(p), petal = 0.34 + 0.13 * abs(cos(a * 2.5)) - 0.05 * smoothstep(0.93, 1.0, abs(cos(a * 2.5)));
  float in1 = smoothstep(petal + 0.015, petal - 0.015, r) * smoothstep(0.055, 0.075, r) * smoothstep(0.0, 0.03, abs(sin(a * 2.5)) * r - 0.004), ring = smoothstep(0.015, 0.0, abs(r - 0.47) - 0.018);
  return mix(ground, ink, max(in1, ring));
}
void stuffed(int s, vec2 uv, float far, inout vec3 c, inout vec3 n, inout float shine, inout vec3 gives, inout float open, vec3 p) {
  float close = clamp(1.0 - far / 40.0, 0.0, 1.0), nearer = clamp(1.0 - far / 14.0, 0.0, 1.0);
  if (s == 0) {
    c *= 0.88 + 0.14 * cloudy(uv * vec2(0.7, 0.35)) + 0.07 * close * (noise(uv * 21.0) - 0.5);
    float run1 = smoothstep(0.50, 0.78, cloudy(vec2(uv.x * 2.7, uv.y * 0.20) + 5.0)), thin = smoothstep(0.62, 0.9, noise(vec2(uv.x * 9.0, uv.y * 0.35) + 31.0));
    c *= mix(vec3(1.0), vec3(0.72, 0.69, 0.62), clamp(run1 * 0.55 + thin * 0.35, 0.0, 0.8));
    c = mix(c, vec3(0.30, 0.285, 0.25), smoothstep(0.70, 0.86, cloudy(uv * 1.9 + 60.0)) * 0.35);
  } else if (s == 1 || s == 23) {
    float fade = clamp(1.0 - far / 210.0, 0.0, 1.0);
    vec4 g = s == 1 ? courses(uv) : vec4(0.0, 0.0, 0.3, grain(floor(p.xz * 0.6) + floor(p.y * 1.6)));
    float joint = smoothstep(0.004, 0.030, g.z), worn = smoothstep(0.0, 0.16, g.z);
    c = aged(c, uv, mix(0.5, g.w, fade)) * mix(1.0, mix(0.20, 1.0, joint) * mix(0.80, 1.05, worn), fade);
    c *= mix(1.0, 0.82 + 0.36 * noise(uv * 23.0), close);
    float low2 = smoothstep(5.0, 0.0, p.y - 40.0) * smoothstep(0.35, 0.65, cloudy(uv * vec2(0.8, 0.5) + 3.0));
    c = mix(c, vec3(0.075, 0.092, 0.036) * (0.7 + 0.6 * noise(uv * 13.0)), clamp(low2 * 0.55 + (1.0 - joint) * smoothstep(0.5, 0.75, cloudy(uv * 0.4 + 8.0)) * 0.7, 0.0, 0.8));
    c *= mix(vec3(1.0), vec3(0.74, 0.70, 0.66), smoothstep(0.52, 0.8, cloudy(vec2(uv.x * 2.4, uv.y * 0.22) + 40.0)) * 0.6);
    n = bumped(n, p, uv, (-g.xy * 0.55 + (vec2(noise(uv * 7.0), noise(uv * 7.0 + 31.0)) - 0.5) * 0.7 * close) * fade);
  } else if (s == 21) {
    float fade = clamp(1.0 - far / 120.0, 0.0, 1.0);
    vec2 q = uv + 0.05 * vec2(noise(uv * 4.0), noise(uv * 4.0 + 17.0));
    vec4 g = rubble(q / vec2(0.40, 0.25), 0.72);
    float joint = smoothstep(0.02, 0.20, g.z), dome = clamp(1.0 - dot(g.xy, g.xy) * 1.5, 0.0, 1.0);
    c = aged(c, uv, mix(0.5, g.w, fade)) * mix(1.0, mix(0.13, 1.0, joint) * (0.70 + 0.38 * dome), fade) * mix(1.0, 0.8 + 0.4 * noise(uv * 26.0), close);
    float grown = smoothstep(0.50, 0.70, cloudy(uv * 1.3 + 13.0));
    c = mix(c, vec3(0.085, 0.105, 0.034) * (0.6 + 0.8 * noise(uv * vec2(31.0, 11.0))), clamp(grown * 0.62 + (1.0 - joint) * 0.42, 0.0, 0.85) * fade);
    n = bumped(n, p, uv, (g.xy * vec2(-1.7, -1.5) * joint + (vec2(noise(uv * 9.0), noise(uv * 9.0 + 31.0)) - 0.5) * 0.6 * close) * fade);
  } else if (s == 22) {
    float tuft = noise(uv * vec2(26.0, 26.0)) * 0.6 + noise(uv * 61.0) * 0.4, green1 = smoothstep(-0.02, 0.03, c.g - c.r * 0.92);
    c *= (0.74 + 0.5 * cloudy(uv * 1.1)) * mix(1.0, 0.5 + tuft, close);
    c = mix(c, vec3(0.115, 0.083, 0.050) * (0.7 + 0.6 * tuft), smoothstep(0.50, 0.68, cloudy(uv * 0.9 + 27.0)) * 0.6);
    c = mix(c, c * vec3(1.18, 1.05, 0.7), smoothstep(0.5, 0.8, cloudy(uv * 0.33 + 7.0)) * 0.6 * green1);
    vec2 q = uv * 11.0;
    n = bumped(n, p, uv, vec2(noise(q) - noise(q + vec2(0.4, 0.0)), noise(q) - noise(q + vec2(0.0, 0.4))) * close * 1.1);
  } else if (s == 2) {
    float a = uv.x / 0.31, fold = fract(a) - 0.5, course = fract(uv.y / 0.30), fade = clamp(1.0 - far / 120.0, 0.0, 1.0), round1 = smoothstep(0.26, 0.20, abs(fold));
    c *= 0.86 + 0.24 * grain(vec2(floor(a), floor(uv.y / 0.30))) * fade + 0.16 * cloudy(uv * 0.5);
    c *= mix(1.0, mix(0.52, 1.10, round1) * mix(0.72, 1.0, smoothstep(0.0, 0.14, course)), fade);
    n = bumped(n, p, uv, vec2(round1 * -fold * 4.2, (course - 0.5) * 0.24) * fade * -1.0);
    shine = 0.30;
  } else if (s == 3 || s == 9) {
    float wide = s == 9 ? 0.24 : 0.5, b = uv.y / wide, row = floor(b), edge = min(fract(b), 1.0 - fract(b)) * wide;
    float grainy = noise(vec2(uv.x * 2.2 + row * 7.0, uv.y * 42.0)) * 0.6 + noise(vec2(uv.x * 6.0, uv.y * 90.0)) * 0.4;
    c *= 0.82 + 0.26 * grain(vec2(row, 3.0)) + 0.34 * close * (grainy - 0.5);
    if (s == 9) c *= mix(1.0, 0.45 + 0.55 * smoothstep(0.0, 0.012, edge), close);
  } else if (s == 4) {
    c *= 0.92 + 0.12 * cloudy(uv * 1.3);
    shine = 0.22;
  } else if (s == 5) {
    shine = 1.6;
    c *= 0.8 + 0.3 * noise(uv * 9.0);
  } else if (s == 6) {
    vec2 g = vec2(uv.x / 1.82, uv.y / 0.91), i = floor(g), f = g - i;
    f = min(f, 1.0 - f) * vec2(1.82, 0.91);
    float rush = noise(vec2(uv.x * 160.0, uv.y * 3.0));
    c *= 0.86 + 0.16 * mod(i.x + i.y, 2.0) + 0.16 * nearer * (rush - 0.5);
    c = mix(vec3(0.045, 0.055, 0.035), c, smoothstep(0.022, 0.03, f.y));
  } else if (s == 7) {
    vec2 g = vec2(uv.x / 0.23, uv.y / 0.31), f = min(fract(g), 1.0 - fract(g)) * vec2(0.23, 0.31);
    float bar = max(smoothstep(0.014, 0.010, f.x), smoothstep(0.014, 0.010, f.y));
    gives = vec3(1.0, 0.56, 0.24) * night * 1.9 * (1.0 - bar);
    c = mix(c, vec3(0.16, 0.10, 0.06), bar);
  } else if (s == 8) {
    float row = floor(uv.y * 5.0);
    vec2 f = vec2(uv.x - 0.5, fract(uv.y * 5.0) - 0.5);
    vec3 ink = vec3(0.86, 0.83, 0.74);
    if (row > 0.5) c = blossom(f * vec2(1.05, 1.3), c, ink);
    c = mix(ink, c, smoothstep(0.0, 0.01, min(abs(uv.y - 0.12), abs(uv.y - 0.17)) - 0.012));
    c *= 0.9 + 0.16 * noise(vec2(uv.x * 5.0, uv.y * 3.0));
  } else if (s == 10) {
    c *= 0.8 + 0.4 * cloudy(uv * 2.0);
  } else if (s == 11) {
    c *= 0.62 + 0.42 * noise(vec2(uv.x * 17.0, uv.y * 1.5)) + 0.35 * close * (noise(vec2(uv.x * 70.0, uv.y * 4.0)) - 0.5);
  } else if (s == 12) {
    float f = (fract(uv.x / 0.31) - 0.5) * 0.31, y = uv.y - floor(uv.y / 0.5) * 0.5;
    float fade = clamp(1.0 - far / 70.0, 0.0, 1.0), disc = smoothstep(0.075, 0.062, length(vec2(f, fract(uv.y / 0.13) * 0.13 - 0.065)));
    c *= mix(1.05, mix(0.5, 1.5, disc), fade);
    shine = 0.2;
  } else if (s == 20) {
    float joint = abs(fract(uv.x / 0.34) - 0.5), lap = fract(uv.y / 0.105), fade = clamp(1.0 - far / 60.0, 0.0, 1.0);
    c *= 0.90 + 0.14 * grain(vec2(floor(uv.x / 0.34), 2.0));
    c *= mix(1.0, mix(0.62, 1.0, smoothstep(0.5, 0.44, joint)) * mix(0.72, 1.08, smoothstep(0.0, 0.35, lap)), fade);
    shine = 0.22;
  } else if (s == 13) {
    c *= 0.55 + 0.6 * smoothstep(0.1, 0.5, abs(fract(uv.x * 9.0 + uv.y * 14.0) - 0.5));
  } else if (s == 14) {
    c = mix(c, vec3(0.16, 0.30, 0.24), smoothstep(0.45, 0.7, cloudy(uv * 4.0)) * 0.7);
    shine = 0.6;
  } else if (s == 15) {
    float gold = smoothstep(0.42, 0.62, cloudy(uv * vec2(1.1, 2.3) + 11.0));
    vec3 leaf = vec3(0.62, 0.43, 0.13) * (0.88 + 0.14 * mod(floor(uv.x / 0.12) + floor(uv.y / 0.12), 2.0));
    vec2 h = vec2(uv.x, uv.y - 0.55 - 0.3 * sin(uv.x * 1.7 + 0.8));
    c = mix(vec3(0.07, 0.17, 0.11), leaf, smoothstep(-0.03, 0.03, h.y + 0.25 * (noise(uv * 5.0) - 0.5)));
    c = mix(leaf * 1.06, c, smoothstep(0.55, 0.45, gold));
    float trunk = smoothstep(0.05, 0.03, abs(fract(uv.x / 2.3) * 2.3 - 1.1 - 0.22 * sin(uv.y * 3.1)));
    c = mix(c, vec3(0.06, 0.04, 0.03), trunk * step(0.2, uv.y));
    float puff = smoothstep(0.36, 0.30, length(vec2(fract(uv.x / 2.3) * 2.3 - 1.1 + 0.32 * sign(sin(uv.y * 6.0)), (fract(uv.y / 0.62) - 0.5) * 1.3)));
    c = mix(c, vec3(0.80, 0.55, 0.54), puff * step(0.75, uv.y) * step(0.45, noise(uv * 26.0)));
    shine = 0.25;
  } else if (s == 16) {
    vec3 side3 = abs(n) + 0.18 * vec3(noise(p.yz * 5.0), noise(p.xz * 5.0), noise(p.xy * 5.0));
    uv = side3.y > max(side3.x, side3.z) ? p.xz : side3.x > side3.z ? p.zy : p.xy;
    vec2 e = uv + 0.10 * vec2(noise(uv * 3.1), noise(uv * 3.1 + 40.0)), q = uv * 3.0, q2 = uv * 11.0;
    float band = abs(fract(dot(e, vec2(0.42, 0.91)) / 0.47 + 0.35 * noise(e * 1.3)) - 0.5) * 0.47, seam = smoothstep(0.002, 0.018, band + 0.05 * smoothstep(0.40, 0.55, noise(e * 1.9 + 5.0))), coarse = noise(uv * 34.0), sharp = noise(uv * 95.0);
    c *= 0.62 + 0.62 * cloudy(uv * 1.6);
    c *= mix(1.0, 0.70 + 0.34 * coarse + 0.26 * sharp, close);
    c = mix(c, vec3(0.055, 0.052, 0.047), smoothstep(0.52, 0.74, cloudy(vec2(uv.x * 2.1, uv.y * 0.7) + 14.0)) * 0.5);
    c *= mix(1.0, mix(0.45, 1.0, seam), close);
    float crust = smoothstep(0.56, 0.72, noise(uv * 6.3 + 2.0 * noise(uv * 2.0)) * 0.75 + 0.25 * coarse);
    c = mix(c, mix(vec3(0.36, 0.37, 0.31), vec3(0.29, 0.24, 0.13), smoothstep(0.55, 0.7, noise(uv * 2.7 + 71.0))) * (0.75 + 0.4 * sharp), crust * 0.32);
    c = mix(c, vec3(0.075, 0.105, 0.030) * (0.55 + 0.9 * sharp), smoothstep(0.42, 0.62, cloudy(uv * 1.4 + 21.0) + 0.12 * (coarse - 0.5)) * smoothstep(0.35, 0.85, n.y) * 0.85);
    n = bumped(n, p, uv, (vec2(noise(q) - noise(q + vec2(0.3, 0.0)), noise(q) - noise(q + vec2(0.0, 0.3))) * 1.5 + vec2(noise(q2) - noise(q2 + vec2(0.4, 0.0)), noise(q2) - noise(q2 + vec2(0.0, 0.4))) * 0.8) * close);
  } else if (s == 18) {
    c *= 0.72 + 0.5 * cloudy(uv * 3.0);
  }
}
`;

export const Built = {
  vert: BuiltVert,
  frag: `${Head}${Air}${Bump}${Stuffs}
in vec3 at;
in vec3 up;
in vec2 uv;
in vec3 own;
in float open;
flat in int stuff;
out vec4 colour;
void main() {
  vec3 n = normalize(up), c = own, gives = vec3(0.0), way = normalize(at - eye);
  float shine = 0.0, sky = open;
  stuffed(stuff, uv, length(at - eye), c, n, shine, gives, sky, at);
  vec3 lit = c * lightOn(at, n, sky);
  lit += c * vec3(0.19, 0.175, 0.15) * dot(sunColour, vec3(0.3333)) * max(sun.y, 0.0) * smoothstep(0.75, 0.45, open);
  if (shine > 0.0) {
    vec3 back = reflect(way, n);
    float edge = pow(1.0 - max(dot(-way, n), 0.0), 4.0);
    vec3 mirror = skyAt(vec3(back.x, abs(back.y), back.z)) * sky;
    lit += (shine > 1.0 ? c * mirror * 1.3 : mirror * (0.03 + 0.3 * edge)) * min(shine, 1.0);
    lit += sunColour * pow(max(dot(back, sun), 0.0), 40.0) * shine * 0.35 * sunlit(at, n) * (shine > 1.0 ? c : vec3(0.4));
  }
  colour = vec4(toned(hazed(lit + gives, at)), 1.0);
}`,
};

const PlantVert = (shaded) => `${Head}
layout(location = 0) in vec4 place;
layout(location = 1) in vec4 facing;
layout(location = 2) in vec4 cut;
layout(location = 3) in vec4 paint;
layout(location = 4) in vec4 stands;
layout(location = 5) in vec4 turned;
uniform mat4 view;
uniform float time, scale;
uniform vec3 wind;
out vec3 at;
out vec3 up;
out vec2 uv;
out vec4 own;
out float open;
void main() {
  vec3 p = place.xyz / scale * vec3(turned.z, turned.w, turned.z), n = facing.xyz;
  float c = turned.x, s = turned.y, loose = place.w / 255.0;
  p = vec3(p.x * c - p.z * s, p.y, p.x * s + p.z * c);
  n = vec3(n.x * c - n.z * s, n.y, n.x * s + n.z * c);
  at = stands.xyz + p;
  float gust = 0.6 + 0.4 * sin(dot(at.xz, wind.xz) * 0.06 - time * 0.7);
  float sway = sin(time * 1.7 + stands.x * 0.7 + stands.z * 0.4) * 0.012 * p.y;
  at.xz += wind.xz * gust * (sway + loose * 0.09 * sin(time * 3.9 + facing.w * 40.0 + at.x * 1.3 + at.z));
  at.y += loose * gust * 0.05 * sin(time * 3.1 + facing.w * 60.0 + at.z);
  up = n;
  uv = cut.xy;
  open = cut.z;
  own = vec4(paint.rgb * 2.0, cut.w);
  own.rgb *= 1.0 + 0.14 * sin(stands.x * 3.1 + stands.z * 5.7) ;
  float tone = stands.w;
  own.rgb *= mix(vec3(1.0), tone > 0.0 ? vec3(1.12, 1.03, 0.80) : vec3(0.92, 0.98, 1.08), abs(tone));
  gl_Position = view * vec4(at, 1.0);
}`;

export const Plant = {
  vert: PlantVert(false),
  frag: `${Head}${Air}
uniform sampler2D sheet;
in vec3 at;
in vec3 up;
in vec2 uv;
in vec4 own;
in float open;
out vec4 colour;
void main() {
  vec4 t = texture(sheet, uv);
  float wide = length(fwidth(uv) * 2048.0), sharp = clamp((t.a - 0.42) * (1.0 + 0.25 * log2(max(wide, 1.0))) + 0.42, 0.0, 1.0);
  vec3 face = cross(dFdx(at), dFdy(at));
  float side = abs(dot(normalize(face + 1e-9), normalize(at - eye))), cutAt = mix(0.80, 0.42, smoothstep(0.06, 0.34, side));
  bool leaf = own.a > 0.5, gone = leaf && t.a < cutAt;
  if (gone) discard;
  vec3 c = (leaf || own.a > 0.2 ? t.rgb * t.rgb : vec3(1.0)) * own.rgb;
  vec3 n = normalize(up), way = normalize(at - eye);
  float lit = sunlit(at, n), through = leaf ? pow(max(dot(way, sun), 0.0), 3.0) * 0.8 + 0.16 : 0.0, wrap = leaf ? max((dot(n, sun) + 0.35) / 1.35, 0.0) : max(dot(n, sun), 0.0);
  float sky = open * open, pale = leaf ? smoothstep(0.25, 0.75, dot(t.rgb, vec3(0.3333))) : 0.0;
  vec3 around = mix(fromGround, fromSky, n.y * 0.5 + 0.5), even = vec3(dot(around, vec3(0.3333)));
  around = leaf ? mix(around, even * vec3(1.08, 0.99, 0.93), 0.35 + 0.45 * pale) : around;
  vec3 all = sunColour * lit * (wrap * mix(0.45, 1.0, open) + through * open + pale * 0.22) + around * (0.40 + 0.8 * sky + pale * 1.05) + sunColour * max(sun.y, 0.0) * (0.09 + 0.26 * pale) + lampsAt(at, vec3(0.0, 1.0, 0.0));
  colour = vec4(toned(hazed(c * all, at)), leaf ? sharp : 1.0);
}`,
};

export const ShadePlant = {
  vert: PlantVert(true),
  frag: `${Head}
uniform sampler2D sheet;
in vec2 uv;
in vec4 own;
out vec4 colour;
void main() {
  float a = texture(sheet, uv).a;
  bool gone = own.a > 0.5 && a < 0.4;
  if (gone) discard;
  colour = vec4(1.0);
}`,
};
export const ShadeBuilt = { vert: BuiltVert, frag: `${Head}in float open;\nout vec4 colour;\nvoid main() { colour = vec4(open); }` };
export const ShadeGround = { vert: Ground.vert, frag: `${Head}in vec3 at;\nout vec4 colour;\nvoid main() { colour = vec4(at.y); }` };

const Ripple = `
vec2 ripple(vec2 q, float t) {
  vec2 a = q + vec2(t * 0.6, t * 0.35), b = q * 2.3 + vec2(-t * 0.5, t * 0.7), c = q * 5.1 + vec2(t * 0.9, -t * 0.6);
  return vec2(noise(a) - noise(a + vec2(0.3, 0.0)), noise(a) - noise(a + vec2(0.0, 0.3))) + 0.5 * vec2(noise(b) - noise(b + vec2(0.3, 0.0)), noise(b) - noise(b + vec2(0.0, 0.3))) + 0.3 * vec2(noise(c) - noise(c + vec2(0.3, 0.0)), noise(c) - noise(c + vec2(0.0, 0.3)));
}
`;

const LongWaves = `
  WAVE(vec2(0.7712, 0.6365), 0.2027, 0.22320, 1.4101, 0.00);
  WAVE(vec2(0.9713, 0.2377), 0.2992, 0.15120, 1.7132, 1.70);
  WAVE(vec2(0.5319, 0.8468), 0.4394, 0.10296, 2.0761, 3.40);
  WAVE(vec2(0.8916, 0.4529), 0.6478, 0.08730, 2.5208, 5.10);
`, AllWaves = `
  WAVE(vec2(0.7712, 0.6365), 0.2027, 0.22320, 1.4101, 0.00);
  WAVE(vec2(0.9713, 0.2377), 0.2992, 0.15120, 1.7132, 1.70);
  WAVE(vec2(0.5319, 0.8468), 0.4394, 0.10296, 2.0761, 3.40);
  WAVE(vec2(0.8916, 0.4529), 0.6478, 0.08730, 2.5208, 5.10);
  WAVE(vec2(0.3153, 0.9490), 0.9817, 0.05760, 3.1034, 6.80);
  WAVE(vec2(1.0000, -0.0100), 1.4612, 0.05418, 3.7861, 8.50);
  WAVE(vec2(0.6675, 0.7446), 2.1666, 0.04314, 4.6103, 10.20);
  WAVE(vec2(0.9664, -0.2571), 3.2555, 0.02870, 5.6513, 11.90);
  WAVE(vec2(0.0308, 0.9995), 4.9474, 0.01890, 6.9666, 13.60);
  WAVE(vec2(0.9249, 0.3802), 7.5701, 0.01236, 8.6176, 15.30);
  WAVE(vec2(0.4176, 0.9086), 11.4240, 0.00819, 10.5863, 17.00);
`;
const Swell = `
#define WAVE(D, K, A, W, P) { float fade1 = smoothstep(2.4, 0.8, dot1 * K), f1 = dot(D, q) * K - time * W + P; high1 += A * fade1 * sin(f1); lean1 += D * (A * K * fade1 * cos(f1)); lost1 += A * K * A * K * (1.0 - fade1 * fade1); }
vec4 swell(vec2 at2, float dot1) {
  vec2 q = at2 + 2.6 * (vec2(noise(at2 / 23.0), noise(at2 / 23.0 + 40.0)) - 0.5) + 0.35 * (vec2(noise(at2 / 3.1), noise(at2 / 3.1 + 40.0)) - 0.5), lean1 = vec2(0.0);
  float high1 = 0.0, lost1 = 0.0;
WAVES
  return vec4(high1, lean1, lost1);
}
`;

export const Sea = {
  vert: `${Head}
layout(location = 0) in vec2 place;
uniform mat4 view;
uniform vec3 eye;
uniform float time, sea;
${Noise}
${Swell.replace('WAVES', LongWaves)}
${Heights.replace('uniform float half1, sea;', 'uniform float half1;')}
out vec3 at;
void main() {
  at = vec3(eye.x + place.x, sea, eye.z + place.y);
  float far = length(place), deep = max(abs(at.x), abs(at.z)) < half1 - 1.0 ? max(sea - highAt(at.xz), 0.0) : 20.0;
  at.y += swell(at.xz, 0.0).x * smoothstep(0.0, 9.0, deep) * smoothstep(260.0, 60.0, far);
  gl_Position = view * vec4(at, 1.0);
}`,
  frag: `${Head}${Air}${Heights}${Ripple}
${Swell.replace('WAVES', AllWaves)}
uniform sampler2D cover2;
in vec3 at;
out vec4 colour;
void main() {
  vec3 way = normalize(at - eye);
  float far = length(at - eye), floor1 = max(abs(at.x), abs(at.z)) < half1 - 1.0 ? highAt(at.xz) : -26.0, outer = smoothstep(half1 - 90.0, half1 - 4.0, max(abs(at.x), abs(at.z)));
  float deep = max(at.y - mix(floor1, -26.0, outer), 0.0), pixel = far * 0.0011 / max(abs(way.y), 0.05), lee = mix(0.30, 1.0, smoothstep(0.5, 14.0, deep)), gust = 0.55 + 0.75 * smoothstep(0.25, 0.75, noise(at.xz * 0.013 + time * 0.03) * 0.6 + noise(at.xz * 0.041 - time * 0.02) * 0.4);
  vec4 w = swell(at.xz, pixel);
  vec2 small = ripple(at.xz * 2.6, time * 2.2) * 0.16 * clamp(1.0 - far / 45.0, 0.0, 1.0);
  vec3 n = normalize(vec3(-w.yz * lee * gust + small * gust, 1.0).xzy);
  float rough1 = sqrt(w.w) * lee * gust, away = 1.0 - max(dot(-way, n), 0.0);
  vec3 back = reflect(way, n);
  back.y = abs(back.y) + rough1 * 0.55;
  back = normalize(back);
  float mirror = 0.02 + 0.98 * pow(away, 5.0) / (1.0 + 9.0 * rough1);
  float light1 = clamp(dot(sunColour, vec3(0.33)) * max(sun.y, 0.05) + dot(fromSky, vec3(0.33)), 0.0, 3.0);
  vec3 deepest = mix(vec3(0.012, 0.072, 0.092), vec3(0.005, 0.034, 0.060), smoothstep(5.0, 22.0, deep));
  vec3 body = mix(vec3(0.060, 0.200, 0.180), deepest, 1.0 - exp(-deep * 0.30)) * light1 * 0.8;
  float crest = smoothstep(-0.05, 0.45, w.x) * lee;
  body += vec3(0.02, 0.10, 0.09) * light1 * crest * (0.35 + 0.65 * pow(max(dot(way.xz, sun.xz), 0.0), 2.0));
  vec3 c = mix(body, skyAt(back), mirror);
  float road = max(dot(back, sun), 0.0);
  c += sunColour * (pow(road, 520.0) * 3.0 * (1.0 - clamp(rough1 * 4.0, 0.0, 0.8)) + pow(road, 48.0) * 0.10) * sunlit(at, vec3(0.0, 1.0, 0.0));
  vec2 uv = (at.xz + half1 + 0.5) / (2.0 * half1 + 1.0);
  float off = (outer > 0.0 ? 1.0 : texture(cover2, uv).b) * 40.0, bent = off + 5.0 * (noise(at.xz * 0.045) - 0.5) + 1.6 * (noise(at.xz * 0.31) - 0.5), beat = fract(bent / 9.5 + time * 0.07 + 0.8 * noise(at.xz * 0.017));
  float lace = noise(at.xz * 2.3 + vec2(time * 0.15, 0.0)) * 0.6 + noise(at.xz * 6.1 - vec2(0.0, time * 0.2)) * 0.4, broken = smoothstep(0.34, 0.62, noise(at.xz * 0.05 + time * 0.02));
  float line2 = smoothstep(0.0, 0.04, beat) * smoothstep(0.34, 0.05, beat) * smoothstep(20.0, 8.0, bent) * broken, wash = smoothstep(2.6, 0.4, off + 0.8 * sin(time * 0.6 + at.x * 0.07) + 1.4 * (lace - 0.5));
  float foam = clamp(line2 * smoothstep(0.80 - 0.5 * line2, 0.86, lace + 0.12) + wash * smoothstep(0.34, 0.62, lace) * 0.8, 0.0, 1.0);
  c = mix(c, vec3(0.80, 0.82, 0.80) * light1 * 0.72, foam * 0.85);
  colour = vec4(toned(hazed(c, at)), clamp(0.10 + (1.0 - exp(-deep * 0.50)) + mirror + foam * 0.7, 0.0, 1.0) * smoothstep(0.0, 0.05, deep));
}`,
};

export const Still = {
  vert: BuiltVert,
  frag: `${Head}${Air}${Ripple}
uniform sampler2D mirror;
uniform vec2 dots;
uniform float mirrorHigh;
in vec3 at;
in vec3 up;
in vec2 uv;
in vec3 own;
in float open;
flat in int stuff;
out vec4 colour;
void main() {
  vec3 way = normalize(at - eye), n = normalize(up);
  float far = length(at - eye);
  if (stuff == 19) {
    float steep1 = smoothstep(0.92, 0.62, n.y), pace = mix(1.1, 2.6, steep1), run = uv.y + time * pace;
    vec2 g1 = vec2(uv.x * 3.1 + 0.5 * noise(vec2(uv.x * 2.0, uv.y * 0.6)), run * 0.9), stones1 = vec2(uv.x * 2.6, uv.y * 1.9);
    float white = smoothstep(0.60, 0.86, noise(g1 * vec2(1.0, 0.8)) * 0.6 + noise(g1 * vec2(2.7, 2.1) + 11.0) * 0.45) * mix(0.10, 1.0, steep1);
    white = max(white, own.b < 0.9 ? 0.5 + 0.4 * noise(vec2(uv.x * 40.0, run * 3.0)) : 0.0);
    white = max(white, smoothstep(0.66, 0.9, noise(stones1 + vec2(0.0, 0.25)) * 1.1) * mix(0.25, 0.7, steep1));
    vec2 t = ripple(vec2(uv.x * 3.0, run * 1.1), time) * mix(0.35, 0.9, steep1);
    vec3 m = normalize(n + vec3(t.x, 0.0, t.y) * 0.5), back1 = reflect(way, m), up1 = vec3(0.0, 1.0, 0.0);
    back1.y = abs(back1.y);
    float edge1 = 0.03 + 0.6 * pow(1.0 - max(dot(-way, m), 0.0), 4.0), lit1 = sunlit(at, up1);
    vec3 lit = lightOn(at, up1, 0.8), c1 = mix(vec3(0.030, 0.055, 0.040) * lit, skyAt(back1) * mix(0.45, 1.0, lit1), edge1);
    c1 += sunColour * pow(max(dot(back1, sun), 0.0), 120.0) * lit1 * 0.8;
    c1 = mix(c1, vec3(0.58, 0.62, 0.62) * lit, white * 0.75);
    colour = vec4(toned(hazed(c1, at)), clamp(0.20 + white * 0.6 + edge1 * 0.9 + steep1 * 0.15, 0.0, 0.94));
    return;
  }
  if (stuff == 17 && !kept1(at.y)) {
    vec2 r = ripple(at.xz * 2.1, time * 0.35) * (0.006 + 0.022 * smoothstep(0.55, 0.8, noise(at.xz * 0.05 + time * 0.03)));
    vec3 m = normalize(vec3(r.x, 1.0, r.y)), back2 = reflect(way, m);
    back2.y = abs(back2.y);
    float edge2 = 0.16 + 0.84 * pow(1.0 - max(dot(-way, m), 0.0), 3.2), mud = cloudy(at.xz * 0.7), sure = smoothstep(5.0, 0.6, abs(at.y - mirrorHigh)) * step(-50.0, mirrorHigh);
    vec3 there = toned(hazed(skyAt(back2), at)), image = texture(mirror, gl_FragCoord.xy / dots + r * 1.6).rgb;
    vec3 bed = toned(hazed(own * (0.75 + 0.45 * mud) * lightOn(at, vec3(0.0, 1.0, 0.0), 0.9), at));
    float rows = smoothstep(0.0, 0.02, own.g - own.r) * smoothstep(22.0, 75.0, far) * clamp(0.30 + 0.30 * (1.0 - max(-way.y, 0.0)) + 0.35 * (cloudy(at.xz * 0.21) - 0.5), 0.0, 0.75);
    vec3 shoots = toned(hazed(vec3(0.150, 0.235, 0.055) * lightOn(at, vec3(0.0, 1.0, 0.0), 1.0), at));
    colour = vec4(mix(mix(bed, mix(there, image, sure), clamp(edge2 * 1.05 + 0.05, 0.0, 1.0)), shoots, rows), 1.0);
    return;
  }
  vec2 t = ripple(at.xz * 1.3, time * 0.5) * 0.030;
  n = normalize(vec3(t.x, 1.0, t.y));
  vec3 back = reflect(way, n);
  back.y = abs(back.y);
  float edge = kept1(at.y) ? 0.05 + 0.95 * pow(1.0 - max(dot(-way, n), 0.0), 3.6) : 0.05 + 0.95 * pow(1.0 - max(dot(-way, n), 0.0), 3.4);
  vec3 seen1 = skyAt(back);
  bool kept = kept1(at.y);
  vec3 held = texture(mirror, gl_FragCoord.xy / dots + t * 1.4).rgb;
  vec3 lit = lightOn(at, vec3(0.0, 1.0, 0.0), 1.0), c = own * lit;
  c = mix(c, seen1, edge);
  c += sunColour * pow(max(dot(back, sun), 0.0), 900.0) * 3.0 * sunlit(at, n);
  c = toned(hazed(c, at));
  if (kept) c = mix(toned(own * lit), held, clamp(edge * 1.1 + 0.08, 0.0, 1.0));
  colour = vec4(c, clamp(paintedAlpha(at.y, edge), 0.0, 1.0));
}`.replace('void main() {', 'bool kept1(float y) { return abs(y - mirrorHigh) < 0.06; }\nfloat paintedAlpha(float y, float edge) { return kept1(y) ? 0.26 + edge * 0.85 : 1.0; }\nvoid main() {'),
};

export const Sky = {
  vert: `${Head}
uniform vec3 ahead, right, upward;
uniform vec2 wide;
out vec3 way;
void main() {
  vec2 p = vec2(float(gl_VertexID & 1) * 4.0 - 1.0, float(gl_VertexID >> 1) * 4.0 - 1.0);
  way = ahead + right * p.x * wide.x + upward * p.y * wide.y;
  gl_Position = vec4(p, 0.99999, 1.0);
}`,
  frag: `${Head}${Air}
in vec3 way;
out vec4 colour;
void main() {
  vec3 d = normalize(way), c = skyAt(d);
  float up = max(d.y, 0.0);
  vec2 q = d.xz / (d.y + 0.16) * 0.9 + time * 0.0016;
  float body = cloudy(q + 0.35 * cloudy(q * 1.7)), puff = smoothstep(0.50, 0.78, body) * smoothstep(0.03, 0.22, up), thick = smoothstep(0.55, 0.9, cloudy(q + sun.xz * 0.12));
  vec3 lit = mix(skyLow * 1.15 + sunColour * 0.16 + glow * 0.35, skyTop * 0.9 + skyLow * 0.35, thick);
  c = mix(c, lit, puff * 0.72);
  float disc = dot(d, sun);
  c += sunColour * (smoothstep(0.99990, 0.99996, disc) * 9.0 + pow(max(disc, 0.0), 900.0) * 0.5) * (1.0 - puff * 0.7);
  c += vec3(0.7, 0.75, 0.9) * step(0.9985, grain(floor(d.xz / (abs(d.y) + 0.4) * 260.0))) * max(night - 0.55, 0.0) * up * 0.8;
  colour = vec4(toned(c), 1.0);
}`,
};

export const Blade = {
  vert: `${Head}${Heights}
uniform mat4 view;
uniform vec3 eye, wind;
uniform float time, people;
uniform sampler2D cover, normals;
layout(location = 0) in vec3 place;
layout(location = 1) in vec3 root;
out vec3 at;
out vec3 up;
out float tall;
out vec2 pick;
void main() {
  const float Span = 24.0;
  vec2 p = root.xy + floor((eye.xz - root.xy) / Span + 0.5) * Span;
  vec2 uv = (p + half1 + 0.5) / (2.0 * half1 + 1.0);
  vec4 k = textureLod(cover, uv, 0.0);
  vec3 n = normalize(textureLod(normals, uv, 0.0).xyz * 2.0 - 1.0);
  float ground1 = highAt(p), off = length(p - eye.xz), grows = smoothstep(0.55, 0.25, k.g) * smoothstep(0.22, 0.05, max(k.r, k.a) * people) * smoothstep(0.35, 0.1, k.b) * step(0.76, n.y) * step(sea + 0.9, ground1) * smoothstep(12.0, 6.5, off);
  float size = grows * (0.55 + 0.7 * fract(root.z * 7.31)) * (0.75 + 0.6 * k.b), a = root.z * 6.283, c = cos(a), s = sin(a), bend = place.y * place.y * (0.10 + 0.12 * fract(root.z * 13.7));
  vec3 q = vec3(place.x * c - bend * s, place.y * 0.23, place.x * s + bend * c) * size;
  q.xz += wind.xz * place.y * place.y * size * 0.07 * (1.0 + sin(time * 2.6 + p.x * 0.5 + p.y * 0.3));
  at = vec3(p.x, ground1 - 0.02, p.y) + q;
  up = normalize(n + vec3(-s, 0.0, c) * 0.1);
  tall = place.y;
  pick = vec2(fract(root.z * 91.7), noiseless(p));
  gl_Position = size > 0.05 ? view * vec4(at, 1.0) : vec4(0.0, 0.0, 2.0, 1.0);
}`.replace('void main() {', 'float noiseless(vec2 p) { return 0.5 + 0.5 * sin(p.x * 0.09 + 2.0 * sin(p.y * 0.07)); }\nvoid main() {'),
  frag: `${Head}${Air}
in vec3 at;
in vec3 up;
in float tall;
in vec2 pick;
out vec4 colour;
void main() {
  vec3 n = normalize(up), c = mix(vec3(0.085, 0.108, 0.038), mix(vec3(0.145, 0.175, 0.062), vec3(0.19, 0.185, 0.085), pick.y), tall) * (0.85 + 0.3 * pick.x);
  float through = pow(max(dot(normalize(at - eye), sun), 0.0), 3.0) * tall;
  vec3 lit = lightOn(at, n, 0.75 + 0.25 * tall) + sunColour * through * 0.4;
  colour = vec4(toned(hazed(c * lit, at)), 1.0);
}`,
};

export const Petal = {
  vert: `${Head}${Heights}
uniform mat4 view;
uniform vec3 eye, right, upward;
uniform float time;
uniform sampler2D cover2;
layout(location = 0) in vec3 root;
out vec2 uv;
out vec3 at;
void main() {
  const vec3 Span = vec3(26.0, 7.0, 26.0);
  float fall = 0.16 + 0.10 * fract(root.x * 3.7), t = time * fall;
  vec3 p = vec3(root.x + sin(time * 0.5 + root.z * 5.0) * 0.5 + time * 0.12, root.y - t, root.z + cos(time * 0.4 + root.x * 4.0) * 0.5);
  p = p + floor((eye - p) / Span + 0.5) * Span;
  float g = highAt(p.xz), under = textureLod(cover2, (p.xz + half1 + 0.5) / (2.0 * half1 + 1.0), 0.0).r * 1.5;
  vec2 q = vec2(float(gl_VertexID & 1) * 2.0 - 1.0, float(gl_VertexID >> 1) * 2.0 - 1.0);
  uv = q;
  float a = time * 1.6 + root.x * 9.0, size = p.y > g + 0.04 && fract(root.z * 17.3) < under ? 0.020 : 0.0;
  at = p + (right * q.x * cos(a) + upward * q.y * (0.35 + 0.65 * abs(sin(a * 0.7))) + right * q.y * 0.4 * sin(a)) * size;
  gl_Position = size > 0.0 ? view * vec4(at, 1.0) : vec4(0.0, 0.0, 2.0, 1.0);
}`,
  frag: `${Head}${Air}
in vec2 uv;
in vec3 at;
out vec4 colour;
void main() {
  float r = length(uv * vec2(1.25, 1.0));
  bool gone = r > 1.0 || (uv.y > 0.7 && abs(uv.x) < 0.16);
  if (gone) discard;
  colour = vec4(toned(hazed(vec3(0.86, 0.60, 0.64) * lightOn(at, vec3(0.0, 1.0, 0.0), 1.0), at)), 1.0);
}`,
};

const FolkVert = `${Head}
precision highp sampler2D;
layout(location = 0) in vec4 place;
layout(location = 1) in vec4 facing;
layout(location = 2) in vec4 hung;
layout(location = 3) in vec4 paint;
uniform mat4 view;
uniform sampler2D turns;
uniform vec3 rows, stands;
uniform float grain1, wayTo, looks, wideRow;
out vec3 at, up, own;
vec3 turnedBy(vec4 q, vec3 p) { return p + 2.0 * cross(q.xyz, cross(q.xyz, p) + q.w * p); }
void laid(int row, vec3 p, vec3 n, out vec3 to, out vec3 way1) {
  to = vec3(0.0);
  way1 = vec3(0.0);
  vec3 neck = texelFetch(turns, ivec2(int(wideRow) - 1, row), 0).xyz;
  for (int k = 0; k < 2; k++) {
    int bone = int((k == 0 ? hung.x : hung.y) + 0.5);
    float w = k == 0 ? hung.z / 255.0 : 1.0 - hung.z / 255.0;
    vec4 q = texelFetch(turns, ivec2(bone * 2, row), 0);
    vec3 a = turnedBy(q, p) + texelFetch(turns, ivec2(bone * 2 + 1, row), 0).xyz, b = turnedBy(q, n);
    if (bone == 21 || bone == 22) {
      float t = looks * (bone == 22 ? 1.0 : 0.4), c = cos(t), s = sin(t);
      vec3 d = a - neck;
      a = neck + vec3(d.x * c + d.z * s, d.y, d.z * c - d.x * s);
      b = vec3(b.x * c + b.z * s, b.y, b.z * c - b.x * s);
    }
    to += a * w;
    way1 += b * w;
  }
}
void main() {
  vec3 a, b, m, n, p = place.xyz / grain1;
  laid(int(rows.x + 0.5), p, facing.xyz, a, m);
  laid(int(rows.y + 0.5), p, facing.xyz, b, n);
  a = mix(a, b, rows.z);
  m = mix(m, n, rows.z);
  float c = cos(wayTo), s = sin(wayTo);
  at = stands + vec3(a.x * c + a.z * s, a.y, a.z * c - a.x * s);
  up = vec3(m.x * c + m.z * s, m.y, m.z * c - m.x * s);
  own = pow(paint.rgb, vec3(2.2));
  gl_Position = view * vec4(at, 1.0);
}`, FolkFrag = `${Head}${Air}
in vec3 at, up, own;
out vec4 colour;
void main() {
  vec3 n = normalize(up), way = normalize(at - eye);
  float weave = 0.94 + 0.12 * noise(at.xy * 90.0 + at.z * 70.0), rim = pow(1.0 - max(dot(-way, n), 0.0), 3.0);
  vec3 lit = own * weave * (lightOn(at, n, 0.72 + 0.28 * clamp(n.y + 0.6, 0.0, 1.0)) + mix(fromGround, fromSky, 0.6) * rim * 0.35);
  colour = vec4(toned(hazed(lit, at)), 1.0);
}`;
export const Folk = { vert: FolkVert, frag: FolkFrag };
export const Beast = {
  vert: `${Head}
layout(location = 0) in vec4 first;
layout(location = 1) in vec4 firstUp;
layout(location = 2) in vec4 second;
layout(location = 3) in vec4 secondUp;
layout(location = 4) in vec4 paint;
uniform mat4 view;
uniform vec3 stands;
uniform float wayTo, share, tilt;
out vec3 at, up, own;
void main() {
  vec3 p = mix(first.xyz, second.xyz, share) / 8000.0, n = mix(firstUp.xyz, secondUp.xyz, share);
  float c = cos(wayTo), s = sin(wayTo);
  p.y += p.z * tilt;
  at = stands + vec3(p.x * c + p.z * s, p.y, p.z * c - p.x * s);
  up = vec3(n.x * c + n.z * s, n.y, n.z * c - n.x * s);
  own = pow(paint.rgb, vec3(2.2));
  gl_Position = view * vec4(at, 1.0);
}`,
  frag: FolkFrag,
};
const Nothing = `${Head}in vec3 at;\nout vec4 colour;\nvoid main() { colour = vec4(at.y); }`;
export const ShadeFolk = { vert: FolkVert, frag: Nothing }, ShadeBeast = { vert: Beast.vert, frag: Nothing };

export const All = { Folk, Beast, ShadeFolk, ShadeBeast, Ground, Built, Plant, Sea, Still, Sky, Blade, Petal, ShadeGround, ShadeBuilt, ShadePlant };
