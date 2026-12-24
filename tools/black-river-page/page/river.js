// The river as sent (told.json, skin-*.json, river-*.json), drawn: the rock near the lamp and where day comes in, the lamp's shadow on six sides with the raft and her crew in it, all of it once more upside down for the black water, the raft and her things, foam and spray, flames, and at the end the town over its lake.
import { eyeMatrix, linked, program, texture, told, within } from './walk/gl.js';
import * as looks from './looks.js';
import { flame } from './cave/looks.js';
import { faceMatrix, unpacked } from './cave/cave.js';
import { patterned } from './cave/stone.js';
import { Shapes, bundle, cairn, cord, heap, luck, rope, rung } from './cave/tubes.js';

export { unpacked };
const Faces = [[[1, 0, 0], [0, 0, -1], [0, -1, 0]], [[-1, 0, 0], [0, 0, 1], [0, -1, 0]], [[0, 1, 0], [1, 0, 0], [0, 0, 1]], [[0, -1, 0], [1, 0, 0], [0, 0, -1]], [[0, 0, 1], [1, 0, 0], [0, -1, 0]], [[0, 0, -1], [-1, 0, 0], [0, -1, 0]]];
export const Still = new Float32Array([1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1]);
const Specks = 900;

function chunkOf([x, y, z, n, tris, day, glow, coarse], from, o) {
  const corners = new ArrayBuffer(n * 16), s = new Uint16Array(corners), b = new Uint8Array(corners), ends = new Uint16Array(tris * 3), back = (v) => (v & 1 ? -(v + 1) / 2 : v / 2);
  for (let k = 0; k < 3; k++, o += n * 2) for (let i = 0, was = 0; i < n; i++) s[i * 8 + k] = was = (was + back(from[o + i] | (from[o + n + i] << 8))) & 65535;
  for (let k = 0; k < 8; k++, o += n) for (let i = 0, was = 0; i < n; i++) b[i * 16 + 8 + k] = was = (was + back(from[o + i])) & 255;
  for (let i = 0, was = 0; i < ends.length; i++) ends[i] = was = (was + back(from[o + i] | (from[o + ends.length + i] << 8))) & 65535;
  return { lo: [x, y, z], count: ends.length, day, glow, coarse, corners, ends, next: o + ends.length * 2 };
}

function noises() {
  const n = 32, v = Float32Array.from({ length: n ** 3 }, (_, i) => luck(i, 5)), wrap = (x, y, z) => ((z + n) % n) * n * n + ((y + n) % n) * n + ((x + n) % n), out = new Uint8Array(n ** 3 * 4), whole = new Float32Array(n ** 3), at = (x, y, z) => v[wrap(x, y, z)], w = (x, y, z) => whole[wrap(x, y, z)];
  for (let z = 0; z < n; z++) for (let y = 0; y < n; y++) for (let x = 0; x < n; x++) whole[wrap(x, y, z)] = at(x, y, z) * 0.4 + (at(x + 1, y, z) + at(x - 1, y, z) + at(x, y + 1, z) + at(x, y - 1, z) + at(x, y, z + 1) + at(x, y, z - 1)) * 0.1;
  for (let z = 0, i = 0; z < n; z++) for (let y = 0; y < n; y++) for (let x = 0; x < n; x++, i += 4) {
    out[i] = 128 + (w(x - 1, y, z) - w(x + 1, y, z)) * 260;
    out[i + 1] = 128 + (w(x, y - 1, z) - w(x, y + 1, z)) * 260;
    out[i + 2] = 128 + (w(x, y, z - 1) - w(x, y, z + 1)) * 260;
    out[i + 3] = Math.max(0, Math.min(255, (w(x, y, z) - 0.5) * 420 + 128));
  }
  return { n, out };
}

