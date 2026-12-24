// The people of the reef for any page: reads them (people/), lays a person's bones from what they do, feel and look at, and draws them. A page brings its own light: `lit` in the shader's words (a function `vec4 seenAs(vec3 colour, vec3 at, vec3 normal, float shine, float sheen)`), and the matrix of its eye. Nothing here is drawn, laid or asked for a person who is not handed over. Use: `const folk = await Folk.fetched('people/')`, `const p = new Person(folk, 'herder')`, `p.does('swimming')`, `p.mood.feels('glad')`, `p.goes(seconds)`, `new Drawn(gl, folk, light).draw([p], {seen, eye, ...})`.
import { linked, program, told, within } from './gl.js';
import { Body, Rows, Water, grips } from './moves.js';
import { Mood, familyOf, noise, skinned } from './skin.js';
import { about, add, back, between, by, cross, less, long, mix, soft, times, turned, unit } from './turns.js';

export class Folk {
  static async sent(from, name) {
    const said = await (await fetch(`${from}${name}.json`)).json();
    return [said, await Folk.unpacked(await Promise.all(Array.from({ length: said.files }, async (_, i) => (await fetch(`${from}${name}-${i}.json`)).json())))];
  }

  static async fetched(from) {
    return new Folk(...(await Folk.sent(from, 'people')));
  }

  async joined(from, name) {
    const [said, bytes] = await Folk.sent(from, name), whole = new Uint8Array(this.bytes_.length + bytes.length), by = this.bytes_.length;
    whole.set(this.bytes_);
    whole.set(bytes, by);
    for (const b of said.builds) {
      b.levels.forEach((l) => ((l.at += by), (l.tri += by)));
      this.of[b.name] = this.builds.push(b) - 1;
    }
    this.bytes_ = whole;
    return this;
  }

  static async unpacked(parts) {
    const text = atob(parts.join('')), packed = Uint8Array.from(text, (c) => c.charCodeAt(0));
    return new Uint8Array(await new Response(new Blob([packed]).stream().pipeThrough(new DecompressionStream('gzip'))).arrayBuffer());
  }

  constructor(said, bytes) {
    Object.assign(this, said, { bytes_: bytes });
    this.rows = new Rows(said, bytes);
    this.of = Object.fromEntries(said.builds.map((b, i) => [b.name, i]));
  }

  level(build, k) {
    const l = this.builds[build].levels[k], wide = 28, corners = new Uint8Array(l.n * wide), ends = new Uint16Array(l.count);
    for (let c = 0; c < wide; c++) for (let v = 0, o = l.at + c * l.n; v < l.n; v++) corners[v * wide + c] = this.bytes_[o + v];
    for (let i = 0, was = 0; i < l.count; i++) ends[i] = was = (was + (this.bytes_[l.tri + i] | (this.bytes_[l.tri + l.count + i] << 8))) & 0xffff;
    return { corners, ends, body: l.body };
  }
}

export class Person {
  constructor(folk, name, { family, off = 0, size = 1 } = {}) {
    const build = folk.of[name], b = folk.builds[build];
    Object.assign(this, { folk, name, build, b, off, size, body: new Body(b, folk.parents), was: new Body(b, folk.parents), mood: new Mood(), family: familyOf(family ?? b.family, b.glows), act: 'hanging still', time: off * 3.7, wasAct: null, wasTime: 0, share: 1, at: [0, 0, 0], yaw: 0, tilt: 0, look: null, gaze: [0, 0], head: [0, 0], mouth: 0, holds: true, clock: off * 5, bones: new Float32Array(27 * 12), flow: [0, 0, 0], eases: 0.7 });
  }

  does(act, { eases = 0.7, from = 0 } = {}) {
    if (act === this.act) return;
    Object.assign(this, { wasAct: this.act, wasTime: this.time, act, time: from, share: 0, eases });
  }

  laidBy(body, act, t) {
    if (Water[act]) {
      Water[act](body, t, this.off);
      if (this.holds) grips(body, act, t);
    }
    else this.folk.rows.lay(body, act, t);
  }

