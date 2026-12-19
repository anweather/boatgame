#!/usr/bin/env node
// The loom checked in play (B10): Play mode in the open Editor, the game begun and jumped to the village. Twelve bundles hung on the rack by script and the world's clock moved on twelve hours (the rack and the loom empty, a woven sail on the dock's head?) and six (half the cloth, six left?), at the village and again four kilometres off; the woven sail carried from the dock to the raft by hand and let go at its mast (fitted, the old sail rolled on the deck?), then the old one put back the same way; a save between the steps, the state changed, loaded (the same?). With --pictures <folder>: the loom empty, half and full, and the raft under each sail.
import { mkdirSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/land/loom.mjs [--times 2] [--pictures <folder>] [--verbose]
    each step's numbers, then "loom: as meant" or "loom: NOT as meant"`;

const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const times = Number(flag('--times', 2));
const pictures = flag('--pictures', null);
const verbose = args.includes('--verbose');
const wait = (ms) => new Promise((r) => setTimeout(r, ms));
const settle = (ms = 700) => wait(ms / times + 300);

const pre = `var s = Sailor.Mine; Boat raft = null; foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.IsTheRaft) raft = b;
var things = LooseThings.Instance; var c = Castaway.Instance; var loom = Loom.Instance; var rack = FlaxRack.Instance; var inv = System.Globalization.CultureInfo.InvariantCulture; var up = UnityEngine.Vector3.up;`;
const ev = async (code) => {
  const said = editor.text(await editor.evaluate(`${pre} ${code}`));
  if (verbose) console.log(`    ${code.slice(0, 100).replace(/\s+/g, ' ')} => ${said}`);
  return said;
};

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };

const sailsCode = `int dock = 0, aboard = 0, oldAboard = 0, any = 0; foreach (var x in things.All) { if (x == null || !x.IsSail) continue; any++; if (x.Kind == LooseKind.WovenSail && x.State == LooseState.Free && (x.transform.position - Village.Instance.DockHead).magnitude < 4f) dock++; if (x.State == LooseState.Aboard && x.On == raft) { if (x.Kind == LooseKind.OldSail) oldAboard++; else aboard++; } }`;
const stateCode = `${sailsCode} var yard = raft.transform.Find("Look/Rig/Boom/Yard");
return string.Format(inv, "rack {0} | loom {1} woven, cloth {2:0.00}, busy {3} | sails on the dock {4}, woven aboard {5}, old aboard {6}, in all {7} | the raft's sail {8} {9:0.0} m2, yard {10:0.00} m",
  Loom.Racked(), loom.Woven, loom.ClothShare, loom.Busy, dock, aboard, oldAboard, any, raft.Rig.Cloth, raft.Sail.area, yard != null ? yard.localScale.y * 2f : -1f);`;
const state = () => ev(stateCode);
const field = (text, name) => { const m = text.match(new RegExp(`${name} ([-\\d.]+)`)); return m ? Number(m[1]) : NaN; };

async function clear() {
  await ev(`for (int i = things.All.Count - 1; i >= 0; i--) { var x = things.All[i]; if (x != null && (x.IsSail || x.Kind == LooseKind.Flax)) things.Remove(x); } raft.Rig.Fit(SailCloth.Own); loom.Load(GameClock.World, 0); return 1;`);
  await settle();
}

async function hang(n) {
  await ev(`for (int k = 0; k < ${n}; k++) { var x = things.MakeThing(LooseKind.Flax, 5000 + k + (int)(GameClock.Time * 10f) * 40, rack.Middle, UnityEngine.Quaternion.identity); things.Hang(x); } return Loom.Racked();`);
  await settle();
}

async function hours(h) {
  await ev(`GameClock.MoveAhead(${h} * Loom.SecondsABundle); return 1;`);
  await settle();
}

async function saveCheck(what, change) {
  await ev('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().SaveNow(); return 1;');
  await settle();
  const before = await state();
  await ev(change);
  await settle();
  const changed = await state();
  await ev('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().LoadNow(); return 1;');
  await wait(6000);
  const after = await state();
  const strip = (t) => t.replace(/cloth [\d.]+/, 'cloth');
  check(strip(after) === strip(before) && changed !== before, `saved ${what}, changed (${changed}), loaded: ${after}`);
}

async function picture(name) {
  if (!pictures) return;
  await ev('SkyInScene.Handed.InScene.SetHour(10f); return 1;');
  await wait(1500);
  const file = path.join(path.resolve(pictures), `${name}.png`);
  if (!(await editor.capture(file))) console.log(`capture failed: ${name}`);
  else console.log(`    picture ${file}`);
}

