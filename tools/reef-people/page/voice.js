// What an ear has of the people of the reef on their page: the hum of whoever speaks (hum.json, made by the game's own ReefHum), wide and near, and under it the sea's low bed. Nothing is fetched or made before the first touch.
export class Voice {
  async begun() {
    if (this.ctx) return this.ctx.resume();
    const c = (this.ctx = new (window.AudioContext ?? window.webkitAudioContext)());
    this.out = c.createGain();
    this.out.gain.value = 0.9;
    this.out.connect(c.destination);
    this.bed();
    this.coming = fetch('hum.json').then((r) => r.json()).then((all) => (this.all = all));
    this.made = new Map();
  }

  bed() {
    const c = this.ctx, n = c.sampleRate * 6, b = c.createBuffer(2, n, c.sampleRate);
    for (let e = 0; e < 2; e++) {
      const d = b.getChannelData(e);
      let low = 0, lower = 0;
      for (let i = 0; i < n; i++) {
        low += (Math.random() * 2 - 1 - low) * 0.03;
        lower += (low - lower) * 0.05;
        d[i] = lower * 3 * (0.8 + 0.2 * Math.sin((i / n) * Math.PI * 2 + e));
      }
      for (let i = 0; i < 4000; i++) d[i] = d[i] * (i / 4000) + d[n - 4000 + i] * (1 - i / 4000);
    }
    const s = c.createBufferSource(), g = c.createGain();
    Object.assign(s, { buffer: b, loop: true, loopEnd: (n - 4000) / c.sampleRate });
    g.gain.value = 0;
    g.gain.linearRampToValueAtTime(0.22, c.currentTime + 2);
    s.connect(g).connect(this.out);
    s.start();
  }

  async hums(name, feeling, near = 1, side = 0) {
    if (!this.ctx) return 0;
    await this.coming;
    const key = `${name}-${feeling}`;
    if (!this.made.has(key)) this.made.set(key, await this.ctx.decodeAudioData(Uint8Array.from(atob(this.all[key]), (c) => c.charCodeAt(0)).buffer));
    this.now?.g.gain.linearRampToValueAtTime(0, this.ctx.currentTime + 0.12);
    const s = this.ctx.createBufferSource(), g = this.ctx.createGain(), p = this.ctx.createStereoPanner();
    s.buffer = this.made.get(key);
    g.gain.value = 1.5 * near;
    p.pan.value = side * 0.5;
    s.connect(g).connect(p).connect(this.out);
    s.start();
    this.now = { g };
    return s.buffer.duration;
  }
}
