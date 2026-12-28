// The skin that speaks: whose pattern somebody wears, by plain rules from the family's seed, and what runs over it when they are calm, glad, afraid, angry or have made a joke. The rules need no browser; `skinned` is the same in the shader's words, on the body as it was laid out at rest, so that a pattern stays on its person however they move.
export const Feelings = ['calm', 'glad', 'afraid', 'angry', 'joke'];
export const Kinds = ['rings', 'long lines', 'spots', 'net', 'maze', 'saddles', 'eyes'];

const Triads = [
  ['#c99a3c', '#24405f', '#efe3c4', '#e8743a'], ['#3b8f94', '#e0a94a', '#14303a', '#f08455'], ['#c25a38', '#f0e2cc', '#2a1c22', '#f2bd4a'], ['#3f64a0', '#e3c25a', '#13203c', '#f0924c'],
  ['#b8646f', '#5a2340', '#f3dccb', '#f2b352'], ['#7f9a5c', '#26394a', '#ebdfae', '#ee7a62'], ['#7a62a4', '#e2b962', '#291f42', '#ee8aa0'], ['#d8c9a8', '#7c4630', '#2c2628', '#ea8438'],
  ['#a84a3c', '#282233', '#e8bd92', '#f4c860'], ['#4b8cb4', '#122a48', '#efe6c8', '#f0a23c'],
];
const Deep = ['#c9d3df', '#6f86b8', '#26324f', '#7fe0d0'];
const rgb = (hex) => [1, 3, 5].map((i) => (parseInt(hex.slice(i, i + 2), 16) / 255) ** 2.2);

export function told(seed, n) {
  let h = Math.imul(seed + 1, 0x9e3779b1) ^ Math.imul(n + 7, 0x85ebca6b);
  h = Math.imul(h ^ (h >>> 15), 0x2c1b3c6d);
  h = Math.imul(h ^ (h >>> 12), 0x297a2d39);
  return ((h ^ (h >>> 15)) >>> 0) / 4294967296;
}

export function familyOf(seed, deep = false) {
  const kind = seed % Kinds.length, triad = deep ? Deep : Triads[seed % Triads.length];
  return { seed, kind, name: Kinds[kind], base: rgb(triad[0]), mark: rgb(triad[1]), edge: rgb(triad[2]), light: rgb(triad[3]), size: 0.82 + 0.36 * told(seed, 1), wander: 0.25 + 0.6 * told(seed, 2), masked: told(seed, 3) < 0.7 ? 1 : 0, gloved: 0.55 + 0.45 * told(seed, 4) };
}

export class Mood {
  constructor(feeling = 'calm') {
    this.much = Feelings.map((f) => (f === feeling ? 1 : 0));
    this.feeling = feeling;
    this.since = 9;
  }

  feels(feeling) {
    if (feeling === this.feeling) return;
    this.feeling = feeling;
    this.since = 0;
  }

  goes(dt) {
    this.since += dt;
    const comes = { calm: 0.9, glad: 2.2, afraid: 4.5, angry: 3.2, joke: 5 }[this.feeling];
    Feelings.forEach((f, i) => (this.much[i] += ((f === this.feeling ? 1 : 0) - this.much[i]) * (1 - Math.exp(-dt * comes))));
  }

  get crest() {
    return this.much[0] * 0.28 + this.much[1] * 0.02 + this.much[2] + this.much[4] * 0.2 - this.much[3] * 0.15;
  }

  get hands() {
    return this.much[0] * 0.45 + this.much[2] * 0.95 + this.much[4] * 0.3;
  }
}

export const noise = `
float hash3(vec3 p) { p = fract(p * vec3(0.1031, 0.1130, 0.0973)); p += dot(p, p.yzx + 33.33); return fract((p.x + p.y) * p.z); }
float noise3(vec3 p) {
  vec3 i = floor(p), f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  return mix(mix(mix(hash3(i), hash3(i + vec3(1, 0, 0)), f.x), mix(hash3(i + vec3(0, 1, 0)), hash3(i + vec3(1, 1, 0)), f.x), f.y), mix(mix(hash3(i + vec3(0, 0, 1)), hash3(i + vec3(1, 0, 1)), f.x), mix(hash3(i + vec3(0, 1, 1)), hash3(i + vec3(1, 1, 1)), f.x), f.y), f.z);
}
vec2 cells(vec3 p) {
  vec3 i = floor(p), f = fract(p);
  float a = 9.0, b = 9.0;
  for (int x = -1; x <= 1; x++) for (int y = -1; y <= 1; y++) for (int z = -1; z <= 1; z++) {
    vec3 g = vec3(x, y, z), c = i + g, o = vec3(hash3(c), hash3(c + 17.3), hash3(c + 41.7));
    float d = length(g + 0.12 + 0.76 * o - f);
    if (d < a) { b = a; a = d; } else b = min(b, d);
  }
  return vec2(a, b);
}`;

