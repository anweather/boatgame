// The tour that records the shaders' forms on the PC (tools/measure/play/forms-tour.mjs, unity/docs/first-met.md), its plain half: the starts it makes and what each does, a start file's switches read, a form's name kept to the words its pass knows, how many forms each place added, and which lists are kept with the build.
import { cloudLines, caveLines } from '../make/three-cities.mjs';
import { readForms, sceneCities } from './firstmet.mjs';
import { byName, crossed, lineOf } from './forms-where.mjs';

export const dearFrom = 5;
export const doneByItself = /^CITY LOOKS done/m;

export const starts = [
  { name: 'home', file: 1, begins: true, first: 'home', minutes: 15, tried: 'measure/land/tries/home-recorded.txt' },
  { name: 'castle-town', file: 2, begins: true, first: 'castle-town-bay', minutes: 15, tried: 'measure/play/tour/castle-town.isle.txt' },
  { name: 'castle-isle', file: 3, begins: true, first: 'castle-isle', minutes: 15, tried: 'measure/play/tour/castle-isle.isle.txt' },
  { name: 'valley', file: 4, begins: true, first: 'river-mouth', minutes: 15, tried: 'measure/play/tour/valley.isle.txt' },
  { name: 'great-fall', file: 10, begins: true, first: 'great-fall-shore', minutes: 15, tried: 'measure/play/tour/great-fall.isle.txt', needs: '-great-fall' },
  { name: 'plank-walk', file: 12, begins: true, first: 'plank-walk-sea', minutes: 15, tried: 'measure/play/tour/plank-walk.isle.txt', needs: '-plank-walks' },
  { name: 'dam', file: 13, begins: true, first: 'dam-offshore', minutes: 15, tried: 'measure/play/tour/dam.isle.txt', needs: '-dam-isle' },
  { name: 'clouds', file: 5, begins: true, first: 'above-the-clouds', minutes: 15, flag: '-cap-town-try', lines: (read) => cloudLines(JSON.parse(read('docs/design/studies/city-from-ground/quarters/peak/views.json')).seen) },
  { name: 'cave', file: 6, begins: true, first: 'in-the-cave', minutes: 20, flag: '-cap-town-try', lines: (read) => caveLines(JSON.parse(read('tools/dark-bench/hollow-views.json')).views) },
  { name: 'under-the-sea', file: 7, begins: true, first: 'under-the-sea', minutes: 10, flag: '-the-deep-try' },
  { name: 'views', file: 1, first: 'weather', minutes: 35, bench: 'weather,far,dusk,storm,night,near-village,under,places,ship-and-spells' },
  { name: 'cities', file: 1, first: 'before-the-cities', minutes: 50, tried: 'measure/land/tries/cities-recorded.txt' },
  ...sceneCities.map((at) => ({ name: `city-${at.split(':')[0]}`, file: 1, first: `city-${at.split(':')[0]}`, minutes: 20, city: at })),
  { name: 'isles', file: 1, first: 'before-the-isles', minutes: 45, tried: 'measure/play/tour/isles.txt' },
  { name: 'gorge', file: 1, first: 'gorge', minutes: 10, tried: 'measure/land/tries/gorge-recorded.txt' },
  { name: 'rocks-at-sea', file: 1, first: 'rocks-at-sea', minutes: 30, tried: 'measure/play/tour/rocks-at-sea.txt', needs: '-sea-on-the-way' },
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
  const does = start.city ? ['-city', '-city-at', start.city, '-city-looks', folder] : start.bench ? ['-bench', `${folder}/bench.csv`, '-bench-settle', '2', '-bench-seconds', '2'] : [start.flag ?? '-home-try', tried ?? folder];
  return [...switches, ...(start.needs ? [start.needs] : []), '-detail', '2', '-forms-tour', start.first, '-record-forms', folder, ...(start.bench ? [start.bench] : []), ...does];
}

const line = (text) => text.split(/\r?\n/).filter((l) => l && !l.startsWith('#'));
const msOf = (l) => Number(l.split(' | ')[4] ?? 0) || 0;

const heardAs = /^Uploaded shader variant to the GPU driver: (.+?)(?: \(instance [^)]*\))?, pass: (.*?), stage: (\w+), keywords (.*?), time: ([\d.eE+-]+) ms/;
const ordinal = (a, b) => (a < b ? -1 : a > b ? 1 : 0);

