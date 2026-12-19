// One fog law (F08): every shader of ours takes its haze from the air (Air.hlsl), Unity's own fog only where no air is written (AiredLit.hlsl), and no material of the game is URP's Lit, whose fog is Unity's.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readdirSync, readFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const here = path.dirname(fileURLToPath(import.meta.url));
const boat = path.join(here, '..', '..', 'unity', 'Assets', 'Boat');
const urpLit = '933532a4fcc9baf4fa0491de14d08ed7';
const sceneFogKept = 'AiredLit.hlsl';

function files(dir, ends) {
  return readdirSync(dir, { withFileTypes: true }).flatMap((e) => {
    const p = path.join(dir, e.name);
    if (e.isDirectory()) return files(p, ends);
    return ends.some((x) => e.name.endsWith(x)) ? [p] : [];
  });
}

const named = (p) => path.relative(boat, p).replaceAll('\\', '/');

test('no shader of ours mixes in Unity\'s fog but the one that keeps it where no air is written', () => {
  const fogged = files(boat, ['.shader', '.hlsl'])
    .filter((p) => path.basename(p) !== sceneFogKept)
    .filter((p) => /\bMixFog\s*\(/.test(readFileSync(p, 'utf8')));
  assert.deepEqual(fogged.map(named), []);
});

test('no forward pass of ours draws by URP\'s own lit fragment, which fogs by Unity\'s law', () => {
  const urps = files(boat, ['.shader']).filter((p) => /#pragma\s+fragment\s+LitPassFragment\b/.test(readFileSync(p, 'utf8')));
  assert.deepEqual(urps.map(named), []);
});

test('no material of the game is URP\'s Lit', () => {
  const lit = files(path.join(boat, 'Materials'), ['.mat']).filter((p) => readFileSync(p, 'utf8').includes(`guid: ${urpLit}`));
  assert.deepEqual(lit.map(named), []);
});

test('no scene part makes a material of URP\'s Lit', () => {
  const parts = files(boat, ['.cs']).filter((p) => /[^\w.]Lit\(\)|SceneKit\.Lit\(\)/.test(readFileSync(p, 'utf8')));
  assert.deepEqual(parts.map(named), []);
});
