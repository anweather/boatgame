// The world under the sea of cloud (brief 334): the cloud's floor from beneath with the low sun coming in under its far edge and through its thin places, the sea with those pools of light on it, the peak's foot and the islands of the game's own maker (tools/walk-page/Wing), a harbour in a bay, and the raft that waits. Drawn alone once one is within the cloud, so nothing of the town above is laid then. One pass without a loop for sky and sea: it compiles at once anywhere.
import { linked, program, told, within } from './gl.js';
import { shared } from './shaders.js';

export const Sea = -1400, Base = -800;
const Lowest = -16, soft = (a, b, x) => ((x = Math.min(1, Math.max(0, (x - a) / (b - a)))), x * x * (3 - 2 * x)), mix = (a, b, t) => a + (b - a) * t;
const chance = (seed) => () => (seed = (seed * 16807) % 2147483647) / 2147483647;

const roof = `
uniform highp sampler2D billows;
uniform vec2 blown;
uniform vec4 wingAt;
float thickOf(vec2 p, float lod) {
  vec2 q = p + blown;
  float broad = textureLod(billows, q / 15500.0, max(lod - 3.8, 0.0)).b, heads = textureLod(billows, q / 4700.0, max(lod - 2.0, 0.0)).r;
  return clamp(0.62 * broad + 0.5 * heads * heads, 0.0, 1.0);
}
float poolAt(vec2 p) {
  vec2 up = p + sunWay.xz / max(sunWay.y, 0.12) * ${(Base - Sea).toFixed(1)};
  float t = thickOf(up, 0.0), rough = textureLod(billows, (up + blown) / 1240.0, 0.0).g;
  return smoothstep(0.35, 0.22, t + 0.12 * (rough - 0.5));
}
vec3 rimOf(vec3 way) {
  float toward = max(dot(normalize(way.xz + 1e-5), normalize(sunWay.xz)), 0.0);
  return mix(vec3(0.36, 0.44, 0.53), vec3(1.05, 0.72, 0.36), pow(toward, 5.0) * 0.8) * (0.8 + 0.35 * toward);
}
vec3 farOf(vec3 way) { return rimOf(way) * mix(1.0, 0.62, smoothstep(0.0, 0.16, abs(way.y))); }
vec3 misty(vec3 c, vec3 at) {
  vec3 to = at - eye;
  float away = length(to), much = 1.0 - exp(-max(away - 150.0, 0.0) / 15500.0);
  return mix(c, farOf(to / away) * 0.86, much);
}
vec3 ceiling(vec3 ray) {
  float t = (${Base.toFixed(1)} - eye.y) / max(ray.y, 0.0006);
  vec2 p = eye.xz + ray.xz * t;
  float lod = clamp(log2(max(t, 1.0) / 1800.0), 0.0, 7.0), a = thickOf(p, lod), lit = thickOf(p + normalize(sunWay.xz) * 420.0, lod), puff = textureLod(billows, (p + blown) / 1240.0, lod).g, fine = textureLod(billows, (p + blown) / 330.0, lod).a;
  float bag = 0.55 * puff + 0.2 * fine * smoothstep(3.0, 0.0, lod), dark = smoothstep(0.1, 0.85, a);
  vec3 c = mix(vec3(0.5, 0.55, 0.61), vec3(0.15, 0.18, 0.225), dark) * (0.74 + 0.5 * bag);
  c += rimOf(ray) * (0.16 + 0.5 * clamp((a - lit) * 2.2 + 0.18 * (bag - 0.3), 0.0, 0.5));
  float thin = smoothstep(0.35, 0.2, a + 0.12 * (puff - 0.5));
  c += vec3(0.85, 0.72, 0.5) * thin * (0.5 + 0.9 * pow(max(dot(ray, sunWay), 0.0), 6.0));
  float gone = 1.0 - exp(-t / 15000.0);
  c = mix(c, farOf(ray), gone);
  float slit = smoothstep(0.034, 0.006, ray.y);
  return mix(c, rimOf(ray) * (1.0 + 1.5 * pow(max(dot(normalize(ray.xz + 1e-5), normalize(sunWay.xz)), 0.0), 30.0)), slit * 0.85);
}
vec3 seaOf(vec3 ray, float t, vec3 bed, float shoal) {
  vec3 at = eye + ray * t;
  vec2 q = at.xz;
  float small = exp(-t / 240.0), middle = exp(-t / 1500.0), large = exp(-t / 7000.0), T = clock;
  vec2 w1 = vec2(0.57, 0.82), e = vec2(0.6, 0.0);
  vec2 s1 = q / 13.0 + w1 * T * 0.23 + 0.7 * noise(q / 40.0), s2 = q / 47.0 - vec2(0.3, 0.1) * T * 0.16, s3 = q / 160.0 + w1 * T * 0.02;
  vec2 bend = (vec2(noise(s1 + e), noise(s1 + e.yx + 9.0)) - vec2(noise(s1 - e), noise(s1 - e.yx + 9.0))) * 0.11 * middle + (vec2(noise(s2 + e), noise(s2 + e.yx + 5.0)) - vec2(noise(s2 - e), noise(s2 - e.yx + 5.0))) * 0.07 * large + (vec2(noise(s3), noise(s3 + 31.0)) - 0.5) * 0.05;
  bend += (vec2(noise(q * 1.3 + T * 0.7), noise(q * 1.3 + 40.0 - T * 0.6)) - 0.5) * 0.17 * small + (vec2(noise(q * 0.41 + T * 0.35), noise(q * 0.41 + 17.0 - T * 0.2)) - 0.5) * 0.13 * middle * exp(-t / 900.0);
  bend += ((vec2(noise(q * 3.7 + T * 1.1), noise(q * 3.7 + 23.0 - T)) - 0.5) * 0.2 + (vec2(noise(q * 0.8 - T * 0.5), noise(q * 0.8 + 51.0 + T * 0.4)) - 0.5) * 0.22) * exp(-t / 28.0);
  bend *= 1.0 - 0.45 * shoal;
  vec3 n = normalize(vec3(bend.x, 1.0, bend.y)), off = reflect(ray, n);
  off.y = max(off.y, 0.012);
  off = normalize(off);
  float glance = 0.03 + 0.97 * pow(1.0 - clamp(dot(-ray, n), 0.0, 1.0), 5.0) * mix(0.5, 1.0, middle), pool = poolAt(q);
  vec3 deep = bed * (0.8 + 0.5 * noise(q / 900.0)) + vec3(0.03, 0.12, 0.13) * pool, up = mix(vec3(0.27, 0.32, 0.39), rimOf(off), smoothstep(0.4, 0.02, off.y));
  vec3 seen_ = mix(deep, up, glance);
  float toward = max(dot(off, normalize(vec3(sunWay.x, 0.07, sunWay.z))), 0.0);
  seen_ += vec3(1.0, 0.68, 0.34) * (pow(toward, 90.0) * 0.8 + pow(toward, 14.0) * 0.1) + vec3(1.0, 0.8, 0.5) * pool * (0.1 + 0.6 * pow(max(dot(off, sunWay), 0.0), 30.0));
  vec2 along = vec2(dot(q, w1), dot(q, vec2(w1.y, -w1.x)));
  float gusts = smoothstep(0.45, 0.8, noise(q / 210.0 + T * 0.01)), caps = smoothstep(0.86, 0.95, noise(vec2(along.x / 1.9 - T * 0.5, along.y / 6.5)) * 0.55 + noise(vec2(along.x / 7.0 - T * 0.16, along.y / 19.0)) * 0.55) * exp(-t / 1100.0) * smoothstep(5.0, 30.0, t) * (0.25 + 0.75 * gusts) * (1.0 - shoal);
  vec2 off_ = q - wingAt.xy, own_ = vec2(dot(off_, vec2(cos(wingAt.w), -sin(wingAt.w))) / (4.2 + 0.35 * wingAt.z), dot(off_, vec2(sin(wingAt.w), cos(wingAt.w))) / (1.6 + 0.35 * wingAt.z));
  seen_ *= 1.0 - 0.62 * exp(-dot(own_, own_)) * smoothstep(34.0, 2.0, wingAt.z);
  return misty(mix(seen_, vec3(0.6, 0.66, 0.7), caps * 0.7), at);
}
vec3 ambient(vec3 n) { return vec3(0.25, 0.3, 0.36) * (0.72 + 0.28 * n.y) + rimOf(n) * 0.16 * clamp(1.0 - abs(n.y), 0.0, 1.0); }`;

