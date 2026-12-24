// The few shapes the three rumours need that no place of the page has: corners laid by hand (tubes, turned things, leaves, sheets), and one lit drawing for all of them, by the page's own air and light, with the torch in one's hand as a light of its own.
import { linked, program, told } from './gl.js';
import { shared } from './shaders.js';

const Floats = 11;
export const sub = (a, b) => a.map((v, k) => v - b[k]), add = (a, b, by = 1) => a.map((v, k) => v + b[k] * by), cross = (a, b) => [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]];
export const unit = (a) => {
  const l = Math.hypot(...a) || 1;
  return a.map((v) => v / l);
};
export const soft = (u) => (u <= 0 ? 0 : u >= 1 ? 1 : u * u * (3 - 2 * u)), mix = (a, b, u) => a + (b - a) * u;
export function scatter(seed) {
  let s = seed >>> 0;
  return () => {
    s = (s + 0x6d2b79f5) >>> 0;
    let t = Math.imul(s ^ (s >>> 15), s | 1);
    t ^= t + Math.imul(t ^ (t >>> 7), t | 61);
    return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
  };
}
const grain = (x, y, z) => {
  let h = Math.imul(x, 374761393) ^ Math.imul(y, 668265263) ^ Math.imul(z, 1274126177);
  h = Math.imul(h ^ (h >>> 13), 1103515245);
  return ((h ^ (h >>> 16)) >>> 0) / 4294967296;
};
export function noise(x, y, z = 0) {
  const i = Math.floor(x), j = Math.floor(y), k = Math.floor(z), u = soft(x - i), v = soft(y - j), w = soft(z - k), at = (c) => mix(mix(grain(i, j, k + c), grain(i + 1, j, k + c), u), mix(grain(i, j + 1, k + c), grain(i + 1, j + 1, k + c), u), v);
  return mix(at(0), at(1), w) * 2 - 1;
}
export function rough(x, y, z, turns = 4) {
  let sum = 0, share = 0.5;
  for (let n = 0; n < turns; n++, share *= 0.5) {
    sum += share * noise(x, y, z);
    [x, y, z] = [x * 2.03 + 11.3, y * 2.03 + 5.1, z * 2.03 + 7.7];
  }
  return sum;
}

export class Shape {
  constructor() {
    Object.assign(this, { at: [], tint: [], more: [], tri: [] });
  }

  point(p, colour, open = 1, sun = 1) {
    this.at.push(...p);
    this.tint.push(...colour);
    this.more.push(open, sun);
    return this.at.length / 3 - 1;
  }

  sheet(rows, across, of, keeps = () => true, closed = false) {
    const first = this.at.length / 3;
    for (let j = 0; j <= rows; j++) for (let i = 0; i <= across; i++) {
      const { p, colour, open, sun } = of(i, j);
      this.point(p, colour, open, sun);
    }
    for (let j = 0; j < rows; j++) for (let i = 0; i < across; i++) {
      if (!keeps(i, j)) continue;
      const a = first + j * (across + 1) + i, b = a + 1, c = a + across + 1, d = c + 1;
      this.tri.push(a, c, b, b, c, d);
    }
    if (closed) (this.seams ??= []).push([first, rows, across]);
  }

  tube(line, round, colour, sides = 6, open = 1) {
    let side = null;
    this.sheet(line.length - 1, sides, (i, j) => {
      const way = unit(sub(line[Math.min(line.length - 1, j + 1)], line[Math.max(0, j - 1)]));
      if (i === 0) side = unit(cross(way, side ? cross(side, way) : Math.abs(way[1]) > 0.9 ? [1, 0, 0] : [0, 1, 0]));
      const other = cross(way, side), a = (i / sides) * Math.PI * 2, r = typeof round === 'function' ? round(j / (line.length - 1), a) : round;
      return { p: line[j].map((v, k) => v + (side[k] * Math.cos(a) + other[k] * Math.sin(a)) * r), colour: typeof colour === 'function' ? colour(j / (line.length - 1), a) : colour, open };
    }, undefined, true);
  }

  turned(foot, profile, colour, sides = 14, open = 1) {
    this.sheet(profile.length - 1, sides, (i, j) => {
      const a = (i / sides) * Math.PI * 2, [r, y] = profile[j];
      return { p: [foot[0] + Math.cos(a) * r, foot[1] + y, foot[2] + Math.sin(a) * r], colour: typeof colour === 'function' ? colour(i, j) : colour, open };
    }, undefined, true);
  }

