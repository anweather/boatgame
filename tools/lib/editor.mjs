// Drives the open Unity Editor on this project through the `unity` command line: always this project's Editor, waits with a deadline, and a clear error when it does not answer. Play mode is always begun with the Game view's gizmos off (T24), so no tool's film or picture shows the speakers' icons. A snippet given to evaluate may run twice (seen with B293's line: a toggle called once came back undone), so code that changes the game must be safe to run again (set a state, guard a toggle by the state it changes).
import { execFile } from 'node:child_process';
import { unityDir } from './machine.mjs';

const wait = (ms) => new Promise((r) => setTimeout(r, ms));

export class EditorError extends Error { }

export function run(args, { timeoutSeconds = 60 } = {}) {
  return new Promise((resolve) => {
    execFile('unity', args, {
      cwd: unityDir,
      env: { ...process.env, UNITY_PROJECT_PATH: unityDir, UNITY_NO_BANNER: '1' },
      maxBuffer: 1 << 28,
      timeout: (timeoutSeconds + 15) * 1000,
      windowsHide: true,
    }, (error, stdout, stderr) => resolve({ code: error ? (error.code ?? 1) : 0, out: stdout.toString(), err: stderr.toString() }));
  });
}

export function command(name, args = [], { timeoutSeconds = 60 } = {}) {
  return run(['command', '--no-banner', '--project-path', unityDir, '--result-only', '--timeout', String(timeoutSeconds), ...name.split(' '), ...args], { timeoutSeconds });
}

export function parseResult(text) {
  const t = text.trim();
  try {
    const v = JSON.parse(t);
    if (v && typeof v === 'object' && v.success === false) return { ok: false, value: null, error: (v.errors ?? []).map((e) => e.message).join('; ') || t };
    return { ok: true, value: v };
  } catch {
    return { ok: t.length > 0, value: t };
  }
}

export async function evaluate(code, { timeoutSeconds = 60 } = {}) {
  const r = await command('eval', ['--', code], { timeoutSeconds });
  const p = parseResult(r.out);
  if (r.code !== 0 || !p.ok) throw new EditorError(`the Editor did not run the code: ${p.error ?? (r.out.trim() || r.err.trim() || `exit ${r.code}`)}`);
  return p.value;
}

export async function script(code, { timeoutSeconds = 60 } = {}) {
  const r = await command('script eval', ['--', '--code', code], { timeoutSeconds });
  const p = parseResult(r.out);
  if (r.code !== 0 || !p.ok) throw new EditorError(`the Editor did not run the script: ${p.error ?? (r.out.trim() || r.err.trim() || `exit ${r.code}`)}`);
  return p.value;
}

export async function tryEvaluate(code, options) {
  try { return await evaluate(code, options); } catch { return undefined; }
}

export const text = (v) => (v === undefined || v === null ? '' : typeof v === 'string' ? v : JSON.stringify(v));
export const yes = (v) => v === true || v === 1 || v === 'true' || v === 'True' || v === '1';

export async function until(code, { seconds = 120, every = 1000, what = code } = {}) {
  const end = Date.now() + seconds * 1000;
  for (;;) {
    if (yes(await tryEvaluate(code))) return;
    if (Date.now() > end) throw new EditorError(`waited ${seconds} s and the Editor never had: ${what}`);
    await wait(every);
  }
}

export async function ready({ seconds = 300 } = {}) {
  const r = await run(['status', '--no-banner', '--project-path', unityDir, '--until-ready', '--timeout', String(seconds)], { timeoutSeconds: seconds });
  if (r.code !== 0) throw new EditorError(`no Editor open on ${unityDir} answered within ${seconds} s (open it with Unity 6000.3.27f1)`);
}

export async function answers({ seconds = 180 } = {}) {
  const end = Date.now() + seconds * 1000;
  for (;;) {
    if ((await tryEvaluate('return 1;', { timeoutSeconds: 20 })) === 1) return;
    if (Date.now() > end) throw new EditorError(`the Editor on ${unityDir} did not answer for ${seconds} s`);
    await ready({ seconds: Math.max(10, Math.round((end - Date.now()) / 1000)) }).catch(() => { });
    await wait(2000);
  }
}

const busy = async () => (await tryEvaluate('return UnityEditor.EditorApplication.isCompiling || UnityEditor.EditorApplication.isUpdating;', { timeoutSeconds: 20 })) !== false;

export async function settle({ startWithin = 8, seconds = 600 } = {}) {
  const start = Date.now() + startWithin * 1000;
  while (Date.now() < start && !(await busy())) await wait(500);
  const end = Date.now() + seconds * 1000;
  let quiet = 0;
  while (quiet < 2) {
    if (Date.now() > end) throw new EditorError(`the Editor on ${unityDir} was still compiling after ${seconds} s`);
    quiet = (await busy()) ? 0 : quiet + 1;
    await wait(1000);
  }
  await answers();
}

export async function refresh() {
  await tryEvaluate('UnityEditor.AssetDatabase.Refresh(); return 1;', { timeoutSeconds: 120 });
  await settle();
}

