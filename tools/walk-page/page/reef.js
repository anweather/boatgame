// What lives under the water of a place (`under` in its facts): the reef the game grows there, a piece at a time by a worker (reefgrown.js), fine near and coarser off, swaying with the very swell that runs above; the game's shoals, swimming by its own Schooling so that they part round whoever comes; a turtle on her round, who goes up for air; and once, beyond the reef's edge, something large.
import { linked, program, told, within } from './gl.js';
import { shared } from './shaders.js';
import { Corner, readOf, Things, Unit } from './reefgrown.js';
import { FishKind$, Schooling$, Shoal$, Vector3$ } from './underrules.js';
import { whaleMade } from './whale.js';

const Turn = Math.PI * 2, vec = (x, y, z) => Vector3$.make_Single_Single_Single(x, y, z), soft = (v) => ((v = Math.max(0, Math.min(1, v))), v * v * (3 - 2 * v));

const lit = `
in vec3 at, normal, own;
out vec4 colour;
void main() {
  vec3 n = normalize(gl_FrontFacing ? normal : -normal);
  vec3 c = surfaced(own, 0.08, at, n, 1.0, vec3(0.0), sunned(at, n) * mix(0.35, 1.0, smoothstep(-0.7, 0.25, n.y)));
  colour = toned(hazed(c, at));
}`;

