#!/usr/bin/env node
// A street sign's words against its board by distance (C86), in the open Editor's Play mode at a great city (Mawas, bone:13, by default): the city's own scene played, a street sign a quarter through the city's list, and the camera set square before its board at 2, 3, 5, 8, 12, 16, 20, 25, 30 and 40 m and at the board's height, at 11:00 with the game's clock held; a picture at each into <folder>/sign-<m>m.png (the board in the middle), and a sheet of them.
import path from 'node:path';
import { spawnSync } from 'node:child_process';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = 'node tools/measure/city/sign-distance.mjs <folder> [--at bone:13] [--sign 0.25]';
const args = process.argv.slice(2);
if (!args[0] || args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(args[0] ? 0 : 1); }
const flag = (n, d) => { const i = args.indexOf(n); return i >= 0 ? args[i + 1] : d; };
const folder = path.resolve(args[0]);
const at = flag('--at', 'bone:13');
const nth = Number(flag('--sign', '0.25'));
const city = 'Assets/Boat/Scenes/Modules/City.unity';
const world = 'Assets/Boat/Scenes/SailingTest.unity';
const distances = [2, 3, 5, 8, 12, 16, 20, 25, 30, 40];
const pre = 'var c = CityScene.Instance; var s = Sailor.Mine; var signs = UnityEngine.GameObject.Find("Street signs").transform;';
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`, { timeoutSeconds: 120 }));

let done = false;
try {
  await take('sign-distance.mjs');
  await editor.ready();
  if (await editor.playing()) await editor.stopPlay();
  await editor.evaluate(`System.Environment.SetEnvironmentVariable("BOAT_CITY_AT", "${at}"); UnityEditor.SceneManagement.EditorSceneManager.OpenScene("${city}"); return 1;`);
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 1f && CityScene.Instance != null' });
  await editor.until('return CityScene.Instance.Arrived;', { seconds: 300, every: 1000, what: 'the city laid and the player on its quay' });
  await ev('SkyInScene.Handed.InScene.ShiftHour(UnityEngine.Mathf.Repeat(11f - SkyInScene.Handed.InScene.hour, 24f)); return 1;');
  await editor.frames(30);
  console.log(await ev(`var post = signs.GetChild(UnityEngine.Mathf.Min(signs.childCount - 1, (int)(signs.childCount * ${nth}f))); return post.name + " of " + signs.childCount + " signs";`));
  await ev('GameClock.Hold(true); s.enabled = false; return 1;');
  for (const d of distances) {
    await ev(`var post = signs.GetChild(UnityEngine.Mathf.Min(signs.childCount - 1, (int)(signs.childCount * ${nth}f))); var board = post.Find("Board"); var cam = UnityEngine.Camera.main.transform; var face = board.position - post.forward * ${d}f; cam.position = face; cam.rotation = UnityEngine.Quaternion.LookRotation(board.position - face); return 1;`);
    await editor.frames(8);
    await editor.capture(path.join(folder, `sign-${String(d).padStart(2, '0')}m.png`));
  }
  const sheet = spawnSync('python', [path.resolve('tools/views/sheet.py'), folder], { encoding: 'utf8' });
  console.log(sheet.status === 0 ? `the pictures and sheet.png in ${folder}` : sheet.stderr);
  done = true;
} catch (e) { editor.fail(e); }
finally {
  await editor.evaluate('GameClock.Hold(false); if (Sailor.Mine != null) Sailor.Mine.enabled = true; return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
  await editor.evaluate(`System.Environment.SetEnvironmentVariable("BOAT_CITY_AT", null); UnityEditor.SceneManagement.EditorSceneManager.OpenScene("${world}"); return 1;`).catch(() => { });
}
process.exit(done ? 0 : 1);
