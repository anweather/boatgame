#!/usr/bin/env node
// The ship in a save (B331), in the open Editor's Play mode, in the Editor's own save folder (never the player's): "water" lays her alongside, casts her off, pours 20 m3 into her and streams her sea anchor, saves, then empties her, takes the cone in and moves her 150 m, loads, and prints the water and the cone before and the moment the load has put them back (the cone within 0.25 m across the sea: she rides a fraction of a second on before it is read, and it hangs 2 m under the sea where it is, so its height is the sea's); "old <file>" writes a save from before B331 (version 17, as 0.0.11 wrote it) with the ship tied to her mooring where 0.0.11 laid her, at the pile off the dock's head (OwnRaftPlan.ShipMooring); "load-old <file>" loads such a save and prints how far she lies from her berth and how long the gangway is.
import { copyFileSync, readFileSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { clearEditorSaves, editorSaves } from '../../lib/machine.mjs';

const usage = `node tools/measure/boats/ship-save.mjs water | old <file> | load-old <file>
    water:    "before the save: ...", "after the load: ...", then "water and cone: the same|NOT the same"
    old:      writes the version 17 save text with the ship at the old pile to <file>
    load-old: "loaded: N m from her berth, the gangway M m; at her berth|NOT at her berth"`;
const [mode, file] = process.argv.slice(2);
if (!['water', 'old', 'load-old'].includes(mode) || (mode !== 'water' && !file)) { console.log(usage); process.exit(mode === '--help' || mode === '-h' ? 0 : 1); }

const OldVersion = 17;
const ConeMoves = 0.25;
const pre = 'var inv = System.Globalization.CultureInfo.InvariantCulture; var o = OwnRafts.Instance; var sh = o.ship; var sea = SeaInScene.Handed.InScene;';
const r = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));
const gameSeconds = async (n) => { const t = Number(await r('return GameClock.Time;')); await editor.until(`return GameClock.Time >= ${t + n}f;`, { seconds: n * 20 + 120, every: 250, what: `${n} s of play` }); };
const saved = path.join(editorSaves, 'save.json');
const state = 'var a = sh.SeaAnchor; return string.Format(inv, "{0:0.00} m3 in her; the cone {1}, {2:0.0} m out at ({3:0.0}, {4:0.0}, {5:0.0}); she at ({6:0.0}, {7:0.0})", sh.Bilge.Water, sh.Gear.ConeOnLine ? "on the line" : "not on the line", a.Out, a.Cone.x, a.Cone.y, a.Cone.z, sh.transform.position.x, sh.transform.position.z);';
const berth = 'var b = o.Pier.berth; var g = Gangway.Instance; float off = new UnityEngine.Vector2(sh.transform.position.x - b.at.x, sh.transform.position.z - b.at.y).magnitude; return string.Format(inv, "{0:0.00}|{1:0.00}|{2}", off, g != null ? (g.Head - g.Foot).magnitude : -1f, sh.Afloat.Alongside ? "alongside" : "not alongside");';

function oldText(text) {
  const lines = text.split('\n');
  const at = (name) => lines.findIndex((l) => l.startsWith(`    "${name}":`));
  const end = at('aboardShip');
  const kept = end >= 0 ? lines.slice(0, end + 1) : lines.slice(0, -2);
  kept[kept.length - 1] = kept[kept.length - 1].replace(/,$/, '');
  return [...kept, '}'].join('\n').replace(/"version": \d+/, `"version": ${OldVersion}`);
}

