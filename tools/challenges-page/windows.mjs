// Asks Windows' own drawing about every shader of the page, on a machine with no Windows (the walking page's windows.mjs, on the branch feature/walk-page-third, says how, and what it needs). Usage: node tools/challenges-page/windows.mjs
import { mkdtempSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { Shaders } from './page/draw.js';

const { asked, windows } = await import('../walk-page/windows.mjs').catch(() => ({ windows: () => ({ missing: 'the walking page has no windows.mjs here yet: take it and its folder windows from origin/feature/walk-page-third' }) })), has = windows();
if (has.missing) {
  console.log(`not run: ${has.missing}`);
  process.exitCode = 1;
} else {
  const folder = mkdtempSync(join(tmpdir(), 'two-windows-'));
  for (const [name, s] of Object.entries(Shaders)) for (const kind of ['vert', 'frag']) writeFileSync(join(folder, `${name}.${kind}`), s[kind]);
  const answers = await asked(has, Object.keys(Shaders), folder, { remembers: false });
  for (const name of Object.keys(Shaders)) {
    const a = answers.get(name);
    console.log(`${name}: ${a?.drawn ? `drawn in ${a.seconds.toFixed(1)} s` : `NOT DRAWN ${a?.said}`}`);
    if (!a?.drawn) process.exitCode = 1;
  }
}
process.exit();
