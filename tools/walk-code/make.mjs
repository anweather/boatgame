// Turns the game's C# into the rules the walking page runs on (tools/walk-page/page/rules.js): the types and members in Asked, with whatever they call. Run it after changing one of those files; the page's tests say when the two are not the same. Usage: node tools/walk-code/make.mjs
import { execFileSync, spawnSync } from 'node:child_process';
import { existsSync, mkdtempSync, readFileSync, readdirSync, rmSync, statSync, utimesSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

export const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), out = join(here, 'out'), kept = join(root, 'tools/walk-page/page/rules.js');
export const Asked = ['Murmur:Beats,Seconds,Syllables', 'TownHearing:Heard,Strokes,ShareAt,Fall,Cutoff,Luck,CapOver,OffLine', 'TownShape+Room:Holds'];
const Head = '// The rules of the game this page runs on, made from the game\'s C# by tools/walk-code/make.mjs and never changed here.\n';

export const hasNet = () => /^8\./m.test(spawnSync('dotnet', ['--list-sdks'], { encoding: 'utf8' }).stdout ?? '');

export function turner() {
  const made = join(here, 'build/turner/turner.dll'), from = join(here, 'Turner'), newest = Math.max(...readdirSync(from).filter((f) => /\.(cs|js|csproj)$/.test(f)).map((f) => statSync(join(from, f)).mtimeMs));
  if (!existsSync(made) || statSync(made).mtimeMs < newest) {
    execFileSync('dotnet', ['publish', from, '-c', 'Release', '-o', dirname(made), '-v', 'q', '--nologo'], { stdio: ['ignore', 'ignore', 'inherit'] });
    utimesSync(made, new Date(), new Date());
  }
  return made;
}

export const small = (text) => Head + text.split('\n').map((l) => l.trim()).filter(Boolean).join('\n') + '\n';

export function turned(asked, to) {
  const said = spawnSync('dotnet', [turner(), root, to, ...asked], { encoding: 'utf8', maxBuffer: 1e8 }), told = JSON.parse(said.stdout || '{}');
  if (!told.fine) throw new Error(`the page keeps its rules; not turned:\n  ${(told.refused ?? [said.stderr]).join('\n  ')}`);
  return small(readFileSync(to, 'utf8'));
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const folder = mkdtempSync(join(tmpdir(), 'rules-')), text = turned(Asked, join(folder, 'rules.js'));
  writeFileSync(kept, text);
  rmSync(folder, { recursive: true });
  console.log(`${kept.slice(root.length + 1)}: ${text.length} bytes`);
}
