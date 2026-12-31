// One light going over into another: where the day of the world is another than the first morning's, the light there is becomes the world's within a minute, sun, shadows and all, in every place that is open, and nobody sees it jump. It mixes the two; no light is made up here.
import { hourAt } from './light.js';

const mixed = (a, b, u) => (Array.isArray(b) ? b.map((v, i) => mixed(a[i], v, u)) : typeof b === 'number' && typeof a === 'number' ? a + (b - a) * u : b), each = (hours, f) => Object.fromEntries(Object.entries(hours).map(([k, h]) => [k, Array.isArray(h) ? h.map(f) : f(h)])), Kept = ['at', 'folk', 'sea'];
export const turnedBy = (hours, by) => each(hours, (h) => ({ ...h, sunFrom: h.sunFrom + by }));

export function between(was, t, hours, to, u) {
  const now = hourAt(was, t), a = { ...now, sunHigh: now.up, sunFrom: (Math.atan2(now.sun[0], now.sun[2]) * 180) / Math.PI }, near = 360 * Math.round((a.sunFrom - hourAt(hours, to).sunFrom) / 360);
  return each(hours, (h) => Object.fromEntries(Object.entries({ ...h, sunFrom: h.sunFrom + near }).map(([k, v]) => [k, Kept.includes(k) || a[k] === undefined ? v : mixed(a[k], v, u)])));
}

export class Turning {
  constructor(was, t, final, seconds = 60) {
    Object.assign(this, { was, t, final, seconds, gone: 0, laid: new Map() });
  }

  step(dt, places, to) {
    this.gone += dt;
    const x = Math.min(1, this.gone / this.seconds), u = x * x * (3 - 2 * x);
    for (const { key, facts, turn } of places) {
      const last = this.laid.get(key), final = !last ? turnedBy(this.final, -turn) : facts.hours === last.hours ? last.final : facts.hours, hours = x < 1 ? between(turnedBy(this.was, -turn), this.t, final, to, u) : final;
      this.laid.set(key, { hours, final });
      facts.hours = hours;
    }
    return x < 1;
  }
}
