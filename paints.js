// The shaders of the page of the island cut in two (brief 421): the sky, the banded rock, the ground, the sea with the walls in its mirror and the wind's paws on it, trees, birds, the raft and its people. One light for all: the sun with the rock's own shadow, the sky by how open a place is, and red light thrown from wall to wall; haze that lies low.
export const Common = `
uniform vec3 eye, sun, sunLight, skyHigh, skyLow, tint;
uniform float now, clip;
uniform mat4 seen, shade;
uniform highp sampler2D shaded;
uniform float shadeTexel;

float hash3(vec3 p) {
  p = fract(p * vec3(0.1031, 0.103, 0.0973));
  p += dot(p, p.yxz + 33.33);
  return fract((p.x + p.y) * p.z);
}
float noise3(vec3 p) {
  vec3 i = floor(p), f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  vec4 a = vec4(hash3(i), hash3(i + vec3(1, 0, 0)), hash3(i + vec3(0, 1, 0)), hash3(i + vec3(1, 1, 0)));
  vec4 b = vec4(hash3(i + vec3(0, 0, 1)), hash3(i + vec3(1, 0, 1)), hash3(i + vec3(0, 1, 1)), hash3(i + vec3(1, 1, 1)));
  vec4 c = mix(a, b, f.z);
  vec2 y = mix(c.xz, c.yw, f.x);
  return mix(y.x, y.y, f.y);
}
float noise2(vec2 p) {
  vec2 i = floor(p), f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  float a = hash3(vec3(i, 7.0)), b = hash3(vec3(i + vec2(1, 0), 7.0)), c = hash3(vec3(i + vec2(0, 1), 7.0)), d = hash3(vec3(i + vec2(1, 1), 7.0));
  return mix(mix(a, b, f.x), mix(c, d, f.x), f.y);
}
vec3 skyOf(vec3 way) {
  float up = max(way.y, 0.0), to = max(dot(way, sun), 0.0);
  vec3 c = mix(skyLow, skyHigh, 1.0 - exp(-3.4 * up));
  float low = 1.0 - smoothstep(0.02, 0.45, sun.y);
  c += sunLight * (0.05 * pow(to, 6.0) + 0.16 * low * pow(to, 3.0) * exp(-5.0 * up));
  return c;
}
vec3 clouded(vec3 way) {
  vec3 c = skyOf(way);
  float to = max(dot(way, sun), 0.0);
  if (way.y > 0.015) {
    vec2 p = way.xz / (way.y + 0.09) * 1.35 + vec2(now * 0.0025, 3.0);
    float n = 0.5 * noise2(p) + 0.27 * noise2(p * 2.1 + 5.0) + 0.14 * noise2(p * 4.3 + 9.0) + 0.09 * noise2(p * 9.1);
    float m = 0.55 * noise2(p + sun.xz * 0.16) + 0.45 * noise2((p + sun.xz * 0.16) * 2.1 + 5.0);
    float thick = smoothstep(0.52, 0.74, n) * smoothstep(0.015, 0.16, way.y);
    vec3 lit = sunLight * (0.34 + 0.25 * pow(to, 4.0)) * (1.25 - 0.75 * smoothstep(0.4, 0.8, m)) + skyHigh * 0.55 + skyLow * 0.18;
    c = mix(c, lit, 0.88 * thick);
  }
  c += sunLight * (smoothstep(0.99985, 0.99995, to) * 9.0 + 0.5 * pow(to, 900.0));
  return c;
}
vec3 aired(vec3 c, vec3 p) {
  vec3 way = p - eye;
  float far = length(way), up = way.y;
  float fall = 260.0, from = exp(-max(eye.y, 0.0) / fall), k = abs(up) < 1.0 ? 1.0 : (1.0 - exp(-up / fall)) / (up / fall);
  float thick = far * from * clamp(k, 0.0, 4.0) / 7800.0 + far / 42000.0;
  vec3 way1 = way / max(far, 1e-3);
  return mix(skyOf(vec3(way1.x, max(way1.y, 0.02), way1.z)), c, exp(-thick));
}
vec3 toned(vec3 c) {
  c = max(c, vec3(0.0)) * 0.66;
  c = (c * (2.51 * c + 0.03)) / (c * (2.43 * c + 0.59) + 0.14);
  return pow(clamp(c, 0.0, 1.0), vec3(1.0 / 2.2));
}
float sunSeen(vec3 p, vec3 n) {
  vec4 q = shade * vec4(p + n * 1.6 + sun * 1.2, 1.0);
  vec3 at = q.xyz * 0.5 + 0.5;
  if (at.x < 0.01 || at.y < 0.01 || at.x > 0.99 || at.y > 0.99 || at.z > 1.0) return 1.0;
  float sum = 0.0;
  sum += step(at.z, texture(shaded, at.xy + vec2(-0.7, -0.4) * shadeTexel).r);
  sum += step(at.z, texture(shaded, at.xy + vec2(0.7, -0.6) * shadeTexel).r);
  sum += step(at.z, texture(shaded, at.xy + vec2(-0.5, 0.7) * shadeTexel).r);
  sum += step(at.z, texture(shaded, at.xy + vec2(0.6, 0.5) * shadeTexel).r);
  sum += step(at.z, texture(shaded, at.xy).r);
  return sum / 5.0;
}
vec3 skyLight(vec3 n) { return mix(skyLow * 0.55 + tint * 0.1 * sunLight, skyHigh * 0.9 + skyLow * 0.35, 0.5 + 0.5 * n.y); }
`;

