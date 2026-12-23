// Wave at somebody and they answer: who is meant by a wave (within five metres, in front), how they stop, turn and get on again, what they say (talk-<town>.json, made by the game's own rules of talk: tools/walk-page/talk.mjs), the words as lettering in the air by their head, read only by whoever waved, and the wordless murmur everybody near them hears: the game's own beats (Murmur) as a voice hummed here, a throat and a mouth worked out in numbers. Friends say to whom they talk, so that nobody answers two at once. It hangs on the page's own life and drawing from outside (window.walk) and changes nothing of them but the person spoken to. The beats, the voice and the choosing need no browser.
import { linked, program, told } from './gl.js';
import { turnTo } from './friends.js';

const Dozing = { name: 'chin in hand, on a seat', speaks: false };
const Reach = 5, Leaves = 7, Hears = 14, Answers = 3, Rests = 40, Waits = 10, Every = Math.PI * 2;
const clamp = (v, lo = 0, hi = 1) => Math.max(lo, Math.min(hi, v)), soft = (u) => ((u = clamp(u)), u * u * (3 - 2 * u));
const FallSyllables = 3, RiseSyllables = 2, Unstressed = 0.75, LeadSoftness = 0.5;
const Numbers = new Set('one two three four five six seven eight nine ten eleven twelve thirteen fourteen fifteen sixteen seventeen eighteen nineteen twenty thirty forty fifty sixty seventy eighty ninety hundred thousand'.split(' '));

export function unit(a, b = 0, c = 0) {
  let h = Math.imul(a + 1, 374761393) ^ Math.imul(b + 7, 668265263) ^ Math.imul(c + 13, 1442695041);
  h = Math.imul(h ^ (h >>> 13), 1274126177);
  return ((h ^ (h >>> 16)) >>> 0) / 4294967296;
}

const letters = (w) => w.toLowerCase().replace(/[^a-z]/g, '');

export function syllables(word) {
  const out = [];
  for (const part of word.toLowerCase().split('-')) {
    const bare = letters(part);
    if (!bare) continue;
    const runs = part.replace(/[^a-z]/g, '|').match(/[aeiouy]+/g) ?? [], many = runs.length > 1 && bare.endsWith('e') && !bare.endsWith('le') ? runs.length - 1 : runs.length, heads = bare.split(/[aeiouy]+/);
    for (let k = 0; k < Math.max(1, many); k++) out.push({ vowel: runs[k] ?? 'm', head: heads[k] ?? '', tail: k === Math.max(1, many) - 1 ? heads.slice(k + 1).join('') : '' });
  }
  return out;
}

export function sentences(text) {
  const all = [];
  let words = [];
  for (const raw of text.split(' ')) {
    if (!raw) continue;
    const s = syllables(raw);
    words.push({ raw, s });
    if (/[.?!]$/.test(raw)) {
      if (words.some((w) => w.s.length)) all.push({ words, asked: raw.endsWith('?') });
      words = [];
    }
  }
  if (words.some((w) => w.s.length)) all.push({ words, asked: false });
  return all;
}

