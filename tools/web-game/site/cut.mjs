// What is left out of the web game's site and how: which words name another place of the voyage or its story (foreign), the page's own code without its tables for other places (code), the raft's rules without the list of the game's parts (rules), and any made file unpacked to all the text there is in it (textOf), so that make.mjs and the test look through the very same.
import { readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { brotliDecompressSync, gunzipSync } from 'node:zlib';

const here = dirname(fileURLToPath(import.meta.url)), walk = join(here, '../../walk-page');
export const Ours = JSON.parse(readFileSync(join(here, 'places.json'), 'utf8')), Parts = ['peak', 'gorge', 'crown', 'evening', 'snails', 'whale', 'heat', 'heaven', 'moments', 'cloth', 'tied', 'dived', 'diver'];
const all = JSON.parse(readFileSync(join(walk, 'places.json'), 'utf8')).places, others = all.filter((p) => !Ours.places[p.key]), folk = [...new Set([...others.map((p) => p.folk).filter((f) => f && f !== 'home'), 'fjord', 'hollow'])].join('|');
const folkOurs = [...new Set(['home', ...all.filter((p) => Ours.places[p.key]?.name && p.folk).map((p) => p.folk)])].join('|');
const song = readFileSync(join(walk, 'page/moments.js'), 'utf8').match(/Song = \[(.*?)\];/)[1].split(/', '/).map((l) => l.replace(/^'|'$/g, ''));
const escaped = (t) => t.replace(/[.*+?^${}()|[\]\\]/g, '\\$&'), words = [...others.flatMap((p) => [p.key, p.name, p.tale, p.line]), all[0] && 'From the Cay to the', ...song, ...Object.keys(Ours.said), 'old song', 'new home', 'song in pieces'].filter((w) => w && w !== 'The Gorge');
export const Foreign = new RegExp(`${words.map(escaped).join('|')}|evening[ -]?door|giant|greylag|rookery|hulk-|hulks|fjord|sleeping hill|legends`, 'i');

export const foreign = (text) => Foreign.exec(text.replace(/[A-Za-z0-9+/=\\]{200,}/g, ' '))?.[0] ?? null;

function past(text, i) {
  for (let deep = 0; i < text.length; i++) {
    const c = text[i];
    if (c === "'" || c === '"' || c === '`') {
      for (i++; text[i] !== c; i++) if (text[i] === '\\') i++;
    } else if ('([{'.includes(c)) deep++;
    else if (')]}'.includes(c)) {
      if (!deep--) return i;
    } else if (c === ',' && !deep) return i;
  }
  return i;
}

function without(text, start) {
  for (let m; (m = start.exec(text)); ) {
    const end = past(text, m.index + m[0].length), comma = text[end] === ',';
    text = text.slice(0, m.index) + text.slice(comma ? end + 1 : end).trimStart();
  }
  return text;
}

export function code(text) {
  const keys = others.map((p) => escaped(p.key)).join('|');
  text = text.replace(/^(\/\/[^\n]*\n)+/, '');
  text = without(text, new RegExp(`'(${keys}|(${folk})-[a-z-]+)': `));
  text = without(text, new RegExp(`(?<=[{ ])(${folk}): (?=')`));
  text = text.replace(new RegExp(`'(${keys})'`, 'g'), "'elsewhere'").replace(new RegExp(`\\^\\((${folk}|${folkOurs}|\\|)+\\)-`), `^(${folkOurs})-`);
  return text.replace(/(\^\(|\|)(Giant\w*|Whale\w*)(?=\|)/g, (_, a) => (a === '^(' ? '^(Bare' : ''));
}

export function rules(text) {
  text = text.replace(/^(\/\/[^\n]*\n)+/, '');
  const asked = (flag) => text.split(`"${flag}"`).length + text.split(`"-${flag}"`).length > 3;
  text = text.replace(/let AllNew_Parts = \[.*\];/, (line) => `let AllNew_Parts = [${[...line.matchAll(/new NewPart\(\)\.\$new\("([^"]*)", "(?:[^"\\]|\\.)*"\)/g)].filter((m) => asked(m[1]) && !foreign(m[0])).map((m) => `new NewPart().$new("${m[1]}", "")`).join(', ')}];`);
  return text.replace(/let CitySwitches_All = \[.*\];/, 'let CitySwitches_All = [];');
}

export function talk(text) {
  const said = JSON.parse(text);
  said.lines = said.lines.map((l) => Ours.said[l] ?? l);
  return JSON.stringify(said);
}

export const Packed = /^"[A-Za-z0-9+/=\\u]*"$/;

export function textOf(files) {
  const whole = Buffer.concat(files.map((f) => {
    const bytes = readFileSync(f), text = bytes.toString('latin1');
    if (f.endsWith('.br')) return brotliDecompressSync(bytes);
    if (f.endsWith('.gz')) return gunzipSync(bytes);
    return Packed.test(text) ? Buffer.from(JSON.parse(text), 'base64') : bytes;
  }));
  return (whole[0] === 0x1f && whole[1] === 0x8b ? gunzipSync(whole) : whole).toString('latin1');
}
