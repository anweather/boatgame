// Writes the talk module's voices (`unity/Assets/Boat/Scripts/Talk/CityVoices.cs`, D50, its murmur's numbers, K32, and K31's days: what they care about, their trades and where each works, the reasons they give) from the city compendium's voice.json files, so the code says what the compendium says, a village's own voice (#1556, home's) in a list of its own beside the cities'; `--check` writes nothing and fails when the file is not what the compendium would write. Run as `node tools/work/voices.mjs [--check]`.
import { readFileSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { root } from '../lib/machine.mjs';
import { compendium, foldersHere, folderOf, kitsHere, murmurNumbers, themesFile, themesIn, villagesHere } from './cities.mjs';

export const voicesFile = 'unity/Assets/Boat/Scripts/Talk/CityVoices.cs';
const lists = ['greetings', 'leaveTakings', 'yes', 'no', 'thanks', 'oaths', 'sayings', 'neverSaid'];
const talkWords = ['token', 'nod', 'left', 'right', 'sides', 'leg', 'legEnd', 'then', 'askAgain'];
const talkMaps = ['jobs', 'places', 'toward', 'by'];
const talkLists = ['whereILive', 'arrive', 'here', 'wayFar', 'unknown', 'ask', 'taken', 'refused', 'done', 'never'];
const talkBooks = ['weather', 'heard'];
export const talkKeys = [...talkWords, ...talkMaps, ...talkLists, ...talkBooks];
const dayLists = ['cares'];
const dayBooks = ['trades', 'reasons', 'work'];

const s = (t) => '"' + String(t).replace(/\\/g, '\\\\').replace(/"/g, '\\"') + '"';
const arr = (a) => `new[] { ${a.map(s).join(', ')} }`;
const map = (o) => `new Dictionary<string, string> { ${Object.entries(o).map(([k, v]) => `[${s(k)}] = ${s(v)}`).join(', ')} }`;
const num = (n) => {
  const t = String(n);
  return (/[.e]/.test(t) ? t : t + '.0').replace(/^(-?)\./, '$10.') + 'f';
};
const murmur = (m) => `new CityMurmur { ${murmurNumbers.map((k) => `${k} = ${num(m[k])}`).join(', ')}, stress = ${s(m.stress)} }`;
const book = (o) => `new Dictionary<string, string[]> { ${Object.entries(o).map(([k, v]) => `[${s(k)}] = ${arr(v)}`).join(', ')} }`;

export function voiceSource(id, plan, v) {
  const t = v.talk;
  const lines = [`id = ${s(id)}`, `plan = ${s(plan)}`, `name = ${s(v.name)}`, `rhythm = ${s(v.rhythm)}`, `murmur = ${murmur(v.murmur)}`];
  for (const k of lists) lines.push(`${k} = ${arr(v[k])}`);
  if (v.mind) lines.push(`mind = ${arr(v.mind)}`);
  for (const k of talkWords) lines.push(`${k} = ${s(t[k])}`);
  for (const k of talkMaps) lines.push(`${k} = ${map(t[k])}`);
  for (const k of talkLists) lines.push(`${k} = ${arr(t[k])}`);
  for (const k of talkBooks) lines.push(`${k} = ${book(t[k])}`);
  for (const k of dayLists) lines.push(`${k} = ${arr(v.days[k])}`);
  for (const k of dayBooks) lines.push(`${k} = ${book(v.days[k])}`);
  return `        new CityVoice\n        {\n${lines.map((l) => `            ${l},`).join('\n')}\n        },`;
}

export function source(voices, villages = []) {
  return `using System.Collections.Generic;

// The nine cities' voices (D50) and the villages' that have their own (#1556), written by tools/work/voices.mjs from the city compendium's voice.json files (docs/design/cities/<id>/voice.json); change the compendium and run the tool again, never this file.
public static class CityVoices
{
    public static readonly CityVoice[] All =
    {
${voices.map(({ id, plan, v }) => voiceSource(id, plan, v)).join('\n')}
    };

    public static readonly CityVoice[] Villages =
    {
${villages.map(({ id, v }) => voiceSource(id, id, v)).join('\n')}
    };
}
`;
}

export function voicesHere() {
  const at = (p) => path.join(root, p);
  const kits = kitsHere();
  const themes = themesIn(readFileSync(at(themesFile), 'utf8'));
  const villages = villagesHere();
  return foldersHere()
    .filter((id) => !villages.includes(id))
    .sort()
    .map((id) => {
      const theme = themes.find((t) => folderOf(t, kits) === id);
      return { id, plan: theme ? theme.id : id, v: JSON.parse(readFileSync(at(`${compendium}/${id}/voice.json`), 'utf8')) };
    });
}

export function villageVoicesHere() {
  return villagesHere()
    .sort()
    .map((id) => ({ id, v: JSON.parse(readFileSync(path.join(root, `${compendium}/${id}/voice.json`), 'utf8')) }));
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  if (process.argv.includes('--help')) {
    console.log('node tools/work/voices.mjs [--check]: writes the talk module\'s CityVoices.cs from the compendium\'s voice.json files; --check fails when it differs');
    process.exit(0);
  }
  const text = source(voicesHere(), villageVoicesHere());
  const file = path.join(root, voicesFile);
  if (process.argv.includes('--check')) {
    let now = '';
    try {
      now = readFileSync(file, 'utf8');
    } catch {}
    if (now !== text) {
      console.log(`${voicesFile} is not what the compendium writes: run node tools/work/voices.mjs`);
      process.exit(1);
    }
    console.log(`${voicesFile} says what the compendium says`);
  } else {
    writeFileSync(file, text);
    console.log(`wrote ${voicesFile}`);
  }
}
