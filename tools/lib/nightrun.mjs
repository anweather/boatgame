// How a night runs and what its reds mean (#1551, tools/make/nightly.mjs): the stages in turn, each given the graphics lock, the Editor and the build it needs (the lock let go before a stage with no Unity in it, #1669) or said not to have run; then every red check once more, alone, after everything else; for another branch's run, what is red twice once on develop too; and the settling of it: failed at random (a line in flakes.txt, an issue at three in 14 days), known already (counted the first night only), or red.
import path from 'node:path';
import { rowsOf } from './nightly.mjs';
import { stagesFor, whyNotRun } from './nightstages.mjs';

export const againMinutes = 90;
export const lockWaitMinutes = 60;
export const flakeDays = 14;
export const flakesForIssue = 3;

export function editorKeeper({ open, close }) {
  let up = false, failed = null;
  return {
    async want(state) {
      if (state === 'closed') { if (up || failed) await close(); up = false; return null; }
      if (state !== 'open' || up) return null;
      if (failed) return failed;
      const r = await open();
      if (r.code === 0) { up = true; return null; }
      failed = 'the Editor did not open';
      return failed;
    },
    forget() { failed = null; },
  };
}

export function lockKeeper({ take, release, now = Date.now, waitMinutes = lockWaitMinutes }) {
  const spans = [];
  let from = null, waited = 0;
  return {
    get held() { return from !== null; },
    get spans() { return from === null ? [...spans] : [...spans, { from, to: null }]; },
    async want(mostMinutes = Infinity) {
      if (from !== null) return null;
      const asked = now();
      const got = await take(Math.max(0, Math.min(mostMinutes, waitMinutes - waited)));
      waited += (now() - asked) / 60000;
      if (!got) return 'waited for the graphics lock past its deadline';
      from = now();
      return null;
    },
    free() {
      if (from === null) return;
      release();
      spans.push({ from, to: now() });
      from = null;
    },
  };
}

export async function runStages(stages, { step, editor, lock = null, hasBuild, minutesLeft = () => Infinity }) {
  const done = {};
  const noBuild = () => {
    if (done.build) return done.build.notRun ? 'the build did not run' : done.build.code === 0 ? null : 'the build failed';
    return hasBuild() ? null : 'there is no build';
  };
  for (const s of stages) {
    if (!s.unity && lock?.held) { await editor.want('closed'); lock.free(); }
    let left = minutesLeft();
    let why = left < 1 ? 'no time left' : s.build ? noBuild() : null;
    if (!why && s.after && done[s.after]?.notRun) why = done[s.after].notRun;
    why ??= s.busy?.() ?? null;
    if (!why && s.unity && lock) {
      why = await lock.want(left);
      left = minutesLeft();
      if (!why && left < 1) why = 'no time left';
    }
    why ??= await editor.want(s.editor ?? null);
    if (why) { done[s.key] = { code: null, text: '', minutes: 0, notRun: why }; continue; }
    const r = await step({ ...s, minutes: Math.min(s.minutes, left) });
    const not = whyNotRun(r);
    done[s.key] = { ...r, ...(s.asked ? { asked: s.asked } : {}), ...(not ? { notRun: not } : {}) };
  }
  return done;
}

export async function runNight({ out, list, wanted = () => true, step, editor, lock = null, hasBuild, judge, develop = null, now = Date.now, mostMinutes = againMinutes }) {
  const steps = await runStages(list({ out }).filter((s) => wanted(s.step)), { step, editor, lock, hasBuild });
  const first = judge(out, steps);
  const reds = rowsOf(first).filter((r) => r.state === 'failed' && r.stages);
  if (!reds.length) return { steps, first, second: null, third: null };
  const end = now() + mostMinutes * 60000;
  const again = path.join(out, 'again');
  const second = judge(again, await runStages(stagesFor(reds, (o) => list({ out: again, ...o })), { step, editor, lock, hasBuild, minutesLeft: () => (end - now()) / 60000 }));
  const held = rowsOf(second).filter((r) => r.state === 'failed' && reds.some((x) => x.name === r.name));
  if (!develop || !held.length) return { steps, first, second, third: null };
  const there = path.join(out, 'develop');
  await editor.want('closed');
  editor.forget();
  try {
    await develop.go();
    const third = judge(there, await runStages(stagesFor(held, (o) => list({ out: there, ...o }), { rebuild: true }), { step, editor, lock, hasBuild }));
    return { steps, first, second, third };
  } catch (e) {
    return { steps, first, second, third: null, developFault: String(e?.message ?? e).split('\n')[0] };
  } finally {
    await editor.want('closed');
    await develop.back();
  }
}

const within = (signs, known) => signs.every((s) => known.includes(s));
const plain = (s) => String(s ?? '').replace(/[|\r\n]+/g, ' ').trim().slice(0, 300);

