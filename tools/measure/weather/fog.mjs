#!/usr/bin/env node
// How fog looks (B66), in Play mode in the open Editor: a real fog brought over the raft off the village (WeatherAhead.FogIn) and the clock held at its thickest. tell: a dark post stood on the sea at distances along the view, and how far it is told from the fog (its contrast against the fog beside it). glow: the raft set on a line out from the village's fire at night, and how much brighter the fire's glow is than the fog round it at each distance. shots: pictures for the user: the grey wall coming over the water before the fog, in it by day (the village looming, the sun a pale disc), the fire through it at night.
import { execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, statSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { here as machine, root } from '../../lib/machine.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/weather/fog.mjs tell [--hours 6.2,10] [--told 0.05]
    a dark post 1.5 m wide stood on the sea at 20 to 200 m, in the fog at its thickest: its contrast against the fog beside it,
    the distance where it falls to --told (the fog's setting, within 25%), and at three times the setting
node tools/measure/weather/fog.mjs glow [--hours 5.5,6.2] [--told 0.05]
    the raft set 40 to 320 m out from the village's fire, lit, in the fog at its thickest: how much brighter the fire's glow is
    than the fog round it at each distance, and how far it is seen (at least four times the setting)
node tools/measure/weather/fog.mjs sounds [--seconds 8]
    steering by sound (B67): in the fog at its thickest, the raft held 150 m off the home island's reef on four bearings,
    then a crew mate's horn 100 m off the bow's quarter, then 300 m off the village's fire by day and by night (quiet there, the user's ruling on B272): each sound's
    level at the ears and over the rest, and the bearing it is placed on against the true one (the nearest water under 1 m
    for the surf, the speaker, the fire), within 20 degrees
node tools/measure/weather/fog.mjs reef [--seconds 8]
    the reef's surf in a held fog (the user's ruling on B272: heard from 200 m in a calm to 700 m in a metre's swell, from where
    the waves break): the raft 150, 300 and 700 m off the home island's reef on two bearings, in a calm (0.05 m) and in a 1 m swell,
    the light air of a fog: the surf's level over the rest and its bearing against the nearest water under 1 m round any island (or placed on
    the reef's shallows, ground over -5 m, no more than 15% farther: another stretch of the same reef)
node tools/measure/weather/fog.mjs bell [--runs 5] [--from 300]
    the dock's bell in a held fog (the user's ruling on B272: it rings by itself while fog lies over the village and a crew
    is at sea): its stroke's level over the rest and its bearing at 150, 300 and 700 m in a calm and in a 1 m swell; then the
    raft set --from m off on --runs bearings, headed across, and moved at 1.5 m/s toward the newest stroke heard over the rest
    (heard: over the rest; none heard, it holds its heading) until it is within 25 m of the bell, or 8 minutes go by
node tools/measure/weather/fog.mjs shots <folder>
    pictures: the grey wall coming, in the fog by day, the sun through it, the fire through it at night; and a contact sheet
node tools/measure/weather/fog.mjs bank <folder> [--hour 9] [--size 1920x1080] [--eye 2.2]
    a fog bank seen coming (B111): a real fog brought over the raft and held at its thickest, the bearing whose edge is
    crispest, and the eye flown at the raft's deck height (--eye m over the sea: the raft is not carried kilometres) 3 km,
    1 km and 300 m off that edge, at it and 150 m inside, looking in; a picture at each
    (the camera drawn into a picture of --size), bank.txt (the wall's distance on the view's bearing, the fog and the haze
    where the raft is, whether a fog is coming) and a contact sheet`;
const args = process.argv.slice(2);
if (!args[0] || args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(args[0] ? 0 : 1); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const r = async (code, o) => editor.text(await editor.evaluate(code, o));
const inv = 'System.Globalization.CultureInfo.InvariantCulture';
const told = Number(flag('--told', 0.05));
const scratch = path.join(root, 'unity', 'Builds', 'fog');

const raft = 'var raft = UnityEngine.GameObject.Find("Log raft").GetComponent<Boat>(); var s = Sailor.Mine; var helm = UnityEngine.Object.FindFirstObjectByType<Helm>();';
const hideHud = `var m = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (m != null) m.show = false;
var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false;`;
const raftSeen = (on) => `${raft} foreach (var rr in raft.GetComponentsInChildren<UnityEngine.Renderer>(true)) rr.enabled = ${on};`;

async function shaderCheck() {
  console.log(await r(`var sb = new System.Text.StringBuilder();
foreach (var n in new[] { "Boat/Sea", "Boat/Sky", "Boat/Fog Wall", "Boat/Flame", "Boat/Smoke" }) { var sh = UnityEngine.Shader.Find(n); if (sh == null) { sb.Append(n + " missing; "); continue; }
foreach (var m in UnityEditor.ShaderUtil.GetShaderMessages(sh)) if (m.severity == UnityEditor.Rendering.ShaderCompilerMessageSeverity.Error) sb.Append(n + ": " + m.message + " (" + m.line + "); "); }
return sb.Length == 0 ? "shaders ok" : sb.ToString();`));
}

async function start() {
  await editor.ready();
  await shaderCheck();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && Sailor.Mine != null && Village.Instance != null' });
  await r(`${hideHud} ${raft} helm.Aboard(true); return 1;`);
  await editor.seconds(2);
}

async function bring(lead) {
  const v = (await r(`var eye = UnityEngine.Camera.main.transform.position; var at = new UnityEngine.Vector2(eye.x, eye.z);
