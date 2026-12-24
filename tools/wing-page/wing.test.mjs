// The way down flown without a picture, by the page's own hands and air (page/wing.js) over the made islands: how long it takes, how far it reaches, and whether one who trusts the drops lands beside the raft. Left out where the page is not made (node tools/wing-page/make.mjs --isles). `node tools/wing-page/wing.test.mjs --say` prints each flight's track.
import assert from 'node:assert/strict';
import { existsSync, readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';
import { gunzipSync } from 'node:zlib';
import { Below, Base, Sea } from '../walk-page/page/below.js';
import { Clouds } from '../walk-page/page/peak.js';
import { Air, End, Lip, Raft, Stage, steers } from '../walk-page/page/wing.js';
import { ClothWing$, Vector3$ } from '../walk-page/page/rules.js';

const here = dirname(fileURLToPath(import.meta.url)), isles = join(here, 'out/isles'), made = existsSync(join(isles, 'isles.json')), skip = made ? false : 'the page is not made', say = process.argv.includes('--say');
const nothing = new Proxy(function () {}, { get: (_, k) => (k === Symbol.toPrimitive ? () => 1 : k === 'getProgramParameter' ? () => 1 : k === 'getProgramInfoLog' ? () => '' : nothing), apply: () => nothing });
const gl = new Proxy({}, { get: (_, k) => (k === 'getProgramParameter' ? (p, what) => (what === 'uniforms' ? 0 : 1) : k === 'ACTIVE_UNIFORMS' ? 'uniforms' : typeof k === 'string' && k === k.toUpperCase() ? 1 : () => ({})) });

export function world(seconds = 1000) {
  const said = JSON.parse(readFileSync(join(isles, 'isles.json'), 'utf8')), bytes = said.isles.map((_, n) => new Uint8Array(gunzipSync(Buffer.from(JSON.parse(readFileSync(join(isles, `isle-${n}.json`), 'utf8')), 'base64')))), below = new Below(gl, { ...said, bytes }, false), clouds = new Clouds(gl, false);
  clouds.drift = [-6.4, -1.1];
  const air = new Air({ clouds, swells: 1 }, below);
  air.clock = seconds;
  return { below, air };
}

export function flies({ below, air }, hands, most = 1500) {
  const w = ClothWing$.make(Vector3$.make_Single_Single_Single(Lip.x, Lip.y + 1.5, Lip.z), Lip.heading), dt = 1 / 60, s = { w, t: 0, above: 0, within: 0, under: 0, turned: 0, track: [] };
  for (; s.t < most && w.stage !== Stage.Down; s.t += dt) {
    air.clock += dt;
    const p = w.at, wind = air.at(p), ground = Math.max(Sea, Sea + Math.max(below.high(p.x, p.z), below.roof(p.x, p.z)));
    if (w.stage === Stage.Afoot) {
      w.Runs(dt, 1, 0, Lip.y, p.x > Lip.ends, wind, p.y - Sea + 1000);
      continue;
    }
    if (p.y > -300 && air.ground(p.x, p.z) > 0) return { ...s, rock: true };
    const [pull, lean] = hands(w, dt, s), within = air.rule.Within(p) > 0.3, was = w.heading;
    if (w.stage === Stage.Aloft) w.Flies(dt, pull, lean, 0, 2, wind, air.rule.Tilts(p), 1 - Math.min(1, air.rule.Within(p) * 1.6), p.y - 1.5 - ground, p.y - Sea);
    w.Meets(dt, ground, ground <= Sea + 0.05, ground > Sea + 0.05 && below.roof(p.x, p.z) < 1 && below.wooded(p.x, p.z), wind);
    if (within) (s.within += dt), (s.turned += w.heading - was);
    else if (p.y > Base + 60) s.above += dt;
    else s.under += dt;
    if (Math.floor(s.t / 20) !== Math.floor((s.t - dt) / 20)) s.track.push([Math.round(s.t), Math.round(p.x), Math.round(p.y - Sea), Math.round(p.z), w.fast.toFixed(1), w.sinks.toFixed(1), Math.round((w.bank * 180) / Math.PI), within ? 'white' : '']);
  }
  return s;
}

const tells = (name, s) => {
  if (say) console.log(`${name}: ${(s.t / 60).toFixed(1)} min (above ${s.above.toFixed(0)} s, white ${s.within.toFixed(0)}, under ${s.under.toFixed(0)}), ${Math.hypot(s.w.at.x - Lip.x, s.w.at.z - Lip.z).toFixed(0)} m off, ends ${Object.keys(End)[s.w.end]} at ${s.w.at.x.toFixed(0)},${s.w.at.z.toFixed(0)}, turned ${((s.turned * 180) / Math.PI).toFixed(0)} in the white\n${s.track.map((v) => `  ${v.join(' ')}`).join('\n')}`);
  return s;
};
const toRaft = (air) => {
  const mind = {};
  return (w, dt) => steers(w, [Raft[0] + 14, Raft[1] - 20], air, dt, mind);
};

test('one who trusts the drops comes down on the water by the raft, in six to ten minutes', { skip }, () => {
  for (const seconds of [300, 1000, 5200]) {
    const all = world(seconds), s = tells(`to the raft at ${seconds}`, flies(all, toRaft(all.air)));
    assert.ok(s.t > 330 && s.t < 660, `${s.t}`);
    assert.equal(s.w.end, End.RanTheWaves);
    assert.ok(Math.hypot(s.w.at.x - Raft[0], s.w.at.z - Raft[1]) < 260);
    assert.ok(s.within > 25 && s.within < 200, `${s.within} s in the white`);
  }
});

test('straight on with the hands still, the next island is just out of reach, and pulled in it is far', { skip }, () => {
  const all = world(), s = tells('hands still', flies(all, () => [0, 0]));
  assert.ok(s.w.stage === Stage.Down);
  assert.ok(Math.abs(s.turned) > 0.6, `turned ${s.turned} in the white`);
  const deep = tells('pulled in', flies(world(), (w) => [0.8, -w.bank * 2]));
  assert.ok(deep.above < s.above * 0.8, `${deep.above} s above the cloud, ${s.above} with the hands still`);
});

test('flown well and straight for it, the next island can be reached, and hardly', { skip }, () => {
  const all = world(), mind = {}, s = tells('for the next island', flies(all, (w, dt) => {
    const [pull, lean] = steers(w, [-5350, -1500], all.air, dt, mind);
    return [w.at.y - Sea < 6 ? pull : -0.05, lean];
  })), left = Math.hypot(s.w.at.x + 5350, s.w.at.z + 1500);
  assert.ok(left < 900, `${left.toFixed(0)} m short of its middle`);
});
