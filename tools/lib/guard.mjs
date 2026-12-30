// What every guard shares (T44, tools/check/guards.mjs): a guard's verdict from its number and its limit, the line it prints, Play mode begun afresh for it, the C# it runs in the Editor, a short film from one's own eyes or from beside, another tool run as a guard, and the results read and compared.
import { spawn, spawnSync } from 'node:child_process';
import { closeSync, existsSync, mkdirSync, mkdtempSync, openSync, readdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import * as editor from './editor.mjs';
import { root } from './machine.mjs';

export const wait = (ms) => new Promise((r) => setTimeout(r, ms));

export function verdict(r) {
  if (r.error) return { ...r, pass: false };
  if (r.value === undefined || r.value === null || Number.isNaN(r.value)) return { ...r, pass: r.pass ?? false };
  let pass = r.pass ?? true;
  if (r.max !== undefined) pass &&= r.value <= r.max;
  if (r.min !== undefined) pass &&= r.value >= r.min;
  return { ...r, pass };
}

const num = (v) => (typeof v === 'number' ? (Math.abs(v) >= 100 || Number.isInteger(v) ? v.toFixed(0) : Math.abs(v) >= 10 ? v.toFixed(1) : v.toFixed(3)) : String(v));

export function limitText(r) {
  const u = r.unit ? ` ${r.unit}` : '';
  if (r.max !== undefined && r.min !== undefined) return `${num(r.min)} to ${num(r.max)}${u}`;
  if (r.max !== undefined) return `at most ${num(r.max)}${u}`;
  if (r.min !== undefined) return `at least ${num(r.min)}${u}`;
  return r.limit ?? '';
}

export function line(r) {
  const u = r.unit ? ` ${r.unit}` : '';
  const said = r.error ? `could not be measured: ${r.error}` : `${num(r.value)}${u} (${limitText(r)})`;
  return `${r.pass ? 'PASS' : 'FAIL'} ${r.name}: ${said}${r.film ? `; film ${r.film}` : ''}`;
}

export function compare(now, before, asked) {
  const was = new Map((before ?? []).map((r) => [r.name, r]));
  const ran = new Set(now.map((r) => r.name));
  const judged = now.map((r) => {
    const b = was.get(r.name);
    if (!b) return { ...r, change: 'new' };
    if (b.pass && !r.pass) return { ...r, change: 'broke', before: b.value };
    if (!b.pass && r.pass) return { ...r, change: 'mended', before: b.value };
    return { ...r, change: 'same', before: b.value };
  });
  const missing = (asked ?? [...was.keys()]).filter((name) => !ran.has(name)).map((name) => {
    const b = was.get(name);
    return { name, task: b?.task, what: b?.what, unit: b?.unit, build: b?.build, pass: false, notRun: true, change: 'not run', ...(b ? { before: b.value } : {}) };
  });
  return [...judged, ...missing];
}

export const readResults = (file) => { try { return JSON.parse(readFileSync(file, 'utf8')).results ?? []; } catch { return null; } };

export const inv = 'System.Globalization.CultureInfo.InvariantCulture';

export function evaluator(pre = '') {
  return async (code, o) => editor.text(await editor.evaluate(`var inv = System.Globalization.CultureInfo.InvariantCulture; var up = UnityEngine.Vector3.up; var s = Sailor.Mine; ${pre} ${code}`, { timeoutSeconds: 120, ...o }));
}

export async function fresh({ when = 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sailor.Mine != null && Sailor.Mine.boat != null && Village.Instance != null && Islands.Instance != null', hour = 10 } = {}) {
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when, seconds: 300 });
  await editor.evaluate(`SkyInScene.Handed.InScene.SetHour(${hour}f); var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false; var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (fm != null) fm.show = false; return 1;`);
}

export async function stop() {
  await editor.stopPlay().catch(() => { });
  await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 60 }).catch(() => { });
}

export function encode(frames, mp4, fps = 30) {
  const n = existsSync(frames) ? readdirSync(frames).filter((f) => /^f\d+\.jpg$/.test(f)).length : 0;
  if (!n) return null;
  const r = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', String(fps), '-i', path.join(frames, 'f%04d.jpg'), '-c:v', 'libx264', '-pix_fmt', 'yuv420p', '-crf', '28', mp4], { stdio: 'inherit' });
  if (r.status !== 0) return null;
  rmSync(frames, { recursive: true, force: true });
  return mp4;
}

export const besideCamera = (follow = 's.view.transform', side = 2.4, back = 1.2, rise = 0.6) => `var cam = new UnityEngine.GameObject("Guard beside camera").AddComponent<UnityEngine.Camera>(); cam.depth = 100f; cam.fieldOfView = 55f; cam.nearClipPlane = 0.05f;
UnityEditor.EditorApplication.CallbackFunction f = null;
f = () => { if (cam == null || !UnityEngine.Application.isPlaying || Sailor.Mine == null) { UnityEditor.EditorApplication.update -= f; if (cam != null) UnityEngine.Object.Destroy(cam.gameObject); return; }
  var t = ${follow}; var fwd = t.forward; fwd.y = 0f; if (fwd.sqrMagnitude < 1e-4f) fwd = UnityEngine.Vector3.forward; fwd.Normalize(); var right = new UnityEngine.Vector3(fwd.z, 0f, -fwd.x);
  var at = t.position; var from = at + right * ${side}f - fwd * ${back}f + UnityEngine.Vector3.up * ${rise}f; cam.transform.SetPositionAndRotation(from, UnityEngine.Quaternion.LookRotation(at - UnityEngine.Vector3.up * 0.7f - from, UnityEngine.Vector3.up)); };
System.AppDomain.CurrentDomain.SetData("guard.beside", f); UnityEditor.EditorApplication.update += f; return 1;`;

