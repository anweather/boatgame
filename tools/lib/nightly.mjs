// The nightly run's report (T42, tools/make/nightly.mjs): the night's name, which commits count as changes, and the page made from a night's folder against the last night's: what failed first, the guards' numbers against last night's, each stop's film beside last night's, the golden views that moved and those off the rails (T159: only these fail), two players, the frame rate, the errors in every game's log (those the games wrote in the night's subfolders and game-*.log, not the tools' own output), the commits since; and the one line for summary.md.
import { existsSync, readdirSync, readFileSync } from 'node:fs';
import path from 'node:path';
import { exceptions } from '../check/guards/errors.mjs';
import { compare as compareGuards } from './guard.mjs';
import { developBranch, retiredBranches } from './branches.mjs';

export function nightOf(d, taken = () => false) {
  const day = `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}-${String(d.getDate()).padStart(2, '0')}`;
  return taken(day) ? `${day}-${String(d.getHours()).padStart(2, '0')}${String(d.getMinutes()).padStart(2, '0')}` : day;
}

export const gitChanges = (log) => log.split(/\r?\n/).filter((l) => l.trim());

const readJson = (f, d = null) => { try { return JSON.parse(readFileSync(f, 'utf8')); } catch { return d; } };
const read = (f) => { try { return readFileSync(f, 'utf8'); } catch { return ''; } };
const esc = (s) => String(s ?? '').replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;');
const rel = (from, to) => path.relative(from, to).split(path.sep).join('/');

export function benchRows(csv) {
  const lines = csv.split(/\r?\n/).filter((l) => l && !l.startsWith('#'));
  if (!lines.length) return {};
  const keys = lines[0].split(',');
  const fi = keys.indexOf('fps');
  return Object.fromEntries(lines.slice(1).map((l) => l.split(',')).filter((r) => r[0]).map((r) => [r[0], Number(r[fi])]));
}

export function lineDrops(now, lines, share = 0.07) {
  return Object.entries(now).filter(([v, fps]) => lines.views[v] && fps < lines.views[v] * (1 - share)).map(([v, fps]) => ({ view: v, fps, before: lines.views[v], against: 'its line' }));
}

export function benchDrops(now, before, share = 0.07) {
  return Object.entries(now).filter(([v, fps]) => before[v] && fps < before[v] * (1 - share)).map(([v, fps]) => ({ view: v, fps, before: before[v] }));
}

function logs(folder) {
  const found = [];
  const walk = (d) => { for (const e of readdirSync(d, { withFileTypes: true })) { const p = path.join(d, e.name); if (e.isDirectory()) walk(p); else if (/\.log$/.test(e.name) && e.name !== 'nightly.log') found.push(p); } };
  if (existsSync(folder)) walk(folder);
  return found;
}

export function editorsOf(unityFolder, processes) {
  const want = path.resolve(unityFolder).toLowerCase().replace(/[\/]+$/, '');
  return processes.filter((p) => {
    const m = /-projectpath\s+(?:"([^"]+)"|(\S+))/i.exec(p.commandLine ?? '');
    return m && path.resolve(m[1] ?? m[2]).toLowerCase().replace(/[\/]+$/, '') === want;
  }).map((p) => p.pid);
}

export const unmovedDays = 3;

export const desktopLockFile = 'C:\\Users\\Andrew\\Development\\desktop-lock.txt';

export function desktopHolder(text) {
  const line = String(text ?? '').split(/\r?\n/).map((l) => l.trim()).find(Boolean);
  return line ?? null;
}

export function lineFault({ branch, tipTime, now = new Date(), days = unmovedDays }) {
  if (retiredBranches.includes(branch)) return `the nightly's line ${branch} is retired (the work line is ${developBranch}): reinstall it with node tools/make/nightly-install.mjs install`;
  const idle = (now.getTime() - new Date(tipTime).getTime()) / 86400000;
  if (idle >= days) return `the nightly's line ${branch} has not moved for ${Math.floor(idle)} days (its tip from ${new Date(tipTime).toISOString().slice(0, 10)}): is it still the work line (${developBranch})?`;
  return null;
}

export const listedGuards = (text) => String(text ?? '').split(/\r?\n/).map((l) => l.trim().split(/\s+/)[0]).filter(Boolean);

export function waitedForLock(text) {
  const lines = String(text ?? '').split(/\r?\n/).filter((l) => /graphics lock: /.test(l));
  const last = lines[lines.length - 1] ?? '';
  return /\(stopped after \d+ min\)/.test(text ?? '') && /graphics lock: waiting for /.test(last);
}

