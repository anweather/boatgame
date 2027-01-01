function hearing() {
  let air = null, all = null, on = false, loops = {}, made = {}, next = 0, gull = 6, nth = 0;
  const seeded = (n) => { let s = n; return () => { s = (s * 16807) % 2147483647; return s / 2147483647; }; };
  function clip(seconds, fill) { const b = air.createBuffer(1, Math.round(seconds * air.sampleRate), air.sampleRate); fill(b.getChannelData(0), air.sampleRate); return b; }
  function loop(seconds, salt, fill) {
    return clip(seconds, (d, rate) => { const meets = Math.round(1.5 * rate), long = new Float32Array(d.length + meets); fill(long, rate, seeded(salt)); for (let k = 0; k < d.length; k++) d[k] = k < meets ? long[k] * Math.sqrt(k / meets) + long[d.length + k] * Math.sqrt(1 - k / meets) : long[k]; });
  }
  const ring = (d, rate, from, hz, dies, loud, turn = 0) => { for (let k = Math.round(from * rate), n = 0; k < d.length && n < dies * 7 * rate; k++, n++) d[k] += loud * Math.exp(-n / rate / dies) * Math.sin(6.28318 * hz * n / rate + turn); };
  function sounds() {
    made.surf = loop(17, 11, (d, rate, u) => { let a = 0, b = 0, c = 0; for (let k = 0; k < d.length; k++) { const t = k / rate, w = u() * 2 - 1, swells = 0.35 + 0.65 * Math.max(0, Math.sin(t * 0.74) * 0.6 + Math.sin(t * 1.11 + 1) * 0.4) ** 1.3; a += (w - a) * 0.02; b += (w - b) * 0.12; c += (w - c) * 0.5; d[k] = (a * 2.6 * (0.6 + 0.4 * swells) + b * 0.55 * swells + (w - c) * 0.05 * swells * swells) * 0.8; } });
    made.wind = loop(13, 12, (d, rate, u) => { let a = 0, b = 0; for (let k = 0; k < d.length; k++) { const t = k / rate, w = u() * 2 - 1; a += (w - a) * (0.03 + 0.015 * Math.sin(t * 0.9) + 0.008 * Math.sin(t * 2.3)); b += (a - b) * 0.006; d[k] = (a - b) * 1.7; } });
    made.hum = loop(9, 13, (d, rate, u) => { let a = 0, v = 0, p = 0; for (let k = 0; k < d.length; k++) { const t = k / rate, w = u() * 2 - 1, hz = 118 + 7 * Math.sin(t * 0.8) + 3 * Math.sin(t * 2.1), f = 2 * Math.sin(3.14159 * hz / rate); a += (w - a) * 0.2; v += f * (a - p - 0.008 * v); p += f * v; d[k] = p * 0.05; } });
    for (let n = 0; n < 5; n++) {
      made[`knock${n}`] = clip(0.5, (d, rate) => { const u = seeded(40 + n), base = 92 + 17 * n; [[1, 0.055, 0.5], [2.71, 0.035, 0.26], [4.9, 0.02, 0.16], [7.3, 0.012, 0.09]].forEach(([m, dies, loud]) => ring(d, rate, 0, base * m * (0.97 + 0.06 * u()), dies, loud)); let a = 0; for (let k = 0; k < 0.03 * rate; k++) { a += (u() * 2 - 1 - a) * 0.35; d[k] += a * 0.5 * (1 - k / (0.03 * rate)); } });
      made[`creak${n}`] = clip(0.75, (d, rate) => { const u = seeded(70 + n), body = 380 + 95 * n; let t = 0.02, pitch = 42 + 9 * n; while (t < 0.62) { const s = t / 0.64, loud = Math.sin(3.14159 * s) ** 1.4 * (0.6 + 0.4 * u()); ring(d, rate, t, body * (0.98 + 0.04 * u()), 0.008, 0.17 * loud); ring(d, rate, t, body * 2.37, 0.004, 0.12 * loud); ring(d, rate, t, body * 4.1, 0.002, 0.07 * loud); pitch *= 1 + 0.03 * (u() - 0.35); t += (1 / pitch) * (0.9 + 0.2 * u()); } });
      made[`stone${n}`] = clip(0.16, (d, rate) => { const u = seeded(90 + n); [1500, 2900, 4300].forEach((hz, k) => ring(d, rate, 0, hz * (0.85 + 0.3 * u()), 0.007 / (k + 1), 0.3 / (k + 1))); let a = 0; for (let k = 0; k < d.length; k++) { a += (u() * 2 - 1 - a) * 0.3; d[k] += a * 0.35 * Math.exp(-k / rate / 0.022); } });
    }
    made.plop = clip(0.5, (d, rate) => { let turn = 0; for (let k = 0; k < d.length; k++) { const t = k / rate; turn += 6.28318 * (420 + 900 * Math.min(1, t / 0.07)) / rate; d[k] = 0.4 * Math.sin(turn) * Math.exp(-t / 0.045); } });
    made.splash = clip(2.4, (d, rate) => { const u = seeded(5); let a = 0, b = 0; for (let k = 0; k < d.length; k++) { const t = k / rate, w = u() * 2 - 1; a += (w - a) * 0.05; b += (w - b) * 0.35; d[k] = (a * 3 * Math.exp(-t / 0.3) + b * 0.8 * Math.exp(-t / 0.55)) * Math.min(1, t / 0.01); } });
    made.bell = clip(9, (d, rate) => { [[0.5, 3.2, 0.2], [1, 2.6, 0.3], [1.19, 2.1, 0.2], [1.5, 1.6, 0.13], [2, 1.5, 0.22], [2.66, 0.9, 0.1], [3.01, 0.7, 0.09], [4.1, 0.4, 0.07], [5.4, 0.25, 0.05]].forEach(([m, dies, loud]) => { ring(d, rate, 0, 311 * m, dies, loud * 0.7); ring(d, rate, 0, 311 * m * 1.0023, dies, loud * 0.4); }); });
    made.gull = clip(1.7, (d, rate) => { const u = seeded(8); for (let c = 0; c < 3; c++) { let turn = 0; const from = 0.05 + c * 0.5, long = 0.36 - 0.05 * c; for (let k = 0; k < long * rate; k++) { const s = k / rate / long, hz = 980 + 620 * Math.sin(3.14159 * Math.min(1, s * 1.25)) - 260 * s; turn += 6.28318 * hz / rate; d[Math.round(from * rate) + k] += 0.16 * Math.sin(3.14159 * s) * (Math.sin(turn) + 0.6 * Math.sin(2 * turn) + 0.4 * Math.sin(3 * turn) + 0.25 * (u() - 0.5)); } } });
  }
  const put = (panner, p) => { [panner.positionX.value, panner.positionY.value, panner.positionZ.value] = p; };
  function begun() {
    air = new AudioContext();
    all = new GainNode(air, { gain: 0.8 });
    const soft = new DynamicsCompressorNode(air, { threshold: -14, ratio: 5 });
    all.connect(soft).connect(air.destination);
    sounds();
    for (const name of ['surf', 'wind', 'hum']) {
      const source = new AudioBufferSourceNode(air, { buffer: made[name], loop: true }), dull = new BiquadFilterNode(air, { type: 'lowpass', frequency: 4000 }), loud = new GainNode(air, { gain: 0 }), at = name === 'wind' ? new GainNode(air) : new PannerNode(air, { panningModel: 'HRTF', rolloffFactor: 0 });
      source.connect(dull).connect(loud).connect(at).connect(all);
      source.start();
      loops[name] = { dull, loud, at };
    }
  }
  return {
    get on() { return on; },
    turn(now) { on = now; if (on && !air) begun(); else if (air) air[on ? 'resume' : 'suspend'](); },
    play(name, p, eye, near, loud, rate = 1) {
      if (!on || !air) return;
      const far = Math.hypot(p[0] - eye[0], p[1] - eye[1], p[2] - eye[2]), at = new PannerNode(air, { panningModel: 'HRTF', rolloffFactor: 0 }), gain = new GainNode(air, { gain: loud * Math.min(1, near / Math.max(far, 0.1)) }), source = new AudioBufferSourceNode(air, { buffer: made[name] ?? made[`${name}${nth++ % 5}`], playbackRate: rate });
      put(at, p);
      source.connect(gain).connect(at).connect(all);
      source.start(air.currentTime + Math.min(far / 340, 0.6));
    },
    step(eye, yaw, gust, hums, under, inside, clock, foot, rope) {
      if (!on || !air) return;
      const e = air.listener, f = [Math.sin(yaw), 0, Math.cos(yaw)];
      if (e.positionX) { [e.positionX.value, e.positionY.value, e.positionZ.value] = eye; [e.forwardX.value, e.forwardY.value, e.forwardZ.value] = f; } else { e.setPosition(...eye); e.setOrientation(...f, 0, 1, 0); }
      if (air.currentTime < next) return;
      next = air.currentTime + 0.1;
      const to = (p, v, over = 0.25) => p.setTargetAtTime(v, air.currentTime, over), high = Math.max(eye[1], 0), dull = under ? 0.06 : 1;
      put(loops.surf.at, foot);
      to(loops.surf.loud.gain, (0.16 + 0.75 / (1 + high / 11)) * (inside ? 0.45 : 1) * (0.8 + gust * 0.03));
      to(loops.surf.dull.frequency, (700 + 6500 / (1 + high / 9)) * dull * (inside ? 0.4 : 1));
      to(loops.wind.loud.gain, under ? 0 : Math.min(0.03 + 0.045 * gust, 0.95) * (inside ? 0.25 : 1));
      to(loops.wind.dull.frequency, 350 + 170 * gust);
      put(loops.hum.at, rope);
      to(loops.hum.loud.gain, under ? 0 : hums * 0.5 / Math.max(1, Math.hypot(rope[0] - eye[0], rope[2] - eye[2]) * 0.6));
      if (clock > gull && gust < 14) { gull = clock + 9 + 8 * ((nth * 0.618) % 1); this.play('gull', [foot[0] + 14 - 9 * (nth++ % 4), Math.max(8, high - 14), foot[2] + 10], eye, 16, 0.5, 0.92 + 0.05 * (nth % 4)); }
    },
  };
}
