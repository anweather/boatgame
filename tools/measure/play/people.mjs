#!/usr/bin/env node
// The people in the robot's place, seen (#149, -people): Play mode in an Editor opened with the switch (tools/make/reopen.mjs open --with -people). The player's own body does each thing for real, aboard the raft and ashore, drawn whole (the game's third person) and taken by a camera where a friend's eyes would be; then the player's own eyes on their hands and body.
import { mkdirSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';

const usage = `node tools/measure/play/people.mjs <folder> [--player 0|1 | --person <name> | --robot] [--only across-noon,helm,...] [--no-play]
    a picture a scene; --player 1: as the second player (another person); --person "Ice cutter": as that one of people.txt; --robot: the robot instead, to compare; --no-play: the Editor is already in Play mode aboard`;
const args = process.argv.slice(2);
if (!args.length || args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const folder = path.resolve(args[0]), player = Number(flag('--player', 0)), named = flag('--person', null), only = flag('--only', null)?.split(',');
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

const pre = `var s = Sailor.Mine; var inv = System.Globalization.CultureInfo.InvariantCulture; var up = UnityEngine.Vector3.up;
Boat Raft() { foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.IsTheRaft && !b.Stowed) return b; return null; }
UnityEngine.Vector3 Flat(UnityEngine.Vector3 v) { v.y = 0f; return v.normalized; }
UnityEngine.Vector3 Eyes() => s.view.transform.position;`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`, { timeoutSeconds: 120 }));
const reset = 's.TestLetGo(); s.TestTake(null, UnityEngine.Vector2.zero); s.TestMove(UnityEngine.Vector2.zero); s.TestRun(false);';
const standUp = async () => {
  if (!/Sitting|Lying/.test(await ev('return s.Pose.ToString();'))) return;
  await ev('s.TestMove(new UnityEngine.Vector2(0f, 1f)); return 1;');
  await wait(350);
  await ev('s.TestMove(UnityEngine.Vector2.zero); return 1;');
  await wait(300);
};

async function beside(from, at, fov) {
  await ev(`var old = UnityEngine.GameObject.Find("People camera"); if (old != null) UnityEngine.Object.DestroyImmediate(old);
var cam = new UnityEngine.GameObject("People camera").AddComponent<UnityEngine.Camera>(); cam.depth = 100f; cam.fieldOfView = ${fov}f; cam.nearClipPlane = 0.05f; cam.farClipPlane = UnityEngine.Camera.main.farClipPlane;
UnityEditor.EditorApplication.CallbackFunction f = null;
f = () => { if (cam == null || !UnityEngine.Application.isPlaying || s == null) { UnityEditor.EditorApplication.update -= f; return; }
  var body = s.Robot.transform; var fwd = Flat(body.forward); if (s.Pose == Rest.Pose.Lying) fwd = Flat(body.up); var right = UnityEngine.Vector3.Cross(up, fwd); var mid = s.Robot.HipsAt; mid.y = Eyes().y;
  var p = mid + right * ${from[0]}f + up * ${from[1]}f + fwd * ${from[2]}f; var q = mid + right * ${at[0]}f + up * ${at[1]}f + fwd * ${at[2]}f; cam.transform.SetPositionAndRotation(p, UnityEngine.Quaternion.LookRotation(q - p)); };
UnityEditor.EditorApplication.update += f; return 1;`);
}
const away = () => ev('var old = UnityEngine.GameObject.Find("People camera"); if (old != null) UnityEngine.Object.DestroyImmediate(old); return 1;');

const aboard = `${reset} var r = Raft(); if (r.Sail != null) r.Sail.set = 0f; if (s.boat != r) s.Board(r, r.transform.position);`;
const noon = 12.0, low = 17.4;
const scenes = [
  { name: 'across-noon', hour: noon, set: `${aboard} s.TestLook(() => Eyes() + Raft().transform.forward * 12f + Raft().transform.right * 3f + up * 0.2f);`, from: [1.1, 0.12, 3.0], at: [0, -0.45, 0], fov: 38 },
  { name: 'across-low', hour: low, set: `${aboard} s.TestLook(() => Eyes() + Raft().transform.forward * 12f + Raft().transform.right * 3f + up * 0.2f);`, from: [1.1, 0.12, 3.0], at: [0, -0.45, 0], fov: 38 },
  { name: 'helm', hour: noon, set: `${aboard} s.TestGrab(0, Grip.Tiller);`, look: 's.TestLookAndHold(() => Eyes() + Raft().transform.forward * 12f + up * 0.1f);', from: [-1.5, 0.35, 1.8], at: [0, -0.4, 0], fov: 42 },
  { name: 'rowing', hour: noon, set: `${aboard} s.TestGrab(0, Grip.Oar); s.TestGrab(1, Grip.Oar);`, look: 's.TestMove(new UnityEngine.Vector2(0f, 1f));', from: [1.2, 0.4, 2.3], at: [0, -0.4, 0], fov: 42, settle: 2600 },
  { name: 'sheet', hour: noon, set: `${aboard} s.TestGrab(1, Grip.Sheet);`, look: 's.TestMove(new UnityEngine.Vector2(0f, -1f));', from: [1.6, 0.3, 1.6], at: [0, -0.35, 0], fov: 42 },
  { name: 'sitting', hour: noon, set: `${aboard} s.TestLook(() => Eyes() + Raft().transform.forward * 12f);`, look: 's.TestRest(); return 1;', from: [1.4, 0.3, 1.9], at: [0, -0.35, 0.2], fov: 42, settle: 2500 },
  { name: 'asleep', hour: noon, set: `${aboard} s.Board(r, r.transform.TransformPoint(new UnityEngine.Vector3(0.55f, 0f, -0.9f)));`, look: 's.TestRest();', again: 's.TestRest();', from: [1.7, 1.2, -0.3], at: [0, -0.2, -0.2], fov: 45, settle: 2500 },
  { name: 'own-halyard', own: true, hour: noon, set: `${aboard} s.TestGrab(1, Grip.Halyard);`, look: 's.TestLook(() => s.Holding[1] != null ? s.Holding[1].HandAt(Eyes()) : Eyes() - up); s.TestHands(false, true);' },
  { name: 'own-oars', own: true, hour: noon, set: `${aboard} s.TestGrab(0, Grip.Oar); s.TestGrab(1, Grip.Oar);`, look: 's.TestLook(() => s.Holding[1] != null ? s.Holding[1].HandAt(Eyes()) : Eyes() - up); s.TestHands(true, true);' },
  { name: 'own-down', own: true, hour: noon, set: `${aboard}`, look: 's.TestLook(() => Eyes() + Flat(UnityEngine.Camera.main.transform.forward) * 0.25f - up * 10f);' },
  { name: 'hanging', hour: noon, set: `${reset} var r = Raft(); s.Strand(r.transform.position + r.transform.right * 2.6f, r.transform.eulerAngles.y - 90f);`, look: 's.TestHang(false);', from: [1.5, 0.45, 0.5], at: [0, 0.02, 0.1], fov: 45, settle: 2500 },
  { name: 'swimming', hour: noon, set: `${reset} var r = Raft(); s.Strand(r.transform.position + r.transform.right * 7f, r.transform.eulerAngles.y);`, look: 's.TestLook(() => Eyes() + Flat(s.Robot.transform.forward) * 8f); s.TestMove(new UnityEngine.Vector2(0f, 1f));', from: [1.7, 0.9, 1.0], at: [0, -0.35, 0.1], fov: 45, settle: 2500 },
  { name: 'standing', ashore: true, hour: 10, look: 's.TestLook(() => Eyes() + Flat(s.transform.forward) * 9f);', from: [0.7, 0.05, 2.7], at: [0, -0.72, 0], fov: 42 },
  { name: 'walking', ashore: true, hour: 10, look: 's.TestLook(() => Eyes() + Flat(s.transform.forward) * 9f); s.TestMove(new UnityEngine.Vector2(0f, 1f));', from: [2.2, 0.1, 1.9], at: [0, -0.72, 0], fov: 42, settle: 900 },
  { name: 'own-standing', own: true, ashore: true, hour: 10, look: 's.TestLook(() => Eyes() + Flat(UnityEngine.Camera.main.transform.forward) * 0.25f - up * 10f);' },
  { name: 'face', ashore: true, hour: 10, look: 's.TestLook(() => Eyes() + Flat(s.transform.forward) * 9f);', from: [0.28, 0.0, 0.95], at: [0, -0.04, 0], fov: 32 },
];

try {
  mkdirSync(folder, { recursive: true });
  await editor.ready();
  if (!args.includes('--no-play')) {
    if (await editor.playing()) await editor.stopPlay();
    await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sailor.Mine != null && Sailor.Mine.boat != null && Village.Instance != null', seconds: 300 });
  }
  await editor.gizmos(false);
  await ev(`var field = typeof(Sailor).GetField("robot", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance); bool person = ${!args.includes('--robot')}; if (s.Robot.AsPerson != person) { var was = s.Robot; PlayerFigures.On = person; field.SetValue(s, RobotBody.Make("My body", true, ${player})); UnityEngine.Object.Destroy(was.gameObject); } return 1;`);
  console.log(await ev(`${named ? `PlayerFigures.Chosen = "${named}"; ` : ''}s.BodyIs(${player}); var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false; var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (fm != null) fm.show = false; SkyInScene.Handed.InScene.force = new WeatherCells.Local { humidity = 0.35f }; return (s.Robot.AsPerson ? s.Robot.Figure.name : "the robot") + ", arms " + s.Robot.ArmLength(0).ToString("0.00", inv) + " m";`));
  for (const v of scenes) {
    if (only && !only.includes(v.name)) continue;
    await ev(`Settings.ThirdPerson = ${v.own ? 'false' : 'true'}; SkyInScene.Handed.InScene.SetHour(${v.hour}f); return 1;`);
    await ev('s.TestLetGo(); s.TestTake(null, UnityEngine.Vector2.zero); return 1;');
    await standUp();
    if (v.ashore) await ev(`${reset} var home = IslandPlan.Home(Village.Instance.seed); var fire = Village.Instance.transform.position; var at = Village.Instance.Fire; s.Strand(at + new UnityEngine.Vector3(3.2f, 0f, 1.5f), 200f); return 1;`);
    else await ev(`${v.set} return 1;`);
    await wait(700);
    await ev(`${v.look ?? ''} return 1;`);
    if (v.again) { await wait(1600); await ev(`${v.again} return 1;`); }
    if (!v.own) await beside(v.from, v.at, v.fov);
    else await away();
    await wait(v.settle ?? 1500);
    const file = path.join(folder, `${v.name}.png`);
    await editor.capture(file);
    console.log(`${v.name}: ${await ev('return s.Pose + (s.Aboard ? " aboard" : s.Hanging ? " hanging" : "") + ", hands on " + (s.Holding[0] != null ? s.Holding[0].grip.ToString() : "nothing") + " and " + (s.Holding[1] != null ? s.Holding[1].grip.ToString() : "nothing") + ", eyes " + (Eyes().y - s.Robot.transform.position.y).ToString("0.00", inv) + " m over the soles, hips " + (s.Robot.HipsAt.y - s.Robot.transform.position.y).ToString("0.00", inv);')}`);
    await ev('s.TestMove(UnityEngine.Vector2.zero); s.TestTake(null, UnityEngine.Vector2.zero); return 1;');
  }
  await away();
  await ev('Settings.ThirdPerson = false; return 1;');
} catch (e) {
  console.error(e?.message ?? String(e));
  process.exit(1);
}
process.exit(0);
