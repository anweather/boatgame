// The small page of the clouds alone (a platform with a rail at 2,250 m): make lays it into out-clouds/, look takes pictures of it at held moments in a browser, publish puts it on pages/clouds as one commit. Usage: node tools/walk-page/cloud-page.mjs make | look <folder> [name=hour=..,weather=.. ...] | publish "<what changed>"
import { execFileSync } from 'node:child_process';
import { copyFileSync, createReadStream, existsSync, mkdirSync, mkdtempSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { createServer } from 'node:http';
import { createRequire } from 'node:module';
import { tmpdir } from 'node:os';
import { dirname, extname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), Branch = 'pages/clouds';
export const out = join(here, 'out-clouds');
const Most = 940000, Files = 250, All = 45e6;

export function make() {
  mkdirSync(join(out, 'clouds'), { recursive: true });
  const laid = [...readdirSync(join(here, 'cloud-page')).map((f) => [join(here, 'cloud-page', f), f]), ...['clouds.js', 'cloudlayer.js'].map((f) => [join(here, 'page', f), f]), ...readdirSync(join(here, 'page/clouds')).map((f) => [join(here, 'page/clouds', f), join('clouds', f)])];
  for (const [from, to] of laid) copyFileSync(from, join(out, to));
  const sizes = laid.map(([, to]) => [to, statSync(join(out, to)).size]), whole = sizes.reduce((n, [, s]) => n + s, 0), over = sizes.filter(([, s]) => s > Most);
  if (over.length || laid.length > Files || whole > All) throw new Error(`over what a page may be: ${over.map(([f, s]) => `${f} ${s}`)} ${laid.length} files, ${whole} bytes`);
  return { files: laid.length, bytes: whole };
}

export function served(folder = out) {
  const kinds = { '.html': 'text/html', '.js': 'text/javascript', '.json': 'application/json' };
  const server = createServer((q, a) => {
    const f = join(folder, q.url.split(/[?#]/)[0].replace(/\/$/, '/index.html'));
    if (!f.startsWith(folder) || !existsSync(f)) return void a.writeHead(404).end();
    a.writeHead(200, { 'content-type': kinds[extname(f)] ?? 'application/octet-stream' });
    createReadStream(f).pipe(a);
  });
  return new Promise((done) => server.listen(0, '127.0.0.1', () => done({ at: `http://127.0.0.1:${server.address().port}/`, close: () => server.close() })));
}

export async function look(folder, views, { size = (process.env.SIZE ?? '1280x720').split('x').map(Number), abreast = 3 } = {}) {
  make();
  mkdirSync(folder, { recursive: true });
  const { chromium } = createRequire(import.meta.url)('playwright'), site = await served(), browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
  const left = [...views], said = [];
  const works = async () => {
    for (let v = left.shift(); v; v = left.shift()) {
      const [name, hash] = [v.slice(0, v.indexOf('=')), v.slice(v.indexOf('=') + 1)], page = await browser.newPage({ viewport: { width: size[0], height: size[1] } }), trouble = [], began = Date.now();
      page.on('console', (m) => ['error', 'warning'].includes(m.type()) && trouble.push(m.text()));
      page.on('pageerror', (e) => trouble.push(e.message));
      await page.goto(`${site.at}#bare,settle=48,step=0,clock=0,${hash}`);
      await page.waitForFunction(() => /settled|failed/.test(document.title), null, { timeout: 280000 });
      await page.waitForTimeout(150);
      await page.screenshot({ path: join(folder, `${name}.png`) });
      said.push(`${name}: ${await page.title()}, ${((Date.now() - began) / 1000).toFixed(0)} s${trouble.length ? `, ${[...new Set(trouble)].slice(0, 4).join(' | ')}` : ''}`);
      console.log(said.at(-1));
      await page.close();
    }
  };
  await Promise.all(Array.from({ length: abreast }, works));
  await browser.close();
  site.close();
  return said;
}

function publish(said) {
  const { bytes } = make(), work = mkdtempSync(join(tmpdir(), 'cloud-page-')), git = (args) => execFileSync('git', ['--git-dir', join(root, '.git'), '--work-tree', out, ...args], { cwd: out, encoding: 'utf8', env: { ...process.env, GIT_INDEX_FILE: join(work, 'index') } }).trim();
  git(['add', '-A', '-f', '.']);
  writeFileSync(join(work, 'message'), `${said}\n\nCo-Authored-By: Claude Opus 5.6 <noreply@anthropic.com>\n`);
  const commit = git(['commit-tree', git(['write-tree']), '-F', join(work, 'message')]);
  console.log(`${commit.slice(0, 9)}, ${(bytes / 1e6).toFixed(1)} MB`);
  console.log(git(['push', `--force-with-lease=refs/heads/${Branch}`, 'origin', `${commit}:refs/heads/${Branch}`]));
  rmSync(work, { recursive: true });
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const [what, ...rest] = process.argv.slice(2);
  if (what === 'make') console.log(make());
  else if (what === 'look') await look(resolve(rest[0]), rest.slice(1));
  else if (what === 'publish' && rest[0]) publish(rest[0]);
  else throw new Error('make | look <folder> <name=hash ...> | publish "<what changed>"');
}
