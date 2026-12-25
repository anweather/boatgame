#!/usr/bin/env node
// The skip points in a high sea, checked in play (B37): Play mode in the open Editor, begun wrecked, the sea held high by hand (a hurricane's for F8). F6, then F9 and F8 several times each: the raft's height over the floating height on the sea under it at the moment of the skip (within 0.2 m), then over the next 5 s the most it stands off that height (under 0.5 m: not thrown), its fastest rise and its most tilt (upright: under 30 deg). Then a new game begun (B63): no storm overhead, no rain.
import * as editor from '../../lib/editor.mjs';

const usage = `node tools/measure/land/skip.mjs [--times <each, 3>] [--swell <m, 4>] [--verbose]
    a line a skip, then "skip: as meant" or "skip: NOT as meant"`;

const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const times = Number(flag('--times', 3));
const swell = Number(flag('--swell', 4));
const verbose = args.includes('--verbose');
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

const pre = `var inv = System.Globalization.CultureInfo.InvariantCulture; var sea = SeaInScene.Handed.InScene;
Boat Raft() { foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.IsTheRaft && !b.Stowed) return b; return null; }
string Off() { var r = Raft(); if (r == null) return "none"; var p = r.transform.position; return string.Format(inv, "{0:0.000} {1:0.000} {2:0.000} {3:0.000} {4:0.000}", p.y - sea.HeightAt(p) - r.Hull.Water.Afloat(r.Body.mass), r.Body.linearVelocity.y, UnityEngine.Vector3.Angle(r.transform.up, UnityEngine.Vector3.up), p.y, sea.HeightAt(p)); }`;
const ev = async (code) => {
  const said = editor.text(await editor.evaluate(`${pre} ${code}`));
  if (verbose) console.log(`    ${code.slice(0, 110).replace(/\s+/g, ' ')} => ${said}`);
  return said;
};
const high = `SkyInScene.Handed.InScene.driveSea = false; var w = sea.weather; w.windStrength = 3.5f; w.gusts = 0f; w.swellHeight = ${swell}f; w.swellLength = 160f; if (w.windToward.sqrMagnitude < 0.01f) w.windToward = new UnityEngine.Vector2(-0.6f, -0.8f); w.swellToward = w.windToward; sea.weather = w;`;
const read = (t) => { const n = t.split(' ').map(Number); return { off: n[0], rise: n[1], tilt: n[2], y: n[3], surface: n[4] }; };

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };

async function skip(name, call) {
  const at = read(await ev(`Castaway.Instance.${call}(); return Off();`));
  let off = 0, rise = 0, tilt = 0;
  const end = Date.now() + 5000;
  await wait(100);
  const settled = read(await ev('return Off();'));
  while (Date.now() < end) {
    const n = read(await ev('return Off();'));
    off = Math.max(off, Math.abs(n.off));
    rise = Math.max(rise, n.rise);
    tilt = Math.max(tilt, n.tilt);
    await wait(100);
  }
  check(Math.abs(at.off) <= 0.2 && off < 0.5 && tilt < 30, `${name}: at the skip ${at.off.toFixed(2)} m off its floating height (raft at ${at.y.toFixed(2)}, the sea ${at.surface.toFixed(2)}), ${settled.off.toFixed(2)} m a moment on; the next 5 s: most off ${off.toFixed(2)} m, fastest rise ${rise.toFixed(2)} m/s, most tilt ${tilt.toFixed(1)} deg`);
}

try {
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && SeaInScene.Handed.InScene != null && Castaway.Instance != null && Sailor.Mine != null' });
  await editor.command('console clear');
  await ev(`${high} return 1;`);
  await editor.evaluate('Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 120, what: 'the start ready on the beach' });
  await wait(3000);
  await skip('F6, the raft built where it lies', 'SkipToRaft');
  for (let k = 0; k < times; k++) {
    await ev(`${high} return 1;`);
    await wait(1700);
    await skip(`F9, the open sea (${k + 1})`, 'SkipToSea');
  }
  for (let k = 0; k < times; k++) {
    await skip(`F8, the storm (${k + 1})`, 'SkipToStorm');
    await wait(1700);
  }
  await ev('Castaway.Instance.Begin(); return 1;');
  await wait(4000);
  const after = (await ev('var h = SkyInScene.Handed.InScene.Here; return string.Format(inv, "{0} {1:0.00} {2}", Castaway.Instance.Storming, UnityEngine.Mathf.Max(h.Rain, h.rainSheet), SkyInScene.Handed.InScene.force.HasValue);')).split(' ');
  check(after[0] === 'False' && Number(after[1]) === 0 && after[2] === 'False', `a new game begun after F8: the storm let go (storming ${after[0]}, rain ${after[1]}, the sky forced ${after[2]})`);
  const errs = (await editor.errors()).filter((m) => !/Starter Assets|RobotKit|UnityEditor\.Search|Failed to handle \/api\//.test(m));
  check(errs.length === 0, `errors in the console: ${errs.length}${errs.length ? ` (${String(errs[0]).slice(0, 160)})` : ''}`);
} catch (e) {
  editor.fail(e);
  ok = false;
} finally {
  await editor.evaluate('if (SkyInScene.Handed.InScene != null) SkyInScene.Handed.InScene.driveSea = true; return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
console.log(ok ? 'skip: as meant' : 'skip: NOT as meant');
process.exit(ok ? 0 : 1);
