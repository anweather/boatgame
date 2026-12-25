// Guard (B208, wrapping tools/measure/play/hands.mjs): each hand of one's own body on its grip, every hold of the raft and the canoe's paddles; the number is how far a wrist was from its grip at worst.
import { wrapped } from '../../lib/guard.mjs';

export function worstGap(out) {
  const holds = [...out.matchAll(/^(\S+ \S+): the hands at most ([\d.]+) m from their grips/gm)].map((m) => ({ hold: m[1], gap: Number(m[2]) }));
  const gaps = holds.map((h) => h.gap);
  const worst = holds.reduce((w, h) => (!w || h.gap > w.gap ? h : w), null);
  const bad = out.split(/\r?\n/).filter((l) => /not taken|let go|NOT on the grip/.test(l));
  return { value: gaps.length ? Math.max(...gaps) : NaN, max: 0.08, pass: gaps.length >= 6 && !bad.length, lines: [`${gaps.length} holds measured${worst ? `, the worst at ${worst.hold}` : ''}`, ...bad.map((l) => l.trim())] };
}

export default wrapped({
  name: 'hands', task: 'B208', what: 'each hand on its grip at every hold of the raft and the canoe', unit: 'm', order: 61,
  tool: 'measure/play/hands.mjs', measure: worstGap, filmArgs: (folder) => ['--film', folder, '--only', 'halyard'],
});
