// The city compendium's guard (C34): every city theme in the code (`CityThemes.cs`, its `T("id", ...)`) has a folder in `docs/design/cities/`, named by the city's building kit id (`City/*Kit.cs`, matched by the city's name in words; the theme's own id where it has no kit), holding every file of the compendium, and each folder's `voice.json` parses and holds every key a dialogue system will read, its "murmur" block (K32: the numbers of the wordless murmur its people speak in), its "talk" block (D50: the frames each kind of line is made from) and its "days" block (K31: what they care about, each job's trades and where each works, the reasons they give for what they do) whole, and a days.md saying their day. A village with a voice and a day of its own (#1556: home) stands beside the cities, its voice.json marked "village": true, and holds the village's files: no plan, kit or region. A city written before its code (the peak, the hollow), its voice.json marked "proposed": true, needs its people, its voice and its lines and nothing else yet. Run as `node tools/work/cities.mjs`; it prints what is missing and fails, or prints "the compendium holds every city".
import { existsSync, readFileSync, readdirSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { root } from '../lib/machine.mjs';

export const themesFile = 'unity/Assets/Boat/Scripts/IslandMaker/CityThemes.cs';
export const kitsDir = 'unity/Assets/Boat/Scripts/IslandMaker/City';
export const compendium = 'docs/design/cities';
export const files = ['README.md', 'region.md', 'materials.md', 'architecture.md', 'furniture.md', 'plan.md', 'people.md', 'goods.md', 'voice.md', 'voice.json', 'days.md', 'open-questions.md'];
export const villageFiles = ['README.md', 'people.md', 'voice.md', 'voice.json', 'days.md', 'open-questions.md'];
export const proposedFiles = ['people.md', 'voice.md', 'voice.json', 'says.txt'];
export const lists = ['greetings', 'leaveTakings', 'yes', 'no', 'thanks', 'oaths', 'sayings', 'tics', 'landmarks', 'neverSaid'];
export const keys = ['theme', 'name', 'rhythm', 'murmur', ...lists, 'ownWords', 'talk', 'days'];
export const murmurNumbers = ['syllable', 'spread', 'wordGap', 'sentenceGap', 'before', 'pitch', 'fall', 'question', 'loud', 'second', 'lead', 'leadGap', 'afterNumber'];
export const stresses = ['first', 'last', 'even'];
export const talkWords = ['token', 'nod', 'left', 'right', 'sides', 'leg', 'legEnd', 'then', 'askAgain'];
export const talkMaps = { jobs: ['Fisher', 'Grower', 'Weaver', 'Boatwright', 'Gatherer', 'Cook', 'Elder', 'Child'], places: ['market', 'quay', 'great', 'yard', 'well', 'gate', 'inn', 'sacred'], toward: ['up', 'down', 'along'], by: ['noon', 'dusk', 'market', 'days', 'none', 'soon'] };
export const talkLists = ['whereILive', 'arrive', 'here', 'wayFar', 'unknown', 'ask', 'taken', 'refused', 'done', 'never'];
export const talkBooks = { weather: ['fair', 'windRising', 'storm', 'fog', 'calm', 'rain'], heard: ['short', 'plenty'] };

export const jobs = ['Fisher', 'Grower', 'Weaver', 'Boatwright', 'Gatherer', 'Cook', 'Elder', 'Child'];
export const reasons = ['asleep', 'home', 'work', 'market', 'well', 'great', 'gather', 'fire', 'rest', 'watch', 'shelter', 'storm', 'play', 'errand', 'hold', 'visit', 'hungry', 'short', 'owed', 'worried'];
export const leastCares = 3;

export function daysFaults(d) {
  if (!d || typeof d !== 'object') return ['voice.json\'s "days" is not a block'];
  const found = [];
  if (!words(d.cares) || d.cares.length < leastCares) found.push(`voice.json's days.cares is not a list of ${leastCares} or more`);
  for (const j of jobs) if (!d.trades || !words(d.trades[j])) found.push(`voice.json's days.trades lacks "${j}"`);
  else if (j !== 'Child' && d.trades[j].some((t) => !/^[^@|]+@[^@|]+(\|[^@|]+)*$/.test(t))) found.push(`voice.json's days.trades.${j} has a trade without "@" and where it works`);
  for (const k of reasons) if (!d.reasons || !words(d.reasons[k])) found.push(`voice.json's days.reasons.${k} is not a list of words`);
  if (!d.work || typeof d.work !== 'object' || Object.values(d.work).some((l) => !words(l))) found.push('voice.json\'s days.work is not a book of lines by trade');
  return found;
}

export function murmurFaults(m) {
  if (!m || typeof m !== 'object') return ['voice.json\'s "murmur" is not a block of numbers'];
  const found = [];
  for (const k of murmurNumbers) if (typeof m[k] !== 'number' || !Number.isFinite(m[k])) found.push(`voice.json's murmur.${k} is not a number`);
  if (!stresses.includes(m.stress)) found.push(`voice.json's murmur.stress is not one of ${stresses.join(', ')}`);
  if (typeof m.syllable === 'number' && !(m.syllable > 0)) found.push('voice.json\'s murmur.syllable is not above nought');
  return found;
}

export function constantsIn(source) {
  const named = new Map();
  for (const line of source.matchAll(/const string ([^;]+);/g)) for (const m of line[1].matchAll(/([A-Za-z_]\w*)\s*=\s*"([^"]*)"/g)) named.set(m[1], m[2]);
  return named;
}

export function themesIn(source) {
  const named = constantsIn(source);
  return [...source.matchAll(/\bT\(\s*(?:"([a-z]+)"|([A-Za-z_]\w*))\s*,\s*"([^"]+)"/g)].map((m) => ({ id: m[1] ?? named.get(m[2]), name: m[3] })).filter((t) => t.id);
}

export function kitsIn(sources) {
  const kits = new Map();
  for (const text of sources) {
    const id = /const string Id = "([a-z]+)"/.exec(text);
    const city = /new KitCity\(\s*Id\s*,\s*"[^"]*"\s*,\s*"[^"]*"\s*,\s*"([^"]+)"/.exec(text);
    if (id && city) kits.set(city[1], id[1]);
  }
  return kits;
}

export function folderOf(theme, kits) {
  return kits.get(theme.name) ?? theme.id;
}

export function voiceFaults(text, id) {
  let voice;
  try {
    voice = JSON.parse(text);
  } catch (e) {
    return [`voice.json does not parse: ${e.message}`];
  }
  const faults = [];
  for (const k of keys) if (!(k in voice)) faults.push(`voice.json lacks "${k}"`);
  if ('theme' in voice && voice.theme !== id) faults.push(`voice.json's theme is "${voice.theme}", not "${id}"`);
  for (const k of lists) if (k in voice && (!Array.isArray(voice[k]) || voice[k].length === 0 || voice[k].some((s) => typeof s !== 'string' || !s.trim()))) faults.push(`voice.json's "${k}" is not a list of words`);
  if ('sayings' in voice && Array.isArray(voice.sayings) && voice.sayings.length < 10) faults.push(`voice.json has ${voice.sayings.length} sayings, fewer than ten`);
  if ('ownWords' in voice && (!Array.isArray(voice.ownWords) || voice.ownWords.length === 0 || voice.ownWords.some((w) => !w || typeof w.word !== 'string' || typeof w.meaning !== 'string'))) faults.push('voice.json\'s "ownWords" is not a list of a word and its meaning');
  if ('murmur' in voice) faults.push(...murmurFaults(voice.murmur));
  if ('talk' in voice) faults.push(...talkFaults(voice.talk));
  if ('days' in voice) faults.push(...daysFaults(voice.days));
  return faults;
}

const words = (l) => Array.isArray(l) && l.length > 0 && l.every((x) => typeof x === 'string' && x.trim());

export function talkFaults(t) {
  if (!t || typeof t !== 'object') return ['voice.json\'s "talk" is not a block of frames'];
  const found = [];
  for (const k of talkWords) if (typeof t[k] !== 'string' || !t[k].trim()) found.push(`voice.json's talk lacks "${k}"`);
  for (const [k, need] of Object.entries(talkMaps)) for (const n of need) if (!t[k] || typeof t[k][n] !== 'string') found.push(`voice.json's talk.${k} lacks "${n}"`);
  for (const k of talkLists) if (!words(t[k])) found.push(`voice.json's talk.${k} is not a list of words`);
  for (const [k, need] of Object.entries(talkBooks)) for (const n of need) if (!t[k] || !words(t[k][n])) found.push(`voice.json's talk.${k}.${n} is not a list of words`);
  return found;
}

export function faults({ source, kits = new Map(), villages = [], proposed = [], has, read }) {
  const found = [];
  const themes = themesIn(source);
  if (themes.length === 0) found.push(`no city theme found in ${themesFile}`);
  for (const t of themes) {
    const folder = folderOf(t, kits);
    const dir = `${compendium}/${folder}`;
    if (!has(dir)) {
      found.push(`${dir}: no folder for ${t.name}`);
      continue;
    }
    for (const f of files) if (!has(`${dir}/${f}`)) found.push(`${dir}/${f}: missing`);
    if (has(`${dir}/voice.json`)) for (const v of voiceFaults(read(`${dir}/voice.json`), folder)) found.push(`${dir}/${v}`);
  }
  for (const [id, needs] of [...villages.map((v) => [v, villageFiles]), ...proposed.map((c) => [c, proposedFiles])]) {
    const dir = `${compendium}/${id}`;
    for (const f of needs) if (!has(`${dir}/${f}`)) found.push(`${dir}/${f}: missing`);
    for (const v of voiceFaults(read(`${dir}/voice.json`), id)) found.push(`${dir}/${v}`);
  }
  for (const f of files) if (!has(`${compendium}/_template/${f}`)) found.push(`${compendium}/_template/${f}: missing`);
  return found;
}

const at = (p) => path.join(root, p);

export function kitsHere() {
  return kitsIn(readdirSync(at(kitsDir)).filter((f) => f.endsWith('Kit.cs')).map((f) => readFileSync(at(`${kitsDir}/${f}`), 'utf8')));
}

export function faultsHere() {
  return faults({ source: readFileSync(at(themesFile), 'utf8'), kits: kitsHere(), villages: villagesHere(), proposed: proposedHere(), has: (p) => existsSync(at(p)), read: (p) => readFileSync(at(p), 'utf8') });
}

export function foldersHere() {
  return readdirSync(at(compendium), { withFileTypes: true }).filter((d) => d.isDirectory() && !d.name.startsWith('_')).map((d) => d.name);
}

const marked = (key) => (text) => {
  try {
    return JSON.parse(text)[key] === true;
  } catch {
    return false;
  }
};

export const isVillage = marked('village');
export const isProposed = marked('proposed');

const voicedHere = (is) => foldersHere().filter((id) => existsSync(at(`${compendium}/${id}/voice.json`)) && is(readFileSync(at(`${compendium}/${id}/voice.json`), 'utf8')));

export const villagesHere = () => voicedHere(isVillage);

export const proposedHere = () => voicedHere(isProposed);

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const found = faultsHere();
  const kits = kitsHere();
  const themes = themesIn(readFileSync(at(themesFile), 'utf8')).map((t) => folderOf(t, kits));
  const villages = villagesHere();
  for (const f of foldersHere()) if (!themes.includes(f) && !villages.includes(f) && !proposedHere().includes(f)) console.log(`${compendium}/${f}: a folder for no theme in the code (a city written first, its code to follow)`);
  for (const f of found) console.log(f);
  if (found.length) process.exit(1);
  console.log(`the compendium holds every city (${themes.length}) and every village with a voice of its own (${villages.length}), and ${proposedHere().length} cities written before their code`);
}
