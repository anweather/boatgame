// What a build made for the start files of a play build (tools/make/build.mjs --played) must find in them: each types every switch that such a build always has on and a plain game has not, and none takes one of them, or a look of the sky or the sea, away. The switches are read from the game's own lists (AllNew.AlwaysInPlay and Parts, AllLooks.Every).
import { existsSync, readFileSync, readdirSync } from 'node:fs';
import path from 'node:path';
import { switchesOf } from './forms-tour.mjs';

export const playedFolder = 'docs/work/reviews/fourth-play-build/folder';

export function startFilesOf(folder) {
  return existsSync(folder) ? readdirSync(folder).filter((f) => f.endsWith('.cmd')).sort().map((f) => ({ name: f, switches: switchesOf(readFileSync(path.join(folder, f), 'utf8')) })) : [];
}

const listed = (text, name) => { const m = new RegExp(`${name}\\s*=\\s*(?:new\\[\\]\\s*)?\\{([^}]*)\\}`).exec(text); if (!m) throw new Error(`no list ${name} in the game's code`); return [...m[1].matchAll(/"-?([\w-]+)"/g)].map((w) => `-${w[1]}`); };

export function againstPlayed(files, allNew, allLooks) {
  const always = listed(allNew, 'AlwaysInPlay'), looks = listed(allLooks, 'Every'), everybodys = new Set([...allNew.matchAll(/new\("([\w-]+)",/g)].map((m) => `-${m[1]}`)), settled = new Set([...always, ...looks, '-all-looks']), said = [];
  if (!files.length) said.push('no start file (.cmd) there');
  for (const { name, switches } of files) {
    for (const flag of always) if (!everybodys.has(flag) && !switches.includes(flag)) said.push(`${name}: it does not type ${flag}, and the build has it always on`);
    let leaves = false;
    switches.forEach((w, i) => {
      if (w.startsWith('-')) leaves = w === '-not';
      else if (leaves && settled.has(`-${w}`)) said.push(`${name}: it leaves out ${w}, and the build has it always on`);
      if (settled.has(w) && /^[\d.]+$/.test(switches[i + 1] ?? '')) said.push(`${name}: it gives ${w} a number, and the build has it whole`);
      if (w === '-nothing-new') said.push(`${name}: it asks for the game of before`);
    });
  }
  return said;
}
