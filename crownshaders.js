// What the graphics card is told of a place over the clouds (crown.js): the sea of cloud far below as a surface found by stepping down a ray, the bank that climbs a side of the mountain of an evening, the cloud that pours over the saddle as a body of mist stepped through, the bowl of water that mirrors, and what hangs in the wind moved corner by corner.
import { ground, room, shared, town } from './shaders.js';

const kept = `
uniform highp sampler2D puffs;
uniform float rise, flash;
uniform vec4 bank;
uniform vec3 storm, tower;
const float Base = -960.0, Tall = 400.0;
float topOf(vec2 p, float lod) {
  vec2 q = p + vec2(clock * 3.2, clock * 1.1);
  vec4 broad = textureLod(puffs, q / 9100.0, max(0.0, lod - 4.0)), mid = textureLod(puffs, q / 2300.0 + 0.31, max(0.0, lod - 2.0));
  float open = smoothstep(0.2, 0.62, broad.a), swell = broad.r * broad.r * 1.15, heap = mid.g * (2.0 - mid.g), lump = swell * 0.62 + (heap * heap - 0.2) * mix(0.2, 0.62, open);
  float fine = lod > 7.0 ? 0.5 : textureLod(puffs, q / 640.0 + vec2(0.7, 0.2), lod + 1.2).g;
  fine = fine * (2.0 - fine) - 0.18;
  lump += (fine - 0.55) * mix(0.1, 0.27, open);
  if (lod < 4.0) lump += (textureLod(puffs, q / 190.0, lod + 1.0).b - 0.5) * 0.05 * open;
  float h = Base + Tall * (lump * 1.25 - 0.08);
  if (rise > 0.0) {
    vec2 to = (p - bank.xy) / bank.zw;
    float d = length(to), up_ = exp(-d * d * 0.75);
    vec4 near = textureLod(puffs, q / 330.0, 0.0);
    h += up_ * rise * (max(0.0, -6.0 - h) + 76.0 * (near.g - 0.62) + 30.0 * (textureLod(puffs, q / 96.0, 0.0).g - 0.6));
  }
  if (stars > 0.0) {
    vec2 to = (p - tower.xy) / tower.z;
    float up_ = exp(-dot(to, to) * 1.6);
    h += stars * up_ * (330.0 + 260.0 * (textureLod(puffs, p / 1500.0 + 0.4, max(0.0, lod - 1.0)).g - 0.5));
  }
  return h;
}`;

const lights = `
float thrown(float c) { return min(1.45, 0.123 / pow(1.36 - 1.2 * c, 1.5) + 0.65); }
vec3 cloudAir(vec3 way) { return airOf(normalize(vec3(way.x, abs(way.y) * 0.25 + 0.001, way.z))); }`;

