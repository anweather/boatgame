// What a talk of ten turns costs, by the table of who thinks how deep (tiers.js) and what is asked ahead: ten moments of one talk with one person are put into the very words a mind would get, letters turned into tokens by the purse's estimate, paid by ../server/prices.json, with what never changes put aside (for the large one an hour) the first time a model is asked and read again after. Nobody is asked anything: how much a model thinks before its line is a guess, said below, and the purse pays what it really was. Usage: node tools/web-game/minds/talk-costs.mjs [--who rar] [--stranger (nothing is remembered of earlier talks; if not said, two notes, a habit and some news go along, and two matters that stand open)] [--late (every large answer needs the middle one too)] [--before <a folder of these files as they were: its own words and depths are counted beside ours>]
import { join, resolve } from 'node:path';
import { pathToFileURL } from 'node:url';
import { priceOf, Purses, tokensOf } from '../server/purse.mjs';
import { lifeOf, withMatters } from './matters.js';

const args = process.argv.slice(2), said = (name, other) => (args.includes(name) ? args[args.indexOf(name) + 1] : other), who = said('--who', 'rar'), Answer = { before: 75, now: 81 }, Note = { fresh: 450, out: 30 }, Thinks = { low: 250, medium: 900 }, Parts = ['thinking', 'written', 'fresh', 'from the store', 'into the store'], Small = ['claude-haiku-5-5', 'claude-sonnet-5-5'], Large = 'claude-opus-5-5', Now = Date.UTC(2027, 0, 1, 12);
const typed = (words) => ({ why: 'words', words }), taps = (say) => ({ why: 'said', chose: { with: '', say } }), Turns = [['comes up', { why: 'spoken', fresh: true }], ['hi', typed('hi')], ['this raft is garbage', typed('this raft is garbage')], ['(taps)', taps('She dropped me twice.')], ['tell me a joke', typed('tell me a joke')], ['haha and then', typed('haha and then what happened')], ['(taps)', taps('Who told you that?')], ['(stays for the verse)', { why: 'happened', what: 'granted', which: 'verse', spoken: true }], ['a long one', typed('ok so I was on the raft right and then the wind just came out of nowhere and we rowed for like an hour')], ['(taps)', taps('I have to go soon.')]];

const Notes = ['They promised to look up at the old amber lantern for you.', 'They laughed at the hen that kept watch, and asked about Niloth.'].map((text, i) => ({ text, at: Now - (i + 1) * 864e5 })), learnt = (nth) => ({ now: Now, ...(args.includes('--stranger') ? {} : { notes: Notes, older: 1, habit: 'short', own: ['knot', 'toe'] }), ...(nth % 2 ? {} : { news: { id: 1, what: 'lantern', place: 'caps', n: 2 } }) });

const Lived = lifeOf(args.includes('--stranger') ? {} : { rows: [[0, 'loth', 'met', '', Now - 9e7], [0, 'zer', 'met', '', Now - 9e7], [0, 'loth', 'gave', 'driftwood', Now - 8e7], [0, 'zer', 'sat', '', Now - 8e7]], been: ['home', 'caps'] });

