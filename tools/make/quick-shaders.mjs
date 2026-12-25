// node tools/make/quick-shaders.mjs on|off   every shader of the game by Unity's newer compiler on a Mac, for a build one only tries: 6 to 8 minutes with all of them compiled anew, not 45 to 60 (unity/docs/shader-compilers.md). "on" writes the pragma into each program that has none, "off" takes out what "on" wrote; never commit it, for the houses, the boats and the night's lamps are drawn up to a quarter slower by it.
import { execFileSync } from 'node:child_process';
import { readFileSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

export const asks = '#pragma use_dxc metal';
export const withTheOlder = ['PalmStand.shader'];

export function quick(text, name) {
  if (withTheOlder.includes(name)) return text;
  if (name.endsWith('.compute')) return text.includes(asks) ? text : text.replace(/^#pragma kernel/m, `${asks}\n#pragma kernel`);
  const shared = /HLSLINCLUDE[\s\S]*?ENDHLSL/.exec(text)?.[0].includes(asks);
  if (shared) return text;
  return text.replace(/^([ \t]*)HLSLPROGRAM[ \t]*\n([\s\S]*?)(?=^[ \t]*ENDHLSL)/gm, (all, pad, body) => (body.includes(asks) ? all : `${pad}HLSLPROGRAM\n${pad}${asks}\n${body}`));
}

const git = (root, ...args) => execFileSync('git', args, { cwd: root, encoding: 'utf8', maxBuffer: 1 << 28 });

function main(root, word) {
  const files = git(root, 'ls-files', 'unity/Assets').split('\n').filter((f) => /\.(shader|compute)$/.test(f) && !/\/(Editor|Tests)\//.test(f));
  let n = 0;
  for (const f of files) {
    const at = path.join(root, f), now = readFileSync(at, 'utf8'), name = path.basename(f);
    if (word === 'on') {
      const made = quick(now, name);
      if (made !== now) { writeFileSync(at, made); n++; }
    } else if (git(root, 'status', '--porcelain', '--', f).trim()) {
      const kept = git(root, 'show', `HEAD:${f}`);
      if (quick(kept, name) === now) { writeFileSync(at, kept); n++; } else console.log(`left as it is, for more than the pragma changed: ${f}`);
    }
  }
  console.log(`${n} shaders ${word === 'on' ? 'ask the newer compiler now; take it back before you commit: node tools/make/quick-shaders.mjs off' : 'are as they are kept'}`);
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const word = process.argv[2];
  if (word !== 'on' && word !== 'off') { console.log('node tools/make/quick-shaders.mjs on|off'); process.exit(1); }
  main(path.resolve(path.dirname(fileURLToPath(import.meta.url)), '../..'), word);
}
