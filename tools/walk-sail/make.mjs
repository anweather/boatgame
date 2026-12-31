// Makes the walking page with the crossing in it: the other places as they lie on pages/walk, the web game's seven made from the game's code (tools/walk-page/towns.mjs) with how three of them look from far off (far.mjs), the page's own files from tools/walk-page, the rules turned from the game's C# (Rules/, the core's raft and sea), the crossing and the raft told by .NET (Told/), laid whole in out/. Usage: node tools/walk-sail/make.mjs [--rules (the rules alone)] [--files (the page's own files alone)] [--towns (the seven alone, as they lie in tools/walk-page/out, and nothing of pages/walk)]
import { execFile, execFileSync, spawnSync } from 'node:child_process';
import { cpSync, existsSync, mkdirSync, readFileSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { promisify } from 'node:util';
import { root, turner } from '../walk-code/make.mjs';

export const here = dirname(fileURLToPath(import.meta.url)), out = join(here, 'out'), build = join(here, 'build'), told = join(build, 'told/told.dll');
const walk = join(root, 'tools/walk-page/page'), kept = join(here, 'kept'), Places = ['the-cay', 'home-village'], Towns = process.argv.includes('--towns');
export const Crew = ['Crew', 'Deck', 'OarInHand', 'LongMast', 'LampLine', 'SmallFurnace', 'SaltSaw', 'Places', 'HerWord:Long,At,Turn,Goes,Oar,Sheet,Boom,Leg,Over,Is,Furled,Sound', 'Which', 'UnityEngine.Vector2:x', '--small'];

export function net() {
  execFileSync('dotnet', ['build', join(here, 'Told'), '-c', 'Release', '-o', dirname(told), '-v', 'q', '--nologo'], { stdio: ['ignore', 'ignore', 2] });
}

export function rules(to, asked = ['Aboard', 'Afloat', 'Trial', 'FirstSquall', '--apart'], from = 'Rules') {
  mkdirSync(dirname(to), { recursive: true });
  const files = readdirSync(join(here, from)).flatMap((f) => ['--with', join(here, from, f)]), said = spawnSync('dotnet', [turner(), root, to, ...asked, ...files], { encoding: 'utf8', maxBuffer: 1e8 }), answer = JSON.parse(said.stdout || '{}');
  if (!answer.fine) throw new Error(`the rules were not turned:\n  ${(answer.refused ?? [said.stderr]).join('\n  ')}`);
  return answer;
}

export const begins = (to) => rules(to, ['Beach', 'Greeter', '--small'], 'Begins');

function files() {
  mkdirSync(out, { recursive: true });
  for (const f of readdirSync(walk)) if (/\.(js|css|html)$|^sound-.*\.json$/.test(f)) cpSync(join(walk, f), join(out, f));
  for (const f of readdirSync(join(here, 'page'))) if (!f.endsWith('.css')) cpSync(join(here, 'page', f), join(out, f));
  writeFileSync(join(out, 'page.css'), readFileSync(join(walk, 'page.css'), 'utf8') + readFileSync(join(here, 'page/sail.css'), 'utf8') + readFileSync(join(here, 'page/morning.css'), 'utf8'));
  for (const f of readdirSync(kept)) cpSync(join(kept, f), join(out, f), { recursive: true });
}

export function cuts(folder, most = 960000) {
  const all = readdirSync(folder, { recursive: true, encoding: 'utf8' }).filter((f) => /(^|\/)(later-)?0\.json$/.test(f)).map((f) => f.slice(0, -'0.json'.length));
  for (const stem of all) {
    const files = [];
    while (existsSync(join(folder, `${stem}${files.length}.json`))) files.push(join(folder, `${stem}${files.length}.json`));
    if (files.every((f) => statSync(f).size <= most)) continue;
    const text = files.map((f) => JSON.parse(readFileSync(f, 'utf8'))).join(''), room = Math.floor((most - 2) / 4) * 4;
    if (Math.ceil(text.length / room) !== files.length) throw new Error(`${stem} needs another piece, and places.json does not know of it`);
    files.forEach((f, i) => writeFileSync(f, JSON.stringify(text.slice(i * room, (i + 1) * room))));
  }
  const over = readdirSync(folder, { recursive: true, encoding: 'utf8' }).filter((f) => f.endsWith('.json') && statSync(join(folder, f)).size > most);
  if (over.length) throw new Error(`over ${most} bytes: ${over.join(', ')}`);
}

function towns() {
  const made = join(root, 'tools/walk-page/out'), list = join(out, 'places.json'), read = (f) => JSON.parse(readFileSync(f, 'utf8')), all = read(join(made, 'places.json')), others = !Towns && existsSync(list) ? read(list).places.filter((p) => !all.places.some((o) => o.key === p.key)) : [];
  for (const { key } of all.places) rmSync(join(out, key), { recursive: true, force: true });
  cpSync(made, out, { recursive: true });
  writeFileSync(list, JSON.stringify({ ...all, places: [...all.places, ...others] }));
}

async function shown() {
  await Promise.all(['cap-landing', 'cone-landing', 'salt-quarter'].map((key) => promisify(execFile)('node', [join(here, 'far.mjs'), key])));
}

function places() {
  const at = spawnSync('git', ['rev-parse', 'origin/pages/walk'], { cwd: root, encoding: 'utf8' });
  if (at.status) throw new Error('the places come from pages/walk: git fetch origin pages/walk:refs/remotes/origin/pages/walk');
  const tar = execFileSync('git', ['archive', 'origin/pages/walk'], { cwd: root, maxBuffer: 1e9 });
  execFileSync('tar', ['x'], { input: tar, cwd: out });
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  let laid = false;
  const only = process.argv.slice(2).filter((a) => a !== '--towns'), all = !only.length;
  if (all) {
    net();
    mkdirSync(kept, { recursive: true });
    for (const what of ['crossing', 'raft', 'begins']) execFileSync('dotnet', [told, what, join(kept, `${what}.json`)]);
  }
  if (all || Towns || !existsSync(join(out, Places[0]))) {
    mkdirSync(out, { recursive: true });
    if (!Towns) {
      places();
      execFileSync('node', [join(root, 'tools/walk-page/towns.mjs'), '--stale'], { stdio: 'inherit' });
    }
    towns();
    laid = true;
  }
  files();
  if (laid) await shown();
  cuts(out);
  if (all || only.includes('--rules')) {
    const text = join(build, 'sails.js'), answer = rules(text);
    cpSync(text, join(out, 'sails.js'));
    rules(join(out, 'crew.js'), Crew);
    begins(join(out, 'begins.js'));
    console.log(`out/sails.js: ${answer.methods} methods, ${readFileSync(join(out, 'sails.js')).length} bytes`);
  }
}
