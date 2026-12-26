// The eye among the clouds on the sky bench: every look reaches the end of the cloud layer or is full, whatever stands near, and a far cloud behind a near cloud's thin edge has the outline it has with the near cloud taken away. Skipped where the bench has no compiler or driver (README.md); about a minute where it has.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { cpSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { tools } from './bench.mjs';

const here = dirname(fileURLToPath(import.meta.url));
const shaders = process.env.SKY_BENCH_SHADERS ?? resolve(here, '../../unity/Assets/Boat/Scripts/Sky/Shaders');
const kept = process.env.SKY_BENCH_BUILD ?? join(here, 'build');
const nearTill = '10000.0', halfHidden = 0.5, farBandFrom = 60000;
const without = (() => {
  try {
    tools();
    return false;
  } catch (e) {
    return e.message;
  }
})();

const besideAGreatCloud = ['--hour', '9', '--x', '-400', '--eye', '1700', '--z', '2600', '--yaw', '250', '--pitch', '0'];
const overThem = ['--hour', '9', '--x', '700', '--eye', '6000', '--z', '2750', '--yaw', '285', '--pitch', '-8'];
const underTheirBase = ['--hour', '9', '--x', '-700', '--eye', '1350', '--z', '2350', '--yaw', '230', '--pitch', '0'];

function ends(flags, from = shaders) {
  const folder = mkdtempSync(join(tmpdir(), 'far-cloud-')), run = `far-cloud-${process.pid}`;
  try {
    const said = spawnSync(process.execPath, [join(here, 'bench.mjs'), 'draw', '--ends', '--run', run, '--size', '1280x720', '--out', join(folder, 'ends.png'), ...flags],
      { encoding: 'utf8', env: { ...process.env, SKY_BENCH_SHADERS: from, SKY_BENCH_FAIR: '30' } });
    assert.equal(said.status, 0, said.stderr);
    const px = readFileSync(join(kept, run, 'counted.f32'));
    return { ...JSON.parse(said.stdout), dots: new Float32Array(px.buffer.slice(px.byteOffset, px.byteOffset + px.length)) };
  } finally {
    rmSync(folder, { recursive: true, force: true });
    rmSync(join(kept, run), { recursive: true, force: true });
  }
}

function changed(change) {
  const folder = mkdtempSync(join(tmpdir(), 'far-cloud-shaders-'));
  for (const module of ['Sky', 'Air', 'World']) cpSync(resolve(shaders, '../..', module), join(folder, module), { recursive: true });
  const file = join(folder, 'Sky/Shaders/SkyCommon.hlsl');
  writeFileSync(file, change(readFileSync(file, 'utf8')));
  return folder;
}

function swapped(text, from, to) {
  assert.match(text, from, 'the shader no longer reads as this test changes it');
  return text.replace(from, to);
}

const farAlone = (text) => swapped(swapped(text, /float looked = 0\.0,/, 'bool nearPassed = false; $&'), /if \(t > stop \|\| transmit < MarchEnds\) break;/,
  `if (!nearPassed && t > ${nearTill}) { nearPassed = true; transmit = transmit > ${halfHidden} ? 1.0 : 0.0; } $&`);
const nearTakenAway = (text) => swapped(swapped(farAlone(text), /\[branch\] if \(!above\) met = Density\([^;]+;/, `$& if (onRay && t < ${nearTill}) { met = 0.0; l = 1.0; }`),
  /MarchTurns = \d+/, 'MarchTurns = 2500');

test('every look among the clouds, over them and under their base reaches the end of the layer or is full', { skip: without }, () => {
  for (const view of [besideAGreatCloud, overThem, underTheirBase]) {
    assert.equal(ends(view).ends['out of turns'], 0, view.join(' '));
    const light = ends([...view, '--light']);
    assert.equal(light.ends['out of turns'], 0, `${view.join(' ')} --light`);
    assert.ok(!light.tiredAt || light.tiredAt.nearest > farBandFrom, `${view.join(' ')} --light: a look given up ${light.tiredAt?.nearest} m off`);
  }
});

test("a far cloud behind a near cloud's edge has the outline it has with the near cloud taken away", { skip: without }, () => {
  const folders = [farAlone, nearTakenAway].map(changed);
  try {
    const [seen, alone] = folders.map((f) => ends(besideAGreatCloud, join(f, 'Sky/Shaders')).dots);
    let open = 0, other = 0;
    for (let i = 0; i < seen.length; i += 4) {
      if (seen[i] < 0 || (seen[i] === 2 && seen[i + 1] <= Number(nearTill) * 1.05)) continue;
      open++;
      if ((seen[i + 3] > halfHidden) !== (alone[i + 3] > halfHidden)) other++;
    }
    assert.ok(open > 10000, `only ${open} looks pass the near cloud`);
    console.log(`# ${other} of ${open} looks past the near cloud see the outline elsewhere`);
    assert.ok(other < open * 0.01, `${other} of ${open} looks see the far cloud's outline elsewhere`);
  } finally {
    for (const f of folders) rmSync(f, { recursive: true, force: true });
  }
});
