// What is heard in the hollow: drops that keep their own beat, the market's low murmur that swells with the Light, voices, children by the school, the water at the quays, the smith, one's own steps; every one sent dry through the echo the rock gives back where the ears are (rooms in told.json, by the game's CaveEcho).
import { answers } from './sounds.js';

const Drops = [[-92, 1, -6, 5.3], [-70, 1, -20, 7.9], [-46, 1, -2, 4.7], [-24, 1, -30, 9.1], [-108, 30, -66, 3.9], [-126, 14, -4, 6.7], [-3.6, 3.5, 9.4, 4.3], [13, 7.3, 53.4, 5.9], [39, 7.3, 46.6, 8.3], [28.6, 12.3, 73, 7.1], [12.6, 18.3, 96.4, 6.1], [116, 0, -92, 3.7], [129, 0, -114, 5.1], [-114, 8, 92, 7.3]];
const Voices = [[-4, 4, 36], [-60, 3, 38], [-58, 4, 57], [-16, 8, 61], [30, 13, 74], [60, 8, 6], [14, 4, 24], [-66, 3, 10], [-40, 8, 70]], School = [54, 8, 28], Market = [8, 4, 22], Quay = [-62, 1, 26], Smith = [30, 10, -46];
const hashed = (n) => {
  const x = Math.sin(n * 91.7 + 3.1) * 43758.5453;
  return x - Math.floor(x);
};

export class Ears {
  static async opened(facts) {
    const context = new (window.AudioContext ?? window.webkitAudioContext)(), clips = await (await fetch('town/clips.json')).json(), buffers = {};
    await Promise.all(Object.keys(clips).map(async (k) => {
      const text = await (await fetch(`town/clip-${k}.json`)).json();
      buffers[k] = await context.decodeAudioData(Uint8Array.from(atob(text), (c) => c.charCodeAt(0)).buffer);
    }));
    return new Ears(context, facts, clips, buffers);
  }

  constructor(context, facts, clips, buffers) {
    Object.assign(this, { context, clips, buffers, next: Drops.map((d, i) => 1 + hashed(i) * d[3]), spoke: 2, struck: 3, blow: 0, played: 1.5, stepped: 0, clock: 0 });
    const gain = (v, to) => {
      const g = context.createGain();
      g.gain.value = v;
      return g.connect(to), g;
    };
    this.gain = gain;
    this.all = gain(0.7, context.destination);
    this.rooms = facts.rooms.map((r) => {
      const turns = context.createConvolver(), gate = context.createGain();
      turns.normalize = false;
      turns.buffer = answers(context, r);
      gate.gain.value = 0;
      gate.connect(turns).connect(this.all);
      return { gate, ear: r.ear, name: r.name };
    });
    this.loops = { market: this.loop('market', Market), quay: this.loop('quay', Quay) };
  }

  out(at) {
    const c = this.context, turns = c.createPanner(), dulls = c.createBiquadFilter(), near = c.createGain();
    turns.panningModel = 'HRTF';
    turns.rolloffFactor = 0;
    dulls.type = 'lowpass';
    dulls.Q.value = 0.4;
    dulls.connect(near).connect(turns).connect(this.all);
    for (const r of this.rooms) near.connect(r.gate);
    const o = { dulls, near, turns, at };
    this.aim(o, 1);
    return o;
  }

  aim(o, loud) {
    if (!this.eye) return void (o.near.gain.value = 0);
    const d = o.at.map((v, i) => v - this.eye[i]), far = Math.hypot(...d) || 1, t = this.context.currentTime, f = this.way, ahead = d[0] * f[0] + d[2] * f[2], side = d[0] * f[2] - d[2] * f[0];
    o.near.gain.setTargetAtTime((loud * 2.2) / (2.2 + far), t, 0.08);
    o.dulls.frequency.setTargetAtTime(Math.max(420, 15000 / (1 + far / 16)), t, 0.1);
    o.turns.positionX.value = side / far;
    o.turns.positionY.value = d[1] / far;
    o.turns.positionZ.value = -ahead / far;
  }

