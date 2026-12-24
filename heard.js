// What is heard on the black river, made here by sums but for two recordings (the rapids' stream, the people of the town at the end; both public domain): water along the logs by how fast it goes, the mouth that swallows, the race's hiss, the fall's low roar from far off and round corners, drops, rain in a great dark room, wood on stone, the pole, the rope, one's own breath; with the echo's length and how dull it is taken from the size of the place. Nothing sudden, nothing that rings.
const Places = [
  { at: [-60, 4.4, -95], kind: 'gulp', loud: 0.85, near: 5, far: 52 }, { at: [-70, 4, -95], kind: 'surf', loud: 0.22, near: 20, far: 90 }, { at: [161, 0, -44], kind: 'roar', loud: 1.25, near: 9, far: 105 }, { at: [161, -4, -42], kind: 'hiss', loud: 0.55, near: 6, far: 40 },
  { at: [172, 3, -102], kind: 'hiss', loud: 0.3, near: 6, far: 46 }, { at: [190, 2.2, -103], kind: 'rapid', loud: 0.7, near: 7, far: 46 }, { at: [208, 1.4, -96], kind: 'rapid', loud: 0.7, near: 7, far: 40 }, { at: [252, 14, -84], kind: 'rain', loud: 0.55, near: 16, far: 40 },
  { at: [60, 3.8, -115], kind: 'lap', loud: 0.35, near: 4, far: 24 }, { at: [372, 10, -4], kind: 'town', loud: 1.1, near: 22, far: 84 },
];
const Drops = [[6, 3.6, -130, 4.1], [22, 3.6, -121, 5.3], [33, 3.6, -128, 3.7], [84, 3.5, -106, 6.1], [92, 4, -100, 4.3], [108, 3.4, -98, 7.3], [134, 3.3, -92, 5.9], [149, 3.2, -103, 4.7], [262, 0.4, -75, 3.3], [285, 0.3, -69, 4.9], [303, 0.2, -52, 6.7], [257, -5.5, 8, 5.1]];

const Recorded = { rapid: { file: 'clip-stream.json', loop: [0.15, 20], pace: 0.8 }, town: { file: 'clip-market.json', loop: [0.15, 26], pace: 0.94 } };
const facing = ([x, y, z]) => [x, y, -z];

export class Heard {
  constructor(c) {
    Object.assign(this, { c, next: Drops.map((_, i) => c.currentTime + 1 + i * 0.7), breathAt: 0, beat: 0, walked: 0, knocked: 0 });
    this.all = c.createGain();
    this.all.gain.value = 0.75;
    const press = c.createDynamicsCompressor();
    Object.assign(press.threshold, { value: -16 });
    this.dull = c.createBiquadFilter();
    this.dull.frequency.value = 18000;
    this.dry = c.createGain();
    this.dry.connect(this.dull).connect(this.all).connect(press).connect(c.destination);
    const n = c.sampleRate * 23;
    this.noise = c.createBuffer(1, n, c.sampleRate);
    const d = this.noise.getChannelData(0);
    for (let i = 0; i < n; i++) d[i] = Math.random() * 2 - 1;
    this.clips = Object.fromEntries(Object.entries(Recorded).map(([kind, { file }]) => [kind, this.fetched(file)]));
    this.ready = Promise.all(Object.values(this.clips));
    this.wets = [[0.4, 0.6], [1.6, 0.5], [5.2, 0.5]].map(([long, loud]) => {
      const v = c.createConvolver(), g = c.createGain();
      v.buffer = this.echo(long);
      g.gain.value = 0;
      this.dry.connect(v).connect(g).connect(this.dull);
      return Object.assign(g, { most: loud });
    });
    this.places = Places.map((p) => {
      const pan = c.createPanner(), g = this.runs(p.kind), low = c.createBiquadFilter();
      low.frequency.value = 9000;
      Object.assign(pan, { panningModel: 'equalpower', distanceModel: 'linear', refDistance: p.near, maxDistance: p.far, rolloffFactor: 1 });
      [pan.positionX.value, pan.positionY.value, pan.positionZ.value] = facing(p.at);
      g.gain.value = 0;
      g.connect(low).connect(pan).connect(this.dry);
      return { ...p, g, low };
    });
    this.beds = Object.fromEntries(['lap', 'rapid', 'wind', 'sea', 'scrape'].map((k) => {
      const g = this.runs(k);
      g.gain.value = 0;
      g.connect(this.dry);
      return [k, g];
    }));
  }

  async fetched(file) {
    const text = await (await fetch(file)).json();
    return this.c.decodeAudioData(Uint8Array.from(atob(text), (s) => s.charCodeAt(0)).buffer);
  }

