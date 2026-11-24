#!/usr/bin/env node
// Seeing past the sail (B77), in Play mode in the open Editor: aboard the raft under sail, the raft turned so its sail stands between the eye and the home island, the view held on the island; then tools/measure/boats/sail.cs's numbers (how much of the way ahead shows through the sail, the middle's contrast, the sail as before from 10 m off and from another camera) and, with a folder, its pictures before and after. Leaves Play mode stopped.
import { mkdirSync, readFileSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { root } from '../../lib/machine.mjs';
import { take } from '../../lib/lock.mjs';

const usage = 'node tools/measure/boats/sail.mjs [folder]';
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const folder = args[0] ? path.resolve(args[0]) : '';
const check = readFileSync(path.join(root, 'tools', 'measure', 'boats', 'sail.cs'), 'utf8').replace('@"FOLDER"', `@"${folder.replaceAll('\\', '/')}"`);
const r = async (code) => editor.text(await editor.evaluate(code, { timeoutSeconds: 180 }));

const aim = `var s = Sailor.Mine; var b = s.boat; var rb = b.GetComponent<UnityEngine.Rigidbody>(); var cam = UnityEngine.Camera.main;
var sail = b.transform.Find("Look/Rig/Boom/Sail").GetComponent<UnityEngine.MeshRenderer>();
var c = IslandPlan.Home(1).centre; var island = new UnityEngine.Vector3(c.x, 0f, c.y);
var eye = cam.transform.position; var toSail = sail.bounds.center - eye; toSail.y = 0f; var toIsland = island - eye; toIsland.y = 0f;
float turn = UnityEngine.Vector3.SignedAngle(toSail, toIsland, UnityEngine.Vector3.up);
var q = UnityEngine.Quaternion.Euler(0f, turn, 0f) * b.transform.rotation;
rb.rotation = q; b.transform.rotation = q; rb.angularVelocity = UnityEngine.Vector3.zero;
s.TestLook(() => new UnityEngine.Vector3(c.x, UnityEngine.Camera.main.transform.position.y + 8f, c.y));
return turn.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture);`;

try {
  await take('sail.mjs');
  if (folder) mkdirSync(folder, { recursive: true });
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 4f && Sailor.Mine != null && Sailor.Mine.Aboard && UnityEngine.Camera.main != null' });
  await r('var m = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (m != null) m.show = false; var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false; return 1;');
  let turned = [];
  for (let i = 0; i < 6; i++) { turned.push(await r(aim)); await editor.frames(10); }
  console.log(`the raft turned by ${turned.join(', ')} degrees to put its sail before the island`);
  console.log(await r(check));
  if (folder) console.log(`pictures in ${folder}`);
  await editor.stopPlay();
  await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }).catch(() => { });
  await editor.autoTick(false);
} catch (e) { editor.fail(e); }
