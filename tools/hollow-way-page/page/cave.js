// The rock as sent (told.json, skin-*.json): unpacked chunk by chunk, drawn as far as light reaches, laid into the torch's shadow on six sides, with the water, the things lying in it, the flames and the city's far lamps, in the order a picture needs them.
import { eyeMatrix, linked, program, texture, told, within } from './walk/gl.js';
import * as looks from './looks.js';
import { bedded, patterned } from './stone.js';
import { Shapes, bundle, cairn, cord, heap, luck, oldOne, rope, straw } from './tubes.js';

export const Stride = 20;

export async function unpacked(texts) {
  const bytes = texts.map((t) => Uint8Array.from(atob(t), (c) => c.charCodeAt(0)));
  return new Uint8Array(await new Response(new Blob(bytes).stream().pipeThrough(new DecompressionStream('gzip'))).arrayBuffer());
}

export const Back = 0.64, Grain = 1 / 640;
const Sent = 21, folded = (v) => (v & 1 ? -(v + 1) / 2 : v / 2), Sides = [[0, 1, 2], [1, 2, 0], [2, 0, 1]];

export function chunkOf([x, y, z, n, quads, cells, day, glow], from, o, size) {
  const m = cells + 4, cell = size / cells, most = n + 12 * m * 4, corners = new ArrayBuffer(most * Stride), s = new Uint16Array(corners), b = new Uint8Array(corners), g = new Int8Array(corners), where = new Int32Array(n), place = chunkOf.place ??= new Int32Array(110 ** 3), wide = Stride / 2, border = new Uint8Array(n);
  for (let i = 0, was = 0; i < n; i++) {
    was += from[o + i] | (from[o + n + i] << 8) | (from[o + n * 2 + i] << 16);
    where[i] = was;
    place[was] = i;
    const c = [was % m, Math.floor(was / m) % m, Math.floor(was / m / m)];
    for (let k = 0; k < 3; k++) {
      s[i * wide + k] = Math.round(((c[k] - 1 + from[o + n * (3 + k) + i] / 127) * cell + Back) / Grain);
      if (c[k] < 1 || c[k] >= cells) border[i] = 1;
    }
  }
  const crossed = from.subarray(o + n * 6, o + n * 7);
  o += n * 7;
  for (let k = 6; k < Stride; k++, o += n) for (let i = 0, was = 0; i < n; i++) b[i * Stride + k] = was = (was + folded(from[o + i])) & 255;
  const ends = [], once = new Map(), off = [1, m, m * m], apart = (p, q) => (s[p * wide] - s[q * wide]) ** 2 + (s[p * wide + 1] - s[q * wide + 1]) ** 2 + (s[p * wide + 2] - s[q * wide + 2]) ** 2;
  const met = (p, q) => {
    if (!border[p] || !border[q]) return;
    const key = Math.min(p, q) * 65536 + Math.max(p, q);
    if (!once.delete(key)) once.set(key, [p, q]);
  };
  for (let i = 0; i < n; i++) for (let k = 0; k < 3; k++) {
    if (!(crossed[i] & (1 << k))) continue;
    const at = where[i], u = off[Sides[k][1]], v = off[Sides[k][2]];
    let p = [i, place[at - u], place[at - u - v], place[at - v]];
    if (apart(p[0], p[2]) > apart(p[1], p[3])) p = [p[1], p[2], p[3], p[0]];
    if (crossed[i] & 8) [p[1], p[3]] = [p[3], p[1]];
    ends.push(p[0], p[2], p[1], p[0], p[3], p[2]);
    met(p[2], p[1]);
    met(p[1], p[0]);
    met(p[0], p[3]);
    met(p[3], p[2]);
  }
  const under = new Map(), deep = (cell + 0.16) / Grain;
  let many = n;
  const sunk = (i) => {
    if (under.has(i)) return under.get(i);
    b.copyWithin(many * Stride, i * Stride, (i + 1) * Stride);
    for (let k = 0; k < 3; k++) s[many * wide + k] = Math.max(0, s[i * wide + k] - (g[i * Stride + 8 + k] / 127) * deep);
    under.set(i, many);
    return many++;
  };
  for (const [p, q] of once.values()) {
    if (many + 2 > most) break;
    const c = sunk(p), d = sunk(q);
    ends.push(c, q, p, c, d, q);
  }
  return { lo: [x, y, z], count: ends.length, day, glow, corners: corners.slice(0, many * Stride), ends: new Uint16Array(ends), next: o };
}

