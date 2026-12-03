#!/usr/bin/env node
// The Editor's view out of Play mode against the game's (B58): the scene opened afresh with the clock held, the Game view taken from the scene's camera; then in Play mode the same camera, clock and hour, taken twice; how far the clouds and the sea's colour differ, and the drawn sea's highest point in view against the waves' highest crest.
import { mkdirSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../lib/editor.mjs';
import { take } from '../lib/lock.mjs';

const usage = `node tools/views/editview.mjs <folder> [--clock 600]
  edit.png (out of Play mode), play-1.png and play-2.png (in Play mode, 30 frames apart, the boats and the fires' smoke hidden), and the numbers`;
const args = process.argv.slice(2);
if (!args[0] || args[0] === '--help' || args[0] === '-h') { console.log(usage); process.exit(args[0] ? 0 : 1); }
const out = path.resolve(args[0]);
const at = args.indexOf('--clock');
const clock = Number(at >= 0 ? args[at + 1] : 600);
mkdirSync(out, { recursive: true });

const r = async (code, timeoutSeconds = 60) => editor.text(await editor.evaluate(code, { timeoutSeconds }));
const file = (name) => path.join(out, `${name}.png`).replace(/\\/g, '/');
const tick = async (n) => { for (let i = 0; i < n; i++) await editor.tryEvaluate('UnityEditorInternal.InternalEditorUtility.RepaintAllViews(); return 1;'); };
const shot = async (name) => {
  if (!(await editor.capture(file(name)))) throw new Error(`capture failed: ${name}`);
};

const highest = `var sea = SeaInScene.Handed.InScene;
var cam = UnityEngine.Camera.main;
var cs = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.ComputeShader>("Assets/Boat/Editor/SurfCheck.compute");
if (sea == null || cam == null || cs == null) return "no sea, camera or SurfCheck";
var (ox, oz) = sea.Origin;
var rest = new System.Collections.Generic.List<UnityEngine.Vector2>();
var spacing = new System.Collections.Generic.List<float>();
for (float z = -150f; z <= 150f; z += 1f)
    for (float x = -150f; x <= 150f; x += 1f)
    {
        var w = new UnityEngine.Vector3((float)ox + x, sea.level, (float)oz + z);
        var v = cam.WorldToViewportPoint(w);
        if (v.z <= 0f || v.x < 0f || v.x > 1f || v.y < 0f || v.y > 1f) continue;
        float rr = UnityEngine.Mathf.Max(UnityEngine.Mathf.Abs(x), UnityEngine.Mathf.Abs(z));
        rest.Add(new UnityEngine.Vector2(x, z));
        spacing.Add(sea.fineStep + UnityEngine.Mathf.Max(0f, rr - sea.fineHalf) * (sea.growth - 1f));
    }
int n = rest.Count;
var restBuffer = new UnityEngine.ComputeBuffer(n, 8);
var drawnBuffer = new UnityEngine.ComputeBuffer(n, 16);
restBuffer.SetData(rest);
int kernel = cs.FindKernel("Surface");
cs.SetBuffer(kernel, "_Rest", restBuffer);
cs.SetBuffer(kernel, "_Drawn", drawnBuffer);
cs.SetFloat("_Spacing", sea.fineStep);
cs.SetInt("_Count", n);
cs.Dispatch(kernel, (n + 31) / 32, 1, 1);
var drawn = new UnityEngine.Vector4[n];
drawnBuffer.GetData(drawn);
restBuffer.Release();
drawnBuffer.Release();
float top = float.MinValue;
foreach (var d in drawn) top = UnityEngine.Mathf.Max(top, d.y);
var w0 = sea.Waves;
float crest = 0f;
for (int i = 0; i < w0.drawn; i++) crest += w0.waves[i].a;
float most = 0f;
foreach (var b in UnityEngine.Shader.GetGlobalFloatArray("_SeaRoughBy9") ?? new float[] { 1f }) most = UnityEngine.Mathf.Max(most, b);
return "drawn sea in view: " + n + " points, highest " + (top - sea.level).ToString("0.00") + " m over the sea's level; the waves drawn " + UnityEngine.Shader.GetGlobalInt("_SeaWaveCount") + ", their highest crest (every wave's height summed) " + crest.ToString("0.00") + " m, " + (crest * UnityEngine.Mathf.Max(most, 1f)).ToString("0.00") + " m at the roughest";`;

const measure = (horizon) => `UnityEngine.Texture2D Load(string p) { var t = new UnityEngine.Texture2D(2, 2); t.LoadImage(System.IO.File.ReadAllBytes(p)); return t; }
var edit = Load("${file('edit')}");
var p1 = Load("${file('play-1')}");
var p2 = Load("${file('play-2')}");
int w = edit.width, h = edit.height;
if (p1.width != w || p2.width != w || p1.height != h || p2.height != h) return "the pictures differ in size";
var e = edit.GetPixels32(); var a = p1.GetPixels32(); var b = p2.GetPixels32();
int horizon = (int)(${horizon}f * h), margin = h / 30;
double Diff(UnityEngine.Color32[] x, UnityEngine.Color32[] y, int from, int to)
{
    double s = 0; long c = 0;
    for (int j = System.Math.Max(from, 0); j < System.Math.Min(to, h); j++)
        for (int i = 0; i < w; i++) { var p = x[j * w + i]; var q = y[j * w + i]; s += System.Math.Abs(p.r - q.r) + System.Math.Abs(p.g - q.g) + System.Math.Abs(p.b - q.b); c += 3; }
    return s / c;
}
UnityEngine.Vector3 Mean(UnityEngine.Color32[] x, int from, int to)
{
    double r = 0, g = 0, bl = 0; long c = 0;
    for (int j = System.Math.Max(from, 0); j < System.Math.Min(to, h); j++)
        for (int i = 0; i < w; i++) { var p = x[j * w + i]; r += p.r; g += p.g; bl += p.b; c++; }
    return new UnityEngine.Vector3((float)(r / c), (float)(g / c), (float)(bl / c));
}
string F(double v) => v.ToString("0.00");
string C(UnityEngine.Vector3 v) => "(" + v.x.ToString("0") + ", " + v.y.ToString("0") + ", " + v.z.ToString("0") + ")";
int skyFrom = horizon + margin, seaTo = horizon - margin;
var me = Mean(e, 0, seaTo); var m1 = Mean(a, 0, seaTo); var m2 = Mean(b, 0, seaTo);
float Off(UnityEngine.Vector3 x, UnityEngine.Vector3 y) => (UnityEngine.Mathf.Abs(x.x - y.x) + UnityEngine.Mathf.Abs(x.y - y.y) + UnityEngine.Mathf.Abs(x.z - y.z)) / 3f;
return "the sky (rows " + skyFrom + " to " + h + " of " + h + "): edit against play " + F(Diff(e, a, skyFrom, h)) + " a pixel; play against play " + F(Diff(a, b, skyFrom, h))
    + "\\nthe sea (rows 0 to " + seaTo + "): mean colour edit " + C(me) + ", play " + C(m1) + " and " + C(m2) + "; edit off play by " + F(Off(me, m1)) + ", play off play by " + F(Off(m1, m2))
    + "; a pixel, edit against play " + F(Diff(e, a, 0, seaTo)) + ", play against play " + F(Diff(a, b, 0, seaTo));`;

try {
  await take('editview.mjs');
  await editor.ready();
  await editor.answers();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { what: 'Play mode stopped' }); }
  await r(`GameClock.AskSource("editview.mjs", GameClock.Rank.Measurer, () => (double)${clock}); UnityEditor.SceneManagement.EditorSceneManager.OpenScene("${editor.scene}"); return 1;`);
  await tick(6);
  const pose = await r(`var c = UnityEngine.Camera.main; var t = c.transform; var flat = UnityEngine.Vector3.ProjectOnPlane(t.forward, UnityEngine.Vector3.up).normalized;
var hz = c.WorldToViewportPoint(t.position + flat * 20000f).y;
return t.position.x + " " + t.position.y + " " + t.position.z + " " + t.eulerAngles.x + " " + t.eulerAngles.y + " " + t.eulerAngles.z + " " + c.fieldOfView + " " + SkyInScene.Handed.InScene.hour + " " + hz;`);
  const [x, y, z, rx, ry, rz, fov, hour, horizon] = pose.split(' ');
  console.log(`edit mode: the scene's camera at (${x}, ${y}, ${z}) turned (${rx}, ${ry}, ${rz}), ${fov} deg, the hour ${hour}, the clock ${clock} s`);
  await shot('edit');
  console.log(`edit mode: ${await r(highest)}`);
  await r('GameClock.GiveUpSource("editview.mjs"); return 1;');

  await editor.play();
  await r(`var h = UnityEngine.Object.FindFirstObjectByType<Helm>(); h.Aboard(false); h.overview.enabled = false;
var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false;
foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) foreach (var x in b.GetComponentsInChildren<UnityEngine.Renderer>()) x.enabled = false;
foreach (var x in UnityEngine.Object.FindObjectsByType<UnityEngine.Renderer>(UnityEngine.FindObjectsSortMode.None)) if (x.sharedMaterial != null && (x.sharedMaterial.shader.name.Contains("Smoke") || x.sharedMaterial.shader.name.Contains("Flame"))) x.enabled = false;
GameClock.AskSource("editview.mjs", GameClock.Rank.Measurer, () => (double)${clock}); SkyInScene.Handed.InScene.SetHour(${hour}f);
var c = UnityEngine.Camera.main; c.transform.SetPositionAndRotation(new UnityEngine.Vector3(${x}f, ${y}f, ${z}f), UnityEngine.Quaternion.Euler(${rx}f, ${ry}f, ${rz}f)); c.fieldOfView = ${fov}f; return 1;`);
  await editor.frames(90);
  await shot('play-1');
  await editor.frames(30);
  await shot('play-2');
  console.log(`play mode: ${await r(highest)}`);
  await r('GameClock.GiveUpSource("editview.mjs"); return 1;');
  await editor.stopPlay();
  await editor.until('return !UnityEngine.Application.isPlaying;', { what: 'Play mode stopped' });
  console.log(await r(measure(horizon)));
} catch (e) { editor.fail(e); }