export const sea = {
  vert: `
uniform mat4 back;
out vec3 way;
void main() {
  vec2 p = vec2(float((gl_VertexID << 1) & 2), float(gl_VertexID & 2)) * 2.0 - 1.0;
  way = back[0].xyz * p.x + back[1].xyz * p.y + back[3].xyz;
  gl_Position = vec4(p, 1.0, 1.0);
}`,
  frag: `${shared.air}${kept}${lights}
uniform mat4 seen;
uniform int most;
uniform float pixel;
in vec3 way;
out vec4 colour;
void main() {
  vec3 d = normalize(way);
  float roof = Base + Tall * 1.1, t = 0.5, far = 60000.0;
  bool nearBank = rise > 0.0;
  if (nearBank) {
    vec2 to = eye.xz - bank.xy;
    float reach = max(bank.z, bank.w) * 2.6, b = dot(to, d.xz), a = max(dot(d.xz, d.xz), 1e-6), q = b * b - a * (dot(to, to) - reach * reach);
    nearBank = q > 0.0 && (-b + sqrt(q)) / a > 0.0 && (d.y < 0.0 || eye.y < 90.0);
  }
  if (!nearBank) {
    if (d.y > -0.0006) discard;
    t = max(0.5, (roof - eye.y) / d.y);
  }
  if (t > far) discard;
  float was = t;
  bool met = false;
  vec3 p = eye + d * t;
  for (int i = 0; i < most; i++) {
    p = eye + d * t;
    float lod = log2(max(1.0, t * pixel / 1.2));
    float over = p.y - topOf(p.xz, lod);
    if (over < 0.0) { met = true; break; }
    was = t;
    t += max(over * (nearBank && t < 900.0 ? 0.34 : 0.62), 0.6 + t * 0.004);
    if (t > far || (d.y > 0.0 && p.y > 95.0)) break;
  }
  if (!met) {
    if (d.y > -0.0006) discard;
    t = clamp((Base + Tall * 0.42 - eye.y) / d.y, 1.0, far * 0.98);
  } else for (int i = 0; i < 6; i++) {
    float mid = (was + t) * 0.5;
    p = eye + d * mid;
    if (p.y < topOf(p.xz, log2(max(1.0, mid * pixel / 1.2)))) t = mid;
    else was = mid;
  }
  p = eye + d * t;
  float lod = log2(max(1.0, t * pixel / 1.2)), e = max(4.0, t * 0.006), h = topOf(p.xz, lod);
  vec3 n = normalize(vec3(topOf(p.xz - vec2(e, 0.0), lod) - topOf(p.xz + vec2(e, 0.0), lod), 2.0 * e, topOf(p.xz - vec2(0.0, e), lod) - topOf(p.xz + vec2(0.0, e), lod)));
  float shade = 0.0, reach = 45.0;
  vec3 toSun = normalize(vec3(sunWay.x, max(sunWay.y, 0.05), sunWay.z));
  for (int i = 0; i < 5; i++) {
    vec3 q = p + toSun * reach;
    shade = max(shade, (topOf(q.xz, lod + float(i)) - q.y) / (reach * 0.55 + 16.0));
    reach *= 2.1;
  }
  float sun = 1.0 - 0.86 * smoothstep(-0.12, 0.75, shade), face = clamp(dot(n, sunWay) * 0.6 + 0.4, 0.0, 1.0), deep = clamp((h - Base) / (Tall * 0.62), 0.0, 1.0);
  float toward = dot(d, sunWay), edge = pow(1.0 - clamp(dot(n, -d), 0.0, 1.0), 3.0);
  vec3 c = 0.88 * sunLight * sun * (0.66 * face * face + 0.07) * thrown(toward) + skyLight(n) * mix(0.3, 0.86, deep) * mix(vec3(0.8, 0.94, 1.12), vec3(1.0), deep) + skyLight(vec3(0.0, 1.0, 0.0)) * 0.08;
  c += sunLight * edge * sun * pow(max(toward, 0.0), 3.0) * 0.55;
  float hole = 1.0 - smoothstep(0.02, 0.16, deep);
  c = mix(c, skyMean * vec3(0.24, 0.34, 0.44) + low * 0.08, hole * 0.55);
  if (flash > 0.0) {
    vec2 off = (p.xz - storm.xy) / storm.z;
    float round = exp(-dot(off, off)), core = exp(-dot(off, off) * 6.0);
    c += vec3(0.6, 0.7, 1.0) * flash * (round * (0.1 + 0.4 * deep * deep) + core * (0.2 + 0.55 * deep));
  }
  float away = 1.0 - exp(-max(t - 1500.0, 0.0) / 21000.0);
  c = mix(c, cloudAir(d), away);
  vec4 clip = seen * vec4(p, 1.0);
  gl_FragDepth = clamp(clip.z / clip.w * 0.5 + 0.5, 0.0, 1.0);
  colour = toned(c) + (hash(gl_FragCoord.xy) - 0.5) / 255.0;
}`,
};

export const seaLaid = {
  vert: sea.vert,
  frag: `uniform highp sampler2D seaColour, seaDepth;
uniform vec2 screen;
in vec3 way;
out vec4 colour;
void main() {
  vec2 uv = gl_FragCoord.xy / screen, texel = 1.0 / vec2(textureSize(seaDepth, 0));
  float d = 1.0;
  for (int i = 0; i < 4; i++) d = min(d, textureLod(seaDepth, uv + (vec2(float(i & 1), float(i >> 1)) - 0.5) * texel, 0.0).r);
  if (d >= 1.0) discard;
  vec4 c = texture(seaColour, uv);
  if (c.a < 0.03) discard;
  gl_FragDepth = d;
  colour = vec4(c.rgb / max(c.a, 0.01), 1.0);
}`,
};