bool ok = WeatherAhead.FogIn(1, at, ${lead}f); double w0 = GameClock.World; var pace = Pace.Settings;
var spells = WeatherKinds.Spells(Fog.Weather, 1, at, w0, ${lead + 900}.0, pace);
var signs = spells.Count > 0 ? WeatherKinds.SignsBefore(Fog.Weather, 1, at, spells[0].comes, pace) : new double[] { double.NaN, double.NaN, double.NaN };
return string.Join(" ", ok && spells.Count > 0 ? "1" : "0", w0.ToString("0.0", ${inv}), (spells.Count > 0 ? spells[0].comes : double.NaN).ToString("0.0", ${inv}), (spells.Count > 0 ? spells[0].goes : double.NaN).ToString("0.0", ${inv}), signs[2].ToString("0.0", ${inv}));`)).split(' ');
  if (v[0] !== '1') throw new Error('no fog could be brought over the raft');
  return { now: Number(v[1]), comes: Number(v[2]), goes: Number(v[3]), wall: Number(v[4]) };
}

const hold = (world) => `${raft} raft.GetComponent<UnityEngine.Rigidbody>().isKinematic = true; GameClock.SetMultiplier(1f); GameClock.AskSpeed("fog.mjs", GameClock.Rank.Measurer, 1f); double held = ${world} - GameClock.Ahead; GameClock.AskSource("fog.mjs", GameClock.Rank.Measurer, () => held); return 1;`;

async function thickest() {
  const f = await bring(15);
  await r('GameClock.SetMultiplier(4f); return 1;');
  await editor.until('return SkyInScene.Handed.InScene.FogHere >= 0.999f;', { seconds: 120, every: 500, what: 'the fog at its thickest' });
  const w = Number(await r(`return GameClock.World.ToString("0.0", ${inv});`));
  await r(hold(w + 20));
  await editor.until('return SkyInScene.Handed.InScene.FogLook >= 0.999f;', { seconds: 60, every: 500, what: 'the fog drawn at its thickest' });
  console.log(await r(`var sky = SkyInScene.Handed.InScene; return "the fog at its thickest (forecast " + "${f.comes} to ${f.goes} s): fog " + sky.FogHere.ToString("0.000", ${inv}) + ", the weather's distance " + sky.SeeHere.ToString("0.0", ${inv}) + " m, drawn " + sky.FogSeen.ToString("0.0", ${inv}) + " m, density " + UnityEngine.RenderSettings.fogDensity.ToString("0.00000", ${inv});`));
  return Number(await r(`return Pace.Settings[Fog.FogSee].ToString(${inv});`));
}

async function shot(file) {
  if (existsSync(file)) execFileSync(machine.python, ['-c', `import os; os.remove(r"${file}")`]);
  if (!(await editor.capture(file))) console.log(`capture failed: ${file}`);
  for (let n = 0; n < 50 && !(existsSync(file) && statSync(file).size > 0); n++) await editor.tryEvaluate('return 1;');
  return file;
}

const measure = (file, boxes, camWidth) => JSON.parse(execFileSync(machine.python, ['-W', 'ignore', '-c', `import sys, json
from PIL import Image
im = Image.open(sys.argv[1]).convert('RGB'); w, h = im.size; k = w / float(sys.argv[3])
lin = lambda c: (c / 255.0) / 12.92 if c <= 10 else ((c / 255.0 + 0.055) / 1.055) ** 2.4
def lum(box):
    x0, y0, x1, y1 = [int(round(v * k)) for v in box]
    x0, y0, x1, y1 = max(0, x0), max(0, y0), min(w, max(x1, x0 + 1)), min(h, max(y1, y0 + 1))
    px = list(im.crop((x0, y0, x1, y1)).getdata())
    return sum(0.2126 * lin(r) + 0.7152 * lin(g) + 0.0722 * lin(b) for r, g, b in px) / len(px)
print(json.dumps([lum(b) for b in json.loads(sys.argv[2])]))`, file, JSON.stringify(boxes), String(camWidth)], { encoding: 'utf8' }));

const peak = (file, x, y, rad, camWidth) => JSON.parse(execFileSync(machine.python, ['-W', 'ignore', '-c', `import sys, json
from PIL import Image
im = Image.open(sys.argv[1]).convert('RGB'); w, h = im.size; k = w / float(sys.argv[5])
x, y, rad = float(sys.argv[2]) * k, float(sys.argv[3]) * k, float(sys.argv[4]) * k
lin = lambda c: (c / 255.0) / 12.92 if c <= 10 else ((c / 255.0 + 0.055) / 1.055) ** 2.4
L = [[0.0] * w for _ in range(h)]
for j in range(max(0, int(y - 3 * rad)), min(h, int(y + 3 * rad) + 1)):
    for i in range(max(0, int(x - 3 * rad)), min(w, int(x + 3 * rad) + 1)):
        r, g, b = im.getpixel((i, j)); L[j][i] = 0.2126 * lin(r) + 0.7152 * lin(g) + 0.0722 * lin(b)
best = 0.0
for j in range(int(y - rad), int(y + rad) + 1, 1):
    for i in range(int(x - rad), int(x + rad) + 1, 1):
        if (i - x) ** 2 + (j - y) ** 2 > rad * rad or j < 2 or i < 2 or j >= h - 2 or i >= w - 2: continue
        m = sum(L[jj][ii] for jj in range(j - 2, j + 3) for ii in range(i - 2, i + 3)) / 25.0
        best = max(best, m)
ring = [L[j][i] for j in range(max(0, int(y - 3 * rad)), min(h, int(y + 3 * rad) + 1)) for i in range(max(0, int(x - 3 * rad)), min(w, int(x + 3 * rad) + 1)) if 2.2 * rad <= ((i - x) ** 2 + (j - y) ** 2) ** 0.5 <= 3 * rad and j < y]
print(json.dumps([best, sum(ring) / max(len(ring), 1)]))`, file, String(x), String(y), String(rad), String(camWidth)], { encoding: 'utf8' }));

const crossing = (rows, at) => {
  for (let i = 1; i < rows.length; i++) if (rows[i - 1][1] >= at && rows[i][1] < at) return rows[i - 1][0] + (rows[i][0] - rows[i - 1][0]) * (rows[i - 1][1] - at) / (rows[i - 1][1] - rows[i][1]);
  return NaN;
};

async function tell() {
  mkdirSync(scratch, { recursive: true });
  await start();
  const see = await thickest();
  await r(`${raftSeen('false')} return 1;`);
  const place = `${raft} var f = UnityEngine.Vector3.ProjectOnPlane(raft.transform.forward, UnityEngine.Vector3.up).normalized; var cam = UnityEngine.Camera.main;`;
  await r(`${place} var post = UnityEngine.GameObject.CreatePrimitive(UnityEngine.PrimitiveType.Cube); post.name = "Fog post"; UnityEngine.Object.Destroy(post.GetComponent<UnityEngine.Collider>());
