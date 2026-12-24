#!/usr/bin/env node
// The reading page of what the people of the three new cities say in the game: `node tools/words/cities-speak.mjs` writes docs/design/studies/the-cities-speak/book.html from the compendium's own text (docs/design/cities/<id>/says/ and says.txt), by city and person, each line with when it is said; a line that stood on the city's web page is plain, one written since is marked, so that the user can strike it.
import { existsSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { peopleIn } from '../work/voices.mjs';

const root = join(dirname(fileURLToPath(import.meta.url)), '../..'), cities = join(root, 'docs/design/cities'), out = join(root, 'docs/design/studies/the-cities-speak');
const read = (p) => readFileSync(join(root, p), 'utf8');
const strings = (o) => (typeof o === 'string' ? [o] : o && typeof o === 'object' ? Object.values(o).flatMap(strings) : []);
const page = JSON.parse(read('tools/walk-page/Talk/words.json'));

export const books = [
  { id: 'peak', title: 'The city above the clouds', says: 'peak/says/hanging.txt', from: ['peak-hanging', 'peak'], lead: 'Thirty-two people of the hanging side. A hand is held out at ten edges before anybody speaks.' },
  { id: 'hollow', title: 'The city in the cave', says: 'hollow/says/town.txt', from: ['hollow'], lead: 'They speak low, and ask for your light. No day comes in: they live by the drip and by the one beam.' },
];

const kinds = { '': 'Anybody', herder: 'A herder', 'gossip-round': 'Semma, who knows it first', 'gossip-long': 'Ilu, who knows it better', child: 'A child', elder: 'An old one', deepling: 'One born in the deep', grower: 'A grower of houses', keeper: 'One who carries air down', father: 'A father', small: 'The smallest' };
const acts = { Points: 'points', Shrugs: 'lifts the shoulders', Hears: 'listens', Lights: 'throws both arms up', Heart: 'a hand on the breastbone', Over: 'turns upside down', Leans: 'leans back on the water', Darts: 'darts off and back', Shakes: 'shakes out a cloth', 'DeepFolk.Bell': 'holds out a bell of air', 'DeepFolk.Still': 'hangs quite still' };
const feels = { Calm: 'calm', Glad: 'glad, the skin lights', Afraid: 'afraid, the skin goes pale', Angry: 'angry, the skin goes dark', Joke: 'a joke, lights hop up it' }, hours = { Day: 'by day', Dusk: 'at dusk', Storm: 'in a storm' };

export function hands() {
  const code = read('unity/Assets/Boat/Scripts/City/Game/Deep/DeepHands.cs'), all = [...code.matchAll(/new\((Everybody|"[\w-]+"), ([\w.]+), DeepFeeling\.(\w+), "([^"]+)"(?:, When\.(\w+))?/g)].map(([, who, act, feel, means, at]) => ({ who: who === 'Everybody' ? '' : who.slice(1, -1), act: acts[act], feel: feels[feel], means, at: hours[at] }));
  const by = Object.entries(kinds).map(([kind, name]) => `<article><h3>${name}</h3><ul>${all.filter((s) => s.who === kind).map((s) => `<li class=new>${h(s.means)} <i>${[s.act, s.feel, s.at].filter(Boolean).join('; ')}</i></li>`).join('\n')}</ul></article>`).join('');
  return { count: all.length, body: `<h2 id=deep>The city under the sea</h2><p class=lead>Nobody speaks here, and no words are shown. A raised hand is half of their own greeting: they answer with the whole of it, both hands open, and go on in signs while yours stays up. Each line below is only what the sign means; the small words are what one sees.</p>${by}` };
}

const words = { dawn: 'before light', work: 'at work', noon: 'noon', evening: 'evening', night: 'night', day: 'by day', wind: 'wind rising', storm: 'storm', fog: 'fog', rain: 'rain', calm: 'no wind', after: 'after a storm', hello: 'when you come', bye: 'as you go', often: 'often', old: 'the old', child: 'a child', any: '' };
const came = { basket: 'you came up by the basket', lip: 'you stood on the Lip', fell: 'you fell off', rode: 'you sat out a storm', afloat: 'your ship is afloat', dark: 'you came through the dark', gate: 'you found the water gate', shout: 'you shouted in the Shout' };
const when = (tags) => tags.split(' ').map((t) => (t.startsWith('+') ? came[t.slice(1)] ?? t.slice(1) : words[t] ?? t)).filter(Boolean).join(', ');
const h = (s) => s.replace(/&/g, '&amp;').replace(/</g, '&lt;');
const order = ['hello', 'dawn', 'day', 'work', 'noon', 'evening', 'night', 'any'], rank = (l) => { const i = order.indexOf(l.slice(0, l.indexOf(':')).split(' ')[0]); return l.startsWith('bye') ? 99 : i < 0 ? 50 : i; };

function lines(all, known) {
  return `<ul>${[...all].sort((a, b) => rank(a) - rank(b)).map((l) => {
    const at = l.indexOf(':'), said = l.slice(at + 1).trim().replace(/\{(\w+)\}/g, '$1'), of = when(l.slice(0, at));
    return `<li${known.has(said) ? '' : ' class=new'}>${h(said)}${of ? ` <i>${h(of)}</i>` : ''}</li>`;
  }).join('\n')}</ul>`;
}

export function book() {
  let body = '', count = 0, fresh = 0;
  for (const b of books) {
    if (!existsSync(join(cities, b.says))) continue;
    const people = peopleIn(readFileSync(join(cities, b.says), 'utf8')), saysFile = join(cities, b.id, 'says.txt');
    const all = existsSync(saysFile) ? readFileSync(saysFile, 'utf8').split('\n').filter((l) => l.trim()) : [];
    const known = new Set([...b.from.flatMap((k) => strings(page[k])), ...strings(JSON.parse(readFileSync(join(cities, b.id, 'voice.json'), 'utf8'))), ...all.map((l) => l.slice(l.indexOf(':') + 1).trim())]);
    body += `<h2 id=${b.id}>${b.title}</h2><p class=lead>${b.lead}</p>`;
    for (const p of people) body += `<article><h3>${p.name}</h3><p class=who>${h(p.page.who ?? '')}</p>${lines(p.lines, known)}</article>`;
    if (all.length) body += `<article class=wide><h3>Anybody</h3><p class=who>Said by whoever comes to it first, and by nobody else that evening.</p>${lines(all, known)}</article>`;
    for (const l of people.flatMap((p) => p.lines)) {
      count++;
      if (!known.has(l.slice(l.indexOf(':') + 1).trim())) fresh++;
    }
    count += all.length;
  }
  const signs = hands();
  body += signs.body;
  count += signs.count;
  fresh += signs.count;
  const html = `<!doctype html><html lang=en><meta charset=utf-8><meta name=viewport content="width=device-width"><title>What the three cities say</title>
<style>body{font:17px/1.5 Georgia,serif;background:#f6f3ec;color:#2b2925;margin:0 auto;max-width:72rem;padding:1.5rem}h1{font-size:2rem;margin:.2em 0}h2{margin:2.2em 0 .2em;border-top:1px solid #cfc7b6;padding-top:1em}article{break-inside:avoid;margin:0 0 1.6em}h3{margin:0}.who{margin:.1em 0 .5em;color:#6b6456;font-size:.92em}ul{margin:0;padding:0;list-style:none}li{margin:.28em 0;padding-left:.8em;border-left:3px solid transparent}li.new{border-left-color:#4a6fa5}i{color:#7d7565;font-size:.82em;margin-left:.35em}.lead{max-width:46rem}@media(min-width:60rem){main{columns:2;column-gap:3rem}h2,.lead{column-span:all}}</style>
<h1>What the three cities say</h1><p class=lead>Every line somebody can say to you in the game, by city and person; the small words tell when. A <span style="border-left:3px solid #4a6fa5;padding-left:.5em">blue edge</span> marks a line written since the web pages: a draft for you to strike or keep. The others are the pages' own, word for word.</p><main>${body}</main></html>\n`;
  return { html, count, fresh };
}

if (process.argv[1] && process.argv[1].endsWith('cities-speak.mjs')) {
  const { html, count, fresh } = book();
  mkdirSync(out, { recursive: true });
  writeFileSync(join(out, 'book.html'), html);
  console.log(`docs/design/studies/the-cities-speak/book.html: ${count} lines, ${fresh} of them new`);
}
