// What the diving bell's round sounds like, made from noise as it plays: the sea along the planks, the pawl and the creak of a loaded rope, the clapper on the cord's end, breath in the bell that shortens as the air goes bad, the rush of a barrel, wood on rock, the heart when a breath runs out; everything dulls in the ears when the bell drops too fast. The sea is all round one; the rope, the barrel, the cord and the crew are each heard where they are. Nothing rings.
import { Hold, list, Place } from './game.js';
import { Capstan, CordAt, DeckY } from './shapes.js';

const Sideways = 0.85, Round = ['wash', 'wind', 'deep', 'inside'];

export class Sound {
  constructor() {
    const a = (this.a = new (window.AudioContext ?? window.webkitAudioContext)()), rushes = (sides) => {
      const n = a.createBuffer(sides, a.sampleRate * 19, a.sampleRate);
      for (let k = 0; k < sides; k++) {
        const d = n.getChannelData(k);
        let low = 0;
        for (let i = 0; i < d.length; i++) {
          const w = Math.random() * 2 - 1;
          low = low * 0.97 + w * 0.03;
          d[i] = w * 0.45 + low * 3;
        }
      }
      return n;
    };
    this.noise = rushes(1);
    this.round = rushes(2);
    this.dull = a.createBiquadFilter();
    this.dull.type = 'lowpass';
    this.dull.frequency.value = 16000;
    this.out = a.createGain();
    this.out.gain.value = 0.8;
    const press = a.createDynamicsCompressor();
    this.dull.connect(press).connect(this.out).connect(a.destination);
    this.loops = Object.fromEntries([['wash', 480, 0.4], ['wind', 900, 0.7], ['deep', 110, 0.6], ['rush', 1500, 0.5], ['scrape', 330, 2.2], ['creak', 210, 9], ['inside', 260, 1.2]].map(([k, f, q]) => [k, this.loop(f, q, Round.includes(k))]));
    Object.assign(this, { next: 0, beat: 0, creaks: 0, pawl: 0, cracked: 0, words: 0, pulls: 0, waters: 0, woken: new Map() });
  }

  side(p) {
    const d = [p[0] - this.eye[0], p[1] - this.eye[1], p[2] - this.eye[2]];
    return (Sideways * (d[0] * Math.cos(this.yaw) - d[2] * Math.sin(this.yaw))) / Math.max(1, Math.hypot(...d));
  }

  loop(f, q, round) {
    const a = this.a, s = a.createBufferSource(), b = a.createBiquadFilter(), g = a.createGain(), turns = a.createStereoPanner();
    Object.assign(s, { buffer: round ? this.round : this.noise, loop: true });
    s.playbackRate.value = 0.8 + Math.random() * 0.3;
    b.type = 'bandpass';
    b.frequency.value = f;
    b.Q.value = q;
    g.gain.value = 0;
    s.connect(b).connect(g).connect(turns).connect(this.dull);
    s.start(0, Math.random() * 19);
    return { b, g, turns };
  }

  to(name, loud, f, at) {
    const t = this.a.currentTime, l = this.loops[name];
    if (at) l.turns.pan.setTargetAtTime(this.side(at), t, 0.08);
    l.g.gain.setTargetAtTime(loud, t, 0.12);
    if (f) l.b.frequency.setTargetAtTime(f, t, 0.1);
  }

  burst(f, q, loud, long, { late = 0, rise = 0.003, to = f, at = null } = {}) {
    if (!(loud > 0.0001)) return;
    const a = this.a, t = a.currentTime + late, s = a.createBufferSource(), b = a.createBiquadFilter(), g = a.createGain(), turns = a.createStereoPanner();
    s.buffer = this.noise;
    turns.pan.value = at ? this.side(at) : 0;
    b.type = 'bandpass';
    b.Q.value = q;
    b.frequency.setValueAtTime(f, t);
    b.frequency.exponentialRampToValueAtTime(to, t + long);
    g.gain.setValueAtTime(0.0001, t);
    g.gain.exponentialRampToValueAtTime(loud, t + rise);
    g.gain.exponentialRampToValueAtTime(0.0001, t + long);
    s.connect(b).connect(g).connect(turns).connect(this.dull);
    s.start(t, Math.random() * 18);
    s.stop(t + long + 0.05);
  }

  wood(loud, low, at) {
    this.burst(620 * low, 7, loud * 3, 0.07, { at });
    this.burst(1450 * low, 5, loud * 1.4, 0.03, { at });
    this.burst(210 * low, 4, loud * 2, 0.1, { at });
  }