const drawnRock = `
in vec3 pos;
in vec4 way;
in vec4 look;
uniform vec3 lo, size;
out vec3 at;
out vec3 n;
out vec4 kind;
void main() {
  at = lo + pos * size;
  n = way.xyz;
  kind = look;
  gl_Position = seen * vec4(at, 1.0);
}`;

export const Rock = {
  vert: `${Common}${drawnRock}`,
  frag: `${Common}
in vec3 at;
in vec3 n;
in vec4 kind;
out vec4 colour;
uniform float dip;
float beds(vec3 p, float each, float seenBy) {
  float q = (p.y + dip * p.x) / each + 0.55 * noise3(p * vec3(0.6, 0.25, 0.6) / each) + 0.12 * noise3(p * vec3(2.6, 0.5, 2.6) / each);
  float k = floor(q), f = q - k, own = hash3(vec3(k, each, 3.0));
  float line = smoothstep(0.0, 0.1, f) * (1.0 - 0.6 * smoothstep(0.86, 1.0, f));
  return mix(1.0, (0.8 + 0.36 * own) * mix(0.55, 1.0, line), seenBy);
}
vec3 rockLit() {
  vec3 m = normalize(n);
  float far = length(at - eye), wet = kind.r, tone = kind.g, soil = kind.b > 0.12 && kind.b < 0.4 ? tone : 0.0, open = kind.a * kind.a;
  if (kind.b > 0.12) tone = 0.5;
  float steep = 1.0 - smoothstep(0.55, 0.85, abs(m.y));
  float broad = noise3(at / vec3(34.0, 21.0, 34.0)), middle = noise3(at / vec3(6.0, 9.0, 6.0)), fine = noise3(at / 1.3);
  vec3 c = tint * vec3(1.06, 0.9, 0.78) * (0.55 + 0.72 * tone) * (0.78 + 0.45 * broad) * (0.86 + 0.28 * middle);
  c = mix(c, vec3(dot(c, vec3(0.34))) * vec3(1.12, 1.0, 0.86), 0.24 + 0.25 * smoothstep(0.5, 0.8, noise3(at / 13.0 + 4.0)));
  float s1 = steep * (1.0 - smoothstep(900.0, 2600.0, far)), s2 = steep * (1.0 - smoothstep(190.0, 460.0, far)), s3 = steep * (1.0 - smoothstep(30.0, 95.0, far));
  c *= beds(at, 6.5, s1) * beds(at + 17.0, 1.9, 0.75 * s2) * beds(at + 5.0, 0.5, 0.55 * s3);
  float runs = noise3(vec3(at.x / 2.2, at.y / 46.0, at.z / 2.2)) * 0.65 + 0.35 * noise3(vec3(at.x / 0.8, at.y / 15.0, at.z / 0.8));
  c *= mix(1.0, 0.45, steep * smoothstep(0.52, 0.78, runs) * (0.45 + 0.55 * wet));
  float birds = steep * smoothstep(0.62, 0.84, noise3(vec3(at.x / 0.55, at.y / 9.0, at.z / 0.55) + 9.0)) * smoothstep(0.62, 0.8, noise3(at / vec3(38.0, 17.0, 38.0) + 2.0)) * smoothstep(8.0, 18.0, at.y);
  c = mix(c, vec3(0.62, 0.6, 0.54), 0.5 * birds);
  float e = max(0.06, far * 0.002);
  vec3 q = at / 0.9;
  float h = noise3(q) + 0.5 * noise3(q * 2.7);
  vec3 rise = vec3(noise3(q + vec3(e, 0, 0)) + 0.5 * noise3((q + vec3(e, 0, 0)) * 2.7) - h, noise3(q + vec3(0, e, 0)) + 0.5 * noise3((q + vec3(0, e, 0)) * 2.7) - h, noise3(q + vec3(0, 0, e)) + 0.5 * noise3((q + vec3(0, 0, e)) * 2.7) - h) / e;
  vec3 b = normalize(m - 0.17 * (1.0 - smoothstep(40.0, 140.0, far)) * (rise - m * dot(rise, m)));
  float grain = noise3(at / 0.23), dots = noise3(at / 0.07), by = 1.0 - smoothstep(9.0, 34.0, far);
  c *= mix(1.0, (0.72 + 0.56 * grain) * (0.8 + 0.4 * dots), by);
  vec3 split_ = at / 2.6 + 0.35 * noise3(at / 0.9);
  float cracks = 1.0 - smoothstep(0.0, 0.05, abs(noise3(split_) - 0.5));
  c *= 1.0 - 0.45 * cracks * by * smoothstep(0.6, 0.9, m.y);
  float grows = smoothstep(0.3, 0.62, soil + 0.35 * (fine - 0.5) + 0.3 * (middle - 0.5) + 0.45 * (grain - 0.5) * by);
  vec3 grass = mix(vec3(0.062, 0.085, 0.022), vec3(0.17, 0.15, 0.055), noise3(at / 9.0)) * (0.7 + 0.6 * fine) * mix(1.0, 0.55 + 0.9 * dots, by);
  c = mix(c, grass, grows);
  float tide = 1.0 - smoothstep(0.7, 2.3, at.y + 0.9 * (middle - 0.5));
  c = mix(c, vec3(0.018, 0.022, 0.012) * (0.6 + 0.9 * fine), 0.93 * tide);
  float bright = sunSeen(at, m) * clamp(dot(m, sun) * 5.0 + 0.2, 0.0, 1.0);
  float shut = 1.0 - open;
  vec3 thrown = tint * sunLight * max(sun.y, 0.0) * (0.09 + 0.2 * shut) * (0.7 - 0.3 * m.y);
  vec3 lit = sunLight * max(dot(b, sun), 0.0) * bright + skyLight(b) * mix(0.16, 1.0, open) + thrown;
  if (at.y < 46.0 && far < 700.0) {
    float wet_ = 0.5 * sunSeen(vec3(at.x + 4.0 * m.x, 0.4, at.z + 4.0 * m.z), vec3(0.0, 1.0, 0.0)) + 0.5 * sunSeen(vec3(at.x + 13.0 * m.x, 0.4, at.z + 13.0 * m.z), vec3(0.0, 1.0, 0.0));
    float a = noise3(vec3(at.x + at.z, at.y * 0.8 - now * 0.5, at.z - at.x) * 0.62 + now * 0.13), r = (1.0 - smoothstep(0.0, 0.16, abs(a - 0.5))) * (1.0 - smoothstep(60.0, 260.0, far));
    lit += sunLight * vec3(1.0, 0.82, 0.62) * max(sun.y, 0.05) * wet_ * exp(-at.y / 11.0) * (0.12 + 0.26 * r) * (1.0 - bright);
  }
  float shine = tide * pow(max(dot(b, normalize(sun + normalize(eye - at))), 0.0), 30.0) * bright;
  return c * lit + sunLight * 0.035 * shine;
}
void main() {
  vec3 c = rockLit();
  c = toned(aired(c, at));
  if (at.y < clip) discard;
  colour = vec4(c, 1.0);
}`,
};

