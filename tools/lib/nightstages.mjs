// The nightly's stages (#1551, tools/make/nightly.mjs): each one's command, its deadline and the state it needs (the Editor open or closed, a build, Unity or the game at all, and so the graphics lock: #1669), for a night and for the run after a batch; which of them run again for the checks that were red; and what a tool says when it refused to run or could not, which is "did not run" and never a failure (a stage cut short at its deadline is called that, with how far it got). The planted faults come last, with time for the plain set once before and once a fault.
import path from 'node:path';
import { normalGame } from './machine.mjs';
import { secondsFor } from './netlengths.mjs';

const refusals = [
  /net\.mjs: .*(?:needs at least|is too short)/,
  /\bno build(?:: node | at )/,
  /: no tour run$/,
  /^spawn \S+ E[A-Z]+$/,
  /no Editor open on .* answered within/,
  /the Editor on .* did not answer for/,
  /the Editor on .* was still compiling after/,
];

export function refusal(line) {
  const l = String(line ?? '').trim();
  return refusals.some((r) => r.test(l)) ? l.slice(0, 240) : null;
}

const lastLine = (text) => String(text ?? '').split(/\r?\n/).filter((l) => l.trim()).at(-1) ?? '';

export function waitedForLock(text) {
  const lines = String(text ?? '').split(/\r?\n/).filter((l) => /graphics lock: /.test(l));
  return wasStopped(text) && /graphics lock: waiting for /.test(lines.at(-1) ?? '');
}

export const wasStopped = (text) => /\(stopped after [\d.]+ min\)/.test(text ?? '');

const howFar = (text) => { const last = [...String(text).matchAll(/\[(\d+ of \d+)\]\s*$/gm)].at(-1); return last ? `, ${last[1]} done` : ''; };

export const plainMinutes = 30;
export const faultsMinutes = (faults) => (faults + 1) * plainMinutes;
const FaultsListed = 8, FaultsOver = 30;

export function whyNotRun(result) {
  if (waitedForLock(result.text)) return 'waited for the graphics lock past its deadline';
  if (wasStopped(result.text)) return `cut short at its deadline of ${/\(stopped after ([\d.]+) min\)/.exec(result.text)[1]} min, before it ended${howFar(result.text)}`;
  if (result.code !== 0) return refusal(lastLine(result.text));
  return null;
}

export function stageList({ out, afterBatch = false, guards = [], fresh = false, benchBusy = () => null }) {
  const at = (...p) => path.join(out, ...p);
  const stage = (key, label, script, args, minutes, more = {}) => ({ key, label, script, args, minutes, unity: true, out, log: at(`${key}.log`), ...more });
  const net = (mode, three, everythingNew = false) => {
    const key = `${mode}${three ? '-three' : ''}${everythingNew ? '-everything-new' : ''}`, seconds = secondsFor(mode);
    return stage(`net-${key}`, `${three ? 'three' : 'two'} players, ${mode}${everythingNew ? ', everything new' : ''}`, 'make/net.mjs', [at('net', key), String(seconds), 'local', ...(mode === 'plain' ? [] : [mode]), ...(three ? ['--three'] : []), ...(everythingNew ? ['--game', normalGame] : [])], Math.max(8, Math.ceil(seconds / 60) + (everythingNew ? 8 : 5)), { step: 'net', build: true, editor: 'closed' });
  };
  const build = stage('build', 'the build', 'make/build.mjs', [], 40, { step: 'build', editor: 'open' });
  const editor = stage('editor', "the Editor's tests, every class and its long tests", 'check/tests.mjs', ['--all', '--quiet'], 90, { step: 'editor', editor: 'open' });
  const core = [
    stage('corePlain', 'the core plain set', null, ['test', 'core'], plainMinutes, { step: 'core', unity: false, exe: 'dotnet', log: at('core-plain.log') }),
    stage('core', 'the core long set, but the classes that passed here on the same inputs', 'check/picked.mjs', ['--all', '--long', '--run', ...(fresh ? ['--fresh'] : [])], 150, { step: 'core', unity: false }),
    stage('faults', 'the planted faults, each caught by a core test', 'check/faults.mjs', ['--out', at('faults.md'), '--minutes', String(faultsMinutes(FaultsListed))], faultsMinutes(FaultsListed) + FaultsOver, { step: 'core', unity: false }),
  ];
  const guard = stage('guards', afterBatch ? 'the guards, the lock a guard at a time' : 'the guards', 'check/guards.mjs', [...(afterBatch ? ['--each'] : []), '--out', at('guards'), ...guards], 120, { step: 'guards', editor: 'open', ...(guards.length ? { asked: guards } : {}) });
  const goldenTake = stage('goldenTake', 'the golden views', 'check/golden.mjs', ['take', at('golden')], 25, { step: 'golden', build: true, log: at('golden.log') });
  const goldenCompare = stage('golden', 'the golden views compared', 'check/golden.mjs', ['compare', at('golden'), '--out', at('golden', 'compare')], 5, { step: 'golden', unity: false, after: 'goldenTake', log: at('golden.log') });
  const bench = stage('bench', afterBatch ? 'the frame rate, three rounds' : 'the frame rate', 'measure/bench.mjs', ['2560', '1440', at('bench.csv'), ...(afterBatch ? ['--rounds', '3'] : [])], afterBatch ? 130 : 45, { step: 'bench', build: true, editor: 'closed', busy: benchBusy });
  if (afterBatch) return [
    build, editor, ...core, guard,
    stage('tour', 'the full scripted run', 'check/tour.mjs', [], 70, { step: 'tour', build: true, editor: 'open' }),
    goldenTake, goldenCompare, net('plain'), net('hands'), net('hands', false, true), net('plain', true), bench,
  ];
  return [
    build, guard,
    stage('playthrough', 'the playthrough', 'check/playthrough.mjs', [at('films')], 30, { step: 'playthrough', editor: 'open' }),
    goldenTake,
    stage('repeat', 'the quick scripted run twice, the same both times', 'check/tour.mjs', ['quick', 'repeat', '2'], 100, { step: 'repeat', build: true, editor: 'open' }),
    editor, net('plain'), net('hands'), net('hands', false, true), bench, goldenCompare, ...core,
  ];
}

export const stepNames = (afterBatch) => [...new Set(stageList({ out: '.', afterBatch }).map((s) => s.step))];

export function stagesFor(rows, list, { rebuild = false } = {}) {
  const keys = new Set(rows.flatMap((r) => r.stages ?? []));
  const guards = rows.filter((r) => r.guard).map((r) => r.guard);
  const all = list({ guards });
  if (rebuild && all.some((s) => keys.has(s.key) && (s.build || s.key === 'guards'))) keys.add('build');
  return all.filter((s) => keys.has(s.key));
}