  goes(dt) {
    this.time += dt;
    this.wasTime += dt;
    this.clock += dt;
    this.mood.goes(dt);
    this.share = Math.min(1, this.share + dt / this.eases);
    const b = this.body;
    this.laidBy(b, this.act, this.time);
    if (this.share < 1 && this.wasAct) {
      const s = soft(this.share);
      this.laidBy(this.was, this.wasAct, this.wasTime);
      b.q = b.q.map((q, i) => between(this.was.q[i], q, s));
      b.hips = b.hips.map((v, i) => mix(this.was.hips[i], v, s));
      b.solve();
    }
    this.free = Open.has(this.act);
    const asleep = /^(sleeping|asleep)/.test(this.act);
    this.looks(asleep ? null : this.look, dt);
    const blink = (this.clock + this.off) % 4.3;
    this.lid = asleep ? 1 : 0.17 + this.mood.much[4] * 0.45 + this.mood.much[1] * 0.18 + (blink < 0.16 ? 1 : 0) - this.mood.much[2] * 0.17 + this.mood.much[3] * 0.12;
    const g = [Math.sin(this.yaw / 2) * Math.cos(this.tilt / 2), Math.cos(this.yaw / 2) * Math.cos(this.tilt / 2)], turn = times([0, g[0], 0, g[1]].map((v) => v / Math.cos(this.tilt / 2)), about([1, 0, 0], this.tilt));
    for (let i = 0; i < 27; i++) {
      const q = times(turn, b.whole[i]), p = add(this.at, by(turned(turn, b.at[i]), this.size)), j = b.joints[i], [x, y, z, w] = q, k = this.size, m = [1 - 2 * (y * y + z * z), 2 * (x * y - z * w), 2 * (x * z + y * w), 2 * (x * y + z * w), 1 - 2 * (x * x + z * z), 2 * (y * z - x * w), 2 * (x * z - y * w), 2 * (y * z + x * w), 1 - 2 * (x * x + y * y)];
      for (let r = 0; r < 3; r++) {
        const o = i * 12 + r * 4;
        this.bones[o] = m[r * 3] * k;
        this.bones[o + 1] = m[r * 3 + 1] * k;
        this.bones[o + 2] = m[r * 3 + 2] * k;
        this.bones[o + 3] = p[r] - k * (m[r * 3] * j[0] + m[r * 3 + 1] * j[1] + m[r * 3 + 2] * j[2]);
      }
    }
    this.whole = turn;
    return this;
  }

  headless() {
    const [x, y, z] = this.place(21, [0, -0.09, 0]);
    for (const b of [21, 22]) this.bones.set([0, 0, 0, x, 0, 0, 0, y, 0, 0, 0, z], b * 12);
    return this;
  }

  place(bone, off = [0, 0, 0]) {
    const o = bone * 12, m = this.bones, j = add(this.b.joints[bone], off);
    return [0, 1, 2].map((r) => m[o + r * 4] * j[0] + m[o + r * 4 + 1] * j[1] + m[o + r * 4 + 2] * j[2] + m[o + r * 4 + 3]);
  }

  looks(at, dt) {
    let [y, p] = [0, 0];
    const b = this.body, h = 22, eye = this.b.eyes[0] ? (this.b.eyes[0][1] + this.b.eyes[1][1]) / 2 - b.joints[h][1] : 0.08;
    if (at) {
      const s = Math.sin(-this.yaw), c = Math.cos(-this.yaw), d = by(less(at, this.at), 1 / this.size), here = [d[0] * c + d[2] * s, d[1], -d[0] * s + d[2] * c], from = add(b.at[h], turned(b.whole[h], [0, eye, 0.05])), way = turned(back(b.whole[h]), unit(less(here, from)));
      y = Math.atan2(way[0], way[2]);
      p = Math.asin(Math.max(-1, Math.min(1, way[1])));
      if (Math.abs(y) > 2.2) [y, p] = [0, 0];
    }
    const k = 1 - Math.exp(-dt * 5), e = 1 - Math.exp(-dt * 16), hy = Math.max(-0.95, Math.min(0.95, y * 0.72)), hp = Math.max(-0.6, Math.min(0.6, p * 0.72));
    this.head[0] += (hy - this.head[0]) * k;
    this.head[1] += (hp - this.head[1]) * k;
    this.gaze[0] += (Math.max(-0.5, Math.min(0.5, y - this.head[0])) - this.gaze[0]) * e;
    this.gaze[1] += (Math.max(-0.4, Math.min(0.4, p - this.head[1])) - this.gaze[1]) * e;
    const turn = times(about([0, 1, 0], this.head[0] * 0.5), about([1, 0, 0], -this.head[1] * 0.5));
    b.q[21] = times(b.q[21], turn);
    b.q[22] = times(b.q[22], turn);
    b.solve(21);
  }
}

