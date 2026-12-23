// What a town sounds like to whoever walks in it: which of its sounds can be heard from where the ears are at this moment of the clock, how loud, how dull behind a wall, and which stroke of each (pure sums, the same on every machine; the game's TownHearing.cs is their twin), then played through the browser's own sound. It begins with the click that chooses a place, reads the walk page's own town and hour (window.walk), and lays one small button to be quiet beside the hour's. A town without a sound file is silent.
export const Most = 12, OpenHz = 16000, ShutHz = 450, DownDb = -12, WallDulls = 0.75, DoorDulls = 0.35, Ahead = 0.25, Every = 0.1, Quietest = 0.004;

const clamp = (v, lo = 0, hi = 1) => Math.max(lo, Math.min(hi, v));

export function unit(seed, a, b, salt) {
  let h = Math.imul(seed, 374761393) ^ Math.imul(a, 668265263) ^ Math.imul(b, 1274126177) ^ Math.imul(salt, 1103515245);
  h = Math.imul(h ^ (h >>> 15), 2246822519);
  h = Math.imul(h ^ (h >>> 13), 3266489917);
  return ((h ^ (h >>> 16)) >>> 0) / 4294967296;
}

export function shareAt(hours, hour) {
  if (!hours) return 1;
  const h = ((hour % 24) + 24) % 24, n = hours.length;
  for (let i = 0; i < n; i++) {
    const [a, from] = hours[i], [b, to] = hours[(i + 1) % n], long = (b - a + 24) % 24 || 24, gone = (h - a + 24) % 24;
    if (gone <= long) return from + ((to - from) * gone) / long;
  }
  return 0;
}

export function fall(near, far, d, steep = 1) {
  if (d >= far) return 0;
  const edge = clamp((d - far * 0.6) / (far * 0.4));
  return (d <= near ? 1 : (near / d) ** steep) * (1 - edge * edge * (3 - 2 * edge));
}

export const gainOf = (dull) => 10 ** ((DownDb * dull) / 20);
export const cutoffOf = (dull) => OpenHz * (ShutHz / OpenHz) ** dull;

const inRoom = (r, p) => {
  const x = p[0] - r.at[0], z = p[2] - r.at[2], [s, c] = r.turn;
  return [x * c - z * s, p[1] - r.at[1], x * s + z * c];
};

export const within = (r, p) => {
  const [x, y, z] = inRoom(r, p);
  return Math.abs(x) <= r.size[0] && Math.abs(z) <= r.size[2] && y >= -0.3 && y <= r.size[1];
};

const far = (a, b) => Math.hypot(a[0] - b[0], a[1] - b[1], a[2] - b[2]);

export function crossings(r, a, b) {
  const p = inRoom(r, a), q = inRoom(r, b), lo = [-r.size[0], -0.3, -r.size[2]], hi = r.size;
  let enter = 0, leave = 1;
  for (let i = 0; i < 3; i++) {
    const d = q[i] - p[i];
    if (Math.abs(d) < 1e-6) {
      if (p[i] < lo[i] || p[i] > hi[i]) return [];
      continue;
    }
    const s = (lo[i] - p[i]) / d, t = (hi[i] - p[i]) / d;
    enter = Math.max(enter, Math.min(s, t));
    leave = Math.min(leave, Math.max(s, t));
  }
  if (enter >= leave) return [];
  return [enter, leave].filter((t) => t > 0 && t < 1);
}

export function dulled(rooms, ear, at) {
  let walls = 0;
  for (const r of rooms) {
    for (const t of crossings(r, ear, at)) {
      const p = ear.map((v, i) => v + (at[i] - v) * t);
      let door = Math.min(9, ...r.doors.map((d) => far(d, p)));
      if (within(r, ear)) door = Math.min(door, ...r.doors.map((d) => far(d, ear)));
      walls += DoorDulls + (1 - DoorDulls) * clamp((door - 0.8) / 2.6);
    }
    if (walls * WallDulls >= 1) return 1;
  }
  return walls * WallDulls;
}

export function capOver(canopies, ear) {
  let best = -1, under = 0;
  canopies.forEach(([x, y, z, reach], i) => {
    if (y < ear[1] + 1) return;
    const share = clamp((1.25 - Math.hypot(x - ear[0], z - ear[2]) / reach) / 0.65);
    if (share > under) [best, under] = [i, share];
  });
  return { cap: best, under };
}

