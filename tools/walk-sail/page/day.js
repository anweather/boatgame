// The light of the first ten minutes: a day is twenty minutes and begins at seven, so the sun stands where the cay's ten pictures have it at each hour. The hours are the walk's own three (noon, a low sun, dusk) laid out anew over the day; no light is made up here. Everybody in a party has one day (Day): each page counts its own seconds and goes over, a little at a time, to whoever's day is the furthest on.
export const Begins = 7, HoursAMinute = 1.2;
const Marks = [[7, 0], [10.4, 0.5], [14.4, 1], [17.6, 1.5], [19.4, 2]], Steps = 0.1, Hastens = 20, Apart = 3;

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

export function secondsAt(t) {
  const i = Math.max(1, Marks.findIndex(([, at]) => at >= t)), [a, s] = Marks[i - 1], [b, e] = Marks[i];
  return ((a + ((Math.min(2, t) - s) / (e - s)) * (b - a) - Begins) / HoursAMinute) * 60;
}

export const Dusk = secondsAt(1.5);

export class Day {
  constructor() {
    Object.assign(this, { gone: 0, far: 0, fresh: true });
  }

  get at() {
    return atHour(hourOf(this.gone));
  }

  step(dt) {
    this.gone += dt + Math.min(this.far, dt * Hastens);
    this.far = Math.max(0, this.far - dt * Hastens);
  }

  hears(gone) {
    const ahead = gone - this.gone;
    if (this.fresh && ahead > Apart) this.gone = gone;
    else this.far = ahead > Apart ? ahead : 0;
    this.fresh = false;
  }

  begins(gone) {
    Object.assign(this, { gone, far: 0, fresh: false });
  }
}