var mat = new UnityEngine.Material(UnityEngine.Shader.Find("Universal Render Pipeline/Lit")); mat.color = new UnityEngine.Color(0.04f, 0.035f, 0.03f); mat.SetFloat("_Smoothness", 0f); post.GetComponent<UnityEngine.Renderer>().sharedMaterial = mat; return 1;`);
  const lines = [];
  for (const hour of String(flag('--hours', '6.2,10')).split(',')) {
    await r(`SkyInScene.Handed.InScene.SetHour(${hour}f); Sky.noProbe = false; return 1;`);
    await editor.seconds(3);
    const rows = [];
    for (const d of [20, 30, 40, 50, 60, 80, 100, 120, 160, 200]) {
      const box = (await r(`${place} var eye = cam.transform.position; var post = UnityEngine.GameObject.Find("Fog post");
var foot = eye + f * ${d}f; foot.y = SeaInScene.Handed.InScene.level; post.transform.SetPositionAndRotation(foot + UnityEngine.Vector3.up * 5f, UnityEngine.Quaternion.LookRotation(f));
post.transform.localScale = new UnityEngine.Vector3(1.5f, 10f, 1.5f);
s.TestLook(() => UnityEngine.Camera.main.transform.position + f * 100f); return 1;`));
      await editor.frames(10);
      const b = (await r(`${place} var post = UnityEngine.GameObject.Find("Fog post"); var p = post.transform.position; var eye = cam.transform.position;
var low = cam.WorldToScreenPoint(new UnityEngine.Vector3(p.x, eye.y + 1.2f + 0.02f * ${d}f, p.z)); var high = cam.WorldToScreenPoint(p + UnityEngine.Vector3.up * 4.5f);
var side = cam.WorldToScreenPoint(p + cam.transform.right * 0.75f); float half = UnityEngine.Mathf.Abs(side.x - high.x);
return string.Join(" ", high.x.ToString(${inv}), (cam.pixelHeight - high.y).ToString(${inv}), (cam.pixelHeight - low.y).ToString(${inv}), half.ToString(${inv}), cam.pixelWidth.ToString(${inv}));`)).split(' ').map(Number);
      const [x, top, bottom, half, width] = b;
      const file = await shot(path.join(scratch, `tell-${hour}-${d}.png`));
      const k = 1;
      const inner = [(x - half * 0.5) * k, top * k, (x + half * 0.5) * k, bottom * k];
      const left = [(x - half * 5) * k, top * k, (x - half * 3) * k, bottom * k];
      const right = [(x + half * 3) * k, top * k, (x + half * 5) * k, bottom * k];
      const [lo, ll, lr] = measure(file, [inner, left, right], width);
      const bg = (ll + lr) / 2, c = (bg - lo) / bg;
      rows.push([d, c]);
    }
    const at = crossing(rows, told);
    const three = rows.find((x) => x[0] === 3 * see);
    lines.push(`${hour} h: ` + rows.map(([d, c]) => `${d} m ${(c * 100).toFixed(1)}%`).join(', '));
    lines.push(`  told (contrast ${told * 100}%) out to ${at.toFixed(1)} m against the setting's ${see} m (${(((at - see) / see) * 100).toFixed(0)}%); at three times it (${3 * see} m) ${three ? (three[1] * 100).toFixed(2) + '%' : '-'}`);
  }
  await r(`var post = UnityEngine.GameObject.Find("Fog post"); if (post != null) UnityEngine.Object.Destroy(post); ${raftSeen('true')} return 1;`);
  for (const l of lines) console.log(l);
}

async function glow() {
  mkdirSync(scratch, { recursive: true });
  await start();
  const see = await thickest();
  await r(`${raftSeen('false')} return 1;`);
  const lines = [];
  for (const hour of String(flag('--hours', '5.5,6.2')).split(',')) {
    await r(`SkyInScene.Handed.InScene.SetHour(${hour}f); Sky.noProbe = false; return 1;`);
    await editor.seconds(3);
    const rows = [];
    for (const d of [40, 80, 120, 160, 200, 240, 320]) {
      const ground = await r(`${raft} var v = Village.Instance; var home = IslandPlan.Home(1); var way = new UnityEngine.Vector3(home.villageWay.x, 0f, home.villageWay.y);
var at = v.Fire + way * ${d}f; float ground = UnityEngine.Mathf.Max(SeaInScene.Handed.InScene.level, home.Height(new UnityEngine.Vector2(at.x, at.z)));
at.y = ground; raft.transform.SetPositionAndRotation(at, UnityEngine.Quaternion.LookRotation(-way)); raft.GetComponent<UnityEngine.Rigidbody>().position = at;
s.TestLook(() => Village.Instance.Fire + UnityEngine.Vector3.up * 1.2f); return (ground - SeaInScene.Handed.InScene.level).ToString("0.0", ${inv});`);
      await editor.frames(60);
      const file = await shot(path.join(scratch, `glow-${hour}-${d}.png`));
      const b = (await r(`var cam = UnityEngine.Camera.main; var v = Village.Instance; var c = cam.WorldToScreenPoint(v.GlowPlace);
float far = UnityEngine.Vector3.Distance(cam.transform.position, v.Fire); float wide; float shows = SkyInScene.Handed.InScene.GlowThrough(far, out wide);
var edge = cam.WorldToScreenPoint(v.GlowPlace + cam.transform.right * wide * 0.5f);
return string.Join(" ", c.x.ToString(${inv}), (cam.pixelHeight - c.y).ToString(${inv}), UnityEngine.Mathf.Abs(edge.x - c.x).ToString(${inv}), cam.pixelWidth.ToString(${inv}), far.ToString("0.0", ${inv}), v.Lit ? "1" : "0");`)).split(' ').map(Number);
      const [x, y, rad, width, far, lit] = b;
      const [lw, bg] = peak(file, x, y, Math.max(rad, 12), width);
      rows.push([d, (lw - bg) / bg, far, lit, Number(ground)]);
    }
    const lit = rows.every((x) => x[3] === 1);
    lines.push(`${hour} h (the fire ${lit ? 'lit' : 'NOT lit'}): ` + rows.map(([d, c, far, , g]) => `${far.toFixed(0)} m ${(c * 100).toFixed(1)}%${g > 0.05 ? ` (on ground ${g} m up)` : ''}`).join(', '));
    const seen = rows.filter((x) => x[1] >= told).map((x) => x[2]);
    const most = seen.length ? Math.max(...seen) : 0;
    lines.push(`  the glow seen (contrast ${told * 100}%) out to at least ${most.toFixed(0)} m, ${(most / see).toFixed(1)} times the setting's ${see} m`);
  }
  await r(`${raftSeen('true')} return 1;`);
  for (const l of lines) console.log(l);
}