  leaf(at, way, up, long, wide, colour, open = 1) {
    const w = unit(way), s = unit(cross(up, w)), n = cross(w, s), mid = add(at, w, long * 0.5), first = this.point(at, colour, open);
    this.point(add(add(mid, s, wide * 0.5), n, wide * 0.12), colour, open);
    this.point(add(mid, n, -wide * 0.06), colour.map((c) => c * 0.8), open);
    this.point(add(add(mid, s, -wide * 0.5), n, wide * 0.12), colour, open);
    this.point(add(add(at, w, long), [0, -1, 0], long * 0.22), colour, open);
    for (const [a, b, c] of [[0, 1, 2], [0, 2, 3], [1, 4, 2], [2, 4, 3]]) this.tri.push(first + a, first + b, first + c);
  }

  laid() {
    const n = this.at.length / 3, normal = new Float32Array(n * 3), { at, tri } = this, data = new Float32Array(n * Floats);
    for (let t = 0; t < tri.length; t += 3) {
      const [a, b, c] = [tri[t], tri[t + 1], tri[t + 2]].map((v) => [at[v * 3], at[v * 3 + 1], at[v * 3 + 2]]), x = cross(sub(b, a), sub(c, a));
      for (let k = 0; k < 3; k++) for (let v = 0; v < 3; v++) normal[tri[t + k] * 3 + v] += x[v];
    }
    for (const [first, rows, across] of this.seams ?? []) for (let j = 0; j <= rows; j++) for (let k = 0; k < 3; k++) {
      const a = (first + j * (across + 1)) * 3 + k, b = a + across * 3;
      normal[a] = normal[b] = normal[a] + normal[b];
    }
    for (let v = 0; v < n; v++) {
      const l = Math.hypot(normal[v * 3], normal[v * 3 + 1], normal[v * 3 + 2]) || 1;
      for (let k = 0; k < 3; k++) data.set([at[v * 3 + k], normal[v * 3 + k] / l, this.tint[v * 3 + k]].map(Number), v * Floats + k * 3);
    }
    const out = new Float32Array(n * Floats);
    for (let v = 0; v < n; v++) {
      for (let k = 0; k < 3; k++) for (let part = 0; part < 3; part++) out[v * Floats + part * 3 + k] = data[v * Floats + k * 3 + part];
      out.set([this.more[v * 2], this.more[v * 2 + 1]], v * Floats + 9);
    }
    return { data: out, tri: new Uint32Array(tri) };
  }
}