export function nightData({ out, before, night, tip, steps, minutes, lines = null, asked = null }) {
  const guards = readJson(path.join(out, 'guards', 'guards.json'), { results: [] }).results;
  const lastGuards = before ? readJson(path.join(before, 'guards', 'guards.json'), { results: [] }).results : [];
  const golden = readJson(path.join(out, 'golden', 'compare', 'compare.json'), { results: [] }).results;
  const stops = readJson(path.join(out, 'films', 'stops.json'), []);
  const bench = benchRows(read(path.join(out, 'bench.csv')));
  const lastBench = before ? benchRows(read(path.join(before, 'bench.csv'))) : {};
  const errorLogs = logs(out).filter((f) => path.dirname(f) !== out || /^game-/.test(path.basename(f))).map((f) => ({ file: f, found: exceptions(read(f)) })).filter((x) => x.found.length);
  const net = Object.fromEntries(Object.entries(steps).filter(([k]) => k.startsWith('net-')).map(([k, v]) => [k.slice(4), v.waited ? 'waited' : v.code]));
  return {
    night, tip, minutes: Math.round(minutes),
    build: steps.build ? steps.build.code === 0 : null,
    guards: compareGuards(guards, lastGuards, steps.guards && steps.guards.code !== 0 && !steps.guards.waited ? asked ?? undefined : guards.map((g) => g.name)),
    golden,
    stops,
    net,
    bench, lastBench, lines: lines?.views ?? null, drops: lines ? lineDrops(bench, lines) : benchDrops(bench, lastBench),
    unmeasured: lines && steps.bench ? Object.keys(lines.views).filter((v) => bench[v] === undefined) : [],
    errors: errorLogs,
    steps: Object.fromEntries(Object.entries(steps).map(([k, v]) => [k, { code: v.code, minutes: Math.round(v.minutes * 10) / 10, ...(v.waited ? { waited: true } : {}), ...(/\(stopped after \d+ min\)/.test(v.text ?? '') ? { stopped: true } : {}) }])),
  };
}

export function failures(n) {
  const f = [];
  if (n.build === false) f.push('the build failed');
  for (const g of n.guards.filter((x) => !x.pass && !x.notRun)) f.push(`guard ${g.name}${g.task ? ` (${g.task})` : ''}${g.change === 'broke' ? ', broken since last night' : ''}: ${g.error ? `could not be measured: ${g.error}` : `${g.value}${g.unit ? ` ${g.unit}` : ''}`}`);
  const notRun = n.guards.filter((g) => g.notRun);
  if (notRun.length) f.push(`${notRun.length} guards NOT run: the guards step ${n.steps.guards?.stopped ? 'was stopped at its deadline' : `ended ${n.steps.guards?.code}`} after ${n.guards.length - notRun.length} (${notRun.map((g) => g.name).join(', ')})`);
  if (goldenNotCompared(n)) f.push(`golden views NOT compared: the compare step ended ${n.steps.golden.code} with no results`);
  for (const v of n.golden.filter((x) => !x.pass)) f.push(`golden view ${v.name} ${v.rails?.length ? `off the rails (${v.rails.join('; ')})` : v.missing ? `not taken (no ${v.missing} picture)` : 'off the rails'}`);
  for (const [m, code] of Object.entries(n.net)) if (code === 'waited') f.push(`two players, ${m}: waited for the graphics lock past its deadline, not run`); else if (code !== 0) f.push(`two players, ${m}: did not agree`);
  for (const d of n.drops) f.push(`frame rate ${d.view}: ${d.fps.toFixed(0)} fps against ${d.before.toFixed(0)} ${d.against ?? 'last night'}`);
  for (const v of n.unmeasured ?? []) f.push(`frame rate ${v}: NOT measured`);
  const benchSaid = n.drops.length > 0 || (n.unmeasured ?? []).length > 0;
  for (const s of n.stops.filter((x) => x.error)) f.push(`playthrough stop ${s.name}: ${s.error}`);
  const errs = n.errors.reduce((a, e) => a + e.found.length, 0);
  if (errs) f.push(`${errs} errors of ours in the logs`);
  for (const [k, s] of Object.entries(n.steps)) if (s.waited && !k.startsWith('net-')) f.push(`step ${k} waited for the graphics lock past its deadline, not run`);
  for (const [k, s] of Object.entries(n.steps)) if (s.code !== 0 && !s.waited && !['guards', 'golden', ...(n.lines && benchSaid ? ['bench'] : [])].includes(k) && !k.startsWith('net-')) f.push(`step ${k} ended ${s.code}`);
  return f;
}

export const goldenNotCompared = (n) => !n.golden.length && !!n.steps?.golden && n.steps.golden.code !== 0 && !n.steps.golden.waited;

