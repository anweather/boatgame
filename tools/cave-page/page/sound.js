// What is heard on the test ground, made of noise and nothing else: one's own breath, which quickens before a place is narrow; steps, cloth on rock, a hand that closes on a hold; the torch; drops.
export class Heard {
  constructor() {
    const c = (this.c = new AudioContext()), long = c.sampleRate * 2, b = (this.noise = c.createBuffer(1, long, c.sampleRate)), d = b.getChannelData(0);
    let low = 0;
    for (let i = 0; i < long; i++) d[i] = (low = low * 0.55 + (Math.random() * 2 - 1) * 0.45);
    this.out = c.createGain();
    this.out.gain.value = 0.75;
    const echo = c.createConvolver(), room = c.createBuffer(2, c.sampleRate * 2.2, c.sampleRate);
    for (let k = 0; k < 2; k++) {
      const r = room.getChannelData(k);
      for (let i = 0; i < r.length; i++) r[i] = (Math.random() * 2 - 1) * Math.exp((-i / c.sampleRate) * 3.2) * Math.min(1, i / 900);
    }
    echo.buffer = room;
    this.wet = c.createGain();
    this.wet.gain.value = 0.2;
    this.out.connect(c.destination);
    this.out.connect(this.wet).connect(echo).connect(c.destination);
    this.breath = this.flows('bandpass', 700, 0.9);
    this.cloth = this.flows('bandpass', 1500, 0.6);
    this.fire = this.flows('lowpass', 420, 0.4);
    this.steps = 0;
    this.next = 1;
  }

  flows(type, at, q) {
    const s = this.c.createBufferSource(), f = this.c.createBiquadFilter(), g = this.c.createGain();
    Object.assign(s, { buffer: this.noise, loop: true });
    f.type = type;
    f.frequency.value = at;
    f.Q.value = q;
    g.gain.value = 0;
    s.connect(f).connect(g).connect(this.out);
    s.start();
    return { f: f.frequency, g: g.gain };
  }

  knock(at, loud, long, q = 1.2) {
    const t = this.c.currentTime, s = this.c.createBufferSource(), f = this.c.createBiquadFilter(), g = this.c.createGain();
    s.buffer = this.noise;
    f.type = 'bandpass';
    f.frequency.value = at;
    f.Q.value = q;
    g.gain.setValueAtTime(loud, t);
    g.gain.exponentialRampToValueAtTime(0.0005, t + long);
    s.connect(f).connect(g).connect(this.out);
    s.start(t, Math.random() * 1.5, long + 0.05);
  }

  hear(dt, { felt, body, torch, closed, lands, stroke }) {
    const t = this.c.currentTime, inward = felt.breath < 0.4, flow = inward ? Math.sin((felt.breath / 0.4) * Math.PI) : Math.sin(((felt.breath - 0.4) / 0.6) * Math.PI) ** 1.4;
    this.breath.g.setTargetAtTime(flow * felt.loud * (inward ? 0.5 : 0.62), t, 0.03);
    this.breath.f.setTargetAtTime(inward ? 1150 : 620, t, 0.05);
    this.cloth.g.setTargetAtTime(felt.scrapes * 0.3 * (0.6 + 0.4 * Math.sin(stroke * 14)), t, 0.05);
    this.fire.g.setTargetAtTime(torch.lit ? 0.05 + 0.12 * torch.flutter : 0, t, 0.1);
    this.wet.gain.setTargetAtTime(0.03 + 0.25 * (1 - felt.close), t, 0.4);
    this.steps += body.went;
    if (this.steps > (body.tall < 1.15 ? 0.42 : 0.68)) {
      this.steps = 0;
      if (body.Wet) this.knock(900, 0.16, 0.3, 0.6);
      else this.knock(body.tall < 0.7 ? 1900 : 230, body.tall < 0.7 ? 0.05 : 0.22, body.tall < 0.7 ? 0.2 : 0.09);
    }
    if (closed) this.knock(1700, 0.13, 0.08);
    if (lands > 0.3) this.knock(110, Math.min(0.9, 0.25 + lands * 0.2), 0.25);
    this.next -= dt;
    if (this.next < 0) {
      this.next = 0.8 + Math.random() * 4;
      this.knock(1500 + Math.random() * 1500, 0.02 + Math.random() * 0.03, 0.05, 9);
    }
  }
}
