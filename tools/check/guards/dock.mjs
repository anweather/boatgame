// Guard (B246, B255, wrapping net.mjs's dock mode with three players): three copies of the build, the first joiner strikes the dock's bell and a raft comes to the berth, the second strikes it while the berth is taken and then takes that raft, the host tows it off, the first strikes again and takes the second; every copy keeps where it has each raft every frame. The number is how many half-seconds any raft flickered on any copy (turned back 4 or more times in half a second, a step over 0.05 m: reports.mjs's Flicker); the run must also agree and its story be played whole (net.mjs's exit), and what failed there is among the lines.
import path from 'node:path';
import { wrapped } from '../../lib/guard.mjs';
import { failing } from '../../lib/reports.mjs';

export function flickered(out) {
  const lines = out.split(/\r?\n/).filter((l) => failing(l) || /^dock: /.test(l) && (/flickering \([^)]*\) in [1-9]/.test(l) || / at the end on | against the host/.test(l) || /^dock: (?!\w+ \()/.test(l)));
  const counts = [...out.matchAll(/flickering \([^)]*\) in (\d+)/g)].map((m) => Number(m[1]));
  const steps = [...out.matchAll(/its largest step in a frame ([\d.]+) m/g)].map((m) => Number(m[1]));
  return {
    value: counts.length ? counts.reduce((a, b) => a + b, 0) : NaN,
    max: 0,
    pass: counts.length > 0,
    lines: [`${counts.length} rafts watched on the three copies; the largest step in a frame ${steps.length ? Math.max(...steps).toFixed(3) : '?'} m`, ...lines.map((l) => failing(l) ? l : l.slice(0, 300))],
  };
}

export default wrapped({
  name: 'dock', task: 'B246', what: 'the rafts at the dock still, seen by each of three players, the bell bringing them and a joiner taking one', unit: 'half-seconds flickering', order: 70, editorTool: false, build: true,
  tool: 'make/net.mjs', args: (ctx) => [path.join(ctx.folder, 'net'), '75', 'local', 'dock', '--three'], measure: flickered, timeoutSeconds: 600,
});
