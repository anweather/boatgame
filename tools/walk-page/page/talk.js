// Wave at somebody and they answer: who is meant by a wave (within five metres, in front), how they stop, turn and get on again, what they say (talk-<town>.json, made by the game's own rules of talk: tools/walk-page/talk.mjs), the words as lettering in the air by their head, read only by whoever waved, and the wordless murmur everybody near them hears: the game's own beats (Murmur) as a voice hummed here, a throat and a mouth worked out in numbers. Friends say to whom they talk, so that nobody answers two at once. It hangs on the page's own life and drawing from outside (window.walk) and changes nothing of them but the person spoken to. The beats, the voice and the choosing need no browser.
import { Lettering } from './letters.js';
import { Cloth } from './cloth.js';
import { Moments, Rare, Song, sungWords, wordsAt } from './moments.js';
import { lastsFor, nameOf } from './words.js';
import { turnTo } from './friends.js';
import { CityMurmur$, Murmur$, WordsLaid$ } from './rules.js';

const Dozing = { name: 'chin in hand, on a seat', speaks: false };
const Each = 0.125, Quick = 0.6, Words = 10, Reach = 5, Leaves = 7, Hears = 14, Answers = 3, Rests = 40, Waits = 10, Every = Math.PI * 2;
const clamp = (v, lo = 0, hi = 1) => Math.max(lo, Math.min(hi, v)), soft = (u) => ((u = clamp(u)), u * u * (3 - 2 * u));

export function unit(a, b = 0, c = 0) {
  let h = Math.imul(a + 1, 374761393) ^ Math.imul(b + 7, 668265263) ^ Math.imul(c + 13, 1442695041);
  h = Math.imul(h ^ (h >>> 13), 1274126177);
  return ((h ^ (h >>> 16)) >>> 0) / 4294967296;
}

export function syllables(word) {
  return word.toLowerCase().split('-').flatMap((part) => {
    const many = Murmur$.Syllables(part), runs = part.replace(/[^a-z]/g, '|').match(/[aeiouy]+/g) ?? [], heads = part.replace(/[^a-z]/g, '').split(/[aeiouy]+/);
    return Array.from({ length: many }, (_, k) => ({ vowel: runs[k] ?? 'm', head: heads[k] ?? '', tail: k === many - 1 ? heads.slice(k + 1).join('') : '' }));
  });
}

export function beatsOf(text, m, own, seed = 0) {
  const made = Murmur$.Beats(text, Object.assign(CityMurmur$.fresh(), m), m.pitch + own, (n) => unit(seed, n, Murmur$.Salt)), all = text.split(' ').filter(Boolean).map((raw) => ({ raw, s: syllables(raw) })), said = all.filter((w) => w.s.length), seconds = Murmur$.Seconds(made) || m.before;
  const beats = made.map((b, i) => {
    const { at, seconds, pitch, loud } = b;
    if (b.word < 0) return { at, seconds, pitch, loud, vowel: 'm', head: '', tail: '', through: 0, last: made[i + 1]?.word !== -1 };
    const from = made.findIndex((o) => o.sentence === b.sentence), many = made.findLastIndex((o) => o.sentence === b.sentence) - from, { raw, s } = said[b.word], k = i - made.findIndex((o) => o.word === b.word);
    return { at, seconds, pitch, loud, stressed: b.stressed, ...s[k], through: (i - from) / Math.max(1, many), first: i === from, last: b.ends, short: s.length === 1 && raw.length < 4 };
  });
  const begins = said.map((_, k) => made.find((b) => b.word === k).at);
  let k = 0;
  return { beats, words: all.map(({ raw, s }) => ({ text: raw, at: begins[s.length ? k++ : k] ?? seconds })), seconds };
}

export function spoken(beats, seed = 0) {
  const out = beats.map((b) => ({ ...b }));
  for (let i = 0; i < out.length; ) {
    let j = i;
    while (j < out.length - 1 && !out[j].last) j++;
    const run = out.slice(i, j + 1), much = run.map((b, k) => {
      const heavy = b.stressed === true || (!run.some((o) => o.stressed) && !b.short && (b.vowel.length > 1 || b.tail.length > 1));
      b.heavy = heavy && !b.short;
      return (b.heavy ? 1.24 : b.short ? 0.7 : 0.88) * (b.last ? 1.45 : 1) * (0.86 + 0.28 * unit(seed, i + k, 31));
    }), ratio = run.reduce((s, b) => s + b.seconds, 0) / run.reduce((s, b, k) => s + b.seconds * much[k], 0);
    let t = run[0].at;
    run.forEach((b, k) => {
      const next = beats[i + k + 1], gap = next && k < run.length - 1 ? next.at - beats[i + k].at - beats[i + k].seconds : 0;
      b.at = t;
      b.seconds *= much[k] * ratio;
      t += b.seconds + gap;
    });
    i = j + 1;
  }
  return out;
}