export class River {
  constructor(gl, said, bytes, wet, { shadowWide = 512, reach = 34 } = {}) {
    Object.assign(this, { gl, said, reach, shadowWide, counted: { draws: 0, triangles: 0 } });
    this.programs = Object.fromEntries(Object.entries({ ...looks, flame }).filter(([, v]) => v?.vert).map(([k, v]) => {
      try {
        return [k, linked(gl, program(gl, v))];
      } catch (e) {
        throw new Error(`${k}: ${e.message}`);
      }
    }));
    let o = 0;
    this.chunks = said.chunks.map((c) => {
      const made = chunkOf(c, bytes, o);
      o = made.next;
      return this.laid(made);
    });
    const { n, out } = noises();
    this.noises = gl.createTexture();
    gl.bindTexture(gl.TEXTURE_3D, this.noises);
    gl.texImage3D(gl.TEXTURE_3D, 0, gl.RGBA8, n, n, n, 0, gl.RGBA, gl.UNSIGNED_BYTE, out);
    gl.generateMipmap(gl.TEXTURE_3D);
    gl.texParameteri(gl.TEXTURE_3D, gl.TEXTURE_MIN_FILTER, gl.LINEAR_MIPMAP_LINEAR);
    this.stone = { hollows: patterned(gl, 'hollows'), broken: patterned(gl, 'broken'), grit: patterned(gl, 'grain') };
    this.shadow = this.cube();
    this.waters(wet);
    this.fall = this.sheet();
    this.empty = gl.createVertexArray();
    this.held = this.dynamic();
    this.loose = this.dynamic();
    this.gear = this.dynamic();
    this.things = this.lying().map(([at, near, s]) => ({ ...this.fill(this.dynamic(), s), at, near }));
    this.specks = { vao: gl.createVertexArray(), buffer: gl.createBuffer(), data: new Float32Array(Specks * 8), count: 0 };
    gl.bindVertexArray(this.specks.vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, this.specks.buffer);
    gl.bufferData(gl.ARRAY_BUFFER, this.specks.data.byteLength, gl.DYNAMIC_DRAW);
    for (const k of [0, 1]) {
      gl.enableVertexAttribArray(k);
      gl.vertexAttribPointer(k, 4, gl.FLOAT, false, 32, k * 16);
      gl.vertexAttribDivisor(k, 1);
    }
    gl.bindVertexArray(null);
    this.towns = null;
  }