  loop(name, at) {
    const s = this.context.createBufferSource(), o = this.out(at), [from, long] = this.clips[name].loop;
    Object.assign(s, { buffer: this.buffers[name], loop: true, loopStart: from, loopEnd: from + long });
    s.connect(o.dulls);
    s.start(0, from);
    return o;
  }

  once(name, k, at, loud, rate = 1) {
    const takes = this.clips[name].takes, [from, long] = takes[Math.floor(hashed(k) * takes.length)], s = this.context.createBufferSource(), o = this.out(at);
    s.buffer = this.buffers[name];
    s.playbackRate.value = rate;
    s.connect(o.dulls);
    this.aim(o, loud);
    s.start(0, from, long);
    s.onended = () => o.near.disconnect();
  }

  strikes(loud) {
    const c = this.context, t = c.currentTime + 0.01, o = this.out(Smith), n = c.createBuffer(1, c.sampleRate * 0.22, c.sampleRate), d = n.getChannelData(0), s = c.createBufferSource();
    for (let i = 0; i < d.length; i++) {
      const u = i / c.sampleRate;
      d[i] = (hashed(i) * 2 - 1) * Math.exp(-u * 95) * 0.7 + (Math.sin(u * 2 * Math.PI * 410) * 0.4 + Math.sin(u * 2 * Math.PI * 677) * 0.25) * Math.exp(-u * 48);
    }
    s.buffer = n;
    s.connect(o.dulls);
    this.aim(o, loud);
    s.start(t);
    s.onended = () => o.near.disconnect();
  }

  hears(dt, { eye, way, steps, minutes, night }) {
    Object.assign(this, { eye, way });
    this.clock += dt;
    const lit = Math.max(0, Math.min(1, (24 - Math.abs(minutes)) / 8)), t = this.clock;
    this.loops.market.at = [Market[0] + Math.max(-14, Math.min(14, minutes * 0.8)) * lit, 4, 22];
    this.aim(this.loops.market, (night ? 0.12 : 0.5) + 1.1 * lit);
    this.aim(this.loops.quay, 0.35);
    let sum = 0;
    const share = this.rooms.map((r) => {
      const v = 1 / (12 + Math.hypot(...r.ear.map((e, i) => (e - eye[i]) * (i === 1 ? 2 : 1)))) ** 4;
      sum += v;
      return v;
    });
    this.rooms.forEach((r, i) => r.gate.gain.setTargetAtTime(share[i] / sum > 0.06 ? share[i] / sum : 0, this.context.currentTime, 0.3));
    Drops.forEach((d, i) => {
      if (t < this.next[i]) return;
      this.next[i] = t + d[3];
      if (Math.hypot(d[0] - eye[0], d[2] - eye[2]) < 70) this.once('drops', i, d, 0.7);
    });
    if (t > this.spoke && !night) {
      const k = Math.floor(t * 3.7);
      this.spoke = t + 1.6 + 3.4 * hashed(k + 0.5);
      this.once('voices', k, [...Voices].sort((a, b) => Math.hypot(a[0] - eye[0], a[2] - eye[2]) - Math.hypot(b[0] - eye[0], b[2] - eye[2]))[k % 4], 0.5, 0.8 + 0.12 * hashed(k + 0.2));
    }
    if (t > this.played && !night) {
      const k = Math.floor(t * 2.3);
      this.played = t + (lit > 0.5 ? 1.7 : 5) + 4 * hashed(k + 0.7);
      this.once('children', k, lit > 0.5 ? this.loops.market.at : School, 0.45, 0.94);
    }
    if (t > this.struck && !night && lit < 0.3) {
      this.blow++;
      this.struck = t + (this.blow % 7 ? 1.15 : 7);
      this.strikes(1.5);
    }
    if (Math.floor(steps / 0.78) !== this.stepped) {
      this.stepped = Math.floor(steps / 0.78);
      this.once('tuff', this.stepped, [eye[0], eye[1] - 1.5, eye[2]], 0.16, 0.95 + 0.1 * hashed(this.stepped + 0.3));
    }
  }
}
