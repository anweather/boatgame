// One's own arms while one has hold of her: the steering oar's long handle, and an arm from beside one's eyes to the hand on it and to the hand on the rope, bent at the elbow, in one's own skin and sleeve. Drawn with the raft's own wood (raft.js); where the hands are is said by the voyage.
import { linked, program, told } from './gl.js';
import { solid } from './raft.js';

const Round = 10, Upper = 0.36, Fore = 0.38, sub = (a, b) => a.map((v, k) => v - b[k]), add = (a, b, by = 1) => a.map((v, k) => v + b[k] * by), long = (a) => Math.hypot(...a), unit = (a) => a.map((v) => v / (long(a) || 1)), cross = (a, b) => [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]];

export function bent(shoulder, hand, down) {
  const to = sub(hand, shoulder), far = Math.min(long(to), Upper + Fore - 0.005), way = unit(to), along = (Upper ** 2 - Fore ** 2 + far ** 2) / (2 * far), out = Math.sqrt(Math.max(0, Upper ** 2 - along ** 2)), flat = add(down, way, -down.reduce((s, v, k) => s + v * way[k], 0));
  return add(add(shoulder, way, along), unit(flat), out);
}

function placed(a, b, wide) {
  const way = sub(b, a), z = unit(way), x = unit(cross(Math.abs(z[1]) > 0.9 ? [1, 0, 0] : [0, 1, 0], z)), y = cross(z, x);
  return new Float32Array([...x.map((v) => v * wide), 0, ...y.map((v) => v * wide), 0, ...way, 0, ...a, 1]);
}

const Mine = new Float32Array([1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1]), Looks = 16;

export class Arms {
  constructor(gl) {
    Object.assign(this, { gl, s: linked(gl, program(gl, solid)), vao: gl.createVertexArray(), limbs: [], stands: [] });
    const at = [];
    for (let i = 0; i < Round; i++) {
      const [a, b] = [i, i + 1].map((k) => (k / Round) * Math.PI * 2), P = (t, z) => [Math.cos(t), Math.sin(t), z, Math.cos(t), Math.sin(t), 0], cap = (t, z) => [Math.cos(t), Math.sin(t), z, 0, 0, z ? 1 : -1];
      for (const v of [P(a, 0), P(b, 0), P(b, 1), P(a, 0), P(b, 1), P(a, 1), cap(a, 1), cap(b, 1), [0, 0, 1.12, 0, 0, 1], cap(b, 0), cap(a, 0), [0, 0, 0, 0, 0, -1]]) at.push(...v.slice(0, 3), 0, ...v.slice(3));
    }
    this.count = at.length / 7;
    for (let i = 0; i < 6; i++) for (let j = 0; j < 10; j++) {
      const P = (u, v) => {
        const a = (u / 6) * Math.PI, b = (v / 10) * Math.PI * 2, n = [Math.sin(a) * Math.cos(b), Math.sin(a) * Math.sin(b), -Math.cos(a)];
        return [n[0], n[1], 0.5 + n[2] / 2, 0, ...n];
      };
      for (const [u, v] of [[i, j], [i + 1, j], [i + 1, j + 1], [i, j], [i + 1, j + 1], [i, j + 1]]) at.push(...P(u, v));
    }
    this.round = at.length / 7 - this.count;
    this.corners = at;
    this.buffer = gl.createBuffer();
    this.holds(this.vao, this.buffer, at);
  }

  holds(vao, buffer, at) {
    const { gl } = this;
    gl.bindVertexArray(vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, buffer);
    gl.bufferData(gl.ARRAY_BUFFER, new Float32Array(at), gl.STATIC_DRAW);
    gl.enableVertexAttribArray(0);
    gl.vertexAttribPointer(0, 4, gl.FLOAT, false, 28, 0);
    gl.enableVertexAttribArray(1);
    gl.vertexAttribPointer(1, 3, gl.FLOAT, false, 28, 16);
    gl.bindVertexArray(null);
  }

