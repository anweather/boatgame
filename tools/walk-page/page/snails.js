// Snails on the mushrooms they eat: each goes slowly round the top of its cap, or along the ground from one to the next with its trail shining behind it, by the clock everybody shares; and when somebody comes close it stops, and draws its eyes in, and after a while puts them out again. Built here from numbers: a shell wound one and three quarter times, a foot, and two eyes on stalks.
import { linked, program, told, within } from './gl.js';
import * as shaders from './shaders.js';

const Turn = Math.PI * 2, Shy = 2.6, Wary = 1.1, Bold = 0.25;

export function snailMade() {
  const at = [], normal = [], tint = [], part = [], tri = [];
  const tube = (line, round, colour, which) => {
    const from = at.length / 3, sides = 9;
    line.forEach(([x, y, z, r, flat = 1], i) => {
      const a = line[Math.max(0, i - 1)], b = line[Math.min(line.length - 1, i + 1)], w = [b[0] - a[0], b[1] - a[1], b[2] - a[2]], l = Math.hypot(...w) || 1, f = w.map((v) => v / l);
      const s = Math.abs(f[0]) > 0.9 ? [0, 0, 1] : [1, 0, 0], d = f[0] * s[0] + f[1] * s[1] + f[2] * s[2], p = s.map((v, k) => v - f[k] * d), m = Math.hypot(...p), u = p.map((v) => v / m), v = [f[1] * u[2] - f[2] * u[1], f[2] * u[0] - f[0] * u[2], f[0] * u[1] - f[1] * u[0]];
      for (let k = 0; k < sides; k++) {
        const c = Math.cos((k / sides) * Turn), e = Math.sin((k / sides) * Turn), n = [0, 1, 2].map((q) => u[q] * c + v[q] * e * flat);
        at.push(x + n[0] * r, y + n[1] * r, z + n[2] * r);
        const q = Math.hypot(...n) || 1;
        normal.push(...n.map((g) => g / q));
        tint.push(...colour(i / (line.length - 1), k / sides));
        part.push(which);
      }
    });
    for (let i = 0; i + 1 < line.length; i++) for (let k = 0; k < sides; k++) {
      const a = from + i * sides + k, b = from + i * sides + ((k + 1) % sides);
      tri.push(a, a + sides, b, b, a + sides, b + sides);
    }
  };
  const shell = Array.from({ length: 34 }, (_, i) => {
    const u = i / 33, a = u * Turn * 1.8 + 2.5, r = 0.29 * Math.exp(-u * 1.9), own = 0.27 * Math.exp(-u * 1.6) * (i === 0 ? 0.8 : 1);
    return [0.05 - 0.02 * u, 0.4 + Math.sin(a) * r * 0.95, -0.1 + Math.cos(a) * r, own * (u > 0.97 ? 0.3 : 1)];
  });
  tube(shell, 9, (u, k) => (Math.sin(u * 60) > 0.55 ? [0.2, 0.1, 0.045] : Math.abs(k - 0.25) < 0.1 ? [0.66, 0.42, 0.2] : [0.46, 0.25, 0.1]), 0);
  tube([[0, 0.03, -0.62, 0.02], [0, 0.05, -0.45, 0.08], [0, 0.08, -0.2, 0.14], [0, 0.11, 0.1, 0.17], [0, 0.13, 0.35, 0.15], [0, 0.18, 0.52, 0.125], [0, 0.2, 0.62, 0.09], [0, 0.19, 0.67, 0.02]], 9, (u) => [0.46 - 0.12 * u, 0.4 - 0.12 * u, 0.3 - 0.1 * u], 0);
  for (const s of [-1, 1]) {
    tube([[s * 0.05, 0.25, 0.52, 0.03], [s * 0.08, 0.38, 0.6, 0.021], [s * 0.11, 0.5, 0.68, 0.018], [s * 0.112, 0.52, 0.69, 0.034], [s * 0.113, 0.55, 0.7, 0.03], [s * 0.114, 0.57, 0.705, 0.004]], 9, (u) => (u > 0.6 ? [0.02, 0.015, 0.015] : [0.36, 0.3, 0.22]), 1);
    tube([[s * 0.05, 0.16, 0.62, 0.02], [s * 0.075, 0.15, 0.72, 0.016], [s * 0.08, 0.14, 0.75, 0.004]], 9, () => [0.34, 0.28, 0.2], 1);
  }
  return { at, normal, tint, part, tri };
}

export function snailAt(s, clock) {
  if (s.round) {
    const a = s.salt * Turn + clock * s.quick;
    return { at: [s.at[0] + Math.sin(a) * s.round, s.at[1] - s.drop * s.round, s.at[2] + Math.cos(a) * s.round], turn: a + Turn / 4, back: 0 };
  }
  const u = (clock * s.quick + s.salt) % 2, k = u < 1 ? u : 2 - u, far = s.long * (k - 0.5), way = [Math.sin(s.way), Math.cos(s.way)];
  return { at: [s.at[0] + way[0] * far, s.at[1], s.at[2] + way[1] * far], turn: s.way + (u < 1 ? 0 : Turn / 2), back: s.long * k };
}

