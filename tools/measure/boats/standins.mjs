#!/usr/bin/env node
// The boats' stand-ins in the open Editor (F48, BoatStandIns): the ship laid and the village canoe launched, their sails set, both held still beam on --out metres (400) out to sea from her pier, 1.5 km apart, each pictured from 100 m, 300 m, 600 m, 2, 5 and 15 km further out with a 60 degree view and with one narrowed so the boat stands half the picture high (-near), without stand-ins (before) and with (after), and a contact sheet; their levels weighed (triangles and draws, whole, plain and block); --film sends the ship from her pier out to 5 km (BoatAway) and films it, the pops counted by measure/land/survey.py. Takes the graphics lock.
import { mkdirSync, writeFileSync } from 'node:fs';
import { execFileSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = 'node tools/measure/boats/standins.mjs <folder> [--only ship|canoe] [--at 100,300,600,2000,5000,15000] [--out 400] [--film] [--seconds 60]';
const args = process.argv.slice(2);
if (!args[0] || args[0] === '--help' || args[0] === '-h') { console.log(usage); process.exit(args[0] ? 0 : 1); }
const out = path.resolve(args[0]);
const flag = (n, d) => { const i = args.indexOf(n); return i >= 0 && args[i + 1] ? args[i + 1] : d; };
const distances = flag('--at', '100,300,600,2000,5000,15000').split(',').map(Number);
const only = flag('--only', '');
const film = args.includes('--film');
const seconds = Number(flag('--seconds', '60'));
mkdirSync(out, { recursive: true });

const boats = { ship: { find: 'OwnRafts.Instance.LayShip()', aim: 8, tall: 30 }, canoe: { find: '(Boat)UnityEngine.Object.FindFirstObjectByType<CanoeYard>().LaunchNow()', aim: 1.2, tall: 4 } };
const found = (name) => `UnityEngine.GameObject.Find("${name === 'ship' ? 'Ship' : 'Village canoe'}").GetComponent<Boat>()`;

const ready = `
var helm = UnityEngine.Object.FindFirstObjectByType<Helm>(); if (helm != null) { helm.Aboard(false); if (helm.overview != null) helm.overview.enabled = false; }
var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (fm != null) fm.show = false;
var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.show = false;
if (SkyInScene.Handed.InScene != null) SkyInScene.Handed.InScene.SetHour(15.5f);
var ship = ${boats.ship.find}; ship.SetSails(1f);
var canoe = ${boats.canoe.find}; if (canoe != null) canoe.SetSails(1f);
if (ship == null || canoe == null) return 0;
var p0 = ship.transform.position; var home = World.HomeCentre;
var way = new UnityEngine.Vector2(p0.x - home.x, p0.z - home.y).normalized;
var across = new UnityEngine.Vector3(-way.y, 0f, way.x);
void Lay(Boat b, UnityEngine.Vector3 at) {
  b.Afloat.HeldBy = null; b.Afloat.ShowTie(null, 0f);
  at.y = b.transform.position.y;
  var turn = UnityEngine.Quaternion.LookRotation(across, UnityEngine.Vector3.up);
  b.Body.isKinematic = true; b.Body.position = at; b.Body.rotation = turn; b.transform.SetPositionAndRotation(at, turn);
}
Lay(ship, p0 + new UnityEngine.Vector3(way.x, 0f, way.y) * ${Number(flag('--out', '400'))}f);
Lay(canoe, p0 + new UnityEngine.Vector3(way.x, 0f, way.y) * ${Number(flag('--out', '400'))}f + across * 1500f);
return 1;`;

const weigh = `
var sb = new System.Text.StringBuilder();
foreach (var n in new[] { "Ship", "Village canoe" }) {
  var s = UnityEngine.GameObject.Find(n).GetComponent<BoatStandIns>();
  int tris = 0, draws = 0;
  foreach (var r in s.Whole) { if (r == null || !r.enabled || !r.gameObject.activeInHierarchy) continue; var mf = r.GetComponent<UnityEngine.MeshFilter>(); if (mf != null && mf.sharedMesh != null) { tris += mf.sharedMesh.triangles.Length / 3; draws += mf.sharedMesh.subMeshCount; } else draws++; }
  sb.Append(n + ": whole " + tris + " triangles in " + draws + " draws; plain " + s.PlainTriangles + " in 1; block " + s.BlockTriangles + " in 1|");
}
return sb.ToString();`;

const look = (name, metres, off, near) => `
BoatStandIns.Off = ${off};
var b = ${found(name)};
var p = b.transform.position; var home = World.HomeCentre;
var way = new UnityEngine.Vector2(p.x - home.x, p.z - home.y).normalized;
var level = SeaInScene.Handed.InScene != null ? SeaInScene.Handed.InScene.level : 0f;
var at = new UnityEngine.Vector3(p.x + way.x * ${metres}f, level + 3f, p.z + way.y * ${metres}f);
var cam = UnityEngine.Camera.main;
cam.transform.SetPositionAndRotation(at, UnityEngine.Quaternion.LookRotation(p + UnityEngine.Vector3.up * ${boats[name].aim}f - at));
cam.fieldOfView = ${near ? `UnityEngine.Mathf.Clamp(2f * UnityEngine.Mathf.Atan(${boats[name].tall}f / 0.5f / ${metres}f) * UnityEngine.Mathf.Rad2Deg, 0.3f, 60f)` : '60f'};
if (SkyInScene.Handed.InScene != null) SkyInScene.Handed.InScene.SetHour(15.5f);
return 1;`;

try {
  await take('standins.mjs');
  await editor.ready();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && SeaInScene.Handed.InScene != null && UnityEngine.Time.time > 4f' });
  if (Number(await editor.evaluate(ready)) !== 1) throw new Error('the ship or the canoe was not laid');
  await editor.seconds(3);
  console.log(String(await editor.evaluate(weigh)).split('|').filter(Boolean).join('\n'));
  if (film) {
    await editor.evaluate(`BoatStandIns.Off = false; var b = ${found('ship')}; var p = b.transform.position; var home = World.HomeCentre; var way = new UnityEngine.Vector2(p.x - home.x, p.z - home.y).normalized; var eye = new UnityEngine.Vector2(p.x, p.z) - way * 60f; BoatAway.Send(b, eye, way, 60f, 5000f, ${seconds}f, 30f); return 1;`);
    await editor.seconds(4.5);
    const frames = path.join(out, 'ship-away-film');
    mkdirSync(frames, { recursive: true });
    await editor.evaluate(`UnityEngine.Object.FindFirstObjectByType<FrameMeter>().Record(@"${frames}", ${seconds}f, 30f); return 1;`);
    await editor.until('return !UnityEngine.Object.FindFirstObjectByType<FrameMeter>().IsRecording;', { seconds: seconds * 20 + 120, what: 'the film finished' });
    writeFileSync(path.join(out, 'ship-away-levels.csv'), String(await editor.evaluate('return UnityEngine.Object.FindFirstObjectByType<BoatAway>().Rows;')));
    execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '30', '-i', path.join(frames, 'f%04d.jpg'), '-pix_fmt', 'yuv420p', path.join(out, 'ship-away.mp4')]);
    console.log(execFileSync('python3', [path.resolve('tools/measure/land/survey.py'), out], { encoding: 'utf8' }).trim());
    process.exit(0);
  }
  for (const name of Object.keys(boats)) {
    if (only && only !== name) continue;
    for (const metres of distances) {
      for (const [mode, off] of [['before', 'true'], ['after', 'false']]) {
        for (const near of [false, true]) {
          await editor.evaluate(look(name, metres, off, near));
          await editor.until('return Islands.Instance == null || Islands.Instance.Ready;', { seconds: 60, what: 'the islands ready' });
          await editor.seconds(near ? 1 : 2);
          await editor.evaluate(look(name, metres, off, near));
          await editor.seconds(1);
          const file = path.join(out, `${name}-${metres}m-${mode}${near ? '-near' : ''}.png`);
          await editor.capture(file);
          console.log(file);
        }
      }
    }
  }
  await editor.evaluate('BoatStandIns.Off = false; return 1;');
  console.log(execFileSync('python3', [path.resolve('tools/measure/boats/standins-sheet.py'), out, distances.join(',')], { encoding: 'utf8' }).trim());
} catch (e) { editor.fail(e); }