export const pour = {
  vert: `
uniform mat4 seen;
uniform vec3 boxLo, boxHi;
out vec3 at;
const int f[36] = int[36](0,1,3,0,3,2, 4,6,7,4,7,5, 0,4,5,0,5,1, 2,3,7,2,7,6, 0,2,6,0,6,4, 1,5,7,1,7,3);
void main() {
  int i = f[gl_VertexID];
  at = mix(boxLo, boxHi, vec3(float(i & 1), float((i >> 1) & 1), float((i >> 2) & 1)));
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${shared.air}${shared.heights}${lights}
uniform mat4 seen;
uniform vec3 boxLo, boxHi, saddle;
uniform highp sampler3D mist;
uniform float rise;
uniform int most;
in vec3 at;
out vec4 colour;
float thick(vec3 p, bool fine) {
  float x = p.x - saddle.x, z = p.z - saddle.z, past = max(0.0, x - 12.5), over = max(0.0, -15.0 - x);
  float top = saddle.y + mix(-7.0, 1.35, rise) - 0.021 * past * past - 0.34 * past - 0.03 * over - 0.0016 * over * over;
  float body = 3.4 + 0.2 * past + 0.5 * over, half_ = 19.0 + 0.1 * past + 0.75 * over;
  if (abs(z) > half_ + 5.0 || p.y > top + 4.0 || p.y < top - body - 6.0) return 0.0;
  float run = x + 0.9 * max(0.0, saddle.y - p.y) * step(0.0, past);
  vec3 q = vec3(run - clock * 2.3, p.y * 0.8 + 0.25 * run, z) / 26.0;
  float lump = texture(mist, q).r;
  float small = fine ? texture(mist, q * 3.1 + vec3(0.0, clock * 0.012, 0.3)).g : 0.5;
  float edge = 2.6 + 0.09 * past + 0.05 * over, swells = texture(mist, vec3(run - clock * 1.1, 7.0, z) / 71.0).r - 0.5, high = top + (lump - 0.5) * (5.2 + 0.07 * past + 0.06 * over) + (small - 0.5) * 2.2 + swells * (3.0 + 0.16 * over);
  float d = smoothstep(0.0, edge, high - p.y) * smoothstep(0.0, edge * 1.6, p.y - (high - body)) * (1.0 - smoothstep(half_ - 5.0, half_ + 4.0, abs(z) + (lump - 0.5) * 8.0));
  d *= smoothstep(0.12 + 0.0062 * past, 0.52 + 0.005 * past, lump * 0.62 + small * 0.38 + 0.2);
  vec3 in_ = min(p - boxLo, boxHi - p);
  d *= smoothstep(0.0, 14.0, min(in_.x, in_.z)) * smoothstep(0.0, 26.0, p.y - boxLo.y);
  return d * (1.0 - smoothstep(48.0, 84.0, past)) * smoothstep(0.45, 0.9, rise);
}
void main() {
  vec3 d = normalize(at - eye), inv = 1.0 / (abs(d) + 1e-5) * (step(0.0, d) * 2.0 - 1.0), a = (boxLo - eye) * inv, b = (boxHi - eye) * inv, lo = min(a, b), hi = max(a, b);
  float from = max(0.05, max(lo.x, max(lo.y, lo.z))), to = min(hi.x, min(hi.y, hi.z));
  if (to <= from) discard;
  float each = (to - from) / float(most), late = each * fract(52.9829189 * fract(dot(gl_FragCoord.xy, vec2(0.06711056, 0.00583715)))), t = from + late, left = 1.0, first = 0.0, toward = dot(d, sunWay), phase = thrown(toward) + 0.8 * pow(max(toward, 0.0), 9.0);
  vec3 sum = vec3(0.0), lift = skyLight(vec3(0.0, 1.0, 0.0)), low_ = skyLight(vec3(0.0, -1.0, 0.0));
  for (int i = 0; i < most; i++, t += each) {
    vec3 p = eye + d * t;
    vec2 uv = (p.xz - grid.xy) / grid.z;
    float under = uv.x > 0.0 && uv.y > 0.0 && uv.x < gridSize.x - 1.0 && uv.y < gridSize.y - 1.0 ? heightAt(p.xz) : -90.0;
    if (p.y < under - 0.4) break;
    float much = thick(p, true);
    if (much <= 0.002) continue;
    much *= smoothstep(0.0, 0.8, t);
    float block = thick(p + sunWay * 3.5, false) * 0.6 + thick(p + sunWay * 9.0, false);
    vec3 c = sunLight * exp(-1.5 * block) * phase * 0.62 + mix(low_, lift, clamp(0.5 + 0.12 * (p.y - saddle.y) , 0.25, 1.0)) * 0.72;
    float held = 1.0 - exp(-much * each * 0.55);
    first += (t - late + 0.5 * each) * held * left;
    sum += c * held * left;
    left *= 1.0 - held;
    if (left < 0.02) break;
  }
  float cover = 1.0 - left;
  if (cover < 0.012) discard;
  vec4 clip = seen * vec4(eye + d * max(first / cover * mix(1.0, 0.82, cover), 0.1), 1.0);
  gl_FragDepth = clamp(clip.z / clip.w * 0.5 + 0.5, 0.0, 1.0);
  colour = vec4(toned(sum / cover).rgb * cover, cover);
}`,
};

