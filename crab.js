// The crab at the pool where the way goes under the rock: it sits by the rope, and goes sidelong down it, a little ahead of whoever comes near.
const Shell = [0.36, 0.13, 0.06, 0.5];

export class Crab {
  constructor() {
    this.on = 1.6;
    this.steps = 0;
  }

  walks(shapes, line, near, dt) {
    const last = Math.min(line.length - 2, 16), i = Math.min(last, Math.floor(this.on)), t = this.on - i, a = line[i], b = line[i + 1], at = a.map((v, k) => v + (b[k] - v) * t), far = Math.hypot(at[0] - near[0], at[2] - near[2]);
    const goes = far < 3.4 && this.on < last ? 1.5 : 0;
    this.on += (goes * dt) / Math.max(0.3, Math.hypot(b[0] - a[0], b[1] - a[1], b[2] - a[2]));
    this.steps += goes * dt * 11;
    const f = Math.atan2(b[0] - a[0], b[2] - a[2]), s = Math.sin(f), c = Math.cos(f), put = (x, y, z) => [at[0] + s * x + c * z + 0.16 * c, at[1] + y + 0.02, at[2] + c * x - s * z - 0.16 * s];
    shapes.ball(put(0, 0.055, 0), [0.085, 0.035, 0.085], Shell, 0.12, 4, 8);
    for (const m of [-1, 1]) {
      for (let k = 0; k < 4; k++) {
        const lift = Math.max(0, Math.sin(this.steps + k * 1.7 + m)) * 0.025, z = (k - 1.5) * 0.04;
        shapes.tube([put(0.06 * m, 0.05, z), put(0.12 * m, 0.08 + lift, z * 1.5), put(0.155 * m, lift - 0.01, z * 1.9)], [0.009, 0.008, 0.004], Shell, 5);
      }
      shapes.tube([put(0.05 * m, 0.05, 0.07), put(0.085 * m, 0.06, 0.12), put(0.04 * m, 0.065, 0.15)], [0.01, 0.016, 0.006], Shell, 6);
    }
  }
}