  plays(kind) {
    const out = this.c.createGain(), { loop: [from, long], pace } = Recorded[kind];
    this.clips[kind].then((buffer) => {
      const s = this.c.createBufferSource();
      Object.assign(s, { buffer, loop: true, loopStart: from, loopEnd: from + long });
      s.playbackRate.value = pace;
      s.connect(out);
      s.start(0, from + Math.random() * long);
    });
    return out;
  }

  echo(long) {
    const c = this.c, n = Math.round(c.sampleRate * long), b = c.createBuffer(2, n, c.sampleRate);
    for (let k = 0; k < 2; k++) {
      const d = b.getChannelData(k);
      let low = 0;
      for (let i = 0, from = Math.round(c.sampleRate * Math.min(0.12, long * 0.03)); i < n; i++) {
        low += (Math.random() * 2 - 1 - low) * (0.45 * Math.exp((-3 * i) / n) + 0.03);
        d[i] = i < from ? 0 : low * Math.exp((-6 * i) / n) * 0.35;
      }
    }
    return b;
  }

  runs(kind) {
    if (Recorded[kind]) return this.plays(kind);
    const c = this.c, s = c.createBufferSource(), sway = c.createGain(), out = c.createGain();
    const [type, frequency, q, pace, ...sways] = {
      gulp: ['lowpass', 210, 2.4, 0.5, [0.31, 0.5], [0.83, 0.45], [1.9, 0.2]], surf: ['lowpass', 520, 0.3, 0.8, [0.13, 0.5], [0.09, 0.3]], sea: ['lowpass', 480, 0.3, 0.8, [0.11, 0.5]], roar: ['lowpass', 150, 0.8, 0.45, [0.21, 0.1], [0.67, 0.08]], hiss: ['highpass', 1500, 0.3, 1, [0.9, 0.12]],
      rain: ['highpass', 2300, 0.2, 1, [0.17, 0.2]], lap: ['bandpass', 330, 0.9, 0.7, [0.62, 0.55], [1.13, 0.45]], wind: ['bandpass', 240, 2.2, 1, [0.17, 0.4], [0.31, 0.2]], scrape: ['bandpass', 190, 1.6, 0.6, [5.3, 0.3], [8.1, 0.3]],
    }[kind], f = c.createBiquadFilter(), top = c.createBiquadFilter();
    Object.assign(f, { type });
    top.frequency.value = 6000;
    f.frequency.value = frequency;
    f.Q.value = q;
    s.buffer = this.noise;
    s.loop = true;
    s.playbackRate.value = pace;
    for (const [rate, much] of sways) {
      const o = c.createOscillator(), g = c.createGain();
      o.frequency.value = rate;
      g.gain.value = much;
      o.connect(g).connect(sway.gain);
      o.start();
    }
    sway.gain.value = 0.55;
    s.connect(f).connect(top).connect(sway).connect(out);
    s.start(0, Math.random() * 5);
    return out;
  }

  puff(long, frequency, q, loud, at = null, type = 'bandpass', slow = 0.01) {
    const c = this.c, now = c.currentTime, s = c.createBufferSource(), f = c.createBiquadFilter(), g = c.createGain();
    s.buffer = this.noise;
    f.type = type;
    f.frequency.value = frequency;
    f.Q.value = q;
    g.gain.setValueAtTime(0, now);
    g.gain.linearRampToValueAtTime(loud, now + slow);
    g.gain.exponentialRampToValueAtTime(0.0001, now + long);
    s.connect(f).connect(g);
    let to = g;
    if (at) {
      to = c.createPanner();
      Object.assign(to, { panningModel: 'equalpower', distanceModel: 'inverse', refDistance: 1.8, rolloffFactor: 1 });
      [to.positionX.value, to.positionY.value, to.positionZ.value] = facing(at);
      g.connect(to);
    }
    to.connect(this.dry);
    s.start(now, Math.random() * 5, long + 0.05);
    s.onended = () => to.disconnect();
  }

