#!/usr/bin/env node
// How fog looks (B66), in Play mode in the open Editor: a real fog brought over the raft off the village (WeatherAhead.FogIn) and the clock held at its thickest. tell: a dark post stood on the sea at distances along the view, and how far it is told from the fog (its contrast against the fog beside it). glow: the raft set on a line out from the village's fire at night, and how much brighter the fire's glow is than the fog round it at each distance. shots: pictures for the user: the grey wall coming over the water before the fog, in it by day (the village looming, the sun a pale disc), the fire through it at night.
import { execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, statSync } from 'node:fs';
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
node tools/measure/weather/fog.mjs shots <folder>
    pictures: the grey wall coming, in the fog by day, the sun through it, the fire through it at night; and a contact sheet`;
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
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sky.Instance != null && Sailor.Mine != null && Village.Instance != null' });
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

const hold = (world) => `${raft} raft.GetComponent<UnityEngine.Rigidbody>().isKinematic = true; GameClock.SetMultiplier(1f); GameClock.Speed = 1f; double held = ${world} - GameClock.Ahead; GameClock.AskSource("fog.mjs", GameClock.Rank.Measurer, () => held); return 1;`;

async function thickest() {
  const f = await bring(15);
  await r('GameClock.SetMultiplier(4f); return 1;');
  await editor.until('return Sky.Instance.FogHere >= 0.999f;', { seconds: 120, every: 500, what: 'the fog at its thickest' });
  const w = Number(await r(`return GameClock.World.ToString("0.0", ${inv});`));
  await r(hold(w + 20));
  await editor.until('return Sky.Instance.FogLook >= 0.999f;', { seconds: 60, every: 500, what: 'the fog drawn at its thickest' });
  console.log(await r(`var sky = Sky.Instance; return "the fog at its thickest (forecast " + "${f.comes} to ${f.goes} s): fog " + sky.FogHere.ToString("0.000", ${inv}) + ", the weather's distance " + sky.SeeHere.ToString("0.0", ${inv}) + " m, drawn " + sky.FogSeen.ToString("0.0", ${inv}) + " m, density " + UnityEngine.RenderSettings.fogDensity.ToString("0.00000", ${inv});`));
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
    await r(`Sky.Instance.SetHour(${hour}f); Sky.noProbe = false; return 1;`);
    await editor.seconds(3);
    const rows = [];
    for (const d of [20, 30, 40, 50, 60, 80, 100, 120, 160, 200]) {
      const box = (await r(`${place} var eye = cam.transform.position; var post = UnityEngine.GameObject.Find("Fog post");