const Vowels = { a: [760, 1350, 2550], e: [520, 1840, 2550], i: [370, 2080, 2700], o: [510, 930, 2480], u: [380, 960, 2350], y: [330, 2150, 2800], m: [280, 1050, 2250], ee: [310, 2250, 2900], ea: [420, 2050, 2700], oo: [340, 880, 2300], ou: [600, 1050, 2450], ai: [620, 1750, 2600], ay: [560, 1900, 2650], oa: [500, 900, 2450], ow: [560, 950, 2450] };
const Hum = [265, 1020, 2200], Rate = 24000, Block = 96;
const Middles = [116, 198, 110, 190, 204, 124, 112, 186, 208, 216], Mouths = [1, 1.16, 0.98, 1.14, 1.17, 1.01, 0.99, 1.13, 1.3, 1.33];

export class Hummed {
  constructor(beats, { build = 0, seed = 1, sleepy = false } = {}, rate = Rate) {
    const end = beats.at(-1);
    Object.assign(this, { beats, rate, seed, sleepy, middle: Middles[build] ?? 150, mouth: (Mouths[build] ?? 1.1) * (0.97 + 0.06 * unit(seed, 3)), breathy: 0.5 + unit(seed, 4), at: 0, k: 0, phase: 0, turn: 1, wander: 0, drift: 0, low: 0, tilt: 0, last: 0, gain: 0, open: 0, high: null, shape: [...Hum], old: new Float64Array(8), noise: seed * 7919 + 1 });
    this.data = new Float32Array(end ? Math.ceil((end.at + end.seconds + 0.45) * rate) : 1);
    this.plan();
  }

  plan() {
    const b = spoken(this.beats, this.seed);
    this.spans = b.map((s, i) => {
      const next = b[i + 1], room = next ? next.at - s.at - s.seconds : 0.4, close = room < 0.25, from = Math.max(0, s.at - 0.025), to = s.at + s.seconds + (s.last ? Math.min(0.16, s.seconds * 0.5 + 0.02) : close ? room * 0.75 : 0.06), nasal = /^[mn]/.test(s.head), stop = /^(p|t|k|c|b|d|g|q|x|j)/.test(s.head), breath = /^(s|f|h|sh|th|ch|v|z)/.test(s.head);
      const v = Vowels[s.vowel] ?? Vowels[s.vowel.slice(0, 2)] ?? Vowels[s.vowel[0]], much = s.vowel === 'm' ? 0 : (s.heavy ? 0.98 : 0.74) * (this.sleepy ? 0.4 : 1) * (s.short ? 0.8 : 1);
      return { from, to, long: to - from, nasal, stop, breath, much, shape: v.map((f, c) => Hum[c] + (f - Hum[c]) * (0.3 + 0.7 * much)), s, joins: i > 0 && !b[i - 1].last && s.at - b[i - 1].at - b[i - 1].seconds < 0.25, ends: s.last || !next || !close, up: (unit(this.seed, i, 21) - 0.5) * 2.3, slope: (unit(this.seed, i, 24) - 0.35) * 1.8, peak: 0.26 + 0.2 * unit(this.seed, i, 22), firm: 0.9 + 0.2 * unit(this.seed, i, 23) };
    });
  }

  rand() {
    this.noise = (Math.imul(this.noise, 1664525) + 1013904223) | 0;
    return this.noise / 2147483648;
  }

  target(t) {
    const all = this.spans;
    while (this.k < all.length - 1 && t >= all[this.k + 1].from) this.k++;
    const s = all[this.k], u = (t - s.from) / s.long;
    if (t < s.from || u >= 1) return { loud: 0, open: 0, shape: Hum, pitch: s.s.pitch + (s.s.last ? -1 : 0), breath: 0 };
    const b = s.s, dip = s.stop ? 0.03 : s.breath ? 0.07 : s.nasal ? 0.4 : 0.3, rise = s.joins ? dip + (1 - dip) * soft((t - s.from) / (s.stop ? 0.055 : 0.075)) : soft((t - s.from) / 0.09), fades = s.ends ? 1 - soft((u - 0.45) / 0.55) : 1 - 0.55 * soft((u - 0.55) / 0.45);
    const arch = Math.sin(Math.PI * clamp(u / (s.ends ? 1 : 0.94)) ** 0.75), accent = (b.heavy ? 5.2 : 0.2) * (1 - 0.45 * b.through) * (this.sleepy ? 0.35 : 1), bump = Math.exp(-(((u - s.peak) / 0.34) ** 2));
    return { loud: b.loud * s.firm * rise * fades * (b.heavy ? 1 : 0.78) * (0.72 + 0.28 * bump), open: s.much * clamp(arch * 1.25), shape: s.shape, pitch: b.pitch + 1.3 - 4 * b.through + accent * bump + s.up - s.slope * u - (b.last ? 1.2 * u : 0), breath: s.breath ? 1 - soft((t - s.from) / 0.09) : 0 };
  }

