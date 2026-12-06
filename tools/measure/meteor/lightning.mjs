#!/usr/bin/env node
// The lightning charm (X24, docs/design/spells/lightning.md), checked in the open Editor's Play mode: the ship laid in open water with the raft 70 m off her beam. A bolt aimed 12 m off her beam: it gathers 3 s with the glow on her main mast's head, takes it, and her dry head catches at once; her mast mended and her patches cleared, the same with her main mast soaked: it bursts, its top metre blown off, no flame. Then this player swimming 45 m off her, a bolt on the water 5, 15 and 30 m off: knocked down, jolted with a charm let go, nothing. Then a bolt aimed 20 m off the raft: it finds her mast. Then the lightning charm off the home shelf: its ring the striking distance, gathered by closing the other hand and cast as it is let go once full (X28). With --film <folder>: films of each strike (mp4s and their frames) and stills.
import { mkdirSync, rmSync, readdirSync, copyFileSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/meteor/lightning.mjs [--film <folder>] [--only mast|water|raft|charm] [--size WxH]
    each check, then "lightning: as meant" or "lightning: NOT as meant"`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const option = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const [filmWidth, filmHeight] = option('--size', '1280x720').split('x').map(Number);
const filmTo = option('--film', null) ? path.resolve(option('--film', null)) : null;
const only = option('--only', null);
const doing = (part) => !only || only === part;

const r = async (code) => editor.text(await editor.evaluate(code, { timeoutSeconds: 120 }));
const pre = `var inv = System.Globalization.CultureInfo.InvariantCulture; var o = OwnRafts.Instance; var ship = o.ship; var sea = SeaInScene.Handed.InScene; var s = Sailor.Mine; var up = UnityEngine.Vector3.up; var m = Meteors.Here; var L = Lightnings.Here; var ps = PatchesShown.Instance;
Boat Raft() { foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.IsTheRaft && !b.Stowed) return b; return null; } var raft = Raft();
UnityEngine.Vector3 Focus() => (UnityEngine.Vector3)System.AppDomain.CurrentDomain.GetData("x24.focus");`;
const gameSeconds = async (n) => { const t = Number(await r('return GameClock.Time;')); await editor.until(`return GameClock.Time >= ${t + n}f;`, { seconds: n * 30 + 120, every: 300, what: `${n} s of play` }); };
const focus = (expr) => r(`${pre} System.AppDomain.CurrentDomain.SetData("x24.focus", (object)(${expr})); return 1;`);

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };

function startFilm(name, views) {
  if (!filmTo) return null;
  const dir = path.join(filmTo, `${name}-frames`);
  rmSync(dir, { recursive: true, force: true });
  for (const v of views) mkdirSync(path.join(dir, v.name), { recursive: true });
  const d = dir.replace(/\\/g, '/');
  const cams = views.map((v, i) => `var g${i} = new UnityEngine.GameObject("X24 ${v.name}"); var c${i} = g${i}.AddComponent<UnityEngine.Camera>(); c${i}.CopyFrom(UnityEngine.Camera.main); c${i}.fieldOfView = ${v.fov}f; c${i}.farClipPlane = 20000f; c${i}.targetTexture = new UnityEngine.RenderTexture(${filmWidth}, ${filmHeight}, 24); c${i}.enabled = false;`).join('\n');
  const place = views.map((v, i) => `{ ${v.place} g${i}.transform.SetPositionAndRotation(at, look); c${i}.Render(); UnityEngine.RenderTexture.active = c${i}.targetTexture; tex.ReadPixels(new UnityEngine.Rect(0, 0, ${filmWidth}, ${filmHeight}), 0, 0); tex.Apply(); System.IO.File.WriteAllBytes("${d}/${v.name}/f" + n.ToString("00000") + ".jpg", tex.EncodeToJPG(85)); }`).join('\n');
  return r(`${pre} var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (fm != null) fm.show = false; var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false;
