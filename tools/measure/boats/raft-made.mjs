#!/usr/bin/env node
// The raft made a home, seen in play (#1656): Play mode in an Editor opened with the switches (tools/make/reopen.mjs open --with -raft-made --with -people). Two sailors aboard, one the player's own body and one set beside them; her steps one by one from one place, then all of her by noon, low sun and night, from the helm, the bow, the water and afar.
import { mkdirSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';

const usage = `node tools/measure/boats/raft-made.mjs <folder> [--only step-3,helm-noon,...] [--no-play]
    a picture a scene; --no-play: the Editor is already in Play mode`;
const args = process.argv.slice(2);
if (!args.length || args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const folder = path.resolve(args[0]), only = args.includes('--only') ? args[args.indexOf('--only') + 1].split(',') : null;
const wait = (ms) => new Promise((r) => setTimeout(r, ms));
const pre = `var s = Sailor.Mine; var inv = System.Globalization.CultureInfo.InvariantCulture; var up = UnityEngine.Vector3.up;
Boat Raft() { foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.IsTheRaft && !b.Stowed) return b; return null; }`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`, { timeoutSeconds: 120 }));

async function camera(at, to, fov, under) {
  await ev(`var old = UnityEngine.GameObject.Find("Raft camera"); if (old != null) UnityEngine.Object.DestroyImmediate(old);
var cam = new UnityEngine.GameObject("Raft camera").AddComponent<UnityEngine.Camera>(); cam.depth = 100f; cam.fieldOfView = ${fov}f; cam.nearClipPlane = 0.05f; cam.farClipPlane = UnityEngine.Camera.main.farClipPlane; var r = Raft();
UnityEditor.EditorApplication.CallbackFunction f = null;
f = () => { if (cam == null || !UnityEngine.Application.isPlaying || r == null) { UnityEditor.EditorApplication.update -= f; return; }
  var level = UnityEngine.Quaternion.Euler(0f, r.transform.eulerAngles.y, 0f); var mid = r.transform.position; var p = mid + level * new UnityEngine.Vector3(${at.map((x) => x + 'f').join(', ')}); var q = mid + level * new UnityEngine.Vector3(${to.map((x) => x + 'f').join(', ')});
  cam.transform.SetPositionAndRotation(p, UnityEngine.Quaternion.LookRotation(q - p)); };
UnityEditor.EditorApplication.update += f; return 1;`);
}

const mate = (sits) => ev(`var had = UnityEngine.GameObject.Find("Raft mate"); if (had != null) UnityEngine.Object.DestroyImmediate(had);
var m = RobotBody.Make("Raft mate", false, 1); var r = Raft(); UnityEditor.EditorApplication.CallbackFunction f = null;
f = () => { if (m == null || r == null || !UnityEngine.Application.isPlaying) { UnityEditor.EditorApplication.update -= f; return; }
  float yaw = r.transform.eulerAngles.y + ${sits.yaw}f; m.Deck = r; m.DeckFloor = ${sits.floor ?? 0}f;
  m.Pose(r.transform.TransformPoint(new UnityEngine.Vector3(${sits.at.map((x) => x + 'f').join(', ')})), yaw, 0f, RobotBody.EyeHeight - ${sits.at[1]}f, false, 0f, null, null, null, Rest.Pose.${sits.rest ?? 'Up'}, false); };
UnityEditor.EditorApplication.update += f; return 1;`);

async function waveOver() {
  let most = -9;
  for (let i = 0; i < 200; i++) {
    const over = Number(await ev('var r = Raft(); float most = -9f; foreach (float z in new[] { -1f, 0f, 1f }) { var p = r.transform.TransformPoint(new UnityEngine.Vector3(0f, 0f, z)); most = UnityEngine.Mathf.Max(most, r.theSea.HeightAt(p) - p.y); } return most.ToString("0.000", inv);'));
    if (!(over > -9)) return 'not told';
    most = Math.max(most, over);
    if (over > 0.08) return over;
    await wait(150);
  }
  return `at most ${most}`;
}

const steers = `s.TestGrab(0, Grip.Tiller);`;
const steps = Array.from({ length: 9 }, (_, n) => ({ name: `step-${n}`, steps: n, hour: 11, at: [2.9, 2.0, 3.6], to: [0, 0.45, -0.4], fov: 44, does: steers }));
const scenes = [
  ...steps,
  { name: 'bow-aft-noon', hour: 12, at: [0.42, 1.0, 1.35], to: [0, 0.72, -1.6], fov: 72, does: steers },
  { name: 'bow-aft-low', hour: 17.4, at: [0.42, 1.0, 1.35], to: [0, 0.72, -1.6], fov: 72, does: steers },
  { name: 'helm-noon', own: true, hour: 12, does: steers, look: 's.TestLook(() => Raft().transform.position + Raft().transform.forward * 30f + up * 0.6f); s.TestHands(true, false);' },
  { name: 'helm-low', own: true, hour: 17.4, does: steers, look: 's.TestLook(() => Raft().transform.position + Raft().transform.forward * 30f + up * 0.6f); s.TestHands(true, false);' },
  { name: 'own-oars', own: true, hour: 12, does: 's.TestGrab(0, Grip.Oar); s.TestGrab(1, Grip.Oar);', look: 's.TestLook(() => s.Holding[1] != null ? s.Holding[1].HandAt(s.view.transform.position) : Raft().transform.position); s.TestHands(true, true);' },
  { name: 'rowing-side', hour: 12, does: 's.TestGrab(0, Grip.Oar); s.TestGrab(1, Grip.Oar);', look: 's.TestMove(new UnityEngine.Vector2(0f, 1f));', at: [2.7, 1.3, 1.9], to: [0, 0.5, 0], fov: 50 },
  { name: 'swim-noon', hour: 12, at: [4.6, 0.35, 1.0], to: [0, 0.6, -0.3], fov: 55, does: steers },
  { name: 'swim-low', hour: 17.4, at: [4.6, 0.35, 1.0], to: [0, 0.6, -0.3], fov: 55, does: steers },
  { name: 'under-noon', hour: 12, at: [2.2, -2.3, 2.4], to: [0, -0.2, -0.2], fov: 60, does: steers },
  { name: 'astern-low', hour: 17.4, at: [-2.2, 1.7, -4.2], to: [0, 0.7, 0], fov: 50, does: steers },
  { name: 'evening-40m', hour: 18.0, at: [36, 3.0, 17], to: [0, 1.5, 0], fov: 14, does: steers },
  { name: 'night', hour: 22, at: [3.6, 1.7, -2.4], to: [0, 0.75, -0.2], fov: 50, does: steers },
  { name: 'night-bow-aft', hour: 22, at: [0.42, 1.0, 1.35], to: [0, 0.72, -1.6], fov: 72, does: steers },
  { name: 'night-60m', hour: 22, at: [52, 3.0, 30], to: [0, 1.5, 0], fov: 14, does: steers },
  { name: 'night-helm', own: true, hour: 22, does: steers, look: 's.TestLook(() => Raft().transform.position + Raft().transform.forward * 30f + up * 0.6f); s.TestHands(true, false);' },
  ...[0, 1, 2, 3, 4, 5].map((n) => ({ name: `wave-${n}`, sea: 26, hour: 14, at: [4.4, 1.9, 1.4], to: [0, 0.45, -0.2], fov: 52, does: steers })),
];

try {
  mkdirSync(folder, { recursive: true });
  await editor.ready();
  if (!args.includes('--no-play')) {
    if (await editor.playing()) await editor.stopPlay();
    await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sailor.Mine != null && Sailor.Mine.boat != null && Village.Instance != null', seconds: 300 });
  }
  await editor.gizmos(false);
  console.log(await ev(`var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false; var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (fm != null) fm.show = false; SkyInScene.Handed.InScene.force = new WeatherCells.Local { humidity = 0.4f, cirrus = 0.2f }; var r = Raft(); if (s.boat != r) s.Board(r, r.transform.position); int tris = 0; foreach (var f in r.GetComponentsInChildren<UnityEngine.MeshFilter>()) if (f.sharedMesh != null && f.GetComponent<UnityEngine.MeshRenderer>() is { enabled: true }) for (int i = 0; i < f.sharedMesh.subMeshCount; i++) tris += (int)(f.sharedMesh.GetIndexCount(i) / 3); return "made " + RaftSteps.On + ", triangles aboard " + tris;`));
  await mate({ at: [-0.05, 0.78, 0.75], yaw: 215, rest: 'Sitting' });
  let shown = -1, rough = false;
  for (const v of scenes) {
    if (only && !only.includes(v.name)) continue;
    const n = v.steps ?? 8;
    if (n !== shown) { await ev(`RaftMadeShown.Redraw(Raft(), ${n}); return 1;`); shown = n; await wait(600); }
    if (v.sea && !rough) {
      rough = true;
      await ev(`var sky = SkyInScene.Handed.InScene; var sea = SeaInScene.Handed.InScene; sky.driveSea = false; var r = Raft(); r.Afloat.MakeFast(null, 0f); r.Anchor.Stow(); r.SetSails(0f); var open = CastawayPlaces.StormAt; var by = open - r.Body.position; r.Body.position = open; r.transform.position = open; r.Body.linearVelocity = r.Body.angularVelocity = UnityEngine.Vector3.zero; r.Afloat.Jumped(); s.transform.position += by; UnityEngine.Physics.SyncTransforms(); sea.weather = SeaWeather.OfWind(${v.sea}f); return 1;`);
      await wait(12000);
    }
    await ev(`Settings.ThirdPerson = ${v.own ? 'false' : 'true'}; SkyInScene.Handed.InScene.SetHour(${v.hour}f); s.TestLetGo(); s.TestTake(null, UnityEngine.Vector2.zero); s.TestMove(UnityEngine.Vector2.zero); ${v.does ?? ''} return 1;`);
    await wait(900);
    if (v.look) await ev(`${v.look} return 1;`);
    if (v.own) await ev('var old = UnityEngine.GameObject.Find("Raft camera"); if (old != null) UnityEngine.Object.DestroyImmediate(old); return 1;');
    else await camera(v.at, v.to, v.fov);
    await wait(1600);
    if (v.sea) console.log(`the sea stands ${await waveOver()} m over her deck`);
    await editor.capture(path.join(folder, `${v.name}.png`));
    console.log(`${v.name}: hands on ${await ev('return (s.Holding[0] != null ? s.Holding[0].grip.ToString() : "nothing") + " and " + (s.Holding[1] != null ? s.Holding[1].grip.ToString() : "nothing");')}`);
  }
  await ev('Settings.ThirdPerson = false; return 1;');
} catch (e) {
  console.error(e?.message ?? String(e));
  process.exit(1);
}
process.exit(0);
