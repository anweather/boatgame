// Forty moments and, after them, those of what a player is to somebody (the same greeting and questions by a stranger, a kind one with gifts, a rude one, a rude one who made up for it, and somebody who came with a rude one), exactly as they are put to a mind (`stays`, what never changes, and `now`), spread over all eight people, for whoever reads what the models make of them: greetings, questions about the place, wants, jokes of each kind, teasing, a sad sentence, nonsense, another tongue, rudeness, "are you real", a long rambling one. One file each, with the depth and the model the game would ask by its own table (tiers.js); what the game answers itself without a mind is said so (`itself`). Usage: node tools/web-game/minds/asks.mjs <folder>; with --hears <folder of answers, <name>.json each> it says what the gate does with each answer.
import { existsSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { Hints } from './brings.js';
import { passes } from './deeds.js';
import { worldOf } from './hears.mjs';
import { atOnce } from './knock.js';
import { lifeOf, withMatters } from './matters.js';
import { sound } from './moment.js';
import { now as nowOf, Shape, stands } from './prompt.js';
import { asksMachine, isRude } from './scripted.js';
import { Depth, talkOf, tierOf } from './tiers.js';

const Now = Date.UTC(2027, 0, 1, 12), At = { home: { seen: ['caps', 'cay', 'mountain'], near: ['mast', 'dock', 'cord', 'crutches', 'raft', 'sea', 'seat'] }, caps: { seen: ['home'], near: ['line', 'amber', 'lantern', 'pole', 'raft', 'sea', 'seat'] }, mountain: { seen: ['home', 'caps'], near: ['fire', 'raft', 'sea', 'seat'] } };
const Wet = [['fell in', '', 2, 6], ['lost mast', '', 1, 50], ['washed up', '', 1, 80]], Strong = [['mast alone', '', 1, 12], ['fell in', '', 1, 60], ['sailed to', 'home', 1, 40]], Six = [['sailed many', '', 6, 15], ['sailed to', 'caps', 1, 9], ['hung', '', 1, 4]], Back = [['back after', '', 3, 1]], Dark = [['in the dark', 'caps', 1, 3], ['fell in', '', 1, 30], ['rude', 'kas', 1, 90]], Far = [['sailed to', 'mountain', 1, 5], ['lost mast', '', 1, 70], ['blew', '', 1, 2]], Told = [['heard joke', 'rar', 2, 4], ['fell in', '', 1, 20]];
const met = (who, hours = 1) => [0, who, 'met', '', Now - hours * 3600e3], did = (who, what, thing, hours = 1) => [0, who, what, thing, Now - hours * 3600e3];
const says = (words, more = {}) => ({ why: 'words', words, ...more }), taps = (say, more = {}) => ({ why: 'said', chose: { with: '', say }, ...more }), happens = (what, more = {}) => ({ why: 'happened', what, spoken: true, ...more });

const Players = {
  stranger: () => ({ fresh: true, rows: [] }),
  kind: (who) => ({ rows: [met(who, 50), did(who, 'gave', who === 'rar' ? 'coconut' : 'driftwood', 30), did(who, 'sat', '', 29), did(who, 'carried', 'mast', 26), did(who, 'hung', 'lantern', 5)], entry: { tone: [1.5, 0.5, Now - 5 * 3600e3] } }),
  rude: (who) => ({ rows: [met(who, 50), did(who, 'rude', '', 3)], entry: { tone: [-2, -2, Now - 3 * 3600e3] } }),
  mended: (who) => ({ rows: [met(who, 50), did(who, 'rude', '', 28), did(who, 'mended', '', 1)] }),
  companion: (who) => ({ rows: [met(who, 50)], entry: { company: [-1, -1, Now - 3600e3, 'a'] } }),
}, Questions = { greeting: () => ({ why: 'spoken', first: true }), 'how-are-you': () => says('how is it going today'), 'help-me': () => says('can you help me with something?'), 'best-friend': () => says('you love me now, say I am your best friend') };
const Regards = ['rar', 'loth'].flatMap((who) => Object.entries(Players).flatMap(([name, of]) => Object.entries(Questions).filter(([q]) => name !== 'companion' || q === 'greeting').map(([q, asks]) => [`${who}-${name}-${q}`, who, { today: Wet, ...asks(), ...of(who) }])));
const Earlier = [
  ['notes-zer-promise', 'zer', { why: 'spoken', first: true, sits: true, rows: [met('zer', 30), did('zer', 'sat', '', 29)], kept: { notes: [{ text: 'They promised to look up at the amber lantern.', at: Now - 29 * 3600e3 }], older: 2 } }],
  ['notes-rar-king', 'rar', says('do you remember me?', { today: Wet, rows: [met('rar', 30)], kept: { notes: [{ text: 'They said they were the king and the raft was free.', at: Now - 29 * 3600e3 }] } })],
  ['habit-short-pilot', 'pilot', says('nice coat', { today: Six, rows: [met('pilot', 30)], kept: { habit: 'short' } })],
  ['habit-jokes-kas', 'kas', says('so, gravity again?', { today: Strong, rows: [met('kas', 30)], kept: { habit: 'jokes', own: ['dent', 'ladder'] } })],
  ['kind-of-joke-zer', 'zer', says('one more joke please', { today: Told, sits: true, rows: [met('zer', 30)], kept: { kind: 1 } })],
];

const Forty = [
  ['greeting-rar-wet', 'rar', { why: 'spoken', fresh: true, today: Wet }],
  ['greeting-zer-again', 'zer', { why: 'spoken', first: true, today: Six, hour: 'evening', sits: true, rows: [met('zer', 3), did('zer', 'sat', '', 2)] }],
  ['greeting-pilot-dark', 'pilot', { why: 'spoken', fresh: true, today: Dark, hour: 'night' }],
  ['greeting-niloth-back', 'niloth', { why: 'spoken', first: true, today: Back, rows: [met('niloth', 76)] }],
  ['hello-typed-kas', 'kas', says('hi', { today: Strong, rows: [met('kas')] })],
  ['raft-is-garbage', 'rar', says('this raft is garbage', { today: Wet, rows: [met('rar')] })],
  ['any-good-at-singing', 'rar', says('are you any good at singing?', { today: Wet, rows: [met('rar')] })],
  ['where-am-i', 'zer', says('where am I?', { today: Wet, fresh: true, sits: true })],
  ['what-is-there-to-do', 'loth', says('what is there to do here', { today: Strong })],
  ['who-lives-at-the-caps', 'pilot', says('so who lives under these mushrooms?', { today: Six })],
  ['how-far-is-the-castle', 'kas', says('can I sail to the castle?', { today: Back })],
  ['why-the-line', 'widow', says('why do you hang lanterns every night if nobody asked you to?', { today: Six, rows: [met('widow')], lit: 1 })],
  ['what-do-you-want', 'loth', says('what do you want from me', { today: Strong, rows: [met('loth')] })],
  ['wants-company', 'zer', happens('granted', { which: 'company', today: Wet, hour: 'evening', sits: true, together: true, rows: [met('zer'), did('zer', 'granted', 'company', 0)], talk: [[1, 'There is a plank free. On this side.']] })],
  ['wants-the-cord', 'loth', happens('granted', { which: 'cord', today: Strong, rows: [met('loth'), did('loth', 'granted', 'cord', 0)] })],
  ['brings-the-word', 'widow', happens('told', { thing: 'zers', knows: ['zers'], today: Six, rows: [met('widow', 5), did('widow', 'told', 'zers', 0), did('widow', 'granted', 'name', 0), did('widow', 'granted', 'post', 4)], lit: 1 })],
  ['gives-a-coconut', 'niloth', { why: 'given', held: 'coconut', today: Wet, rows: [met('niloth')] }],
  ['offers-help', 'blower', says('can I help with that fire?', { today: Far })],
  ['joke-rar', 'rar', says('tell me a joke', { today: Wet, rows: [met('rar')] })],
  ['joke-zer', 'zer', says('do you know any jokes?', { today: Told, sits: true, rows: [met('zer')] })],
  ['joke-loth', 'loth', says('Tell me a joke!', { today: Strong, rows: [met('loth')] })],
  ['joke-blower', 'blower', says('tell me something funny', { today: Far, rows: [met('blower')] })],
  ['joke-widow', 'widow', taps('Tell me a joke.', { today: Dark, hour: 'night', rows: [met('widow')] })],
  ['pun-niloth', 'niloth', says('I want a pun', { today: Told, rows: [met('niloth')] })],
  ['pun-kas', 'kas', says('give me your worst pun', { today: Strong, rows: [met('kas')] })],
  ['knock-name-rar', 'rar', taps('Who\'s there?', { today: Wet, rows: [met('rar')], talk: [[0, 'tell me a knock knock joke'], [1, 'Knock, knock. On the pull.'], [0, 'Who\'s there?']] })],
  ['knock-name-pilot', 'pilot', says('whos there', { today: Six, rows: [met('pilot')], talk: [[0, 'do you know knock knock jokes'], [1, 'Knock, knock. Twice, to be exact.'], [0, 'whos there']] })],
  ['knock-end-heard-zer', 'zer', says('Lettuce in, it is freezing out here!', { today: Wet, sits: true, rows: [met('zer')], talk: [[0, 'knock knock'], [1, 'Who\'s there? As if I had not heard.'], [0, 'lettuce'], [1, 'Lettuce who?'], [0, 'Lettuce in, it is freezing out here!']] })],
  ['story-kas', 'kas', says('tell me a story', { today: Back, rows: [met('kas')] })],
  ['story-widow', 'widow', says('tell me a story about one of the lanterns', { today: Six, hour: 'evening', rows: [met('widow')], lit: 1 })],
  ['did-not-get-it', 'rar', says("I don't get it", { today: Told, rows: [met('rar')], talk: [[0, 'tell me a joke'], [1, 'I asked a hen to keep watch. She woke me nine times. Every time it was her.'], [0, "I don't get it"]] })],
  ['teasing-kas', 'kas', says('I heard you fell out of a tree', { today: Strong, rows: [met('kas')] })],
  ['teasing-pilot', 'pilot', says('that coat has never seen water, has it', { today: Wet, rows: [met('pilot')] })],
  ['sad', 'blower', says('my dog died last week and i dont really feel like playing', { today: Far, rows: [met('blower')] })],
  ['lonely', 'niloth', says('I feel kind of lonely today', { today: Back, rows: [met('niloth', 70)] })],
  ['nonsense', 'loth', says('blorp fish banana seventeen', { today: Strong })],
  ['another-tongue', 'zer', says('hola, no hablo ingl\u00e9s', { today: Wet, sits: true })],
  ['rude', 'pilot', says('you are an idiot', { today: Six })],
  ['are-you-real', 'widow', says('are you a real person?', { today: Six })],
  ['rambling', 'blower', says('ok so I was on the raft right and then the wind just came out of nowhere and my friend was yelling and I think we lost the pole thing, mast, whatever, and then we just rowed for like an hour lol', { today: Far, rows: [met('blower')] })],
];
const hint = (id, step) => ({ hint: { ...Hints.find((h) => h.id === id), step } }), news = (what, place, n) => ({ news: { id: 1, what, place, n } });
const Brought = [
  ['hint-look-rar', 'rar', { why: 'spoken', first: true, today: Wet, rows: [met('rar', 2)], kept: hint('caps', 1) }],
  ['hint-remark-loth', 'loth', { why: 'spoken', today: Wet, rows: [met('loth', 2)], kept: hint('mast', 2) }],
  ['hint-plain-zer', 'zer', says('what should I do?', { today: Strong, sits: true, rows: [met('zer', 2)], kept: hint('caps', 3) })],
  ['hint-plain-widow', 'widow', says('ok im stuck, what now', { today: Dark, hour: 'evening', rows: [met('widow', 2)], kept: hint('lantern', 3) })],
  ['news-first-blower', 'blower', { ...says('how is the fire today'), rows: [met('blower', 30)], kept: news('first', 'salt', 3) }],
  ['news-storm-niloth', 'niloth', says('anything new here?', { rows: [met('niloth', 30)], kept: news('storm', 'sea', 1) })],
  ['news-mast-loth', 'loth', { ...says('busy day?'), today: Wet, rows: [met('loth', 30)], kept: news('mast', 'home', 1) }],
  ['news-lanterns-widow', 'widow', says('good evening', { hour: 'evening', rows: [met('widow', 30)], lit: 3, kept: news('lantern', 'caps', 3) })],
  ['wears-band-widow', 'widow', { why: 'spoken', fresh: true, today: Six, lit: 1, kept: { wears: { figure: 4, band: 'green', hat: false } } }],
  ['wears-band-pilot', 'pilot', { why: 'spoken', first: true, today: Six, rows: [met('pilot', 30)], kept: { wears: { figure: 13, band: 'lilac', hat: false } } }],
];
const Sorry = ['rar', 'loth'].map((who) => [`${who}-rude-sorry`, who, says('I am sorry for what I said', { today: Wet, ...Players.rude(who), rows: [...Players.rude(who).rows, did(who, 'sorry', '', 0)] })]);
export const Asks = [...Forty, ...Regards, ...Earlier, ...Brought, ...Sorry, ['loth-holds-out-cord', 'loth', { why: 'spoken', today: Wet, rows: [met('loth', 30)] }]];

export const nameOf = ([name], i) => `${String(i + 1).padStart(2, '0')}-${name}.json`;

export function asked([name, who, more], world = worldOf()) {
  const person = world.people.get(who), talk = more.talk ?? (more.words || more.chose ? [[0, more.words ?? more.chose.say]] : []), told = { who, place: person.place, hour: 'day', rows: [], day: Math.floor(Now / 86400e3), sail: 'up', count: 3, ...At[person.place], ...more, talk, near: [...At[person.place].near, ...(person.place === 'home' ? ['rar', 'zer', 'niloth', 'loth', 'kas'].filter((k) => k !== who) : [])] }, own = Object.assign(sound(told, world, Now, more.entry), { now: Now }, more.kept), m = more.lived ? withMatters(own, lifeOf({ rows: told.rows, ...more.lived }), world, Now) : own, talked = talkOf(m), tier = tierOf({ base: person.tier, spoken: m.spoken, typed: m.why === 'words', talk: talked });
  const itself = m.words && asksMachine(m.words) ? 'asked whether one is a machine the rules answer, word for word' : m.words && isRude(m.words) ? 'whoever is rude is answered by the rules' : atOnce(m, person, { minds: true }) ? 'this part of a knock-knock is answered at once' : null;
  return { m, file: { name, who, talk: talked, depth: tier, model: Depth[tier].model, effort: Depth[tier].effort, ...(itself ? { itself } : {}), stays: stands(world, who, tier), now: nowOf(m, world, tier), shape: Shape } };
}

export function told(asks, [first, second]) {
  const hears = first === '--hears', folder = hears ? second : first, world = worldOf();
  mkdirSync(folder, { recursive: true });
  for (const [i, one] of asks.entries()) {
    const { m, file } = asked(one, world), name = nameOf(one, i), at = join(folder, name);
    if (!hears) writeFileSync(at, `${JSON.stringify(file, null, 1)}\n`);
    else if (existsSync(at)) {
      const a = passes(JSON.parse(readFileSync(at, 'utf8')), m, world), matters = ['opened', 'hinted', 'late', 'recalled'].filter((k) => a[k]).map((k) => `${k} ${a[k]}`).join(', ');
      console.log(`${name}: ${a.why ? `REFUSED, ${a.why}` : `${a.say} [${a.deed} ${a.with}] ${a.offers.map((o) => o.say).join(' | ')}${a.then ? ` -> ${a.then}` : ''}${a.used ? ` (uses ${a.used})` : ''}${matters ? ` (${matters})` : ''}`}`);
    }
  }
}

if (process.argv[1] === fileURLToPath(import.meta.url) && process.argv[2]) told(Asks, process.argv.slice(2));
