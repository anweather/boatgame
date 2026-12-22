#!/usr/bin/env node
// The guards (T44): each of the user's playtest problems, and each thing a task's own tool once proved that still matters, as a pass or a fail with a number against its limit, run one after another (tools/check/guards/<name>.mjs, in the open Editor or against the build); a failing guard leaves a short film of itself. Prints a line a guard and the time the set took, writes guards.json in the folder, and exits 1 when any fails.
import { readdirSync, mkdirSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { pathToFileURL } from 'node:url';
import { root } from '../lib/machine.mjs';
import { release, take } from '../lib/lock.mjs';
import * as editor from '../lib/editor.mjs';
import { verdict, line, stop } from '../lib/guard.mjs';
import { onExit } from '../lib/steps.mjs';

const usage = `node tools/check/guards.mjs [name ...] [--out <folder>] [--no-film] [--list] [--skip a,b] [--each]
    every guard in tools/check/guards/ (or those named), a line each: PASS or FAIL, its number and its limit, a film of
    each that fails (in the folder, default unity/Builds/guards); guards.json there; exits 1 on any failure.
    A build guard needs node tools/make/build.mjs first. --each takes the graphics lock a guard at a time and frees it between
    them, so another clone's tool takes its turn (the slow set after a batch, T64).`;
const args = process.argv.slice(2);
onExit('guards.mjs', 'check');
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (n, d) => { const i = args.indexOf(n); return i >= 0 ? args[i + 1] : d; };
const out = path.resolve(flag('--out', path.join(root, 'unity', 'Builds', 'guards')));
const skip = (flag('--skip', '') ?? '').split(',').filter(Boolean);
const named = args.filter((a, i) => !a.startsWith('--') && !['--out', '--skip'].includes(args[i - 1]));
const folder = path.join(root, 'tools', 'check', 'guards');

const all = [];
for (const f of readdirSync(folder).filter((f) => f.endsWith('.mjs') && !f.endsWith('.test.mjs')).sort()) {
  const g = (await import(pathToFileURL(path.join(folder, f)))).default;
  for (const one of [].concat(g ?? [])) if (one?.name) all.push(one);
}
all.sort((a, b) => (a.order ?? 50) - (b.order ?? 50));
if (args.includes('--list')) { for (const g of all) console.log(`${g.name.padEnd(16)} ${g.task ?? ''}  ${g.what}`); process.exit(0); }
const chosen = all.filter((g) => (!named.length || named.includes(g.name)) && !skip.includes(g.name));
if (!chosen.length) { console.log(`no guard named ${named.join(', ')}: node tools/check/guards.mjs --list`); process.exit(1); }

mkdirSync(out, { recursive: true });
const each = args.includes('--each');
if (!each) await take('guards.mjs');
const began = Date.now();
const results = [];
const shared = { editorErrors: [] };
for (const g of chosen) {
  if (each) await take(`guards.mjs ${g.name}`);
  const t0 = Date.now();
  const ctx = { shared, out, film: !args.includes('--no-film'), folder: path.join(out, g.name), say: (l) => console.log(`    ${l}`) };
  mkdirSync(ctx.folder, { recursive: true });
  if (g.editor) await editor.command('console clear').catch(() => { });
  let r;
  try {
    r = verdict({ ...(await g.run(ctx)) });
  } catch (e) {
    r = { pass: false, error: (e?.message ?? String(e)).split('\n')[0].slice(0, 300) };
  }
  r = { name: g.name, task: g.task, what: g.what, unit: g.unit, build: g.build || undefined, editor: g.editor || undefined, ...r };
  if (!r.pass && ctx.film && g.film && !r.film) {
    try { r.film = await g.film(ctx, r); } catch (e) { r.filmError = (e?.message ?? String(e)).slice(0, 200); }
  }
  if (g.editor) {
    const e = await editor.gameErrors().catch(() => ({ ours: [] }));
    for (const m of e.ours) shared.editorErrors.push({ guard: g.name, message: m });
    await stop();
  }
  r.seconds = Math.round((Date.now() - t0) / 1000);
  if (each) release();
  results.push(r);
  console.log(`${line(r)} [${r.seconds} s]`);
  for (const l of r.lines ?? []) console.log(`    ${l}`);
  writeFileSync(path.join(out, 'guards.json'), JSON.stringify({ at: new Date().toISOString(), seconds: Math.round((Date.now() - began) / 1000), results }, null, 1));
}
if (await editor.playing().catch(() => false)) await stop();
const failed = results.filter((r) => !r.pass);
const took = Math.round((Date.now() - began) / 1000);
console.log(`\nguards: ${results.length - failed.length} passed, ${failed.length} failed${failed.length ? ` (${failed.map((r) => r.name).join(', ')})` : ''}, in ${Math.floor(took / 60)} min ${took % 60} s`);
process.exit(failed.length ? 1 : 0);
