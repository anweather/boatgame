import { test } from 'node:test';
import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { mkdtempSync, readFileSync, writeFileSync } from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { judge, table, guardResult, limits, fogBandAccepted, farBandExcused, landNotCounted, readKnown, missingViews, withoutPictures } from './horizon-rules.mjs';
import { here, noBuildHere } from '../../lib/machine.mjs';

const own = path.dirname(fileURLToPath(import.meta.url));
const fixtures = path.join(own, 'fixtures', 'horizon');
const day = { layer: 'all', sun: 0.9 }, night = { layer: 'all', sun: -0.5 };
const clean = { seen: true, black: { share: 0 }, flat: { lit: 0.5, dark: 0 }, block: 0, meets: { gap: 0, off: 0, brighter: -50 } };

test('each rule judged where it applies, a rule of several sums judged by the worst against its limit', () => {
  const d = judge(day, clean);
  assert.deepEqual(Object.keys(d).sort(), ['black', 'block', 'flat', 'haze']);
  assert.ok(Object.values(d).every((r) => r.pass));
  assert.equal(judge(night, { ...clean, meets: { gap: 0, off: 0, brighter: limits.brighter + 1 } }).haze.pass, false);
  assert.equal(judge(day, { ...clean, meets: { gap: 0, off: 0, brighter: 60 } }).haze.pass, true);
  assert.equal(judge(day, { ...clean, meets: { gap: limits.gap + 0.1, off: 0, brighter: -9 } }).haze.pass, false);
  assert.equal(judge(day, { ...clean, flat: { lit: 0, dark: limits.flatDark + 1 } }).flat.pass, false);
  assert.equal(judge(day, { ...clean, near: { ring: 1, everywhere: limits.everywhere + 1 } }).near.pass, false);
  assert.deepEqual(judge({ layer: 'far', sun: 1 }, clean), {});
});

test("the fog's even band at the line is allowed in the two fog views the user accepted, and nowhere else", () => {
  const band = { ...clean, block: 0.26 };
  assert.equal(judge({ ...day, view: 'hz-1000-fog' }, band).block.pass, true);
  assert.equal(judge({ ...day, view: 'hz-1600-fog' }, band).block.pass, true);
  assert.equal(judge({ ...day, view: 'hz-1000-fog' }, { ...clean, block: fogBandAccepted.block + 0.01 }).block.pass, false);
  assert.equal(judge({ ...day, view: 'hz-1200-fog' }, band).block.pass, false);
  assert.match(fogBandAccepted.ruling, /RULINGS/);
});

test('a view takes its worst picture, high views are listed but not counted', () => {
  const pictures = [{ ...day, name: 'a-1', view: 'a' }, { ...day, name: 'a-2', view: 'a' }, { ...day, name: 'h', view: 'h', high: true }];
  const measures = [{ name: 'a-1', ...clean }, { name: 'a-2', ...clean, flat: { lit: limits.flatLit * 2, dark: 0 } }, { name: 'h', ...clean, flat: { lit: 500, dark: 0 } }];
  const rows = table(pictures, measures);
  assert.equal(rows.find((v) => v.view === 'a').rules.flat.picture, 'a-2');
  const r = guardResult(rows, 'flat');
  assert.equal(r.value, 1);
  assert.match(r.lines.join('\n'), /over 500 m \(not counted, D20\): h/);
});

test('the kept table of views that fail today: red only for a new failure or a known one that now passes', () => {
  const rows = table([{ ...day, name: 'a', view: 'a' }, { ...day, name: 'b', view: 'b' }], [{ name: 'a', ...clean, block: 1 }, { name: 'b', ...clean }]);
  assert.equal(guardResult(rows, 'block', { known: readKnown('a block a pale wall\n') }).value, 0);
  const mended = guardResult(rows, 'block', { known: readKnown('# a header\na block a pale wall\nb block it was a wall\n') });
  assert.equal(mended.value, 1);
  assert.match(mended.lines.join('\n'), /MENDED b/);
  assert.equal(guardResult(rows, 'block').value, 1);
});

