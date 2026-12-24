// Hears the third note with no ears (brief 351): plays each story of a scripted player through the page's own graph in an offline sound context, four at a time, as <folder>/<story>.wav, once whole and once with the third note's throats alone and once without them (-notes, -rest), and says what was hummed when (<story>.json). Then: python3 tools/third-note/measure.py <folder>. Usage: node tools/third-note/listen.mjs <folder> [--only child,net]
import { mkdirSync, writeFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { opened } from '../walk-page/look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), args = process.argv.slice(2), at = args.indexOf('--only'), only = at >= 0 ? args.splice(at, 2)[1].split(',') : null, [folder] = args, Rate = 32000;
const Stories = [
  { name: 'child', eye: [-15.4, -16.9, 9.6], long: 17, note: 1.5, from: 14 }, { name: 'net', eye: [-25.4, -18.7, 10.2], long: 18, note: 2.5, pulls: true }, { name: 'alone-filled', eye: [-14.7, -24.3, 9.9], long: 22, note: 2.5, from: 9 },
  { name: 'alone-kept', eye: [-14.7, -24.3, 9.9], long: 26 }, { name: 'town', eye: [-14, -22, 12], long: 20, note: 2.5, town: 28, from: 8 }, { name: 'friend', eye: [-5, -20, 16], long: 12, note: 1.5, from: 6, friend: 1.5 },
].filter((s) => !only || only.includes(s.name));
mkdirSync(folder, { recursive: true });
const jobs = Stories.flatMap((s) => ['', '-notes', '-rest'].map((part) => ({ ...s, part }))), whole = await opened(join(here, 'out'), '', { size: [64, 48], tabs: 4 });
await Promise.all(whole.pages.map(async (page) => {
  await page.evaluate(() => (window.deep ? (window.deep.state.stopped = true) : (window.stop = true)));
  for (let j; (j = jobs.shift());) {
    const { text, told } = await page.evaluate(async ([j, Rate]) => {
      const { Under, brought } = await import('./ear/under.js'), { Voices } = await import('./third/voices.js'), { Rule, Third } = await import('./third/third.js');
      const Warm = 3, c = new OfflineAudioContext(2, (j.long + Warm) * Rate, Rate), under = new Under(c, await brought(c, 'ear/')), third = new Third(), voices = new Voices(under), told = [], depth = -j.eye[1], dt = 1 / 50;
      if (j.part === '-notes') for (const l of Object.values(under.loops)) l.g.setTargetAtTime = () => {};
      if (j.friend) third.hears('a', { at: [j.eye[0] + 6, j.eye[1], j.eye[2]], yaw: 0, ratio: j.friend, loud: 0 });
      let look = 0;
      for (let t = 0; t < j.long + Warm; t += dt) {
        const s = t - Warm, off = j.from ? j.from * Math.max(0, 1 - Math.max(0, s - 2) / 8) : 0, on = s > 1.2 && j.note !== undefined, cycle = third.net.clock, hand = j.pulls ? s > 0 && cycle > 1.03 && cycle < 2.0 : on && s < (j.friend ? 11 : 12.5);
        look = j.note ? (Rule.LookFor(j.note + off / 82.5) * Math.PI) / 180 : 0;
        if (j.friend) third.hears('a', { at: [j.eye[0] + 6, j.eye[1], j.eye[2]], yaw: 0, ratio: j.friend, loud: s > 0.5 ? 1 : 0 });
        third.step(dt, { eye: j.eye, pitch: look, pace: 0, hand, town: j.town && s > -2 ? j.town + s : null });
        if (j.part !== '-notes') under.step(t, { depth, hour: 13, reef: 8, humming: third.own.loud, hums: j.town && s > -2 ? [{ key: 'town', clip: 'hum-town', metres: 6, side: 0, reach: 20, loud: 2.1, gone: j.town + s }] : [] });
        if (j.part !== '-rest') voices.step(t, third, j.eye, -2.3);
        const h = j.town ? { left: third.town } : j.name.startsWith('alone') ? third.alone : third[j.name] ?? third.alone;
        if (s >= 0) told.push([Number(s.toFixed(2)), Number(third.own.ratio.toFixed(4)), Number(third.own.loud.toFixed(3)), Number((h.left?.beat ?? 0).toFixed(2)), Number((h.left?.gives ?? 0).toFixed(2)), h.state ?? '', Number(third.rings.toFixed(2)), h.net ?? 0]);
      }
      const made = await c.startRendering(), skip = Warm * Rate, n = made.length - skip, both = new Int16Array(n * 2);
      for (let k = 0; k < 2; k++) made.getChannelData(k).subarray(skip).forEach((v, i) => (both[i * 2 + k] = Math.round(Math.max(-1, Math.min(1, v)) * 32767)));
      return { told: { rows: told, said: third.told }, text: await new Promise((done) => {
        const r = new FileReader();
        r.onload = () => done(r.result.split(',')[1]);
        r.readAsDataURL(new Blob([both.buffer]));
      }) };
    }, [j, Rate]);
    const data = Buffer.from(text, 'base64'), head = Buffer.alloc(44);
    head.write('RIFF', 0), head.writeUInt32LE(36 + data.length, 4), head.write('WAVEfmt ', 8), head.writeUInt32LE(16, 16), head.writeUInt16LE(1, 20), head.writeUInt16LE(2, 22), head.writeUInt32LE(Rate, 24), head.writeUInt32LE(Rate * 4, 28), head.writeUInt16LE(4, 32), head.writeUInt16LE(16, 34), head.write('data', 36), head.writeUInt32LE(data.length, 40);
    writeFileSync(join(folder, `${j.name}${j.part}.wav`), Buffer.concat([head, data]));
    if (!j.part) writeFileSync(join(folder, `${j.name}.json`), JSON.stringify(told));
    if (!j.part) console.log(`${j.name}: ${j.long} s, ${JSON.stringify(told.said)}`);
  }
}));
if (whole.said.length) console.log([...new Set(whole.said)].join('\n').slice(0, 1500));
await whole.close();
