// The tools' paths named in the repository's live files (T76): every `tools/...` named in the code, the CLAUDE.md files, the docs and the skills is a file or folder that is there. The history (the studies, the playtests, the reports; the backlog's files before T72) keeps the paths of its day and is not read. Named and not there on purpose: the 5e game's own, and the files the browser-first skill gives any new game (elsewhere), and the tools gone that old comments and the lint hook's fallback for an old checkout still name (gone).
import { execFileSync } from 'node:child_process';
import { existsSync, readFileSync } from 'node:fs';
import path from 'node:path';
import { root } from '../lib/machine.mjs';
import { piece, ownFiles } from '../make/chemistry.mjs';
import { folder as valleyIsle } from '../make/valley-isle.mjs';

const licences = 'tools/make/licences/';
const vendored = (f) => f.startsWith(licences) || (f.startsWith(piece + '/') && !ownFiles.includes(f.slice(piece.length + 1))) || f.startsWith(valleyIsle + '/');

export const made = ['tools/atlas/out', 'tools/cities/build', 'tools/loop/out', 'tools/nature/out', 'tools/sealook/data.js', 'tools/sealook/refs', 'tools/sky-bench/build', 'tools/sea-bench/build', 'tools/ashore-bench/build', 'tools/walk-page/out', 'tools/paper-table/out', 'tools/walk-sail/out', 'tools/lamp-page/out', 'tools/sound/Bench/bin', 'tools/sound/Bench/obj'];
export const elsewhere = ['tools/workers/', 'tools/probe.sh', 'tools/new-thing.mjs', 'tools/score.mjs', 'tools/check.mjs', 'tools/deep-bench/', 'tools/walk-page/windows', 'tools/walk-page/page/wing.js', 'tools/walk-page/page/cloth-wing.js', 'tools/walk-page/page/sound-peak-hanging', 'tools/hollow-page/Maker/House.cs', 'tools/cave-page/page/shapes.json'];
const madeByATool = /^tools\/[^/]+\/(out|build)(-[a-z-]+)?(\/|$)/;
export const gone = ['tools/tour.sh', 'tools/cost.sh', 'tools/sky.sh', 'tools/lint.mjs'];
const history = /^(docs\/backlog\/[A-Z]+[0-9]+-[^/]*\.md$|docs\/backlog\/LOG\.md|docs\/backlog\/tasks\.json|docs\/BACKLOG\.md|docs\/design\/studies\/|docs\/play\/|docs\/design\/reports\/|docs\/design\/research_notes\/|docs\/work\/kickoff\.md|docs\/backlog\/pictures\/|docs\/backlog\/issues\.json)/;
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

export function missing({ files, read, exists }) {
  const out = [];
  for (const f of files) {
    if (history.test(f) || !readable.test(f) || f.includes('/fixtures/') || f === 'tools/work/tool-paths.test.mjs') continue;
    for (const { path: p, line } of namedPaths(read(f))) {
      if (madeByATool.test(p) || made.some((m) => p === m || p.startsWith(m + '/'))) continue;
      if (!exists(p)) out.push(`${f}:${line}: ${p}`);
    }
  }
  return out;
}

export function missingHere(repo = root) {
  const files = execFileSync('git', ['ls-files'], { cwd: repo, encoding: 'utf8', maxBuffer: 1 << 28 }).trim().split('\n').filter((f) => !vendored(f));
  return missing({ files, read: (f) => readFileSync(path.join(repo, f), 'utf8'), exists: (p) => existsSync(path.join(repo, p)) });
}

if (process.argv[1] && path.resolve(process.argv[1]) === path.resolve(new URL(import.meta.url).pathname.replace(/^\/([A-Za-z]:)/, '$1'))) {
  const gone = missingHere();
  console.log(gone.length ? gone.join('\n') : 'every tool path named is there');
  process.exit(gone.length ? 1 : 0);
}
