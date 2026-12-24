// The way in as somebody goes it with shut eyes: where the ears are at each second and which way they are turned, what the body does there (steps by their length, breaths by the work, cloth, a dive), and everything else that is to be heard and when, laid out as one list before a sound is made. Plain sums, no audio: the page plays it (sounds.js), the tests read it.
import { CaveAir$, CaveEcho$ } from './cave.js';

export const Bodies = {
  stand: { breath: 4.6, loud: 0.055 }, breathe: { breath: 3.4, loud: 0.15 }, shingle: { stride: 0.72, clip: 'shingle', loud: 0.42, breath: 4.2, breathLoud: 0.06 }, wade: { stride: 0.75, clip: 'wade', loud: 0.42, breath: 3.4, breathLoud: 0.1 },
  walk: { stride: 0.7, clip: 'step', loud: 0.25, breath: 4.1, breathLoud: 0.07 }, clay: { stride: 0.62, clip: 'step', loud: 0.15, dull: 0.5, breath: 3.8, breathLoud: 0.09 }, crawl: { stride: 0.5, clip: 'scrape', loud: 0.2, cloth: 0.17, breath: 2.7, breathLoud: 0.17 },
  sidle: { stride: 0.55, clip: 'cloth', loud: 0.15, foot: 0.13, breath: 3.4, breathLoud: 0.09 }, tight: { breath: 3.1, breathLoud: 0.15 }, quiet: { breath: 5.6, breathLoud: 0.028 }, pocket: { breath: 2.5, breathLoud: 0.15 }, hold: { breath: 0 }, dive: { breath: 0 },
};

const luck = (a, b, c) => CaveEcho$.Luck(a, b, c), soft = (t) => t * t * (3 - 2 * t), clamp = (v) => Math.max(0, Math.min(1, v));

export class Walk {
  constructor(way, score, told) {
    Object.assign(this, { way, score, told });
    let began = 0;
    this.legs = way.legs.map((l, i) => {
      const from = way.legs[Math.max(0, i - 1)].to, leg = { ...l, from, begins: began, ends: (began += l.takes) }, dx = l.to[0] - from[0], dz = l.to[2] - from[2], flat = Math.hypot(dx, dz);
      return Object.assign(leg, { long: Math.hypot(flat, l.to[1] - from[1]), face: l.way ? this.unit(l.way) : flat > 0.2 ? [dx / flat, 0, dz / flat] : null });
    });
    this.legs.forEach((l, i) => (l.face ??= this.legs.slice(0, i).reverse().find((p) => p.face)?.face ?? this.legs.find((p) => p.face).face));
    this.long = began;
  }

  unit([x, , z]) {
    const n = Math.hypot(x, z);
    return [x / n, 0, z / n];
  }

  leg(name) {
    const l = this.legs.find((g) => g.name === name);
    if (!l) throw new Error(`no leg called ${name}`);
    return l;
  }

  legAt(t) {
    return this.legs.find((l) => t < l.ends) ?? this.legs.at(-1);
  }

  earAt(t) {
    const l = this.legAt(t), s = l.takes ? clamp((t - l.begins) / l.takes) : 1;
    return l.from.map((v, i) => v + (l.to[i] - v) * s);
  }

  faceAt(t) {
    const l = this.legAt(t), before = this.legs[Math.max(0, this.legs.indexOf(l) - 1)].face, s = soft(clamp((t - l.begins) / 1.2)), x = before[0] + (l.face[0] - before[0]) * s, z = before[2] + (l.face[2] - before[2]) * s;
    return Math.hypot(x, z) < 0.05 ? l.face : this.unit([x, 0, z]);
  }

  under(t) {
    return this.earAt(t)[1] < 0.02 && this.legAt(t).how === 'dive' ? 1 : 0;
  }

  comes(name, t) {
    const all = this.told.comes[name], k = t / this.told.often, i = Math.min(all.length - 1, Math.floor(k)), one = all[i], two = all[Math.min(all.length - 1, i + 1)], a = one ?? two, b = two ?? one;
    if (!a) return null;
    const f = k - i, c = a.map((v, n) => v + (b[n] - v) * f);
    return { metres: c[0], dull: c[1], db: c[2], from: [c[3], c[4], c[5]], corners: a[6] };
  }

