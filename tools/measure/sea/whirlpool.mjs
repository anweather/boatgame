#!/usr/bin/env node
// A raft caught at a whirlpool's rim and pulling free (B162), filmed in Play mode in the open Editor: the whirlpool nearest the dock, a minute before its strongest; the raft laid off its middle with its sail furled and let drift, then the sail set and steered down the wind away from it; its distance from the middle each second, and an MP4 from a camera kept beyond it, looking past it toward the middle.
import { mkdirSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/sea/whirlpool.mjs <folder> [--off 120] [--drift 20] [--seconds 120] [--wind 2.5] [--fps 30] [--every 2] [--speed 2] [--distance 45] [--pitch 22]
  the raft laid --off metres south of the nearest whirlpool's middle, drifting --drift s with its sail furled, then sailed down a --wind level wind away;
  <folder>/whirlpool.mp4 played --speed times as fast as the game, its frames and track.txt (seconds, metres from the middle, the sail set)`;
const args = process.argv.slice(2);
if (!args[0] || args[0] === '--help' || args[0] === '-h') { console.log(usage); process.exit(args[0] ? 0 : 1); }
const flag = (name, fallback) => { const i = args.indexOf(name); return i >= 0 ? Number(args[i + 1]) : fallback; };
const out = path.resolve(args[0]);
const off = flag('--off', 120), drift = flag('--drift', 20), seconds = flag('--seconds', 120), wind = flag('--wind', 2.5);
const fps = flag('--fps', 30), every = flag('--every', 2), speed = flag('--speed', 2), distance = flag('--distance', 45), pitch = flag('--pitch', 22);
const frames = path.join(out, 'frames');
rmSync(frames, { recursive: true, force: true });
mkdirSync(frames, { recursive: true });
const dir = frames.replace(/\\/g, '/');
const count = Math.round((seconds * fps) / every);
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

const pre = `var inv = System.Globalization.CultureInfo.InvariantCulture; var sea = SeaInScene.Handed.InScene; var seed = sea.seed;
Boat Raft() { foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.IsTheRaft && !b.Stowed) return b; return null; }
Whirlpool Nearest() { var dock = IslandPlan.Home(seed).DockHead; var l = new System.Collections.Generic.List<Whirlpool>(); Whirlpools.Near(seed, dock, 25000f, l); Whirlpool best = null; foreach (var w in l) if (best == null || World.Distance(dock, w.centre) < World.Distance(dock, best.centre)) best = w; return best; }`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));

try {
  await take('whirlpool.mjs');
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && SeaInScene.Handed.InScene != null && Sailor.Mine != null && UnityEngine.Time.time > 4f' });
  const placed = await ev(`var pool = Nearest(); double peak = pool.NextPeak(GameClock.World + 600.0);
var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (fm != null) fm.show = false;
var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false;
var w = ViewWeather.Fair(${wind}f, 0.4f); w.windToward = new UnityEngine.Vector2(pool.turning, 0f);
FrameMeter.Set(new BenchView { name = "whirlpool", clock = peak - 90.0, hour = 15.5f, aboard = true, weather = w });
return string.Format(inv, "{0:0.0} {1:0.0} {2} {3:0}", pool.centre.x, pool.centre.y, pool.turning, peak);`);
  const [cx, cz, turning] = placed.split(' ').map(Number);
  console.log(`the whirlpool nearest the dock: (${cx}, ${cz}), turning ${turning > 0 ? 'one way' : 'the other'}; ${placed}`);
  await wait(3000);
  await ev(`var r = Raft(); var h = UnityEngine.Object.FindFirstObjectByType<Helm>(); h.Aboard(false);
var at = new UnityEngine.Vector3(${cx}f, 0f, ${cz - off}f); var rb = r.GetComponent<UnityEngine.Rigidbody>();
Castaway.Instance.Place(r, r.Afloat.Floating(SeaInScene.Handed, at), UnityEngine.Quaternion.LookRotation(new UnityEngine.Vector3(${turning}f, 0f, 0f), UnityEngine.Vector3.up)); r.Afloat.LayOnSeaAgain(); r.Afloat.MakeFast(null, 0f); r.Anchor.Stow();
if (r.Rig.MastBroken) r.Rig.StepMast(); if (r.Rig.Cloth != SailCloth.Woven) r.Rig.Fit(SailCloth.Woven); r.Sail.set = 0f; return 1;`);
  await wait(2000);
  await ev('var r = Raft(); Sailor.Mine.Board(r, r.transform.position); Sailor.Mine.TestTake(Grip.Tiller, UnityEngine.Vector2.zero); r.Sail.set = 0f; return 1;');
  await wait(2000);
  await ev(`var follow = UnityEngine.Object.FindFirstObjectByType<BoatCamera>(); if (follow != null) follow.enabled = false; var cam = UnityEngine.Camera.main;
