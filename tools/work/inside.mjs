#!/usr/bin/env node
// The inside of the modules, the worst first (#1699, tools/work/rules/inside.mjs): what is long, deep, static or used by nobody, module by module, against the numbers kept in tools/work/inside-known.txt.
import { spawnSync, execFileSync } from 'node:child_process';
import { mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { root, unityDir } from '../lib/machine.mjs';
import { compiledGame } from '../check/unity-compile/game.mjs';
import { opened } from '../check/unity-compile/host.mjs';
import { boat, readMap, moduleOf } from './rules/modules.mjs';
import { KnownFile, columns, countsOf, held, insideFindings, insideOf, isInside, knownText, readKnown, said, spokenOf } from './rules/inside.mjs';

const usage = `node tools/work/inside.mjs [module or folder ...] [--fast] [--all] [--free <file>] [--json] | --check | --write
    each module's numbers, then with a module named what it holds, the worst first: how often its file changed in the last 600
      commits times how much there is to read; and what nobody uses, found by the compiler (tools/check/unity-compile, some two
      minutes the first time, half a minute after)
    a folder (or a file's beginning) is written from Scripts/ on: Net/Runs/, IslandMaker/City/Bone
    --fast    leave out what needs the compiler
    --all     every one, not the first 25 of a kind
    --free    leave out the files a list names (a path a line)
    --json    as JSON
    --check   fails when a module is over its numbers in ${KnownFile}, the compiler's too
    --write   lowers ${KnownFile} to today's numbers, never raising one`;
const args = process.argv.slice(2), has = (f) => args.includes(f);
if (has('--help') || has('-h')) { console.log(usage); process.exit(0); }
const freeList = has('--free') ? args[args.indexOf('--free') + 1] : null;
const named = args.filter((a) => !a.startsWith('--') && a !== freeList), asked = named.filter((a) => !a.includes('/')), folders = named.filter((a) => a.includes('/')).map((a) => `${boat}Scripts/${a}`);

const proxied = process.env.HTTPS_PROXY || process.env.https_proxy;
if (proxied && !process.env.NODE_USE_ENV_PROXY) {
  const again = spawnSync(process.execPath, ['--no-warnings', ...process.argv.slice(1)], { stdio: 'inherit', env: { ...process.env, NODE_USE_ENV_PROXY: '1', NODE_EXTRA_CA_CERTS: process.env.NODE_EXTRA_CA_CERTS ?? process.env.SSL_CERT_FILE ?? '' } });
  process.exit(again.status ?? 2);
}

const git = (...a) => execFileSync('git', ['-C', root, ...a], { encoding: 'utf8', maxBuffer: 1 << 28 });
const relative = (f) => path.relative(root, f).split(path.sep).join('/');

export async function unusedOf(files, paths) {
  const cache = path.join(root, '.cache', 'unity-compile');
  const { data, results } = await compiledGame({ unityDir, root, cache, log: () => {} });
  const broken = results.filter((r) => r.errors.length);
  if (broken.length) throw new Error(`the game does not compile (node tools/check/unity-compile.mjs): ${broken[0].errors[0]}`);
  const ours = new Set(git('ls-files', '--cached', '--others', '--exclude-standard', '--', 'unity/Assets/*.asmdef', 'packages/*.asmdef').split('\n').filter(Boolean).map((f) => JSON.parse(readFileSync(path.join(root, f), 'utf8').replace(/^\uFEFF/, '')).name));
  const calls = [...new Map(results.filter((r) => ours.has(r.assembly)).map((r) => [r.call, { file: r.call, tests: /Tests$|^Boat\.TestKit$/.test(r.assembly) }])).values()];
  const { said: words, saidByTests, guids } = spokenOf(files);
  const rootFiles = paths.filter((p) => p.endsWith('.cs.meta')).filter((p) => { try { return guids.has(/^guid: (\w+)/m.exec(readFileSync(path.join(root, p), 'utf8'))?.[1]); } catch { return false; } }).map((p) => path.join(root, p.slice(0, -5)));
  mkdirSync(cache, { recursive: true });
  const question = path.join(cache, 'unused.json');
  writeFileSync(question, JSON.stringify({ calls, said: [...words], saidByTests: [...saidByTests], rootFiles }));
  const host = opened('Unused', data, cache);
  const waiting = host.ask('unused', question);
  const answer = await waiting;
  await host.close();
  return answer.found.map((f) => ({ ...f, path: relative(f.path) })).filter((f) => isInside(f.path));
}

function timesChanged() {
  const times = new Map();
  for (const l of git('log', '-600', '--format=', '--name-only', '--', 'unity/Assets/Boat/Scripts').split('\n')) if (l) times.set(l, (times.get(l) ?? 0) + 1);
  return times;
}

const counted = new Set(['unused', 'unused parameter']);
const kinds = [...held.map((k) => [k, said[k]]), ['unused', said.unused], ['unused parameter', 'parameters the method never reads'], ['never given', 'parameters with a default no caller gives (the default is the only answer)'], ['never read', 'values set and never read'], ['only tests', 'used by the tests alone (not counted)']];

async function main() {
  const paths = git('ls-files', '--cached', '--others', '--exclude-standard').split('\n').filter(Boolean);
  const files = new Map();
  for (const p of paths) if (/\.(cs|mjs|shader|hlsl|compute|unity|prefab|asset|mat|json|inputactions|csproj)$/.test(p)) try { files.set(p, readFileSync(path.join(root, p), 'utf8')); } catch { }
  const map = readMap(readFileSync(path.join(root, 'tools/work/modules.txt'), 'utf8'));
  const { found, lines } = insideOf(files, map);
  const modules = map.order.filter((m) => lines.has(m));
  for (const m of asked) if (!modules.includes(m)) { console.log(`no such module: ${m}; one of ${modules.join(', ')}`); return 2; }
  const known = (() => { try { return readKnown(readFileSync(path.join(root, KnownFile), 'utf8')); } catch (e) { if (e.code === 'ENOENT') return new Map(); throw e; } })();
  if (!has('--fast')) for (const f of await unusedOf(files, paths)) found.push({ module: moduleOf(f.path, map), path: f.path, kind: f.what, name: f.name, line: f.line, size: f.lines, what: `${f.kind}, ${f.lines} line${f.lines > 1 ? 's' : ''}` });
  const counts = countsOf(found.map((f) => (counted.has(f.kind) ? { ...f, kind: 'unused' } : f)), modules);
  if (has('--fast')) for (const [m, c] of counts) c.unused = known.get(m)?.unused ?? 0;
  if (has('--check')) {
    const { errors, fewer } = insideFindings(counts, known, has('--fast') ? held : columns);
    for (const f of fewer) console.log(`note: ${f} (node tools/work/inside.mjs --write lowers it)`);
    for (const e of errors) console.log(`error: ${e}`);
    console.log(errors.length ? `${errors.length} error(s)` : 'no module is over its numbers');
    return errors.length ? 1 : 0;
  }
  if (has('--write')) {
    for (const [m, c] of counts) { const was = known.get(m); if (was) for (const k of columns) c[k] = Math.min(c[k], was[k]); }
    writeFileSync(path.join(root, KnownFile), knownText(counts));
    console.log(`wrote ${KnownFile}`);
    return 0;
  }
  const changed = timesChanged(), away = new Set(freeList ? readFileSync(freeList, 'utf8').split(/\r?\n/).filter(Boolean) : []);
  const shown = found.filter((f) => (!named.length || asked.includes(f.module) || folders.some((at) => f.path.startsWith(at))) && !away.has(f.path)).map((f) => ({ ...f, changed: changed.get(f.path) ?? 0 })).sort((a, b) => (b.changed + 1) * b.size - (a.changed + 1) * a.size);
  if (has('--json')) { console.log(JSON.stringify(shown, null, 1)); return 0; }
  console.log(`${'module'.padEnd(15)}${['lines', ...columns].map((c) => c.padStart(9)).join('')}`);
  for (const m of named.length ? modules.filter((x) => asked.includes(x) || shown.some((f) => f.module === x)) : modules) console.log(`${m.padEnd(15)}${[lines.get(m), ...columns.map((c) => counts.get(m)[c])].map((n) => String(n).padStart(9)).join('')}`);
  if (!named.length) { console.log(`${'all'.padEnd(15)}${[[...lines.values()].reduce((a, b) => a + b, 0), ...columns.map((c) => [...counts.values()].reduce((a, b) => a + b[c], 0))].map((n) => String(n).padStart(9)).join('')}`); console.log('a module named says which, the worst first'); return 0; }
  for (const [kind, title] of kinds) {
    const of = shown.filter((f) => f.kind === kind);
    if (!of.length) continue;
    console.log(`\n${title}: ${of.length}`);
    for (const f of of.slice(0, has('--all') ? of.length : 25)) console.log(`  ${f.path}:${f.line} ${f.name}${f.name ? ': ' : ''}${f.what}${f.changed ? `, changed ${f.changed} times` : ''}`);
    if (!has('--all') && of.length > 25) console.log(`  and ${of.length - 25} more (--all)`);
  }
  return 0;
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) process.exitCode = await main();