async function begin() {
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sailor.Mine != null && OwnRafts.Instance != null && Village.Instance != null && Castaway.Instance != null' });
  await r('if (!Castaway.Instance.CanSkip) Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 60, what: 'the skip points open' });
  await r('Castaway.Instance.SkipToVillage(); return 1;');
  await gameSeconds(2);
  await r('o.LayShip(); return 1;');
  await gameSeconds(2);
}

async function water() {
  await begin();
  await r('sh.Afloat.HeldBy = null; sh.Afloat.ShowTie(null, 0f); var to = sh.transform.position + sh.transform.right * 120f; Castaway.Instance.Place(sh, to, sh.transform.rotation); sh.Afloat.Stir(); return 1;');
  await gameSeconds(2);
  await r('sh.Bilge.Pour(20f); var a = sh.SeaAnchor; var stem = sh.transform.TransformPoint(a.stem); var f = sh.transform.forward; f.y = 0f; var cone = stem + f.normalized * a.line * 0.9f; cone.y = sea.HeightAt(cone) - SeaAnchor.Hang; sh.Step.ConeOnLine = true; a.Restore(cone, a.line); return 1;');
  await gameSeconds(1);
  const before = await r(state);
  console.log(`before the save: ${before}`);
  await r('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().SaveNow(); return 1;');
  await gameSeconds(1);
  await r('sh.Bilge.Empty(); sh.Gear.TakeInAnchors(); var to = sh.transform.position + sh.transform.right * 150f; Castaway.Instance.Place(sh, to, sh.transform.rotation); return 1;');
  await gameSeconds(1);
  console.log(`emptied, taken in and moved: ${await r(state)}`);
  await r('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().LoadNow(); return 1;');
  await editor.until('return OwnRafts.Instance.ship.Gear.ConeOnLine || OwnRafts.Instance.ship.Bilge.Water > 0.01f;', { seconds: 60, every: 50, what: 'the load' }).catch(() => { });
  const after = await r(state);
  console.log(`after the load: ${after}`);
  const nums = (s) => (s.match(/-?\d+\.\d+/g) ?? []).map(Number);
  const [w0, o0, x0, y0, z0] = nums(before), [w1, o1, x1, y1, z1] = nums(after);
  const same = Math.abs(w0 - w1) < 0.05 && Math.abs(o0 - o1) < 0.05 && Math.hypot(x0 - x1, z0 - z1) < ConeMoves && after.includes('on the line');
  console.log(`water and cone: ${same ? 'the same' : 'NOT the same'}`);
  return same;
}

async function old() {
  await begin();
  const at = await r(`var plan = IslandPlan.Home(Village.Instance.seed); var m = OwnRaftPlan.ShipMooring(plan.dockFrom, plan.villageWay, plan.dockLength, sh.design.length, sh.design.beam, ShipPlan.Draft, p => Islands.Instance.HeightAt(p), sea.level);
var to = new UnityEngine.Vector3(m.at.x, sea.level, m.at.y); var turned = UnityEngine.Quaternion.LookRotation(new UnityEngine.Vector3(m.facing.x, 0f, m.facing.y), UnityEngine.Vector3.up);
Castaway.Instance.Place(sh, to, turned); sh.Afloat.ShowTie(o.ShipMooring, OwnRaftPlan.ShipRope); sh.Afloat.HeldBy = o.ShipMooring; sh.Afloat.Settle(); return string.Format(inv, "({0:0.0}, {1:0.0}), the pile at ({2:0.0}, {3:0.0})", m.at.x, m.at.y, m.post.x, m.post.y);`);
  await gameSeconds(1);
  await r('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().SaveNow(); return 1;');
  await gameSeconds(1);
  writeFileSync(file, oldText(readFileSync(saved, 'utf8').replace(/\r\n/g, '\n')));
  console.log(`the ship at the old pile's berth ${at}, tied to her mooring: version ${OldVersion} save written to ${file}`);
  return true;
}

async function loadOld() {
  await begin();
  copyFileSync(file, saved);
  await r('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().LoadNow(); return 1;');
  await editor.seconds(4);
  const [off, plank, along] = (await r(berth)).split('|');
  const ok = Number(off) < 0.5 && Math.abs(Number(plank) - 3) < 0.5 && along === 'alongside';
  console.log(`loaded: ${off} m from her berth, the gangway ${plank} m, ${along}; ${ok ? 'at her berth' : 'NOT at her berth'}`);
  return ok;
}

let ok = false;
try {
  clearEditorSaves();
  ok = await { water, old, 'load-old': loadOld }[mode]();
  const { ours } = await editor.gameErrors();
  console.log(`errors of ours in the console: ${ours.length}${ours.length ? ` (${String(ours[0]).slice(0, 200)})` : ''}`);
} catch (e) { editor.fail(e); }
finally {
  await editor.stopPlay().catch(() => { });
  clearEditorSaves();
}
process.exit(ok ? 0 : 1);
