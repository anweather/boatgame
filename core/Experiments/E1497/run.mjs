// Experiment #1497: runs each long test class alone under dotnet-coverage, the island cache emptied first, and keeps the repository files it ran a line of, with how many lines, a JSON file a class.
import { spawnSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, readdirSync, rmSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { load } from '../../../tools/check/picked.mjs';
import { layout } from '../../../tools/lib/testprojects.mjs';
import { longClasses, readTrxFolder } from '../../../tools/lib/longpass.mjs';

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..', '..', '..');
const out = path.join(root, 'docs/research/experiments/1497-test-map/runs');
const work = path.join(root, '.cache/e1497');
const order = ['Measure', 'Life', 'Editor', 'Goals', 'Valleychem', 'Integration.Patches', 'Integration.Sailing', 'Landplan', 'Integration.Islands', 'Sea', 'Sky', 'Islandmaker', 'Boats', 'Ship'];
const rank = (p) => { const i = order.findIndex((o) => p.endsWith(`Tests.${o}.csproj`)); return i < 0 ? order.length : i; };

export function ranFiles(xml, at) {
  const lines = new Map();
  for (const part of xml.split('<class ').slice(1)) {
    const name = (part.match(/filename="([^"]+)"/) ?? [])[1];
    const rel = name && path.relative(at, name).replace(/\\/g, '/');
    if (!rel || rel.startsWith('..')) continue;
    const hit = lines.get(rel) ?? new Set();
    for (const m of part.split('</class>')[0].matchAll(/<line number="(\d+)" hits="([1-9]\d*)"/g)) hit.add(+m[1]);
    lines.set(rel, hit);
  }
  return Object.fromEntries([...lines].filter(([, h]) => h.size).sort(([a], [b]) => a.localeCompare(b)).map(([f, h]) => [f, h.size]));
}

const isMain = process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url);
if (isMain) {
  const only = process.argv.slice(2);
  const ctx = load(root);
  const classes = longClasses(ctx, layout(ctx)).filter((x) => !only.length || only.includes(x.c)).sort((a, b) => rank(a.p) - rank(b.p) || a.c.localeCompare(b.c));
  mkdirSync(out, { recursive: true });
  for (const x of classes) {
    const kept = path.join(out, `${x.c}.json`);
    if (existsSync(kept)) continue;
    rmSync(path.join(root, '.cache/islands'), { recursive: true, force: true });
    rmSync(work, { recursive: true, force: true });
    mkdirSync(work, { recursive: true });
    const xml = path.join(work, 'run.cobertura.xml');
    const line = `dotnet test ${x.p} --no-build --logger trx --results-directory ${work}/trx -- "NUnit.Where=cat == Long && class == ${x.c}"`;
    const began = Date.now();
    const r = spawnSync('dotnet-coverage', ['collect', '-f', 'cobertura', '-o', xml, line], { cwd: root, encoding: 'utf8', maxBuffer: 1 << 28 });
    const seconds = Math.round((Date.now() - began) / 1000);
    const results = readTrxFolder(path.join(work, 'trx')).get(x.c) ?? null;
    const files = existsSync(xml) ? ranFiles(readFileSync(xml, 'utf8'), root) : {};
    writeFileSync(kept, JSON.stringify({ class: x.c, project: x.p, file: x.file, seconds, exit: r.status, results, files }, null, 1) + '\n');
    console.log(`${x.c}: ${seconds} s, exit ${r.status}, ${JSON.stringify(results)}, ${Object.keys(files).length} files ran`);
  }
  console.log(`kept ${readdirSync(out).length} of ${classes.length}`);
}