async function shots(folder) {
  const out = path.resolve(folder);
  mkdirSync(out, { recursive: true });
  await start();
  await r(`SkyInScene.Handed.InScene.SetHour(9f); ${raftSeen('false')} return 1;`);
  const f = await bring(150);
  await r('GameClock.SetMultiplier(4f); return 1;');
  await editor.until(`int best = -1; float most = 0f; for (int k = 0; k < Sky.WallCount; k++) { float far; float t = SkyInScene.Handed.InScene.WallAt(k, out far); if (t > 0.9f && far > 200f && far < 550f && t > most) { most = t; best = k; } } return best >= 0 && SkyInScene.Handed.InScene.FogHere < 0.05f;`, { seconds: 240, every: 400, what: 'the grey wall within a kilometre and no fog here yet' });
  const w = Number(await r(`return GameClock.World.ToString("0.0", ${inv});`));
  await r(hold(w));
  await editor.seconds(2);
  const way = await r(`int best = 0; float near = 1e9f; for (int k = 0; k < Sky.WallCount; k++) { float far; float t = SkyInScene.Handed.InScene.WallAt(k, out far); if (t > 0.9f && far > 200f && far < near) { near = far; best = k; } }
float a = best * UnityEngine.Mathf.PI * 2f / Sky.WallCount; ${raft} s.TestLook(() => UnityEngine.Camera.main.transform.position + new UnityEngine.Vector3(UnityEngine.Mathf.Sin(a), 0.04f, UnityEngine.Mathf.Cos(a)) * 100f);
return "the wall " + near.ToString("0", ${inv}) + " m off at " + (a * UnityEngine.Mathf.Rad2Deg).ToString("0", ${inv}) + " deg; the fog here " + SkyInScene.Handed.InScene.FogHere.ToString("0.00", ${inv}) + ", the haze " + SkyInScene.Handed.InScene.BankHere.haze.ToString("0.00", ${inv}) + ", seen " + SkyInScene.Handed.InScene.FogSeen.ToString("0", ${inv}) + " m";`);
  console.log(`${way} (forecast: the wall from ${f.wall} s, the fog ${f.comes} s; now ${w} s)`);
  await editor.seconds(2);
  console.log(await shot(path.join(out, '1-fog-coming.png')));
  await r('GameClock.GiveUpSource("fog.mjs"); GameClock.GiveUpSpeed("fog.mjs"); GameClock.SetMultiplier(4f); return 1;');
  await editor.until('return SkyInScene.Handed.InScene.FogHere >= 0.999f;', { seconds: 240, every: 500, what: 'the fog at its thickest' });
  const w2 = Number(await r(`return GameClock.World.ToString("0.0", ${inv});`));
  await r(hold(w2 + 20));
  await editor.until('return SkyInScene.Handed.InScene.FogLook >= 0.999f;', { seconds: 60, every: 500, what: 'the fog drawn at its thickest' });
  await r(`${raft} var v = Village.Instance; var home = IslandPlan.Home(1); var way = new UnityEngine.Vector3(home.villageWay.x, 0f, home.villageWay.y);
var at = v.DockHead + way * 20f; at.y = SeaInScene.Handed.InScene.level; raft.transform.SetPositionAndRotation(at, UnityEngine.Quaternion.LookRotation(-way)); raft.GetComponent<UnityEngine.Rigidbody>().position = at;
s.TestLook(() => Village.Instance.Fire + UnityEngine.Vector3.up * 2f); return 1;`);
  await editor.seconds(3);
  console.log(await shot(path.join(out, '2-in-it-the-village-looms.png')));
  await r(`${raft} var sun = -SkyInScene.Handed.InScene.sun.transform.forward; s.TestLook(() => UnityEngine.Camera.main.transform.position + sun * 100f); return 1;`);
  await editor.seconds(2);
  console.log(await shot(path.join(out, '3-in-it-the-sun.png')));
  await r(`${raft} var sun = -SkyInScene.Handed.InScene.sun.transform.forward; sun.y = 0f; s.TestLook(() => UnityEngine.Camera.main.transform.position - sun.normalized * 100f + UnityEngine.Vector3.down * 4f); return 1;`);
  await editor.seconds(2);
  console.log(await shot(path.join(out, '4-in-it-open-water.png')));
  await r(`SkyInScene.Handed.InScene.SetHour(5.5f); Sky.noProbe = false; ${raft} var v = Village.Instance; var home = IslandPlan.Home(1); var way = new UnityEngine.Vector3(home.villageWay.x, 0f, home.villageWay.y);
var at = v.Fire + way * 120f; at.y = UnityEngine.Mathf.Max(SeaInScene.Handed.InScene.level, home.Height(new UnityEngine.Vector2(at.x, at.z))); raft.transform.SetPositionAndRotation(at, UnityEngine.Quaternion.LookRotation(-way)); raft.GetComponent<UnityEngine.Rigidbody>().position = at;
s.TestLook(() => Village.Instance.Fire + UnityEngine.Vector3.up * 1.2f); return 1;`);
  await editor.seconds(10);
  console.log(await shot(path.join(out, '5-the-fire-through-it-120m.png')));
  await r(`${raft} var v = Village.Instance; var home = IslandPlan.Home(1); var way = new UnityEngine.Vector3(home.villageWay.x, 0f, home.villageWay.y);
var at = v.Fire + way * 200f; at.y = SeaInScene.Handed.InScene.level; raft.transform.SetPositionAndRotation(at, UnityEngine.Quaternion.LookRotation(-way)); raft.GetComponent<UnityEngine.Rigidbody>().position = at; return 1;`);
  await editor.seconds(10);
  console.log(await shot(path.join(out, '6-the-fire-through-it-200m.png')));
  execFileSync(machine.python, [path.join(root, 'tools', 'views', 'sheet.py'), out], { stdio: 'ignore' });
  console.log(path.join(out, 'sheet.png'));
  await r(`${raftSeen('true')} return 1;`);
}

