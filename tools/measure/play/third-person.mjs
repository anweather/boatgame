#!/usr/bin/env node
// The third person view (B244), checked in play: Play mode in the open Editor, third person set by the menu's row (and the setting read back from what was kept), then five scenes filmed from the drawn camera: walking the village, rowing the raft, sailing it, swimming and diving, and into a hut and round it. Each scene prints how far back the camera was, its height over the sea at the least, whether one's own head was drawn, and the scene's own check: what the eyes look at the same in first and third person, the camera pulled in with its back to a hut's wall and through the sail, inside a hut's wall, never under the sea. The setting is put back as it was. --film <folder>: an MP4 a scene (ffmpeg) and a still of each.
import { existsSync, mkdirSync, readdirSync, rmSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/play/third-person.mjs [--film <folder>] [--only village,rowing,sailing,swimming,hut] [--verbose]
    a line a check, then "third person: as meant" or "third person: NOT as meant"`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const film = flag('--film', null);
const only = flag('--only', null)?.split(',');
const verbose = args.includes('--verbose');
const want = (name) => !only || only.includes(name);

const pre = `var s = Sailor.Mine; var c = Castaway.Instance; var v = Village.Instance; var sea = SeaInScene.Handed.InScene; var cam = UnityEngine.Camera.main.transform; var inv = System.Globalization.CultureInfo.InvariantCulture; var up = UnityEngine.Vector3.up;
Boat Raft() { foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.IsTheRaft && !b.Stowed) return b; return null; }
UnityEngine.Vector3 Flat(UnityEngine.Vector3 d) { d.y = 0f; return d; }
float Yaw(UnityEngine.Vector3 d) => UnityEngine.Mathf.Atan2(d.x, d.z) * UnityEngine.Mathf.Rad2Deg;
float Ground(UnityEngine.Vector3 p) => IslandPlan.Home(Islands.Instance.seed).Height(new UnityEngine.Vector2(p.x, p.z));`;
const ev = async (code) => {
  const said = editor.text(await editor.evaluate(`${pre} ${code}`, { timeoutSeconds: 120 }));
  if (verbose) console.log(`    ${code.slice(0, 110).replace(/\s+/g, ' ')} => ${said}`);
  return said;
};
const gameSeconds = async (n) => { const t = Number(await ev('return GameClock.Time;')); await editor.until(`return GameClock.Time >= ${t + n}f;`, { seconds: n * 20 + 60, every: 200, what: `${n} s of play` }); };

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };
const sample = 'var d = s.DrawnFrom; bool InHut(UnityEngine.Vector3 p) { if (v == null) return false; foreach (var h in v.Huts) if ((new UnityEngine.Vector2(p.x - h.middle.x, p.z - h.middle.z)).magnitude < h.r - 0.05f && p.y > h.middle.y && p.y <= h.middle.y + h.wall + 0.01f) return true; return false; } return string.Format(inv, "{0:0.000} {1:0.000} {2:0.000} {3} {4} {5} {6}", s.DrawnBack, (d - cam.position).magnitude, d.y - sea.HeightAt(d), s.Robot != null && s.Robot.HeadShown, InHut(d), InHut(cam.position), s.Swimming || s.Under > 0f);';

let framesDir = null;
async function startFilm(name) {
  if (!film) return;
  framesDir = path.resolve(film, `frames-${name}`);
  rmSync(framesDir, { recursive: true, force: true });
  mkdirSync(framesDir, { recursive: true });
  const dir = framesDir.replace(/\\/g, '/');
  await ev(`var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>();
