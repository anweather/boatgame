// Makes the walk page: for each place asked for (or every one in places.json) runs the maker (Maker/, plain C#) unless its files are there already, joins its streams with the lights, looks and place's own words into one packet, and lays the page's folder out ready to be put online: index.html and its few files, and for each place its packet, gzipped, in base64, cut into .json files of under 1 MB. Usage: node tools/walk-page/make.mjs [--only key,key] [--again (made anew)] [--build (the maker too)] [--looks (the colours alone laid anew in the places already in the made page)] [--out folder] [--list file (another list of places than places.json: a page of its own)].
import { execFileSync } from 'node:child_process';
import { copyFileSync, cpSync, existsSync, mkdirSync, readFileSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { gunzipSync, gzipSync } from 'node:zlib';
import { Town } from './page/town.js';
import { shaded } from './shade.mjs';
import { castOf, lifeOf } from './ways.mjs';
import { linear, materials, skyLight, toSun, workbench } from '../kit-bench/lib.mjs';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), boat = join(root, 'unity/Assets/Boat');
const Most = 939996, PaintMost = 245000;

export function hourOf(light, usual) {
  const n = (v) => String(v).split(',').map(Number), l = { ...usual };
  if (light.sun) [l.sunHigh, l.sunFrom] = n(light.sun);
  if (light['sun-colour']) l.sunColour = n(light['sun-colour']);
  if (light['sun-strength']) l.sunStrength = Number(light['sun-strength']);
  if (light.zenith) l.high = n(light.zenith);
  if (light.behind) l.low = n(light.behind);
  for (const k of ['sky', 'side', 'ground', 'high', 'low', 'glow']) if (light[k]) l[k] = n(light[k]);
  const high = l.high ?? l.behind, low = l.low ?? l.behind, strong = l.sunColour.map((c) => linear(c) * l.sunStrength), sun = toSun(l), sky = skyLight(l);
  return {
    sunHigh: l.sunHigh, sunFrom: l.sunFrom, sunLight: strong, ...sky, high: high.map(linear), low: low.map(linear),
    glow: l.glow ? l.glow.map(linear) : strong.map((c) => c * 0.3 * Math.max(0.35, 1 - 1.6 * sun[1])), haze: light.haze ? [...n(light.haze), 25].slice(0, 2) : [900, 60],
    lit: Number(light.lit ?? 0), shade: Number(light.shade ?? 0.22), indoors: light.indoors ? n(light.indoors) : null, clouds: light.clouds ? n(light.clouds) : [0, 0, 0, 0],
    sea: light.sea ? n(light.sea) : null, folk: light.hour === 'dusk' || light.hour === 'evening' ? 'dusk' : 'noon', mist: light.mist ? n(light.mist) : [0, 0], stars: light.stars ? n(light.stars) : [0, 0], ...(light.tint ? { tint: n(light.tint) } : {}), ...(light.ember ? { ember: n(light.ember) } : {}),
  };
}

export function figuresOf(place) {
  const views = JSON.parse(readFileSync(join(root, place.views), 'utf8')).views.filter((v) => !v.in && (v.key ?? place.key) === place.key);
  return views.flatMap((v) => v.figures ?? []).map((f) => `figure=${f}`);
}

const indoorsBy = { noon: [0.9, 0.8, 0.25, 0.25], low: [1.4, 1.8, 0.2, 0.3], dusk: [2.4, 3.6, 0, 0.4] };

function looksOf(looks) {
  const laid = materials(boat);
  return looks.map((l) => {
    const own = l.colour.map(linear);
    if (!l.paint) return [...own, 0.15, l.glow, l.burns ? 1 : 0];
    const kept = Math.max(0.06, 1 - l.glow), burns = l.burns && l.glow;
    return [...own.map((c) => (burns ? c * kept : c)), (laid[l.paint] ?? laid.Stone).smoothness, burns ? l.glow / kept : l.glow, l.burns ? 1 : 0];
  });
}

export function folkFiles(city = '') {
  return readdirSync(join(here, 'people', city)).filter((f) => f.endsWith('.json')).sort();
}

