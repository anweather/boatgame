// The game's sealed assemblies (T111, the user: "build and test independently"): a folder with an assembly definition named in Sealed holds a part of the game the rest of the game may not name but from the folders the row allows (the city's own code, which lays it through its scene's part, and for the city's scene the scene builder and its tests, the scene's part: T114), so a change inside it cannot break a file outside; the compiler already stops the assembly naming the game, and this stops the game naming it. Every type a sealed folder defines, named by a game file under unity/Assets/Boat outside the row's own and allowed folders, is an error.
import { typesDefined, namedTypes } from '../../lib/picked.mjs';

export const Sealed = [
  { assembly: 'Boat.CityLook', folder: 'unity/Assets/Boat/Scripts/City/Look/', allowed: ['unity/Assets/Boat/Scripts/City/'] },
  { assembly: 'Boat.CityScene', folder: 'unity/Assets/Boat/Scripts/City/Scene/', allowed: ['unity/Assets/Boat/Scripts/City/', 'unity/Assets/Boat/Editor/'] },
  { assembly: 'Boat.CityFaces', folder: 'unity/Assets/Boat/Scripts/City/Faces/', allowed: ['unity/Assets/Boat/Scripts/City/'] },
];

export function sealedFindings(files, sealed = Sealed) {
  const errors = [];
  let types = 0;
  for (const row of sealed) {
    const where = new Map();
    for (const [path, text] of files) {
      if (!path.startsWith(row.folder) || !path.endsWith('.cs')) continue;
      for (const t of typesDefined(text)) {
        if (!where.has(t)) where.set(t, new Set());
        where.get(t).add(path);
        types++;
      }
    }
    for (const [path, text] of files) {
      if (!path.endsWith('.cs') || !path.startsWith('unity/Assets/Boat/') || path.startsWith(row.folder) || row.allowed.some((a) => path.startsWith(a))) continue;
      const named = namedTypes(text, where, path);
      if (named.size === 0) continue;
      const names = [...where].filter(([, at]) => [...at].some((f) => named.has(f))).map(([t]) => t).filter((t) => new RegExp(`\\b${t}\\b`).test(text));
      const line = text.split('\n').findIndex((l) => names.some((t) => new RegExp(`\\b${t}\\b`).test(l))) + 1;
      errors.push(`${path}:${line}: assembly: names ${names.join(', ')} of ${row.assembly} (${row.folder}), which only ${row.allowed.join(', ')} may name (T111): reach it through the city's scene part, or ask the curator`);
    }
  }
  return { errors, types };
}
