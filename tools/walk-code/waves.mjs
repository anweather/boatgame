// Builds the sea's sum for many places at once (Waves/waves.c) into Turner/waves.js, small enough to go inside the page. Run it after changing waves.c; it needs clang and wasm-ld. Usage: node tools/walk-code/waves.mjs
import { execFileSync } from 'node:child_process';
import { mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), folder = mkdtempSync(join(tmpdir(), 'waves-')), out = join(folder, 'waves.wasm');
execFileSync('clang', ['--target=wasm32', '-O3', '-msimd128', '-ffp-contract=off', '-nostdlib', '-Wl,--no-entry', '-Wl,--strip-all', '-Wl,-z,stack-size=4096', '-o', out, join(here, 'Waves/waves.c')], { stdio: 'inherit' });
const bytes = readFileSync(out);
writeFileSync(join(here, 'Turner/waves.js'), `const $wavesCode = '${bytes.toString('base64')}';\n`);
rmSync(folder, { recursive: true });
console.log(`Turner/waves.js: ${bytes.length} bytes`);