function nearestOn(line, p) {
  let best = line[0], least = Infinity;
  for (let i = 1; i < line.length; i++) {
    const a = line[i - 1], d = line[i].map((v, k) => v - a[k]), t = clamp(((p[0] - a[0]) * d[0] + (p[2] - a[2]) * d[2]) / (d[0] * d[0] + d[2] * d[2] || 1)), q = a.map((v, k) => v + d[k] * t), off = far(q, p);
    if (off < least) [best, least] = [q, off];
  }
  return best;
}

const length = (line) => far(line[0], line[1]);
export const spotsOf = (s) => s.at?.length ?? s.paths?.length ?? 1;

export function windAt(clock) {
  return 0.62 + 0.24 * Math.sin(clock * 0.19 + 1.7 * Math.sin(clock * 0.037)) + 0.14 * Math.sin(clock * 0.43 + 2);
}

export function strokesOf(town, i, spot, from, to, now) {
  const s = town.sounds[i], own = i * 97 + spot, clip = town.clips[s.clip], out = [], path = s.paths?.[spot], on = path ? length(path) / s.pace : s.bout?.[0], round = on ? on + (s.rests ?? s.bout?.[1]) : 0;
  for (let k = Math.floor(from / s.every) - 1; k * s.every <= to; k++) {
    const start = (k + (s.loose ?? 0) * unit(town.seed, own, k, 1)) * s.every;
    if (start < from || start > to) continue;
    let along = 0, chance = unit(town.seed, own, k, 2);
    if (round) {
      const run = start + round * unit(town.seed, own, 0, 3), bout = Math.floor(run / round);
      along = (run - bout * round) / on;
      if (along > 1) continue;
      if (unit(town.seed, own, bout, 4) < 0.5) along = 1 - along;
      chance = unit(town.seed, own, bout, 5);
    }
    if (chance >= shareAt(s.hours, now.hour) * (s.wet ? s.wet[0] + (s.wet[1] - s.wet[0]) * now.wet : 1) * (s.stirred ? (now.stirred ?? 0) : 1)) continue;
    const half = clip.takes.length >> 1, take = half ? (k & 1) * half + Math.floor(unit(town.seed, own, k, 6) * half) : 0, [low, high] = s.pitch ?? [0.95, 1.06];
    out.push({ key: `${i} ${spot} ${k}`, k, start, take, along, pitch: low + (high - low) * unit(town.seed, own, k, 7), loud: 0.72 + 0.28 * unit(town.seed, own, k, 8) });
  }
  return out;
}

function placeOf(s, spot, stroke, ear, over, shape, seed) {
  if (s.at) return s.at[spot];
  if (s.line) return nearestOn(s.line, ear);
  if (s.paths) return s.paths[spot][0].map((v, i) => v + (s.paths[spot][1][i] - v) * stroke.along);
  if (over.cap < 0) return null;
  const [x, y, z, reach] = shape.canopies[over.cap];
  if (s.place !== 'rim') return [x + (ear[0] - x) * 0.6, y, z + (ear[2] - z) * 0.6];
  const a = Math.atan2(ear[2] - z, ear[0] - x) + 2.4 * (unit(seed, over.cap, stroke.k, 9) - 0.5);
  return [x + Math.cos(a) * reach, ear[1] - 1.4, z + Math.sin(a) * reach];
}

