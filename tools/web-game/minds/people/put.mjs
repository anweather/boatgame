// Puts one person's words together out of the files of this folder: what never changes first (the rules of their tier, then who they are), what is so now after it, and the shape the answer must have with only the deeds and things of this moment in it. Plain functions, no network: the trials and the test read them, and the machine may.
import { readFileSync, readdirSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { Long, Short } from '../deeds.js';
import { wantsMore } from '../typed.js';

const here = dirname(fileURLToPath(import.meta.url)), Apart = ['places.json', 'storyteller.json', 'answer.json', 'words.json'];
export const read = (name) => JSON.parse(readFileSync(join(here, name), 'utf8'));
export const people = () => Object.fromEntries(readdirSync(here).filter((f) => f.endsWith('.json') && !Apart.includes(f)).map((f) => read(f)).map((p) => [p.key, p]));

const told = (text) => text.replace('{short}', Short.told).replace('{long}', Long.told).replace('{sentences}', Long.sentences);
const list = (all) => Object.entries(all).map(([k, why]) => `${k}: ${why}`).join('; ');
const named = (all) => list(Object.fromEntries(Object.entries(all).map(([k, why]) => [read(`${k}.json`).name, why])));
export const Tiers = ['simple', 'crew', 'main'];

export function stays(person, tier = person.tier, words = read('words.json')) {
  const p = person, rules = [...words.all, ...(tier === 'crew' ? words.crew : []), ...(tier === 'main' ? words.main : [])];
  const who = [
    `You are ${p.name}. ${p.is}`, `Your day: ${p.day}`, `Good at: ${p.good}`, `Bad at: ${p.bad}`, `How you talk: ${p.speaks}`,
    `Lines of yours, for the sound of them; make new ones, do not repeat these: ${p.lines.map((l) => `"${l}"`).join(' ')}`,
    `Asked whether you are a machine: "${p.honest}"`, `You like ${named(p.likes)}. You keep away from ${named(p.avoids)}.`, `When you think: ${p.hands}`,
    `What you never talk of: ${p.never.of} What people see instead: ${p.never.see}`,
    ...(tier === 'crew' && p.crew ? [p.crew] : []),
    ...(tier === 'main' && p.main ? [p.main, `Your plans: ${list(p.plan)}`, `How you are with somebody: a stranger: ${p.grows.stranger} Somebody known: ${p.grows.known} Somebody you rely on: ${p.grows.relied} If they wronged you: ${p.grows.gone}`] : []),
  ];
  return [...rules.map(told), ...who].join('\n\n');
}

const Minds = Object.keys(read('answer.json').deeds), Look = ['look', 'point'], Beside = ['look', 'walk to', 'sit by', 'wait by'];
const flat = (all) => [...new Set(all)];

export function can(person, m, places = read('places.json').open) {
  const things = Object.entries(places[m.at].things), own = things.flatMap(([k, t]) => flat([...t.does.filter((d) => Minds.includes(d) && d !== 'come'), ...Look]).map((d) => `${d} ${k}`)), others = [...(m.players ?? ['them']), ...(m.others ?? [])].flatMap((k) => Beside.map((b) => `${b} ${k}`));
  const aboard = m.at !== 'sea' && person.aboard !== 'never' ? ['come aboard', 'stay ashore'] : [], leaves = m.at === 'sea' ? [] : ['walk away'], held = [...(m.holds ? [`give ${m.holds}`] : []), ...(m.offers ? [`take ${m.offers}`] : []), ...(m.swims ? [`haul ${m.swims}`] : [])];
  return ['nothing', 'say', ...leaves, ...others, ...held, ...aboard, ...own].filter((d) => !person.cannot?.includes(d.split(' ')[0]));
}

export function theyCan(person, m, places = read('places.json').open) {
  const own = Object.entries(places[m.at].things).flatMap(([k, t]) => t.does.filter((d) => !['come', 'sail', 'carry'].includes(d)).map((d) => `${d} ${k}`)), sails = m.at === 'sea' ? [] : Object.keys(places).filter((k) => k !== m.at && k !== 'sea').map((k) => `sail to ${k}`);
  return ['say', m.at === 'sea' ? 'look away' : 'walk away', ...[person.key, ...(m.players ?? []), ...(m.others ?? [])].flatMap((k) => (m.at === 'sea' ? ['look', 'sit by'] : Beside).map((b) => `${b} ${k}`)), ...(person.key === 'crab-woman' ? ['hold out both hands'] : []), ...(m.holds ? [`take ${m.holds}`] : []), ...(m.offers ? [`give ${m.offers}`] : []), ...own, ...sails];
}

function longs(person, m, wish) {
  const first = wish.by.find((b) => b.at === m.at), would = first && (first.does === 'sail' ? `sail to ${first.to}` : first.does === 'give' ? 'hold out both hands' : first.does === 'come' ? 'sit raft' : first.does === 'carry' ? `take ${first.with}` : people()[first.with] ? `${first.does} by ${first.with}` : `${first.does} ${first.with}`), is = `What you would like, and do not say: ${wish.what}`;
  if (m.granted) return [is, `They have just done it. Your deed now, "does": ${wish.then}. A few words at most. Later, not yet: ${wish.mark}`];
  if (!m.shown) return [is];
  return [is, `You showed it just now: ${wish.shows}${would && theyCan(person, m).includes(would) ? ` Let "one" be: ${would}.` : ''}`];
}

export function now(person, m) {
  const wish = person.wants[m.wish], tier = m.tier ?? person.tier, lines = [
    `NOW. ${m.where} ${m.hour}`, `Near you: ${m.near}`, `You were: ${m.doing}`,
    tier === 'main' && !m.gone ? null : `You and they: ${m.gone ? `${person.grows.gone} What was done: ${m.gone} Show it by its thing, not in words of blame. What mends it may be one of the ways: ${person.grows.mended}` : person.grows[m.how ?? 'stranger']}`,
    m.did?.length ? `What happened before: ${m.did.join(' ')}` : 'You have not met before.',
    ...(wish && !m.gone ? longs(person, m, wish) : []),
    tier === 'main' && m.plan ? `Today you mean to: ${m.plan}` : null,
    `YOU CAN: ${can(person, m).join(' | ')}`, `THEY CAN: ${theyCan(person, m).join(' | ')}`,
    m.far ? `Of this place you have only heard, in your own words: ${read('places.json').far[m.far].say}` : null,
    ...(m.since ?? []), `They: ${m.they}`,
  ];
  return lines.filter(Boolean).join('\n');
}

export function shape(person, m, tier = m.tier ?? person.tier) {
  const s = structuredClone(read('answer.json').schema);
  s.properties.does.enum = can(person, m);
  s.$defs.way.properties.does.enum = theyCan(person, m);
  if (tier === 'main') {
    s.properties.later = { type: 'string', enum: ['as it was', ...Object.keys(person.plan)] };
    s.required.push('later');
  }
  return s;
}

export const wordsIn = (text) => (text.match(/[\p{L}\p{N}][\p{L}\p{N}'’-]*/gu) ?? []).length;
export const Never = ['as an ai', 'language model', 'how can i help', 'happy to help', 'let me know', 'feel free', 'great question', 'of course', 'absolutely', 'certainly', 'i appreciate', 'thank you so much', 'quest', 'reward', 'level up', 'player', 'npc'];

export function wrong(person, answer, m, bounds = read('answer.json').bounds) {
  const out = [], { ways = {} } = answer, all = [ways.one, ways.two, ways.away], theirs = theyCan(person, m), says = answer.says ?? '';
  if (!can(person, m).includes(answer.does)) out.push(`cannot ${answer.does}`);
  if (answer.does === 'say' && !says) out.push('says nothing');
  if (wordsIn(says) > (wantsMore(/\u00ab(.*)\u00bb/.exec(m.they ?? '')?.[1] ?? '') ? Long : Short).words) out.push('too long');
  if (all.some((w) => !w?.label || !theirs.includes(w.does))) out.push('a way that is not there');
  else {
    if (all.some((w) => wordsIn(w.label) > bounds.way)) out.push('a way too long');
    if ([ways.one, ways.two].every((w) => w.does === 'say')) out.push('no deed among the ways');
    if (!/^(walk|look|sail|sit) /.test(ways.away.does)) out.push('no way out');
  }
  const text = [says, ...all.map((w) => w?.label)].join(' ').toLowerCase();
  for (const n of Never) if (new RegExp(`(^|[^a-z])${n}($|[^a-z])`).test(text)) out.push(`never says "${n}"`);
  return out;
}
