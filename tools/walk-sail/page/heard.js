// What one hears at sea, made from noise in the browser: the wind in one's ears by how hard it is felt, the water along the logs by her way, the cloth when it shakes, a knock when a sea stops her, and a squall's rush over the water before it is there (coming, by the game's SquallSigns). Silent until somebody has touched the page.
export class Heard {
  begins() {
    if (this.on) return;
    try {
      const on = (this.on = new AudioContext()), n = on.sampleRate * 2, noise = on.createBuffer(1, n, on.sampleRate), d = noise.getChannelData(0);
      for (let i = 0, was = 0; i < n; i++) d[i] = was = was * 0.6 + (Math.random() * 2 - 1) * 0.4;
      const all = on.createGain(), voice = (kind, at, q) => {
        const from = on.createBufferSource(), f = on.createBiquadFilter(), g = on.createGain();
        Object.assign(from, { buffer: noise, loop: true });
        f.type = kind;
        f.frequency.value = at;
        f.Q.value = q;
        g.gain.value = 0;
        from.connect(f).connect(g).connect(all);
        from.start(0, Math.random());
        return { f, g };
      };
      all.gain.value = 0.5;
      all.connect(on.destination);
      Object.assign(this, { wind: voice('bandpass', 420, 0.8), water: voice('lowpass', 700, 0.4), hiss: voice('highpass', 2600, 0.3), cloth: voice('bandpass', 170, 1.1) });
    } catch {
      this.on = null;
    }
  }

  quiet() {
    if (this.on) for (const v of [this.wind, this.water, this.hiss, this.cloth]) v.g.gain.setTargetAtTime(0, this.on.currentTime, 0.2);
  }

  step({ felt, speed, shakes, slam, aboard, near: by = 1, now }) {
    if (!this.on || this.on.state !== 'running') return void this.on?.resume?.()?.catch?.(() => {});
    const comes = this.coming ?? 0, t = this.on.currentTime, soft = (p, v) => p.setTargetAtTime(v, t, 0.12), near = aboard ? 1 : 0.35 * by;
    soft(this.wind.g.gain, Math.min(0.5, felt * 0.032) * (aboard ? 1 : 0.2 + 0.4 * by) + 0.45 * comes);
    soft(this.wind.f.frequency, 300 + felt * 34 + 60 * Math.sin(now * 0.7) + 500 * comes);
    soft(this.water.g.gain, near * (0.1 + Math.min(0.5, speed * 0.13) + 0.07 * Math.sin(now * 1.3)));
    soft(this.water.f.frequency, 380 + speed * 210);
    soft(this.hiss.g.gain, near * Math.min(0.11, speed * 0.025) * (0.7 + 0.3 * Math.sin(now * 2.1)) + 0.2 * comes);
    soft(this.cloth.g.gain, near * shakes * (0.35 + 0.35 * Math.max(0, Math.sin(now * 23) * Math.sin(now * 7.3))));
    if (slam > 0.25) this.water.g.gain.setTargetAtTime(Math.min(1, 0.4 + slam), t, 0.02);
  }
}
