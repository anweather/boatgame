// The sound tool's numbers on made sounds (T179): a steady 1 kHz tone is bright at 1 kHz, its energy in the 1k-3k band (a pure tone sits on the edge), not noisy, steady and alike in its halves; a made white noise is bright near the middle of the band, spread over the high bands and noisy; a click that fades is quick to start and fades; a tone pulsing twice a second has a rhythm of half a second; quiet ringing blips over the noise are counted as events, the noise alone hardly at all. The fingerprint (T181): noise swelling slowly swings and has no tones, the same with bubbles on it has tones and events, a short piece of it looped repeats; the blind page's order is fixed by its seed and its files say nothing of which is real. Skipped where the sound tool's Python is absent.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { mkdtempSync, writeFileSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { python, numbers, runTool, pairsInOrder, blindPage, seeded } from './sound.mjs';

const rate = 22050;
const none = !python();

function wav(file, samples) {
  const b = Buffer.alloc(44 + samples.length * 2);
  b.write('RIFF', 0);
  b.writeUInt32LE(36 + samples.length * 2, 4);
  b.write('WAVEfmt ', 8);
  b.writeUInt32LE(16, 16);
  b.writeUInt16LE(1, 20);
  b.writeUInt16LE(1, 22);
  b.writeUInt32LE(rate, 24);
  b.writeUInt32LE(rate * 2, 28);
  b.writeUInt16LE(2, 32);
  b.writeUInt16LE(16, 34);
  b.write('data', 36);
  b.writeUInt32LE(samples.length * 2, 40);
  samples.forEach((v, i) => b.writeInt16LE(Math.round(Math.max(-1, Math.min(1, v)) * 32767), 44 + i * 2));
  writeFileSync(file, b);
  return file;
}

function made(seconds, f) {
  const out = new Array(Math.round(seconds * rate));
  for (let i = 0; i < out.length; i++) out[i] = f(i / rate, i);
  return out;
}

let seed = 12345;
const white = () => {
  seed = (seed * 1103515245 + 12345) % 2147483648;
  return seed / 1073741824 - 1;
};

test('the sound tool measures made sounds', { skip: none && 'no Python for the sound tool here' }, () => {
  const dir = mkdtempSync(path.join(tmpdir(), 'sound-'));
  try {
    const tone = numbers(wav(path.join(dir, 'tone.wav'), made(4, (t) => 0.5 * Math.sin(2 * Math.PI * 1000 * t))));
    assert.ok(Math.abs(tone.bright_hz - 1000) < 60, `tone bright ${tone.bright_hz}`);
    assert.ok(tone.bands_pct['300-1k'] + tone.bands_pct['1k-3k'] > 98, JSON.stringify(tone.bands_pct));
    assert.ok(tone.noisiness < 0.05, `tone noisiness ${tone.noisiness}`);
    assert.ok(Math.abs(tone.loud_db - -9) < 0.3, `tone loud ${tone.loud_db}`);
    assert.ok(tone.swing_db < 1, `tone swing ${tone.swing_db}`);
    assert.ok(tone.halves_differ_db < 2, `tone halves ${tone.halves_differ_db}`);

    const noise = numbers(wav(path.join(dir, 'noise.wav'), made(4, () => 0.3 * white())));
    assert.ok(noise.bright_hz > 4500 && noise.bright_hz < 6500, `noise bright ${noise.bright_hz}`);
    assert.ok(noise.bands_pct['3k-6k'] + noise.bands_pct['over 6k'] > 70, JSON.stringify(noise.bands_pct));
    assert.ok(noise.noisiness > 0.5, `noise noisiness ${noise.noisiness}`);
    assert.ok(noise.swing_db < 2, `noise swing ${noise.swing_db}`);

    const click = numbers(wav(path.join(dir, 'click.wav'), made(2, (t) => (t < 0.5 ? 0 : 0.8 * white() * Math.exp(-(t - 0.5) / 0.05)))));
    assert.ok(click.attack_ms <= 20, `click attack ${click.attack_ms}`);
    assert.ok(click.fade_ms > 50 && click.fade_ms < 250, `click fade ${click.fade_ms}`);

    const pulse = numbers(wav(path.join(dir, 'pulse.wav'), made(8, (t) => 0.5 * Math.sin(2 * Math.PI * 300 * t) * (0.5 + 0.5 * Math.sin(2 * Math.PI * 2 * t)))));
    assert.ok(Math.abs(pulse.rhythm_s - 0.5) < 0.06, `pulse rhythm ${pulse.rhythm_s}`);
    assert.ok(pulse.swing_db > 10, `pulse swing ${pulse.swing_db}`);

    const blips = [];
    for (let k = 0; k < 4 * 20; k++) blips.push([k / 20 + 0.013 * ((k * 7) % 5), 400 + ((k * 389) % 2400)]);
    const blipped = numbers(wav(path.join(dir, 'blipped.wav'), made(4, (t) => {
      let v = 0.1 * white();
      for (const [at, hz] of blips) if (t >= at && t < at + 0.05) v += 0.06 * Math.sin(2 * Math.PI * hz * (t - at)) * Math.exp(-(t - at) / 0.008);
      return v;
    })));
    assert.ok(noise.events_per_s < 4, `noise events ${noise.events_per_s}`);
    assert.ok(blipped.events_per_s > 3 * Math.max(noise.events_per_s, 1), `blips heard as events ${blipped.events_per_s}, noise ${noise.events_per_s}`);
  } finally {
    rmSync(dir, { recursive: true, force: true });
  }
});