export function looksOfFolk(city = '') {
  const all = gunzipSync(Buffer.concat(folkFiles(city).map((f) => Buffer.from(JSON.parse(readFileSync(join(here, 'people', city, f), 'utf8')), 'base64')))), said = JSON.parse(all.subarray(4, 4 + all.readUInt32LE(0)).toString());
  return { builds: said.builds.map((b) => b.name), looks: said.looks, own: !!city };
}

export function birdsOf(key) {
  const file = join(here, 'birds.json');
  return (existsSync(file) ? JSON.parse(readFileSync(file, 'utf8'))[key] : null) ?? [];
}

function laid(parts) {
  let at = 0;
  const head = Buffer.from(JSON.stringify(Object.fromEntries(parts.map((p) => {
    const from = at;
    at += p.bytes.length;
    return [p.name, [from, p.bytes.length]];
  })))), size = Buffer.alloc(4);
  size.writeUInt32LE(head.length);
  return Buffer.concat([size, head, ...parts.map((p) => p.bytes)]);
}

function isled(facts, place, isle, parts) {
  const { kinds, grain, rise, places: many } = facts.flora, p = parts.find((q) => q.name === 'flora-places').bytes, wide = (k, i) => p[k * many + i] | (p[(k + 3) * many + i] << 8), stood = (want) => kinds.filter((k) => want.test(k.name)).flatMap((k) => Array.from({ length: k.count }, (_, n) => {
    const i = k.first + n;
    return [wide(0, i) / grain, wide(1, i) / rise - 40, wide(2, i) / grain, (p[9 * many + i] / 255) * k.most];
  })), round = (v) => v.map((x) => Math.round(x * 100) / 100), box = isle.fine, inside = ([x, , z], by = 0) => x > box.x - by && z > box.z - by && x < box.x + (box.wide - 1) * box.step + by && z < box.z + (box.deep - 1) * box.step + by, apart = (list, far) => list.reduce((kept, q) => (kept.some((o) => Math.hypot(o[0] - q[0], o[2] - q[2]) < far) ? kept : [...kept, q]), []);
  if (place.heats) facts.heat = apart(stood(new RegExp(place.heats.over)).filter((q) => inside(q, 30)), place.heats.apart).map((q) => round([q[0], q[1], q[2], place.heats.wide]));
  if (place.steams) facts.smokes.push(...apart(stood(new RegExp(place.steams.over)).filter((q) => inside(q, 60)), place.steams.apart).map((q, i) => round([q[0], q[1] + 0.2 * q[3], q[2], 0.32 * q[3], place.steams.high * (0.7 + 0.6 * ((i * 0.618) % 1)), place.steams.leans, place.steams.pale ?? 1, 0])));
  if (place.canopies) facts.canopies.push(...stood(new RegExp(place.canopies.over)).filter((q) => inside(q, 8)).map((q) => round([q[0], q[1] + place.canopies.up * q[3], q[2], place.canopies.wide * q[3]])));
  const trail = isle.trail.flat(), beside = (q) => Math.min(...trail.map((p) => Math.hypot(p[0] - q[0], p[2] - q[2])));
  if (place.flocks) facts.flocks.push(...place.flocks);
  for (const k of ['motes', 'whale', 'strings']) if (place[k]) facts[k] = place[k];
  if (place.snails) {
    const caps = stood(new RegExp(place.snails.over)).map((q) => [beside(q), q]).filter(([d]) => d > 0.7 && d < place.snails.within).sort((a, b) => a[0] - b[0]), step = Math.max(1, Math.floor(caps.length / place.snails.many));
    facts.snails = caps.filter((_, i) => i % step === 0).map(([, q], i) => {
      const r = (n) => (((i + 1) * 0.7548 * n) % 1 + 1) % 1;
      return i % 5 < 3 ? { at: round(q), on: q[3], round: Math.round(60 * q[3] * (0.8 + 0.4 * r(3))) / 1000, drop: 0.35, quick: 0.05 * (i % 2 ? 1 : -1), size: Math.round(1000 * (0.19 + 0.08 * r(7))) / 1000 } : { at: round(q), way: Math.round(628 * r(5)) / 100, long: 1.1 + Math.round(10 * r(2)) / 10, quick: 0.012, size: Math.round(1000 * (0.17 + 0.11 * r(7))) / 1000 };
    });
  }
  for (const g of place.gleams ?? []) facts.lamps.push(...(g.at ?? apart(stood(new RegExp(g.over)).filter((q) => inside(q) && (!g.within || beside(q) < g.within)), g.apart)).map((q) => ({ at: round([q[0], q[1] + g.up, q[2]]), size: g.size, colour: g.colour, much: g.much })));
}

