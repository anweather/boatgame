// Our shaders that can draw many things in one draw, and whether a build holds that form of them. Unity leaves it out of a build unless a material kept as a file asks for it; a material made while the game runs does not count, and what it draws is then not there, in every built game and never in the Editor: for a month nobody past eleven metres stood in any village (2026-12-24). So each such shader has a kept material that asks for it (Boat/Materials, Resources), or stands here with the reason why nothing draws it so.
import { existsSync, readFileSync, readdirSync } from 'node:fs';
import path from 'node:path';

export const drawnOneByOne = new Map([
  ['Boat/Sail', 'every sail has a cloth of its own'],
  ['Boat/Test ground', 'there is one ground'],
]);

const filesUnder = (folder, ending) => (existsSync(folder) ? readdirSync(folder, { recursive: true }).filter((f) => f.endsWith(ending)).map((f) => path.join(folder, f)) : []);
const guidOf = (text) => /^guid: ([0-9a-f]{32})/m.exec(text)?.[1];

export function shadersForMany(root) {
  return filesUnder(path.join(root, 'unity', 'Assets', 'Boat'), '.shader').flatMap((file) => {
    const text = readFileSync(file, 'utf8');
    if (!/^\s*#pragma\s+multi_compile_instancing\b/m.test(text)) return [];
    return [{ name: /^\s*Shader\s+"([^"]+)"/m.exec(text)?.[1], guid: guidOf(readFileSync(`${file}.meta`, 'utf8')) }];
  });
}

export function askedForByAFile(root) {
  const asked = new Set();
  for (const folder of ['Boat/Materials', 'Resources']) {
    for (const file of filesUnder(path.join(root, 'unity', 'Assets', folder), '.mat')) {
      const text = readFileSync(file, 'utf8');
      if (/^\s*m_EnableInstancingVariants: 1/m.test(text)) asked.add(/m_Shader: \{fileID: \d+, guid: ([0-9a-f]{32})/.exec(text)?.[1]);
    }
  }
  return asked;
}

export function unasked(shaders, asked, excused = drawnOneByOne) {
  return shaders.filter((s) => !excused.has(s.name) && !asked.has(s.guid)).map((s) => s.name).sort();
}

export const drawsMany = 'In one draw for many: ';

export function lacking(forms, shaders, excused = drawnOneByOne) {
  const line = forms.split(/\r?\n/).find((l) => l.startsWith(drawsMany));
  if (line === undefined) return null;
  const held = new Set(line.slice(drawsMany.length).split(', '));
  return shaders.filter((s) => !excused.has(s.name) && !held.has(s.name)).map((s) => s.name).sort();
}
