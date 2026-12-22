#!/usr/bin/env node
// A bite on a trailed line in the open Editor's Play mode (B293): the log raft (the boat a new game starts on) held over the nearest school in water 6 m deep or more with her line thrown out from the stern, the clock run fast until the float bobs, then filmed at the speed of play from the stern while the bite waits (bite-*.png and bite.mp4), then hauled in: a fish laid on the deck or a bare hook (haul.png); the log's BITE lines and the counts.
import { mkdirSync, readdirSync, rmSync } from 'node:fs';
import path from 'node:path';
import { execFileSync } from 'node:child_process';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = 'node tools/measure/play/bite.mjs <folder> [--times 16] [--frames 90]';
const args = process.argv.slice(2);
if (!args[0] || args.includes('--help')) { console.log(usage); process.exit(args[0] ? 0 : 1); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const folder = path.resolve(args[0]);
const times = Number(flag('--times', 16));
const filmed = Number(flag('--frames', 90));
const pre = `var s = Sailor.Mine; var ship = UnityEngine.GameObject.Find("Log raft").GetComponent<Boat>(); var lines = TrailedLines.Here; var inv = System.Globalization.CultureInfo.InvariantCulture; var up = UnityEngine.Vector3.up;`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));
mkdirSync(folder, { recursive: true });
for (const f of readdirSync(folder)) if (f.startsWith('bite-') && f.endsWith('.png')) rmSync(path.join(folder, f));

let done = false;
try {
  await take('bite.mjs');
  await editor.ready();
  if (await editor.playing()) await editor.stopPlay();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && UnityEngine.GameObject.Find("Log raft") != null && Islands.Instance.Ready && Sailor.Mine != null' });
  await ev('var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false; SkyInScene.Handed.InScene.SetHour(10f); return 1;');
  await editor.frames(120);
  console.log(`school: ${await ev(`var seed = Islands.Instance.seed; var p = ship.transform.position; var shoals = new System.Collections.Generic.List<Shoal>(); var isl = new System.Collections.Generic.List<IslandPlan>();
    Shoal.Near(seed, new UnityEngine.Vector2(p.x, p.z), 1500f, shoals, isl); if (shoals.Count == 0) return "none within 1500 m";
    Shoal best = null; float bd = float.MaxValue; foreach (var sh in shoals) { var m = sh.Middle(GameClock.World); if (sh.kind.hunter) continue; float bed = -100f; foreach (var ip in isl) bed = UnityEngine.Mathf.Max(bed, ip.Height(new UnityEngine.Vector2(m.x, m.z))); if (bed > -6f) continue; float d = (new UnityEngine.Vector2(m.x - p.x, m.z - p.z)).magnitude; if (d < bd && SeaInScene.Handed.InScene != null) { bd = d; best = sh; } }
    if (best == null) return "no school over deep water";
    var mid = best.Middle(GameClock.World); var fwd = ship.transform.forward; fwd.y = 0f; fwd.Normalize();
    var at = new UnityEngine.Vector3(mid.x, 0f, mid.z) + fwd * (TrailedLines.Trails + ship.design.length * 0.5f);
    ship.row = 0f; ship.Body.isKinematic = true; ship.Body.position = at; ship.transform.position = at;
    s.Board(ship, ship.transform.TransformPoint(new UnityEngine.Vector3(0f, 0f, -ship.design.length * 0.5f + 1f)));
    return string.Format(inv, "{0} at {1:0}, {2:0}, {3:0} m off", best.kind.name, mid.x, mid.z, bd);`)}`);
  await editor.frames(60);
  await ev('if (!lines.LineOf(ship).trailed) TrailedLines.HauledHere(ship.name); return 1;');
  await editor.frames(30);
  await ev('var l = lines.LineOf(ship); s.TestLook(() => lines.FloatAt(l)); return 1;');
  console.log(`line: ${await ev('var l = lines.LineOf(ship); return string.Format(inv, "out {0}, baited {1}, {2:0.0} fish under it", l.trailed, l.baited, l.water);')}`);
  await editor.capture(path.join(folder, 'line-out.png'));
  await ev(`GameClock.SetMultiplier(${times}f); return 1;`);
  const follow = `var lr = UnityEngine.GameObject.Find("Log raft").GetComponent<Boat>(); var seed = Islands.Instance.seed; var p = TrailedLines.Here.FloatAt(TrailedLines.Here.LineOf(lr)); var shoals = new System.Collections.Generic.List<Shoal>(); var isl = new System.Collections.Generic.List<IslandPlan>();
    Shoal.Near(seed, new UnityEngine.Vector2(p.x, p.z), 200f, shoals, isl); Shoal best = null; float bd = float.MaxValue; foreach (var sh in shoals) { if (sh.kind.hunter) continue; var m = sh.Middle(GameClock.World); float d = (new UnityEngine.Vector2(m.x - p.x, m.z - p.z)).magnitude; if (d < bd) { bd = d; best = sh; } }
    if (best != null && bd > 8f) { var mid = best.Middle(GameClock.World); var fwd = lr.transform.forward; fwd.y = 0f; fwd.Normalize(); var at = new UnityEngine.Vector3(mid.x, lr.transform.position.y, mid.z) + fwd * (TrailedLines.Trails + lr.design.length * 0.5f); var by = at - lr.transform.position; lr.Body.position = at; lr.transform.position = at; Sailor.Mine.transform.position += by; }`;
  await editor.until(`${follow} return TrailedLines.Bites > 0;`, { seconds: 900, every: 500, what: 'a bite' });
  await ev('GameClock.SetMultiplier(1f); return 1;');
  console.log(`bite: ${await ev('var l = lines.LineOf(ship); var b = ChancesInPlay.Book; return string.Format(inv, "the float bobs at {0:0} s of the world, {1:0.0} fish under it, waiting {2}", b.Waiting.began, l.water, lines.Waiting(l));')}`);
  for (let i = 0; i < filmed; i++) {
    await editor.capture(path.join(folder, `bite-${String(i).padStart(3, '0')}.png`));
    await editor.frames(1);
  }
  await editor.until('var l = TrailedLines.Here.LineOf(UnityEngine.GameObject.Find("Log raft").GetComponent<Boat>()); return !TrailedLines.Here.Waiting(l);', { seconds: 60, every: 250, what: 'the bite settled' });
  console.log(`settled: ${await ev('var l = lines.LineOf(ship); return "hooked " + l.core.Hooked + ", baited " + l.core.Baited;')}`);
  await ev('var l = lines.LineOf(ship); if (l.trailed) TrailedLines.HauledHere(ship.name); s.TestLook(() => l.coil.position); return 1;');
  await editor.frames(40);
  console.log(`hauled: ${await ev('return "fish " + TrailedLines.Fish + ", bare hooks " + TrailedLines.BareHooks + ", bites " + TrailedLines.Bites;')}`);
  await editor.capture(path.join(folder, 'haul.png'));
  try {
    execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '30', '-i', path.join(folder, 'bite-%03d.png'), '-vf', 'scale=960:-2', '-pix_fmt', 'yuv420p', path.join(folder, 'bite.mp4')]);
    console.log(`clip: ${path.join(folder, 'bite.mp4')}`);
  } catch (e) { console.log(`no clip: ${e.message}`); }
  done = true;
} catch (e) { editor.fail(e); }
finally {
  await editor.evaluate('GameClock.SetMultiplier(1f); return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
}
process.exit(done ? 0 : 1);
