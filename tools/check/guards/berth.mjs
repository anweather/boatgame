// Guard (B282, wrapping tools/measure/land/landing.mjs ship): the ship at her mooring off the dock's head has water under her keel all along her when laid, as a save loads her and a minute after; the number is the least water under her keel seen, against 0.5 m.
import { wrapped } from '../../lib/guard.mjs';

export const UnderKeel = 0.5;

export function leastUnderKeel(out) {
  const lines = out.split(/\r?\n/).filter((l) => /water under her keel/.test(l));
  const metres = lines.map((l) => Number((l.match(/([-\d.]+) m of water under her keel|the water under her keel ([-\d.]+) m/) ?? []).slice(1).find((x) => x !== undefined)));
  const seen = metres.filter((m) => Number.isFinite(m));
  if (!seen.length) return { value: NaN, min: UnderKeel, pass: false, lines: ['no line for the water under her keel'] };
  const least = Math.min(...seen);
  return { value: Number(least.toFixed(2)), min: UnderKeel, pass: least >= UnderKeel, ignoreExit: true, lines: lines.map((l) => l.trim()) };
}

export default wrapped({ name: 'berth', task: 'B282', what: 'the ship at her mooring has water under her keel all along her, laid, loaded and a minute on', unit: 'm under her keel at the least', order: 63, tool: 'measure/land/landing.mjs', args: ['ship'], measure: leastUnderKeel });
