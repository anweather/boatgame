// What hold the rope sounds like, made from noise and strings of sums as it plays (nothing recorded): the rope that hums higher the harder it is pulled, hisses as it runs through a hand and gives a dull tug; the beam that creaks once before it gives; boards under sliding feet; the gust far off and near; the wood of a gutter that falls into its hook, and the water that comes after it. It is still until somebody has pressed a key, as browsers ask.
export class TiedSound {
  constructor() {
    this.on = null;
  }

  opens() {
    if (this.on) return this.on.context.state === 'running';
    const context = window.townSound?.context;
    if (!context || context.state !== 'running') return false;
    const long = context.sampleRate * 3, buffer = context.createBuffer(1, long, context.sampleRate), d = buffer.getChannelData(0), all = context.createGain();
    for (let i = 0, a = 1; i < long; i++) {
      a = (a * 16807) % 2147483647;
      d[i] = (a / 2147483647) * 2 - 1;
    }
    all.gain.value = 0.9;
    all.connect(context.destination);
    const band = (kind, f, q) => {
      const s = context.createBufferSource(), b = context.createBiquadFilter(), g = context.createGain(), p = context.createStereoPanner();
      Object.assign(s, { buffer, loop: true });
      b.type = kind;
      b.frequency.value = f;
      b.Q.value = q;
      g.gain.value = 0;
      s.connect(b).connect(g).connect(p).connect(all);
      s.start(0, Math.abs(Math.sin(f)) * 2);
      return { b, g, p, s };
    };
    this.on = { context, all, buffer, hums: band('bandpass', 90, 14), hiss: band('bandpass', 2400, 0.9), wind: band('lowpass', 420, 0.5), whistles: band('bandpass', 900, 5), far: band('lowpass', 260, 0.4), falls: band('bandpass', 1500, 0.4), runs: band('bandpass', 2600, 0.7), feet: band('bandpass', 320, 2.5) };
    return true;
  }

  puts(v, loud, f, pan = 0) {
    const t = this.on.context.currentTime;
    v.g.gain.setTargetAtTime(loud, t, 0.06);
    if (f) v.b.frequency.setTargetAtTime(f, t, 0.05);
    v.p.pan.setTargetAtTime(Math.max(-1, Math.min(1, pan)), t, 0.1);
  }

  step(dt, { r, holds, pull, runs, wind, comes, ear, said, slides, yaw }) {
    if (!this.opens()) return;
    const o = this.on, near = (p, least = 1) => 1 / Math.max(least, Math.hypot(p[0] - ear[0], p[1] - ear[1] - 1.5, p[2] - ear[2])), pan = (p) => {
      const d = [p[0] - ear[0], p[2] - ear[2]], m = Math.hypot(...d) || 1;
      return ((d[0] * Math.cos(yaw) - d[1] * Math.sin(yaw)) / m) * 0.7;
    };
    const taut = Math.max(0, Math.min(1, (r.load - 30) / 420));
    this.puts(o.hums, holds ? 0.55 * taut ** 0.6 : 0.12 * taut, 62 + 150 * Math.sqrt(taut));
    this.puts(o.hiss, holds ? Math.min(0.35, runs * 0.16) : 0, 1500 + Math.min(2600, runs * 900));
    this.puts(o.wind, wind * 0.5, 260 + 420 * wind);
    this.puts(o.whistles, wind * wind * 0.05, 640 + 420 * wind);
    this.puts(o.far, comes * (1 - wind) * 0.3, 180 + 160 * comes, pan([ear[0] - 20, 0, ear[2] - 12]));
    this.puts(o.feet, Math.min(0.4, slides * 0.5), 240 + slides * 160);
    const caught = r.hung >= 1, at = caught ? said.hook : [said.spout[0], ear[1] - 1, said.spout[2]];
    this.puts(o.falls, (caught ? 0.34 : 0.14) * near(at, 1.4) * 3, caught ? 1250 : 2100, pan(at));
    const x = 118 + Math.max(0, r.water - 9), run = [Math.min(150, Math.max(118, Math.min(x, ear[0] + 2))), 13 - Math.max(0, x - 122) * 0.28, 94.4];
    this.puts(o.runs, r.water > 6 ? 0.1 * near(run, 1.2) * 2.4 : 0, 2300 + 500 * Math.sin(r.now * 2.2), pan(run));
  }

  burst(kind, f, q, loud, long, falls = 1, pan = 0) {
    if (!this.opens()) return;
    const { context, buffer, all } = this.on, t = context.currentTime, s = context.createBufferSource(), b = context.createBiquadFilter(), g = context.createGain(), p = context.createStereoPanner();
    s.buffer = buffer;
    b.type = kind;
    b.Q.value = q;
    b.frequency.setValueAtTime(f, t);
    b.frequency.exponentialRampToValueAtTime(Math.max(30, f * falls), t + long);
    p.pan.value = pan;
    g.gain.setValueAtTime(0, t);
    g.gain.linearRampToValueAtTime(loud, t + 0.006);
    g.gain.exponentialRampToValueAtTime(0.0005, t + long);
    s.connect(b).connect(g).connect(p).connect(all);
    s.start(t, (f * 0.013) % 2, long + 0.05);
    s.onended = () => [s, b, g, p].forEach((n) => n.disconnect());
  }

  tug(much) {
    this.burst('lowpass', 150, 3, 0.9 * much, 0.16, 0.5);
    this.burst('bandpass', 620, 3, 0.16 * much, 0.09, 0.7);
  }

  thud(much) {
    this.burst('lowpass', 110, 2, 1.1 * much, 0.24, 0.5);
  }

  clicks() {
    this.burst('bandpass', 760, 9, 1.1, 0.12, 0.8);
    this.burst('lowpass', 210, 4, 0.9, 0.2, 0.6);
  }

  creak(much) {
    if (!this.opens()) return;
    const { context, all } = this.on, t = context.currentTime, g = context.createGain(), b = context.createBiquadFilter(), c = context.createBiquadFilter(), long = 1.05, n = Math.floor(context.sampleRate * long), buffer = context.createBuffer(1, n, context.sampleRate), d = buffer.getChannelData(0);
    let phase = 0;
    for (let i = 0; i < n; i++) {
      const u = i / n, rate = 26 + 62 * u + 16 * Math.sin(u * 19) + 9 * Math.sin(u * 47);
      phase += rate / context.sampleRate;
      const k = phase - Math.floor(phase);
      d[i] = Math.exp(-k * 9) * Math.sin(k * 40) * (0.35 + 0.65 * u) * Math.min(1, (1 - u) * 12);
    }
    const s = context.createBufferSource();
    s.buffer = buffer;
    b.type = c.type = 'bandpass';
    b.frequency.value = 480;
    c.frequency.value = 1180;
    b.Q.value = c.Q.value = 3;
    g.gain.value = 2.4 * much;
    s.connect(b).connect(g);
    s.connect(c).connect(g);
    g.connect(all);
    s.start(t);
    s.onended = () => [s, b, c, g].forEach((v) => v.disconnect());
  }

  gone() {
    if (!this.on) return;
    for (const v of Object.values(this.on)) v?.s?.stop?.();
    this.on.all.disconnect();
    this.on = null;
  }
}
