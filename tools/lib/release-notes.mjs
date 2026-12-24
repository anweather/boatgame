// The release's notes for friends, taken from docs/play/next-release.md: the list asked for (A, nothing switched on, or B, everything new switched on), then what is under both. It refuses notes written for another version, or a list or a part that is not there.
import { readFileSync } from 'node:fs';
import path from 'node:path';

export const notesFile = path.join('docs', 'play', 'next-release.md');
export const lists = ['A', 'B'];

function part(text, name) {
  const found = new RegExp(`<!-- ${name} -->\\r?\\n([\\s\\S]*?)<!-- /${name} -->`).exec(text)?.[1].trim();
  if (!found) throw new Error(`${notesFile} has no part ${name}`);
  return found;
}

export function notesFrom(text, version, list) {
  if (!lists.includes(list)) throw new Error(`which list of ${notesFile}: --list A (nothing switched on) or --list B (everything new on)`);
  const written = /^# Boat (\d+\.\d+\.\d+)/m.exec(text)?.[1];
  if (written !== version) throw new Error(`${notesFile} is written for ${written ?? 'no version'}, and this release is ${version}: write its notes first`);
  return `${part(text, list)}\n\n${part(text, 'both')}\n`;
}

export const notesFor = (root, version, list) => notesFrom(readFileSync(path.join(root, notesFile), 'utf8'), version, list);
