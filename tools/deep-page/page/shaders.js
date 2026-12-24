// The shaders of the city under the sea's page: every surface lit by the sun through the waves, the sky's light left at its depth and the lamps' laid in its corners; then the water between it and the eye, marched so that shafts, dark caves and lamps show in it; the sea's face and a bell's water from below and above. What the water takes, sends back and mirrors is the game's own (undershaders.js, made from Sea/Shaders).
import { clear, surface } from './undershaders.js';
import { Water as W } from './water.js';

const game = clear.slice(clear.indexOf('const vec3 ClearLost'), clear.indexOf('struct UnderWay'));

export const water = `
${game}
uniform vec3 uSun, uSunLight, uSkyLight, uFeed;
uniform float uTime, uClear;
uniform highp sampler2D uNets;
uniform highp sampler2DShadow uShade;
uniform mat4 uSunSees;
vec3 left(float depth) { return exp(-max(depth, 0.0) * ClearFalls); }
vec3 through(float m) { return exp(-ClearLost * uClear * max(m, 0.0)); }
float fed(vec3 p) {
  float street = smoothstep(${W.FedFrom}, ${W.FedWhole}, p.y), done = smoothstep(uFeed.x - 2.0, uFeed.x + 2.0, p.x);
  return mix(1.0, mix(uFeed.y, 1.0 + uFeed.z * exp(-abs(p.x - uFeed.x) * ${W.FedNear}), done), street);
}
vec3 sure(vec3 v) { return v * inversesqrt(max(dot(v, v), 1e-20)); }
vec2 above(vec3 p) { return p.xz - uSun.xz / uSun.y * p.y; }
float nets(vec3 p) {
  vec2 q = above(p);
  float deep = -p.y, soft = clamp(deep / 9.0, 0.0, 3.2);
  if (deep > 48.0) return 1.0;
  float a = textureLod(uNets, q / 7.3 + vec2(0.021, 0.013) * uTime, soft).r, b = textureLod(uNets, q.yx / 9.1 - vec2(0.017, 0.019) * uTime, soft).r;
  float n = min(a, b) * 3.4;
  return mix(1.0, n, 0.9 * exp(-deep / 16.0));
}
float shafts(vec3 p) {
  vec2 q = above(p);
  float a = textureLod(uNets, q / 21.0 + vec2(0.006, 0.004) * uTime, 3.5).r, b = textureLod(uNets, q.yx / 15.0 - vec2(0.005, 0.007) * uTime, 3.0).r;
  float n = a * b * 9.0;
  return clamp(n * n * 0.75, 0.0, 3.0);
}
float shaded(vec3 p) {
  vec3 s = (uSunSees * vec4(p, 1.0)).xyz * 0.5 + 0.5;
  if (any(lessThan(s, vec3(0.0))) || any(greaterThan(s, vec3(1.0)))) return 1.0;
  return texture(uShade, vec3(s.xy, s.z));
}`;

const Lit = `
uniform sampler2D uGrain, uCells;
uniform float uLamps, uDay;
const float Level = 128.0 / 255.0, Steep = 40.0;
float worn(sampler2D t, vec3 q, vec3 by, vec3 w, float high, inout vec3 slope) {
  vec3 p = q * by, g = vec3(0.0);
  float l = log2(max(length(dFdx(p)) + length(dFdy(p)), 1e-6) * 128.0), sum = 0.0;
  if (w.x > 0.04) { vec4 s = textureLod(t, p.zy, l); sum += s.r * w.x; g.zy += (s.ba - Level) * w.x; }
  if (w.y > 0.04) { vec4 s = textureLod(t, p.xz, l); sum += s.r * w.y; g.xz += (s.ba - Level) * w.y; }
  if (w.z > 0.04) { vec4 s = textureLod(t, p.xy, l); sum += s.r * w.z; g.xy += (s.ba - Level) * w.z; }
  slope += g * by * (Steep * high);
  return sum;
}
float worn(sampler2D t, vec3 q, float by, vec3 w, float high, inout vec3 slope) { return worn(t, q, vec3(by), w, high, slope); }
vec3 leans(vec3 n, vec3 slope) { return sure(n - slope + n * dot(slope, n)); }
vec3 ways(vec3 n) { vec3 w = n * n; w *= w; return w / max(w.x + w.y + w.z, 1e-6); }
uniform float uOwn;
vec3 lit(vec3 albedo, vec3 n, vec3 p, float sky, vec3 lamps, float gives, float shine, vec3 eye, float open) {
  float depth = -p.y;
  vec3 L = left(depth);
  float ndl = dot(n, uSun), face = max(ndl, 0.0) + gives * max(-ndl, 0.0);
  float sun = open * face > 0.001 ? open * shaded(p + n * 0.34) * mix(1.0, ${W.ShaftsLeast} + ${W.ShaftsMost} * shafts(p), smoothstep(${W.ShaftsFrom}, ${W.ShaftsWhole}, depth)) : 0.0;
  vec3 direct = uSunLight * L * exp(-depth / ${W.SunFades}) * sun * face * nets(p);
  vec3 around = ${W.SkyGain} * uSkyLight * L * (${W.SkyLeast} + ${W.SkyMost} * pow(max(sky, 0.0), ${W.SkyCurve})) * (${W.SkyFromBelow} + (1.0 - ${W.SkyFromBelow}) * mix(n.y, 1.0, gives));
  vec3 lamp = lamps * lamps * ${W.LampGain} * (uOwn > 0.5 ? 1.0 : uLamps * fed(p));
  vec3 c = albedo * (direct + around + lamp);
  vec3 v = sure(eye - p), h = sure(v + uSun);
  float rim = pow(clamp(1.0 - dot(n, v), 0.0, 1.0), 4.0);
  c += shine * (direct * pow(max(dot(n, h), 0.0), ${W.ShineSharp}) * ${W.ShineSun} + (around + lamp) * rim * ${W.ShineRound});
  return c;
}`;

