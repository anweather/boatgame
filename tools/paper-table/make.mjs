// Makes the paper table one file with nothing outside it, out/index.html: the look and the three scripts of page/ laid into the page. With --publish it also goes on its own branch, pages/a-paper-table: one commit with no parent, by force, that branch only. Usage: node tools/paper-table/make.mjs [--publish "<what changed>"]
import { execFileSync } from 'node:child_process';
import { mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), read = (name) => readFileSync(join(here, 'page', name), 'utf8');
const plain = (name) => read(name).replace(/^import .*;\n/gm, '').replace(/^export (?=const )/gm, '');
export const page = () => read('index.html').replace('<link rel="stylesheet" href="table.css">', () => `<style>\n${read('table.css')}</style>`).replace('<script type="module" src="table.js"></script>', () => `<script type="module">\n${['kit.js', 'moves.js', 'table.js'].map(plain).join('\n')}</script>`);

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  mkdirSync(join(here, 'out'), { recursive: true });
  writeFileSync(join(here, 'out/index.html'), page());
  console.log(`paper-table: out/index.html, ${(page().length / 1000).toFixed(0)} kB`);
  const at = process.argv.indexOf('--publish'), said = process.argv[at + 1], branch = 'refs/heads/pages/a-paper-table';
  if (at > 0 && !said) throw new Error('say what changed: --publish "<what changed>"');
  if (at > 0) {
    const git = (args, input) => execFileSync('git', args, { cwd: here, encoding: 'utf8', input }).trim();
    const blob = git(['hash-object', '-w', 'out/index.html']), tree = git(['mktree'], `100644 blob ${blob}\tindex.html\n`);
    const commit = git(['commit-tree', tree, '-F', '-'], `${said}\n\nCo-Authored-By: Claude Opus 5.6 <noreply@anthropic.com>\n`), live = git(['ls-remote', 'origin', branch]).split('\t')[0];
    git(['push', `--force-with-lease=${branch}:${live}`, 'origin', `${commit}:${branch}`]);
    console.log(`paper-table: ${commit.slice(0, 8)} on pages/a-paper-table`);
  }
}
