// The White Salt City's own light, laid over the crossing's as one comes near it and taken off again as one leaves: at noon the sky pales and the white ground throws the sun back from below, so that everything is hot and nearly without shade; at dusk all of it, ground and walls, turns the pink of the sky. Colours alone: where the sun stands is the crossing's.
import { Frame } from './frames.js';

const Key = 'salt-quarter', From = 430, Till = 130, Steps = 24;
export const Own = {
  noon: { sunLight: [1.5, 1.42, 1.28], mean: [0.78, 0.765, 0.73], rise: [-0.04, -0.01, 0.05], bend: [0.02, 0.03, 0.05], high: [0.16, 0.34, 0.62], low: [0.98, 0.98, 0.95], glow: [0.62, 0.58, 0.5], haze: [1500, 25] },
  low: { sunLight: [2.1, 1.0, 0.5], mean: [0.36, 0.28, 0.3], rise: [0.04, 0.05, 0.12], bend: [-0.03, 0, 0.03], high: [0.2, 0.22, 0.46], low: [1.0, 0.6, 0.48], glow: [0.4, 0.19, 0.1], haze: [1700, 25] },
  dusk: { sunLight: [0.42, 0.14, 0.13], mean: [0.25, 0.135, 0.2], rise: [0.02, 0.02, 0.1], bend: [0, 0, 0.03], high: [0.05, 0.035, 0.17], low: [0.86, 0.33, 0.4], glow: [0.2, 0.06, 0.06], haze: [2200, 25] },
};

const mixed = (a, b, k) => a.map((v, i) => v + ((b[i] ?? v) - v) * k);
const Highs = [[2.5, Own.dusk], [13, Own.low], [40, Own.noon]];
export function ownAt(high) {
  const i = Math.max(1, Highs.findIndex(([h]) => h >= high)), [[a, from], [b, to]] = high > 40 ? [Highs[1], Highs[2]] : [Highs[i - 1], Highs[i]], u = Math.max(0, Math.min(1, (high - a) / (b - a)));
  return Object.fromEntries(Object.entries(from).map(([n, v]) => [n, mixed(v, to[n], u)]));
}

export function lighted(hours, k) {
  const over = (h) => ({ ...h, ...Object.fromEntries(Object.entries(ownAt(h.sunHigh)).filter(([n]) => h[n]).map(([n, v]) => [n, mixed(h[n], v, k)])) });
  return Object.fromEntries(Object.entries(hours).map(([n, h]) => [n, Array.isArray(h) ? h.map(over) : over(h)]));
}

export const nearly = (far) => {
  const u = Math.max(0, Math.min(1, (From - far) / (From - Till)));
  return Math.round(u * u * (3 - 2 * u) * Steps) / Steps;
};

export class Glare {
  constructor(voyage) {
    Object.assign(this, { voyage, base: null, laid: null, much: -1 });
  }

  step() {
    const { voyage: v } = this, town = v.places[Key]?.town, facts = town?.facts;
    v.water.diked = v.key === Key && town ? (v.ways.seen?.lane?.dikes(town.grids[1]) ?? null) : null;
    if (!facts || v.key !== Key || !v.row || !(v.frames[Key] instanceof Frame)) return;
    const [x, z] = v.on ? (v.on === 'sea' ? v.sea : [v.row[0], v.row[2]]) : v.headOf(Key), [a, b] = v.headOf(Key), much = nearly(Math.hypot(x - a, z - b));
    if (facts.hours !== this.laid) this.base = facts.hours;
    else if (much === this.much) return;
    this.much = much;
    facts.hours = this.laid = lighted(this.base, much);
  }
}