  run(until = Infinity) {
    const { data, rate, old, shape } = this, dt = 1 / rate, a = [0, 0, 0, 0], c = [0, 0, 0, 0], g = [0, 0, 0, 0], twoPi = Every;
    const slow = 1 - Math.exp(-Block / rate / 0.032), quick = 1 - Math.exp(-Block / rate / 0.014), bends = 1 - Math.exp(-Block / rate / 0.045);
    let { phase, turn, low, tilt, last, gain, open, high, wander, drift } = this;
    while (this.at < data.length) {
      const t = this.at * dt, w = this.target(t), n = Math.min(Block, data.length - this.at);
      open += (w.open - open) * slow;
      high = high === null ? w.pitch : high + (w.pitch - high) * bends;
      for (let k = 0; k < 3; k++) shape[k] += ((Hum[k] + (w.shape[k] - Hum[k]) * clamp(open * 1.35)) * (k ? 1 : 1) - shape[k]) * slow;
      wander += (this.rand() - wander) * 0.06;
      drift += (this.rand() - drift) * 0.012;
      const hz = this.middle * 2 ** ((high + wander * 0.55 + drift * 1.6 + 0.07 * Math.sin(twoPi * 4.7 * t)) / 12), step = hz * dt, next = gain + (w.loud - gain) * quick, by = (next - gain) / n;
      const wide = [70 + 90 * (1 - open), 90 + 190 * (1 - open), 130 + 260 * (1 - open), 260 + 240 * (1 - open)], at = [shape[0], shape[1], shape[2], 3450];
      for (let k = 0; k < 4; k++) {
        const r = Math.exp(-Math.PI * wide[k] * dt), f = Math.max(at[k] * this.mouth, k ? 0 : hz * 0.94);
        c[k] = -r * r;
        a[k] = 2 * r * Math.cos(twoPi * Math.min(f, rate * 0.46) * dt);
        g[k] = 1 - a[k] - c[k];
      }
      const part = 0.56 + 0.1 * (1 - open), dull = Math.exp(-twoPi * (700 + 3600 * open * (0.55 + 0.9 * w.loud)) * dt), air = 0.03 * this.breathy + 0.16 * w.breath + (this.sleepy ? 0.03 : 0);
      for (let i = 0; i < n; i++) {
        phase += step * turn;
        if (phase >= 1) {
          phase -= 1;
          turn = 1 + 0.011 * this.rand();
          this.press = 1 + 0.055 * this.rand();
        }
        const u = phase / part, flow = u < 1 ? u * u * (1 - u) * 6.75 : 0, pushed = flow * (this.press ?? 1);
        tilt = pushed + (tilt - pushed) * dull;
        const edge = (tilt - low) * (rate / 5200);
        low = tilt;
        gain += by;
        let x = (edge + this.rand() * air * (0.25 + flow)) * gain;
        for (let k = 0; k < 4; k++) {
          const y = g[k] * x + a[k] * old[k * 2] + c[k] * old[k * 2 + 1];
          old[k * 2 + 1] = old[k * 2];
          old[k * 2] = y;
          x = y;
        }
        data[this.at + i] = x;
      }
      this.at += n;
      if (performance.now() > until) break;
    }
    Object.assign(this, { phase, turn, low, tilt, last, gain, open, high, wander, drift });
    if (this.at < data.length) return false;
    this.evened();
    return true;
  }

  evened() {
    if (this.done) return;
    this.done = true;
    const d = this.data;
    let sum = 0, many = 0, top = 0;
    for (let i = 0; i < d.length; i++) {
      const v = Math.abs(d[i]);
      top = Math.max(top, v);
      if (v > 1e-4) (sum += v * v), many++;
    }
    const k = Math.min(0.1 / Math.sqrt(sum / Math.max(1, many) || 1), 0.8 / (top || 1));
    for (let i = 0; i < d.length; i++) d[i] *= k;
  }
}

export function meant(people, { eye, yaw, pitch, blocked = () => false, talking = null }) {
  const found = [];
  const way = [Math.sin(yaw) * Math.cos(pitch), Math.sin(pitch), Math.cos(yaw) * Math.cos(pitch)];
  for (const v of people) {
    const at = v.figure.head ?? (v.last && [v.last[0], v.last[1] + 1.5, v.last[2]]);
    if (!at) continue;
    const d = at.map((x, i) => x - eye[i]), flat = Math.hypot(d[0], d[2]), far = Math.hypot(...d);
    if (flat > Reach || Math.abs(d[1]) > 3) continue;
    const aside = Math.abs(turnTo(yaw, Math.atan2(d[0], d[2]))), off = Math.acos(clamp((d[0] * way[0] + d[1] * way[1] + d[2] * way[2]) / Math.max(far, 1e-6), -1, 1));
    if (aside > (flat < 1.8 ? 0.75 : 0.5)) continue;
    const score = Math.min(off, aside + 0.15) * 2 + flat * 0.16 - (v === talking ? 0.6 : 0);
    found.push([score, v, at]);
  }
  return found.sort((a, b) => a[0] - b[0]).slice(0, 4).find(([, , at]) => !blocked(eye, at))?.[1] ?? null;
}