const heavens = {
  vert: `
uniform mat4 back;
out vec3 way;
void main() {
  vec2 p = vec2(float((gl_VertexID << 1) & 2), float(gl_VertexID & 2)) * 2.0 - 1.0;
  way = back[0].xyz * p.x + back[1].xyz * p.y + back[3].xyz;
  gl_Position = vec4(p, 1.0, 1.0);
}`,
  frag: `${shared.air}${roof}
in vec3 way;
out vec4 colour;
void main() {
  vec3 ray = normalize(way);
  if (ray.y > 0.0) {
    colour = toned(ceiling(ray));
    return;
  }
  float t = (eye.y - (${Sea.toFixed(1)})) / max(-ray.y, 1e-4);
  colour = toned(seaOf(ray, t, vec3(0.012, 0.052, 0.075), 0.0));
}`,
};

const land = {
  vert: `uniform mat4 seen;
uniform vec3 middle;
layout(location=0) in vec3 place;
layout(location=1) in vec4 tint;
layout(location=2) in vec4 facing;
out vec3 at, own, normal;
void main() {
  at = place + middle;
  own = tint.rgb * tint.rgb;
  normal = facing.xyz;
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${shared.air}${roof}
in vec3 at, own, normal;
out vec4 colour;
void main() {
  float high = at.y - (${Sea.toFixed(1)}), far = length(at - eye);
  if (high < ${(Lowest + 1).toFixed(1)}) discard;
  vec3 n = normalize(normal);
  float green = smoothstep(0.0, 0.05, own.g - max(own.r, own.b) * 0.94), close_ = exp(-far / 700.0), mid = exp(-far / 3200.0);
  vec2 q = at.xz;
  float crowns = noise(q / 7.0) * 0.6 + noise(q / 3.1) * 0.4, stands = noise(q / 34.0);
  vec2 e = vec2(1.2, 0.0);
  vec2 lean = vec2(noise((q + e) / 7.0) - noise((q - e) / 7.0), noise((q + e.yx) / 7.0) - noise((q - e.yx) / 7.0));
  n = normalize(n - vec3(lean.x, 0.0, lean.y) * 1.5 * green * mid);
  vec3 c = own * mix(1.0, 0.45 + 1.05 * crowns * (0.6 + 0.8 * stands), max(green, 0.25) * max(mid, 0.25));
  float strata = noise(vec2((q.x + q.y) / 21.0, at.y / 3.2 + noise(q / 26.0) * 3.0)), crack = noise(vec2((q.x - q.y) / 3.5, (q.x + q.y) / 3.5 + at.y / 9.0));
  c *= mix(1.0, (0.62 + 0.55 * strata) * (0.72 + 0.5 * crack), (1.0 - green) * smoothstep(5.0, 30.0, high) * max(mid, 0.2));
  vec3 lit_ = ambient(n) * (0.72 + 0.4 * n.y) + vec3(0.95, 0.66, 0.36) * clamp(dot(n, normalize(vec3(sunWay.x, 0.16, sunWay.z))), 0.0, 1.0) * 0.34;
  float pool = poolAt(q);
  lit_ += vec3(1.5, 1.1, 0.62) * pool * clamp(dot(n, sunWay) * 0.8 + 0.2, 0.0, 1.0);
  c *= lit_ * 1.25;
  vec3 ray = normalize(at - eye);
  if (high < 0.35) {
    float depth = max(0.0, 0.35 - high), t = min((eye.y - (${Sea.toFixed(1)})) / max(-ray.y, 1e-4), far);
    vec3 thick = exp(-depth * vec3(0.6, 0.19, 0.17)), bed = mix(vec3(0.012, 0.052, 0.075), c * vec3(0.55, 0.8, 0.75) + vec3(0.015, 0.06, 0.06), thick);
    float wash = high + 0.45 * sin(clock * 0.8 + noise(q / 23.0) * 9.0 + high * 1.5), foam = smoothstep(0.5, 0.0, abs(wash + 0.55)) * smoothstep(0.3, 0.6, noise(q / 2.2 + clock * 0.2));
    c = mix(seaOf(ray, t, bed, thick.g), vec3(0.7, 0.75, 0.77), foam * 0.8 * exp(-far / 6000.0));
  } else c = misty(c, at);
  float up = smoothstep(${(Base - 110).toFixed(1)}, ${(Base - 25).toFixed(1)}, at.y + 60.0 * (noise(q / 60.0 + clock * 0.02) - 0.5));
  if (at.y > ${(Base + 40).toFixed(1)}) discard;
  if (up > 0.0) c = mix(c, ceiling(normalize(vec3(ray.x, max(ray.y, 0.004), ray.z))), up);
  colour = toned(c);
}`,
};