export const Cast = {
  vert: `uniform mat4 shade;\nin vec3 pos;\nuniform vec3 lo, size;\nvoid main() { gl_Position = shade * vec4(lo + pos * size, 1.0); }`,
  frag: 'out vec4 colour;\nvoid main() { colour = vec4(1.0); }',
};

export const Ground = {
  vert: `${Common}
uniform highp sampler2D heights;
uniform vec4 laid;
uniform ivec3 patchAt;
out vec3 at;
out vec3 n;
float h(ivec2 k) { return texelFetch(heights, clamp(k, ivec2(0), ivec2(int(laid.y) - 1)), 0).r; }
void main() {
  int i = gl_VertexID % 33, j = gl_VertexID / 33;
  ivec2 k = patchAt.xy + ivec2(i, j) * patchAt.z;
  k = min(k, ivec2(int(laid.y) - 1));
  at = vec3(float(k.x) * laid.z - laid.x, h(k), float(k.y) * laid.z - laid.x);
  n = normalize(vec3(h(k - ivec2(1, 0)) - h(k + ivec2(1, 0)), 2.0 * laid.z, h(k - ivec2(0, 1)) - h(k + ivec2(0, 1))));
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${Common}
in vec3 at;
in vec3 n;
out vec4 colour;
uniform sampler2D worn;
uniform vec4 laid;
vec3 groundLit() {
  vec3 m = normalize(n);
  float far = length(at - eye);
  vec4 w = texture(worn, (at.xz + laid.x) / (2.0 * laid.x));
  float broad = noise3(at / 41.0), middle = noise3(at / 5.5), fine = noise3(at / 0.8), small = noise3(at / 0.17);
  vec3 grass = mix(vec3(0.06, 0.082, 0.022), vec3(0.2, 0.165, 0.062), clamp(1.4 * broad + 0.7 * middle - 0.6, 0.0, 1.0));
  grass *= (0.72 + 0.5 * fine) * mix(1.0, 0.7 + 0.6 * small, 1.0 - smoothstep(8.0, 40.0, far));
  vec3 c = mix(grass, vec3(0.035, 0.042, 0.016), 0.75 * w.g);
  vec3 earth = tint * vec3(0.62, 0.68, 0.75) * (0.7 + 0.5 * fine);
  c = mix(c, earth, clamp(w.r * (0.6 + 0.8 * middle), 0.0, 1.0));
  float bare = smoothstep(0.62, 0.95, 1.0 - m.y + 0.22 * (middle - 0.5) + 0.3);
  c = mix(c, tint * (0.6 + 0.6 * middle) * (0.75 + 0.5 * fine), bare);
  float sand = 1.0 - smoothstep(2.3, 3.5, at.y + 1.2 * (middle - 0.5));
  vec3 shingle = mix(tint, vec3(0.42, 0.33, 0.24), 0.55) * (0.62 + 0.45 * fine + 0.25 * small);
  c = mix(c, shingle, sand);
  c *= mix(1.0, 0.5, sand * (1.0 - smoothstep(0.0, 0.5, at.y + 0.25 * middle)));
  float bright = sunSeen(at, m);
  return c * (sunLight * max(dot(m, sun), 0.0) * bright + skyLight(m) * mix(0.9, 0.55, w.g) * mix(1.0, 0.42, w.b));
}
void main() {
  vec3 c = groundLit();
  c = toned(aired(c, at));
  if (at.y < clip) discard;
  colour = vec4(c, 1.0);
}`,
};