export function beatsOf(text, m, own, seed = 0) {
  const beats = [], words = [], voice = m.pitch + own;
  let t = m.before, n = 0;
  const long = () => m.syllable * (1 + m.spread * (2 * unit(seed, n++, 5303) - 1));
  for (let k = 0; k < m.lead; k++) {
    const seconds = long();
    beats.push({ at: t, seconds, pitch: voice, loud: m.loud * LeadSoftness, vowel: 'm', head: '', tail: '', through: 0, last: k === m.lead - 1 });
    t += seconds;
  }
  if (m.lead > 0) t += m.leadGap;
  const all = sentences(text);
  all.forEach(({ words: said, asked }, si) => {
    const total = said.reduce((s, w) => s + w.s.length, 0);
    let at = 0;
    said.forEach((w, wi) => {
      words.push({ text: w.raw, at: t });
      w.s.forEach((s, k) => {
        const seconds = long(), stressed = m.stress === 'first' ? k === 0 : m.stress === 'last' ? k === w.s.length - 1 : false, left = total - 1 - at;
        let pitch = voice;
        if (asked && left < RiseSyllables) pitch += (m.question * (RiseSyllables - left)) / RiseSyllables;
        else if (!asked && left < FallSyllables) pitch += (m.fall * (FallSyllables - left)) / FallSyllables;
        beats.push({ at: t, seconds, pitch, loud: m.loud * (stressed || m.stress === 'even' ? 1 : Unstressed) * (at * 2 >= total ? m.second : 1), stressed, ...s, through: at / Math.max(1, total - 1), first: at === 0, last: left === 0, short: w.s.length === 1 && w.raw.length < 4 });
        t += seconds;
        at++;
      });
      if (wi < said.length - 1 && w.s.length) t += m.wordGap + (w.raw.split('-').some((p) => Numbers.has(letters(p))) ? m.afterNumber : 0);
    });
    if (si < all.length - 1) t += m.sentenceGap;
  });
  return { beats, words, seconds: t };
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

export const dozes = (v) => v.kind === 'sit' && !v.child && unit(v.n, 77) < (v.old ? 0.45 : 0.2);

export const readFor = (text, hummed) => Math.max(hummed + 1.5, 1.5 + text.length * 0.058);

const Hands = {
  cap: { font: 'italic 600 {} "Iowan Old Style", Palatino, "Book Antiqua", Georgia, serif', colour: '#e4ffe9' },
  bone: { font: '600 {} "Hoefler Text", "Palatino Linotype", Georgia, serif', colour: '#f8efd8' },
  chalk: { font: 'small-caps 600 {} Georgia, "Times New Roman", serif', colour: '#ffffff' },
  cone: { font: '700 {} Optima, Candara, "Trebuchet MS", sans-serif', colour: '#ffe6c4' },
  giant: { font: 'italic 600 {} Georgia, "Palatino Linotype", serif', colour: '#e6f4ff' },
  home: { font: '600 {} "Trebuchet MS", Candara, Verdana, sans-serif', colour: '#fff6e0' },
  hulks: { font: '700 {} Rockwell, "Roboto Slab", Georgia, "Times New Roman", serif', colour: '#ffeccb' },
  rookery: { font: '800 {} "Avenir Next", "Segoe UI", Roboto, sans-serif', colour: '#ffffff' },
  salt: { font: '600 {} "Gill Sans", Optima, "Segoe UI", Roboto, sans-serif', colour: '#fff0f2' },
  stilt: { font: '600 {} "Trebuchet MS", "Segoe UI", Roboto, sans-serif', colour: '#fff0c4' },
};
const Lettered = {
  vert: `layout(location=0) in vec3 at; layout(location=1) in vec3 how; uniform mat4 seen; out vec3 was;
void main() { was = how; gl_Position = seen * vec4(at, 1.0); }`,
  frag: `in vec3 was; uniform sampler2D letters; out vec4 seen_;
void main() { seen_ = texture(letters, was.xy) * was.z; }`,
};

class Lettering {
  constructor(drawn) {
    const gl = drawn.gl;
    const em = drawn.small ? 38 : 56;
    Object.assign(this, { drawn, gl, all: [], sheets: [], em, wide: em * 18, deep: em * 9 });
    this.program = linked(gl, program(gl, Lettered));
    this.vao = gl.createVertexArray();
    this.buffer = gl.createBuffer();
    gl.bindVertexArray(this.vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, this.buffer);
    for (const k of [0, 1]) {
      gl.enableVertexAttribArray(k);
      gl.vertexAttribPointer(k, 3, gl.FLOAT, false, 24, k * 12);
    }
    gl.bindVertexArray(null);
    this.canvas = document.createElement('canvas');
    Object.assign(this.canvas, { width: this.wide, height: this.deep });
    this.corners = new Float32Array(48 * 36);
  }

  *written(words, hand, narrow) {
    const c = (this.pen ??= this.canvas.getContext('2d', { willReadFrequently: true })), { gl, em: Em, wide: Wide, deep: Deep } = this, most = Em * (narrow ? 12.5 : 16.5);
    c.clearRect(0, 0, Wide, Deep);
    Object.assign(c, { font: hand.font.replace('{}', `${Em}px`), textBaseline: 'alphabetic', lineJoin: 'round', strokeStyle: '#0c0a16' });
    const space = c.measureText(' ').width * 1.1, sized = words.map((w) => c.measureText(w.text).width), whole = sized.reduce((s, w) => s + w + space, -space), many = Math.max(1, Math.ceil(whole / most)), aim = Math.max(...sized, (whole / many) * 1.09), rows = [];
    let row = null;
    words.forEach((w, i) => {
      if (!row || row.wide + space + sized[i] > Math.min(aim, most) || (/[.?!]$/.test(words[i - 1].text) && row.wide > Em * 3 && sized.slice(i).reduce((s, x) => s + x + space, 0) > Em * 3)) rows.push((row = { wide: -space, words: [] }));
      row.words.push({ at: w.at, x: row.wide + space, wide: sized[i], text: w.text });
      row.wide += space + sized[i];
    });
    const lead = Em * 1.22, pad = Em * 0.32, out = [];
    yield;
    for (const [j, r] of rows.slice(0, 6).entries()) {
      const base = pad + Em + j * lead * 1.12, left = (Wide - r.wide) / 2;
      for (const w of r.words) {
        const x = left + w.x;
        for (const [broad, much] of [[0.36, 0.1], [0.25, 0.16], [0.15, 0.3], [0.07, 0.55]]) {
          Object.assign(c, { lineWidth: broad * Em, globalAlpha: much });
          c.strokeText(w.text, x, base);
        }
        Object.assign(c, { globalAlpha: 1, fillStyle: hand.colour });
        c.fillText(w.text, x, base);
        const lo = [Math.max(0, x - space * 0.5), base - Em * 0.98], hi = [x + w.wide + space * 0.5, base + Em * 0.34];
        out.push({ at: w.at, uv: [lo[0] / Wide, lo[1] / Deep, hi[0] / Wide, hi[1] / Deep], box: [(lo[0] - Wide / 2) / Em, (rows.length - 1 - j) * 1.22 + 0.98, (hi[0] - Wide / 2) / Em, (rows.length - 1 - j) * 1.22 - 0.34] });
        yield;
      }
    }
    yield 'whole';
    const sheet = this.sheets.pop() ?? gl.createTexture();
    gl.activeTexture(gl.TEXTURE0);
    gl.bindTexture(gl.TEXTURE_2D, sheet);
    gl.pixelStorei(gl.UNPACK_PREMULTIPLY_ALPHA_WEBGL, true);
    gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA, gl.RGBA, gl.UNSIGNED_BYTE, this.canvas);
    gl.pixelStorei(gl.UNPACK_PREMULTIPLY_ALPHA_WEBGL, false);
    gl.generateMipmap(gl.TEXTURE_2D);
    for (const [k, v] of [[gl.TEXTURE_MIN_FILTER, gl.LINEAR_MIPMAP_LINEAR], [gl.TEXTURE_MAG_FILTER, gl.LINEAR], [gl.TEXTURE_WRAP_S, gl.CLAMP_TO_EDGE], [gl.TEXTURE_WRAP_T, gl.CLAMP_TO_EDGE]]) gl.texParameteri(gl.TEXTURE_2D, k, v);
    return { sheet, words: out, half: Math.min(aim, most) / Em / 2, rows: rows.length };
  }

  says(v, made, lasts) {
    this.ends(v);
    this.all.push({ v, ...made, t: 0, lasts, over: null });
  }

  ends(v) {
    for (const l of this.all) if (l.v === v && l.over === null) l.over = l.t;
  }

  clear() {
    for (const l of this.all) this.sheets.push(l.sheet);
    this.all = [];
  }

  opened(l, own, spot, half, high, head) {
    const solid = window.walk.solid;
    if (solid.between(own, head)) return 1;
    const ends = [[0, high * 0.5], [-half * 0.95, high * 0.2], [half * 0.95, high * 0.2], [-half * 0.85, high * 0.85], [half * 0.85, high * 0.85], [0, high], [-half * 0.4, high * 0.3], [half * 0.4, high * 0.3]].map(([a, b]) => spot(a, b));
    const heads = [...window.walk.life.all, ...window.walk.together.friends.values()].filter((v) => v !== l.v && v.figure.head && Math.hypot(v.figure.head[0] - own[0], v.figure.head[2] - own[2]) < Reach).map((v) => v.figure.head);
    const hides = (h, to) => {
      const d = to.map((x, i) => x - own[i]), long = d[0] * d[0] + d[2] * d[2], u = ((h[0] - own[0]) * d[0] + (h[2] - own[2]) * d[2]) / long;
      return u > 0 && u < 1.05 && Math.hypot(own[0] + d[0] * u - h[0], own[2] + d[2] * u - h[2]) < 0.27 && own[1] + d[1] * u < h[1] + 0.24;
    };
    for (const k of [1, 0.8, 0.62, 0.46, 0.34]) if (!ends.some((e) => ((e = e.map((x, i) => own[i] + (x - own[i]) * k)), heads.some((h) => hides(h, e)) || solid.between(own, e)))) return k;
    return 0.34;
  }

  draw({ eye, way, shared, fov }, dt) {
    if (!this.all.length) return;
    const gl = this.gl, { drawn } = this, own = [eye[0], eye[1] + drawn.heave.lift(eye[0], eye[2], shared), eye[2]], culls = gl.isEnabled(gl.CULL_FACE);
    const side = Math.hypot(way[0], way[2]) || 1, right = [way[2] / side, 0, -way[0] / side], up = [-way[1] * way[0] / side, side, -way[1] * way[2] / side], tall = Math.tan((fov * Math.PI) / 360), broad = (tall * drawn.canvas.width) / drawn.canvas.height;
    gl.useProgram(this.program.p);
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.ONE, gl.ONE_MINUS_SRC_ALPHA);
    gl.depthMask(false);
    gl.disable(gl.CULL_FACE);
    gl.bindVertexArray(this.vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, this.buffer);
    this.all = this.all.filter((l) => {
      l.t += dt;
      if (l.over === null && l.t > l.lasts) l.over = l.t;
      const gone = l.over === null ? 0 : (l.t - l.over) / 0.6;
      if (gone < 1) return true;
      this.sheets.push(l.sheet);
      return false;
    });
    for (const l of this.all) {
      const head = l.v.figure.head;
      if (!head) continue;
      const gone = l.over === null ? 0 : (l.t - l.over) / 0.6, to = [head[0], head[1] + drawn.heave.lift(head[0], head[2], shared), head[2]].map((x, i) => x - own[i]), dot = (a) => to[0] * a[0] + to[1] * a[1] + to[2] * a[2], ahead = dot(way);
      if (ahead < 0.35) continue;
      const deep = Math.max(0.5, ahead - 0.28), em = 0.104 * (Math.max(deep, 1) / 2.4) ** 0.58, half = l.half * em, high = (l.rows * 1.22 + 0.2) * em, wantX = dot(right), wantY = dot(up) + 0.15 + 0.05 * soft(l.t / l.lasts) + gone * 0.05;
      const mostX = Math.max(0, broad * deep * 0.95 - half), mostY = tall * deep * 0.9 - high, leastY = -tall * deep * 0.72, x = wantX + clamp(clamp(wantX, -mostX, mostX) - wantX, -0.75, 0.75), y = wantY + clamp(clamp(wantY, leastY, mostY) - wantY, -0.62, 0.62), c = this.corners;
      const spot = (a, b) => [0, 1, 2].map((k) => own[k] + way[k] * deep + right[k] * (x + a) + up[k] * (y + b));
      if (l.asked === undefined || l.t - l.asked > 0.3) {
        l.asked = l.t;
        l.nearer = this.opened(l, own, spot, half, high, head);
      }
      l.near = l.near === undefined ? l.nearer : l.near + (l.nearer - l.near) * (1 - Math.exp(-dt * 6));
      let o = 0;
      for (const w of l.words) {
        const seen = soft((l.t - w.at) / 0.22) * (1 - soft(gone));
        if (seen <= 0 || o + 36 > c.length) continue;
        const lift = (1 - soft((l.t - w.at) / 0.4)) * -0.35, [u0, v0, u1, v1] = w.uv, [x0, y0, x1, y1] = w.box;
        for (const [px, py, u, t] of [[x0, y0, u0, v0], [x1, y0, u1, v0], [x0, y1, u0, v1], [x0, y1, u0, v1], [x1, y0, u1, v0], [x1, y1, u1, v1]]) {
          const a = x + px * em, b = y + (py + lift) * em;
          for (let k = 0; k < 3; k++) c[o + k] = own[k] + (way[k] * deep + right[k] * a + up[k] * b) * l.near;
          c[o + 3] = u;
          c[o + 4] = t;
          c[o + 5] = seen;
          o += 6;
        }
      }
      if (!o) continue;
      gl.bufferData(gl.ARRAY_BUFFER, c.subarray(0, o), gl.DYNAMIC_DRAW);
      told(gl, this.program, { seen: drawn.seen, letters: l.sheet });
      gl.drawArrays(gl.TRIANGLES, 0, o / 6);
    }
    gl.bindVertexArray(null);
    gl.depthMask(true);
    gl.disable(gl.BLEND);
    if (culls) gl.enable(gl.CULL_FACE);
  }
}