async function bankShot(file, w, h) {
  if (existsSync(file)) execFileSync(machine.python, ['-c', `import os; os.remove(r"${file}")`]);
  await r(`var cam = UnityEngine.Camera.main; cam.targetTexture = new UnityEngine.RenderTexture(${w}, ${h}, 24, UnityEngine.RenderTextureFormat.ARGB32) { name = "fog.mjs bank" }; return 1;`);
  await editor.seconds(3);
  await r(`var cam = UnityEngine.Camera.main; var rt = cam.targetTexture; var was = UnityEngine.RenderTexture.active; UnityEngine.RenderTexture.active = rt;
var t = new UnityEngine.Texture2D(${w}, ${h}, UnityEngine.TextureFormat.RGB24, false); t.ReadPixels(new UnityEngine.Rect(0, 0, ${w}, ${h}), 0, 0); t.Apply(); UnityEngine.RenderTexture.active = was;
System.IO.File.WriteAllBytes(@"${file}", UnityEngine.ImageConversion.EncodeToPNG(t)); cam.targetTexture = null; rt.Release(); UnityEngine.Object.Destroy(rt); UnityEngine.Object.Destroy(t); return 1;`);
  return file;
}

async function bank(folder) {
  const out = path.resolve(folder);
  mkdirSync(out, { recursive: true });
  const [w, h] = flag('--size', '1920x1080').split('x').map(Number);
  const eyeOver = Number(flag('--eye', 2.2));
  await start();
  await r(`SkyInScene.Handed.InScene.SetHour(${Number(flag('--hour', 9))}f); return 1;`);
  const f = await bring(30);
  await r('GameClock.SetMultiplier(4f); return 1;');
  await editor.until('return SkyInScene.Handed.InScene.FogHere >= 0.999f;', { seconds: 240, every: 500, what: 'the fog at its thickest over the raft' });
  const held = Number(await r(`return GameClock.World.ToString("0.0", ${inv});`)) + 30;
  await r(hold(held));
  const edge = (await r(`var eye = UnityEngine.Camera.main.transform.position; var at = new UnityEngine.Vector2(eye.x, eye.z); double now = Pace.WeatherNow; var pace = Pace.Settings;
int best = -1; float bestEdge = 0f, bestSpan = 1e9f;
for (int k = 0; k < 16; k++)
{
    float a = k * UnityEngine.Mathf.PI / 8f; var way = new UnityEngine.Vector2(UnityEngine.Mathf.Sin(a), UnityEngine.Mathf.Cos(a));
    float e = -1f, c = -1f;
    for (float d = 0f; d < 9000f && c < 0f; d += 25f)
    {
        var fa = Fog.At(1, at + way * d, now, pace);
        if (e < 0f && fa.fog < 0.5f) e = d;
        if (e >= 0f && fa.fog <= 0f && fa.haze <= 0f) c = d;
        if (e >= 0f && fa.fog >= 0.5f) { e = -1f; c = -1f; }
    }
    bool open = c >= 0f;
    for (float d = c + 25f; open && d < c + 3500f; d += 100f) open = Fog.At(1, at + way * d, now, pace).fog <= 0f;
    if (open && c - e < bestSpan) { bestSpan = c - e; bestEdge = e; best = k; }
}
return best + " " + bestEdge.ToString("0", ${inv}) + " " + bestSpan.ToString("0", ${inv}) + " " + at.x.ToString("0.0", ${inv}) + " " + at.y.ToString("0.0", ${inv});`)).split(' ').map(Number);
  if (edge[0] < 0) throw new Error('no bearing from the raft with clear water past the fog\'s edge');
  const lines = [`a fog brought over the raft (forecast ${f.comes} to ${f.goes} s), held at ${held} s of the world's clock; on the bearing ${edge[0] * 22.5} degrees its edge is ${edge[1]} m off and the air is clear ${edge[2]} m past it`];
  const stops = [[3000, '1-3km-off'], [1000, '2-1km-off'], [300, '3-300m-off'], [0, '4-at-its-edge'], [-150, '5-inside']];
  for (const [off, name] of stops) {
    await r(`${raft} float a = ${edge[0]}f * UnityEngine.Mathf.PI / 8f; var way = new UnityEngine.Vector3(UnityEngine.Mathf.Sin(a), 0f, UnityEngine.Mathf.Cos(a));
var eye = new UnityEngine.Vector3(${edge[3]}f, SeaInScene.Handed.InScene.level + ${eyeOver}f, ${edge[4]}f) + way * (${edge[1]}f + ${off}f);
if (helm != null) { helm.Aboard(false); if (helm.overview != null) helm.overview.enabled = false; }
s.enabled = true; s.Fly(true); float yaw = UnityEngine.Mathf.Atan2(-way.x, -way.z) * UnityEngine.Mathf.Rad2Deg; s.Strand(eye - UnityEngine.Vector3.up * s.standHeight, yaw);
s.TestLook(() => UnityEngine.Camera.main.transform.position - way * 1000f + UnityEngine.Vector3.up * 10f); return 1;`);
    await editor.seconds(off === stops[0][0] ? 20 : 8);
    const said = await r(`var sky = SkyInScene.Handed.InScene; float a = ${edge[0]}f * UnityEngine.Mathf.PI / 8f + UnityEngine.Mathf.PI; int k = UnityEngine.Mathf.RoundToInt(a / (UnityEngine.Mathf.PI * 2f) * Sky.WallCount) % Sky.WallCount; float far; float t = sky.WallAt(k, out far);
return "the wall " + far.ToString("0", ${inv}) + " m off on the view's bearing, drawn " + t.ToString("0.00", ${inv}) + "; here the fog " + sky.FogHere.ToString("0.00", ${inv}) + ", the haze " + sky.BankHere.haze.ToString("0.00", ${inv}) + ", drawn as " + sky.FogLook.ToString("0.00", ${inv}) + "; a fog coming " + sky.FogComing;`);
    lines.push(`${name}: ${said}`);
    console.log(`${name}: ${said}`);
    console.log(await bankShot(path.join(out, `${name}.png`), w, h));
  }
  writeFileSync(path.join(out, 'bank.txt'), `${lines.join('\n')}\n`);
  execFileSync(machine.python, [path.join(root, 'tools', 'views', 'sheet.py'), out], { stdio: 'ignore' });
  console.log(path.join(out, 'sheet.png'));
}

