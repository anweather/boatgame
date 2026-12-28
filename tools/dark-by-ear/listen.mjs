// Hears the way in with no ears: plays the page's own sound graph through offline contexts in headless Chromium, several stretches at once, and says of each leg how loud it is (dB under full), how loud its quietest half second, how much lies low, middle and high, how left and right differ, and the highest peak; keeps the whole as a WAV and a picture of it. Usage: node tools/dark-by-ear/listen.mjs <folder> [<from second> <to second>]
import { mkdirSync, writeFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { opened } from '../walk-page/look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), [folder, first, last] = process.argv.slice(2), Rate = 32000, Four = 4, Warm = 6;
mkdirSync(folder, { recursive: true });
const { pages, said, close } = await opened(join(here, 'out'), '', { size: [320, 200], tabs: Four });
const legs = await pages[0].evaluate(async () => {
  const { Walk } = await import('./walk.js'), j = async (f) => (await fetch(f)).json(), w = new Walk(await j('way.json'), await j('score.json'), await j('told.json'));
  return w.legs.map((l) => [l.name, l.begins, l.ends]);
});
const from = Number(first ?? 0), to = Number(last ?? legs.at(-1)[2]), each = Math.ceil((to - from) / Four), whole = [new Float32Array((to - from) * Rate), new Float32Array((to - from) * Rate)];
await Promise.all(pages.map(async (page, i) => {
  const a = from + i * each, b = Math.min(to, a + each);
  if (a >= b) return;
  const got = await page.evaluate(async ([a, b, Rate, Warm]) => {
    const { Walk } = await import('./walk.js'), { Dark, answers, brought } = await import('./sounds.js'), j = async (f) => (await fetch(f)).json();
    const walk = new Walk(await j('way.json'), await j('score.json'), await j('told.json')), begin = Math.max(0, a - Warm), context = new OfflineAudioContext(2, Math.ceil((b - begin) * Rate), Rate), { parts, clips } = await j('clips.json'), texts = Object.assign({}, ...(await Promise.all(Array.from({ length: parts }, (_, k) => j(`clips-${k}.json`))))), buffers = {};
    for (const n of Object.keys(texts)) buffers[n] = await brought(context, texts, n);
    const needed = new Set();
    for (let t = begin; t < b; t += 0.25) for (const r of walk.rooms(t)) needed.add(r.i);
    const quiet = context.createBuffer(2, 8, Rate), rooms = walk.told.places.map((p, k) => (needed.has(k) || (p.from && b > 250) ? answers(context, p) : quiet)), dark = new Dark(context, walk, clips, buffers, rooms);
    dark.begin(0, begin);
    dark.lay(b);
    const made = await context.startRendering(), skip = Math.round((a - begin) * Rate), sides = [0, 1].map((c) => {
      const d = made.getChannelData(c).slice(skip), u = new Uint8Array(d.buffer);
      let text = '';
      for (let k = 0; k < u.length; k += 32768) text += String.fromCharCode(...u.subarray(k, k + 32768));
      return btoa(text);
    });
    return sides;
  }, [a, b, Rate, Warm]);
  got.forEach((text, c) => {
    const bytes = Buffer.from(text, 'base64'), d = new Float32Array(bytes.buffer.slice(bytes.byteOffset, bytes.byteOffset + bytes.length));
    whole[c].set(d.subarray(0, whole[c].length - (a - from) * Rate), (a - from) * Rate);
  });
}));
await close();
if (said.length) console.log(said.join('\n').slice(0, 2000));
const dB = (v) => (10 * Math.log10(v + 1e-12)).toFixed(0), low = 1 - Math.exp((-2 * Math.PI * 300) / Rate), high = 1 - Math.exp((-2 * Math.PI * 2000) / Rate);
for (const [name, begins, ends] of legs) {
  const i0 = Math.max(0, Math.round((begins - from) * Rate)), i1 = Math.min(whole[0].length, Math.round((ends - from) * Rate));
  if (i1 - i0 < Rate / 2) continue;
  let a = 0, c = 0, most = 0, half = 0, least = Infinity;
  const sums = [0, 0, 0, 0, 0, 0];
  for (let i = i0; i < i1; i++) {
    const l = whole[0][i], r = whole[1][i], x = (l + r) / 2;
    a += (x - a) * low;
    c += (x - c) * high;
    most = Math.max(most, Math.abs(l), Math.abs(r));
    [x * x, a * a, (c - a) ** 2, (x - c) ** 2, l * l, r * r].forEach((v, k) => (sums[k] += v));
    half += x * x;
    if ((i - i0) % (Rate / 2) === Rate / 2 - 1) {
      least = Math.min(least, half / (Rate / 2));
      half = 0;
    }
  }
  const n = i1 - i0;
  console.log(`${String(begins).padStart(6)} s ${name.padEnd(27)} all ${dB(sums[0] / n)}  quietest ${dB(least)}  low/middle/high ${sums.slice(1, 4).map((s) => dB(s / n)).join('/')}  left/right ${dB(sums[4] / n)}/${dB(sums[5] / n)}  peak ${(20 * Math.log10(most + 1e-9)).toFixed(0)}`);
}
const n = whole[0].length, wav = Buffer.alloc(44 + n * 4);
wav.write('RIFF', 0), wav.writeUInt32LE(36 + n * 4, 4), wav.write('WAVEfmt ', 8), wav.writeUInt32LE(16, 16), wav.writeUInt16LE(1, 20), wav.writeUInt16LE(2, 22), wav.writeUInt32LE(Rate, 24), wav.writeUInt32LE(Rate * 4, 28), wav.writeUInt16LE(4, 32), wav.writeUInt16LE(16, 34), wav.write('data', 36), wav.writeUInt32LE(n * 4, 40);
for (let i = 0; i < n; i++) for (let c = 0; c < 2; c++) wav.writeInt16LE(Math.round(Math.max(-1, Math.min(1, whole[c][i])) * 32767), 44 + i * 4 + c * 2);
writeFileSync(join(folder, 'way-in.wav'), wav);
