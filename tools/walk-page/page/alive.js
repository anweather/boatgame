// What a place does by itself, on the clock everybody shares: the giant's slow breath under one's feet and the ships' rocking (Heave; a ship at anchor leans too, slowly, about her keel; a map of how much of it each spot feels, read by every shader and by the eye), birds on the wing and lights that rise (Flying), and what happens in each town when its five hidden birds have been found.
import { linked, program, told } from './gl.js';
import * as shaders from './shaders.js';

const Wide = 160, Smooth = (v) => ((v = Math.max(0, Math.min(1, v))), v * v * (3 - 2 * v)), Round = Math.PI * 2;
const In = 10, Held = 2, Out = 11, Period = 26;

export const Fetes = {
  'cap-landing': { lamps: 1.7, lights: [1, 0.72, 0.36], many: 160 },
  'cone-landing': { lights: [1, 0.36, 0.1], many: 260, quick: 3.2, small: 0.5 },
  'stilt-quarter': { lamps: 1.2, lights: [1, 0.62, 0.3], many: 180 },
  'hulk-landing': { lamps: 1.5, lights: [0.5, 1, 0.75], many: 140 },
  'home-village': { flock: 260 },
  'rookery-landing': { flock: 420 },
  'giant-landing': { eye: true, lamps: 1.2 },
};
const usual = { lamps: 1.4, lights: [1, 0.7, 0.4], many: 120 };

export function breath(clock) {
  const t = clock % Period;
  return t < In ? Smooth(t / In) : t < In + Held ? 1 : 1 - Smooth((t - In - Held) / Out);
}

export class Heave {
  constructor(town, said) {
    const g = town.grids[0];
    this.at = [g.x, g.z, (g.wide - 1) * g.step, (g.deep - 1) * g.step];
    this.said = said;
    this.map = new Uint8Array(Wide * Wide);
    if (!said) return;
    for (let j = 0, o = 0; j < Wide; j++)
      for (let i = 0; i < Wide; i++, o++) {
        const x = g.x + (i / (Wide - 1)) * this.at[2], z = g.z + (j / (Wide - 1)) * this.at[3], up = town.heightAt(x, z) - town.facts.water;
        if (said.kind === 'breath') this.map[o] = up <= 0.2 ? 0 : 255 * Math.exp(-(((x - said.x) / said.wide) ** 2)) * Smooth((z - said.z) / said.deep) * Smooth((x - said.neck) / 90) * Smooth(up / 9);
        else if (said.kind === 'anchor') this.map[o] = 255 * Smooth((said.wide - Math.hypot(x - said.x, z - said.z)) / 6);
        else this.map[o] = 255 * Smooth((-0.2 - up) / 0.8);
      }
  }

  now(clock) {
    const s = this.said;
    if (!s) return [0, 0, 0, 0];
    return s.kind === 'breath' ? [s.rise * breath(clock) * (this.deep ?? 1), 0, 0, 0] : [0, s.high, Round / s.long, (clock * Round) / s.seconds];
  }

  leans(clock) {
    const s = this.said;
    return s?.lean ? ((s.lean * Math.PI) / 180) * (0.72 * Math.sin((clock * Round) / s.leans) + 0.28 * Math.sin((clock * Round) / (s.leans * 1.73) + 1.1)) : 0;
  }

  much(x, z) {
    const u = Math.max(0, Math.min(1, (x - this.at[0]) / this.at[2])) * (Wide - 1), v = Math.max(0, Math.min(1, (z - this.at[1]) / this.at[3])) * (Wide - 1), i = Math.min(Wide - 2, Math.floor(u)), j = Math.min(Wide - 2, Math.floor(v)), a = u - i, b = v - j, m = this.map, k = j * Wide + i;
    return ((m[k] * (1 - a) + m[k + 1] * a) * (1 - b) + (m[k + Wide] * (1 - a) + m[k + Wide + 1] * a) * b) / 255;
  }

  keel(clock) {
    const s = this.said, a = this.leans(clock);
    return { at: [s?.x ?? 0, s?.keel ?? 0, s?.z ?? 0], way: s?.way ?? [1, 0], s: Math.sin(a), c: Math.cos(a) };
  }

  turned(v, share, k) {
    const [ax, az] = k.way, sx = az, sz = -ax, side = v[0] * sx + v[2] * sz, s = k.s * share, c = 1 + (k.c - 1) * share, to = side * c + v[1] * s - side;
    return [v[0] + sx * to, v[1] * c - side * s, v[2] + sz * to];
  }

  moves(p, clock) {
    const much = this.said ? this.much(p[0], p[2]) : 0;
    if (!much) return [...p];
    const k = this.keel(clock), n = this.now(clock), o = this.said.lean ? this.turned(p.map((v, i) => v - k.at[i]), much, k).map((v, i) => v + k.at[i]) : [...p];
    return [o[0], o[1] + much * (n[0] + n[1] * Math.cos(p[2] * n[2] - n[3])), o[2]];
  }

  lift(x, z, clock) {
    if (!this.said) return 0;
    const n = this.now(clock), much = this.much(x, z);
    return much * (n[0] + n[1] * Math.cos(z * n[2] - n[3]));
  }
}
export const HeaveWide = Wide;