${cams}
var tex = new UnityEngine.Texture2D(${filmWidth}, ${filmHeight}, UnityEngine.TextureFormat.RGB24, false);
System.AppDomain.CurrentDomain.SetData("x24.film", true); var shot = new System.Collections.Generic.List<int>(); System.AppDomain.CurrentDomain.SetData("x24.frames", shot);
System.Collections.IEnumerator Run() { UnityEngine.Time.captureFramerate = 30; int n = 0; for (int i = 0; i < 3000 && (bool)System.AppDomain.CurrentDomain.GetData("x24.film"); i++) { yield return new UnityEngine.WaitForEndOfFrame(); var focus = Focus(); UnityEngine.Vector3 at; UnityEngine.Quaternion look;
${place}
shot.Add(Lightnings.Instance != null ? Lightnings.Instance.Bolts.Count : 0); n++; } UnityEngine.RenderTexture.active = null; UnityEngine.Time.captureFramerate = 0; }
fm.StartCoroutine(Run()); return 1;`);
}

async function stopFilm(name, views) {
  if (!filmTo) return null;
  await r('System.AppDomain.CurrentDomain.SetData("x24.film", false); return 1;');
  await editor.seconds(1);
  await r('UnityEngine.Time.captureFramerate = 0; foreach (var c in UnityEngine.Object.FindObjectsByType<UnityEngine.Camera>(UnityEngine.FindObjectsSortMode.None)) if (c.name.StartsWith("X24 ")) UnityEngine.Object.Destroy(c.gameObject); return 1;');
  const made = [];
  made.bolts = (await r('return string.Join(" ", (System.Collections.Generic.List<int>)System.AppDomain.CurrentDomain.GetData("x24.frames"));')).split(' ').map(Number);
  for (const v of views) {
    const frames = path.join(filmTo, `${name}-frames`, v.name);
    const file = path.join(filmTo, `${name}-${v.name}.mp4`);
    const run = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '30', '-i', `${frames}/f%05d.jpg`, '-vf', 'scale=1280:-2', '-c:v', 'libx264', '-preset', 'slow', '-crf', '28', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', file], { stdio: 'inherit' });
    console.log(`     film ${file}: ${run.status === 0 ? `${readdirSync(frames).length} frames` : 'ffmpeg failed'}`);
    made.push(frames);
  }
  return made;
}

const still = (made, view, seconds, to) => {
  if (!made) return;
  const frames = made[view];
  const all = readdirSync(frames).sort();
  const first = made.bolts.findIndex((b) => b > made.bolts[0]);
  const at = (first < 0 ? 0 : first) + Math.round(seconds * 30);
  const f = all[Math.min(Math.max(0, at), all.length - 1)];
  copyFileSync(path.join(frames, f), to);
  console.log(`     still ${to} (${seconds.toFixed(2)} s from the bolt, frame ${at})`);
};

async function strike(name, views, cast, after = 6) {
  const before = Number(await r(`${pre} return L.Bolts.Count.ToString();`));
  const film = filmTo ? startFilm(name, views) : null;
  if (film) await film;
  await editor.seconds(0.3);
  await r(`${pre} ${cast} return 1;`);
  await gameSeconds(1.5);
  const showing = await r(`${pre} var t = L.Showing; return L.Gathers + " " + (t.HasValue ? t.Value.Kind + " " + t.Value.Part + " " + t.Value.Top.ToString("0.0", inv) : "water");`);
  await editor.until(`return Lightnings.Instance.Bolts.Count > ${before};`, { seconds: 120, every: 200, what: 'the bolt' });
  const bolt = await r(`${pre} var b = L.LastBolt; var f = L.LastFoot; return b.On + " " + b.Part + " " + b.Top.ToString("0.00", inv) + " " + f.x.ToString("0.0", inv) + " " + f.y.ToString("0.0", inv) + " " + f.z.ToString("0.0", inv) + " " + L.LastHarm.Replace(' ', '_');`);
  await gameSeconds(after);
  const frames = await stopFilm(name, views);
  return { showing, bolt: bolt.split(' '), frames };
}

try {
  await take('lightning');
  if (filmTo) mkdirSync(path.join(filmTo, 'stills'), { recursive: true });
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && OwnRafts.Instance != null && SeaInScene.Handed.InScene != null' });
  await editor.gizmos(false);
  await r('SkyInScene.Handed.InScene.SetHour(13f); var sea = SeaInScene.Handed.InScene; var w = sea.weather; w.windStrength = 1.5f; sea.weather = w; return 1;');
  await editor.seconds(3);
  await r(`${pre} ship.gameObject.SetActive(true); o.ShipForMe(); return 1;`);
  await editor.seconds(2);
  const laid = await r(`${pre} ship.Afloat.HeldBy = null; ship.Afloat.ShowTie(null, 0f); raft.Afloat.HeldBy = null; raft.Afloat.ShowTie(null, 0f);
