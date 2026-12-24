// The way in made audible: every room's answer built from the rock's own returns (CaveAnswer, the game's sums), every sound sent dry through the rooms where the ears are, what comes round corners heard from the corner it comes by, and the water closing over all of it in the dives. One graph for the listener's ears and for a measuring run with no ears (an offline context); nothing in it makes one sound softer because another is heard.
import { CaveAnswer$, CaveEcho$, CaveHeard$, Muffle$ } from './hearing.js';

const Tick = 0.25, Kinds = ['left', 'right'], Seat = { 'smithy': 'smithy heard', 'boats': 'boats heard', 'market': 'market heard', 'quay': 'boats heard', 'terraces': 'market heard' };
const db = (v) => 10 ** (v / 20);

export function heardOf(place) {
  const bins = place.left[0].length / 2, made = CaveHeard$.make(bins);
  for (const side of Kinds) place[side].forEach((text, b) => {
    for (let k = 0; k < bins; k++) made[side][b][k] = 10 ** ((parseInt(text.slice(k * 2, k * 2 + 2), 16) / 2 - 105) / 10);
  });
  return Object.assign(made, { hollow: place.hollow, wall: place.wall, open: place.open, lost: place.lost, singsHz: place.singsHz, singsSeconds: place.singsSeconds });
}

export function answers(context, place) {
  const heard = heardOf(place), sides = [CaveAnswer$.Samples(heard, false, context.sampleRate), CaveAnswer$.Samples(heard, true, context.sampleRate)], b = context.createBuffer(2, sides[0].length, context.sampleRate);
  sides.forEach((s, c) => b.getChannelData(c).set(s));
  return b;
}

export async function brought(context, texts, name) {
  return context.decodeAudioData(Uint8Array.from(atob(texts[name]), (c) => c.charCodeAt(0)).buffer);
}

export class Dark {
  constructor(context, walk, clips, buffers, rooms) {
    Object.assign(this, { context, walk, clips, buffers, rooms, laid: 0, zero: 0, begun: false, loops: new Map(), ended: false });
    const c = context, gain = (v) => ((g) => ((g.gain.value = v), g))(c.createGain());
    this.gain = gain;
    this.all = gain(1);
    this.all.connect(c.destination);
    this.air = c.createBiquadFilter();
    this.air.type = 'lowpass';
    this.air.Q.value = 0.5;
    this.air.frequency.value = 16000;
    this.airLoud = gain(1);
    this.air.connect(this.airLoud).connect(this.all);
    this.send = gain(1);
    this.seats = walk.told.places.map((p, i) => {
      const gate = gain(0), turns = c.createConvolver();
      turns.normalize = false;
      turns.buffer = rooms[i];
      gate.connect(turns).connect(this.air);
      if (!p.from) this.send.connect(gate);
      return { gate, name: p.name, from: p.from };
    });
    this.list = [...walk.body().map((s) => ({ ...s, kind: 'body' })), ...walk.strokes()].sort((a, b) => a.t - b.t);
    this.next = 0;
  }

  begin(at, from = 0) {
    this.zero = at - from;
    this.laid = from;
    this.begun = true;
    this.next = this.list.findIndex((s) => s.t >= from);
    if (this.next < 0) this.next = this.list.length;
    this.under = this.noise('under');
    this.hiss = this.hissing(at);
  }

  now() {
    return this.context.currentTime - this.zero;
  }

  panned(dir) {
    const p = this.context.createPanner();
    p.panningModel = 'HRTF';
    p.rolloffFactor = 0;
    this.put(p, dir);
    return p;
  }

  put(p, [x, y, z]) {
    p.positionX.value = x;
    p.positionY.value = y;
    p.positionZ.value = -z;
  }

  take(clip, n) {
    const takes = this.clips[clip].takes;
    return takes[((n % takes.length) + takes.length) % takes.length];
  }

  noise(name) {
    const s = this.context.createBufferSource(), [from, long] = this.clips[name].loop, g = this.gain(0);
    Object.assign(s, { buffer: this.buffers[name], loop: true, loopStart: from, loopEnd: from + long });
    s.connect(g).connect(this.all);
    s.start(this.zero + this.laid, from);
    return g;
  }

  hissing(at) {
    const c = this.context, n = Math.round(c.sampleRate * 3.7), b = c.createBuffer(1, n, c.sampleRate), d = b.getChannelData(0), s = c.createBufferSource(), low = c.createBiquadFilter(), high = c.createBiquadFilter(), g = this.gain(0), h = this.gain(0.9), p = this.panned([0, 0, 1]);
    for (let i = 0; i < n; i++) d[i] = CaveEcho$.Luck(i, 1, 41) * 2 - 1;
    Object.assign(s, { buffer: b, loop: true });
    low.type = high.type = 'bandpass';
    low.Q.value = 1.1;
    high.Q.value = 0.7;
    s.connect(low).connect(g);
    s.connect(high).connect(h).connect(g);
    g.connect(p).connect(this.air);
    g.connect(this.gain(0.12)).connect(this.send);
    s.start(at);
    return { low, high, g, p };
  }

  lay(until) {
    const w = this.walk, end = Math.min(until, w.long);
    for (; this.next < this.list.length && this.list[this.next].t < end; this.next++) this.stroke(this.list[this.next]);
    for (; this.laid < end; this.laid += Tick) this.turn(this.laid);
  }

  ease(p, to, t) {
    p.setTargetAtTime(to, Math.max(0, this.zero + t), 0.16);
  }

