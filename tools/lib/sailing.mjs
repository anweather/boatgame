// Sailing's quick run without Unity beside the Unity run's (T16): reads the core's lines (core/Sailing) and the scripted run's kept line for the first crossing, holds the Editor tools' last measured numbers for the calm (B87), the swell's feel (H02) and the raft's way in it (B112), and sets each number beside its pair with how far apart they are.
export const within = 0.15;

export const unityKept = {
  calm: { source: 'glass.mjs on the Mac, T20 (2026-11-21; the glass skip point\'s own sea, a 1.56 m swell)', madeGood: [1.11, 0.49, 0.29, 0.25, 0.29, 0.20] },
  feel: {
    source: 'swell.mjs on the Mac, T20 (2026-11-21)',
    ahead: [1.04, 2.5, 1.61, 3.6],
    'on the bow': [1.66, 4.2, 1.33, 3.2],
    abeam: [1.67, 3.8, 0.57, 1.7],
    'on the quarter': [1.18, 2.3, 1.21, 2.8],
    astern: [0.90, 2.6, 1.93, 4.5],
  },
  way: { source: 'swell.mjs on the PC, B376 (2026-12-03, after B362)', 'no swell': 1.65, 'the swell astern': 1.82, 'the swell on the quarter': 1.69, 'the swell abeam': 1.70 },
};

export const named = {
  'B87 coasting in a calm': 'named (T20): Unity\'s calm is the glass skip point\'s sea, not the core\'s',
  'B112 before the wind in the swell': 'named (T20, B376): Unity\'s raft goes 5 to 22% slower, the cause in Unity not found',
};

const num = (s) => Number(s);

export function trip(line) {
  if (!line) return null;
  const m = (re) => re.exec(line);
  const arrived = m(/arrived in (\d+) min (\d+) s/);
  const went = m(/raft went (\d+) m \(([\d.]+) m\/s\)/);
  const tipped = m(/tipped to (\d+) deg/);
  const carried = m(/carried (-?[\d.]+) to (-?[\d.]+) m/);
  const gust = m(/the warning sign ([\d.]+) m from the dock's head, the gust ([\d.]+) m/);
  const broke = m(/the mast broke ([\d.]+) m, (\d+) min (\d+) s into the trip; within 10 m of the dock's head (\d+) s after it broke/);
  return {
    time: arrived ? num(arrived[1]) * 60 + num(arrived[2]) : NaN,
    went: went ? num(went[1]) : NaN,
    speed: went ? num(went[2]) : NaN,
    tipped: tipped ? num(tipped[1]) : NaN,
    low: carried ? num(carried[1]) : NaN,
    high: carried ? num(carried[2]) : NaN,
    sign: gust ? num(gust[1]) : NaN,
    gust: gust ? num(gust[2]) : NaN,
    broke: broke ? num(broke[1]) : NaN,
    brokeInto: broke ? num(broke[2]) * 60 + num(broke[3]) : NaN,
    rowed: broke ? num(broke[4]) : NaN,
  };
}

export function core(text) {
  const lines = text.split('\n');
  const r = { trip: null, calm: null, feel: {}, way: {} };
  for (const l of lines) {
    if (l.startsWith('9 the first crossing')) r.trip = trip(l);
    let m = /^B87 .*made good each 10 s: ([\d., ]+) m\/s/.exec(l);
    if (m) r.calm = m[1].split(',').map((x) => Number(x.trim()));
    m = /^H02 swell (.+): roll ([\d.]+) deg rms \(([\d.]+) at most\), pitch ([\d.]+) deg rms \(([\d.]+) at most\)/.exec(l);
    if (m) r.feel[m[1]] = [num(m[2]), num(m[3]), num(m[4]), num(m[5])];
    m = /^B112 (.+): (-?[\d.]+) m\/s down the wind/.exec(l);
    if (m) r.way[m[1]] = num(m[2]);
  }
  return r;
}

export function off(unity, ours) {
  if (!Number.isFinite(unity) || !Number.isFinite(ours)) return NaN;
  if (unity === 0) return ours === 0 ? 0 : Infinity;
  return (ours - unity) / Math.abs(unity);
}

const minSec = (s) => `${Math.floor(s / 60)} min ${String(Math.round(s % 60)).padStart(2, '0')} s`;

export function rows(unityTrip, ours) {
  const r = [];
  const add = (scene, what, unity, coreValue, shown = (v) => String(v), judged = true) => r.push({ scene, what, unity, core: coreValue, shown, judged, off: off(unity, coreValue) });
  if (ours.trip) {
    const u = unityTrip ?? {};
    const t = ours.trip;
    add('9 the first crossing', 'arrived in', u.time, t.time, minSec);
    add('9 the first crossing', 'raft went (m)', u.went, t.went);
    add('9 the first crossing', 'its speed (m/s)', u.speed, t.speed);
    add('9 the first crossing', 'the gust struck, from the dock (m)', u.gust, t.gust);
    add('9 the first crossing', 'the mast broke, from the dock (m)', u.broke, t.broke);
    add('9 the first crossing', 'the mast broke, into the trip', u.brokeInto, t.brokeInto, minSec);
    add('9 the first crossing', 'rowed in after it broke (s)', u.rowed, t.rowed);
    add('9 the first crossing', 'tipped to (deg)', u.tipped, t.tipped, String, false);
    add('9 the first crossing', 'carried, lowest (m)', u.low, t.low, String, false);
    add('9 the first crossing', 'carried, highest (m)', u.high, t.high, String, false);
  }
  if (ours.calm) ours.calm.forEach((v, i) => add('B87 coasting in a calm', `made good ${i * 10} to ${i * 10 + 10} s (m/s)`, unityKept.calm.madeGood[i], v));
  for (const [name, v] of Object.entries(ours.feel)) {
    const u = unityKept.feel[name] ?? [];
    add('H02 the swell held', `${name}: roll rms (deg)`, u[0], v[0], String, false);
    add('H02 the swell held', `${name}: pitch rms (deg)`, u[2], v[2], String, false);
  }
  for (const [name, v] of Object.entries(ours.way)) add('B112 before the wind in the swell', `${name} (m/s down the wind)`, unityKept.way[name], v);
  return r;
}

export function shape(feel) {
  const f = (n, i) => feel[n]?.[i];
  if (!feel.abeam || !feel.ahead || !feel.astern) return null;
  return {
    rollAbeamOverAhead: f('abeam', 0) / f('ahead', 0),
    pitchAheadOverAbeam: f('ahead', 2) / f('abeam', 2),
    pitchAsternOverAbeam: f('astern', 2) / f('abeam', 2),
  };
}

export function table(list) {
  const pct = (x) => (Number.isFinite(x) ? `${x >= 0 ? '+' : ''}${(x * 100).toFixed(0)}%` : '');
  const out = [];
  let scene = null;
  for (const row of list) {
    if (row.scene !== scene) { scene = row.scene; out.push(scene); }
    const flag = !row.judged || !Number.isFinite(row.off) ? '' : Math.abs(row.off) <= within ? '  ok' : named[row.scene] ? `  over 15%, ${named[row.scene]}` : '  over 15%';
    out.push(`  ${row.what.padEnd(46)} Unity ${(Number.isFinite(row.unity) ? row.shown(row.unity) : '-').padStart(12)}   core ${(Number.isFinite(row.core) ? row.shown(row.core) : '-').padStart(12)}   ${pct(row.off).padStart(5)}${flag}`);
  }
  return out.join('\n');
}