export const Open = new Set(['greeting', 'swimming', 'turning', 'darting', 'upside down, not noticing', 'glad, all of it', 'holding a child', 'held, as a child', 'holding out a bell', 'carrying a load', 'laughing at it', 'afraid, drawn in', 'sleeping, tied to a kelp', 'shaking out a cloth', 'asleep, wrapped in a leaf', 'taking it badly', 'leading by the wrist', 'led by the wrist']);

const Vert = `
uniform mat4 seen;
uniform vec4 bones[81];
uniform float grain, tall, swayClock, crest, folds, opens, brows, loosens;
uniform vec3 flow;
layout(location=0) in vec3 corner;
layout(location=1) in uvec2 what;
layout(location=2) in vec3 facing;
layout(location=3) in uint tint;
layout(location=4) in uvec4 hung;
layout(location=5) in vec4 share;
layout(location=6) in vec3 morph;
layout(location=7) in float loose;
layout(location=8) in vec2 cloth;
out vec3 at, normal, rest, restNormal, ray, painted;
out vec2 uv;
flat out int part, hue;
void main() {
  vec3 p = corner / grain, m = morph * 127.0 / 1000.0;
  part = int(what.x);
  hue = int(tint);
  int chan = int(what.y);
  ray = m / 0.12;
  painted = m;
  if (part == 9) painted = morph;
  else if (chan == 1) p += m * crest;
  else if (chan == 2 || chan == 3) p += m * folds;
  else if (chan == 4) p += m * opens;
  else if (chan == 5) p += m * brows;
  rest = p * 1.76 / tall;
  restNormal = facing;
  uv = cloth;
  mat3x4 b = mat3x4(0.0);
  for (int i = 0; i < 4; i++) {
    int k = int(hung[i]) * 3;
    b += mat3x4(bones[k], bones[k + 1], bones[k + 2]) * share[i];
  }
  at = vec4(p, 1.0) * b;
  normal = normalize(vec4(facing, 0.0) * b);
  if (loose > 0.0) {
    float l = loose * loosens, t = swayClock;
    vec3 w = vec3(sin(t * 1.3 + at.y * 5.0 + corner.x * 0.0021), 0.35 * sin(t * 0.9 + at.x * 6.0), sin(t * 1.1 + at.y * 4.0 + corner.z * 0.0023 + 1.7));
    at += (w * 0.040 + flow * 0.30 + normal * 0.018 * sin(t * 1.9 + uv.x * 22.0 + at.y * 7.0)) * l;
  }
  gl_Position = seen * vec4(at, 1.0);
}`;