export const Sea = {
  vert: `${Common}
uniform vec2 middle;
uniform vec3 swells;
uniform highp sampler2D line;
uniform vec4 lined, ways;
uniform vec2 blows;
out vec3 at;
out vec2 flat_;
out float calm;
vec4 cutAt(float v) {
  float k = clamp((v - lined.x) / lined.y, 0.0, lined.z - 1.001), i = floor(k);
  return mix(texelFetch(line, ivec2(int(i), 0), 0), texelFetch(line, ivec2(int(i) + 1, 0), 0), k - i);
}
float edged(float a, float b, float x) { float t = clamp((x - a) / (b - a), 0.0, 1.0); return t * t * (3.0 - 2.0 * t); }
void main() {
  int i = gl_VertexID % 161, j = gl_VertexID / 161;
  vec2 g = vec2(float(i), float(j)) / 80.0 - 1.0;
  vec2 p = middle + sign(g) * (g * g * g * g * abs(g)) * 24000.0 + g * 190.0;
  flat_ = p;
  float u = dot(p, ways.xy), v = dot(p, ways.zw), strong = length(blows), goes = dot(blows, ways.zw) / max(strong, 1e-3);
  vec4 c = cutAt(v);
  float in_ = (1.0 - smoothstep(c.w + 4.0, c.w + 22.0, abs(u - c.x))) * (1.0 - smoothstep(lined.w - 20.0, lined.w + 20.0, abs(v)));
  float swell = max(0.06, edged(0.2, 0.62, abs(goes)) * (1.0 - edged(0.0, lined.w, abs(v + sign(goes) * lined.w))));
  calm = mix(1.0, swell, in_);
  float h = 0.0, far = length(p - eye.xz);
  h += swells.x * sin(dot(p, swells.yz) * 0.07 - now * 0.83);
  h += 0.45 * swells.x * sin(dot(p, vec2(swells.y + 0.5 * swells.z, swells.z - 0.5 * swells.y)) * 0.135 - now * 1.15 + 1.0);
  h += 0.28 * swells.x * sin(dot(p, vec2(swells.y - 0.7 * swells.z, swells.z + 0.7 * swells.y)) * 0.22 - now * 1.47 + 2.0);
  at = vec3(p.x, h * calm * (1.0 - smoothstep(900.0, 2500.0, far)), p.y);
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${Common}
in vec3 at;
in vec2 flat_;
in float calm;
out vec4 colour;
uniform sampler2D mirror;
uniform vec2 screen, blows;
uniform highp sampler2D heights, line;
uniform vec4 laid, lined, ways;
uniform vec3 fall;
uniform vec3 raft;
vec4 cutAt(float v) {
  float k = clamp((v - lined.x) / lined.y, 0.0, lined.z - 1.001), i = floor(k);
  return mix(texelFetch(line, ivec2(int(i), 0), 0), texelFetch(line, ivec2(int(i) + 1, 0), 0), k - i);
}
float edged(float a, float b, float x) { float t = clamp((x - a) / (b - a), 0.0, 1.0); return t * t * (3.0 - 2.0 * t); }
float bedAt(vec2 p) {
  vec2 k = (p + laid.x) / laid.z;
  if (min(k.x, k.y) < 1.0 || max(k.x, k.y) > laid.y - 2.0) return -34.0;
  ivec2 i = ivec2(floor(k));
  vec2 f = fract(k);
  return mix(mix(texelFetch(heights, i, 0).r, texelFetch(heights, i + ivec2(1, 0), 0).r, f.x), mix(texelFetch(heights, i + ivec2(0, 1), 0).r, texelFetch(heights, i + ivec2(1, 1), 0).r, f.x), f.y);
}
vec2 slopes(vec2 p, float far, float rough) {
  vec2 s = vec2(0.0), w = normalize(blows + vec2(1e-3, 0.0));
  float e = 0.35, a = noise2(p * 0.42 + w * now * -0.55), b = noise2(p * 1.15 - w * now * 0.8 + 7.0), c = noise2(p * 3.4 - w.yx * now * 0.7 + 3.0);
  s += 0.32 * vec2(noise2((p + vec2(e, 0)) * 0.42 + w * now * -0.55) - a, noise2((p + vec2(0, e)) * 0.42 + w * now * -0.55) - a) / e;
  s += 0.2 * vec2(noise2((p + vec2(e * 0.5, 0)) * 1.15 - w * now * 0.8 + 7.0) - b, noise2((p + vec2(0, e * 0.5)) * 1.15 - w * now * 0.8 + 7.0) - b) / e * (1.0 - smoothstep(60.0, 260.0, far));
  s += 0.12 * vec2(noise2((p + vec2(e * 0.2, 0)) * 3.4 - w.yx * now * 0.7 + 3.0) - c, noise2((p + vec2(0, e * 0.2)) * 3.4 - w.yx * now * 0.7 + 3.0) - c) / (e * 0.5) * (1.0 - smoothstep(18.0, 80.0, far));
  return s * rough;
}
vec3 seaLit() {
  vec3 way = eye - at;
  float far = length(way), strong = length(blows);
  way /= max(far, 1e-3);
  float u = dot(flat_, ways.xy), v = dot(flat_, ways.zw), goes = dot(blows, ways.zw) / max(strong, 1e-3), along = edged(0.2, 0.62, abs(goes));
  vec4 c = cutAt(clamp(v, -lined.w, lined.w));
  float mid = cutAt(v).x, past = abs(v) - lined.w, wide = c.w + 7.0 + 0.17 * max(past, 0.0);
  float in_ = 1.0 - edged(wide - 7.0, wide + 7.0, abs(u - mid));
  float leaves = goes * v > 0.0 ? 300.0 : 70.0;
  float tongue = in_ * (past <= 0.0 ? 1.0 : along * (1.0 - edged(0.0, leaves, past)));
  float squeezed = clamp(sqrt(34.0 / max(c.w, 5.0)), 1.12, 1.55);
  float paws = tongue * along * step(0.6, strong), streaks = noise2(vec2(u * 0.16, v * 0.035 - now * 0.22 * sign(goes))) * 0.65 + 0.35 * noise2(vec2(u * 0.5, v * 0.11 - now * 0.5 * sign(goes)));
  float falls = fall.z * in_ * step(past, 0.0) * (1.0 - smoothstep(10.0, 26.0, abs(v - fall.x) + 6.0 * streaks));
  float ruffled = clamp(paws * squeezed * smoothstep(0.38, 0.62, streaks) + falls, 0.0, 1.4);
  float still = mix(1.0, mix(0.22, 0.75, along), tongue * (past <= 0.0 ? 1.0 : 0.0));
  float rough = (0.25 + 0.42 * strong) * still + 0.9 * ruffled;
  vec2 s = slopes(flat_, far, min(rough, 1.9) * 0.62);
  float ease = 1.0 / (1.0 + far * 0.004);
  vec3 m = normalize(vec3(-s.x * ease, 1.0, -s.y * ease));
  float facing = max(dot(m, way), 0.0), fresnel = 0.02 + 0.98 * pow(1.0 - facing, 5.0);
  vec3 back = reflect(-way, m);
  back.y = abs(back.y);
  vec2 on = gl_FragCoord.xy / screen + m.xz * vec2(0.09, 0.16) * clamp(26.0 / far + 0.25, 0.0, 1.0);
  float blurs = clamp((rough - 0.35) * 0.9, 0.0, 0.82) * smoothstep(20.0, 260.0, far);
  vec4 seenBack = texture(mirror, clamp(on, 0.002, 0.998));
  vec3 mirrored_ = mix(seenBack.rgb * seenBack.rgb * 1.7, mix(skyOf(back), skyHigh * 0.6 + tint * 0.1, 0.35), blurs);
  float bed = bedAt(flat_), deep = max(at.y - bed, 0.0), through = deep / max(way.y, 0.16);
  float bright = sunSeen(at, vec3(0.0, 1.0, 0.0));
  float open = mix(1.0, 0.34, in_ * step(past, 0.0));
  vec3 under = mix(tint, vec3(0.4, 0.34, 0.25), 0.5) * (0.65 + 0.5 * noise2(flat_ * 0.7)) * (sunLight * max(sun.y, 0.0) * (0.25 + 0.75 * bright) + skyHigh * open) * 0.7;
  vec3 drinks = exp(-through * vec3(0.34, 0.085, 0.06));
  vec3 body_ = vec3(0.004, 0.035, 0.055) * (sunLight * max(sun.y, 0.0) * (0.2 + 0.8 * bright) * 1.1 + (skyHigh + skyLow) * open) * mix(1.0, 0.62, ruffled);
  vec3 c0 = body_ * (1.0 - drinks) + under * drinks * 0.75;
  vec3 half_ = normalize(way + sun);
  float glint = pow(max(dot(m, half_), 0.0), mix(700.0, 140.0, clamp(rough, 0.0, 1.0))) * bright;
  vec3 lit = mix(c0, mirrored_, fresnel) + sunLight * glint * 1.7;
  float wall = min(cutAt(v).y - (u - mid), cutAt(v).z + (u - mid)), shore = past < 0.0 && abs(u - mid) < 90.0 ? wall : 99.0;
  float lace = noise2(flat_ * 1.3 + now * 0.12) * 0.6 + 0.4 * noise2(flat_ * 3.9 - now * 0.2);
  float laps = smoothstep(1.3, 0.1, deep + 0.35 * sin(now * 0.9 + 6.0 * lace)) * step(bed, 0.2) + smoothstep(1.0, 0.1, shore + 0.9 * lace) * 0.42;
  float caps = (1.0 - in_) * smoothstep(1.6, 3.4, strong) * smoothstep(0.8, 0.93, noise2(flat_ * vec2(0.17, 0.11) - normalize(blows + 1e-3) * now * 0.12) * 0.62 + 0.38 * noise2(flat_ * 2.3 + now * 0.2)) * (1.0 - smoothstep(500.0, 1500.0, far));
  vec2 r = flat_ - raft.xy;
  float wake = smoothstep(7.0, 3.0, length(r)) * raft.z * 0.5 * smoothstep(0.4, 0.75, lace);
  float foam = clamp(laps * smoothstep(0.3, 0.7, lace) + caps + wake, 0.0, 1.0);
  lit = mix(lit, vec3(0.75) * (sunLight * max(sun.y, 0.05) * (0.15 + 0.85 * bright) + skyLight(vec3(0, 1, 0)) * open * 0.8), 0.8 * foam);
  return lit;
}
void main() {
  vec3 c = seaLit();
  colour = vec4(toned(aired(c, at)), 1.0);
}`,
};

