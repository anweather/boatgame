// What home's twenty-four and the first landfall's twelve say on the page, in their own words (the folder `says` of home's in the city compendium, on feature/their-own-words until it is merged): at home and at the landfall every line of theirs that fits a fair day, by its part of the day; on the ship and in the bay those that Talk/there.json picks by how they begin, beside the lines written for that place (those with =). Writes Talk/theirs.json, and Talk/cities.json: what each great city's people say there (its `says.txt`), the lines for a fair day by where words.json keeps such a line, which talk.mjs lays beside it; what is said to somebody who has just come by the lift or out of the dark stands under `came`. Then talk.mjs. Usage: node tools/walk-page/theirs.mjs <a clone that holds the lines>.
import { readFileSync, writeFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), says = join(process.argv[2], 'docs/design/cities/home', 'says');
const Fair = new Set(['any', 'often', 'dry', 'calm', 'day', 'work', 'noon', 'evening', 'night', 'dawn']), Parts = { noon: ['day', 'work', 'noon'], dusk: ['evening'], night: ['night'] }, Most = 9, Fewest = 5;

function read(files) {
  const people = [];
  let one = null;
  for (const row of files.flatMap((f) => readFileSync(join(says, f), 'utf8').split('\n'))) {
    const head = row.match(/^== \d+ (.+)$/), said = row.match(/^([^@:][^:]*): (.+)$/);
    if (head) people.push((one = { name: head[1], hello: [], bye: [], lines: [] }));
    else if (said && one) {
      const tags = said[1].split(' ');
      if (tags[0] === 'hello' || tags[0] === 'bye') one[tags[0]].push(...said[2].split(' | '));
      else one.lines.push({ tags, said: said[2] });
    }
  }
  return people;
}

const plain = (s) => s.replace(/\{(\w+)\}/g, '$1');

function whole(p) {
  const fits = p.lines.filter((l) => l.tags.every((t) => Fair.has(t)) && !l.tags.includes('dawn')), own = {};
  for (const [part, tags] of Object.entries(Parts)) {
    const timed = fits.filter((l) => l.tags.some((t) => tags.includes(t))), any = fits.filter((l) => !l.tags.some((t) => Object.values(Parts).flat().includes(t)));
    own[part] = [...timed, ...any].slice(0, Most).map((l) => plain(l.said));
  }
  return { hello: p.hello.map(plain), bye: plain(p.bye[0] ?? 'Sleep well. The end one creaks.'), ...own };
}

const home = read(['people-1.txt', 'people-2.txt']), near = read(['near.txt']), there = JSON.parse(readFileSync(join(here, 'Talk/there.json'), 'utf8')), out = {}, faults = [];
const all = (people) => Object.fromEntries(people.map((p, i) => [i + 1, whole(p)]));
out['home-village'] = all(home);
out['near-village'] = all(near);
for (const [place, people] of Object.entries(there)) {
  out[place] = Object.fromEntries(Object.entries(people).map(([n, picks]) => {
    const p = home[n - 1], found = (pick) => {
      if (pick.startsWith('=')) return plain(pick.slice(1));
      const l = p.lines.find((o) => o.said.startsWith(pick)) ?? p.hello.filter((h) => h.startsWith(pick)).map((said) => ({ said }))[0];
      if (!l) faults.push(`${place} ${p.name}: nothing begins "${pick}"`);
      return l && plain(l.said);
    }, often = p.lines.filter((l) => l.tags.length === 1 && l.tags[0] === 'often').map((l) => plain(l.said)), part = (k) => {
      const own = [...(picks[k] ?? []), ...picks.all].map(found);
      return [...own, ...often.filter((l) => !own.includes(l)).slice(0, Math.max(0, Fewest - own.length))];
    };
    return [n, { hello: p.hello.map(plain), bye: plain(p.bye[0]), noon: part('noon'), dusk: part('dusk'), ...(picks.night || place === 'evening-door' ? { night: part('night') } : {}) }];
  }));
}
if (faults.length) throw new Error(faults.join('\n'));
writeFileSync(join(here, 'Talk/theirs.json'), `{\n${Object.entries(out).map(([k, v]) => `"${k}": {\n${Object.entries(v).map(([n, o]) => ` "${n}": ${JSON.stringify(o)}`).join(',\n')}\n}`).join(',\n')}\n}\n`);
const lines = new Set(Object.values(out).flatMap((p) => Object.values(p).flatMap((o) => [...o.hello, o.bye, ...o.noon, ...o.dusk, ...(o.night ?? [])])));
console.log(`theirs: ${lines.size} lines, ${Object.entries(out).map(([k, v]) => `${k} ${Object.keys(v).length} people`).join(', ')}`);

const Cities = { bone: 'bone-landing', cap: 'cap-landing', chalk: 'chalk-quarter', cone: 'cone-landing', giant: 'giant-landing', hulks: 'hulk-landing', rookery: 'rookery-landing', salt: 'salt-quarter', stilt: 'stilt-quarter', peak: 'peak', hollow: 'hollow' };
const Came = ['+basket', '+dark'], slotOf = (tags) => (Came.includes(tags[0]) ? 'came' : tags[0].startsWith('+') || tags.some((t) => ['rain', 'wind', 'storm', 'fog', 'calm', 'after', 'night'].includes(t)) ? null : tags[0] === 'hello' ? 'greet' : tags[0] === 'day' || tags[0] === 'noon' ? 'sayNoon' : tags[0] === 'evening' ? 'sayDusk' : tags[0] === 'any' || tags[0] === 'often' ? 'say' : tags[0]);
const cities = Object.fromEntries(Object.entries(Cities).map(([id, key]) => {
  const own = {};
  for (const row of readFileSync(join(process.argv[2], 'docs/design/cities', id, 'says.txt'), 'utf8').split('\n')) {
    const said = row.match(/^([a-z +-]+): (.+)$/), slot = said && slotOf(said[1].split(' '));
    if (slot) (own[slot] ??= []).push(plain(said[2]));
  }
  return [key, own];
}));
writeFileSync(join(here, 'Talk/cities.json'), `${JSON.stringify(cities, null, 1)}\n`);
console.log(`theirs: the cities, ${Object.values(cities).flatMap((c) => Object.values(c).flat()).length} lines`);