export function heard(town, shape, ear, now) {
  const over = capOver(shape.canopies, ear), home = shape.rooms.findIndex((r) => within(r, ear)), all = [];
  const add = (s, i, spot, stroke, share) => {
    const at = s.place === 'round' ? ear : placeOf(s, spot, stroke, ear, over, shape, town.seed);
    if (!at) return;
    const open = s.place === 'round' || s.place === 'canopy', d = open ? 0 : far(at, ear);
    let loud = s.level * share * (stroke?.loud ?? 1) * (open ? (s.place === 'canopy' ? over.under : 1) : fall(s.near, s.far, d, s.steep)) * (s.wind ? windAt(now.clock) : 1);
    if (loud < Quietest) return;
    const dull = open ? (home < 0 ? 0 : 0.75) : dulled(shape.rooms, ear, at);
    const together = home < 0 && over.cap >= 0 && !open && Math.hypot(at[0] - shape.canopies[over.cap][0], at[2] - shape.canopies[over.cap][2]) < shape.canopies[over.cap][3];
    loud *= gainOf(dull) * (together ? 1 + 0.25 * over.under : 1);
    if (loud < Quietest) return;
    all.push({ ...stroke, own: i * 97 + spot, key: stroke?.key ?? `${i} ${spot}`, clip: s.clip, at, loud, dull, wet: open ? 0 : home >= 0 ? 0.12 : 0.06 + (together ? 0.3 : 0.1) * over.under, stroke: !!stroke });
  };
  town.sounds.forEach((s, i) => {
    if (s.walks) return;
    if (s.when !== undefined) {
      const into = (now.gone ?? -1e9) - s.when, long = town.clips[s.clip].takes[0][1];
      if (into > -Ahead && into < long) add(s, i, 0, { key: `${i} 0 ${now.jumps ?? 0}`, k: 0, start: now.clock - into, take: 0, along: 0, pitch: 1, loud: 1 }, 1);
      return;
    }
    const clip = town.clips[s.clip], many = spotsOf(s);
    for (let spot = 0; spot < many; spot++) {
      if (clip.loop) add(s, i, spot, null, shareAt(s.hours, now.hour));
      else {
        const long = Math.max(...clip.takes.map((t) => t[1])) * 1.3;
        for (const k of strokesOf(town, i, spot, now.clock - long, now.clock + Ahead, now)) if (k.start + clip.takes[k.take][1] / k.pitch > now.clock) add(s, i, spot, k, 1);
      }
    }
  });
  return all.sort((a, b) => b.loud - a.loud || (a.key < b.key ? -1 : 1)).slice(0, Most);
}

export function underfoot(town, shape, feet, over) {
  const home = shape.rooms.find((r) => within(r, [feet[0], feet[1] + 0.5, feet[2]]));
  if (home) return over > 2.2 ? 'boards' : 'tuff';
  if (over > 0.35) return 'boards';
  if (feet[1] < town.feet.sandUnder) return 'sand';
  return town.feet.paved.some((w) => far(nearestOn(w.line.map(([x, z]) => [x, 0, z]), [feet[0], 0, feet[2]]), [feet[0], 0, feet[2]]) < w.half) ? 'tuff' : 'moss';
}

export const hourOf = (t) => (t < 0.5 ? 11.5 + t * 10 : 16.5 + (t - 0.5) * 4);

export function echo(context) {
  const n = Math.round(context.sampleRate * 1.1), b = context.createBuffer(2, n, context.sampleRate);
  for (let c = 0; c < 2; c++) {
    const d = b.getChannelData(c);
    let low = 0;
    for (let i = 0; i < n; i++) {
      low += (unit(c + 5, i, 0, 11) * 2 - 1 - low) * (0.5 * Math.exp((-2.5 * i) / n) + 0.04);
      d[i] = i < 500 ? 0 : low * Math.exp((-6.2 * i) / n) * 0.09;
    }
  }
  return b;
}

export class Ears {
  constructor(context, town, buffers, shape) {
    Object.assign(this, { context, town, buffers, shape, playing: new Map(), done: new Map(), from: context.currentTime, walked: 0, steps: 0 });
    this.all = context.createGain();
    this.all.connect(context.destination);
    this.round = context.createConvolver();
    this.round.normalize = false;
    this.round.buffer = echo(context);
    this.round.connect(this.all);
  }