const stuffs = `
vec3 dressed(int stuff, vec3 p, inout vec3 n, vec3 albedo, out float shine, out float gives, out float glow, bool front, float far) {
  vec3 w = ways(n), g = vec3(0.0);
  shine = 0.02; gives = 0.0; glow = 0.0;
  float near = 1.0 - smoothstep(10.0, 34.0, far);
  if (stuff == 0) {
    float a = worn(uGrain, p, 0.21, w, 0.34, g), b = near > 0.0 ? worn(uGrain, p, 0.9, w, 0.075 * near, g) : 0.5, c = near > 0.0 ? worn(uCells, p, 1.7, w, 0.014 * near, g) : 0.5;
    n = leans(n, g);
    albedo *= 0.78 + 0.6 * a + 0.4 * (b - 0.5);
    float crust = smoothstep(0.52, 0.66, worn(uGrain, p + 0.7, 0.47, w, 0.0, g));
    albedo = mix(albedo, albedo * vec3(1.25, 0.86, 0.92), crust * 0.7);
    albedo *= mix(1.0, 0.72 + 0.5 * c, near);
  } else if (stuff == 1) {
    float turn = dot(p.xz, vec2(5.2, 2.6)) + 18.85 * textureLod(uGrain, p.xz * 0.06, 1.0).r, r = sin(turn) * 0.5 + 0.5, k = near * (1.0 - smoothstep(0.5, 1.6, fwidth(turn)));
    float fine = worn(uGrain, p, 2.7, vec3(0.0, 1.0, 0.0), 0.006 * near, g);
    g.xz += cos(turn) * 0.0175 * k * vec2(5.2, 2.6);
    n = leans(n, g);
    albedo *= 0.9 + 0.13 * r * k + 0.12 * (fine - 0.5);
    shine = 0.02;
  } else if (stuff == 2) {
    float a = near > 0.0 ? worn(uCells, p, 1.05, w, 0.03 * near, g) : 0.5, b = worn(uGrain, p, 0.33, w, 0.16, g), k = (1.0 - smoothstep(4.0, 12.0, far)), c = k > 0.0 ? worn(uCells, p, 3.1, w, 0.006 * k, g) : 0.0;
    n = leans(n, g);
    albedo *= mix(1.0, 0.74 + 0.5 * a, near) * (0.85 + 0.5 * b);
    shine = 0.05;
  } else if (stuff == 3) {
    float a = worn(uGrain, p, vec3(1.6, 0.4, 1.6), w, 0.03 * near, g);
    n = leans(n, g);
    albedo *= 0.8 + 0.34 * a;
    shine = 0.12;
  } else if (stuff == 4) {
    bool flat_ = uOwn < 0.5 && abs(n.y) > 0.7;
    float row = (flat_ ? p.z : p.y) / 0.27, in_ = fract(row) - 0.5, seam = abs(in_) * 2.0, k = near * (1.0 - smoothstep(0.08, 0.4, fwidth(row))), a = worn(uGrain, p, flat_ ? vec3(0.35, 0.35, 3.0) : vec3(0.35, 3.0, 0.35), w, 0.012 * near, g), lip = clamp((seam - 0.86) / 0.14, 0.0, 1.0);
    float tilt = sign(in_) * lip * (1.0 - lip) * 3.2 * k;
    if (flat_) g.z -= tilt; else g.y -= tilt;
    n = leans(n, g);
    albedo *= (0.7 + 0.6 * a) * mix(1.0, 1.0 - 0.75 * lip * lip, k);
  } else if (stuff == 5) {
    float a = worn(uGrain, p, 2.4, w, 0.0, g);
    if (vColour.a < 0.75 * worn(uGrain, p, 1.3, w, 0.0, g) - 0.12) discard;
    albedo *= (0.85 + 0.3 * a) * (vColour.a < 0.62 && vColour.a > 0.4 ? 1.35 : 1.0) * (0.9 + 0.1 * sin(p.y * 90.0)); shine = 0.16; gives = 0.55;
  } else if (stuff == 6) {
    float a = worn(uGrain, p, vec3(3.0, 0.5, 3.0), w, 0.0, g);
    if (vColour.a < 0.5 * worn(uGrain, p, 1.9, w, 0.0, g) - 0.14) discard;
    albedo *= 0.55 + 0.9 * a; gives = 0.7; shine = 0.1;
  } else if (stuff == 7) {
    vec2 q = vColour.rg * 6.0;
    albedo = vec3(0.485, 0.374, 0.164);
    q += 0.045 * vec2(sin(q.y * 9.0 + p.x * 2.0), sin(q.x * 8.0 + p.z * 2.0));
    vec2 k = abs(fract(vec2(q.x + q.y, q.x - q.y) * 4.6) - 0.5);
    float line = min(k.x, k.y), wide = mix(0.045, 0.15, smoothstep(5.0, 24.0, far)), knot = length(k) - 0.13;
    if (min(line - wide, knot) > 0.0 && far < 44.0) discard;
    albedo *= 0.62 + 0.5 * worn(uGrain, p, 0.8, w, 0.0, g) + (knot < 0.0 ? 0.12 : 0.0);
    gives = 0.5;
  } else if (stuff == 8) { shine = 0.1; }
  else if (stuff == 10) { shine = 0.5; }
  else if (stuff == 12) {
    float turn = atan(p.z, abs(p.x) < 1e-5 ? 1e-5 : p.x) * 3.3423, stave = floor(turn), seam = abs(fract(turn) - 0.5) * 2.0, own = fract(sin(stave * 12.9898) * 43758.5453);
    float a = textureLod(uGrain, vec2(turn * 0.9 + own, p.y * 0.16 + own), 1.0).r, b = texture(uGrain, vec2(turn * 2.7, p.y * 0.4 + own)).r;
    albedo *= (0.62 + 0.45 * own) * (0.55 + 0.9 * a * b + 0.3 * b) * mix(0.25, 1.0, smoothstep(1.0, 0.95, seam));
    float edge = clamp((seam - 0.9) / 0.1, 0.0, 1.0);
    vec2 round_ = vec2(-p.z, p.x) * inversesqrt(max(dot(p.xz, p.xz), 1e-6));
    n = sure(n + vec3(round_.x, 0.0, round_.y) * sign(fract(turn) - 0.5) * edge * (1.0 - edge) * 1.6);
    shine = 0.3;
  } else if (stuff == 13) { albedo *= 0.7 + 0.7 * worn(uGrain, p, 1.9, w, 0.0, g); shine = 0.7; }
  return albedo;
}`;