function noises() {
  const n = 32, v = Float32Array.from({ length: n * n * n }, (_, i) => luck(i, 5)), at = (x, y, z) => v[((z + n) % n) * n * n + ((y + n) % n) * n + ((x + n) % n)], out = new Uint8Array(n * n * n * 4), whole = new Float32Array(n * n * n);
  for (let z = 0; z < n; z++) for (let y = 0; y < n; y++) for (let x = 0; x < n; x++) whole[z * n * n + y * n + x] = at(x, y, z) * 0.4 + (at(x + 1, y, z) + at(x - 1, y, z) + at(x, y + 1, z) + at(x, y - 1, z) + at(x, y, z + 1) + at(x, y, z - 1)) * 0.1;
  const w = (x, y, z) => whole[((z + n) % n) * n * n + ((y + n) % n) * n + ((x + n) % n)];
  for (let z = 0, i = 0; z < n; z++) for (let y = 0; y < n; y++) for (let x = 0; x < n; x++, i += 4) {
    out[i] = 128 + (w(x - 1, y, z) - w(x + 1, y, z)) * 260;
    out[i + 1] = 128 + (w(x, y - 1, z) - w(x, y + 1, z)) * 260;
    out[i + 2] = 128 + (w(x, y, z - 1) - w(x, y, z + 1)) * 260;
    out[i + 3] = Math.max(0, Math.min(255, (w(x, y, z) - 0.5) * 420 + 128));
  }
  return { n, out };
}

const Faces = [[[1, 0, 0], [0, 0, -1], [0, -1, 0]], [[-1, 0, 0], [0, 0, 1], [0, -1, 0]], [[0, 1, 0], [1, 0, 0], [0, 0, 1]], [[0, -1, 0], [1, 0, 0], [0, 0, -1]], [[0, 0, 1], [1, 0, 0], [0, -1, 0]], [[0, 0, -1], [-1, 0, 0], [0, -1, 0]]];
const dot = (a, b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2];

export function faceMatrix(at, [f, r, u], near = 0.05, far = 16) {
  const k = (far + near) / (far - near), w = (-2 * far * near) / (far - near);
  return new Float32Array([r[0], u[0], f[0] * k, f[0], r[1], u[1], f[1] * k, f[1], r[2], u[2], f[2] * k, f[2], -dot(r, at), -dot(u, at), -dot(f, at) * k + w, -dot(f, at)]);
}

export class Cave {
  constructor(gl, said, bytes, { shadowWide = 512, reach = 16 } = {}) {
    Object.assign(this, { gl, said, reach, shadowWide, counted: { draws: 0, triangles: 0 } });
    this.programs = Object.fromEntries(['rock', 'deep', 'thing', 'water', 'flame', 'outside', 'hall', 'lamps', 'beam', 'limb', 'limbDeep'].map((k) => [k, linked(gl, program(gl, looks[k]))]));
    let o = 0;
    this.chunks = said.chunks.map((c) => {
      const made = chunkOf(c, bytes, o, said.size);
      o = made.next;
      return this.laid(made);
    });
    const { n, out } = noises();
    this.noises = gl.createTexture();
    gl.bindTexture(gl.TEXTURE_3D, this.noises);
    gl.texImage3D(gl.TEXTURE_3D, 0, gl.RGBA8, n, n, n, 0, gl.RGBA, gl.UNSIGNED_BYTE, out);
    gl.generateMipmap(gl.TEXTURE_3D);
    gl.texParameteri(gl.TEXTURE_3D, gl.TEXTURE_MIN_FILTER, gl.LINEAR_MIPMAP_LINEAR);
    this.stone = { hollows: patterned(gl, 'hollows'), broken: patterned(gl, 'broken'), grit: patterned(gl, 'grain'), beds: bedded(gl, said.beds) };
    this.shadow = this.cube();
    this.things = this.shapes(this.lying());
    this.water = this.waters();
    this.stand = this.cityStandIn();
    this.held = this.dynamic();
    this.loose = this.dynamic();
    this.empty = gl.createVertexArray();
    this.mirror = null;
  }

