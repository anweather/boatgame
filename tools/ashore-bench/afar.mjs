// Finds how each plant's form for farther off is best made from the plant itself (PlantAfar) and writes unity/Assets/Boat/Scripts/Look/PlantAfarKept.cs: every form of every plant, with the cut leaves and without, tried by the bench's dll in parts (about three minutes), what became of each said. Usage: node tools/ashore-bench/afar.mjs [<folder for the pictures>]
import { execFileSync } from 'node:child_process';
import { mkdirSync, mkdtempSync, readFileSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..');
const kept = join(root, 'unity/Assets/Boat/Scripts/Look/PlantAfarKept.cs');
const dotnet = process.env.DOTNET ?? 'dotnet';
const Parts = 4;
const folder = process.argv[2] ?? mkdtempSync(join(tmpdir(), 'afar-'));
mkdirSync(folder, { recursive: true });
execFileSync(dotnet, ['build', join(here, 'Laid'), '-c', 'Release', '-o', join(here, 'build/laid'), '-v', 'q'], { cwd: root, stdio: 'inherit' });
const lines = [];
for (const leaves of ['plain', 'cut'])
  for (let part = 0; part < Parts; part++) {
    const name = join(folder, `${leaves}-${part}`);
    const said = execFileSync(dotnet, [join(here, 'build/laid/ashorelaid.dll'), 'levels', `${name}.ppm`, '--fit', `${name}.txt`, '--part', String(part), String(Parts), ...(leaves === 'plain' ? ['--plain'] : [])], { cwd: root, encoding: 'utf8', maxBuffer: 1 << 26 });
    writeFileSync(`${name}-said.txt`, said);
    lines.push(...readFileSync(`${name}.txt`, 'utf8').split('\n').filter(Boolean));
    console.log(`${leaves}, part ${part + 1} of ${Parts}: ${said.split('\n').filter((l) => l && !l.startsWith('#')).length} forms made anew`);
  }
const text = readFileSync(kept, 'utf8'), from = text.indexOf('new()\n    {\n') + 'new()\n    {\n'.length;
writeFileSync(kept, text.slice(0, from) + [...new Set(lines)].sort().join('\n') + '\n' + text.slice(text.indexOf('    };', from)));
console.log(`${lines.length} forms kept in ${kept}`);
