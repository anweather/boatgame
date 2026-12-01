#!/usr/bin/env node
// The looks of a broken hull patch (B375) in the open Editor's Play mode: the ship laid still in open water with a few starboard hull patches broken together across her waterline and one alone above it, drawn by each look of the switch (PatchesShown.HoleLook, 0 as before), each pictured from alongside at 5 m and at 30 m and from her deck, a short film of the sea coming in for each look that has one, and a contact sheet naming each look.
import { mkdirSync, rmSync, readdirSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/boats/hull-holes.mjs <folder> [--looks 0,1,2,3,4] [--film-seconds 4]
    pictures of each look into <folder>, then <folder>/contact-sheet.jpg`;
const args = process.argv.slice(2);
if (!args[0] || args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(args[0] ? 0 : 1); }
const option = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const folder = path.resolve(args[0]);
const looks = option('--looks', '0,1,2,3,4').split(',').map(Number);
const filmSeconds = Number(option('--film-seconds', '4'));
const names = { 0: 'as before', 1: 'torn', 2: 'punched', 3: 'split', 4: 'pieces' };

const r = async (code) => editor.text(await editor.evaluate(code, { timeoutSeconds: 180 }));
const pre = `var inv = System.Globalization.CultureInfo.InvariantCulture; var o = OwnRafts.Instance; var ship = o.ship; var sea = Sea.Instance; var up = UnityEngine.Vector3.up; var ps = ship.GetComponent<PatchesShown>(); var d = System.AppDomain.CurrentDomain;
UnityEngine.Vector3 Hole() => ship.transform.TransformPoint((UnityEngine.Vector3)d.GetData("b375.hole")); UnityEngine.Vector3 Out() => ship.transform.right;`;

const views = {
  near: 'var h = Hole(); at = h + Out() * 5f + up * 0.8f; look = UnityEngine.Quaternion.LookRotation(h - at, up); fov = 50f;',
  far: 'var h = Hole(); at = h + Out() * 30f + up * 4f - ship.transform.forward * 4f; look = UnityEngine.Quaternion.LookRotation(h + up * 1.5f - at, up); fov = 40f;',
  deck: 'var h = ship.transform.TransformPoint((UnityEngine.Vector3)d.GetData("b375.lone")); at = ship.transform.TransformPoint(new UnityEngine.Vector3(ship.design.beam * 0.5f + 1.3f, ShipPlan.MainDeck + 1.4f, ((UnityEngine.Vector3)d.GetData("b375.lone")).z + 1.6f)); look = UnityEngine.Quaternion.LookRotation(h - at, up); fov = 50f;',
};

const shoot = (view, file) => r(`${pre} var g = new UnityEngine.GameObject("B375 camera"); var c = g.AddComponent<UnityEngine.Camera>(); c.CopyFrom(UnityEngine.Camera.main); c.farClipPlane = 20000f; var rt = new UnityEngine.RenderTexture(1280, 720, 24); c.targetTexture = rt; UnityEngine.Vector3 at; UnityEngine.Quaternion look; float fov;
${views[view]} c.fieldOfView = fov; g.transform.SetPositionAndRotation(at, look); c.Render(); UnityEngine.RenderTexture.active = rt; var tex = new UnityEngine.Texture2D(1280, 720, UnityEngine.TextureFormat.RGB24, false); tex.ReadPixels(new UnityEngine.Rect(0, 0, 1280, 720), 0, 0); tex.Apply(); System.IO.File.WriteAllBytes("${file.replace(/\\/g, '/')}", tex.EncodeToJPG(88)); UnityEngine.RenderTexture.active = null; c.targetTexture = null; UnityEngine.Object.Destroy(rt); UnityEngine.Object.Destroy(g); return 1;`);

async function film(look) {
  const dir = path.join(folder, `look${look}-spurt-frames`);
  rmSync(dir, { recursive: true, force: true });
  mkdirSync(dir, { recursive: true });
  const frames = Math.round(filmSeconds * 30);
  await r(`${pre} var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); var g = new UnityEngine.GameObject("B375 film"); var c = g.AddComponent<UnityEngine.Camera>(); c.CopyFrom(UnityEngine.Camera.main); c.enabled = false; c.farClipPlane = 20000f; c.targetTexture = new UnityEngine.RenderTexture(960, 540, 24); var tex = new UnityEngine.Texture2D(960, 540, UnityEngine.TextureFormat.RGB24, false); d.SetData("b375.filmed", 0);