export const swaying = {
  vert: `uniform mat4 seen;
uniform vec3 from, eye;
uniform float _EffectTime;
uniform vec4 _UnderSurge[3];
layout(location=0) in vec3 place;
layout(location=1) in vec4 facing;
layout(location=2) in vec4 tint;
out vec3 at, normal, own;
void main() {
  vec3 p = from + place * ${Unit};
  float much = max(facing.w, 0.0), salt = tint.w * 6.2831853;
  if (much > 0.0) {
    vec2 surge = vec2(0.0), off = p.xz - eye.xz;
    for (int k = 0; k < 3; k++) surge += normalize(_UnderSurge[k].xy + 1e-6) * (_UnderSurge[k].w * cos(dot(_UnderSurge[k].xy, off) + _UnderSurge[k].z));
    vec2 leans = surge * much;
    leans *= 0.42 / (0.42 + length(leans));
    p.xz += leans;
    p.y -= dot(leans, leans) * 0.6;
    p.x += (sin(_EffectTime * 1.1 + salt + p.x * 0.35) + 0.4 * sin(_EffectTime * 2.3 + salt * 1.7)) * much * 0.066;
    p.z += 0.5 * sin(_EffectTime * 0.7 + salt * 2.1 + p.z * 0.3) * much * 0.066;
  }
  at = p;
  normal = facing.xyz;
  own = tint.rgb * tint.rgb;
  gl_Position = seen * vec4(p, 1.0);
}`,
  frag: `${shared.air}${shared.lit}${lit.replace('vec3 c = surfaced(own,', `float far = distance(at, eye), polyps = 1.0;
  if (plainly < 0.5 && far < 9.0) polyps = mix(1.0, 0.72 + 0.56 * smoothstep(0.25, 0.75, noise3(at * 105.0)), 1.0 - far / 9.0);
  if (plainly < 0.5) polyps *= mix(1.0, grained(at * 0.9, n, far, 12.0) * 1.12, 0.55);
  vec3 c = surfaced(own * polyps,`)}`,
};

export const swimming = {
  vert: `uniform mat4 seen;
uniform vec3 back_, belly_;
layout(location=0) in vec4 corner;
layout(location=1) in vec3 facing;
layout(location=2) in vec4 where;
layout(location=3) in vec4 way;
out vec3 at, normal, own;
void main() {
  vec3 f = normalize(way.xyz), r = normalize(cross(vec3(0.0, 1.0, 0.0), f)), u = cross(f, r), p = corner.xyz;
  float along = corner.w, strong = floor(way.w) / 100.0, beat = fract(way.w) * 6.2831853;
  p.x += sin(beat - along * 4.5) * strong * (0.02 + 0.16 * along * along);
  at = where.xyz + (r * p.x + u * p.y + f * p.z) * where.w;
  normal = r * facing.x + u * facing.y + f * facing.z;
  own = mix(belly_, back_, smoothstep(-0.02, 0.05, corner.y));
  own *= own;
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${shared.air}${shared.lit}${lit}`,
};

export const slow = {
  vert: `uniform mat4 seen;
uniform vec3 stands, ahead_, side_;
uniform float beats, large, much;
layout(location=0) in vec4 corner;
layout(location=1) in vec3 facing;
layout(location=2) in vec3 tint;
out vec3 at, normal, own;
void main() {
  vec3 p = corner.xyz, u = cross(ahead_, side_);
  float wing = corner.w, reach = abs(wing);
  p.y += sin(beats - reach * 0.9) * reach * reach * much;
  p.z -= max(cos(beats), 0.0) * reach * 0.35 * much;
  at = stands + (side_ * p.x + u * p.y + ahead_ * p.z) * large;
  normal = side_ * facing.x + u * facing.y + ahead_ * facing.z;
  own = tint;
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${shared.air}${shared.lit}${lit}`,
};

export class Reef {
  constructor(drawn, town) {
    const { gl, small } = drawn, { reef } = town.facts.under, many = reef.things, bytes = town.section('reef').slice();
    let first = 0;
    Object.assign(this, { gl, small, s: linked(gl, program(gl, swaying)), near: small ? [5, 15, 40] : [11, 26, 58], most: small ? 9e4 : 3e5, asked: 0, pieces: reef.pieces.map((p, i) => {
      const own = { i, first, n: p.n, from: [p.x, 0, p.z], lo: [p.x - 1.5, p.lo, p.z - 1.5], hi: [p.x + reef.cut + 1.5, p.hi, p.z + reef.cut + 1.5], levels: null };
      first += p.n;
      return own;
    }) });
    if (bytes.length !== many * Things) throw new Error('the reef came in pieces');
    this.read = readOf(bytes.slice(), many);
    this.worker = new Worker(new URL('./reefgrown.js', import.meta.url), { type: 'module' });
    this.worker.postMessage({ bytes, many }, [bytes.buffer]);
    this.worker.onmessage = ({ data }) => {
      this.asked--;
      this.pieces[data.i].levels = data.levels.map((l) => this.mesh(l));
      this.pieces[data.i].asked = false;
    };
  }

  mesh({ bytes, tris }) {
    const { gl } = this, m = { vao: gl.createVertexArray(), count: tris.length, buffers: [gl.createBuffer(), gl.createBuffer()] };
    gl.bindVertexArray(m.vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, m.buffers[0]);
    gl.bufferData(gl.ARRAY_BUFFER, bytes, gl.STATIC_DRAW);
    for (const [i, size, type, whole, at] of [[0, 3, gl.SHORT, false, 0], [1, 4, gl.BYTE, true, 8], [2, 4, gl.UNSIGNED_BYTE, true, 12]]) {
      gl.enableVertexAttribArray(i);
      gl.vertexAttribPointer(i, size, type, whole, Corner, at);
    }
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, m.buffers[1]);
    const few = bytes.byteLength / Corner < 65536;
    m.type = few ? gl.UNSIGNED_SHORT : gl.UNSIGNED_INT;
    gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, few ? Uint16Array.from(tris) : tris, gl.STATIC_DRAW);
    gl.bindVertexArray(null);
    return m;
  }

  tops() {
    const by = new Map(), { read } = this, key = (x, z) => Math.floor(x) * 65536 + Math.floor(z);
    for (const p of this.pieces)
      for (let i = p.first; i < p.first + p.n; i++) {
        const t = read(i), wide = t.what === 1 ? t.size : t.size * 0.55, x = t.at[0] + p.from[0], z = t.at[2] + p.from[2], top = t.at[1] + t.size * (t.what === 1 ? 0.7 : t.what === 0 ? 0.8 : 0.5);
        if (t.what > 3 || wide < 0.25) continue;
        const k = key(x, z);
        if (!by.has(k)) by.set(k, []);
        by.get(k).push([x, z, wide, top]);
      }
    return (x, z) => {
      let most = -1e9;
      for (let i = -1; i < 2; i++) for (let j = -1; j < 2; j++) for (const [px, pz, wide, top] of by.get(key(x + i, z + j)) ?? []) if (top > most && Math.hypot(px - x, pz - z) < wide) most = top;
      return most;
    };
  }

  comes(eye, reach) {
    this.step(eye);
    return this.pieces.some((p) => !p.levels && this.away(p, eye) < reach);
  }

  away(p, eye) {
    return Math.hypot(...[0, 1, 2].map((c) => Math.max(p.lo[c] - eye[c], 0, eye[c] - p.hi[c])));
  }

  step(eye) {
    const far = this.pieces.map((p) => [this.away(p, eye), p]).sort((a, b) => a[0] - b[0]), reach = this.near[2];
    for (const [d, p] of far) {
      if (d > reach + 25 && p.levels) {
        for (const m of p.levels) this.drops(m);
        p.levels = null;
      }
      if (d > reach + 8 || p.levels || p.asked || this.asked > 2) continue;
      p.asked = true;
      this.asked++;
      this.worker.postMessage({ i: p.i, first: p.first, n: p.n });
    }
    this.order = far.filter(([d, p]) => p.levels && d < reach);
    this.waits = far.filter(([d, p]) => !p.levels && d < reach).length;
  }

  draw(all, counted) {
    const { gl, s } = this;
    let left = this.most;
    gl.useProgram(s.p);
    gl.disable(gl.CULL_FACE);
    told(gl, s, all);
    for (const [d, p] of this.order ?? []) {
      if (!within(all.seen, p.lo, p.hi)) continue;
      let level = d < this.near[0] ? 0 : d < this.near[1] ? 1 : 2;
      while (level < 2 && p.levels[level].count / 3 > left * 0.6) level++;
      const m = p.levels[level];
      if (!m.count) continue;
      left -= m.count / 3;
      told(gl, s, { from: p.from });
      gl.bindVertexArray(m.vao);
      gl.drawElements(gl.TRIANGLES, m.count, m.type, 0);
      counted.draws++;
      counted.triangles += m.count / 3;
    }
    gl.bindVertexArray(null);
  }

  drops(m) {
    this.gl.deleteVertexArray(m.vao);
    for (const b of m.buffers) this.gl.deleteBuffer(b);
  }

  gone() {
    this.worker.terminate();
    for (const p of this.pieces) for (const m of p.levels ?? []) this.drops(m);
  }
}