  aside(dir, t) {
    const f = this.faceAt(t);
    return [dir[0] * f[2] - dir[2] * f[0], dir[1], dir[0] * f[0] + dir[2] * f[2]];
  }

  rooms(t) {
    if (this.under(t)) return [];
    const ear = this.earAt(t), near = this.told.places.map((p, i) => ({ i, own: !p.from, d: Math.hypot(p.ear[0] - ear[0], p.ear[1] - ear[1], p.ear[2] - ear[2]) })).filter((p) => p.own).sort((a, b) => a.d - b.d).slice(0, 2), w = near.map((p) => 1 / (0.15 + p.d) ** 3), all = w[0] + w[1];
    return near.map((p, k) => ({ i: p.i, share: Math.sqrt(w[k] / all) })).filter((p) => p.share > 0.08);
  }

  inHall(t) {
    return this.rooms(t).filter((r) => /ledge|before the hall/.test(this.told.places[r.i].name)).reduce((n, r) => n + r.share * r.share * (this.told.places[r.i].name === 'ledge' ? 1 : 0.35), 0);
  }

  hushAt(t) {
    const h = this.score.hush, l = this.leg(h.in), from = l.begins + h.from, to = l.begins + h.to;
    if (t < from) return 1;
    if (t < to) return h.least + (1 - h.least) * Math.exp(-(t - from) / 0.35);
    return h.least + (1 - h.least) * soft(clamp((t - to) / 6));
  }

  airAt(t) {
    const l = this.legAt(t);
    if (!/crack/.test(l.name) && l.name !== 'the second asking') return null;
    const since = t - this.leg(this.score.airFrom).begins - 1, clock = ((since % 11) + 11) % 11 + 11 * Math.floor(since / 11) + 1100, fast = 4.6 * CaveAir$.Breath(clock), dir = this.unit([this.leg('the crack').to[0] + 1.85, 0, this.leg('the crack').to[2] - 86.5]), along = CaveAir$.Along(clock), at = dir.map((v) => v * along), off = Math.hypot(at[0], at[2], 0.8);
    return { loud: (CaveAir$.Loud(fast) + 0.15) * (0.12 + CaveAir$.ShowsAlong(clock)), hz: CaveAir$.Hz(fast, 0.72), from: this.aside([at[0] / off, 0, at[2] / off], t) };
  }