var foot = eye + f * ${d}f; foot.y = Sea.Instance.level; post.transform.SetPositionAndRotation(foot + UnityEngine.Vector3.up * 5f, UnityEngine.Quaternion.LookRotation(f));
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
    await r(`Sky.Instance.SetHour(${hour}f); Sky.noProbe = false; return 1;`);
    await editor.seconds(3);
    const rows = [];
    for (const d of [40, 80, 120, 160, 200, 240, 320]) {
      const ground = await r(`${raft} var v = Village.Instance; var home = IslandPlan.Home(1); var way = new UnityEngine.Vector3(home.villageWay.x, 0f, home.villageWay.y);
var at = v.Fire + way * ${d}f; float ground = UnityEngine.Mathf.Max(Sea.Instance.level, home.Height(new UnityEngine.Vector2(at.x, at.z)));
at.y = ground; raft.transform.SetPositionAndRotation(at, UnityEngine.Quaternion.LookRotation(-way)); raft.GetComponent<UnityEngine.Rigidbody>().position = at;
s.TestLook(() => Village.Instance.Fire + UnityEngine.Vector3.up * 1.2f); return (ground - Sea.Instance.level).ToString("0.0", ${inv});`);
      await editor.frames(60);
      const file = await shot(path.join(scratch, `glow-${hour}-${d}.png`));
      const b = (await r(`var cam = UnityEngine.Camera.main; var v = Village.Instance; var c = cam.WorldToScreenPoint(v.GlowPlace);
float far = UnityEngine.Vector3.Distance(cam.transform.position, v.Fire); float wide; float shows = Sky.Instance.GlowThrough(far, out wide);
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
  await r(`Sky.Instance.SetHour(9f); ${raftSeen('false')} return 1;`);
  const f = await bring(150);
  await r('GameClock.SetMultiplier(4f); return 1;');
  await editor.until(`int best = -1; float most = 0f; for (int k = 0; k < Sky.WallCount; k++) { float far; float t = Sky.Instance.WallAt(k, out far); if (t > 0.9f && far > 200f && far < 550f && t > most) { most = t; best = k; } } return best >= 0 && Sky.Instance.FogHere < 0.05f;`, { seconds: 240, every: 400, what: 'the grey wall within a kilometre and no fog here yet' });
  const w = Number(await r(`return GameClock.World.ToString("0.0", ${inv});`));
  await r(hold(w));
  await editor.seconds(2);
  const way = await r(`int best = 0; float near = 1e9f; for (int k = 0; k < Sky.WallCount; k++) { float far; float t = Sky.Instance.WallAt(k, out far); if (t > 0.9f && far > 200f && far < near) { near = far; best = k; } }
float a = best * UnityEngine.Mathf.PI * 2f / Sky.WallCount; ${raft} s.TestLook(() => UnityEngine.Camera.main.transform.position + new UnityEngine.Vector3(UnityEngine.Mathf.Sin(a), 0.04f, UnityEngine.Mathf.Cos(a)) * 100f);
return "the wall " + near.ToString("0", ${inv}) + " m off at " + (a * UnityEngine.Mathf.Rad2Deg).ToString("0", ${inv}) + " deg; the fog here " + Sky.Instance.FogHere.ToString("0.00", ${inv}) + ", the haze " + Sky.Instance.BankHere.haze.ToString("0.00", ${inv}) + ", seen " + Sky.Instance.FogSeen.ToString("0", ${inv}) + " m";`);
  console.log(`${way} (forecast: the wall from ${f.wall} s, the fog ${f.comes} s; now ${w} s)`);
  await editor.seconds(2);
  console.log(await shot(path.join(out, '1-fog-coming.png')));
  await r('GameClock.GiveUpSource("fog.mjs"); GameClock.SetMultiplier(4f); return 1;');
  await editor.until('return Sky.Instance.FogHere >= 0.999f;', { seconds: 240, every: 500, what: 'the fog at its thickest' });
  const w2 = Number(await r(`return GameClock.World.ToString("0.0", ${inv});`));
  await r(hold(w2 + 20));
  await editor.until('return Sky.Instance.FogLook >= 0.999f;', { seconds: 60, every: 500, what: 'the fog drawn at its thickest' });
  await r(`${raft} var v = Village.Instance; var home = IslandPlan.Home(1); var way = new UnityEngine.Vector3(home.villageWay.x, 0f, home.villageWay.y);
var at = v.DockHead + way * 20f; at.y = Sea.Instance.level; raft.transform.SetPositionAndRotation(at, UnityEngine.Quaternion.LookRotation(-way)); raft.GetComponent<UnityEngine.Rigidbody>().position = at;
s.TestLook(() => Village.Instance.Fire + UnityEngine.Vector3.up * 2f); return 1;`);
  await editor.seconds(3);
  console.log(await shot(path.join(out, '2-in-it-the-village-looms.png')));
  await r(`${raft} var sun = -Sky.Instance.sun.transform.forward; s.TestLook(() => UnityEngine.Camera.main.transform.position + sun * 100f); return 1;`);
  await editor.seconds(2);
  console.log(await shot(path.join(out, '3-in-it-the-sun.png')));
  await r(`${raft} var sun = -Sky.Instance.sun.transform.forward; sun.y = 0f; s.TestLook(() => UnityEngine.Camera.main.transform.position - sun.normalized * 100f + UnityEngine.Vector3.down * 4f); return 1;`);
  await editor.seconds(2);
  console.log(await shot(path.join(out, '4-in-it-open-water.png')));
  await r(`Sky.Instance.SetHour(5.5f); Sky.noProbe = false; ${raft} var v = Village.Instance; var home = IslandPlan.Home(1); var way = new UnityEngine.Vector3(home.villageWay.x, 0f, home.villageWay.y);
var at = v.Fire + way * 120f; at.y = UnityEngine.Mathf.Max(Sea.Instance.level, home.Height(new UnityEngine.Vector2(at.x, at.z))); raft.transform.SetPositionAndRotation(at, UnityEngine.Quaternion.LookRotation(-way)); raft.GetComponent<UnityEngine.Rigidbody>().position = at;
s.TestLook(() => Village.Instance.Fire + UnityEngine.Vector3.up * 1.2f); return 1;`);
  await editor.seconds(10);
  console.log(await shot(path.join(out, '5-the-fire-through-it-120m.png')));
  await r(`${raft} var v = Village.Instance; var home = IslandPlan.Home(1); var way = new UnityEngine.Vector3(home.villageWay.x, 0f, home.villageWay.y);
var at = v.Fire + way * 200f; at.y = Sea.Instance.level; raft.transform.SetPositionAndRotation(at, UnityEngine.Quaternion.LookRotation(-way)); raft.GetComponent<UnityEngine.Rigidbody>().position = at; return 1;`);
  await editor.seconds(10);
  console.log(await shot(path.join(out, '6-the-fire-through-it-200m.png')));
  execFileSync(machine.python, [path.join(root, 'tools', 'views', 'sheet.py'), out], { stdio: 'ignore' });
  console.log(path.join(out, 'sheet.png'));
  await r(`${raftSeen('true')} return 1;`);
}

try {
  await take(`fog.mjs ${args[0]}`);
  if (args[0] === 'tell') await tell();
  else if (args[0] === 'glow') await glow();
  else if (args[0] === 'shots') await shots(args[1] ?? 'fog-shots');
  else { console.log(usage); process.exit(1); }
  await r(`GameClock.GiveUpSource("fog.mjs"); GameClock.SetMultiplier(1f); ${raft} raft.GetComponent<UnityEngine.Rigidbody>().isKinematic = false; return 1;`).catch(() => { });
  if (args.includes('--stop')) await editor.stopPlay();
} catch (e) {
  editor.fail(e);
}