  laid({ lo, corners, ends, day, glow, count, coarse }) {
    const gl = this.gl, vao = gl.createVertexArray(), size = this.said.size * coarse;
    gl.bindVertexArray(vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, gl.createBuffer());
    gl.bufferData(gl.ARRAY_BUFFER, corners, gl.STATIC_DRAW);
    gl.enableVertexAttribArray(0);
    gl.vertexAttribIPointer(0, 3, gl.UNSIGNED_SHORT, 16, 0);
    gl.enableVertexAttribArray(1);
    gl.vertexAttribPointer(1, 4, gl.BYTE, true, 16, 8);
    gl.enableVertexAttribArray(2);
    gl.vertexAttribPointer(2, 4, gl.UNSIGNED_BYTE, true, 16, 12);
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, gl.createBuffer());
    gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, ends, gl.STATIC_DRAW);
    gl.bindVertexArray(null);
    return { vao, lo, hi: lo.map((v) => v + size), lit: day > 0.004 || glow > 0.004, count, grain: this.said.grain * coarse, back: size * 0.05 };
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
    for (let i = 0; i < this.said.rungs.length; i += 10) {
      const some = this.said.rungs.slice(i, i + 10);
      put(some[0][0], 16, (s) => some.forEach(([at, out, half]) => rung(s, at, out, half)));
    }
    for (const { mark, at } of this.said.marks) put(at, 18, (s) => {
      if (mark === 'Torches') bundle(s, at, luck(at[0]) * 6);
      if (mark === 'Cairn') cairn(s, at);
      if (mark === 'LooseStones') heap(s, at, 14);
    });
    const rooms = new Map();
    for (const w of this.said.straws) {
      const k = `${Math.floor(w[0] / 10)} ${Math.floor(w[2] / 10)}`;
      rooms.set(k, [...(rooms.get(k) ?? []), w]);
    }
    for (const some of rooms.values()) put(some[0].slice(0, 3), 24, (s) => some.forEach(([x, y, z, low], i) => s.tube([[x, y + 0.05, z], [x, y - 0.03, z], [x + 0.008, y - low * 0.3, z], [x + 0.004, y - low * (0.55 + 0.45 * luck(i, 4)), z + 0.006]], [0.09 * (0.4 + luck(i, 3)), 0.035 * (0.5 + luck(i, 3)), 0.012 + 0.012 * luck(i, 5), 0.003], [0.66, 0.63, 0.56, 0.5], 6)));
    const [a, b] = this.said.line, hang = Array.from({ length: 25 }, (_, i) => a.map((v, k) => v + ((b[k] - v) * i) / 24 - (k === 1 ? 0.32 * Math.sin((i / 24) * Math.PI) : 0)));
    put([(a[0] + b[0]) / 2, a[1], (a[2] + b[2]) / 2], 40, (s) => {
      s.tube(hang, 0.019, [0.46, 0.36, 0.21, 0.05], 7);
      for (const [i, p] of hang.entries()) if (i % 3 === 1) {
        s.ball(p, [0.045, 0.04, 0.045], [0.4, 0.3, 0.17, 0.05], 0.2, i, 6);
        s.tube([p, [p[0], p[1] - 0.13, p[2] + 0.01], [p[0] + 0.02, p[1] - 0.24, p[2]]], [0.02, 0.022, 0.006], [0.52, 0.44, 0.3, 0.02], 5);
      }
      for (const [i, long, lean] of [[13, 1.5, 0.5], [15, 1.1, -0.3], [17, 1.9, 0.25], [18, 0.8, -0.6]]) {
        const p = hang[i];
        s.tube([[p[0], p[1], p[2]], [p[0] + 0.02, p[1] - 0.28, p[2]]], 0.012, [0.4, 0.3, 0.17, 0.05], 5);
        s.tube([[p[0] - lean * long * 0.5, p[1] - 0.3 - 0.2 * long, p[2] - long * 0.42], [p[0], p[1] - 0.34, p[2]], [p[0] + lean * long * 0.5, p[1] - 0.3 + 0.1 * long, p[2] + long * 0.42]], [0.03, 0.085, 0.06], [0.3, 0.25, 0.18, 0.1], 8);
      }
    });
    for (const { horn } of this.said.landings) put(horn, 26, (s) => s.tube([[horn[0], horn[1] - 0.75, horn[2]], [horn[0] + 0.03, horn[1] - 0.2, horn[2]], [horn[0] - 0.04, horn[1] + 0.12, horn[2] + 0.03], [horn[0] - 0.02, horn[1] + 0.3, horn[2] + 0.05]], [0.3, 0.17, 0.14, 0.04], [0.42, 0.4, 0.36, 0.4], 9).tube(Array.from({ length: 15 }, (_, i) => [horn[0] + 0.19 * Math.cos(i * 0.9), horn[1] - 0.12 + i * 0.012, horn[2] + 0.19 * Math.sin(i * 0.9)]), 0.013, [0.3, 0.22, 0.12, 0.02], 5));
    return all;
  }

  wreck(faces, matrix) {
    this.wrecked = { ...faces, body: matrix };
  }

  waters(bytes) {
    const gl = this.gl;
    let o = 0;
    this.squares = this.said.river.squares.map(([x, y, z, n, ends]) => {
      const vao = gl.createVertexArray();
      gl.bindVertexArray(vao);
      gl.bindBuffer(gl.ARRAY_BUFFER, gl.createBuffer());
      gl.bufferData(gl.ARRAY_BUFFER, bytes.subarray(o, o + n * 32), gl.STATIC_DRAW);
      for (const [i, size, at] of [[0, 3, 0], [1, 2, 12], [2, 2, 20]]) {
        gl.enableVertexAttribArray(i);
        gl.vertexAttribPointer(i, size, gl.FLOAT, false, 32, at);
      }
      gl.enableVertexAttribArray(3);
      gl.vertexAttribPointer(3, 4, gl.UNSIGNED_BYTE, true, 32, 28);
      o += n * 32;
      gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, gl.createBuffer());
      gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, bytes.subarray(o, o + ends * 2), gl.STATIC_DRAW);
      o += ends * 2;
      gl.bindVertexArray(null);
      return { vao, count: ends, lo: [x, y - 4, z], hi: [x + this.said.river.tile, y + 5, z + this.said.river.tile] };
    });
    const flat = (level, rows, day) => {
      const v = [];
      for (const [x0, z0, x1, z1] of rows) for (const [x, z] of [[x0, z0], [x0, z1], [x1, z0], [x1, z0], [x0, z1], [x1, z1]]) v.push(x, level, z, x * 0.7, z, 0, 0, day);
      const data = new ArrayBuffer(v.length * 4), f = new Float32Array(data), b = new Uint8Array(data), vao = gl.createVertexArray();
      f.set(v);
      for (let i = 0; i < v.length / 8; i++) b.set([0, 255, day, 255], i * 32 + 28);
      gl.bindVertexArray(vao);
      gl.bindBuffer(gl.ARRAY_BUFFER, gl.createBuffer());
      gl.bufferData(gl.ARRAY_BUFFER, data, gl.STATIC_DRAW);
      for (const [i, size, at] of [[0, 3, 0], [1, 2, 12], [2, 2, 20]]) {
        gl.enableVertexAttribArray(i);
        gl.vertexAttribPointer(i, size, gl.FLOAT, false, 32, at);
      }
      gl.enableVertexAttribArray(3);
      gl.vertexAttribPointer(3, 4, gl.UNSIGNED_BYTE, true, 32, 28);
      gl.bindVertexArray(null);
      return { vao, many: v.length / 8, lo: [Math.min(...rows.map((r) => r[0])), level - 1, Math.min(...rows.map((r) => r[1]))], hi: [Math.max(...rows.map((r) => r[2])), level + 1, Math.max(...rows.map((r) => r[3]))] };
    };
    const far = [];
    for (let x = -900; x < -126; x += 43) for (let z = -900; z < 700; z += 80) far.push([x, z, x + 43, z + 80]);
    this.sheets = [flat(3.96, far, 250), ...this.said.water.filter((w) => w.rows).map((w) => flat(w.level, w.rows, 0)), flat(0.02, Array.from({ length: 180 }, (_, i) => [328 + (i % 12) * 14, -140 + Math.floor(i / 12) * 20, 342 + (i % 12) * 14, -120 + Math.floor(i / 12) * 20]), 0)];
  }

  sheet() {
    const gl = this.gl, v = [], rows = 26, wide = 12, tri = [], from = [161.35, 2.74, -46.2], way = [0.24, 0.97], long = 1.32;
    for (let layer = 0; layer < 2; layer++) {
      const first = v.length / 9;
      for (let r = 0; r <= rows; r++) for (let c = 0; c <= wide; c++) {
        const t = (r / rows) * long, y = from[1] - 4.4 * t * t, out = (3.1 - 0.5 * layer) * t, a = c / wide - 0.5, fallen = Math.min(1, (from[1] - y) / 7.7), w = 5.2 - 0.7 * layer, bow = (0.25 - a * a) * 0.9 * fallen, on = out + bow;
        v.push(from[0] + way[0] * on + way[1] * a * w, y, from[2] + way[1] * on - way[0] * a * w, a * w, y, fallen, a * 2, t, layer);
      }
      for (let r = 0; r < rows; r++) for (let c = 0; c < wide; c++) {
        const a = first + r * (wide + 1) + c, d = a + wide + 1;
        tri.push(a, d, a + 1, a + 1, d, d + 1);
      }
    }
    const vao = gl.createVertexArray();
    gl.bindVertexArray(vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, gl.createBuffer());
    gl.bufferData(gl.ARRAY_BUFFER, new Float32Array(v), gl.STATIC_DRAW);
    for (const [i, n, at] of [[0, 3, 0], [1, 2, 12], [2, 4, 20]]) {
      gl.enableVertexAttribArray(i);
      gl.vertexAttribPointer(i, n, gl.FLOAT, false, 36, at);
    }
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, gl.createBuffer());
    gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, new Uint16Array(tri), gl.STATIC_DRAW);
    gl.bindVertexArray(null);
    return { vao, count: tri.length };
  }

  count(n, times = 1) {
    this.counted.draws++;
    this.counted.triangles += (n / 3) * times;
  }

  use(name, values) {
    const s = this.programs[name];
    this.gl.useProgram(s.p);
    told(this.gl, s, values);
    return s;
  }

  told(s, values) {
    told(this.gl, s, values);
  }

  inView(seen, lo, hi) {
    return within(seen, lo, hi);
  }

  near(at, reach, seen, lit) {
    return this.chunks.filter((c) => {
      let d = 0;
      for (let k = 0; k < 3; k++) d += Math.max(0, c.lo[k] - at[k], at[k] - c.hi[k]) ** 2;
      return (d < reach * reach || (lit && c.lit && d < 14400)) && within(seen, c.lo, c.hi);
    });
  }

  shade(at, raft) {
    const gl = this.gl;
    gl.viewport(0, 0, this.shadowWide, this.shadowWide);
    gl.enable(gl.DEPTH_TEST);
    gl.depthMask(true);
    gl.colorMask(false, false, false, false);
    gl.activeTexture(gl.TEXTURE15);
    gl.bindTexture(gl.TEXTURE_CUBE_MAP, null);
    Faces.forEach((face, i) => {
      const seen = faceMatrix(at, face, 0.05, 24);
      gl.bindFramebuffer(gl.FRAMEBUFFER, this.sides[i]);
      gl.clear(gl.DEPTH_BUFFER_BIT);
      const s = this.use('deep', { seen });
      for (const c of this.near(at, 18, seen, false)) {
        told(gl, s, { lo: c.lo, grain: c.grain, back: c.back });
        gl.bindVertexArray(c.vao);
        gl.drawElements(gl.TRIANGLES, c.count, gl.UNSIGNED_SHORT, 0);
        this.count(c.count);
      }
      const t = this.use('deepThing', { seen });
      for (const [part, body] of [...raft.casts, [this.gear, Still]]) {
        if (!part.count) continue;
        told(gl, t, { body });
        gl.bindVertexArray(part.vao);
        gl.drawArrays(gl.TRIANGLES, 0, part.count);
        this.count(part.count);
      }
    });
    gl.colorMask(true, true, true, true);
    gl.bindFramebuffer(gl.FRAMEBUFFER, null);
  }

  solid(view, all, under, held, raft) {
    const gl = this.gl, s = this.use('rock', { ...all, ...this.stone, seen: view.seen, eye: view.eye, under });
    for (const c of this.near(view.at ?? view.eye, all.reach ?? this.reach, view.seen, true)) {
      told(gl, s, { lo: c.lo, grain: c.grain, back: c.back });
      gl.bindVertexArray(c.vao);
      gl.drawElements(gl.TRIANGLES, c.count, gl.UNSIGNED_SHORT, 0);
      this.count(c.count);
    }
    const t = this.use('thing', { ...all, seen: view.seen, eye: view.eye, under, wood: 0, old: 0, cutAt: -99, held: 0, body: Still }), one = (part, more) => {
      if (!part?.count) return;
      told(gl, t, { wood: 0, old: 0, cutAt: -99, held: 0, body: Still, ...more });
      gl.bindVertexArray(part.vao);
      gl.drawArrays(gl.TRIANGLES, 0, part.count);
      this.count(part.count);
    };
    const from = view.at ?? view.eye;
    for (const p of this.things) if (Math.hypot(...p.at.map((v, i) => v - from[i])) < p.near + 6) one(p, {});
    if (this.wrecked && Math.hypot(this.wrecked.body[12] - from[0], this.wrecked.body[14] - from[2]) < 40) one(this.wrecked, { wood: 1, old: 1, cutAt: -0.35, body: this.wrecked.body });
    for (const [part, body, more] of raft.parts) one(part, { wood: 1, body, ...more });
    one(this.gear, {});
    one(this.loose, {});
    if (held) one(this.held, { held: 1 });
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

  far(view, all, under) {
    const gl = this.gl;
    if (view.eye[0] < -14) {
      gl.depthMask(false);
      this.use('outside', { ...all, back: view.back });
      gl.bindVertexArray(this.empty);
      gl.drawArrays(gl.TRIANGLE_STRIP, 0, 4);
      gl.depthMask(true);
    }
    if (this.towns && view.eye[0] > 286) this.towns.draw(this, view, all, under);
  }

  draw({ eye, way, up, fov, wide, high, all, flames, raft, crowd, level, held = true }) {
    const gl = this.gl, aspect = wide / high, view = { ...eyeMatrix(eye, way, fov, aspect, 0.05, 900, up), eye, aspect };
    this.counted = { draws: 0, triangles: 0 };
    const seenIn = { ...all, noises: this.noises, shadow: this.shadow };
    if (all.shadowed) this.shade(all.shadowAt, raft);
    gl.enable(gl.DEPTH_TEST);
    gl.disable(gl.BLEND);
    const mirrors = !this.plain && level !== null && eye[1] > level + 0.02;
    if (mirrors) {
      const whole = eye[0] > 312 ? 0 : 1, w = Math.max(1, wide >> whole), h = Math.max(1, high >> whole), m = this.target(w, h), seen = new Float32Array(view.seen), back = new Float32Array(view.back);
      for (let k = 0; k < 4; k++) {
        seen[12 + k] += seen[4 + k] * 2 * level;
        seen[4 + k] *= -1;
        back[k * 4 + 1] *= -1;
      }
      const turned = { ...view, seen, back, eye: [eye[0], 2 * level - eye[1], eye[2]], at: eye };
      gl.bindFramebuffer(gl.FRAMEBUFFER, m.frame);
      gl.viewport(0, 0, w, h);
      gl.clearColor(0, 0, 0, 1);
      gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
      this.far(turned, seenIn, level - 0.02);
      this.solid(turned, { ...seenIn, reach: 24 }, level - 0.03, false, raft);
      crowd?.(turned, seenIn);
      this.fires(turned, flames, seenIn);
      gl.bindFramebuffer(gl.FRAMEBUFFER, null);
    }
    gl.viewport(0, 0, wide, high);
    const hazy = this.towns ? Math.max(0, Math.min(1, (eye[0] - 320) / 12)) : 0;
    gl.clearColor(0.13 * hazy, 0.105 * hazy, 0.085 * hazy, 1);
    gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
    this.far(view, seenIn, -99);
    this.solid(view, seenIn, -99, held, raft);
    crowd?.(view, seenIn);
    gl.enable(gl.BLEND);
    gl.depthMask(false);
    gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
    this.use('river', { ...seenIn, seen: view.seen, eye, mirror: mirrors ? this.mirror.colour : this.white(), mirrored_: mirrors ? 1 : 0, screen: [wide, high] });
    for (const s of this.sheets) {
      if (!within(view.seen, s.lo, s.hi) || (s.lo[0] > 0 ? Math.hypot(Math.max(0, s.lo[0] - eye[0]), Math.max(0, s.lo[2] - eye[2], eye[2] - s.hi[2])) > 30 : eye[0] > 0)) continue;
      gl.bindVertexArray(s.vao);
      gl.drawArrays(gl.TRIANGLES, 0, s.many);
      this.count(s.many);
    }
    for (const s of this.squares) {
      if (!within(view.seen, s.lo, s.hi) || Math.hypot(Math.max(0, s.lo[0] - eye[0], eye[0] - s.hi[0]), Math.max(0, s.lo[2] - eye[2], eye[2] - s.hi[2])) > (eye[0] < -20 ? 90 : 42)) continue;
      gl.bindVertexArray(s.vao);
      gl.drawElements(gl.TRIANGLES, s.count, gl.UNSIGNED_SHORT, 0);
      this.count(s.count);
    }
    if (Math.hypot(eye[0] - 162, eye[2] + 44) < 30 && (eye[1] < 1 || eye[2] > -47)) {
      this.use('falls', { ...seenIn, seen: view.seen, eye });
      gl.bindVertexArray(this.fall.vao);
      gl.drawElements(gl.TRIANGLES, this.fall.count, gl.UNSIGNED_SHORT, 0);
      this.count(this.fall.count);
    }
    if (this.specks.count) {
      gl.bindBuffer(gl.ARRAY_BUFFER, this.specks.buffer);
      gl.bufferSubData(gl.ARRAY_BUFFER, 0, this.specks.data.subarray(0, this.specks.count * 8));
      this.use('speck', { ...seenIn, seen: view.seen, eye, right: view.r, upward: view.u });
      gl.bindVertexArray(this.specks.vao);
      gl.drawArraysInstanced(gl.TRIANGLE_STRIP, 0, 4, this.specks.count);
      this.count(6, this.specks.count);
    }
    this.fires(view, flames, seenIn);
    gl.depthMask(true);
    gl.disable(gl.BLEND);
    return view;
  }

  white() {
    return (this.blank ??= texture(this.gl, { wide: 1, deep: 1, inside: this.gl.RGBA8, format: this.gl.RGBA, type: this.gl.UNSIGNED_BYTE, data: new Uint8Array(4), filter: this.gl.NEAREST }));
  }

  fires(view, flames, all) {
    const gl = this.gl;
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.ONE, gl.ONE_MINUS_SRC_ALPHA);
    gl.depthMask(false);
    if (this.towns && view.eye[0] > 286) this.towns.lights(this, view, all);
    gl.bindVertexArray(this.empty);
    flames.forEach(({ foot, lean, strong, size = 1 }, i) => {
      if (strong <= 0.02) return;
      for (const halo of [1, 0]) {
        const wide = halo ? 1.1 * size : 0.075 * size, tall = halo ? 1.1 * size : 0.15 * size;
        this.use('flame', { ...all, seen: view.seen, foot: halo ? [foot[0], foot[1] - 0.42 * size, foot[2]] : foot, right: view.r, lean: halo ? [0, 0, 0] : lean, size: [wide, tall], strong: strong * (halo ? 1.7 : 3), halo, salt: i * 0.37 });
        gl.drawArrays(gl.TRIANGLE_STRIP, 0, 4);
      }
    });
    gl.depthMask(true);
    gl.disable(gl.BLEND);
  }
}