async function lookAtLoom() {
  await ev(`var at = loom.transform.position + loom.transform.forward * 2.6f + loom.transform.right * 0.4f; s.Strand(at, loom.transform.eulerAngles.y + 180f); var look = loom.transform.position + up * 1.1f; s.TestLook(() => look); return 1;`);
}

async function takeAndFit(kind, from) {
  if (from === 'dock') {
    await ev(`Loose a = null; foreach (var x in things.All) if (x != null && x.Kind == LooseKind.${kind} && x.State == LooseState.Free) a = x;
var to = raft.transform.position - a.transform.position; to.y = 0f; var stand = a.transform.position - to.normalized * 1.2f; s.Strand(stand, UnityEngine.Mathf.Atan2(to.x, to.z) * UnityEngine.Mathf.Rad2Deg); s.TestLook(() => a.transform.position); s.TestHands(false, false); return a.Id;`);
  } else {
    await ev(`Loose a = null; foreach (var x in things.All) if (x != null && x.Kind == LooseKind.${kind} && x.State == LooseState.Aboard && x.On == raft) a = x;
s.Board(raft, raft.transform.TransformPoint(new UnityEngine.Vector3(-0.4f, 0f, -1.2f))); s.TestLook(() => a.transform.position); s.TestHands(false, false); return a.Id;`);
  }
  await settle();
  await ev('s.TestHands(true, false); return 1;');
  await settle();
  const held = await ev(`return things.InHand(0) != null ? things.InHand(0).Kind.ToString() : "nothing";`);
  if (from === 'dock') await ev('s.Board(raft, raft.transform.TransformPoint(new UnityEngine.Vector3(-0.4f, 0f, -1.2f))); s.TestHands(true, false); return 1;');
  await ev('s.TestLook(() => raft.Rig.MastFoot); s.TestHands(true, false); return 1;');
  await settle();
  let ring = 'none';
  for (let tries = 0; tries < 20 && ring === 'none'; tries++) {
    if (tries > 0) { await wait(500); await ev('s.TestLook(() => raft.Rig.MastFoot); s.TestHands(true, false); return 1;'); }
    ring = await ev('return s.LooseAt.HasValue && s.LoosePuts ? string.Format(inv, "{0:0.00} m from the mast\'s foot", (s.LooseAt.Value - raft.Rig.MastFoot).magnitude) : "none";');
  }
  await ev('s.TestHands(false, false); return 1;');
  await settle(1200);
  await ev('s.TestLook(() => null); return 1;');
  return { held, ring };
}