async function heard(group, truth, label) {
  await editor.seconds(2);
  await r('var m = SoundMeter.Instance; SoundMeter.Measuring = true; m.BeginStretch(); return 1;');
  const peaks = [];
  const end = Date.now() + Number(flag('--seconds', 8)) * 1000;
  while (Date.now() < end) {
    await new Promise((res) => setTimeout(res, 900));
    const playing = await r('return SoundMeter.Instance.Playing();');
    const g = playing.split(', ').find((x) => x.slice(0, x.lastIndexOf(' ')) === group);
    if (g) peaks.push(Number(g.slice(g.lastIndexOf(' ') + 1)));
  }
  const [own, rest] = (await r(`var m = SoundMeter.Instance; return m.StretchGroupDb("${group}").ToString("0.0", ${inv}) + "|" + m.StretchRestDb("${group}").ToString("0.0", ${inv});`)).split('|').map(Number);
  const b = (await r(`return SoundCheck.Bearing("${group}", ${truth});`)).split('|');
  const off = Number(b[3]);
  let reefToo = false;
  if (group === 'Surf' && b.length > 3 && off > 20) {
    const shoal = Number(await r(`var e = UnityEngine.Camera.main.transform.position; float a = ${b[1]}f * UnityEngine.Mathf.Deg2Rad; var p = new UnityEngine.Vector2(e.x, e.z) + new UnityEngine.Vector2(UnityEngine.Mathf.Sin(a), UnityEngine.Mathf.Cos(a)) * ${b[4]}f; float h = -99f; foreach (var i in Islands.Instance.Raised) h = UnityEngine.Mathf.Max(h, i.plan.Height(p)); return h.ToString("0.00", ${inv});`));
    reefToo = shoal > -5 && Number(b[4]) <= Number(b[5]) * 1.15 + 6;
  }
  const ok = b.length > 3 && (off <= 20 || reefToo) && own > -119;
  console.log(`  ${label.padEnd(34)} ${group.padEnd(6)} ${own.toFixed(1).padStart(6)} dB, the rest ${rest.toFixed(1).padStart(6)} dB, over it ${(own - rest).toFixed(1).padStart(6)} dB` +
    (b.length > 3 ? ` | placed ${b[1]}, true ${b[2]}, off by ${b[3]} deg, ${b[4]} m placed, ${b[5]} m true, 3D ${b[6]}, ${b[8]} deg off the view` : ` | ${b[0]}`) + (reefToo ? '  (another stretch of the reef, as near)' : '') + (ok ? '' : '  NOT'));
  return ok;
}

async function reef() {
  await start();
  await r(`var sky = SkyInScene.Handed.InScene; sky.heldFog = new Fog.Amounts { fog = 1f }; sky.SetHour(11f); DockBell.Instance.enabled = false; return 1;`);
  console.log('the reef\'s surf in a held fog (the dock\'s bell, which rings in fog, stilled, so the rest is the raft\'s own sounds); each line: the surf\'s level and the rest\'s, then where it is placed:');
  const lay = (at, face) => `var at = ${at}; at.y = SeaInScene.Handed.InScene.level; var face = ${face}; face.y = 0f; raft.transform.SetPositionAndRotation(at, UnityEngine.Quaternion.LookRotation(face)); raft.GetComponent<UnityEngine.Rigidbody>().position = at; s.TestLook(() => null);`;
  const rows = [];
  for (const [swell, sea] of [[0.05, 'calm'], [1, '1 m swell']]) {
    await r(`var sky = SkyInScene.Handed.InScene; sky.driveSea = false; var w = SeaInScene.Handed.InScene.weather; w.swellHeight = ${swell}f; w.windStrength = 0.4f; w.gusts = 0f; SeaInScene.Handed.InScene.weather = w; return 1;`);
    await editor.seconds(6);
    const hs = await r(`return SeaInScene.Handed.InScene.Waves.SurfNow(SeaInScene.Handed.InScene.level).hs.ToString("0.00", ${inv});`);
    for (const bearing of [20, 220]) {
      for (const off of [150, 300, 700]) {
        const out = await r(`${raft} var home = IslandPlan.Home(1); var way = new UnityEngine.Vector2(UnityEngine.Mathf.Sin(${bearing}f * UnityEngine.Mathf.Deg2Rad), UnityEngine.Mathf.Cos(${bearing}f * UnityEngine.Mathf.Deg2Rad));
float edge = home.reefAt; for (float d = home.reefAt - 60f; d < home.reefAt + 200f; d += 1f) if (home.Height(home.centre + way * d) > -2f) edge = d;
var p = home.centre + way * (edge + ${off}f); var at3 = new UnityEngine.Vector3(p.x, 0f, p.y);
${lay('at3', 'new UnityEngine.Vector3(way.y, 0f, -way.x)')} return (edge + ${off}f).ToString("0", ${inv});`);
        const line = await heardLine('Surf', `SoundCheck.NearestShallowAny(UnityEngine.Camera.main.transform.position, 1f, ${off + 300}f)`, `${sea} (hs ${hs} m), ${bearing} deg, ${off} m off`);
        rows.push({ sea, bearing, off, ...line });
      }
    }
  }
  await r('SkyInScene.Handed.InScene.heldFog = null; SkyInScene.Handed.InScene.driveSea = true; UnityEngine.Object.FindFirstObjectByType<DockBell>().enabled = true; return 1;');
  const fine = rows.every((x) => x.over === null || x.off <= 20 || x.onReef || x.over < -15);
  console.log(fine ? 'the surf, wherever it is heard (over -15 dB against the rest), placed within 20 degrees of the nearest reef or on a stretch of reef as near (within 15%)' : 'the surf heard placed over 20 degrees off (NOT above)');
}

