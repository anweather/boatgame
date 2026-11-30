#!/usr/bin/env node
// The spell chemistry piece (D41): sync takes the 5e game's chemistry core at a tag into packages/com.anweather.chemistry-core (read only, its files' hashes in Vendored~/vendored.json) and the game's rules into unity/Assets/StreamingAssets/Chemistry (the 5e rules with the game's own: every chance counted, and the material kinds the 5e rules do not have); check says whether the piece is as synced and the rules are the 5e ones with only the game's own added.
import { createHash } from 'node:crypto';
import { execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, readdirSync, readFileSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

export const piece = 'packages/com.anweather.chemistry-core';
export const record = `${piece}/Vendored~/vendored.json`;
export const upstreamRules = `${piece}/Vendored~/rules`;
export const rulesDir = 'unity/Assets/StreamingAssets/Chemistry';
export const ruleFiles = ['materials.json', 'reactions.json', 'sim.json', 'elements.json'];
export const ownFiles = ['README.md', 'README.md.meta'];
export const simOwn = [
  { why: 'every chance counted, none drawn (D2, D23)', find: /"chance":\s*\{[^\n]*\}/g, put: '"chance": { "adapter": "counted", "sites": {} }' },
  { why: "no raiders: the 5e defense field is not the game's, and its kinds are entities the four files do not hold", find: /"kinds":\s*\[[^\]]*\]/g, put: '"kinds": []' },
  { why: 'no meteors: their spell is not in the four files (spells are not taken yet)', find: /,\s*"spell":\s*"[^"]*"/g, put: '' },
];

const from5e = 'packages/com.anweather.chemistry-core';
const taken = [/^package\.json(\.meta)?$/, /^Runtime\.meta$/, /^Runtime\/[^/]+\.(cs|asmdef)(\.meta)?$/, /^Runtime\/Land\.meta$/, /^Runtime\/Land\/[^/]+$/];
const root = join(dirname(fileURLToPath(import.meta.url)), '..', '..');

const usage = `node tools/make/chemistry.mjs sync <the 5e game's clone> <tag>
  takes the chemistry core at that tag into ${piece} (package.json, Runtime's own files and Runtime/Land: not Play,
  Golf or Dragon), the four rule files into ${upstreamRules}, and makes ${rulesDir} again from them with the game's own
  (sim.json: every chance counted, no raiders, no meteors; the material kinds the 5e rules lack, kept from the files there)
node tools/make/chemistry.mjs check
  the piece's files are those synced, byte for byte, and ${rulesDir} is the synced rules with only the game's own added`;

const sha = (bytes) => createHash('sha256').update(bytes).digest('hex');

function filesUnder(dir, at = '') {
  const out = [];
  for (const name of readdirSync(join(dir, at)).sort()) {
    const rel = at ? `${at}/${name}` : name;
    if (statSync(join(dir, rel)).isDirectory()) out.push(...filesUnder(dir, rel));
    else out.push(rel);
  }
  return out;
}

export const isTaken = (rel) => taken.some((re) => re.test(rel));

const rowPattern = /^ {4}"([^"]+)":\s*\{.*\},?$/;

export function terrainRows(text) {
  const lines = text.split('\n');
  const open = lines.indexOf('  "terrain": {');
  if (open < 0) throw new Error('materials.json: no "terrain" block at the top level');
  let close = open + 1;
  while (close < lines.length && !/^ {2}\},?$/.test(lines[close])) close++;
  const rows = lines.slice(open + 1, close).map((line, i) => {
    const m = rowPattern.exec(line);
    if (!m) throw new Error(`materials.json:${open + 2 + i}: a terrain row is one line, "name": { ... }`);
    return { key: m[1], line: line.replace(/,$/, '') };
  });
  return { lines, open, close, rows };
}

export function ownRows(boatText, upstreamText) {
  const theirs = new Set(terrainRows(upstreamText).rows.map((r) => r.key));
  return terrainRows(boatText).rows.filter((r) => !theirs.has(r.key));
}

export function derive(upstream, own) {
  const out = { ...upstream };
  const t = terrainRows(upstream['materials.json']);
  const theirs = new Set(t.rows.map((r) => r.key));
  for (const r of own) if (theirs.has(r.key)) throw new Error(`the 5e rules now have a terrain "${r.key}" too: name the game's kind apart, or take theirs`);
  const rows = [...t.rows.map((r) => r.line), ...own.map((r) => r.line)];
  out['materials.json'] = [...t.lines.slice(0, t.open + 1), ...rows.map((l, i) => (i < rows.length - 1 ? l + ',' : l)), ...t.lines.slice(t.close)].join('\n');
  let sim = upstream['sim.json'];
  for (const own of simOwn) {
    const found = sim.match(own.find) ?? [];
    if (found.length !== 1) throw new Error(`sim.json: ${found.length} places for the game's own change (${own.why}), not one: ${own.find}`);
    sim = sim.replace(found[0], own.put);
  }
  out['sim.json'] = sim;
  return out;
}

