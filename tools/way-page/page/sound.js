// What one hears aboard, made from numbers: the swell going under the logs (as she lifts), the foam's hiss, and birds as a line passes.
export class Sound {
  constructor() { this.on = false; }
  begin() {
    if (this.on) return;
    const Kind = window.AudioContext ?? window.webkitAudioContext;
    if (!Kind) return;
    const a = (this.a = new Kind()), noise = a.createBuffer(1, a.sampleRate * 3, a.sampleRate), d = noise.getChannelData(0);
    for (let i = 0; i < d.length; i++) d[i] = (((i * 16807) % 2147483647) * 48271 % 2147483647) / 1073741823.5 - 1;
    const voice = (type, hz, q) => { const s = a.createBufferSource(), f = a.createBiquadFilter(), g = a.createGain(); s.buffer = noise; s.loop = true; f.type = type; f.frequency.value = hz; f.Q.value = q; g.gain.value = 0; s.connect(f).connect(g).connect(a.destination); s.start(); return { f, g }; };
    this.wash = voice('lowpass', 420, 0.6); this.hiss = voice('bandpass', 3400, 0.7); this.wind = voice('bandpass', 260, 1.4);
    this.next = 0; this.on = true;
  }
  step(lifts, foam, birds, wind) {
    if (!this.on) return;
    const now = this.a.currentTime, to = (g, v, s) => g.gain.setTargetAtTime(v, now, s);
    to(this.wash.g, 0.05 + 0.16 * Math.max(0, lifts), 0.25); this.wash.f.frequency.setTargetAtTime(330 + 420 * Math.max(0, lifts), now, 0.3);
    to(this.hiss.g, 0.07 * foam + 0.012 * Math.max(0, lifts), 0.4); to(this.wind.g, 0.02 + 0.004 * wind, 0.8);
    if (birds > 0.2 && now > this.next) {
      this.next = now + 0.5 + 1.9 * Math.abs(Math.sin(now * 7.7));
      const o = this.a.createOscillator(), g = this.a.createGain(), hz = 1500 + 500 * Math.sin(now * 13);
      o.type = 'triangle'; o.frequency.setValueAtTime(hz, now); o.frequency.exponentialRampToValueAtTime(hz * 0.62, now + 0.16);
      g.gain.setValueAtTime(0, now); g.gain.linearRampToValueAtTime(0.022 * birds, now + 0.02); g.gain.exponentialRampToValueAtTime(0.0001, now + 0.2);
      o.connect(g).connect(this.a.destination); o.start(now); o.stop(now + 0.22);
    }
  }
}