async function counted(folder, isOurs) {
  const of = (f) => import(pathToFileURL(join(folder, f)).href), [{ worldOf }, { sound }, { now: nowOf, stands }, { Depth, talkOf, tierOf }] = await Promise.all(['hears.mjs', 'moment.js', 'prompt.js', 'tiers.js'].map(of)), world = worldOf(), person = world.people.get(who), talk = [], kept = new Set(), rows = [];
  const pays = (m, tier) => {
    const { model, effort } = Depth[tier], stays = tokensOf(stands(world, who, tier).join('').length), fresh = tokensOf(nowOf(m, world, tier).length), key = `${model} ${stays}`, thinks = Small.includes(model) ? 0 : (Thinks[effort] ?? 0), put = kept.has(key) ? { read: stays } : isOurs && model === Large ? { long: stays } : { kept: stays }, parts = [{ out: thinks }, { out: Answer[isOurs ? 'now' : 'before'] }, { fresh }, { read: put.read ?? 0 }, { ...put, read: 0 }].map((p) => priceOf(model, p));
    kept.add(key);
    return { model, parts, cost: parts.reduce((a, b) => a + b, 0) };
  };
  for (const [name, more] of Turns) {
    const text = more.words ?? more.chose?.say, tells = (p) => sound({ who, place: person.place, seen: ['caps', 'cay', 'mountain'], near: ['mast', 'dock', 'raft', 'sea', 'seat', 'zer', 'niloth'], hour: 'day', rows: [[0, who, 'met', '', Now - 1e6]], today: [['fell in', '', 2, 6], ['lost mast', '', 1, 50]], day: 1, ...p }, world, Now), depth = (m) => tierOf({ base: person.tier, spoken: m.spoken, typed: m.why === 'words', ...(isOurs ? { talk: talkOf(m) } : {}) });
    if (text) talk.push([0, text]);
    const own = Object.assign(tells({ ...more, talk: talk.slice(-8) }), isOurs ? learnt(rows.length) : {}), m = isOurs ? withMatters(own, Lived, world, Now) : own, main = pays(m, depth(m)), isAhead = isOurs && more.chose, next = isOurs ? withMatters(tells({ ...taps('Is that so?'), talk: [...talk, [0, 'Is that so?']].slice(-8) }), Lived, world, Now) : null, ahead = next ? pays(next, depth(next)).cost : 0, spare = isOurs && Depth[depth(m)].thinks && args.includes('--late') ? pays(m, 'middle').cost : 0;
    rows.push({ name, model: main.model, parts: main.parts, cost: isAhead ? 0 : main.cost, ahead, spare });
    talk.push([1, 'A line of some twenty words, as they are wont to say it here, with an end that turns round.']);
  }
  if (isOurs && Depth.note) rows.push({ name: '(turns away: a note of it)', model: Depth.note.model, parts: [0, priceOf(Depth.note.model, { out: Note.out }), priceOf(Depth.note.model, { fresh: Note.fresh }), 0, 0], cost: priceOf(Depth.note.model, Note), ahead: 0, spare: 0 });
  return rows;
}

const cents = (v) => `${(v * 100).toFixed(3)} c`, sum = (rows, k) => rows.reduce((n, r) => n + r[k], 0), shows = (title, rows) => {
  const all = sum(rows, 'cost') + sum(rows, 'ahead') + sum(rows, 'spare');
  console.log(`\n${title}\n\n| Turn | Model | ${Parts.map((p) => p[0].toUpperCase() + p.slice(1)).join(' | ')} | Together | The next one, ahead | The middle one, if late |\n|---|---|---|---|---|---|---|---|---|---|`);
  for (const r of rows) console.log(`| ${r.name} | ${r.model.slice(7)} | ${r.cost ? r.parts.map((v) => (v * 100).toFixed(2)).join(' | ') : '- | - | - | - | -'} | ${r.cost ? cents(r.cost) : 'had ahead'} | ${cents(r.ahead)} | ${r.spare ? cents(r.spare) : ''} |`);
  const by = Parts.map((_, i) => rows.reduce((n, r) => n + (r.cost ? r.parts[i] : 0), 0));
  console.log(`\nBy part: ${Parts.map((p, i) => `${p} ${cents(by[i])}`).join(', ')}.\nTen turns: ${cents(all)}. In a day's ${Purses.day} dollars ${Math.floor(Purses.day / all)} such talks, in a party's ${Purses.party} ${Math.floor(Purses.party / all)}.`);
  return all;
};
console.log(`${who}; an answer ${Answer.now} tokens (${Answer.before} before); thought before it, guessed: ${Object.entries(Thinks).map(([k, v]) => `${k} ${v}`).join(', ')}.`);
if (said('--before')) shows('Before', await counted(resolve(said('--before')), false));
shows('Now', await counted(import.meta.dirname, true));
