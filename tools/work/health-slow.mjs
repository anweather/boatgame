// The slow mode of health (#1789): `node tools/work/health.mjs --slow`, some two minutes with no Unity Editor and no graphics card. The compiler's own understanding of the game (tools/check/unity-compile/Health.cs), a month of git's history and the experiments' issues; the ten findings that matter most first; and beside it the full lint and what nobody uses (tools/work/inside.mjs --check).
import { execFile, execFileSync, spawnSync } from 'node:child_process';
import { readFileSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { promisify } from 'node:util';
import { root, unityDir } from '../lib/machine.mjs';
import { compiledGame } from '../check/unity-compile/game.mjs';
import { opened } from '../check/unity-compile/host.mjs';
import { isGame, watchers } from './rules/health.mjs';
import { changesIn, countsIn, countsText, deadSwitches, fromCompiler, kinds, readCounts, risen, shadersOf, togetherOf, topTen } from './rules/health-slow.mjs';
import { moduleOf, readMap, references } from './rules/modules.mjs';
import { ListFile, readList } from './rules/switches.mjs';

export const CountsFile = 'tools/work/health-slow.txt';
const usage = `node tools/work/health.mjs --slow [<kind> ...] [--alone] [--json <file>] [--write|--accept]
    the ten findings that matter most, then how many of each kind there are; a kind named lists all of it: ${kinds.map(([k]) => k).join(', ')}
    fails when a kind has more than ${CountsFile} holds, or the full lint or inside.mjs --check fails
    --alone   without those two
    --json    every finding, as JSON
    --write   lowers ${CountsFile}; --accept takes today's counts (the curator's)`;
const run = promisify(execFile), relative = (f) => path.relative(root, f).split(path.sep).join('/');
const git = (...a) => execFileSync('git', ['-C', root, ...a], { encoding: 'utf8', maxBuffer: 1 << 30 });

async function asked(modules, tests) {
  const cache = path.join(root, '.cache', 'unity-compile'), { data, results } = await compiledGame({ unityDir, root, cache, log: () => {} });
  const broken = results.filter((r) => r.errors.length);
  if (broken.length) throw new Error(`the game does not compile (node tools/check/unity-compile.mjs): ${broken[0].errors[0]}`);
  const question = path.join(cache, 'health.json');
  writeFileSync(question, JSON.stringify({ calls: [...new Set(results.map((r) => r.call).filter(Boolean))], modules, tests }));
  const host = opened('Health', data, cache), waiting = host.ask('health', question), answer = await waiting;
  await host.close();
  if (!answer.read) throw new Error('the compiler read none of the game\'s files, so nothing is judged: the paths asked for and the paths compiled do not agree');
  return answer;
}

async function issueStates(text) {
  const numbers = [...new Set(readList(text).map((r) => Number(/\d+/.exec(r.issue ?? '')?.[0])).filter(Boolean))], states = new Map();
  try {
    const repo = /github\.com[/:]([^/]+\/[^/]+?)(?:\.git)?$/.exec(git('remote', 'get-url', 'origin').trim())?.[1] ?? /([^/]+\/[^/]+?)(?:\.git)?$/.exec(git('remote', 'get-url', 'origin').trim())[1];
    for (let i = 0; i < numbers.length; i += 8) await Promise.all(numbers.slice(i, i + 8).map(async (n) => { states.set(n, (await run('gh', ['api', `repos/${repo}/issues/${n}`, '--jq', '.state'])).stdout.trim()); }));
    return { states, said: null };
  } catch (e) { return { states, said: `GitHub did not answer for every experiment (${String(e.stderr || e.message).split('\n')[0].slice(0, 100)}): the dead switches are not all counted` }; }
}

const beside = (name, args) => run(process.execPath, [path.join(root, 'tools/work', name), ...args], { cwd: root, maxBuffer: 1 << 28 }).then(() => ({ name, errors: [] }), (e) => ({ name, errors: `${e.stdout}\n${e.stderr}`.split('\n').filter((l) => l.startsWith('error:')).slice(0, 20).concat(e.stdout || e.stderr ? [] : [`error: ${name}: ${e.message}`]) }));

export async function main(args) {
  if (args.includes('--help')) { console.log(usage); return 0; }
  const proxied = process.env.HTTPS_PROXY || process.env.https_proxy;
  if (proxied && !process.env.NODE_USE_ENV_PROXY) return spawnSync(process.execPath, ['--no-warnings', ...process.argv.slice(1)], { stdio: 'inherit', env: { ...process.env, NODE_USE_ENV_PROXY: '1', NODE_EXTRA_CA_CERTS: process.env.NODE_EXTRA_CA_CERTS ?? process.env.SSL_CERT_FILE ?? '' } }).status ?? 2;
  const began = Date.now(), json = args.includes('--json') ? args[args.indexOf('--json') + 1] : null, wanted = args.filter((a) => kinds.some(([k]) => k === a));
  const strange = args.filter((a) => !wanted.includes(a) && a !== json && !['--alone', '--json', '--write', '--accept'].includes(a));
  if (strange.length) { console.log(`not known: ${strange.join(' ')}\n${usage}`); return 2; }
  const paths = git('ls-files', '--cached', '--others', '--exclude-standard').split('\n').filter(Boolean), map = readMap(readFileSync(path.join(root, 'tools/work/modules.txt'), 'utf8'));
  const texts = new Map(paths.filter((p) => isGame(p) && moduleOf(p, map) && !watchers.has(moduleOf(p, map))).map((p) => { try { return [p, readFileSync(path.join(root, p), 'utf8')]; } catch { return [p, null]; } }).filter(([, t]) => t !== null));
  const others = args.includes('--alone') ? [] : [beside('lint.mjs', ['--full'])];
  const answer = await asked(Object.fromEntries([...texts.keys()].filter((p) => p.endsWith('.cs')).map((p) => [path.join(root, p), moduleOf(p, map)])), paths.filter((p) => p.endsWith('.cs') && (/^core\/Tests/.test(p) || /\/Tests\//.test(p))).map((p) => path.join(root, p)));
  if (!args.includes('--alone')) others.push(beside('inside.mjs', ['--check']));
  const commits = git('log', '--no-merges', '--since=30 days ago', '--format=%x01', '--name-only', '--no-renames', '--', 'unity/Assets/Boat/Scripts').split('\x01').map((c) => c.split('\n').filter((p) => texts.has(p))).filter((c) => c.length);
  const history = changesIn(commits), issues = await issueStates(texts.get(ListFile) ?? '');
  const found = [...fromCompiler(answer, history.times, relative), ...togetherOf(history, texts, map), ...shadersOf(references(texts, map).refs), ...deadSwitches(texts.get(ListFile) ?? '', ListFile, issues.states)].sort((a, b) => b.weight - a.weight || (a.path < b.path ? -1 : a.path > b.path ? 1 : a.line - b.line));
  const counts = countsIn(found), line = (f) => `${f.path}:${f.line}: ${f.said}`;
  if (json) writeFileSync(json, JSON.stringify({ found, web: answer.web }, null, 1));
  if (args.includes('--write') || args.includes('--accept')) {
    const known = args.includes('--accept') ? null : readCounts(readFileSync(path.join(root, CountsFile), 'utf8'));
    writeFileSync(path.join(root, CountsFile), countsText(known ? new Map([...counts].map(([k, n]) => [k, Math.min(n, known.get(k) ?? n)])) : counts));
    console.log(`wrote ${CountsFile}`);
  }
  for (const k of wanted) { console.log(`\n${kinds.find(([x]) => x === k)[1]}: ${counts.get(k)}`); for (const f of found.filter((x) => x.kind === k)) console.log(`  ${line(f)}`); }
  if (!wanted.length) {
    console.log('the ten that matter most, two of a kind at most:');
    topTen(found).forEach((f, i) => console.log(`${String(i + 1).padStart(2)}. ${line(f)}`));
    console.log('\nhow many of each, and the worst:');
    for (const [k, title] of kinds) { const worst = found.find((f) => f.kind === k); console.log(`  ${k.padEnd(9)}${String(counts.get(k)).padStart(5)}  ${title}${worst ? `; the worst at ${worst.path.split('/').slice(-2).join('/')}:${worst.line}` : ''}`); }
    const web = [...answer.web].sort((a, b) => b.uses - a.uses);
    console.log(`\nthe web between the modules, as the compiler sees it: ${web.length} pairs, ${web.reduce((n, w) => n + w.uses, 0)} uses; the thickest: ${web.slice(0, 8).map((w) => `${w.from} > ${w.to} ${w.uses} (${w.types} types)`).join(', ')}`);
  }
  if (issues.said) console.log(`note: ${issues.said}`);
  const errors = [...(args.includes('--accept') ? [] : risen(counts, readCounts(readFileSync(path.join(root, CountsFile), 'utf8')))).map((e) => `error: ${e}`), ...(await Promise.all(others)).flatMap((o) => o.errors)];
  for (const e of errors) console.log(e);
  console.log(`${errors.length ? `${errors.length} error(s)` : 'nothing is worse than is held'} (${answer.read} files read by the compiler, ${commits.length} commits, ${Math.round((Date.now() - began) / 1000)} s)`);
  return errors.length ? 1 : 0;
}
