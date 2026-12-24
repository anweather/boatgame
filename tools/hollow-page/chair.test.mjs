// The chair on its page, played by its own rule in no browser: the rule the page runs on is the game's (turned again and compared, where there is .NET); a body that goes by the page's own ground carries it from the quay to the wall on what is drawn; the last seat stands in nobody's way. Run: node --test tools/hollow-page/chair.test.mjs (after make.mjs, and make.mjs --chair).
import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { existsSync, mkdtempSync, readFileSync, readdirSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import test from 'node:test';
import { fileURLToPath } from 'node:url';
import { gunzipSync } from 'node:zlib';
import { hasNet, turner } from '../walk-code/make.mjs';

const here = dirname(fileURLToPath(import.meta.url)), out = join(here, 'out-chair'), { HollowChair$: Rule, ChairForTwo$ } = await import('./chair/rules-chair.js');

test('the rule on the page is the game\'s', { skip: !hasNet() }, () => {
  const folder = mkdtempSync(join(tmpdir(), 'chair-')), to = join(folder, 'rules.js');
  spawnSync('dotnet', [turner(), join(here, '../..'), to, '--small', 'HollowChair', 'ChairForTwo', 'HollowSun']);
  const bare = (f) => readFileSync(f, 'utf8').replace(/^\s*\/\/.*\n/gm, '');
  assert.equal(bare(join(here, 'chair/rules-chair.js')), bare(to));
  rmSync(folder, { recursive: true });
});

test('two in step do not rock it, two out of step do', () => {
  const both = ChairForTwo$.fresh(), out_ = ChairForTwo$.fresh();
  for (let i = 0; i < 8; i++) out_.Step(1 / 30, 0, 1, 0, 0);
  let fell = false;
  for (let i = 0; i < 200; i++) {
    assert.equal(both.Step(1 / 30, 0, 1, 0, 1), false);
    fell ||= out_.Step(1 / 30, 0, 1, 0, 1);
  }
  assert.ok(fell);
});

test('it is carried from the quay to the wall on what is drawn', { skip: !existsSync(join(out, 'told.json')) }, async () => {
  const { Body, Solid } = await import(join(out, 'body.js')), { laid, solidOf } = await import(join(here, 'page/hall.js')).catch(() => import(join(out, 'hall.js')));
  const facts = JSON.parse(readFileSync(join(out, 'told.json'), 'utf8')), files = readdirSync(out).filter((f) => /^shapes-\d+\.json$/.test(f)).sort((a, b) => parseInt(a.slice(7)) - parseInt(b.slice(7)));
  const town = laid(facts, gunzipSync(Buffer.concat(files.map((f) => Buffer.from(JSON.parse(readFileSync(join(out, f), 'utf8')), 'base64'))))), solid = new Solid({ facts: { cell: 24 }, cells: town.cells.filter((c) => c.layer < 3), heightAt: () => -Infinity }), body = new Body(solid, 0), rule = Rule.make(-31.3, 27.7, -1.36);
  const fills = () => solid.near(body.at[0], body.at[2], 4).forEach((c) => c.solid || solid.binned(c, solidOf(c, facts.looks)));
  body.at = [-43, 1.6, 31.9];
  fills();
  body.set(-43, 2, 31.9);
  let yaw = 1.8, t = 20, seats = 0;
  const goes = (x, z, near) => {
    for (let i = 0; i < 1500; i++, t += 1 / 30) {
      const dx = x - body.at[0], dz = z - body.at[2], far = Math.hypot(dx, dz);
      yaw = Math.atan2(dx, dz);
      rule.Step(1 / 30, body.at[0], body.at[2], yaw, Rule.Minutes(t));
      if (far < near) return;
      if (rule.carried && !rule.holds) continue;
      const pace = (rule.carried ? Rule.CarryPace : 1.75) / 30;
      fills();
      body.step(1 / 30, (dx / far) * pace, (dz / far) * pace, false);
    }
    assert.fail(`stuck at ${body.at} on the way to ${x}, ${z}`);
  }, waits = (s) => {
    for (let i = 0; i < s * 30; i++, t += 1 / 30) rule.Step(1 / 30, body.at[0], body.at[2], yaw, Rule.Minutes(t));
  }, takes = () => {
    goes(rule.x, rule.z, 1.4);
    assert.equal(rule.Takes(body.at[0], body.at[2], yaw), 1);
    waits(2.6);
    yaw = Math.atan2(rule.x - body.at[0], rule.z - body.at[2]);
    assert.equal(rule.Takes(body.at[0], body.at[2], yaw), 2);
  };
  for (const [x, z, at] of [[-6, 22.4, 100], [4.5, 21.9, 165], [15, 21.6, 222]]) {
    t = Math.max(t, at);
    takes();
    goes(x, z, 0.3);
    rule.Takes(body.at[0], body.at[2], yaw);
    waits(12);
    seats = rule.times;
  }
  assert.equal(seats, 3);
  takes();
  goes(Rule.SeatX - 2.1, Rule.SeatZ, 0.3);
  t = Math.max(t, 274);
  rule.Takes(body.at[0], body.at[2], yaw);
  waits(6);
  assert.equal(rule.old, 5);
  yaw = Math.atan2(rule.x - body.at[0], rule.z - body.at[2]);
  assert.equal(rule.Takes(body.at[0], body.at[2], yaw), 4);
  assert.ok(rule.given && t < 300, `${t}`);
});
