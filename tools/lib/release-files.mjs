// What of a build's folder goes out to a player: what Unity and build.mjs laid there, and nothing the folder gathered afterwards: the islands and rocks a start keeps beside the game (IslandCache; the ones made for a release lie in Boat_Data/StreamingAssets and do go out), the towns laid there to be tried, start files written for somebody's hand, the tools' own marks.
import { readdirSync } from 'node:fs';
import path from 'node:path';
import { kept } from '../check/private.mjs';

export const gathered = ['IslandCache', 'Towns', 'CapTown'];

export function goesOut(file) {
  const parts = file.split(/[\\/]/).filter(Boolean);
  if (!parts.length) return true;
  return kept(parts.join('/')) && !gathered.includes(parts[0]) && !(parts.length === 1 && /\.(bat|cmd)$/i.test(parts[0]));
}

export function outgoing(folder, under = '') {
  return readdirSync(path.join(folder, under), { withFileTypes: true }).flatMap((e) => {
    const file = path.posix.join(under, e.name);
    if (!goesOut(file)) return [];
    return e.isDirectory() ? outgoing(folder, file) : [file];
  });
}
