// A made-up night (#1551, tools/make/nightly.mjs --dry-run, nightrun.test.mjs): the nightly's own stages, second run, settling and report over results written in a JSON file, with no check run, no issue opened and nothing written but in the folder given.
import { mkdirSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { developBranch } from './branches.mjs';
import { nightData, report, summaryLine } from './nightly.mjs';
import { editorKeeper, lockKeeper, openFlakeIssues, readFlakes, runNight, settle } from './nightrun.mjs';
import { stageList } from './nightstages.mjs';

export async function madeUpNight(made, out) {
  const { night, commit, minutes, branch = developBranch, afterBatch = false } = made;
  const ran = [], done = [];
  let phase = 'first';
  const step = async (s) => {
    phase = path.basename(s.out) === 'again' ? 'again' : path.basename(s.out) === 'develop' ? 'develop' : 'first';
    ran.push({ phase, key: s.key, args: s.args, minutes: s.minutes });
    done.push(`${phase} ${s.key}`);
    const r = made[phase]?.[s.key] ?? {};
    for (const [file, content] of Object.entries(r.files ?? {})) {
      const to = path.join(s.out, file);
      mkdirSync(path.dirname(to), { recursive: true });
      writeFileSync(to, typeof content === 'string' ? content : JSON.stringify(content));
    }
    return { code: r.code ?? 0, text: r.text ?? '', minutes: r.minutes ?? 1 };
  };
  const editor = editorKeeper({ open: async () => { done.push('open'); return { code: made.editor ?? 0 }; }, close: async () => { done.push('close'); } });
  const lock = afterBatch ? null : lockKeeper({ take: async () => { const got = made.lock?.[phase] !== 'held'; done.push(got ? 'lock' : 'no lock'); return got; }, release: () => done.push('unlock') });
  const judge = (folder, steps) => nightData({ out: folder, before: null, night, tip: commit, steps, minutes, asked: made.guards ?? null });
  const develop = branch === developBranch ? null : { go: async () => { done.push('develop'); if (made.noDevelop) throw new Error(made.noDevelop); }, back: async () => { done.push('back'); } };
  mkdirSync(out, { recursive: true });
  const wanted = (name) => !made.only || made.only.includes(name);
  const r = await runNight({ out, list: (o) => stageList({ afterBatch, ...o }), wanted, step, editor, lock, hasBuild: () => true, judge, develop });
  const settled = settle({ ...r, state: made.state ?? {}, night, commit, branch, develop: developBranch });
  const asked = [];
  const issues = await openFlakeIssues({ flakes: readFlakes([...(made.flakes ?? []), ...settled.flakes].join('\n')), state: settled.state, today: night, post: async (issue) => { asked.push(issue); return 0; } });
  const page = report({ out, before: null, first: r.first, verdicts: settled.verdicts, flakeIssues: issues.said, night, minutes, commits: '', branch, lock: lock?.spans ?? null });
  writeFileSync(path.join(out, 'index.html'), page.html);
  const line = summaryLine(page.night, out);
  return {
    ran, done, line, settled, issues: asked, state: issues.state, night: page.night, html: page.html,
    said: [line, ...settled.flakes.map((l) => `flakes.txt: ${l}`), ...asked.map((i) => `an issue it would open: ${i.title}`)],
  };
}
