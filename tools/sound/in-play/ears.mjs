// A place of the game heard with no Unity: its list (Resources/TownSound/<place>.json) through the game's own rule (TownHearing, out of tools/walk-page/page/rules.js), ten times a second as TownSound asks it, its clips laid into two ears by where they come from, dulled as the rule says; told second by second. No room answers here and no head shades: levels, sides and what plays are the game's, the hall round them is not.
import { execFileSync } from 'node:child_process';
import { readFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { TownHearing$, TownNow$, TownShape$, TownShape_Room$, TownSounds$, TownSounds_Clip$, TownSounds_Sound$ } from '../../walk-page/page/rules.js';

const root = resolve(dirname(fileURLToPath(import.meta.url)), '../../..'), sounds = join(root, 'unity/Assets/Resources/TownSound');
export const Rate = 22050, Often = 0.1;

export const read = (place) => JSON.parse(readFileSync(join(sounds, `${place}.json`), 'utf8'));

const decoded = new Map();
export function samplesOf(file, rate = Rate) {
  const key = `${file} ${rate}`;
  if (!decoded.has(key)) {
    const b = execFileSync('ffmpeg', ['-v', 'error', '-i', join(sounds, file), '-ac', '1', '-ar', String(rate), '-f', 'f32le', '-'], { maxBuffer: 1 << 28 });
    decoded.set(key, new Float32Array(b.buffer.slice(b.byteOffset, b.byteOffset + b.length)));
  }
  return decoded.get(key);
}

export const rms = (s, a = 0, b = s.length) => {
  let sum = 0;
  for (let i = a; i < b; i++) sum += s[i] * s[i];
  return Math.sqrt(sum / Math.max(1, b - a));
};
export const db = (v) => 20 * Math.log10(Math.max(v, 1e-6));

export function townOf(list) {
  const t = Object.assign(TownSounds$.fresh(), { seed: list.seed });
  for (const [name, { takes = null, loop }] of Object.entries(list.clips)) t.clips.set(name, Object.assign(TownSounds_Clip$.fresh(), takes ? { takes } : { loopFrom: loop[0], loopLong: loop[1] }));
  for (const s of list.sounds) t.sounds.push(Object.assign(TownSounds_Sound$.fresh(), s, { wind: !!s.wind, stirred: !!s.stirred, over: !!s.over, answered: !!s.answered }));
  return t;
}

export function shapeOf(rooms = []) {
  const s = TownShape$.fresh();
  for (const r of rooms) s.rooms.push(TownShape_Room$.make(r.at, r.size, Math.sin((r.turn * Math.PI) / 180), Math.cos((r.turn * Math.PI) / 180), r.doors));
  return s;
}

const bearing = (list, hour) => {
  const b = (TownHearing$.ShareAt(list.wind.from, hour) * Math.PI) / 180;
  return [Math.sin(b), 0, Math.cos(b)];
};

const straight = (ear, at) => [Math.hypot(...at.map((v, i) => v - ear[i])), 0.05, 1, ...at];

export function deepComes(ear, faces, at, dry) {
  const to = at.map((v, i) => v - ear[i]), metres = Math.hypot(...to), dull = dry ? 0.8 : Math.min(1, Math.max(0, Math.log((700 + 1800 * Math.exp(-metres / 25)) / 16000) / Math.log(450 / 16000))), yaw = (faces * Math.PI) / 180, side = metres > 0.05 ? (0.3 * (to[0] * Math.cos(yaw) - to[2] * Math.sin(yaw))) / metres : 0, on = Math.sqrt(1 - side * side), far = Math.max(metres, 1);
  return [metres, dull, 10 ** ((12 * dull + (dry ? -29 : 0)) / 20), ear[0] + (Math.cos(yaw) * side + Math.sin(yaw) * on) * far, ear[1], ear[2] + (-Math.sin(yaw) * side + Math.cos(yaw) * on) * far];
}

export function nowOf(list, spot, clock, t) {
  const { hour = 12, wet = 0, grey = 0, lit = 0, light = null, stirred = 0, gone = null, wind = null, over = 0, close = 0, comes = null, listens = null } = spot, at = (v) => (typeof v === 'function' ? v(t) : v);
  return Object.assign(TownNow$.fresh(), {
    clock, hour, wet, grey: at(grey), lit: at(lit), light: at(light), stirred: at(stirred), evening: at(gone), over: at(over), close: at(close),
    ...(comes ? { comes: ([x, y, z]) => at(comes)[`${x} ${y} ${z}`] ?? (light ? straight(typeof spot.ear === 'function' ? spot.ear(t) : spot.ear, [x, y, z]) : null) } : {}),
    ...(listens ? { comes: (p) => deepComes(typeof spot.ear === 'function' ? spot.ear(t) : spot.ear, spot.faces, p, listens.dry) } : {}),
    ...(!list.wind && wind !== null ? { air: at(wind) } : {}),
    ...(list.wind && wind !== null ? { air: TownHearing$.ShareAt(list.wind.day, hour) * at(wind) * TownHearing$.WindAt(clock), from: bearing(list, hour) } : {}),
  });
}

export function hears(list, spot, seconds = 30, clock = 40000) {
  const town = townOf(list), shape = shapeOf(spot.rooms), all = new Map(), n = Math.round(seconds * Rate), left = new Float32Array(n), right = new Float32Array(n), used = new Set();
  let most = 0;
  const steps = Math.round(seconds / Often), block = Math.round(Often * Rate), yaw = ((spot.faces ?? 0) * Math.PI) / 180, playing = new Map();
  for (let k = 0; k < steps; k++) {
    const t = k * Often, ear = typeof spot.ear === 'function' ? spot.ear(t) : spot.ear, voices = TownHearing$.Heard(town, shape, ear, nowOf(list, spot, clock + t, t));
    most = Math.max(most, voices.length);
    const here = new Set();
    for (const v of voices) {
      const name = list.sounds[v.sound].name, key = v.Key, had = all.get(name) ?? { loudest: 0, spots: new Set() };
      had.loudest = Math.max(had.loudest, v.loud), had.spots.add(key);
      all.set(name, had), used.add(v.clip), here.add(key);
      const d = [v.at[0] - ear[0], v.at[1] - ear[1], v.at[2] - ear[2]], far = Math.hypot(...d), side = far < 0.35 ? 0 : (d[0] * Math.cos(yaw) - d[2] * Math.sin(yaw)) / far;
      const p = playing.get(key) ?? { gain: v.stroke ? v.loud : 0, low: 0, phase: TownHearing$.Luck(list.seed, v.sound * 97 + v.spot, 0, 10) };
      playing.set(key, p);
      lays(p, v, list.clips[v.clip], k * block, block, clock + t, side);
    }
    for (const [key, p] of playing) if (!here.has(key) && !p.stroke) (p.gain = 0), playing.delete(key);
  }
  function lays(p, v, clip, from, count, now, side) {
    const s = samplesOf(clip.file), [a, long] = clip.takes ? clip.takes[v.take] : clip.loop, first = a * Rate, all = long * Rate, k = 1 - Math.exp((-2 * Math.PI * Math.min(TownHearing$.Cutoff(v.dull), Rate * 0.45)) / Rate), l = Math.sqrt((1 - side) / 2), r = Math.sqrt((1 + side) / 2);
    p.stroke = v.stroke;
    for (let i = 0; i < count && from + i < n; i++) {
      p.gain += (v.loud - p.gain) * 0.0004;
      let at = v.stroke ? (now + i / Rate - v.start) * v.pitch * Rate : ((now * Rate + i + p.phase * all) % all);
      if (at < 0 || at >= all) continue;
      p.low += k * ((s[Math.floor(first + at)] ?? 0) - p.low);
      left[from + i] += p.low * p.gain * l;
      right[from + i] += p.low * p.gain * r;
    }
  }
  const second = (at) => Math.hypot(rms(left, at, Math.min(n, at + Rate)), rms(right, at, Math.min(n, at + Rate)));
  const each = Array.from({ length: Math.floor(seconds) }, (_, i) => second(i * Rate));
  let peak = 0;
  for (let i = 0; i < n; i++) peak = Math.max(peak, Math.abs(left[i]), Math.abs(right[i]));
  return { left, right, most, used, names: new Map([...all].map(([k, v]) => [k, v.loudest])), whole: db(Math.hypot(rms(left), rms(right))), loudest: db(Math.max(...each)), quietest: db(Math.min(...each)), peak: db(peak), ears: [db(rms(left)), db(rms(right))], held: heldBy(list, used) };
}

export function heldBy(list, names) {
  let bytes = 0;
  for (const name of names) {
    const c = list.clips[name], rate = nativeRate(c.file);
    bytes += (c.takes ? c.takes.reduce((n, t) => n + t[1], 0) : c.loop[1]) * rate * 2;
  }
  return bytes / 1048576;
}

const rates = new Map();
function nativeRate(file) {
  if (!rates.has(file)) rates.set(file, Number(execFileSync('ffprobe', ['-v', 'error', '-show_entries', 'stream=sample_rate', '-of', 'csv=p=0', join(sounds, file)]).toString().trim()));
  return rates.get(file);
}