  body() {
    const all = [];
    let gone = 0, step = 0, breath = 1.2, k = 0;
    for (const l of this.legs) {
      const b = Bodies[l.how];
      if (b.stride) {
        const each = (b.stride / l.long) * l.takes;
        for (let at = l.begins + Math.max(0, (1 - gone) * each); at < l.ends; at += each * (0.94 + 0.12 * luck(step, 3, 31))) {
          step++;
          const loud = 0.75 + 0.35 * luck(step, 1, 31), side = step & 1 ? 0.35 : -0.35;
          all.push({ t: at, clip: b.clip, loud: b.loud * loud, side, rate: 0.93 + 0.14 * luck(step, 2, 31), dull: b.dull ?? 0, n: step });
          if (b.cloth) all.push({ t: at + each * 0.45, clip: 'cloth', loud: b.cloth * loud, side: -side, rate: 0.85 + 0.2 * luck(step, 4, 31), dull: 0, n: step });
          if (b.foot) all.push({ t: at + each * 0.3, clip: 'step', loud: b.foot * loud, side, rate: 0.9 + 0.1 * luck(step, 5, 31), dull: 0.35, n: step });
          gone = (l.ends - at) / each;
        }
        gone = clamp(gone);
      }
      for (; breath < l.ends; ) {
        const now = Bodies[this.legAt(breath).how], long = now.breath;
        if (!long) {
          breath = this.legAt(breath).ends + (this.legAt(breath).how === 'dive' ? 0.25 : 0.1);
          continue;
        }
        const loud = now.breathLoud ?? now.loud, each = long * (0.92 + 0.16 * luck(k, 1, 33));
        if (breath + each * 0.4 < this.long) {
          all.push({ t: breath, clip: 'breath-in', loud: loud * 0.7, side: 0, rate: 0.95 + 0.08 * luck(k, 2, 33), dull: 0, n: k, mouth: true });
          if (Bodies[this.legAt(breath + each * 0.42).how].breath) all.push({ t: breath + each * 0.42, clip: 'breath-out', loud, side: 0, rate: 0.92 + 0.08 * luck(k, 3, 33), dull: 0, n: k + 1, mouth: true });
        }
        breath += each;
        k++;
      }
      if (l.how === 'dive') {
        const before = this.legs[this.legs.indexOf(l) - 1].how, after = this.legs[this.legs.indexOf(l) + 1].how;
        if (before !== 'dive') all.push({ t: l.begins + 0.2, clip: 'submerge', loud: 0.3, side: 0, rate: 0.9, dull: 0.1, n: k }, { t: l.begins - 1.3, clip: 'breath-in', loud: before === 'pocket' ? 0.1 : 0.18, side: 0, rate: 0.95, dull: 0, n: 2, mouth: true });
        else if (after === 'dive') for (let at = l.begins + 0.6; at < l.ends - 0.4; at += 1.55) all.push({ t: at, clip: 'wade', loud: 0.16, side: at % 3.1 < 1.55 ? 0.8 : -0.8, rate: 0.62, under: true, dull: 0.85, n: Math.round(at) });
        else all.push({ t: l.ends - 0.35, clip: 'emerge', loud: after === 'pocket' ? 0.13 : 0.24, side: 0, rate: 1, dull: 0, n: k });
      }
    }
    return all.filter((s) => s.t >= 0).sort((a, b) => a.t - b.t);
  }

  strokes() {
    const all = [], drops = this.score.drops.map((d) => Object.assign({ x: 0, y: 0, z: 0 }, d));
    for (const s of CaveAir$.Drips(drops, 0, this.long)) {
      const d = drops[s.drop];
      all.push({ t: s.at, kind: 'at', from: d.at, clip: d.water ? 'plop' : 'drop', loud: d.level * s.loud, rate: 0.88 + 0.24 * luck(s.drop, 5, 35), n: s.drop });
    }
    for (const s of this.score.strokes) {
      const t = this.leg(s.in).begins + s.at;
      if (s.kind === 'pebble') {
        const falls = [['stone 1', 5.9, 'pebble', 2.2], ['stone 2', 16.9, 'pebble', 5], ['stone 3', 37.9, 'plop', 12]];
        all.push({ t, kind: 'body', clip: 'pebble', loud: 0.1, side: 0.2, rate: 1.1, dull: 0, n: Math.round(t) });
        for (const [from, metres, clip, loud] of falls) all.push({ t: t + CaveAir$.Falls(metres), kind: 'at', from, clip, loud, rate: 0.9, n: Math.round(t + metres) });
      } else if (s.kind === 'step') all.push({ t, kind: 'body', clip: 'step', loud: 0.42 * s.level, side: 0.3, rate: 0.95, dull: 0, n: 1 });
      else all.push({ t, kind: s.kind, from: s.from, clip: s.clip, loud: s.level, rate: 1, n: s.take });
    }
    for (const a of this.asks()) for (const [late, loud] of [[0, a.in === 'the first asking' ? 0.13 : 0.24], [0.36, a.in === 'the first asking' ? 0.11 : 0.2]]) all.push({ t: a.t + late, kind: 'body', clip: 'pat', loud, side: 0.6, rate: 1, dull: 0, n: late ? 1 : 0 });
    return all.sort((a, b) => a.t - b.t);
  }

  asks() {
    return this.score.asks.map((a) => ({ ...a, t: this.leg(a.in).begins + a.at, until: this.leg(a.in).ends }));
  }
}