const Larger = 1.7, Named = { baitfish: 'Bait', 'reef fish': 'Reef', damselfish: 'Damsel', parrotfish: 'Parrot', jack: 'Jack', shark: 'Shark' };

export class Shoals {
  constructor(drawn, town, under) {
    const { gl, small } = drawn, { kinds, shoals } = town.facts.under;
    Object.assign(this, { gl, small, under, s: linked(gl, program(gl, swimming)), within: small ? 45 : 70, kinds: new Map(), schools: [], data: new Float32Array(128 * 8), away: 0, threats: [] });
    for (const k of kinds) this.kinds.set(k.name, this.mesh(k));
    for (const s of shoals) {
      const kind = FishKind$[Named[s.kind]], shoal = Object.assign(Shoal$.fresh(), { seed: s.seed, kind, home: vec(...s.home), range: s.range, bed: s.bed, every: s.every, strikeFor: s.strikeFor }), n = small ? Math.ceil(kind.count * 0.6) : kind.count;
      this.schools.push({ shoal, kind, name: s.kind, n, at: Array.from({ length: n }, () => vec(0, 0, 0)), going: Array.from({ length: n }, () => vec(0, 0, 0)), beat: new Float32Array(n), school: kind.streams ? Schooling$.make(kind) : null, placed: false, held: 0 });
    }
  }

