// What a town sounds like to whoever walks in it: which of its sounds can be heard from where the ears are at this moment of the clock, how loud, how dull behind a wall, and which stroke of each (the game's own TownHearing.cs, out of rules.js), then played through the browser's own sound. It begins with the click that chooses a place, reads the walk page's own town and hour (window.walk), and lays one small button to be quiet beside the hour's. A town without a sound file is silent.
import { airAt, boardsUnder, learns, reachOf } from './wind.js';
import { TownHearing$, TownNow$, TownShape$, TownShape_Room$, TownSounds$, TownSounds_Clip$, TownSounds_Sound$ } from './rules.js';

export const Every = 0.1, { Luck: unit, ShareAt: shareAt, Cutoff: cutoffOf } = TownHearing$;
export const fall = (near, far, d, steep = 1) => TownHearing$.Fall(near, far, d, steep);

const asked = new WeakMap(), once = (of, made) => asked.get(of) ?? (asked.set(of, made(of)), asked.get(of));

const townOf = (town) => once(town, () => {
  const t = Object.assign(TownSounds$.fresh(), { seed: town.seed });
  for (const [name, { takes = null, loop }] of Object.entries(town.clips)) t.clips.set(name, Object.assign(TownSounds_Clip$.fresh(), takes ? { takes } : { loopFrom: loop[0], loopLong: loop[1] }));
  for (const s of town.sounds) t.sounds.push(Object.assign(TownSounds_Sound$.fresh(), s, { wind: !!s.wind, stirred: !!s.stirred, over: !!s.over }));
  return t;
});

const shapeIn = (shape) => once(shape, () => {
  const s = TownShape$.fresh();
  for (const r of shape.rooms) s.rooms.push(TownShape_Room$.make(r.at, r.size, ...r.turn, r.doors));
  s.canopies.push(...shape.canopies);
  return s;
});

const nowIs = ({ clock = 0, hour, wet = 0, stirred = 0, gone = null, jumps = 0, air = null, over = 0, from = null }) => Object.assign(TownNow$.fresh(), { clock, hour, wet, stirred, evening: gone, jumps, air, over, from });

export const within = (r, p) => TownShape_Room$.make(r.at, r.size, ...r.turn, r.doors).Holds(p);
export const strokesOf = (town, i, spot, from, to, now) => TownHearing$.Strokes(townOf(town), i, spot, from, to, nowIs(now));
export const capOver = (shape, ear) => TownHearing$.CapOver(shapeIn(shape), ear)[1];

export function heard(town, shape, ear, now) {
  return TownHearing$.Heard(townOf(town), shapeIn(shape), ear, nowIs(now)).map((h) => ({ key: h.Key, own: h.sound * TownHearing$.Salted + h.spot, clip: h.clip, at: h.at, loud: h.loud, dull: h.dull, wet: h.wet, stroke: h.stroke, start: h.start, take: h.take, pitch: h.pitch }));
}