export const Sky = {
  vert: `uniform mat4 back;\nout vec3 way;\nvoid main() { vec2 p = vec2(gl_VertexID == 1 ? 3.0 : -1.0, gl_VertexID == 2 ? 3.0 : -1.0); way = (back * vec4(p, 1.0, 1.0)).xyz; gl_Position = vec4(p, 0.99999, 1.0); }`,
  frag: `${Common}\nin vec3 way;\nout vec4 colour;\nuniform float solid;\nvoid main() { vec3 c = clouded(normalize(way)); colour = vec4(toned(c), solid); }`,
};

export const Tree = {
  vert: `${Common}
in vec3 pos;
in vec4 way;
in vec4 stands, own;
out vec3 at;
out vec3 n;
out vec3 paint;
uniform vec2 blows;
void main() {
  float a = own.y * 6.283, c = cos(a), s = sin(a), tall = stands.w;
  vec3 p = pos * vec3(tall * (0.9 + 0.3 * own.z), tall, tall * (0.9 + 0.3 * own.x));
  p = vec3(p.x * c + p.z * s, p.y, p.z * c - p.x * s);
  float bends = pos.y * pos.y * 0.012 * tall;
  p.xz += blows * bends * (1.0 + 0.5 * sin(now * 1.7 + stands.x * 0.13 + stands.z * 0.21));
  at = stands.xyz + p;
  n = vec3(way.x * c + way.z * s, way.y, way.z * c - way.x * s);
  vec3 leaf = mix(vec3(0.045, 0.075, 0.018), vec3(0.12, 0.125, 0.03), own.z);
  paint = (way.w > 0.5 ? leaf * (0.45 + 0.8 * clamp(pos.y * 1.3 - 0.2, 0.0, 1.0)) : vec3(0.11, 0.085, 0.06));
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${Common}
in vec3 at;
in vec3 n;
in vec3 paint;
out vec4 colour;
void main() {
  vec3 m = normalize(n + 0.5 * (vec3(noise3(at * 2.3), noise3(at * 2.3 + 9.0), noise3(at * 2.3 + 17.0)) - 0.5));
  float bright = sunSeen(at, vec3(0.0, 1.0, 0.0)), speck = 0.6 + 0.8 * noise3(at * 5.0);
  vec3 c = paint * speck * (sunLight * (0.25 + 0.75 * max(dot(m, sun), 0.0)) * bright + skyLight(m) * 0.8);
  c = toned(aired(c, at));
  if (at.y < clip) discard;
  colour = vec4(c, 1.0);
}`,
};

