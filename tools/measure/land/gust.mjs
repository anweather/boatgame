#!/usr/bin/env node
// A gust you see coming and hold on for (B103), checked in play: Play mode in the open Editor, aboard the raft off the village, the first trip's gust brought 10 s ahead to strike at the raft (Sky.gustStrikes, its strength 5 and its way the starting wind's): once with both hands empty (thrown off, downwind, a GUST line) and once holding the tiller (still aboard); each time how far off the dark band is at 8, 5 and 2 s before it strikes (it runs at Sky.GustRuns). --pictures <folder>: then a third gust seen from 4 m over the raft looking upwind, at 8, 5 and 2 s before it and as it strikes.
import { existsSync, mkdirSync, statSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = 'node tools/measure/land/gust.mjs [--pictures <folder>]';
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const pictures = flag('--pictures', null);
const r = async (code) => editor.text(await editor.evaluate(code, { timeoutSeconds: 120 }));
const pre = 'var s = Sailor.Mine; var sky = SkyInScene.Handed.InScene; var inv = System.Globalization.CultureInfo.InvariantCulture; Boat Raft() { foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.IsTheRaft && !b.Stowed) return b; return null; }';

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };

async function picture(name) {
  if (!pictures) return;
  const shot = path.resolve(pictures, `${name}.png`);
  await editor.capture(shot);
  for (let n = 0; n < 50 && !(existsSync(shot) && statSync(shot).size > 0); n++) await editor.tryEvaluate('return 1;');
}

async function gust(holding) {
  const name = holding === 'pictures' ? 'band' : holding ? 'holding' : 'empty';
  await r(`${pre} var raft = Raft(); if (!s.Aboard) s.Board(raft); s.TestTake(null, UnityEngine.Vector2.zero); s.TestHands(false, false); return 1;`);
  await editor.frames(20);
  if (holding === true) {
    await r(`${pre} s.TestTake(Grip.Tiller, UnityEngine.Vector2.zero); return 1;`);
    await editor.frames(40);
  }
  const held = await r(`${pre} return System.Array.Exists(s.Holding, h => h != null) ? "held" : "empty";`);
  await r(`${pre} var raft = Raft(); var p = raft.transform.position; sky.gustPlace = new UnityEngine.Vector2(p.x, p.z); sky.breezeToward = new UnityEngine.Vector2(1f, 0f); sky.gustStrength = StartingWind.GustStrength; sky.gustStrikes = GameClock.World + 10.0; return 1;`);
  for (const before of [8, 5, 2, 0]) {
    await editor.until(`return SkyInScene.Handed.InScene.gustStrikes - GameClock.World <= ${before + 0.05};`, { seconds: 60, every: 50 });
    const band = await r(`${pre} var t = GameClock.World - sky.gustStrikes; var v = UnityEngine.Shader.GetGlobalVector("_SeaSquall"); return string.Format(inv, "{0:0.0} {1:0.00}", -t * Sky.GustRuns, v.w);`);
    const [off, shown] = band.split(' ').map(Number);
    if (before > 0) console.log(`     ${name}: ${before} s before, the band ${off.toFixed(0)} m upwind, shown ${shown.toFixed(2)}`);
    if (holding === 'pictures') {
      await r(`${pre} var raft = Raft(); var c = UnityEngine.Camera.main; var h = UnityEngine.Object.FindFirstObjectByType<Helm>(); h.Aboard(false); h.overview.enabled = false; c.transform.SetPositionAndRotation(raft.transform.position + new UnityEngine.Vector3(6f, 4f, 0f), UnityEngine.Quaternion.Euler(6f, 270f, 0f)); c.fieldOfView = 60f; return 1;`);
      await editor.frames(5);
      await picture(`${name}-${before}s`);
    }
  }
  await editor.until('return GameClock.World - SkyInScene.Handed.InScene.gustStrikes > 1.0;', { seconds: 60, every: 100 });
  if (holding === 'pictures') return;
  const after = await r(`${pre} return string.Format(inv, "{0} {1}", s.Aboard, s.ThrownBy.Equals(sky.gustStrikes) ? "thrown" : "no");`);
  const [aboard, thrown] = after.split(' ');
  if (holding) check(aboard === 'True' && thrown === 'no', `holding the tiller (${held}) as the gust struck: still aboard (${aboard})`);
  else check(aboard === 'False' && thrown === 'thrown', `both hands empty (${held}) as the gust struck: thrown off (aboard ${aboard}, ${thrown})`);
  await r(`${pre} s.TestLook(null); return 1;`);
}

try {
  if (pictures) { mkdirSync(path.resolve(pictures), { recursive: true }); await take('gust.mjs'); }
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sailor.Mine != null && Sailor.Mine.Aboard' });
  await r('SkyInScene.Handed.InScene.SetHour(10f); return 1;');
  await gust(false);
  await gust(true);
  if (pictures) await gust('pictures');
  const said = (await editor.allLogs()).filter((m) => m.includes('GUST threw')).pop();
  console.log(`     the log: ${said ?? 'no GUST line'}`);
  await editor.stopPlay();
  console.log(ok ? 'gust: as meant' : 'gust: NOT as meant');
  process.exit(ok ? 0 : 1);
} catch (e) { editor.fail(e); }