  turn(t) {
    const w = this.walk, under = w.under(t), hall = w.inHall(t), rooms = w.rooms(t), wet = w.told.places.map(() => 0);
    this.ease(this.air.frequency, under ? 330 : 16000, t);
    this.ease(this.airLoud.gain, under ? 0.25 : 1, t);
    this.ease(this.under.gain, under ? 0.24 : 0, t);
    for (const r of rooms) wet[r.i] = r.share;
    this.seats.forEach((s, i) => this.ease(s.gate.gain, s.from ? hall : wet[i], t));
    const air = w.airAt(t);
    this.ease(this.hiss.g.gain, air ? air.loud * 0.34 : 0, t);
    if (air) {
      this.ease(this.hiss.low.frequency, air.hz, t);
      this.ease(this.hiss.high.frequency, air.hz * 3.1, t);
      this.aim(this.hiss.p, air.from, t);
    }
    for (const l of w.score.loops) this.loop(l, t);
    const last = w.long - 5;
    if (t >= last && !this.ended) {
      this.ended = true;
      this.all.gain.setTargetAtTime(0, this.zero + last, 1.5);
    }
  }

  aim(p, [x, y, z], t) {
    this.ease(p.positionX, x, t);
    this.ease(p.positionY, y, t);
    this.ease(p.positionZ, -z, t);
  }

  loop(l, t) {
    const come = this.walk.comes(l.at, t), loud = come ? l.level * db(come.db) * (l.town ? this.walk.hushAt(t) : 1) : 0;
    let v = this.loops.get(l.at);
    if (!v && loud < 0.0004) return;
    if (!v) {
      const c = this.context, s = c.createBufferSource(), [from, long] = this.clips[l.clip].loop, dulls = c.createBiquadFilter(), g = this.gain(0), send = this.gain(0), p = this.panned([0, 0, 1]);
      Object.assign(s, { buffer: this.buffers[l.clip], loop: true, loopStart: from, loopEnd: from + long });
      s.playbackRate.value = l.rate ?? 1;
      dulls.type = 'lowpass';
      dulls.Q.value = 0.5;
      s.connect(dulls).connect(g).connect(p).connect(this.air);
      dulls.connect(send).connect(this.send);
      v = { dulls, g, send, p, far: null };
      if (l.town) {
        v.far = this.gain(0);
        dulls.connect(v.far).connect(this.seats.find((x) => x.name === Seat[l.at]).gate);
      }
      s.start(Math.max(0, this.zero + t), from + long * CaveEcho$.Luck(this.loops.size, 2, 43));
      this.loops.set(l.at, v);
    }
    const hall = l.town ? this.walk.inHall(t) : 0;
    this.ease(v.g.gain, loud, t);
    this.ease(v.send.gain, loud * 0.5 * (1 - hall), t);
    if (v.far) this.ease(v.far.gain, l.level * 0.06 * this.walk.hushAt(t), t);
    if (!come) return;
    this.ease(v.dulls.frequency, Muffle$.Cutoff(come.dull), t);
    this.aim(v.p, this.walk.aside(come.from, t), t);
  }

  source(clip, n, when, rate) {
    const s = this.context.createBufferSource(), [from, long] = this.take(clip, n);
    s.buffer = this.buffers[clip];
    s.playbackRate.value = rate;
    s.start(Math.max(0, when), from, long);
    return s;
  }

  dulled(dull) {
    const f = this.context.createBiquadFilter();
    f.type = 'lowpass';
    f.Q.value = 0.5;
    f.frequency.value = Muffle$.Cutoff(dull);
    return f;
  }

  stroke(s) {
    const when = this.zero + s.t;
    if (s.kind === 'body') return void this.bodied(s, when);
    const come = this.walk.comes(s.from, s.t);
    if (!come) return;
    const loud = s.loud * db(come.db);
    if (loud < 0.0003) return;
    const v = this.source(s.clip, s.n, when + come.metres / CaveEcho$.Speed, s.rate), dulls = this.dulled(come.dull), g = this.gain(loud);
    v.connect(dulls).connect(g).connect(this.panned(this.walk.aside(come.from, s.t))).connect(this.air);
    if (s.kind === 'town') {
      const far = this.gain(s.loud), own = this.source(s.clip, s.n, when, s.rate);
      own.connect(far).connect(this.seats.find((x) => x.name === Seat[s.from]).gate);
    } else g.connect(this.gain(1.2)).connect(this.send);
  }

  bodied(s, when) {
    const v = this.source(s.clip, s.n, when, s.rate), g = this.gain(s.loud), dulls = this.dulled(s.dull);
    v.connect(dulls).connect(g);
    if (s.under) return void g.connect(this.panned([s.side, 0, 0.4])).connect(this.all);
    g.connect(this.panned(s.mouth ? [0, -0.3, 0.95] : [s.side, -0.85, 0.35])).connect(this.air);
    g.connect(this.gain(s.mouth ? 0.7 : 0.6)).connect(this.send);
  }

  stop() {
    this.all.gain.setTargetAtTime(0, this.context.currentTime, 0.2);
    setTimeout(() => this.all.disconnect(), 1500);
  }
}

export function struck(context, clips, buffers, room, to, loud = 0.5) {
  const s = context.createBufferSource(), [from, long] = clips.step.takes[1], g = context.createGain(), turns = context.createConvolver();
  s.buffer = buffers.step;
  g.gain.value = loud;
  turns.normalize = false;
  turns.buffer = room;
  s.connect(g).connect(to);
  g.connect(turns).connect(to);
  s.start(context.currentTime + 0.05, from, long);
  return s;
}
