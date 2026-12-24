// The mountain's great needles as one sees them from its crown (the page `a-day-above-the-clouds`): the game's own (PeakMountain.cs, `Spires` and `Blade`: six sheer sides, a top broken off aslant, a fallen slab, a cleft), cut here as exact planes and roughened, standing out of the sea of cloud; their shade on the cloud's floor is asked by day.js, and the cloud that pours between them is laid here as slow sheets. needles.test.mjs holds the numbers to the game's file.
import { linked, program, told, within } from './gl.js';
import { shared } from './shaders.js';

export const FromTown = [125, -100, 52], SeaUnder = -2225, JointTurn = 0.2;
export const Spires = [
  [330, 560, 3240, 92, 1], [462, 580, 2790, 46, 1.5], [205, 596, 2690, 48, 1], [588, 612, 2930, 56, 1.3], [752, 640, 2570, 38, 1], [872, 622, 2440, 31, 1.6], [1112, 588, 2480, 52, 1], [1236, 566, 2150, 32, 1],
  [14, 650, 2520, 40, 1.4], [-168, 668, 2400, 33, 1], [-404, 676, 2420, 44, 1], [-560, 668, 2640, 57, 1.2], [-704, 640, 2210, 36, 1], [478, 900, 2540, 46, 1], [150, 880, 2330, 38, 1], [770, 930, 2230, 40, 1], [-690, 150, 2290, 42, 1],
];
const mix = (a, b, u) => a + (b - a) * u, clamp = (v, lo = 0, hi = 1) => Math.max(lo, Math.min(hi, v)), smooth = (u) => u * u * (3 - 2 * u), f = Math.fround;

export function hash(x, y, z, salt) {
  let h = (Math.imul(x, 374761393) + Math.imul(y, 668265263) + Math.imul(z, 1274126177) + Math.imul(salt, 974634777)) >>> 0;
  h = Math.imul(h ^ (h >>> 13), 1274126177) >>> 0;
  h = Math.imul(h ^ (h >>> 16), 2246822519) >>> 0;
  return ((h ^ (h >>> 15)) & 0xffffff) / 8388607.5 - 1;
}

export function noise(x, y, z, salt) {
  const i = Math.floor(x), j = Math.floor(y), k = Math.floor(z), u = smooth(x - i), v = smooth(y - j), w = smooth(z - k), row = (b, c) => mix(hash(i, b, c, salt), hash(i + 1, b, c, salt), u);
  return mix(mix(row(j, k), row(j + 1, k), v), mix(row(j, k + 1), row(j + 1, k + 1), v), w);
}

const chance = (k, n) => 0.5 + 0.5 * noise(f(k * 7.31 + 0.37), f(n * 3.17 + 0.61), 0.5, 157), between = (k, n, least, most) => mix(least, most, clamp(1.6 * chance(k, n) - 0.3));

export function bladePlanes(wide, k, top) {
  const all = [];
  for (let side = 0; side < 6; side++) {
    const turn = (side * Math.PI) / 3 + between(k, side, -0.24, 0.24), flat = side % 3 === 0 ? 1.15 : 0.62, sheer = between(k, side + 10, 7, 19);
    all.push([-sheer * Math.cos(turn), -sheer * Math.sin(turn), top + sheer * wide * flat * between(k, side + 20, 0.75, 1.25)]);
  }
  const broken = between(k, 30, 0, 2 * Math.PI), sloped = between(k, 31, 0.9, 3);
  all.push([-sloped * Math.cos(broken), -sloped * Math.sin(broken), top - sloped * 0.5 * wide]);
  const way = chance(k, 34) < 0.5 ? 1 : -1, from = between(k, 33, 0.1, 0.5) * wide, cleft = chance(k, 35) > 0.55 ? { at: -0.25 * way * wide, foot: top - between(k, 36, 90, 260) } : null;
  return { all, slab: { way, from, plane: [-0.5 * way, 0, top - between(k, 32, 70, 330) + 0.5 * from] }, cleft };
}

export function bladeAt({ all, slab, cleft }, along, across) {
  let high = Math.min(...all.map(([a, b, c]) => a * along + b * across + c));
  if (along * slab.way > slab.from) high = Math.min(high, slab.plane[0] * along + slab.plane[2]);
  return cleft ? Math.min(high, cleft.foot + 11 * Math.abs(along - cleft.at)) : high;
}

