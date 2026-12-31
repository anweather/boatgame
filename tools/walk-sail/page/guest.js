// A white tern that comes to her when she has left the cay and sits on her bow for the crossing: it looks about, and when a squall comes up from behind it is the first to know. It turns round to it, cries with its wings half open, and then flies on ahead to the island before it is there. Where it is comes from her place and the squall's clock alone, so that everybody aboard sees the same bird.
import { Terns } from './terns.js';

export const From = 600, Until = 262, Comes = 7, Turns = 27, Leaves = 13, Flies = 9, Perch = [-0.5, 0.17, 1.5];
const soft = (v) => (v <= 0 ? 0 : v >= 1 ? 1 : v * v * (3 - 2 * v)), around = (a) => Math.atan2(Math.sin(a), Math.cos(a));

export class Guest {
  constructor() {
    Object.assign(this, { t: -1, gone: 0, turn: 0.5, cried: 0, left: false });
  }

  step(dt, { far, sails, since, squall, pose, frame, clock }) {
    const warned = since > -Turns && since < 5;
    this.is = null;
    if (this.left) this.gone += dt;
    else if (this.t < 0 && !(sails && far < From && (far > Until || warned))) return;
    this.t = Math.max(0, this.t) + dt;
    if (!this.left && this.t > Comes && ((since > -Leaves && since < 5) || far < 70 || !sails && far > From)) this.left = true;
    if (this.gone > Flies) return;
    const perch = pose.out(Perch), [ax, , az] = pose.axes[2], lands = soft(this.t / Comes), leaves = soft(this.gone / Flies), round = 5.2 * (1 - lands), wide = 26 * (1 - lands);
    const [wx, wz] = squall ? frame.way(squall.way[0], squall.way[1]) : [0, 0], looks = warned && squall ? Math.atan2(-wx, -wz) : pose.yaw + 0.7 * Math.sin(Math.floor(clock / 3.7) * 2.3);
    let at = [perch[0] + Math.sin(round) * wide, perch[1] + 9 * (1 - lands), perch[2] + Math.cos(round) * wide], up = 1 - soft((this.t / Comes - 0.9) * 10), to = up > 0.5 ? round - Math.PI / 2 : looks;
    if (this.left) {
      const on = this.gone * this.gone * 1.4;
      at = [perch[0] + ax * on, perch[1] + 7 * leaves, perch[2] + az * on];
      up = soft(this.gone / 0.4);
      to = pose.yaw;
    } else if (warned && up < 0.1) up = 0.55 + 0.35 * Math.sin(clock * 5);
    this.turn += around(to - this.turn) * (1 - Math.exp(-dt * 6));
    this.cries = warned && !this.left && clock > this.cried + 1.3;
    if (this.cries) this.cried = clock;
    this.is = { at, turn: this.turn, up, roll: this.left || lands >= 1 ? 0 : 0.3 };
  }

  draw(gl, shape) {
    if (!this.is || !shape) return null;
    this.bird ??= new One(gl, shape);
    this.bird.is = this.is;
    return this.bird;
  }
}

class One extends Terns {
  constructor(gl, shape) {
    super(gl, { birds: [{ at: [0, 0, 0], turn: 0 }], shape });
  }

  draw(all, counted) {
    const { at, turn, up, roll } = this.is;
    this.lays(all, [...at, turn, roll, up, 0, up > 0 && up < 1 ? 1 : 0.7], counted);
  }
}