const swayed = `vec3 sways(vec3 p) { return vec3(sin(uTime * 0.9 + p.x * 0.6 + p.y * 0.8) * 0.34, sin(uTime * 1.3 + p.x) * 0.06, cos(uTime * 0.75 + p.z * 0.6 + p.y * 0.7) * 0.34); }
`;

export const solid = {
  vert: `
layout(location=0) in vec3 aAt; layout(location=1) in vec2 aStuff; layout(location=2) in vec3 aOut; layout(location=3) in vec4 aColour; layout(location=4) in vec4 aLight;
uniform mat4 uSees; uniform vec3 uLo, uSize, uMoved; uniform float uTime;
${swayed}out vec3 vAt, vOut, vStill; out vec4 vColour, vLight; flat out int vStuff;
void main() {
  vec3 p = uLo + aAt * uSize;
  vStill = p;
  float g = aStuff.y / 255.0;
  vec3 n = aOut;
  vStuff = int(aStuff.x + 0.5);
  if (g > 0.0 && vStuff >= 5 && vStuff <= 7) {
    const vec3 k = vec3(1.9, 2.6, 2.1);
    float a = dot(p, k) - uTime * 2.3, b = dot(p, k.zxy * 0.43) - uTime * 1.27;
    p += aOut * g * (sin(a) * 0.1 + sin(b) * 0.2);
    vec3 slope = g * (k * cos(a) * 0.1 + k.zxy * 0.43 * cos(b) * 0.2);
    n = normalize(aOut - slope + aOut * dot(slope, aOut));
  }
  p += g * sways(p) + uMoved;
  vAt = p; vOut = n; vColour = aColour; vLight = aLight;
  gl_Position = uSees * vec4(p, 1.0);
}`,
  frag: `${water}${Lit}
in vec3 vAt, vOut, vStill; in vec4 vColour, vLight; flat in int vStuff;
${stuffs}
uniform vec3 uEye;
out vec4 o;
void main() {
  vec3 n = sure(vOut);
  if (vStuff >= 5 && vStuff <= 7 && dot(n, uEye - vAt) < 0.0) n = -n;
  float shine, gives, glow;
  vec3 a = dressed(vStuff, vStill, n, pow(max(vColour.rgb, 0.0), vec3(2.2)), shine, gives, glow, gl_FrontFacing, distance(uEye, vAt));
  if (vStuff == 9) { o = vec4(a * 7.0, 1.0); return; }
  o = vec4(lit(a, n, vAt, vLight.x, vLight.yzw, gives, shine, uEye, uOwn > 0.5 ? vColour.a : 1.0), 1.0);
}`,
};

