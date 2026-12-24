// A whale that is alive, off the shore where the others lie: by the clock everybody shares it comes up, blows, shows its back twice as it goes along, then arches, puts its flukes in the air and is gone for half a minute; each time a little further round its beat. Built from numbers: a long back, a jaw, a small fin, flukes; the blow is a few soft puffs that go up fast and hang.
import { linked, program, told, within } from './gl.js';
import * as shaders from './shaders.js';

const Turn = Math.PI * 2, soft = (v) => ((v = Math.max(0, Math.min(1, v))), v * v * (3 - 2 * v)), Puffs = 26;
export const Every = 48, Before = 3;

export function whaleAt(said, clock) {
  const t = (clock + Before) % Every, beat = Math.floor((clock + Before) / Every), a = beat * 2.4 + t * 0.012, r = said.wide, at = [said.at[0] + Math.sin(a) * r, said.at[1] + Math.cos(a) * r];
  const up = soft(t / 2.6) * (1 - 0.75 * soft((t - 6) / 3) + 0.75 * soft((t - 10) / 3)) * (1 - soft((t - 18.5) / 5.5)), dives = soft((t - 13.5) / 4), pitch = 0.16 * (1 - soft(t / 4)) - 0.95 * dives;
  return { at: [at[0], said.up - 3.1 + 2.35 * up + 1.3 * dives * (1 - soft((t - 18) / 5)), at[1]], yaw: a + Turn / 4, pitch, arch: -0.75 * dives * (1 - 0.6 * soft((t - 17) / 4)), blown: t - Before, shown: t < 25 };
}

export function whaleMade() {
  const at = [], normal = [], tint = [], tri = [], sides = 14, rows = [[7.3, -0.1, 0.05], [7, 0, 0.55], [6.2, 0.08, 1], [5, 0.1, 1.42], [3.2, 0.05, 1.72], [1, 0, 1.85], [-1.4, 0.05, 1.66], [-3.6, 0.16, 1.2], [-5.4, 0.26, 0.72], [-6.8, 0.3, 0.38], [-7.6, 0.32, 0.22], [-7.9, 0.32, 0.03]];
  rows.forEach(([z, y, r], i) => {
    const o = rows[Math.max(0, i - 1)], q = rows[Math.min(rows.length - 1, i + 1)], slope = (q[2] - o[2]) / (o[0] - q[0]);
    for (let k = 0; k < sides; k++) {
      const c = Math.cos((k / sides) * Turn), s = Math.sin((k / sides) * Turn), l = Math.hypot(1, slope);
      at.push(c * r * 0.94, y + s * r, z);
      normal.push(c / l, s / l, slope / l);
      tint.push(...(s < -0.35 ? [0.32, 0.34, 0.35] : [0.035, 0.045, 0.055]));
    }
  });
  for (let i = 0; i + 1 < rows.length; i++) for (let k = 0; k < sides; k++) {
    const a = i * sides + k, b = i * sides + ((k + 1) % sides);
    tri.push(a, b, a + sides, b, b + sides, a + sides);
  }
  const flat = (points, up, colour) => {
    const from = at.length / 3;
    for (const p of points) {
      at.push(...p);
      normal.push(...up);
      tint.push(...colour);
    }
    for (let k = 1; k + 1 < points.length; k++) tri.push(from, from + k, from + k + 1);
  };
  for (const s of [-1, 1]) {
    flat([[0, 0.34, -7.1], [s * 1.1, 0.36, -7.6], [s * 2.3, 0.3, -8.6], [s * 1.5, 0.32, -8.7], [s * 0.5, 0.33, -8.45], [0, 0.33, -8.15]], [0, 1, 0], [0.04, 0.05, 0.06]);
    flat([[s * 1.5, -0.7, 3.4], [s * 3.9, -1.2, 1.4], [s * 4.1, -1.25, 0.9], [s * 1.6, -0.8, 2]], [0, 1, 0], [0.3, 0.32, 0.33]);
  }
  flat([[0, 1.55, -1.6], [0, 2.15, -2.9], [0, 1.3, -3.4]], [1, 0.2, 0], [0.04, 0.05, 0.06]);
  return { at, normal, tint, tri };
}

export class Whale {
  constructor(gl, said) {
    const m = whaleMade(), n = m.at.length / 3, data = new Float32Array(n * 9);
    for (let i = 0; i < n; i++) data.set([...m.at.slice(i * 3, i * 3 + 3), ...m.normal.slice(i * 3, i * 3 + 3), ...m.tint.slice(i * 3, i * 3 + 3)], i * 9);
    Object.assign(this, { gl, said, s: linked(gl, program(gl, shaders.whale)), b: linked(gl, program(gl, shaders.blow)), vao: gl.createVertexArray(), bare: gl.createVertexArray(), buffers: [gl.createBuffer(), gl.createBuffer()], count: m.tri.length });
    gl.bindVertexArray(this.vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, this.buffers[0]);
    gl.bufferData(gl.ARRAY_BUFFER, data, gl.STATIC_DRAW);
    for (const i of [0, 1, 2]) {
      gl.enableVertexAttribArray(i);
      gl.vertexAttribPointer(i, 3, gl.FLOAT, false, 36, i * 12);
    }
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, this.buffers[1]);
    gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, new Uint16Array(m.tri), gl.STATIC_DRAW);
    gl.bindVertexArray(null);
  }

  draw(all, seen, clock, counted) {
    const { gl, s } = this, w = (this.now = whaleAt(this.said, clock)), [x, y, z] = w.at;
    if (!w.shown || !within(seen, [x - 10, y - 4, z - 10], [x + 10, y + 9, z + 10])) return;
    gl.useProgram(s.p);
    told(gl, s, { ...all, at_: w.at, bent: [w.yaw, w.pitch, w.arch] });
    gl.disable(gl.CULL_FACE);
    gl.bindVertexArray(this.vao);
    gl.drawElements(gl.TRIANGLES, this.count, gl.UNSIGNED_SHORT, 0);
    gl.bindVertexArray(null);
    counted.draws++;
    counted.triangles += this.count / 3;
  }

  blows(all, cam, counted) {
    const { gl, b, now: w } = this;
    if (!w || w.blown < 0 || w.blown > 5) return;
    gl.useProgram(b.p);
    told(gl, b, { ...all, across: cam.r, upward: cam.u, hole: [w.at[0] + Math.sin(w.yaw) * 4.6, this.said.up + 0.5, w.at[2] + Math.cos(w.yaw) * 4.6], blown: w.blown });
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
    gl.depthMask(false);
    gl.bindVertexArray(this.bare);
    gl.drawArraysInstanced(gl.TRIANGLE_STRIP, 0, 4, Puffs);
    gl.bindVertexArray(null);
    gl.depthMask(true);
    gl.disable(gl.BLEND);
    counted.draws++;
    counted.triangles += Puffs * 2;
  }
}
