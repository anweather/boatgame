// The light of the first ten minutes: a day is twenty minutes and begins at seven, so the sun stands where the cay's ten pictures have it at each hour. The hours are the walk's own three (noon, a low sun, dusk) laid out anew over the day; no light is made up here. Where the day of the world is another than the first morning's, the one light goes over into the other within a minute (`Turning`), and nobody sees it jump.
import { hourAt } from './light.js';

export const Begins = 7, HoursAMinute = 1.2;
const Marks = [[7, 0], [10.4, 0.5], [14.4, 1], [17.6, 1.5], [19.4, 2]], Steps = 0.1;

export const hourOf = (seconds) => Math.min(19.4, Begins + Math.floor(((seconds / 60) * HoursAMinute) / Steps) * Steps);

export function atHour(hour) {
  const i = Math.max(1, Marks.findIndex(([h]) => h >= hour)), [a, s] = Marks[i - 1], [b, t] = Marks[i];
  return s + ((hour - a) / (b - a)) * (t - s);
}

export function dayOf(facts) {
  const { noon, low, dusk } = facts.hours, warm = (h, by) => h.sunLight.map((v, k) => v * by[k]);
  facts.hours = {
    noon: { ...low, sunHigh: 9, sunFrom: 88, sunLight: warm(low, [0.8, 0.66, 0.5]), lit: 0 },
    low: { ...noon, sunHigh: 44, sunFrom: 132 },
    dusk: { ...noon, sunHigh: 50, sunFrom: 226 },
    after: [{ ...low, sunHigh: 10, sunFrom: 258, at: 1.5, lit: 0.6 }, { ...dusk, sunHigh: 2.5, sunFrom: 268, at: 2 }],
  };
}

export async function dayAt(frames, key, turnedBy = false) {
  const facts = { hours: await fetch('day.json').then((r) => r.json()) }, turn = ((frames[key].turn - frames['the-cay'].turn) * 180) / Math.PI, turned = (h) => ({ ...h, ...(turnedBy ? {} : { clouds: [0.4, 0.5, 2, 1] }), sunFrom: h.sunFrom - turn });
  if (!turnedBy) dayOf(facts);
  return Object.fromEntries(Object.entries(facts.hours).map(([k, h]) => [k, Array.isArray(h) ? h.map(turned) : turned(h)]));
}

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
