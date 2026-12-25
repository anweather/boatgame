// Hears a place of the made page with no ears and no speakers: plays the page's own sound.js at a spot, hour and moment through an offline context in headless Chromium, much faster than time, and says how loud each four seconds are (dB under full), how much of it lies under 300 Hz, between and over 2,000 Hz, and which sounds were heard; --wav keeps each as a file. Usage: node tools/walk-page/listen.mjs <key> [--wav folder] <name:x,y,z:hour or e<the evening's second>:seconds> [...].
import { mkdirSync, writeFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { opened } from './look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), args = process.argv.slice(2), folder = args.includes('--wav') ? args.splice(args.indexOf('--wav'), 2)[1] : null, [key, ...spots] = args;
const { page, said, close } = await opened(join(here, 'out'), '', { size: [320, 200] });
for (const spot of spots) {
  const [name, at, hour, long = '12'] = spot.split(':');
  const made = await page.evaluate(async ([key, ear, hour, long]) => {
    const { Ears, brought, hourOf, shapeOf } = await import('./sound.js'), { hourIn } = await import('./evening.js'), { fetched } = await import('./town.js'), Rate = 32000, context = new OfflineAudioContext(2, Rate * long, Rate);
    window.walk.sounds.add(key);
    const b = await brought(context, key), facts = (window.heardIn ??= (await fetched(key, (await (await fetch('places.json')).json()).places.find((p) => p.key === key).parts, () => {}, 0, 0)).facts), late = hour.startsWith('e') ? Number(hour.slice(1)) : null, ears = new Ears(context, b.town, b.buffers, shapeOf(facts)), names = new Map();
    for (let t = 0; t < long - 0.1; t += 0.1) context.suspend(Math.ceil((t * Rate) / 128) * 128 / Rate).then(() => {
      const gone = late === null ? null : late + t, h = gone === null ? Number(hour) : hourIn(facts.sets, gone);
      ears.hear(ear, [Math.sin(-1.5), 0, Math.cos(-1.5)], { clock: 40000 + t, hour: hourOf(h), wet: 0, gone, jumps: 0 });
      for (const o of ears.now) names.set(b.town.sounds[Math.floor(o.own / 97)]?.name ?? o.clip, Math.max(names.get(b.town.sounds[Math.floor(o.own / 97)]?.name ?? o.clip) ?? 0, o.loud));
      context.resume();
    });
    const out = await context.startRendering(), l = out.getChannelData(0), r = out.getChannelData(1), parts = [];
    let most = 0;
    for (let from = 0; from + Rate * 2 < l.length; from += Rate * 4) {
      const n = Math.min(Rate * 4, l.length - from), sums = [0, 0, 0, 0];
      let a = 0, c = 0;
      for (let i = from; i < from + n; i++) {
        const x = (l[i] + r[i]) / 2;
        most = Math.max(most, Math.abs(l[i]), Math.abs(r[i]));
        a += (x - a) * (1 - Math.exp((-2 * Math.PI * 300) / Rate));
        c += (x - c) * (1 - Math.exp((-2 * Math.PI * 2000) / Rate));
        [x, a, c - a, x - c].forEach((v, k) => (sums[k] += v * v));
      }
      parts.push(sums.map((s) => Math.round(10 * Math.log10(s / n + 1e-12))));
    }
    const bytes = new Int16Array(l.length * 2);
    for (let i = 0; i < l.length; i++) [l, r].forEach((d, k) => (bytes[i * 2 + k] = Math.max(-1, Math.min(1, d[i])) * 32767));
    let text = '';
    const u = new Uint8Array(bytes.buffer);
    for (let i = 0; i < u.length; i += 32768) text += String.fromCharCode(...u.subarray(i, i + 32768));
    return { parts, most, names: [...names].sort((a, b) => b[1] - a[1]).map(([n, v]) => `${n} ${v.toFixed(2)}`), wav: btoa(text) };
  }, [key, at.split(',').map(Number), hour, Number(long)]);
  console.log(`${key} ${name}: peak ${(20 * Math.log10(made.most)).toFixed(0)} dB; each 4 s, all/low/middle/high: ${made.parts.map((p) => p.join('/')).join('  ')}\n  ${made.names.join(', ')}`);
  if (!folder) continue;
  const data = Buffer.from(made.wav, 'base64'), head = Buffer.alloc(44);
  mkdirSync(folder, { recursive: true });
  head.write('RIFF', 0), head.writeUInt32LE(36 + data.length, 4), head.write('WAVEfmt ', 8), head.writeUInt32LE(16, 16), head.writeUInt16LE(1, 20), head.writeUInt16LE(2, 22), head.writeUInt32LE(32000, 24), head.writeUInt32LE(128000, 28), head.writeUInt16LE(4, 32), head.writeUInt16LE(16, 34), head.write('data', 36), head.writeUInt32LE(data.length, 40);
  writeFileSync(join(folder, `${key}-${name}.wav`), Buffer.concat([head, data]));
}
if (said.length) console.log(said.join('\n').slice(0, 1500));
await close();
