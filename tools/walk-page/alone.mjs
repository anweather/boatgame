// Makes a page of one place alone from the made places (make.mjs), and puts it on a branch of its own as one commit of plain files, never on pages/walk: the page's files and the people that place needs, its name for the title, no list of others. Usage: node tools/walk-page/alone.mjs <key> <folder it is made in> <new empty folder> [--push pages/<name> "what changed"]
import { execFileSync } from 'node:child_process';
import { copyFileSync, cpSync, existsSync, mkdirSync, readFileSync, readdirSync, statSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const [key, made, to, , branch, message] = process.argv.slice(2), root = resolve(dirname(fileURLToPath(import.meta.url)), '../..');
if (existsSync(to) && readdirSync(to).length) throw new Error(`${to} is not empty`);
if (branch && (!branch.startsWith('pages/') || branch === 'pages/walk')) throw new Error(`${branch}: a page of its own goes on pages/<name>`);
mkdirSync(join(to, 'people'), { recursive: true });
const list = JSON.parse(readFileSync(join(made, 'places.json'), 'utf8')), place = list.places.find((p) => p.key === key), { joins, leg, ...own } = place;
const heard = join(made, `sound-${key}.json`), shares = existsSync(heard) ? JSON.parse(readFileSync(heard, 'utf8')).clipsOf : null;
for (const f of readdirSync(made)) if (statSync(join(made, f)).isFile() && !/^(talk|sound)-/.test(f) && !/\.jpg$/.test(f)) copyFileSync(join(made, f), join(to, f));
for (const f of readdirSync(made)) if (f === `talk-${key}.json` || f === 'who.jpg' || f === place.picture || (shares && new RegExp(`^sound-${shares}-\\d+\\.json$`).test(f)) || new RegExp(`^sound-${key}(-\\d+)?\\.json$`).test(f)) copyFileSync(join(made, f), join(to, f));
const PartMost = 939996, recut = (from, into) => {
  const text = readdirSync(from).filter((f) => f.endsWith('.json')).sort((a, b) => parseInt(a) - parseInt(b)).map((f) => JSON.parse(readFileSync(join(from, f), 'utf8'))).join('');
  mkdirSync(into, { recursive: true });
  let n = 0;
  for (let at = 0; at < text.length; at += PartMost) writeFileSync(join(into, `${n++}.json`), JSON.stringify(text.slice(at, at + PartMost)));
  return n;
};
function skies(from, into) {
  const Whole = 690000;
  cpSync(from, into, { recursive: true, filter: (f) => !f.endsWith('.gz') });
  let light = readFileSync(join(from, 'light.json'), 'utf8');
  for (const f of readdirSync(from).filter((n) => n.endsWith('.gz'))) {
    const bytes = readFileSync(join(from, f)), names = [];
    for (let at = 0; at < bytes.length; at += Whole) {
      names.push(`${f.slice(0, -3)}${at ? `-more-${names.length}` : ''}.json`);
      writeFileSync(join(into, names.at(-1)), JSON.stringify(bytes.subarray(at, at + Whole).toString('base64')));
    }
    light = light.replaceAll(`"${f}"`, names.map((n) => `"${n}"`).join(','));
  }
  writeFileSync(join(into, 'light.json'), light);
}
const people = recut(join(made, 'people'), join(to, 'people'));
if (place.folk) own.folks = recut(join(made, 'people', place.folk), join(to, 'people', place.folk));
if (JSON.parse(readFileSync(join(root, 'tools/walk-page/places.json'), 'utf8')).places.find((p) => p.key === key).heaven) skies(join(made, 'clouds'), join(to, 'clouds'));
cpSync(join(made, key), join(to, key), { recursive: true });
writeFileSync(join(to, 'places.json'), JSON.stringify({ title: place.name, said: place.tale, people, places: [own] }, null, 1));
const page = readFileSync(join(to, 'index.html'), 'utf8').replaceAll(/From the Cay to the Evening Door/g, place.name).replace(/(name="claude:search" content=")[^"]*"/, `$1${place.name}: ${place.tale} ${place.line}"`);
writeFileSync(join(to, 'index.html'), page);
const files = readdirSync(to, { recursive: true }).filter((f) => statSync(join(to, f)).isFile()), sizes = files.map((f) => statSync(join(to, f)).size), whole = sizes.reduce((a, b) => a + b, 0) / 1e6, most = Math.max(...sizes);
console.log(`alone: ${key}: ${files.length} files, ${whole.toFixed(1)} MB, the largest ${most} bytes`);
if (files.length > 250 || whole > 45 || most > 940000) throw new Error('too many files, too much, or one too large');
if (branch) {
  const git = (...a) => execFileSync('git', a, { cwd: to, encoding: 'utf8' }), url = execFileSync('git', ['remote', 'get-url', 'origin'], { cwd: root, encoding: 'utf8' }).trim();
  git('init', '-q', '-b', branch);
  git('add', '-A');
  for (const k of ['user.name', 'user.email']) git('config', k, execFileSync('git', ['config', k], { cwd: root, encoding: 'utf8' }).trim());
  git('commit', '-qm', message);
  git('push', '-q', '--force', url, `${branch}:${branch}`);
  console.log(`alone: ${branch} is ${git('rev-parse', '--short', 'HEAD').trim()}`);
}