export function bladesOf(k) {
  const [, , top, round, fin] = Spires[k], side = k % 2 === 0 ? 1 : -1, lower = 90 + 41 * ((k * 7) % 5), wide = round * between(k, 40, 0.45, 1.05);
  return [
    { wide, k, top, off: [0, 0] },
    { wide: wide * between(k, 41, 0.5, 1.1), k: k + 50, top: top - lower, off: [side * wide * 1.5, -0.3 * wide] },
    { wide: wide * between(k, 42, 0.45, 1), k: k + 90, top: top - 2.1 * lower, off: [-side * wide * 1.45, 0.5 * wide] },
  ].map((b) => ({ ...b, fin, at: Spires[k].slice(0, 2), planes: bladePlanes(b.wide, b.k, b.top) }));
}

export function highAt(x, z, blades = Spires.flatMap((_, k) => bladesOf(k))) {
  let high = -1e9;
  for (const b of blades) {
    const dx = x - b.at[0], dz = z - b.at[1];
    if (dx * dx + dz * dz <= 480 * 480) high = Math.max(high, bladeAt(b.planes, (dx * Math.cos(JointTurn) - dz * Math.sin(JointTurn)) / b.fin - b.off[0], dx * Math.sin(JointTurn) + dz * Math.cos(JointTurn) - b.off[1]));
  }
  return high;
}

function turnedAway([a, b, c], eye) {
  const u = b.map((v, i) => v - a[i]), w = c.map((v, i) => v - a[i]), n = [u[1] * w[2] - u[2] * w[1], u[2] * w[0] - u[0] * w[2], u[0] * w[1] - u[1] * w[0]], l = Math.hypot(...n) || 1;
  return n.reduce((sum, v, i) => sum + (v / l) * (eye[i] - a[i]), 0) < -Strolls;
}

function clipped(face, [a, b, c, d]) {
  const out = [], over = (p) => a * p[0] + b * p[1] + c * p[2] - d;
  face.forEach((p, i) => {
    const q = face[(i + 1) % face.length], u = over(p), v = over(q);
    if (u <= 0) out.push(p);
    if (u < 0 !== v < 0 && u !== v) out.push(p.map((e, n) => e + ((q[n] - e) * u) / (u - v)));
  });
  return out;
}

function facesOf(b, foot) {
  const { all, slab, cleft } = b.planes, under = ([p, q, c]) => [-p, 1, -q, c], ground = [0, -1, 0, -foot], cuts = [[[slab.way, 0, 0, slab.way * slab.way * slab.from], null], [[-slab.way, 0, 0, -slab.from], under(slab.plane)]], splits = cleft ? [[[1, 0, 0, cleft.at], under([-11, 0, cleft.foot + 11 * cleft.at])], [[-1, 0, 0, -cleft.at], under([11, 0, cleft.foot - 11 * cleft.at])]] : [[null, null]], out = [];
  for (const [cut, plane] of cuts) for (const [split, slope] of splits) {
    const solid = [...all.map(under), ground, cut, ...[plane, split, slope].filter(Boolean)];
    solid.forEach((own, n) => {
      if (own === ground || own === split) return;
      const l = Math.hypot(own[0], own[1], own[2]), v = own.slice(0, 3).map((e) => e / l), side = Math.abs(v[1]) > 0.9 ? [1, 0, 0] : [0, 1, 0], u = [v[1] * side[2] - v[2] * side[1], v[2] * side[0] - v[0] * side[2], v[0] * side[1] - v[1] * side[0]], m = Math.hypot(...u), r = u.map((e) => e / m), w = [v[1] * r[2] - v[2] * r[1], v[2] * r[0] - v[0] * r[2], v[0] * r[1] - v[1] * r[0]], from = [0, foot, 0], off = own[3] / l - (v[0] * from[0] + v[1] * from[1] + v[2] * from[2]), mid = from.map((e, c) => e + v[c] * off);
      let face = [[-1, -1], [1, -1], [1, 1], [-1, 1]].map(([i, j]) => mid.map((e, c) => e + 9000 * (i * r[c] + j * w[c])));
      solid.forEach((o, k) => (face = k === n || face.length < 3 ? face : clipped(face, o)));
      if (face.length > 2) out.push(face);
    });
  }
  return out;
}