export function goldenHeadline(golden, notCompared = false) {
  if (notCompared) return 'golden views NOT compared';
  if (!golden.length) return 'golden views not taken';
  const off = golden.filter((g) => !g.pass).map((g) => g.name);
  const moved = golden.filter((g) => g.pass && g.moved?.length).map((g) => g.name);
  const unapproved = golden.filter((g) => g.unapproved).length;
  const held = golden.length - off.length - moved.length - unapproved;
  return `golden views ${held} of ${golden.length} as approved${unapproved ? `, ${unapproved} NOT APPROVED` : ''}${moved.length ? `, moved: ${moved.join(', ')}` : ''}${off.length ? `, OFF THE RAILS: ${off.join(', ')}` : ''}`;
}

export function summaryLine(n, out) {
  const f = failures(n);
  const failedGuards = n.guards.filter((g) => !g.pass && !g.notRun).map((g) => g.name);
  const notRun = n.guards.filter((g) => g.notRun).length;
  return `- ${n.night} at ${n.tip.slice(0, 7)}, ${n.minutes} min: ${f.length ? `${f.length} failures` : 'all passed'}; guards ${n.guards.length - failedGuards.length - notRun}/${n.guards.length}${failedGuards.length || notRun ? ` (${[...(failedGuards.length ? [`failed: ${failedGuards.join(', ')}`] : []), ...(notRun ? [`NOT run: ${notRun}`] : [])].join('; ')})` : ''}; ${goldenHeadline(n.golden, goldenNotCompared(n))}; two players ${!Object.keys(n.net).length ? 'not run' : Object.values(n.net).every((c) => c === 0) ? 'agree' : Object.values(n.net).some((c) => c !== 0 && c !== 'waited') ? 'NOT agreeing' : 'waited for the lock'}; frame rate ${!n.steps.bench && !Object.keys(n.bench).length ? 'not measured' : n.drops.length ? `down in ${n.drops.map((d) => d.view).join(', ')}` : (n.unmeasured ?? []).length ? `NOT measured in ${n.unmeasured.length} views` : n.steps.bench && n.steps.bench.code !== 0 ? 'NOT held: the bench failed' : n.lines ? 'held to its lines' : 'held against last night (no kept lines)'}; ${path.join(out, 'index.html')}`;
}

function video(src) {
  return src ? `<video src="${esc(src)}" controls muted loop preload="none"></video>` : '<div class="none">no film</div>';
}