const thing = {
  vert: `uniform mat4 seen;
uniform vec4 moved;
uniform vec2 rocks;
layout(location=0) in vec3 place;
layout(location=1) in vec4 tint;
layout(location=2) in vec4 facing;
layout(location=3) in vec4 stand;
out vec3 at, own, normal;
void main() {
  vec3 p = place * (stand.w == 0.0 ? 1.0 : stand.w);
  p.y += p.x * rocks.x + p.z * rocks.y;
  float s = sin(moved.w), c = cos(moved.w);
  at = vec3(p.x * c + p.z * s, p.y, p.z * c - p.x * s) + moved.xyz + stand.xyz;
  own = tint.rgb * tint.rgb * (stand.w == 0.0 ? 1.0 : 0.75 + 0.5 * fract(stand.x * 7.31));
  normal = vec3(facing.x * c + facing.z * s, facing.y, facing.z * c - facing.x * s);
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${shared.air}${roof}
in vec3 at, own, normal;
out vec4 colour;
void main() {
  if (at.y < ${(Sea - 0.25).toFixed(2)}) discard;
  vec3 n = normalize(normal);
  if (dot(n, eye - at) < 0.0) n = -n;
  float grain = 0.8 + 0.4 * noise(vec2(at.x * 1.7 + at.z * 1.1, at.y * 5.0));
  vec3 c = own * grain * (ambient(n) + vec3(0.95, 0.66, 0.36) * clamp(dot(n, normalize(vec3(sunWay.x, 0.16, sunWay.z))), 0.0, 1.0) * 0.45 + vec3(1.3, 0.95, 0.55) * poolAt(at.xz) * 0.5) * 1.25;
  if (own.r > 0.8 && own.b < 0.3) c = vec3(1.6, 0.85, 0.32);
  colour = toned(misty(c, at));
}`,
};