export const pourLaid = {
  vert: sea.vert,
  frag: `uniform highp sampler2D seaColour, seaDepth;
uniform vec2 screen;
in vec3 way;
out vec4 colour;
void main() {
  vec2 uv = gl_FragCoord.xy / screen, texel = 1.0 / vec2(textureSize(seaDepth, 0));
  float d = 0.0, sum = 0.0;
  vec4 c = vec4(0.0);
  vec2 cell = uv / texel - 0.5, part = fract(cell), base = (floor(cell) + 0.5) * texel;
  for (int y = -2; y < 4; y++) for (int x = -2; x < 4; x++) {
    vec2 o = vec2(float(x), float(y)), off = abs(o - part);
    float own_ = textureLod(seaDepth, base + o * texel, 0.0).r, w = max(0.0, 2.6 - off.x) * max(0.0, 2.6 - off.y) * step(own_, 0.999999);
    d += own_ * w;
    sum += w;
  }
  for (int i = 0; i < 9; i++) c += texture(seaColour, uv + vec2(float(i % 3) - 1.0, float(i / 3) - 1.0) * texel) * (i == 4 ? 0.25 : i % 2 == 1 ? 0.125 : 0.0625);
  if (sum <= 0.0 || c.a < 0.008) discard;
  d /= sum;
  gl_FragDepth = d;
  colour = c;
}`,
};

export const bowl = {
  vert: `
uniform mat4 seen;
uniform vec4 bowlAt;
out vec3 at;
void main() {
  int k = gl_VertexID / 3, c = gl_VertexID % 3;
  float a = 6.28318530718 * float(k + (c == 1 ? 1 : 0)) / 96.0, r = c == 2 ? 0.0 : bowlAt.w;
  at = vec3(bowlAt.x + r * sin(a), bowlAt.y, bowlAt.z + r * cos(a));
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${shared.air}${lights}
uniform highp sampler2D mirror;
uniform vec2 screen;
uniform vec4 bowlAt;
uniform float mirrors;
in vec3 at;
out vec4 colour;
void main() {
  vec3 to = at - eye, d = normalize(to);
  float far = length(to), in_ = bowlAt.w - distance(at.xz, bowlAt.xz), breath = 0.0016 + 0.0024 * noise(at.xz * 0.07 + clock * 0.05);
  vec2 q = at.xz * 1.6 + vec2(clock * 0.17, -clock * 0.11);
  vec3 n = normalize(vec3((noise(q) - 0.5) * breath * 6.0, 1.0, (noise(q + 9.7) - 0.5) * breath * 6.0));
  vec3 r = reflect(d, n);
  r.y = abs(r.y);
  vec3 up = skyOf(normalize(r));
  if (mirrors > 0.5) {
    vec2 uv = gl_FragCoord.xy / screen + n.xz * 0.6;
    vec4 m = texture(mirror, uv);
    vec3 kept = pow(m.rgb, vec3(2.2));
    up = mix(up, kept, smoothstep(0.45, 0.95, m.a));
  }
  float look = clamp(dot(-d, n), 0.0, 1.0), much = 0.02 + 0.98 * pow(1.0 - look, 4.0), deep = clamp(in_ / 5.0, 0.0, 1.0);
  vec3 stones = mix(vec3(0.34, 0.31, 0.24), vec3(0.16, 0.17, 0.16), noise(at.xz * 2.1) * 0.6 + 0.4 * noise(at.xz * 6.3));
  vec3 bed = stones * mix(vec3(0.7, 0.86, 0.84), vec3(0.09, 0.2, 0.24), pow(deep, 0.6)) * (skyLight(vec3(0.0, 1.0, 0.0)) + sunLight * max(sunWay.y, 0.0) * 0.8);
  vec3 c = mix(bed, up, clamp(much * 1.35 + 0.1, 0.0, 1.0));
  colour = toned(hazed(c, at));
}`,
};