  mesh(k) {
    const { gl } = this, n = k.at.length / 3, data = new Float32Array(n * 7), m = { ...k, vao: gl.createVertexArray(), count: n, buffers: [gl.createBuffer(), gl.createBuffer()], back: k.back, belly: k.belly };
    for (let t = 0; t < n; t += 3) {
      const [a, b, c] = [0, 1, 2].map((i) => k.at.slice((t + i) * 3, (t + i) * 3 + 3)), u = b.map((v, i) => v - a[i]), v = c.map((w, i) => w - a[i]), x = [u[1] * v[2] - u[2] * v[1], u[2] * v[0] - u[0] * v[2], u[0] * v[1] - u[1] * v[0]], long = Math.hypot(...x) || 1;
      [a, b, c].forEach((p, i) => data.set([...p, Math.max(0, Math.min(1, 0.5 - p[2])), ...x.map((w) => w / long)], (t + i) * 7));
    }
    gl.bindVertexArray(m.vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, m.buffers[0]);
    gl.bufferData(gl.ARRAY_BUFFER, data, gl.STATIC_DRAW);
    for (const [i, size, at] of [[0, 4, 0], [1, 3, 16]]) {
      gl.enableVertexAttribArray(i);
      gl.vertexAttribPointer(i, size, gl.FLOAT, false, 28, at);
    }
    gl.bindBuffer(gl.ARRAY_BUFFER, m.buffers[1]);
    gl.bufferData(gl.ARRAY_BUFFER, 128 * 32, gl.DYNAMIC_DRAW);
    for (const i of [2, 3]) {
      gl.enableVertexAttribArray(i);
      gl.vertexAttribPointer(i, 4, gl.FLOAT, false, 32, (i - 2) * 16);
      gl.vertexAttribDivisor(i, 1);
    }
    gl.bindVertexArray(null);
    return m;
  }

  step(dt, clock, eye, inWater) {
    const { level } = this.under, me = vec(...eye), near = this.schools.filter((s) => Math.hypot(s.shoal.home.x - eye[0], s.shoal.home.z - eye[2]) - s.shoal.range < this.within);
    this.near = near;
    this.threats = [];
    for (const s of near) {
      s.middle = s.kind.hunter ? s.shoal.Lurk((clock / 38) * Turn / 4) : s.shoal.Middle(clock);
      s.middle.y += level;
      s.bed = level - Math.max(0.9, this.under.bedAt(s.middle.x, s.middle.z));
      s.middle.y = Math.max(s.middle.y, s.bed + 0.6);
      if (!s.placed) this.places(s, level);
      if (s.kind.hunter) this.threats.push(...s.at);
    }
    for (const s of near) {
      s.held += dt;
      if (this.small && s.held < 0.03) continue;
      const by = Math.min(0.05, s.held);
      s.held = 0;
      if (s.kind.hunter) this.hunts(s, by);
      else if (s.school) s.school.Swim(s.at, s.going, s.middle, level, s.bed, this.threats, inWater, me, by);
      else this.hovers(s, by, level, inWater, me);
      for (let i = 0; i < s.n; i++) {
        const v = s.going[i];
        s.beat[i] = (s.beat[i] + by * (5 + (9 * Math.hypot(v.x, v.y, v.z)) / s.kind.cruise)) % Turn;
      }
    }
  }

  places(s, level) {
    const way = vec(0.8, 0, 0.6);
    if (s.school) s.school.Place(s.at, s.going, s.middle, way, level, s.bed);
    else s.at.forEach((p, i) => {
      const a = i * 2.39996, r = s.kind.apart * Math.sqrt(i + 0.5) * 0.8;
      Object.assign(p, { x: s.middle.x + Math.cos(a) * r, y: s.middle.y + Math.sin(i * 1.7) * r * 0.35, z: s.middle.z + Math.sin(a) * r });
      Object.assign(s.going[i], { x: Math.cos(a + 1.5) * s.kind.cruise, y: 0, z: Math.sin(a + 1.5) * s.kind.cruise });
    });
    s.beat.forEach((_, i) => (s.beat[i] = (i * 0.73) % Turn));
    s.placed = true;
  }

