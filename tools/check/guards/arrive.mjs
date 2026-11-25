// Guard (T34, T36, wrapping tools/measure/bench.mjs's arrival views in the build): the view comes in at 60 m/s from 5.2 km to 1.4 km off the home, wreck and forest islands, so each is raised in the run; the number is the slowest frame of the three (the frame meter's worst_ms) at 1920x1080, held to a sixtieth of a second (T75; 50 ms before), with each view's share of frames over it; since T75 with the island maker's islands on, and sailing in to the generated city and the gorge island from 15 km to 0.5 km off their reach (-bench-sail, I15), the arrivals where the slowest frames were.
import { readFileSync, existsSync } from 'node:fs';
import path from 'node:path';
import { wrapped } from '../../lib/guard.mjs';
import { csvRows } from '../../lib/frames.mjs';

export const SLOWEST_FRAME_MS = 16.6;
export const MadeSails = 'city@-11471,18858;gorge@29635,260';

export function arrivals(text) {
  const rows = csvRows(text.split(/\r?\n/).filter((l) => !l.startsWith('#')).join('\n')).filter((r) => /^arrive/.test(r.view) || MadeSails.split(';').some((x) => x.split('@')[0] === r.view));
  const hitchesOf = (r) => Object.entries(r).find(([k]) => k.startsWith('hitches'))?.[1] ?? '';
  return rows.map((r) => ({ view: r.view, worst: Number(r.worst_ms), fps: Number(r.fps), over: r['over_16.6_pct'] === undefined ? NaN : Number(r['over_16.6_pct']), hitches: hitchesOf(r) }));
}

export function stalls(hitches) {
  const frames = String(hitches ?? '').trim().split(/\s+/).filter((t) => /^\d+(\.\d+)?s:/.test(t));
  let waited = 0;
  for (const f of frames) {
    const before = Number(/\{before:([\d.]+)/.exec(f)?.[1] ?? NaN), wait = Number(/_wait:([\d.]+)/.exec(f)?.[1] ?? 0);
    if (before > 0 && wait > before * 0.5) waited++;
  }
  return { waited, ours: frames.length - waited };
}

export default wrapped({
  name: 'arrive', task: 'T36', what: 'no long frame arriving at each island', unit: 'ms', order: 80, editorTool: false, build: true,
  tool: 'measure/bench.mjs', args: (ctx) => ['1920', '1080', path.join(ctx.folder, 'arrive.csv'), '-bench-views', 'arrive-home,arrive-wreck,arrive-forest', '-made-islands', '-bench-sail', MadeSails],
  measure: (out, code, ctx) => {
    const file = path.join(ctx.folder, 'arrive.csv');
    const rows = existsSync(file) ? arrivals(readFileSync(file, 'utf8')) : [];
    return { value: rows.length ? Math.max(...rows.map((r) => r.worst)) : NaN, max: SLOWEST_FRAME_MS, pass: rows.length === 3 + MadeSails.split(';').length, lines: rows.map((r) => `${r.view}: ${r.fps.toFixed(0)} fps, worst frame ${r.worst.toFixed(1)} ms${Number.isNaN(r.over) ? '' : `, ${r.over.toFixed(2)}% of frames over ${SLOWEST_FRAME_MS} ms`}${r.hitches.trim() ? `; ${((s) => `${s.waited} waiting on the last frame's presentation (outside the game's code), ${s.ours} of the game's own`)(stalls(r.hitches))}: ${r.hitches.trim()}` : ''}`) };
  },
});