try {
  await take('loom.mjs');
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && UnityEngine.Camera.main != null && Castaway.Instance != null && LooseThings.Instance != null && Loom.Instance != null' });
  await editor.command('console clear');
  await editor.evaluate('Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 120, what: 'the start ready on the beach' });
  await editor.evaluate(`GameClock.SetMultiplier(${times}f); return 1;`);
  if (pictures) mkdirSync(path.resolve(pictures), { recursive: true });
  await ev('c.SkipToVillage(); s.TestLook(() => null); return 1;');
  await settle(1500);
  await clear();
  console.log(`a bundle takes ${await ev('return Loom.SecondsABundle.ToString("0.0", inv);')} s of the world's clock (an hour of a ${await ev('return Pace.Settings.dayMinutes.ToString("0.#", inv);')}-minute day)`);
  check(/rack 0 \| loom 0 woven/.test(await state()), `at the start: ${await state()}`);
  if (pictures) { await lookAtLoom(); await picture('loom-empty'); }

  const far = async () => ev('return string.Format(inv, "{0:0}", (s.transform.position - Village.Instance.Fire).magnitude);');
  const results = {};
  for (const where of ['village', 'sea']) {
    if (where === 'sea') { await ev('c.SkipToSea(); s.TestLook(() => null); return 1;'); await settle(1500); }
    const away = await far();
    await clear();
    await hang(12);
    const hung = await state();
    if (where === 'village') await saveCheck('with twelve on the rack', `GameClock.MoveAhead(3 * Loom.SecondsABundle); return 1;`);
    await hours(6);
    const six = await state();
    results[`${where} six`] = six;
    check(field(six, 'rack') === 6 && field(six, 'loom') === 6 && field(six, 'cloth') >= 0.5 && field(six, 'cloth') < 6.5 / 12 && field(six, 'dock') === 0,
      `${where} (the player ${away} m from the village's fire): twelve hung (${hung.split(' |')[0]}), six hours on: ${six}`);
    if (where === 'village') {
      if (pictures) { await lookAtLoom(); await picture('loom-half'); }
      await saveCheck('after six hours', `GameClock.MoveAhead(2 * Loom.SecondsABundle); return 1;`);
    }
    await hours(6);
    const twelve = await state();
    results[`${where} twelve`] = twelve;
    check(field(twelve, 'rack') === 0 && field(twelve, 'loom') === 0 && field(twelve, 'dock') === 1,
      `${where}: six hours more, twelve in all: ${twelve}`);
    await clear();
    await hang(12);
    await hours(12);
    const once = await state();
    results[`${where} once`] = once;
    check(field(once, 'rack') === 0 && field(once, 'loom') === 0 && field(once, 'dock') === 1, `${where}: twelve hung and twelve hours on at once: ${once}`);
  }
  const strip = (t) => t.replace(/ \| the raft's sail.*$/, '').replace(/cloth [\d.]+/, 'cloth');
  check(strip(results['village six']) === strip(results['sea six']) && strip(results['village twelve']) === strip(results['sea twelve']) && strip(results['village once']) === strip(results['sea once']),
    'the same numbers at the village and four kilometres off');

  await ev('c.SkipToVillage(); s.TestLook(() => null); return 1;');
  await settle(1500);
  if (pictures) {
    await clear();
    await hang(12);
    await ev('GameClock.MoveAhead(11.5 * Loom.SecondsABundle); return 1;');
    await settle();
    await lookAtLoom();
    await picture('loom-full');
    await ev('GameClock.MoveAhead(0.6 * Loom.SecondsABundle); return 1;');
    await settle();
  } else {
    await clear();
    await hang(12);
    await hours(12);
  }
  await saveCheck('with the sail on the dock', 'Loose a = null; foreach (var x in things.All) if (x != null && x.Kind == LooseKind.WovenSail) a = x; things.Remove(a); return 1;');
  const own = await state();
  const fitted = await takeAndFit('WovenSail', 'dock');
  const wovenNow = await state();
  check(fitted.held === 'WovenSail' && fitted.ring !== 'none' && /sail Woven 18\.0 m2/.test(wovenNow) && field(wovenNow, 'old aboard') === 1 && field(wovenNow, 'yard') > field(own, 'yard') * 1.3,
    `the woven sail taken off the dock (in hand: ${fitted.held}), carried aboard, the ring ${fitted.ring}, let go: ${wovenNow} (the yard was ${field(own, 'yard')} m)`);
  if (pictures) {
    await ev('raft.Sail.set = 1f; var stand = Village.Instance.DockHead; var look = raft.transform.position + up * 1.8f; var to = look - stand; s.Strand(stand + up * 0.05f, UnityEngine.Mathf.Atan2(to.x, to.z) * UnityEngine.Mathf.Rad2Deg); s.TestLook(() => look); return 1;');
    await picture('raft-woven-sail');
  }
  await saveCheck('with the woven sail fitted', 'raft.Rig.Fit(SailCloth.Own); return 1;');
  const back = await takeAndFit('OldSail', 'deck');
  const ownAgain = await state();
  check(back.held === 'OldSail' && /sail Own 12\.0 m2/.test(ownAgain) && field(ownAgain, 'woven aboard') === 1 && Math.abs(field(ownAgain, 'yard') - field(own, 'yard')) < 0.01,
    `the old sail taken off the deck and let go at the mast (the ring ${back.ring}): ${ownAgain}`);
  if (pictures) {
    await ev('raft.Sail.set = 1f; var stand = Village.Instance.DockHead; var look = raft.transform.position + up * 1.8f; var to = look - stand; s.Strand(stand + up * 0.05f, UnityEngine.Mathf.Atan2(to.x, to.z) * UnityEngine.Mathf.Rad2Deg); s.TestLook(() => look); return 1;');
    await picture('raft-own-sail');
  }
  await saveCheck('with the old sail back', 'raft.Rig.Fit(SailCloth.Woven); return 1;');
  const r = await editor.command('console get', ['--level', 'error'], { timeoutSeconds: 60 });
  let entries = [];
  try { entries = JSON.parse(r.out).entries ?? []; } catch { }
  const errs = entries.filter((e) => !/UnityEditor\.Search|Unity\.Pipeline/.test(e.stackTrace ?? '') && !/^Failed to handle \/api\//.test(e.message ?? '') && !/Starter Assets|RobotKit/.test(e.message ?? '')).map((e) => e.message ?? '');
  check(errs.length === 0, `errors in the console: ${errs.length}${errs.length ? ` (${errs[0].slice(0, 160)})` : ''}`);
} catch (e) {
  editor.fail(e);
  ok = false;
} finally {
  await editor.evaluate('GameClock.SetMultiplier(1f); return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
console.log(ok ? 'loom: as meant' : 'loom: NOT as meant');
process.exit(ok ? 0 : 1);
