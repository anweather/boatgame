// What one hears: water under the logs, a paddle, and the small wooden clack of one's own lid. No sound comes from the other lamp: it is a kilometre away.
export class Sound {
  constructor() {
    const a = (this.a = new (window.AudioContext || window.webkitAudioContext)()), n = a.createBuffer(1, a.sampleRate * 4, a.sampleRate), d = n.getChannelData(0);
    let low = 0;
    for (let i = 0; i < d.length; i++) {
      low += (Math.random() * 2 - 1 - low) * 0.09;
      d[i] = low;
    }
    this.noise = n;
    const s = a.createBufferSource(), f = (this.f = a.createBiquadFilter()), g = (this.g = a.createGain());
    s.buffer = n;
    s.loop = true;
    f.type = 'lowpass';
    f.frequency.value = 420;
    g.gain.value = 0;
    s.connect(f).connect(g).connect(a.destination);
    s.start();
    this.was = true;
    this.stroke = 0;
  }

  puff(freq, q, loud, long, at = 0) {
    const a = this.a, s = a.createBufferSource(), f = a.createBiquadFilter(), g = a.createGain(), t = a.currentTime + at;
    s.buffer = this.noise;
    f.type = 'bandpass';
    f.frequency.value = freq;
    f.Q.value = q;
    g.gain.setValueAtTime(0, t);
    g.gain.linearRampToValueAtTime(loud, t + 0.004);
    g.gain.exponentialRampToValueAtTime(0.0001, t + long);
    s.connect(f).connect(g).connect(a.destination);
    s.start(t, Math.random() * 3, long + 0.05);
  }

  step(game, dt) {
    const lap = 0.5 + 0.5 * Math.sin(game.now * 0.9 + 1.3 * Math.sin(game.now * 0.37));
    this.g.gain.setTargetAtTime(0.1 + 0.16 * lap + 0.12 * game.rowing, this.a.currentTime, 0.15);
    this.f.frequency.setTargetAtTime(300 + 260 * lap, this.a.currentTime, 0.15);
    if (game.lid.up !== this.was) {
      this.was = game.lid.up;
      this.puff(this.was ? 1500 : 980, 5, 1.1, 0.05);
      this.puff(this.was ? 620 : 430, 7, 0.9, 0.07, 0.006);
    }
    if (game.rowing < 0.5) return;
    this.stroke += dt;
    if (this.stroke < 1.5) return;
    this.stroke = 0;
    this.puff(520, 0.9, 1.0, 0.6);
  }
}
