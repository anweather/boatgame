// What is heard on the way in, made here by sums but for the rills and the people of the town at the end (the dark by ear's stream and the hollow's own market, recordings in the public domain): one's own breath and steps, cloth on rock, the sea behind, drops each at its own place, the rill, the flame, air in a crack, and at the end people; with the length of the echo taken from the size of the place. Nothing sudden, nothing that rings.
import { answers } from './sounds.js';

const Places = [
  { at: [-6, 0, -1], kind: 'sea', loud: 0.5, near: 5, far: 46 }, { at: [118, 9.2, 63], kind: 'rill', loud: 0.12, near: 2, far: 13 }, { at: [137.5, 3, 58], kind: 'rill', loud: 0.3, near: 2, far: 24 },
  { at: [186, 1, 75], kind: 'rill', loud: 0.1, near: 2, far: 14 }, { at: [221, 0.8, 76], kind: 'rill', loud: 0.2, near: 2, far: 17 }, { at: [241, 1, 64], kind: 'rill', loud: 0.18, near: 2, far: 15 }, { at: [254, 0.6, 57], kind: 'rill', loud: 0.3, near: 1.5, far: 15 },
  { at: [330, 8, 50], kind: 'town', loud: 0.55, near: 14, far: 62 },
];
const Drops = [[54, 1, 0.6, 3.1], [46, 0, 2, 4.7], [98, 9, 52, 6.3], [146, 2, 62, 5.1], [171, 1, 79, 7.7], [186, 1, 62, 9.1], [196, 1, 90, 11.3], [214, 1, 85, 5.9], [244, 0.1, 150, 3.7], [249, 0.1, 154, 5.3], [181, 10, 158, 8.3], [205, 5, 113, 7.1], [252, 1, 56, 4.3]];

const Recorded = { rill: { file: 'clip-stream.json', loop: [0.15, 20], pace: 1 }, town: { file: 'clip-market.json', loop: [0.15, 26], pace: 0.94 } }, facing = ([x, y, z]) => [x, y, -z];

export class Heard {
  constructor(context, rooms) {
    const c = context;
    Object.assign(this, { c, walked: 0, next: Drops.map((d, i) => c.currentTime + 1 + i * 0.7), breathAt: 0 });
    this.all = c.createGain();
    this.all.gain.value = 1.6;
    this.dull = c.createBiquadFilter();
    this.dull.frequency.value = 18000;
    this.dry = c.createGain();
    this.dry.connect(this.dull).connect(this.all).connect(c.destination);
    this.clips = Object.fromEntries(Object.entries(Recorded).map(([kind, { file }]) => [kind, this.fetched(file)]));
    this.ready = Promise.all(Object.values(this.clips));
    this.wets = rooms.map((room) => {
      const v = c.createConvolver(), g = c.createGain();
      v.normalize = false;
      v.buffer = answers(c, room);
      g.gain.value = 0;
      g.connect(v);
      return Object.assign(g, { ear: room.ear, turns: v, rings: v.buffer.duration + 3, plugged: false, wanted: 0 });
    });
    this.noise = this.brown(23);
    this.places = Places.map((p) => {
      const pan = c.createPanner(), g = this.runs(p.kind);
      Object.assign(pan, { panningModel: 'equalpower', distanceModel: 'linear', refDistance: p.near, maxDistance: p.far, rolloffFactor: 1 });
      [pan.positionX.value, pan.positionY.value, pan.positionZ.value] = facing(p.at);
      g.gain.value = p.loud;
      g.connect(pan).connect(this.dry);
      return { ...p, g };
    });
    this.fire = this.runs('fire');
    this.fire.gain.value = 0;
    this.fire.connect(this.dry);
    this.wind = this.runs('wind');
    this.wind.gain.value = 0;
    this.wind.connect(this.dry);
  }

  async fetched(file) {
    const text = await (await fetch(file)).json();
    return this.c.decodeAudioData(Uint8Array.from(atob(text), (s) => s.charCodeAt(0)).buffer);
  }

  plays(kind) {
    const out = this.c.createGain(), { loop: [from, long], pace } = Recorded[kind];
    this.clips[kind].then((buffer) => {
      const s = this.c.createBufferSource();
      Object.assign(s, { buffer, loop: true, loopStart: from, loopEnd: from + long });
      s.playbackRate.value = pace;
      s.connect(out);
      s.start(0, from + Math.random() * long);
    });
    return out;
  }

  plugs(g, share, now) {
    if (share > 0) g.wanted = now;
    const wants = share > 0 || (g.plugged && now - g.wanted < g.rings);
    if (wants === g.plugged) return;
    g.plugged = wants;
    if (wants) {
      this.dry.connect(g);
      g.turns.connect(this.dull);
    } else {
      this.dry.disconnect(g);
      g.turns.disconnect();
    }
  }

  brown(long) {
    const c = this.c, n = c.sampleRate * long, b = c.createBuffer(1, n, c.sampleRate), d = b.getChannelData(0);
    for (let i = 0; i < n; i++) d[i] = Math.random() * 2 - 1;
    return b;
  }