export function settle({ first, second = null, third = null, state = {}, night, commit, branch, develop }) {
  const known = { ...state.known }, unrun = { ...state.unrun };
  const onDevelop = branch === develop;
  const verdicts = {}, flakes = [];
  const find = (n, name) => (n ? rowsOf(n).find((r) => r.name === name) : null);
  for (const r of rowsOf(first)) {
    if (r.state === 'did not run') {
      if (onDevelop) unrun[r.name] = (unrun[r.name] ?? 0) + 1;
      verdicts[r.name] = { state: 'did not run', nights: onDevelop ? unrun[r.name] : 1 };
      continue;
    }
    if (onDevelop) delete unrun[r.name];
    if (r.state === 'passed') { if (onDevelop) delete known[r.name]; continue; }
    const again = find(second, r.name);
    if (again?.state === 'passed') {
      verdicts[r.name] = { state: 'at random', first: r.said, again: again.said };
      flakes.push(flakeLine({ date: night, check: r.name, commit, first: r.said, again: again.said }));
      if (onDevelop) delete known[r.name];
      continue;
    }
    const held = again?.state === 'failed';
    const signs = held ? again.signs : r.signs;
    const note = held ? `red again when run alone (${again.said})` : r.stages ? `not run again: ${again?.why.join('; ') || 'it did not run'}` : null;
    if (!onDevelop) {
      const there = held ? find(third, r.name) : null;
      if (there?.state === 'failed' && within(signs, there.signs)) verdicts[r.name] = { state: 'known', since: known[r.name]?.since ?? null, note: `red on ${develop} too (${there.said})` };
      else verdicts[r.name] = { state: 'red', note: there?.state === 'passed' || there?.state === 'failed' ? `${there.state === 'passed' ? `passed on ${develop}` : `not all of it red on ${develop}`}: it is ${branch}'s` : `${note ?? 'cannot be run again'}; not settled on ${develop}${there?.why.length ? `: ${there.why.join('; ')}` : ''}` };
      continue;
    }
    const k = known[r.name];
    if (k && within(signs, k.signs)) verdicts[r.name] = { state: 'known', since: k.since, note };
    else verdicts[r.name] = { state: 'red', note: [note, k ? `part of it known since ${k.since}, new: ${signs.filter((s) => !k.signs.includes(s)).join(', ')}` : null].filter(Boolean).join('; ') || null };
    if (k || held || !r.stages) known[r.name] = { since: k?.since ?? night, commit: k?.commit ?? commit, signs };
  }
  return { verdicts, flakes, state: { ...state, known, unrun } };
}

export const flakeLine = ({ date, check, commit, first, again }) => `${date.slice(0, 10)} | ${plain(check)} | ${commit.slice(0, 10)} | first ${plain(first)} | again ${plain(again)}`;

export function readFlakes(text) {
  return String(text ?? '').split(/\r?\n/).filter((l) => /^\d{4}-\d{2}-\d{2} \| /.test(l)).map((l) => {
    const [date, check, commit] = l.split(' | ');
    return { date, check, commit, line: l };
  });
}

const dayMs = 86400000;
const shifted = (date, days) => new Date(Date.parse(date.slice(0, 10)) + days * dayMs).toISOString().slice(0, 10);

export function flakesDue(flakes, { today, issues = {} }) {
  const from = shifted(today, -flakeDays);
  const byCheck = {};
  for (const f of flakes) if (f.date > from && f.date <= today.slice(0, 10) && f.date > (issues[f.check]?.opened ?? '')) (byCheck[f.check] ??= []).push(f);
  return Object.entries(byCheck).filter(([, lines]) => lines.length >= flakesForIssue).map(([check, lines]) => ({ check, lines, by: shifted(today, flakeDays) }));
}

export const flakeTitle = (check) => `The check "${check}" fails at random`;

export function flakeIssue({ check, lines, by }) {
  return {
    title: `${flakeTitle(check)}: mend it or delete it by ${by}`,
    labels: ['idea', 'needs-grooming'],
    body: `The nightly saw \`${check}\` fail and then pass on the same commit, run again alone, ${lines.length} times in ${flakeDays} days:\n\n\`\`\`\n${lines.map((l) => l.line).join('\n')}\n\`\`\`\n\n**By ${by}** it is mended or deleted. Start from "the check is right": three checks once called random were telling the truth (#1498).\n\n---\n_Opened by the nightly (\`tools/make/nightly.mjs\`, #1551). An idea, not yet a task._`,
  };
}

export async function openFlakeIssues({ flakes, state, today, post }) {
  const issues = { ...state.issues }, said = [];
  for (const due of flakesDue(flakes, { today, issues })) {
    try {
      const number = await post(flakeIssue(due), flakeTitle(due.check));
      issues[due.check] = { opened: today.slice(0, 10), by: due.by, number };
      said.push(`${due.check} failed at random ${due.lines.length} times in ${flakeDays} days: issue #${number}, due ${due.by}`);
    } catch (e) {
      said.push(`${due.check} failed at random ${due.lines.length} times in ${flakeDays} days and its issue could NOT be opened (${String(e?.stderr || e?.message || e).trim().split('\n')[0].slice(0, 160)}): tried again next night`);
    }
  }
  return { state: { ...state, issues }, said };
}
