// Everything that must hold, in one command: no rule asks Unity, the rules build and pass their tests, all of them turn, .NET and the page give the same numbers to the bit, and every card runs. Usage: node tools/check.mjs
import { spawn } from 'node:child_process';
import { mkdtempSync, readFileSync, readdirSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { basename, join } from 'node:path';
import { pathToFileURL } from 'node:url';
import { plays } from './played.mjs';
import { at, dotnet, filesIn, kinder, root, rulesAt, thingsAt, turnerAsks, unityIn } from './lib.mjs';

const began = Date.now(), folder = mkdtempSync(join(tmpdir(), 'check-'));
let wrong = 0;
const says = (what, faults, fine) => { wrong += faults.length ? 1 : 0; console.log(faults.length ? `WRONG  ${what}\n  ${faults.join('\n  ')}` : `ok     ${what}: ${fine}`); };
const runs = (args, env) => new Promise((done) => {
  const child = spawn(dotnet(), args, { cwd: root, env: { ...process.env, ...env }, detached: process.platform !== 'win32' });
  let said = '';
  const ends = () => { try { process.kill(process.platform === 'win32' ? child.pid : -child.pid, 'SIGKILL'); } catch { child.kill(); } };
  const late = setTimeout(() => { said += '\nit did not end in 60 seconds: is there a loop without an end?\n'; ends(); }, 60000);
  process.on('SIGINT', () => { ends(); process.exit(1); });
  for (const s of [child.stdout, child.stderr]) s.on('data', (d) => (said += d));
  child.on('close', (code) => { clearTimeout(late); done({ code: code ?? 1, said }); });
});

const rules = filesIn(rulesAt, '.cs');
says('no rule asks Unity', rules.flatMap(unityIn), `${rules.length} files`);

const js = join(folder, 'rules.mjs');
const [tests, turned] = await Promise.all([
  runs(['test', at('core/Tests'), '-v', 'q', '--nologo', '--logger', 'console;verbosity=normal'], { NUMBERS_TO: folder }),
  runs(turnerAsks(js, '--runs', at('core/Tests'), '--runs', at('tools/turn/corners'))),
]);
const passed = /^\s+Passed: (\d+)/m.exec(tests.said)?.[1];
const told = tests.said.split('\n').filter((l) => l.trim() && !/^(?:Test run for|VSTest|VSTEST|Starting test|A total of|\s+Determining|\s+Restored|\s*Stack Trace:$|\s+Passed |\s+at (?:System|Xunit|InvokeStub)|\[xUnit|\s*(?:Standard Output|Test Run|Total tests|Total time))|: warning /.test(l)).map((l) => l.replaceAll(root, '.'));
says('the rules\' tests', tests.code ? [...new Set(told)].slice(0, 40) : [], `${passed} pass`);
const turn = turned.said.startsWith('{') ? JSON.parse(turned.said) : { refused: [turned.said.trim()] };
says('every rule crosses to the page', turn.refused.map(kinder), `${turn.methods} methods`);

if (turn.fine) {
  const { rules: all } = await import(pathToFileURL(js)), kept = readdirSync(folder).filter((f) => f.endsWith('.bin')), off = [];
  let many = 0;
  for (const f of kept) {
    const run = basename(f, '.bin'), net = new Uint8Array(readFileSync(join(folder, f))), a = new Float32Array(net.buffer), b = Float32Array.from(all[run].Numbers()), ab = new Int32Array(a.buffer), bb = new Int32Array(b.buffer);
    const first = ab.length === bb.length ? ab.findIndex((v, i) => v !== bb[i] && !(Number.isNaN(a[i]) && Number.isNaN(b[i]))) : Math.min(ab.length, bb.length);
    if (first >= 0) off.push(`${run}: number ${first} is ${a[first]} in .NET and ${b[first]} on the page`);
    many += ab.length;
  }
  if (kept.length) says('the same numbers in both', off, `${many} numbers of ${kept.length} runs, to the bit`);
  says('the cards run', await cards(all), `${filesIn(thingsAt, '.js').length} cards`);
}
rmSync(folder, { recursive: true, force: true });
console.log(`${wrong ? `${wrong} wrong` : 'all is well'} (${((Date.now() - began) / 1000).toFixed(1)} s)`);
process.exitCode = wrong ? 1 : 0;

async function cards(all) {
  const faults = [], finite = (v, had = 0) => (typeof v === 'number' ? Number.isFinite(v) : v === undefined ? false : !v || typeof v !== 'object' || had > 3 || Object.values(v).every((w) => finite(w, had + 1)));
  const see = Object.fromEntries(['body', 'line', 'ring', 'fan'].map((n) => [n, (...given) => { if (given[0] === undefined || !given.every((g) => g === undefined || finite(g))) throw new Error(`see.${n} is given something that is no number`); }]));
  see.shape = (s) => { if (!s?.corners?.length || !s.triangles.every((i) => i < s.corners.length)) throw new Error('see.shape is given no shape'); };
  const played = await plays(all, (name, what, e) => { const file = `page/things/${name}.js`; if (!faults.some((l) => l.startsWith(file))) faults.push(`${file}: ${what}: ${e.message}`); });
  for (const { name, thing } of played.things) if (!thing.title || !thing.says) faults.push(`page/things/${name}.js: it wants a title and says: what one should see`);
  for (let i = 0; i < 120; i++) { played.step(1 / 60); if (i % 20 === 0) played.draw(see); }
  return faults;
}