const sung = (which) => ({ notes: JSON.parse(readFileSync(join(here, 'heard-song.json'), 'utf8'))[which] });

export async function packet(folder, place) {
  const facts = JSON.parse(readFileSync(join(folder, 'facts.json'), 'utf8')), views = JSON.parse(readFileSync(join(root, place.views), 'utf8'));
  const usual = workbench(readFileSync(join(boat, 'Scripts/Kit/Editor/WorkbenchPart.cs'), 'utf8'));
  facts.hours = Object.fromEntries(['noon', 'low', 'dusk'].map((h) => {
    const said = place.lights?.[h] ?? h, light = typeof said === 'string' ? views.lights[said] : { ...views.lights[said.of], ...said };
    const made = hourOf(light ?? views.lights.noon, usual);
    return [h, { ...made, folk: h === 'dusk' ? 'dusk' : 'noon', indoors: made.indoors ?? indoorsBy[h], lit: Math.min(made.lit, place.litMost ?? 2.5) }];
  }));
  if (place.lights?.after) facts.hours.after = place.lights.after.map((own) => {
    const made = hourOf({ ...views.lights[own.of], ...own }, usual);
    return { ...made, at: own.at, folk: 'dusk', indoors: made.indoors ?? indoorsBy.dusk };
  });
  if (place.lampsCast) for (const l of facts.lamps) if (l.size > place.lampsCast.over) Object.assign(l, { wide: place.lampsCast.wide, cast: place.lampsCast.cast });
  if (place.lights?.before) facts.hours.before = place.lights.before.map((own) => ({ ...hourOf({ ...views.lights[own.of], ...own }, usual), at: own.at, folk: 'noon', indoors: indoorsBy.low }));
  for (const k of ['bowl', 'pour', 'bank']) if (place[k]) facts[k] = place[k];
  if (place.lanterns === false) facts.shines = facts.shines.filter((s) => s[7] !== 1);
  if (!place.balls) facts.shines = facts.shines.filter((s) => s[7] !== 2);
  facts.lookNames = facts.looks.map((l) => l.name);
  const tinted = facts.looks.map((l) => place.looks?.[l.name]);
  facts.looks = looksOf(facts.looks).map((l, i) => tinted[i] ?? l);
  for (const l of facts.paint?.looks ?? []) for (const [k, v] of Object.entries(place.softens ?? {})) if (new RegExp(`^(${k})$`).test(facts.lookNames[l.look])) l.much = -v;
  Object.assign(facts, { ...(place.grains ? { grains: place.grains } : {}), name: place.name, line: place.line, eye: place.eye, look: place.look, sees: place.sees ?? null, tilt: place.tilt ?? null, hour: place.hour ?? null, open: place.open ?? null, disc: place.disc ?? null, sets: place.sets ?? null, fall: place.fall ?? null, bounces: place.bounces ?? null, wakes: place.wakes ?? null, cloths: place.cloths ?? null, trims: place.trims ?? null });
  const parts = readdirSync(folder).filter((f) => f.endsWith('.bin')).sort().map((f) => ({ name: f.slice(0, -4), bytes: readFileSync(join(folder, f)) }));
  const told = place.told && existsSync(join(here, place.told, 'flora.json')) ? join(here, place.told) : null;
  if (place.key === 'the-cay') {
    const { terns, middle } = JSON.parse(readFileSync(join(here, place.told, 'cay.json'), 'utf8'));
    facts.terns = { shape: terns.shape, birds: terns.birds.map((b) => ({ ...b, at: [b.at[0] + middle, b.at[1], b.at[2] + middle] })) };
  }
  if (told) {
    for (const n of ['flora-shapes', 'flora-places']) parts.push({ name: n, bytes: readFileSync(join(told, `${n}.bin`)) });
    facts.flora = { ...JSON.parse(readFileSync(join(told, 'flora.json'), 'utf8')), glows: place.glows, through: place.through };
    isled(facts, place, JSON.parse(readFileSync(join(told, 'isle.json'), 'utf8')), parts);
  }
  const worn = place.told && existsSync(join(here, place.told, 'gorge.json')) ? join(here, place.told) : null, laterOn = [];
  if (facts.peak) {
    facts.gorge = { ...JSON.parse(readFileSync(join(folder, 'rock.json'), 'utf8')), stone: place.stone, nearer: 1.2 };
    facts.nights = true;
  }
  if (worn) {
    const { line, way, cairns, length, ...said } = JSON.parse(readFileSync(join(worn, 'gorge.json'), 'utf8'));
    facts.gorge = said;
    for (const n of ['rock-0', 'rock-1', 'rock-2', 'stream', 'sheet', 'mist', 'things', 'hole', 'level']) parts.push({ name: `gorge-${n}`, bytes: readFileSync(join(worn, `gorge-${n}.bin`)) });
    laterOn.push({ name: 'gorge-rock-3', bytes: readFileSync(join(worn, 'gorge-rock-3.bin')) });
    facts.canopies.push(...(place.echoes ?? []));
  }
  const wet = place.told && existsSync(join(here, place.told, 'under.json')) ? JSON.parse(readFileSync(join(here, place.told, 'under.json'), 'utf8')) : null;
  if (wet || place.under) {
    const { shoals = [], ...own } = place.under ?? {};
    facts.under = { ...wet, ...own, shoals: [...(wet?.shoals ?? []).filter((s) => !own.within || Math.hypot(s.home[0] - place.eye[0], s.home[2] - place.eye[2]) < own.within), ...shoals] };
    if (wet && own.framed) {
      const [sx, , sz] = wet.shore, [ix, iz] = wet.inland, laid = (out, along) => [sx - ix * out + iz * along, sz - iz * out - ix * along].map((v) => Math.round(v * 100) / 100), deep = ([out, y, along]) => (([x, z]) => [x, y, z])(laid(out, along)), { turtle, large } = facts.under;
      facts.under.shoals = facts.under.shoals.map((s) => (shoals.includes(s) ? { ...s, home: deep(s.home) } : s));
      if (turtle) facts.under.turtle = { ...turtle, line: turtle.line.map((p) => laid(...p)) };
      if (large) facts.under.large = { ...large, from: deep(large.from), to: deep(large.to) };
    }
    if (wet?.reef) parts.push({ name: 'reef', bytes: readFileSync(join(here, place.told, 'reef.bin')) });
  }
  if (place.hoursNamed) facts.hoursNamed = place.hoursNamed;
  let at = 0;
  facts.sections = Object.fromEntries(parts.map((p) => {
    const from = at;
    at += p.bytes.length;
    return [p.name, [from, p.bytes.length]];
  }));
  const packed = () => {
    const head = Buffer.from(JSON.stringify(facts)), size = Buffer.alloc(4);
    size.writeUInt32LE(head.length);
    return Buffer.concat([size, head, ...parts.map((p) => p.bytes)]);
  };
  const later = laid(readdirSync(folder).filter((f) => f.endsWith('.later')).sort().map((f) => ({ name: f.slice(0, -6), bytes: readFileSync(join(folder, f)) })).concat(laterOn)), whole = new Town(packed());
  whole.more(later);
  const own = join(here, 'cast', `${place.key}.json`), who = place.who ? JSON.parse(readFileSync(join(here, 'cast/who.json'), 'utf8'))[place.who] : null, dressed = { ...looksOfFolk(place.folk), who }, folk = JSON.parse(readFileSync(join(folder, 'folk.json'), 'utf8')), { noonSaid, duskSaid, ...life } = place.nobody ? { noonSaid: 'nobody', duskSaid: 'nobody' } : existsSync(own) ? castOf(whole, folk, JSON.parse(readFileSync(own, 'utf8')), dressed) : lifeOf(whole, folk, looksOfFolk(place.folk), place.fewest);
  console.log(`make: ${place.key}: noon ${noonSaid}; dusk ${duskSaid}`);
  const shade = await shaded(packed(), later, folder);
  console.log(`make: ${place.key}: ${shade.said}`);
  facts.life = place.nobody ? null : life;
  if (who) facts.who = who;
  if (place.sets) facts.sets = { ...place.sets, song: { ...place.sets.song, ...sung('notes') } };
  if (place.hums) facts.hums = { ...place.hums, ...sung('hum') };
  Object.assign(facts, { shadeAt: shade.at, birds: birdsOf(place.key), heave: place.heave ?? null, brook: place.brook ?? null });
  for (const [name, bytes] of [['shades', shade.corners], ['lampseen', shade.lamps]]) {
    facts.sections[name] = [at, bytes.length];
    parts.push({ name, bytes });
    at += bytes.length;
  }
  return { first: packed(), later };
}

