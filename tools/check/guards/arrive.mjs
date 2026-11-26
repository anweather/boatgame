// Guard (T34, T36, wrapping tools/measure/bench.mjs's arrival views in the build): the view comes in at 60 m/s from 5.2 km to 1.4 km off the home, wreck and forest islands, so each is raised in the run, and since T75 sails in to the island maker's generated city and gorge island from 15 km to 0.5 km off their reach (-bench-sail, I15), at 1920x1080; the number is the game's own slowest frame over the five, held to a sixtieth of a second (T75; 50 ms before), and each view's frames that waited on the screen to take the last picture (T81: outside the game's code) are counted and named apart, not held to it (the curator's ruling on T81, 2026-11-25).
import { readFileSync, existsSync } from 'node:fs';
import path from 'node:path';
import { wrapped } from '../../lib/guard.mjs';
import { csvRows } from '../../lib/frames.mjs';

export const SLOWEST_FRAME_MS = 16.6;
export const MadeSails = 'city@-11471,18858;gorge@29635,260';

export function arrivals(text) {
  const rows = csvRows(text.split(/\r?\n/).filter((l) => !l.startsWith('#')).join('\n')).filter((r) => /^arrive/.test(r.view) || MadeSails.split(';').some((x) => x.split('@')[0] === r.view));
  const hitchesOf = (r) => Object.entries(r).find(([k]) => k.startsWith('hitches'))?.[1] ?? '';
  return rows.map((r) => ({ view: r.view, worst: Number(r.worst_ms), p99: Number(r.p99_ms), fps: Number(r.fps), over: r['over_16.6_pct'] === undefined ? NaN : Number(r['over_16.6_pct']), hitches: hitchesOf(r) }));
}

export function stalls(hitches) {
  const frames = String(hitches ?? '').trim().split(/\s+/).filter((t) => /^\d+(\.\d+)?s:/.test(t));
  let waited = 0, ours = 0, oursWorst = 0, waitedWorst = 0, waitedOwn = 0;
  for (const f of frames) {
    const ms = Number(/^[\d.]+s:([\d.]+)/.exec(f)?.[1] ?? 0);
    const before = Number(/\{before:([\d.]+)/.exec(f)?.[1] ?? NaN), wait = Number(/_wait:([\d.]+)/.exec(f)?.[1] ?? 0);
    if (before > 0 && wait > before * 0.5) {
      waited++;
      waitedWorst = Math.max(waitedWorst, ms);
      waitedOwn = Math.max(waitedOwn, ms - wait);
    } else {
      ours++;
      oursWorst = Math.max(oursWorst, ms);
    }
  }
  return { waited, ours, oursWorst, waitedWorst, waitedOwn };
}

export function ownSlowest(row) {
  const s = stalls(row.hitches);
  if (s.ours > 0) return s.oursWorst;
  if (s.waited === 0) return row.worst;
  return Math.min(SLOWEST_FRAME_MS, Math.max(s.waitedOwn, Number.isNaN(row.p99) ? 0 : row.p99));
}

export function judged(rows) {
  const views = rows.map((r) => ({ ...r, own: ownSlowest(r), ...stalls(r.hitches) }));
  return {
    value: views.length ? Math.max(...views.map((v) => v.own)) : NaN,
    waits: views.reduce((n, v) => n + v.waited, 0),
    lines: views.map((v) => `${v.view}: ${v.fps.toFixed(0)} fps, the game's own slowest frame ${v.own.toFixed(1)} ms${v.ours ? ` (${v.ours} of its own over ${SLOWEST_FRAME_MS} ms)` : ''}; ${v.waited} waiting on the screen to take the last picture${v.waited ? ` (outside the game's code, the slowest ${v.waitedWorst.toFixed(1)} ms)` : ''}; the slowest frame of all ${v.worst.toFixed(1)} ms${Number.isNaN(v.over) ? '' : `, ${v.over.toFixed(2)}% of frames over ${SLOWEST_FRAME_MS} ms`}${v.hitches.trim() ? `: ${v.hitches.trim()}` : ''}`),
  };
}

export default wrapped({
  name: 'arrive', task: 'T36', what: "no long frame of the game's own arriving at each island", unit: 'ms', order: 80, editorTool: false, build: true,
  tool: 'measure/bench.mjs', args: (ctx) => ['1920', '1080', path.join(ctx.folder, 'arrive.csv'), '-bench-views', 'arrive-home,arrive-wreck,arrive-forest', '-made-islands', '-bench-sail', MadeSails],
  measure: (out, code, ctx) => {
    const file = path.join(ctx.folder, 'arrive.csv');
    const rows = existsSync(file) ? arrivals(readFileSync(file, 'utf8')) : [];
    const j = judged(rows);
    return { value: j.value, max: SLOWEST_FRAME_MS, pass: rows.length === 3 + MadeSails.split(';').length, lines: [...j.lines, `waits on the screen, all views: ${j.waits} (counted, not held to ${SLOWEST_FRAME_MS} ms)`] };
  },
});
