// Asking a world in plain words: what is known of each island as short facts, and a question read into the things wanted, how many, and near where. It decides nothing about the game: every fact is one the game's code told.
const few = { a: 1, an: 1, one: 1, two: 2, three: 3, four: 4, five: 5, six: 6, seven: 7, eight: 8, nine: 9, ten: 10 };
const small = new Set('a an the of with that has have having and on in at is are which any some island islands isle isles me show find where there closest nearest near to by from its it'.split(' '));
const alike = [
  [/\bwaterfalls?\b|\bfalls\b/, ['waterfall', 'falls']],
  [/\btarns?\b|\bhill lakes?\b|\blakes?\b/, ['lake']],
  [/\bbig\b|\bhuge\b|\blarge\b/, ['large', 'huge', 'broad', 'vast']],
  [/\btiny\b|\bislet\b/, ['islet']],
  [/\bsmall\b(?! village)/, ['small', 'islet']],
  [/\bdinosaurs?\b/, ['dinosaurs']],
  [/\broc\b|\bgiant birds?\b/, ['giant bird']],
  [/\bunicorns?\b/, ['tracks that glow']],
  [/\bpeople\b|\bpeopled\b|\blived in\b/, ['farmstead', 'hamlet', 'village', 'city']],
];
export const OnACliff = { within: 40, tall: 8, high: 8, under: 60 };

const plain = (s) => String(s ?? '').toLowerCase().replace(/[^a-z0-9' ]+/g, ' ').replace(/\s+/g, ' ').trim();
const stem = (w) => (w.length > 3 ? w.replace(/'s$/, '').replace(/ies$/, 'y').replace(/(?<!s)s$/, '') : w);

export function factsOf(island, made) {
  const facts = [];
  const add = (what, about, at) => facts.push({ what, words: plain(about).split(' ').map(stem), at });
  add(island.kind, `${island.name} ${island.kind} ${island.biome ?? ''} ${island.scale ?? ''} ${island.form ?? ''} ${island.sea ?? ''}`);
  if (island.city) add(island.cityKind, `${island.cityKind} ${island.city} great city`);
  for (const l of island.legends ?? []) add(l, l);
  if (!made) return facts;
  for (const s of made.sites ?? []) {
    const f = { x: s.x, z: s.z, site: s };
    add(s.name, `${s.name} ${s.id} ${s.home ?? ''} ${s.people ? `${s.people} people` : ''}`, f);
    for (const p of s.parts ?? []) add(`${s.name}: ${p}`, p, f);
  }
  if (made.gorge) add(`a gorge, its falls ${made.gorge.drop} m high`, 'gorge falls waterfall rope bridge', made.gorge);
  for (const l of made.lakes ?? []) add(`a hill lake, ${l.high} m up, ${l.deep} m deep`, 'hill lake', l);
  for (const s of made.sights ?? []) add(s.name, `${s.name} ${s.id}`, s);
  if (made.rivers?.length) add('a river', 'river stream', { x: made.rivers[0][0][0], z: made.rivers[0][0][1] });
  if (made.cliffs?.length) add(`${made.rock} cliffs, ${made.cliffs[0].tall} m`, `${made.rock} cliff cliffs`, made.cliffs[0]);
  if (made.ship) add(made.ship.quay ? 'a quay a ship can lie at' : `an anchorage for the ship, ${made.ship.row} m to row`, 'ship anchorage quay', made.ship);
  for (const [name, list] of [['grows', made.plants], ['lives there', made.animals], ['ashore', made.ashore], ['goods', made.goods], ['fish', made.fish], ['wrecks', made.wrecks]])
    for (const p of list ?? []) add(`${p} (${name})`, `${p} ${name === 'wrecks' ? 'wreck' : ''}`);
  return facts;
}

export function read(question, places = []) {
  let q = ` ${plain(question)} `;
  const out = { most: 12, near: null, wants: [], higher: 0, rockfall: false, cliff: false };
  const count = q.match(/\b(?:nearest|closest|first) (\w+)\b/) ?? q.match(/\b(\d+|two|three|four|five|six|seven|eight|nine|ten) (?:nearest|closest|islands?)\b/);
  const n = count && (few[count[1]] ?? Number(count[1]));
  if (n > 0) {
    out.most = n;
    q = q.replace(` ${count[1]} `, ' ');
  }
  const near = q.match(/\b(?:near|nearest to|closest to|by|round|around) (?:to )?(?:the )?(.+?) $/);
  if (near) {
    const asked = plain(near[1]);
    const at = asked === 'here' ? { name: 'here', here: true } : places.find((p) => p.names.some((m) => plain(m) === asked)) ?? places.find((p) => p.names.some((m) => plain(m).includes(asked)));
    if (at) {
      out.near = at;
      q = q.slice(0, near.index) + ' ';
    }
  }
  const higher = q.match(/\b(?:higher|taller|over|above|more) (?:than )?(\d+)(?: ?m(?:etres)?\b(?: high| tall)?)?/);
  if (higher) {
    out.higher = Number(higher[1]);
    q = q.replace(higher[0], ' ');
  }
  if (/\b(rock ?falls?|fallen rock|fresh falls?)\b/.test(q)) {
    out.rockfall = true;
    q = q.replace(/\b(fresh )?(rock ?falls?|fallen rock|falls?)\b/g, ' ').replace(/\bfresh\b/, ' ');
  }
  if (/\bon (a|the) cliffs?\b/.test(q)) {
    out.cliff = true;
    q = q.replace(/\bon (a|the) cliffs?\b/, ' ');
  }
  for (const phrase of q.split(/\bwith\b|\band\b|\bthat has\b|\bwhich has\b|,/)) {
    let p = ` ${phrase} `;
    for (const [seen, any] of alike)
      if (seen.test(p)) {
        out.wants.push(any.map((a) => a.split(' ').map(stem)));
        p = p.replace(new RegExp(seen.source, 'g'), ' ');
      }
    const words = p.split(' ').filter((w) => w && !small.has(w)).map(stem);
    if (words.length) out.wants.push([words]);
  }
  return out;
}

const holds = (fact, any) => any.some((words) => words.every((w) => fact.words.includes(w)));

export const underACliff = (s) => s?.cliff !== undefined && s.cliff <= OnACliff.under && s.cliffTall >= OnACliff.tall;

export const onACliff = (s) => s?.cliff !== undefined && s.cliff <= OnACliff.within && s.cliffTall >= OnACliff.tall && s.high >= OnACliff.high;

export function answers(asked, island, made) {
  const facts = factsOf(island, made), found = [];
  if (asked.higher && !((made?.highest ?? island.peak ?? island.high ?? 0) > asked.higher)) return null;
  if (asked.higher) found.push({ what: `${Math.round(made?.highest ?? island.peak ?? island.high)} m high` });
  if (asked.rockfall && !made?.cliffs?.length) return null;
  let cliff = !asked.cliff;
  for (const any of asked.wants) {
    const stands = asked.under ? underACliff : onACliff;
    const fits = facts.filter((f) => holds(f, any)), best = asked.cliff ? fits.find((f) => stands(f.at?.site)) ?? fits[0] : fits[0];
    if (!best) return null;
    if (stands(best.at?.site)) cliff = true;
    found.push(best);
  }
  if (!cliff) return null;
  return found;
}