  voice(h, now, at) {
    const c = this.context, clip = this.town.clips[h.clip], source = c.createBufferSource(), dulls = c.createBiquadFilter(), gain = c.createGain(), turns = c.createPanner(), send = c.createGain();
    source.buffer = this.buffers[h.clip];
    dulls.type = 'lowpass';
    dulls.Q.value = 0.5;
    dulls.frequency.value = cutoffOf(h.dull);
    turns.panningModel = 'HRTF';
    turns.rolloffFactor = 0;
    send.gain.value = h.wet;
    source.connect(dulls).connect(gain).connect(turns).connect(this.all);
    gain.connect(send).connect(this.round);
    const v = { source, dulls, gain, turns, send, stroke: h.stroke };
    this.aim(v, h, at, true);
    if (clip.loop) {
      const [from, long] = clip.loop;
      source.loop = true;
      source.loopStart = from;
      source.loopEnd = from + long;
      gain.gain.value = 0;
      source.start(at, from + ((now.clock + long * unit(this.town.seed, h.own, 0, 10)) % long));
      gain.gain.setTargetAtTime(h.loud, at, 0.25);
    } else {
      const [from, long] = clip.takes[h.take], late = Math.max(0, now.clock - h.start), begin = at + Math.max(0, h.start - now.clock);
      source.playbackRate.value = h.pitch;
      gain.gain.value = late > 0.05 ? 0 : h.loud;
      if (late > 0.05) gain.gain.setTargetAtTime(h.loud, at, 0.2);
      source.start(begin, from + late * h.pitch, long - late * h.pitch);
      source.onended = () => this.dropped(h.key, v);
    }
    return v;
  }

  dropped(key, v) {
    if (this.playing.get(key) === v) this.playing.delete(key);
    for (const n of [v.source, v.dulls, v.gain, v.turns, v.send]) n.disconnect();
  }

  aim(v, h, at, first) {
    const ease = (p, to, by) => (first ? (p.value = to) : p.setTargetAtTime(to, at, by));
    ease(v.turns.positionX, h.at[0], 0.06);
    ease(v.turns.positionY, h.at[1], 0.06);
    ease(v.turns.positionZ, -h.at[2], 0.06);
    ease(v.dulls.frequency, cutoffOf(h.dull), 0.12);
    ease(v.send.gain, h.wet, 0.2);
    if (!first) v.gain.gain.setTargetAtTime(h.loud, at, 0.12);
  }

  hear(ear, way, now, at = this.context.currentTime) {
    const l = this.context.listener, put = (p, v) => p.setTargetAtTime(v, at, 0.04);
    if (l.positionX) {
      put(l.positionX, ear[0]), put(l.positionY, ear[1]), put(l.positionZ, -ear[2]);
      put(l.forwardX, way[0]), put(l.forwardY, 0), put(l.forwardZ, -way[2]);
    } else {
      l.setPosition(ear[0], ear[1], -ear[2]);
      l.setOrientation(way[0], 0, -way[2], 0, 1, 0);
    }
    this.now = heard(this.town, this.shape, ear, now);
    const kept = new Set();
    for (const h of this.now) {
      kept.add(h.key);
      const v = this.playing.get(h.key);
      if (v) this.aim(v, h, at, false);
      else if (!this.done.has(h.key)) {
        const long = h.stroke ? this.town.clips[h.clip].takes[h.take][1] : 0;
        if (h.stroke) this.done.set(h.key, now.clock + long * 1.4);
        if (!h.stroke || long > 2 || h.start > now.clock - 0.05) this.playing.set(h.key, this.voice(h, now, at));
      }
    }
    for (const [key, until] of this.done) if (until < now.clock) this.done.delete(key);
    for (const [key, v] of this.playing) {
      if (kept.has(key) || key.startsWith('step')) continue;
      if (v.source.buffer.duration > 20) this.done.delete(key);
      v.gain.gain.setTargetAtTime(0, at, 0.15);
      v.source.stop(at + 1);
      this.playing.delete(key);
      v.source.onended = () => this.dropped(key, v);
    }
  }

  walk(feet, over, moved, runs, at = this.context.currentTime) {
    this.walked += moved;
    if (this.walked < (runs ? 1.05 : 0.75)) return null;
    this.walked = 0;
    const under = underfoot(this.town, this.shape, feet, over), s = this.town.sounds.find((f) => f.walks === under), clip = this.town.clips[s.clip], k = ++this.steps, half = clip.takes.length >> 1;
    const h = { key: `step ${k}`, clip: s.clip, at: [feet[0], feet[1], feet[2]], dull: 0, wet: 0.08 + 0.12 * capOver(this.shape.canopies, feet).under, stroke: true, take: (k & 1) * half + Math.floor(unit(this.town.seed, 7, k, 6) * half), start: 0, pitch: 0.94 + 0.12 * unit(this.town.seed, 7, k, 7), loud: s.level * (runs ? 1.2 : 1) * (0.75 + 0.25 * unit(this.town.seed, 7, k, 8)) };
    this.playing.set(h.key, this.voice(h, { clock: 0 }, at));
    return under;
  }