export const grown = {
  vert: `
layout(location=0) in vec3 aAt; layout(location=1) in vec3 aOut; layout(location=2) in vec3 aTint;
layout(location=3) in vec4 iAt; layout(location=4) in vec4 iUp; layout(location=5) in vec4 iColour; layout(location=6) in vec2 iLamp;
uniform mat4 uSees; uniform float uTime; uniform int uKind;
${swayed}out vec3 vAt, vOut, vOwn, vColour, vLamp; out float vSky, vGives, vLeaf; flat out int vStuff; flat out vec3 vUp, vSide;
void main() {
  vec3 up = uKind == 1 ? vec3(0, 1, 0) : normalize(iUp.xyz), side = normalize(abs(up.y) > 0.99 ? vec3(1, 0, 0) : cross(vec3(0, 1, 0), up)), fore = cross(side, up);
  float c = cos(iUp.w), s = sin(iUp.w), size = iAt.w;
  mat3 m = mat3(side * c + fore * s, up, fore * c - side * s);
  vec3 q = aAt, n = aOut;
  if (uKind == 1) {
    float t = aTint.z;
    vec3 p = iAt.xyz + m * (q * size);
    float beat = uTime * 0.8 + iUp.w;
    p += iUp.xyz * size * 0.62 * t * t + vec3(sin(beat + t * 2.6), 0.0, cos(beat * 0.8 + t * 2.2)) * 0.075 * size * t;
    p.y -= size * 0.2 * t * t * length(iUp.xyz);
    vAt = p;
  } else if (uKind == 3) {
    float v = aTint.z, wave = uTime * 8.0 - v * 5.5 + q.x * 2.4, slow = uTime * 2.6 - v * 3.0;
    q.z += (0.24 + sin(wave) * 0.12 + sin(slow) * 0.12) * v + 0.045 * sin(q.x * 17.0 + v * 2.5) * (0.35 + v);
    q.x *= 1.0 - 0.22 * v * (0.6 + 0.4 * sin(slow + 1.0));
    q.y *= 0.9 + 0.08 * sin(slow);
    n = normalize(vec3(-cos(wave) * 0.31 * v - 0.7 * cos(q.x * 17.0 + v * 2.5) * (0.35 + v), -(cos(wave) * 0.72 + cos(slow) * 0.48) * v, 1.0));
    vAt = iAt.xyz + m * (q * size);
  } else {
    q += aTint.z * vec3(sin(uTime * 1.1 + iAt.x + q.y * 3.0) * 0.6, 0.0, cos(uTime * 0.9 + (iAt.z + iAt.x) * 0.35 + q.y * 2.0) * 1.3) * 0.12;
    vAt = iAt.xyz + m * (q * size) + max(length(iUp.xyz) - 1.02, 0.0) * sways(iAt.xyz);
  }
  vOut = m * n; vOwn = aAt; vUp = up; vSide = m[0]; vLeaf = aTint.z;
  vColour = mix(iColour.rgb * aTint.x, vec3(0.95, 0.9, 0.78), aTint.y * 0.7);
  vSky = iColour.w * (0.55 + 0.45 * aTint.x); vGives = uKind == 1 ? 1.0 : 0.0;
  vLamp = vec3(mod(iLamp.x, 256.0), floor(iLamp.x / 256.0), iLamp.y) / 255.0;
  vStuff = uKind;
  gl_Position = uSees * vec4(vAt, 1.0);
}`,
  frag: `${water}${Lit}
in vec3 vAt, vOut, vOwn, vColour, vLamp; in float vSky, vGives, vLeaf; flat in int vStuff; flat in vec3 vUp, vSide;
uniform vec3 uEye; uniform int uForm;
out vec4 o;
float brains(vec3 q, float k, inout vec3 g) {
  vec3 p = q * 15.0, b = vec3(1.7, 1.5, 1.7);
  vec3 a = vec3(p.x * b.x + 2.2 * sin(p.y * 0.7), p.y * b.y + 2.0 * sin(p.z * 0.9 + 1.0), p.z * b.z + 2.1 * sin(p.x * 0.8 + 2.0)), c = cos(a);
  float v = sin(a.x) + sin(a.y) + sin(a.z), m = abs(v), h = smoothstep(0.0, 0.8, m), t = clamp(m / 0.8, 0.0, 1.0);
  vec3 d = vec3(c.x * b.x + c.z * 1.68 * cos(p.x * 0.8 + 2.0), c.x * 1.54 * cos(p.y * 0.7) + c.y * b.y, c.y * 1.8 * cos(p.z * 0.9 + 1.0) + c.z * b.z);
  g += d * sign(v) * (6.0 * t * (1.0 - t) / 0.8) * 15.0 * 0.016 * k;
  return mix(0.75, h, k);
}
void main() {
  vec3 n = sure(vOut), a = pow(max(vColour, 0.0), vec3(2.2));
  if (dot(n, uEye - vAt) < 0.0) n = -n;
  if (vStuff == 2) { o = vec4(a * 2.6 * (0.8 + 0.2 * sin(uTime * 0.7 + vAt.x * 3.0)) * (0.35 + 0.65 * uLamps * fed(vAt)), 1.0); return; }
  float gives = vGives * 0.8 + 0.12, far = distance(uEye, vAt);
  if (uForm > 0) {
    mat3 m = mat3(vSide, vUp, cross(vSide, vUp));
    vec3 own = n * m, w = ways(own), g = vec3(0.0);
    float dot_ = length(fwidth(vOwn)), near = 1.0 - smoothstep(14.0, 24.0, far);
    if (uForm == 1) {
      float k = 1.0 - smoothstep(0.012, 0.045, dot_), h = brains(vOwn, k, g);
      a *= 0.5 + 0.66 * h;
    } else if (uForm == 6) {
      float r = length(vOwn.xy), turn = atan(vOwn.x, max(vOwn.y + 0.06, 1e-4));
      if (vLeaf > 0.02 && r > 0.5 + 0.8 * textureLod(uGrain, vec2(turn * 0.4, r * 0.03 + vSide.x), 3.0).r) discard;
      vec2 at = vec2(turn * 0.8, r * 0.42 + 0.03 * sin(turn * 9.0));
      float l = log2(max(length(fwidth(at)), 1e-6) * 256.0), hole = textureLod(uCells, at, max(l, 0.0)).r, thread = mix(0.46, 1.02, smoothstep(1.6, 4.4, l));
      if (vLeaf > 0.02 && hole > thread) discard;
      a *= 1.12 - 0.5 * hole + 0.25 * smoothstep(0.55, 0.95, r);
      gives = 0.5;
    } else if (near > 0.0) {
      vec3 by = uForm == 2 ? vec3(2.6) : uForm == 3 ? vec3(1.5) : uForm == 4 ? vec3(1.1, 2.6, 1.1) : uForm == 5 ? vec3(2.4, 0.7, 2.4) : vec3(1.2);
      float high = uForm == 2 ? 0.014 : uForm == 3 ? 0.03 : uForm == 4 ? 0.012 : uForm == 5 ? 0.02 : 0.004, h = uForm == 4 || uForm == 7 ? worn(uGrain, vOwn, by, w, high * near, g) : worn(uCells, vOwn, by, w, high * near, g);
      if (uForm == 4) {
        float line = vOwn.y * 95.0 + 5.0 * h, k = near * (1.0 - smoothstep(0.6, 2.0, fwidth(line)));
        g.y += cos(line) * 0.16 * k;
        a *= 1.0 + 0.09 * sin(line) * k;
        gives = 0.34;
      }
      a *= mix(1.0, uForm == 7 ? 0.9 + 0.2 * h : 0.62 + 0.68 * h, near);
    }
    n = leans(n, m * g);
  }
  o = vec4(lit(a, n, vAt, vSky, vLamp, gives, 0.06, uEye, 1.0), 1.0);
}`,
};