System.Collections.IEnumerator Run() { UnityEngine.Time.captureFramerate = 30; for (int n = 0; n < ${frames}; n++) { yield return new UnityEngine.WaitForEndOfFrame(); var h = Hole(); var at = h + Out() * 3.2f + up * 0.9f - ship.transform.forward * 0.6f; c.fieldOfView = 45f; g.transform.SetPositionAndRotation(at, UnityEngine.Quaternion.LookRotation(h - up * 0.1f - at, up)); c.Render(); UnityEngine.RenderTexture.active = c.targetTexture; tex.ReadPixels(new UnityEngine.Rect(0, 0, 960, 540), 0, 0); tex.Apply(); System.IO.File.WriteAllBytes("${dir.replace(/\\/g, '/')}/f" + n.ToString("00000") + ".jpg", tex.EncodeToJPG(85)); d.SetData("b375.filmed", n + 1); } UnityEngine.RenderTexture.active = null; UnityEngine.Time.captureFramerate = 0; UnityEngine.Object.Destroy(g); }
fm.StartCoroutine(Run()); return 1;`);
  await editor.until(`return (int)System.AppDomain.CurrentDomain.GetData("b375.filmed") >= ${frames};`, { seconds: 600, every: 500, what: `the film of look ${look}` });
  const file = path.join(folder, `look${look}-${names[look].replace(/ /g, '-')}-spurt.mp4`);
  const run = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '30', '-i', `${dir}/f%05d.jpg`, '-c:v', 'libx264', '-preset', 'slow', '-crf', '28', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', file], { stdio: 'inherit' });
  console.log(`     film ${file}: ${run.status === 0 ? `${readdirSync(dir).length} frames` : 'ffmpeg failed'}`);
  rmSync(dir, { recursive: true, force: true });
}

function sheet() {
  const py = `
