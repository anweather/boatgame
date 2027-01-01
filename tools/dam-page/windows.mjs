// Asks Microsoft's own shader compiler whether every shader of the page of the island with a dam (701) draws by Direct3D 11, under Wine (tools/walk-page/windows.mjs, from feature/walk-page-third). Usage: node tools/dam-page/windows.mjs [folder for the texts]
import { existsSync, mkdirSync, writeFileSync } from 'node:fs';
import { join, resolve } from 'node:path';
import { All } from './page/shaders.js';

const tool = new URL('../walk-page/windows.mjs', import.meta.url), { asked, windows } = existsSync(tool) ? await import(tool) : { windows: () => ({ missing: 'git fetch origin feature/walk-page-third && git checkout FETCH_HEAD -- tools/walk-page/windows.mjs tools/walk-page/windows' }) }, there = windows(), folder = resolve(process.argv[2] ?? '.cache/dam-texts');
if (there.missing) console.log(`not run: ${there.missing}`);
else {
  mkdirSync(folder, { recursive: true });
  for (const [name, { vert, frag }] of Object.entries(All)) {
    writeFileSync(join(folder, `${name}.vert`), vert);
    writeFileSync(join(folder, `${name}.frag`), frag);
  }
  const answers = await asked(there, Object.keys(All), folder, { remembers: false }), bad = [...answers].filter(([, a]) => !a.drawn);
  for (const [name, a] of answers) console.log(`${name}: ${a.drawn ? `draws, ${a.seconds.toFixed(1)} s` : `FAILS: ${a.said}`}`);
  console.log(bad.length ? `${bad.length} of ${answers.size} do not draw on Windows` : `all ${answers.size} draw by Direct3D 11`);
  process.exitCode = bad.length ? 1 : 0;
}
