// The game's wind sea for the look bench: StormSea.Energies (the storm's sets gathered too) and SeaWaves.Set (core/SeaLook, the game's Sea/SeaWaves.cs)
// in JavaScript over the bank the core wrote, so a knob can move the sea live; the bench checks it against the core's own.
export const MaxDrawn = 64;
const Gravity = 9.81;
const lerp = (a, b, t) => a + (b - a) * t;
const clamp01 = (x) => Math.min(1, Math.max(0, x));

export function table(t, strength) {
  const s = Math.min(Math.max(strength, 0), t.length - 1);
  const lo = Math.min(Math.floor(s), t.length - 2);
  return lerp(t[lo], t[lo + 1], s - lo);
}

function deltaAngle(current, target) {
  let d = (((target - current) % 360) + 360) % 360;
  if (d > 180) d -= 360;
  return d;
}

export function chop(hs, t) {
  if (hs <= t.hs[0]) return t.chop[0];
  for (let i = 1; i < t.hs.length; i++)
    if (hs <= t.hs[i]) return lerp(t.chop[i - 1], t.chop[i], (hs - t.hs[i - 1]) / (t.hs[i] - t.hs[i - 1]));
  return t.chop[t.hs.length - 1];
}

const smoothStep = (t) => {
  const c = clamp01(t);
  return -2 * c * c * c + 3 * c * c;
};

export function band(t, i) {
  const open = t.openBands * t.ways;
  return i < open ? Math.floor(i / t.ways) : t.openBands + Math.floor((i - open) / t.setWays);
}

function gatherSets(core, energy, lp, sets) {
  const t = core.tables, open = t.openBands * t.ways;
  let gathered = 0, spike = 0;
  core.bank.forEach(([, , k], i) => {
    const x = (2 * Math.PI) / k / lp;
    if (i < open) {
      const take = energy[i] * sets * smoothStep((x - t.setsFrom) / t.setsTaper);
      energy[i] -= take;
      gathered += take;
    } else {
      energy[i] *= Math.exp(-0.5 * Math.pow(Math.log(x) / t.setsWidth, 2));
      spike += energy[i];
    }
  });
  const into = spike > 1e-12 ? gathered / spike : 0;
  for (let i = open; i < energy.length; i++) energy[i] *= into;
}

const edge = (a, cut) => (cut <= 0 ? 1 : clamp01((a - cut) / cut));

