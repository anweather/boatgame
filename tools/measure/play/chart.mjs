#!/usr/bin/env node
// The chart in the hands (H11), in the open Editor's Play mode, filmed for the user: the ship laid at her pier, the player at her lectern by the wheel takes the chart up; the raft then carried from 60 m off the village's dock to off the forest island's landing a step a second, the chart held, fed by the eyes as it goes (its redraws seen as they are inked); then the debug row's whole chart. Pictures four a second into <folder>/frames and an MP4; the chart's lines (islands, redraws, drawings) and the costs with the chart held.
import { execFileSync } from 'node:child_process';
import { mkdirSync, rmSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = 'node tools/measure/play/chart.mjs <folder> [--steps 90] [--no-whole]';
const args = process.argv.slice(2);
if (!args[0] || args.includes('--help')) { console.log(usage); process.exit(args[0] ? 0 : 1); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const folder = path.resolve(args[0]);
const steps = Number(flag('--steps', 90));
const frames = path.join(folder, 'frames');
rmSync(frames, { recursive: true, force: true });
mkdirSync(frames, { recursive: true });
const inv = 'System.Globalization.CultureInfo.InvariantCulture';
const pre = `var s = Sailor.Mine; var cc = CrewChart.Instance; var sheet = ChartSheet.Instance; var inv = ${inv}; int seed = Islands.Instance.seed;`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));
let n = 0;
const shot = async () => { await editor.capture(path.join(frames, `${String(n++).padStart(4, '0')}.png`)); };
const said = () => ev('return string.Format(inv, "{0} islands, {1} redraws, {2} drawings, held {3}, span {4:0} m", cc.Chart.islands.Count, cc.Redraws, sheet.Drawings, sheet.Held, cc.Chart.span.Width(cc.Chart.settings));');
const film = async (seconds) => { const end = Date.now() + seconds * 1000; while (Date.now() < end) { await shot(); await editor.seconds(0.2); } };

let done = false;
try {
  await take('chart.mjs');
  await editor.ready();
  if (await editor.playing()) await editor.stopPlay();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Village.Instance != null && Islands.Instance.Ready && CrewChart.Instance != null && OwnRafts.Instance != null' });
  await ev('var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false; Sky.Instance.SetHour(11f); OwnRafts.Instance.LayShip(); return 1;');
  await editor.frames(60);
  await ev('var ship = OwnRafts.Instance.ship; var foot = ship.transform.TransformPoint(ShipPlan.Helm + ChartSheet.ShipLectern + new UnityEngine.Vector3(0f, 0f, 1.1f)); s.Board(ship, foot); s.TestMove(UnityEngine.Vector2.zero); var lectern = ship.transform.Find("Ship\'s chart"); return 1;');
  await editor.frames(30);
  await ev('var t = OwnRafts.Instance.ship.transform.Find("Ship\'s chart/Chart"); var at = t != null ? t.position : s.transform.position; s.TestLook(() => at); return t != null ? "lectern" : "no lectern";').then((r) => console.log(`the ship's lectern: ${r}`));
  await editor.until('return Sailor.Mine.LooseAt != null;', { seconds: 20, every: 200, what: 'the aim ring on the chart' });
  await shot();
  await ev('s.TestClose(true); return 1;');
  await editor.frames(3);
  await ev('s.TestClose(false); return 1;');
  await editor.frames(10);
  await ev('var ahead = UnityEngine.Camera.main.transform.position + OwnRafts.Instance.ship.transform.forward * 5f; s.TestLook(() => ahead); return 1;');
  console.log(`taken from the ship's lectern: ${await said()}`);
  await film(6);
  await ev('sheet.Hold(false); return 1;');
  await ev(`Boat raft = null; foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.IsTheRaft && !b.Stowed) raft = b; var from = Castaway.CrossingFrom(seed); var at = new UnityEngine.Vector3(from.x, 0.2f, from.z); raft.MakeFast(null, 0f); raft.Body.isKinematic = true; raft.Body.position = at; raft.transform.position = at; s.Board(raft, raft.transform.TransformPoint(new UnityEngine.Vector3(0f, 0f, 0.6f))); return 1;`);
  await editor.frames(30);
  await ev('sheet.Hold(true); return 1;');
  console.log(`aboard the raft off the village, the chart held: ${await said()}`);
  for (let i = 1; i <= steps; i++) {
    await ev(`Boat raft = null; foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.IsTheRaft && !b.Stowed) raft = b; var from = Castaway.CrossingFrom(seed); var to = Castaway.ForestOff(seed); var at = UnityEngine.Vector3.Lerp(from, to, ${i}f / ${steps}f); at.y = 0.2f; var face = to - from; face.y = 0f; raft.Body.position = at; raft.transform.SetPositionAndRotation(at, UnityEngine.Quaternion.LookRotation(face)); return 1;`);
    await editor.seconds(0.6);
    await shot();
    if (i % 15 === 0) console.log(`  step ${i}: ${await said()}`);
  }
  await film(6);
  console.log(`off the forest island: ${await said()}`);
  if (!args.includes('--no-whole')) {
    await ev('cc.Unlock(true); return 1;');
    await editor.until('return ChartSheet.Instance.Drawings > 0 && !ChartSheet.Instance.Drawing;', { seconds: 120, every: 1000, what: 'the whole chart drawn' }).catch(() => 0);
    await film(8);
    console.log(`the whole chart: ${await said()}`);
    await ev('cc.Unlock(false); return 1;');
  }
  await ev('Cost.Report(); return 1;');
  await editor.frames(300);
  console.log((await ev('return Cost.Report();')).split('\n').filter((l, i) => i < 1 || /Chart/.test(l)).join('\n'));
  const out = path.join(folder, 'the-chart-in-the-hands.mp4');
  execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '5', '-i', path.join(frames, '%04d.png'), '-vf', 'scale=1280:-2', '-c:v', 'libx264', '-pix_fmt', 'yuv420p', '-crf', '26', out]);
  console.log(`film: ${n} pictures -> ${out}`);
  done = true;
} catch (e) { editor.fail(e); }
finally { await editor.stopPlay().catch(() => { }); }
process.exit(done ? 0 : 1);