const Looks = 150, LooksFor = 24;
export const looksUp = (clock) => clock % Looks < LooksFor;

export function brookOf(town, said) {
  const { line, wide, stained } = said, at = [], P = (i) => line[Math.max(0, Math.min(line.length - 1, i))];
  for (let i = 0; i < line.length - 1; i++)
    for (let k = 0; k < 24; k++) {
      const u = k / 24, [a, b, c, d] = [P(i - 1), P(i), P(i + 1), P(i + 2)];
      at.push([0, 1].map((x) => 0.5 * (2 * b[x] + (c[x] - a[x]) * u + (2 * a[x] - 5 * b[x] + 4 * c[x] - d[x]) * u * u + (3 * b[x] - a[x] - 3 * c[x] + d[x]) * u * u * u)));
    }
  const sides = [-1, -0.5, 0, 0.5, 1], water = town.facts.water, rows = at.map((p, i) => {
    const q = at[Math.min(at.length - 1, i + 1)], o = at[Math.max(0, i - 1)], l = Math.hypot(q[0] - o[0], q[1] - o[1]) || 1, x = (q[1] - o[1]) / l, z = -(q[0] - o[0]) / l;
    return sides.map((s) => {
      const w = wide * (0.25 + 0.75 * Smooth(i / 14)), px = p[0] + x * s * w, pz = p[1] + z * s * w;
      return [px, town.heightAt(px, pz), pz];
    });
  });
  const up = rows.map((r) => Math.max(water, r[2][1], (r[1][1] + r[3][1]) / 2) + 0.05);
  for (let i = up.length - 2; i >= 0; i--) up[i] = Math.max(up[i], up[i + 1]);
  const out = [], push = (i, k, run) => out.push(rows[i][k][0], k === 0 || k === 4 ? Math.min(up[i], Math.max(water, rows[i][k][1]) + 0.03) : Math.max(up[i], rows[i][k][1] + 0.03), rows[i][k][2], run[i], sides[k], Math.min(1, Math.max(0, (up[Math.max(0, i - 3)] - up[Math.min(up.length - 1, i + 3)]) * 1.4)), stained ? Smooth((i / at.length - stained) * 5) : 0, 0), run = [0];
  for (let i = 1; i < at.length; i++) run.push(run[i - 1] + Math.hypot(at[i][0] - at[i - 1][0], at[i][1] - at[i - 1][1]));
  for (let i = 0; i < at.length - 1; i++) for (let k = 0; k < 4; k++) for (const [a, b] of [[0, 0], [1, 0], [0, 1], [0, 1], [1, 0], [1, 1]]) push(i + a, k + b, run);
  return new Float32Array(out);
}

export class Brook {
  constructor(gl, town, said) {
    const corners = brookOf(town, said);
    Object.assign(this, { gl, said, s: linked(gl, program(gl, shaders.brook)), vao: gl.createVertexArray(), count: corners.length / 8 });
    gl.bindVertexArray(this.vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, gl.createBuffer());
    gl.bufferData(gl.ARRAY_BUFFER, corners, gl.STATIC_DRAW);
    for (const i of [0, 1]) {
      gl.enableVertexAttribArray(i);
      gl.vertexAttribPointer(i, 4, gl.FLOAT, false, 32, i * 16);
    }
    gl.bindVertexArray(null);
  }

  draw(all, seen, counted) {
    const { gl, s, said } = this;
    gl.useProgram(s.p);
    told(gl, s, { ...all, seen, body: said.body, stain: said.stain ?? said.body, shaded: said.shaded ?? 1 });
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
    gl.depthMask(false);
    gl.disable(gl.CULL_FACE);
    gl.bindVertexArray(this.vao);
    gl.drawArrays(gl.TRIANGLES, 0, this.count);
    gl.bindVertexArray(null);
    gl.depthMask(true);
    gl.disable(gl.BLEND);
    counted.draws++;
    counted.triangles += this.count / 3;
  }
}

const chance = (seed) => () => (seed = (seed * 16807) % 2147483647) / 2147483647;

export class Flying {
  constructor(gl, town, place) {
    this.gl = gl;
    this.programs = { bird: linked(gl, program(gl, shaders.bird)), light: linked(gl, program(gl, shaders.risen)) };
    const f = town.facts, U = chance(77), [x, , z] = f.eye, mid = [f.look[0], f.look[2]];
    this.fete = Fetes[place] ?? usual;
    this.bird = this.laid((f.flocks ?? []).flatMap(([a, up, b, wide, many]) => Array.from({ length: many }, () => [a, up + (U() - 0.5) * 9, b, wide * (0.35 + 0.65 * U()), U() * Round, (U() < 0.5 ? -1 : 1) * (0.1 + 0.09 * U()), 0.42 + 0.2 * U(), U()])));
    this.many = this.laid(Array.from({ length: this.fete.flock ?? 0 }, () => [mid[0] * 0.6 + x * 0.4 + (U() - 0.5) * 30, f.water + 3, mid[1] * 0.6 + z * 0.4 + (U() - 0.5) * 30, 8 + 34 * U(), U() * Round, (U() < 0.5 ? -1 : 1) * (0.16 + 0.14 * U()), 0.62 + 0.4 * U(), U()]));
    const from = this.fete.lights ? Array.from({ length: this.fete.many }, () => {
      const p = place === 'cone-landing' && f.column ? [f.column[0] + (U() - 0.5) * 22, f.column[1], f.column[2] + (U() - 0.5) * 22] : (() => {
        const px = mid[0] * 0.6 + x * 0.4 + (U() - 0.5) * 100, pz = mid[1] * 0.6 + z * 0.4 + (U() - 0.5) * 100;
        return [px, Math.max(f.water, town.heightAt(px, pz)) + 0.6, pz];
      })();
      return [...p, 0.5 + U(), U(), U(), U(), U()];
    }) : [];
    this.lights = this.laid(from);
    this.began = -1e9;
  }