class Shapes {
  constructor() {
    Object.assign(this, { at: [], tint: [], facing: [] });
  }

  tri(a, b, c, own) {
    const u = b.map((v, i) => v - a[i]), v = c.map((w, i) => w - a[i]), n = [u[1] * v[2] - u[2] * v[1], u[2] * v[0] - u[0] * v[2], u[0] * v[1] - u[1] * v[0]], l = Math.hypot(...n) || 1;
    for (const p of [a, b, c]) {
      this.at.push(...p);
      this.tint.push(...own.map((o) => Math.round(Math.sqrt(o) * 255)), 255);
      this.facing.push(...n.map((o) => Math.round((o / l) * 127)), 0);
    }
  }

  quad(a, b, c, d, own) {
    this.tri(a, b, c, own);
    this.tri(a, c, d, own);
  }

  box([x, y, z], [w, h, d], own, turn = 0) {
    const s = Math.sin(turn), c = Math.cos(turn), P = (i, j, k) => [x + ((i * w) / 2) * c + ((k * d) / 2) * s, y + (j * h) / 2, z + ((k * d) / 2) * c - ((i * w) / 2) * s];
    for (const [a, b, e, f] of [[[-1, 1, -1], [-1, 1, 1], [1, 1, 1], [1, 1, -1]], [[-1, -1, -1], [1, -1, -1], [1, -1, 1], [-1, -1, 1]], [[-1, -1, 1], [1, -1, 1], [1, 1, 1], [-1, 1, 1]], [[1, -1, -1], [-1, -1, -1], [-1, 1, -1], [1, 1, -1]], [[1, -1, 1], [1, -1, -1], [1, 1, -1], [1, 1, 1]], [[-1, -1, -1], [-1, -1, 1], [-1, 1, 1], [-1, 1, -1]]]) this.quad(P(...a), P(...b), P(...e), P(...f), own);
  }

  tube(a, b, r, own, sides = 6, r2 = r) {
    const f = b.map((v, i) => v - a[i]), l = Math.hypot(...f) || 1, d = f.map((v) => v / l), o = Math.abs(d[1]) > 0.9 ? [1, 0, 0] : [0, 1, 0], u0 = [d[1] * o[2] - d[2] * o[1], d[2] * o[0] - d[0] * o[2], d[0] * o[1] - d[1] * o[0]], m = Math.hypot(...u0), u = u0.map((v) => v / m), v = [d[1] * u[2] - d[2] * u[1], d[2] * u[0] - d[0] * u[2], d[0] * u[1] - d[1] * u[0]];
    const P = (k, q, w) => q.map((c, i) => c + (u[i] * Math.cos((k / sides) * 6.2832) + v[i] * Math.sin((k / sides) * 6.2832)) * w);
    for (let k = 0; k < sides; k++) this.quad(P(k, a, r), P(k + 1, a, r), P(k + 1, b, r2), P(k, b, r2), own);
  }

  house([x, y, z], [w, h, d], turn, wall, roof_) {
    const s = Math.sin(turn), c = Math.cos(turn), P = (i, j, k) => [x + i * c + k * s, y + j, z + k * c - i * s], up = d * 0.42, e = 0.55;
    this.box([x, y + h / 2 - 1.5, z], [w, h + 3, d], wall, turn);
    for (const k of [-1, 1]) {
      this.quad(P(-w / 2 - e, h - 0.25, k * (d / 2 + e)), P(w / 2 + e, h - 0.25, k * (d / 2 + e)), P(w / 2 + e, h + up, 0), P(-w / 2 - e, h + up, 0), roof_);
      this.tri(P((k * w) / 2, h, -d / 2), P((k * w) / 2, h, d / 2), P((k * w) / 2, h + up - 0.2, 0), wall);
    }
    for (let i = -1; i < 2; i++) for (const k of [-1, 1]) this.box(P((i * w) / 3.2, h * 0.52, k * (d / 2 + 0.02)), [0.7, 0.8, 0.06], [0.95, 0.6, 0.12], turn);
  }
}

