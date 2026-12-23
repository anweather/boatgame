#!/usr/bin/env node
// The experiments' board file (T162, T163): one experiment marked answered with its verdict, result and write-up, tagged from the ontology, or the experiments listed by where they run, their status and their tag, keeping board.json's own format.
import { readFileSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { checkTags, ontologyFile, readOntology, tagIds } from './ontology.mjs';

export const defaultBoard = 'docs/research/experiments/board.json';
export const wheres = ['outside', 'unity', 'players'];
export const statuses = ['queued', 'running', 'needs-unity', 'answered', 'done', 'taken', 'dropped'];
const usage = `node tools/work/experiments.mjs <command> [--board <file>]
  set <issue> --verdict "<verdict>" --result "<result>" --path <readme>
                     mark one experiment answered, with its verdict, its result in a sentence or two and its write-up's path
  tag <issue> <tag>[,<tag>...]
                     set an experiment's one to three tags, each a tag id in ${ontologyFile}
  list [--where ${wheres.join('|')}] [--status ${statuses.join('|')}] [--tag <tag>]
                     the experiments, one a line: issue, status, where, theme, verdict, question and tags
  --board            the board's file (default ${defaultBoard}, from the current folder: the research worktree,
                     branch chore/T162-video-research); written back indented by 1 with no final newline`;

export const readBoard = (file) => JSON.parse(readFileSync(file, 'utf8'));
export const boardText = (rows) => JSON.stringify(rows, null, 1);
export const writeBoard = (file, rows) => writeFileSync(file, boardText(rows));

export function answer(rows, issue, { verdict, result, path: readme }) {
  const n = Number(issue);
  const row = rows.find((r) => r.issue === n);
  if (!row) throw new Error(`no experiment #${issue} on the board`);
  for (const [name, value] of [['verdict', verdict], ['result', result], ['path', readme]])
    if (typeof value !== 'string' || !value.trim()) throw new Error(`--${name} is needed`);
  row.status = 'answered';
  row.verdict = verdict;
  row.result = result;
  row.path = readme.replace(/\\/g, '/');
  return row;
}

export function tag(rows, issue, tags, known) {
  const n = Number(issue);
  const row = rows.find((r) => r.issue === n);
  if (!row) throw new Error(`no experiment #${issue} on the board`);
  const list = String(tags ?? '').split(',').map((s) => s.trim()).filter(Boolean);
  const wrong = checkTags(list, known);
  if (wrong.length) throw new Error(`#${issue} ${wrong.join('; ')}`);
  row.tags = list;
  return row;
}

export function pick(rows, { where, status, tag: one } = {}) {
  if (where && !wheres.includes(where)) throw new Error(`--where is one of ${wheres.join(', ')}`);
  if (status && !statuses.includes(status)) throw new Error(`--status is one of ${statuses.join(', ')}`);
  return rows.filter((r) => (!where || r.where === where) && (!status || r.status === status) && (!one || (r.tags ?? []).includes(one)));
}

export const lineOf = (r) =>
  `#${r.issue}  ${String(r.status).padEnd(11)} ${String(r.where).padEnd(7)} ${String(r.theme).padEnd(8)} ${(r.verdict || '-').padEnd(9)} ${r.question}${r.tags?.length ? `  [${r.tags.join(', ')}]` : ''}`;

function flags(argv) {
  const f = {};
  const rest = [];
  for (let i = 0; i < argv.length; i++) {
    if (argv[i].startsWith('--')) { f[argv[i].slice(2)] = argv[i + 1]; i++; }
    else rest.push(argv[i]);
  }
  return { f, rest };
}

export function main(argv, { log = console.log, cwd = process.cwd() } = {}) {
  const [command, ...more] = argv;
  if (!command || command === '--help' || command === '-h') { log(usage); return command ? 0 : 1; }
  const { f, rest } = flags(more);
  const file = path.resolve(cwd, f.board ?? defaultBoard);
  const rows = readBoard(file);
  if (command === 'set') {
    const row = answer(rows, rest[0], f);
    writeBoard(file, rows);
    log(lineOf(row));
    return 0;
  }
  if (command === 'tag') {
    const row = tag(rows, rest[0], rest[1], tagIds(readOntology(cwd)));
    writeBoard(file, rows);
    log(lineOf(row));
    return 0;
  }
  if (command === 'list') {
    const found = pick(rows, f);
    for (const r of found) log(lineOf(r));
    log(`${found.length} of ${rows.length} experiments`);
    return 0;
  }
  log(usage);
  return 1;
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  try { process.exit(main(process.argv.slice(2))); } catch (e) { console.error(e.message); process.exit(1); }
}
