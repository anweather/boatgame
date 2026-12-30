// The docs' paths and links named in the repository's live files (T77): every `docs/...` and `unity/docs/...` path, and every relative Markdown link, is a file or folder that is there. A path is read from the repository's root, from the file's own folder, or under `unity/` from `unity/`. The history (the studies, the reports, the research notes, the playtests, the old kickoff) keeps the paths of its day and is not read.
import { execFileSync } from 'node:child_process';
import { existsSync, readFileSync } from 'node:fs';
import path from 'node:path';
import { root } from '../lib/machine.mjs';
import { piece, ownFiles } from '../make/chemistry.mjs';
import { folder as valleyIsle } from '../make/valley-isle.mjs';

const vendored = (f) => (f.startsWith(piece + '/') && !ownFiles.includes(f.slice(piece.length + 1))) || f.startsWith(valleyIsle + '/');

export const made = ['docs/golden', 'docs/telemetry'];
export const elsewhere = ['docs/research/sound/song-and-storm/song-5-cap-town.wav', 'docs/MULTIPLAYER.md', 'docs/RELEASING.md', 'docs/design/studies/city-from-ground/quarters/one-mountain/README.md', 'docs/design/studies/city-from-ground/quarters/the-way-up'];
export const gone = ['docs/backlog'];
const history = /^(docs\/design\/studies\/|docs\/design\/reports\/|docs\/design\/research_notes\/|docs\/play\/|docs\/work\/kickoff\.md$|tools\/.*\/fixtures\/)/;
const readable = /\.(mjs|js|cs|md|txt|py|sh|json|shader|hlsl)$/i;
const named = /(?<![A-Za-z0-9_.\/-])(?:unity\/)?docs\/[A-Za-z0-9_./-]*/g;
const linked = /\]\(([^)\s]+)\)/g;

export function namedDocs(text) {
  const found = [];
  for (const m of text.matchAll(named)) {
    const next = text[m.index + m[0].length] ?? '';
    if (next && '*<${['.includes(next)) continue;
    const p = m[0].replace(/[./-]+$/, '');
    if (p === 'docs' || p === 'unity/docs') continue;
    found.push({ path: p, line: text.slice(0, m.index).split('\n').length });
  }
  return found;
}

export function linkedDocs(file, text) {
  const found = [];
  if (!file.endsWith('.md')) return found;
  for (const m of text.matchAll(linked)) {
    const target = m[1].split('#')[0];
    if (!target || /^[a-z]+:/i.test(target)) continue;
    found.push({ path: path.posix.normalize(path.posix.join(path.posix.dirname(file), decodeURI(target))), line: text.slice(0, m.index).split('\n').length });
  }
  return found;
}

export function missing({ files, read, exists }) {
  const out = [];
  for (const f of files) {
    if (history.test(f) || !readable.test(f) || f.endsWith('.test.mjs')) continue;
    const text = read(f);
    const lines = text.split('\n');
    for (const { path: p, line } of [...namedDocs(text), ...linkedDocs(f, text)]) {
      if ([...made, ...gone].some((m) => p === m || p.startsWith(m + '/')) || elsewhere.includes(p)) continue;
      const here = path.posix.join(path.posix.dirname(f), p);
      const spaced = lines[line - 1].slice(lines[line - 1].indexOf(p)).match(/^[^`'"()]*?\.md/)?.[0];
      const ofUnity = f.startsWith('unity/') && exists(`unity/${p}`);
      if (!exists(p) && !exists(here) && !ofUnity &&!(spaced && exists(spaced))) out.push(`${f}:${line}: ${p}`);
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
  console.log(gone.length ? gone.join('\n') : 'every doc path and link named is there');
  process.exit(gone.length ? 1 : 0);
}
