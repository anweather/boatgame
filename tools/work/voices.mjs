// Writes the talk module's voices (`unity/Assets/Boat/Scripts/Talk/CityVoices.cs`, D50, its murmur's numbers, K32, and K31's days: what they care about, their trades and where each works, the reasons they give; and what they say in their own words, each city's `says.txt`, #1567) from the city compendium's voice.json files, and what each of home's and the first landfall's people say (`PeopleLines.cs`, from `docs/design/cities/home/says/`), so the code says what the compendium says, a village's own voice (#1556, home's) in a list of its own beside the cities', and so the cities written before their code (the peak, the hollow); `--check` writes nothing and fails when the file is not what the compendium would write. Run as `node tools/work/voices.mjs [--check]`.
import { existsSync, readFileSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { root } from '../lib/machine.mjs';
import { compendium, foldersHere, folderOf, kitsHere, murmurNumbers, proposedHere, themesFile, themesIn, villagesHere } from './cities.mjs';

export const voicesFile = 'unity/Assets/Boat/Scripts/Talk/CityVoices.cs';
export const ownFile = 'unity/Assets/Boat/Scripts/Talk/PeopleLines.cs';
export const ownSays = { home: ['home/says/people-1.txt', 'home/says/people-2.txt'], near: ['home/says/near.txt'], 'peak-hanging': ['peak/says/hanging.txt'], 'hollow-town': ['hollow/says/town.txt'] };
const lists = ['greetings', 'leaveTakings', 'yes', 'no', 'thanks', 'oaths', 'sayings', 'neverSaid'];
const talkWords = ['token', 'nod', 'left', 'right', 'sides', 'leg', 'legEnd', 'then', 'askAgain', 'shore', 'shoreWaits', 'shoreEcho', 'cloth'];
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
  if (v.says) lines.push(`says = ${arr(v.says)}`);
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

const linesIn = (text) => text.split('\n').map((l) => l.trim()).filter((l) => l);

export function peopleIn(text) {
  const all = [];
  for (const l of linesIn(text)) {
    if (l.startsWith('== ')) {
      const [n, name] = l.slice(3).split(' ');
      all.push({ n: Number(n), name, page: {}, lines: [] });
    } else if (l.startsWith('@')) {
      const colon = l.indexOf(':');
      all.at(-1).page[l.slice(1, colon)] = l.slice(colon + 1).trim();
    } else {
      const colon = l.indexOf(':');
      for (const words of l.slice(colon + 1).split(' | ')) all.at(-1).lines.push(`${l.slice(0, colon)}: ${words.trim()}`);
    }
  }
  return all;
}

export function called(line, people) {
  return line.replace(/\{([A-Z][a-z]+)\}/g, (_, name) => {
    const p = people.find((x) => x.name === name);
    if (!p) throw new Error(`nobody is called ${name}: ${line}`);
    return `{${p.n}}`;
  });
}

export function peopleHere(cast) {
  const people = ownSays[cast].flatMap((f) => peopleIn(readFileSync(path.join(root, compendium, f), 'utf8')));
  people.forEach((p, k) => {
    if (p.n !== k) throw new Error(`${cast}: ${p.name} is written as ${p.n} and stands at ${k}`);
  });
  return people;
}

export function ownSource(casts) {
  return `using System.Collections.Generic;

// What each of the starting village's twenty-four and the first landfall's twelve say in their own words (#1567), and those of the cities above the clouds and in the cave, who say their city's lines beside their own (AlsoTheirCitys), by their number in the village, each line with its tags before the colon (SpokenLine reads them): written by tools/work/voices.mjs from docs/design/cities/home/says/; change those and run the tool again, never this file.
public static class PeopleLines
{
    public const string Home = "home", Near = "near", OverTheClouds = "peak-hanging", InTheCave = "hollow-town";

    static readonly HashSet<string> alsoTheirCitys = new() { OverTheClouds, InTheCave };

    static readonly Dictionary<string, string[][]> all = new()
    {
${casts.map(({ cast, people }) => `        [${s(cast)}] = new[]\n        {\n${people.map((p) => `            new[]\n            {\n${p.lines.map((l) => `                ${s(called(l, people))},`).join('\n')}\n            },`).join('\n')}\n        },`).join('\n')}
    };

    public static bool AlsoTheirCitys(string cast) => cast != null && alsoTheirCitys.Contains(cast);

    public static int Count(string cast) => all.TryGetValue(cast, out var people) ? people.Length : 0;

    public static string[] Of(string cast, int person) => all.TryGetValue(cast, out var people) && person >= 0 && person < people.Length ? people[person] : null;
}
`;
}

export function saysOf(id) {
  const at = path.join(root, compendium, id, 'says.txt');
  return existsSync(at) ? linesIn(readFileSync(at, 'utf8')) : null;
}

export function source(voices, villages = [], proposed = []) {
  return `using System.Collections.Generic;

// The nine cities' voices (D50), the villages' that have their own (#1556) and those of the cities written before their code (Proposed), written by tools/work/voices.mjs from the city compendium's voice.json files (docs/design/cities/<id>/voice.json); change the compendium and run the tool again, never this file.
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

    public static readonly CityVoice[] Proposed =
    {
${proposed.map(({ id, v }) => voiceSource(id, id, v)).join('\n')}
    };
}
`;
}

export function voicesHere() {
  const at = (p) => path.join(root, p);
  const kits = kitsHere();
  const themes = themesIn(readFileSync(at(themesFile), 'utf8'));
  const apart = [...villagesHere(), ...proposedHere()];
  return foldersHere()
    .filter((id) => !apart.includes(id) && existsSync(at(`${compendium}/${id}/voice.json`)))
    .sort()
    .map((id) => {
      const theme = themes.find((t) => folderOf(t, kits) === id);
      return { id, plan: theme ? theme.id : id, v: { ...JSON.parse(readFileSync(at(`${compendium}/${id}/voice.json`), 'utf8')), says: saysOf(id) } };
    });
}

export function villageVoicesHere() {
  return villagesHere()
    .sort()
    .map((id) => ({ id, v: JSON.parse(readFileSync(path.join(root, `${compendium}/${id}/voice.json`), 'utf8')) }));
}

export function proposedVoicesHere() {
  return proposedHere()
    .sort()
    .map((id) => ({ id, v: { ...JSON.parse(readFileSync(path.join(root, `${compendium}/${id}/voice.json`), 'utf8')), says: saysOf(id) } }));
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  if (process.argv.includes('--help')) {
    console.log('node tools/work/voices.mjs [--check]: writes the talk module\'s CityVoices.cs and PeopleLines.cs from the compendium\'s voices and says; --check fails when it differs');
    process.exit(0);
  }
  const written = [
    [voicesFile, source(voicesHere(), villageVoicesHere(), proposedVoicesHere())],
    [ownFile, ownSource(Object.keys(ownSays).map((cast) => ({ cast, people: peopleHere(cast) })))],
  ];
  for (const [name, text] of written) {
    const file = path.join(root, name);
    if (process.argv.includes('--check')) {
      const now = existsSync(file) ? readFileSync(file, 'utf8') : '';
      if (now !== text) {
        console.log(`${name} is not what the compendium writes: run node tools/work/voices.mjs`);
        process.exit(1);
      }
      console.log(`${name} says what the compendium says`);
    } else {
      writeFileSync(file, text);
      console.log(`wrote ${name}`);
    }
  }
}