System.Collections.IEnumerator Run() { UnityEngine.Time.captureFramerate = 30; int i = 0, k = 0; while (UnityEngine.Time.captureFramerate == 30 && i < 3000) { yield return new UnityEngine.WaitForEndOfFrame(); if (k++ % 6 != 0) continue; var tex = UnityEngine.ScreenCapture.CaptureScreenshotAsTexture(); System.IO.File.WriteAllBytes("${dir}/f" + i.ToString("00000") + ".jpg", tex.EncodeToJPG(80)); UnityEngine.Object.Destroy(tex); i++; } }
fm.StartCoroutine(Run()); return 1;`);
}
async function stopFilm(name) {
  if (!film) return;
  await editor.evaluate('UnityEngine.Time.captureFramerate = 0; return 1;');
  await new Promise((r) => setTimeout(r, 800));
  const n = readdirSync(framesDir).length;
  const out = path.resolve(film, `${name}.mp4`);
  const made = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '5', '-i', `${framesDir}/f%05d.jpg`, '-vf', 'scale=480:-2', '-c:v', 'libx264', '-preset', 'slow', '-crf', '36', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', out], { stdio: 'inherit' });
  const still = path.resolve(film, `${name}.jpg`);
  const mid = readdirSync(framesDir).sort()[Math.floor(n / 2)];
  if (mid) spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-i', path.join(framesDir, mid), '-vf', 'scale=640:-2', '-q:v', '6', still], { stdio: 'inherit' });
  console.log(made.status === 0 ? `    ${out}: ${n} frames` : `    ffmpeg failed; the frames are in ${framesDir}`);
  rmSync(framesDir, { recursive: true, force: true });
}

async function watch(seconds, each = 0.5) {
  const rows = [];
  for (let t = 0; t < seconds; t += each) {
    await gameSeconds(each);
    const [back, from, overSea, head, drawnIn, eyesIn, wet] = (await ev(sample)).split(' ');
    rows.push({ back: Number(back), from: Number(from), overSea: Number(overSea), head: head === 'True', drawnIn: drawnIn === 'True', eyesIn: eyesIn === 'True', wet: wet === 'True' });
  }
  return rows;
}
const least = (rows, k) => Math.min(...rows.map((r) => r[k]));
const most = (rows, k) => Math.max(...rows.map((r) => r[k]));
function common(name, rows) {
  check(rows.every((r) => r.head), `${name}: one's own head drawn in every sample (${rows.length})`);
  check(least(rows, 'overSea') >= 0.3, `${name}: the camera over the sea, ${least(rows, 'overSea').toFixed(2)} m at the least`);
  if (verbose) console.log(`     ${name}: back ${rows.map((r) => r.back.toFixed(2)).join(' ')}`);
  console.log(`     ${name}: the camera ${least(rows, 'back').toFixed(2)} to ${most(rows, 'back').toFixed(2)} m back along the look, ${least(rows, 'from').toFixed(2)} to ${most(rows, 'from').toFixed(2)} m from the eyes`);
}