export function believed(said, size) {
  if (!Array.isArray(said) || said.length !== 4) return null;
  const [hour, i, line, at] = said;
  if (!['noon', 'dusk'].includes(hour) || !Number.isInteger(i) || !Number.isInteger(line) || typeof at !== 'number' || !Number.isFinite(at)) return null;
  return i >= 0 && i < size[hour] && line >= -1 && line < size.lines ? { hour, i, line, at } : null;
}

export function loudAt(far) {
  return far >= Hears ? 0 : Math.min(1, 1.7 / Math.max(far, 0.1)) * (1 - soft((far - 7) / (Hears - 7)));
}

export const dozes = (v) => !v.mind && v.kind === 'sit' && !v.child && unit(v.n, 77) < (v.old ? 0.45 : 0.2);

class Voices {
  constructor() {
    this.all = new Set();
  }

  get context() {
    return window.townSound?.context ?? null;
  }

  hums(v, data, late = 0) {
    const c = this.context;
    if (!c || c.state !== 'running') return;
    const b = c.createBuffer(1, data.length, Rate), source = c.createBufferSource(), gain = c.createGain(), dulls = c.createBiquadFilter(), turns = c.createPanner();
    b.copyToChannel(data, 0);
    source.buffer = b;
    dulls.type = 'lowpass';
    dulls.frequency.value = 9000;
    turns.panningModel = 'HRTF';
    turns.rolloffFactor = 0;
    gain.gain.value = 0;
    source.connect(dulls).connect(gain).connect(turns).connect(window.townSound.ears?.all ?? c.destination);
    const one = { v, source, gain, dulls, turns, fresh: true, asked: 0 };
    this.all.add(one);
    source.onended = () => {
      this.all.delete(one);
      for (const n of [source, gain, dulls, turns]) n.disconnect();
    };
    source.start(0, Math.min(late, data.length / Rate - 0.01));
    return one;
  }

  hush(v) {
    const c = this.context;
    for (const o of this.all) if (o.v === v && !o.hushed) {
      o.hushed = true;
      o.gain.gain.cancelScheduledValues(c.currentTime);
      o.gain.gain.setTargetAtTime(0, c.currentTime, 0.035);
      o.source.stop(c.currentTime + 0.25);
    }
  }

  step(ear, yaw, solid, now) {
    const c = this.context;
    if (!c || !this.all.size) return;
    const at = c.currentTime, l = c.listener;
    if (!window.townSound.ears) {
      if (l.positionX) {
        const put = (p, v) => p.setTargetAtTime(v, at, 0.04);
        put(l.positionX, ear[0]), put(l.positionY, ear[1]), put(l.positionZ, -ear[2]);
        put(l.forwardX, Math.sin(yaw)), put(l.forwardY, 0), put(l.forwardZ, -Math.cos(yaw));
      } else {
        l.setPosition(ear[0], ear[1], -ear[2]);
        l.setOrientation(Math.sin(yaw), 0, -Math.cos(yaw), 0, 1, 0);
      }
    }
    for (const o of this.all) {
      const head = o.v.figure.head;
      if (!head || o.hushed) continue;
      if (now - o.asked > 250) {
        o.asked = now;
        o.walled = !!solid.between(ear, head);
      }
      const loud = loudAt(Math.hypot(...head.map((x, i) => x - ear[i]))) * (o.walled ? 0.45 : 1) * 1.5, ease = (p, to, by) => (o.fresh ? p.setValueAtTime(to, at) : p.setTargetAtTime(to, at, by));
      ease(o.gain.gain, loud, 0.08);
      ease(o.dulls.frequency, o.walled ? 750 : 9000, 0.1);
      ease(o.turns.positionX, head[0], 0.05), ease(o.turns.positionY, head[1], 0.05), ease(o.turns.positionZ, -head[2], 0.05);
      o.fresh = false;
    }
  }
}

const JustCome = 240e3;

class Talking {
  constructor(life, town, drawn, data) {
    Object.assign(this, { life, town, drawn, data, mine: null, theirs: new Map(), waves: null, words: new Lettering(drawn, data.voice), voices: new Voices(), making: [], real: 0, met: false, began: performance.now() });
    this.size = { noon: data.noon.length, dusk: data.dusk.length, lines: data.lines.length };
    this.hangs();
    this.warms();
  }