const rough = ([x, y, z], much) => {
  const wide = noise(x / 41, y / 97, z / 41, 201), small = noise(x / 15, y / 31, z / 15, 203), more = noise(x / 15 + 9, y / 27, z / 15, 204), ledge = noise(x / 60, y / 11, z / 60, 205);
  return [x + much * (4.6 * wide + 2.1 * small), y + much * 3.4 * noise(x / 23, y / 23, z / 23, 206), z + much * (4.6 * noise(x / 41 + 7, y / 97, z / 41, 202) + 2.1 * more) + much * 1.6 * ledge];
};

export const Foot = 1890, Strolls = 170, Bearings = [175, 325], fineFor = (far, seen) => Math.max(15, far / 45) * (seen ? 1 : 1.9);

export function madeOf(blades, foot, small, eye = null) {
  const out = [], tri = (a, b, c) => {
    const [p, q, r] = [a, b, c].map((v) => rough(v, 1)), u = q.map((v, i) => v - p[i]), w = r.map((v, i) => v - p[i]), n = [u[1] * w[2] - u[2] * w[1], u[2] * w[0] - u[0] * w[2], u[0] * w[1] - u[1] * w[0]], l = Math.hypot(...n) || 1;
    for (const v of [p, q, r]) out.push(...v, ...n.map((e) => e / l));
  };
  const split = (a, b, c) => {
    const ab = Math.hypot(...a.map((v, i) => v - b[i])), bc = Math.hypot(...b.map((v, i) => v - c[i])), ca = Math.hypot(...c.map((v, i) => v - a[i])), most = Math.max(ab, bc, ca);
    if (most <= small) return tri(a, b, c);
    const [p, q, r] = most === ab ? [a, b, c] : most === bc ? [b, c, a] : [c, a, b], m = p.map((v, i) => (v + q[i]) / 2);
    split(p, m, r);
    split(m, q, r);
  };
  const s = Math.sin(JointTurn), c = Math.cos(JointTurn);
  for (const b of blades) for (const face of facesOf(b, foot)) {
    const at = face.map(([x, y, z]) => {
      const along = (x + b.off[0]) * b.fin, across = z + b.off[1];
      return [b.at[0] + along * c + across * s + FromTown[0], y + SeaUnder + FromTown[1], b.at[1] - along * s + across * c + FromTown[2]];
    });
    if (eye && turnedAway(at, eye)) continue;
    for (let i = 2; i < at.length; i++) split(at[0], at[i - 1], at[i]);
  }
  return new Float32Array(out);
}

