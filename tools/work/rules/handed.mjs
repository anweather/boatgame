// The sea and the sky handed, not looked up (R27): Sea.Instance and Sky.Instance are named only in their one root each (Sea/SeaInScene.cs, Sky/SkyInScene.cs), which hands them to everything that uses them; anywhere else in our C# is an error, a new line or an old one.
import { blanked } from './csharp.mjs';

export const roots = {
  Sea: 'unity/Assets/Boat/Scripts/Sea/SeaInScene.cs',
  Sky: 'unity/Assets/Boat/Scripts/Sky/SkyInScene.cs',
};

export function handedFindings(files) {
  const errors = [];
  let inRoots = 0;
  for (const [path, text] of files) {
    if (!path.endsWith('.cs')) continue;
    const rows = blanked(text).split('\n');
    for (let l = 0; l < rows.length; l++)
      for (const m of rows[l].matchAll(/\b(Sea|Sky)\s*\.\s*Instance\b/g)) {
        if (roots[m[1]] === path) { inRoots++; continue; }
        errors.push(`${path}:${l + 1}: handed: ${m[1]}.Instance outside its root (${roots[m[1]]}); take ${m[1] === 'Sea' ? 'ISea' : 'ISky'} as a field handed ${m[1]}InScene.Handed (R27)`);
      }
  }
  return { errors, inRoots };
}
