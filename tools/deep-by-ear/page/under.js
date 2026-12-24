// The city under the sea as an ear in the water has it (brief 336), one graph for the listening page, the deep's own page and a measuring run with no ears: everything in the water goes through one narrow, dulled way, everything in a bell of air through the room the bell is and through two ears that the water runs out of one after the other. Every level follows from the place alone (DeepHearing, the game's sums); nothing is made softer because something else is heard.
import { DeepHearing$ as H, Seeded$ } from './hearing.js';

const db = (v) => 10 ** (v / 20), luck = (i, k) => Seeded$.Unit_Int32_Int32_Int32(33602, i, k);
export const Loud = { body: 0.14, swell: 0.45, laps: 0.4, crackle: 0.8, rush: 0.5, runs: 0.2, rain: 0.5, sea: 0.85, pool: 0.045, heart: 0.42, bubbles: 0.5, crunch: 0.55, hull: 0.5, chain: 0.42, whale: 0.09, hum: 0.4, snap: 1.4, plop: 0.42, drop: 0.4, voices: 1.15, breath: 0.42, gasp: 0.36, shuts: 0.62, opens: 0.4 };

export async function brought(context, at = '') {
  const j = async (f) => (await fetch(`${at}${f}`)).json(), { parts, clips } = await j('clips.json'), texts = Object.assign({}, ...(await Promise.all(Array.from({ length: parts }, (_, k) => j(`clips-${k}.json`))))), buffers = {};
  await Promise.all(Object.keys(texts).map(async (n) => (buffers[n] = await context.decodeAudioData(Uint8Array.from(atob(texts[n]), (c) => c.charCodeAt(0)).buffer))));
  return { clips, buffers };
}

export class Under {
  constructor(context, { clips, buffers }) {
    Object.assign(this, { c: context, clips, buffers, next: {}, n: {}, hums: new Map(), dry: undefined, since: 0 });
    this.all = this.gain(1);
    this.all.connect(context.destination);
    this.wet = this.gain(1);
    this.skin = this.low(16000);
    this.wetLoud = this.gain(1);
    this.narrows(this.wet, this.under()).connect(this.skin).connect(this.wetLoud).connect(this.all);
    this.air = this.gain(1);
    const parts = context.createChannelSplitter(2), again = context.createChannelMerger(2);
    this.ears = [this.low(H.EarShutHz), this.low(H.EarShutHz)];
    this.airLoud = this.gain(0);
    this.air.channelCountMode = 'explicit';
    this.air.connect(parts);
    this.ears.forEach((e, i) => (parts.connect(e, i), e.connect(again, 0, i)));
    again.connect(this.airLoud).connect(this.all);
    this.rooms = Object.fromEntries([['grotto', this.wet], ['bell-upper', this.air], ['bell-lower', this.air]].map(([n, to]) => [n, this.room(n, to)]));
    this.loops = {
      body: this.loop('body', this.wet, 0, H.BodyHz(0)), swell: this.loop('swell', this.wet, 3), laps: this.loop('laps', this.wet, 1, 1300), rush: this.loop('rush', this.wet, 0, 900), runs: this.loop('runs', this.wet, 2), rain: this.loop('rain', this.wet, 0, 4000),
      crackle: this.loop('crackle', this.wet, 0, 6000, -H.Sides), crackle2: this.loop('crackle', this.wet, 17, 6000, H.Sides), sea: this.loop('laps', this.air, 6), rains: this.loop('rain', this.air, 5, 7000), pool: this.loop('pool', this.air, 0),
    };
  }

  under() {
    const f = this.c.createBiquadFilter();
    f.type = 'highpass';
    f.frequency.value = 38;
    return f;
  }

  narrows(from, to) {
    const parts = this.c.createChannelSplitter(2), again = this.c.createChannelMerger(2);
    Object.assign(from, { channelCount: 2, channelCountMode: 'explicit' });
    from.connect(parts);
    for (const i of [0, 1]) for (const o of [0, 1]) {
      const g = this.gain(i === o ? 0.72 : 0.28);
      parts.connect(g, i);
      g.connect(again, 0, o);
    }
    again.connect(to);
    return to;
  }

  gain(v) {
    const g = this.c.createGain();
    g.gain.value = v;
    return g;
  }

  low(hz) {
    const f = this.c.createBiquadFilter();
    f.type = 'lowpass';
    f.Q.value = 0.5;
    f.frequency.value = hz;
    return f;
  }

  room(name, to) {
    const send = this.gain(name === 'grotto' ? 0 : 1), turns = this.c.createConvolver();
    turns.normalize = false;
    turns.buffer = this.buffers[name];
    send.connect(turns).connect(to);
    return send;
  }

  loop(name, to, from, hz = 0, side = 0) {
    const s = this.c.createBufferSource(), g = this.gain(0), [at, long] = this.clips[name].loop, f = hz ? this.low(hz) : null;
    Object.assign(s, { buffer: this.buffers[name], loop: true, loopStart: at, loopEnd: at + long });
    let end = s;
    if (f) end = end.connect(f);
    end = end.connect(g);
    if (side) end = end.connect(this.side(side));
    end.connect(to);
    s.start(0, at + (from % long));
    return { g: g.gain, hz: f?.frequency };
  }

