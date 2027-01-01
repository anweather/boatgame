// What one evening with the game's own people costs, alone and for two, by tier: every moment of an evening really played by the rules (try-minds.mjs --part evening keeps them in moments.json) is put into the very words a mind would get (prompt.js), its letters turned into tokens by the purse's estimate, and paid by the price list (../server/prices.json), with what never changes read again when the same words were sent to the same model within five minutes and put aside anew when not. An answer is taken as long as the trials' were. Nobody is asked anything and no key is needed. Usage: node tools/web-game/minds/evening-costs.mjs <moments.json> [--answer 57]
import { readFileSync } from 'node:fs';
import { worldIn } from '../server/minds.mjs';
import { PerToken, priceOf, Prices, tokensOf } from '../server/purse.mjs';
import { sound } from './moment.js';
import { now as nowOf, stands } from './prompt.js';
import { asksMachine, isRude } from './scripted.js';
import { Depth, Storyteller, thinksNow, tierOf } from './tiers.js';

const args = process.argv.slice(2), Answer = args.includes('--answer') ? Number(args[args.indexOf('--answer') + 1]) : 57, Kept = 300, world = worldIn(), all = JSON.parse(readFileSync(args[0], 'utf8')), minutes = (all.at(-1).at - all[0].at) / 60;
const cents = (v) => `${(v * 100).toFixed(v < 0.001 ? 3 : 2)} cents`, day = priceOf(Storyteller.model, { fresh: 3000, out: 1500 });

export function played(moments, tierFor) {
  const last = new Map(), sums = { cost: 0, thoughts: 0, fresh: 0, read: 0, kept: 0, by: {} };
  let idleAt = -99;
  for (const { at, told } of moments) {
    const m = sound(told, world, Date.now());
    if (!m || (m.why === 'words' && (asksMachine(m.words) || isRude(m.words)))) continue;
    const person = world.people.get(m.who), tier = tierFor(person, m), { model } = Depth[tier];
    if (!model || !thinksNow(tier, { why: m.why, spoken: m.spoken, since: m.why === 'idle' ? at - idleAt : Infinity })) continue;
    if (m.why === 'idle') idleAt = at;
    let read = 0, kept = 0;
    for (const text of stands(world, m.who, tier)) {
      const key = `${model} ${text}`, n = tokensOf(text.length);
      at - (last.get(key) ?? -1e9) < Kept ? (read += n) : (kept += n);
      last.set(key, at);
    }
    const fresh = tokensOf(nowOf(m, world, tier).length), cost = priceOf(model, { fresh, read, kept, out: Answer });
    Object.assign(sums, { cost: sums.cost + cost, thoughts: sums.thoughts + 1, fresh: sums.fresh + fresh, read: sums.read + read, kept: sums.kept + kept });
    sums.by[m.who] = (sums.by[m.who] ?? 0) + cost;
  }
  return sums;
}

const own = (person, m) => tierOf({ base: person.tier, spoken: m.spoken, aboard: m.comes || m.afloat }), Ways = {
  'the rules alone, as today': () => 'scripted',
  'everybody a simple mind': (person, m) => (['spoken', 'said', 'words', 'given'].includes(m.why) || m.spoken ? 'simple' : 'scripted'),
  'Rar as crew, the others simple': (person, m) => (person.crew ? 'crew' : own({ ...person, tier: 'simple' }, m)),
  'as written: Zer and Loth main, Rar crew': own,
  'everybody main': () => 'main',
};
const two = [...all, ...all.filter(({ told: t }) => !['idle'].includes(t.why) && !(t.why === 'happened' && ['nears', 'no sail'].includes(t.what))).map((x) => ({ ...x, at: x.at + 25 }))].sort((a, b) => a.at - b.at);
console.log(`${all.length} moments in ${minutes.toFixed(1)} minutes, really played; ${PerToken} letters a token (an estimate), ${Answer} tokens an answer (as the trials of 651 had them)\n`);
console.log('| Who thinks how deep | Thoughts alone | An evening alone | Thoughts, two | An evening for two | Evenings alone for 10 dollars |\n|---|---|---|---|---|---|');
for (const [name, tierFor] of Object.entries(Ways)) {
  const a = played(all, tierFor), b = played(two, tierFor);
  console.log(`| ${name} | ${a.thoughts} | ${cents(a.cost)} | ${b.thoughts} | ${cents(b.cost)} | ${a.cost ? Math.floor(10 / a.cost).toLocaleString('en') : 'any number'} |`);
}
const is = played(all, own), mean = (k) => Math.round(is[k] / Math.max(1, is.thoughts));
console.log(`\nAs written, a thought is ${mean('read')} tokens read again, ${mean('kept')} put aside anew, ${mean('fresh')} of the moment. By person: ${Object.entries(is.by).sort((a, b) => b[1] - a[1]).map(([k, v]) => `${k} ${cents(v)}`).join(', ')}.`);
console.log(`The storyteller, once a day for all: ${cents(day)}.`);
console.log(`\n| Never changes, tokens | simple | crew | main |\n|---|---|---|---|\n${[...world.people.values()].map((p) => `| ${p.name} | ${['simple', 'crew', 'main'].map((t) => tokensOf(stands(world, p.id, t).join('').length)).join(' | ')} |`).join('\n')}`);
console.log(`\nPrices for a million tokens: ${Object.entries(Prices).filter(([k]) => k !== 'said').map(([k, v]) => `${k} ${v.in} in, ${v.out} out, ${v.read} read again, ${v.kept} put aside`).join('; ')}.`);