  warms() {
    for (const v of [...this.life.by.noon, ...this.life.by.dusk]) v.old = /^old/.test(v.figure.frame.name);
    const made = beatsOf(this.data.lines[0], this.data.murmur, 0, 1), pen = this.words.written(made.words);
    new Hummed(made.beats).run(performance.now() + 4);
    pen.next();
    pen.next();
  }

  hangs() {
    const { life, drawn } = this, does = life.does, makesWay = life.makesWay, laid = life.laid, step = life.step, frame = drawn.frame;
    life.does = (v, beat) => (v.talk && this.act(v)) || (dozes(v) && !v.talk && Dozing) || does.call(life, v, beat);
    life.makesWay = (v, base, dt, clock, comers) => {
      if (!v.talk) return makesWay.call(life, v, base, dt, clock, comers);
      if (v.way && v.talk.stops) v.behind += dt;
      if (!v.talk.stops) makesWay.call(life, v, base, dt, clock, comers);
    };
    life.laid = (v, dt, clock, eye, comers) => {
      const f = v.figure, was = [f.headYaw, f.headPitch], turn = v.turn;
      if (v.talk?.turns) v.turn = v.talk.way ?? this.toward(v);
      laid.call(life, v, dt, clock, eye, comers);
      v.turn = turn;
      if (v.talk) this.looks(v, was, dt);
      else if (dozes(v)) this.drowses(f, was, dt);
    };
    life.step = (dt, clock, eye, comers, reach) => {
      this.step(dt, clock);
      return step.call(life, dt, clock, eye, comers, reach);
    };
    drawn.frame = (o) => {
      const h = frame.call(drawn, o);
      if (window.walk.life === life) this.sings(o);
      if (window.walk.life === life) this.words.draw({ ...o, shared: o.shared ?? o.clock }, this.real);
      return h;
    };
    this.unhangs = () => {
      Object.assign(life, { does, makesWay, laid, step });
      drawn.frame = frame;
      this.words.clear();
      this.cloth?.gone();
      document.getElementById('under').classList.remove('on');
      for (const v of [...life.by.noon, ...life.by.dusk]) if (v.talk) this.voices.hush(v);
    };
  }

  own(v) {
    const list = (this.life.gone !== null && this.life.t > 1.2 && this.data.night) || this.data[this.life.now], p = list?.[v.i];
    return p?.[0] === v.n ? p : list?.find((o) => o[0] === v.n);
  }

  toward(v) {
    const to = v.talk.to(), at = v.last ?? v.stands;
    return to ? Math.atan2(to[0] - at[0], to[2] - at[2]) : v.figure.yaw;
  }

  act(v) {
    const k = v.talk, speaks = k.speaks, seated = v.kind === 'sit' ? 'on a seat' : v.kind === 'floor' ? 'on the ground' : 'standing';
    if (!k.stops || v.kind === 'squat' || v.kind === 'swim' || k.sleeps) return k.sleeps ? Dozing : null;
    if (v.act === 'a jar on the head, going') return { name: 'a jar on the head, standing', speaks };
    if (!speaks) return { name: v.kind === 'sit' ? 'hands in the lap, on a seat' : v.kind === 'floor' ? 'hands in the lap, on the ground' : 'listening, standing', speaks: false };
    if (k.way !== undefined && seated === 'standing') return { name: 'pointing the way, standing', speaks };
    if (v.child && seated !== 'on the ground') return { name: `telling them no, ${seated}`, speaks };
    return { name: `talking, ${seated}`, speaks };
  }

  looks(v, was, dt) {
    const f = v.figure, to = v.talk.to();
    if (!to || !f.head) return;
    if (v.way && v.talk.turns) f.yaw += turnTo(f.yaw, this.toward(v)) * (1 - Math.exp(-dt * 6));
    const d = [to[0] - f.head[0], to[1] - f.head[1], to[2] - f.head[2]], away = v.talk.sleeps, aside = turnTo(f.yaw, Math.atan2(d[0], d[2])), ease = 1 - Math.exp(-dt * 7), nods = v.talk.speaks ? 0.05 * Math.sin(v.talk.gone * 5.1) * Math.sin(v.talk.gone * 1.7) : 0;
    f.headYaw = was[0] + ((away ? 0 : Math.abs(aside) > 2.4 ? 0 : clamp(aside, -1.2, 1.2)) - was[0]) * ease;
    f.headPitch = was[1] + ((away ? -0.38 : clamp(Math.atan2(d[1], Math.hypot(d[0], d[2])), -0.5, 0.5) + nods) - was[1]) * ease;
  }

  drowses(f, was, dt) {
    const ease = 1 - Math.exp(-dt * 3);
    f.headYaw = was[0] * (1 - ease);
    f.headPitch = was[1] + (-0.36 - was[1]) * ease;
  }

