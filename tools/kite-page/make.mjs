// Makes the page of tomorrow's kite (brief 381) into a folder: the made city above the clouds from the branch pages/peak (its town, people, clouds, sounds), this branch's own page files with the few lines swaps.json gives them, the game's weather turned to JavaScript (tools/walk-code), its first days told, and this folder's page/. Usage: node tools/kite-page/make.mjs <new folder> [--days 5] [--again (only the page's own files anew, a second)] [--push pages/tomorrows-kite "what changed"]
import { execFileSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, mkdtempSync, readFileSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { root, turned } from '../walk-code/make.mjs';

const here = dirname(fileURLToPath(import.meta.url)), Peak = 'pages/peak', Seed = 1, First = 31, Hour = 15.2, Each = 12.5;
export const Weather = ['TomorrowsKite:Now,Tomorrow,StormsSeen,Rise,Latitude', 'StormsAfar:Most', 'WeatherCells+Systems', 'PaceSettings:Default,DaySeconds,HourAt', 'UnityEngine.Vector2:x,new2', 'UnityEngine.Vector4:x', 'Sky:SunDirection', 'SkyFaces:FillPlan', 'IslandsSeen:Fill', 'LaneEnds:AsFound', 'IslandBounds:new7', 'IslandSeen:new1', 'WeatherAhead:DayBegins'];
export const Kite = ['TomorrowsKite:Rise,Flies,Dry,Lost,Free'];
export const named = (asked) => asked.map((a) => `${a.split(':')[0].replace('UnityEngine.', '').replace('+', '_')}$`);
const Title = "Tomorrow's Kite", Said = 'A little after noon, over the clouds, and not a breath of wind. Two kites are tied to one beam.', Line = 'A basket of washing, four bars to hang it on, and a kite that is always early.';

const git = (...a) => execFileSync('git', a, { cwd: root, encoding: 'utf8', maxBuffer: 1e9 });

export function swapped(file, text, swaps) {
  for (const [was, now] of swaps) {
    if (text.split(was).length !== 2) throw new Error(`${file}: not there once: ${was.slice(0, 70)}`);
    text = text.replace(was, () => now);
  }
  return text;
}

export async function rows(folder, days) {
  const rules = await import(pathToFileURL(join(folder, 'weather.js'))), { rowsOf } = await import(pathToFileURL(join(folder, 'row.js')));
  const worlds = JSON.parse(readFileSync(join(folder, 'worlds.json'), 'utf8')), { row, pace } = rowsOf(rules, worlds), from = rules.WeatherAhead$.DayBegins(First, pace) + (6 / 24) * pace.DaySeconds, many = Math.round((days * pace.DaySeconds) / Each);
  const nine = (k, v) => (typeof v === 'number' && !Number.isInteger(v) ? Number(v.toPrecision(17)) : v);
  return JSON.stringify({ seed: Seed, day: pace.DaySeconds, from, each: Each, begins: from + ((Hour - 6) / 24) * pace.DaySeconds, rows: Array.from({ length: many }, (_, k) => row(Seed, from + k * Each)) }, nine);
}

async function weathered(out, days) {
  const made = mkdtempSync(join(tmpdir(), 'kite-'));
  writeFileSync(join(out, 'weather.js'), turned(Weather, join(made, 'weather.js'), named(Weather)));
  writeFileSync(join(out, 'kite-rules.js'), turned(Kite, join(made, 'kite.js'), named(Kite)));
  rmSync(made, { recursive: true });
  execFileSync('dotnet', ['run', '--project', join(root, 'core/Experiments/TomorrowsKite'), '-c', 'Release', '--', 'told', join(out, 'worlds.json'), String(Seed)], { stdio: ['ignore', 'ignore', 2] });
  writeFileSync(join(out, 'package.json'), '{"type":"module"}\n');
  writeFileSync(join(out, 'airs.json'), await rows(out, days));
  rmSync(join(out, 'package.json'));
}

async function main() {
  const [to, ...more] = process.argv.slice(2), after = (n) => (more.includes(n) ? more[more.indexOf(n) + 1] : undefined), out = resolve(to), days = Number(after('--days') ?? 5), branch = after('--push');
  const again = more.includes('--again');
  if (!again && existsSync(out) && readdirSync(out).length) throw new Error(`${out} is not empty`);
  if (branch && branch !== 'pages/tomorrows-kite') throw new Error(`${branch}: this page goes on pages/tomorrows-kite`);
  mkdirSync(out, { recursive: true });
  if (!again) git('fetch', '-q', 'origin', `+refs/heads/${Peak}:refs/remotes/origin/${Peak}`);
  execFileSync('bash', ['-c', `git archive origin/${Peak} | tar x -C "$1"`, '-', out], { cwd: root });
  const swaps = JSON.parse(readFileSync(join(here, 'swaps.json'), 'utf8')), own = join(root, 'tools/walk-page/page');
  for (const f of readdirSync(own)) if (f.endsWith('.js') && existsSync(join(out, f))) copyFileSync(join(own, f), join(out, f));
  for (const [f, list] of Object.entries(swaps)) writeFileSync(join(out, f), swapped(f, readFileSync(join(out, f), 'utf8'), list));
  for (const f of readdirSync(join(here, 'page'))) copyFileSync(join(here, 'page', f), join(out, f));
  if (!again) await weathered(out, days);
  const places = JSON.parse(readFileSync(join(out, 'places.json'), 'utf8'));
  Object.assign(places, { title: Title, said: Said });
  Object.assign(places.places[0], { name: "The kite maker's rock", line: Line, tale: Line, picture: 'kite.jpg' });
  if (existsSync(join(here, 'kite.jpg'))) copyFileSync(join(here, 'kite.jpg'), join(out, 'kite.jpg'));
  else places.places[0].picture = 'peak-hanging.jpg';
  writeFileSync(join(out, 'places.json'), JSON.stringify(places, null, 1));
  writeFileSync(join(out, 'index.html'), readFileSync(join(out, 'index.html'), 'utf8').replace(/The City Above the Clouds/g, Title).replace(/(name="claude:search" content=")[^"]*"/, `$1${Title}: ${Said} ${Line}"`));
  const files = readdirSync(out, { recursive: true }).filter((f) => statSync(join(out, f)).isFile()), sizes = files.map((f) => statSync(join(out, f)).size), whole = sizes.reduce((a, b) => a + b, 0) / 1e6, most = Math.max(...sizes);
  console.log(`kite: ${files.length} files, ${whole.toFixed(1)} MB, the largest ${most} bytes`);
  if (files.length > 250 || whole > 45 || most > 940000) throw new Error('too many files, too much, or one too large');
  if (!branch) return;
  const there = (...a) => execFileSync('git', a, { cwd: out, encoding: 'utf8' }), url = git('remote', 'get-url', 'origin').trim();
  there('init', '-q', '-b', branch);
  there('add', '-A');
  for (const k of ['user.name', 'user.email']) there('config', k, git('config', k).trim());
  there('commit', '-qm', more[more.indexOf('--push') + 2]);
  there('push', '-q', '--force', url, `${branch}:${branch}`);
  console.log(`kite: ${branch} is ${there('rev-parse', '--short', 'HEAD').trim()}`);
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) await main();
