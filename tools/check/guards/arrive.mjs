// Guard (T34, T36, wrapping tools/measure/bench.mjs's arrival views in the build): the view comes in at 60 m/s from 5.2 km to 1.4 km off the home, wreck and forest islands, so each is raised in the run; the number is the slowest frame of the three (the frame meter's worst_ms) at 1920x1080.
import { readFileSync, existsSync } from 'node:fs';
import path from 'node:path';
import { wrapped } from '../../lib/guard.mjs';
import { csvRows } from '../../lib/frames.mjs';

export function arrivals(text) {
  const rows = csvRows(text.split(/\r?\n/).filter((l) => !l.startsWith('#')).join('\n')).filter((r) => /^arrive/.test(r.view));
  return rows.map((r) => ({ view: r.view, worst: Number(r.worst_ms), fps: Number(r.fps), hitches: r['hitches (when:ms over 25)'] ?? '' }));
}

export default wrapped({
  name: 'arrive', task: 'T36', what: 'no long frame arriving at each island', unit: 'ms', order: 80, editorTool: false, build: true,
  tool: 'measure/bench.mjs', args: (ctx) => ['1920', '1080', path.join(ctx.folder, 'arrive.csv'), '-bench-views', 'arrive-home,arrive-wreck,arrive-forest'],
  measure: (out, code, ctx) => {
    const file = path.join(ctx.folder, 'arrive.csv');
    const rows = existsSync(file) ? arrivals(readFileSync(file, 'utf8')) : [];
    return { value: rows.length ? Math.max(...rows.map((r) => r.worst)) : NaN, max: 50, pass: rows.length === 3, lines: rows.map((r) => `${r.view}: ${r.fps.toFixed(0)} fps, worst frame ${r.worst.toFixed(1)} ms${r.hitches ? `, hitches ${r.hitches.split(' ').length}` : ''}`) };
  },
});