export function repainted(place, folder) {
  const names = readdirSync(folder).filter((f) => /^\d+\.json$/.test(f)).sort((a, b) => parseInt(a) - parseInt(b)), all = gunzipSync(Buffer.from(names.map((f) => JSON.parse(readFileSync(join(folder, f), 'utf8'))).join(''), 'base64'));
  const size = all.readUInt32LE(0), facts = JSON.parse(all.subarray(4, 4 + size).toString()), asked = join(here, 'build', `${place.key}-looks.json`);
  mkdirSync(dirname(asked), { recursive: true });
  writeFileSync(asked, JSON.stringify(facts.lookNames));
  const said = JSON.parse(execFileSync('dotnet', [join(here, 'Maker/bin/Release/net8.0/walkmaker.dll'), 'looks', asked], { encoding: 'utf8', maxBuffer: 1e8 }));
  const was = facts.looks;
  facts.looks = looksOf(said).map((l, i) => place.looks?.[facts.lookNames[i]] ?? l);
  const far = was.map((l, i) => [facts.lookNames[i], (facts.looks[i][0] + facts.looks[i][1] + facts.looks[i][2]) / Math.max(1e-4, l[0] + l[1] + l[2])]).filter(([, k]) => k > 1.3 || k < 0.77);
  const views = JSON.parse(readFileSync(join(root, place.views), 'utf8')), usual = workbench(readFileSync(join(boat, 'Scripts/Kit/Editor/WorkbenchPart.cs'), 'utf8'));
  for (const [h, own] of Object.entries(place.lights ?? {})) if (own.of && facts.hours[h]) for (const k of ['mean', 'rise', 'bend']) facts.hours[h][k] = hourOf({ ...views.lights[own.of], ...own }, usual)[k];
  const head = Buffer.from(JSON.stringify(facts)), long = Buffer.alloc(4);
  long.writeUInt32LE(head.length);
  for (const f of names) rmSync(join(folder, f));
  cut(Buffer.concat([long, head, all.subarray(4 + size)])).forEach((p, i) => writeFileSync(join(folder, `${i}.json`), p));
  console.log(`make: ${place.key}: painted anew, ${far.length} of ${was.length} looks changed`);
}

