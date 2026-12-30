// The plain parts of tools/cities/make-city.mjs (#1794): what was asked on the command line, and what the bench said of people and weight put as promises beside the planner's own.
const MostTriangles = 900;

export function asked(args) {
  const rest = [...args], o = { seed: 0, seeds: 1, pictures: true, today: false, size: '800x450' };
  const value = (name) => {
    const i = rest.indexOf(`--${name}`);
    if (i < 0) return undefined;
    if (i + 1 >= rest.length) throw new Error(`--${name} needs a value`);
    return rest.splice(i, 2)[1];
  };
  const flag = (name) => {
    const i = rest.indexOf(`--${name}`);
    return i >= 0 && rest.splice(i, 1).length > 0;
  };
  for (const name of ['seed', 'seeds']) {
    const said = value(name);
    if (said === undefined) continue;
    if (!(Number.isInteger(Number(said)) && Number(said) > 0)) throw new Error(`--${name} is a whole number over nought, not ${said}`);
    o[name] = Number(said);
  }
  o.out = value('out');
  o.town = value('town');
  o.size = value('size') ?? o.size;
  o.pictures = !flag('no-pictures');
  o.today = flag('today');
  o.life = flag('life-first');
  [o.begin, o.theme, o.from] = [flag('new'), value('theme'), value('from')];
  const strange = rest.find((r) => r.startsWith('--'));
  if (strange) throw new Error(`no option ${strange}`);
  if (rest.length !== 1) throw new Error('say one recipe: node tools/cities/make-city.mjs <recipe.json or kind> [--seed n]');
  if (o.begin && !(o.theme && o.from)) throw new Error('a new city needs --theme <the kit> and --from <the kind on the nearest sort of ground>');
  return { ...o, recipe: rest[0] };
}

export const minutes = (ms) => (ms < 60000 ? `${(ms / 1000).toFixed(0)} s` : `${Math.floor(ms / 60000)} min ${String(Math.round((ms % 60000) / 1000)).padStart(2, '0')} s`);

export function peopleOf(said, when) {
  const line = said.split('\n').find((l) => l.startsWith('people free: '));
  if (!line) return { name: `people ${when} stand free`, found: 'not asked: nobody was laid', wrong: ['the bench said nothing of people'] };
  const [found, ...wrong] = line.slice('people free: '.length).split('; ');
  return { name: `people ${when} stand free`, found, wrong };
}

const CityParts = /^(City|Ships|Walls|Plain|Block|People|Furniture( \d+)?|Houses( of .*)?|Things( of .*)?)$/;

function asTheGameDraws(said) {
  const each = [...said.matchAll(/^weighed as the game draws it, (.+?): ([\d.]+) thousand: (.*)$/gm)].map((m) => ({ eye: m[1], thousand: Number(m[2]), by: m[3] }));
  if (!each.length) return null;
  const rest = Math.max(0, ...said.split('\n').filter((l) => /dots at \d+ lines: /.test(l)).map((l) => l.match(/dots at \d+ lines: (.*)$/)[1].split(', ').map((p) => p.match(/^(.*) ([\d.]+)\/([\d.]+)\/([\d.]+)$/)).filter((m) => m && !CityParts.test(m[1])).reduce((n, m) => n + Number(m[2]) + Number(m[3]) + Number(m[4]), 0)));
  const most = each.reduce((a, b) => (b.thousand > a.thousand ? b : a)), all = most.thousand + rest;
  return { name: 'thousand triangles the game draws in a view', found: `${all.toFixed(0)} the most (${most.eye}), ${rest.toFixed(0)} of them plants and ground things`, wrong: all > MostTriangles ? [`${all.toFixed(0)} thousand, more than ${MostTriangles}: ${most.by}`] : [] };
}

export function weightOf(said) {
  const drawn = asTheGameDraws(said);
  if (drawn) return drawn;
  const each = said.split('\n').filter((l) => /; triangles near \d/.test(l)).map((l) => {
    const by = l.match(/dots at \d+ lines: (.*)$/)?.[1] ?? '';
    const plants = [...l.matchAll(/(?:near|middle|far) (\d+)/g)].reduce((n, m) => n + Number(m[1]), 0) / 1000;
    return { eye: l.match(/-(\w+)\.png/)?.[1], thousand: plants, by };
  });
  if (!each.length) return { name: 'thousand triangles standing in a view', found: 'no picture', wrong: ['no picture was drawn'] };
  const most = each.reduce((a, b) => (b.thousand > a.thousand ? b : a)), mean = each.reduce((n, e) => n + e.thousand, 0) / each.length;
  return { name: 'thousand triangles standing in a view', found: `${mean.toFixed(0)} on average, ${most.thousand.toFixed(0)} the most (${most.eye})`, wrong: most.thousand > MostTriangles ? [`${most.eye} draws ${most.thousand.toFixed(0)} thousand, more than ${MostTriangles}: ${most.by}`] : [] };
}

export function tableOf(promises) {
  const wide = Math.max(...promises.map((p) => p.name.length));
  return promises.map((p) => `${p.wrong.length ? `${p.wrong.length} wrong`.padEnd(9) : 'ok'.padEnd(9)} ${p.name.padEnd(wide)}  ${p.found}${p.wrong.slice(0, 6).map((w) => `\n${' '.repeat(12)}- ${w}`).join('')}${p.wrong.length > 6 ? `\n${' '.repeat(12)}- and ${p.wrong.length - 6} more` : ''}`).join('\n');
}