  standing(all) {
    const { gl, corners, count, round } = this, by = new Map();
    for (const { vao, buffer } of this.stands) {
      gl.deleteVertexArray(vao);
      gl.deleteBuffer(buffer);
    }
    for (const [a, b, wide, tint, even = 0.6, ball = false] of all) {
      let g = by.get(even);
      const key = tint.map((v) => v.toFixed(3)).join();
      if (!g || (!g.keys.includes(key) && g.keys.length === Looks)) by.set(even, (g = { even, keys: [], looks: new Float32Array(48), at: [] })), (by.all ??= []).push(g);
      if (!g.keys.includes(key)) g.looks.set(tint, g.keys.push(key) * 3 - 3);
      const look = g.keys.indexOf(key), m = placed(a, b, wide);
      for (let i = ball ? count : 0, end = i + (ball ? round : count); i < end; i++) {
        const [x, y, z, , p, q, r] = corners.slice(i * 7, i * 7 + 7);
        g.at.push(...[0, 1, 2].map((k) => m[k] * x + m[4 + k] * y + m[8 + k] * z + m[12 + k]), look, ...[0, 1, 2].map((k) => m[k] * p + m[4 + k] * q + m[8 + k] * r));
      }
    }
    this.stands = (by.all ?? []).map(({ even, looks, at }) => {
      const g = { even, looks, many: at.length / 7, vao: gl.createVertexArray(), buffer: gl.createBuffer() };
      this.holds(g.vao, g.buffer, at);
      return g;
    });
  }

  shaped(raft, handle, arms, loose = []) {
    this.limbs = [];
    const limb = (a, b, wide, tint, even = 1, ball = false) => {
      this.limbs.push({ own: placed(a, b, wide), tint, even, ball });
    };
    if (handle) limb(handle.from, handle.to, 0.026, handle.tint, 0);
    for (const { shoulder, hand, skin, sleeve, along = null } of arms) {
      const elbow = bent(shoulder, hand, [shoulder[0] < hand[0] ? -0.5 : 0.5, -1, 0]), wrist = add(hand, unit(sub(hand, elbow)), -0.09);
      limb(shoulder, elbow, 0.058, sleeve);
      limb(elbow, wrist, 0.041, skin);
      const way = unit(sub(hand, elbow)), held = along ?? unit(cross([0, 1, 0], way)), over = unit(cross(held, way)), palm = add(hand, way, along ? -0.005 : -0.02);
      limb(wrist, palm, 0.043, skin);
      for (let i = 0; i < 4; i++) {
        const at = add(palm, held, (i - 1.5) * 0.025), points = !along && i === (shoulder[0] < hand[0] ? 0 : 3);
        if (points) limb(at, add(at, way, 0.11), 0.0125, skin);
        else limb(add(add(at, over, 0.036), way, 0.012), add(add(at, over, -0.036), way, 0.03), 0.0145, skin);
      }
      limb(add(palm, held, -0.03), add(add(palm, held, 0.02), over, along ? 0.05 : -0.045), 0.016, skin);
    }
    for (const [a, b, wide, tint, even = 0.6, ball] of loose) limb(a, b, wide, tint, even, ball);
    this.raft = raft;
  }

  draw(all, counted) {
    const { gl, s } = this;
    if (!(this.limbs.length || this.stands.length) || !this.raft?.pose) return;
    gl.useProgram(s.p);
    gl.disable(gl.CULL_FACE);
    told(gl, s, { ...all, ...this.raft.shade(all), body: this.raft.body, sized: 1 });
    gl.bindVertexArray(this.vao);
    for (const { own, tint, even, ball } of this.limbs) {
      const looks_ = new Float32Array(48);
      looks_.set(tint);
      told(gl, s, { own, looks_, even });
      const many = ball ? this.round : this.count;
      gl.drawArrays(gl.TRIANGLES, ball ? this.count : 0, many);
      counted.draws++;
      counted.triangles += many / 3;
    }
    for (const { even, looks, many, vao } of this.stands) {
      told(gl, s, { own: Mine, looks_: looks, even });
      gl.bindVertexArray(vao);
      gl.drawArrays(gl.TRIANGLES, 0, many);
      counted.draws++;
      counted.triangles += many / 3;
    }
    told(gl, s, { even: 0 });
    gl.bindVertexArray(null);
  }
}
