// The terns on the cay's bank, by the game's own rule (CayTerns): one by each nest, head to the wind; when somebody is within seven and a half metres a bird goes up, the ones about it with it, and wheels over its nest crying; and when nobody is near any more each comes down to its own nest again. The shape of one that sits is the game's own (told by Cay/); its wings are laid here.
import { linked, program, told, within } from './gl.js';
import * as shaders from './shaders.js';

export const Rises = 7.5, WithIt = 5.4, Settles = 13, UpTime = 2.2, DownTime = 5, RoundTime = 6.5;
const Turn = Math.PI * 2, soft = (v) => ((v = Math.max(0, Math.min(1, v))), v * v * (3 - 2 * v));

export function stepped(birds, people, seconds) {
  for (const b of birds) {
    const near = Math.min(1e9, ...people.map((p) => Math.hypot(p[0] - b.at[0], p[2] - b.at[2])));
    if (near < Rises) b.roused = true;
    else if (near > Settles) b.roused = false;
  }
  for (const b of birds) {
    const goes = b.roused || birds.some((o) => o.roused && o.up > 0.25 && Math.hypot(o.at[0] - b.at[0], o.at[2] - b.at[2]) < WithIt);
    b.up = Math.max(0, Math.min(1, b.up + seconds * (goes ? 1 / UpTime : -1 / DownTime)));
  }
}

export function whereOf(b, clock) {
  if (b.up <= 0) return { at: b.at, turn: b.turn, roll: 0, up: 0 };
  const up = soft(b.up), a = ((clock / RoundTime + b.phase) % 1) * Turn, share = Math.min(1, b.up * 3), on = Math.atan2(-Math.sin(a), Math.cos(a)), far = ((on - b.turn + Math.PI * 5) % Turn) - Math.PI;
  return { at: [b.at[0] + Math.cos(a) * b.wide * up, b.at[1] + (b.high + 0.7 * Math.sin(a * 3)) * up, b.at[2] + Math.sin(a) * b.wide * up], turn: b.turn + far * share, roll: 0.35 * share, up: share };
}

export class Terns {
  constructor(gl, { birds, shape }) {
    const n = shape.length / 9, wings = [];
    for (const s of [-1, 1]) for (const [a, b, c] of [[[0.03, 0.15, 0.09], [0.24, 0.17, 0.05], [0.03, 0.14, -0.05]], [[0.24, 0.17, 0.05], [0.26, 0.17, -0.05], [0.03, 0.14, -0.05]], [[0.24, 0.17, 0.05], [0.47, 0.16, -0.12], [0.26, 0.17, -0.05]]]) for (const p of [a, b, c]) wings.push(p[0] * s, p[1], p[2], 0, 1, 0, ...(p[0] > 0.4 ? [0.05, 0.05, 0.06] : [0.62, 0.64, 0.66]), 1);
    const data = new Float32Array(n * 10 + wings.length);
    for (let i = 0; i < n; i++) data.set([...shape.slice(i * 9, i * 9 + 9), 0], i * 10);
    data.set(wings, n * 10);
    Object.assign(this, { gl, birds: birds.map((b) => ({ ...b, up: 0, roused: false })), s: linked(gl, program(gl, shaders.tern)), vao: gl.createVertexArray(), buffers: [gl.createBuffer(), gl.createBuffer()], count: data.length / 10, stirred: 0 });
    gl.bindVertexArray(this.vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, this.buffers[0]);
    gl.bufferData(gl.ARRAY_BUFFER, data, gl.STATIC_DRAW);
    for (const [i, size, at] of [[0, 3, 0], [1, 3, 12], [2, 4, 24]]) {
      gl.enableVertexAttribArray(i);
      gl.vertexAttribPointer(i, size, gl.FLOAT, false, 40, at);
    }
    gl.bindBuffer(gl.ARRAY_BUFFER, this.buffers[1]);
    gl.bufferData(gl.ARRAY_BUFFER, birds.length * 32, gl.DYNAMIC_DRAW);
    for (const i of [3, 4]) {
      gl.enableVertexAttribArray(i);
      gl.vertexAttribPointer(i, 4, gl.FLOAT, false, 32, (i - 3) * 16);
      gl.vertexAttribDivisor(i, 1);
    }
    gl.bindVertexArray(null);
  }

  step(people, seconds) {
    stepped(this.birds, people, seconds);
    this.stirred = this.birds.reduce((n, b) => n + Math.min(1, b.up * 2), 0) / this.birds.length;
  }

  draw(all, seen, clock, counted) {
    const shown = [];
    this.birds.forEach((b, i) => {
      const w = whereOf(b, clock), [x, y, z] = w.at;
      if (within(seen, [x - 0.6, y - 0.3, z - 0.6], [x + 0.6, y + 0.6, z + 0.6])) shown.push(x, y, z, w.turn, w.roll, w.up, i * 1.7, b.up > 0 && b.up < 1 ? 1 : 0.7);
    });
    if (shown.length) this.lays(all, shown, counted);
  }

  lays(all, shown, counted) {
    const { gl, s } = this;
    gl.useProgram(s.p);
    told(gl, s, all);
    gl.disable(gl.CULL_FACE);
    gl.bindVertexArray(this.vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, this.buffers[1]);
    gl.bufferSubData(gl.ARRAY_BUFFER, 0, new Float32Array(shown));
    gl.drawArraysInstanced(gl.TRIANGLES, 0, this.count, shown.length / 8);
    gl.bindVertexArray(null);
    counted.draws++;
    counted.triangles += (this.count / 3) * (shown.length / 8);
  }
}
