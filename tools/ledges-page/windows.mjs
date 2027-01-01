// Asks Microsoft's own shader compiler whether every shader of the page of the pass through broken ledges (699) draws by Direct3D 11, under Wine (tools/walk-page/windows.mjs, from feature/walk-page-third). Usage: node tools/ledges-page/windows.mjs [folder for the texts]
import { existsSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { join, resolve } from 'node:path';

const tool = new URL('../walk-page/windows.mjs', import.meta.url), { asked, windows } = existsSync(tool) ? await import(tool) : { windows: () => ({ missing: 'git fetch origin feature/walk-page-third && git checkout FETCH_HEAD -- tools/walk-page/windows.mjs tools/walk-page/windows' }) }, there = windows(), folder = resolve(process.argv[2] ?? '.cache/ledges-texts');
const { looks, darkFrag } = new Function(`${readFileSync(new URL('page/looks.js', import.meta.url), 'utf8')}\nreturn { looks, darkFrag };`)(), Head = '#version 300 es\nprecision highp float;\nprecision highp int;\n';
if (there.missing) console.log(`not run: ${there.missing}`);
else {
  mkdirSync(folder, { recursive: true });
  const all = Object.fromEntries(Object.entries(looks).flatMap(([name, l]) => [[name, l], ...(name === 'sea' || name === 'sky' ? [] : [[`${name}-dark`, { vert: l.vert, frag: darkFrag(name === 'leaves') }]])]));
  for (const [name, { vert, frag }] of Object.entries(all)) {
    writeFileSync(join(folder, `${name}.vert`), Head + vert);
    writeFileSync(join(folder, `${name}.frag`), Head + frag);
  }
  const answers = await asked(there, Object.keys(all), folder, { remembers: false }), bad = [...answers].filter(([, a]) => !a.drawn);
  for (const [name, a] of answers) console.log(`${name}: ${a.drawn ? `draws, ${a.seconds.toFixed(1)} s` : `FAILS: ${a.said}`}`);
  console.log(bad.length ? `${bad.length} of ${answers.size} do not draw on Windows` : `all ${answers.size} draw by Direct3D 11`);
  process.exitCode = bad.length ? 1 : 0;
}
