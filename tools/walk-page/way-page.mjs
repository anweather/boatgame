// The way up to the city above the clouds as a page of its own: `make` lays it out of the made page (make.mjs --only the-way-up) into out-way/, with that one place in it and no file too large to be put online; `publish "<what changed>"` puts it on pages/the-way-up as one commit. Usage: node tools/walk-page/way-page.mjs make | publish "<what changed>".
import { execFileSync } from 'node:child_process';
import { cpSync, existsSync, mkdirSync, mkdtempSync, readFileSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), made = join(here, 'out'), out = join(here, 'out-way'), Key = 'the-way-up', Folk = 'peak', Branch = 'pages/the-way-up', Most = 940000, Piece = 930000, Files = 250, All = 45e6;

function recut(folder, kind) {
  const own = new RegExp(`^${kind}(\\d+)\\.json$`), names = readdirSync(join(made, folder)).filter((f) => own.test(f)).sort((a, b) => own.exec(a)[1] - own.exec(b)[1]), text = names.map((f) => JSON.parse(readFileSync(join(made, folder, f), 'utf8'))).join('');
  mkdirSync(join(out, folder), { recursive: true });
  let n = 0;
  for (let at = 0; at < text.length; at += Piece) writeFileSync(join(out, folder, `${kind}${n++}.json`), JSON.stringify(text.slice(at, at + Piece)));
  return n;
}

function skies() {
  const at = join(out, 'clouds'), told = join(at, 'light.json'), Whole = 690000;
  let light = readFileSync(told, 'utf8');
  for (const f of readdirSync(at).filter((n) => n.endsWith('.gz'))) {
    const bytes = readFileSync(join(at, f)), names = [];
    for (let from = 0; from < bytes.length; from += Whole) {
      names.push(`${f.slice(0, -3)}${from ? `-more-${names.length}` : ''}.json`);
      writeFileSync(join(at, names.at(-1)), JSON.stringify(bytes.subarray(from, from + Whole).toString('base64')));
    }
    light = light.replaceAll(`"${f}"`, names.map((n) => `"${n}"`).join(','));
    rmSync(join(at, f));
  }
  writeFileSync(told, light);
}

export function make() {
  rmSync(out, { recursive: true, force: true });
  mkdirSync(join(out, Key), { recursive: true });
  const mine = (f) => !/^(sound|talk)-/.test(f) || new RegExp(`^(sound|talk)-${Key}(-\\d+)?\\.json$`).test(f);
  for (const f of readdirSync(join(here, 'page'))) if (mine(f)) cpSync(join(here, 'page', f), join(out, f), { recursive: true });
  for (const f of ['who.jpg', `${Key}.jpg`]) if (existsSync(join(made, f))) cpSync(join(made, f), join(out, f));
  skies();
  const people = recut('people', ''), folks = recut(join('people', Folk), '');
  cpSync(join(made, Key, 'paint.webp'), join(out, Key, 'paint.webp'));
  const list = JSON.parse(readFileSync(join(made, 'places.json'), 'utf8')), place = { ...list.places.find((p) => p.key === Key), parts: recut(Key, ''), later: recut(Key, 'later-'), folks };
  delete place.leg;
  writeFileSync(join(out, 'places.json'), JSON.stringify({ title: place.name, said: place.tale, people, places: [place] }, null, 1));
  const page = readFileSync(join(out, 'index.html'), 'utf8');
  writeFileSync(join(out, 'index.html'), page.replaceAll('From the Cay to the Evening Door', place.name).replace(/(<meta name="claude:search" content=")[^"]*/, '$1The walk up to a city above the clouds, from a sailing game, in the browser: from a harbour in the rain by steps, two woods and a bare stair through the cloud, and out into the sun over a sea of cloud; or by basket.'));
  const all = readdirSync(out, { recursive: true }).filter((f) => statSync(join(out, f)).isFile()).map((f) => [f, statSync(join(out, f)).size]), bytes = all.reduce((n, [, s]) => n + s, 0), over = all.filter(([, s]) => s > Most);
  if (over.length || all.length > Files || bytes > All) throw new Error(`over what a page may be: ${over.map(([f, s]) => `${f} ${s}`)}; ${all.length} files, ${bytes} bytes`);
  return { files: all.length, bytes };
}

function publish(said) {
  const { files, bytes } = make(), work = mkdtempSync(join(tmpdir(), 'way-page-')), git = (args) => execFileSync('git', ['--git-dir', join(root, '.git'), '--work-tree', out, ...args], { cwd: out, encoding: 'utf8', env: { ...process.env, GIT_INDEX_FILE: join(work, 'index') } }).trim();
  git(['add', '-A', '-f', '.']);
  writeFileSync(join(work, 'message'), `${said}\n\nCo-Authored-By: Claude Opus 5.6 <noreply@anthropic.com>\n`);
  const commit = git(['commit-tree', git(['write-tree']), '-F', join(work, 'message')]);
  console.log(`${commit.slice(0, 9)}, ${files} files, ${(bytes / 1e6).toFixed(1)} MB`);
  console.log(git(['push', '--force-with-lease', 'origin', `${commit}:refs/heads/${Branch}`]));
  rmSync(work, { recursive: true });
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const [what, said] = process.argv.slice(2);
  if (what === 'make') console.log(make());
  else if (what === 'publish' && said) publish(said);
  else throw new Error('make | publish "<what changed>"');
}
