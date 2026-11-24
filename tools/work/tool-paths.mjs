// The tools' paths named in the repository's live files (T76): every `tools/...` named in the code, the CLAUDE.md files, the docs, the skills and the open specs is a file or folder that is there. The history (the log, the finished tasks' specs, the studies, the playtests, the reports) keeps the paths of its day and is not read. Named and not there on purpose: the 5e game's own (elsewhere), and the tools gone that old comments and the lint hook's fallback for an old checkout still name (gone).
import { execFileSync } from 'node:child_process';
import { existsSync, readFileSync } from 'node:fs';
import path from 'node:path';
import { root } from '../lib/machine.mjs';

export const made = ['tools/atlas/out', 'tools/loop/out', 'tools/nature/out', 'tools/sealook/data.js', 'tools/sealook/refs'];
export const elsewhere = ['tools/workers/', 'tools/probe.sh'];
export const gone = ['tools/tour.sh', 'tools/cost.sh', 'tools/sky.sh', 'tools/lint.mjs'];
const history = /^(docs\/backlog\/LOG\.md|docs\/backlog\/tasks\.json|docs\/BACKLOG\.md|docs\/studies\/|docs\/playtests\/|reports\/|research_notes\/|docs\/backlog\/pictures\/|docs\/backlog\/issues\.json)/;
const readable = /\.(mjs|js|cs|md|txt|py|sh|json|html|compute|hlsl|shader|ps1|csproj|runsettings)$|(^|\/)\.gitignore$/i;
const named = /(?<![A-Za-z0-9_.-])tools\/[A-Za-z0-9_./-]*/g;

export function namedPaths(text) {
  const found = [];
  for (const m of text.matchAll(named)) {
    const next = text[m.index + m[0].length] ?? '';
    if (next && '*<${['.includes(next)) continue;
    const p = m[0].replace(/[./-]+$/, '');
    if (p === 'tools' || elsewhere.some((e) => m[0].startsWith(e)) || gone.includes(p)) continue;
    found.push({ path: p, line: text.slice(0, m.index).split('\n').length });
  }
  return found;
}

export function missing({ files, read, exists, done = new Set() }) {
  const out = [];
  for (const f of files) {
    if (history.test(f) || !readable.test(f) || f.includes('/fixtures/') || f === 'tools/work/tool-paths.test.mjs') continue;
    const spec = f.match(/^docs\/backlog\/([A-Z]+[0-9]+)-[^/]*\.md$/);
    if (spec && done.has(spec[1])) continue;
    for (const { path: p, line } of namedPaths(read(f))) {
      if (made.some((m) => p === m || p.startsWith(m + '/'))) continue;
      if (!exists(p)) out.push(`${f}:${line}: ${p}`);
    }
  }
  return out;
}

export function missingHere(repo = root) {
  const files = execFileSync('git', ['ls-files'], { cwd: repo, encoding: 'utf8' }).trim().split('\n');
  const tasks = path.join(repo, 'docs', 'backlog', 'tasks.json');
  const done = new Set(existsSync(tasks) ? JSON.parse(readFileSync(tasks, 'utf8')).tasks.filter((t) => t.status === 'done').map((t) => t.id) : []);
  return missing({ files, read: (f) => readFileSync(path.join(repo, f), 'utf8'), exists: (p) => existsSync(path.join(repo, p)), done });
}

if (process.argv[1] && path.resolve(process.argv[1]) === path.resolve(new URL(import.meta.url).pathname.replace(/^\/([A-Za-z]:)/, '$1'))) {
  const gone = missingHere();
  console.log(gone.length ? gone.join('\n') : 'every tool path named is there');
  process.exit(gone.length ? 1 : 0);
}
