// The litter a build leaves in the four places (tools/measure/litter.mjs): the LITTER lines a scripted player wrote (Measure/LitterTold.cs) read, and one line of one build's or of two builds' side by side.
export const places = ['home', 'city', 'castle', 'sea'];

const line = /LITTER (\w+): ([\d.]+) KB a second, ([\d.]+) sweeps a minute, the longest frame ([\d.]+) ms/;

export function litterRead(said) {
  const found = {};
  for (const l of said.split(/\r?\n/)) {
    const m = line.exec(l);
    if (m) found[m[1]] = { litter: Number(m[2]), sweeps: Number(m[3]), longest: Number(m[4]) };
  }
  return found;
}

export function litterLine(after, before) {
  const pair = (place, what, digits) => [before, after].filter(Boolean).map((run) => (run[place] ? run[place][what].toFixed(digits) : '?')).join(' > ');
  return places.map((p) => `${p} ${pair(p, 'litter', 0)} KB/s, ${pair(p, 'sweeps', 1)} sweeps/min, ${pair(p, 'longest', 0)} ms`).join(' | ');
}

export const notCounted = (run) => places.filter((p) => !run[p]);