async function bell() {
  await start();
  await r(`var sky = SkyInScene.Handed.InScene; sky.heldFog = new Fog.Amounts { fog = 1f }; sky.SetHour(11f); sky.driveSea = false; SoundMeter.Measuring = true; return 1;`);
  const put = (x, z, fx, fz) => r(`${raft} var at = new UnityEngine.Vector3(${x}f, SeaInScene.Handed.InScene.level, ${z}f); var face = new UnityEngine.Vector3(${fx}f, 0f, ${fz}f); raft.transform.SetPositionAndRotation(at, UnityEngine.Quaternion.LookRotation(face)); var rb = raft.GetComponent<UnityEngine.Rigidbody>(); rb.isKinematic = true; rb.position = at; s.TestLook(() => null); return 1;`);
  const [bx, bz] = (await r(`var b = DockBell.Instance.Bell; return b.x.ToString(${inv}) + "|" + b.z.ToString(${inv});`)).split('|').map(Number);
  const home = (await r(`var c = IslandPlan.Home(1).centre; return c.x.ToString(${inv}) + "|" + c.y.ToString(${inv});`)).split('|').map(Number);
  const out = Math.atan2(bx - home[0], bz - home[1]);
  console.log(`the bell at ${bx.toFixed(0)}, ${bz.toFixed(0)}; in fog: ${await r('return DockBell.Instance.InFog.ToString();')}`);
  const ear = () => r(`var e = UnityEngine.Camera.main.transform.position; return e.x.ToString(${inv}) + "|" + e.z.ToString(${inv});`).then((t) => t.split('|').map(Number));
  for (const [swell, sea] of [[0.05, 'calm'], [1, '1 m swell']]) {
    await r(`var w = SeaInScene.Handed.InScene.weather; w.swellHeight = ${swell}f; w.windStrength = 0.4f; w.gusts = 0f; SeaInScene.Handed.InScene.weather = w; return 1;`);
    for (const off of [150, 300, 700]) {
      const a = out + 0.5;
      await put(bx + Math.sin(a) * off, bz + Math.cos(a) * off, Math.cos(a), -Math.sin(a));
      await editor.seconds(1);
      const rung0 = Number(await r('return DockBell.Instance.RungInFog.ToString();'));
      let best = null;
      const end = Date.now() + 14000;
      while (Date.now() < end) {
        await editor.seconds(0.25);
        const h = (await r('return SoundCheck.ShotHeard("Bell");')).split('|').map(Number);
        if (h[2] && (!best || h[0] - h[1] > best.over)) best = { own: h[0], rest: h[1], over: h[0] - h[1], x: h[3], z: h[4] };
      }
      const rung = Number(await r('return DockBell.Instance.RungInFog.ToString();')) - rung0;
      const [ex, ez] = await ear();
      const deg = (x, z) => ((Math.atan2(x - ex, z - ez) * 180) / Math.PI + 360) % 360;
      const told = best ? `${best.own.toFixed(1)} dB at its loudest, the rest ${best.rest.toFixed(1)} dB, over it ${best.over.toFixed(1)} dB, placed ${deg(best.x, best.z).toFixed(0)}, true ${deg(bx, bz).toFixed(0)}` : 'not heard';
      console.log(`  ${sea.padEnd(10)} ${String(off).padStart(4)} m: ${rung} strokes in 14 s; ${told}`);
    }
  }
  await r(`var w = SeaInScene.Handed.InScene.weather; w.swellHeight = 0.05f; SeaInScene.Handed.InScene.weather = w; GameClock.SetMultiplier(4f); return 1;`);
  const runs = Number(flag('--runs', 5)), from = Number(flag('--from', 300));
  let home5 = 0;
  for (let i = 0; i < runs; i++) {
    const a = out + (i - (runs - 1) / 2) * 0.45;
    let hx = Math.cos(a), hz = -Math.sin(a);
    let x = bx + Math.sin(a) * from, z = bz + Math.cos(a) * from;
    await put(x, z, hx, hz);
    const t0 = Number(await r(`return GameClock.World.ToString(${inv});`));
    let last = -1, heard = 0, t = t0, near = from;
    while (t - t0 < 480) {
      await editor.seconds(0.5);
      const before = t;
      t = Number(await r(`return GameClock.World.ToString(${inv});`));
      const h = (await r('return SoundCheck.ShotHeard("Bell");')).split('|').map(Number);
      if (h[2] && h[5] !== last && h[0] > h[1]) {
        last = h[5];
        heard++;
        const d = Math.hypot(h[3] - x, h[4] - z);
        hx = (h[3] - x) / d;
        hz = (h[4] - z) / d;
      }
      x += hx * 1.5 * (t - before);
      z += hz * 1.5 * (t - before);
      await put(x, z, hx, hz);
      near = Math.hypot(bx - x, bz - z);
      if (near < 25) break;
    }
    const ok = near < 25;
    if (ok) home5++;
    console.log(`  run ${i + 1}: from ${from} m on ${(((a * 180) / Math.PI) + 360) % 360 | 0} deg, ${ok ? 'home' : 'NOT home'} in ${(t - t0).toFixed(0)} s, ${heard} strokes steered by, ${near.toFixed(0)} m from the bell at the end`);
  }
  await r('GameClock.SetMultiplier(1f); SkyInScene.Handed.InScene.heldFog = null; SkyInScene.Handed.InScene.driveSea = true; return 1;');
  console.log(`${home5} of ${runs} home by the bell`);
  if (home5 < runs) process.exitCode = 1;
}