function harbour(b, [bx, bz]) {
  const s = new Shapes(), roofs = [], U = chance(41), Slate = [0.07, 0.075, 0.085], Walls = [[0.24, 0.21, 0.17], [0.3, 0.27, 0.22], [0.16, 0.13, 0.1]], Board = [0.17, 0.14, 0.11], Stone = [0.17, 0.16, 0.145];
  const [qx, qz] = [bx + 105, bz];
  s.box([qx + 24, 0.4, qz], [62, 3.4, 11], Stone);
  s.box([qx - 12, 1.45, qz - 1], [26, 0.25, 3.2], Board);
  for (let k = 0; k < 7; k++) for (const side of [-1, 1]) s.tube([qx - 24 + k * 4, -4, qz - 1 + side * 1.5], [qx - 24 + k * 4, 2.3 + 0.5 * U(), qz - 1 + side * 1.5], 0.16, Board);
  const spots = [[55, -44, 0.55], [63, -23, 0.18], [58, 19, -0.3], [66, 41, -0.7], [79, -36, 0.9], [90, -11, -0.15], [80, 9, 0.35], [87, 29, -0.5], [112, -27, 0.3], [103, 4, -0.4], [111, 21, 0.2]];
  for (const [dx, dz, turn] of spots) {
    const x = qx + dx, z = qz + dz, y = Math.max(2.2, b.high(x, z)), w = 8.5 + 4 * U(), d = 6.5 + 2 * U(), h = 3.6 + 2.6 * U();
    s.house([x, y, z], [w, h, d], turn + Math.PI / 2, Walls[Math.floor(U() * 3)], Slate);
    roofs.push([x, z, d / 2 + 0.6, w / 2 + 0.6, y + h, d * 0.42]);
    s.tube([x + 1.5, y + h, z + 1], [x + 1.5, y + h + d * 0.42 + 1.1, z + 1], 0.35, Stone, 5);
  }
  s.tube([qx + 124, 3, qz - 44], [160, Base - Sea + 60, 70], 0.16, [0.3, 0.24, 0.15], 4);
  s.box([qx + 122, 4.6, qz - 44], [5, 5, 5], Board);
  for (const [dx, dz, turn, long] of [[-30, 10, 0.3, 6], [-8, -12, 1.2, 5], [20, 14, 0.1, 5.5]]) boat(s, qx + dx, qz + dz, turn, long);
  return { s, roofs };
}

function boat(s, x, z, turn, long) {
  const a = Math.sin(turn), c = Math.cos(turn), P = (i, y, k) => [x + i * c + k * a, y, z + k * c - i * a], Hull = [0.13, 0.1, 0.075], row = [[-0.5, 0.45], [-0.25, 0.85], [0.1, 0.9], [0.36, 0.55], [0.52, 0.03]];
  for (let k = 0; k + 1 < row.length; k++) for (const side of [-1, 1]) {
    const [[u, w], [v, m]] = [row[k], row[k + 1]];
    s.quad(P(side * w, 0.6, u * long), P(side * m, 0.6 + (k === 3 ? 0.25 : 0), v * long), P(side * m * 0.5, -0.3, v * long), P(side * w * 0.5, -0.3, u * long), Hull);
    s.quad(P(0, 0.12, u * long), P(0, 0.12, v * long), P(side * m * 0.8, 0.12, v * long), P(side * w * 0.8, 0.12, u * long), [0.2, 0.16, 0.12]);
  }
  s.tube(P(0, 0.1, 0.1 * long), P(0, 4.2, 0.1 * long), 0.06, [0.24, 0.18, 0.11], 5);
}

function raft() {
  const s = new Shapes(), Log = [0.25, 0.185, 0.12], Pale = [0.34, 0.26, 0.17], Cloth_ = [0.55, 0.49, 0.38], U = chance(9);
  for (let k = 0; k < 9; k++) {
    const x = -2 + k * 0.5, more = 0.5 * U();
    s.tube([x, 0.05, -3 - more], [x, 0.05, 3 + 0.5 * U()], 0.25, k % 3 ? Log : Pale, 8);
  }
  for (const z of [-2.3, 0, 2.3]) s.tube([-2.4, 0.35, z], [2.4, 0.35, z], 0.1, Pale, 6);
  s.tube([0, 0.2, 0.9], [0, 6.2, 0.9], 0.1, Pale, 7, 0.06);
  s.tube([-2, 5.4, 1], [2, 5.4, 1], 0.06, Pale, 6);
  s.tube([-1.8, 5.1, 1], [1.85, 5.15, 1], 0.17, Cloth_, 7);
  for (const [x, z] of [[-2.2, -2.8], [2.2, -2.8], [0, 3.1]]) s.tube([0, 6.1, 0.9], [x, 0.3, z], 0.018, [0.3, 0.25, 0.17], 3);
  for (let k = 0; k < 7; k++) {
    const at = (n) => [0.1 + n * 0.42, 6.05 - 0.05 * n * n * 0.6 + 0.1 * Math.sin(n * 1.3), 0.9 + 0.16 * Math.sin(n * 1.1)], h = 0.3 - 0.03 * k, [a, b] = [at(k), at(k + 1)];
    s.quad([a[0], a[1] + h, a[2]], [b[0], b[1] + h - 0.03, b[2]], [b[0], b[1] - h + 0.03, b[2]], [a[0], a[1] - h, a[2]], [0.03, 0.08, 0.4]);
  }
  s.box([-1.3, 0.62, -1.6], [0.9, 0.55, 0.65], [0.2, 0.13, 0.08], 0.1);
  s.tube([1.4, 0.3, -1.9], [1.4, 0.95, -1.9], 0.3, [0.22, 0.15, 0.09], 9);
  s.tube([0.3, 0.75, -3.4], [0.5, 1.3, -1.5], 0.045, Pale, 5);
  return s;
}

