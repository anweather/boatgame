// Guard (B226, wrapping tools/landing.mjs tied): a raft tied up at the dock when saved loads tied to its post; the number is how far it lies from where it was saved a minute after the load.
import { wrapped } from '../lib/guard.mjs';

export function tiedAfter(out) {
  const later = out.split(/\r?\n/).find((l) => l.startsWith('a minute later:')) ?? '';
  const metres = [...out.matchAll(/([\d.]+) m from where it was saved/g)].map((m) => Number(m[1]));
  return { value: metres.length ? metres.at(-1) : NaN, max: 1.5, pass: / tied to post /.test(later), lines: [later.trim() || 'no line for a minute after the load'] };
}

export default wrapped({ name: 'tied', task: 'B226', what: 'a raft tied up when saved loads tied', unit: 'm', order: 62, tool: 'landing.mjs', args: ['tied'], measure: tiedAfter });