export function build(core, knobs) {
  const t = core.tables;
  const hs = table(t.hs, knobs.wind) * knobs.hsScale;
  const lp = table(t.length, knobs.wind) * knobs.lengthScale;
  const storm = clamp01(knobs.wind - 4);
  const narrow = (lerp(1, t.narrowing, storm) + (t.hurricaneNarrowing - t.narrowing) * clamp01(knobs.wind - 5)) * knobs.spread;
  const sets = clamp01(storm * (knobs.sets ?? 1));
  const open = t.openBands * t.ways;
  const energy = new Float64Array(core.bank.length);
  const bands = band(t, core.bank.length - 1) + 1;
  const wide = new Float64Array(bands), thin = new Float64Array(bands);
  core.bank.forEach(([dx, dz, k], i) => {
    const off = Math.abs(deltaAngle(0, (Math.atan2(dz, dx) * 180) / Math.PI));
    if (off >= 90) return;
    const c = Math.cos((off * Math.PI) / 180), n = lerp(2, 6, clamp01((2 * Math.PI) / k / lp));
    wide[band(t, i)] += Math.pow(c, n);
    thin[band(t, i)] += Math.pow(c, n * narrow);
  });
  core.bank.forEach(([dx, dz, k], i) => {
    if (sets <= 0 && i >= open) {
      energy[i] = 0;
      return;
    }
    const x = (2 * Math.PI) / k / lp;
    const angle = (Math.atan2(dz, dx) * 180) / Math.PI;
    const shape = x <= 1 ? Math.pow(x, 2.2) : Math.exp(-((x - 1) * (x - 1)) / knobs.width);
    const off = Math.abs(deltaAngle(0, angle));
    const e = off < 90 ? shape * Math.pow(Math.cos((off * Math.PI) / 180), lerp(2, 6, clamp01(x)) * narrow) : 0;
    const b = band(t, i);
    energy[i] = narrow !== 1 && thin[b] > 0 ? (e * wide[b]) / thin[b] : e;
  });
  if (sets > 0) gatherSets(core, energy, lp, sets);
  let sum = 0;
  for (let i = 0; i < energy.length; i++) sum += energy[i];
  const scale = sum > 1e-9 ? (hs * hs) / (8 * sum) : 0;
  for (let i = 0; i < energy.length; i++) energy[i] *= scale;

  const waves = [];
  const swell = (angle, length, a, phase0) => {
    const k = (2 * Math.PI) / Math.max(length, 1);
    const r = (angle * Math.PI) / 180;
    waves.push({ dx: Math.cos(r), dz: Math.sin(r), k, a, omega: Math.sqrt(Gravity * k), phase0 });
  };
  if (knobs.swellHeight > 0.01) {
    const a = knobs.swellHeight * 0.5;
    const p = core.swellPhases;
    swell(knobs.swellTurn, knobs.swellLength, a * 0.84, p[0]);
    swell(knobs.swellTurn + 6, knobs.swellLength * 1.12, a * 0.42, p[1]);
    swell(knobs.swellTurn - 5, knobs.swellLength * 0.9, a * 0.35, p[2]);
  }
  const swellCount = waves.length;
  const order = [...energy.keys()].sort((i, j) => energy[j] - energy[i]);
  const room = MaxDrawn - swellCount;
  const drawCut = Math.sqrt(Math.max(0, energy[order[room]]));
  for (let n = 0; n < room; n++) {
    let a = Math.sqrt(Math.max(0, energy[order[n]]));
    a *= edge(a, drawCut);
    if (a < 1e-4) break;
    const [dx, dz, k, phase0] = core.bank[order[n]];
    waves.push({ dx, dz, k, a, omega: Math.sqrt(Gravity * k), phase0 });
  }
  let steep = 0, sumSq = 0;
  for (const w of waves) {
    steep += w.a * w.k * w.a * w.k;
    sumSq += w.a * w.a;
  }
  const significant = 4 * Math.sqrt(sumSq * 0.5);
  const usual = Math.sqrt(steep * 0.5);
  const q = usual > 1e-6 ? Math.min((knobs.qScale * lerp(1, t.sharpness, storm) * chop(significant, t)) / (3 * usual), knobs.qMax) : 0;
  for (const w of waves) w.q = q;
  return { waves, significant, q, peakLength: lp };
}

export function matchesCore(core) {
  const mine = build(core, core.knobs).waves;
  if (mine.length !== core.waves.length) return { ok: false, worst: Infinity, why: `${mine.length} waves against the core's ${core.waves.length}` };
  let worst = 0;
  core.waves.forEach(([dx, dz, k, a, q], i) => {
    const w = mine[i];
    worst = Math.max(worst, Math.abs(w.dx - dx), Math.abs(w.dz - dz), Math.abs(w.k - k) / k, Math.abs(w.a - a), Math.abs(w.q - q));
  });
  return { ok: worst < 1e-3, worst };
}

export function phases(waves, time) {
  return waves.map((w) => {
    const p = w.omega * time + w.phase0;
    return p - Math.floor(p / (2 * Math.PI)) * 2 * Math.PI;
  });
}

export function surfaceAt(waves, phase, x, z) {
  let h = 0, hx = 0, hz = 0, jxx = 1, jxz = 0, jzz = 1, ox = 0, oz = 0;
  for (let i = 0; i < waves.length; i++) {
    const w = waves[i];
    const f = w.k * (w.dx * x + w.dz * z) - phase[i];
    const c = Math.cos(f), s = Math.sin(f), ak = w.a * w.k;
    h += w.a * s;
    ox += w.q * w.a * w.dx * c;
    oz += w.q * w.a * w.dz * c;
    hx += ak * w.dx * c;
    hz += ak * w.dz * c;
    const fold = w.q * ak * s;
    jxx -= fold * w.dx * w.dx;
    jxz -= fold * w.dx * w.dz;
    jzz -= fold * w.dz * w.dz;
  }
  return { h, ox, oz, hx, hz, det: jxx * jzz - jxz * jxz };
}

export function heightAt(waves, phase, x, z) {
  let x0 = x, z0 = z, d = null;
  for (let i = 0; i < 4; i++) {
    d = surfaceAt(waves, phase, x0, z0);
    x0 = x - d.ox;
    z0 = z - d.oz;
  }
  return surfaceAt(waves, phase, x0, z0).h;
}
