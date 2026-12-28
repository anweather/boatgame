// Hears the way down with no ears: plays the page's own graph through an offline context in headless Chromium and keeps it as way-down.wav, or, with a place's numbers as JSON, thirty seconds of that place alone; measure.py then says how loud each leg is and draws it. Usage: node tools/deep-by-ear/listen.mjs <file.wav> ['{"depth":8,"hour":12}' [<seconds>]]
import { readFileSync, writeFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { opened } from '../walk-page/look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), [to, place, seconds] = process.argv.slice(2), Rate = 32000;
const Tabs = place ? 1 : 4, Warm = 5, score = JSON.parse(readFileSync(join(here, 'score.json'), 'utf8')), whole = place ? Number(seconds ?? 30) : score.legs.reduce((n, l) => n + l.takes, 0), each = Math.ceil(whole / Tabs);
const { pages, said, close } = await opened(join(here, 'out'), '', { size: [320, 200], tabs: Tabs });
const heard = await Promise.all(pages.map(async (page, i) => {
  const a = i * each, b = Math.min(whole, a + each);
  const bytes = await page.evaluate(async ([Rate, place, a, b, Warm]) => {
    const { Under, brought } = await import('./under.js'), { Sink } = await import('./sink.js'), begin = Math.max(0, a - Warm), context = new OfflineAudioContext(2, Math.ceil((b - begin) * Rate), Rate), sounds = new Under(context, await brought(context));
    if (place) for (let t = 0; t < b; t += 0.1) sounds.step(t, JSON.parse(place));
    else {
      const sink = new Sink(await (await fetch('score.json')).json());
      sink.begin(sounds, 0, begin);
      sink.lay(b);
    }
    const made = await context.startRendering(), skip = Math.round((a - begin) * Rate), n = made.length - skip, both = new Int16Array(n * 2);
    for (let c = 0; c < 2; c++) {
      const d = made.getChannelData(c);
      for (let k = 0; k < n; k++) both[k * 2 + c] = Math.round(Math.max(-1, Math.min(1, d[k + skip])) * 32767);
    }
    window.heard = new Uint8Array(both.buffer);
    return window.heard.length;
  }, [Rate, place, a, b, Warm]), parts = [];
  for (let at = 0; at < bytes; at += 6e6) parts.push(Buffer.from(await page.evaluate(([from, to]) => new Promise((done) => {
    const r = new FileReader();
    r.onload = () => done(r.result.split(',')[1]);
    r.readAsDataURL(new Blob([window.heard.subarray(from, to)]));
  }), [at, at + 6e6]), 'base64'));
  return Buffer.concat(parts);
}));
await close();
if (said.length) console.log(said.join('\n').slice(0, 2000));
const data = Buffer.concat(heard), head = Buffer.alloc(44);
head.write('RIFF', 0), head.writeUInt32LE(36 + data.length, 4), head.write('WAVEfmt ', 8), head.writeUInt32LE(16, 16), head.writeUInt16LE(1, 20), head.writeUInt16LE(2, 22), head.writeUInt32LE(Rate, 24), head.writeUInt32LE(Rate * 4, 28), head.writeUInt16LE(4, 32), head.writeUInt16LE(16, 34), head.write('data', 36), head.writeUInt32LE(data.length, 40);
writeFileSync(to, Buffer.concat([head, data]));
console.log(`${to}: ${(data.length / 4 / Rate).toFixed(0)} s`);
