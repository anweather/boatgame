// What a swimmer in the deep's own page hears: from where the eyes are, which way they look, the hour and the bell one is in, the place as under.js takes it; and who hums where, by the clock (nothing rolled): the first hum from somebody unseen, families greeting at their houses, the net, the pair just wed, the lamp that went out, the one who hums for babies, and the whole town when the lamps are fed. begins() on a touch, step() each frame, hour set by the page.
import { DeepHearing$ as H, Seeded$ } from './hearing.js';
import { Under, brought } from './under.js';

const luck = (i, k) => Seeded$.Unit_Int32_Int32_Int32(33603, i, k), Far = 45;
export const FirstDeep = 19, FirstLong = 13;
export const Hummers = [
  { who: 'the net mender', clip: 'hum-net', every: 47, hours: [6, 18.2], reach: 8 },
  { who: 'the loom hall', clip: 'hum-net', every: 61, hours: [7, 18.2], reach: 7 },
  { who: 'the hall of the long hum', clip: 'hum-asks', every: 37, hours: [0, 24], reach: 12 },
  { who: 'a pair just wed', clip: 'hum-joy', every: 53, hours: [8, 23], reach: 7 },
  { who: 'a family of seven', clip: 'hum-joy', every: 71, hours: [8, 20], reach: 7 },
  { who: 'the lamp keeper\'s mother', clip: 'hum-sorrow', every: 83, hours: [16, 24], reach: 7 },
  { who: 'the one who hums for babies', clip: 'hum-lullaby', every: 88, hours: [18.9, 24], reach: 6 },
];

export function placed(deep, longs, kept, { eye, yaw = 0, time, dry = null, hour = 12, last = 0 }) {
  const f = deep.facts, depth = Math.max(0, -eye[1]), edge = f.edge[Math.max(0, Math.min(f.edge.length - 1, Math.round(eye[0] - f.solid.lo[0])))], out = Math.max(0, eye[2] - edge), to = (at) => {
    const d = at.map((v, i) => v - eye[i]), metres = Math.hypot(...d);
    return { metres, side: Math.sin(Math.atan2(d[0], d[2]) - yaw) * Math.min(1, Math.hypot(d[0], d[2]) / Math.max(0.5, metres)) };
  };
  const p = { depth, hour, reef: out, dry: dry ? (dry.at[1] > -30 ? 'upper' : 'lower') : null, run: 0, last, hums: [] };
  p.grotto = eye[2] < edge - 6 && depth > 15 ? H.Grotto(Math.hypot((eye[0] - 8) / 1.15, eye[2] + 37), 30) : 0;
  const run = deep.solid.runs(eye);
  p.run = Math.min(1, Math.hypot(...run.flow) / f.current.pace) * 0.85;
  p.pens = f.pens.map((q) => to(q.at)).reduce((a, b) => (b.metres < a.metres ? b : a));
  const hums = (key, clip, at, since, reach, loud = 1) => {
    if (since < 0 || since >= longs(clip)) return;
    const o = to(at);
    if (o.metres < Far || clip === 'hum-town') p.hums.push({ key, clip, metres: o.metres, side: o.side, reach, loud, gone: since });
  };
  if (kept.first === undefined && depth > FirstDeep && !dry) Object.assign(kept, { first: time + 2.5, at: [eye[0] + Math.sin(yaw + 2.3) * 12, eye[1] - 4, eye[2] + Math.cos(yaw + 2.3) * 12] });
  if (kept.first === undefined) return p;
  hums('first', 'hum-alone', kept.at, time - kept.first, 8);
  if (time < kept.first + FirstLong) return p;
  if (hour >= H.TownAt - 0.35 && hour <= H.TownAt + 0.5) kept.town ??= time;
  else kept.town = undefined;
  if (kept.town !== undefined) {
    const since = (time - kept.town) % 210;
    if (since < longs('hum-town')) {
      const down = Math.max(0, 14 - depth), o = Math.max(4, Math.hypot(eye[0] - Math.max(-55, Math.min(70, eye[0])), down * 2, Math.max(0, out - 20)));
      p.hums.push({ key: `town ${kept.town}+${Math.floor((time - kept.town) / 210)}`, clip: 'hum-town', metres: o, side: 0, reach: 20, loud: 2.1, gone: since });
      return p;
    }
  }
  const clock = (n, i, every) => [Math.floor((time + every * luck(n, i)) / every), (time + every * luck(n, i)) % every];
  Hummers.forEach((h, i) => {
    const home = f.homes.find((o) => o.who === h.who);
    if (!home || hour < h.hours[0] || hour > h.hours[1]) return;
    const [turn, since] = clock(i, 21, h.every);
    hums(`${h.who} ${turn}`, h.clip, home.at, since, h.reach);
  });
  f.homes.forEach((home, i) => {
    if (home.kind === 'Stall') return;
    const every = 75 + 45 * luck(i, 22), [turn, since] = clock(i, 23, every);
    hums(`home ${i} ${turn}`, `hum-greeting-${i % 10}`, home.at, since, 6, 0.85);
  });
  return p;
}

export class Heard {
  constructor(deep, from = '') {
    Object.assign(this, { deep, from, kept: {}, hour: 12, laid: 0 });
  }

  begins() {
    if (this.air) return void this.air.resume();
    this.air = new (window.AudioContext ?? window.webkitAudioContext)();
    this.coming = brought(this.air, this.from).then((all) => {
      this.longs = (clip) => all.clips[clip].takes[0][1];
      this.sounds = new Under(this.air, all);
    }).catch((e) => console.error(e.message));
  }

  step(eye, yaw, time, dry, last = 0) {
    if (!this.sounds || this.air.state !== 'running') return;
    const now = this.air.currentTime;
    if (now - this.laid < 0.05) return;
    this.laid = now;
    const p = placed(this.deep, this.longs, this.kept, { eye, yaw, time, dry, hour: this.hour, last });
    if (this.hushed) for (const h of p.hums) h.loud *= this.hushed(h);
    p.humming = this.humming ?? 0;
    this.sounds.step(now + 0.03, p);
  }
}