const read = (at, rel) => readFileSync(join(at, rel), 'utf8');

export function check(at = root) {
  const problems = [];
  if (!existsSync(join(at, record))) return [`${record} is missing: node tools/make/chemistry.mjs sync <the 5e game's clone> <tag>`];
  const rec = JSON.parse(read(at, record));
  const files = filesUnder(join(at, piece)).filter((f) => !f.startsWith('Vendored~/') && !ownFiles.includes(f));
  for (const f of files) {
    if (!(f in rec.files)) problems.push(`${piece}/${f} was not synced: the piece is read only (a fix goes to the 5e game, then comes back with a sync)`);
    else if (sha(readFileSync(join(at, piece, f))) !== rec.files[f]) problems.push(`${piece}/${f} differs from ${rec.tag}: the piece is read only (a fix goes to the 5e game, then comes back with a sync)`);
  }
  for (const f of Object.keys(rec.files)) if (!files.includes(f)) problems.push(`${piece}/${f} is gone since the sync from ${rec.tag}`);
  const upstream = {};
  for (const f of ruleFiles) {
    const rel = `${upstreamRules}/${f}`;
    if (!existsSync(join(at, rel))) { problems.push(`${rel} is missing`); continue; }
    upstream[f] = read(at, rel);
    if (sha(Buffer.from(upstream[f])) !== rec.rules[f]) problems.push(`${rel} differs from ${rec.tag}'s rules/${f}`);
  }
  if (problems.length) return problems;
  try {
    const want = derive(upstream, ownRows(read(at, `${rulesDir}/materials.json`), upstream['materials.json']));
    for (const f of ruleFiles) if (read(at, `${rulesDir}/${f}`) !== want[f]) problems.push(`${rulesDir}/${f} is not ${rec.tag}'s with the game's own added (the sim's own changes, simOwn; its own material kinds as rows of their own, after theirs): node tools/make/chemistry.mjs sync again, or put the change in a kind of its own`);
  } catch (e) {
    problems.push(e.message);
  }
  return problems;
}

function sync(clone, tag) {
  const git = (...a) => execFileSync('git', ['-C', clone, ...a], { maxBuffer: 1 << 28 });
  const commit = git('rev-list', '-n', '1', tag).toString().trim();
  const listed = git('ls-tree', '-r', '--name-only', tag, from5e + '/').toString().split('\n').filter(Boolean).map((p) => p.slice(from5e.length + 1));
  const keep = Object.fromEntries(ownFiles.filter((f) => existsSync(join(root, piece, f))).map((f) => [f, readFileSync(join(root, piece, f))]));
  const own = existsSync(join(root, rulesDir, 'materials.json')) && existsSync(join(root, upstreamRules, 'materials.json'))
    ? ownRows(read(root, `${rulesDir}/materials.json`), read(root, `${upstreamRules}/materials.json`))
    : [];
  rmSync(join(root, piece), { recursive: true, force: true });
  const files = {};
  for (const rel of listed.filter(isTaken)) {
    const bytes = git('show', `${commit}:${from5e}/${rel}`);
    mkdirSync(dirname(join(root, piece, rel)), { recursive: true });
    writeFileSync(join(root, piece, rel), bytes);
    files[rel] = sha(bytes);
  }
  for (const [f, bytes] of Object.entries(keep)) writeFileSync(join(root, piece, f), bytes);
  const upstream = {}, rules = {};
  mkdirSync(join(root, upstreamRules), { recursive: true });
  for (const f of ruleFiles) {
    const bytes = git('show', `${commit}:rules/${f}`);
    writeFileSync(join(root, upstreamRules, f), bytes);
    upstream[f] = bytes.toString('utf8');
    rules[f] = sha(bytes);
  }
  const rec = { from: 'anweather/5e-compatible-game', tag, commit, taken: taken.map((re) => re.source), files, rules };
  writeFileSync(join(root, record), JSON.stringify(rec, null, 2) + '\n');
  const made = derive(upstream, own);
  mkdirSync(join(root, rulesDir), { recursive: true });
  for (const f of ruleFiles) writeFileSync(join(root, rulesDir, f), made[f]);
  console.log(`synced ${Object.keys(files).length} files and ${ruleFiles.length} rule files from ${tag} (${commit.slice(0, 8)}); the game's own kinds kept: ${own.map((r) => r.key).join(', ') || 'none'}`);
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const [what, ...rest] = process.argv.slice(2);
  if (what === 'sync' && rest.length === 2) sync(resolve(rest[0]), rest[1]);
  else if (what === 'check') {
    const problems = check();
    for (const p of problems) console.log(p);
    console.log(problems.length ? `${problems.length} problems` : 'the chemistry piece is as synced, and its rules are the 5e ones with the game\'s own added');
    process.exit(problems.length ? 1 : 0);
  } else {
    console.log(usage);
    process.exit(what === '--help' || what === '-h' ? 0 : 1);
  }
}
