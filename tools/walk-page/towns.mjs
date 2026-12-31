// Makes the web game's places anew from the game's own code, those named or all seven, two at a time, into out/ (three minutes on four cores): first what the hill and the cay tell of themselves (Hill/, Cay/, built against this very repository), then each by make.mjs, then what their people say, taken anew from the city compendium (theirs.mjs, talk.mjs: they stand elsewhere when a town has changed); and writes into out/towns.json the print of the code each was made from (printOf), so that a test can say when what a page carries is older than the game. Usage: node tools/walk-page/towns.mjs [--only key,key] [--stale (only those whose print is not today's)] (needs .NET 8, and Python with Pillow)
import { execFile, execFileSync } from 'node:child_process';
import { createHash } from 'node:crypto';
import { existsSync, readFileSync, readdirSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { promisify } from 'node:util';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), out = join(here, 'out'), build = join(here, 'build'), runs = promisify(execFile);
export const Places = ['home-village', 'the-cay', 'home-hill', 'near-village', 'cap-landing', 'cone-landing', 'salt-quarter'];
export const Tells = { 'home-hill': { from: 'Hill', dll: 'hilltold.dll', as: ['-p:Isles='], to: 'home-hill-told', more: ['872,650,1310,990'] }, 'the-cay': { from: 'Cay', dll: 'caytold.dll', as: ['-p:Cay='], to: 'cay-told', more: ['1', 'bare'] } };
export const From = ['core/World', 'core/UnityMath', 'core/GameModules.props', 'unity/Assets/Boat/Scripts', 'unity/Assets/Boat/People', 'tools/ashore-bench/Laid', 'tools/sea-bench/Inputs', 'tools/kit-bench/lib.mjs', ...['Maker', 'Hill', 'Cay', 'Isle', 'people/home/*.json', 'people/cap/*.json', 'people/cone/*.json', 'people/salt/*.json', 'cast', 'places.json', 'birds.json', 'make.mjs', 'shade.mjs', 'ways.mjs', 'paint.py', 'page/town.js'].map((f) => `tools/walk-page/${f}`)];

export const Words = ['Talk', 'talk.mjs', 'theirs.mjs', 'cast', 'people/*.json', 'places.json'].map((f) => `tools/walk-page/${f}`).concat('docs/design/cities');

export function printOf(at = root, from = From) {
  const git = (a, input = '') => execFileSync('git', a, { cwd: at, encoding: 'utf8', maxBuffer: 1e9, input }), lines = (text) => text.split('\n').filter(Boolean), all = new Map(lines(git(['ls-files', '-s', '--', ...from])).map((l) => [l.slice(l.indexOf('\t') + 1), l.split(' ')[1]]));
  const changed = [...new Set(lines(git(['ls-files', '-m', '-o', '--exclude-standard', '--', ...from])))], stand = changed.filter((f) => existsSync(join(at, f))), prints = stand.length ? lines(git(['hash-object', '--stdin-paths'], stand.join('\n'))) : [];
  for (const f of changed) all.delete(f);
  stand.forEach((f, i) => all.set(f, prints[i]));
  return createHash('sha256').update([...all].map((e) => e.join(' ')).sort().join('\n')).digest('hex').slice(0, 16);
}

export const madeFrom = (folder = out) => (existsSync(join(folder, 'towns.json')) ? JSON.parse(readFileSync(join(folder, 'towns.json'), 'utf8')) : {});

async function told(key) {
  const t = Tells[key];
  if (!t) return;
  await runs('dotnet', ['build', join(here, t.from), '-c', 'Release', ...t.as.map((a) => a + root), '-o', join(build, `${t.to}-bin`), '-v', 'q', '--nologo'], { maxBuffer: 1e8 });
  await runs('dotnet', [join(build, `${t.to}-bin`, t.dll), join(build, t.to), ...t.more], { cwd: root, maxBuffer: 1e8 });
}

export async function makes(asked = Places) {
  if (!asked.length) return [];
  const print = printOf(), todo = [...asked], first = todo.filter((k) => Tells[k]), maker = join(here, 'Maker/bin/Release/net8.0/walkmaker.dll');
  for (const k of first) await told(k);
  await runs('dotnet', ['build', join(here, 'Maker'), '-c', 'Release', '-v', 'q', '--nologo'], { maxBuffer: 1e8 });
  if (!existsSync(maker)) throw new Error('the maker was not built');
  await Promise.all([0, 1].map(async () => {
    for (let key; (key = todo.shift()); ) {
      const { stdout } = await runs('node', [join(here, 'make.mjs'), '--only', key, '--again'], { cwd: root, maxBuffer: 1e8 });
      console.log(stdout.split('\n').filter((l) => /as sent/.test(l)).join('\n'));
    }
  }));
  await runs('node', [join(here, 'make.mjs'), '--only', 'none'], { cwd: root, maxBuffer: 1e8 });
  writeFileSync(join(out, 'towns.json'), JSON.stringify({ ...madeFrom(), ...Object.fromEntries(asked.map((k) => [k, print])), words: '' }, null, 1));
  return asked;
}

export async function speaks() {
  await runs('node', [join(here, 'theirs.mjs'), root], { cwd: root, maxBuffer: 1e8 });
  console.log((await runs('node', [join(here, 'talk.mjs'), '--build'], { cwd: root, maxBuffer: 1e8 })).stdout.trim().split('\n').at(-1));
  writeFileSync(join(out, 'towns.json'), JSON.stringify({ ...madeFrom(), words: printOf(root, Words) }, null, 1));
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const said = process.argv.includes('--only') ? process.argv[process.argv.indexOf('--only') + 1].split(',') : Places, now = printOf(), was = madeFrom(), stands = (k) => was[k] === now && existsSync(join(out, k)) && readdirSync(join(out, k)).length > 0;
  const done = await makes(process.argv.includes('--stale') ? said.filter((k) => !stands(k)) : said);
  if (madeFrom().words !== printOf(root, Words)) await speaks();
  console.log(done.length ? `${done.join(', ')}: made from the code of ${now}` : `all as the code of ${now} has them`);
}
