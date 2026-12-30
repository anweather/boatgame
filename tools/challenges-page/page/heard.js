// What is heard: short made sounds by their number, and the friend's own words spoken aloud when one plays alone.
export class Heard {
  constructor() { this.last = 0; }

  wakes() {
    const Kind = window.AudioContext ?? window.webkitAudioContext;
    if (!Kind) return;
    if (this.air) return void (this.air.state === 'suspended' && this.air.resume());
    const a = (this.air = new Kind()), n = a.sampleRate, b = (this.hiss = a.createBuffer(1, n, n)), d = b.getChannelData(0);
    for (let i = 0; i < n; i++) d[i] = Math.random() * 2 - 1;
    this.out = a.createGain();
    this.out.gain.value = 0.35;
    this.out.connect(a.destination);
    const sea = a.createBufferSource(), low = a.createBiquadFilter(), g = a.createGain(), slow = a.createOscillator(), much = a.createGain();
    Object.assign(sea, { buffer: b, loop: true });
    low.frequency.value = 420;
    g.gain.value = 0.16;
    slow.frequency.value = 0.11;
    much.gain.value = 0.08;
    slow.connect(much).connect(g.gain);
    sea.connect(low).connect(g).connect(this.out);
    sea.start();
    slow.start();
  }

  noise(from, to, long, loud, q = 1) {
    const a = this.air, t = a.currentTime, s = a.createBufferSource(), f = a.createBiquadFilter(), g = a.createGain();
    s.buffer = this.hiss;
    f.type = 'bandpass';
    f.Q.value = q;
    f.frequency.setValueAtTime(from, t);
    f.frequency.exponentialRampToValueAtTime(to, t + long);
    g.gain.setValueAtTime(loud, t);
    g.gain.exponentialRampToValueAtTime(0.001, t + long);
    s.connect(f).connect(g).connect(this.out);
    s.start(t);
    s.stop(t + long);
  }

  tone(kind, from, to, long, loud, after = 0) {
    const a = this.air, t = a.currentTime + after, o = a.createOscillator(), g = a.createGain();
    o.type = kind;
    o.frequency.setValueAtTime(from, t);
    o.frequency.exponentialRampToValueAtTime(to, t + long);
    g.gain.setValueAtTime(0.0001, t);
    g.gain.linearRampToValueAtTime(loud, t + 0.015);
    g.gain.exponentialRampToValueAtTime(0.001, t + long);
    o.connect(g).connect(this.out);
    o.start(t);
    o.stop(t + long);
  }

  sounds(list) {
    if (!this.air || this.air.state !== 'running') return;
    for (const s of new Set(list)) {
      if (s === 1) this.noise(900, 300, 0.7, 1.1, 0.6);
      else if (s === 2) this.tone('sine', 130, 48, 0.22, 0.9);
      else if (s === 3) for (const [i, f] of [523, 659, 784, 1047].entries()) this.tone('triangle', f, f, 1.1, 0.35, i * 0.13);
      else if (s === 4) this.noise(1800, 200, 0.45, 1.5, 0.8);
      else if (s === 5) for (const k of [0, 0.2]) this.tone('sawtooth', 210, 120, 0.17, 0.3, k);
      else if (s === 6) this.tone('triangle', 420, 880, 0.24, 0.4);
      else if (s === 7) this.noise(300, 1900, 0.5, 0.9, 0.9);
      else if (s === 8) this.tone('sawtooth', 95, 140, 0.2, 0.08);
      else if (s === 9) this.tone('square', 900, 500, 0.05, 0.12);
      else if (s === 10) this.noise(4200, 1600, 1.1, 0.35, 0.5);
    }
  }

  says(words, who) {
    if (!this.air) return;
    if (!window.speechSynthesis || !speechSynthesis.getVoices().length) return void (this.air.state === 'running' && words.split(' ').slice(0, 4).forEach((w, i) => this.tone('triangle', who ? 300 : 210, (who ? 300 : 210) * (w.length % 2 ? 1.25 : 0.85), 0.16, 0.3, i * 0.17)));
    speechSynthesis.cancel();
    const u = new SpeechSynthesisUtterance(words), voices = speechSynthesis.getVoices().filter((v) => /^en/i.test(v.lang));
    u.voice = voices[who % Math.max(1, voices.length)] ?? null;
    u.lang = 'en';
    u.rate = 1.15;
    u.pitch = who ? 1.15 : 0.8;
    speechSynthesis.speak(u);
  }
}
