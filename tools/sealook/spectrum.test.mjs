// The look bench's sea (spectrum.js) against the core's own (core/SeaLook's export) at the game's knobs and at changed ones;
// skipped when the core's sealook tool has not been built (node tools/sealook/sealook.mjs bench builds it).
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { execFileSync } from 'node:child_process';
import { existsSync, mkdtempSync, readFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { build, matchesCore } from './spectrum.js';

const root = resolve(dirname(fileURLToPath(import.meta.url)), '..', '..');
const dll = join(root, 'core', 'SeaLook', 'bin', 'Release', 'net8.0', 'sealook.dll');

function exported(flags) {
  const file = join(mkdtempSync(join(tmpdir(), 'sealook-')), 'data.js');
  execFileSync('dotnet', [dll, 'export', file, ...flags]);
  const window = {};
  new Function('window', readFileSync(file, 'utf8'))(window);
  return window.SEA_CORE;
}

const cases = [[], ['--wind', '3'], ['--wind', '6', '--spread', '3', '--width', '0.03', '--q', '1.6'], ['--swell', '0', '--q-max', '6', '--q', '2'], ['--wind', '5.5', '--sets', '0'], ['--wind', '4.5', '--sets', '0.5']];

for (const flags of cases)
  test(`the bench's sea is the core's: ${flags.join(' ') || 'the game'}`, { skip: !existsSync(dll) && 'core/SeaLook not built' }, () => {
    const core = exported(flags);
    const check = matchesCore(core);
    assert.ok(check.ok, `worst ${check.worst} ${check.why || ''}`);
    assert.ok(Math.abs(build(core, core.knobs).significant - core.significant) < 1e-3);
  });
