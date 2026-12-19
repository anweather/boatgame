#!/usr/bin/env node
// Pictures of the built things (B232, B233, B234): Play mode in the open Editor at ten in the morning, the camera set a few metres from each named thing (a boat, the wreck's parts, the village's built things, a hut from outside, a player in its doorway and the view from inside), one picture each, for before and after a change to the building kit.
import { existsSync, mkdirSync, statSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/land/kit-shots.mjs <folder> [boats|wreck|village|huts ...] [--hour 10]
  one picture a thing, the groups named (all when none): boats (the raft, the motor canoe), wreck (the raft's frame,
  the mast and rolled sail, the planks, the rag), carried (a bundle of flax, a timber log, the old and the woven sail rolled, laid on the dock's head), village (the flax rack, the loom, the new mast, the torch rack, the
  shrine, the mould's tub, a hut), huts (a hut from outside, a player in its doorway, the view from inside)`;
const args = process.argv.slice(2);
if (!args[0] || args[0] === '--help' || args[0] === '-h') { console.log(usage); process.exit(args[0] ? 0 : 1); }
const out = path.resolve(args[0]);
const hi = args.indexOf('--hour');
const hour = hi >= 0 ? Number(args[hi + 1]) : 10;
const groups = args.slice(1).filter((a, i, all) => !a.startsWith('--') && all[i - 1] !== '--hour');
const want = (g) => groups.length === 0 || groups.includes(g);
mkdirSync(out, { recursive: true });

const find = (name) => `UnityEngine.GameObject.Find("${name}")?.transform`;
const hut = 'Village.Instance.transform.Find("Hut")';
const door = `${hut}.Find("Doorway")`;
let wrecked = false;
const shots = [
  ['boats', 'raft', find('Log raft'), 6, 140, 25, 0.3],
  ['boats', 'raft-deck', find('Log raft'), 3.2, 200, 40, 0.3],
  ['boats', 'motor-canoe', find('Motor canoe'), 6, 130, 22, 0.3],
  ['village', 'flax-rack', find('Flax rack'), 4.5, 150, 15, 1],
  ['village', 'loom', find('Loom'), 3.5, 150, 4, 0.9],
  ['village', 'new-mast', find("Village's new mast"), 6, 150, 15, 2],
  ['village', 'torch-rack', find('Torch rack'), 3, 140, 4, 0.6],
  ['village', 'shrine', find('Shrine'), 6, 150, 15, 1],
  ['village', 'mould-tub', find('Sandcastle mould'), 1.8, 150, 25, 0.1],
  ['village', 'hut', hut, 11, 160, 12, 1.6],
  ['wreck', 'wreck-frame', find("Raft's frame"), 5, 150, 30, 0.2],
  ['wreck', 'wreck-mast', find('Mast and sail'), 4, 120, 30, 0.2],
  ['wreck', 'wreck-planks', find("Wreck's plank"), 4, 160, 35, 0.2],
  ['wreck', 'wreck-rag', find('Strip of sailcloth'), 4, 200, 5, 0],
  ['carried', 'carried-flax', find('Carried (shot)'), 1.6, 150, 30, 0],
  ['carried', 'carried-timber', find('Carried (shot)'), 5, 150, 30, 0],
  ['carried', 'carried-sail', find('Carried (shot)'), 1.8, 150, 30, 0],
  ['carried', 'carried-woven-sail', find('Carried (shot)'), 1.8, 150, 30, 0],
];
const carriedKind = { 'carried-flax': 'Flax', 'carried-timber': 'Timber', 'carried-sail': 'OldSail', 'carried-woven-sail': 'WovenSail' };
const carriedLift = { Flax: 0.07, Resin: 0.06, Timber: 0.2, OldSail: 0.16, WovenSail: 0.16 };
const carried = (kind) => `var old = UnityEngine.GameObject.Find("Carried (shot)"); if (old != null) UnityEngine.Object.Destroy(old);
var x = LooseThings.Instance.MakeThing(LooseKind.${kind}, 95000 + (int)LooseKind.${kind}, Village.Instance.DockHead + UnityEngine.Vector3.up * ${carriedLift[kind]}f, UnityEngine.Quaternion.LookRotation(UnityEngine.Vector3.right, UnityEngine.Vector3.up));
x.Body.isKinematic = true; x.transform.name = "Carried (shot)"; return 1;`;

const r = async (code) => editor.text(await editor.evaluate(code, { timeoutSeconds: 120 }));

async function shoot(name) {
  await editor.frames(40);
  const shot = path.join(out, `${name}.png`);
  if (!(await editor.capture(shot))) console.log(`capture failed: ${name}`);
  for (let n = 0; n < 50 && !(existsSync(shot) && statSync(shot).size > 0); n++) await editor.tryEvaluate('return 1;');
  console.log(shot);
}

const camera = (focus, dist, yaw, pitch, up) => `var t = ${focus}; if (t == null) return "missing";
var f = t.position + UnityEngine.Vector3.up * ${up}f; var turn = UnityEngine.Quaternion.Euler(${pitch}f, ${yaw}f, 0f);
var c = UnityEngine.Camera.main; c.transform.SetPositionAndRotation(f - turn * UnityEngine.Vector3.forward * ${dist}f, turn); c.fieldOfView = 60f; SkyInScene.Handed.InScene.SetHour(${hour}f); return "ok";`;

try {
  await take('kit-shots.mjs');
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Village.Instance != null && Bollard.All.Count > 0 && Islands.Instance.Ready' });
  await r(`var h = UnityEngine.Object.FindFirstObjectByType<Helm>(); h.Aboard(false); h.overview.enabled = false;
var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false; return 1;`);
  for (const [group, name, focus, dist, yaw, pitch, up] of shots) {
    if (!want(group)) continue;
    if (group === 'wreck' && !wrecked) {
      wrecked = true;
      await r('Castaway.Instance.Begin(); return 1;');
      await editor.until('return Castaway.Instance.Begun && !Castaway.Instance.Waiting && UnityEngine.GameObject.Find("Raft\'s frame") != null;', { seconds: 120, what: 'the wreck laid out' });
      await r('var h = UnityEngine.Object.FindFirstObjectByType<Helm>(); h.Aboard(false); h.overview.enabled = false; return 1;');
    }
    if (group === 'carried') { await r(carried(carriedKind[name])); await editor.frames(10); }
    const said = await r(camera(focus, dist, yaw, pitch, up));
    if (said !== 'ok') { console.log(`${name}: ${said}`); continue; }
    await shoot(name);
  }
  if (want('huts')) {
    const at = await r(`var d = ${door}; if (d == null) return "missing"; var h = ${hut}; var inv = System.Globalization.CultureInfo.InvariantCulture;
var out_ = d.position - h.position; out_.y = 0f; out_.Normalize(); return string.Format(inv, "{0} {1} {2} {3} {4} {5}", h.position.x, h.position.y, h.position.z, out_.x, out_.z, (d.position - h.position).magnitude);`);
    if (at === 'missing') console.log('huts: no doorway');
    else {
      const [hx, hy, hz, ox, oz, reach] = at.split(' ').map(Number);
      const yawOut = Math.atan2(ox, oz) * 180 / Math.PI;
      const v = (x, y, z) => `new UnityEngine.Vector3(${x.toFixed(3)}f, ${y.toFixed(3)}f, ${z.toFixed(3)}f)`;
      const look = (from, to) => `var c = UnityEngine.Camera.main; var a = ${from}; c.transform.SetPositionAndRotation(a, UnityEngine.Quaternion.LookRotation(${to} - a)); c.fieldOfView = 65f; SkyInScene.Handed.InScene.SetHour(${hour}f); return "ok";`;
      const outside = v(hx + ox * (reach + 9) + oz * 3, hy + 1.7, hz + oz * (reach + 9) - ox * 3);
      await r(look(outside, v(hx, hy + 1.8, hz)));
      await shoot('hut-outside');
      const ground = Number(await r(`return IslandPlan.Home(Islands.Instance.seed).Height(new UnityEngine.Vector2(${(hx + ox * reach).toFixed(3)}f, ${(hz + oz * reach).toFixed(3)}f)).ToString(System.Globalization.CultureInfo.InvariantCulture);`));
      const said = await r(`var b = RobotBody.Make("Stand-in for scale", false, 2); if (b == null) return "no figure";
var eyes = ${v(hx + ox * (reach - 0.05), ground + 1.62, hz + oz * (reach - 0.05))}; float yaw = ${(yawOut).toFixed(1)}f;
b.transform.SetPositionAndRotation(eyes - UnityEngine.Vector3.up * 1.62f, UnityEngine.Quaternion.Euler(0f, yaw, 0f)); b.Pose(eyes, yaw, 0f, 0f, false, 0f, null, null); return "ok";`);
      if (said !== 'ok') console.log(`stand-in: ${said}`);
      await editor.frames(30);
      await r(look(v(hx + ox * (reach + 5.5) + oz * 1.5, hy + 1.6, hz + oz * (reach + 5.5) - ox * 1.5), v(hx + ox * reach, hy + 1.1, hz + oz * reach)));
      await shoot('hut-doorway');
      await r(look(v(hx - ox * reach * 0.6, hy + 1.6, hz - oz * reach * 0.6), v(hx + ox * reach, hy + 1.2, hz + oz * reach)));
      await shoot('hut-inside-to-door');
      await r(look(v(hx + ox * reach * 0.6, hy + 1.6, hz + oz * reach * 0.6), v(hx - ox * reach, hy + 2.2, hz - oz * reach)));
      await shoot('hut-inside');
    }
  }
  await editor.stopPlay();
} catch (e) { editor.fail(e); }
