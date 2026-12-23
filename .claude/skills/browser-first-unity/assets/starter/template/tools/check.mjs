// Everything that must hold, in one command: no rule asks Unity, the rules build and pass their tests, all of them turn, .NET and the page give the same numbers to the bit, and every card runs. Usage: node tools/check.mjs
import { spawn } from 'node:child_process';
import { mkdtempSync, readFileSync, readdirSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { basename, join } from 'node:path';
import { pathToFileURL } from 'node:url';
import { at, dotnet, filesIn, kinder, root, rulesAt, shown, thingsAt, turnerAsks, unityIn } from './lib.mjs';

const began = Date.now(), folder = mkdtempSync(join(tmpdir(), 'check-'));
let wrong = 0;
const says = (what, faults, fine) => { wrong += faults.length ? 1 : 0; console.log(faults.length ? `WRONG  ${what}\n  ${faults.join('\n  ')}` : `ok     ${what}: ${fine}`); };
const runs = (args, env) => new Promise((done) => {
  const child = spawn(dotnet(), args, { cwd: root, env: { ...process.env, ...env } });
  let said = '';
  for (const s of [child.stdout, child.stderr]) s.on('data', (d) => (said += d));
  child.on('close', (code) => done({ code, said }));
});

const rules = filesIn(rulesAt, '.cs');
says('no rule asks Unity', rules.flatMap(unityIn), `${rules.length} files`);

const js = join(folder, 'rules.mjs');
const [tests, turned] = await Promise.all([
  runs(['test', at('core/Tests'), '-v', 'q', '--nologo'], { NUMBERS_TO: folder }),
  runs(turnerAsks(js, '--runs', at('core/Tests'), '--runs', at('tools/turn/corners'))),
]);
const passed = /Passed:\s+(\d+)/.exec(tests.said)?.[1];
const told = tests.said.split('\n').filter((l) => l.trim() && !/^(?:Test run for|VSTest|VSTEST|Starting test|A total of|\s+Determining|\s+Restored|\s*Stack Trace:$)|: warning /.test(l)).map((l) => l.replaceAll(root, '.'));
says('the rules\' tests', tests.code ? [...new Set(told)].slice(0, 40) : [], `${passed} pass`);
const turn = turned.said.startsWith('{') ? JSON.parse(turned.said) : { refused: [turned.said] };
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
  const faults = [], states = new Map(), things = [];
  const point = (x, y, z) => all.Vector3.make_Single_Single_Single(x, y, z), world = { walker: all.Walker.Make(point(0, 0, 0)), seconds: 0, point, of: (n) => states.get(n.toLowerCase())?.it ?? null, ground: () => 0 };
  const finite = (v, had = 0) => (typeof v === 'number' ? Number.isFinite(v) : v === undefined ? false : !v || typeof v !== 'object' || had > 3 || Object.values(v).every((w) => finite(w, had + 1)));
  const see = Object.fromEntries(['body', 'line', 'ring', 'fan'].map((n) => [n, (...given) => { if (given[0] === undefined || !given.every((g) => g === undefined || finite(g))) throw new Error(`see.${n} is given something that is no number`); }]));
  see.shape = (s) => { if (!s?.corners?.length || !s.triangles.every((i) => i < s.corners.length)) throw new Error('see.shape is given no shape'); };
  for (const f of filesIn(thingsAt, '.js')) {
    const tries = (what, does) => { try { return does(); } catch (e) { if (!faults.some((l) => l.startsWith(shown(f)))) faults.push(`${shown(f)}: ${what}: ${e.message}`); return null; } };
    const thing = (await import(pathToFileURL(f)).catch((e) => { faults.push(`${shown(f)}: ${e.message}`); return {}; })).default;
    if (!thing) continue;
    if (!thing.title || !thing.says) faults.push(`${shown(f)}: it wants a title and says: what one should see`);
    const c = { thing, tries, it: tries('make', () => thing.make?.({ rules: all })) ?? null };
    c.built = tries('build', () => thing.build?.({ rules: all, it: c.it })) ?? null;
    states.set(basename(f, '.js').toLowerCase(), c);
    things.push(c);
  }
  for (let i = 0; i < 120; i++) {
    world.seconds += 1 / 60;
    for (const { thing, tries, it, built } of things) {
      const given = { rules: all, it, built, world };
      tries('step', () => thing.step?.({ ...given, dt: 1 / 60 }));
      if (i % 20 === 0) tries('draw', () => thing.draw?.({ ...given, see }));
      if (i % 20 === 0) tries('ground', () => { if (thing.ground && !Number.isFinite(thing.ground({ ...given, at: world.walker.at }))) throw new Error('gives no number'); });
    }
  }
  return faults;
}
