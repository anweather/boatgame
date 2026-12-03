// Which layer each piece of drawing is (T56, D20; tools/work/layers.txt): a path under unity/Assets/Boat/ to near, middle, far, sky or shared by the longest row that holds it, the checks each layer needs, and a list of changed files sorted by layer, those in no row named.
export const boat = 'unity/Assets/Boat/';

export const Layers = ['near', 'middle', 'far', 'sky', 'shared'];

export const checks = {
  near: ['the body and hands guards: node tools/check/guards.mjs body hands'],
  middle: ['the golden views of the islands: node tools/check/golden.mjs take, then compare (palm, village, hut, forest, wreck, beach views)'],
  far: ['the horizon set: node tools/views/views.mjs tools/views/far/horizon-views.txt <folder>', 'its rules: node tools/check/guards.mjs horizon-black horizon-flat horizon-haze horizon-near horizon-block'],
  sky: ['the horizon set: node tools/views/views.mjs tools/views/far/horizon-views.txt <folder>', 'its rules: node tools/check/guards.mjs horizon-black horizon-flat horizon-haze horizon-near horizon-block', 'the golden views: node tools/check/golden.mjs take, then compare'],
  shared: ['the quick scripted run: node tools/check/tour.mjs quick', 'the golden views: node tools/check/golden.mjs take, then compare'],
};

export function readRows(text) {
  const rows = [];
  for (const raw of text.split(/\r?\n/)) {
    const l = raw.trim();
    if (!l || l.startsWith('#')) continue;
    const [at, layers] = l.split(/\s+/);
    const named = (layers ?? '').split(',').filter(Boolean);
    for (const n of named) if (!Layers.includes(n)) throw new Error(`tools/work/layers.txt: no such layer ${n} (${at})`);
    if (!named.length) throw new Error(`tools/work/layers.txt: no layer for ${at}`);
    rows.push({ at, layers: named });
  }
  return rows;
}

export function layerOf(path, rows) {
  if (!path.startsWith(boat)) return null;
  const inner = path.slice(boat.length).replace(/\.meta$/, '');
  let best = null;
  for (const r of rows) {
    const holds = r.at.endsWith('/') ? inner.startsWith(r.at) : inner === r.at;
    if (holds && (!best || r.at.length > best.at.length)) best = r;
  }
  return best ? best.layers : [];
}

export const isFolderMeta = (path) => /\.meta$/.test(path) && !/\.[a-z]+\.meta$/i.test(path);

export function sorted(files, rows) {
  const by = Object.fromEntries(Layers.map((l) => [l, []]));
  const unlisted = [], outside = [];
  for (const f of files) {
    const l = layerOf(f, rows);
    if (l === null) outside.push(f);
    else if (l.length) for (const x of l) by[x].push(f);
    else if (!isFolderMeta(f) && !/\.md(\.meta)?$/.test(f)) unlisted.push(f);
  }
  const touched = Layers.filter((l) => by[l].length);
  return { by, touched, unlisted, outside };
}

export function checksFor(touched) {
  return [...new Set(touched.flatMap((l) => checks[l]))];
}
