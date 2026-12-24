// One's breath under the sea (briefs 344 and 361): the game's own rule (DeepBreath.cs, by rules.js), with what the page draws of it: the bubbles one let go lately.
import { DeepBreath$ } from './rules.js';

export const Lasts = DeepBreath$.Lasts;

export class Breath {
  constructor() {
    Object.assign(this, { of: DeepBreath$.fresh(), puffs: [] });
  }

  step(dt, { air = false, stroke = 0, hurry = false, mouth = [0, 0, 0], time = 0 }) {
    if (this.of.Step(dt, air, stroke, hurry)) this.puffs = [...this.puffs.slice(-3), { at: [...mouth], time, many: this.of.Many, wide: this.of.BubbleWide }];
    return this;
  }

  get left() {
    return this.of.left;
  }

  set left(v) {
    this.of.left = Math.fround(v);
  }

  set beat(v) {
    this.of.beat = Math.fround(v);
  }

  set helped(v) {
    this.of.helped = v;
  }

  get last() {
    return this.of.Last;
  }

  get gone() {
    return this.of.Gone;
  }

  get sight() {
    return this.of.Sight;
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
