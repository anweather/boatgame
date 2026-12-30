// A city from its recipe in under three minutes (#1794): lays it land first, asks what it promises, pictures it from the eight views at eye height by noon and four at dusk, and puts plan, reasons, table and pictures on one sheet. Usage: node tools/cities/make-city.mjs <recipe.json, or a kind kept in Resources/CityRecipes> [--seed n] [--seeds 6] [--out folder] [--no-pictures] [--today] [--life-first: what grew there comes before it] [--size 800x450] [--town <word>: one of its towns, Resources/TownRecipes/<kind>-<word>.json]; a new recipe begun with a kit's own names: node tools/cities/make-city.mjs <kind> --new --theme <kit> --from <nearest kind>; docs/work/make-a-city.md.
import { existsSync, mkdirSync, readFileSync, renameSync, statSync, writeFileSync } from 'node:fs';
import { spawn, spawnSync } from 'node:child_process';
import { randomUUID } from 'node:crypto';
import { basename, dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { tools } from '../sky-bench/bench.mjs';
import { dllOf } from '../ashore-bench/bench.mjs';
import { asked, minutes, peopleOf, tableOf, weightOf } from './lib.mjs';

const root = resolve(dirname(fileURLToPath(import.meta.url)), '../..');
const Views = ['f1', 'f2', 'f3', 'f4', 'f5', 'f6', 'f7', 'f8'], Dusk = ['f2', 'f3', 'f5', 'f7'], OfAFace = ['f9', 'f0'], FaceAtDusk = ['f1', 'f9'], AboveAtDusk = ['f1', 'f9'], HulkDusk = ['f2', 'f3', 'f6', 'f8'], TownViews = [...Views, 'f9'], TownDusk = ['f1', 'f3', 'f5'];
const TodaysHulks = { seed: 1, island: 537853872 };
const Bench = join(root, 'tools/ashore-bench/bench.mjs');

function recipeFile(named) {
  const kept = ['CityRecipes', 'HulkRecipes'].map((folder) => join(root, 'unity/Assets/Resources', folder, `${named}.json`)), file = existsSync(named) && statSync(named).isFile() ? resolve(named) : kept.find(existsSync);
  if (!file) throw new Error(`no recipe ${named}, neither as a file nor in unity/Assets/Resources/CityRecipes or HulkRecipes`);
  return file;
}

function begun(o) {
  const t = tools(), file = o.out ? resolve(o.out) : join(root, 'unity/Assets/Resources/CityRecipes', `${o.recipe}.json`);
  if (existsSync(file)) throw new Error(`${file} is there already`);
  const from = recipeFile(o.from), r = spawnSync(t.dotnet, [dllOf(t), 'city-new', o.recipe, o.theme, from, file], { cwd: root, env: t.env, encoding: 'utf8' });
  if (r.status) throw new Error((r.stdout + r.stderr).slice(-3000));
  if (existsSync(`${from}.meta`)) writeFileSync(`${file}.meta`, readFileSync(`${from}.meta`, 'utf8').replace(/guid: \w+/, `guid: ${randomUUID().replaceAll('-', '')}`));
  console.log(r.stdout.trim());
}

let towns = null;
const drawn = (args) => new Promise((done, fail) => {
  const p = spawn(process.execPath, [Bench, 'draw', ...args.map(String)], { cwd: root, env: { ...process.env, ...(towns ? { BENCH_TOWNS: towns } : {}) } }), said = [];
  p.stdout.on('data', (d) => said.push(d));
  p.stderr.on('data', (d) => said.push(d));
  p.on('close', (code) => (code ? fail(new Error(said.join('').slice(-3000))) : done(said.join(''))));
});

async function main() {
  const o = asked(process.argv.slice(2));
  if (o.begin) return begun(o);
  towns = o.town;
  const file = recipeFile(o.recipe), out = resolve(o.out ?? join(root, 'tools/cities/build', basename(file, '.json') + (o.town ? `-${o.town}` : '') + (o.life ? '-life' : '')));
  mkdirSync(out, { recursive: true });
  const clock = [], began = Date.now();
  const timed = async (name, what) => {
    const from = Date.now(), r = await what();
    clock.push([name, Date.now() - from]);
    return r;
  };
  const t = tools(), afloat = 'tiers' in JSON.parse(readFileSync(file, 'utf8'));
  const dll = await timed('the planner built', () => dllOf(t));
  await timed('the city laid and asked', () => {
    const r = spawnSync(t.dotnet, [dll, afloat ? 'hulks-made' : 'city-made', file, out, ...(o.seed ? ['--seed', o.seed] : []), '--seeds', o.seeds, ...(o.town ? ['--town', o.town] : []), ...(o.life ? ['-life-first'] : [])].map(String), { cwd: root, env: t.env, encoding: 'utf8' });
    if (r.status === 2) throw new Error(`no city can be laid by this recipe:\n${r.stdout.trim()}`);
    if (r.status) throw new Error((r.stdout + r.stderr).slice(-3000));
    console.log(r.stdout.trim());
  });
  const told = JSON.parse(readFileSync(join(out, 'table.json'), 'utf8'));
  if (o.pictures) {
    const plain = ['--recipe', file, '--size', o.size, ...(afloat ? [] : ['--city', 'lived', '--trodden']), '--houses', '--plants', ...(o.life ? ['--life-first', '--land-first', '--underfoot'] : [])], land = afloat ? 'hulks' : 'fresh';
    const laid = (word, name, eyes, hour) => drawn([told.seed, word, join(out, name), '--name', name, '--eyes', (o.town ? eyes.map((e) => `1${e}`) : eyes).join(','), '--hour', hour, ...plain]).then((said) => {
      for (const e of o.town ? eyes : []) renameSync(join(out, name, `${name}-1${e}.png`), join(out, name, `${name}-${e}.png`));
      return said.replaceAll(`${name}-1f`, `${name}-f`);
    });
    const [noon, dusk] = await timed('twelve pictures', () => Promise.all([laid(land, 'noon', o.town ? TownViews : told.rock || told.above ? [...Views, ...OfAFace] : Views, 11), laid(land, 'dusk', o.town ? TownDusk : afloat ? HulkDusk : told.rock ? [...Dusk, ...FaceAtDusk] : told.above ? [...Dusk, ...AboveAtDusk] : Dusk, told.hour)]));
    const today = () => afloat ? drawn([TodaysHulks.seed, TodaysHulks.island, join(out, 'today'), '--name', 'today', '--eyes', Views.join(','), '--hour', 11, '--size', o.size, '--city', 'lived', '--houses', '--plants', '--trodden']) : laid('freshtoday', 'today', told.rock ? [...Views, 'f9'] : Views, 11);
    if (o.today) await timed(afloat ? "today's city of hulks at its own island" : "today's way on the same island", today);
    writeFileSync(join(out, 'said.txt'), noon + dusk);
    told.promises.push(peopleOf(noon, 'by day'), peopleOf(dusk, 'at dusk'), weightOf(noon));
    told.wrong = told.promises.reduce((n, p) => n + p.wrong.length, 0);
    writeFileSync(join(out, 'table.json'), JSON.stringify(told, null, 1));
  }
  await timed('the sheet', () => {
    const r = spawnSync('python3', [join(root, 'tools/cities', afloat ? 'hulks.py' : 'sheet.py'), out, ...(o.pictures ? ['--pictures'] : [])], { encoding: 'utf8' });
    if (r.status) throw new Error(r.stderr);
  });
  clock.push(['all of it', Date.now() - began]);
  console.log(`\n${told.name}, a city of the kind "${told.kind}" from seed ${told.seed}\n${tableOf(told.promises)}\n\n${clock.map(([name, ms]) => `${name}: ${minutes(ms)}`).join('\n')}\n\n${join(out, 'sheet.jpg')}`);
  writeFileSync(join(out, 'clock.json'), JSON.stringify(clock));
}

main().catch((e) => {
  console.error(`make-city: ${e.message}`);
  process.exit(1);
});