export const Bird = {
  vert: `${Common}
in vec4 sits;
uniform vec4 shout;
uniform vec4 ways, lined;
uniform highp sampler2D line;
out vec3 at;
out float dark;
float cutMid(float v) {
  float k = clamp((v - lined.x) / lined.y, 0.0, lined.z - 1.001), i = floor(k);
  return mix(texelFetch(line, ivec2(int(i), 0), 0).x, texelFetch(line, ivec2(int(i) + 1, 0), 0).x, k - i);
}
void main() {
  int k = gl_VertexID;
  float own = sits.w, off = length(sits.xyz - shout.xyz), t = now - shout.w - off / 343.0 - 0.5 * own, lasts = 34.0 + 22.0 * own;
  bool up = own > 0.9, flies = up || (shout.w > 0.0 && t > 0.0 && t < lasts && off < 420.0);
  float s = up ? now * (0.6 + own) + own * 400.0 : t, away = up ? 1.0 : smoothstep(0.0, 3.0, t) * (1.0 - smoothstep(lasts - 5.0, lasts, t));
  float v = dot(sits.xz, ways.zw), turns = s * (0.42 + 0.3 * fract(own * 7.0)) + own * 40.0, wide = 5.0 + 9.0 * fract(own * 13.0);
  float v1 = v + 34.0 * sin(turns * 0.31 + own * 9.0) + wide * sin(turns), u1 = cutMid(v1) + wide * 0.8 * cos(turns);
  vec3 air = vec3(ways.xy * u1 + ways.zw * v1, 0.0).xzy;
  air.y = max(sits.y + 7.0 + 16.0 * sin(turns * 0.23 + own * 5.0), 6.0);
  float t2 = turns + 0.06, v2 = v + 34.0 * sin(t2 * 0.31 + own * 9.0) + wide * sin(t2), u2 = cutMid(v2) + wide * 0.8 * cos(t2);
  vec2 goes = normalize(ways.xy * (u2 - u1) + ways.zw * (v2 - v1) + 1e-4);
  vec3 p = flies ? mix(sits.xyz, air, away) : sits.xyz;
  vec3 fore = vec3(goes.x, 0.0, goes.y), side = vec3(goes.y, 0.0, -goes.x);
  float beat = flies ? sin(now * (9.0 + 3.0 * own) + own * 50.0) * (0.35 + 0.65 * step(0.2, sin(turns * 1.7))) : 0.0;
  vec3 q;
  dark = 0.0;
  if (k < 6) q = k % 3 == 0 ? fore * (k < 3 ? 0.13 : -0.1) : k % 3 == 1 ? (k < 3 ? fore * -0.12 : fore * 0.13) * 0.2 + side * 0.05 : side * (flies ? 0.66 : 0.09) * (k < 3 ? 1.0 : -1.0) + vec3(0.0, 0.32 * beat + (flies ? 0.0 : 0.1), 0.0) - fore * 0.1;
  else { q = k == 6 ? fore * 0.24 : k == 7 ? vec3(0.0, 0.1, 0.0) : -fore * 0.26; }
  if (k == 2 || k == 5) dark = 1.0;
  at = p + q + vec3(0.0, 0.1, 0.0);
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${Common}\nin vec3 at;\nin float dark;\nout vec4 colour;\nvoid main() { vec3 c = mix(vec3(0.75, 0.74, 0.7), vec3(0.16), smoothstep(0.7, 1.0, dark)) * (sunLight * 0.55 * (0.2 + 0.8 * sunSeen(at, vec3(0.0, 1.0, 0.0))) + skyLight(vec3(0.0, 1.0, 0.0))); colour = vec4(toned(aired(c, at)), 1.0); }`,
};