export const seenAs = `${water}${Lit}
uniform vec3 eyeAt, uAirLo, uAirSize;
uniform highp sampler3D uAir;
vec4 seenAs(vec3 own, vec3 at, vec3 normal, float shine, float sheen) {
  vec4 a = textureLod(uAir, (at - uAirLo) / uAirSize, 0.0), b = textureLod(uAir, (at + normal * 1.3 - uAirLo) / uAirSize, 0.0);
  vec3 lamps = a.rgb * (0.62 + 0.38 * normal.y) + max(b.rgb - a.rgb, 0.0) * 1.5;
  lamps = min(lamps * 1.3, vec3(0.62));
  vec3 c = lit(own, normal, at, mix(a.a, b.a, 0.5), lamps, 0.12, 0.05 + 0.1 * sheen, eyeAt, 1.0);
  return vec4(c + own * shine * (0.25 * uSkyLight * left(-at.y) + 0.2), 1.0);
}`;

export const fish = {
  vert: grown.vert.replace('vAt = iAt.xyz + m * (q * size) + max(length(iUp.xyz) - 1.02, 0.0) * sways(iAt.xyz);\n  }', 'q.x += sin(uTime * 9.0 + iColour.w * 40.0 + q.z * -5.0) * 0.09 * aTint.z; vAt = iAt.xyz + m * (q * size);\n  }').replace('normalize(abs(up.y) > 0.99 ? vec3(1, 0, 0) : cross(vec3(0, 1, 0), up))', 'vec3(1, 0, 0)').replace('fore = cross(side, up)', 'fore = vec3(0, 0, 1)').replace('normalize(iUp.xyz)', 'vec3(0, 1, 0)').replace('mat3(side * c + fore * s, up, fore * c - side * s)', 'mat3(c, 0, -s, 0, 1, 0, s, 0, c) * mat3(1, 0, 0, 0, cos(iUp.x), sin(iUp.x), 0, -sin(iUp.x), cos(iUp.x))').replace('vSky = iColour.w * (0.55 + 0.45 * aTint.x)', 'vSky = iUp.y'),
  frag: grown.frag,
};

export const shade = {
  solid: { vert: solid.vert, frag: `in vec3 vStill; in vec3 vOut; flat in int vStuff; void main() { if (vStuff == 7) discard; }` },
  grown: { vert: grown.vert, frag: `void main() {}` },
};

