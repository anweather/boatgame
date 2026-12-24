// One's breath under the sea (brief 344): how long it lasts, what uses it, and its three signs, each to be learnt and none a number: sight that draws in, a heart that grows loud, and one's own bubbles, fewer and smaller each time. Nobody drowns: when it is gone somebody comes (rescue.js). Sums only, so that its tests can hold it.
export const Lasts = 105, Fills = 4.5, First = 1.25, Puffs = 5.2;

const soft = (a, b, v) => {
  const t = Math.min(1, Math.max(0, (v - a) / (b - a)));
  return t * t * (3 - 2 * t);
};

export class Breath {
  constructor() {
    Object.assign(this, { left: 1, puffs: [], since: 0, beat: 0, firstTime: true });
  }

  step(dt, { air = false, stroke = 0, hurry = false, mouth = [0, 0, 0], time = 0 }) {
    if (air) {
      if (this.left < 0.5) this.firstTime = false;
      this.left = Math.min(1, this.left + dt / Fills);
      this.since = 0;
    } else {
      this.left = Math.max(0, this.left - ((stroke > 0.1 ? (hurry ? 1.4 : 1) : 0.72) * dt) / (Lasts * (this.firstTime ? First : 1)));
      if ((this.since += dt) > Puffs) {
        this.since = 0;
        this.puffs = [...this.puffs.slice(-3), { at: [...mouth], time, many: Math.round(2 + 15 * this.left), wide: 0.006 + 0.024 * this.left }];
      }
    }
    this.beat += dt * (0.9 + 0.95 * this.last);
    return this;
  }

  get last() {
    return soft(0.5, 0.06, this.left);
  }

  get gone() {
    return this.left <= 0;
  }

  get sight() {
    const b = this.beat % 1, thud = Math.exp(-((b - 0.1) ** 2) / 0.004) + 0.6 * Math.exp(-((b - 0.36) ** 2) / 0.005);
    return 1 - (this.helped ? 0.3 : 0.5) * this.last - 0.045 * thud * this.last;
  }

  foam(put, time) {
    for (const [k, p] of this.puffs.entries()) for (let i = 0; i < p.many; i++) {
      const own = Math.abs(Math.sin(i * 12.9898 + k * 78.233 + p.time) * 43758.5453) % 1, s = time - p.time - own * 0.5, r = p.wide * (0.35 + own);
      if (s < 0 || s > 6) continue;
      const rise = s * (0.55 + 6 * r), y = p.at[1] + rise;
      if (y < -0.1) put(p.at[0] + (own - 0.5) * 0.12 + 0.07 * Math.sin(s * 5 + i) * Math.min(1, s), y, p.at[2] + 0.12 * (((own * 7) % 1) - 0.5) + 0.07 * Math.cos(s * 4.3 + i * 2) * Math.min(1, s), r * (1 + 0.12 * s));
    }
  }
}