export const Frag = (light, beats) => `${beats ? '#define BEATS' : ''}
${noise}
${skinned}
${light}
uniform vec3 hues[8];
uniform vec3 eyeRest, irisHue;
uniform vec2 gaze;
uniform float lid, dusk;
in vec3 at, normal, rest, restNormal, ray, painted;
in vec2 uv;
flat in int part, hue;
out vec4 colour;
vec3 held(vec3 v) { return v * inversesqrt(max(dot(v, v), 1e-20)); }
void main() {
  vec3 n = held(normal), c = vec3(0.5);
  if (dot(n, eyeAt - at) < 0.0 && part != 0 && part != 3 && part != 9) n = -n;
  float shine = 0.0, sheen = 0.0;
  if (part == 0) {
    c = skinned(rest, restNormal, uv.x, 0.0, eyeRest, shine);
    float gill = smoothstep(0.0035, 0.001, abs(fract((rest.y + abs(rest.z) * 0.6) / 0.017) - 0.5) * 0.017 * 0.5) * step(1.475, rest.y) * step(rest.y, 1.545) * step(0.030, abs(rest.x)) * smoothstep(-0.045, -0.02, rest.z) * smoothstep(0.05, 0.03, rest.z);
    c *= 1.0 - 0.6 * gill;
#ifdef BEATS
    c = beaten(c, rest, shine);
#endif
    sheen = 0.35;
  } else if (part == 1) {
    c = skinned(rest, restNormal, 0.0, 1.0, eyeRest, shine);
    c *= mix(1.15, 0.72, smoothstep(0.30, 0.05, uv.x));
#ifdef BEATS
    c = beaten(c, rest, shine);
#endif
    sheen = 0.9;
  } else if (part == 2) {
    vec3 d = held(ray), g = normalize(vec3(sin(gaze.x), sin(gaze.y), 1.0));
    vec3 r = normalize(cross(vec3(0.0, 1.0, 0.0), g)), u = cross(g, r);
    vec2 e = vec2(dot(d, r), dot(d, u));
    float far = length(e), wide = mix(0.40, 0.52, dusk);
    float pupil = length(e * vec2(0.88, 1.18)) - wide;
    vec3 iris = irisHue * 0.62 * (0.55 + 0.9 * noise3(vec3(atan(e.y, e.x) * 5.0, far * 6.0, 1.0))) * (1.15 - 0.7 * smoothstep(0.55, 0.80, far));
    c = mix(vec3(0.010, 0.013, 0.018), iris, smoothstep(0.0, 0.03, pupil));
    c = mix(c, vec3(0.05, 0.05, 0.06), smoothstep(0.80, 0.86, far));
    c = mix(c, vec3(0.62, 0.60, 0.54), smoothstep(0.88, 0.96, far));
    sheen = 3.0;
    c += vec3(0.75, 0.85, 0.85) * smoothstep(0.985, 0.995, dot(d, normalize(vec3(-0.22, 0.34, 1.0))));
    float shut = 1.05 - 2.1 * clamp(lid, 0.0, 1.0);
    if (d.y > shut) {
      c = skinned(vec3(rest.x, eyeRest.y + 0.03, rest.z), vec3(0.0, 0.3, 1.0), 0.0, 0.0, eyeRest, shine) * 0.8;
      sheen = 0.3;
    }
  } else if (part == 3) {
    c = vec3(0.10, 0.022, 0.03);
  } else if (part == 4) {
    vec3 own = hues[hue], q = rest * 420.0;
    float weave = 0.5 + 0.5 * sin(uv.y * 520.0) * sin(uv.x * 640.0), stripe = smoothstep(0.80, 0.84, uv.y) * smoothstep(0.95, 0.91, uv.y);
    c = own * (0.90 + 0.10 * weave) * (0.88 + 0.24 * noise3(rest * vec3(16.0, 5.0, 16.0)));
    c = mix(c, hues[hue == 0 ? 1 : 0] * 0.9, stripe * 0.75);
    vec3 v = held(eyeAt - at);
    c = mix(c, vec3(0.95, 0.70, 0.34) * (0.4 + own), 0.30 * pow(max(1.0 - abs(dot(n, v)), 0.0), 2.0));
    sheen = 0.55;
  } else if (part == 5) {
    float rib = smoothstep(0.10, 0.0, abs(uv.x - 0.5)), frill = 0.5 + 0.5 * sin(uv.y * 70.0 + uv.x * 9.0);
    c = hues[hue] * (0.62 + 0.38 * noise3(rest * 38.0)) * (0.85 + 0.25 * frill);
    c = mix(c, hues[hue] * 1.7 + vec3(0.06, 0.05, 0.0), rib * 0.5);
    sheen = 0.8;
  } else if (part == 6) {
    float ring = 0.5 + 0.5 * sin(uv.y * 34.0), rib = 0.5 + 0.5 * cos(uv.x * 14.0 * 6.2832 * 0.5);
    c = mix(hues[hue], hues[3], 0.35 * ring) * (0.80 + 0.25 * rib);
    vec3 v = held(eyeAt - at);
    float f = abs(dot(n, v));
    c = mix(c, 0.5 + 0.5 * cos(6.2832 * (vec3(0.0, 0.33, 0.67) + f * 0.9)), 0.16);
    sheen = 1.6;
  } else if (part == 7) {
    c = hues[hue] * (0.78 + 0.35 * noise3(rest * vec3(26.0, 26.0, 7.0)));
    sheen = hue == 5 ? 1.8 : 0.35;
  } else if (part == 8) {
    float bell = 0.5 + 0.5 * cos(uv.x * 6.2832 * 8.0);
    c = mix(vec3(0.05, 0.22, 0.24), vec3(0.42, 0.92, 0.78), pow(max(bell, 0.0), 3.0) * smoothstep(0.05, 0.4, uv.y)) + vec3(0.5, 0.35, 0.2) * smoothstep(0.16, 0.05, abs(uv.y - 0.3));
    shine = 0.30 + 0.08 * sin(skinClock * 1.3);
    if (hue == 2) { c = vec3(0.16, 0.30, 0.17); shine = 0.0; }
    sheen = 2.2;
  } else {
    c = pow(max(painted, 0.0), vec3(2.2));
  }
  colour = seenAs(c, at, n, shine, sheen);
}`;

export class Drawn {
  constructor(gl, folk, light) {
    Object.assign(this, { gl, folk, light, meshes: new Map(), plain: linked(gl, program(gl, { vert: Vert, frag: Frag(light) })) });
  }