test('the fingerprint tells swelling noise from the same with bubbles and from a short loop', { skip: none && 'no Python for the sound tool here' }, () => {
  const dir = mkdtempSync(path.join(tmpdir(), 'sound-'));
  try {
    const unit = seeded(5);
    const swell = made(20, (t) => 0.1 * (2 * unit() - 1) * (0.6 + 0.4 * Math.sin(2 * Math.PI * t / 7)));
    const piece = swell.slice(0, 3 * rate);
    const fp = (name, x) => JSON.parse(runTool('fingerprint.py', ['one', wav(path.join(dir, name), x)]));
    const plain = fp('swell.wav', swell);
    const bubbles = fp('bubbles.wav', swell.map((v, i) => {
      const t = i / rate, k = Math.floor(t * 25), at = k / 25, hz = 500 + ((k * 389) % 2000);
      return v + 0.05 * Math.sin(2 * Math.PI * hz * (t - at)) * Math.exp(-(t - at) / 0.008);
    }));
    const looped = fp('looped.wav', swell.map((_, i) => piece[i % piece.length]));
    assert.ok(plain.swing > 1, `swing ${plain.swing}`);
    assert.ok(plain.tonal < Math.log10(4), `tonal ${plain.tonal}`);
    assert.ok(bubbles.tonal > plain.tonal + 0.3, `bubbles' tonal ${bubbles.tonal} over ${plain.tonal}`);
    assert.ok(bubbles.events > plain.events, `bubbles' events ${bubbles.events} over ${plain.events}`);
    assert.ok(looped.repeats > 0.9 && plain.repeats < 0.5, `repeats ${looped.repeats} and ${plain.repeats}`);
  } finally {
    rmSync(dir, { recursive: true, force: true });
  }
});

test('the blind page keeps its order by its seed and its files name nothing', () => {
  const pairs = Array.from({ length: 12 }, (_, i) => ({ title: `s${i}`, real: `/r/real-${i}.wav`, ours: `/o/ours-${i}.wav` }));
  const a = pairsInOrder(pairs, 181).map((p) => p.realFirst);
  assert.deepEqual(a, pairsInOrder(pairs, 181).map((p) => p.realFirst));
  assert.notDeepEqual(a, pairsInOrder(pairs, 7).map((p) => p.realFirst));
  assert.ok(a.some((x) => x) && a.some((x) => !x));
  const copied = [];
  const page = blindPage(pairs, 181, '/out', (from, to) => copied.push([from, to]));
  assert.equal(copied.length, 24);
  assert.ok(!/real-|ours-/.test(page));
  assert.match(page, /blind\/1-a\.wav/);
  assert.equal((page.match(/is the real recording/g) || []).length, 12);
});
