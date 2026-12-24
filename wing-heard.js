// What a wing of sailcloth sounds like to whoever hangs under it (brief 334), all of it made here from noise: the air's note, higher and louder with speed; the cloth, that flaps when the wing is too slow and drums when it is too fast; one's ears, that close as one sinks and open again every hundred and eighty metres, which is all one is told of height; the cloud, that takes the high part of everything and drips; the sea, that comes up from below; ten steps on boards; the splash.
const clamp = (v, a, b) => (v < a ? a : v > b ? b : v), Opens = 180;

export class WingHeard {
  constructor() {
    Object.assign(this, { made: null, shut: 0, sunk: 0, was: null, dripAt: 0, step: 0, n: 0 });
  }

  begins(context) {
    const n = context.sampleRate * 19, noise = context.createBuffer(1, n, context.sampleRate), d = noise.getChannelData(0), gain = (v, to) => {
      const g = context.createGain();
      g.gain.value = v;
      g.connect(to);
      return g;
    }, filter = (type, f, q, to) => {
      const o = context.createBiquadFilter();
      Object.assign(o, { type });
      o.frequency.value = f;
      o.Q.value = q;
      o.connect(to);
      return o;
    }, hiss = (to, rate = 1) => {
      const s = context.createBufferSource();
      Object.assign(s, { buffer: noise, loop: true });
      s.playbackRate.value = rate;
      s.connect(to);
      s.start();
      return s;
    };
    let seed = 7;
    for (let i = 0; i < n; i++) d[i] = ((seed = (seed * 16807) % 2147483647) / 2147483647) * 2 - 1;
    const all = gain(0.6, context.destination), ears = filter('lowpass', 9000, 0.4, all), wind = gain(0, ears), note = filter('bandpass', 420, 1.1, wind), low = gain(0, ears), rush = filter('lowpass', 240, 0.3, low), flap = gain(0, ears), beat = gain(0, flap), cloth = filter('bandpass', 260, 0.8, beat), wire = gain(0, ears), sings = filter('bandpass', 1150, 22, wire), sea = gain(0, ears), hush = filter('lowpass', 520, 0.2, sea), swell = context.createOscillator(), swing = gain(0.35, sea.gain), flaps = context.createOscillator(), depth = gain(0.5, beat.gain);
    const from = [hiss(note), hiss(rush, 0.6), hiss(cloth, 0.8), hiss(sings), hiss(hush, 0.5), swell, flaps];
    swell.frequency.value = 0.13;
    swell.connect(swing);
    swell.start();
    flaps.type = 'sawtooth';
    flaps.frequency.value = 11;
    flaps.connect(depth);
    flaps.start();
    swing.gain.value = 0;
    this.made = { context, noise, all, ears, wind, note, low, flap, flaps, wire, sings, sea, swing, from, filter, gain };
  }

  burst(much, { f = 900, q = 0.5, type = 'bandpass', last = 0.3, rate = 1, at = 0, falls = 1 }) {
    const { context, noise, ears } = this.made, t = context.currentTime + at, s = context.createBufferSource(), o = context.createBiquadFilter(), g = context.createGain();
    Object.assign(s, { buffer: noise });
    s.playbackRate.value = rate;
    o.type = type;
    o.frequency.setValueAtTime(f, t);
    o.frequency.exponentialRampToValueAtTime(Math.max(60, f * falls), t + last);
    o.Q.value = q;
    g.gain.setValueAtTime(0.0001, t);
    g.gain.exponentialRampToValueAtTime(much, t + 0.006);
    g.gain.exponentialRampToValueAtTime(0.0001, t + last);
    s.connect(o).connect(g).connect(ears);
    s.start(t, (this.n++ * 0.37) % 2, last + 0.05);
  }

  splash(much) {
    if (!this.made) return;
    this.burst(0.9 * much, { f: 1400, type: 'lowpass', last: 1.3, falls: 0.25 });
    this.burst(0.7 * much, { f: 180, type: 'lowpass', last: 0.5, rate: 0.5, falls: 0.5 });
    for (let k = 0; k < 9; k++) this.burst(0.12 * much, { f: 1900 + 260 * ((k * 5) % 7), q: 3, last: 0.12, at: 0.3 + k * 0.11, falls: 0.7 });
  }

  hear({ fast, flutter, stall, within, high, sinks, afoot, steps, wet, skims, swims }) {
    const context = window.townSound?.context;
    if (!context || context.state !== 'running') return;
    if (!this.made) this.begins(context);
    const m = this.made, now = context.currentTime, to = (p, v, by = 0.12) => p.setTargetAtTime(v, now, by), v = clamp(fast / 11, 0, 2), dt = this.was === null ? 0 : Math.min(0.2, now - this.was);
    this.was = now;
    this.sunk += Math.max(0, sinks) * dt;
    if (this.sunk > Opens) {
      this.sunk = 0;
      this.burst(0.05, { f: 700, q: 2, last: 0.05 });
    }
    this.shut += (clamp(this.sunk / Opens, 0, 1) - this.shut) * (1 - Math.exp(-dt * (this.sunk < 5 ? 9 : 1)));
    to(m.ears.frequency, (9500 - 6900 * this.shut) * (1 - 0.55 * within), 0.1);
    to(m.wind.gain, 0.34 * v * v * (1 - 0.6 * stall), 0.15);
    to(m.note.frequency, 230 + 330 * v, 0.15);
    to(m.low.gain, 0.3 * v ** 1.5, 0.2);
    to(m.wire.gain, 0.5 * clamp(v - 1.05, 0, 0.6), 0.2);
    to(m.sings.frequency, 700 + 480 * v, 0.2);
    to(m.flap.gain, 0.95 * flutter, 0.06);
    to(m.flaps.frequency, 8 + 9 * v, 0.1);
    const near = clamp(1 - high / 330, 0, 1), loud = 0.55 * near * near + (skims ? 0.4 : 0) + (swims ? 0.1 : 0);
    to(m.sea.gain, loud, 0.3);
    to(m.swing.gain, loud * 0.35, 0.3);
    if (Math.floor(steps) !== this.step) {
      this.step = Math.floor(steps);
      if (afoot > 0.3) this.burst(0.5, { f: 210, q: 1.2, last: 0.13, falls: 0.6 });
      else if (skims) this.burst(0.5, { f: 1100, type: 'lowpass', last: 0.28, falls: 0.4 });
    }
    if (wet > 0.3 && within > 0.2 && now > this.dripAt) {
      this.dripAt = now + 0.35 + ((this.n * 0.618) % 1) * 1.5;
      this.burst(0.07, { f: 520 + 300 * ((this.n * 0.31) % 1), q: 5, last: 0.07, falls: 0.7 });
    }
  }

  gone() {
    if (!this.made) return;
    for (const s of this.made.from) s.stop();
    this.made.all.disconnect();
  }
}