var fmr = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); var p = Probe.Instance; var track = new System.Text.StringBuilder();
var centre = new UnityEngine.Vector3(${cx}f, 0f, ${cz}f); var mark = centre + new UnityEngine.Vector3(${turning * 900}f, 0f, -500f);
void Aim()
{
    var q = Raft().transform.position; var away = q - centre; away.y = 0f; away = away.sqrMagnitude > 1f ? away.normalized : UnityEngine.Vector3.back;
    var look = UnityEngine.Vector3.Lerp(q, centre, 0.35f);
    var eye = q + away * ${distance}f + UnityEngine.Vector3.up * ${distance}f * UnityEngine.Mathf.Tan(${pitch}f * UnityEngine.Mathf.Deg2Rad);
    cam.transform.SetPositionAndRotation(eye, UnityEngine.Quaternion.LookRotation(look - eye, UnityEngine.Vector3.up));
}
System.Collections.IEnumerator Run()
{
    UnityEngine.Time.captureFramerate = ${fps};
    for (int i = 0; i < ${count}; i++)
    {
        for (int k = 1; k < ${every}; k++) { Aim(); yield return null; }
        Aim();
        yield return new UnityEngine.WaitForEndOfFrame();
        var r = Raft();
        float t = i * ${every}f / ${fps}f;
        if (i == ${Math.round((drift * fps) / every)}) { r.Sail.set = 1f; p.Begin("B162 pulling free", mark - r.transform.position, r); p.SteerTo(mark); }
        if (i % ${Math.max(1, Math.round(fps / every))} == 0) { var q = r.transform.position; track.AppendLine(string.Format(inv, "{0:0} {1:0.0} {2:0.0}", t, new UnityEngine.Vector2(q.x - centre.x, q.z - centre.z).magnitude, r.Sail.set)); }
        var tex = UnityEngine.ScreenCapture.CaptureScreenshotAsTexture();
        System.IO.File.WriteAllBytes("${dir}/f" + i.ToString("00000") + ".jpg", tex.EncodeToJPG(90));
        UnityEngine.Object.Destroy(tex);
    }
    UnityEngine.Time.captureFramerate = 0;
    p.SteerTo(null);
    if (follow != null) follow.enabled = true;
    System.IO.File.WriteAllText("${dir}/track.txt", track.ToString());
}
fmr.StartCoroutine(Run()); return 1;`);
  await editor.until(`return System.IO.File.Exists("${dir}/track.txt");`, { seconds: count * 10 + 300, every: 2000, what: 'the film' });
  const track = editor.text(await editor.evaluate(`return System.IO.File.ReadAllText("${dir}/track.txt");`));
  writeFileSync(path.join(out, 'track.txt'), track);
  const rows = track.trim().split('\n').map((l) => l.split(' ').map(Number));
  const nearest = Math.min(...rows.map((r) => r[1])), last = rows[rows.length - 1][1];
  console.log(`laid ${off} m off; nearest the middle ${nearest} m; ${last} m off at the end: ${last >= 260 ? 'clear' : last < 56 ? 'drawn in' : 'still in its reach'}`);
  await editor.stopPlay();
} catch (e) { editor.fail(e); }

const film = path.join(out, 'whirlpool.mp4');
const made = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', String((fps / every) * speed), '-i', `${frames}/f%05d.jpg`, '-vf', 'scale=1280:-2', '-c:v', 'libx264', '-preset', 'slow', '-crf', '26', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', film], { stdio: 'inherit' });
if (made.error || made.status !== 0) { console.error(`ffmpeg failed; the frames are in ${frames}`); process.exit(1); }
console.log(`${film}: ${(statSync(film).size / 1048576).toFixed(1)} MB, ${readdirSync(frames).filter((f) => f.endsWith('.jpg')).length} frames`);
process.exit(0);