export function painted(folder, to) {
  if (!existsSync(join(folder, 'sheet.rgb'))) return null;
  const { paint } = JSON.parse(readFileSync(join(folder, 'facts.json'), 'utf8'));
  return execFileSync('python3', [join(here, 'paint.py'), join(folder, 'sheet.rgb'), String(paint.wide), String(paint.deep), join(to, 'paint.webp'), String(PaintMost)], { encoding: 'utf8' }).trim();
}

export function cut(bytes, PartMost = Most) {
  const text = gzipSync(bytes, { level: 9 }).toString('base64'), out = [];
  for (let at = 0; at < text.length; at += PartMost) out.push(JSON.stringify(text.slice(at, at + PartMost)));
  return out;
}

async function main() {
  const args = process.argv.slice(2), taken = (name) => (args.includes(`--${name}`) ? args[args.indexOf(`--${name}`) + 1] : undefined);
  const list = JSON.parse(readFileSync(resolve(taken('list') ?? join(here, 'places.json')), 'utf8')), only = taken('only')?.split(','), out = resolve(taken('out') ?? join(here, 'out'));
  const maker = join(here, 'Maker/bin/Release/net8.0/walkmaker.dll');
  if (args.includes('--build') || !existsSync(maker)) execFileSync('dotnet', ['build', join(here, 'Maker'), '-c', 'Release', '-v', 'q', '--nologo'], { stdio: 'inherit' });
  mkdirSync(out, { recursive: true });
  const people = join(here, 'people'), folk = folkFiles();
  mkdirSync(join(out, 'people'), { recursive: true });
  copyFileSync(join(here, 'pictures/who.jpg'), join(out, 'who.jpg'));
  const shared = folk.map((f) => JSON.parse(readFileSync(join(people, f), 'utf8'))).join(''), pieces = list.most ? Array.from({ length: Math.ceil(shared.length / list.most) }, (_, i) => JSON.stringify(shared.slice(i * list.most, (i + 1) * list.most))) : null;
  if (pieces) pieces.forEach((p, i) => writeFileSync(join(out, 'people', `${i}.json`), p));
  else for (const f of folk) copyFileSync(join(people, f), join(out, 'people', f));
  cpSync(join(here, 'page'), out, { recursive: true });
  const said = [];
  for (const place of list.places) {
    const folder = join(here, 'build', place.key), to = join(out, place.key);
    if (!only || only.includes(place.key)) {
      if (args.includes('--again') && existsSync(folder)) for (const f of readdirSync(folder)) if (/\.(bin|later)$/.test(f)) rmSync(join(folder, f));
      if (args.includes('--again') || !existsSync(join(folder, 'facts.json'))) console.log(execFileSync('dotnet', [maker, place.key, folder, ...Object.entries(place.made ?? {}).map(([k, v]) => `${k}=${v}`), ...(place.boxes ?? []).map((b) => `box=${b}`), ...(place.without ?? []).map((w) => `without=${w}`), ...(place.lamps ?? []).map((l) => `lamp=${l}`), ...figuresOf(place), ...(place.things ?? []).map((t) => `thing=${t}`), ...(place.told ? [`told=${join(here, place.told)}`] : []), `startx=${place.eye[0]}`, `startz=${place.eye[2]}`, ...Object.entries(place.borrows ?? {}).map(([k, v]) => `borrow=${k},${v}`), 'said'], { encoding: 'utf8' }));
      const made = await packet(folder, place), parts = cut(made.first, list.most), later = cut(made.later, list.most);
      rmSync(to, { recursive: true, force: true });
      mkdirSync(to, { recursive: true });
      parts.forEach((p, i) => writeFileSync(join(to, `${i}.json`), p));
      const sheet = painted(folder, to);
      later.forEach((p, i) => writeFileSync(join(to, `later-${i}.json`), p));
      console.log(`make: ${place.key}: ${parts.length + later.length} files, ${([...parts, ...later].reduce((n, p) => n + p.length, 0) / 1e6).toFixed(2)} MB as sent, ${(parts.reduce((n, p) => n + p.length, 0) / 1e6).toFixed(2)} before one can walk${sheet ? `, its paint ${sheet}` : ''}`);
    }
    if (!existsSync(to)) continue;
    if (args.includes('--looks') && !(only?.includes(place.key))) repainted(place, to);
    const own = place.folk ? folkFiles(place.folk) : [];
    if (own.length) mkdirSync(join(out, 'people', place.folk), { recursive: true });
    for (const f of own) copyFileSync(join(people, place.folk, f), join(out, 'people', place.folk, f));
    const picture = join(here, 'pictures', `${place.key}.jpg`), files = readdirSync(to).filter((f) => f.endsWith('.json'));
    if (existsSync(picture)) copyFileSync(picture, join(out, `${place.key}.jpg`));
    said.push({ key: place.key, name: place.name, line: place.line, tale: place.tale, leg: place.leg, parts: files.filter((f) => !f.startsWith('later')).length, later: files.filter((f) => f.startsWith('later')).length, ...(place.joins ? { joins: place.joins } : {}), sound: existsSync(join(here, 'page', `sound-${place.key}.json`)), bytes: readdirSync(to).reduce((n, f) => n + statSync(join(to, f)).size, 0), ...(own.length ? { folk: place.folk, folks: own.length } : {}), picture: existsSync(picture) ? `${place.key}.jpg` : null });
  }
  writeFileSync(join(out, 'places.json'), JSON.stringify({ title: list.title, said: list.said, people: pieces?.length ?? folk.length, places: said }, null, 1));
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) await main();