export const skinned = `
uniform vec3 famBase, famMark, famEdge, famLight;
uniform vec4 famHow;
uniform float famGloved, famSeed;
uniform float feel[5];
uniform float skinClock;
const vec3 Heart = vec3(0.0, 1.27, 0.05);
float armed(vec3 o) { return smoothstep(0.15, 0.22, abs(o.x)) * smoothstep(1.16, 1.26, o.y); }
float line(float v, float w) { float f = max(fwidth(v), 0.045); return smoothstep(w + f, w - f, v); }
vec2 marks(vec3 o, float warp) {
  float arm = armed(o), onHead = step(1.485 + 0.10 * o.z, o.y) * (1.0 - arm), size = famHow.y * (1.0 - 0.40 * onHead), along = mix(o.y, 1.4 + abs(o.x), arm);
  vec3 w = (vec3(noise3(o * 7.0 + famSeed), noise3(o * 7.0 + famSeed + 31.0), noise3(o * 7.0 + famSeed + 57.0)) - 0.5) * (famHow.z + warp);
  int kind = int(famHow.x + 0.5);
  float m = 0.0, e = 0.0;
  if (kind == 0) {
    float s = abs(fract((along + w.x * 0.10) * 9.0 / size) - 0.5) * 2.0;
    m = line(s, 0.42);
    e = line(abs(s - 0.42), 0.07);
  } else if (kind == 1) {
    vec3 p = arm > 0.5 ? vec3(o.y, o.z, o.x * 0.10) : vec3(o.x, o.z, o.y * 0.10);
    float n = noise3((p + w * 0.05) * 34.0 / size), s = abs(n - 0.5) * 2.0;
    m = line(s, 0.26);
    e = line(abs(s - 0.32), 0.05);
  } else if (kind == 2) {
    vec2 c = cells((o + w * 0.05) * 21.0 / size);
    m = line(c.x, 0.37);
    e = line(abs(c.x - 0.40), 0.05);
  } else if (kind == 3) {
    vec2 c = cells((o + w * 0.05) * 17.0 / size);
    m = 1.0 - line(c.y - c.x, 0.13);
    e = line(c.x, 0.13);
  } else if (kind == 4) {
    vec3 p = (o + w * 0.16) * 30.0 / size;
    float n = sin(p.x * 1.7 + 2.2 * sin(p.y * 0.7)) + sin(p.y * 1.5 + 2.0 * sin(p.z * 0.9 + 1.0)) + sin(p.z * 1.7 + 2.1 * sin(p.x * 0.8 + 2.0));
    m = line(abs(n), 0.42);
    e = line(abs(abs(n) - 0.60), 0.13);
  } else if (kind == 5) {
    float s = abs(fract((along + w.x * 0.22) * 3.1 / size + 0.12) - 0.5) * 2.0;
    m = line(s, 0.44);
    e = line(abs(s - 0.49), 0.055);
  } else {
    vec2 c = cells((o + w * 0.04) * 8.5 / size), f = cells(o * 46.0);
    m = max(line(abs(c.x - 0.27), 0.065), line(c.x, 0.13));
    e = max(line(abs(c.x - 0.18), 0.045), line(f.x, 0.22) * step(0.40, c.x));
  }
  return vec2(clamp(m, 0.0, 1.0), clamp(e, 0.0, 1.0));
}
vec3 skinned(vec3 o, vec3 n, float lips, float fin, vec3 eye, out float shine) {
  float t = skinClock, from = distance(o, Heart), arm = armed(o);
  float calm = feel[0], glad = feel[1], afraid = feel[2], angry = feel[3], joke = feel[4];
  float ends = max(smoothstep(0.42, 0.86, abs(o.x)) * arm, smoothstep(0.42, 0.02, o.y));
  vec2 m = marks(o, afraid * 0.9);
  float belly = smoothstep(-0.15, 0.75, n.z) * (1.0 - arm) * smoothstep(0.35, 0.8, o.y);
  float sole = smoothstep(0.3, 0.8, -n.y) * max(ends * arm, 0.0);
  vec3 base = mix(famBase, mix(famBase, vec3(0.86, 0.80, 0.68), 0.62), belly * 0.55);
  base *= (0.80 + 0.34 * noise3(o * 11.0) + 0.10 * noise3(o * 46.0)) * mix(1.0, 0.62, smoothstep(0.1, -0.9, n.z) * (1.0 - arm));
  float face = smoothstep(0.045, 0.10, o.z - 0.02) * smoothstep(1.50, 1.56, o.y) * smoothstep(0.075, 0.03, abs(o.x)), quiet = 1.0 - 0.28 * max(face, max(belly * 0.7, sole));
  vec3 c = mix(base, famMark * (0.75 + 0.5 * noise3(o * 17.0 + 9.0)), m.x * 0.92 * quiet);
  c = mix(c, famEdge, m.y * 0.75 * quiet);
  float front = smoothstep(eye.z - 0.075, eye.z - 0.045, o.z) * step(1.46, o.y), off = abs(abs(o.x) - eye.x), down = o.y - eye.y;
  float bar = smoothstep(0.004, -0.004, off - 0.013 * smoothstep(-0.115, -0.02, down) * smoothstep(0.075, 0.02, down) - 0.002) * step(-0.115, down) * step(down, 0.075) * front;
  float streak = smoothstep(0.003, -0.003, abs(down + 0.12 * (eye.z - o.z)) - 0.012 * smoothstep(eye.z - 0.16, eye.z - 0.04, o.z)) * step(eye.x + 0.018, abs(o.x)) * step(eye.z - 0.16, o.z) * step(1.46, o.y);
  float band = mix(streak, bar, famHow.w);
  c = mix(c, famMark * 0.55, band * 0.8);
  c = mix(c, mix(famLight, famBase, 0.25), ends * famGloved * 0.6 * (1.0 - m.x * 0.75));
  c = mix(c, vec3(0.88, 0.72, 0.58), sole * 0.6);
  c = mix(c, famLight * vec3(0.75, 0.5, 0.5), lips * 0.55);
  if (fin > 0.0) c = mix(c, mix(famLight * 0.8, famBase, 0.35), fin * 0.6);
  shine = 0.0;
  float breath = sin(t * 1.05 - from * 3.4);
  c *= 1.0 + calm * 0.13 * breath;
  if (glad > 0.01) {
  float ring = pow(max(0.5 + 0.5 * sin(t * 4.2 - from * 13.0), 0.0), 5.0);
  c = mix(c, mix(mix(c, famLight * 0.6, 0.45), famLight * vec3(1.35, 1.12, 0.9) + 0.03, 0.05 + 0.95 * ring), glad * 0.94);
  shine += glad * ring * 0.30;
  }
  if (afraid > 0.01) {
  float grey = dot(c, vec3(0.35, 0.5, 0.15)), blot = smoothstep(0.42, 0.60, noise3(o * 13.0 + 4.0) * 0.65 + noise3(o * 31.0) * 0.35);
  vec3 wan = mix(vec3(0.66, 0.68, 0.64), vec3(0.30, 0.33, 0.34), blot * 0.55) * (0.90 + 0.35 * grey) * (0.96 + 0.04 * sin(t * 31.0 + o.y * 60.0));
  c = mix(c, wan, afraid * 0.95);
  }
  if (angry > 0.01) {
  float beat = step(0.42, fract(t * 2.4 - from * 1.9)), hot = max(m.x, max(band, ends * 0.8));
  vec3 ink = vec3(0.022, 0.010, 0.016) + c * 0.05;
  c = mix(c, mix(ink, vec3(0.95, 0.10, 0.025) * (0.45 + 0.85 * beat), max(hot, fin * 0.85)), angry * 0.96);
  shine += angry * hot * beat * 0.35;
  }
  if (joke > 0.01) {
  float hops = t * 2.4 - o.y * 1.6, hop = fract(hops), high = abs(sin(3.1416 * hop));
  vec3 q = vec3(o.x, o.y - 0.035 * high, o.z) * 8.5;
  vec2 dots = cells(q + 3.0);
  float round_ = 0.20 + 0.17 * high, dot_ = smoothstep(round_ + 0.03, round_ - 0.03, dots.x);
  c = mix(c, c * 0.8 + 0.03, joke * 0.5);
  c = mix(c, mix(famLight * vec3(1.1, 0.95, 0.9), vec3(0.62, 0.56, 0.36), high * 0.55), joke * dot_ * 0.96);
  shine += joke * dot_ * 0.10 * high;
  }
  return c;
}
#ifdef BEATS
uniform vec3 beats;
vec3 beaten(vec3 c, vec3 o, inout float shine) {
  float runs = 0.5 + 0.5 * sin(6.2832 * beats.x - distance(o, Heart) * 24.0), band = smoothstep(0.50, 0.92, runs) * beats.y;
  c = mix(c, famLight * vec3(1.35, 1.15, 0.95) + 0.03, max(band * 0.85, beats.z * 0.78));
  shine += band * 0.22 + beats.z * 0.30;
  return c;
}
#endif`;