function tree() {
  const s = new Shapes(), U = chance(77), Leaf = [0.05, 0.085, 0.03];
  s.tube([0, -1, 0], [0, 4, 0], 0.28, [0.1, 0.075, 0.05], 5, 0.15);
  for (const [y, r, h] of [[2.6, 2.5, 3.6], [4.8, 2, 3.4], [7, 1.3, 3.2]]) {
    const rim = Array.from({ length: 7 }, (_, k) => [Math.cos(k * 0.8976 + y) * r * (0.75 + 0.5 * U()), y - 0.5 * U(), Math.sin(k * 0.8976 + y) * r * (0.75 + 0.5 * U())]);
    rim.forEach((p, k) => s.tri(p, [0.2 * U(), y + h, 0], rim[(k + 1) % 7], Leaf.map((v) => v * (0.8 + 0.5 * U()))));
  }
  return s;
}

function plume() {
  const s = new Shapes();
  for (let k = 0; k < 28; k++) s.quad([-1, k / 28, 0], [1, k / 28, 0], [1, (k + 1) / 28, 0], [-1, (k + 1) / 28, 0], [0.5, 0.5, 0.5]);
  return s;
}

const smoke = {
  vert: `uniform mat4 seen;
uniform vec3 from, across;
uniform float clock;
uniform vec2 leans;
layout(location=0) in vec3 place;
out vec3 at;
out vec2 on;
void main() {
  float up = place.y * 560.0, own = fract(from.x * 0.137) * 6.28;
  at = from + across * (place.x * (4.0 + 78.0 * place.y) + 26.0 * place.y * sin(place.y * 8.0 + own - clock * 0.09) + 9.0 * place.y * sin(place.y * 23.0 - clock * 0.21 + own * 2.0)) + vec3(leans.x, 0.0, leans.y) * up * (0.08 + 0.5 * place.y) * (0.7 + 0.12 * own) + vec3(0.0, up, 0.0);
  on = place.xy;
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${shared.air}${roof}
in vec3 at;
in vec2 on;
out vec4 colour;
void main() {
  float n = noise(vec2(on.x * 1.6, on.y * 13.0 - clock * 0.22)) * 0.6 + noise(vec2(on.x * 3.5 + 7.0, on.y * 31.0 - clock * 0.4)) * 0.4, side = max(0.0, 1.0 - abs(on.x + 0.5 * (noise(vec2(on.y * 7.0 - clock * 0.15, 3.0)) - 0.5)));
  colour = vec4(toned(misty(mix(vec3(0.6, 0.62, 0.64), vec3(0.4, 0.44, 0.49), on.y), at)).rgb, side * smoothstep(0.2, 0.62, n) * 0.8 * smoothstep(1.0, 0.5, on.y) * smoothstep(0.0, 0.03, on.y) * smoothstep(90.0, 420.0, length(at - eye)));
}`,
};

export const belowSources = [heavens, land, thing, smoke];

export class Below {
  constructor(gl, { isles, bay, bytes }, small) {
    Object.assign(this, { gl, small, isles: [], bay, s: linked(gl, program(gl, heavens)), land: linked(gl, program(gl, land)), thing: linked(gl, program(gl, thing)), puffs: linked(gl, program(gl, smoke)), empty: gl.createVertexArray(), kept: [] });
    isles.forEach((o, n) => this.isles.push(this.isle(o, bytes[n])));
    const { s, roofs } = harbour(this, bay);
    this.roofs = roofs;
    this.harbour = this.laid(s);
    this.raft = this.laid(raft());
    this.trees = this.laid(tree(), []);
    this.smoke = this.laid(plume());
  }

