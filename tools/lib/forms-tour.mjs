// The tour that records the shaders' forms on the PC (tools/measure/play/forms-tour.mjs, unity/docs/first-met.md), its plain half: the starts it makes and what each does, a start file's switches read, how many forms each place added, and which lists are kept with the build.
import { cloudLines, caveLines } from '../make/three-cities.mjs';
import { readForms } from './firstmet.mjs';

export const dearFrom = 5;

export const starts = [
  { name: 'home', file: 1, first: 'home', minutes: 15, tried: 'measure/land/tries/home-recorded.txt' },
  { name: 'castle-town', file: 2, first: 'castle-town-bay', minutes: 15, tried: 'measure/play/tour/castle-town.isle.txt' },
  { name: 'castle-isle', file: 3, first: 'castle-isle', minutes: 15, tried: 'measure/play/tour/castle-isle.isle.txt' },
  { name: 'valley', file: 4, first: 'river-mouth', minutes: 15, tried: 'measure/play/tour/valley.isle.txt' },
  { name: 'clouds', file: 5, first: 'above-the-clouds', minutes: 15, flag: '-cap-town-try', lines: (read) => cloudLines(JSON.parse(read('docs/design/studies/city-from-ground/quarters/peak/views.json')).seen) },
  { name: 'cave', file: 6, first: 'in-the-cave', minutes: 20, flag: '-cap-town-try', lines: (read) => caveLines(JSON.parse(read('tools/dark-bench/hollow-views.json')).views) },
  { name: 'under-the-sea', file: 7, first: 'under-the-sea', minutes: 10, flag: '-the-deep-try' },
  { name: 'views', file: 1, first: 'weather', minutes: 35, bench: 'weather,far,dusk,storm,night,near-village,under,places,ship-and-spells' },
  { name: 'cities', file: 1, first: 'before-the-cities', minutes: 50, tried: 'measure/land/tries/cities-recorded.txt' },
  { name: 'isles', file: 1, first: 'before-the-isles', minutes: 45, tried: 'measure/play/tour/isles.txt' },
  { name: 'gorge', file: 1, first: 'gorge', minutes: 10, tried: 'measure/land/tries/gorge-recorded.txt' },
  { name: 'rocks-at-sea', file: 1, first: 'rocks-at-sea', minutes: 25, tried: 'measure/land/tries/first-trip.txt', needs: '-sea-on-the-way' },
  { name: 'last-boat', file: 1, first: 'last-boat', minutes: 12, tried: 'measure/play/tour/last-boat.txt', needs: '-last-boat' },
];

export function switchesOf(startFile) {
  const m = /"%~dp0Boat\.exe"\s+([^\r\n]*)/.exec(startFile);
  if (!m) throw new Error('no start of Boat.exe in this start file');
  const words = m[1].match(/"[^"]*"|\S+/g) ?? [], left = [];
  for (let i = 0; i < words.length; i++) if (['-save-folder', '-logFile'].includes(words[i])) i++; else if (words[i] !== '-new-game') left.push(words[i]);
  return left;
}

export function argsOf(start, switches, { folder, tried }) {
  const does = start.bench ? ['-bench', `${folder}/bench.csv`, '-bench-settle', '2', '-bench-seconds', '2'] : [start.flag ?? '-home-try', tried ?? folder];
  return [...switches, ...(start.needs ? [start.needs] : []), '-detail', '2', '-forms-tour', start.first, '-record-forms', folder, ...(start.bench ? [start.bench] : []), ...does];
}

const line = (text) => text.split(/\r?\n/).filter((l) => l && !l.startsWith('#'));
const msOf = (l) => Number(l.split(' | ')[4] ?? 0) || 0;

export function counted(places, dear = dearFrom) {
  const known = new Set();
  return places.map(({ start, name, text }) => {
    const forms = line(text).map((l) => ({ key: readForms(l)[0].key, ms: msOf(l) })), fresh = forms.filter((f) => !known.has(f.key));
    for (const f of fresh) known.add(f.key);
    const sum = (list) => list.reduce((n, f) => n + f.ms, 0);
    return { start, name: name.replace(/^\d+-/, ''), drawn: forms.length, added: fresh.length, ms: sum(fresh), dear: fresh.filter((f) => f.ms > dear).length, dearMs: sum(fresh.filter((f) => f.ms > dear)), begins: /^01-/.test(name), whole: sum(forms), text };
  });
}

export function kept(rows) {
  return rows.filter((r) => r.drawn > 0 && (r.added > 0 || r.begins)).map((r, i) => ({ file: `${String(i + 1).padStart(2, '0')}-${r.name}.forms.txt`, text: r.text }));
}

export function told(rows) {
  const ms = (n) => n.toFixed(0), all = (of) => rows.reduce((n, r) => n + r[of], 0);
  return [
    `| place | start | forms it adds | the driver's ms | over ${dearFrom} ms | their ms |`, '|---|---|---|---|---|---|',
    ...rows.map((r) => `| ${r.name} | ${r.start} | ${r.added}${r.added ? '' : r.begins ? ' (kept: a game can begin here)' : ' (adds nothing: left out)'} | ${ms(r.ms)} | ${r.dear} | ${ms(r.dearMs)} |`),
    `${all('added')} forms, ${ms(all('ms'))} ms of the driver's in all; ${all('dear')} of them over ${dearFrom} ms, ${ms(all('dearMs'))} ms: the dark at a start is kept for those and for the nearest place's, five seconds at most`,
    ...rows.filter((r) => r.begins).map((r) => `a start at ${r.name}: ${ms(r.whole + all('dearMs') - rows.filter((o) => o === r).reduce((n, o) => n + o.dearMs, 0))} ms behind the dark, if this machine's driver has kept nothing`),
  ];
}
