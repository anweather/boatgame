// A place seen from the other one: its ground a few metres to a square and its far shapes, laid once in the other place's frame and drawn by the walk's own drawing of what lies far off (Vista).
import { again, linked, program } from './gl.js';
import { Reach, Vista } from './afar.js';
import * as shaders from './shaders.js';
import { Stride, Unit } from './town.js';

const Under = -0.7;

export function* isleOf(town, from, to, every) {
  const at = [], tint = [], g = town.grids[1], put = (x, y, z, c) => {
    const [a, b] = to.here(...from.world(x, z));
    at.push(a, y, b);
    tint.push(...c);
  };
  const corner = (i, j) => {
    const k = Math.min(g.deep - 1, j) * g.wide + Math.min(g.wide - 1, i);
    return [g.x + Math.min(g.wide - 1, i) * g.step, g.heights[k], g.z + Math.min(g.deep - 1, j) * g.step, [g.colours[k * 4], g.colours[k * 4 + 1], g.colours[k * 4 + 2]]];
  };
  for (let j = 0; j < g.deep - 1; j += every) {
    yield;
    for (let i = 0; i < g.wide - 1; i += every) {
      const q = [corner(i, j), corner(i + every, j), corner(i + every, j + every), corner(i, j + every)];
      if (Math.max(...q.map((p) => p[1])) < Under) continue;
      for (const k of [0, 3, 2, 0, 2, 1]) put(...q[k]);
    }
  }
  for (const w of town.wide) {
    yield;
    const { bytes, tri, from: o } = yield* town.laying(w, 2), u = new Uint16Array(bytes.buffer ?? bytes, bytes.byteOffset ?? 0);
    for (const corner of tri) {
      const t = (corner * Stride) / 2;
      const look = town.facts.looks[u[t + 3]] ?? [0.2, 0.2, 0.2];
      put(o[0] + u[t] * Unit, o[1] + u[t + 1] * Unit, o[2] + u[t + 2] * Unit, look.slice(0, 3).map((c) => Math.min(255, 255 * c ** (1 / 2.2))));
    }
  }
  return { at: new Float32Array(at), tint: new Uint8Array(tint) };
}

export class FarIsle {
  constructor(gl, { at, tint }) {
    const n = at.length / 3, bytes = new ArrayBuffer(n * 16), f = new Float32Array(bytes), c = new Uint8Array(bytes), lo = [1e9, 1e9, 1e9], hi = [-1e9, -1e9, -1e9];
    for (let i = 0; i < n; i++) for (let k = 0; k < 3; k++) {
      f[i * 4 + k] = at[i * 3 + k];
      c[i * 16 + 12 + k] = tint[i * 3 + k];
      lo[k] = Math.min(lo[k], at[i * 3 + k]);
      hi[k] = Math.max(hi[k], at[i * 3 + k]);
    }
    this.v = Object.assign(Object.create(Vista.prototype), { gl, lo, hi, reach: Reach, count: n });
    this.bytes = bytes;
    this.again();
    again(gl, this);
  }

  moves(at) {
    const { bytes, v } = this, { gl } = v, f = new Float32Array(bytes);
    Object.assign(v, { lo: [1e9, 1e9, 1e9], hi: [-1e9, -1e9, -1e9] });
    at.forEach((x, i) => {
      const k = i % 3;
      f[Math.floor(i / 3) * 4 + k] = x;
      v.lo[k] = Math.min(v.lo[k], x);
      v.hi[k] = Math.max(v.hi[k], x);
    });
    gl.bindBuffer(gl.ARRAY_BUFFER, this.corners);
    gl.bufferData(gl.ARRAY_BUFFER, bytes, gl.DYNAMIC_DRAW);
  }

  again() {
    const { bytes, v: { gl, count: n } } = this;
    Object.assign(this.v, { s: linked(gl, program(gl, shaders.vista)), vao: gl.createVertexArray() });
    gl.bindVertexArray(this.v.vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, (this.corners = gl.createBuffer()));
    gl.bufferData(gl.ARRAY_BUFFER, bytes, gl.STATIC_DRAW);
    gl.enableVertexAttribArray(0);
    gl.vertexAttribPointer(0, 3, gl.FLOAT, false, 16, 0);
    gl.enableVertexAttribArray(1);
    gl.vertexAttribPointer(1, 3, gl.UNSIGNED_BYTE, true, 16, 12);
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, gl.createBuffer());
    gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, Uint32Array.from({ length: n }, (_, i) => i), gl.STATIC_DRAW);
    gl.bindVertexArray(null);
  }

  draw(all, counted) {
    this.v.draw(all, all.eye, counted);
  }
}