test('a known line marked @pc or @mac holds only on that machine; one with no mark on both', () => {
  const rows = table([{ ...day, name: 'a', view: 'a' }, { ...day, name: 'b', view: 'b' }], [{ name: 'a', ...clean, block: 1 }, { name: 'b', ...clean }]);
  const text = 'a block @pc fails on the PC alone\nc block a wall on both\n';
  const onPc = readKnown(text, 'pc');
  const onMac = readKnown(text, 'mac');
  assert.equal(onPc.get('a block'), 'fails on the PC alone');
  assert.equal(onMac.has('a block'), false);
  assert.equal(onPc.has('c block') && onMac.has('c block'), true);
  assert.equal(guardResult(rows, 'block', { known: readKnown('a block @pc fails on the PC alone\n', 'pc') }).value, 0);
  const elsewhere = guardResult(rows, 'block', { known: readKnown('a block a wall on both\nb block @pc failing on the PC, passing here\n', 'mac') });
  assert.equal(elsewhere.value, 0);
  assert.doesNotMatch(elsewhere.lines.join('\n'), /MENDED b/);
});

test('a known line with a limit of its own is no red up to it, and is one over it', () => {
  const rows = (block) => table([{ ...day, name: 'a', view: 'a' }], [{ name: 'a', ...clean, block }]);
  const known = readKnown('a block @mac to 0.5 smooth blue water\n', 'mac');
  assert.equal(known.get('a block'), 'smooth blue water');
  for (const block of [0, 0.4]) assert.equal(guardResult(rows(block), 'block', { known }).value, 0);
  const real = guardResult(rows(0.6), 'block', { known });
  assert.equal(real.value, 1);
  assert.match(real.lines.join('\n'), /NEW a: 0\.6000 \(limit 0\.5000/);
  assert.equal(guardResult(rows(0.4), 'block', { known: readKnown('a block @mac to 0.5 smooth blue water\n', 'pc') }).value, 1);
  assert.throws(() => readKnown('a block to smooth blue water\n'), /wants the limit/);
});

test('a known line marked noisy may pass or fail without red, and is named noisy either way', () => {
  const rows = table([{ ...day, name: 'a', view: 'a' }, { ...day, name: 'b', view: 'b' }], [{ name: 'a', ...clean, block: 1 }, { name: 'b', ...clean }]);
  const known = readKnown('a block @mac noisy straddles its limit\nb block noisy straddles its limit too\n', 'mac');
  assert.equal(known.get('a block'), 'straddles its limit');
  const r = guardResult(rows, 'block', { known });
  assert.equal(r.value, 0);
  assert.doesNotMatch(r.lines.join('\n'), /MENDED/);
  assert.match(r.lines.join('\n'), /noisy, either way: a [0-9.]+ fails, b [0-9.]+ passes/);
  assert.equal(guardResult(rows, 'block', { known: readKnown('a block @pc noisy straddles on the PC\n', 'mac') }).value, 1);
});

test('a take that took fewer pictures than its views file asked fails, naming them; so does a view not all made', () => {
  const pictures = [{ name: 'a', view: 'a', file: 'a.png' }, { name: 'b', view: 'b', file: 'b.png', without: 'b-without.png', outline: 'b-outline.png' }];
  const there = new Set(['a.png', 'b.png', 'b-outline.png']);
  const missing = missingViews(['a', 'b', 'c'], pictures, 'a: eye 1,2,3 looking 0 degrees, 0 up; the camera set there; islands NOT all made\n', (f) => there.has(f));
  assert.deepEqual(missing.map((m) => m.view).sort(), ['a', 'b', 'c']);
  assert.match(missing.find((m) => m.view === 'b').why, /b-without\.png/);
  const rows = table([{ ...day, name: 'x', view: 'x' }], [{ name: 'x', ...clean }]);
  const r = guardResult(rows, 'black', { missing });
  assert.equal(r.value, 3);
  assert.match(r.lines.join('\n'), /NOT TAKEN c: no picture/);
  assert.deepEqual(withoutPictures(pictures).map((p) => p.name), ['a', 'b', 'b-without']);
});

const expected = { A: 'black', A2: 'black', A3: 'black', B: 'flat', C: 'flat', D: 'black', F: 'haze', H: 'haze', H2: 'haze', I: 'haze', S1: 'black', J: 'block', K: 'block', L: 'block', M: 'block', N1: 'flat', N2: 'black', E: 'near', G: 'near' };

const knownGaps = {
  G1: 'at a grey dawn, a slab 3 degrees tall and nearly as dark as the overcast behind its top',
  G2: "at a grey dawn, a slab 1.5 degrees tall of the glow's own brightness",
  G3: 'at a grey dawn, a slab 1.5 degrees tall off to the side, a little brighter than the thinner glow behind its top: 0.19 against 0.2',
};

test("the picture sums: each of the review's tampered pictures fails its rule, the clean pictures under them pass but for the night sea, and the tip's blank blocks fail by name", { skip: noBuildHere }, () => {
  const out = mkdtempSync(path.join(os.tmpdir(), 'horizon-'));
  const py = (args) => { const r = spawnSync(here.python, [path.join(own, 'horizon_rules.py'), ...args], { encoding: 'utf8' }); assert.equal(r.status, 0, r.stderr); };
  const list = path.join(out, 'tampered.json');
  py(['tamper', fixtures, out, list]);
  const tampered = JSON.parse(readFileSync(list, 'utf8'));
  const recs = JSON.parse(readFileSync(path.join(fixtures, 'pictures.json'), 'utf8'));
  const abs = (f) => (f ? path.join(fixtures, f) : null);
  const plain = withoutPictures(recs).map((p) => ({ ...p, file: abs(p.file), without: abs(p.without), outline: abs(p.outline) }));
  const items = [...tampered, ...plain];
  writeFileSync(list, JSON.stringify(items));
  const res = path.join(out, 'measures.json');
  py(['measure', list, res]);
  const measures = JSON.parse(readFileSync(res, 'utf8'));
  const verdict = (name) => judge(items.find((i) => i.name === name), measures.find((m) => m.name === name));
  for (const [k, rule] of Object.entries(expected)) assert.equal(verdict(`tamper-${k}`)[rule]?.pass, false, `${k} passes ${rule}: ${JSON.stringify(verdict(`tamper-${k}`))}`);
  const fails = (name) => Object.entries(verdict(name)).filter(([, x]) => !x.pass).map(([k]) => k);
  for (const name of ['hz-1200-fair', 'hz-1754-fair', 'near-figure-noon-1', 'near-figure-noon-1-without']) assert.deepEqual(fails(name), [], name);
  assert.deepEqual(fails('hz-0000-fair'), ['haze']);
  assert.ok(fails('near-figure-noon-3-without').includes('block'));
  assert.deepEqual(fails('hz-0618-fog'), []);
  for (const name of ['n1226-hz-1812-east', 'n1226-hz-0530-grey']) assert.deepEqual(fails(name), [], `${name}: dusk's plain sky under small clouds, and dawn's red glow that fades up into the overcast, are no blocks; the grey slabs in them (L, M) are`);
  for (const [k, gap] of Object.entries(knownGaps)) assert.equal(verdict(`tamper-${k}`).block.pass, true, `${k}, a known gap (${gap}), is caught now: move it to what is expected`);
  for (const name of ['alt-250m-level', 'alt-500m-level']) assert.ok(fails(name).includes('block'), `${name}: the far field's batch's band standing on the line from height, its slope 4 of 255, is a blank block (F24)`);
  for (const name of ['f24-hz-0000-fair', 'f24-alt-250m-0000-away']) assert.ok(!fails(name).includes('block'), `${name}: F24's night glow runs smoothly from the line into the sky over it, no edge: not a blank block (T66)`);
  for (const name of ['t71-hz-0000-storm', 't71-hz-2000-storm']) assert.ok(!fails(name).includes('block'), `${name}: a night storm's smooth glow down to the line, stars and small clouds over it, is not a blank block (T71: the sky over a run is read as the median of nine columns, so a star is not an edge)`);
  assert.ok(fails('t71-hz-1600-storm').includes('block'), 't71-hz-1600-storm: the afternoon haze clipped white (250 to 254 of 255) for 3 degrees over the line is still a block: clipped white is never excused (T66), left to the curator');
  assert.ok(!fails('b427-alt-500m-down30').includes('block'), "b427-alt-500m-down30: from 500 m looking 30 degrees down the picture holds 1.5 degrees of sky over the line, the haze smoothed by the tone curve's shoulder; the sky that is there is judged, not the 1.5 degrees over the run out of the picture (B427)");
  const fog = items.find((i) => i.name === 'hz-0618-fog');
  const sunless = path.join(out, 'sunless.json');
  writeFileSync(sunless, JSON.stringify([{ ...fog, sunAt: null }]));
  py(['measure', sunless, res]);
  assert.equal(judge(fog, JSON.parse(readFileSync(res, 'utf8'))[0]).block.pass, false, "the dawn fog's clipped sun glow is a blank block when the sun is not known");
});

test("the audit's 74 clean deck-height pictures pass every rule but the faults named: the night sea brighter than the sky, the dawn's grey sea black, a flat band in the dusk's fog", () => {
  const clean74 = JSON.parse(readFileSync(path.join(fixtures, 'clean-74.json'), 'utf8'));
  assert.equal(clean74.length, 74);
  const named = new Set(['hz-0000-fair haze', 'hz-0000-fog haze', 'hz-0000-storm haze', 'hz-0000-wind4 haze', 'hz-0003-fair haze', 'hz-0003-storm haze', 'hz-0003-wind4 haze',
    'hz-0020-fair haze', 'hz-0020-fog haze', 'hz-0020-storm haze', 'hz-0020-wind4 haze', 'hz-0023-fair haze', 'hz-0023-fog haze', 'hz-0023-storm haze', 'hz-0023-wind4 haze',
    'hz-05.5-storm haze', 'hz-18.5-fair haze', 'hz-05.5-grey black', 'hz-18.5-fog block']);
  const failing = new Set(clean74.flatMap((p) => Object.entries(judge(p, p.measure)).filter(([, x]) => !x.pass).map(([k]) => `${p.name} ${k}`)));
  assert.deepEqual([...failing].sort(), [...named].sort());
  for (const p of clean74.filter((x) => failing.has(`${x.name} haze`))) assert.match(judge(p, p.measure).haze.what, /brighter/);
});

test("F23's rulings: the far band is not judged flat at night or into the sun, and a far island's silhouette at night is not the sea gone black", { skip: noBuildHere }, () => {
  const out = mkdtempSync(path.join(os.tmpdir(), 'horizon-f23-'));
  const abs = (f) => (f ? path.join(fixtures, f) : null);
  const recs = JSON.parse(readFileSync(path.join(fixtures, 'f23.json'), 'utf8')).map((p) => ({ ...p, file: abs(p.file), nosea: abs(p.nosea) }));
  const as = { farBand: [farBandExcused.to, farBandExcused.past], landSame: landNotCounted.same };
  const night = recs.find((p) => p.name === 'f23-alt-500m-0000-away'), sunward = recs.find((p) => p.name === 'f23-alt-250m-sunset-sun');
  const items = [
    { ...night, ...as, name: 'ruled' },
    { ...night, name: 'unruled', farBand: null, nosea: null },
    { ...night, ...as, name: 'by-day', sun: 0.9, sunAt: null },
    { ...night, ...as, name: 'void', file: path.join(out, 'void.png') },
    { ...sunward, ...as, name: 'into-sun' },
    { ...sunward, ...as, name: 'sun-unknown', sunAt: null },
  ];
  const py = (args) => { const r = spawnSync(here.python, ['-c', args], { encoding: 'utf8' }); assert.equal(r.status, 0, r.stderr); };
  py(`from PIL import Image, ImageDraw; im = Image.open(${JSON.stringify(night.file)}); d = ImageDraw.Draw(im); d.rectangle([0, 195, 640, 230], fill=(0, 0, 0)); im.save(${JSON.stringify(path.join(out, 'void.png'))})`);
  const list = path.join(out, 'items.json'), res = path.join(out, 'measures.json');
  writeFileSync(list, JSON.stringify(items));
  const r = spawnSync(here.python, [path.join(own, 'horizon_rules.py'), 'measure', list, res], { encoding: 'utf8' });
  assert.equal(r.status, 0, r.stderr);
  const measures = JSON.parse(readFileSync(res, 'utf8'));
  const verdict = (name) => judge(items.find((i) => i.name === name), measures.find((m) => m.name === name));
  assert.equal(verdict('ruled').flat.pass, true, 'from 500 m at midnight the band past 7 km is not judged');
  assert.equal(verdict('ruled').black.pass, true, 'the island off to the left is land: left out of black');
  assert.equal(verdict('unruled').flat.pass, false, 'judged in full, the same far band fails flat');
  assert.equal(verdict('unruled').black.pass, false, 'with no -nosea picture the island counts as black sea');
  assert.equal(verdict('by-day').flat.pass, false, 'by day the far band is judged as before');
  assert.equal(verdict('void').black.pass, false, 'a black void painted over the sea under the line is still black: it is not in the -nosea picture');
  assert.equal(verdict('into-sun').flat.pass, true, 'looking into the low sun the far band is not judged');
  assert.equal(verdict('sun-unknown').flat.pass, false, 'with the sun not in the picture the band is judged');
  assert.match(farBandExcused.ruling, /RULINGS/);
  assert.match(landNotCounted.ruling, /RULINGS/);
});

test('T158: a near bush standing across the sea under the line is land, not flat sea, when the view takes its -nosea picture', { skip: noBuildHere }, () => {
  const out = mkdtempSync(path.join(os.tmpdir(), 'horizon-t158-'));
  const file = path.join(out, 'bush.png'), nosea = path.join(out, 'bush-nosea.png'), clear = path.join(out, 'clear.png');
  const draw = `
import random
from PIL import Image, ImageDraw
random.seed(158)
def sea(im, line, flat):
    px = im.load()
    for y in range(360):
        for x in range(640):
            if y < line: px[x, y] = (150 + y // 8, 180 + y // 10, 215)
            elif flat: px[x, y] = (0, 0, 0)
            else:
                v = random.randint(-14, 14)
                px[x, y] = (40 + v, 80 + v, 120 + v)
def bush(im):
    ImageDraw.Draw(im).rectangle([380, 150, 639, 300], fill=(70, 110, 40))
a = Image.new('RGB', (640, 360)); sea(a, 180, False); a.save(${JSON.stringify(clear)})
bush(a); a.save(${JSON.stringify(file)})
b = Image.new('RGB', (640, 360)); sea(b, 180, True); bush(b); b.save(${JSON.stringify(nosea)})
`;
  const made = spawnSync(here.python, ['-c', draw], { encoding: 'utf8' });
  assert.equal(made.status, 0, made.stderr);
  const base = { view: 'bush', layer: 'all', sun: 0.9, hour: 12, fov: 60, pitch: 0, eye: 2, rows: [0.5, 0.5, 0.5], landSame: landNotCounted.same };
  const items = [
    { ...base, name: 'clear', file: clear },
    { ...base, name: 'bush-unruled', file },
    { ...base, name: 'bush-ruled', file, nosea },
  ];
  const list = path.join(out, 'items.json'), res = path.join(out, 'measures.json');
  writeFileSync(list, JSON.stringify(items));
  const r = spawnSync(here.python, [path.join(own, 'horizon_rules.py'), 'measure', list, res], { encoding: 'utf8' });
  assert.equal(r.status, 0, r.stderr);
  const measures = JSON.parse(readFileSync(res, 'utf8'));
  const verdict = (name) => judge(items.find((i) => i.name === name), measures.find((m) => m.name === name));
  assert.equal(verdict('clear').flat.pass, true, 'the textured sea alone is not flat');
  assert.equal(verdict('bush-unruled').flat.pass, false, 'with no -nosea picture the bush reads as a flat patch of sea');
  assert.equal(verdict('bush-ruled').flat.pass, true, 'with it the bush is land, left out');
  assert.match(landNotCounted.why, /bush/);
});

test("T158's ruling: looking into the sun the far band is not judged from about 5 km, so the glare's smooth patch 5 to 7 km out from 500 m passes; at 7 km, as before, it fails", { skip: noBuildHere }, () => {
  const out = mkdtempSync(path.join(os.tmpdir(), 'horizon-t158-sun-'));
  const base = { view: 'alt-500m-sunset-sun', layer: 'all', hour: 17.9, fov: 60, pitch: 0, eye: 500.01, sun: 0.025, sunAt: [0.5, 0.4781], world: 2000, rows: [0.5278, 0.5194, 0.5277], file: path.join(fixtures, 't158-alt-500m-sunset-sun.png') };
  const items = [
    { ...base, name: 'ruled', farBand: [farBandExcused.to, farBandExcused.past, farBandExcused.sunPast] },
    { ...base, name: 'at-7-km', farBand: [farBandExcused.to, farBandExcused.past] },
  ];
  const list = path.join(out, 'items.json'), res = path.join(out, 'measures.json');
  writeFileSync(list, JSON.stringify(items));
  const r = spawnSync(here.python, [path.join(own, 'horizon_rules.py'), 'measure', list, res], { encoding: 'utf8' });
  assert.equal(r.status, 0, r.stderr);
  const measures = JSON.parse(readFileSync(res, 'utf8'));
  const verdict = (name) => judge(items.find((i) => i.name === name), measures.find((m) => m.name === name));
  assert.equal(farBandExcused.sunPast, 5000);
  assert.equal(verdict('ruled').flat.pass, true, 'from 5 km into the sun the glare patch is not judged');
  assert.equal(verdict('at-7-km').flat.pass, false, 'judged from 7 km, the same patch fails as it did');
  assert.match(farBandExcused.ruling, /2026-12-11/);
});

test("#1518: by day the bright haze that darkens softly up into a far bank's grey base is no block; the same haze cut off by an edge, or a dull band with brighter sky over it, is one", () => {
  const program = `
import sys
sys.path.insert(0, sys.argv[1])
import horizon_rules as h
from PIL import Image
def sky(over, on_line):
    im = Image.new('RGB', (h.W, h.H))
    for y in range(h.H):
        up = 180 - y
        v = 90 if up <= 0 else on_line if up <= 12 else over[min(up - 13, len(over) - 1)]
        for x in range(h.W):
            im.putpixel((x, y), (int(v),) * 3)
    im.save(sys.argv[2])
    return h.Picture(sys.argv[2], [0.5, 0.5, 0.5], 60)
soft, hard, dull = [218, 214, 209, 203, 197, 192, 188, 185, 183, 182], [185], [225, 229, 233, 236, 238, 239, 240, 240]
print(*[h.block(sky(over, line), 0.0, sun)['height'] for over, line, sun in [(soft, 222, 0.9), (hard, 222, 0.9), (dull, 215, 0.9), (soft, 222, -0.5)]])
`;
  const python = process.platform === 'win32' ? 'python' : 'python3';
  const r = spawnSync(python, ['-W', 'ignore', '-c', program, own, path.join(mkdtempSync(path.join(os.tmpdir(), 'haze-')), 'sky.png')], { encoding: 'utf8' });
  assert.equal(r.status, 0, r.stderr);
  const [soft, hard, dull, night] = r.stdout.trim().split(' ').map(Number);
  assert.equal(soft, 0);
  for (const [name, height] of Object.entries({ hard, dull, night })) assert.ok(height > limits.block, `${name}: ${height}`);
});