const stone = {
  vert: `uniform mat4 seen;
layout(location=0) in vec3 place;
layout(location=1) in vec3 facing;
out vec3 at;
out vec3 normal;
void main() {
  at = place;
  normal = facing;
  gl_Position = seen * vec4(place, 1.0);
}`,
  frag: `${shared.air}
uniform float cloudTop, dims;
in vec3 at, normal;
out vec4 colour;
float noise3_(vec3 p) {
  float z = floor(p.z), f = fract(p.z);
  return mix(noise(p.xy + z * 17.3), noise(p.xy + (z + 1.0) * 17.3), f * f * (3.0 - 2.0 * f));
}
void main() {
  vec3 n = normalize(normal), body = n;
  float far = length(at - eye), broad = noise3_(at * 0.017), mid = noise3_(at * vec3(0.071, 0.032, 0.071) + 4.0), small_ = noise3_(at * vec3(0.23, 0.13, 0.23) + 11.0), fine = noise3_(at * vec3(0.7, 0.4, 0.7) + 23.0), close = smoothstep(1500.0, 300.0, far);
  vec2 side = n.xz * n.xz + 1e-4;
  side /= side.x + side.y;
  float streak = side.x * noise(vec2(at.z * 0.13 + 0.5 * mid, at.y * 0.008 + broad)) + side.y * noise(vec2(at.x * 0.13 + 0.5 * mid, at.y * 0.008 + broad)), steep = 1.0 - clamp((n.y - 0.3) / 0.4, 0.0, 1.0), bed = noise(vec2(at.y * 0.11 + 2.6 * broad + 0.8 * mid, 0.5));
  vec3 c = mix(vec3(0.215, 0.212, 0.205), vec3(0.33, 0.255, 0.165), smoothstep(0.34, 0.68, broad * 0.6 + mid * 0.4 + 0.12 * (bed - 0.5)));
  c = mix(c, vec3(0.42, 0.385, 0.325), 0.5 * smoothstep(0.55, 0.85, small_ * 0.5 + bed * 0.5) + 0.2 * (1.0 - steep));
  c = mix(c, vec3(0.075, 0.073, 0.072), steep * 0.6 * smoothstep(0.56, 0.78, streak));
  c *= 0.78 + 0.3 * small_ + 0.3 * mix(0.5, fine, close);
  float split = side.x * noise(vec2(at.z * 0.34 + 0.8 * small_, at.y * 0.006)) + side.y * noise(vec2(at.x * 0.34 + 0.8 * small_, at.y * 0.006)), crack = smoothstep(0.24, 0.1, split) * steep, ledge = smoothstep(0.62, 0.82, noise(vec2(at.y * 0.055 + 1.2 * broad, 3.5))) * steep;
  c *= (1.0 - 0.45 * crack) * (1.0 - 0.22 * ledge);
  n = normalize(n + 0.55 * (vec3(small_, 0.5, mid) - 0.5) + 0.3 * close * (vec3(fine, small_, 1.0 - fine) - 0.5));
  float low_ = clamp((at.y - cloudTop) / 260.0, 0.0, 1.0);
  vec3 up = skyLight(vec3(0.0, 1.0, 0.0));
  vec3 lit = sunLight * clamp(dot(n, sunWay), 0.0, 1.0) * smoothstep(-0.06, 0.22, dot(body, sunWay)) * dims + skyLight(n) * mix(0.62, 0.95, low_) + up * 0.3 * (1.0 - low_) * clamp(0.6 - n.y, 0.0, 1.0);
  c *= lit;
  float rim = pow(1.0 - clamp(abs(dot(n, normalize(eye - at))), 0.0, 1.0), 4.0) * pow(max(dot(normalize(at - eye), sunWay), 0.0), 6.0);
  c += sunLight * rim * 0.14 * dims;
  float wisps = fbm(vec2(dot(at.xz, vec2(0.012, 0.009)) - clock * 0.012, at.y * 0.02)), mist = smoothstep(95.0, -25.0, at.y - cloudTop - 70.0 * (wisps - 0.4));
  c = mix(c, skyMean * 0.9 + sunLight * 0.22 * dims, 0.8 * mist);
  colour = toned(hazed(c, at));
}`,
};

const Box = [[-1010, 1975, -260], [-60, 2370, 900]], over = (c, k) => (c[k] + FromTown[k] + (k === 1 ? SeaUnder : 0)).toFixed(1), lo_ = [0, 1, 2].map((k) => over(Box[0], k)), hi_ = [0, 1, 2].map((k) => over(Box[1], k));

