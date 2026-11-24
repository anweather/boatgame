// Guard (B226, T51, wrapping tools/measure/land/landing.mjs tied): a raft tied up at the dock when saved loads tied to its post and stays within its rope's reach of the post for the minute after the load; the number is the most its bow's cleat came past the rope's length in that minute.
import { wrapped } from '../../lib/guard.mjs';

export const RopeGive = 0.25;

export function tiedAfter(out) {
  const line = out.split(/\r?\n/).find((l) => l.startsWith('over the minute:')) ?? '';
  const m = line.match(/in (\d+) of (\d+) samples, the cleat at most ([\d.]+) m from the post .* on a ([\d.]+) m rope/);
  if (!m) return { value: NaN, max: RopeGive, pass: false, lines: [line.trim() || 'no line for the minute after the load'] };
  const [tied, all, most, rope] = [Number(m[1]), Number(m[2]), Number(m[3]), Number(m[4])];
  const past = Math.max(0, most - rope);
  return { value: Number(past.toFixed(2)), max: RopeGive, pass: all > 0 && tied === all && past <= RopeGive, lines: [line.trim()] };
}

export default wrapped({ name: 'tied', task: 'B226', what: 'a raft tied up when saved loads tied and stays within its rope', unit: 'm past the rope', order: 62, tool: 'measure/land/landing.mjs', args: ['tied'], measure: tiedAfter });
