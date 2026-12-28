// Makes the page of the people of the reef whole in out/ (plain files, none over 940,000 bytes) and, with --publish "<what changed>", puts it on its own branch pages/reef-people: one commit with no parent, replaced by force, only that branch and only over the version this clone has fetched. Usage: node tools/reef-people/make.mjs [--publish "<what changed>"].
import { execFileSync } from 'node:child_process';
import { cpSync, existsSync, mkdirSync, mkdtempSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), root = join(here, '../..'), out = join(here, 'out'), Branch = 'pages/reef-people', Biggest = 940000, args = process.argv.slice(2);
if (existsSync(out)) rmSync(out, { recursive: true });
mkdirSync(out);
cpSync(join(here, 'page'), out, { recursive: true });
cpSync(join(root, 'tools/walk-page/page/gl.js'), join(out, 'gl.js'));
const files = readdirSync(out, { recursive: true }).filter((f) => statSync(join(out, f)).isFile()), sizes = files.map((f) => statSync(join(out, f)).size), all = sizes.reduce((a, b) => a + b, 0), over = files.filter((_, i) => sizes[i] > Biggest);
if (over.length || files.length > 250 || all > 45e6) throw new Error(`too big to put online: ${over.join(', ') || `${files.length} files, ${all} bytes`}`);
console.log(`the page: ${files.length} files, ${(all / 1e6).toFixed(2)} MB`);
if (args[0] === '--publish') {
  const said = args[1];
  if (!said) throw new Error('say what changed: --publish "<what changed>"');
  const work = mkdtempSync(join(tmpdir(), 'reef-page-')), git = (a) => execFileSync('git', ['--git-dir', execFileSync('git', ['rev-parse', '--absolute-git-dir'], { cwd: root, encoding: 'utf8' }).trim(), '--work-tree', out, ...a], { cwd: out, encoding: 'utf8', env: { ...process.env, GIT_INDEX_FILE: join(work, 'index') } }).trim();
  git(['add', '-A', '-f', '.']);
  writeFileSync(join(work, 'message'), `${said}\n\nCo-Authored-By: Claude Opus 5.6 <noreply@anthropic.com>\n`);
  const commit = git(['commit-tree', git(['write-tree']), '-F', join(work, 'message')]);
  console.log(git(['push', `--force-with-lease=refs/heads/${Branch}`, 'origin', `${commit}:refs/heads/${Branch}`]), commit.slice(0, 9));
  rmSync(work, { recursive: true });
}