export function underfoot(town, shape, feet, over) {
  const home = shape.rooms.find((r) => within(r, [feet[0], feet[1] + 0.5, feet[2]]));
  if (home) return over > 2.2 ? 'boards' : 'tuff';
  if (over > 0.35) return 'boards';
  if (feet[1] < town.feet.sandUnder) return 'sand';
  return town.feet.paved.some((w) => TownHearing$.OffLine(w.line.map(([x, z]) => [x, 0, z]), [feet[0], 0, feet[2]]) < w.half) ? 'tuff' : 'moss';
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

  walk(feet, over, moved, runs, on = null, at = this.context.currentTime) {
    this.walked += moved;
    if (this.walked < (runs ? 1.05 : 0.75)) return null;
    this.walked = 0;
    const under = on ?? underfoot(this.town, this.shape, feet, over), s = this.town.sounds.find((f) => f.walks === under), clip = this.town.clips[s.clip], k = ++this.steps, half = clip.takes.length >> 1;
    const h = { key: `step ${k}`, clip: s.clip, at: [feet[0], feet[1], feet[2]], dull: 0, wet: 0.08 + 0.12 * capOver(this.shape, feet), stroke: true, take: (k & 1) * half + Math.floor(unit(this.town.seed, 7, k, 6) * half), start: 0, pitch: 0.94 + 0.12 * unit(this.town.seed, 7, k, 7), loud: s.level * (runs ? 1.2 : 1) * (0.75 + 0.25 * unit(this.town.seed, 7, k, 8)) };
    this.playing.set(h.key, this.voice(h, { clock: 0 }, at));
    return under;
  }

  rings(clip, at, loud = 0.6, k = ++this.steps) {
    const takes = this.town.clips[clip]?.takes;
    if (!takes) return false;
    const h = { key: `step ring ${k}`, clip, at, dull: 0, wet: 0.12, stroke: true, take: Math.floor(unit(this.town.seed, 11, k, 6) * takes.length), start: 0, pitch: 0.94 + 0.12 * unit(this.town.seed, 11, k, 7), loud };
    this.playing.set(h.key, this.voice(h, { clock: 0 }, this.context.currentTime));
    return true;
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
  const parts = await Promise.all(Array.from({ length: town.parts }, (_, i) => fetch(`${from}sound-${town.clipsOf ?? key}-${i}.json`).then((r) => r.json())));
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
  const host = document.getElementById('sound-here'), button = document.createElement('button'), said = () => {
    button.textContent = `${quiet ? '\u{1F507}' : '\u{1F50A}'}${host ? (quiet ? ' Hear the place' : ' Silence the place') : ''}`;
    button.setAttribute('aria-label', quiet ? 'Hear the town' : 'Be quiet');
    button.setAttribute('aria-pressed', String(quiet));
  };
  button.style.cssText = 'width:42px;height:42px;border-radius:50%;background:#1c1a2699;font-size:17px;line-height:42px;padding:0;margin-right:8px;display:none';
  said();
  (host ?? document.getElementById('bar')).prepend(button);
  button.addEventListener('click', () => {
    quiet = !quiet;
    ears?.quiet(quiet);
    said();
  });
  const wakes = () => {
    context ??= new (window.AudioContext ?? window.webkitAudioContext)();
    if (context.state !== 'running' && !document.hidden) context.resume().catch(() => {});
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
    const sails = w.voyage?.on && w.voyage.pose, at = sails ? [...w.voyage.feet()] : [...w.body.at], { yaw, t } = w.state;
    if (last && !sails && w.body.stands) {
      const moved = Math.hypot(at[0] - last.at[0], at[2] - last.at[2]), took = (performance.now() - last.when) / 1000;
      if (moved < 1) ears.walk(at, at[1] - town.heightAt(at[0], at[2]), moved, moved / Math.max(took, 0.001) > 2.4, town.gorge?.underfoot(at) ?? (ears.town.wind ? boardsUnder(w.solid, at) : null));
    }
    last = { at, when: performance.now() };
    if (context.currentTime < next && next - context.currentTime < 1) return;
    next = context.currentTime + Every;
    const ear = [at[0], at[1] + 1.6, at[2]], clock = Date.now() / 1000 % 86400, hour = hourOf(t);
    if (ears.town.wind) learns((town.reach ??= reachOf(w.solid)), w.solid, w.drawn, at);
    ears.hear(ear, [Math.sin(yaw), 0, Math.cos(yaw)], { ...(ears.town.wind ? airAt(ears.town.wind, ear, town.reach, hour, clock) : {}), clock, hour, wet: 0, gone: w.state.gone ?? null, jumps: w.state.evening?.jumps ?? 0, stirred: w.drawn?.terns?.stirred ?? 0 });
  };
  round();
  window.townSound = { get ears() { return ears; }, get context() { return context; }, rings: (clip, at, loud) => !!ears && context.state === 'running' && ears.rings(clip, at, loud) };
}

if (typeof document !== 'undefined' && document.getElementById('bar')) listens();