  laid(list) {
    if (!list.length) return null;
    const gl = this.gl, vao = gl.createVertexArray(), buffer = gl.createBuffer();
    gl.bindVertexArray(vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, buffer);
    gl.bufferData(gl.ARRAY_BUFFER, new Float32Array(list.flat()), gl.STATIC_DRAW);
    for (const i of [0, 1]) {
      gl.enableVertexAttribArray(i);
      gl.vertexAttribPointer(i, 4, gl.FLOAT, false, 32, i * 16);
      gl.vertexAttribDivisor(i, 1);
    }
    gl.bindVertexArray(null);
    return { vao, buffers: [buffer], n: list.length };
  }

  begins(now) {
    this.began = now;
  }

  much(now) {
    const t = now - this.began;
    return t < 0 || t > 50 ? 0 : Smooth(t / 3) * Smooth((50 - t) / 8);
  }

  draw(all, now, clock, counted) {
    const gl = this.gl, much = this.much(now), b = this.programs.bird;
    const birds = [[this.bird, 1, 0], [much > 0 ? this.many : null, much, Math.min(1, (now - this.began) / 14)]].filter((o) => o[0]);
    if (birds.length) {
      gl.useProgram(b.p);
      for (const [m, share, risen] of birds) {
        told(gl, b, { ...all, beats: clock % 3600, share, risen, rises: m === this.many ? 1 : 0 });
        gl.bindVertexArray(m.vao);
        gl.drawArraysInstanced(gl.TRIANGLES, 0, 12, m.n);
        counted.draws++;
        counted.triangles += m.n * 4;
      }
    }
    if (much > 0 && this.lights) {
      const l = this.programs.light;
      gl.useProgram(l.p);
      gl.enable(gl.BLEND);
      gl.blendFunc(gl.ONE, gl.ONE);
      gl.depthMask(false);
      told(gl, l, { ...all, since: now - this.began, share: much, tint: this.fete.lights, quick: this.fete.quick ?? 0.9, small: this.fete.small ?? 1 });
      gl.bindVertexArray(this.lights.vao);
      gl.drawArraysInstanced(gl.TRIANGLE_STRIP, 0, 4, this.lights.n);
      gl.depthMask(true);
      gl.disable(gl.BLEND);
      counted.draws++;
    }
    gl.bindVertexArray(null);
  }
}

export function carved() {
  const at = [], normal = [], look = [], tri = [];
  const ball = (cx, cy, cz, rx, ry, rz, n, m, l) => {
    const from = at.length / 3;
    for (let j = 0; j <= m; j++)
      for (let i = 0; i <= n; i++) {
        const u = Math.PI * (j / m - 0.5), a = (i / n) * Round, x = Math.cos(a) * Math.cos(u), y = Math.sin(u), z = Math.sin(a) * Math.cos(u);
        at.push(cx + x * rx, cy + y * ry, cz + z * rz);
        const k = Math.hypot(x / rx, y / ry, z / rz) || 1;
        normal.push(x / rx / k, y / ry / k, z / rz / k);
        look.push(l);
      }
    for (let j = 0; j < m; j++) for (let i = 0; i < n; i++) {
      const p = from + j * (n + 1) + i, q = p + n + 1;
      tri.push(p, q, p + 1, p + 1, q, q + 1);
    }
  };
  ball(0, 0.085, 0, 0.055, 0.05, 0.1, 12, 8, 0);
  ball(0, 0.15, 0.075, 0.037, 0.036, 0.04, 12, 8, 0);
  ball(0, 0.145, 0.125, 0.009, 0.009, 0.03, 6, 5, 1);
  ball(0, 0.1, -0.13, 0.03, 0.01, 0.07, 8, 5, 1);
  for (const s of [-1, 1]) {
    ball(s * 0.05, 0.09, -0.02, 0.012, 0.034, 0.075, 8, 6, 1);
    ball(s * 0.03, 0.16, 0.095, 0.007, 0.007, 0.007, 6, 5, 2);
    ball(s * 0.02, 0.022, 0.01, 0.006, 0.025, 0.006, 6, 4, 1);
  }
  ball(0, 0.004, 0.01, 0.06, 0.01, 0.06, 10, 4, 1);
  return { at, normal, look, tri };
}