  step(dt, { eye, way, crew, raft, run, room, roof, rain, lit }) {
    const c = this.c, l = c.listener, now = c.currentTime, soft = (g, v, t = 0.4) => g.gain.setTargetAtTime(v, now, t), speed = Math.hypot(raft.vel.x, raft.vel.y), aboard = crew.where === 0;
    if (l.positionX) {
      [l.positionX.value, l.positionY.value, l.positionZ.value] = facing(eye);
      [l.forwardX.value, l.forwardY.value, l.forwardZ.value] = facing(way);
    } else l.setPosition(...facing(eye));
    const low = aboard && roof < 1.1, shares = low || room < 1.6 ? [1, 0.12, 0] : room < 5 ? [0.35, 1, 0.1] : [0.08, 0.4, 1], day = eye[0] < -62;
    this.wets.forEach((g, i) => soft(g, day ? 0.02 : g.most * shares[i], 0.5));
    this.dull.frequency.setTargetAtTime(crew.body.under ? 320 : low ? 2600 : 18000, now, 0.25);
    for (const p of this.places) {
      const inside = p.kind === 'roar' ? eye[0] > 62 && eye[0] < 215 : p.kind === 'town' ? eye[0] > 300 : p.kind === 'rapid' || p.kind === 'hiss' ? eye[0] > 95 : p.kind === 'rain' ? eye[0] > 205 : true;
      soft(p.g, inside ? p.loud : 0, 0.8);
      p.low.frequency.setTargetAtTime(Math.max(260, 9000 * Math.exp(-Math.max(0, Math.hypot(p.at[0] - eye[0], p.at[2] - eye[2]) - p.near) / 13)), now, 0.4);
    }
    const water = run.Current(eye[0], raft.at.y, eye[2]), quick = Math.hypot(water.x, water.y);
    soft(this.beds.lap, aboard ? 0.05 + 0.07 * Math.min(1.5, quick) : 0.03);
    soft(this.beds.rapid, Math.min(0.5, raft.whiteHere * 0.55), 0.2);
    soft(this.beds.sea, day ? 0.2 : 0);
    soft(this.beds.wind, day ? 0.03 : 0.012 + 0.02 * Math.max(0, 1 - room / 2), 0.8);
    soft(this.beds.scrape, raft.scrapes > 0.2 && speed > 0.05 ? Math.min(0.5, 0.12 + speed * 0.3) : 0, 0.08);
    if (raft.knocked > 0.2 && raft.knocked > this.knocked + 0.05) for (const [f, q, k] of [[74, 6, 1.6], [131, 9, 0.9], [212, 12, 0.4]]) this.puff(0.5, f, q, raft.knocked * k, null, 'bandpass', 0.006);
    if (raft.mastBroken && !this.broke) {
      this.broke = true;
      for (let i = 0; i < 7; i++) setTimeout(() => this.puff(0.16 + i * 0.03, 900 - i * 90, 2.2, 0.5 - i * 0.04, null, 'bandpass', 0.003), i * 46);
    }
    this.knocked = raft.knocked;
    Drops.forEach(([x, y, z, beat], i) => {
      if (now < this.next[i]) return;
      this.next[i] = now + beat * (0.85 + 0.3 * Math.random());
      if (Math.hypot(x - eye[0], z - eye[2]) < 40) this.puff(0.09, 560 + (i % 4) * 120, 5, 0.5, [x, y, z], 'bandpass', 0.002);
    });
    if (rain && Math.random() < dt * 9) this.puff(0.05, 1300 + Math.random() * 900, 2, 0.07, [eye[0] + (Math.random() - 0.5) * 6, raft.at.y, eye[2] + (Math.random() - 0.5) * 6], 'bandpass', 0.002);
    const beat = Math.floor(crew.beat), does = crew.does;
    if (does && beat !== this.beat) {
      if (does === 1) this.puff(0.07, 420, 4, 0.32, null, 'bandpass', 0.003);
      if (does === 1 || does === 3) this.puff(0.8, 520, 0.6, 0.15, null, 'bandpass', 0.24);
      if (does === 2) this.puff(0.09, 300, 5, 0.45, null, 'bandpass', 0.003);
      if (does === 4 || does === 5) this.puff(0.5, 800, 0.5, 0.07, null, 'bandpass', 0.18);
      if (does === 6 || does === 7) this.puff(0.35, 260, 7, 0.16, null, 'bandpass', 0.12);
      if (does === 8) this.puff(1.1, 620, 0.7, 0.12, null, 'bandpass', 0.4);
    }
    this.beat = does ? beat : -1;
    if (crew.body.gone - this.walked > 0.68) {
      this.walked = crew.body.gone;
      if (!aboard) this.puff(crew.body.swims ? 0.5 : 0.12, crew.body.swims ? 380 : 230, 0.8, crew.body.swims ? 0.09 : 0.3, null, 'bandpass', crew.body.swims ? 0.12 : 0.01);
    }
    if (this.lit && !lit) this.puff(0.7, 2600, 0.6, 0.16, null, 'bandpass', 0.02);
    this.lit = lit;
    const tight = low ? 1 : !lit && !day ? 0.8 : raft.whiteHere;
    if (!crew.body.under && now > this.breathAt) {
      this.out = !this.out;
      const long = 1.9 - tight * 0.75;
      this.breathAt = now + long;
      this.puff(long * 0.9, this.out ? 520 : 880, 0.9, 0.014 + tight * 0.045, null, 'bandpass', long * 0.35);
    }
  }
}