let kept = null;
try {
  if (film) await take('third-person.mjs');
  await editor.ready();
  await editor.stopPlay().catch(() => { });
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && UnityEngine.Camera.main != null && Castaway.Instance != null && Village.Instance != null && Sailor.Mine != null && Islands.Instance.Ready' });
  await editor.command('console clear');
  await ev('SkyInScene.Handed.InScene.SetHour(10f); var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.show = false; var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (fm != null) fm.show = false; return 1;');
  kept = await ev('return UnityEngine.PlayerPrefs.HasKey(Settings.KeyOf("third")) ? UnityEngine.PlayerPrefs.GetInt(Settings.KeyOf("third")).ToString() : "none";');

  const firstLook = await ev('var r = Raft(); var t = r.Handles.Find(h => h.grip == Grip.Tiller); s.TestLook(() => t.transform.position); return 1;');
  await gameSeconds(1);
  const aimFirst = await ev('return (s.LookingAt != null ? s.LookingAt.grip.ToString() : "nothing") + " " + (cam.position - s.transform.position).magnitude.ToString("0.000", inv);');
  await ev('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().SetRow("Third person", 1f); return 1;');
  await gameSeconds(1);
  const aimThird = await ev('return (s.LookingAt != null ? s.LookingAt.grip.ToString() : "nothing") + " " + (cam.position - s.transform.position).magnitude.ToString("0.000", inv);');
  const remembered = await ev('int k = UnityEngine.PlayerPrefs.GetInt(Settings.KeyOf("third"), 0); Settings.ThirdPerson = false; Settings.Load(); return k + " " + Settings.ThirdPerson;');
  check(remembered === '1 True', `the menu's row kept: ${remembered.split(' ')[0]} in the settings, read back as third person ${remembered.split(' ')[1]}`);
  const [gFirst, eFirst] = aimFirst.split(' '), [gThird, eThird] = aimThird.split(' ');
  check(firstLook === '1' && gFirst === 'Tiller' && gThird === gFirst && Math.abs(Number(eFirst) - Number(eThird)) < 0.05, `the aim is the eyes': looking at the tiller it is the tiller in first and in third person (${gFirst}, ${gThird}); outside drawing the camera is at the eyes, ${eFirst} and ${eThird} m over the feet`);
  const ring = await ev('var t = s.LookingAt; var seen = ThirdPersonView.Seen(UnityEngine.Camera.main, t.transform.position); var plain = UnityEngine.Camera.main.WorldToScreenPoint(t.transform.position); return string.Format(inv, "{0:0} {1:0} {2:0} {3:0} {4} {5}", seen.x, seen.y, plain.x, plain.y, UnityEngine.Screen.width, UnityEngine.Screen.height);');
  const [sx, sy, px, py, w, h] = ring.split(' ').map(Number);
  check(sx > 0 && sx < w && sy > 0 && sy < h && Math.hypot(sx - px, sy - py) > 5, `the ring on the tiller as the drawn camera sees it: (${sx}, ${sy}) on a ${w}x${h} screen, (${px}, ${py}) from the eyes`);

  if (want('rowing')) {
    await ev('s.TestLook(() => null); s.TestTake(Grip.Oar, new UnityEngine.Vector2(0f, 1f)); return 1;');
    await gameSeconds(1.5);
    await ev('var r = Raft(); s.TestLookAndHold(() => cam.position + r.transform.forward * 10f + up * -1.5f); return 1;');
    const from = await ev('var p = Raft().transform.position; return p.x.ToString(inv) + " " + p.z.ToString(inv);');
    await startFilm('rowing');
    const rows = await watch(10);
    await stopFilm('rowing');
    const to = await ev('var p = Raft().transform.position; return p.x.ToString(inv) + " " + p.z.ToString(inv);');
    const [x0, z0] = from.split(' ').map(Number), [x1, z1] = to.split(' ').map(Number);
    const held = await ev('return s.Holding[0] != null ? s.Holding[0].grip.ToString() : s.Holding[1] != null ? s.Holding[1].grip.ToString() : "nothing";');
    check(held === 'Oar' && Math.hypot(x1 - x0, z1 - z0) > 2, `rowing: the oars in hand (${held}), the raft rowed ${Math.hypot(x1 - x0, z1 - z0).toFixed(1)} m in 10 s`);
    common('rowing', rows);
    await ev('s.TestLetGo(); s.TestTake(null, UnityEngine.Vector2.zero); return 1;');
  }

  if (want('sailing')) {
    await ev('SkyInScene.Handed.InScene.driveSea = false; var w = sea.weather; w.windStrength = 2f; sea.weather = w; var r = Raft(); r.Sail.set = 1f; return 1;');
    await gameSeconds(3);
    await ev('var r = Raft(); s.TestTake(Grip.Tiller, UnityEngine.Vector2.zero); return 1;');
    await gameSeconds(1.5);
    await ev('var r = Raft(); s.TestLookAndHold(() => cam.position + r.transform.forward * 10f - up * 1f); return 1;');
    await startFilm('sailing');
    const astern = await watch(6);
    await ev('s.TestLetGo(); s.TestTake(null, UnityEngine.Vector2.zero); var r = Raft(); s.Board(r, r.transform.position + r.transform.forward * 1.3f); s.TestLook(() => cam.position + r.transform.forward * 10f); return 1;');
    await gameSeconds(1);
    const before = await watch(6);
    const cut = await ev('var r = Raft(); var e = cam.position; var piv = ThirdPerson.Pivot(e); var to = ThirdPerson.Wanted(e, cam.rotation); return string.Format(inv, "{0:0.000} {1:0.000}", r.Rig.SailCut(piv, to), (r.transform.position - s.transform.position).magnitude);');
    await stopFilm('sailing');
    const speed = await ev('return Raft().Root.Body.linearVelocity.magnitude.ToString("0.00", inv);');
    const [sailAt] = cut.split(' ').map(Number);
    check(Number(speed) > 0.3, `sailing: the raft under sail at ${speed} m/s`);
    check(sailAt < 1 && most(before, 'back') < 1, `sailing: forward of the mast looking ahead the sail is ${(sailAt * 3).toFixed(2)} m back on the camera's way, and the camera comes back at most ${most(before, 'back').toFixed(2)} m (at the tiller ${least(astern, 'back').toFixed(2)} to ${most(astern, 'back').toFixed(2)})`);
    common('sailing', [...astern, ...before]);
  }

  if (want('swimming')) {
    await ev('var r = Raft(); var side = r.transform.right; var at = r.transform.position + side * 6f; at.y = 0f; s.Strand(at, Yaw(side)); s.TestMove(new UnityEngine.Vector2(0f, 1f)); s.TestLook(() => cam.position + Flat(side).normalized * 10f); return 1;');
    await startFilm('swimming');
    const surface = await watch(5);
    await ev('var side = Raft().transform.right; s.TestLook(() => cam.position + Flat(side).normalized * 4f - up * 6f); return 1;');
    const under = await watch(6);
    await ev('var side = Raft().transform.right; s.TestLook(() => cam.position + Flat(side).normalized * 4f + up * 6f); return 1;');
    const rising = await watch(4);
    await stopFilm('swimming');
    const deepest = await ev('return s.Breath.ToString("0.00", inv);');
    check(surface.some((r) => r.wet), `swimming: in the water (${surface.filter((r) => r.wet).length} of ${surface.length} samples)`);
    const all = [...surface, ...under, ...rising];
    check(least(all, 'overSea') >= 0.3, `swimming and diving: the camera never under the sea, ${least(under, 'overSea').toFixed(2)} m over it at the least while under (breath ${deepest})`);
    common('swimming', all);
    await ev('s.TestMove(UnityEngine.Vector2.zero); return 1;');
  }

  if (want('village') || want('hut')) {
    await ev('var h = v.Huts[2]; var o = Flat(h.Door - h.middle).normalized; var at = h.Door + o * 6f; at.y = Ground(at) + 0.05f; s.Strand(at, Yaw(-o)); s.TestMove(UnityEngine.Vector2.zero); return 1;');
    await editor.until('return Islands.Instance.Ready;', { seconds: 120, what: 'the village built' });
    await gameSeconds(2);
  }
  if (want('village')) {
    await ev('var to = Flat(v.Fire - s.transform.position).normalized; var far = v.Fire + to * 40f; s.TestLook(() => new UnityEngine.Vector3(far.x, cam.position.y - 2f, far.z)); s.TestMove(new UnityEngine.Vector2(0f, 1f)); return 1;');
    await startFilm('village');
    const rows = await watch(8);
    await ev('var h = v.Huts[4]; s.TestLook(() => new UnityEngine.Vector3(h.middle.x, cam.position.y - 0.6f, h.middle.z)); return 1;');
    rows.push(...(await watch(6)));
    await ev('s.TestMove(UnityEngine.Vector2.zero); var h = v.Huts[4]; var o = Flat(h.Door - h.middle).normalized; var side = UnityEngine.Quaternion.Euler(0f, 100f, 0f) * o; var at = h.middle + side * (h.r + 0.95f); at.y = Ground(at) + 0.05f; s.Strand(at, Yaw(side)); s.TestLook(() => cam.position + side * 10f); return 1;');
    const wall = await watch(3);
    await stopFilm('village');
    common('village', rows);
    check(least(wall, 'back') < 1, `village: the back to a hut's outside wall 0.95 m off, the camera pulled in to ${most(wall.slice(-2), 'back').toFixed(2)} m (${most(rows, 'back').toFixed(2)} in the open)`);
    await ev('var h = v.Huts[2]; var o = Flat(h.Door - h.middle).normalized; var at = h.Door + o * 6f; at.y = Ground(at) + 0.05f; s.Strand(at, Yaw(-o)); return 1;');
    await gameSeconds(1);
  }
  if (want('hut')) {
    await ev('var h = v.Huts[2]; s.TestLook(() => h.middle + up * 1.5f); s.TestMove(new UnityEngine.Vector2(0f, 1f)); return 1;');
    await startFilm('hut');
    let rows = [];
    for (let i = 0; i < 30; i++) {
      rows.push(...(await watch(0.5)));
      if ((await ev('var h = v.Huts[2]; var f = s.transform.position; return (new UnityEngine.Vector2(f.x - h.middle.x, f.z - h.middle.z)).magnitude < 1f ? "yes" : "no";')) === 'yes') break;
    }
    await ev('s.TestMove(UnityEngine.Vector2.zero); return 1;');
    const inside = [];
    for (const yaw of [0, 90, 180, 270]) {
      await ev(`var h = v.Huts[2]; var target = h.middle + UnityEngine.Quaternion.Euler(0f, h.doorTo + ${yaw}f, 0f) * UnityEngine.Vector3.forward * 3f + up * 1.2f; s.TestLook(() => target); return 1;`);
      inside.push(...(await watch(2)));
    }
    await ev('var h = v.Huts[2]; s.TestLook(() => h.Door + Flat(h.Door - h.middle).normalized * 8f + up * 1.5f); s.TestMove(new UnityEngine.Vector2(0f, 1f)); return 1;');
    rows.push(...(await watch(5)));
    await ev('s.TestMove(UnityEngine.Vector2.zero); return 1;');
    await stopFilm('hut');
    const indoors = inside.filter((r) => r.eyesIn);
    check(indoors.length === inside.length && indoors.every((r) => r.drawnIn), `hut: inside, looking each way, the eyes and the camera inside the wall and under its top in every sample (${indoors.filter((r) => r.drawnIn).length} of ${inside.length})`);
    console.log(`     hut: inside, the camera ${least(inside, 'back').toFixed(2)} to ${most(inside, 'back').toFixed(2)} m back (the hut ${await ev('return (v.Huts[2].r * 2f).ToString("0.0", inv);')} m across)`);
    common('hut', [...rows, ...inside]);
  }

  const errs = (await editor.gameErrors()).ours.filter((m) => !/NightSky/.test(m));
  check(errs.length === 0, `errors in the console (but the known Sky.NightSky one at Play's start, B250): ${errs.length}${errs.length ? ` (${String(errs[0]).slice(0, 160)})` : ''}`);
} catch (e) {
  console.error(e?.message ?? String(e));
  ok = false;
} finally {
  if (film) await editor.evaluate('UnityEngine.Time.captureFramerate = 0; return 1;').catch(() => { });
  if (kept !== null) await editor.evaluate(kept === 'none' ? 'UnityEngine.PlayerPrefs.DeleteKey(Settings.KeyOf("third")); UnityEngine.PlayerPrefs.Save(); Settings.Load(); return 1;' : `UnityEngine.PlayerPrefs.SetInt(Settings.KeyOf("third"), ${kept}); UnityEngine.PlayerPrefs.Save(); Settings.Load(); return 1;`).catch(() => { });
  await editor.stopPlay().catch(() => { });
}
console.log(ok ? 'third person: as meant' : 'third person: NOT as meant');
process.exit(ok ? 0 : 1);