const pouring = {
  vert: `uniform mat4 seen;
out vec3 at;
const int f[36] = int[36](0,1,3,0,3,2, 4,6,7,4,7,5, 0,4,5,0,5,1, 2,3,7,2,7,6, 0,2,6,0,6,4, 1,5,7,1,7,3);
void main() {
  int i = f[gl_VertexID];
  at = mix(vec3(${lo_}), vec3(${hi_}), vec3(float(i & 1), float((i >> 1) & 1), float((i >> 2) & 1)));
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${shared.air}
uniform mat4 seen;
uniform highp sampler3D mist;
uniform highp sampler2D behind;
uniform float cloudTop, much, moved, dims;
uniform vec2 depths;
in vec3 at;
out vec4 colour;
const vec3 Lo = vec3(${lo_}), Hi = vec3(${hi_});
vec2 ridge(vec2 p, vec2 a, vec2 b) {
  vec2 l = b - a, q = p - a;
  float t = clamp(dot(q, l) / dot(l, l), 0.0, 1.0);
  return vec2(length(q - l * t) * sign(l.x * q.y - l.y * q.x), t);
}
float thick(vec3 p, bool fine) {
  vec2 h = p.xz - vec2(${FromTown[0].toFixed(1)}, ${FromTown[2].toFixed(1)});
  vec2 one = ridge(h, vec2(-90.0, 662.0), vec2(-690.0, 652.0)), two = ridge(h, vec2(-704.0, 640.0), vec2(-690.0, -40.0));
  bool first = abs(one.x) < abs(two.x);
  float d = first ? one.x : two.x, e = d < 0.0 ? d / 210.0 : d / 150.0, up = p.y - cloudTop;
  vec2 way = first ? vec2(0.12, -1.0) : vec2(1.0, -0.12);
  vec3 q = vec3(h.x - way.x * moved, p.y + 0.35 * d, h.y - way.y * moved);
  float lump = texture(mist, q / vec3(330.0, 260.0, 330.0)).r, small = fine ? texture(mist, q / 104.0 + vec3(0.0, moved * 0.0007, 0.3)).g : 0.5;
  float runs = 0.62 + 0.38 * sin(one.y * 9.0 + 1.3 + 0.004 * moved) * sin(two.y * 7.0 + 0.6);
  float top = 215.0 * exp(-e * e) * runs * (0.55 + 0.45 * much) - 24.0;
  float high = top + (lump - 0.5) * 210.0 * (0.35 + 0.65 * exp(-0.5 * e * e)) + (small - 0.5) * 84.0;
  vec3 in_ = min(p - Lo, Hi - p);
  float held = smoothstep(0.0, 120.0, min(in_.x, in_.z)) * smoothstep(0.0, 60.0, Hi.y - p.y) * smoothstep(-65.0, 5.0, up);
  return smoothstep(0.0, 46.0, high - up) * held * much;
}
void main() {
  vec3 d = normalize(at - eye), inv = 1.0 / (abs(d) + 1e-5) * (step(0.0, d) * 2.0 - 1.0), a = (Lo - eye) * inv, b = (Hi - eye) * inv, lo = min(a, b), hi = max(a, b);
  float from = max(1.0, max(lo.x, max(lo.y, lo.z))), to = min(hi.x, min(hi.y, hi.z));
  vec2 uv = gl_FragCoord.xy / vec2(textureSize(behind, 0));
  float met = textureLod(behind, uv, 0.0).r;
  if (met < 0.9999999) to = min(to, depths.y / (depths.x - (met * 2.0 - 1.0)) / max(dot(d, normalize(vec3(seen[0].w, seen[1].w, seen[2].w))), 0.05));
  if (to <= from) discard;
  float each = min((to - from) / 30.0, 36.0), late = each * fract(52.9829189 * fract(dot(gl_FragCoord.xy, vec2(0.06711056, 0.00583715)))), t = from + late, left = 1.0, first = 0.0, toward = dot(d, sunWay), phase = min(1.45, 0.123 / pow(1.36 - 1.2 * toward, 1.5) + 0.65) + 0.7 * pow(max(toward, 0.0), 9.0);
  vec3 sum = vec3(0.0), lift = skyLight(vec3(0.0, 1.0, 0.0)), low_ = skyLight(vec3(0.0, -1.0, 0.0));
  for (int i = 0; i < 32; i++) {
    if (t > to || left < 0.02) break;
    vec3 p = eye + d * t;
    float dense = thick(p, true);
    if (dense > 0.004) {
      float block = thick(p + sunWay * 52.0, false) * 1.7, deep = clamp(0.35 + (p.y - cloudTop) / 190.0, 0.12, 1.0), held = 1.0 - exp(-dense * each * 0.03);
      vec3 c = sunLight * dims * exp(-1.25 * block) * phase * 0.72 + mix(low_ * 0.75, lift, deep) * 0.8;
      first += t * held * left;
      sum += c * held * left;
      left *= 1.0 - held;
    }
    t += each;
  }
  float cover = 1.0 - left;
  if (cover < 0.012) discard;
  vec3 hue = skyMean + sunLight * 0.55;
  hue /= max(dot(hue, vec3(0.3, 0.5, 0.2)), 1e-4);
  sum = mix(sum, dot(sum, vec3(0.3, 0.5, 0.2)) * mix(vec3(1.02, 1.0, 0.96), hue, mix(1.0, 0.45, smoothstep(0.1, 0.8, sunLight.r))), 0.75) * mix(0.62, 0.95, smoothstep(0.1, 0.9, sunLight.r));
  vec4 clip = seen * vec4(eye + d * (first / cover * 0.9), 1.0);
  gl_FragDepth = clamp(clip.z / clip.w * 0.5 + 0.5, 0.0, 1.0);
  colour = vec4(toned(hazed(sum / cover, eye + d * from)).rgb * cover, cover);
}`,
};

