// Makes the page one sails on: the rules turned from the game's C# (Rules/, the core's raft and sea), the crossing and the raft told by .NET (Told/), the walking page's own files and its two places (the cay, home) from pages/walk, laid ready in out/. Usage: node tools/walk-sail/make.mjs [--rules (the rules alone)] [--files (the page's own files alone)]
import { execFileSync, spawnSync } from 'node:child_process';
import { cpSync, existsSync, mkdirSync, readFileSync, readdirSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { root, turner } from '../walk-code/make.mjs';

export const here = dirname(fileURLToPath(import.meta.url)), out = join(here, 'out'), build = join(here, 'build'), told = join(build, 'told/told.dll');
const walk = join(root, 'tools/walk-page/page'), kept = join(here, 'kept'), Places = ['the-cay', 'home-village'];

export function net() {
  execFileSync('dotnet', ['build', join(here, 'Told'), '-c', 'Release', '-o', dirname(told), '-v', 'q', '--nologo'], { stdio: ['ignore', 'ignore', 2] });
}

export function rules(to) {
  mkdirSync(dirname(to), { recursive: true });
  const files = readdirSync(join(here, 'Rules')).flatMap((f) => ['--with', join(here, 'Rules', f)]), said = spawnSync('dotnet', [turner(), root, to, 'Aboard', 'Afloat', 'Trial', 'FirstSquall', '--apart', ...files], { encoding: 'utf8', maxBuffer: 1e8 }), answer = JSON.parse(said.stdout || '{}');
  if (!answer.fine) throw new Error(`the rules were not turned:\n  ${(answer.refused ?? [said.stderr]).join('\n  ')}`);
  return answer;
}

export function begins(to) {
  const files = readdirSync(join(here, 'Begins')).flatMap((f) => ['--with', join(here, 'Begins', f)]), said = spawnSync('dotnet', [turner(), root, to, 'Beach', 'Greeter', ...files], { encoding: 'utf8', maxBuffer: 1e8 }), answer = JSON.parse(said.stdout || '{}');
  if (!answer.fine) throw new Error(`the beach's rules were not turned:\n  ${(answer.refused ?? [said.stderr]).join('\n  ')}`);
  return answer;
}

function files() {
  mkdirSync(out, { recursive: true });
  for (const f of readdirSync(walk)) if (/\.(js|css)$/.test(f) && !['main.js', 'talk.js'].includes(f)) cpSync(join(walk, f), join(out, f));
  for (const f of readdirSync(join(here, 'page'))) cpSync(join(here, 'page', f), join(out, f));
  for (const f of readdirSync(kept)) cpSync(join(kept, f), join(out, f), { recursive: true });
}

function places() {
  const at = spawnSync('git', ['rev-parse', 'origin/pages/walk'], { cwd: root, encoding: 'utf8' });
  if (at.status) throw new Error('the places come from pages/walk: git fetch origin pages/walk:refs/remotes/origin/pages/walk');
  const tar = execFileSync('git', ['archive', 'origin/pages/walk', ...Places, 'places.json', 'people/home', 'people/0.json', 'people/1.json'], { cwd: root, maxBuffer: 1e9 });
  execFileSync('tar', ['x'], { input: tar, cwd: out });
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const only = process.argv.slice(2), all = !only.length;
  if (all) {
    net();
    mkdirSync(kept, { recursive: true });
    for (const what of ['crossing', 'raft', 'begins']) execFileSync('dotnet', [told, what, join(kept, `${what}.json`)]);
  }
  mkdirSync(out, { recursive: true });
  if (all || !existsSync(join(out, Places[1]))) places();
  files();
  if (all || only.includes('--rules')) {
    const text = join(build, 'sails.js'), answer = rules(text);
    cpSync(text, join(out, 'sails.js'));
    console.log(`out/begins.js: ${begins(join(out, 'begins.js')).methods} methods, ${readFileSync(join(out, 'begins.js')).length} bytes`);
    console.log(`out/sails.js: ${answer.methods} methods, ${readFileSync(join(out, 'sails.js')).length} bytes`);
  }
}
