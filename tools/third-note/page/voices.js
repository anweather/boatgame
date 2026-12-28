// The throats of the third note, sung live (brief 351): each note a wave of the game's own partials that beats like a loose drum, so that two of them together beat truly; theirs through the water of the deep's hearing, one's own through one's own bones, and when a note is in, the whole chord rings in the skull. step() lays what third.js says each throat hums into whatever sound context it is given, a page's or a measuring run's.
import { ThirdTone$ as Tone$ } from './rules.js';
import { DeepHearing$, Reef, Rule } from './third.js';

export const Loud = { own: 0.1, theirs: 0.15, rings: 0.55, friend: 0.17, town: 0.13 };
const Sides = 0.3;

class Tone {
  constructor(c, wave, to, drum, rough) {
    this.wave = c.createOscillator();
    this.wave.setPeriodicWave(wave);
    this.beats = c.createGain();
    this.beats.gain.value = 1 - rough;
    this.deep = c.createGain();
    this.deep.gain.value = rough;
    drum.connect(this.deep).connect(this.beats.gain);
    this.loud = c.createGain();
    this.loud.gain.value = 0;
    this.wave.connect(this.beats).connect(this.loud).connect(to);
    this.wave.start();
    this.ratio = 0;
  }

  at(t, ratio, loud, tau) {
    if (Math.abs(ratio - this.ratio) > 1e-6) {
      if (this.ratio === 0) this.wave.frequency.setValueAtTime(ratio * Reef.Ground, t);
      else this.wave.frequency.setTargetAtTime(ratio * Reef.Ground, t, 0.012);
      this.ratio = ratio;
    }
    this.loud.gain.setTargetAtTime(loud, t, tau);
  }
}

export class Voices {
  constructor(under) {
    this.under = under;
    const c = (this.c = under.c);
    this.wave = this.waved(1.6);
    this.skull = this.gain(0);
    this.skull.connect(this.dull(620)).connect(under.all);
    this.bones = this.dull(760);
    this.bones.connect(under.all);
    this.throats = new Map();
    this.own = new Tone(c, this.wave, this.bones, this.drum(21), 0.05);
  }

  waved(ratio) {
    const n = Tone$.Partials, sin = new Float32Array(n + 1), cos = new Float32Array(n + 1);
    for (let h = 1; h <= n; h++) sin[h] = Tone$.Partial(h, ratio * Reef.Ground) || 0.02;
    const most = Math.hypot(...sin);
    return this.c.createPeriodicWave(cos, sin.map((v) => v / most), { disableNormalization: true });
  }

  gain(v) {
    const g = this.c.createGain();
    g.gain.value = v;
    return g;
  }

  dull(hz) {
    const f = this.c.createBiquadFilter();
    f.type = 'lowpass';
    f.Q.value = 0.5;
    f.frequency.value = hz;
    return f;
  }

  drum(hz) {
    const o = this.c.createOscillator();
    o.frequency.value = hz;
    o.start();
    return o;
  }

  throat(name, purr) {
    if (this.throats.has(name)) return this.throats.get(name);
    const c = this.c, water = this.dull(1200), near = this.gain(0), side = c.createStereoPanner(), drum = this.drum(purr);
    water.connect(near).connect(side).connect(this.under.wet);
    near.connect(this.skull);
    const made = { water, near, side, tones: [0, 1, 2].map((n) => new Tone(c, this.wave, water, drum, n === 2 ? 0.04 : 0.12)) };
    this.throats.set(name, made);
    return made;
  }

  step(t, third, eye, yaw) {
    const turned = (at) => {
      const d = at.map((v, i) => v - eye[i]), m = Math.hypot(...d);
      return Math.sin(Math.atan2(d[0], d[2]) - yaw) * Math.min(1, Math.hypot(d[0], d[2]) / Math.max(0.5, m));
    };
    this.own.at(t, third.own.ratio, Loud.own * third.own.loud, 0.02);
    this.skull.gain.setTargetAtTime(Loud.rings * third.rings, t, 0.08);
    for (const h of third.all) {
      const v = this.throat(h.name, h.name === 'child' ? 29 : h.name === 'net' ? 19 : 23), ratios = h.ratios;
      v.near.gain.setTargetAtTime(Loud.theirs * DeepHearing$.Hum(h.metres, h.reach), t, 0.12);
      v.water.frequency.setTargetAtTime(DeepHearing$.HumHz(h.metres), t, 0.2);
      v.side.pan.setTargetAtTime(turned(h.at) * Sides, t, 0.12);
      h.notes.forEach((loud, n) => v.tones[n].at(t, ratios[n], loud, 0.022));
    }
    if (third.wasTown || this.throats.has('town')) {
      const v = this.throat('town', 25);
      v.near.gain.setTargetAtTime(Loud.town, t, 0.12);
      v.tones[2].at(t, Reef.Chord(Reef.Lacking, 2), third.townHums ?? 0, 0.12);
    }
    for (const [id, f] of third.friends) {
      const v = this.throat(`friend ${id}`, 21), m = Math.hypot(...f.at.map((c, i) => c - eye[i]));
      v.near.gain.setTargetAtTime(Loud.friend * Rule.Between(m), t, 0.12);
      v.water.frequency.setTargetAtTime(DeepHearing$.HumHz(m), t, 0.2);
      v.side.pan.setTargetAtTime(turned(f.at) * Sides, t, 0.12);
      v.tones[0].at(t, f.ratio, f.loud, 0.03);
    }
    for (const [name, v] of this.throats) if (name.startsWith('friend ') && !third.friends.has(name.slice(7))) v.near.gain.setTargetAtTime(0, t, 0.1);
  }
}
