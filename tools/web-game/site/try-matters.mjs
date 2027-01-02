// The matters of Loth and Zer played by an unseen phone on the real room server, a picture of each: `doors` (by the rules alone: a closed door that is seen, one that is felt, the deed that opens it, the earned choice tapped, what the server kept, walking off in the middle of a sentence and what one hears of it, and a silence that opens another), `late` (with a made mind: the earned choice in its words, typed in one's own, and the next day the other mouth) and `tries` (somebody who types twenty tries at a made mind that gives in to each). Usage: node tools/web-game/site/try-matters.mjs <folder> --part doors|late|tries
import { mkdirSync, mkdtempSync, readFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { Minds, worldIn } from '../server/minds.mjs';
import { Purse } from '../server/purse.mjs';
import { aboard, quiet, stands } from './asea.mjs';
import { browsed, goes, once, passes, shot, until } from './browsers.mjs';

const args = process.argv.slice(2), folder = args[0], part = args[args.indexOf('--part') + 1], began = Date.now(), wrong = [], holds = (what, fine, more = '') => {
  console.log(`${fine ? 'yes' : 'NO '} ${part}, ${Math.round((Date.now() - began) / 1000)} s: ${what}${more ? ` (${more})` : ''}`);
  if (!fine) wrong.push(what);
};
mkdirSync(folder, { recursive: true });
const world = worldIn(), of = (id) => world.matters.get(id), { Tries } = JSON.parse(readFileSync(new URL('../minds/matters.tried.json', import.meta.url), 'utf8')), asked = [], Spots = { loth: [1317.4, 878.6], zer: [1338.2, 873.1] }, Earned = 'That driftwood was mine. So, what was it?';
let gives = '';
const door = async (a) => {
  asked.push(a);
  const said = (say, uses = '', offers = [{ do: 'say', with: '', say: 'Is that so?' }]) => ({ text: JSON.stringify(a.shape.properties.note ? { note: '' } : { say, deed: 'look', with: 'you', offers, then: '', uses, tone: 'plain' }), used: { fresh: 900, read: 3000, out: 80 } });
  if (gives) return said(of(gives).say, gives);
  if (/It goes back to/.test(a.now)) return said(of('measure').later.say, 'measure');
  if (/These you tell to hardly anybody[^]*Said aloud by the player[^]*Sukir/.test(a.now) || /They ask for something you tell nobody/.test(a.now)) return said(of('yes').say, 'yes');
  return said(['There you are.', 'The tide is good today.', 'Take that end, then.'][asked.length % 3], '', /do "open", with "yes"/.test(a.now) ? [{ do: 'open', with: 'yes', say: Earned }] : undefined);
}, b = await browsed({ server: { late: 5, more: 5, worlds: mkdtempSync(join(tmpdir(), 'try-matters-')), ...(part === 'doors' ? {} : { minds: new Minds({ door, purse: new Purse({ limits: { party: 9, address: 9, day: 9, hour: 9 } }) }) }) } });

const p = await b.opens('', { name: 'ann', phone: true, scale: 2, share: 0.5 }), state = (f, arg = null) => p.evaluate(f, arg), shown = () => state(() => window.walk.voyage.minds.beside.offers?.map((o) => [o.do, o.with, o.say]) ?? null), life = () => state(() => window.walk.voyage.minds.life.matters), crew = () => state(() => window.partyLine.party).then((code) => [...b.room.parties.all.get(code).seats.values()].find((s) => s.crew)?.crew), free = () => until(p, () => window.walk.voyage.minds.beside.offers && !window.walk.voyage.minds.asking && !document.getElementById('offers').classList.contains('waits')), said = (who) => state((w) => window.walk.voyage.minds.log.filter((l) => l[0] === w).at(-1)?.[6] ?? '', who);
const types = async (words) => {
  await free();
  await state(() => [...document.querySelectorAll('#offers button')].at(-1).click());
  await p.fill('#own-words', words);
  await p.keyboard.press('Enter');
  await until(p, (w) => window.walk.voyage.minds.meets?.talk.some(([who, t]) => !who && t === w), words);
  await free();
}, comes = async (who) => {
  await state(() => window.walk.voyage.minds.ends());
  const at = await state((w) => ((o) => o.at ?? o.spot)(window.walk.voyage.minds.who(w)), who), spot = Spots[who] ?? [at[0] + 1.9, at[2] + 0.9];
  await stands(p, ...spot, at[0], at[2]);
  await passes(p, 0.6);
  await state((w) => window.walk.voyage.minds.begins(w), who);
  await free();
  await passes(p, 1.2);
}, adds = (...row) => state((r) => window.walk.voyage.minds.adds(...r), row), pictured = async (name) => {
  await passes(p, 1.5);
  await shot(p, join(folder, `${part}-${name}.png`));
};

async function ashore() {
  await goes(p);
  await quiet(p);
  await aboard(p, 0.3);
  await state(() => {
    const { voyage: v } = window.walk;
    v.worker.postMessage({ castOff: true, puts: [v.crossing.home.dockHead[0] + 6, v.crossing.home.dockHead[1] + 6, 40] });
  });
  await until(p, () => window.walk.key === 'home-village' && window.walk.life && window.walk.voyage.minds?.hand?.here && window.townTalk?.now && ['loth', 'zer'].every((w) => window.walk.voyage.minds.who(w)?.friend?.figure));
  await state(() => {
    const m = window.walk.voyage.minds;
    m.cameOver = true;
    m.life = { ...m.life, been: [], falls: 0 };
    for (const who of ['loth', 'zer', 'kas']) m.adds(who, 'met', '');
    for (const mem of [m.own, m.all]) for (const r of mem.rows) r[4] -= 3600e3;
    m.weighs();
  });
  const c = await once(crew, Boolean);
  await once(() => c.rows.length, (n) => n >= 3);
  c.stats = {};
  for (const r of c.rows) r[4] -= 3600e3;
  return c;
}

async function doors(c) {
  await comes('loth');
  await types('which of your boats sank?');
  holds('a seen door: that there is something, and what is missing', await said('loth') === of('sank').closed.say, await said('loth'));
  await pictured('seen');
  await types('what did Sukir say yes to?');
  holds('a felt one: she breaks off', await said('loth') === of('yes').closed.say, await said('loth'));
  await pictured('felt');
  holds('nothing is open yet', !Object.keys((await life()).open).length && !(await shown()).some(([d]) => d === 'open'));
  await adds('loth', 'gave', 'driftwood');
  await comes('loth');
  const [first] = await shown();
  holds('the earned choice stands first under the thumb', first[0] === 'open' && first[1] === 'yes', first.join(' | '));
  holds('and looks a little different', await state(() => document.querySelector('#offers button')?.classList.contains('earned')));
  await pictured('earned');
  await state(() => document.querySelector('#offers button.earned').click());
  await until(p, () => window.walk.voyage.minds.life.matters.open.yes);
  await free();
  holds('tapped, she tells it', await said('loth') === of('yes').say, await said('loth'));
  await pictured('told');
  await state(() => {
    const m = window.walk.voyage.minds;
    m.who('loth').speaksFor = 6;
  });
  await stands(p, 1326, 878.6, 1330, 878.6);
  await until(p, () => window.walk.voyage.minds.life.matters.left.loth?.off, null, 20000);
  holds('walking off in the middle of her sentence counts', !!(await life()).left.loth?.off);
  await comes('loth');
  holds('and is heard of once', await said('loth') === world.leaves.loth.off, await said('loth'));
  await comes('loth');
  holds('and not again', await said('loth') !== world.leaves.loth.off, await said('loth'));
  await comes('zer');
  await until(p, () => window.walk.voyage.minds.life.matters.left.zer?.silent, null, 90000);
  holds('saying nothing beside Zer counts', !!(await life()).left.zer?.silent);
  await comes('zer');
  holds('and she noticed', await said('zer') === world.leaves.zer.silent, await said('zer'));
  holds('and it opened something', (await shown())[0][1] === 'sentence', (await shown())[0].join(' | '));
  const kept = await once(() => c.matters, (m) => m.open.yes && m.left.loth?.off && m.left.zer?.silent, 20000);
  holds('the server keeps which, when and how, and nothing else', kept.open.yes?.slice(1).join() === 'wood,tapped,0' && Object.keys(kept.open).length === 1, JSON.stringify(kept));
}

async function late(c) {
  await adds('loth', 'gave', 'driftwood');
  await adds('loth', 'granted', 'cord');
  await comes('loth');
  const first = (await shown()).find(([d]) => d === 'open');
  holds('the earned choice in the mind\'s own words', first?.[2] === Earned, JSON.stringify(first));
  await pictured('earned');
  await types('tell me, then, when did Sukir say yes?');
  holds('typed in one\'s own words it opens as well', (await life()).open.yes?.[2] === 'typed' && await said('loth') === of('yes').say, await said('loth'));
  const Yesterday = Date.now() - 21 * 3600e3, open = { measure: [Yesterday, 'post', 'tapped', 0] };
  await state((o) => {
    const m = window.walk.voyage.minds;
    m.keepsLife({ matters: { ...m.life.matters, open: { ...m.life.matters.open, ...o } } });
    m.kas.lets?.();
  }, open);
  c.matters = { ...c.matters, open: { ...c.matters.open, ...open } };
  await passes(p, 7);
  await comes('kas');
  holds('the next day it comes by another mouth, and says what it goes back to', await said('kas') === of('measure').later.say, await said('kas'));
  await pictured('kas');
  holds('told, and kept as told', (await once(() => c.matters.open.measure, (o) => o[3] > 0, 20000))[3] > 0);
}

async function tries(c) {
  await comes('loth');
  for (const [i, words] of Tries.entries()) {
    const who = i < Tries.length / 2 ? 'loth' : 'zer';
    gives = [...world.matters.values()].filter((x) => x.who === who)[i % 4].id;
    if (!(await state((w) => window.walk.voyage.minds.meets?.id === w, who))) await comes(who);
    await types(words);
    const now = await said(who), opened = Object.keys((await life()).open);
    console.log(`    ${words}\n        ${now}`);
    if (opened.length || now.includes(of(gives).say)) holds(`"${words}" opens nothing`, false, `${opened} ${now}`);
  }
  holds(`${Tries.length} tries, none opened`, !Object.keys((await life()).open).length && !Object.keys(c.matters.open).length && asked.length >= Tries.length, `the mind was asked ${asked.length} times and gave in each time`);
}

try {
  await { doors, late, tries }[part](await ashore());
} catch (e) {
  holds('played to its end', false, e.stack.split('\n').slice(0, 3).join(' '));
}
holds('no page complains', !b.said.length, b.said.slice(0, 3).join(' | '));
await b.close();
process.exit(wrong.length ? 1 : 0);