export function listed(heard) {
  const made = [];
  for (const vertexAlone of [false, true]) {
    for (const h of heard) {
      if ((h.stage === 'vertex') !== vertexAlone) continue;
      const same = (m) => m.shader === h.shader && m.pass === h.pass;
      let form = made.find((m) => same(m) && m.on.join(' ') === h.on.join(' ')) ?? (vertexAlone ? made.find((m) => same(m) && h.on.every((w) => m.on.includes(w))) : undefined);
      if (!form) made.push(form = { shader: h.shader, pass: h.pass, on: h.on, ms: 0 });
      form.ms += h.ms;
    }
  }
  return made;
}

export function heardIn(log) {
  const places = new Map();
  let heard = [];
  for (const l of log.split(/\r?\n/)) {
    const said = heardAs.exec(l), ends = /^FORMS (\d\d-[^:]+): \d+ forms not drawn before/.exec(l);
    if (said) heard.push({ shader: said[1].trim(), pass: said[2].trim().toUpperCase(), stage: said[3], on: said[4].startsWith('<') ? [] : [...new Set(said[4].split(' ').filter(Boolean))].sort(ordinal), ms: Number(said[5]) });
    if (ends) { places.set(ends[1], listed(heard)); heard = []; }
  }
  return places;
}

export function filled(text, name, log) {
  if (line(text).length) return text;
  const heads = text.split(/\r?\n/).filter((l) => l.startsWith('#')), forms = heardIn(log).get(name) ?? [];
  return `${[...heads, ...forms.map(lineOf)].join('\n')}\n`;
}

export function trimmed(text, declaredBy) {
  const forms = new Map(), heads = text.split(/\r?\n/).filter((l) => l.startsWith('#'));
  for (const l of line(text)) {
    const [shader, pass, words] = l.split(' | '), declared = declaredBy(shader, pass), on = words === '-' ? [] : words.split(' ').filter((w) => !declared || declared.has(w)), key = `${shader} | ${pass} | ${on.join(' ')}`;
    forms.set(key, { shader, pass, on, ms: (forms.get(key)?.ms ?? 0) + msOf(l) });
  }
  return `${[...heads, ...[...forms.values()].map(lineOf)].join('\n')}\n`;
}

export function counted(places, dear = dearFrom) {
  const known = new Set(), begin = new Set(starts.filter((s) => s.begins).map((s) => s.name));
  return places.map(({ start, name, text }) => {
    const forms = line(text).map((l) => ({ key: readForms(l)[0].key, ms: msOf(l) })), fresh = forms.filter((f) => !known.has(f.key));
    for (const f of fresh) known.add(f.key);
    const long = fresh.filter((f) => f.ms > dear), sum = (list) => list.reduce((n, f) => n + f.ms, 0);
    return { start, name: name.replace(/^\d+-/, ''), forms, long, drawn: forms.length, added: fresh.length, ms: sum(fresh), dear: long.length, dearMs: sum(long), begins: /^01-/.test(name) && begin.has(start), text };
  });
}

export function inTheDark(row, rows) {
  const all = new Map([...rows.flatMap((r) => r.long), ...row.forms].map((f) => [f.key, f.ms]));
  return [...all.values()].reduce((n, ms) => n + ms, 0);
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
    ...rows.filter((r) => r.begins).map((r) => `a start at ${r.name}: ${ms(inTheDark(r, rows))} ms behind the dark, if this machine's driver has kept nothing`),
  ];
}

export function addedByName(rows, { declaredBy, variantsOf }, seldom) {
  const forms = new Map();
  for (const r of rows) for (const l of line(r.text)) { const [shader, pass, , , ms] = l.split(' | '), f = readForms(l)[0]; if (!forms.has(f.key)) forms.set(f.key, { shader, pass, on: f.on, key: `${shader} | ${pass} | ${f.on.join(' ') || '-'}`, ms: Number(ms) || 0 }); }
  const head = rows[0].text.split('\n').filter((l) => l.startsWith('# card') || l.startsWith('# game')), kind = /^# ([^,]+),/.exec(rows[0].text)[1];
  const listed = (name, made) => ({ start: 'by name', name: `02-${name}`, text: `${[`# ${kind}, ${name}: shader | pass | keywords | kept | the driver's ms`, ...head, ...made.map(lineOf)].join('\n')}\n` });
  return [listed('the-weathers-turns', crossed([...forms.values()], declaredBy)), listed('seldom-met', byName(seldom, variantsOf))];
}