async function heardLine(group, truth, label) {
  await editor.seconds(2);
  await r('var m = SoundMeter.Instance; SoundMeter.Measuring = true; m.BeginStretch(); return 1;');
  await editor.seconds(Number(flag('--seconds', 8)));
  const [own, rest] = (await r(`var m = SoundMeter.Instance; return m.StretchGroupDb("${group}").ToString("0.0", ${inv}) + "|" + m.StretchRestDb("${group}").ToString("0.0", ${inv});`)).split('|').map(Number);
  const b = (await r(`return SoundCheck.Bearing("${group}", ${truth});`)).split('|');
  const heardAt = own > -119;
  const shoal = b.length > 3 ? Number(await r(`var e = UnityEngine.Camera.main.transform.position; float a = ${b[1]}f * UnityEngine.Mathf.Deg2Rad; var p = new UnityEngine.Vector2(e.x, e.z) + new UnityEngine.Vector2(UnityEngine.Mathf.Sin(a), UnityEngine.Mathf.Cos(a)) * ${b[4]}f; float h = -99f; foreach (var i in Islands.Instance.Raised) h = UnityEngine.Mathf.Max(h, i.plan.Height(p)); return h.ToString("0.00", ${inv});`)) : -99;
  const onReef = b.length > 3 && shoal > -5 && Number(b[4]) <= Number(b[5]) * 1.15 + 6;
  console.log(`  ${label.padEnd(40)} ${own.toFixed(1).padStart(6)} dB, the rest ${rest.toFixed(1).padStart(6)} dB, over it ${heardAt ? (own - rest).toFixed(1).padStart(6) : '  none'} dB` +
    (b.length > 3 ? ` | placed ${b[1]}, true ${b[2]}, off by ${b[3]} deg, ${b[4]} m placed (the ground there ${shoal.toFixed(1)} m), ${b[5]} m true` : ` | ${b[0]}`) +
    (b.length > 3 && Number(b[3]) > 20 && onReef ? '  (another stretch of the reef, as near)' : ''));
  return { over: heardAt ? own - rest : null, off: b.length > 3 ? Number(b[3]) : 180, onReef };
}

async function sounds() {
  await start();
  const see = await thickest();
  console.log(`steering by sound in fog (see ${see} m); each line: the sound's level and the rest's, then where it is placed:`);
  let all = true;
  const lay = (at, face) => `var at = ${at}; at.y = SeaInScene.Handed.InScene.level; var face = ${face}; face.y = 0f; raft.transform.SetPositionAndRotation(at, UnityEngine.Quaternion.LookRotation(face)); raft.GetComponent<UnityEngine.Rigidbody>().position = at; s.TestLook(() => null);`;
  await r('SkyInScene.Handed.InScene.SetHour(11f); return 1;');
  for (const bearing of [20, 80, 220, 300]) {
    const out = await r(`${raft} var home = IslandPlan.Home(1); var way = new UnityEngine.Vector2(UnityEngine.Mathf.Sin(${bearing}f * UnityEngine.Mathf.Deg2Rad), UnityEngine.Mathf.Cos(${bearing}f * UnityEngine.Mathf.Deg2Rad));
float edge = home.reefAt; for (float d = home.reefAt - 60f; d < home.reefAt + 200f; d += 1f) if (home.Height(home.centre + way * d) > -1f) edge = d;
var p = home.centre + way * (edge + 150f); var at3 = new UnityEngine.Vector3(p.x, 0f, p.y);
${lay('at3', 'new UnityEngine.Vector3(way.y, 0f, -way.x)')} return (edge + 150f).ToString("0", ${inv});`);
    all = await heard('Surf', 'SoundCheck.NearestShallow(IslandPlan.Home(1), UnityEngine.Camera.main.transform.position, 1f, 900f)', `surf, ${bearing} deg, ${out} m out`) && all;
  }
  await r(`${raft} var v = Village.Instance; var home = IslandPlan.Home(1); var way = new UnityEngine.Vector3(home.villageWay.x, 0f, home.villageWay.y); ${lay('v.Fire + way * 700f', 'way')} SoundCheck.Speak(100f, true); return 1;`);
  await r('var e = UnityEngine.Camera.main.transform; SoundCheck.SpeakFrom(e.position + UnityEngine.Quaternion.Euler(0f, 60f, 0f) * new UnityEngine.Vector3(e.forward.x, 0f, e.forward.z).normalized * 100f); return 1;');
  all = await heard('Voice', 'SoundCheck.PlacedSpeaker', 'a crew mate\'s horn, 100 m, 60 deg off') && all;
  await r('SoundCheck.Quiet(); return 1;');
  for (const [hour, when] of [[11, 'by day'], [21, 'by night']]) {
    await r(`SkyInScene.Handed.InScene.SetHour(${hour}f); ${raft} var v = Village.Instance; var home = IslandPlan.Home(1); var way = new UnityEngine.Vector3(home.villageWay.x, 0f, home.villageWay.y); ${lay('v.Fire + way * 300f', 'new UnityEngine.Vector3(way.z, 0f, -way.x)')} return 1;`);
    const fire = (await r(`var m = SoundMeter.Instance; SoundMeter.Measuring = true; return UnityEngine.Mathf.Max(m.GroupsDb.TryGetValue("Fire", out var f) ? f : -120f, -120f).ToString("0.0", ${inv});`));
    const quiet = Number(fire) < -60;
    console.log(`  ${`the village's fire, 300 m, ${when}`.padEnd(34)} Fire   ${fire.padStart(6)} dB: ${quiet ? 'quiet at a distance, as the user ruled (B272)' : 'heard, against the ruling  NOT'}`);
    all = quiet && all;
  }
  console.log(all ? 'every sound heard from within 20 degrees of its true bearing, and the fire quiet at 300 m' : 'NOT every sound heard from its true bearing (NOT above)');
  if (!all) process.exitCode = 1;
}

try {
  await take(`fog.mjs ${args[0]}`);
  if (args[0] === 'tell') await tell();
  else if (args[0] === 'glow') await glow();
  else if (args[0] === 'sounds') await sounds();
  else if (args[0] === 'reef') await reef();
  else if (args[0] === 'bell') await bell();
  else if (args[0] === 'shots') await shots(args[1] ?? 'fog-shots');
  else if (args[0] === 'bank') await bank(args[1] ?? 'fog-bank');
  else { console.log(usage); process.exit(1); }
  await r(`GameClock.GiveUpSource("fog.mjs"); GameClock.GiveUpSpeed("fog.mjs"); GameClock.SetMultiplier(1f); ${raft} raft.GetComponent<UnityEngine.Rigidbody>().isKinematic = false; return 1;`).catch(() => { });
  if (args.includes('--stop')) await editor.stopPlay();
} catch (e) {
  editor.fail(e);
}
