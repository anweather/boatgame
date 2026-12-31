// Nothing mended in the game stays old in the page: each of the seven places was made from the code as it is now (tools/walk-page/towns.mjs keeps a print of it), the site holds those very places, how a town looks from far off is laid from the town that is there, and the logs round home's fire lie across the way to the fire, as HomeVillageSite.LogLies says (mended in the game on 25 December 2026, and still wrong in the page on the 31st). Run after making the site: node --test tools/web-game/site/fresh.test.mjs
import assert from 'node:assert/strict';
import { existsSync, readFileSync, readdirSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { test } from 'node:test';
import { piecesOf } from '../../walk-page/page/hangs.js';
import { opened, placed } from '../../walk-page/page/town.js';
import { madeFrom, Places, printOf, Words } from '../../walk-page/towns.mjs';

const here = dirname(fileURLToPath(import.meta.url)), out = join(here, 'out'), towns = join(here, '../../walk-page/out'), skip = existsSync(join(out, 'index.html')) ? false : 'make the site first: node tools/web-game/site/make.mjs';
const partsOf = (key) => readdirSync(join(towns, key)).filter((f) => /^\d+\.json$/.test(f)).sort((a, b) => parseInt(a) - parseInt(b));

test('every place was made from the game\'s code as it is now', { skip }, () => {
  const now = printOf(), was = madeFrom();
  for (const key of Places) assert.equal(was[key], now, `${key} is older than the code it comes from: node tools/web-game/site/make.mjs`);
  assert.equal(was.words, printOf(undefined, Words), 'what the people say is older than the compendium it is taken from');
});

test('the site holds those very places', { skip }, () => {
  for (const key of Places) {
    const laid = readdirSync(join(out, key));
    for (const f of partsOf(key)) {
      const its = laid.find((l) => l.startsWith(`${f.slice(0, -5)}.`) && l.endsWith('.json'));
      assert.ok(its, `${key}/${f}`);
    }
    const whole = (folder, files) => files.map((f) => JSON.parse(readFileSync(join(folder, f), 'utf8'))).join('');
    assert.equal(whole(join(out, key), partsOf(key).map((f) => laid.find((l) => l.startsWith(`${f.slice(0, -5)}.`) && l.endsWith('.json')))), whole(join(towns, key), partsOf(key)), key);
  }
});

function logsIn(town) {
  const { parts, lookNames } = town.facts, found = [];
  for (const p of parts) {
    const shape = town.shapes[p[0]];
    if (!shape.levels[0]?.length) continue;
    const cut = town.cut(shape, 0);
    if (!cut) continue;
    for (const q of piecesOf(cut, (x, y, z) => placed(p, x, y, z))) {
      const look = lookNames[cut.look[cut.tri[q.faces[0] * 3]]] ?? '', n = q.tris.length / 3, mid = [0, 2].map((k) => q.tris.reduce((s, v, i) => s + (i % 3 === k ? v : 0), 0) / n);
      let xx = 0, xz = 0, zz = 0;
      for (let i = 0; i < q.tris.length; i += 3) {
        const [x, z] = [q.tris[i] - mid[0], q.tris[i + 2] - mid[1]];
        (xx += x * x), (xz += x * z), (zz += z * z);
      }
      const turn = 0.5 * Math.atan2(2 * xz, xx - zz), along = [Math.cos(turn), Math.sin(turn)];
      let lo = 1e9, hi = -1e9, wide = 0;
      for (let i = 0; i < q.tris.length; i += 3) {
        const [x, z] = [q.tris[i] - mid[0], q.tris[i + 2] - mid[1]], a = x * along[0] + z * along[1];
        (lo = Math.min(lo, a)), (hi = Math.max(hi, a)), (wide = Math.max(wide, Math.abs(z * along[0] - x * along[1])));
      }
      if (Math.abs(hi - lo - 2.2) < 0.12 && wide < 0.32 && q.hi[1] - q.lo[1] < 0.6 && look === 'kit.drift') found.push({ mid, along, look });
    }
  }
  return found;
}

test('home: one sits on the logs by the fire facing it', { skip }, async () => {
  const at = [1286.3, 866.8], town = await opened(partsOf('home-village').map((f) => JSON.parse(readFileSync(join(towns, 'home-village', f), 'utf8')))), logs = logsIn(town), round = logs.filter((l) => Math.abs(Math.hypot(l.mid[0] - at[0], l.mid[1] - at[1]) - 2.6) < 0.7);
  assert.equal(round.length, 4, `${logs.length} logs, ${round.length} round the fire`);
  for (const l of round) {
    const way = [at[0] - l.mid[0], at[1] - l.mid[1]], far = Math.hypot(...way), toward = Math.abs((way[0] * l.along[0] + way[1] * l.along[1]) / far);
    assert.ok(toward < 0.3, `a log lies along the way to the fire, not across it: ${toward.toFixed(2)}`);
  }
});
