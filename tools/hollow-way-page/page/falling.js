// What falls in the climbs: once in each a stone that comes loose under a hand and is heard for a long time, knocking from wall to wall and then on, deeper than one thought there was a deep; and the water that runs down one side of the chimney, drop by drop.
import { luck, pebble } from './tubes.js';

const Loose = { 'the pit': 0.42, 'the chimney': 0.55, 'the upper chimney': 0.38 }, Wet = [[252.62, 55.38, 14.4, 1.4], [252.8, 55.2, 13, 1.4], [254.3, 57.45, 16, 8]];

export class Falling {
  constructor() {
    this.gone = new Set();
    this.stones = [];
    this.later = [];
    this.jolt = 0;
  }

  loosens(body) {
    const h = body.holds, share = (body.at.y + 1 - h.from.y) / (h.to.y - h.from.y);
    if (this.gone.has(h.name) || Math.abs(share - Loose[h.name]) > 0.06) return;
    this.gone.add(h.name);
    this.jolt = 1;
    for (let i = 0; i < 4; i++) this.stones.push({ at: [body.at.x + h.outward.x * 0.1 + luck(i, 3) * 0.2, body.at.y + 1.5 - i * 0.09, body.at.z + h.outward.z * 0.1 - luck(i, 4) * 0.2], vel: [h.outward.x * (0.5 + luck(i, 1)), 0, h.outward.z * (0.5 + luck(i, 2))], size: i ? 0.35 : 1.25, salt: i + 1, knocks: 0 });
  }

  step(dt, airAt, outAt, knock) {
    this.jolt = Math.max(0, this.jolt - dt * 2.2);
    for (const s of this.stones) for (let left = dt; left > 1e-4 && !s.still; left -= 1 / 90) {
      const part = Math.min(left, 1 / 90);
      s.vel[1] -= 9.8 * part;
      s.at = s.at.map((v, i) => v + s.vel[i] * part);
      if (airAt(s.at) > 0.05 * s.size) continue;
      const n = outAt(s.at), into = s.vel.reduce((sum, v, i) => sum + v * n[i], 0);
      s.at = s.at.map((v, i) => v + n[i] * 0.02);
      if (into >= 0) continue;
      s.vel = s.vel.map((v, i) => (v - n[i] * into * 1.42) * 0.86);
      if (-into > 0.5 && s.size > 0.3) knock(s.at, Math.min(1, -into / 5) * s.size, s.size);
      if (Math.hypot(...s.vel) < 0.35 && n[1] > 0.6 || ++s.knocks > 60) {
        s.still = true;
        if (s.size > 1) for (let k = 0, t = 0.9; k < 9; k++, t += 0.35 + 0.16 * k + luck(k, 8) * 0.3) this.later.push({ in: t, at: [s.at[0] + 1.5 + k, s.at[1] - 3 - k * 2, s.at[2]], loud: 0.5 * 0.8 ** k, dull: 1.4 + k * 0.25 });
      }
    }
    for (const l of this.later) if ((l.in -= dt) <= 0) knock(l.at, l.loud, l.dull);
    this.later = this.later.filter((l) => l.in > 0);
  }

  lies(shapes) {
    for (const s of this.stones) pebble(shapes, [s.at[0], s.at[1] - 0.03, s.at[2]], s.salt * 3 + 1, s.size);
  }
}

export function runsDown(shapes, near, clock) {
  if (Math.hypot(near.x - 253.4, near.z - 56.4) > 6) return;
  Wet.forEach(([x, z, top, low], k) => {
    const long = Math.sqrt((2 * (top - low)) / 7.5);
    for (let i = 0; i < 20; i++) {
      const t = ((clock * 0.8 + luck(i, k) * long * 3) % (long * 1.25)), y = top - 3.75 * t * t, a = luck(i, k + 4) * 6.3, r = 0.05 + 0.12 * luck(i, k + 7);
      if (y > low) shapes.tube([[x + Math.cos(a) * r, y, z + Math.sin(a) * r], [x + Math.cos(a) * r, y + 0.02 + 0.012 * t * 7.5, z + Math.sin(a) * r]], [0.0045, 0.0012], [0.5, 0.52, 0.55, 1], 3);
    }
  });
}