const stirred = `
layout(location=3) in vec4 stir;
uniform float kind, much, windy;
uniform vec3 drift, feet, wind;
uniform float clock;
vec3 stirredBy() {
  float t = clock;
  if (kind < 0.5) {
    float w = stir.z, u = stir.w, p = stir.x * 7.0;
    float side = (0.15 * sin(t * 0.83 + p) + 0.06 * sin(t * 1.9 + p * 2.0 + u * 5.0)) * w * much * windy, up = (0.05 * sin(t * 1.37 + u * 7.0 + p)) * w * much * windy;
    vec2 off = vec2(at.x - feet.x, at.z - feet.z);
    up -= 0.075 * w * exp(-dot(off, off) / 5.0) * step(abs(at.y - feet.y), 3.0);
    return vec3(stir.x * side, up, stir.y * side);
  }
  if (kind < 1.5) {
    float w = stir.z, p = stir.w, gust = 0.62 + 0.38 * sin(t * 0.61 + at.x * 0.05) * sin(t * 0.37 + at.z * 0.04);
    vec3 belly = wind * (w * much * windy * (0.55 * gust + 0.26 * sin(t * 2.3 - p * 1.5 - at.y * 0.8) + 0.13 * sin(t * 4.1 - p * 2.9 + at.y * 1.7)));
    return belly + vec3(0.0, w * much * windy * 0.16 * gust, 0.0);
  }
  return drift * stir.z;
}`;

