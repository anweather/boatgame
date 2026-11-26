// Guard (B332, wrapping tools/measure/boats/anchor-moved.mjs): through every boat's sea anchor streamed, "A ship by the dock", each of the Debug page's places and a load, every boat afloat each frame is a number, inside the world and no faster than any boat goes (BoatSane); the number is how many boat frames were not (before B332 a ship left free by her pier was thrown 12,000 km in one run of three).
import { wrapped } from '../../lib/guard.mjs';

export function insane(out) {
  const line = out.split(/\r?\n/).find((l) => l.startsWith('every boat sane:')) ?? '';
  const m = line.match(/(\d+) boat frames watched, the fastest ([\d.eE+]+|NaN) m\/s, (\d+) not sane/);
  if (!m || Number(m[1]) === 0) return { value: NaN, max: 0, pass: false, ignoreExit: true, lines: [line.trim() || 'no line for the boats watched'] };
  return { value: Number(m[3]), max: 0, pass: Number(m[3]) === 0, ignoreExit: true, lines: [line.trim().slice(0, 600)] };
}

export default wrapped({ name: 'sane', task: 'B332', what: 'no boat ever becomes not a number, leaves the world or goes faster than a boat goes', unit: 'boat frames not sane', order: 64, tool: 'measure/boats/anchor-moved.mjs', args: [], measure: insane });