  stops(v, to) {
    if (v.talk) return;
    const busy = v.kind === 'work' || v.kind === 'squat' || v.kind === 'swim', walks = !!v.way, bare = walks && (v.act === 'walking' || v.act === 'chasing' || v.act === 'a jar on the head, going');
    v.talk = { to, stops: !busy, turns: !busy && v.kind !== 'sit' && v.kind !== 'floor', speaks: false, gone: 0, sleeps: dozes(v) };
    if (bare) {
      const at = v.at((Date.now() / 1000) % 86400);
      v.talk.goes = { way: v.way, stands: v.stands, turn: v.turn, from: Date.now() };
      Object.assign(v, { way: undefined, stands: at, turn: v.figure.yaw, round: [v], place: 0, beatOff: 0 });
    }
    v.beat = -1;
  }

  frees(v) {
    if (!v.talk) return;
    const g = v.talk.goes;
    if (g) {
      Object.assign(v, { way: g.way, stands: g.stands, turn: g.turn, behind: v.behind + (Date.now() - g.from) / 1000 });
      v.speaks = false;
    }
    v.talk = undefined;
    v.beat = -1;
  }

  held(v) {
    for (const t of this.theirs.values()) if (t.v === v) return true;
    return false;
  }

  waved() {
    const w = window.walk, eye = w.state.held?.eye ?? [w.body.at[0], w.body.at[1] + (w.state.low ?? 1.6), w.body.at[2]], v = meant(this.life.all, { eye, yaw: w.state.yaw, pitch: w.state.pitch, blocked: (a, b) => w.solid.between(a, b), talking: this.mine?.v });
    if (v && !this.held(v) && window.walk.voyage?.minds?.waved(v)) return;
    if (!v || this.held(v) || !this.own(v)) return;
    document.getElementById('hint')?.classList.remove('on');
    if (v.rests > performance.now()) return this.nods(v);
    if (this.mine?.v !== v) {
      this.lets(true);
      this.stops(v, () => (this.at ? [this.at[0], this.at[1] + (w.state.low ?? 1.6) - 0.06, this.at[2]] : null));
      this.mine = { v, count: 0 };
    }
    const m = this.mine;
    if (m.parting) return;
    m.count++;
    const p = this.own(v), says = p[4], sleeps = v.talk.sleeps && p[3] >= 0 && m.count < 2;
    if (v.talk.sleeps && !sleeps) v.talk.sleeps = false;
    if (sleeps) return this.speaks(m, p[3], undefined, 0.5);
    if (this.data.came && !v.child && !this.met && performance.now() - this.began < JustCome) {
      this.met = true;
      return this.speaks(m, this.data.came[v.n % this.data.came.length]);
    }
    v.told = v.told === undefined ? 0 : v.told + 1 < says.length ? v.told + 1 : 1;
    const s = says[v.told];
    Array.isArray(s) ? this.speaks(m, s[0], (s[1] * Math.PI) / 180) : this.speaks(m, s);
  }

  sings(o) {
    const { life, drawn } = this, t = Moments.song.from === this.town.facts.key ? life.singing() : null;
    if (t === null || !life.song.notes) return void (this.cloth?.shown && (this.cloth.ends(), this.cloth.draw(o, this.real, () => 1, this.cloth.on), (this.words.more = this.cloth.box), this.rare.ends()));
    const lead = life.all.find((v) => v.p.n === life.song.lead), { eye } = drawn.basis, near = lead?.figure.head && Math.hypot(lead.figure.head[0] - eye[0], lead.figure.head[2] - eye[2]) < 30;
    this.rare ??= new Rare();
    this.sung ??= sungWords(life.song.notes);
    if (near && t > -1.5 && this.rare.now !== 'song' && this.rare.begins('song', life.gone)) (this.cloth ??= new Cloth(drawn, this.words, Moments.song.people)).begins(lead, Song);
    if (!this.cloth?.shown) return;
    if (!near) this.cloth.ends();
    const k = wordsAt(this.sung, t), now = k < 0 || t > this.sung[k].to + 0.25 ? null : this.sung[k];
    this.cloth.draw(o, this.real, (line, i) => (now && now.line === line && now.i === i ? 2 : this.sung.some((w, j) => j <= k && w.line === line && w.i === i) ? 1 : 0), `${k} ${now ? 1 : 0}`);
    this.words.more = this.cloth.box;
  }

  captions(now) {
    const at = document.getElementById('under'), { under, size } = window.walk.state.words, says = under && this.under && now < this.under.until && (this.mine || this.under.free) ? this.under : null;
    if (says === this.captioned) return;
    this.captioned = says;
    at.classList.toggle('on', !!says);
    if (!says) return;
    at.style.setProperty('--much', WordsLaid$.Sizes[size]);
    at.children[0].textContent = says.name;
    at.children[1].textContent = says.text;
  }

  nods(v) {
    const f = v.figure;
    if (f.over < 0 && !v.talk && ['stand', 'keep', 'walk', 'play'].includes(v.kind)) v.hails = { t: 0 };
    this.makes(v, 'Mm-mm.', 0, () => {}, null, 0.6);
  }

