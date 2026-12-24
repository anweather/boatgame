// What one hears (brief 421): the wind, louder where it blows harder, the water along the logs, one's own oars, and between the walls each stroke and each shout back from the rock, later and stronger toward the middle (the game's CutHeard). All made from noise; nothing is fetched.
export class Heard {
  constructor() {
    const A = window.AudioContext ?? window.webkitAudioContext, c = (this.c = new A()), n = c.sampleRate * 3, b = (this.noise = c.createBuffer(1, n, c.sampleRate)), d = b.getChannelData(0);
    let low = 0;
    for (let i = 0; i < n; i++) {
      low = 0.96 * low + 0.04 * (Math.random() * 2 - 1);
      d[i] = low * 3.4;
    }
    this.out = c.createGain();
    this.out.gain.value = 0.7;
    this.out.connect(c.destination);
    this.wind = this.hum(420, 0.7);
    this.high = this.hum(1300, 2.5);
    this.water = this.hum(240, 0.6);
    this.late = c.createDelay(5);
    this.back = c.createGain();
    this.again = c.createGain();
    const dull = c.createBiquadFilter();
    dull.type = 'lowpass';
    dull.frequency.value = 1500;
    this.late.connect(dull);
    dull.connect(this.back);
    dull.connect(this.again);
    this.again.connect(this.late);
    this.back.connect(this.out);
    this.back.gain.value = this.again.gain.value = 0;
    this.stroke = 0;
  }
  hum(hz, q) {
    const s = this.c.createBufferSource(), f = this.c.createBiquadFilter(), g = this.c.createGain();
    s.buffer = this.noise;
    s.loop = true;
    f.type = 'bandpass';
    f.frequency.value = hz;
    f.Q.value = q;
    g.gain.value = 0;
    s.connect(f).connect(g).connect(this.out);
    s.start(0, Math.random() * 2);
    return { f, g };
  }
  burst(hz, q, loud, lasts, slides = 1) {
    const c = this.c, s = c.createBufferSource(), f = c.createBiquadFilter(), g = c.createGain(), t = c.currentTime;
    s.buffer = this.noise;
    f.type = 'bandpass';
    f.frequency.setValueAtTime(hz, t);
    f.frequency.exponentialRampToValueAtTime(hz * slides, t + lasts);
    f.Q.value = q;
    g.gain.setValueAtTime(0, t);
    g.gain.linearRampToValueAtTime(loud, t + 0.03);
    g.gain.exponentialRampToValueAtTime(0.001, t + lasts);
    s.connect(f).connect(g);
    g.connect(this.out);
    g.connect(this.late);
    s.start(t, Math.random() * 2, lasts + 0.1);
  }
  shout() {
    const c = this.c, o = c.createOscillator(), f = c.createBiquadFilter(), g = c.createGain(), t = c.currentTime;
    o.type = 'sawtooth';
    o.frequency.setValueAtTime(230, t);
    o.frequency.linearRampToValueAtTime(330, t + 0.12);
    o.frequency.linearRampToValueAtTime(215, t + 0.62);
    f.type = 'bandpass';
    f.frequency.value = 780;
    f.Q.value = 1.6;
    g.gain.setValueAtTime(0, t);
    g.gain.linearRampToValueAtTime(0.5, t + 0.05);
    g.gain.linearRampToValueAtTime(0, t + 0.66);
    o.connect(f).connect(g);
    g.connect(this.out);
    g.connect(this.late);
    o.start(t);
    o.stop(t + 0.7);
  }
  tells({ strong, speed, inside, middle, rows }, dt) {
    const t = this.c.currentTime, to = (p, v) => p.setTargetAtTime(v, t, 0.35);
    to(this.wind.g.gain, 0.05 + 0.13 * strong);
    to(this.wind.f.frequency, 260 + 130 * strong + 160 * inside);
    to(this.high.g.gain, 0.05 * Math.max(0, strong - 1.6) * (0.4 + inside));
    to(this.water.g.gain, 0.12 + 0.16 * Math.min(speed, 3) + 0.12 * inside);
    to(this.back.gain, 0.75 * inside * (0.25 + 0.75 * middle));
    to(this.again.gain, 0.52 * inside * middle);
    to(this.late.delayTime, 0.14 + 0.95 * middle);
    this.stroke -= dt;
    if (rows && this.stroke <= 0) {
      this.stroke = 1.75;
      this.burst(520, 0.8, 0.5, 0.55, 0.55);
      setTimeout(() => this.burst(1500, 1.2, 0.1, 0.5, 0.6), 720);
    }
  }
}