export const Thing = {
  vert: `${Common}
in vec3 pos;
in vec4 way;
in vec4 look;
uniform mat4 stood;
uniform float belly;
out vec3 at;
out vec3 n;
out vec3 paint;
void main() {
  vec3 p = pos;
  if (look.a > 0.5 && belly < -5.0) p = vec3(p.x, 4.12 + (p.y - 4.1) * 0.045, p.z + 0.12 * sin(p.x * 9.0));
  else if (look.a > 0.5) p.z += belly * 0.95 * max(0.0, 1.0 - pow(abs(pos.x - 0.4) / 2.15, 2.0)) * max(0.0, 1.0 - pow(abs(pos.y - 5.97) / 1.95, 2.0));
  at = (stood * vec4(p, 1.0)).xyz;
  n = (stood * vec4(way.xyz, 0.0)).xyz;
  paint = look.rgb * look.rgb;
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${Common}
in vec3 at;
in vec3 n;
in vec3 paint;
out vec4 colour;
void main() {
  vec3 m = normalize(n);
  float bright = sunSeen(at, m), front = dot(m, sun);
  vec3 c = paint * (0.86 + 0.28 * noise3(at * 7.0)) * (sunLight * (max(front, 0.0) + 0.25 * max(-front, 0.0)) * bright + skyLight(m) * 0.75);
  c = toned(aired(c, at));
  if (at.y < clip) discard;
  colour = vec4(c, 1.0);
}`,
};