function topOf(flora, s) {
  let own = null, least = 0.05;
  for (const k of flora.kinds) if (k.name.startsWith('SmallCaps')) for (let i = k.first; i < k.first + k.count; i++) {
    const far = Math.hypot(flora.places[i * 9] - s.at[0], flora.places[i * 9 + 2] - s.at[2]);
    if (far < least) [own, least] = [[k, i], far];
  }
  if (!own) return 0;
  const [k, i] = own, l = k.levels[0];
  k.top ??= Math.max(...Array.from({ length: l.corners }, (_, v) => flora.corner(k, l, v)).filter(([x, , z]) => Math.hypot(x, z) < 0.12).map((c) => c[1]));
  return k.top * flora.places[i * 9 + 7] - 0.004;
}

export class Snails {
  constructor(gl, town, list, small) {
    const m = snailMade(), n = m.at.length / 3, data = new Float32Array(n * 10);
    for (let i = 0; i < n; i++) data.set([...m.at.slice(i * 3, i * 3 + 3), ...m.normal.slice(i * 3, i * 3 + 3), ...m.tint.slice(i * 3, i * 3 + 3), m.part[i]], i * 10);
    Object.assign(this, { gl, town, sees: small ? 9 : 24, s: linked(gl, program(gl, shaders.snail)), t: linked(gl, program(gl, shaders.snailTrail)), vao: gl.createVertexArray(), own: gl.createVertexArray(), buffers: [gl.createBuffer(), gl.createBuffer(), gl.createBuffer()], count: m.tri.length, list: list.map((s, i) => ({ ...s, at: s.on ? [s.at[0], s.at[1] + topOf(town.flora, s), s.at[2]] : s.at, shy: 0, late: 0, salt: (i * 0.61803) % 1 })) });
    gl.bindVertexArray(this.vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, this.buffers[0]);
    gl.bufferData(gl.ARRAY_BUFFER, data, gl.STATIC_DRAW);
    for (const [i, size, at] of [[0, 3, 0], [1, 3, 12], [2, 4, 24]]) {
      gl.enableVertexAttribArray(i);
      gl.vertexAttribPointer(i, size, gl.FLOAT, false, 40, at);
    }
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, this.buffers[1]);
    gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, new Uint16Array(m.tri), gl.STATIC_DRAW);
    for (const v of [this.vao, this.own]) {
      gl.bindVertexArray(v);
      gl.bindBuffer(gl.ARRAY_BUFFER, this.buffers[2]);
      if (v === this.vao) gl.bufferData(gl.ARRAY_BUFFER, this.list.length * 32, gl.DYNAMIC_DRAW);
      for (const i of [3, 4]) {
        gl.enableVertexAttribArray(i);
        gl.vertexAttribPointer(i, 4, gl.FLOAT, false, 32, (i - 3) * 16);
        gl.vertexAttribDivisor(i, 1);
      }
    }
    gl.bindVertexArray(null);
  }

  draw(all, eye, seen, clock, dt, counted) {
    const { gl } = this, near = [];
    for (const s of this.list) {
      const far = Math.hypot(s.at[0] - eye[0], s.at[1] - eye[1], s.at[2] - eye[2]);
      if (far > this.sees) continue;
      s.shy = Math.max(0, Math.min(1, s.shy + dt * (far < Shy ? 1 / Wary : -Bold)));
      s.late += dt * s.shy;
      const p = snailAt(s, clock - s.late), y = s.round ? p.at[1] : this.town.heightAt(p.at[0], p.at[2]);
      if (within(seen, [p.at[0] - 1, y - 0.2, p.at[2] - 1], [p.at[0] + 1, y + 0.5, p.at[2] + 1])) near.push([p.at[0], y, p.at[2], s.size, p.turn, s.shy, p.back, s.round ? 0 : 1]);
    }
    if (!near.length) return;
    gl.bindBuffer(gl.ARRAY_BUFFER, this.buffers[2]);
    gl.bufferSubData(gl.ARRAY_BUFFER, 0, new Float32Array(near.flat()));
    gl.useProgram(this.t.p);
    told(gl, this.t, all);
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
    gl.depthMask(false);
    gl.bindVertexArray(this.own);
    gl.drawArraysInstanced(gl.TRIANGLE_STRIP, 0, 4, near.length);
    gl.depthMask(true);
    gl.disable(gl.BLEND);
    gl.useProgram(this.s.p);
    told(gl, this.s, all);
    gl.bindVertexArray(this.vao);
    gl.drawElementsInstanced(gl.TRIANGLES, this.count, gl.UNSIGNED_SHORT, 0, near.length);
    gl.bindVertexArray(null);
    counted.draws += 2;
    counted.triangles += (this.count / 3) * near.length;
  }
}