  laid({ lo, corners, ends, day, glow, count }) {
    const gl = this.gl, vao = gl.createVertexArray(), a = gl.createBuffer(), e = gl.createBuffer(), size = this.said.size;
    gl.bindVertexArray(vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, a);
    gl.bufferData(gl.ARRAY_BUFFER, corners, gl.STATIC_DRAW);
    gl.enableVertexAttribArray(0);
    gl.vertexAttribIPointer(0, 3, gl.UNSIGNED_SHORT, Stride, 0);
    gl.enableVertexAttribArray(1);
    gl.vertexAttribPointer(1, 4, gl.BYTE, true, Stride, 8);
    gl.enableVertexAttribArray(2);
    gl.vertexAttribPointer(2, 4, gl.UNSIGNED_BYTE, true, Stride, 12);
    gl.enableVertexAttribArray(3);
    gl.vertexAttribPointer(3, 2, gl.BYTE, true, Stride, 6);
    gl.enableVertexAttribArray(4);
    gl.vertexAttribPointer(4, 4, gl.UNSIGNED_BYTE, true, Stride, 16);
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, e);
    gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, ends, gl.STATIC_DRAW);
    gl.bindVertexArray(null);
    return { vao, lo, hi: lo.map((v) => v + size), lit: day > 0.002 || glow > 0.002, count };
  }

  cube() {
    const gl = this.gl, t = gl.createTexture();
    gl.bindTexture(gl.TEXTURE_CUBE_MAP, t);
    gl.texStorage2D(gl.TEXTURE_CUBE_MAP, 1, gl.DEPTH_COMPONENT24, this.shadowWide, this.shadowWide);
    for (const [k, v] of [[gl.TEXTURE_MIN_FILTER, gl.LINEAR], [gl.TEXTURE_MAG_FILTER, gl.LINEAR], [gl.TEXTURE_COMPARE_MODE, gl.COMPARE_REF_TO_TEXTURE], [gl.TEXTURE_COMPARE_FUNC, gl.LEQUAL]]) gl.texParameteri(gl.TEXTURE_CUBE_MAP, k, v);
    this.sides = Faces.map((_, i) => {
      const f = gl.createFramebuffer();
      gl.bindFramebuffer(gl.FRAMEBUFFER, f);
      gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.DEPTH_ATTACHMENT, gl.TEXTURE_CUBE_MAP_POSITIVE_X + i, t, 0);
      gl.drawBuffers([gl.NONE]);
      return f;
    });
    gl.bindFramebuffer(gl.FRAMEBUFFER, null);
    return t;
  }

  dynamic() {
    const gl = this.gl, vao = gl.createVertexArray(), buffer = gl.createBuffer();
    gl.bindVertexArray(vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, buffer);
    [[0, 3, 0], [1, 3, 12], [2, 4, 24]].forEach(([i, n, at]) => {
      gl.enableVertexAttribArray(i);
      gl.vertexAttribPointer(i, n, gl.FLOAT, false, 40, at);
    });
    gl.bindVertexArray(null);
    return { vao, buffer, count: 0 };
  }

  fill(into, s) {
    const gl = this.gl;
    gl.bindBuffer(gl.ARRAY_BUFFER, into.buffer);
    gl.bufferData(gl.ARRAY_BUFFER, new Float32Array(s.v), gl.DYNAMIC_DRAW);
    into.count = s.v.length / 10;
    return into;
  }

  shapes(parts) {
    return parts.map(([at, near, s]) => ({ ...this.fill(this.dynamic(), s), at, near }));
  }

  lying() {
    const all = [], put = (at, near, make) => {
      const s = new Shapes();
      make(s);
      if (s.v.length) all.push([at, near, s]);
    };
    for (const line of this.said.cords) for (let i = 0; i + 1 < line.length; i += 40) {
      const part = line.slice(i, i + 41);
      put(part[Math.floor(part.length / 2)], 15, (s) => cord(s, part));
    }
    for (let i = 0; i + 1 < this.said.line.length; i += 6) put(this.said.line[i], 22, (s) => rope(s, this.said.line.slice(i, i + 7)));
    put(this.said.line[1], 20, (s) => s.ball(this.said.line[0], [0.09, 0.09, 0.05], [0.2, 0.17, 0.14, 0.4], 0.1, 2).ball(this.said.line[4], [0.17, 0.13, 0.17], [0.3, 0.29, 0.27, 0.2], 0.3, 5));
    for (const h of this.said.holds) if (h.rope) put(h.from, 18, (s) => rope(s, [[h.to[0], h.to[1] - 0.35, h.to[2] + 0.02], [h.from[0], h.from[1] - 1, h.from[2]]]).tube([[0, -0.35, 0.02], [0, -0.18, 0.06], [0.01, -0.1, 0.2], [0, -0.13, 0.5], [-0.08, -0.2, 1.1], [-0.05, -0.24, 1.8], [-0.2, -0.24, 2.6]].map((d) => d.map((v, i) => v + h.to[i])), 0.016, [0.46, 0.36, 0.21, 0.05]));
    const byPlace = Map.groupBy ? Map.groupBy(this.said.straws, ([at]) => `${at[0] >> 3} ${at[2] >> 3}`) : new Map([['all', this.said.straws]]);
    for (const some of byPlace.values()) put(some[0][0], 13, (s) => some.forEach(([at, tall]) => straw(s, at, tall)));
    for (const { mark, at } of this.said.marks) put(at, 16, (s) => {
      if (mark === 'Torches') bundle(s, at, luck(at[0]) * 6);
      if (mark === 'Cairn') cairn(s, at);
      if (mark === 'LooseStones') heap(s, at, 14);
      if (mark === 'Bones') oldOne(s, at);
    });
    return all;
  }

  waters() {
    const gl = this.gl;
    return this.said.water.map((w) => {
      const v = [];
      if (w.name === 'sea') w.rows.push([-500, -400, -14, 400]);
      if (w.rows) for (const [x0, z0, x1, z1] of w.rows) for (const [x, z] of [[x0, z0], [x1, z0], [x0, z1], [x1, z0], [x1, z1], [x0, z1]]) v.push(x, w.level, z, 0);
      else for (let i = 0; i + 1 < w.ribs.length; i++) for (const p of [w.ribs[i][0], w.ribs[i][1], w.ribs[i + 1][0], w.ribs[i][1], w.ribs[i + 1][1], w.ribs[i + 1][0]]) v.push(...p, 1);
      const vao = gl.createVertexArray(), b = gl.createBuffer(), lo = [0, 1, 2].map((k) => Math.min(...v.filter((_, i) => i % 4 === k)) - 0.1), hi = [0, 1, 2].map((k) => Math.max(...v.filter((_, i) => i % 4 === k)) + 0.1);
      gl.bindVertexArray(vao);
      gl.bindBuffer(gl.ARRAY_BUFFER, b);
      gl.bufferData(gl.ARRAY_BUFFER, new Float32Array(v), gl.STATIC_DRAW);
      gl.enableVertexAttribArray(0);
      gl.vertexAttribPointer(0, 4, gl.FLOAT, false, 0, 0);
      gl.bindVertexArray(null);
      return { ...w, vao, count: v.length / 4, lo, hi };
    });
  }

  cityStandIn() {
    const s = new Shapes(), lamps = [], stone = [0.3, 0.27, 0.23, 0], pale = [0.55, 0.51, 0.43, 0], wide = 28, high = 14, middle = [428, 50], round = [118, 104], wall = (i, j) => {
      const a = (i / wide) * Math.PI * 2, b = (j / high) * Math.PI * 0.5, k = 1 + 0.16 * (luck(i % wide, j) - 0.5) + 0.05 * Math.sin(i * 1.7);
      return [middle[0] + Math.cos(a) * round[0] * Math.cos(b) ** 0.6 * k, -2 + 92 * Math.sin(b) * (0.94 + 0.12 * luck(i % wide, j + 40)), middle[1] + Math.sin(a) * round[1] * Math.cos(b) ** 0.6 * k];
    };
    for (let i = 0; i < wide; i++) for (let j = 0; j < high; j++) {
      const a = wall(i, j), b = wall(i + 1, j), c = wall(i, j + 1), d = wall(i + 1, j + 1), n = [middle[0] - a[0], 20, middle[1] - a[2]], m = Math.hypot(...n), f = n.map((v) => v / m);
      s.tri(a, b, c, f, f, f, stone);
      s.tri(b, d, c, f, f, f, stone);
    }
    for (let t = 0; t < 6; t++) s.tube(Array.from({ length: 19 }, (_, i) => {
      const a = -1.45 + (i / 18) * 2.9, r = 62 + t * 9 + 5 * Math.sin(i * 1.3 + t);
      return [388 + Math.cos(a) * r, -1.5 + t * 3.2, 50 + Math.sin(a) * r * 1.02];
    }), 6.6, pale, 8, 0.7);
    for (let t = 0; t < 6; t++) for (let i = 0; i < 24; i++) {
      if (luck(i, t) < 0.2) continue;
      const a = -1.36 + ((i + luck(i, t + 9) * 0.6) / 23) * 2.7, r = 61 + t * 9 + (luck(i, t + 3) - 0.5) * 3, x = 388 + Math.cos(a) * r, y = 3.2 + t * 3.2, z = 50 + Math.sin(a) * r * 1.02, h = 1.8 + 2.6 * luck(i, t + 5), w = 2 + 1.5 * luck(i, t + 7);
      s.box([x, y + h, z], [w, h, w * 0.8], a, [0.4, 0.34, 0.27, 0]);
      const c = [x - Math.cos(a) * (w + 0.3), y + 1.6 + h * 0.4, z - Math.sin(a) * (w + 0.3)];
      lamps.push([...c, 0.55 + 0.75 * luck(i, t + 11)]);
      for (let k = 0; k < 3; k++) if (luck(i * 3 + k, t + 13) > 0.38) lamps.push([c[0], y + 0.8 + luck(k + i, t + 15) * h * 1.6, c[2] + (k - 1) * w * 0.55, 0.22 + 0.3 * luck(k, i + t)]);
    }
    for (const [x, z, r] of [[396, 8, 5], [410, 101, 6], [462, 40, 5]]) s.tube(Array.from({ length: 9 }, (_, i) => [x + Math.sin(i) * 0.6, -2 + i * 11.6, z]), Array.from({ length: 9 }, (_, i) => r * (0.55 + 0.75 * Math.abs(i / 8 - 0.45) ** 1.4 * 1.8)), pale, 12);
    for (let i = 0; i < 9; i++) lamps.push([345 + 38 * luck(i, 21), 1.1, 22 + 58 * luck(i, 22), 0.6]);
    for (let i = 0; i < 7; i++) lamps.push([412 + 50 * luck(i, 31), 34 + 26 * luck(i, 32), 24 + 60 * luck(i, 33), 0.4]);
    const gl = this.gl, vao = gl.createVertexArray(), b = gl.createBuffer();
    gl.bindVertexArray(vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, b);
    gl.bufferData(gl.ARRAY_BUFFER, new Float32Array(lamps.flatMap((l, i) => [...l, luck(i, 50)])), gl.STATIC_DRAW);
    [[0, 4, 0], [1, 1, 16]].forEach(([i, n, at]) => {
      gl.enableVertexAttribArray(i);
      gl.vertexAttribPointer(i, n, gl.FLOAT, false, 20, at);
      gl.vertexAttribDivisor(i, 1);
    });
    gl.bindVertexArray(null);
    return { hall: this.fill(this.dynamic(), s), lamps: { vao, count: lamps.length } };
  }

  count(n, times = 1) {
    this.counted.draws++;
    this.counted.triangles += (n / 3) * times;
  }

  use(name, values) {
    const s = this.programs[name];
    this.gl.useProgram(s.p);
    told(this.gl, s, values);
  }

  near(at, reach, seen, lit) {
    return this.chunks.filter((c) => {
      let d = 0;
      for (let k = 0; k < 3; k++) d += Math.max(0, c.lo[k] - at[k], at[k] - c.hi[k]) ** 2;
      return (d < reach * reach || (lit && c.lit && d < 6400)) && within(seen, c.lo, c.hi);
    });
  }

  shade(at, crowd) {
    const gl = this.gl;
    gl.viewport(0, 0, this.shadowWide, this.shadowWide);
    gl.enable(gl.DEPTH_TEST);
    gl.depthMask(true);
    gl.colorMask(false, false, false, false);
    gl.activeTexture(gl.TEXTURE15);
    gl.bindTexture(gl.TEXTURE_CUBE_MAP, null);
    Faces.forEach((face, i) => {
      const seen = faceMatrix(at, face);
      gl.bindFramebuffer(gl.FRAMEBUFFER, this.sides[i]);
      gl.clear(gl.DEPTH_BUFFER_BIT);
      this.use('deep', { seen, grain: Grain, back: Back });
      for (const c of this.near(at, 9, seen, false)) {
        told(gl, this.programs.deep, { lo: c.lo });
        gl.bindVertexArray(c.vao);
        gl.drawElements(gl.TRIANGLES, c.count, gl.UNSIGNED_SHORT, 0);
        this.count(c.count);
      }
      if (this.limbs?.list.length) {
        this.use('limbDeep', { seen });
        this.limbs.draw(this.programs.limbDeep, (p, v) => told(gl, p, v), true, (n) => this.count(n));
      }
      crowd?.shade(seen);
    });
    gl.colorMask(true, true, true, true);
    gl.bindFramebuffer(gl.FRAMEBUFFER, null);
  }

  solid(view, all, under, held) {
    const gl = this.gl;
    this.use('rock', { ...all, seen: view.seen, eye: view.eye, grain: Grain, back: Back, under });
    for (const c of this.near(view.at ?? view.eye, all.reach ?? this.reach, view.seen, true)) {
      told(gl, this.programs.rock, { lo: c.lo });
      gl.bindVertexArray(c.vao);
      gl.drawElements(gl.TRIANGLES, c.count, gl.UNSIGNED_SHORT, 0);
      this.count(c.count);
    }
    this.use('thing', { ...all, seen: view.seen, eye: view.eye, under, at0: [0, 0, 0] });
    for (const t of [...this.things, { ...this.loose, at: view.eye, near: 1 }, ...(held ? [{ ...this.held, at: view.eye, near: 1 }] : [])]) {
      if (!t.count || Math.hypot(...t.at.map((v, i) => v - view.eye[i])) > t.near + 6) continue;
      told(gl, this.programs.thing, { held: t.vao === this.held.vao ? 1 : 0 });
      gl.bindVertexArray(t.vao);
      gl.drawArrays(gl.TRIANGLES, 0, t.count);
      this.count(t.count);
    }
  }

  city(view, all, flip) {
    const gl = this.gl;
    this.use('hall', { ...all, seen: view.seen, eye: view.eye, flip });
    gl.bindVertexArray(this.stand.hall.vao);
    gl.drawArrays(gl.TRIANGLES, 0, this.stand.hall.count);
    this.count(this.stand.hall.count);
  }

  flat(view, all, flip) {
    const gl = this.gl;
    this.use('lamps', { ...all, seen: view.seen, eye: view.eye, flip, tall: view.aspect });
    gl.bindVertexArray(this.stand.lamps.vao);
    gl.drawArraysInstanced(gl.TRIANGLE_STRIP, 0, 4, this.stand.lamps.count);
    this.count(6, this.stand.lamps.count);
  }

  target(w, h) {
    const gl = this.gl;
    if (this.mirror?.w === w && this.mirror.h === h) return this.mirror;
    if (this.mirror) {
      gl.deleteTexture(this.mirror.colour);
      gl.deleteRenderbuffer(this.mirror.depth);
      gl.deleteFramebuffer(this.mirror.frame);
    }
    const colour = texture(gl, { wide: w, deep: h, inside: gl.RGBA8, format: gl.RGBA, type: gl.UNSIGNED_BYTE, filter: gl.LINEAR }), depth = gl.createRenderbuffer(), frame = gl.createFramebuffer();
    gl.bindRenderbuffer(gl.RENDERBUFFER, depth);
    gl.renderbufferStorage(gl.RENDERBUFFER, gl.DEPTH_COMPONENT24, w, h);
    gl.bindFramebuffer(gl.FRAMEBUFFER, frame);
    gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.COLOR_ATTACHMENT0, gl.TEXTURE_2D, colour, 0);
    gl.framebufferRenderbuffer(gl.FRAMEBUFFER, gl.DEPTH_ATTACHMENT, gl.RENDERBUFFER, depth);
    gl.bindFramebuffer(gl.FRAMEBUFFER, null);
    return (this.mirror = { w, h, colour, depth, frame });
  }

  draw({ eye, way, up, fov, wide, high, all, flames, shaft = 0, crowd, held = true, behind = false }) {
    const gl = this.gl, aspect = wide / high, view = { ...eyeMatrix(eye, way, fov, aspect, 0.04, 330, up), eye, aspect };
    this.counted = { draws: 0, triangles: 0 };
    const seenIn = { ...all, ...this.stone, noises: this.noises, shadow: this.shadow, shaft: [414, 4, 62, shaft] };
    crowd?.take(view);
    if (all.shadowed) this.shade(all.shadowAt, crowd);
    const pools = this.water.filter((w) => w.rows && within(view.seen, w.lo, w.hi) && eye[1] > w.level + 0.05 && Math.hypot(Math.max(0, w.lo[0] - eye[0], eye[0] - w.hi[0]), Math.max(0, w.lo[2] - eye[2], eye[2] - w.hi[2])) < 14), runs = all.below[3] > 0 ? this.water.find((w) => w.ribs && within(view.seen, w.lo, w.hi) && [0, 2].every((k) => eye[k] > w.lo[k] - 1.5 && eye[k] < w.hi[k] + 1.5)) : null, pool = this.plain ? null : pools[0] ?? (runs && { level: (all.torches[1] + all.below[1]) / 2, runs });
    gl.enable(gl.DEPTH_TEST);
    gl.disable(gl.BLEND);
    if (pool) {
      const w = Math.max(1, wide >> 1), h = Math.max(1, high >> 1), m = this.target(w, h), seen = new Float32Array(view.seen);
      for (let k = 0; k < 4; k++) {
        seen[12 + k] += seen[4 + k] * 2 * pool.level;
        seen[4 + k] *= -1;
      }
      gl.bindFramebuffer(gl.FRAMEBUFFER, m.frame);
      gl.viewport(0, 0, w, h);
      gl.clearColor(...(pool.name === 'sea' && eye[0] < 26 ? [0.72, 0.8, 0.84] : [0, 0, 0]), 1);
      gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
      this.solid({ seen, eye: [eye[0], 2 * pool.level - eye[1], eye[2]], at: eye }, { ...seenIn, reach: 13 }, pool.level - 0.02, false);
      this.fires({ ...view, seen }, flames, seenIn);
      gl.bindFramebuffer(gl.FRAMEBUFFER, null);
    }
    gl.viewport(0, 0, wide, high);
    gl.clearColor(0, 0, 0, 1);
    gl.clear(gl.DEPTH_BUFFER_BIT | (behind ? 0 : gl.COLOR_BUFFER_BIT));
    if (eye[0] < 72) {
      gl.depthMask(false);
      this.use('outside', { ...seenIn, back: view.back, eye });
      gl.bindVertexArray(this.empty);
      gl.drawArrays(gl.TRIANGLE_STRIP, 0, 4);
      gl.depthMask(true);
    }
    const city = eye[0] > 284 && !behind;
    if (city) {
      this.city(view, seenIn, 1);
      this.city(view, seenIn, 0);
    }
    this.solid(view, seenIn, -99, held);
    crowd?.draw(view, seenIn);
    if (held && this.limbs?.list.length) {
      gl.depthRange(0, 0.05);
      this.use('limb', { ...seenIn, seen: view.seen, eye, strong: all.torches[3] });
      this.limbs.draw(this.programs.limb, (p, v) => told(gl, p, v), false, (n) => this.count(n));
      gl.depthRange(0, 1);
    }
    gl.enable(gl.BLEND);
    gl.depthMask(false);
    gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
    for (const w of this.water) {
      if (!within(view.seen, w.lo, w.hi) || Math.hypot(Math.max(0, w.lo[0] - eye[0], eye[0] - w.hi[0]), Math.max(0, w.lo[2] - eye[2], eye[2] - w.hi[2])) > 30) continue;
      this.use('water', { ...seenIn, seen: view.seen, eye, mirror: pool && (w === pool || w === pool.runs) ? this.mirror.colour : null, mirrored: pool && (w === pool || w === pool.runs) ? 1 : 0, still: w.name === 'still' ? 1 : 0, screen: [wide, high] });
      gl.bindVertexArray(w.vao);
      gl.drawArrays(gl.TRIANGLES, 0, w.count);
      this.count(w.count);
    }
    gl.blendFunc(gl.ONE, gl.ONE_MINUS_SRC_ALPHA);
    if (city) {
      this.flat(view, seenIn, 1);
      this.flat(view, seenIn, 0);
      if (shaft > 0) {
        this.use('beam', { ...seenIn, seen: view.seen, eye, top: [440, 92, 34], foot: [414, 3, 62], strong: shaft });
        gl.disable(gl.DEPTH_TEST);
        gl.bindVertexArray(this.empty);
        gl.drawArrays(gl.TRIANGLE_STRIP, 0, 4);
        gl.enable(gl.DEPTH_TEST);
      }
    }
    this.fires(view, flames, seenIn);
    gl.depthMask(true);
    gl.disable(gl.BLEND);
    return view;
  }

  fires(view, flames, all) {
    const gl = this.gl;
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.ONE, gl.ONE_MINUS_SRC_ALPHA);
    gl.depthMask(false);
    gl.bindVertexArray(this.empty);
    flames.forEach(({ foot, lean, strong }, i) => {
      if (strong <= 0.02) return;
      const k = 0.55 + 0.45 * Math.min(1, strong / 3);
      for (const halo of [1, 0]) {
        this.use('flame', { ...all, seen: view.seen, foot: halo ? [foot[0], foot[1] - 0.35, foot[2]] : foot, right: view.r, lean: halo ? [0, 0, 0] : lean, size: halo ? [1.3, 1.3] : [0.15 * k, 0.33 * k], strong, halo, salt: i * 0.37 });
        if (halo && !i) gl.disable(gl.DEPTH_TEST);
        gl.drawArrays(gl.TRIANGLE_STRIP, 0, 4);
        gl.enable(gl.DEPTH_TEST);
      }
    });
    gl.depthMask(true);
    gl.disable(gl.BLEND);
  }
}