  hovers(s, dt, level, inWater, me) {
    const { kind, n } = s, hold = kind.apart * Math.sqrt(n) * 0.75;
    for (let i = 0; i < n; i++) {
      const p = s.at[i], v = s.going[i], to = [s.middle.x - p.x, s.middle.y - p.y, s.middle.z - p.z], far = Math.hypot(...to), pull = 0.35 * Math.max(far / Math.max(hold, 0.1) - 0.35, 0), flat = Math.hypot(to[0], to[2]) || 1;
      const want = [to[0] * pull + (to[2] / flat) * kind.cruise * 0.7, to[1] * pull, to[2] * pull - (to[0] / flat) * kind.cruise * 0.7];
      let fear = 0;
      const off = (o, reach, strong) => {
        const a = [p.x - o.x, p.y - o.y, p.z - o.z], d = Math.hypot(...a);
        if (d >= reach || d < 1e-4) return 0;
        const near = 1 - d / reach;
        a.forEach((c, k) => (want[k] += (c / d) * near * strong));
        return near;
      };
      for (let k = 1; k <= 5; k++) off(s.at[(i + k * 7) % n], kind.apart, 2.5);
      for (const t of this.threats) fear = Math.max(fear, off(t, 5.5, 9));
      if (inWater) fear = Math.max(fear, off(me, 3, 9));
      const k = dt * (1.6 + 4.4 * fear);
      Object.assign(v, { x: v.x + want[0] * k, y: (v.y + want[1] * k) * (1 - 1.5 * dt), z: v.z + want[2] * k });
      const speed = Math.hypot(v.x, v.y, v.z), most = kind.cruise * 1.6 + (kind.burst - kind.cruise * 1.6) * fear;
      if (speed > most) for (const c of 'xyz') v[c] *= 1 + (most / speed - 1) * (1 - Math.exp(-dt / 0.3));
      for (const c of 'xyz') p[c] += v[c] * dt;
      p.y = Math.max(s.bed + 0.35, Math.min(level - 0.3, p.y));
    }
  }

  hunts(s, dt) {
    s.at.forEach((p, i) => {
      const a = (i / s.n) * Turn, v = s.going[i], to = [s.middle.x + Math.cos(a) * s.kind.apart - p.x, s.middle.y + 0.3 * Math.sin(a * 2) - p.y, s.middle.z + Math.sin(a) * s.kind.apart - p.z], far = Math.hypot(...to) || 1, pace = s.kind.cruise * Math.min(1.6, 0.6 + far * 0.25), k = 1 - Math.exp(-dt * 1.2);
      ['x', 'y', 'z'].forEach((c, n) => {
        v[c] += ((to[n] / far) * pace - v[c]) * k;
        p[c] += v[c] * dt;
      });
    });
  }

  draw(all, counted) {
    const { gl, s, data } = this;
    gl.useProgram(s.p);
    gl.disable(gl.CULL_FACE);
    told(gl, s, all);
    for (const o of this.near ?? []) {
      const m = this.kinds.get(o.name);
      o.at.forEach((p, i) => {
        const v = o.going[i], speed = Math.hypot(v.x, v.y, v.z), k = 1 / Math.max(speed, 1e-4), strong = Math.max(0.5, Math.min(1.6, 0.5 + (speed / o.kind.cruise) * 0.5));
        data.set([p.x, p.y, p.z, o.kind.length * Larger * (0.85 + 0.03 * ((i * 37) % 10)), v.x * k, v.y * k * 0.7, v.z * k || 1e-3, Math.round(strong * 100) + Math.min(0.999, o.beat[i] / Turn)], i * 8);
      });
      gl.bindBuffer(gl.ARRAY_BUFFER, m.buffers[1]);
      gl.bufferSubData(gl.ARRAY_BUFFER, 0, data.subarray(0, o.n * 8));
      told(gl, s, { back_: m.back, belly_: m.belly });
      gl.bindVertexArray(m.vao);
      gl.drawArraysInstanced(gl.TRIANGLES, 0, m.count, o.n);
      counted.draws++;
      counted.triangles += (m.count / 3) * o.n;
    }
    gl.bindVertexArray(null);
  }

  gone() {
    for (const m of this.kinds.values()) {
      this.gl.deleteVertexArray(m.vao);
      for (const b of m.buffers) this.gl.deleteBuffer(b);
    }
  }
}