const own = `
#define saturate(x) clamp(x, 0.0, 1.0)
#define SAMPLE_TEXTURE2D_LOD(t, s, at, l) textureLod(uNets, at, l).rrrr
#define SAMPLE_TEXTURE2D(t, s, at) texture(uNets, at).rrrr
#define fmod(a, b) (a - (b) * trunc((a) / (b)))
#define rcp(x) (1.0 / (x))
#define EffectTurns(x) (x)
#define _EffectTime uTime
#define _WorldSpaceCameraPos uEye
#define GlossyEnvironmentReflection(way, p, rough, much, screen) skyAt(way)
uniform vec3 uEye, uSunAir, uSkyHigh, uSkyLow, uLamp;
const float _Ripple = 1.0, _SeaUnder = 1.0, _SeaLevel = 0.0;
const vec4 _SeaWind = vec4(1.0, 0.0, 0.0, 4.0), _SeaSmallSize = vec4(1.0, 1.0, 1.0, 0.0), _SeaSmallOctaves = vec4(1.0), _SeaSmallShiftA = vec4(0.0), _SeaSmallShiftB = vec4(0.0), _SeaFoamRect = vec4(0.0), _Sand = vec4(0.6);
const vec3 _Ahead = vec3(0.0, 0.0, 1.0);
struct Light { vec3 color, direction; };
Light GetMainLight() { return Light(uSunLight * 0.55, uSunAir); }
vec3 SampleSH(vec3 n) { return uSkyLight * 0.62; }
vec3 skyAt(vec3 way) { return mix(uSkyLow, uSkyHigh, sqrt(max(way.y, 0.0))); }
float Wake(vec2 p, out float foam) { foam = 0.0; return 0.0; }
float Bubbles(vec2 p, float k) { return 0.0; }
${clear.replace(game, '')}
${surface.replace('return surface * exp(-way.lost * away) + UnderAlong(dir, away, way);', 'return surface;')}`;

export const face = {
  vert: `layout(location=0) in vec2 aAt; uniform mat4 uSees; uniform vec4 uDisc; out vec3 vAt; out vec2 vOn; void main() { vOn = aAt; vAt = vec3(uDisc.x + aAt.x * uDisc.w, uDisc.y, uDisc.z + aAt.y * uDisc.w); gl_Position = uSees * vec4(vAt, 1.0); }`,
  frag: `${water}
in vec3 vAt; in vec2 vOn; uniform int uBell; uniform float uDay, uStirred, uGlows;
${own}
out vec4 o;
float h(vec2 q) { return textureLod(uNets, q, 2.0).r; }
void main() {
  if (uBell == 1 && dot(vOn, vOn) > 1.0) discard;
  float far = distance(uEye, vAt);
  vec2 q = vAt.xz, s = vec2(0.0);
  for (int i = 0; i < 7; i++) {
    float f = 0.35 * pow(1.75, float(i)), a = float(i) * 1.9 + 0.6;
    vec2 d = vec2(cos(a), sin(a));
    s += d * cos(dot(q, d) * f + uTime * sqrt(9.8 * f) * 0.55 + sin(dot(q, d.yx) * f * 0.6)) * (i < 5 ? 0.075 : 0.05) / (1.0 + far * f * 0.008);
  }
  if (uBell == 0) {
    vec3 c = UnderSurfaceSeen(vAt, normalize(vec3(-s.x, 1.0, -s.y)), q, q, 60.0);
    o = vec4(c * (1.0 - smoothstep(60.0, 110.0, far)), 1.0);
    return;
  }
  s = s * 0.05 + (vec2(h(q * 0.21 + uTime * 0.012), h(q.yx * 0.23 - uTime * 0.01)) - 0.24) * ((uEye.y > vAt.y ? 0.16 : 0.06) + uStirred);
  vec3 n = sure(vec3(-s.x, 1.0, -s.y)), v = sure(vAt - uEye), day = (uSkyLight * 0.8 + uSunLight * 0.3) * left(-vAt.y);
  float rim = length(vOn);
  if (uEye.y > vAt.y) {
    float f = 0.03 + 0.97 * pow(clamp(1.0 + dot(v, n), 0.0, 1.0), 5.0);
    vec3 r = reflect(v, n);
    vec3 c = uLamp * (0.02 + 0.05 * max(r.y, 0.0) + 2.0 * pow(max(r.y, 0.0), 60.0)) + vec3(0.001, 0.004, 0.005);
    float froth = uStirred > 0.02 ? smoothstep(0.5 - uStirred * 1.3, 1.05 - uStirred * 1.2, textureLod(uNets, q * 0.31 + s * 0.6, 4.6).r * 1.5 + textureLod(uNets, q.yx * 1.3 - s, 3.0).r * 0.5 + 0.45 * rim * rim) : 0.0;
    o = vec4(mix(c, day * 0.4 + uLamp * 0.08, froth) + day * (0.1 + 0.3 * h(q * 0.35 + s)) * uGlows, clamp(f + 0.05 + 0.32 * uGlows + froth * 0.8 * smoothstep(0.93, 0.6, rim), 0.0, 1.0));
    return;
  }
  float facing = clamp(dot(v, n), 0.0, 1.0), open = smoothstep(WindowFaces - 0.03, WindowFaces + 0.05, facing), wave = textureLod(uNets, q * 0.16 + s * 2.4 + uTime * 0.008, 3.6).r;
  vec3 silver = day * (0.3 + 1.3 * wave + 0.75 * pow(1.0 - facing, 1.6)) * vec3(0.86, 1.0, 1.02) + vec3(0.002, 0.004, 0.004);
  float thread = smoothstep(0.965, 0.985, rim);
  o = vec4(mix(silver, day * 1.7, thread), mix(0.95, 0.16, open * (1.0 - thread)));
}`,
};

