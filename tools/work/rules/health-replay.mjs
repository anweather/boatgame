// The rule of health played over the merges since a day (#1789): `node tools/work/health.mjs --replay 2026-12-16`. Each merge into the line is held to the numbers kept before it; a stopped one's numbers are then taken, as the curator would have, so that each is judged by what it brought alone.
import { execFileSync } from 'node:child_process';
import { root } from '../../lib/machine.mjs';
import { gitTexts } from '../../lib/git-texts.mjs';
import { factsIn, healthFindings, healthOf, isGame, keptOf, scoresOf } from './health.mjs';
import { readMap } from './modules.mjs';

export function played(steps) {
  let known = null;
  const stopped = [];
  for (const step of steps) {
    if (!step.now) continue;
    if (known) {
      const { errors } = healthFindings(step.now, known);
      if (step.merge && errors.length) stopped.push({ ...step, errors });
      known = keptOf(step.now, errors.length ? null : known);
    } else known = keptOf(step.now);
  }
  return stopped;
}

export function stepsSince(day, at = 'HEAD') {
  const git = (...a) => execFileSync('git', ['-C', root, ...a], { encoding: 'utf8', maxBuffer: 1 << 30 });
  const rows = (text) => text.split('\n').filter(Boolean), mapFile = 'tools/work/modules.txt', boat = 'unity/Assets/Boat';
  const commits = rows(git('log', '--first-parent', '--reverse', `--since=${day}T00:00:00-07:00`, '--format=%h%x09%P%x09%cs%x09%s', at)).map((l) => { const [id, parents, date, ...name] = l.split('\t'); return { id, parent: parents.split(' ')[0], merge: parents.includes(' '), day: date, name: name.join(' ') }; });
  if (!commits.length) return [];
  const start = commits[0].parent, tree = new Map(rows(git('ls-tree', '-r', start, boat)).map((l) => { const [about, p] = l.split('\t'); return [p, about.split(' ')[2]]; }).filter(([p]) => isGame(p)));
  const changes = commits.map((c) => rows(git('diff-tree', '-r', '--no-renames', '--no-abbrev', c.parent, c.id, '--', boat, mapFile)).map((l) => { const [about, p] = l.split('\t'); return { p, blob: about.split(' ')[3] }; }).filter((x) => isGame(x.p) || x.p === mapFile));
  const blobs = [...new Set([...tree.values(), ...changes.flat().map((x) => x.blob)])].filter((b) => !/^0+$/.test(b)), texts = gitTexts(root, blobs);
  let map = readMap(git('show', `${start}:${mapFile}`));
  const now = () => healthOf(factsIn(new Map([...tree].map(([p, b]) => [p, texts.get(b)]))), map);
  const steps = [{ id: start.slice(0, 9), merge: false, name: 'where it begins', now: now() }];
  commits.forEach((c, i) => {
    for (const { p, blob } of changes[i]) {
      if (p === mapFile) map = readMap(texts.get(blob));
      else if (/^0+$/.test(blob)) tree.delete(p);
      else tree.set(p, blob);
    }
    steps.push({ ...c, now: changes[i].length ? now() : null });
  });
  return steps;
}

export async function main(day) {
  const steps = stepsSince(day), merges = steps.filter((s) => s.merge), code = merges.filter((s) => s.now), stopped = played(steps), by = new Map();
  for (const s of stopped) {
    console.log(`${s.id} ${s.day} ${s.name.slice(0, 110)}`);
    for (const e of s.errors) console.log(`    ${e.said.replace(/ \(\)/, '').slice(0, 170)}`);
    for (const r of new Set(s.errors.map((e) => e.rule))) by.set(r, (by.get(r) ?? 0) + 1);
  }
  console.log(`${merges.length} merges since ${day}, ${code.length} of them with the game's code: ${stopped.length} would have been stopped (${[...by].map(([r, n]) => `${r} ${n}`).join(', ')})`);
  const first = scoresOf(steps[0].now), last = scoresOf(steps.filter((s) => s.now).at(-1).now);
  console.log(`the scores then and now: ${[...last].map(([m, s]) => `${m} ${first.has(m) ? first.get(m).toFixed(1) : 'none'} > ${s.toFixed(1)}`).join(', ')}`);
  return 0;
}