import sys, os
from PIL import Image, ImageDraw, ImageFont
folder, looks = sys.argv[1], sys.argv[2].split(',')
names = {${Object.entries(names).map(([k, v]) => `'${k}': '${v}'`).join(', ')}}
w, h, label = 480, 270, 150
out = Image.new('RGB', (label + 3 * w, len(looks) * h + 30), (24, 24, 24))
d = ImageDraw.Draw(out)
try: font = ImageFont.truetype('/System/Library/Fonts/Helvetica.ttc', 26); small = ImageFont.truetype('/System/Library/Fonts/Helvetica.ttc', 18)
except Exception: font = small = ImageFont.load_default()
for c, v in enumerate(['alongside 5 m', 'alongside 30 m', 'from the deck, leaning out (lone hole)']): d.text((label + c * w + 10, 5), v, fill=(220, 220, 220), font=small)
for r, l in enumerate(looks):
    d.text((12, 30 + r * h + h // 2 - 30), l + ': ' + names[l], fill=(240, 240, 240), font=font)
    for c, v in enumerate(['near', 'far', 'deck']):
        p = os.path.join(folder, 'look%s-%s.jpg' % (l, v))
        if os.path.exists(p): out.paste(Image.open(p).resize((w, h)), (label + c * w, 30 + r * h))
out.save(os.path.join(folder, 'contact-sheet.jpg'), quality=85)
`;
  spawnSync('python3', ['-I', '-c', py, folder, looks.join(',')], { stdio: 'inherit' });
  console.log(`     sheet ${path.join(folder, 'contact-sheet.jpg')}`);
}

try {
  await take('hull-holes');
  mkdirSync(folder, { recursive: true });
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sky.Instance != null && OwnRafts.Instance != null && Sea.Instance != null' });
  await editor.gizmos(false);
  await r('Sky.Instance.SetHour(14f); var sea = Sea.Instance; var w = sea.weather; w.windStrength = 2f; w.windToward = new UnityEngine.Vector2(1f, 0f); sea.weather = w; var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (fm != null) fm.show = false; var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false; return 1;');
  await editor.seconds(2);
  await r(`${pre} ship.gameObject.SetActive(true); o.ShipForMe(); return 1;`);
  await editor.seconds(3);
  const laid = await r(`${pre} ship.HeldBy = null; ship.ShowTie(null, 0f); var at = ship.transform.position + ship.transform.forward * 120f; at.y = sea.level; var sun = UnityEngine.RenderSettings.sun != null ? -UnityEngine.RenderSettings.sun.transform.forward : UnityEngine.Vector3.right; var flat = new UnityEngine.Vector3(sun.x, 0f, sun.z).normalized; var turned = UnityEngine.Quaternion.LookRotation(UnityEngine.Vector3.Cross(flat, up), up); at = ship.Floating(sea, at); turned = ship.Level(sea, at, turned); Castaway.Instance.Place(ship, at, turned); ship.Stir(); ship.Body.linearVelocity = UnityEngine.Vector3.zero; ship.Body.angularVelocity = UnityEngine.Vector3.zero; Sailor.Mine.Board(ship, ship.transform.TransformPoint(new UnityEngine.Vector3(0f, ShipPlan.MainDeck, -6f))); return string.Format(inv, "({0:0.0}, {1:0.0}), her starboard toward the sun", at.x, at.z);`);
  console.log(`     the ship laid at ${laid}`);
  await editor.seconds(5);
  const broke = await r(`${pre} PatchPack.Clear(ps.Set); ship.Bilge.Empty(); var mid = ship.transform.position; var wl = ship.transform.InverseTransformPoint(new UnityEngine.Vector3(mid.x, sea.HeightAt(mid), mid.z)).y; var set = ps.Set;
Patches.Skin side = null; foreach (var sk in set.Skins) if (BoatPatches.RoleOf(sk).part == BoatPatches.Part.Hull && sk.name.EndsWith(BoatPatches.StarboardSide)) side = sk;
int Nearest(UnityEngine.Vector3 want) { int best = -1; float bd = float.MaxValue; for (int i = side.first; i < side.End; i++) { var q = set.PlaceOf(i); float dd = (q.y - want.y) * (q.y - want.y) + (q.z - want.z) * (q.z - want.z); if (dd < bd) { bd = dd; best = i; } } return best; }
int c0 = Nearest(new UnityEngine.Vector3(5f, wl + 0.2f, 1.5f)); var (col, row) = set.SpotOf(c0); int n = 0;
foreach (var (dc, dr) in new[] { (0, 0), (1, 0), (-1, 0), (0, 1), (1, 1), (2, 1), (0, -1), (-1, 1) }) { int j = side.At(col + dc, row + dr); if (j >= 0 && set.Break(j)) n++; }
int lone = Nearest(new UnityEngine.Vector3(5f, wl + 0.9f, -4f)); if (set.Break(lone)) n++;
d.SetData("b375.hole", set.PlaceOf(c0)); d.SetData("b375.lone", set.PlaceOf(lone)); return string.Format(inv, "{0} patches broken, the cluster's middle at ({1:0.00}, {2:0.00}, {3:0.00}) with her waterline at {4:0.00}, the lone one at ({5:0.00}, {6:0.00}, {7:0.00}), each {8:0.00} m", n, set.PlaceOf(c0).x, set.PlaceOf(c0).y, set.PlaceOf(c0).z, wl, set.PlaceOf(lone).x, set.PlaceOf(lone).y, set.PlaceOf(lone).z, set.SizeOf(c0));`);
  console.log(`     ${broke}`);
  for (const look of looks) {
    await r(`${pre} PatchesShown.HoleLook = ${look}; ship.Bilge.Empty(); return 1;`);
    await editor.seconds(3);
    const leak = await r(`${pre} return string.Format(inv, "{0} holes, {1} leaking, {2:0.00} L/s", ps.Holes, ps.Leaks, ps.LeakLitres);`);
    for (const v of Object.keys(views)) await shoot(v, path.join(folder, `look${look}-${v}.jpg`));
    console.log(`     look ${look} (${names[look]}): pictured; ${leak}`);
    if (look > 0 && filmSeconds > 0) await film(look);
  }
  await r('PatchesShown.HoleLook = 0; return 1;');
  sheet();
  console.log('hull holes: pictured');
} catch (e) {
  editor.fail(e);
}
