// The pictures that took too long on a scripted walk (tools/measure/play/stops.mjs): the game's own FRAME SLOW lines (Measure/FrameWatch.cs) put by their second to the place the walker said it was in, and what each was doing.
export const places = ['valley', 'castle'];

const said = /^([\d.]+) s, .*: (walks (\w+)|rests)$/;
const slow = /FRAME SLOW ([\d.]+) (.*?) world=([\d.]+) gc=(\d+) making=(\d+) real=([\d.]+)/;
const phase = /_(\w+):([\d.]+)/g;

export function walked(text) {
  const spans = [];
  for (const l of text.split(/\r?\n/)) {
    const m = said.exec(l.trim());
    if (!m) continue;
    const at = Number(m[1]);
    if (spans.at(-1) && spans.at(-1).to === undefined) spans.at(-1).to = at;
    if (m[3]) spans.push({ place: m[3], from: at });
  }
  return spans.filter((s) => s.to !== undefined);
}

export function doing(words) {
  const ours = /\[([^\]]*)\]/.exec(words)?.[1].split(' ').filter(Boolean) ?? [];
  if (ours.length) return ours.map((o) => o.replace(':', ' ')).join(', ');
  const longest = [...words.split('[')[0].matchAll(phase)].map((m) => [m[1], Number(m[2])]).filter(([n]) => n !== 'steps').sort((a, b) => b[1] - a[1])[0];
  return longest ? `nothing of ours by name; the engine's ${longest[0]} ${longest[1]}` : 'nothing by name';
}

export function stopsRead(log, text) {
  const spans = walked(text), found = Object.fromEntries(spans.map((s) => [s.place, { seconds: s.to - s.from, stops: [] }]));
  for (const l of log.split(/\r?\n/)) {
    const m = slow.exec(l);
    if (!m) continue;
    const real = Number(m[6]), span = spans.find((s) => real >= s.from && real <= s.to);
    if (span) found[span.place].stops.push({ ms: Number(m[1]) * 1000, after: real - span.from, sweeps: Number(m[4]), islands: Number(m[5]), doing: doing(m[2]) });
  }
  return found;
}

export function stopsSaid(found, name = '') {
  const lines = [];
  for (const place of places) {
    const f = found[place];
    if (!f) { lines.push(`STOPS ${name}${place}: NOT walked`); continue; }
    for (const s of f.stops) lines.push(`  ${place} ${s.after.toFixed(1).padStart(6)} s  ${s.ms.toFixed(0).padStart(4)} ms  ${s.doing}${s.sweeps ? `; ${s.sweeps} sweep(s) of litter` : ''}${s.islands ? `; ${s.islands} island(s) being made` : ''}`);
    lines.push(`STOPS ${name}${place}: ${f.stops.length} in ${f.seconds.toFixed(0)} s, the longest ${Math.max(0, ...f.stops.map((s) => s.ms)).toFixed(0)} ms`);
  }
  return lines.join('\n');
}
