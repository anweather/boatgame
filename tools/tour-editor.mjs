#!/usr/bin/env node
// The old scripted run, driven step by step through the open Editor (Play/Probe): the same test scenes every time and a line of numbers for each, compared with the last run; under ten minutes (B01). The scripted run the game plays itself is tools/tour.mjs.
import { execFileSync } from 'node:child_process';
import { appendFileSync, existsSync, renameSync, rmSync } from 'node:fs';
import path from 'node:path';
import * as editor from './lib/editor.mjs';
import { here, root } from './lib/machine.mjs';
import { difference } from './lib/tour.mjs';

const usage = 'node tools/tour-editor.mjs [file to write, default this machine's: tools/tour.txt on the PC, tools/tour.mac.txt on the Mac]';
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const out = path.resolve(args[0] ?? here.tour);
const fresh = out + '.new';

const wait = (s) => new Promise((r) => setTimeout(r, s * 1000));
const r = async (code) => editor.text(await editor.tryEvaluate(code)).replace(/"/g, '');
const say = (line) => { console.log(line); appendFileSync(fresh, line + '\n'); };
const report = async (more = '') => say(await r(`return Probe.Instance.Report()${more};`));
const leg = async (s) => { await wait(s); await report(); };
async function finished(tries, every) {
  for (let n = 0; n <= tries; n++) {
    if (editor.yes(await editor.tryEvaluate('return Probe.Instance.Finished;'))) return;
    await wait(every);
  }
}
const hleg = async () => { await finished(100, 2); await report(); };
async function ready() {
  await editor.until('return UnityEngine.Application.isPlaying && Sea.Instance != null && Sailor.Mine != null && Castaway.Instance != null;', { seconds: 90, every: 2000, what: 'Play mode begun with the castaway' });
  await wait(1);
  await r('Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.Begun && !Castaway.Instance.Waiting;', { seconds: 90, every: 2000, what: "the castaway on the wreck island's beach" });
  await wait(1);
}
async function begin() {
  await editor.stopPlay();
  await wait(2);
  await editor.openScene();
  await editor.command('editor.playmode start', ['--run-in-background', 'true']);
  await ready();
}
const RAFT = 'var raft = UnityEngine.GameObject.Find("Log raft").GetComponent<Boat>(); var s = Sailor.Mine; var c = Castaway.Instance; var home = IslandPlan.Home(1); var wreck = IslandPlan.Wreck(1); var B = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance; typeof(Sailor).GetField("testGrip", B).SetValue(s, null); raft.row = 0f; raft.steer = 0f;';
const fromVillage = 'var q = UnityEngine.Quaternion.LookRotation(new UnityEngine.Vector3(home.villageWay.x, 0f, home.villageWay.y)); raft.Body.rotation = q; raft.transform.rotation = q;';

try {
  rmSync(fresh, { force: true });
  await editor.answers();
  await editor.autoTick(true);
  await begin();
  say(execFileSync('git', ['-C', root, 'log', '--oneline', '-1'], { encoding: 'utf8' }).trim().slice(0, 70));

  await r('var s = Sailor.Mine; var c = Castaway.Instance; s.TestLook(() => c.Site + UnityEngine.Vector3.up); var B = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance; typeof(Sailor).GetField("testMove", B).SetValue(s, new UnityEngine.Vector2(0f, 1f)); typeof(Sailor).GetField("testHold", B).SetValue(s, 2); Probe.Instance.Begin("1 walk down the beach to the frame", UnityEngine.Vector3.zero); return 1;');
  await leg(8);
  await r('var s = Sailor.Mine; var B = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance; typeof(Sailor).GetField("testMove", B).SetValue(s, UnityEngine.Vector2.zero); s.TestLook(() => null); return 1;');

  await r('Probe.Instance.BodyTour(); return 1;');
  await finished(40, 3);
  await report();

  await r(`${RAFT} c.SkipToRaft(); raft.Sail.set = 1f; s.TestTake(Grip.Tiller, UnityEngine.Vector2.zero); Probe.Instance.Begin("2 away from the wreck island under sail", new UnityEngine.Vector3(wreck.villageWay.x, 0f, wreck.villageWay.y)); Probe.Instance.Hurry(4f, 60f); return 1;`);
  await hleg();
  await r(`${RAFT} c.SkipToVillage(); raft.row = 1f; s.TestTake(Grip.Tiller, UnityEngine.Vector2.zero); ${fromVillage} Probe.Instance.Begin("3 away from the village by oar", new UnityEngine.Vector3(home.villageWay.x, 0f, home.villageWay.y)); Probe.Instance.Hurry(4f, 60f); return 1;`);
  await hleg();
  await r(`${RAFT} c.SkipToVillage(); raft.Sail.set = 1f; s.TestTake(Grip.Tiller, UnityEngine.Vector2.zero); ${fromVillage} Probe.Instance.Begin("4 away from the village under sail", new UnityEngine.Vector3(home.villageWay.x, 0f, home.villageWay.y)); Probe.Instance.Hurry(4f, 60f); return 1;`);
  await hleg();
  await r(`${RAFT} c.SkipToSea(); raft.Sail.set = 1f; s.TestTake(Grip.Tiller, UnityEngine.Vector2.zero); var w = Sea.Instance.weather.windToward; Probe.Instance.Begin("5 the open sea before the wind", new UnityEngine.Vector3(w.x, 0f, w.y)); Probe.Instance.Hurry(4f, 45f); return 1;`);
  await hleg();
  await r('Probe.Instance.Moor(); return 1;');
  await hleg();
  await r('Probe.Instance.Overboard(false, true, 8f); return 1;');
  await hleg();
  await r(`${RAFT} c.SkipToStorm(); s.TestTake(Grip.Anchor, UnityEngine.Vector2.zero); Probe.Instance.Begin("6 the storm, holding on", UnityEngine.Vector3.zero); Probe.Instance.Hurry(4f, 40f); return 1;`);
  await hleg();
  await r(`${RAFT} c.SkipToStorm(); Probe.Instance.Begin("7 the storm, hands empty", UnityEngine.Vector3.zero); Probe.Instance.Hurry(4f, 30f); return 1;`);
  await hleg();
  await r('Probe.Instance.Overboard(true, true, 8f); return 1;');
  await hleg();
  await r(`${RAFT} c.SkipToSea(); s.Strand(raft.transform.position + raft.transform.right * 3f - UnityEngine.Vector3.up * 1.5f, 0f); s.TestLook(() => raft.transform.position - UnityEngine.Vector3.up * 0.6f); typeof(Sailor).GetField("testMove", B).SetValue(s, new UnityEngine.Vector2(0f, 1f)); typeof(Sailor).GetField("testHold", B).SetValue(s, 2); Probe.Instance.Begin("8 swimming at and under the raft", UnityEngine.Vector3.zero); Probe.Instance.Hurry(4f, 20f); return 1;`);
  await hleg();

  const before = (await editor.errors()).length;
  await begin();
  await r(`${RAFT} c.SkipToRaft(); var way = new UnityEngine.Vector3(wreck.villageWay.x, 0f, wreck.villageWay.y); raft.Sail.set = 1f; s.TestTake(Grip.Tiller, UnityEngine.Vector2.zero); Probe.Instance.Begin("9 the first crossing", way); Probe.Instance.SteerTo(Village.Instance.DockHead); Probe.Instance.Hurry(8f, 2400f); return 1;`);
  await finished(200, 3);
  await report(' + (Probe.Instance.Finished ? "" : " (stopped by the tour\'s clock)")');
  await r('Probe.Instance.SteerTo(null); GameClock.SetMultiplier(1f); return 1;');

  say(`errors in the console: ${before + (await editor.errors()).length}`);
  await editor.stopPlay();
  await editor.autoTick(false);
  if (existsSync(out)) {
    console.log('--- against the last run:');
    for (const l of difference(out, fresh)) console.log(l);
  }
  renameSync(fresh, out);
} catch (e) {
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
  editor.fail(e);
}