  lets(now) {
    const m = this.mine;
    if (!m) return;
    this.words.ends(m.v);
    if (now) this.voices.hush(m.v);
    this.making = this.making.filter((x) => x.v !== m.v || !x.mine);
    this.frees(m.v);
    this.mine = null;
    this.tells(null);
  }

  tells(said) {
    window.walk.together.here?.presence({ talk: said })?.catch?.(() => {});
  }

  speaks(m, line, way, wait = 0.42) {
    const v = m.v, k = v.talk;
    this.words.ends(v);
    this.voices.hush(v);
    k.speaks = false;
    k.way = undefined;
    m.over = Infinity;
    this.tells([this.life.now, v.i, line, Math.round(((Date.now() / 1000) % 86400) * 100) / 100]);
    this.makes(v, this.data.lines[line], wait, (made) => {
      const lasts = lastsFor(this.data.lines[line], made.seconds);
      this.words.says(v, made.page, lasts);
      this.under = { text: this.data.lines[line], name: nameOf(v, window.walk.drawn.town.facts.who?.[v.n]), until: performance.now() + lasts * 1000 };
      this.begins(v, made.seconds, way);
      Object.assign(m, { over: performance.now() + lasts * 1000, line });
    }, m);
  }

  freely(v, text, wait = 0.2, name = nameOf(v), seen = true, stays = 0, before = '') {
    const stood = before && text.startsWith(before) && !this.making.some((x) => x.v === v && x.pen) ? before : '', now = performance.now(), from = stood ? Math.max(wait, ((v.saysTill ?? 0) - now) / 1000) : wait;
    if (!stood) v.atOnce = false;
    this.makes(v, text.slice(stood.length).trim(), v.atOnce ? 0 : from, (made) => {
      if (v.atOnce) for (const w of made.page?.words ?? []) w.at = -9;
      v.saysTill = performance.now() + made.words.length * Each * 1000;
      if (!made.page) return;
      const lasts = Math.max(stays, lastsFor(text, made.seconds));
      this.words.says(v, made.page, lasts);
      this.under = { text, name, until: performance.now() + lasts * 1000, free: true };
    }, seen ? { free: true } : null, 1, stood);
  }

  begins(v, seconds, way) {
    if (!v.talk) return;
    Object.assign(v.talk, { speaks: true, gone: 0, until: Math.max(1.4, seconds), way });
    v.beat = -1;
  }

  whole(v) {
    const coming = this.words.all.filter((l) => l.v === v && l.over === null && l.words.some((w) => w.at > l.t));
    for (const l of coming) for (const w of l.words) w.at = Math.min(w.at, l.t - 1);
    if (coming.length) v.atOnce = true;
    return coming.length > 0;
  }

  makes(v, text, wait, then, mine = null, softly = 1, stood = '') {
    this.making = this.making.filter((x) => x.v !== v);
    const p = this.own(v), sleepy = /^(Mm|\.\.\.)/.test(text) && v.kind === 'sit', m = sleepy ? { ...this.data.murmur, syllable: this.data.murmur.syllable * 1.35, loud: this.data.murmur.loud * 0.7 } : this.data.murmur, free = !!mine?.free, made = beatsOf(text, free ? { ...m, syllable: m.syllable * Quick } : m, p?.[1] ?? 0, v.n * 31 + text.length);
    if (free) made.words.forEach((w, i) => (w.at = i * Each));
    this.making.push({ v, made, pen: mine ? this.words.written([...stood.split(' ').filter(Boolean).map((word) => ({ text: word, at: -9 })), ...made.words]) : null, then, mine, softly: softly * (sleepy ? 0.55 : 1), at: performance.now() + wait * 1000, sound: new Hummed(made.beats, { build: v.figure.build, seed: v.n + 11, sleepy }) });
  }