export function report({ out, before, night, tip, commits, steps, minutes, lines = null, branch = developBranch, asked = null }) {
  const n = nightData({ out, before, night, tip, steps, minutes, lines, asked });
  const f = failures(n);
  const lastStops = before ? readJson(path.join(before, 'films', 'stops.json'), []) : [];
  const lastOf = (name) => lastStops.find((s) => s.name === name);
  const guardRows = n.guards.map((g) => `<tr class="${g.pass ? 'pass' : 'fail'}"><td>${g.pass ? 'PASS' : g.notRun ? 'NOT RUN' : 'FAIL'}</td><td>${esc(g.name)}</td><td>${esc(g.task ?? '')}</td><td>${esc(g.what ?? '')}</td><td>${g.notRun ? 'not run' : g.error ? `could not be measured: ${esc(g.error)}` : `${esc(typeof g.value === 'number' ? +g.value.toFixed(3) : g.value)} ${esc(g.unit ?? '')}`}</td><td>${esc(g.max !== undefined ? `at most ${g.max}` : g.min !== undefined ? `at least ${g.min}` : '')}</td><td>${esc(g.before !== undefined ? +Number(g.before).toFixed(3) : '')} ${g.change === 'broke' ? '<b>broke</b>' : g.change === 'mended' ? '<b>mended</b>' : ''}</td><td>${g.film ? (/\.mp4$/.test(g.film) ? video(rel(out, g.film)) : `<a href="${esc(rel(out, g.film))}">pictures</a>`) : ''}</td></tr><tr class="lines"><td></td><td colspan="7">${(g.lines ?? []).map(esc).join('<br>')}</td></tr>`).join('\n');
  const stopRows = n.stops.map((s) => {
    const l = lastOf(s.name);
    const lastSrc = (file) => (l && file && before ? rel(out, path.join(before, 'films', file)) : null);
    return `<tr><td>${esc(s.name)}${s.error ? `<br><span class="fail">${esc(s.error)}</span>` : ''}</td><td>${video(s.eyes && `films/${s.eyes}`)}${video(s.beside && `films/${s.beside}`)}</td><td>${video(lastSrc(l?.eyes))}${video(lastSrc(l?.beside))}</td></tr>`;
  }).join('\n');
  const goldenRows = n.golden.filter((g) => !g.pass || g.moved?.length).map((g) => `<div class="view"><b>${esc(g.name)}</b> ${g.pass ? 'moved' : 'OFF THE RAILS'}: ${esc((g.pass ? g.moved ?? [] : g.rails ?? []).join(', ') || g.missing)}<br>${existsSync(path.join(out, 'golden', 'compare', `${g.name}-compare.jpg`)) ? `<img src="golden/compare/${esc(g.name)}-compare.jpg">` : ''}</div>`).join('\n');
  const benchRowsHtml = Object.entries(n.bench).map(([v, fps]) => `<tr><td>${esc(v)}</td><td>${fps.toFixed(0)}</td><td>${n.lastBench[v] ? n.lastBench[v].toFixed(0) : ''}</td><td>${n.lastBench[v] ? `${(((fps / n.lastBench[v]) - 1) * 100).toFixed(1)}%` : ''}</td></tr>`).join('\n');
  const netRows = Object.entries(n.net).map(([m, code]) => `<tr class="${code === 0 ? 'pass' : 'fail'}"><td>${esc(m)}</td><td>${code === 0 ? 'agree' : code === 'waited' ? 'waited for the lock, not run' : 'NOT agreeing'}</td><td><a href="net-${esc(m)}.log">log</a></td></tr>`).join('\n');
  const errRows = n.errors.map((e) => `<tr><td>${esc(rel(out, e.file))}</td><td>${e.found.length}</td><td>${esc(e.found[0])}</td></tr>`).join('\n');
  const html = `<!doctype html>
<html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1"><title>Nightly ${esc(night)}</title>
<style>
:root { color-scheme: light dark; --bg: #fff; --fg: #1c1c1c; --muted: #666; --fail: #b3261e; --pass: #2e7d32; --line: #ddd; }
@media (prefers-color-scheme: dark) { :root { --bg: #161616; --fg: #e8e8e8; --muted: #999; --fail: #ff8a80; --pass: #81c784; --line: #333; } }
body { background: var(--bg); color: var(--fg); font: 15px/1.45 system-ui, sans-serif; margin: 0 auto; padding: 16px; max-width: 1400px; }
h1 { font-size: 22px; } h2 { font-size: 18px; margin-top: 28px; border-bottom: 1px solid var(--line); }
table { border-collapse: collapse; width: 100%; } td, th { border-bottom: 1px solid var(--line); padding: 4px 6px; text-align: left; vertical-align: top; }
.fail, tr.fail td:first-child { color: var(--fail); font-weight: 600; } tr.pass td:first-child { color: var(--pass); }
tr.lines td { color: var(--muted); font-size: 13px; border-bottom: none; }
video { width: 320px; max-width: 45vw; margin: 2px; background: #000; } img { max-width: 100%; }
.none { color: var(--muted); display: inline-block; width: 320px; } ul.fail li { color: var(--fail); } .muted { color: var(--muted); }
</style></head><body>
<h1>Nightly ${esc(night)}</h1>
<p>${esc(tip.slice(0, 7))} on ${esc(branch)}, ${n.minutes} min${before ? `; against <a href="${esc(rel(out, path.join(before, 'index.html')))}">${esc(path.basename(before))}</a>` : '; the first night'}.</p>
<h2>What failed</h2>
${f.length ? `<ul class="fail">${f.map((x) => `<li>${esc(x)}</li>`).join('')}</ul>` : '<p>Nothing.</p>'}
<h2>Commits since last night</h2>
<pre>${esc(commits || '(none)')}</pre>
<h2>Guards</h2>
<table><tr><th></th><th>guard</th><th>task</th><th>what</th><th>tonight</th><th>limit</th><th>last night</th><th>film</th></tr>
${guardRows}</table>
<h2>The playthrough: tonight, and last night</h2>
<table><tr><th>stop</th><th>tonight (eyes, beside)</th><th>last night</th></tr>
${stopRows}</table>
<h2>Golden views</h2>
<p>${n.golden.filter((g) => g.pass && !g.unapproved).length} of ${n.golden.length} as approved${n.golden.some((g) => g.unapproved) ? `, ${n.golden.filter((g) => g.unapproved).length} NOT APPROVED (no picture the user approved yet: these compare nothing)` : ''}. <a href="golden/">all tonight's</a></p>
${goldenRows}
<h2>Two players</h2>
<table>${netRows}</table>
<h2>Frame rate (2560x1440, one round)</h2>
<table><tr><th>view</th><th>fps tonight</th><th>last night</th><th>change</th></tr>
${benchRowsHtml}</table>
<p class="muted">One round, not the median of three: a drop over 7% is named above, to be measured again before it is believed.</p>
<h2>Errors in the logs</h2>
${errRows ? `<table><tr><th>log</th><th>ours</th><th>first</th></tr>${errRows}</table>` : '<p>None of ours.</p>'}
<h2>Steps</h2>
<table>${Object.entries(n.steps).map(([k, s]) => `<tr><td>${esc(k)}</td><td>${s.waited ? 'waited for the lock' : `exit ${s.code}`}</td><td>${s.minutes} min</td></tr>`).join('')}</table>
<p class="muted"><a href="nightly.log">nightly.log</a></p>
</body></html>
`;
  return { html, night: { ...n, failures: f } };
}

