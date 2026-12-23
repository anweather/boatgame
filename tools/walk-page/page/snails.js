// Snails on the mushrooms they eat: each goes slowly round the top of its cap, or along the ground from one to the next by the clock everybody shares; and when somebody comes close it stops, and draws its eyes in, and after a while puts them out again. Each has left a ribbon of a trail, one line unbroken and hardly there but where the sun or the moss's light runs along it. Built here from numbers: a shell wound one and three quarter times, a foot, and two eyes on stalks.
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

export function trailOf(s, i, high) {
  const out = [], parts = 26, a = s.round ? i * 2.399 : s.way, far = s.round ? 1.5 : s.long + 1.2, from = s.round ? 0.03 : -far / 2, bends = s.round ? 0.16 : 0;
  const at = (k) => {
    const u = k / parts, d = from + far * u, side = bends * Math.sin(u * 5.2 + i) * Math.min(1, u * 3), x = s.at[0] + Math.sin(a) * d + Math.cos(a) * side, z = s.at[2] + Math.cos(a) * d - Math.sin(a) * side;
    return [x, z, u];
  };
  for (let k = 0; k < parts; k++) {
    const row = (n) => {
      const [x, z, u] = at(n), [px, pz] = at(n - 0.5), [qx, qz] = at(n + 0.5), l = Math.hypot(qx - px, qz - pz) || 1, w = s.size * 0.085;
      return [-1, 1].map((e) => {
        const X = x + ((qz - pz) / l) * w * e, Z = z - ((qx - px) / l) * w * e;
        return [X, high(X, Z) + 0.014, Z, e, Math.min(1, u * 8, (1 - u) * 5)];
      });
    }, [a0, a1] = row(k), [b0, b1] = row(k + 1);
    out.push(...a0, ...b0, ...b1, ...a0, ...b1, ...a1);
  }
  return out;
}

export class Snails {
  constructor(gl, town, list, small) {
    const m = snailMade(), n = m.at.length / 3, data = new Float32Array(n * 10);
    for (let i = 0; i < n; i++) data.set([...m.at.slice(i * 3, i * 3 + 3), ...m.normal.slice(i * 3, i * 3 + 3), ...m.tint.slice(i * 3, i * 3 + 3), m.part[i]], i * 10);
    Object.assign(this, { gl, town, sees: small ? 9 : 14, s: linked(gl, program(gl, shaders.snail)), t: linked(gl, program(gl, shaders.snailTrail)), vao: gl.createVertexArray(), own: gl.createVertexArray(), buffers: [gl.createBuffer(), gl.createBuffer(), gl.createBuffer(), gl.createBuffer()], count: m.tri.length, list: list.map((s, i) => ({ ...s, at: s.on ? [s.at[0], s.at[1] + topOf(town.flora, s), s.at[2]] : s.at, shy: 0, late: 0, salt: (i * 0.61803) % 1 })) });
    gl.bindVertexArray(this.vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, this.buffers[0]);
    gl.bufferData(gl.ARRAY_BUFFER, data, gl.STATIC_DRAW);
    for (const [i, size, at] of [[0, 3, 0], [1, 3, 12], [2, 4, 24]]) {
      gl.enableVertexAttribArray(i);
      gl.vertexAttribPointer(i, size, gl.FLOAT, false, 40, at);
    }
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, this.buffers[1]);
    gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, new Uint16Array(m.tri), gl.STATIC_DRAW);
    gl.bindBuffer(gl.ARRAY_BUFFER, this.buffers[2]);
    gl.bufferData(gl.ARRAY_BUFFER, this.list.length * 32, gl.DYNAMIC_DRAW);
    for (const i of [3, 4]) {
      gl.enableVertexAttribArray(i);
      gl.vertexAttribPointer(i, 4, gl.FLOAT, false, 32, (i - 3) * 16);
      gl.vertexAttribDivisor(i, 1);
    }
    gl.bindVertexArray(this.own);
    gl.bindBuffer(gl.ARRAY_BUFFER, this.buffers[3]);
    const laid = new Float32Array(this.list.flatMap((s, i) => trailOf(s, i, (x, z) => town.heightAt(x, z))));
    gl.bufferData(gl.ARRAY_BUFFER, laid, gl.STATIC_DRAW);
    gl.enableVertexAttribArray(0);
    gl.vertexAttribPointer(0, 3, gl.FLOAT, false, 20, 0);
    gl.enableVertexAttribArray(1);
    gl.vertexAttribPointer(1, 2, gl.FLOAT, false, 20, 12);
    this.trails = laid.length / 5;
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
    gl.useProgram(this.s.p);
    told(gl, this.s, all);
    gl.bindVertexArray(this.vao);
    gl.drawElementsInstanced(gl.TRIANGLES, this.count, gl.UNSIGNED_SHORT, 0, near.length);
    gl.bindVertexArray(null);
    counted.draws++;
    counted.triangles += (this.count / 3) * near.length;
  }

  left(all, eye, counted) {
    const { gl } = this;
    if (!this.list.some((s) => Math.hypot(s.at[0] - eye[0], s.at[2] - eye[2]) < this.sees + 4)) return;
    gl.useProgram(this.t.p);
    told(gl, this.t, all);
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
    gl.depthMask(false);
    gl.bindVertexArray(this.own);
    gl.drawArrays(gl.TRIANGLES, 0, this.trails);
    gl.depthMask(true);
    gl.disable(gl.BLEND);
    gl.bindVertexArray(null);
    counted.draws++;
    counted.triangles += this.trails / 3;
  }
}
