// Feet at the landing of the Smoking Mountain, on the town as it is laid for the page: the mole and the quay hold whoever walks to their edge, a jump still goes over it, and the lamps hang in the rooms they light, the glass that goes aboard is counted alike on both pages, and the sound is small.
import assert from 'node:assert/strict';
import { existsSync, readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { test } from 'node:test';
import { brotliCompressSync, constants } from 'node:zlib';

const out = join(dirname(fileURLToPath(import.meta.url)), 'out'), skip = existsSync(join(out, 'cone-landing/0.json')) ? false : 'make the page first: node tools/walk-sail/make.mjs';

async function landing(key = 'cone-landing', minds = null) {
  const [{ Body, Solid }, { opened }, { Mountain, Ports }] = await Promise.all(['body', 'town', 'ports'].map((f) => import(`./out/${f}.js`))), { parts } = JSON.parse(readFileSync(join(out, 'places.json'), 'utf8')).places.find((p) => p.key === key), town = await opened(Array.from({ length: parts }, (_, i) => JSON.parse(readFileSync(join(out, key, `${i}.json`), 'utf8')))), solid = new Solid(town), body = new Body(solid, town.facts.water);
  body.minds = minds ?? Ports[key].minds;
  const walks = (x, z, dx, dz, jumps = false) => {
    for (let a = -8; a <= 8; a += 4) for (let b = -8; b <= 8; b += 4) for (const c of solid.near(x + a, z + b, 3)) if (!c.solid) solid.put(c, town.trodden(c));
    body.set(x, undefined, z);
    body.stands = true;
    for (let i = 0; i < 150; i++) body.step(1 / 30, (dx * 1.6) / 30, (dz * 1.6) / 30, jumps && i === 10);
    return body.at;
  };
  return { town, walks, Port: Ports[key] };
}

test('nobody walks off the mole or the quay, and a jump still goes over the edge', { skip }, async () => {
  const { walks } = await landing();
  for (const z of [263, 270, 285, 290, 296]) for (const way of [-1, 1]) assert.ok(walks(450, z, way, 0)[1] > 1.4, `the mole at ${z}, ${way}: ${walks(450, z, way, 0)}`);
  assert.ok(walks(450, 262, 0, -1)[1] > 1.4, 'its head');
  for (const x of [428, 436, 470]) assert.ok(walks(x, 304, 0, -1)[1] > 1.9, `the quay at ${x}: ${walks(x, 304, 0, -1)}`);
  assert.ok(walks(452, 285, 1, 0, true)[1] < 0.5, 'a jump');
});

test('home\'s dock and the caps\' pier hold whoever walks to their edge too, and a jump goes over', { skip }, async () => {
  const home = await landing('home-village', 0.9), caps = await landing('cap-landing'), side = [-0.155, 0.988];
  for (const [x, z] of [[1328, 873.5], [1332, 874.1], [1336, 874.7], [1339, 875.2]]) for (const way of [-1, 1]) assert.ok(home.walks(x, z, side[0] * way, side[1] * way)[1] > 0.6, `the dock at ${x}, ${way}: ${home.walks(x, z, side[0] * way, side[1] * way)}`);
  assert.ok(home.walks(1339, 875.2, 0.988, 0.155)[1] > 0.6, 'its head');
  assert.ok(home.walks(1332, 874.1, ...side, true)[1] < 0.5, 'a jump');
  for (const z of [104, 112, 120, 126]) for (const way of [-1, 1]) assert.ok(caps.walks(300, z, way, 0)[1] > 0.6, `the pier at ${z}, ${way}: ${caps.walks(300, z, way, 0)}`);
});

test('an edge over dry sand holds nobody: from the top of the trestles one walks down', { skip }, async () => {
  const home = await landing('home-village', 0.9), way = [-0.78, 0.62], from = home.walks(1318.6, 875.8, 0, 0)[1], to = home.walks(1318.6, 875.8, ...way);
  assert.ok(from > 2 && to[1] < from - 0.8, `${from} to ${to}`);
});

test('each glass shop has its five lamps, told once', { skip }, async () => {
  const { town, Port } = await landing(), lit = () => town.facts.rooms.filter((r) => r.small.length >= 5).length, was = lit();
  Port.lights(town);
  Port.lights(town);
  assert.equal(lit(), was + 2);
  for (const r of town.facts.rooms.filter((r) => r.lit)) {
    assert.equal(r.small.length, 5);
    for (const { at } of r.small) assert.ok(Math.hypot(at[0] - r.at[0], at[2] - r.at[2]) < 5 && at[1] < r.at[1] + r.size[1], `${at}`);
  }
});

test('nothing but two colours, or a count with at most three pairs of them, is believed of the glass', async () => {
  const { isCargo, isPair } = await import('./page/ports.js').catch(() => import('./out/ports.js'));
  for (const [v, fine] of [[[1], true], [[3, 2, -1, 4, 5], true], [[0], false], [[1, 2], false], [[1, -1, 2], false], [[1, 15, 2], true], [[1, 16, 2], false], [[2, 1, 1, 1, 1, 1, 1, 1, 1], false], [null, false]]) assert.equal(isCargo(v), fine, `${v}`);
  for (const [v, fine] of [[[2, -1], true], [[-1, 2], false], [[2, 3, 4], false], [undefined, false]]) assert.equal(isPair(v), fine, `${v}`);
});

test('what goes aboard is told with a count, the newer count is believed, and it comes off in the order it came', { skip }, async () => {
  const { Ways } = await import('./out/ports.js'), one = new Ways({}, []), two = new Ways({}, []);
  for (const glass of [[1, 2], [3, -1], [4, 5]]) assert.ok(one.loads(7, glass));
  assert.equal(one.loads(7, [6, 6]), false);
  two.hearsCargo(7, one.tellsCargo(7));
  assert.deepEqual(two.tellsCargo(7), one.tellsCargo(7));
  const old = one.tellsCargo(7);
  assert.deepEqual(one.unloads(7), [1, 2]);
  one.hearsCargo(7, old);
  assert.deepEqual(one.cargo.get(7).all, [[3, -1], [4, 5]]);
  two.hearsCargo(7, one.tellsCargo(7));
  assert.deepEqual(two.cargo.get(7).all, [[3, -1], [4, 5]]);
  assert.equal(two.unloads(9), null);
  two.red.add(7);
  two.renames(7, 3);
  assert.ok(two.red.has(3) && two.cargo.get(3).all.length === 2, 'a raft with a new number keeps what hangs on her');
});

test('its own sound weighs under 0.4 MB as sent, and every sound has its clip', { skip }, async () => {
  const files = ['sound-cone-landing.json', 'sound-cone-landing-0.json'].map((f) => readFileSync(join(out, f))), town = JSON.parse(files[0]), parts = JSON.parse(files[1]);
  assert.equal(town.parts, 1);
  for (const s of town.sounds) assert.ok(town.clips[s.clip] && parts[s.clip], s.name);
  assert.ok(files.reduce((n, f) => n + brotliCompressSync(f, { params: { [constants.BROTLI_PARAM_QUALITY]: 5 } }).length, 0) < 4e5);
});

test('a raft that misses the mole is stopped by the quay and the beach, though home\'s wide ground lies under them too', { skip }, async () => {
  const { town, Port } = await landing(), [{ Aboard$ }, { bedOf }, { frameOf, Mountain }, { Frame }] = await Promise.all(['sails', 'bed', 'ports', 'frames'].map((f) => import(`./out/${f}.js`))), told = JSON.parse(readFileSync(join(out, 'crossing.json'), 'utf8')), f = frameOf(Mountain), plain = ({ at, side, ahead, middle }) => ({ at, side, ahead, middle }), wide = { frame: plain(Frame.ofHome()), grids: [{ x: 0, z: 0, step: 200, wide: 20, deep: 20, heights: new Float32Array(400).fill(-9) }] }, grounds = [wide, { frame: plain(f), grids: town.grids }];
  assert.equal(bedOf(grounds, ...f.world(450, 200)) < -2, true);
  assert.ok(bedOf(grounds, ...f.world(485, 303)) > 1);
  for (const [x, z] of [[464, 285], [479, 280], [436, 285]]) {
    const a = Aboard$.make(Float32Array.from(told.told)), { she } = a;
    she.Lies(...told.told.slice(10, 12).map(Math.fround), ...told.home.dockHead.map(Math.fround));
    she.Further(...Port.head.map(Math.fround));
    she.Begins(1);
    she.bedAt = ({ x: p, y: q }) => bedOf(grounds, p, q);
    for (const [p, q, r] of Port.posts()) she.Post(...f.world(p, q).map(Math.fround), r);
    she.Put(...f.world(x, z).map(Math.fround), 165);
    a.Stands(0, true, 0.3, -1.3, true);
    a.Holds(true);
    for (let i = 0; i < 60 * 30; i++) a.Pass(1 / 30, i / 30);
    a.Say(0);
    const there = f.here(a.said[0], a.said[2]);
    assert.ok(there[1] < 306, `from ${x}, ${z} she came to ${there}`);
  }
});

test('whoever is led between the quay and the raft goes by way of the mole, and not over the edge', { skip }, async () => {
  const { berthed, by } = await import('./out/cone.js'), leads = (at, to) => {
    const way = [at];
    for (let i = 0; i < 400 && Math.hypot(at[0] - to[0], at[1] - to[1]) > 1.5; i++) {
      const [x, z] = by(at, to), l = Math.hypot(x - at[0], z - at[1]) || 1;
      way.push((at = [at[0] + ((x - at[0]) / l) * Math.min(0.5, l), at[1] + ((z - at[1]) / l) * Math.min(0.5, l)]));
    }
    return way;
  };
  for (const [at, lies] of [[[450, 254], true], [[442, 270], true], [[485, 295], true], [[450, 240], false], [[480, 262], false]]) assert.equal(berthed(at), lies, `${at}`);
  for (const [from, to] of [[[459, 303], [450, 253]], [[437, 318], [447, 254]], [[450, 262], [456.4, 303.6]], [[452, 284], [443.3, 304.6]], [[448, 270], [450, 253]]]) {
    const way = leads(from, to), end = way.at(-1);
    assert.ok(Math.hypot(end[0] - to[0], end[1] - to[1]) <= 1.5, `${from} to ${to} ends at ${end}`);
    for (const [x, z] of way) assert.ok(z > 299.5 || Math.abs(x - 450) < 3.4 || z < 259, `${from} to ${to} by ${x}, ${z}`);
  }
});
