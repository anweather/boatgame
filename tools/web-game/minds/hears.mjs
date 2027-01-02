// What the people say to what players type first: the sentences of typed.json said one after the other to one of them, by the rules alone, as the page asks them (what was said lately and in this talk goes along), and each with what they did and said. Usage: node tools/web-game/minds/hears.mjs [rar|kas|zer|niloth|widow] [--json]
import { readFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { passes } from './deeds.js';
import { sound } from './moment.js';
import { Scripted } from './scripted.js';
import { steeringOf } from './steering.js';
import { World } from './world.js';

const read = (f) => JSON.parse(readFileSync(new URL(f, import.meta.url), 'utf8'));
export const Typed = read('typed.json');

export function worldOf() {
  const lists = read('people.json');
  return new World({ places: read('places.json'), ...lists, story: read('story.json'), errands: read('errands.json'), matters: read('matters.json'), steering: steeringOf({ rules: readFileSync(new URL('steering/rules.md', import.meta.url), 'utf8'), words: read('steering/words.json') }), sheets: Object.fromEntries(lists.people.map((p) => [p.id, read(`people/${p.id}.json`)])) });
}

export function talked(who, sentences = Typed, world = worldOf(), mind = new Scripted(world)) {
  const person = world.people.get(who), said = [], talk = [];
  return sentences.map((words, count) => {
    talk.push([0, words]);
    const m = sound({ who, why: 'words', words, place: person.place, seen: ['home', 'caps', 'mountain'].filter((k) => k !== person.place), near: person.place === 'home' ? ['mast', 'dock', 'raft', 'sea', 'zer', 'rar'].filter((n) => n !== who) : ['line', 'amber', 'sea'], rows: [], hour: 'day', count, talk: talk.slice(-8), said: said.slice(-40) }, world, 1.8e12), a = passes(mind.thinks(m), m, world);
    if (a.say) said.push(a.say), talk.push([1, a.say]);
    return { words, deed: `${a.deed} ${a.with}`.trim(), say: a.say ?? '' };
  });
}

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  const who = process.argv[2]?.startsWith('--') ? 'rar' : (process.argv[2] ?? 'rar'), all = talked(who);
  console.log(process.argv.includes('--json') ? JSON.stringify(all, null, 1) : all.map((a) => `${a.words}\n    [${a.deed}] ${a.say || '(nothing)'}`).join('\n'));
}
