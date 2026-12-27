// The nightly run's report (T42, tools/make/nightly.mjs): the night's name, which commits count as changes, and the page made from a night's folder against the last night's: what failed first, the guards' numbers against last night's, each stop's film beside last night's, the golden views that moved and those off the rails (T159: only these fail), two players, the frame rate, the errors in every game's log (those the games wrote in the night's subfolders and game-*.log, not the tools' own output), the commits since; and the one line for summary.md. Every check of a night is a row (rowsOf): passed, failed or did not run (#1551).
import { existsSync, readdirSync, readFileSync } from 'node:fs';
import path from 'node:path';
import { exceptions } from '../check/guards/errors.mjs';
import { compare as compareGuards } from './guard.mjs';
import { developBranch, retiredBranches } from './branches.mjs';
import { waitedIn } from './benchlines.mjs';
import { refusal, wasStopped } from './nightstages.mjs';
import { secondsFor } from './netlengths.mjs';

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

const apartFolders = ['again', 'develop'];

function logs(folder) {
  const found = [];
  const walk = (d) => { for (const e of readdirSync(d, { withFileTypes: true })) { const p = path.join(d, e.name); if (e.isDirectory()) { if (d !== folder || !apartFolders.includes(e.name)) walk(p); } else if (/\.log$/.test(e.name) && e.name !== 'nightly.log') found.push(p); } };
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

const failedTests = {
  corePlain: /^\s*Failed ([^\s!]\S*)/gm,
  core: /^\s*Failed ([^\s!]\S*)/gm,
  editor: /^FAIL ([^\s:]+)/gm,
  faults: /^(.+?)(?: \([^()]*\))?: (?:caught by NONE|not planted|does not build)/gm,
};

export function signsOf(key, { code, text }) {
  if (!failedTests[key] || code === 0) return [];
  const found = [...new Set([...String(text ?? '').matchAll(failedTests[key])].map((m) => m[1]))].sort();
  return found.length ? found : [`ended ${code}`];
}

const guardRefused = (g) => (g.pass ? null : refusal(g.error) ?? (g.lines ?? []).map(refusal).find(Boolean) ?? null);

function guardsMissing(step) {
  if (step?.notRun) return step.notRun;
  return `the guards step ended ${step?.code} before it`;
}

export function nightData({ out, before, night, tip, steps, minutes, lines = null, asked = null }) {
  const step = steps.guards;
  const found = readJson(path.join(out, 'guards', 'guards.json'), { results: [] }).results;
  const guards = found.map((g) => { const why = guardRefused(g); return why ? { ...g, notRun: true, why } : g; });
  const lastGuards = before ? readJson(path.join(before, 'guards', 'guards.json'), { results: [] }).results : [];
  const cut = step && (step.notRun || step.code !== 0);
  const golden = readJson(path.join(out, 'golden', 'compare', 'compare.json'), { results: [] }).results;
  const stops = readJson(path.join(out, 'films', 'stops.json'), []);
  const benchText = read(path.join(out, 'bench.csv')), lastText = before ? read(path.join(before, 'bench.csv')) : '';
  const bench = benchRows(benchText), lastBench = before ? benchRows(lastText) : {};
  const oldWay = Boolean(waitedIn(benchText)) && !(lines ? lines.waited : waitedIn(lastText));
  const benchRan = steps.bench && !steps.bench.notRun;
  const errorLogs = logs(out).filter((f) => path.dirname(f) !== out || /^game-/.test(path.basename(f))).map((f) => ({ file: f, found: exceptions(read(f)) })).filter((x) => x.found.length);
  const net = Object.fromEntries(Object.entries(steps).filter(([k]) => k.startsWith('net-')).map(([k, v]) => [k.slice(4), v.notRun ? 'did not run' : v.code]));
  return {
    night, tip, minutes: Math.round(minutes),
    build: steps.build && !steps.build.notRun ? steps.build.code === 0 : null,
    guards: compareGuards(guards, lastGuards, cut && guards.length ? step.asked ?? asked ?? undefined : guards.map((g) => g.name)).map((g) => (g.notRun && !g.why ? { ...g, why: guardsMissing(step) } : g)),
    golden,
    stops: stops.map((s) => (refusal(s.error) ? { ...s, notRun: true } : s)),
    net,
    bench, lastBench, lines: lines?.views ?? null, oldWay, drops: oldWay ? [] : lines ? lineDrops(bench, lines) : benchDrops(bench, lastBench),
    unmeasured: lines && benchRan ? Object.keys(lines.views).filter((v) => bench[v] === undefined) : [],
    errors: errorLogs,
    steps: Object.fromEntries(Object.entries(steps).map(([k, v]) => [k, { code: v.code, minutes: Math.round(v.minutes * 10) / 10, ...(v.notRun ? { notRun: v.notRun } : { signs: signsOf(k, v) }), ...(wasStopped(v.text) ? { stopped: true } : {}) }])),
  };
}

const LongCore = 'dotnet test core --settings core/Tests/long.runsettings';
const built = (command) => `node tools/make/build.mjs && ${command}`;

const plainSteps = [
  ['build', 'build', 'node tools/make/build.mjs', true, 'the build failed'],
  ['editor', 'editor tests', 'node tools/check/tests.mjs --all --quiet', true],
  ['corePlain', 'core plain', 'dotnet test core', false],
  ['faults', 'planted faults', 'node tools/check/faults.mjs', false],
  ['core', 'core long', LongCore, false],
  ['tour', 'tour', 'node tools/check/tour.mjs', true],
  ['repeat', 'tour twice', built('node tools/check/tour.mjs quick repeat 2'), true],
];

const numberOf = (g) => (g.error ? `could not be measured: ${g.error}` : `${typeof g.value === 'number' ? +g.value.toFixed(3) : g.value}${g.unit ? ` ${g.unit}` : ''}`);
const few = (list, most = 5) => (list.length > most ? `${list.slice(0, most).join(', ')} and ${list.length - most} more` : list.join(', '));
const errorSign = (l) => l.replace(/0x[0-9a-f]+|\d+/gi, '#').slice(0, 120);

export function rowsOf(n) {
  const rows = [];
  const row = (name, state, more = {}) => {
    const why = more.why ?? [];
    rows.push({ name, state, signs: [], ...more, why, said: more.said ?? (state === 'passed' ? 'passed' : why.join('; ')) });
  };
  const judged = (name, why, more) => row(name, why.length ? 'failed' : 'passed', { ...more, why });
  const opened = n.steps.open;
  if (opened) row('Editor opened', opened.notRun || opened.code !== 0 ? 'did not run' : 'passed', opened.notRun || opened.code !== 0 ? { why: [opened.notRun ?? `the Editor did not open (ended ${opened.code})`] } : {});
  for (const [key, name, command, unity, said] of plainSteps) {
    const s = n.steps[key], more = { stages: [key], command, unity };
    if (!s) continue;
    if (s.notRun) { row(name, 'did not run', { ...more, why: [s.notRun] }); continue; }
    const named = (s.signs ?? []).filter((x) => !/^ended /.test(x));
    judged(name, s.code === 0 ? [] : [said ?? `${name} ended ${s.code}${named.length ? `: ${few(named)}` : ''}`], { ...more, signs: s.signs ?? [] });
  }
  const guards = n.steps.guards;
  if (guards && !n.guards.length) {
    if (guards.notRun) row('guards', 'did not run', { stages: ['guards'], why: [guards.notRun] });
    else if (guards.code !== 0) row('guards', 'did not run', { stages: ['guards'], why: [`the guards step ended ${guards.code} with no results`] });
  }
  for (const g of n.guards) {
    const own = `node tools/check/guards.mjs ${g.name} --no-film`;
    const more = { guard: g.name, stages: ['guards'], command: g.build ? built(own) : own, unity: true };
    if (g.notRun) row(`guard ${g.name}`, 'did not run', { ...more, why: [g.why ?? 'not run'] });
    else judged(`guard ${g.name}`, g.pass ? [] : [`guard ${g.name}${g.task ? ` (${g.task})` : ''}${g.change === 'broke' ? ', broken since last night' : ''}: ${numberOf(g)}`], { ...more, said: numberOf(g), signs: g.pass ? [] : [g.error ? 'could not be measured' : 'past its limit'] });
  }
  const play = n.steps.playthrough, stopsFailed = n.stops.filter((x) => x.error && !x.notRun);
  if (play || n.stops.length) {
    const stages = ['playthrough'];
    if (play?.notRun) row('playthrough', 'did not run', { stages, why: [play.notRun] });
    else if (!stopsFailed.length && n.stops.some((s) => s.notRun)) row('playthrough', 'did not run', { stages, why: [n.stops.find((s) => s.notRun).error] });
    else judged('playthrough', [...stopsFailed.map((s) => `playthrough stop ${s.name}: ${s.error}`), ...(play && play.code !== 0 ? [`step playthrough ended ${play.code}`] : [])], { stages, signs: stopsFailed.map((s) => s.name).concat(play && play.code !== 0 ? [`ended ${play.code}`] : []) });
  }
  const { golden: compared, goldenTake: taken } = n.steps;
  if (n.golden.length || compared || taken) {
    const more = { stages: ['goldenTake', 'golden'], command: built('node tools/check/golden.mjs take unity/Builds/bisect-golden && node tools/check/golden.mjs compare unity/Builds/bisect-golden'), unity: true };
    const off = n.golden.filter((x) => !x.pass);
    if (taken?.notRun || compared?.notRun) row('golden', 'did not run', { ...more, why: [taken?.notRun ?? compared.notRun] });
    else judged('golden', [
      ...(goldenNotCompared(n) ? [`golden views NOT compared: the compare step ended ${compared.code} with no results`] : []),
      ...off.map((v) => `golden view ${v.name} ${v.rails?.length ? `off the rails (${v.rails.join('; ')})` : v.missing ? `not taken (no ${v.missing} picture)` : 'off the rails'}`),
      ...(taken && taken.code !== 0 && !off.length && !goldenNotCompared(n) ? [`step goldenTake ended ${taken.code}`] : []),
    ], { ...more, signs: goldenNotCompared(n) ? ['not compared'] : off.length ? off.map((v) => v.name) : taken && taken.code !== 0 ? ['not taken'] : [] });
  }
  for (const [mode, code] of Object.entries(n.net)) {
    const [kind, ...rest] = mode.split('-');
    const more = { stages: [`net-${mode}`], command: built(`node tools/make/net.mjs unity/Builds/bisect-net ${secondsFor(kind)} local${kind === 'plain' ? '' : ` ${kind}`}${rest.includes('three') ? ' --three' : ''}`), unity: true };
    if (code === 'did not run') row(`net ${mode}`, 'did not run', { ...more, why: [n.steps[`net-${mode}`]?.notRun ?? 'not run'] });
    else judged(`net ${mode}`, code === 0 ? [] : [`two players, ${mode}: did not agree`], more);
  }
  const bench = n.steps.bench, unmeasured = n.unmeasured ?? [];
  if (bench || n.drops.length || unmeasured.length) {
    const more = { stages: ['bench'], command: built('node tools/measure/bench.mjs 2560 1440 unity/Builds/bisect-bench.csv --rounds 3'), unity: true };
    if (bench?.notRun) row('bench', 'did not run', { ...more, why: [bench.notRun] });
    else {
      const views = [...n.drops.map((d) => `frame rate ${d.view}: ${d.fps.toFixed(0)} fps against ${d.before.toFixed(0)} ${d.against ?? 'last night'}`), ...unmeasured.map((v) => `frame rate ${v}: NOT measured`)];
      const fell = bench && bench.code !== 0 && !(n.lines && views.length);
      judged('bench', [...views, ...(fell ? [`step bench ended ${bench.code}`] : [])], { ...more, signs: [...n.drops.map((d) => d.view), ...unmeasured, ...(fell ? [`ended ${bench.code}`] : [])] });
    }
  }
  const errors = n.errors.flatMap((e) => e.found);
  if (errors.length || guards || play || Object.keys(n.net).length) judged('errors in the logs', errors.length ? [`${errors.length} errors of ours in the logs`] : [], { signs: [...new Set(errors.map(errorSign))].sort() });
  const shut = n.steps.shut;
  if (shut) judged('Editor shut', shut.code === 0 ? [] : [`step shut ended ${shut.code}`], {});
  return rows;
}

export function countsOf(n) {
  const rows = rowsOf(n).map((r) => ({ ...r, verdict: n.verdicts?.[r.name] ?? null }));
  const failed = rows.filter((r) => r.state === 'failed');
  return {
    rows,
    passed: rows.filter((r) => r.state === 'passed'),
    red: failed.filter((r) => !['at random', 'known'].includes(r.verdict?.state)),
    atRandom: failed.filter((r) => r.verdict?.state === 'at random'),
    known: failed.filter((r) => r.verdict?.state === 'known'),
    notRun: rows.filter((r) => r.state === 'did not run'),
  };
}

export const failures = (n) => countsOf(n).red.flatMap((r) => r.why.map((w, i) => (i === 0 && r.verdict?.note ? `${w} (${r.verdict.note})` : w)));

export function didNotRun(n) {
  const groups = new Map();
  for (const r of countsOf(n).notRun) {
    const nights = r.verdict?.nights > 1 ? `, ${r.verdict.nights} nights running` : '';
    const why = `${r.why.join('; ')}${nights}`, key = r.guard ? `guards|${why}` : r.name;
    if (!groups.has(key)) groups.set(key, { guards: [], name: r.name, why });
    if (r.guard) groups.get(key).guards.push(r.guard);
  }
  return [...groups.values()].map((g) => `${g.guards.length > 1 ? `${g.guards.length} guards (${g.guards.join(', ')})` : g.name}: ${g.why}`);
}

const sinceOf = (r) => `${r.name}${r.verdict.since ? `, red since ${r.verdict.since}` : ''}`;

export const goldenNotCompared = (n) => !n.golden.length && !!n.steps?.golden && n.steps.golden.code !== 0 && !n.steps.golden.notRun && !n.steps.goldenTake?.notRun;

export function goldenHeadline(golden, notCompared = false) {
  if (notCompared) return 'golden views NOT compared';
  if (!golden.length) return 'golden views not taken';
  const off = golden.filter((g) => !g.pass).map((g) => g.name);
  const moved = golden.filter((g) => g.pass && g.moved?.length).map((g) => g.name);
  const unapproved = golden.filter((g) => g.unapproved).length;
  const held = golden.length - off.length - moved.length - unapproved;
  return `golden views ${held} of ${golden.length} as approved${unapproved ? `, ${unapproved} NOT APPROVED` : ''}${moved.length ? `, moved: ${moved.join(', ')}` : ''}${off.length ? `, OFF THE RAILS: ${off.join(', ')}` : ''}`;
}

function playersHeadline(n, c) {
  const rows = c.rows.filter((r) => r.name.startsWith('net '));
  const modes = (list) => list.map((r) => r.name.slice(4)).join(', ');
  const bad = [...c.red, ...c.known].filter((r) => r.name.startsWith('net '));
  const not = rows.filter((r) => r.state === 'did not run');
  if (!rows.length) return 'two players not run';
  if (bad.length) return `two players NOT agreeing in ${modes(bad)}${not.length ? `, ${modes(not)} did not run` : ''}`;
  if (not.length === rows.length) return 'two players did not run';
  return `two players agree${not.length ? ` in ${modes(rows.filter((r) => r.state !== 'did not run'))}, ${modes(not)} did not run` : ''}`;
}

function rateHeadline(n, c) {
  const r = c.rows.find((x) => x.name === 'bench');
  if (!r && !Object.keys(n.bench).length) return 'not measured';
  if (r?.state === 'did not run') return 'did not run';
  if (r?.verdict?.state === 'at random') return 'held when run again';
  if (n.drops.length) return `down in ${n.drops.map((d) => d.view).join(', ')}`;
  if ((n.unmeasured ?? []).length) return `NOT measured in ${n.unmeasured.length} views`;
  if (r?.state === 'failed') return 'NOT held: the bench failed';
  if (n.oldWay) return 'not judged: what it is held to was timed the old way, while the world still loaded (tools/measure/bench.mjs lines)';
  return n.lines ? 'held to its lines' : 'held against last night (no kept lines)';
}

export function summaryLine(n, out) {
  const c = countsOf(n);
  const names = (rows) => rows.map((r) => r.name).join(', ');
  const guardsOf = (rows) => rows.filter((r) => r.guard).map((r) => r.guard);
  const [failed, random, notRun] = [guardsOf([...c.red, ...c.known]), guardsOf(c.atRandom), guardsOf(c.notRun)];
  const asides = [...(failed.length ? [`failed: ${failed.join(', ')}`] : []), ...(random.length ? [`at random: ${random.join(', ')}`] : []), ...(notRun.length ? [`did not run: ${notRun.length}`] : [])];
  const states = [
    `${c.passed.length} passed`,
    `${c.red.length} failed${c.red.length ? ` (${names(c.red)})` : ''}`,
    `${c.notRun.length} did not run${c.notRun.length ? ` (${didNotRun(n).join('; ')})` : ''}`,
    ...(c.atRandom.length ? [`${c.atRandom.length} failed at random, passed when run again (${names(c.atRandom)})`] : []),
    ...(c.known.length ? [`${c.known.length} known already, not counted again (${c.known.map(sinceOf).join('; ')})`] : []),
  ];
  return `- ${n.night} at ${n.tip.slice(0, 7)}, ${n.minutes} min: ${states.join(', ')}; guards ${guardsOf(c.passed).length}/${n.guards.length}${asides.length ? ` (${asides.join('; ')})` : ''}; ${goldenHeadline(n.golden, goldenNotCompared(n))}; ${playersHeadline(n, c)}; frame rate ${rateHeadline(n, c)}${n.flakeIssues?.length ? `; ${n.flakeIssues.join('; ')}` : ''}; ${path.join(out, 'index.html')}`;
}

function video(src) {
  return src ? `<video src="${esc(src)}" controls muted loop preload="none"></video>` : '<div class="none">no film</div>';
}

const clockOf = (ms) => new Date(ms).toTimeString().slice(0, 5);

export function lockSaid(spans) {
  if (!spans) return 'The graphics lock: taken by each tool for itself, a step at a time.';
  if (!spans.length) return 'The graphics lock: never held.';
  return `The graphics lock: held ${spans.map((s) => `${clockOf(s.from)} to ${s.to === null ? 'the end' : `${clockOf(s.to)} (${Math.round((s.to - s.from) / 60000)} min)`}`).join(', ')}.`;
}

export function report({ out, before, commits, branch = developBranch, first = null, verdicts = {}, flakeIssues = [], minutes, night = null, lock = null, ...rest }) {
  const data = first ?? nightData({ out, before, night, minutes, ...rest });
  const n = { ...data, night: night ?? data.night, minutes: Math.round(minutes ?? data.minutes), verdicts, flakeIssues, lock };
  const tip = n.tip;
  const c = countsOf(n), f = failures(n), unran = didNotRun(n);
  const listed = (items, kind) => (items.length ? `<ul class="${kind}">${items.map((x) => `<li>${esc(x)}</li>`).join('')}</ul>` : '<p>None.</p>');
  const answer = (r) => (r.state === 'did not run' ? 'DID NOT RUN' : r.state === 'passed' ? 'PASSED' : r.verdict?.state === 'at random' ? 'FAILED, then passed' : r.verdict?.state === 'known' ? 'FAILED, known' : 'FAILED');
  const lastStops = before ? readJson(path.join(before, 'films', 'stops.json'), []) : [];
  const lastOf = (name) => lastStops.find((s) => s.name === name);
  const guardRows = n.guards.map((g) => `<tr class="${g.pass ? 'pass' : g.notRun ? 'unrun' : 'fail'}"><td>${g.pass ? 'PASS' : g.notRun ? 'DID NOT RUN' : 'FAIL'}</td><td>${esc(g.name)}</td><td>${esc(g.task ?? '')}</td><td>${esc(g.what ?? '')}</td><td>${g.notRun ? `did not run: ${esc(g.why ?? '')}` : g.error ? `could not be measured: ${esc(g.error)}` : `${esc(typeof g.value === 'number' ? +g.value.toFixed(3) : g.value)} ${esc(g.unit ?? '')}`}</td><td>${esc(g.max !== undefined ? `at most ${g.max}` : g.min !== undefined ? `at least ${g.min}` : '')}</td><td>${esc(g.before !== undefined ? +Number(g.before).toFixed(3) : '')} ${g.change === 'broke' ? '<b>broke</b>' : g.change === 'mended' ? '<b>mended</b>' : ''}</td><td>${g.film ? (/\.mp4$/.test(g.film) ? video(rel(out, g.film)) : `<a href="${esc(rel(out, g.film))}">pictures</a>`) : ''}</td></tr><tr class="lines"><td></td><td colspan="7">${(g.lines ?? []).map(esc).join('<br>')}</td></tr>`).join('\n');
  const stopRows = n.stops.map((s) => {
    const l = lastOf(s.name);
    const lastSrc = (file) => (l && file && before ? rel(out, path.join(before, 'films', file)) : null);
    return `<tr><td>${esc(s.name)}${s.error ? `<br><span class="fail">${esc(s.error)}</span>` : ''}</td><td>${video(s.eyes && `films/${s.eyes}`)}${video(s.beside && `films/${s.beside}`)}</td><td>${video(lastSrc(l?.eyes))}${video(lastSrc(l?.beside))}</td></tr>`;
  }).join('\n');
  const goldenRows = n.golden.filter((g) => !g.pass || g.moved?.length).map((g) => `<div class="view"><b>${esc(g.name)}</b> ${g.pass ? 'moved' : 'OFF THE RAILS'}: ${esc((g.pass ? g.moved ?? [] : g.rails ?? []).join(', ') || g.missing)}<br>${existsSync(path.join(out, 'golden', 'compare', `${g.name}-compare.jpg`)) ? `<img src="golden/compare/${esc(g.name)}-compare.jpg">` : ''}</div>`).join('\n');
  const benchRowsHtml = Object.entries(n.bench).map(([v, fps]) => `<tr><td>${esc(v)}</td><td>${fps.toFixed(0)}</td><td>${n.lastBench[v] ? n.lastBench[v].toFixed(0) : ''}</td><td>${n.lastBench[v] ? `${(((fps / n.lastBench[v]) - 1) * 100).toFixed(1)}%` : ''}</td></tr>`).join('\n');
  const netRows = Object.entries(n.net).map(([m, code]) => `<tr class="${code === 0 ? 'pass' : code === 'did not run' ? 'unrun' : 'fail'}"><td>${esc(m)}</td><td>${code === 0 ? 'agree' : code === 'did not run' ? `did not run: ${esc(n.steps[`net-${m}`]?.notRun ?? '')}` : 'NOT agreeing'}</td><td><a href="net-${esc(m)}.log">log</a></td></tr>`).join('\n');
  const errRows = n.errors.map((e) => `<tr><td>${esc(rel(out, e.file))}</td><td>${e.found.length}</td><td>${esc(e.found[0])}</td></tr>`).join('\n');
  const html = `<!doctype html>
<html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1"><title>Nightly ${esc(night)}</title>
<style>
:root { color-scheme: light dark; --bg: #fff; --fg: #1c1c1c; --muted: #666; --fail: #b3261e; --pass: #2e7d32; --unrun: #8a5a00; --line: #ddd; }
@media (prefers-color-scheme: dark) { :root { --bg: #161616; --fg: #e8e8e8; --muted: #999; --fail: #ff8a80; --pass: #81c784; --unrun: #ffb74d; --line: #333; } }
body { background: var(--bg); color: var(--fg); font: 15px/1.45 system-ui, sans-serif; margin: 0 auto; padding: 16px; max-width: 1400px; }
h1 { font-size: 22px; } h2 { font-size: 18px; margin-top: 28px; border-bottom: 1px solid var(--line); }
table { border-collapse: collapse; width: 100%; } td, th { border-bottom: 1px solid var(--line); padding: 4px 6px; text-align: left; vertical-align: top; }
.fail, tr.fail td:first-child { color: var(--fail); font-weight: 600; } tr.pass td:first-child { color: var(--pass); }
tr.lines td { color: var(--muted); font-size: 13px; border-bottom: none; }
video { width: 320px; max-width: 45vw; margin: 2px; background: #000; } img { max-width: 100%; }
.unrun, tr.unrun td:first-child { color: var(--unrun); font-weight: 600; }
.none { color: var(--muted); display: inline-block; width: 320px; } ul.fail li { color: var(--fail); } .muted { color: var(--muted); }
</style></head><body>
<h1>Nightly ${esc(night)}</h1>
<p>${esc(tip.slice(0, 7))} on ${esc(branch)}, ${n.minutes} min${before ? `; against <a href="${esc(rel(out, path.join(before, 'index.html')))}">${esc(path.basename(before))}</a>` : '; the first night'}.</p>
<p>${c.passed.length} passed, ${c.red.length} failed, ${c.notRun.length} did not run${c.atRandom.length ? `, ${c.atRandom.length} failed at random` : ''}${c.known.length ? `, ${c.known.length} known already` : ''}.</p>
<p>${esc(lockSaid(lock))}</p>
<h2>What failed</h2>
${listed(f, 'fail')}
<h2>What did not run</h2>
${listed(unran, 'unrun')}
<h2>Failed at random: red, then passed when run again alone on the same commit</h2>
${listed([...c.atRandom.map((r) => `${r.name}: first ${r.verdict.first}; again ${r.verdict.again}`), ...(n.flakeIssues ?? [])], 'muted')}
<h2>Known already: counted the first night, not again</h2>
${listed(c.known.map((r) => `${sinceOf(r)}: ${r.why.join('; ')}${r.verdict.note ? ` (${r.verdict.note})` : ''}`), 'muted')}
<h2>Every check</h2>
<table>${c.rows.map((r) => `<tr class="${r.state === 'passed' ? 'pass' : r.state === 'did not run' ? 'unrun' : 'fail'}"><td>${answer(r)}</td><td>${esc(r.name)}</td><td>${esc(r.state === 'passed' ? '' : r.why.join('; '))}</td></tr>`).join('\n')}</table>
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
<h2>Frame rate (2560x1440)</h2>
<table><tr><th>view</th><th>fps tonight</th><th>last night</th><th>change</th></tr>
${benchRowsHtml}</table>
<p class="muted">A drop over 7% is measured once more at the end of the night before it is called failed.</p>
<h2>Errors in the logs</h2>
${errRows ? `<table><tr><th>log</th><th>ours</th><th>first</th></tr>${errRows}</table>` : '<p>None of ours.</p>'}
<h2>Steps</h2>
<table>${Object.entries(n.steps).map(([k, s]) => `<tr><td>${esc(k)}</td><td>${s.notRun ? `did not run: ${esc(s.notRun)}` : `exit ${s.code}`}</td><td>${s.minutes} min</td></tr>`).join('')}</table>
<p class="muted"><a href="nightly.log">nightly.log</a></p>
</body></html>
`;
  return { html, night: { ...n, failures: f } };
}

export const checksOf = (n) => countsOf(n).rows
  .filter((r) => r.command && r.state !== 'did not run' && r.verdict?.state !== 'known')
  .map((r) => ({ name: r.name, pass: r.state === 'passed' || r.verdict?.state === 'at random', command: r.command, unity: r.unity }));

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