const besideGone = 'var f = (UnityEditor.EditorApplication.CallbackFunction)System.AppDomain.CurrentDomain.GetData("guard.beside"); if (f != null) UnityEditor.EditorApplication.update -= f; var c = UnityEngine.GameObject.Find("Guard beside camera"); if (c != null) UnityEngine.Object.Destroy(c); return 1;';

export async function film(folder, name, { seconds = 6, beside = false, follow, during } = {}) {
  mkdirSync(folder, { recursive: true });
  const frames = path.join(folder, `${name}-frames`);
  rmSync(frames, { recursive: true, force: true });
  if (beside) await editor.evaluate(`var s = Sailor.Mine; ${besideCamera(follow)}`);
  await editor.evaluate(`var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); fm.show = false; fm.Record(@"${frames}", ${seconds}f, 30f); return 1;`);
  const doing = during ? during() : Promise.resolve();
  await editor.until('return !UnityEngine.Object.FindFirstObjectByType<FrameMeter>().IsRecording;', { seconds: seconds * 40 + 120, what: 'the film finished' });
  await doing;
  if (beside) await editor.evaluate(besideGone);
  const shot = readdirSync(frames).filter((f) => /^f\d+\.jpg$/.test(f)).length;
  return encode(frames, path.join(folder, `${name}.mp4`), Math.max(1, Math.min(30, Math.round(shot / seconds))));
}

export function runTool(script, args = [], { timeoutSeconds = 1800 } = {}) {
  const folder = mkdtempSync(path.join(tmpdir(), 'guard-')), file = path.join(folder, 'said.txt'), said = openSync(file, 'a');
  return new Promise((resolve, reject) => {
    const child = spawn(process.execPath, [path.join(root, 'tools', script), ...args], { cwd: root, env: process.env, windowsHide: true, stdio: ['pipe', said, said] });
    let stopped = '';
    const timer = setTimeout(() => { child.kill('SIGKILL'); stopped = `\n(stopped after ${timeoutSeconds} s)`; }, timeoutSeconds * 1000);
    child.on('error', reject);
    child.on('exit', (code) => { clearTimeout(timer); resolve({ code: code ?? 1, out: readFileSync(file, 'utf8') + stopped }); });
  }).finally(() => { closeSync(said); rmSync(folder, { recursive: true, force: true }); });
}

export function okLines(out) {
  const lines = out.split(/\r?\n/);
  return { ok: lines.filter((l) => /^ok\s/.test(l)).length, not: lines.filter((l) => /^NOT\s/.test(l)), all: lines };
}

export function wrapped({ name, task, what, unit = 'checks not met', order = 60, tool, args = [], filmArgs = null, measure, editorTool = true, build = false, timeoutSeconds = 1800 }) {
  return {
    name, task, what, unit, order, editor: editorTool, build,
    async run(ctx) {
      const r = await runTool(tool, typeof args === 'function' ? args(ctx) : args, { timeoutSeconds });
      if (ctx.folder && existsSync(ctx.folder)) writeFileSync(path.join(ctx.folder, 'tool.txt'), r.out);
      const m = (measure ?? notMet)(r.out, r.code, ctx);
      return { lines: m.lines ?? [], ...m, pass: (m.pass ?? true) && (m.ignoreExit || r.code === 0) };
    },
    film: filmArgs ? async (ctx) => {
      await runTool(tool, filmArgs(ctx.folder), { timeoutSeconds });
      const mp4 = existsSync(ctx.folder) ? readdirSync(ctx.folder, { recursive: true }).filter((f) => String(f).endsWith('.mp4')) : [];
      return mp4.length ? path.join(ctx.folder, String(mp4[0])) : ctx.folder;
    } : null,
  };
}

export function whyItFell(all) {
  const from = all.findLastIndex((l) => /^(ok|NOT)\s/.test(l)) + 1;
  return all.slice(from).find((l) => /^failed:|^the Editor |^no Editor |^waited \d|\w*(Error|Exception)\b/.test(l))?.trim();
}

export function notMet(out, code) {
  const { ok, not, all } = okLines(out);
  const last = all.filter((l) => l.trim()).at(-1) ?? '';
  const why = code !== 0 ? whyItFell(all) : undefined;
  const fell = code !== 0 && !not.length, none = !fell && !ok && !not.length;
  return { value: not.length + (fell || none ? 1 : 0), max: 0, lines: [`${ok} met, ${not.length} not`, ...not.map((l) => l.trim()), ...(why && why !== last.trim() ? [why.slice(0, 240)] : []), ...(fell ? [last.trim().slice(0, 240)] : []), ...(none ? ['no check met: the tool checked nothing'] : [])] };
}
