#!/usr/bin/env node
// How hurrying shows, filmed from the raft (B176): Play mode in the open Editor, on the open sea under sail, looking astern at the wake. The player sits (the hurry begins, the wake and the wind lines stretch, the sound lifts), then stands at the given second (it falls back); small pictures thirty times a second (FrameMeter.Record) and the game's multiplier, the pitch lift and the stretch each second.
import { mkdirSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = 'node tools/measure/play/hurry-film.mjs <folder> [seconds, default 30] [stand at, default 20]';
const args = process.argv.slice(2);
if (!args[0] || args[0] === '--help' || args[0] === '-h') { console.log(usage); process.exit(args[0] ? 0 : 1); }
const out = path.resolve(args[0]);
const seconds = Number(args[1] ?? 30), standAt = Number(args[2] ?? 20);
mkdirSync(out, { recursive: true });
const wait = (ms) => new Promise((r) => setTimeout(r, ms));
const pre = 'var s = Sailor.Mine; var inv = System.Globalization.CultureInfo.InvariantCulture; Boat Raft() { foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.IsTheRaft && !b.Stowed) return b; return null; }';
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));

try {
  await take('hurry-film.mjs');
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Castaway.Instance != null && Sailor.Mine != null && Hurrying.Instance != null' });
  await editor.evaluate('Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 120, what: 'the skip points ready' });
  await ev('Castaway.Instance.SkipToSea(); return 1;');
  await wait(3000);
  await ev('SkyInScene.Handed.InScene.SetHour(11f); SkyInScene.Handed.InScene.driveSea = false; var w = SeaInScene.Handed.InScene.weather; w.windStrength = 2.5f; SeaInScene.Handed.InScene.weather = w; var r = Raft(); r.Sail.set = 1f; r.gameObject.AddComponent<Autopilot>().offWind = 150f; return 1;');
  await wait(8000);
  await ev('var r = Raft(); s.TestLook(() => r.transform.position - r.transform.forward * 14f - UnityEngine.Vector3.up * 1.5f); return 1;');
  await wait(1500);
  await ev(`var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); fm.show = false; var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.show = false; fm.Record(@"${out}", ${seconds}f, 30f); return 1;`);
  const from = Date.now();
  await wait(2000);
  await ev('s.TestRest(); return 1;');
  let stood = false;
  while (Date.now() - from < seconds * 1000) {
    await wait(1000);
    const t = (Date.now() - from) / 1000;
    if (!stood && t >= standAt) { await ev('s.TestJump(); return 1;'); stood = true; }
    console.log(`${t.toFixed(0).padStart(3)} s: ${await ev('return string.Format(inv, "{0} the game {1:0.00} times, the pitch {2:0.000}, the wake and the wind lines {3:0.00}", s.Pose, GameClock.Multiplier, Voices.Lift, Hurry.Stretch(GameClock.Multiplier));')}`);
  }
  await editor.until('return !UnityEngine.Object.FindFirstObjectByType<FrameMeter>().IsRecording;', { seconds: seconds * 20 + 120, what: 'the film finished' });
  console.log(`film in ${out}`);
} catch (e) { editor.fail(e); } finally {
  await editor.stopPlay().catch(() => { });
}
