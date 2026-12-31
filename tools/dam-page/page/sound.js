// What is heard at the dam (701): the overflow and the sluice, each louder the nearer and the more water runs, duller the farther; the stream; the horn in the gatehouse's gable, blown by the first water; the wheel's ratchet. The falls are the game's own river recipes where the page was given them, else made here.
let air = null, voices = {}, knocked = 0, blown = 0;
const given = window.damSounds ?? {};

async function loop(name, dull) {
  let clip;
  if (given[name]) clip = await air.decodeAudioData(Uint8Array.from(atob(given[name]), (c) => c.charCodeAt(0)).buffer);
  else {
    clip = air.createBuffer(1, air.sampleRate * 6, air.sampleRate);
    const d = clip.getChannelData(0);
    let low = 0, seed = 9;
    for (let k = 0; k < d.length; k++) { seed = (seed * 16807) % 2147483647; low += (seed / 1073741823.5 - 1 - low) * dull; d[k] = low * (0.5 / Math.sqrt(dull)); }
    for (let k = 0; k < 4000; k++) d[k] = d[k] * (k / 4000) + d[d.length - 4000 + k] * (1 - k / 4000);
  }
  const from = air.createBufferSource(), soft = air.createBiquadFilter(), loud = air.createGain(), side = air.createStereoPanner();
  Object.assign(from, { buffer: clip, loop: true });
  soft.type = 'lowpass';
  loud.gain.value = 0;
  from.connect(soft).connect(loud).connect(side).connect(air.destination);
  from.start(0, Math.random() * clip.duration);
  return { soft, loud, side };
}

export function begins() {
  if (air) return air.resume();
  air = new AudioContext();
  for (const [name, clip, dull] of [['spill', 'loop4', 0.35], ['sluice', 'loop3', 0.12], ['stream', 'loop1', 0.5]]) loop(clip, dull).then((v) => { voices[name] = v; });
}

function place(v, at, eye, yaw, strength, reach) {
  if (!v) return;
  const d = [at[0] - eye[0], at[1] - eye[1], at[2] - eye[2]], far = Math.hypot(...d), loud = strength / (1 + (far / reach) ** 1.5), t = air.currentTime + 0.12, side = (d[0] * Math.cos(yaw) - d[2] * Math.sin(yaw)) / Math.max(far, 4);
  v.loud.gain.linearRampToValueAtTime(Math.min(0.9, loud), t);
  v.soft.frequency.linearRampToValueAtTime(Math.max(350, 9000 / (1 + far / 70)), t);
  v.side.pan.linearRampToValueAtTime(Math.max(-0.8, Math.min(0.8, side * 0.8)), t);
}

function tone(from, to, seconds, loud, kind) {
  const o = air.createOscillator(), g = air.createGain(), f = air.createBiquadFilter(), t = air.currentTime;
  o.type = kind;
  o.frequency.setValueAtTime(from, t);
  o.frequency.linearRampToValueAtTime(to, t + seconds * 0.25);
  f.type = 'lowpass';
  f.frequency.value = to * 5;
  g.gain.setValueAtTime(0, t);
  g.gain.linearRampToValueAtTime(loud, t + seconds * 0.2);
  g.gain.setValueAtTime(loud, t + seconds * 0.6);
  g.gain.linearRampToValueAtTime(0, t + seconds);
  o.connect(f).connect(g).connect(air.destination);
  o.start();
  o.stop(t + seconds + 0.05);
}

export function heard(state, water, flows, isle, dt) {
  if (!air || air.state !== 'running') return;
  const eye = state.eye, inside = eye[2] > -112 && eye[1] < 36 ? 0.45 : 1;
  place(voices.spill, [17, 14, -142], eye, state.yaw, 0.75 * flows.spilt * inside, 26);
  place(voices.sluice, [flows.lands[0][0], 7, flows.lands[0][1]], eye, state.yaw, 1.3 * Math.sqrt(flows.shown) * inside, 40);
  place(voices.stream, [5, 3, Math.max(-236, Math.min(-150, eye[2]))], eye, state.yaw, 0.30 + 0.4 * water.flood, 12);
  knocked += state.turned ? dt : 0;
  if (knocked > 0.42) { knocked = 0; tone(170, 95, 0.09, 0.12, 'square'); }
  blown -= dt;
  if (water.Horn && blown <= 0) { blown = 5.2; const far = Math.hypot(eye[0] - isle.wheel[0], eye[1] - 36, eye[2] - isle.wheel[2]); tone(104, 117, 3.4, 0.34 / (1 + far / 90), 'sawtooth'); tone(156, 175.5, 3.4, 0.12 / (1 + far / 90), 'sawtooth'); }
}