var across = raft.transform.right; across.y = 0f; across.Normalize(); var at = raft.transform.position + across * 150f; at.y = sea.level;
var turned = UnityEngine.Quaternion.LookRotation(new UnityEngine.Vector3(across.z, 0f, -across.x), up); at = ship.Afloat.Floating(SeaInScene.Handed, at); turned = ship.Afloat.Level(SeaInScene.Handed, at, turned); Castaway.Instance.Place(ship, at, turned); ship.Afloat.Stir();
var beyond = -ship.transform.right; beyond.y = 0f; beyond.Normalize(); var ra = at + beyond * 70f; ra = raft.Afloat.Floating(SeaInScene.Handed, ra); Castaway.Instance.Place(raft, ra, raft.Afloat.Level(SeaInScene.Handed, ra, raft.transform.rotation)); raft.Afloat.Stir();
s.Board(ship, ship.transform.TransformPoint(ShipPlan.Helm + new UnityEngine.Vector3(0.6f, 0f, 0f)));
return string.Format(inv, "the ship at ({0:0}, {1:0}), the raft 70 m off her port beam at ({2:0}, {3:0})", at.x, at.z, ra.x, ra.z);`);
  console.log(`     ${laid}`);
  await editor.seconds(4);
  const mastViews = [
    { name: 'deck', fov: 60, place: 'var head = LightningTargets.HeadOf(ship, 0); at = ship.transform.TransformPoint(new UnityEngine.Vector3(-3.5f, ShipPlan.MainDeck + 1.7f, ShipPlan.MainMast.z - 7f)); look = UnityEngine.Quaternion.LookRotation(head - up * 3f - at, up);' },
    { name: 'side', fov: 45, place: 'var head = LightningTargets.HeadOf(ship, 0); var side = ship.transform.right; side.y = 0f; side.Normalize(); at = head - up * 9f + side * 55f + ship.transform.forward * 8f; look = UnityEngine.Quaternion.LookRotation(head - up * 7f - at, up);' },
  ];
  await focus('ship.transform.position');
  if (doing('mast')) {
  const aimBeam = 'var aim = ship.transform.TransformPoint(new UnityEngine.Vector3(12f, 0f, ShipPlan.MainMast.z + 4f)); L.Cast(ship.transform.position - ship.transform.right * 120f, new UnityEngine.Vector3(aim.x, 0f, aim.z));';
  const dry = await strike('mast-dry', mastViews, aimBeam, 25);
  const dryFire = await r(`${pre} var mast = MastLightning.MastSkin(ps.Set, 0); int top = 0; for (int c = 0; c < mast.cols; c++) for (int k = 1; k <= 3; k++) if (ps.Set.Burning(mast.At(c, mast.rows - k))) top++; return ps.Set.CountOf(ps.Set.Burning, mast) + " " + top + " " + ps.Set.CountOf(ps.Set.Broken) + " " + ship.SailOf(0).Split + " " + ps.Burning;`);
  const [dBurn, dTop, dBroken, dSplit, dAll] = dryFire.split(' ');
  console.log(`     the dry mast: during the gathering ${dry.showing}; struck ${dry.bolt.slice(0, 6).join(' ')}; 25 s on ${dBurn} of its patches burning (${dTop} in its top three rows), ${dAll} on the ship, ${dBroken} burst, its sail split ${dSplit}`);
  check(dry.showing.startsWith('1 Mast 0'), `while it gathers the glow is on her main mast's head (${dry.showing})`);
  check(dry.bolt[0] === 'Mast' && dry.bolt[1] === '0', `a bolt aimed 12 m off her beam takes her main mast (${dry.bolt[0]} ${dry.bolt[1]}, ${dry.bolt[2]} m over the sea)`);
  check(Number(dTop) > 0 && Number(dBroken) === 0 && dSplit === 'True', `dry, her head catches and burns, nothing bursts, its sail split (${dTop} burning at the head, ${dBroken} burst)`);
  if (dry.frames) {
    const sh = path.join(filmTo, 'stills');
    for (const [f, k] of [[0, 'deck'], [1, 'side']]) {
      still(dry.frames, f, -1.5, path.join(sh, `mast-dry-${k}-gathering.jpg`));
      still(dry.frames, f, 0.07, path.join(sh, `mast-dry-${k}-bolt.jpg`));
      still(dry.frames, f, 5, path.join(sh, `mast-dry-${k}-afire-5s.jpg`));
      still(dry.frames, f, 25, path.join(sh, `mast-dry-${k}-afire-25s.jpg`));
    }
  }

  await r(`${pre} ps.DouseAll(); PatchPack.Clear(ps.Set); ship.SailOf(0).MendMast(); var mast = MastLightning.MastSkin(ps.Set, 0); for (int i = mast.first; i < mast.End; i++) ps.Set.Wet(i, Wetness.Soaked); return 1;`);
  await editor.seconds(2);
  const wet = await strike('mast-soaked', mastViews, aimBeam, 20);
  const wetFire = await r(`${pre} var mast = MastLightning.MastSkin(ps.Set, 0); int top = 0; for (int c = 0; c < mast.cols; c++) for (int k = 1; k <= 4; k++) if (ps.Set.Broken(mast.At(c, mast.rows - k))) top++; var mk = L.LastMark; return ps.Set.CountOf(ps.Set.Burning, mast) + " " + top + " " + (4 * mast.cols) + " " + mk.broken + " " + mk.soaked + " " + ship.SailOf(0).Split;`);
  const [wBurn, wTop, wTopAll, wBroken, wSoaked, wSplit] = wetFire.split(' ');
  console.log(`     the soaked mast: struck ${wet.bolt.slice(0, 6).join(' ')}; ${wBroken} patches burst, ${wTop} of the ${wTopAll} in its top metre; 20 s on ${wBurn} burning; its sail split ${wSplit}`);
  check(wet.bolt[0] === 'Mast' && wet.bolt[1] === '0', 'the same bolt on her soaked main mast takes it');
  check(wSoaked === 'True' && wTop === wTopAll && Number(wBurn) === 0, `soaked, it bursts: its top metre blown off all round (${wTop} of ${wTopAll}), no flame (${wBurn} burning 20 s on)`);
  if (wet.frames) {
    const sh = path.join(filmTo, 'stills');
    for (const [f, k] of [[0, 'deck'], [1, 'side']]) {
      still(wet.frames, f, -1.5, path.join(sh, `mast-soaked-${k}-gathering.jpg`));
      still(wet.frames, f, 0.07, path.join(sh, `mast-soaked-${k}-bolt.jpg`));
      still(wet.frames, f, 1, path.join(sh, `mast-soaked-${k}-burst.jpg`));
      still(wet.frames, f, 15, path.join(sh, `mast-soaked-${k}-after-15s.jpg`));
    }
  }

  }
  await r(`${pre} ps.DouseAll(); PatchPack.Clear(ps.Set); ship.SailOf(0).MendMast(); return 1;`);
  if (doing('water')) {
  const swim = [];
  for (const d of [5, 15, 30]) {
    await r(`${pre} s.Shock.Up(); var side = ship.transform.right; side.y = 0f; side.Normalize(); var p = ship.transform.position + side * 45f; p.y = sea.level - 1.5f; s.Strand(p, UnityEngine.Quaternion.LookRotation(side).eulerAngles.y); System.AppDomain.CurrentDomain.SetData("x24.focus", (object)new UnityEngine.Vector3(p.x, sea.level, p.z)); return 1;`);
    await editor.seconds(3);
    await r(`${pre} var side = ship.transform.right; side.y = 0f; side.Normalize(); s.TestLook(() => Focus() + side * ${d}f); s.TestHands(false, true); return 1;`);
    await editor.seconds(0.5);
    await r(`${pre} SpellCharm.InHand(1, "lightning"); return 1;`);
    await editor.seconds(1.5);
    const before = await r(`${pre} return (CharmHands.Held(1) != null).ToString();`);
    check(before === 'True', `swimming, the charm held before the bolt (${before})`);
    const views = [
      { name: 'near', fov: 55, place: `var side = ship.transform.right; side.y = 0f; side.Normalize(); var along = ship.transform.forward; at = focus - along * 18f - side * 4f + up * 5f; look = UnityEngine.Quaternion.LookRotation(focus + side * ${d / 2}f - at, up);` },
      { name: 'eyes', fov: 60, place: 'at = UnityEngine.Camera.main.transform.position; look = UnityEngine.Camera.main.transform.rotation;' },
    ];
    const res = await strike(`water-${d}m`, views, `var side = ship.transform.right; side.y = 0f; side.Normalize(); var aim = Focus() + side * ${d}f; L.Cast(ship.transform.position, aim);`, 3);
    const felt = await r(`${pre} var sw = s.transform.position; var f = L.LastFoot; return new UnityEngine.Vector2(sw.x - f.x, sw.z - f.z).magnitude.ToString("0.0", inv) + " " + s.Shock.Down + " " + s.Shock.Jolts + " " + (CharmHands.Held(1) != null) + " " + s.Swimming + " " + (WashUp.Instance != null && WashUp.Instance.Washing);`);
    const [away, down, jolts, holding, swimming, washing] = felt.split(' ');
    swim.push({ d, away, down, jolts: Number(jolts), holding, swimming, washing, harm: res.bolt.slice(6).join(' ').replace(/_/g, ' ') });
    console.log(`     a swimmer ${away} m from a bolt on the water (${res.bolt[0]}): knocked down ${down}, jolts so far ${jolts}, still holding the charm ${holding}, swimming ${swimming}, washing up ${washing}; ${swim[swim.length - 1].harm}`);
    if (res.frames) {
      const sh = path.join(filmTo, 'stills');
      still(res.frames, 0, -1.5, path.join(sh, `water-${d}m-gathering.jpg`));
      still(res.frames, 0, 0.07, path.join(sh, `water-${d}m-bolt.jpg`));
      still(res.frames, 1, 0.1, path.join(sh, `water-${d}m-eyes-flash.jpg`));
    }
    await r(`${pre} s.TestHands(false, false); s.TestLook(() => null); var held = CharmHands.Held(1) as SpellCharm; if (held != null) UnityEngine.Object.Destroy(held.gameObject); return 1;`);
  }
  const [s5, s15, s30] = swim;
  check(s5.down === 'True' && s5.holding === 'False' && s5.washing === 'False', `5 m off: knocked down, the charm let go, no wash-up with the ship 45 m off (${s5.harm})`);
  check(s15.down === 'False' && s15.jolts > s5.jolts && s15.holding === 'False', `15 m off: jolted, its hands open, the charm let go (${s15.harm})`);
  check(s30.down === 'False' && s30.jolts === s15.jolts && s30.holding === 'True', `30 m off: not felt, the charm still held (${s30.harm})`);
  await r(`${pre} s.Shock.Up(); s.Board(ship, ship.transform.TransformPoint(ShipPlan.Helm + new UnityEngine.Vector3(0.6f, 0f, 0f))); return 1;`);
  await editor.seconds(2);

  }
  await focus('raft.transform.position');
  if (doing('raft')) {
  const raftViews = [{ name: 'side', fov: 50, place: 'var r0 = Raft(); var along = r0.transform.forward; along.y = 0f; along.Normalize(); var across = new UnityEngine.Vector3(along.z, 0f, -along.x); at = r0.transform.position + across * 45f + along * 10f + up * 8f; look = UnityEngine.Quaternion.LookRotation(r0.transform.position + up * 3f + along * 6f - at, up);' }];
  const near = await strike('raft', raftViews, 'var along = raft.transform.forward; along.y = 0f; along.Normalize(); var aim = raft.transform.position + along * 20f; L.Cast(ship.transform.position, new UnityEngine.Vector3(aim.x, 0f, aim.z));', 4);
  const raftId = await r(`${pre} return raft.GetInstanceID() + " " + raft.SailOf(0).Split;`);
  console.log(`     a bolt aimed 20 m off the raft: during the gathering ${near.showing}; struck ${near.bolt.slice(0, 6).join(' ')}; the raft's sail split ${raftId.split(' ')[1]}`);
  check(near.bolt[0] === 'Mast' && near.showing.includes('Mast'), `aimed 20 m off the raft, it finds her mast (${near.bolt[0]}, ${near.bolt[2]} m over the sea)`);
  if (near.frames) {
    const sh = path.join(filmTo, 'stills');
    still(near.frames, 0, -1.5, path.join(sh, 'raft-gathering.jpg'));
    still(near.frames, 0, 0.07, path.join(sh, 'raft-bolt.jpg'));
  }

  }
  if (doing('charm')) {
  await r(`${pre} var h = CharmHands.Instance; var shelf = h.Home; var at = shelf.transform.TransformPoint(new UnityEngine.Vector3(0f, 0f, -1.1f)); s.Strand(at + up * 0.3f, shelf.transform.eulerAngles.y); return 1;`);
  await editor.seconds(3);
  await r(`${pre} var shelf = CharmHands.Instance.Home; var p = shelf.SlotAt(2); s.TestLook(() => p); s.TestHands(false, true); return 1;`);
  await editor.seconds(1.5);
  const held = await r(`${pre} var c = CharmHands.Held(1); return c != null ? c.Kind : "nothing";`);
  check(held === 'lightning', `the lightning's peg gives a lightning charm (${held})`);
  await r(`${pre} var shelf = CharmHands.Instance.Home; var aim = shelf.transform.position + shelf.transform.right * 70f + shelf.transform.forward * 8f; s.TestLook(() => new UnityEngine.Vector3(aim.x, 0f, aim.z)); s.TestHands(false, true); return 1;`);
  await editor.seconds(2);
  const aiming = await r(`${pre} var c = CharmHands.Held(1) as SpellCharm; if (c == null) return "nothing held"; return c.Aiming + " " + (c.AimAt - UnityEngine.Camera.main.transform.position).magnitude.ToString("0", inv);`);
  if (filmTo) await editor.capture(path.join(filmTo, 'stills', 'lightning-charm-aim-ring.png'));
  const gathered = Number(await r(`${pre} return L.Gathered.ToString();`));
  await r(`${pre} var c = CharmHands.Held(1) as SpellCharm; float t0 = GameClock.Time; s.TestHands(true, true); UnityEngine.Events.UnityAction hook = null; hook = () => { if ((c != null && c.Stage == CharmCasting.Stage.Full) || GameClock.Time - t0 > CharmCasting.GatherSeconds + 1f) { s.TestHands(false, true); UnityEngine.Application.onBeforeRender -= hook; } }; UnityEngine.Application.onBeforeRender += hook; return 1;`);
  await editor.seconds(2.5);
  const after = await r(`${pre} var c = SpellCharm.Last; return c.Casts + " " + L.Gathered;`);
  const [casts, nowGathered] = after.split(' ').map(Number);
  check(aiming.startsWith('True') && casts === 1 && nowGathered === gathered + 1, `held, its pale ring the striking distance on the sea (aiming, metres off: ${aiming}); closing the other hand gathers and letting it go once full casts it: ${casts} cast, ${nowGathered - gathered} gathering`);
  await gameSeconds(4);
  await r(`${pre} s.TestHands(false, false); s.TestLook(() => null); return 1;`);
  }
  const errors = (await editor.gameErrors()).ours.filter((e) => /Lightning|Charm|Meteor|Patch|NullReference|Shock/.test(e));
  check(errors.length === 0, `no errors from the lightning${errors.length ? `: ${errors[0]}` : ''}`);
} catch (e) { editor.fail(e); }
finally {
  await editor.evaluate('System.AppDomain.CurrentDomain.SetData("x24.film", false); UnityEngine.Time.captureFramerate = 0; return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
}
console.log(`lightning: ${ok ? 'as meant' : 'NOT as meant'}`);
process.exit(ok ? 0 : 1);
