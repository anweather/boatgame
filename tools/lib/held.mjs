// What a build holds in memory in each place (tools/measure/held.mjs): the bench's memory file (Measure/BenchMemory.cs), written by a scripted player's memory deeds, read place by place, and a table of one build or of two side by side.
export const places = ['home', 'near-village', 'castle', 'worn-island', 'home-again'];

const kinds = ['render targets', 'textures', 'meshes', 'shaders', 'sounds'];
const number = (text, what) => { const m = what.exec(text); return m ? Number(m[1]) : undefined; };

export function heldRead(said) {
  const found = {};
  for (const part of said.split(/^== /m).slice(1)) {
    const [name] = part.split(/\r?\n/, 1);
    const row = {
      'C# in use': number(part, /once collected: ([\d.]+) MB held/),
      'C# set aside': number(part, /mono heap ([\d.]+) MB/),
      'Unity in all': number(part, /total allocated ([\d.]+) MB/),
      'driver': number(part, /graphics driver ([\d.]+) MB/),
      'read twice': number(part, /main-memory copies\): \d+ meshes, ([\d.]+) MB/),
    };
    for (const kind of kinds) row[kind] = number(part, new RegExp(`^${kind}: \\d+ of them, ([\\d.]+) MB`, 'm'));
    found[name.trim()] = row;
  }
  return found;
}

export const rows = ['C# in use', 'C# set aside', 'Unity in all', 'driver', ...kinds, 'read twice'];

export function heldTable(after, before) {
  const cell = (run, place, row) => (run[place]?.[row] === undefined ? '?' : run[place][row].toFixed(0));
  const lines = [['MB', ...places], ...rows.map((row) => [row, ...places.map((p) => [before, after].filter(Boolean).map((run) => cell(run, p, row)).join(' > '))])];
  const wide = lines[0].map((_, k) => Math.max(...lines.map((l) => l[k].length)));
  return lines.map((l) => l.map((c, k) => (k ? c.padStart(wide[k]) : c.padEnd(wide[k]))).join('  ')).join('\n');
}

export function grew(run) {
  const was = run.home?.['C# in use'], is = run['home-again']?.['C# in use'];
  return was === undefined || is === undefined ? undefined : is - was;
}

export const notWeighed = (run) => places.filter((p) => !run[p]);
