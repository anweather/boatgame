// A change of words or of model is tried before it goes out: the same asked moments (asks.mjs) under two steerings or two models, and their answers side by side on one page to read, each with what the gate made of it, what it cost and how long it took. It asks nobody itself, for there is no key here. Usage: node tools/web-game/minds/trial.mjs <folder> --a <words>[@<model>] --b <words>[@<model>] [--only joke,rude]. <words> is `ours` or a folder with rules.md and words.json (and people/, if they change); it must pass the check the server makes. The first time it writes <folder>/a/asks and <folder>/b/asks, a file a moment; whoever asks the models puts each answer under the same name into <folder>/a/answers and <folder>/b/answers: the answer alone, or { "answer": {...}, "ms": 2100, "used": { "fresh", "read", "kept", "long", "out" } }. Said again the same way, it makes <folder>/index.html. What was not measured is counted from the letters, without thinking, and marked with "about".
import { existsSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { priceOf, Prices, tokensOf } from '../server/purse.mjs';
import { Steers } from '../server/steering.mjs';
import { asked, Asks, nameOf } from './asks.mjs';
import { passes } from './deeds.js';
import { worldOf } from './hears.mjs';
import { steeringOf, wrongIn, wrongInSheet } from './steering.js';

const Visit = 10, read = (at) => JSON.parse(readFileSync(at, 'utf8')), safe = (text) => String(text ?? '').replaceAll('&', '&amp;').replaceAll('<', '&lt;').replaceAll('"', '&quot;');

export function sideOf(said) {
  const [words, model = null] = said.split('@'), world = worldOf(), { rules, words: own } = world.steering;
  if (model && !Prices[model]) throw new Error(`no price is known for ${model}`);
  if (words !== 'ours') {
    const steers = new Steers({ own: { rules, words: own }, sheets: world.sheets, folder: resolve(words), checks: { steeringOf, wrongIn, wrongInSheet } });
    steers.looks(world);
    if (steers.why) throw new Error(`${words}: ${steers.why}`);
  }
  return { said, model, world, title: `words ${world.steering.version}${model ? `, ${model}` : ', each kind of talk with its own model'}` };
}

export const askOf = (side, one) => ((a) => ({ m: a.m, file: { ...a.file, ...(side.model ? { model: side.model } : {}) } }))(asked(one, side.world));

export function heardOf(side, { m, file }, given) {
  const { answer, ms = null, used = null } = given?.answer ? given : { answer: given }, does = passes(answer, m, side.world), stays = tokensOf(file.stays.join('').length), counted = used ?? { fresh: tokensOf(file.now.length), read: stays * (1 - 1 / Visit), kept: stays / Visit, out: tokensOf(JSON.stringify(answer ?? '').length) };
  return { ms, about: !used, cents: priceOf(file.model, counted) * 100, refused: does.why ?? null, said: answer?.say ?? '', does };
}

function cell(one) {
  if (!one) return '<td class="none">no answer yet</td>';
  const { does: d, said, refused, ms, cents, about } = one, offers = (d.offers ?? []).map((o) => safe(o.say)).join(' &middot; ');
  return `<td${refused ? ' class="no"' : ''}><p>${safe(refused ? said : d.say) || '<i>(nothing)</i>'}</p>${refused ? `<small>refused: ${safe(refused)}</small>` : `<small>${safe(`${d.deed} ${d.with}`)}${d.then ? ` &rarr; ${safe(d.then)}` : ''}<br>${offers}</small>`}<small class="sum">${about ? 'about ' : ''}${cents.toFixed(2)} cents${ms === null ? '' : `, ${(ms / 1000).toFixed(1)} s`}</small></td>`;
}

export function pageOf(sides, rows) {
  const sum = (i) => {
    const all = rows.map((r) => r.heard[i]).filter(Boolean), timed = all.filter((h) => h.ms !== null).map((h) => h.ms).sort((a, b) => a - b), why = Object.entries(Object.groupBy(all.filter((h) => h.refused), (h) => h.refused.split(':')[0])).map(([k, v]) => `${v.length} ${k}`).join(', ');
    return `${all.length} of ${rows.length} answered; ${all.filter((h) => h.refused).length} refused${why ? ` (${why})` : ''}; ${all.some((h) => h.about) ? 'about ' : ''}${all.reduce((n, h) => n + h.cents, 0).toFixed(1)} cents${timed.length ? `; ${(timed[timed.length >> 1] / 1000).toFixed(1)} s in the middle, ${(timed.at(-1) / 1000).toFixed(1)} at worst` : ''}`;
  };
  return `<!DOCTYPE html>
<html lang="en"><meta charset="utf-8"><meta name="viewport" content="width=device-width"><title>Two sets of answers</title>
<style>
body { font: 16px/1.45 system-ui, sans-serif; margin: 24px auto; max-width: 1100px; padding: 0 16px; color: #222; background: #fbfaf7 }
table { border-collapse: collapse; width: 100%; table-layout: fixed }
th, td { text-align: left; vertical-align: top; padding: 10px 12px; border-top: 1px solid #ddd6c8; overflow-wrap: anywhere }
th:first-child, td:first-child { width: 24% }
p { margin: 0 0 4px } small { display: block; color: #6b6558; margin-top: 3px } .sum { color: #9a917f } .no p { text-decoration: line-through; color: #8a3b2a } .none { color: #a59d8c }
</style>
<h1>Two sets of answers</h1>
<table><tr><th>Asked</th>${sides.map((s, i) => `<th>${'AB'[i]}: ${safe(s.title)}<small>${safe(sum(i))}</small></th>`).join('')}</tr>
${rows.map((r) => `<tr><td><b>${safe(r.person)}</b><p>${safe(r.asked)}</p><small>${safe(r.name)}, ${safe(r.talk)}</small></td>${r.heard.map(cell).join('')}</tr>`).join('\n')}
</table></html>
`;
}

const askedIn = ({ now }) => /<said>([^]*)<\/said>/.exec(now)?.[1].trim() ?? /Just now: (.*)/.exec(now)?.[1] ?? '';

export function tries(folder, sides, only = null) {
  const todo = Asks.map((one, i) => [one, nameOf(one, i)]).filter(([, name]) => !only || only.some((o) => name.includes(o)));
  const rows = todo.map(([one, name]) => {
    const all = sides.map((side, i) => {
      const a = askOf(side, one), at = join(folder, 'ab'[i]), answer = join(at, 'answers', name);
      for (const f of ['asks', 'answers']) mkdirSync(join(at, f), { recursive: true });
      writeFileSync(join(at, 'asks', name), `${JSON.stringify(a.file, null, 1)}\n`);
      return { file: a.file, heard: existsSync(answer) ? heardOf(side, a, read(answer)) : null };
    }), [{ file }] = all;
    return { name: name.replace('.json', ''), person: sides[0].world.people.get(file.who).name, talk: file.itself ?? `${file.talk}, ${all.map((a) => a.file.model.replace('claude-', '')).filter((m, i, l) => l.indexOf(m) === i).join(' / ')}`, asked: askedIn(file), heard: all.map((a) => a.heard) };
  });
  writeFileSync(join(folder, 'index.html'), pageOf(sides, rows));
  return rows;
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const args = process.argv.slice(2), said = (name) => (args.includes(name) ? args[args.indexOf(name) + 1] : null), folder = args[0] && !args[0].startsWith('--') ? resolve(args[0]) : null;
  if (!folder || !said('--a') || !said('--b')) {
    console.log('node tools/web-game/minds/trial.mjs <folder> --a <ours or a folder of words>[@<model>] --b <the same> [--only joke,rude]');
    process.exit(2);
  }
  const rows = tries(folder, [said('--a'), said('--b')].map(sideOf), said('--only')?.split(','));
  console.log(`${rows.length} moments asked in ${folder}/a/asks and b/asks; answered: ${[0, 1].map((i) => `${'ab'[i]} ${rows.filter((r) => r.heard[i]).length}`).join(', ')}; to read: ${folder}/index.html`);
}