function turtleMade() {
  const at = [], normal = [], tint = [], tri = [], put = (p, wing, n, c) => (at.push(...p, wing), normal.push(...n), tint.push(...c), at.length / 4 - 1);
  const dome = (up, down, wide, long, colour) => {
    const rows = 7, round = 18, from = at.length / 4;
    for (let j = 0; j <= rows; j++)
      for (let i = 0; i <= round; i++) {
        const a = (i / round) * Turn, l = (j / rows) * Math.PI, y = Math.cos(l), r = Math.sin(l), z = Math.cos(a) * r, x = Math.sin(a) * r, tail = z < 0 ? 1 - 0.26 * z * z : 1;
        put([x * wide * tail, y > 0 ? y * up : y * down, z * long], 0, [x / wide, y / (y > 0 ? up : down), z / long].map((v, _, w) => v / Math.hypot(...w)), colour(x, y, z, a));
      }
    for (let j = 0; j < rows; j++) for (let i = 0; i < round; i++) {
      const p = from + j * (round + 1) + i, q = p + round + 1;
      tri.push(p, q, p + 1, p + 1, q, q + 1);
    }
  };
  dome(0.17, 0.07, 0.36, 0.46, (x, y, z) => {
    if (y < 0.05) return [0.42, 0.37, 0.2];
    const u = Math.abs(((z * 3.2 + 9.5) % 1) - 0.5), v = Math.abs(((x * 3 + (Math.floor(z * 3.2 + 9.5) % 2) * 0.5 + 9) % 1) - 0.5), seam = Math.max(u, v) > 0.4;
    return seam ? [0.13, 0.1, 0.04] : [0.1 + 0.05 * u, 0.075 + 0.05 * v, 0.025];
  });
  const head = at.length / 4;
  dome(0.085, 0.075, 0.085, 0.14, (x, y) => (y > 0 ? [0.12, 0.1, 0.05] : [0.38, 0.34, 0.2]));
  for (let i = head; i < at.length / 4; i++) {
    at[i * 4 + 2] += 0.58;
    at[i * 4 + 1] += 0.02;
  }
  const fin = (root, tip, wide, lift) => {
    const rows = 6, side = Math.sign(root[0]);
    for (const face of [1, -1]) {
      const from = at.length / 4;
      for (let j = 0; j <= rows; j++) {
        const u = j / rows, m = root.map((v, c) => v + (tip[c] - v) * u), w = wide * Math.sin(0.5 + u * 2.35) * (1 - 0.35 * u), back = -0.24 * u * u * wide * 4;
        for (const e of [-1, 0, 1]) put([m[0], m[1] + (e ? 0 : 0.016 * face * (1 - u)), m[2] + e * w + back], side * u * lift, [0, face, 0], (j + e) % 2 ? [0.11, 0.09, 0.04] : [0.17, 0.14, 0.07]);
      }
      for (let j = 0; j < rows; j++) for (let k = 0; k < 2; k++) {
        const p = from + j * 3 + k;
        tri.push(p, p + 3, p + 1, p + 1, p + 3, p + 4);
      }
    }
  };
  for (const s of [-1, 1]) {
    fin([s * 0.27, -0.01, 0.3], [s * 0.88, -0.02, 0.1], 0.1, 1);
    fin([s * 0.22, -0.02, -0.34], [s * 0.42, -0.02, -0.56], 0.075, 0.35);
  }
  return { at, normal, tint, tri };
}

function whaled() {
  const m = whaleMade(), n = m.at.length / 3;
  return { at: Array.from({ length: n }, (_, i) => [...m.at.slice(i * 3, i * 3 + 3), Math.max(0, -(m.at[i * 3 + 2] + 1.5) / 6.5)]).flat(), normal: m.normal, tint: m.tint.map((v) => v * 1.6), tri: m.tri };
}

class Beast {
  constructor(gl, s, m) {
    const n = m.at.length / 4, data = new Float32Array(n * 10);
    for (let i = 0; i < n; i++) data.set([...m.at.slice(i * 4, i * 4 + 4), ...m.normal.slice(i * 3, i * 3 + 3), ...m.tint.slice(i * 3, i * 3 + 3)], i * 10);
    Object.assign(this, { gl, s, count: m.tri.length, vao: gl.createVertexArray(), buffers: [gl.createBuffer(), gl.createBuffer()] });
    gl.bindVertexArray(this.vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, this.buffers[0]);
    gl.bufferData(gl.ARRAY_BUFFER, data, gl.STATIC_DRAW);
    for (const [i, size, at] of [[0, 4, 0], [1, 3, 16], [2, 3, 28]]) {
      gl.enableVertexAttribArray(i);
      gl.vertexAttribPointer(i, size, gl.FLOAT, false, 40, at);
    }
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, this.buffers[1]);
    gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, new Uint16Array(m.tri), gl.STATIC_DRAW);
    gl.bindVertexArray(null);
  }

  draw(all, counted, { at, way, beats, large, much, lean = 0 }) {
    const { gl, s } = this, f = way.map((v) => v / Math.hypot(...way)), l = Math.hypot(f[0], f[2]) || 1, r = [f[2] / l, lean, -f[0] / l], k = Math.hypot(...r);
    gl.useProgram(s.p);
    gl.disable(gl.CULL_FACE);
    told(gl, s, { ...all, stands: at, ahead_: f, side_: r.map((v) => v / k), beats, large, much });
    gl.bindVertexArray(this.vao);
    gl.drawElements(gl.TRIANGLES, this.count, gl.UNSIGNED_SHORT, 0);
    gl.bindVertexArray(null);
    counted.draws++;
    counted.triangles += this.count / 3;
  }

  gone() {
    this.gl.deleteVertexArray(this.vao);
    for (const b of this.buffers) this.gl.deleteBuffer(b);
  }
}

