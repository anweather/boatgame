// What the water from below costs, counted: at the reef's own views the draws, triangles and pictures of a frame on a computer and a phone, the milliseconds the page's own sums take (the waves, the line, the fish, the reef, what floats), also slowed four times as a phone's are, and the texture reads and lines of each program with the water in it and without. The card's own milliseconds are shown by the page under #debug where the browser tells them. Usage: node tools/walk-page/under-cost.mjs [--out made page's folder]
import { dirname, join, resolve } from 'node:path';
import { readFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { opened } from './look.mjs';
import { stands, viewsOf } from './under-see.mjs';
import { beneath } from './page/under.js';
import * as shaders from './page/shaders.js';

const here = dirname(fileURLToPath(import.meta.url)), at = process.argv.indexOf('--out'), out = resolve(at > 0 ? process.argv[at + 1] : join(here, 'out-under')), views = viewsOf(readFileSync(join(here, 'under-views.txt'), 'utf8')).filter((v) => ['sand-2', 'crest', 'lip-out', 'bait', 'line-half', 'over'].includes(v.name));

async function counted(phone, slow) {
  const { page, close } = await opened(out, 'the-reef', { size: phone ? [390, 844] : [1280, 720], phone });
  for (const v of views) {
    const f = await page.evaluate(stands, v);
    console.log(`${phone ? 'phone' : 'computer'}: ${v.name}: ${Math.round(f.triangles).toLocaleString('en')} triangles, ${f.draws} draws`);
  }
  await (await page.context().newCDPSession(page)).send('Emulation.setCPUThrottlingRate', { rate: slow });
  console.log(`${phone ? 'phone, slowed four times' : 'computer'}: ${await page.evaluate(() => {
    window.requestAnimationFrame = () => 0;
    const { drawn } = window.walk, { under } = drawn, eye = under.eye, cam = under.basis, parts = { waves: () => under.step(0.016, 2400), line: () => under.looks([eye[0], under.level + 0.05, eye[2]], cam, 1.7, [0, 1, 0], 0), reef: () => under.reef.step(eye), fish: () => under.shoals.step(0.034, 2400 + Math.random(), eye, true), floats: () => under.moves(0.016) }, said = [];
    under.small_.step = () => {};
    for (const [name, run] of Object.entries(parts)) {
      for (let i = 0; i < 40; i++) run();
      const from = performance.now();
      for (let i = 0; i < 120; i++) run();
      said.push(`${name} ${((performance.now() - from) / 120).toFixed(2)}`);
    }
    return said.join(', ');
  })} ms a frame`);
  await close();
}

const reads = (t) => (t.match(/\btexture(Lod|Grad)?\(/g) ?? []).length;
for (const n of ['ground', 'town', 'flora']) console.log(`${n}: ${reads(shaders[n].frag)} places that read a picture, ${reads(beneath(shaders[n]).frag)} with the water`);
await Promise.all([counted(false, 1), counted(true, 4)]);
