// Gives everybody who lives in the page's towns something to say (Talk/, plain C# with the game's own rules of talk; what was written for these towns is Talk/words.json, and what home's and the landfall's people say themselves Talk/theirs.json, by theirs.mjs, which also writes Talk/cities.json, what the great cities' people say, laid beside words.json's own): reads the made page's towns (out/), and writes page/talk-<town>.json, beside out/'s own copy; each line anybody says is in build/talk/said-<town>.txt, to be read. A place with no words of its own there takes those of the people it wears (`folk` in places.json: the peak's, the hollow's); one that has its own gets theirs beside them. Run it again after a town's people have changed. Usage: node tools/walk-page/talk.mjs [--build].
import { execFileSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, readFileSync, readdirSync, rmSync, writeFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { looksOfFolk } from './make.mjs';
import { townOf } from './route.mjs';

const here = dirname(fileURLToPath(import.meta.url)), folder = join(here, 'build/talk'), tool = join(here, 'Talk/bin/Release/net8.0/walktalk.dll');
if (process.argv.includes('--build') || !existsSync(tool)) execFileSync('dotnet', ['build', join(here, 'Talk'), '-c', 'Release', '-v', 'q', '--nologo'], { stdio: 'inherit' });
mkdirSync(folder, { recursive: true });
const only = process.argv.includes('--only') ? process.argv[process.argv.indexOf('--only') + 1].split(',') : null;
const both = (a = [], b = []) => [...new Set([...a, ...b])];
const beside = (words, cities) => {
  for (const [key, own] of Object.entries(cities)) for (const [slot, lines] of Object.entries(own)) {
    if (slot === 'old') words[key].at.old = both(words[key].at.old, lines);
    else words[key][slot] = both(words[key][slot], lines);
  }
  return words;
};
const aged = (own, look, folk) => (own ? { child: /boy|girl|child/.test(own.b), old: !!own.old } : { child: look.child, old: look.old ?? /^old/.test(folk.builds[look.build]) });
const cities = JSON.parse(readFileSync(join(here, 'Talk/cities.json'), 'utf8')), words = beside(JSON.parse(readFileSync(join(here, 'Talk/words.json'), 'utf8')), cities), places = JSON.parse(readFileSync(join(here, 'places.json'), 'utf8')).places, made = [];
for (const { key, folk } of places) if (words[key] && words[folk]) beside(words, { [key]: cities[folk] });
await Promise.all(places.filter((p) => !only || only.includes(p.key)).map(async ({ key, folk: folkOf }) => {
  const town = await townOf(key);
  if (!town?.facts.life || !(words[key] ??= words[folkOf])) return;
  const { facts } = town, folk = looksOfFolk(folkOf), people = (hour) => facts.life[hour].map((p) => ({ n: p.n, k: p.k, at: p.at, ...aged(facts.who?.[p.n], folk.looks[p.l], folk) }));
  writeFileSync(join(folder, `${key}.json`), JSON.stringify({ name: facts.name, names: facts.names, birds: facts.birds, noon: people('noon'), dusk: people('dusk'), ...(facts.sets ? { night: people('dusk') } : {}) }));
  made.push(key);
}));
writeFileSync(join(folder, 'all-words.json'), JSON.stringify(words));
if (only) for (const f of readdirSync(folder)) if (f !== 'all-words.json' && !only.some((k) => f === `${k}.json`)) rmSync(join(folder, f));
try {
  console.log(execFileSync('dotnet', [tool, folder, join(folder, 'all-words.json'), join(here, 'Talk/theirs.json')], { encoding: 'utf8' }).trim());
} catch (e) {
  console.log(e.stdout);
  process.exit(1);
}
for (const key of made) for (const to of ['page', 'out']) copyFileSync(join(folder, `talk-${key}.json`), join(here, to, `talk-${key}.json`));
