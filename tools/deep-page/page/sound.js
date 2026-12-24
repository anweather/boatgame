// What the city under the sea sounds like, by sums and no recording: the water all round, low; the parrotfish biting coral, which is the sound of the town, loud by the pens and heard from far; and the people's hum, low and wide, where they gather. Nothing in it rings.
export class Heard {
  constructor(deep) {
    this.deep = deep;
    this.next = 0;
    this.n = 0;
  }

  begins() {
    if (this.air) return void this.air.resume();
    const a = (this.air = new AudioContext()), noise = (this.noise = a.createBuffer(1, a.sampleRate * 4, a.sampleRate)), d = noise.getChannelData(0);
    let s = 77, low = 0;
    for (let i = 0; i < d.length; i++) {
      s = (s * 16807) % 2147483647;
      d[i] = s / 1073741823 - 1;
    }
    const soft = a.createBuffer(1, d.length, a.sampleRate), e = soft.getChannelData(0);
    for (let i = 0; i < d.length; i++) e[i] = low = low * 0.985 + d[i] * 0.06;
    this.out = a.createGain();
    this.out.gain.value = 0.8;
    this.out.connect(a.destination);
    const water = a.createBufferSource(), deepening = (this.deepening = a.createBiquadFilter()), level = (this.level = a.createGain());
    water.buffer = soft;
    water.loop = true;
    deepening.type = 'lowpass';
    deepening.frequency.value = 300;
    level.gain.value = 0.16;
    water.connect(deepening).connect(level).connect(this.out);
    water.start();
    this.hums = [98, 123.5, 146.8].map((f, i) => {
      const o = a.createOscillator(), sway = a.createOscillator(), by = a.createGain(), g = a.createGain(), soften = a.createBiquadFilter();
      o.type = 'triangle';
      o.frequency.value = f;
      sway.frequency.value = 0.17 + i * 0.06;
      by.gain.value = f * 0.014;
      sway.connect(by).connect(o.frequency);
      soften.type = 'lowpass';
      soften.frequency.value = 340;
      g.gain.value = 0;
      o.connect(soften).connect(g).connect(this.out);
      o.start();
      sway.start();
      return g;
    });
  }

  crunches(loud, side) {
    const a = this.air, now = a.currentTime + 0.02, bites = 2 + (this.n % 3);
    for (let i = 0; i < bites; i++) {
      const s = a.createBufferSource(), f = a.createBiquadFilter(), g = a.createGain(), p = a.createStereoPanner(), at = now + i * (0.07 + 0.03 * ((this.n * 0.37 + i * 0.61) % 1));
      s.buffer = this.noise;
      f.type = 'bandpass';
      f.frequency.value = 620 + 760 * ((this.n * 0.618 + i * 0.23) % 1);
      f.Q.value = 0.8;
      g.gain.setValueAtTime(0, at);
      g.gain.linearRampToValueAtTime(loud, at + 0.006);
      g.gain.exponentialRampToValueAtTime(0.0004, at + 0.06 + 0.05 * ((this.n * 0.29) % 1));
      p.pan.value = side;
      s.connect(f).connect(g).connect(p).connect(this.out);
      s.start(at, (this.n * 0.713 + i) % 3.5, 0.16);
    }
    this.n++;
  }

  step(eye, yaw, time, dry) {
    if (!this.air || this.air.state !== 'running') return;
    const now = this.air.currentTime, off = (p) => Math.hypot(p[0] - eye[0], p[1] - eye[1], p[2] - eye[2]);
    this.deepening.frequency.setTargetAtTime(dry ? 900 : 170 + 260 * Math.exp(eye[1] / 14), now, 0.4);
    this.level.gain.setTargetAtTime(dry ? 0.05 : 0.17, now, 0.3);
    const hall = Math.min(off([8, -30, -52]), off([8, -31, -37]) + 5, off([16, -43, eye[2]]) + 9);
    this.hums.forEach((g, i) => g.gain.setTargetAtTime((0.05 / (1 + (hall / 9) ** 2)) * (0.55 + 0.45 * Math.sin(time * (0.21 + i * 0.09) + i * 2)), now, 0.5));
    if (time < this.next) return;
    const pen = this.deep.facts.pens[this.n % this.deep.facts.pens.length], d = off(pen.at), a = Math.atan2(pen.at[0] - eye[0], pen.at[2] - eye[2]) - yaw;
    this.next = time + 0.35 + 1.1 * ((this.n * 0.618) % 1);
    const loud = (dry ? 0.25 : 1) * 0.5 / (1 + (d / 8) ** 1.6);
    if (loud > 0.004) this.crunches(loud, Math.sin(a) * 0.7);
  }
}
