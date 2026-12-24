// The tall breadfruit by the fire at home with its picking stage, fourteen metres up, and the pegs one climbs to it by (`tree` in places.json; first made for the study three-rumours): corners laid by hand, lit by the page's own air and light. Its trunk and its boards hold a body up.
import { linked, program, told } from './gl.js';
import { shared } from './shaders.js';

const Floats = 11;
const sub = (a, b) => a.map((v, k) => v - b[k]), add = (a, b, by = 1) => a.map((v, k) => v + b[k] * by), cross = (a, b) => [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]];
const unit = (a) => {
  const l = Math.hypot(...a) || 1;
  return a.map((v) => v / l);
};
function scatter(seed) {
  let s = seed >>> 0;
  return () => {
    s = (s + 0x6d2b79f5) >>> 0;
    let t = Math.imul(s ^ (s >>> 15), s | 1);
    t ^= t + Math.imul(t ^ (t >>> 7), t | 61);
    return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
  };
}

class Shape {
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
uniform float smooth_;
in vec3 at, local, n, tint;
in vec2 more;
out vec4 colour;
void main() {
  vec3 m = normalize(n), to = normalize(eye - at), own = tint;
  if (dot(m, to) < 0.0) m = -m;
#ifdef TWOSIDED
  own *= 0.85 + 0.3 * noise(local.xz * 9.0 + local.y * 7.0);
#endif
  own *= 0.86 + 0.22 * noise(local.xy * 34.0 + local.z * 21.0);
  float shine = smooth_;
  vec4 l = lampsAt(at, m);
  vec3 light = l.rgb * lamps;
  vec3 c = surfaced(own, shine, at, m, openSky(1.0, m) * more.x, light, more.y > 0.01 ? sunned(at, m) * min(more.y, 1.0) : 0.0);
#ifdef TWOSIDED
  c += own * vec3(0.9, 1.0, 0.5) * sunLight * clamp(-dot(m, sunWay), 0.0, 1.0) * 0.45 * more.x;
#endif
  colour = toned(hazed(c, at));
}`;
const programs = new Map(), whole = new Float32Array([1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1]);

class Thing {
  constructor(gl, shape, kind = '') {
    const { data, tri } = shape.laid();
    if (!programs.has(kind)) programs.set(kind, linked(gl, program(gl, { vert, frag: `${kind ? `#define ${kind}\n` : ''}${frag}` })));
    Object.assign(this, { gl, s: programs.get(kind), kind, vao: gl.createVertexArray(), buffers: [gl.createBuffer(), gl.createBuffer()], count: tri.length, body: whole, shows: true, smooth: 0.12 });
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
    told(gl, s, { ...all, body: this.body, smooth_: this.smooth });
    gl.disable(gl.CULL_FACE);
    gl.bindVertexArray(this.vao);
    gl.drawElements(gl.TRIANGLES, this.count, gl.UNSIGNED_INT, 0);
    gl.bindVertexArray(null);
    counted.draws++;
    counted.triangles += this.count / 3;
  }

  gone() {
    for (const b of this.buffers) this.gl.deleteBuffer(b);
    this.gl.deleteVertexArray(this.vao);
  }
}

function trianglesOf({ at, tri }) {
  const out = new Float32Array(tri.length * 3);
  tri.forEach((v, i) => out.set([at[v * 3], at[v * 3 + 1], at[v * 3 + 2]], i * 3));
  return out;
}

const Bark = [0.17, 0.125, 0.085], Leaves = [[0.055, 0.12, 0.022], [0.075, 0.15, 0.03], [0.04, 0.09, 0.02], [0.12, 0.17, 0.035]], Wood = [0.3, 0.2, 0.11], Cord = [0.4, 0.31, 0.18];

function breadfruit([x, y, z], { high = 26, stage = 14, toward = 0, small = false } = {}) {
  const r = scatter(77), wood = new Shape(), leaves = new Shape(), solid = new Shape(), lean = (h) => [x + 0.35 * Math.sin(h * 0.13) + 0.12 * Math.sin(h * 0.5), y + h, z + 0.3 * Math.sin(h * 0.1 + 1) - 0.25], trunk = Array.from({ length: 16 }, (_, i) => lean((i / 15) * high * 0.86 - 0.3)), round = (u, a) => (0.46 * (1 - 0.72 * u) + 0.34 * Math.exp(-u * 26) * (1 + 0.4 * Math.sin(a * 5))) * (1 + 0.05 * Math.sin(a * 3 + u * 9));
  wood.tube(trunk, round, (u, a) => Bark.map((c) => c * (0.8 + 0.35 * Math.abs(Math.sin(a * 2.5 + u * 40)))), 12);
  solid.tube(trunk.slice(0, 11), 0.42, Bark, 7);
  const tuft = (at, way, many, open) => {
    for (let i = 0; i < many; i++) {
      const a = r() * 6.283, out = unit([way[0] * 0.5 + Math.cos(a), 0.45 - r() * 0.75, way[2] * 0.5 + Math.sin(a)]), long = 0.36 + 0.3 * r();
      leaves.leaf(add(at, [r() - 0.5, r() - 0.5, r() - 0.5], 0.7), out, [0, 1, 0], long, long * 0.62, Leaves[Math.floor(r() * 4)].map((c) => c * (0.8 + 0.5 * r())), open);
    }
  };
  for (let k = 0; k < 27; k++) {
    const u = 0.36 + 0.64 * (k / 26), h = u * high * 0.86, a = k * 2.399 + 0.5, far = (4.6 * Math.sin(Math.PI * Math.min(1, (u - 0.24) * 1.12)) + 1.3) * (0.85 + 0.3 * r()), from = lean(h), way = [Math.cos(a), 0.34 + 0.4 * u, Math.sin(a)];
    if (h > stage - 2.4 && h < stage + 3.6 && Math.cos(a + toward - Math.PI / 2) > -0.1) continue;
    if (h > stage - 4 && h < stage + 2.6 && Math.cos(a - toward) > 0.3) continue;
    const limb = Array.from({ length: 7 }, (_, i) => add(add(from, way, (i / 6) * far), [0, 1, 0], 0.5 * (i / 6) ** 2 * far * 0.3));
    wood.tube(limb, (v) => 0.13 * (1 - 0.75 * v) * (1.25 - 0.5 * u), Bark, 6);
    for (let i = 2; i < 7; i++) tuft(limb[i], way, small ? 11 : 30, 0.5 + 0.5 * (i / 6));
    for (let q = 0; q < 3; q++) {
      const b = a + (r() - 0.5) * 2, twig = Array.from({ length: 4 }, (_, i) => add(limb[3 + q], [Math.cos(b), 0.35, Math.sin(b)], i * 0.5));
      wood.tube(twig, (v) => 0.035 * (1.2 - v), Bark, 4);
      tuft(twig[3], [Math.cos(b), 0, Math.sin(b)], small ? 9 : 26, 0.95);
    }
  }
  for (let k = 0; k < 9; k++) {
    const at = add(lean(high * (0.66 + 0.03 * k)), [Math.cos(k * 1.9), -0.15, Math.sin(k * 1.9)], 1.9);
    leaves.turned(add(at, [0, -0.17, 0]), [[0.01, 0], [0.09, 0.03], [0.125, 0.12], [0.1, 0.22], [0.02, 0.27]], [0.2, 0.26, 0.05], 8);
  }
  const s = Math.sin(toward), c = Math.cos(toward), mid = lean(stage), on = (a, b, up = 0) => [mid[0] + c * a - s * b, y + stage + up, mid[2] + s * a + c * b], log = (a, b, thick, colour = Wood) => wood.tube([a, a.map((v, k) => (v + b[k]) / 2), b], thick, colour, 6);
  for (let i = 0; i < 11; i++) {
    const shade = 0.75 + 0.4 * r();
    log(on(0.32 + i * 0.17, -1.05 - 0.1 * r(), -0.06), on(0.32 + i * 0.17, 1.05 + 0.1 * r(), -0.06), 0.068, Wood.map((v) => v * shade));
  }
  for (const b of [-0.75, 0.75]) {
    log(on(-0.5, b, -0.18), on(2.3, b, -0.18), 0.07);
    log(on(0.1, b * 0.35, -2.0), on(1.9, b, -0.22), 0.06);
  }
  for (const [a, b] of [[2.2, -1], [2.2, 1]]) log(on(a, b, -0.2), on(a, b, 0.95), 0.045);
  log(on(2.2, -1.1, 0.86), on(2.2, 1.1, 0.86), 0.035, Cord);
  const top = [on(0.24, -1.1, 0.01), on(0.24, 1.1, 0.01), on(2.25, 1.1, 0.01), on(2.25, -1.1, 0.01)].map((p) => solid.point(p, Wood));
  solid.tri.push(top[0], top[1], top[2], top[0], top[2], top[3]);
  for (let h = 0.45, k = 0; h < stage - 0.1; h += 0.36, k++) {
    const o = lean(h), w = round(h / (high * 0.86), 0) + 0.24, q = k % 2 ? 0.34 : -0.34;
    log([o[0] - s * -q * 0.2, o[1], o[2] + c * q * 0.2], [o[0] - c * w * 0.55 - s * q, o[1] + 0.05, o[2] - s * w * 0.55 + c * q], 0.03);
  }
  const foot = lean(0.1), head = lean(stage - 0.1), out = (p, far, up) => [p[0] - c * far, up, p[2] - s * far];
  return { wood, leaves, solid, mid, on, ladder: { foot: out(foot, 0.72, y), head: out(head, 0.55, y + stage - 0.2), stand: out(foot, 1.0, y), top: on(0.72, 0.55, 0) } };
}

export class PickingTree {
  constructor(town) {
    const { at: [x, z], toward } = town.facts.tree, made = breadfruit([x, town.heightAt(x, z), z], { toward });
    this.made = made;
    this.cells = [{ fell: trianglesOf(made.solid), lo: [x - 6, 0, z - 6], hi: [x + 6, 60, z + 6], parts: [] }];
    town.facts.ladders = [...(town.facts.ladders ?? []), made.ladder];
  }
}

export class PickingTreeSeen {
  constructor(gl, { tree: { made } }) {
    this.things = [new Thing(gl, made.wood), new Thing(gl, made.leaves, 'TWOSIDED')];
  }

  gone() {
    for (const t of this.things) t.gone();
  }

  draw(all, counted) {
    for (const t of this.things) t.draw(all, counted);
  }
}