const vert = `
uniform mat4 seen, body;
layout(location=0) in vec3 place;
layout(location=1) in vec3 facing;
layout(location=2) in vec3 tint_;
layout(location=3) in vec2 more_;
out vec3 at, local, n, tint;
out vec2 more;
void main() {
  local = place;
  at = (body * vec4(place, 1.0)).xyz;
  n = mat3(body) * facing;
  tint = tint_;
  more = more_;
  gl_Position = seen * vec4(at, 1.0);
}`;
const frag = `${shared.air}${shared.lit}
uniform vec4 torch;
uniform float smooth_;
in vec3 at, local, n, tint;
in vec2 more;
out vec4 colour;
#ifdef ROCK
uniform sampler2D broken, hollows, grains;
vec2 laidOn(sampler2D s, vec3 p, vec3 w, vec3 dx, vec3 dy, float much, inout vec3 tilt) {
  vec4 a = vec4(0.5), b = a, c = a;
  if (w.x > 0.06) a = textureGrad(s, p.zy, dx.zy, dy.zy);
  if (w.y > 0.06) b = textureGrad(s, p.xz, dx.xz, dy.xz);
  if (w.z > 0.06) c = textureGrad(s, p.xy, dx.xy, dy.xy);
  tilt += much * (vec3(0.0, a.gr * 2.0 - 1.0) * w.x + vec3(b.r * 2.0 - 1.0, 0.0, b.g * 2.0 - 1.0) * w.y + vec3(c.rg * 2.0 - 1.0, 0.0) * w.z);
  return a.ba * w.x + b.ba * w.y + c.ba * w.z;
}
#endif
void main() {
#ifdef ROCK
  if (more.y > 9.0 && more.y < 11.08) discard;
#endif
  vec3 m = normalize(n), to = normalize(eye - at), own = tint;
  float far = distance(eye, at);
  if (dot(m, to) < 0.0) m = -m;
#ifdef TWOSIDED
  own *= 0.85 + 0.3 * noise(local.xz * 9.0 + local.y * 7.0);
#endif
#ifdef ROCK
  vec3 plain = cross(dFdx(at), dFdy(at));
  plain = dot(plain, plain) > 1e-16 ? normalize(plain) : m;
  if (dot(plain, m) < 0.0) plain = -plain;
  vec3 w = pow(abs(m), vec3(3.0));
  w /= w.x + w.y + w.z;
  float close = clamp(1.0 - far / 160.0, 0.0, 1.0), inner = 1.0 - smoothstep(0.55, 0.95, more.x);
  vec3 dx = dFdx(at), dy = dFdy(at), tilt = vec3(0.0);
  vec2 crag = laidOn(broken, at / 41.0, w, dx / 41.0, dy / 41.0, 0.9, tilt), face = vec2(0.5), fine = vec2(0.45);
  if (close > 0.0) {
    face = laidOn(broken, at / 9.0, w, dx / 9.0, dy / 9.0, 0.8 * close, tilt);
    fine = laidOn(grains, at / 5.0, w, dx / 5.0, dy / 5.0, 0.45 * close, tilt);
  }
  if (inner > 0.0) laidOn(hollows, at / 11.0, w, dx / 11.0, dy / 11.0, 0.8 * inner, tilt);
  m = normalize(mix(m, plain, 0.35 * close) - tilt);
  if (dot(m, to) < 0.0) m = normalize(m - to * (dot(m, to) - 0.02));
  float runs = noise(vec2(dot(at.xz, vec2(0.83, 0.56)) * 1.7, at.y * 0.13)), patches = noise(at.xz * 0.17 + at.y * 0.05);
  own *= (0.4 + 0.75 * crag.x) * mix(1.0, 0.35 + 0.95 * face.x, 0.35 + 0.65 * close) * mix(1.0, 0.72 + 0.62 * fine.y, close) * (0.82 + 0.36 * patches);
  own = mix(own, own * 0.55 + vec3(0.075, 0.08, 0.082), smoothstep(0.58, 0.8, runs * 0.75 + 0.4 * face.y) * 0.75);
  float wet = smoothstep(1.5, 0.1, at.y + 0.9 * face.x * noise(at.xz * 0.5));
  own *= mix(1.0, 0.36, wet);
  float shine = mix(0.1, 0.5, wet);
#else
  own *= 0.86 + 0.22 * noise(local.xy * 34.0 + local.z * 21.0);
  float shine = smooth_;
#endif
  vec4 l = lampsAt(at, m);
  vec3 light = l.rgb * lamps;
  if (torch.w > 0.0) {
    vec3 t = torch.xyz - at;
    float d2 = dot(t, t);
    light += vec3(1.0, 0.5, 0.19) * torch.w * (0.25 + 0.75 * clamp(dot(m, t / sqrt(d2 + 1e-4)), 0.0, 1.0)) / (d2 + 1.1);
  }
  vec3 c = surfaced(own, shine, at, m, openSky(1.0, m) * more.x, light, more.y > 0.01 ? sunned(at, m) * min(more.y, 1.0) : 0.0);
#ifdef TWOSIDED
  c += own * vec3(0.9, 1.0, 0.5) * sunLight * clamp(-dot(m, sunWay), 0.0, 1.0) * 0.45 * more.x;
#endif
  colour = toned(hazed(c, at));
}`;
const programs = new Map(), whole = new Float32Array([1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1]);

export class Thing {
  constructor(gl, shape, kind = '') {
    const { data, tri } = shape.laid();
    if (!programs.has(kind)) programs.set(kind, linked(gl, program(gl, { vert, frag: `${kind ? `#define ${kind}\n` : ''}${frag}` })));
    Object.assign(this, { gl, s: programs.get(kind), kind, vao: gl.createVertexArray(), buffers: [gl.createBuffer(), gl.createBuffer()], count: tri.length, body: whole, shows: true, smooth: 0.12, lies: { at: shape.at, tri: shape.tri } });
    gl.bindVertexArray(this.vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, this.buffers[0]);
    gl.bufferData(gl.ARRAY_BUFFER, data, gl.STATIC_DRAW);
    for (const [i, size, at] of [[0, 3, 0], [1, 3, 12], [2, 3, 24], [3, 2, 36]]) {
      gl.enableVertexAttribArray(i);
      gl.vertexAttribPointer(i, size, gl.FLOAT, false, Floats * 4, at);
    }
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, this.buffers[1]);
    gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, tri, gl.STATIC_DRAW);
    gl.bindVertexArray(null);
  }

  draw(all, counted) {
    if (!this.shows) return;
    const { gl, s } = this;
    gl.useProgram(s.p);
    told(gl, s, { ...all, ...this.stone, body: this.body, torch: this.torch ?? [0, 0, 0, 0], smooth_: this.smooth });
    gl.disable(gl.CULL_FACE);
    gl.bindVertexArray(this.vao);
    gl.drawElements(gl.TRIANGLES, this.count, gl.UNSIGNED_INT, 0);
    gl.bindVertexArray(null);
    counted.draws++;
    counted.triangles += this.count / 3;
  }

  triangles() {
    const { at, tri } = this.lies, out = new Float32Array(tri.length * 3);
    tri.forEach((v, i) => out.set([at[v * 3], at[v * 3 + 1], at[v * 3 + 2]], i * 3));
    return out;
  }
}