  runs(kind) {
    if (Recorded[kind]) return this.plays(kind);
    const c = this.c, s = c.createBufferSource(), f = c.createBiquadFilter(), sway = c.createGain(), out = c.createGain();
    s.buffer = this.noise;
    s.loop = true;
    [f.type, f.frequency.value, f.Q.value] = { sea: ['lowpass', 420, 0.3], fire: ['bandpass', 520, 0.5], wind: ['bandpass', 240, 2.2] }[kind];
    for (const [rate, much] of { sea: [[0.11, 0.55]], fire: [[7.3, 0.3], [11.9, 0.3]], wind: [[0.17, 0.4], [0.31, 0.2]] }[kind]) {
      const o = c.createOscillator(), g = c.createGain();
      o.frequency.value = rate;
      g.gain.value = much;
      o.connect(g).connect(sway.gain);
      o.start();
    }
    sway.gain.value = 0.5;
    s.connect(f).connect(sway).connect(out);
    s.start(0, Math.random() * 5);
    return out;
  }

  puff(long, frequency, q, loud, at = null, type = 'bandpass', slow = 0.01) {
    const c = this.c, now = c.currentTime, s = c.createBufferSource(), f = c.createBiquadFilter(), g = c.createGain();
    s.buffer = this.noise;
    f.type = type;
    f.frequency.value = frequency;
    f.Q.value = q;
    g.gain.setValueAtTime(0, now);
    g.gain.linearRampToValueAtTime(loud, now + slow);
    g.gain.exponentialRampToValueAtTime(0.0001, now + long);
    s.connect(f).connect(g);
    let to = g;
    if (at) {
      to = c.createPanner();
      Object.assign(to, { panningModel: 'equalpower', distanceModel: 'inverse', refDistance: 1.6, rolloffFactor: 1.1 });
      [to.positionX.value, to.positionY.value, to.positionZ.value] = facing(at);
      g.connect(to);
    }
    to.connect(this.dry);
    s.start(now, Math.random() * 5, long + 0.05);
    s.onended = () => to.disconnect();
  }

  knock(at, loud, dull) {
    this.puff(0.05 + 0.05 * dull, 1500 / (0.6 + dull), 2.4, 0.9 * loud, at, 'bandpass', 0.001);
    this.puff(0.03, 2600 / dull, 1.1, 0.35 * loud, at, 'bandpass', 0.001);
  }

  draws() {
    this.puff(0.9, 1100, 0.7, 0.16, null, 'bandpass', 0.45);
  }

  quiet(is) {
    this.all.gain.setTargetAtTime(is ? 0 : 1.6, this.c.currentTime, 0.6);
  }

  step(dt, { eye, way, body, room, water, torch, air, doing }) {
    const c = this.c, l = c.listener, now = c.currentTime;
    if (l.positionX) {
      [l.positionX.value, l.positionY.value, l.positionZ.value] = facing(eye);
      [l.forwardX.value, l.forwardY.value, l.forwardZ.value] = facing(way);
    } else l.setPosition(...facing(eye));
    const near = this.wets.map((g) => 1 / (2 + Math.hypot(...g.ear.map((v, i) => (v - eye[i]) * (i === 1 ? 2 : 1)))) ** 4), all = near.reduce((a, b) => a + b, 1e-9);
    this.wets.forEach((g, i) => {
      const share = near[i] / all > 0.08 ? near[i] / all : 0;
      this.plugs(g, share, now);
      g.gain.setTargetAtTime(share, now, 0.35);
    });
    this.dull.frequency.setTargetAtTime(body.under ? 320 : 18000, now, 0.08);
    this.fire.gain.setTargetAtTime(torch > 0 ? 0.035 : 0, now, 0.3);
    this.wind.gain.setTargetAtTime(Math.min(0.14, air * 0.07), now, 0.8);
    Drops.forEach(([x, y, z, beat], i) => {
      if (now < this.next[i]) return;
      this.next[i] = now + beat * (0.85 + 0.3 * Math.random());
      if (Math.hypot(x - eye[0], z - eye[2]) < 42) this.puff(0.09, 620 + (i % 4) * 130, 5, 0.5, [x, y, z], 'bandpass', 0.002);
    });
    if (body.gone + body.climbed * 1.6 - this.walked > (doing === 'climb' ? 0.72 : body.high < 1.1 ? 0.42 : 0.68)) {
      this.walked = body.gone + body.climbed * 1.6;
      if (doing === 'swim') this.puff(0.5, 380, 0.6, 0.09, null, 'bandpass', 0.12);
      else if (water > 0.05) this.puff(0.28, 520, 0.6, 0.2, null, 'bandpass', 0.03);
      else if (body.high < 1.1 || body.turned > 0.3 || doing === 'climb') this.puff(0.42, 900, 0.5, 0.075, null, 'bandpass', 0.14);
      else this.puff(0.11, 210 + Math.random() * 90, 0.9, 0.34);
    }
    const tight = Math.max(body.turned, body.high < 0.9 ? 0.8 : 0, doing === 'climb' ? 0.7 : 0, body.breath < 24 ? 1 : 0);
    if (!body.under && now > this.breathAt) {
      this.out = !this.out;
      const long = 1.9 - tight * 0.75;
      this.breathAt = now + long;
      this.puff(long * 0.9, this.out ? 520 : 880, 0.9, 0.018 + tight * 0.05, null, 'bandpass', long * 0.35);
    }
  }
}