  side(v) {
    const p = this.c.createStereoPanner();
    p.pan.value = Math.max(-1, Math.min(1, v));
    return p;
  }

  once(name, t, loud, { side = 0, rate = 1, hz = 0, to = this.wet, take = null, send = null, gone = 0 } = {}) {
    if (loud < 0.0004) return null;
    const n = take ?? (this.n[name] = (this.n[name] ?? -1) + 1), takes = this.clips[name].takes, [at, long] = takes[n % takes.length], s = this.c.createBufferSource(), g = this.gain(loud);
    s.buffer = this.buffers[name];
    s.playbackRate.value = rate;
    let end = s;
    const f = hz ? this.low(hz) : null;
    if (f) end = end.connect(f);
    end = end.connect(g);
    if (side) end = end.connect(this.side(side));
    end.connect(to);
    if (send) end.connect(send);
    s.start(Math.max(0, t), at + gone, Math.max(0.01, long - gone));
    return { g: g.gain, hz: f?.frequency, ends: t + (long - gone) / rate, s };
  }

  every(what, t, apart, does) {
    this.next[what] ??= t;
    if (this.next[what] < t - 2) this.next[what] = t;
    while (this.next[what] <= t + 0.15) {
      const k = (this.n[`${what}#`] = (this.n[`${what}#`] ?? -1) + 1), at = this.next[what];
      this.next[what] += apart(k);
      does(at, k);
    }
  }

  crosses(t, p) {
    const was = this.dry;
    this.dry = p.dry ?? null;
    this.since = t;
    this.next.breath = t + 3.1;
    this.n['breath#'] = -1;
    this.next.bubbles = t + 3.4;
    this.next.drip = t + 1.2;
    const quick = (a, v, tau) => (a.cancelScheduledValues(t), a.setTargetAtTime(v, t, tau));
    if (this.dry) {
      quick(this.wetLoud.gain, this.dry === 'open' ? 0 : db(H.SkinDb), 0.018);
      quick(this.skin.frequency, H.SkinHz, 0.02);
      quick(this.airLoud.gain, 1, 0.012);
      const swapped = this.dry === 'lower';
      this.ears.forEach((e, i) => {
        const second = (i === 1) !== swapped;
        e.frequency.cancelScheduledValues(t);
        e.frequency.setValueAtTime(was === undefined ? H.EarOpenHz : H.EarShutHz, t);
        if (was !== undefined) e.frequency.setTargetAtTime(H.EarOpenHz, t + (second ? H.SecondEar : H.FirstEar), H.EarSwallows);
      });
      if (was === undefined) return;
      const send = this.rooms[`bell-${this.dry}`] ?? null;
      this.once('opens', t - 0.02, Loud.opens, { to: this.air, send, take: 0, gone: 0.16 });
      this.once('breath-out', t + 0.14, Loud.breath * 1.15, { to: this.air, send, take: 0, rate: 1.35 });
      if (this.dry !== 'open') for (let k = 0; k < 7; k++) this.once('heart', t + 0.25 + 0.6 * k, Loud.heart * 0.55 * (1 - k / 7), { to: this.all });
      this.once('gasp', t + 1.05, Loud.gasp, { to: this.air, send, take: 0, rate: 1.08 });
    } else {
      quick(this.wetLoud.gain, 1, 0.03);
      quick(this.airLoud.gain, 0, 0.02);
      this.skin.frequency.cancelScheduledValues(t);
      this.skin.frequency.setTargetAtTime(9000, t, 0.03);
      if (was === undefined) return;
      const shut = this.once('shuts', t, Loud.shuts, { hz: 1500, gone: 0.04, take: this.n.shut = (this.n.shut ?? -1) + 1 });
      shut.g.setTargetAtTime(0, t + 0.28, 0.16);
      this.once('bubbles', t + 0.55, Loud.bubbles * 0.9, { hz: 1700, side: 0.1 });
      this.once('bubbles', t + 1.35, Loud.bubbles * 0.5, { hz: 1300, side: -0.12 });
    }
  }

