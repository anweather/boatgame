#!/usr/bin/env node
// The city's doors and furnished rooms (C64), in the open Editor's Play mode: the city's own scene laid, its people made and its doors and rooms (CityIndoorsShown) made, the hour set (--hour, 16.5 by default); its doorways, rooms and furnishing's triangles said; --checks (C66): the buildings whose floor the grass grows through and the doorways something crosses (CityChecks); --rooms (C66: each with the furniture's mean brightness and its back third's (C73: the pixels whose ray lands in its walled rooms two thirds or more of their farthest from the door), the picture taken again with the rooms' pieces hidden and the pixels that changed averaged; --night <hour> one more of each kind at that hour, the first of the four whose hearth or lamp burns then, or at 19:30, 18:30 or 17:48 when none does, as the inn and the shops are shut with nobody in from about 18:00): four rooms of each furnished kind nearest the market (a rib house by each of its forms) pictured from just outside their door, opened for the picture (<folder>/rooms/<kind>-<n>.png, what each holds said); --standing (C69): the low rib house nearest the market of each standing (any form where none is low, a kelp hut where none is a rib house), poor, middling and well-off, from just outside its door (<folder>/standing/); --inn (C69): the inn at 19:00, 20:00, 21:00 and 02:00, whether anyone is in it (C73) and pictures from its door at 20:00 and 02:00 (<folder>/inn/), its door's state, its keepers at work in it, its guests in and out of doors by it, its hearth and lamp; --lane (C66): the doorway nearest the middle of the lane with the most houses that looks out 62 m clear, opened, and every other doorway within 120 m of it, pictured from straight before it 60, 40, 25, 15, 8 and 4 m off (<folder>/lane/doorway-<n>m.png: a far doorway dark, clearing as one nears); --film: a stretch of the lane with the most houses walked as a player's own feet go, then a kelp hut's, two rib houses' and the oil seller's doors opened by hand and gone into and a locked door tried (CityDoorsFilm.Film, the walk-in's own way), filmed from the player's eyes at --rate pictures a game second into <folder>/<name>.mp4 (ffmpeg), played four times as fast.
import { mkdirSync, readdirSync, rmSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = 'node tools/measure/city/doors.mjs <folder> [--hour 16.5] [--checks] [--rooms] [--night 21.5] [--standing] [--inn] [--lane] [--film] [--name doors] [--rate 4] [--glow <reach>,<share>,<most>]';
const args = process.argv.slice(2);
if (!args[0] || args.includes('--help')) { console.log(usage); process.exit(args[0] ? 0 : 1); }
const flag = (n, d) => { const i = args.indexOf(n); return i >= 0 ? args[i + 1] : d; };
const folder = path.resolve(args[0]);
const hour = Number(flag('--hour', 16.5));
const name = flag('--name', 'doors');
const rate = Number(flag('--rate', 4));
const night = args.includes('--night') ? Number(flag('--night', 21.5)) : null;
mkdirSync(folder, { recursive: true });
const inv = 'System.Globalization.CultureInfo.InvariantCulture';
const pre = `var c = CityScene.Instance; var p = c.Plan; var s = Sailor.Mine; var d = CityIndoorsShown.Instance; var inv = ${inv};`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`, { timeoutSeconds: 120 }));
const city = 'Assets/Boat/Scenes/Modules/City.unity';
const world = 'Assets/Boat/Scenes/SailingTest.unity';
const step = 10;
const hourIs = (h) => `SkyInScene.Handed.InScene.ShiftHour(UnityEngine.Mathf.Repeat(${h}f - SkyInScene.Handed.InScene.hour, 24f));`;
const setHour = hourIs(hour);
const bright = 'var cam = UnityEngine.Camera.main; int W = 640, H = 360; var rt = UnityEngine.RenderTexture.GetTemporary(W, H, 24, UnityEngine.RenderTextureFormat.ARGB32, UnityEngine.RenderTextureReadWrite.sRGB); var was = cam.targetTexture; cam.targetTexture = rt; UnityEngine.Color[] Shot() { cam.Render(); var t = new UnityEngine.Texture2D(W, H, UnityEngine.TextureFormat.RGB24, false); var a = UnityEngine.RenderTexture.active; UnityEngine.RenderTexture.active = rt; t.ReadPixels(new UnityEngine.Rect(0, 0, W, H), 0, 0); t.Apply(); UnityEngine.RenderTexture.active = a; var px = t.GetPixels(); UnityEngine.Object.Destroy(t); return px; } var A = Shot(); var held = new System.Collections.Generic.List<UnityEngine.GameObject>(); var root = c.transform.Find("Doors and furnished rooms"); foreach (UnityEngine.Transform t in root) if (t.name.StartsWith("Furnished, ") && t.gameObject.activeSelf) { t.gameObject.SetActive(false); held.Add(t.gameObject); } var B = Shot(); foreach (var g in held) g.SetActive(true); cam.targetTexture = was; UnityEngine.RenderTexture.ReleaseTemporary(rt); double lum(UnityEngine.Color q) => 255.0 * (0.2126 * q.r + 0.7152 * q.g + 0.0722 * q.b); double sum = 0, all = 0; int n = 0; for (int i = 0; i < A.Length; i++) { all += lum(A[i]); if (UnityEngine.Mathf.Abs(A[i].r - B[i].r) + UnityEngine.Mathf.Abs(A[i].g - B[i].g) + UnityEngine.Mathf.Abs(A[i].b - B[i].b) < 0.02f) continue; sum += lum(A[i]); n++; }';
const brightSaid = 'string.Format(inv, " ~ furniture {0:0.0} of 255 over {1:0.0}% of the picture, the whole picture {2:0.0}", n > 0 ? sum / n : 0, 100.0 * n / A.Length, all / A.Length)';

const backOf = (id) => `double bs = 0; int bn = 0; float far = 0f; { var kk = d.Indoors.kits[${id}]; int dw = CityDoorsFilm.FirstDoorway(c, ${id}); var door = d.Indoors.doorways[dw]; var root = c.transform.Find("Doors and furnished rooms"); foreach (var q in kk.recipe.rooms) if (q.walled) foreach (var cx in new[] { q.lo.x, q.hi.x }) foreach (var cz in new[] { q.lo.z, q.hi.z }) far = UnityEngine.Mathf.Max(far, new UnityEngine.Vector2(cx - door.middle, cz - door.face).magnitude); cam.aspect = W / (float)H; for (int y = 1; y < H; y += 3) for (int x = 1; x < W; x += 3) { if (!UnityEngine.Physics.Raycast(cam.ViewportPointToRay(new UnityEngine.Vector3((x + 0.5f) / W, (y + 0.5f) / H, 0f)), out var hit, 25f)) continue; var l = kk.Local(root.InverseTransformPoint(hit.point)); bool inRoom = false; foreach (var q in kk.recipe.rooms) if (q.walled && l.x > q.lo.x - 0.5f && l.x < q.hi.x + 0.5f && l.z > q.lo.z - 0.5f && l.z < q.hi.z + 0.5f) inRoom = true; if (!inRoom || new UnityEngine.Vector2(l.x - door.middle, l.z - door.face).magnitude < far * 2f / 3f) continue; bs += lum(A[y * W + x]); bn++; } cam.ResetAspect(); }`;
const backSaid = 'string.Format(inv, ", the back third {0:0.0} over {1} of its rays ({2:0.0} m and more from the door)", bn > 0 ? bs / bn : 0, bn, far * 2f / 3f)';

let code = 0;
try {
  await take('doors.mjs');
  await editor.ready();
  if (await editor.playing()) await editor.stopPlay();
  await editor.evaluate(`UnityEditor.SceneManagement.EditorSceneManager.OpenScene("${city}"); return 1;`);
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 1f && CityScene.Instance != null' });
  await editor.until('return CityScene.Instance.Arrived;', { seconds: 300, every: 1000, what: 'the city laid' });
  await editor.until('return CityIndoorsShown.Instance != null && (CityIndoorsShown.Instance.Ready || CityIndoorsShown.Instance.Said.StartsWith("failed"));', { seconds: 300, every: 2000, what: 'the doors and rooms made' });
  console.log(`the doors and rooms: ${await ev('return d.Said;')}`);
  await ev(`${setHour} return 1;`);
  if (args.includes('--glow')) await ev(`UnityEngine.Shader.SetGlobalVector("_KitHearthGlow", new UnityEngine.Vector4(${flag('--glow', '0,0,0').split(',').map((x) => `${Number(x)}f`).join(', ')}, 0f)); return 1;`);
  await editor.frames(30);
  if (args.includes('--checks')) {
    console.log(await ev('return CityChecks.GrassInFloors();'));
    console.log(await ev('return CityChecks.CrossedDoorways(40);'));
    console.log(await ev('return CityChecks.CrossedDoorways(40, 4f);'));
  }
  if (args.includes('--rooms')) {
    const dir = path.join(folder, 'rooms');
    mkdirSync(dir, { recursive: true });
    const kinds = JSON.parse(await ev('var by = new System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<(int, float)>>(); for (int i = 0; i < c.Blocks.kits.Count; i++) { var k = c.Blocks.kits[i]; if (d.Indoors.RoomOf(i) == null || CityDoorsFilm.FirstDoorway(c, i) < 0) continue; string kind = k.recipe.type + (KitBlueprints.Has(k.recipe.type) && k.recipe.type == "rib house" ? (k.recipe.variant.tall == 1 ? " tall" : " low") + (k.recipe.variant.extra == 1 ? " with its back room" : "") : ""); if (!by.TryGetValue(kind, out var l)) by[kind] = l = new System.Collections.Generic.List<(int, float)>(); l.Add((i, (new UnityEngine.Vector2(k.corner.x, k.corner.z) - p.market).sqrMagnitude)); } var parts = new System.Collections.Generic.List<string>(); foreach (var kv in by) { kv.Value.Sort((a, b) => a.Item2.CompareTo(b.Item2)); var ids = new System.Collections.Generic.List<string>(); for (int j = 0; j < kv.Value.Count && j < 4; j++) ids.Add(kv.Value[j].Item1.ToString()); parts.Add("\\"" + kv.Key + "\\": [" + string.Join(",", ids) + "]"); } return "{" + string.Join(",", parts) + "}";'));
    const shoot = async (id, h, file) => {
      const what = await ev(`string said = CityDoorsFilm.LookIn(c, ${id}, out var eye, out var at); ${hourIs(h)} s.enabled = true; s.Fly(true); var look = (at - eye).normalized; s.Strand(eye - UnityEngine.Vector3.up * s.standHeight, UnityEngine.Mathf.Atan2(look.x, look.z) * UnityEngine.Mathf.Rad2Deg); s.TestLook(() => at); return said;`);
      await editor.frames(45);
      await editor.capture(file);
      const lit = await ev(`${bright} ${backOf(id)} return ${brightSaid} + ${backSaid};`);
      console.log(`  ${path.basename(file)} at ${h} h: ${what}${lit}`);
    };
    for (const [kind, ids] of Object.entries(kinds)) {
      for (let n = 0; n < ids.length; n++) await shoot(ids[n], hour, path.join(dir, `${kind.replace(/ /g, '-')}-${n + 1}.png`));
      if (night !== null) {
        let pick = null;
        for (const h of [night, 19.5, 18.5, 17.8]) {
          await ev(`${hourIs(h)} return 1;`);
          await editor.frames(10);
          const lit = await ev(`int[] ids = { ${ids.join(', ')} }; foreach (var i in ids) { int w = CityDoorsFilm.FirstDoorway(c, i); if (w < 0) continue; var b = CityIndoorsShown.Burning(d.UnderNow(w), true, ${h}f); if (b.fire >= 1f || b.lamp > 0f) return i.ToString(); } return "";`);
          if (lit) { pick = [Number(lit), h]; break; }
        }
        if (!pick) pick = [ids[0], night];
        await shoot(pick[0], pick[1], path.join(dir, `${kind.replace(/ /g, '-')}-night.png`));
      }
    }
    await ev('s.TestLook(() => null); s.Fly(false); return 1;');
  }
  if (args.includes('--standing')) {
    const dir = path.join(folder, 'standing');
    mkdirSync(dir, { recursive: true });
    const picks = (await ev('var best = new int[3]; var near = new float[3]; for (int j = 0; j < 3; j++) { best[j] = -1; near[j] = float.MaxValue; } for (int i = 0; i < c.Blocks.kits.Count; i++) { var k = c.Blocks.kits[i]; if (k.recipe.type != "rib house" && k.recipe.type != "kelp hut" || k.plot == null || d.Indoors.RoomOf(i) == null || CityDoorsFilm.FirstDoorway(c, i) < 0) continue; int j = k.plot.standing == Standing.Low ? 0 : k.plot.standing == Standing.Middle ? 1 : 2; float m = (new UnityEngine.Vector2(k.corner.x, k.corner.z) - p.market).sqrMagnitude + (k.recipe.type == "kelp hut" ? 1e12f : k.recipe.variant.tall != 0 || k.recipe.variant.extra != 0 ? 1e9f : 0f); if (m < near[j]) { near[j] = m; best[j] = i; } } return string.Join(",", best) + "|" + string.Join(",", System.Array.ConvertAll(best, b => b >= 0 ? c.Blocks.kits[b].recipe.type.Replace(" ", "-") : "none"));')).split('|');
    const kindsOf = picks[1].split(','); picks.splice(0, 2, ...picks[0].split(',').map(Number));
    const names = ['poor', 'middling', 'well-off'];
    for (let j = 0; j < 3; j++) {
      if (picks[j] < 0) { console.log(`  no house of the ${names[j]} found`); continue; }
      const what = await ev(`string said = CityDoorsFilm.LookIn(c, ${picks[j]}, out var eye, out var at); ${hourIs(hour)} s.enabled = true; s.Fly(true); var look = (at - eye).normalized; s.Strand(eye - UnityEngine.Vector3.up * s.standHeight, UnityEngine.Mathf.Atan2(look.x, look.z) * UnityEngine.Mathf.Rad2Deg); s.TestLook(() => at); return said;`);
      await editor.frames(45);
      const file = path.join(dir, `${j + 1}-${names[j]}-${kindsOf[j]}.png`);
      await editor.capture(file);
      console.log(`  ${path.basename(file)} at ${hour} h: ${what}`);
    }
    await ev('s.TestLook(() => null); s.Fly(false); return 1;');
  }
  if (args.includes('--inn')) {
    const innDir = path.join(folder, 'inn');
    mkdirSync(innDir, { recursive: true });
    for (const h of [19, 20, 21, 2]) {
      await ev(`${hourIs(h)} return 1;`);
      await editor.frames(20);
      console.log(`  the inn at ${h}:00: ${await ev(`var face = CityFaces.People as CityPeopleFace; int day = face != null ? face.DayNow : 0; var rules = d.Indoors.rules; var parts = new System.Collections.Generic.List<string>(); foreach (var door in rules.doors) { if (door.keeping != DoorKeeping.Inn) continue; var now = rules.At(door, day, ${h}f); int keepers = 0, guestsIn = 0, guestsOut = 0; foreach (var who in rules.folk.people) { var part = rules.folk.Day(who, day).PartAt(${h}f); if (part == null || part.spot != door.spot || part.Walking) continue; if (door.people.Contains(who) && CityDoors.AtWorkIn(part, door.spot)) keepers++; else if (part.outside) guestsOut++; else guestsIn++; } int w = -1; for (int i = 0; i < c.Blocks.kits.Count; i++) if (c.Blocks.kits[i].recipe.type == "inn") { w = CityDoorsFilm.FirstDoorway(c, i); break; } var fire = w >= 0 ? CityIndoorsShown.Burning(d.UnderNow(w), true, ${h}f, d.EmptyInnNow(w)) : default; parts.Add(string.Format(inv, "{0}: the door {1}; {2} of its {3} keepers at work in it, {4} guests in, {5} out of doors by it; {8}; its hearth {6:0.00}, its lamp {7:0.00}", door.spot.name, now, keepers, door.people.Count, guestsIn, guestsOut, fire.fire, fire.lamp, w >= 0 && d.EmptyInnNow(w) ? "nobody in" : "someone in")); } return string.Join(" | ", parts);`)}`);
      if (h === 20 || h === 2) {
        const said = await ev(`int k = -1; for (int i = 0; i < c.Blocks.kits.Count; i++) if (c.Blocks.kits[i].recipe.type == "inn") { k = i; break; } if (k < 0) return "no inn"; string said = CityDoorsFilm.LookIn(c, k, out var eye, out var at); s.enabled = true; s.Fly(true); var look = (at - eye).normalized; s.Strand(eye - UnityEngine.Vector3.up * s.standHeight, UnityEngine.Mathf.Atan2(look.x, look.z) * UnityEngine.Mathf.Rad2Deg); s.TestLook(() => at); return said;`);
        await editor.frames(45);
        const file = path.join(innDir, `inn-${String(h).padStart(2, '0')}00.png`);
        await editor.capture(file);
        console.log(`  ${path.basename(file)}: ${said}`);
      }
    }
    await ev('s.TestLook(() => null); s.Fly(false); return 1;');
  }
  if (args.includes('--lane')) {
    const dir = path.join(folder, 'lane');
    mkdirSync(dir, { recursive: true });
    const door = await ev(`${setHour} var lane = CityDoorsFilm.HouseLane(p); var m = new UnityEngine.Vector2(lane.way.points[lane.way.points.Count / 2].x, lane.way.points[lane.way.points.Count / 2].z); int best = -1; float bd = 1e9f; foreach (var w in d.Indoors.doorways) { if (w.leaves.Count == 0 || w.store || w.outward) continue; var a = d.DoorwayWorld(w.index, 0.6f) + UnityEngine.Vector3.up * 1.5f; var b = d.DoorwayWorld(w.index, 62f); b.y = a.y; if (UnityEngine.Physics.Linecast(a, b)) continue; float dd = (w.at - m).sqrMagnitude; if (dd < bd) { bd = dd; best = w.index; } } var mid = d.Indoors.doorways[best].at; foreach (var w in d.Indoors.doorways) if (!w.store && (w.at - mid).magnitude < 120f && (w.index == best || w.index % 2 == 0)) d.Indoors.Swung(w.index, true, CityIndoors.Code(d.UnderNow(w.index))); return best.ToString();`);
    for (const far of [60, 40, 25, 15, 8, 4]) {
      const said = await ev(`int w = ${door}; var at = d.DoorwayWorld(w, 0f) + UnityEngine.Vector3.up * 1.1f; var eye = d.DoorwayWorld(w, ${far}f); if (UnityEngine.Physics.Raycast(eye + UnityEngine.Vector3.up * 40f, UnityEngine.Vector3.down, out var hit, 80f)) eye.y = hit.point.y; eye += UnityEngine.Vector3.up * 1.6f; s.enabled = true; s.Fly(true); var look = at - eye; s.Strand(eye - UnityEngine.Vector3.up * s.standHeight, UnityEngine.Mathf.Atan2(look.x, look.z) * UnityEngine.Mathf.Rad2Deg); s.TestLook(() => at); return string.Format(inv, "{0:0} m from a {1}'s doorway, {2}", (at - eye).magnitude, c.Blocks.kits[d.Indoors.doorways[w].kit].recipe.type, d.OpenOf(w) ? "open" : "shut");`);
      await editor.frames(45);
      const file = path.join(dir, `doorway-${far}m.png`);
      await editor.capture(file);
      console.log(`  ${path.basename(file)}: ${said}`);
    }
    await ev('s.TestLook(() => null); s.Fly(false); return 1;');
  }
  if (args.includes('--film')) {
    const frames = path.join(folder, `frames-${name}`).replace(/\\/g, '/');
    rmSync(frames, { recursive: true, force: true });
    mkdirSync(frames, { recursive: true });
    await ev(`${setHour} s.Fly(false); return 1;`);
    await ev(`System.Collections.IEnumerator Run() { UnityEngine.Time.captureFramerate = ${step}; int i = 0, k = 0; while (UnityEngine.Time.captureFramerate == ${step} && i < 6000) { yield return new UnityEngine.WaitForEndOfFrame(); if (k++ % ${Math.max(1, Math.round(step / rate))} != 0) continue; var tex = UnityEngine.ScreenCapture.CaptureScreenshotAsTexture(); System.IO.File.WriteAllBytes("${frames}/f" + i.ToString("00000") + ".jpg", tex.EncodeToJPG(80)); UnityEngine.Object.Destroy(tex); i++; } } c.StartCoroutine(Run()); CityWalk.Begin(new System.Collections.Generic.List<UnityEngine.Vector3>()).StartCoroutine(CityDoorsFilm.Film(c)); return 1;`);
    const t0 = Date.now();
    await editor.seconds(2);
    while (Date.now() - t0 < 20 * 60 * 1000) {
      await editor.seconds(5);
      if ((await ev('return CityDoorsFilm.filming.ToString();')) === 'False') break;
    }
    for (const line of (await ev('return CityDoorsFilm.said;')).split(' ~ ').filter(Boolean)) console.log(`  ${line}`);
    await editor.evaluate('UnityEngine.Time.captureFramerate = 0; return 1;');
    await new Promise((r) => setTimeout(r, 1000));
    const n = readdirSync(frames).length;
    const out = path.join(folder, `${name}.mp4`);
    const made = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', String(rate * 4), '-i', `${frames}/f%05d.jpg`, '-vf', 'scale=960:-2', '-c:v', 'libx264', '-preset', 'slow', '-crf', '28', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', out], { stdio: 'inherit' });
    console.log(made.status === 0 ? `${out}: ${n} pictures, ${rate} a game second, played four times as fast` : `ffmpeg failed; the pictures are in ${frames}`);
    if (made.status !== 0) code = 1;
  }
} catch (e) {
  console.error(e.message);
  code = 1;
} finally {
  await editor.evaluate('UnityEngine.Time.captureFramerate = 0; return 1;').catch(() => 0);
  if (await editor.playing().catch(() => false)) await editor.stopPlay().catch(() => 0);
  await editor.evaluate(`UnityEditor.SceneManagement.EditorSceneManager.OpenScene("${world}"); return 1;`).catch(() => 0);
}
process.exit(code);