export class Slow {
  constructor(drawn, town, under) {
    const { gl } = drawn, s = linked(gl, program(gl, slow)), said = town.facts.under;
    Object.assign(this, { gl, under, said, turtle: said.turtle ? new Beast(gl, s, turtleMade()) : null, large: said.large ? new Beast(gl, s, whaled()) : null, passes: null, outside: 0 });
    if (said.turtle) {
      const line = said.turtle.line, n = line.length;
      this.lies = (u) => {
        const i = Math.floor(u) % n, t = u - Math.floor(u), p = [-1, 0, 1, 2].map((k) => line[(i + k + n) % n]);
        return [0, 1].map((c) => 0.5 * (2 * p[1][c] + (p[2][c] - p[0][c]) * t + (2 * p[0][c] - 5 * p[1][c] + 4 * p[2][c] - p[3][c]) * t * t + (3 * p[1][c] - p[0][c] - 3 * p[2][c] + p[3][c]) * t * t * t));
      };
    }
  }

  turtleAt(clock) {
    const { every, line } = this.said.turtle, n = line.length, spot = (time) => {
      const u = (((time / every) % 1) + 1) % 1 * n, [x, z] = this.lies(u), breath = (time / 85) % 1, up = soft(breath / 0.12) * (1 - soft((breath - 0.16) / 0.14)), bed = this.under.bedAt(x, z), low = -Math.min(Math.max(bed - 0.75, 0.35), 5.5) + 0.25 * Math.sin(time * 0.21);
      return [x, this.under.level + low + (-0.12 - low) * up, z];
    }, at = spot(clock), on = spot(clock + 0.6), later = spot(clock + 3);
    const way = on.map((v, c) => v - at[c]), then = later.map((v, c) => v - on[c]), turns = (way[0] * then[2] - way[2] * then[0]) / Math.max(Math.hypot(way[0], way[2]) * Math.hypot(then[0], then[2]), 1e-4), stroke = clock * 1.9;
    return { at, way, beats: stroke + 0.35 * Math.sin(stroke * 0.5), large: 1.05, much: 0.42, lean: turns * 0.8 };
  }

  step(dt, clock, eye) {
    this.clock = clock;
    if (!this.large) return;
    const { from, to, over, after } = this.said.large;
    if (!this.passes) {
      const off = this.under.bedAt(eye[0], eye[2]) > over && this.under.depth > 1.5;
      this.outside = off ? this.outside + dt : 0;
      if (this.outside > after) this.passes = { u: 0, from, to };
    } else if (this.passes.u < 1) this.passes.u += (dt * 2) / Math.hypot(...to.map((v, c) => v - from[c]));
  }

  largeAt() {
    const { u, from, to } = this.passes, at = from.map((v, c) => v + (to[c] - v) * u);
    at[1] += 1.6 * Math.sin(u * Math.PI);
    return { at, way: [to[0] - from[0], (to[1] - from[1]) + 1.6 * Math.PI * Math.cos(u * Math.PI), to[2] - from[2]], beats: this.clock * 0.9, large: 0.85, much: 0.5 };
  }

  draw(all, counted) {
    if (this.turtle && this.clock !== undefined) {
      const t = this.turtleAt(this.clock);
      if (Math.hypot(t.at[0] - all.eye[0], t.at[2] - all.eye[2]) < 55) this.turtle.draw(all, counted, t);
    }
    if (this.passes && this.passes.u < 1) this.large.draw(all, counted, this.largeAt());
  }

  gone() {
    this.turtle?.gone();
    this.large?.gone();
  }
}
