// A palm frond, dry as it lies in the basket at the White Salt City and white with grown salt once it has stood in the brine: how it looks in a hand, in the tub and at a raft's bow, and the ones that stand aboard, there from then on whoever sails her.
import { rod, Shapes } from './shapes.js';

const Dry = [0.34, 0.27, 0.12], White = [0.98, 0.96, 0.95], Rose = [0.95, 0.76, 0.76], Bow = [-0.72, 0.05, 2.02], Seen = 320, Leaves = 9, Size = 1.95;
const mixed = (a, b, k) => a.map((v, i) => v + (b[i] - v) * k);

export function frond(white, size = 1) {
  const all = [], at = (u) => [0.16 * u * u * size, u * size, -0.1 * u * size], stem = mixed(Dry, White, white), thick = (1 + 1.1 * white) * (size > 1 ? 0.8 : 1);
  for (let i = 0; i < 4; i++) all.push(rod(at(i / 4), at((i + 1) / 4), 0.017 * thick * size, stem, { even: 1, sides: 5 }));
  for (let i = 0; i < Leaves; i++) for (const q of [-1, 1]) {
    const u = 0.26 + (0.72 * i) / Leaves, from = at(u), long = (0.42 - 0.26 * u) * size, tip = [from[0] + q * long * 0.86, from[1] + long * 0.62, from[2] + 0.05 * q], knee = from.map((v, k) => v + (tip[k] - v) * 0.6);
    all.push(rod(from, tip, 0.012 * thick * size, mixed(Dry, i % 3 ? White : Rose, white), { to: 0.004 * thick * size, sides: 4 }));
    if (white > 0.5) all.push(rod(knee.map((v, k) => v - (k === 1 ? 0.03 * size : 0)), knee.map((v, k) => v + (k === 1 ? 0.035 * size : 0.01)), 0.024 * size, i % 2 ? White : Rose, { to: 0.006, sides: 4 }));
  }
  return all;
}

export const stoodAt = ([x, y, z], yaw = 0, tips = 0) => {
  const s = Math.sin(yaw), c = Math.cos(yaw), p = Math.sin(tips), q = Math.cos(tips);
  return new Float32Array([c, 0, -s, 0, s * p, q, c * p, 0, s * q, -p, c * q, 0, x, y, z, 1]);
};

export class WhiteBoughs {
  constructor(gl) {
    this.shape = new Shapes(gl).lays(frond(1, Size));
  }

  shaped(voyage, poses, eye) {
    this.at = poses.filter((p) => Math.hypot(p.at[0] - eye[0], p.at[2] - eye[2]) < Seen).map((p) => {
      const m = p.matrix();
      m.set(p.out(Bow), 12);
      return m;
    });
    return (this.drawn ??= { draw: (all, counted) => this.at.forEach((m) => this.shape.drawAt(m, all, counted)) });
  }
}