class Voices {
  constructor() {
    this.all = new Set();
  }

  get context() {
    return window.townSound?.context ?? null;
  }

  hums(v, data) {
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
    source.start();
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

class Talking {
  constructor(life, town, drawn, data) {
    Object.assign(this, { life, town, drawn, data, mine: null, theirs: new Map(), waves: null, words: new Lettering(drawn), voices: new Voices(), making: [], real: 0 });
    this.size = { noon: data.noon.length, dusk: data.dusk.length, lines: data.lines.length };
    this.hand = Hands[data.voice] ?? Hands.home;
    this.hangs();
    this.warms();
  }

  warms() {
    for (const v of [...this.life.by.noon, ...this.life.by.dusk]) v.old = /^old/.test(v.figure.frame.name);
    const made = beatsOf(this.data.lines[0], this.data.murmur, 0, 1), pen = this.words.written(made.words, this.hand, false);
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
      if (window.walk.life === life) this.words.draw({ ...o, shared: o.shared ?? o.clock }, this.real);
      return h;
    };
    this.unhangs = () => {
      Object.assign(life, { does, makesWay, laid, step });
      drawn.frame = frame;
      this.words.clear();
      for (const v of [...life.by.noon, ...life.by.dusk]) if (v.talk) this.voices.hush(v);
    };
  }

  own(v) {
    const list = this.data[this.life.now], p = list?.[v.i];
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
    v.told = v.told === undefined ? 0 : v.told + 1 < says.length ? v.told + 1 : 1;
    const s = says[v.told];
    Array.isArray(s) ? this.speaks(m, s[0], (s[1] * Math.PI) / 180) : this.speaks(m, s);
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
      const text = this.data.lines[line], lasts = readFor(text, made.seconds);
      this.words.says(v, made.page, lasts);
      this.begins(v, made.seconds, way);
      Object.assign(m, { over: performance.now() + lasts * 1000, line });
    }, m);
  }

  begins(v, seconds, way) {
    if (!v.talk) return;
    Object.assign(v.talk, { speaks: true, gone: 0, until: Math.max(1.4, seconds), way });
    v.beat = -1;
  }

  makes(v, text, wait, then, mine = null, softly = 1) {
    this.making = this.making.filter((x) => x.v !== v);
    const p = this.own(v), sleepy = /^(Mm|\.\.\.)/.test(text) && v.kind === 'sit', m = sleepy ? { ...this.data.murmur, syllable: this.data.murmur.syllable * 1.35, loud: this.data.murmur.loud * 0.7 } : this.data.murmur, made = beatsOf(text, m, p?.[1] ?? 0, v.n * 31 + text.length);
    this.making.push({ v, made, pen: mine ? this.words.written(made.words, this.hand, innerWidth < innerHeight) : null, then, mine, softly: softly * (sleepy ? 0.55 : 1), at: performance.now() + wait * 1000, sound: new Hummed(made.beats, { build: v.figure.build, seed: v.n + 11, sleepy }) });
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
    let left = 2;
    for (const x of [...this.making]) {
      const from = performance.now();
      if (!x.sound.done && left > 0) x.sound.run(from + left);
      while (x.sound.done && x.pen && performance.now() < from + left) {
        const page = x.pen.next();
        if (page.value === 'whole') break;
        if (!page.done) continue;
        x.pen = null;
        x.made.page = page.value;
      }
      left -= performance.now() - from;
      if (!x.sound.done || x.pen || now < x.at) continue;
      this.making.splice(this.making.indexOf(x), 1);
      if (x.mine && this.mine !== x.mine) continue;
      const data = x.sound.data;
      if (x.softly !== 1) for (let i = 0; i < data.length; i++) data[i] *= x.softly;
      this.voices.hums(x.v, data);
      x.v.sings = { beats: x.made.beats, from: performance.now() };
      x.then(x.made);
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