export const madeGone = (name) => `foreach (var d in UnityEngine.InputSystem.InputSystem.devices.ToArray()) if (d.name.StartsWith("${name}")) UnityEngine.InputSystem.InputSystem.RemoveDevice(d);`;
export const padsAside = (pad) => `foreach (var g in UnityEngine.InputSystem.Gamepad.all.ToArray()) if (g != ${pad}) UnityEngine.InputSystem.InputSystem.DisableDevice(g); ${pad}.MakeCurrent();`;
export const padsBack = 'foreach (var d in UnityEngine.InputSystem.InputSystem.devices) if (d is UnityEngine.InputSystem.Gamepad && !d.enabled) UnityEngine.InputSystem.InputSystem.EnableDevice(d);';
export const autoTick = (on) => command('editor set_auto_tick', ['--enabled', String(on)]);
export const stopPlay = () => command('editor.playmode stop');
export const menu = (path, timeoutSeconds = 900) => command('editor invoke_menu', ['--path', path], { timeoutSeconds });
export const playing = async () => yes(await tryEvaluate('return UnityEngine.Application.isPlaying;'));

export const scene = 'Assets/Boat/Scenes/SailingTest.unity';

export async function openScene() {
  const open = await evaluate('return UnityEngine.SceneManagement.SceneManager.GetActiveScene().path;');
  if (open === '') await evaluate(`UnityEditor.SceneManagement.EditorSceneManager.OpenScene("${scene}"); return 1;`);
}

export const gizmos = (on) => evaluate(`var t = typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.GameView"); foreach (var w in UnityEngine.Resources.FindObjectsOfTypeAll(t)) t.GetProperty("drawGizmos", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic).SetValue(w, ${on}); return 1;`);

export const gizmosShown = async () => yes(await tryEvaluate('var t = typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.GameView"); foreach (var w in UnityEngine.Resources.FindObjectsOfTypeAll(t)) if ((bool)t.GetProperty("drawGizmos", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic).GetValue(w)) return true; return false;'));

export async function play({ when = 'UnityEngine.Application.isPlaying && UnityEngine.Time.time > 2f', seconds = 240 } = {}) {
  await autoTick(true);
  await gizmos(false);
  if (!(await playing())) {
    await openScene();
    await command('editor.playmode start', ['--run-in-background', 'true']);
  }
  await until(when, { seconds, what: 'Play mode begun' });
}

export async function begun({ seconds = 120 } = {}) {
  await evaluate('Castaway.Instance.Begin(); return 1;');
  await until('return Castaway.Instance.CanSkip;', { seconds, what: 'the game begun and the skips ready' });
}

export async function frames(n) {
  const from = await evaluate('return UnityEngine.Time.frameCount;');
  await until(`return UnityEngine.Time.frameCount >= ${from + n};`, { seconds: 120, every: 100 });
}

export async function seconds(s) {
  const from = await evaluate('return UnityEngine.Time.time;');
  await until(`return UnityEngine.Time.time >= ${from + s}f;`, { seconds: s * 20 + 60, every: 300 });
}

export async function capture(file) {
  const r = await command('capture', ['--', 'game_view', '--output-path', file], { timeoutSeconds: 60 });
  return r.out.includes('savedPath');
}

export async function errors(level = 'error') {
  const r = await command('console get', ['--level', level], { timeoutSeconds: 60 });
  try { return (JSON.parse(r.out).entries ?? []).map((e) => e.message ?? ''); } catch { return []; }
}

export const csErrors = (messages) => [...new Set(messages.map((m) => (m ?? '').split('\n')[0]).filter((m) => /error CS\d+/i.test(m)))].sort();

export async function compileErrors() {
  let cs = csErrors(await errors());
  if (cs.length || !yes(await tryEvaluate('return UnityEditor.EditorUtility.scriptCompilationFailed;'))) return cs;
  await tryEvaluate('UnityEditor.Compilation.CompilationPipeline.RequestScriptCompilation(); return 1;');
  await settle();
  cs = csErrors(await errors());
  return cs.length ? cs : ['the Editor says its scripts failed to compile (EditorUtility.scriptCompilationFailed) and its console holds no error line'];
}

export const renderGraphs = (e) => /Render Graph Execution error|ZBinningJob/.test(e.message ?? '') || /ReflectionProbeManager/.test(e.stackTrace ?? '');
const notOurs = (e) => /Starter Assets|RobotKit|UnityEditor\.Search|Failed to handle \/api\//.test(`${e.message ?? ''}\n${e.stackTrace ?? ''}`);

export const withWhere = (e) => {
  const where = (e.stackTrace ?? '').split('\n').find((l) => /\(at Assets\/Boat\//.test(l));
  return `${e.message ?? ''}${where ? ` [${where.trim()}]` : ''}`;
};

export const toolBegan = new Date();

export function ownErrors(entries, since = toolBegan) {
  const mine = entries.filter((e) => !notOurs(e) && !(since && e.timestampUtc && new Date(e.timestampUtc) < since));
  return { ours: mine.filter((e) => !renderGraphs(e)).map(withWhere), renderGraph: mine.filter(renderGraphs).length };
}

export async function gameErrors({ since = toolBegan } = {}) {
  const r = await command('console get', ['--level', 'error'], { timeoutSeconds: 60 });
  let entries = [];
  try { entries = JSON.parse(r.out).entries ?? []; } catch { }
  return ownErrors(entries, since);
}

export async function allLogs() {
  const r = await command('console get', [], { timeoutSeconds: 60 });
  try { return (JSON.parse(r.out).entries ?? []).map((e) => e.message ?? ''); } catch { return []; }
}

const said = (e) => (e instanceof EditorError ? e.message : e?.stack ?? String(e));

export function failed(e) {
  console.error(`failed: ${said(e)}`);
  process.exitCode = 1;
}

export function fail(e) {
  console.error(said(e));
  process.exit(1);
}