  quiet(on) {
    this.all.gain.setTargetAtTime(on ? 0 : 1, this.context.currentTime, 0.1);
  }

  end() {
    for (const [, v] of this.playing) v.source.stop();
    this.all.disconnect();
  }
}

export async function brought(context, key, from = '') {
  if (typeof window !== 'undefined' && window.walk?.sounds && !window.walk.sounds.has(key)) return null;
  const first = await fetch(`${from}sound-${key}.json`);
  if (!first.ok) return null;
  const town = await first.json(), buffers = {};
  const parts = await Promise.all(Array.from({ length: town.parts }, (_, i) => fetch(`${from}sound-${key}-${i}.json`).then((r) => r.json())));
  const whole = {};
  for (const p of parts) for (const [name, text] of Object.entries(p)) whole[name.split('+')[0]] = (whole[name.split('+')[0]] ?? '') + text;
  await Promise.all(Object.entries(whole).map(async ([name, text]) => {
    buffers[name] = await context.decodeAudioData(Uint8Array.from(atob(text), (c) => c.charCodeAt(0)).buffer);
  }));
  return { town, buffers };
}

export const shapeOf = (facts) => ({ rooms: facts.rooms, canopies: facts.canopies });

function listens() {
  let context = null, ears = null, of = null, quiet = false, last = null, next = 0;
  const button = document.createElement('button'), said = () => {
    button.textContent = quiet ? '\u{1F507}' : '\u{1F50A}';
    button.setAttribute('aria-label', quiet ? 'Hear the town' : 'Be quiet');
    button.setAttribute('aria-pressed', String(quiet));
  };
  button.style.cssText = 'width:42px;height:42px;border-radius:50%;background:#1c1a2699;font-size:17px;line-height:42px;padding:0;margin-right:8px;display:none';
  said();
  document.getElementById('bar').prepend(button);
  button.addEventListener('click', () => {
    quiet = !quiet;
    ears?.quiet(quiet);
    said();
  });
  const wakes = () => {
    context ??= new (window.AudioContext ?? window.webkitAudioContext)();
    if (context.state === 'suspended' && !document.hidden) context.resume();
  };
  for (const e of ['click', 'keydown', 'pointerup']) addEventListener(e, wakes, true);
  document.addEventListener('visibilitychange', () => context && (document.hidden ? context.suspend() : context.resume()));
  const leaves = () => {
    ears?.end();
    ears = null;
    of = null;
    button.style.display = 'none';
  };
  const round = () => {
    requestAnimationFrame(round);
    const w = window.walk;
    if (!context || !w) return;
    if (!w.state.walking) return void (ears && leaves());
    const town = w.solid.town, key = town.facts.key;
    if (of !== town) {
      if (ears) leaves();
      of = town;
      brought(context, key).then((b) => {
        if (!b || of !== town) return;
        ears = new Ears(context, b.town, b.buffers, shapeOf(town.facts));
        ears.quiet(quiet);
        button.style.display = 'inline-block';
        last = null;
      }).catch((e) => console.error(e));
    }
    if (!ears || context.state !== 'running') return;
    const at = [...w.body.at], { yaw, t } = w.state;
    if (last && w.body.stands) {
      const moved = Math.hypot(at[0] - last.at[0], at[2] - last.at[2]), took = (performance.now() - last.when) / 1000;
      if (moved < 1) ears.walk(at, at[1] - town.heightAt(at[0], at[2]), moved, moved / Math.max(took, 0.001) > 2.4);
    }
    last = { at, when: performance.now() };
    if (context.currentTime < next && next - context.currentTime < 1) return;
    next = context.currentTime + Every;
    ears.hear([at[0], at[1] + 1.6, at[2]], [Math.sin(yaw), 0, Math.cos(yaw)], { clock: Date.now() / 1000 % 86400, hour: hourOf(t), wet: 0, gone: w.state.gone ?? null, jumps: w.state.evening?.jumps ?? 0, stirred: w.drawn?.terns?.stirred ?? 0 });
  };
  round();
  window.townSound = { get ears() { return ears; }, get context() { return context; } };
}

if (typeof document !== 'undefined' && document.getElementById('bar')) listens();