  isle({ x, z, half, wide, step }, b) {
    const n = wide * wide, heights = new Float32Array(n), at = new Float32Array(n * 3), more = new Uint8Array(n * 8), thin = this.small && wide > 200 ? 2 : 1;
    for (let k = 0; k < n; k++) heights[k] = (b[k] + 256 * b[n + k]) / 16 - 40;
    const facing = new Int8Array(more.buffer);
    let most = 0;
    for (let j = 0, k = 0; j < wide; j++)
      for (let i = 0; i < wide; i++, k++) {
        const h = heights[k], dx = (heights[j * wide + Math.min(wide - 1, i + 1)] - heights[j * wide + Math.max(0, i - 1)]) / (2 * step), dz = (heights[Math.min(wide - 1, j + 1) * wide + i] - heights[Math.max(0, j - 1) * wide + i]) / (2 * step), l = Math.hypot(dx, 1, dz);
        at.set([-half + i * step, Math.max(h, Lowest), -half + j * step], k * 3);
        more.set([b[2 * n + k], b[3 * n + k], b[4 * n + k], 255], k * 8);
        facing.set([(-dx / l) * 127, 127 / l, (-dz / l) * 127, 0], k * 8 + 4);
        most = Math.max(most, h);
      }
    const tri = [];
    for (let j = 0; j + thin < wide; j += thin)
      for (let i = 0; i + thin < wide; i += thin) {
        const k = j * wide + i, q = [k, k + thin, k + thin * wide, k + thin * wide + thin];
        if (q.every((v) => heights[v] <= Lowest)) continue;
        tri.push(q[0], q[2], q[1], q[1], q[2], q[3]);
      }
    const { gl } = this, vao = gl.createVertexArray(), put = (data, kind = gl.ARRAY_BUFFER) => {
      const buffer = gl.createBuffer();
      gl.bindBuffer(kind, buffer);
      gl.bufferData(kind, data, gl.STATIC_DRAW);
      this.kept.push(buffer);
    };
    gl.bindVertexArray(vao);
    put(at);
    gl.enableVertexAttribArray(0);
    gl.vertexAttribPointer(0, 3, gl.FLOAT, false, 0, 0);
    put(more);
    gl.enableVertexAttribArray(1);
    gl.vertexAttribPointer(1, 4, gl.UNSIGNED_BYTE, true, 8, 0);
    gl.enableVertexAttribArray(2);
    gl.vertexAttribPointer(2, 4, gl.BYTE, true, 8, 4);
    put(new Uint32Array(tri), gl.ELEMENT_ARRAY_BUFFER);
    gl.bindVertexArray(null);
    return { x, z, half, wide, step, heights, tints: more, vao, count: tri.length, lo: [x - half, Sea + Lowest, z - half], hi: [x + half, Sea + most, z + half] };
  }

  laid(shapes, stands = null) {
    let placed = null;
    const { gl } = this, vao = gl.createVertexArray(), put = (data) => {
      const buffer = gl.createBuffer();
      gl.bindBuffer(gl.ARRAY_BUFFER, buffer);
      gl.bufferData(gl.ARRAY_BUFFER, data, gl.STATIC_DRAW);
      this.kept.push(buffer);
    };
    gl.bindVertexArray(vao);
    [[new Float32Array(shapes.at), 3, gl.FLOAT, false], [new Uint8Array(shapes.tint), 4, gl.UNSIGNED_BYTE, true], [new Int8Array(shapes.facing), 4, gl.BYTE, true]].forEach(([data, size, type, unit], i) => {
      put(data);
      gl.enableVertexAttribArray(i);
      gl.vertexAttribPointer(i, size, type, unit, 0, 0);
    });
    if (stands) {
      put(new Float32Array(stands));
      placed = this.kept.at(-1);
      gl.enableVertexAttribArray(3);
      gl.vertexAttribPointer(3, 4, gl.FLOAT, false, 0, 0);
      gl.vertexAttribDivisor(3, 1);
    }
    gl.bindVertexArray(null);
    return { vao, n: shapes.at.length / 3, many: stands ? stands.length / 4 : 0, placed };
  }

  stands(x0, z0) {
    const out = [], apart = this.small ? 14 : 9, reach = this.small ? 330 : 620, [bx, bz] = this.bay, own = (i, j, n) => {
      const v = Math.sin(i * 127.1 + j * 311.7 + n * 74.7) * 43758.5453;
      return v - Math.floor(v);
    };
    for (let i = Math.floor((x0 - reach) / apart); i * apart < x0 + reach; i++)
      for (let j = Math.floor((z0 - reach) / apart); j * apart < z0 + reach; j++) {
        const x = (i + own(i, j, 1)) * apart, z = (j + own(i, j, 2)) * apart, far = Math.hypot(x - x0, z - z0);
        if (far > reach || (far > reach * 0.45 && own(i, j, 3) < (far / reach - 0.45) * 1.7) || Math.hypot(x - bx - 185, z - bz) < 74) continue;
        const h = this.high(x, z);
        if (h < 4 || h > Base - Sea - 60 || !this.wooded(x, z)) continue;
        out.push(x, Sea + h - 0.4, z, (0.75 + 0.8 * own(i, j, 4)) * (far > reach * 0.45 ? 1.25 : 1));
      }
    return out;
  }

  plants(eye) {
    if (eye[1] > Sea + 520) return;
    if (this.planted && Math.hypot(eye[0] - this.planted[0], eye[2] - this.planted[1]) < 90) return;
    this.planted = [eye[0], eye[2]];
    const out = this.stands(eye[0], eye[2]), { gl } = this;
    this.trees.many = out.length / 4;
    gl.bindBuffer(gl.ARRAY_BUFFER, this.trees.placed);
    gl.bufferData(gl.ARRAY_BUFFER, new Float32Array(out), gl.DYNAMIC_DRAW);
  }

  over(x, z) {
    for (const o of this.isles) if (Math.abs(x - o.x) < o.half && Math.abs(z - o.z) < o.half) return o;
    return null;
  }

