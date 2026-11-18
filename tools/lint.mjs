#!/usr/bin/env node
import { readFileSync } from 'node:fs';
import { execFileSync } from 'node:child_process';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const usage = `node tools/lint.mjs [--base <commit>] [--warnings] [--staged]
The code's rules (CLAUDE.md). A line that breaks one is a warning where it was already in the code and an
error, failing the run, where it is new or changed: in the working copy since the base (default: where the
branch left origin/u1-sailing-test), or with --staged in what is about to be committed (since HEAD).
  --warnings   list every warning, not only how many each file has
Rules:
  comment      no comments in C# or shader code (the game's, unity/Assets/Boat, and the .NET build's, core/), but for
               one at the top of the file, above its first type
  clock        the game tells the time by GameClock (D17): no direct read of Unity's Time, real time, DateTime.Now
               or a Stopwatch in game code, but in the places listed as the clock's exceptions (clockFree)
  print        a C# test (in a Tests folder, or a file named *Tests.cs) prints with TestContext.Out?.WriteLine, never
               TestContext.WriteLine: it passes in dotnet test but throws in the Editor's runner (tools/tests.cs);
               an error on any line, old or new`;

const root = join(dirname(fileURLToPath(import.meta.url)), '..');
const kinds = ['.cs', '.shader', '.hlsl', '.compute'];
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const staged = args.includes('--staged');
const everyWarning = args.includes('--warnings');
const git = (...a) => execFileSync('git', ['-C', root, ...a], { encoding: 'utf8', maxBuffer: 1 << 28 });
const isCode = (path) => kinds.some((k) => path.endsWith(k)) && (path.startsWith('unity/Assets/Boat/') || path.startsWith('core/'));
const scripts = 'unity/Assets/Boat/Scripts/';
const clockFree = [
  { path: 'unity/Assets/Boat/Editor/', why: "the Editor's own code: the builders and the tests" },
  { path: scripts + 'Sea/GameClock.cs', why: 'the clock itself' },
  { path: scripts + 'Play/PauseMenu.cs', why: 'the menu' },
  { path: scripts + 'Play/Settings.cs', why: 'the menu' },
  { path: scripts + 'Play/FrameMeter.cs', why: 'the frame meter' },
  { path: scripts + 'Play/Cost.cs', why: 'the cost lines' },
  { path: scripts + 'Net/NetVoice.cs', why: 'the voices' },
  { path: scripts + 'Play/HelmHud.cs', line: /DateTime\.Now/, why: "the playtest notes' file names" },
  { path: scripts + 'Play/Probe.cs', line: /\basked\b/, why: "a test's own timeout: a stretch nobody asks about ends" },
  { path: scripts + 'Play/TourRunner.cs', line: /\bbegan\b/, why: "a test's own wall time" },
  { path: scripts + 'Net/NetSession.cs', line: /nextReport|realtimeSinceStartup,/, why: "a test's own report, a second of real time apart" },
];
const clockReads = [
  /(?<![\w.])(?:UnityEngine\.)?Time\.\w+/,
  /\brealtimeSinceStartup\w*/,
  /\bunscaled(?:Delta)?Time\w*/,
  /\bDateTime\.(?:Now|UtcNow)\b/,
  /\bStopwatch\b/,
  /\bWaitForSecondsRealtime\b/,
  /\bEnvironment\.TickCount/,
];
const codeOnly = (row) => row.replace(/@?\$?"(?:[^"\\]|\\.)*"/g, '""').replace(/\/\/.*$/, '');
export const isTestFile = (path) => path.endsWith('.cs') && (/(^|\/)Tests\//.test(path) || /Tests\.cs$/.test(path));
export function unsafePrints(path, text) {
  if (!isTestFile(path)) return [];
  const comments = commentLines(text, true);
  const found = [];
  text.split('\n').forEach((row, i) => {
    if (comments.has(i + 1) && /^\s*(\/\/|\/\*|\*)/.test(row)) return;
    if (/\bTestContext\s*\.\s*WriteLine\s*\(/.test(codeOnly(row))) found.push(`${path}:${i + 1}: print: TestContext.WriteLine throws in the Editor's runner; use TestContext.Out?.WriteLine: ${row.trim().slice(0, 90)}`);
  });
  return found;
}
const clockAllowed = (path, row) => clockFree.some((e) => path.startsWith(e.path) && (!e.line || e.line.test(row)));

function base() {
  const at = args.indexOf('--base');
  if (at >= 0) return args[at + 1];
  if (staged) return 'HEAD';
  for (const from of ['origin/u1-sailing-test', 'u1-sailing-test']) {
    try { return git('merge-base', 'HEAD', from).trim(); } catch { }
  }
  return 'HEAD';
}

export function commentLines(text, csharp) {
  const lines = new Set();
  let line = 1, i = 0;
  const n = text.length;
  const skipTo = (end) => {
    const stop = text.indexOf(end, i);
    const to = stop < 0 ? n : stop + end.length;
    for (; i < to; i++) if (text[i] === '\n') line++;
  };
  while (i < n) {
    const c = text[i], d = text[i + 1];
    if (c === '\n') { line++; i++; }
    else if (c === '/' && d === '/') { lines.add(line); while (i < n && text[i] !== '\n') i++; }
    else if (c === '/' && d === '*') {
      const from = line;
      i += 2;
      skipTo('*/');
      for (let l = from; l <= line; l++) lines.add(l);
    }
    else if (csharp && c === '"' && d === '"' && text[i + 2] === '"') { i += 3; skipTo('"""'); }
    else if (csharp && c === '@' && d === '"' || csharp && c === '@' && d === '$' && text[i + 2] === '"' || csharp && c === '$' && d === '@' && text[i + 2] === '"') {
      i = text.indexOf('"', i) + 1;
      while (i < n) {
        if (text[i] === '"' && text[i + 1] === '"') i += 2;
        else if (text[i] === '"') { i++; break; }
        else { if (text[i] === '\n') line++; i++; }
      }
    }
    else if (c === '"') {
      i++;
      while (i < n && text[i] !== '"' && text[i] !== '\n') i += text[i] === '\\' ? 2 : 1;
      i++;
    }
    else if (csharp && c === "'") {
      i++;
      while (i < n && text[i] !== "'" && text[i] !== '\n') i += text[i] === '\\' ? 2 : 1;
      i++;
    }
    else i++;
  }
  return lines;
}

function headerEnds(text, comments, csharp) {
  const rows = text.split('\n');
  for (let l = 1; l <= rows.length; l++) {
    const row = rows[l - 1];
    if (comments.has(l) && /^\s*(\/\/|\/\*|\*)/.test(row)) continue;
    if (csharp ? /\b(class|struct|interface|enum|record|namespace)\s+\w/.test(row) : row.trim() !== '') return l;
  }
  return rows.length + 1;
}

function changedLines(from) {
  const changed = new Map();
  const diff = git('diff', '--unified=0', ...(staged ? ['--cached'] : []), from, '--', ...kinds.map((k) => '*' + k));
  let path = null;
  for (const row of diff.split('\n')) {
    if (row.startsWith('+++ ')) { path = row === '+++ /dev/null' ? null : row.slice(6); continue; }
    const hunk = /^@@ -\S+ \+(\d+)(?:,(\d+))?/.exec(row);
    if (!hunk || path === null) continue;
    if (!changed.has(path)) changed.set(path, new Set());
    const count = hunk[2] === undefined ? 1 : Number(hunk[2]);
    for (let l = Number(hunk[1]); l < Number(hunk[1]) + count; l++) changed.get(path).add(l);
  }
  if (!staged) for (const path of git('ls-files', '--others', '--exclude-standard').split('\n')) if (path) changed.set(path, 'all');
  return changed;
}

function main() {
  const from = base();
  const changed = changedLines(from);
  const files = (staged ? git('ls-files') : git('ls-files', '--cached', '--others', '--exclude-standard')).split('\n').filter((p) => p && isCode(p));
  const errors = [], warnings = new Map(), clockWarnings = new Map();
  let warned = 0, clockWarned = 0;
  for (const path of files) {
    let text;
    try { text = staged ? git('show', ':' + path) : readFileSync(join(root, path), 'utf8'); } catch { continue; }
    const csharp = path.endsWith('.cs');
    const comments = commentLines(text, csharp);
    const header = headerEnds(text, comments, csharp);
    const rows = text.split('\n');
    const mine = changed.get(path);
    if (csharp) errors.push(...unsafePrints(path, text));
    for (const l of [...comments].sort((a, b) => a - b)) {
      if (l < header) continue;
      const said = `${path}:${l}: comment: ${rows[l - 1].trim().slice(0, 90)}`;
      if (mine === 'all' || mine?.has(l)) errors.push(said);
      else { warned++; if (!warnings.has(path)) warnings.set(path, []); warnings.get(path).push(said); }
    }
    for (let l = 1; l <= rows.length; l++) {
      if (comments.has(l) && /^\s*(\/\/|\/\*|\*)/.test(rows[l - 1])) continue;
      const code = codeOnly(rows[l - 1]);
      const read = clockReads.map((r) => r.exec(code)).find((m) => m);
      if (!read || clockAllowed(path, rows[l - 1])) continue;
      const said = `${path}:${l}: clock: ${read[0]} in ${rows[l - 1].trim().slice(0, 90)}`;
      if (mine === 'all' || mine?.has(l)) errors.push(said);
      else { clockWarned++; if (!clockWarnings.has(path)) clockWarnings.set(path, []); clockWarnings.get(path).push(said); }
    }
  }
  if (everyWarning) for (const list of warnings.values()) console.log(list.map((w) => 'warning: ' + w).join('\n'));
  else for (const [path, list] of [...warnings].sort((a, b) => b[1].length - a[1].length)) console.log(`warning: ${path}: ${list.length} comment line(s) below the top of the file`);
  console.log(`${warned} warning(s) in ${warnings.size} file(s): already in the code, to be taken out (task C02)`);
  if (everyWarning) for (const list of clockWarnings.values()) console.log(list.map((w) => 'warning: ' + w).join('\n'));
  else for (const [path, list] of [...clockWarnings].sort((a, b) => b[1].length - a[1].length)) console.log(`warning: ${path}: ${list.length} direct read(s) of the time, not by GameClock`);
  console.log(`${clockWarned} clock warning(s) in ${clockWarnings.size} file(s): already in the code`);
  if (errors.length) {
    console.error(errors.map((e) => 'error: ' + e).join('\n'));
    console.error(`${errors.length} error(s): new or changed lines since ${from.slice(0, 7)}, or prints that throw in the Editor, that break a rule (CLAUDE.md: no comments in code but one at the top of a file; the time read only from GameClock, D17; a test prints by TestContext.Out?.WriteLine). Take a comment out: say it with a name or a test, or in the docs. Read the time from GameClock.`);
    process.exit(1);
  }
  console.log('no errors');
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) main();
