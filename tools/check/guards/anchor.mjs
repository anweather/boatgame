// Guard (B328, wrapping tools/measure/boats/anchor-moved.mjs): every boat with her sea anchor streamed, then "A ship by the dock", each of the Debug page's places and a load; the number is the largest pull on the line of a boat that was moved, in the 10 s after, and no cone may lie past its line's length (before B328: 1,666 kN, the cone 154 m past it).
import { wrapped } from '../../lib/guard.mjs';

export const MostPull = 0;

export function movedPull(out) {
  const line = out.split(/\r?\n/).find((l) => l.startsWith("the largest pull on a moved boat's line in 10 s:")) ?? '';
  const m = line.match(/in 10 s: ([\d.]+) kN; a cone past its line by at most ([\d.]+) m; (PASS|FAIL)(?: \((.*)\))?/);
  if (!m) return { value: NaN, max: MostPull, pass: false, lines: [line.trim() || 'no line for the largest pull'] };
  const cases = out.split(/\r?\n/).filter((l) => / FAIL$/.test(l) && !l.startsWith('the largest'));
  const pass = m[3] === 'PASS' && Number(m[1]) <= MostPull;
  const failed = pass ? [] : [`what failed: ${m[4] ?? (Number(m[1]) > MostPull ? `a moved boat's line pulled ${m[1]} kN` : 'not said (a run from before T107)')}`];
  return { value: Number(m[1]), max: MostPull, pass, ignoreExit: true, lines: [...failed, line.trim(), ...cases.map((l) => l.trim())] };
}

export default wrapped({ name: 'anchor', task: 'B328', what: 'a boat moved, laid again or loaded takes her sea anchor in first', unit: "kN on a moved boat's line", order: 64, tool: 'measure/boats/anchor-moved.mjs', args: [], measure: movedPull });
