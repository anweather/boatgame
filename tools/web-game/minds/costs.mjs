// What an hour of one player with these people costs, counted from trials (strangers.mjs --minds): the letters of every question really asked and every answer given, turned into tokens by an estimate (server/purse.mjs), how often one was asked in an hour of play, and the price list. The part that never changes counts as read again when the same person was asked within five minutes, else as put aside anew. Usage: node tools/web-game/minds/costs.mjs <a trial's folder> [...]
import { existsSync, readdirSync, readFileSync, statSync } from 'node:fs';
import { join } from 'node:path';
import { PerToken, priceOf, tokensOf } from '../server/purse.mjs';
import { Depth, Storyteller } from './tiers.js';

const folders = process.argv.slice(2), asks = [], mean = (list) => (list.length ? list.reduce((a, b) => a + b, 0) / list.length : 0), dollars = (v) => (v < 0.01 ? `${(v * 100).toFixed(2)} cents` : `${v.toFixed(3)} dollars`);
let hours = 0;
for (const f of folders) {
  const story = readFileSync(join(f, 'story.jsonl'), 'utf8').trim().split('\n').map((l) => JSON.parse(l)), last = {};
  for (const l of story) if (l.who) last[l.who] = Math.max(last[l.who] ?? 0, l.played ?? 0);
  hours += Object.values(last).reduce((a, b) => a + b, 0) / 3600;
  const d = join(f, 'minds');
  for (const n of readdirSync(d).filter((x) => /^ask-\d+\.json$/.test(x))) {
    const q = JSON.parse(readFileSync(join(d, n), 'utf8')), file = join(d, n.replace('ask', 'answer'));
    if (existsSync(file)) asks.push({ stays: tokensOf(q.stays.join('').length), now: tokensOf(q.now.length), out: tokensOf(readFileSync(file, 'utf8').length), idle: /Nothing in particular/.test(q.now), aboard: /on the raft with the player|going along with/.test(q.now), at: statSync(join(d, n)).mtimeMs });
  }
}
const all = { stays: mean(asks.map((a) => a.stays)), now: mean(asks.map((a) => a.now)), out: mean(asks.map((a) => a.out)) }, rate = asks.filter((a) => !a.idle).length / hours;
console.log(`${asks.length} questions in ${(hours * 60).toFixed(0)} minutes of play; ${PerToken} letters a token (an estimate)\nthe unchanging ${all.stays.toFixed(0)} tokens, the moment ${all.now.toFixed(0)}, the answer ${all.out.toFixed(0)}; asked ${rate.toFixed(0)} times an hour besides the idle moments\n`);
console.log('| Tier | Model | A thought, the first | A thought after it | Thoughts an hour | An hour |\n|---|---|---|---|---|---|\n| scripted | none | 0 | 0 | 0 | 0 |');
for (const [tier, { model, every }] of Object.entries(Depth)) {
  if (!model) continue;
  const first = priceOf(model, { kept: all.stays, fresh: all.now, out: all.out }), next = priceOf(model, { read: all.stays, fresh: all.now, out: all.out }), many = rate + (every ? 3600 / every : 0), anew = Math.min(many, 12);
  console.log(`| ${tier} | ${model} | ${dollars(first)} | ${dollars(next)} | ${many.toFixed(0)} | ${dollars(first * anew + next * (many - anew))} |`);
}
const day = priceOf(Storyteller.model, { fresh: 3000, out: 1500 });
console.log(`| storyteller | ${Storyteller.model} | ${dollars(day)} | | one a day | |`);