export const specks = {
  vert: `layout(location=0) in vec3 aAt; layout(location=1) in float aBright; uniform mat4 uSees; uniform vec3 uEye; out float vB; out vec3 vAt; void main() { vAt = aAt; float m = distance(aAt, uEye); vB = aBright * smoothstep(0.3, 1.2, m) / (1.0 + m * m * 0.012); gl_Position = uSees * vec4(aAt, 1.0); }`,
  frag: `${water}
in float vB; in vec3 vAt; uniform vec3 uEye; uniform highp sampler3D uAir; uniform vec3 uAirLo, uAirSize; uniform float uLamps; out vec4 o;
void main() { vec4 a = texture(uAir, (vAt - uAirLo) / uAirSize); vec3 c = (uSkyLight * left(-vAt.y) * (0.1 + a.a) + a.rgb * a.rgb * 4.0 * uLamps * fed(vAt)); o = vec4(c * through(distance(uEye, vAt)) * vB, 0.0); }`,
};

const whole = `out vec2 vOn; void main() { vec2 p = vec2((gl_VertexID << 1) & 2, gl_VertexID & 2); vOn = p; gl_Position = vec4(p * 2.0 - 1.0, 0.0, 1.0); }`;

const back = `
uniform highp sampler2D uDepth; uniform mat4 uBack; uniform vec3 uEye; uniform vec2 uNearFar; uniform vec4 uAirPocket;
vec3 looked(vec2 on) { return (uBack * vec4(on * 2.0 - 1.0, 0.0, 1.0)).xyz; }
float metres(float z) { float n = uNearFar.x, f = uNearFar.y; return 2.0 * n * f / (f + n - (z * 2.0 - 1.0) * (f - n)); }
float dryFor(vec3 way, float far) { return uAirPocket.w < 0.5 ? 0.0 : way.y < 0.0 ? min(far, (uEye.y - uAirPocket.y) / -way.y) : far; }`;

export const veil = {
  vert: whole,
  frag: `${water}${back}
in vec2 vOn; uniform highp sampler3D uAir; uniform vec3 uAirLo, uAirSize; uniform float uLamps, uTurn, uVeiled; uniform int uSteps; out vec4 o;
float hash(vec2 p) { return fract(52.9829189 * fract(dot(p, vec2(0.06711056, 0.00583715)))); }
void main() {
  vec3 w = looked(vOn);
  float far = min(metres(textureLod(uDepth, vOn, 0.0).r) * length(w), 110.0);
  w = sure(w);
  if (w.y > 0.0) far = min(far, -uEye.y / w.y);
  float dry = dryFor(w, far), long_ = far - dry, n = float(uSteps), j = hash(gl_FragCoord.xy + uTurn * 5.588238);
  float toward = max(dot(w, uSun), 0.0), level = max(dot(w, normalize(uSun * vec3(1.0, 0.42, 1.0))), 0.0), glow = pow(level, 4.0) * ${W.GlowLevel} + pow(toward, 9.0) * ${W.GlowToward}, spread = w.y > 0.0 ? 1.0 + 0.7 * w.y : mix(1.0, 0.42, smoothstep(0.0, 0.9, -w.y));
  vec3 sum = vec3(0.0), b = ClearSent * ClearLost * uClear, lampB = vec3(${W.VeilLampRed}, ${W.VeilLampGreen}, ${W.VeilLampBlue});
  float was = 0.0;
  for (int i = 0; i < uSteps; i++) {
    float t = (float(i) + 1.0) / n, now = long_ * (0.35 * t + 0.65 * t * t), step_ = now - was, mid = was + step_ * j;
    was = now;
    vec3 p = uEye + w * (dry + mid);
    vec4 a = textureLod(uAir, (p - uAirLo) / uAirSize, 0.0);
    if (p.z > uAirLo.z + uAirSize.z || p.x < uAirLo.x || p.x > uAirLo.x + uAirSize.x) a = vec4(0.0, 0.0, 0.0, 1.0);
    float depth = -p.y, open = a.a;
    vec3 L = left(depth);
    vec3 e = uSkyLight * L * (${W.VeilSkyLeast} + (1.0 - ${W.VeilSkyLeast}) * open * open) * SkyEnters * SkySent * spread + uSunLight * L * (${W.VeilSun} * spread * open * open + (${W.VeilSun} + glow) * mix(${W.VeilUnderRock}, 1.0, smoothstep(${W.VeilOpenFrom}, ${W.VeilOpenWhole}, open)) * shaded(p) * mix(1.0, shafts(p), ${W.VeilShafts}));
    sum += (e * b * uVeiled + a.rgb * a.rgb * ${W.VeilLamps} * uLamps * fed(p) * lampB) * through(mid) * step_;
  }
  if (!(dot(sum, sum) < 1e9)) sum = vec3(0.0);
  o = vec4(sum, far);
}`,
};