  step(t, p) {
    if (this.dry === undefined || (p.dry ?? null) !== this.dry) this.crosses(t, p);
    const d = Math.max(0, p.depth), hour = p.hour ?? 12, reef = p.reef ?? 0, L = this.loops, wet = !this.dry, sure = (x, v, tau = 0.25) => x.setTargetAtTime(v, t, tau);
    sure(L.body.g, Loud.body * H.Body(d));
    sure(L.body.hz, H.BodyHz(d));
    sure(L.swell.g, Loud.swell * H.Swell(d) * (p.sea ?? 1));
    sure(L.laps.g, Loud.laps * H.Laps(d) * (p.sea ?? 1));
    const crackles = Loud.crackle * H.Crackle(d, hour, reef);
    for (const c of [L.crackle, L.crackle2]) (sure(c.g, crackles), sure(c.hz, H.CrackleHz(d, reef)));
    sure(L.rush.g, Loud.rush * (p.run ?? 0) ** 1.3);
    sure(L.rush.hz, 260 + 900 * (p.run ?? 0));
    sure(L.runs.g, Loud.runs * (p.run ?? 0) ** 2);
    sure(L.rain.g, Loud.rain * H.Rain(d) * (p.rain ?? 0));
    sure(L.rain.hz, H.RainHz(d));
    sure(L.sea.g, this.dry === 'open' ? Loud.sea : 0);
    sure(L.rains.g, this.dry === 'open' ? Loud.rain * 0.7 * (p.rain ?? 0) : 0);
    sure(L.pool.g, this.dry && this.dry !== 'open' ? Loud.pool : 0);
    sure(this.rooms.grotto.gain, p.grotto ?? 0);
    if (wet) {
      const heart = Loud.heart * H.Heart(d) * (0.4 + 0.6 * Math.exp(-Math.max(0, t - this.since - 60) / 25)) * (1 - 0.8 * (p.humming ?? 0)) + Loud.heart * 1.5 * (p.last ?? 0);
      if (heart > 0.004) this.every('heart', t, () => H.HeartApart(d) * (1 - 0.45 * (p.last ?? 0)), (at) => this.once('heart', at, heart));
      if (p.still) this.next.bubbles = t + 1.5;
      this.every('bubbles', t, (k) => 13 + 9 * luck(k, 1), (at, k) => this.once('bubbles', at, Loud.bubbles * (0.26 + 0.14 * luck(k, 2)), { rate: H.BubblePitch(d) * (0.75 + 0.5 * luck(k, 13)), hz: 800 + 900 * luck(k, 14), side: 0.4 * luck(k, 3) - 0.2 }));
    } else this.breathes(t);
    if (wet && crackles > 0.03) this.every('snap', t, (k) => 0.7 + 5.5 * luck(k, 15) ** 2, (at, k) => this.once('snap', at, Loud.snap * crackles * (0.3 + 0.7 * luck(k, 16) ** 2), { hz: H.CrackleHz(d, reef), side: 2 * H.Sides * (luck(k, 17) - 0.5) }));
    if (p.pens) {
      const loud = Loud.crunch * H.Near(p.pens.metres, 9);
      this.every('crunch', t, (k) => (k % 3 ? 0.42 + 0.3 * luck(k, 4) : 1.1 + 1.9 * luck(k, 4)), (at, k) => this.once('crunch', at, loud * (0.5 + 0.5 * luck(k, 5)), { hz: 700 + 2000 * Math.exp(-p.pens.metres / 25), side: H.Sides * (p.pens.side + luck(k, 6) - 0.5) }));
    }
    if (p.hull) this.every('hull', t, (k) => 1.3 + 2.6 * luck(k, 7), (at, k) => this.once('hull', at, Loud.hull * p.hull * (0.4 + 0.6 * luck(k, 8)), { hz: 900 }));
    for (const [key, h] of this.hums) if (h.ends < t) this.hums.delete(key);
    for (const h of p.hums ?? []) this.humming(t, h);
  }

  breathes(t) {
    const send = this.rooms[`bell-${this.dry}`] ?? null, calm = Math.min(1, (t - this.since) / 14);
    this.every('breath', t, () => 2.5 + 1.7 * calm, (at, k) => this.once(k % 2 ? 'breath-in' : 'breath-out', at, Loud.breath * (0.8 - 0.5 * calm), { to: this.air, send, side: 0.04 }));
    if (send) this.every('drip', t, (k) => 0.7 + 2.4 * luck(k, 9) ** 1.6, (at, k) => {
      const into = luck(k, 10) < 0.62;
      this.once(into ? 'plop' : 'drop', at, (into ? Loud.plop : Loud.drop) * (0.25 + 0.75 * luck(k, 11) ** 2), { to: this.air, send, side: 0.9 * luck(k, 12) - 0.45 });
    });
  }

  humming(t, { key, clip, metres = 6, side = 0, reach = 7, loud = 1, gone = 0 }) {
    const v = Loud.hum * loud * H.Hum(metres, reach), hz = H.HumHz(metres);
    let h = this.hums.get(key);
    if (!h) {
      h = this.once(clip, t, Math.max(0.001, v), { hz, take: 0, side: side * H.Sides, gone: gone > 0.3 ? gone : 0 });
      h.s.connect((h.send = this.gain(2.4 * v))).connect(this.rooms.grotto);
      this.hums.set(key, h);
      return;
    }
    h.g.setTargetAtTime(v, t, 0.3);
    h.send.gain.setTargetAtTime(2.4 * v, t, 0.3);
    h.hz.setTargetAtTime(hz, t, 0.3);
  }

  says(t, clip, take, side, loud = 1) {
    const send = this.rooms[`bell-${this.dry}`] ?? this.air;
    this.once(clip, t, Loud.voices * loud, { to: this.air, send, side: side * 0.5, take });
  }

  stop(t = this.c.currentTime) {
    this.all.gain.setTargetAtTime(0, t, 0.25);
    setTimeout(() => this.all.disconnect(), 1800);
  }
}
