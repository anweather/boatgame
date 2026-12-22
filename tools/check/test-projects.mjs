#!/usr/bin/env node
// The core's test projects by module (T104; tools/lib/testprojects.mjs): --check that core/GameModules.props is fresh, each test file runs in one project and each project compiles the modules its files use, any the map does not allow with its reason; --write core/GameModules.props afresh; --table each project's modules beyond its own and the map's, with their reasons.
import { writeFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { load } from './picked.mjs';
import { check, extras, gameModules, gameModulesText, propsPath, projectName } from '../lib/testprojects.mjs';

const root = path.join(path.dirname(fileURLToPath(import.meta.url)), '..', '..');
const usage = `node tools/check/test-projects.mjs --check   core/GameModules.props fresh, a test file a project (core/Tests.props), each project's
                                             modules (its BoatModule rows) those its files use, a module the map does not allow with Why
node tools/check/test-projects.mjs --write   core/GameModules.props made again from tools/work/modules.txt and core/World's files
node tools/check/test-projects.mjs --table   each project's modules beyond its own and those the map lets it use, with the reasons`;
const args = process.argv.slice(2);
if (!args.length || args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(args.length ? 0 : 1); }
const unknown = args.filter((a) => !['--check', '--write', '--table', '--help', '-h'].includes(a));
if (unknown.length) { console.error(`unknown option ${unknown.join(' ')}\n${usage}`); process.exit(1); }
const ctx = load(root);
const read = (f) => ctx.now(f);
const all = { ...ctx, read };
if (args.includes('--write')) {
  writeFileSync(path.join(root, propsPath), gameModulesText(gameModules(all)));
  console.log(`wrote ${propsPath}`);
} else if (args.includes('--check')) {
  const problems = check(all);
  for (const p of problems) console.log(p);
  console.log(problems.length ? `${problems.length} problems` : 'the test projects hold');
  process.exit(problems.length ? 1 : 0);
} else if (args.includes('--table')) {
  for (const e of extras(all)) {
    console.log(`${projectName(e.module).padEnd(18)} ${String(e.files).padStart(3)} files  ${e.modules.map((m) => m.module).join(' ')}`);
    for (const m of e.extra) console.log(`${''.padEnd(24)}+ ${m.module}: ${m.why}`);
    for (const t of e.moved) console.log(`${''.padEnd(24)}> ${t.file.split('/').pop()}: ${t.why}`);
  }
}