const outlined = { vert: `uniform mat4 seen;\nlayout(location=0) in vec3 place;\nvoid main() { gl_Position = seen * vec4(place, 1.0); }`, frag: 'void main() {}' };

const mistLaid = {
  vert: `void main() { gl_Position = vec4(vec2(float((gl_VertexID << 1) & 2), float(gl_VertexID & 2)) * 2.0 - 1.0, 0.0, 1.0); }`,
  frag: `uniform highp sampler2D mistSeen, mistDepth;
uniform vec2 screen;
out vec4 colour;
void main() {
  vec2 uv = gl_FragCoord.xy / screen, texel = 1.0 / vec2(textureSize(mistDepth, 0));
  float d = 1.0;
  vec4 c = vec4(0.0);
  for (int i = 0; i < 9; i++) {
    vec2 o = uv + vec2(float(i % 3) - 1.0, float(i / 3) - 1.0) * texel;
    c += texture(mistSeen, o) * (i == 4 ? 0.25 : i % 2 == 1 ? 0.125 : 0.0625);
    d = min(d, textureLod(mistDepth, o, 0.0).r);
  }
  if (c.a < 0.008 || d >= 0.9999999) discard;
  gl_FragDepth = d;
  colour = c;
}`,
};

export const needleSources = [stone, pouring, outlined, mistLaid];

export class Needles {
  constructor(gl, eye) {
    Object.assign(this, { gl, eye, stone: linked(gl, program(gl, stone)), pouring: linked(gl, program(gl, pouring)), outlined: linked(gl, program(gl, outlined)), mistLaid: linked(gl, program(gl, mistLaid)), empty: gl.createVertexArray(), bodies: [], waits: Spires.map((s, k) => {
      const x = s[0] + FromTown[0] - eye[0], z = s[1] + FromTown[2] - eye[2], from = ((Math.atan2(x, z) * 180) / Math.PI + 360) % 360;
      return [k, Math.hypot(x, z), from > Bearings[0] && from < Bearings[1]];
    }).sort((a, b) => b[2] - a[2]) });
  }

  async makes() {
    for (const [k, far, seen] of this.waits) {
      this.laid(madeOf(bladesOf(k), Foot, fineFor(far, seen), this.eye));
      await new Promise((r) => setTimeout(r, 0));
    }
  }

  laid(at) {
    const { gl } = this, vao = gl.createVertexArray(), lo = [1e9, 1e9, 1e9], hi = [-1e9, -1e9, -1e9];
    for (let i = 0; i < at.length; i += 6) for (let c = 0; c < 3; c++) {
      lo[c] = Math.min(lo[c], at[i + c]);
      hi[c] = Math.max(hi[c], at[i + c]);
    }
    gl.bindVertexArray(vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, gl.createBuffer());
    gl.bufferData(gl.ARRAY_BUFFER, at, gl.STATIC_DRAW);
    for (const n of [0, 1]) {
      gl.enableVertexAttribArray(n);
      gl.vertexAttribPointer(n, 3, gl.FLOAT, false, 24, n * 12);
    }
    gl.bindVertexArray(null);
    this.bodies.push({ vao, n: at.length / 6, lo, hi });
  }

  draw(all, counted, more) {
    const { gl } = this;
    gl.useProgram(this.stone.p);
    gl.disable(gl.CULL_FACE);
    told(gl, this.stone, { ...all, ...more });
    for (const b of this.bodies) {
      if (!within(all.seen, b.lo, b.hi)) continue;
      gl.bindVertexArray(b.vao);
      gl.drawArrays(gl.TRIANGLES, 0, b.n);
      counted.draws++;
      counted.triangles += b.n / 3;
    }
    gl.bindVertexArray(null);
  }

