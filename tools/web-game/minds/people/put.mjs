// Puts one person's words together out of the files of this folder: what never changes first (the rules of their tier, then who they are), what is so now after it, and the shape the answer must have with only the deeds and things of this moment in it. Plain functions, no network: the trials and the test read them, and the machine may.
import { readFileSync, readdirSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), Apart = ['places.json', 'storyteller.json', 'answer.json', 'words.json'];
export const read = (name) => JSON.parse(readFileSync(join(here, name), 'utf8'));
export const people = () => Object.fromEntries(readdirSync(here).filter((f) => f.endsWith('.json') && !Apart.includes(f)).map((f) => read(f)).map((p) => [p.key, p]));

const list = (all) => Object.entries(all).map(([k, why]) => `${k}: ${why}`).join('; ');
export const Tiers = ['simple', 'crew', 'main'];

export function stays(person, tier = person.tier, words = read('words.json')) {
  const p = person, rules = [...words.all, ...(tier === 'crew' ? words.crew : []), ...(tier === 'main' ? words.main : [])];
  const who = [
    `You are ${p.name}. ${p.is}`, `Your day: ${p.day}`, `Good at: ${p.good}`, `Bad at: ${p.bad}`, `How you talk: ${p.speaks}`,
    `Lines of yours, for the sound of them; make new ones, do not repeat these: ${p.lines.map((l) => `"${l}"`).join(' ')}`,
    `You like ${list(p.likes)}. You keep away from ${list(p.avoids)}.`, `When you think: ${p.hands}`,
    `What you never talk of: ${p.never.of} What people see instead: ${p.never.see}`,
    ...(tier === 'crew' && p.crew ? [p.crew] : []),
    ...(tier === 'main' && p.main ? [p.main, `Your plans: ${list(p.plan)}`, `How you are with somebody: a stranger: ${p.grows.stranger} Somebody known: ${p.grows.known} Somebody you rely on: ${p.grows.relied} If they wronged you: ${p.grows.gone}`] : []),
  ];
  return [...rules, ...who].join('\n\n');
}

export function now(person, m) {
  const wish = person.wants[m.wish], tier = m.tier ?? person.tier, lines = [
    `NOW. ${m.where} ${m.hour}`, `Near you: ${m.near}`, `You were: ${m.doing}`,
    tier === 'main' ? null : `You and they: ${person.grows[m.gone ? 'gone' : m.how ?? 'stranger']}`,
    m.did?.length ? `What happened before: ${m.did.join(' ')}` : 'You have not met before.',
    wish ? `What you would like, and do not say: ${wish.what} How it shows: ${wish.shows}${m.shown ? ' You have shown it already.' : ''}` : null,
    tier === 'main' && m.plan ? `Today you mean to: ${m.plan}` : null,
    `Deeds: ${m.does.join(', ')}. With: ${m.with.join(', ')}. Theirs in "ways": ${m.theirs.join(', ')}.`,
    `They: ${m.they}`,
  ];
  return lines.filter(Boolean).join('\n');
}

export function shape(m, tier, plan = {}) {
  const s = structuredClone(read('answer.json').schema), way = s.$defs.way.properties;
  s.properties.does.enum = [...m.does];
  s.properties.with.enum = [...m.with];
  way.does.enum = [...m.theirs];
  way.with.enum = [...m.with];
  if (tier === 'main') {
    s.properties.later = { type: 'string', enum: ['as it was', ...Object.keys(plan)] };
    s.required.push('later');
  }
  return s;
}

export const wordsIn = (text) => (text.match(/[\p{L}\p{N}][\p{L}\p{N}'’-]*/gu) ?? []).length;
export const Never = ['as an ai', 'language model', 'how can i help', 'happy to help', 'let me know', 'feel free', 'great question', 'of course!', 'absolutely', 'certainly', 'i appreciate', 'thank you so much', 'quest', 'reward', 'level up', 'player', 'npc'];
const Deeds = ['walk', 'look', 'point', 'take', 'give', 'haul', 'row', 'sit', 'wait', 'come', 'sail', 'hang', 'carry'];

export function wrong(answer, m, bounds = read('answer.json').bounds) {
  const out = [], { ways = {} } = answer, all = [ways.one, ways.two, ways.away];
  if (!m.does.includes(answer.does)) out.push(`cannot ${answer.does}`);
  if (!m.with.includes(answer.with)) out.push(`no ${answer.with} here`);
  if (answer.does === 'say' && !answer.says) out.push('says nothing');
  if (wordsIn(answer.says ?? '') > bounds.line) out.push('too long');
  if ((answer.says ?? '').split(/[.!?]+(?:\s|$)/).filter((s) => s.trim()).length > bounds.sentences + 1) out.push('too many sentences');
  if (all.some((w) => !w || !m.theirs.includes(w.does) || !m.with.includes(w.with) || !w.words)) out.push('a way that is not there');
  else if (all.some((w) => wordsIn(w.words) > bounds.way)) out.push('a way too long');
  if (![ways.one, ways.two].some((w) => w && Deeds.includes(w.does))) out.push('no deed among the ways');
  const text = [answer.says, ...all.map((w) => w?.words)].join(' ').toLowerCase();
  for (const n of Never) if (new RegExp(`(^|[^a-z])${n.replace(/[!]/g, '')}($|[^a-z])`).test(text)) out.push(`never says "${n}"`);
  return out;
}