const LongCore = 'dotnet test core --settings core/Tests/long.runsettings';

export function checksOf(n) {
  const checks = [];
  const step = (k) => (n.steps[k]?.waited ? null : n.steps[k]);
  if (step('build')) checks.push({ name: 'build', pass: step('build').code === 0, command: 'node tools/make/build.mjs', unity: true });
  if (step('editor')) checks.push({ name: 'editor tests', pass: step('editor').code === 0, command: 'node tools/check/tests.mjs --all --quiet', unity: true });
  if (step('corePlain')) checks.push({ name: 'core plain', pass: step('corePlain').code === 0, command: 'dotnet test core', unity: false });
  if (step('faults')) checks.push({ name: 'planted faults', pass: step('faults').code === 0, command: 'node tools/check/faults.mjs', unity: false });
  if (step('core')) checks.push({ name: 'core long', pass: step('core').code === 0, command: LongCore, unity: false });
  if (step('tour')) checks.push({ name: 'tour', pass: step('tour').code === 0, command: 'node tools/check/tour.mjs', unity: true });
  if (step('repeat')) checks.push({ name: 'tour twice', pass: step('repeat').code === 0, command: 'node tools/make/build.mjs && node tools/check/tour.mjs quick repeat 2', unity: true });
  for (const g of n.guards.filter((x) => !x.notRun)) {
    const guard = `node tools/check/guards.mjs ${g.name} --no-film`;
    checks.push({ name: `guard ${g.name}`, pass: !!g.pass, command: g.build ? `node tools/make/build.mjs && ${guard}` : guard, unity: true });
  }
  if (n.golden.length || goldenNotCompared(n)) checks.push({ name: 'golden', pass: n.golden.length > 0 && n.golden.every((g) => g.pass), command: 'node tools/make/build.mjs && node tools/check/golden.mjs take unity/Builds/bisect-golden && node tools/check/golden.mjs compare unity/Builds/bisect-golden', unity: true });
  for (const [mode, code] of Object.entries(n.net)) {
    if (code === 'waited') continue;
    const [kind, ...more] = mode.split('-');
    checks.push({ name: `net ${mode}`, pass: code === 0, command: `node tools/make/build.mjs && node tools/make/net.mjs unity/Builds/bisect-net 60 local${kind === 'plain' ? '' : ` ${kind}`}${more.includes('three') ? ' --three' : ''}`, unity: true });
  }
  if (step('bench')) checks.push({ name: 'bench', pass: !n.drops.length && !(n.unmeasured ?? []).length && step('bench').code === 0, command: 'node tools/make/build.mjs && node tools/measure/bench.mjs 2560 1440 unity/Builds/bisect-bench.csv --rounds 3', unity: true });
  return checks;
}

export function bisectPlan(checks, passes, tip) {
  const kept = { ...passes };
  const plans = [];
  for (const c of checks) {
    if (c.pass) { kept[c.name] = tip; continue; }
    const base = passes[c.name] ?? null;
    const quoted = c.command.includes('&&') ? `"${c.command}"` : c.command;
    plans.push({ check: c.name, base, command: base ? `node tools/work/stack.mjs bisect ${base.slice(0, 10)}${c.unity ? ' --unity' : ''} -- ${quoted}` : null });
  }
  return { plans, passes: kept };
}

export function bisectHtml(plans, range) {
  if (!plans.length) return '<p>Nothing to bisect.</p>';
  return `<table><tr><th>check</th><th>last passed</th><th>commits since</th><th>bisect</th></tr>${plans.map((p) => `<tr><td>${esc(p.check)}</td><td>${esc(p.base ? p.base.slice(0, 7) : 'never here')}</td><td>${esc(range(p.base))}</td><td><code>${esc(p.command ?? '(no pass to bisect from: run it on an older commit first)')}</code></td></tr>`).join('')}</table>`;
}
