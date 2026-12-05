#!/usr/bin/env node
// The valley isle's file (I20): sync copies the isle's file (island.json and island.bin), made by the 5e game's own tool at a tag, into unity/Assets/StreamingAssets/ValleyIsle, only when each file's bytes and SHA-256 are those the tag's manifest names, and keeps the manifest with where it came from beside them; check says whether the copies are still those the sync took.
import { createHash } from 'node:crypto';
import { execFileSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, mkdtempSync, readFileSync, realpathSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

export const folder = 'unity/Assets/StreamingAssets/ValleyIsle';
export const recordName = 'island-file.json';
export const record = `${folder}/${recordName}`;
export const files = ['island.json', 'island.bin'];
export const manifestIn5e = 'world/maps/valley-isle/island-file.json';
const tool = 'core/Island.File';
const root = join(dirname(fileURLToPath(import.meta.url)), '..', '..');

const usage = `node tools/make/valley-isle.mjs sync <the 5e game's clone> <tag> [--made <folder>]
  makes the valley isle's file at that tag (dotnet run --project ${tool} -c Release in a copy of the tag's tree, or takes
  a folder it made before with --made), checks each file's bytes and SHA-256 against the tag's ${manifestIn5e}, and only
  then copies ${files.join(' and ')} into ${folder} with the manifest (${recordName}, and where it came from)
node tools/make/valley-isle.mjs check
  the copies in ${folder} are the bytes the record names`;

export const sha = (bytes) => createHash('sha256').update(bytes).digest('hex');

export function refusals(manifest, made) {
  const problems = [];
  const named = manifest?.files ?? {};
  for (const f of files) {
    const want = named[f];
    if (!want) { problems.push(`the manifest names no ${f}`); continue; }
    const at = join(made, f);
    if (!existsSync(at)) { problems.push(`${f} was not made`); continue; }
    const bytes = readFileSync(at);
    if (bytes.length !== want.bytes) problems.push(`${f} is ${bytes.length} bytes, the manifest says ${want.bytes}`);
    const got = sha(bytes);
    if (got !== want.sha256) problems.push(`${f}'s SHA-256 is ${got}, the manifest says ${want.sha256}`);
  }
  return problems;
}

export function take(manifest, made, source, into = root) {
  const problems = refusals(manifest, made);
  if (problems.length) return problems;
  const to = join(into, folder);
  mkdirSync(to, { recursive: true });
  for (const f of files) copyFileSync(join(made, f), join(to, f));
  const rec = { ...source, map: manifest.map, chemCore: manifest.chemCore, files: Object.fromEntries(files.map((f) => [f, manifest.files[f]])) };
  writeFileSync(join(to, recordName), JSON.stringify(rec, null, 2) + '\n');
  return [];
}

export function check(at = root) {
  if (!existsSync(join(at, record))) return [`${record} is missing: node tools/make/valley-isle.mjs sync <the 5e game's clone> <tag>`];
  const rec = JSON.parse(readFileSync(join(at, record), 'utf8'));
  return refusals(rec, join(at, folder)).map((p) => `${folder}: ${p}, not as synced from ${rec.tag} (the isle's file comes only from the 5e game: node tools/make/valley-isle.mjs sync)`);
}

function sync(clone, tag, made) {
  const git = (...a) => execFileSync('git', ['-C', clone, ...a], { maxBuffer: 1 << 28 });
  const commit = git('rev-list', '-n', '1', tag).toString().trim();
  const manifest = JSON.parse(git('show', `${commit}:${manifestIn5e}`).toString('utf8'));
  let work;
  if (!made) {
    work = mkdtempSync(join(realpathSync(tmpdir()), 'valley-isle-'));
    const tree = join(work, 'tree');
    mkdirSync(tree);
    execFileSync('tar', ['-x', '-C', tree], { input: git('archive', commit), maxBuffer: 1 << 30 });
    made = join(work, 'made');
    execFileSync('dotnet', ['run', '--project', join(tree, tool), '-c', 'Release', '--', made], { stdio: ['ignore', 'inherit', 'inherit'] });
  }
  const problems = take(manifest, resolve(made), { from: 'anweather/5e-compatible-game', tag, commit, manifest: manifestIn5e });
  if (work) rmSync(work, { recursive: true, force: true });
  if (problems.length) {
    for (const p of problems) console.log('refused: ' + p);
    console.log(`nothing copied: the isle's file is not the one ${tag}'s manifest names`);
    process.exit(1);
  }
  console.log(`synced the valley isle's file from ${tag} (${commit.slice(0, 8)}, chem-core ${manifest.chemCore}): ${files.map((f) => `${f} ${manifest.files[f].bytes} bytes ${manifest.files[f].sha256.slice(0, 12)}`).join(', ')}`);
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const args = process.argv.slice(2);
  const at = args.indexOf('--made');
  const made = at >= 0 ? args[at + 1] : null;
  const rest = at >= 0 ? args.filter((_, i) => i !== at && i !== at + 1) : args;
  const [what, ...more] = rest;
  if (what === 'sync' && more.length === 2) sync(resolve(more[0]), more[1], made);
  else if (what === 'check') {
    const problems = check();
    for (const p of problems) console.log(p);
    console.log(problems.length ? `${problems.length} problems` : "the valley isle's file is as synced");
    process.exit(problems.length ? 1 : 0);
  } else {
    console.log(usage);
    process.exit(what === '--help' || what === '-h' ? 0 : 1);
  }
}