const rock = `
uniform highp sampler2D tops;
uniform vec4 topsAt;
vec3 rocked(vec3 p, inout vec3 n, float far) {
  vec2 side = n.xz * n.xz + 1e-4;
  side /= side.x + side.y;
  float steep = 1.0 - clamp((n.y - 0.35) / 0.4, 0.0, 1.0), broad = noise3(p * 0.041), mid = noise3(p * vec3(0.21, 0.13, 0.21) + 4.0), small_ = noise3(p * 0.83 + 11.0);
  vec2 low_ = vec2(p.y * 0.035 + broad * 2.0, p.y * 0.09 + mid * 3.0);
  float streak = side.x * noise(vec2(p.z * 0.62 + 2.0 * mid, low_.x)) + side.y * noise(vec2(p.x * 0.62 + 2.0 * mid, low_.x)), thread = side.x * noise(vec2(p.z * 2.7, low_.y)) + side.y * noise(vec2(p.x * 2.7, low_.y)), bed = noise(vec2(p.y * 0.72 + 2.6 * broad + 0.8 * mid, 0.5));
  vec3 grey = vec3(0.215, 0.212, 0.205), gold = vec3(0.33, 0.255, 0.165), dark = vec3(0.075, 0.073, 0.072), pale = vec3(0.42, 0.385, 0.325);
  vec3 c = mix(grey, gold, smoothstep(0.34, 0.68, broad * 0.6 + mid * 0.4 + 0.12 * (bed - 0.5)));
  c = mix(c, pale, 0.55 * smoothstep(0.55, 0.85, small_ * 0.5 + bed * 0.5) + 0.06 * (1.0 - steep));
  c = mix(c, dark, steep * (0.72 * smoothstep(0.6, 0.78, streak) * (0.45 + 0.55 * thread) + 0.22 * smoothstep(0.62, 0.8, thread)));
  c = mix(c, vec3(0.33, 0.36, 0.22), 0.55 * smoothstep(0.62, 0.8, mid * 0.6 + small_ * 0.4) * (0.35 + 0.65 * (1.0 - steep)));
  c *= 0.86 + 0.28 * small_;
  vec2 uv = ((p.xz - topsAt.xy) / topsAt.z + 0.5) / vec2(textureSize(tops, 0));
  if (n.y > 0.5 && uv.x > 0.0 && uv.y > 0.0 && uv.x < 1.0 && uv.y < 1.0 && p.y > -40.0) {
    vec4 own_ = texture(tops, uv);
    c = mix(c, pow(own_.rgb, vec3(2.2)) * (0.8 + 0.4 * small_), smoothstep(0.25, 0.75, own_.a + 0.4 * (small_ - 0.5)) * smoothstep(0.5, 0.75, n.y));
  }
  float split = side.x * noise(vec2(p.z * 0.9 + 1.7 * mid, p.y * 0.05)) + side.y * noise(vec2(p.x * 0.9 + 1.7 * mid, p.y * 0.05)), open_ = steep * smoothstep(0.055, 0.0, abs(split - 0.5)) * smoothstep(0.3, 0.55, broad + 0.3 * small_), ledge = steep * smoothstep(0.07, 0.0, abs(bed - 0.46)) * smoothstep(0.35, 0.6, mid);
  c *= 1.0 - 0.6 * max(open_ * smoothstep(0.35, 0.6, noise(p.xz * 0.11 + p.y * 0.07)), 0.4 * ledge);
  n = normalize(n + vec3(0.0, 0.35 * steep * (bed - 0.5), 0.0) * smoothstep(400.0, 60.0, far));
  float lies = smoothstep(0.55, 0.85, n.y);
  if (lies > 0.0 && far < 90.0) {
    vec2 q = mat2(0.86, 0.5, -0.5, 0.86) * p.xz + 1.1 * vec2(mid, broad);
    float along = noise(vec2(q.x * 0.24, q.y * 1.35)), over = noise(vec2(q.x * 1.05 + 7.0, q.y * 0.21)), slab = noise(floor(vec2(q.x * 0.24, q.y * 1.35) * 2.0) + 3.0), near_ = smoothstep(90.0, 25.0, far);
    float crack = max(smoothstep(0.045, 0.0, abs(along - 0.5)), 0.75 * smoothstep(0.035, 0.0, abs(over - 0.5)));
    c *= 1.0 + lies * near_ * (0.22 * (slab - 0.5) - 0.55 * crack);
    c = mix(c, vec3(0.3, 0.31, 0.26), lies * near_ * 0.5 * smoothstep(0.66, 0.74, noise(p.xz * 1.9 + 21.0)));
  }
  float pebble = (1.0 - steep) * smoothstep(0.62, 0.7, noise(p.xz * 3.1)) * smoothstep(60.0, 20.0, far);
  c = mix(c, c * (0.6 + 0.9 * noise(p.xz * 0.9 + 3.0)), pebble);
  float roughFar = grained(p * 0.21, n, far * 0.21, 60.0), roughNear = grained(p, n, far, 42.9);
  return c * mix(1.0, roughFar, 0.9) * roughNear;
}
`;
const rockIn = (frag) => frag.replace('void main() {', `${rock}void main() {`).replace('if (nightly.a > 0.5) skin.rgb *= grained(at, n, distance(at, eye), 46.0);', 'if (nightly.a > 1.5) skin.rgb = rocked(at, n, distance(at, eye));\n  else if (nightly.a > 0.5) skin.rgb *= grained(at, n, distance(at, eye), 42.0);')
  .replaceAll('sunned(at, n)', 'sunned(at + sunWay * (nightly.a > 1.5 ? 2.0 * smoothstep(18.0, 45.0, distance(at, eye)) : 0.0), n)');
export const stone = { vert: town.vert, frag: rockIn(town.frag) };
const [head, rest] = ground.frag.split('  float bare = ');
export const topped = { vert: ground.vert, frag: `${head.replace('void main() {', `${rock}void main() {`)}  own.rgb = rocked(at, n, far);${rest.slice(rest.indexOf('own.rgb = pow(') + 47)}` };
export const inside = { vert: room.vert, frag: room.frag.replace('bounces > 0.0 ? 0.5 : 0.0', '0.6') };

export const hangs = {
  vert: town.vert.replace('void main() {', `${stirred}\nvoid main() {`).replace('at = from + vec3(corner.xyz) * 0.002;', 'at = from + vec3(corner.xyz) * 0.002;\n  at += stirredBy();'),
  frag: town.frag.replace('  if (burns.x > 0.0)', '  c += own.rgb * sunLight * (0.42 * clamp(-dot(n, sunWay), 0.0, 1.0) * sunned(at, -n));\n  if (burns.x > 0.0)'),
};

export const hangsShade = {
  vert: `
uniform mat4 seen;
uniform vec3 from, drift;
uniform float kind;
layout(location=0) in uvec4 corner;
layout(location=3) in vec4 stir;
void main() { gl_Position = seen * vec4(from + vec3(corner.xyz) * 0.002 + (kind > 1.5 ? drift * stir.z : vec3(0.0)), 1.0); }`,
  frag: 'void main() {}',
};