  step(dt, clock) {
    const w = window.walk, now = performance.now(), { life } = this, own = life.now;
    this.real = Math.min(0.5, (now - (this.was ?? now)) / 1000);
    this.was = now;
    this.at = w.state.sat ? w.state.sat.at : w.body.at;
    if (this.waves === null) this.waves = w.state.waves;
    if (w.state.waves !== this.waves) {
      this.waves = w.state.waves;
      this.waved();
    }
    this.hears(own, clock);
    this.captions(now);
    let left = this.making.some((x) => x.mine?.free && x.pen) ? Words : 2;
    for (const x of [...this.making]) {
      const from = performance.now();
      if (!x.sound.done && left > 0 && !(x.mine?.free && x.pen)) x.sound.run(from + left);
      while ((x.sound.done || x.mine?.free) && x.pen && performance.now() < from + left) {
        const page = x.pen.next();
        if (page.value === 'whole') break;
        if (!page.done) continue;
        x.pen = null;
        x.made.page = page.value;
      }
      left -= performance.now() - from;
      const free = !!x.mine?.free;
      if (free && !x.shown && !x.pen && now >= x.at) Object.assign(x, { shown: now }), x.then(x.made);
      if (!x.sound.done || x.pen || now < x.at) continue;
      this.making.splice(this.making.indexOf(x), 1);
      if (x.mine && !x.mine.free && this.mine !== x.mine) continue;
      const data = x.sound.data;
      if (x.softly !== 1) for (let i = 0; i < data.length; i++) data[i] *= x.softly;
      if (free) this.voices.hush(x.v);
      this.voices.hums(x.v, data, free ? (performance.now() - x.shown) / 1000 : 0);
      x.v.sings = { beats: x.made.beats, from: free ? x.shown : performance.now() };
      if (!free) x.then(x.made);
    }
    for (const v of life.all) {
      if (v.hails) this.hails(v, dt);
      const k = v.talk;
      if (!k) continue;
      k.gone += this.real;
      if (k.way !== undefined && k.gone > 2.9) {
        k.way = undefined;
        v.beat = -1;
      }
      if (k.speaks && k.gone > k.until) {
        k.speaks = false;
        v.beat = -1;
      }
    }
    const m = this.mine;
    if (m) {
      const at = m.v.last ?? m.v.stands, far = Math.hypot(at[0] - this.at[0], at[2] - this.at[2]);
      if (!life.all.includes(m.v) || this.held(m.v)) this.lets(true);
      else if (far > Leaves) this.lets(false);
      else if (m.parting) {
        if (now > m.over) this.gets(m);
      } else if (m.count >= Answers && now > m.over - 350) this.parts(m);
      else if (now > m.over + Waits * 1000) this.lets(false);
    }
    this.voices.step([this.at[0], this.at[1] + (w.state.low ?? 1.6), this.at[2]], w.state.yaw, w.solid, now);
  }

  parts(m) {
    const p = this.own(m.v);
    if (m.v.child || !p || p[2] < 0 || m.v.talk.sleeps) return this.gets(m);
    m.parting = true;
    this.speaks(m, p[2], undefined, 0.1);
  }

  gets(m) {
    m.v.rests = performance.now() + Rests * 1000;
    this.lets(false);
  }

  hails(v, dt) {
    const f = v.figure, hail = f.folk.act['hailing, standing'], left = hail.seconds - v.hails.t;
    v.hails.t += dt;
    Object.assign(f, { over: hail.i, overTime: v.hails.t, overShare: clamp(Math.min(v.hails.t / 0.3, left / 0.3)) });
    if (left > 0) return;
    Object.assign(f, { over: -1, overShare: 0 });
    v.hails = undefined;
  }

  hears(hour, clock) {
    const friends = window.walk.together.friends;
    for (const [peer, t] of this.theirs) {
      const f = friends.get(peer), said = f && believed(f.last?.talk, this.size);
      if (said && said.hour === hour && said.i === t.v.i && this.life.all.includes(t.v)) continue;
      this.theirs.delete(peer);
      if (this.mine?.v !== t.v) this.frees(t.v);
    }
    for (const [peer, f] of friends) {
      const said = believed(f.last?.talk, this.size);
      if (!said || said.hour !== hour) continue;
      let t = this.theirs.get(peer);
      if (!t) {
        const v = this.life.all.find((o) => o.i === said.i && this.life.by[hour][said.i] === o);
        if (!v || this.held(v)) continue;
        if (this.mine?.v === v) {
          if (String(peer) > window.walk.together.me) continue;
          this.lets(true);
        }
        this.theirs.set(peer, (t = { v, at: null }));
        this.stops(v, () => (f.at ? [f.at[0], f.at[1] + 1.55, f.at[2]] : null));
      }
      if (t.at === said.at || said.line < 0) continue;
      t.at = said.at;
      if (Math.abs(clock - said.at) > 6) continue;
      this.voices.hush(t.v);
      this.makes(t.v, this.data.lines[said.line], 0.3, (made) => this.begins(t.v, made.seconds));
    }
  }
}

function talks() {
  let now = null, of = null;
  const kept = new Map();
  const round = () => {
    requestAnimationFrame(round);
    const w = window.walk, life = w?.state.walking ? w.life : null;
    if (life === of) return;
    now?.unhangs();
    now?.lets(true);
    now = null;
    of = life;
    if (!life) return;
    const key = w.drawn.town.facts.key;
    if (!kept.has(key)) kept.set(key, fetch(`talk-${key}.json`).then((r) => (r.ok ? r.json() : null)).catch(() => null));
    kept.get(key).then((data) => {
      if (data && of === life && w.life === life) now = new Talking(life, w.drawn.town, w.drawn, data);
    });
  };
  round();
  window.townTalk = { get now() { return now; } };
}

if (typeof document !== 'undefined' && document.getElementById('view')) talks();