export const shown = {
  vert: whole,
  frag: `${water}${back}
in vec2 vOn; uniform highp sampler2D uSeen, uVeil; uniform float uExposed, uBreath, uPale, uAdapt; uniform vec3 uHere; uniform vec2 uVeilDot; out vec4 o;
vec3 film(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
  vec3 w = looked(vOn);
  float far = min(metres(textureLod(uDepth, vOn, 0.0).r) * length(w), 110.0);
  w = sure(w);
  if (w.y > 0.0) far = min(far, max(-uEye.y / w.y, 0.0));
  vec4 v = vec4(0.0);
  float s = 0.0;
  for (int i = 0; i < 9; i++) {
    vec4 t = textureLod(uVeil, vOn + vec2(i % 3 - 1, i / 3 - 1) * uVeilDot, 0.0);
    float k = 1.0 / (0.02 + abs(t.a - far) / (1.0 + far * 0.25));
    v += t * k; s += k;
  }
  v /= s;
  vec3 c = textureLod(uSeen, vOn, 0.0).rgb;
  if (!(dot(c, c) < 1e9)) c = vec3(0.0);
  c = c * through(far - dryFor(w, far)) + v.rgb;
  c *= uExposed;
  vec3 tint = uHere / max(dot(uHere, vec3(0.25, 0.55, 0.2)), 1e-6);
  c /= mix(vec3(1.0), max(tint, vec3(0.25)), uAdapt);
  vec2 q = vOn - 0.5;
  c *= 1.0 - dot(q, q) * 0.45;
  c = mix(vec3(dot(c, vec3(0.25, 0.6, 0.15))), c, 0.86 - 0.6 * uPale);
  c = pow(max(film(c), 0.0), vec3(1.0 / 2.2));
  float ring = smoothstep(0.15 + uBreath * 0.75, 0.05 + uBreath * 0.5, length(q));
  c *= uBreath >= 1.0 ? 1.0 : mix(0.0, 1.0, ring);
  c += (fract(sin(dot(gl_FragCoord.xy, vec2(12.9898, 78.233))) * 43758.5453) - 0.5) / 255.0;
  o = vec4(c, 1.0);
}`,
};

export const halo = {
  vert: `layout(location=0) in vec2 aAt; layout(location=1) in vec3 iAt; layout(location=2) in vec3 iLight; uniform mat4 uSees; uniform vec3 uRight, uUp, uEye; uniform float uWide; out vec2 vOn; out vec3 vLight, vAt; void main() { vOn = aAt; vLight = iLight; vec3 to = (uEye - iAt) / max(distance(uEye, iAt), 1e-4); vAt = iAt; gl_Position = uSees * vec4(iAt + to * 0.25 + (uRight * aAt.x + uUp * aAt.y) * (${W.HaloWide} + distance(uEye, iAt) * ${W.HaloGrows}) * uWide, 1.0); }`,
  frag: `${water} in vec2 vOn; in vec3 vLight, vAt; uniform vec3 uEye; uniform float uLamps; out vec4 o; void main() { float r = length(vOn); if (r > 1.0) discard; float g = (1.0 - r) * (1.0 - r) * 0.1 / (0.03 + r * r * 2.0); o = vec4(vLight * g * ${W.HaloMuch} * uLamps * fed(vAt), 0.0); }`,
};

export const bubble = {
  vert: `layout(location=0) in vec2 aAt; layout(location=1) in vec4 iAt; uniform mat4 uSees; uniform vec3 uRight, uUp; out vec2 vOn; out vec3 vAt; void main() { vOn = aAt; vAt = iAt.xyz + (uRight * aAt.x + uUp * aAt.y * 0.82) * iAt.w; gl_Position = uSees * vec4(vAt, 1.0); }`,
  frag: `${water} in vec2 vOn; in vec3 vAt; uniform vec3 uEye; out vec4 o; void main() {
  float r = length(vOn); if (r > 1.0) discard;
  vec3 day = (uSkyLight + uSunLight * 0.5) * left(-vAt.y);
  float rim = smoothstep(0.5, 0.95, r), spark = smoothstep(0.36, 0.1, length(vOn - vec2(-0.3, 0.42)));
  o = vec4((vec3(0.6, 0.8, 0.84) * day * (0.12 + 0.6 * rim * (0.5 + 0.5 * vOn.y)) + day * spark * 0.9) * through(distance(uEye, vAt)), 0.0); }`,
};