  high(x, z) {
    const o = this.over(x, z);
    if (!o) return -40;
    const u = Math.min(o.wide - 1.001, (x - o.x + o.half) / o.step), v = Math.min(o.wide - 1.001, (z - o.z + o.half) / o.step), i = Math.floor(u), j = Math.floor(v), a = u - i, b = v - j, H = (p, q) => o.heights[q * o.wide + p];
    return mix(mix(H(i, j), H(i + 1, j), a), mix(H(i, j + 1), H(i + 1, j + 1), a), b);
  }

  wooded(x, z) {
    const o = this.over(x, z);
    if (!o) return false;
    const i = Math.min(o.wide - 1, Math.round((x - o.x + o.half) / o.step)), j = Math.min(o.wide - 1, Math.round((z - o.z + o.half) / o.step)), k = (j * o.wide + i) * 8, [r, g, b] = [o.tints[k] ** 2, o.tints[k + 1] ** 2, o.tints[k + 2] ** 2];
    return o.heights[j * o.wide + i] > 3.6 && g > r * 1.12 && g > b * 1.2 && g < 26000;
  }

  roof(x, z) {
    for (const [rx, rz, wx, wz, y, up] of this.roofs ?? []) {
      const dx = Math.abs(x - rx), dz = Math.abs(z - rz);
      if (dx < wx && dz < wz) return y + up * (1 - dx / wx);
    }
    return -99;
  }

  light(h) {
    Object.assign(h, { high: [0.2, 0.245, 0.3], low: [0.38, 0.43, 0.49], glow: [0.5, 0.32, 0.14], mean: [0.27, 0.31, 0.36], rise: [0.06, 0.07, 0.08], bend: [0, 0, 0], haze: [15500, 150], sunLight: [0.34, 0.24, 0.14], clouds: [0, ...h.clouds.slice(1)] });
    return h;
  }

  draw(all, peak, counted, wing) {
    const { gl } = this, more = { ...all, billows: peak.clouds.picture, blown: peak.clouds.blown(all.clock), wingAt: [wing.w.at.x, wing.w.at.z, wing.swum || wing.w.stage === 3 ? 99 : Math.max(0, wing.w.at.y - 1 - Sea), wing.w.heading] };
    this.plants(all.eye);
    gl.enable(gl.DEPTH_TEST);
    gl.disable(gl.CULL_FACE);
    gl.disable(gl.BLEND);
    gl.useProgram(this.land.p);
    told(gl, this.land, more);
    for (const o of this.isles) {
      if (!within(all.seen, o.lo, o.hi)) continue;
      told(gl, this.land, { middle: [o.x, Sea, o.z] });
      gl.bindVertexArray(o.vao);
      gl.drawElements(gl.TRIANGLES, o.count, gl.UNSIGNED_INT, 0);
      counted.draws++;
      counted.triangles += o.count / 3;
    }
    gl.useProgram(this.thing.p);
    told(gl, this.thing, { ...more, moved: [0, Sea, 0, 0], rocks: [0, 0] });
    gl.vertexAttrib4f(3, 0, 0, 0, 0);
    gl.bindVertexArray(this.harbour.vao);
    gl.drawArrays(gl.TRIANGLES, 0, this.harbour.n);
    const { at, yaw } = wing.raft, t = wing.clock;
    told(gl, this.thing, { moved: [at[0], Sea + 0.12 + wing.heave(at[0], at[1], 0.8), at[1], yaw], rocks: [0.022 * Math.sin(t * 1.3), 0.02 * Math.sin(t * 0.9 + 1)] });
    gl.bindVertexArray(this.raft.vao);
    gl.drawArrays(gl.TRIANGLES, 0, this.raft.n);
    told(gl, this.thing, { moved: [0, 0, 0, 0], rocks: [0, 0] });
    gl.bindVertexArray(this.trees.vao);
    gl.drawArraysInstanced(gl.TRIANGLES, 0, this.trees.n, this.trees.many);
    counted.draws += 3;
    counted.triangles += (this.harbour.n + this.raft.n + this.trees.n * this.trees.many) / 3;
    gl.useProgram(this.s.p);
    told(gl, this.s, more);
    gl.bindVertexArray(this.empty);
    gl.drawArrays(gl.TRIANGLES, 0, 3);
    counted.draws++;
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
    gl.depthMask(false);
    gl.useProgram(this.puffs.p);
    gl.bindVertexArray(this.smoke.vao);
    const [bx, bz] = this.bay, dx = all.eye[0] - bx - 170, dz = all.eye[2] - bz, l = Math.hypot(dx, dz) || 1;
    told(gl, this.puffs, { ...more, across: [dz / l, 0, -dx / l], leans: [0.5, 0.75] });
    for (const [x, z] of [[168, -22], [163, 20], [208, 5]]) {
      told(gl, this.puffs, { from: [bx + x, Sea + 8, bz + z] });
      gl.drawArrays(gl.TRIANGLES, 0, this.smoke.n);
    }
    gl.depthMask(true);
    gl.disable(gl.BLEND);
  }

  gone() {
    for (const b of this.kept) this.gl.deleteBuffer(b);
    for (const s of [this.s, this.land, this.thing, this.puffs]) this.gl.deleteProgram(s.p);
  }
}
