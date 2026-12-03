#!/usr/bin/env node
// The game post and the race stake in play (G2, G3), alone in the open Editor's Play mode: stood before each, looked at, an empty hand closed and opened at once (a strike: the ribbon tied), closed and held (holding), opened (let go), struck again (untied); the posts' state after each (GamePost.Said) and a picture of each post with the ribbon on it. A round needs two players: make/net.mjs <folder> 150 local games.
import { mkdirSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = 'node tools/measure/land/game-post.mjs [--pictures <folder>]';
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const pictures = flag('--pictures', null);
const pre = 'var s = Sailor.Mine; var inv = System.Globalization.CultureInfo.InvariantCulture;';
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));
let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };

async function hand(seconds) {
  if (seconds > 0) {
    await ev('s.TestClose(true); return 1;');
    await editor.seconds(seconds);
    await ev('s.TestClose(false); return 1;');
  } else {
    await ev('s.TestClose(true); double t0 = GameClock.Now; UnityEditor.EditorApplication.CallbackFunction f = null; f = () => { if (!UnityEngine.Application.isPlaying || GameClock.Now - t0 > 0.1) { if (Sailor.Mine != null) Sailor.Mine.TestClose(false); UnityEditor.EditorApplication.update -= f; } }; UnityEditor.EditorApplication.update += f; return 1;');
    await editor.seconds(0.5);
  }
  await editor.frames(10);
}

async function post(i) {
  const name = await ev(`var p = GamePost.Of(${i}); var top = p.Top; var stand = top + UnityEngine.Vector3.Cross(p.BarTo - p.BarFrom, UnityEngine.Vector3.up).normalized * 1.3f; stand.y = top.y - VillageLayout.PostHigh + 0.05f; var d = top - stand; d.y = 0f; s.Strand(stand, UnityEngine.Mathf.Atan2(d.x, d.z) * UnityEngine.Mathf.Rad2Deg); s.TestMove(UnityEngine.Vector2.zero); var look = top - UnityEngine.Vector3.up * 0.1f; s.TestLook(() => look); return p.name;`);
  await editor.frames(40);
  await hand(0);
  const tied = await ev(`var p = GamePost.Of(${i}); return string.Join(",", p.Players) + "|" + p.round.Players.Count;`);
  check(tied.split('|')[1] === '1', `${name}: struck, ribbon tied (players ${tied.split('|')[0]})`);
  if (pictures) {
    mkdirSync(path.resolve(pictures), { recursive: true });
    await ev(`var p = GamePost.Of(${i}); var top = p.Top; var look = top - UnityEngine.Vector3.up * 0.45f; s.TestLook(() => look); return 1;`);
    await editor.frames(20);
    const file = path.join(path.resolve(pictures), `${name.toLowerCase().replace(/ /g, '-')}-ribbon.png`);
    await editor.capture(file);
    console.log(`    picture ${file}`);
    await ev(`var p = GamePost.Of(${i}); var look = p.Top - UnityEngine.Vector3.up * 0.1f; s.TestLook(() => look); return 1;`);
    await editor.frames(10);
  }
  await hand(1.2);
  const held = await ev(`var p = GamePost.Of(${i}); return p.round.Holding(Shared.Me) + "|" + p.Holding(Shared.Me);`);
  await editor.frames(5);
  const after = await ev(`var p = GamePost.Of(${i}); return p.round.Holding(Shared.Me).ToString();`);
  check(after === 'False', `${name}: held 1.2 s and let go (held while closed: ${held.split('|')[0] === 'True' ? 'seen' : 'not caught between reads'}), not holding after: ${after === 'False'}`);
  await hand(0);
  const untied = await ev(`var p = GamePost.Of(${i}); return p.round.Players.Count.ToString();`);
  check(untied === '0', `${name}: struck again, ribbon untied (players ${untied})`);
  console.log(`    ${await ev('return GamePost.Said();')}`);
}

let done = false;
try {
  await take('game-post.mjs');
  await editor.ready();
  if (await editor.playing()) await editor.stopPlay();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Village.Instance != null && GamePost.All.Count >= 2 && Islands.Instance.Ready' });
  await ev('var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false; var sky = SkyInScene.Handed.InScene; sky.ShiftHour(UnityEngine.Mathf.Repeat(11f - sky.hour, 24f)); return 1;');
  const n = Number(await ev('return GamePost.All.Count.ToString();'));
  for (let i = 0; i < n; i++) await post(i);
  done = true;
} catch (e) { editor.fail(e); }
finally { await editor.stopPlay().catch(() => { }); }
console.log(`game post: ${ok && done ? 'as meant' : 'NOT as meant'}`);
process.exit(ok && done ? 0 : 1);