  mesh(build, k) {
    const key = build * 3 + k;
    if (!this.meshes.has(key)) {
      const gl = this.gl, { corners, ends, body } = this.folk.level(build, k), vao = gl.createVertexArray(), a = gl.createBuffer(), e = gl.createBuffer();
      gl.bindVertexArray(vao);
      gl.bindBuffer(gl.ARRAY_BUFFER, a);
      gl.bufferData(gl.ARRAY_BUFFER, corners, gl.STATIC_DRAW);
      const on = (i, n, type, unitary, at) => (gl.enableVertexAttribArray(i), gl.vertexAttribPointer(i, n, type, unitary, 28, at)), whole = (i, n, at) => (gl.enableVertexAttribArray(i), gl.vertexAttribIPointer(i, n, gl.UNSIGNED_BYTE, 28, at));
      on(0, 3, gl.SHORT, false, 0);
      whole(1, 2, 6);
      on(2, 3, gl.BYTE, true, 8);
      whole(3, 1, 11);
      whole(4, 4, 12);
      on(5, 4, gl.UNSIGNED_BYTE, true, 16);
      on(6, 3, this.folk.builds[build].ours ? gl.UNSIGNED_BYTE : gl.BYTE, true, 20);
      on(7, 1, gl.UNSIGNED_BYTE, true, 23);
      on(8, 2, gl.UNSIGNED_BYTE, true, 24);
      gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, e);
      gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, ends, gl.STATIC_DRAW);
      gl.bindVertexArray(null);
      this.meshes.set(key, { vao, count: ends.length, body });
    }
    return this.meshes.get(key);
  }

  levelOf(p, eye) {
    const far = Math.hypot(p.at[0] - eye[0], p.at[1] + 1 - eye[1], p.at[2] - eye[2]);
    return far < 4.5 ? 0 : far < 14 ? 1 : 2;
  }

  draw(people, all, counted) {
    const beating = people.filter((p) => p.beats);
    this.drawn(this.plain, beating.length ? people.filter((p) => !p.beats) : people, all, counted);
    if (beating.length) this.drawn((this.beating ??= linked(this.gl, program(this.gl, { vert: Vert, frag: Frag(this.light, true) }))), beating, all, counted);
  }

  drawn(s, people, all, counted) {
    const gl = this.gl;
    this.s = s;
    gl.useProgram(this.s.p);
    told(gl, this.s, { ...all, eyeAt: all.eye, grain: this.folk.grain });
    for (const p of people) {
      if (!within(all.seen, p.at.map((v, i) => v - (i === 1 ? 0.4 : 1.4)), p.at.map((v, i) => v + (i === 1 ? 2.4 : 1.4)))) continue;
      const k = p.level ?? this.levelOf(p, all.eye), m = this.mesh(p.build, k), f = p.family, e = p.b.eyes[0] ?? [0, 1.62, 0.1, 0.02], up = 1.76 / p.b.height;
      told(gl, this.s, {
        bones: p.bones, tall: p.b.height, swayClock: p.clock, skinClock: p.clock, crest: Math.max(-0.2, Math.min(1, p.mood.crest)), folds: p.mood.hands, opens: p.mouth + p.mood.much[4] * 0.45 + p.mood.much[2] * 0.35 + p.mood.much[1] * 0.18 + p.mood.much[3] * 0.10, brows: p.mood.much[1] * 1.7 + p.mood.much[4] * 1.9 - p.mood.much[3] * 1.3 + p.mood.much[2] * 0.5, loosens: 1, flow: p.flow, feel: p.mood.much,
        famBase: f.base, famMark: f.mark, famEdge: f.edge, famLight: f.light, famHow: [f.kind, f.size, f.wander, f.masked], famGloved: f.gloved, famSeed: f.seed * 3.17 % 50,
        hues: p.hues ??= p.b.palette.flat().map((v) => (v / 255) ** 2.2 * 0.82), eyeRest: [e[0] * up, e[1] * up, e[2] * up], irisHue: p.b.glows ? [0.42, 0.75, 0.72] : [Math.min(1, f.light[0] * 0.9 + 0.12), f.light[1] * 0.75 + 0.10, f.light[2] * 0.45 + 0.02], gaze: p.gaze, lid: p.lid, dusk: all.dusk ?? 0.6, ...(p.beats ? { beats: [p.beats.phase, p.beats.much, p.beats.lit] } : null),
      });
      const count = p.holds && !p.free ? m.count : m.body;
      gl.bindVertexArray(m.vao);
      gl.drawElements(gl.TRIANGLES, count, gl.UNSIGNED_SHORT, 0);
      if (counted) {
        counted.triangles += count / 3;
        counted.draws++;
      }
    }
    gl.bindVertexArray(null);
  }
}
