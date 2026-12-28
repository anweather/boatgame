// Hears the made page with no ears and no speakers: stands at a place at an hour (street:17.5:24, seconds last) or goes the way up (way), through the page's own stand.js in headless Chromium, faster than time, and writes a WAV each with a line: how loud as an ear weighs it (dB, A-weighted, the mean and the quietest and loudest second), the peak, the wind there, and what was heard, loudest first. Usage: node tools/peak-by-ear/listen.mjs <folder> <place:hour[:seconds]> [...] [way].
import { mkdirSync, writeFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { served } from '../walk-page/look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), [folder, ...asked] = process.argv.slice(2), Rate = 32000, AtOnce = 4;

async function played([place, hour, long, Rate]) {
  const [{ brought }, { Stander }, { Lasts, Hour, heightAt }] = await Promise.all([import('./sound.js'), import('./stand.js'), import('./way.js')]);
  const way = place === 'way', lasts = way ? Lasts : long, context = new OfflineAudioContext(2, Rate * lasts, Rate), sounds = await brought(context, 'peak'), s = new Stander(context, sounds, await (await fetch('shape.json')).json()), most = {}, told = [];
  s.stands(way ? 'lift' : place);
  let air = 0, ticks = 0, failed = null;
  const turn = (t) => {
    if (way) s.at[1] = heightAt(t);
    if (!way && t > 0.3 && t < 2.7 && Math.floor(t / 0.6) !== Math.floor((t - 0.1) / 0.6)) s.steps(context.currentTime);
    s.hears(way ? Hour : hour, 40000 + t + hour * 977, context.currentTime);
    air += s.wind.air;
    ticks++;
    for (const h of s.ears.now) {
      const n = s.town.sounds[Math.floor(h.own / 97)].name, x = (most[n] ??= [0, 0]);
      x[0] = Math.max(x[0], h.loud);
      x[1]++;
    }
    if (way && Math.round(t * 10) % 100 === 0) told.push(`${t.toFixed(0)} s, ${s.at[1].toFixed(0)}: ${s.ears.now.map((h) => `${s.town.sounds[Math.floor(h.own / 97)].name} ${h.loud.toFixed(2)}`).join('; ')}`);
  };
  for (let i = 1; i < lasts * 10 - 1; i++) context.suspend(Math.ceil((i * 0.1 * Rate) / 128) * 128 / Rate).then(() => {
    try {
      turn(i / 10);
    } catch (e) {
      failed ??= e.stack;
    }
    context.resume();
  });
  turn(0);
  const b = await context.startRendering();
  if (failed) throw new Error(failed);
  const l = b.getChannelData(0), r = b.getChannelData(1), ints = new Int16Array(l.length * 2);
  let peak = 0;
  for (let i = 0; i < l.length; i++) for (const [k, d] of [l, r].entries()) {
    peak = Math.max(peak, Math.abs(d[i]));
    ints[i * 2 + k] = Math.max(-1, Math.min(1, d[i])) * 32767;
  }
  const u = new Uint8Array(ints.buffer);
  let text = '';
  for (let i = 0; i < u.length; i += 32768) text += String.fromCharCode(...u.subarray(i, i + 32768));
  return { peak, wav: btoa(text), air: air / ticks, told, most: Object.entries(most).sort((a, b) => b[1][0] - a[1][0]).map(([n, [v, k]]) => `${n} ${v.toFixed(2)}${k < ticks * 0.9 ? ` (${Math.round((100 * k) / ticks)}%)` : ''}`) };
}

function weighed(pcm) {
  const n = 4096, seconds = Math.floor(pcm.length / 2 / Rate), out = [], weight = (f) => {
    const q = f * f, a = (148693636 * q * q) / ((q + 424.36) * Math.sqrt((q + 11599.29) * (q + 544496.41)) * (q + 148693636));
    return (a * 1.2589) ** 2;
  }, w = Float64Array.from({ length: n / 2 }, (_, i) => weight((i * Rate) / n)), re = new Float64Array(n), im = new Float64Array(n);
  for (let s = 0; s < seconds; s++) {
    let sum = 0, blocks = 0;
    for (let from = s * Rate; from + n <= (s + 1) * Rate; from += n, blocks++) {
      for (let i = 0; i < n; i++) {
        const h = 0.5 - 0.5 * Math.cos((2 * Math.PI * i) / n);
        re[i] = (pcm[(from + i) * 2] / 32768) * h;
        im[i] = (pcm[(from + i) * 2 + 1] / 32768) * h;
      }
      fft(re, im);
      for (let i = 1; i < n / 2; i++) sum += w[i] * (re[i] ** 2 + im[i] ** 2 + re[n - i] ** 2 + im[n - i] ** 2);
    }
    out.push(10 * Math.log10(sum / blocks / 2 / (n * n * 0.375) + 1e-12));
  }
  return out;
}

function fft(re, im) {
  const n = re.length;
  for (let i = 1, j = 0; i < n; i++) {
    let bit = n >> 1;
    for (; j & bit; bit >>= 1) j ^= bit;
    j ^= bit;
    if (i < j) [re[i], re[j], im[i], im[j]] = [re[j], re[i], im[j], im[i]];
  }
  for (let long = 2; long <= n; long <<= 1) {
    const step = (-2 * Math.PI) / long, half = long >> 1;
    for (let k = 0; k < half; k++) {
      const c = Math.cos(step * k), s = Math.sin(step * k);
      for (let i = k; i < n; i += long) {
        const x = re[i + half] * c - im[i + half] * s, y = re[i + half] * s + im[i + half] * c;
        re[i + half] = re[i] - x, im[i + half] = im[i] - y;
        re[i] += x, im[i] += y;
      }
    }
  }
}

const { chromium } = createRequire(import.meta.url)('playwright'), site = await served(join(here, 'out')), browser = await chromium.launch(), left = [...asked];
mkdirSync(folder, { recursive: true });
const lines = {};

async function tried(what) {
  for (let k = 1; k <= 4; k++) {
    const page = await browser.newPage();
    await page.route('**/blank', (r) => r.fulfill({ contentType: 'text/html', body: '<!DOCTYPE html>' }));
    await page.goto(`${site.at}blank`);
    const made = await Promise.race([page.evaluate(played, what), new Promise((done) => setTimeout(done, what[0] === 'way' ? 45000 : 12000, null))]);
    page.close().catch(() => {});
    if (made) return made;
  }
  throw new Error(`${what[0]} stood still four times`);
}

await Promise.all(Array.from({ length: AtOnce }, async () => {
  for (let one; (one = left.shift()); ) {
    const [place, hour = '16.6', long = '24'] = one.split(':'), made = await tried([place, Number(hour), Number(long), Rate]), data = Buffer.from(made.wav, 'base64'), head = Buffer.alloc(44);
    head.write('RIFF', 0), head.writeUInt32LE(36 + data.length, 4), head.write('WAVEfmt ', 8), head.writeUInt32LE(16, 16), head.writeUInt16LE(1, 20), head.writeUInt16LE(2, 22), head.writeUInt32LE(Rate, 24), head.writeUInt32LE(Rate * 4, 28), head.writeUInt16LE(4, 32), head.writeUInt16LE(16, 34), head.write('data', 36), head.writeUInt32LE(data.length, 40);
    writeFileSync(join(folder, `${place}${place === 'way' ? '' : `-${hour}`}.wav`), Buffer.concat([head, data]));
    const each = weighed(new Int16Array(data.buffer, data.byteOffset, data.length / 2)), mean = 10 * Math.log10(each.reduce((n, d) => n + 10 ** (d / 10), 0) / each.length);
    lines[one] = `${one}: ${mean.toFixed(0)} dB(A), ${Math.min(...each).toFixed(0)} to ${Math.max(...each).toFixed(0)}; peak ${(20 * Math.log10(made.peak)).toFixed(0)}; air ${made.air.toFixed(2)}\n  ${place === 'way' ? `${made.told.join('\n  ')}\n  each 10 s: ${Array.from({ length: Math.floor(each.length / 10) }, (_, i) => Math.round(10 * Math.log10(each.slice(i * 10, i * 10 + 10).reduce((n, d) => n + 10 ** (d / 10), 0) / 10))).join(' ')}` : made.most.join(', ')}`;
  }
}));
for (const one of asked) console.log(lines[one]);
await browser.close();
site.close();
process.exit(0);
