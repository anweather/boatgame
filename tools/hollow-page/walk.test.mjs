// A body walks the hollow on what is drawn: along every way of the plan there and back, up the ladder and over the hung bridges, and in at the door of every house; and the page's sums are the plan's. Run: node --test tools/hollow-page/walk.test.mjs (after make.mjs; WAYS=1 or HOUSES=1 for a part).
import assert from 'node:assert/strict';
import { existsSync, readFileSync, readdirSync } from 'node:fs';
import { dirname, join } from 'node:path';
import test from 'node:test';
import { fileURLToPath } from 'node:url';
import { gunzipSync } from 'node:zlib';

const out = join(dirname(fileURLToPath(import.meta.url)), 'out'), made = existsSync(join(out, 'told.json'));
if (!made) test('the page is not made', { skip: true }, () => {});
else {
  const { Body, Ladder, Solid } = await import(join(out, 'body.js')), { laid, solidOf } = await import(join(out, 'hall.js'));
  const facts = JSON.parse(readFileSync(join(out, 'told.json'), 'utf8')), files = readdirSync(out).filter((f) => /^shapes-\d+\.json$/.test(f)).sort((a, b) => parseInt(a.slice(7)) - parseInt(b.slice(7)));
  const town = laid(facts, gunzipSync(Buffer.concat(files.map((f) => Buffer.from(JSON.parse(readFileSync(join(out, f), 'utf8')), 'base64'))))), solid = new Solid({ facts: { cell: 24 }, cells: town.cells.filter((c) => c.layer < 3), heightAt: () => -Infinity });
  const minding = () => Object.assign(new Body(solid, 0), { minds: 1.1 });
  const at = (x, y, z) => {
    const b = minding();
    fills(x, z);
    b.set(x, y + 0.3, z);
    return b;
  }, fills = (x, z) => solid.near(x, z, 4).forEach((c) => c.solid || solid.binned(c, solidOf(c, facts.looks)));
  if (!process.env.HOUSES) test('one stands where one is set down, at any pace of frames', async () => {
    const { Spots } = await import(join(out, 'spots.js')), wrong = [];
    for (const [name, [x, y, z]] of Spots)
      for (const dt of [0.004, 0.007, 0.016, 0.05, 0.2]) {
        const b = minding();
        solid.near(x, z, 9).forEach((c) => c.solid || solid.binned(c, solidOf(c, facts.looks)));
        b.set(x, y + 0.4, z);
        const from = [...b.at];
        let least = from[1];
        for (let t = 0; t < 10; t += dt) {
          b.step(dt, 0, 0, false);
          least = Math.min(least, b.at[1]);
        }
        if (Math.abs(from[1] - y) > 0.6 || from[1] - least > 0.05 || b.swims) wrong.push(`${name}, steps of ${dt * 1000} ms: set down at ${from[1].toFixed(2)}, fell to ${least.toFixed(2)}`);
      }
    assert.deepEqual(wrong, []);
  });
  if (!process.env.HOUSES) test('one does not walk off the ledge where one begins, whichever way one goes; a jump still takes one down', () => {
    const [x, y, z] = facts.ledge, wrong = [], walks = (k, leaps) => {
      const b = minding(), a = (k / 24) * Math.PI * 2;
      fills(x - 2.6, z - 3.4);
      b.set(x - 2.6, y + 0.4, z - 3.4);
      for (let i = 0; i < 480 && !b.swims; i++) {
        fills(b.at[0], b.at[2]);
        b.step(1 / 60, (Math.cos(a) * 1.75) / 60, (Math.sin(a) * 1.75) / 60, leaps && i > 200);
      }
      return b;
    };
    for (let k = 0; k < 24; k++) if (walks(k).at[1] < y - 3) wrong.push(`${k * 15} degrees`);
    assert.deepEqual(wrong, []);
    assert.ok(walks(2, true).swims);
  });
  const goes = (b, to, near = 0.7, most = 900) => {
    let least = Infinity, since = 0;
    for (let i = 0; i < most; i++) {
      const dx = to[0] - b.at[0], dz = to[2] - b.at[2], far = Math.hypot(dx, dz);
      if (far < near) return Math.abs(b.at[1] - to[1]) < 1.3 ? null : `came at ${b.at.map((v) => v.toFixed(1))}, not at height ${to[1]}`;
      if (far < least - 0.01) [least, since] = [far, i];
      const aside = i - since > 25 ? Math.sin(((i - since) / 40) * Math.PI) * 1.2 : 0;
      fills(b.at[0], b.at[2]);
      b.step(0.05, ((dx - dz * aside) / far) * 0.1, ((dz + dx * aside) / far) * 0.1, false);
      if (b.swims) return `fell into the water at ${b.at.map((v) => v.toFixed(1))}`;
      if (i - since > 220) break;
    }
    return `stuck at ${b.at.map((v) => v.toFixed(1))}, ${least.toFixed(1)} m from ${to}`;
  };
  if (!process.env.HOUSES) test('from the dark way one comes out on the ledge, on ground all the way', () => {
    const b = at(-120.6, 30, -87), wrong = [];
    for (const p of [[-120.4, 30, -80], [-119.4, 30, -73.4], [-114, 30, -66], [-108, 30, -58]]) {
      const r = goes(b, p);
      if (r) wrong.push(r);
    }
    assert.deepEqual(wrong, []);
  });
  if (!process.env.HOUSES) test('every way can be walked, there and back', () => {
    const wrong = [];
    for (const w of facts.ways)
      for (const list of [w.at, [...w.at].reverse()]) {
        const b = at(...list[0]);
        for (const p of list.slice(1)) {
          const r = goes(b, p);
          if (r) {
            wrong.push(`${w.name}${list === w.at ? '' : ', back'}: ${r}`);
            const [x, y, z] = p;
            b.set(x, y + 0.3, z);
          }
        }
      }
    assert.deepEqual(wrong, []);
  });
  if (!process.env.WAYS) test('every house is entered by its door', () => {
    const wrong = [];
    for (const s of facts.sites) {
      if (s.kind === 'smithy' || s.kind === 'hung') continue;
      const outside = s.kind === 'on stilts' ? -1.4 : -0.85;
      const a = (s.faces * Math.PI) / 180, into = [-Math.sin(a), -Math.cos(a)], right = [into[1], -into[0]], own = (x, z) => [s.at[0] + right[0] * x + into[0] * z, s.at[1] + 0.15, s.at[2] + right[1] * x + into[1] * z];
      const tries = [];
      let came = false;
      for (const door of [0, -0.24, 0.22]) {
        const b = at(...own(door * s.wide, outside)), r = goes(b, own(door * s.wide, 1.15), 0.35, 260);
        if (!r) came = true;
        tries.push(r);
      }
      if (!came) wrong.push(`${s.name}: ${tries[0]}`);
    }
    assert.deepEqual(wrong, []);
  });
  if (!process.env.HOUSES) test('the ladder is climbed and the hung houses are reached', () => {
    const l = facts.ladders[0], b = at(...l.stand), toward = [l.foot[0] - b.at[0], l.foot[2] - b.at[2]], far = Math.hypot(...toward), up = Ladder.met(facts.ladders, b, toward[0] / far * 0.05, toward[1] / far * 0.05);
    assert.ok(up, 'the ladder is met');
    let steps = 0;
    while (!up.step(0.05, 1, b)) assert.ok(++steps < 4000);
    assert.ok(Math.abs(b.at[1] - 30) < 0.4, `on the quiet house's floor: ${b.at}`);
    const wrong = [];
    for (const to of [[72.4, 30, 70.9], [78.1, 31.2, 67.2], [72.4, 30, 70.9], [73.1, 30, 71.6], [78.6, 28.6, 80.9]]) {
      const r = goes(b, to, 0.6);
      if (r) wrong.push(r);
    }
    assert.deepEqual(wrong, []);
  });
  if (!process.env.HOUSES) test('the lamp house is climbed to its crown, and the first hung row walked to its end', () => {
    const on = (t) => {
      const a = ((150 + 1530 * t) * Math.PI) / 180;
      return [33 + Math.cos(a) * 9.6, 7 + 34 * t, 45 + Math.sin(a) * 9.6];
    }, wrong = [];
    let b = at(...on(0.004));
    for (let t = 0.02; t < 0.995 && !wrong.length; t += 0.02) {
      const r = goes(b, on(t), 0.4);
      if (r) wrong.push(`the lamp house: ${r}`);
    }
    const row = facts.sites.filter((s) => s.name.startsWith("the hung row")).slice(0, 10);
    b = at(row[0].at[0], row[0].at[1], row[0].at[2] - 0.6);
    for (const s of row.slice(1)) {
      const r = goes(b, [s.at[0], s.at[1], s.at[2] - 0.6], 0.4);
      if (r) {
        wrong.push(`${s.name}: ${r}`);
        b = at(s.at[0], s.at[1], s.at[2] - 0.6);
      }
    }
    assert.deepEqual(wrong, []);
  });
}