  step(g, dt) {
    [this.eye, this.yaw] = [g.eye, g.yaw];
    const r = g.r, deck = g.place === Place.Deck, bell = g.place === Place.Bell, out = g.place === Place.Water, body = g.man.body, rope = r.rope, swell = Math.max(0, r.now > 330 ? Math.min(1, (r.now - 330) / 150) : 0), t = this.a.currentTime, hears = (d) => (deck ? 1 : d), [bx, by, bz] = g.bellAt, yard = [bx, deck ? DeckY + 5 : by + 2, bz], capstan = deck ? [Capstan[0], DeckY + 0.5, Capstan[1]] : yard, cord = [CordAt[0], DeckY + 1.2, CordAt[1]], barrel = list(r.barrel.At(r.Bell, r.now)), foot = [bx, by, bz];
    this.dull.frequency.setTargetAtTime(out ? 650 : 15000 * (1 - 0.93 * Math.max(body.Hurts, body.ringing * 0.85)) + 300, t, 0.2);
    this.to('wash', deck ? 0.1 + 0.03 * Math.sin(r.now * 0.8) + swell * 0.16 : 0.0, 420 + 120 * Math.sin(r.now * 0.82));
    this.to('wind', deck ? 0.012 + 0.06 * Math.min(1, Math.max(0, (r.now - 270) / 90)) : 0, 700 + 250 * Math.sin(r.now * 0.37));
    this.to('deep', deck ? 0 : 0.32);
    this.to('inside', bell ? 0.05 + 0.16 * Math.min(1, Math.abs(r.sinking)) : 0, 220 + 130 * Math.abs(Math.sin(r.now * 1.1)));
    this.to('rush', deck ? (r.barrel.lost + r.air.spilt > 0.4 ? 0.05 : 0) : Math.min(0.55, (r.barrel.lets + r.barrel.lost) * 0.5 + r.air.spilt * 0.2), 900 + 500 * r.barrel.tipped, barrel);
    this.to('scrape', !deck && (r.slack > 0.1 || r.strain > 0) ? 0.5 * Math.min(1, r.slack + r.strain + 0.3) : 0, 260 + 130 * Math.sin(r.now * 5.3), foot);
    this.creaks -= dt * (0.4 + Math.abs(rope.going) * 1.6 + swell * 1.6 + rope.Worn * 1.5 + (r.strain > 0 ? 4 : 0));
    if (this.creaks < 0 && !rope.parted) {
      this.creaks = 1 + Math.random();
      const f = 150 + Math.random() * 90 + rope.Worn * 260;
      this.burst(f, 16, hears(0.45) * (0.35 + 0.8 * rope.Worn), 0.35, { rise: 0.1, to: f * (1.1 + Math.random() * 0.4), at: yard });
    }
    this.pawl += Math.abs(rope.going * dt) / 0.3;
    if (this.pawl > 0.42) {
      this.pawl = 0;
      this.wood(rope.going < 0 ? hears(0.4) * 0.5 : hears(0) * 0.12, deck ? 0.8 : 0.5, capstan);
    }
    const cracks = rope.parted ? 3 : rope.Worn > 0.92 ? 2 : rope.Worn > 0.75 ? 1 : 0;
    if (cracks > this.cracked) [0, 0.03, 0.09].forEach((late) => this.burst(1900, 1.5, 1.2, 0.09, { late, to: 500, at: yard }));
    this.cracked = cracks;
    if (r.cord.pulls !== this.pulls) {
      this.pulls = r.cord.pulls;
      if (deck && r.cord.from !== 1) [0, 0.09].forEach((late) => (this.burst(760, 9, 1.8, 0.07, { late, at: cord }), this.burst(310, 5, 1.2, 0.09, { late, at: cord })));
      else if (deck) this.burst(400, 2, 0.12, 0.12);
      else if (bell) (this.burst(120, 3, r.cord.from === 0 ? 0.6 : 1.7, 0.16), this.burst(900, 3, 0.35, 0.09, { late: 0.03 }));
    }
    const near = bell && r.barrel.depth > r.rim - 0.4 && r.barrel.depth < r.rim + 1.6;
    if (near && !this.near) [0, 0.3].forEach((late) => this.burst(300, 6, 1.5, 0.12, { late, at: barrel }));
    this.near = near;
    for (const m of r.crew) {
      if (deck && m.id !== g.id && m.woke > (this.woken.get(m.id) ?? 0)) {
        const at = list(m.at);
        this.burst(900, 0.6, 1.1, 0.8, { rise: 0.02, to: 220, at });
        for (const late of [0.6, 0.85, 1.3]) this.burst(620, 2, 1, 0.16, { late, at });
      }
      this.woken.set(m.id, m.woke);
    }
    const top = rope.paid < 0.03;
    if (top && this.top === false) (this.burst(95, 2, 2.4, 0.35, { at: foot }), this.wood(0.8, 0.45, foot));
    this.top = top;
    const caught = r.barrel.state === 1;
    if (deck && caught !== this.caught) [0, 0.16].forEach((late) => this.burst(caught ? 240 : 420, 5, 0.9, 0.14, { late, at: barrel }));
    this.caught = caught;
    this.breathes(g, dt, body, bell, out);
    for (const h of g.happened.splice(0)) {
      if (h === 'grab') this.burst(500, 1.5, 0.2, 0.07);
      if (h === 'dips' || h === 'enters' && r.rim > 0) this.burst(500, 0.8, 0.8, 0.5, { rise: 0.05, to: 240 });
      if (h === 'splash') this.burst(900, 0.6, 1.2, 0.9, { rise: 0.02, to: 220 });
      if (h === 'woke') this.burst(700, 1.2, 0.8, 0.9, { rise: 0.3, to: 1200 });
      if (h === 'boards') this.burst(1100, 0.7, 0.5, 0.7);
    }
    if (deck && !g.has(Hold.Bar) && Math.floor((g.steps ?? 0) / 3.4) !== this.waters) {
      this.waters = Math.floor((g.steps ?? 0) / 3.4);
      this.burst(170, 3, 0.22, 0.09);
    }
  }

  breathes(g, dt, body, bell, out) {
    const foul = g.r.air.Foul;
    this.next -= dt;
    if (bell && this.next < 0) {
      const long = 1.5 - foul * 1.3, loud = 0.1 + foul * 0.55;
      this.next = long * 2.1;
      this.burst(900, 1.3, loud, long * 0.8, { rise: long * 0.4, to: 1300 });
      this.burst(620, 1.1, loud * 0.8, long * 0.9, { late: long, rise: long * 0.2, to: 380 });
    }
    const need = out ? 1 - body.breath : 0;
    this.beat -= dt * (0.7 + need * 1.5);
    if (out && need > 0.3 && this.beat < 0) {
      this.beat = 1;
      this.burst(62, 3, need * 4, 0.16);
      this.burst(52, 3, need * 3, 0.18, { late: 0.17 });
    }
  }
}
