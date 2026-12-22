#!/usr/bin/env node
// The near ground's static and the hands' flicker (F35), in the open Editor's Play mode at a great city (Mawas, bone:13, by default): the city scene played, the player stood on the main street looking down at the paving close by, on a green looking down at its grass, in a back lane looking down at its dirt, and on the quay with both hands held out in first person; the game's clock held, so nothing in the view moves, and two pictures taken a few frames apart in each, and how speckled the first is (the share of pixels more than 24 of 255 from the median of their 3x3). The change between them (the mean of every pixel's largest channel difference, and the share of pixels that moved by more than 8 of 255) is the flicker: a still view should read 0. Each view is taken as the game draws it and again with each suspect switched off in turn: the renderer's ambient occlusion (SSAO), and its noise set to the fixed interleaved gradient in place of the blue noise URP moves every frame; --suspects names them (as-is,no-ssao,ssao-fixed,no-grass: the grass's shells hidden, GrassShells.Hidden). Pictures into <folder>/<suspect>/<view>-a.png and -b.png, a table on the screen and in <folder>/flicker.txt. Each view also says where the eye stands in the scene and how far the scene stands shifted from the world (F38: the city's own scene stands round its city); --unshifted takes the views in the scene unshifted, as before F38, the before beside it.
import { mkdirSync, writeFileSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = 'node tools/measure/city/still-flicker.mjs <folder> [--at bone:13] [--suspects as-is,no-ssao,ssao-fixed] [--unshifted]';
const args = process.argv.slice(2);
if (!args[0] || args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(args[0] ? 0 : 1); }
const flag = (n, d) => { const i = args.indexOf(n); return i >= 0 ? args[i + 1] : d; };
const folder = path.resolve(args[0]);
const at = flag('--at', 'bone:13');
const suspects = flag('--suspects', 'as-is,no-ssao,ssao-fixed,no-grass').split(',');
const unshifted = args.includes('--unshifted');
const city = 'Assets/Boat/Scenes/Modules/City.unity';
const world = 'Assets/Boat/Scenes/SailingTest.unity';
const inv = 'System.Globalization.CultureInfo.InvariantCulture';
const pre = `var c = CityScene.Instance; var p = c.Plan; var s = Sailor.Mine; var inv = ${inv}; float sea = SeaInScene.Handed.InScene != null ? SeaInScene.Handed.InScene.level : 0f;`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`, { timeoutSeconds: 120 }));
const ssao = 'var rd = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.Universal.UniversalRendererData>("Assets/Settings/PC_Renderer.asset"); var f = rd.rendererFeatures.Find(x => x != null && x.name == "ScreenSpaceAmbientOcclusion"); var so = new UnityEditor.SerializedObject(f); var method = so.FindProperty("m_Settings.AOMethod");';

const stand = (where, pitch) => `${where} s.enabled = true; s.Fly(true); s.Strand(new UnityEngine.Vector3(e.x, c.World(new UnityEngine.Vector3(e2.x, c.GroundLocal(e2), e2.y)).y, e.z), UnityEngine.Mathf.Atan2(d.x, d.y) * UnityEngine.Mathf.Rad2Deg); var look = c.World(new UnityEngine.Vector3(e2.x + d.x * 1.6f, c.GroundLocal(e2 + d * 1.6f), e2.y + d.y * 1.6f)); s.TestLook(() => look); return 1;`;
const views = {
  street: stand('var m = p.Main ?? p.streets[0]; var pts = m.way.points; var e2 = new UnityEngine.Vector2(pts[pts.Count / 2].x, pts[pts.Count / 2].z); var n2 = new UnityEngine.Vector2(pts[pts.Count / 2 + 1].x, pts[pts.Count / 2 + 1].z); var d = (n2 - e2).normalized; var e = c.World(new UnityEngine.Vector3(e2.x, 0f, e2.y));'),
  grass: stand('var e2 = p.market; foreach (var ar in p.areas) if (ar.kind == CityOpen.Green) { e2 = ar.at; break; } var d = (p.market - e2).sqrMagnitude > 1f ? (p.market - e2).normalized : p.seaward; var e = c.World(new UnityEngine.Vector3(e2.x, 0f, e2.y));'),
  dirt: stand('CityStreet lane = p.streets.FindLast(st => st.rank == RoadRank.Lane) ?? p.streets[p.streets.Count - 1]; var pts = lane.way.points; var e2 = new UnityEngine.Vector2(pts[pts.Count / 2].x, pts[pts.Count / 2].z); var n2 = new UnityEngine.Vector2(pts[UnityEngine.Mathf.Min(pts.Count - 1, pts.Count / 2 + 1)].x, pts[UnityEngine.Mathf.Min(pts.Count - 1, pts.Count / 2 + 1)].z); var d = (n2 - e2).sqrMagnitude > 1e-4f ? (n2 - e2).normalized : p.seaward; var e = c.World(new UnityEngine.Vector3(e2.x, 0f, e2.y));'),
  hands: 'var e = c.QuayMiddle(); s.enabled = true; s.Fly(true); s.Strand(e, 0f); var look = e + new UnityEngine.Vector3(0f, 1.2f, 6f); s.TestLook(() => look); s.TestFree(FreePose.Ahead); return 1;',
};

const diff = (a, b) => {
  const r = spawnSync(process.platform === 'win32' ? 'python' : 'python3', ['-c', `
import sys
from PIL import Image, ImageChops
a = Image.open(sys.argv[1]).convert('RGB'); b = Image.open(sys.argv[2]).convert('RGB')
d = ImageChops.difference(a, b)
px = list(d.getdata())
m = [max(p) for p in px]
g = a.convert('L')
from PIL import ImageFilter
md = ImageChops.difference(g, g.filter(ImageFilter.MedianFilter(3)))
sp = list(md.getdata())
print('%.3f %.4f %.4f' % (sum(m) / len(m), sum(1 for x in m if x > 8) / len(m), sum(1 for x in sp if x > 24) / len(sp)))
`, a, b], { encoding: 'utf8' });
  if (r.status !== 0) throw new Error(r.stderr);
  const [mean, moved, speckle] = r.stdout.trim().split(' ').map(Number);
  return { mean, moved, speckle };
};

const rows = [];
let done = false;
try {
  await take('still-flicker.mjs');
  await editor.ready();
  if (await editor.playing()) await editor.stopPlay();
  await editor.evaluate(`System.Environment.SetEnvironmentVariable("BOAT_CITY_AT", "${at}"); System.Environment.SetEnvironmentVariable("BOAT_CITY_UNSHIFTED", ${unshifted ? '"1"' : 'null'}); UnityEditor.SceneManagement.EditorSceneManager.OpenScene("${city}"); return 1;`);
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 1f && CityScene.Instance != null' });
  await editor.until('return CityScene.Instance.Arrived;', { seconds: 300, every: 1000, what: 'the city laid and the player on its quay' });
  await ev('SkyInScene.Handed.InScene.ShiftHour(UnityEngine.Mathf.Repeat(11f - SkyInScene.Handed.InScene.hour, 24f)); return 1;');
  const kept = await ev(`${ssao} return f.isActive + "|" + method.intValue;`);
  console.log(`the city of ${await ev('return p.name;')}; SSAO as it is: active ${kept}`);
  try {
    for (const suspect of suspects) {
      await ev(`GrassShells.Hidden = ${suspect === 'no-grass'}; ${ssao} f.SetActive(${suspect !== 'no-ssao'}); method.intValue = ${suspect === 'ssao-fixed' ? 1 : Number(kept.split('|')[1])}; so.ApplyModifiedPropertiesWithoutUndo(); return 1;`);
      mkdirSync(path.join(folder, suspect), { recursive: true });
      for (const [name, where] of Object.entries(views)) {
        await ev('GameClock.Hold(false); return 1;');
        await ev(where);
        await editor.frames(40);
        const eye = await ev('var q = UnityEngine.Camera.main.transform.position; return string.Format(inv, "({0:0.0}, {1:0.0}, {2:0.0}) in the scene, the scene shifted by ({3:0}, {4:0}), its largest {5:0} m", q.x, q.y, q.z, World.By.x, World.By.y, UnityEngine.Mathf.Max(UnityEngine.Mathf.Abs(q.x), UnityEngine.Mathf.Abs(q.z)));');
        console.log(`  ${suspect.padEnd(10)} ${name.padEnd(6)} the eye at ${eye}`);
        await ev('GameClock.Hold(true); return 1;');
        await editor.frames(10);
        const a = path.join(folder, suspect, `${name}-a.png`), b = path.join(folder, suspect, `${name}-b.png`);
        await editor.capture(a);
        await editor.frames(3);
        await editor.capture(b);
        const d = diff(a, b);
        rows.push({ suspect, name, ...d });
        console.log(`  ${suspect.padEnd(10)} ${name.padEnd(6)} mean change ${d.mean.toFixed(3)} of 255, ${(d.moved * 100).toFixed(2)}% of pixels moved over 8; speckled ${(d.speckle * 100).toFixed(2)}% (a pixel over 24 from its 3x3 median)`);
        await ev('s.TestFree((FreePose?)null); GameClock.Hold(false); return 1;');
      }
    }
  } finally {
    await ev(`GrassShells.Hidden = false; ${ssao} f.SetActive(${kept.split('|')[0] === 'True'}); method.intValue = ${Number(kept.split('|')[1])}; so.ApplyModifiedPropertiesWithoutUndo(); return 1;`).catch(() => { });
  }
  writeFileSync(path.join(folder, 'flicker.txt'), rows.map((r) => `${r.suspect}\t${r.name}\t${r.mean.toFixed(3)}\t${(r.moved * 100).toFixed(2)}%`).join('\n') + '\n');
  done = true;
} catch (e) { editor.fail(e); }
finally {
  await editor.evaluate('GameClock.Hold(false); return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
  await editor.evaluate(`System.Environment.SetEnvironmentVariable("BOAT_CITY_AT", null); System.Environment.SetEnvironmentVariable("BOAT_CITY_UNSHIFTED", null); UnityEditor.SceneManagement.EditorSceneManager.OpenScene("${world}"); return 1;`).catch(() => { });
}
process.exit(done ? 0 : 1);