  apart(wide, deep) {
    if (this.kept?.wide === wide && this.kept.deep === deep) return this.kept;
    const { gl } = this, one = (depth) => {
      const t = gl.createTexture();
      gl.bindTexture(gl.TEXTURE_2D, t);
      gl.texStorage2D(gl.TEXTURE_2D, 1, depth ? gl.DEPTH_COMPONENT24 : gl.RGBA8, wide, deep);
      for (const k of [gl.TEXTURE_MIN_FILTER, gl.TEXTURE_MAG_FILTER]) gl.texParameteri(gl.TEXTURE_2D, k, depth ? gl.NEAREST : gl.LINEAR);
      for (const k of [gl.TEXTURE_WRAP_S, gl.TEXTURE_WRAP_T]) gl.texParameteri(gl.TEXTURE_2D, k, gl.CLAMP_TO_EDGE);
      return t;
    }, into = (depth, colour) => {
      const f = gl.createFramebuffer();
      gl.bindFramebuffer(gl.FRAMEBUFFER, f);
      gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.DEPTH_ATTACHMENT, gl.TEXTURE_2D, depth, 0);
      if (colour) gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.COLOR_ATTACHMENT0, gl.TEXTURE_2D, colour, 0);
      return f;
    };
    for (const t of Object.values(this.kept?.pictures ?? {})) gl.deleteTexture(t);
    for (const f of this.kept?.frames ?? []) gl.deleteFramebuffer(f);
    const pictures = { rock: one(true), depth: one(true), mist: one(false) };
    return (this.kept = { wide, deep, pictures, frames: [into(pictures.rock), into(pictures.depth, pictures.mist)] });
  }

  pours(all, counted, more) {
    const { gl } = this, { width, height } = gl.canvas;
    if (!(more.much > 0.02) || !within(all.seen, lo_.map(Number), hi_.map(Number))) return;
    const { wide, deep, pictures, frames } = this.apart(Math.round(width * 0.34), Math.round(height * 0.34)), m = all.seen, w = Math.hypot(m[3], m[7], m[11]);
    gl.viewport(0, 0, wide, deep);
    gl.disable(gl.CULL_FACE);
    gl.bindFramebuffer(gl.FRAMEBUFFER, frames[0]);
    gl.clear(gl.DEPTH_BUFFER_BIT);
    gl.useProgram(this.outlined.p);
    told(gl, this.outlined, { seen: all.seen });
    for (const b of this.bodies) {
      if (!within(all.seen, b.lo, b.hi)) continue;
      gl.bindVertexArray(b.vao);
      gl.drawArrays(gl.TRIANGLES, 0, b.n);
    }
    gl.bindFramebuffer(gl.FRAMEBUFFER, frames[1]);
    gl.clearColor(0, 0, 0, 0);
    gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
    gl.enable(gl.CULL_FACE);
    gl.cullFace(gl.FRONT);
    gl.bindVertexArray(this.empty);
    gl.useProgram(this.pouring.p);
    const near = 0.07, far = 4200;
    told(gl, this.pouring, { ...all, ...more, behind: pictures.rock, depths: [((far + near) / (far - near)) * w, ((2 * far * near) / (far - near)) * w], moved: all.clock * 7 });
    gl.drawArrays(gl.TRIANGLES, 0, 36);
    gl.cullFace(gl.BACK);
    gl.disable(gl.CULL_FACE);
    gl.bindFramebuffer(gl.FRAMEBUFFER, null);
    gl.viewport(0, 0, width, height);
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.ONE, gl.ONE_MINUS_SRC_ALPHA);
    gl.depthMask(false);
    gl.useProgram(this.mistLaid.p);
    told(gl, this.mistLaid, { mistSeen: pictures.mist, mistDepth: pictures.depth, screen: [width, height] });
    gl.drawArrays(gl.TRIANGLES, 0, 3);
    gl.bindVertexArray(null);
    gl.depthMask(true);
    gl.disable(gl.BLEND);
    counted.draws += 3;
  }
}
