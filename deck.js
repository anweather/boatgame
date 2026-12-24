// The raft on a sea of its own for the two rumours that are met at sea: a few long waves by the shared clock, the raft lying in them, her sail hanging, one's feet on her deck, and the friends aboard, each kept in her own frame so that they stand still when she moves.
import { Friend } from './friends.js';
import { Raft } from './raft.js';
import { Water } from './water.js';
import { mix, soft, unit } from './shapes.js';

const Lies = { at: [0, 0], side: [1, 0], ahead: [0, 1], middle: [0, 0] }, Freeboard = 0.13, Half = [0.98, 1.72], Mast = [0, 1.4, 0.26];
export const Stern = [0.42, -1.3];

export class Afloat {
  constructor(at, axes) {
    Object.assign(this, { at, axes });
  }

  out(p) {
    return [0, 1, 2].map((k) => this.at[k] + this.axes[0][k] * p[0] + this.axes[1][k] * p[1] + this.axes[2][k] * p[2]);
  }

  in(p) {
    const d = p.map((v, k) => v - this.at[k]);
    return this.axes.map((a) => a[0] * d[0] + a[1] * d[1] + a[2] * d[2]);
  }

  get yaw() {
    return Math.atan2(this.axes[2][0], this.axes[2][2]);
  }

  matrix() {
    const [r, u, f] = this.axes;
    return new Float32Array([...r, 0, ...u, 0, ...f, 0, ...this.at, 1]);
  }
}

export const wavesOf = (high, from = 0.6) => [[52, 0.1], [37, 0.07], [23, 0.035], [13, 0.016], [7.5, 0.007]].map(([long, a], i) => {
  const way = from + [0, 0.5, -0.45, 0.9, -1][i], k = (Math.PI * 2) / long;
  return { row: [Math.sin(way), Math.cos(way), k, a * high, a * high * 0.5], quick: Math.sqrt(9.81 * k), late: i * 2.1 };
});
export const seaAt = (waves, x, z, clock) => waves.reduce((n, { row: [dx, dz, k, a], quick, late }) => n + a * Math.sin(k * (dx * x + dz * z) - quick * clock - late), 0);

export function layAt(waves, [x, z], clock, seaLevel = seaAt) {
  const h = (dx, dz) => seaLevel(waves, x + dx, z + dz, clock), up = unit([-(h(1.2, 0) - h(-1.2, 0)) / 2.4, 1, -(h(0, 2) - h(0, -2)) / 4]), ahead = unit([-up[0] * 0, -up[2] / up[1], 1]), side = [up[1] * ahead[2] - up[2] * ahead[1], up[2] * ahead[0] - up[0] * ahead[2], up[0] * ahead[1] - up[1] * ahead[0]];
  return new Afloat([x, (h(0, 0) * 2 + h(1.2, 0) + h(-1.2, 0) + h(0, 2) + h(0, -2)) / 6 + Freeboard, z], [side, up, ahead]);
}

export function furled(across, up, clock) {
  const points = new Float32Array((across + 1) * (up + 1) * 3);
  for (let j = 0; j <= up; j++) for (let i = 0; i <= across; i++) {
    const u = i / across, v = j / up, a = (1 - v) * Math.PI * 3.6, tied = 0.55 + 0.45 * Math.abs(Math.sin(u * Math.PI * 5)), r = (0.05 + 0.06 * (1 - v)) * tied * (0.9 + 0.2 * Math.sin(u * 31 + v * 9));
    points.set([(u - 0.5) * 3.3, 3.78 - r * (1 - Math.cos(a)) - 0.03 * Math.sin(u * Math.PI) + 0.006 * Math.sin(clock * 0.8 + u * 9), r * Math.sin(a)], (j * (across + 1) + i) * 3);
  }
  return points;
}

export class Deck {
  constructor({ drawn, small, told, waves, at, calm, lantern = false, kinds = [], turn = 12 }) {
    const { gl } = drawn;
    Object.assign(this, { waves, at: [...at], calm, turn, raft: new Raft(gl, told, lantern), water: new Water(gl, small, ['CALM', ...kinds]), told, feet: [Stern[0], 0.02, Stern[1]], helm: 0, speed: 0 });
    this.water.bank(waves.map((w) => w.row));
    this.water.fold = 0.46;
    this.water.more = { calm };
  }

  step(dt, clock) {
    this.pose = layAt(this.waves, this.at, clock);
    const { told } = this;
    this.raft.shaped({ pose: this.pose, points: furled(told.across, told.up, clock), turn: this.turn + 2 * Math.sin(clock * 0.31), ahead: 0, helm: this.helm, blows: [0.12, 0, 0.05], now: clock, hand: null });
    this.water.told({ phases: this.waves.map((w) => (w.quick * clock + w.late) % (Math.PI * 2)), gusts: new Float32Array(20), wind: [0.5, 0, 0.8], frame: Lies, pose: this.pose, speed: this.speed, now: performance.now() / 1000, share: 1 });
  }

  walks(dt, vx, vz) {
    const { axes } = this.pose, a = axes[0], f = axes[2];
    let x = this.feet[0] + (vx * a[0] + vz * a[2]) * dt, z = this.feet[2] + (vx * f[0] + vz * f[2]) * dt;
    x = Math.max(-Half[0], Math.min(Half[0], x));
    z = Math.max(-Half[1], Math.min(Half[1], z));
    const dx = x - Mast[0], dz = z - Mast[1], d = Math.hypot(dx, dz);
    if (d < Mast[2]) [x, z] = [Mast[0] + (dx / (d || 1)) * Mast[2], Mast[1] + (dz / (d || 1)) * Mast[2]];
    this.feet = [x, 0.02, z];
  }

  stood() {
    return this.pose.out(this.feet);
  }

  rows(dt, much, clock) {
    const pulls = much > 0 ? 0.55 + 0.45 * Math.sin(clock * 2.4) : 0;
    this.speed += (much * 2.7 * pulls * 1.6 - this.speed) * (1 - Math.exp(-dt * 0.9));
    this.helm = (much > 0 ? 16 : 0) * Math.sin(clock * 2.4) * soft(Math.abs(this.speed)) + this.helm * 0;
    return Math.max(0, this.speed) * dt;
  }
}

export class Aboard extends Friend {
  constructor(folk, who, deck, origin) {
    super(folk, who);
    Object.assign(this, { deck, origin });
  }

  step(now, dt) {
    this.at = this.own;
    if (!super.step(now, dt)) return false;
    this.own = this.at;
    const { deck } = this;
    this.at = deck.pose ? deck.pose.out(this.own.map((v, k) => v - this.origin[k])) : this.own;
    this.figure.at = [...this.at];
    return true;
  }
}
