// What the three benches share, proved with no card, compiler or Unity: the words that ask for the card and the clock, the lock and the lent PC, two versions played by turns, the clock's sums and tables, the film's words and what held it back, and the first run's paragraph.
import test from 'node:test';
import assert from 'node:assert/strict';
import { mkdirSync, mkdtempSync, readFileSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { encoderWords, filmSaid, heldBack } from './film.mjs';
import { paragraph, pastLittle, threeUp } from './first.mjs';
import { cardTaken, lacksOf, lentTo, moltenVk, runAll } from './machine.mjs';
import { Sequence, byTurns, framesOf } from './steps.mjs';
import { framesRead, movedBetween, partsOf, scriptsOf, summed, table, timeAsked } from './time.mjs';

const fresh = () => mkdtempSync(join(tmpdir(), 'bench-card-'));
const card = (more = {}) => ({ name: 'A card', driver: 'its', driverVersion: '1', vulkan: '1.3', card: true, halves: false, stampBits: 64, stampNanoseconds: 1, needs: [{ what: 'samplers in one pass', need: 12, has: 16 }], ...more });

async function withDesk(text, what) {
  const { BOAT_DESKTOP_LOCK: desk, BENCH_CARD: before } = process.env, file = join(fresh(), 'desktop-lock.txt');
  if (text !== null) writeFileSync(file, text);
  process.env.BOAT_DESKTOP_LOCK = file;
  delete process.env.BENCH_CARD;
  try {
    return await what(file);
  } finally {
    for (const [k, v] of [['BOAT_DESKTOP_LOCK', desk], ['BENCH_CARD', before]]) if (v === undefined) delete process.env[k]; else process.env[k] = v;
  }
}

test('without --card nothing is locked and the software driver draws', () => withDesk('Andrew, until five', async () => {
  let asked = 0;
  assert.deepEqual(await cardTaken(['draw', '--fine', '1'], 'x', { lock: () => asked++ }), ['draw', '--fine', '1']);
  assert.equal(asked, 0);
  assert.equal(process.env.BENCH_CARD, undefined);
}));

test('--card takes the graphics lock, is taken out of the words and is handed on to what is started', () => withDesk('', async () => {
  const asked = [];
  assert.deepEqual(await cardTaken(['draw', '--card', '--fine', '1'], 'kit-bench', { lock: (tool) => asked.push(tool) }), ['draw', '--fine', '1']);
  assert.deepEqual(asked, ['kit-bench']);
  assert.equal(process.env.BENCH_CARD, '1');
  await cardTaken(['draw'], 'child', { lock: (tool) => asked.push(tool) });
  assert.deepEqual(asked, ['kit-bench', 'child']);
}));

test('while desktop-lock.txt names somebody the card is left alone, before the lock and after waiting for it', async () => {
  let asked = 0;
  await withDesk('Andrew, until five\n', () => assert.rejects(cardTaken(['--card'], 'x', { lock: () => asked++ }), /somebody else has this PC .*Andrew, until five/));
  assert.equal(asked, 0);
  await withDesk('', (file) => assert.rejects(cardTaken(['--card'], 'x', { lock: () => writeFileSync(file, 'the nightly') }), /the nightly/));
  await withDesk(null, (file) => assert.equal(lentTo(file), null));
});

test('MoltenVK is pinned for both kinds of Mac: where from, how big and its hash', () => {
  for (const arch of ['arm64', 'x64']) {
    const pin = moltenVk[arch];
    assert.match(pin.url, /^https:\/\/repo1\.maven\.org\/maven2\/org\/lwjgl\/.*3\.3\.6/);
    assert.match(pin.sha256, /^[0-9a-f]{64}$/);
    assert.ok(pin.bytes < 3e6 && pin.inside.endsWith('libMoltenVK.dylib'));
  }
});

test('--time asks for the clock, but a number after it is a place\'s own moment; --beside asks for it too', () => {
  assert.deepEqual(timeAsked(['--fine', '1', '--time']), { rest: ['--fine', '1'], time: true, beside: null });
  assert.deepEqual(timeAsked(['--time', '--fine', '1']), { rest: ['--fine', '1'], time: true, beside: null });
  assert.deepEqual(timeAsked(['--time', '12.5']), { rest: ['--time', '12.5'], time: false, beside: null });
  assert.deepEqual(timeAsked(['--time', '3', '--time']), { rest: ['--time', '3'], time: true, beside: null });
  assert.deepEqual(timeAsked(['--beside', 'HEAD~1']), { rest: [], time: true, beside: 'HEAD~1' });
  assert.throws(() => timeAsked(['--beside', '--time']), /needs a commit or a folder/);
});

test('another version is a checkout, its scripts, or a commit; anything else is refused in words', () => {
  const folder = fresh(), scripts = join(folder, 'unity/Assets/Boat/Scripts');
  mkdirSync(join(scripts, 'Sky/Shaders'), { recursive: true });
  assert.equal(scriptsOf(folder), scripts);
  assert.equal(scriptsOf(scripts), scripts);
  assert.throws(() => scriptsOf(fresh()), /neither a checkout/);
  assert.throws(() => scriptsOf('no-such-commit-here'), /no such folder, and no such commit/);
});

test('one frame each is played over and over; many are laid by turns, the first of each pair changing', () => {
  const one = byTurns([{ name: 'old', lines: ['a', 'frame', 'b', 'save t t.f32'] }, { name: 'new', lines: ['c', 'frame', 'd'] }], 40);
  assert.deepEqual(one, ['clock', 'in old', 'a', 'in new', 'c', 'in old', 'frame', 'b', 'in new', 'frame', 'd', 'in old', 'save t t.f32', 'in new', 'again 40']);
  const many = byTurns(['old', 'new'].map((name) => ({ name, lines: ['frame', `${name}1`, 'frame', `${name}2`] })), 40);
  assert.deepEqual(many.filter((l) => /\d$/.test(l)), ['old1', 'new1', 'new2', 'old2']);
  assert.throws(() => framesOf(['a']), /nothing here is marked/);
});

test('the clock\'s lines become frames, a part named twice in one is summed, and the first ten are left out', () => {
  const lines = [];
  for (let r = 0; r < 40; r++) lines.push(`${r} 0 new whole ${r < 10 ? 100 : 5}`, `${r} 0 new sky ${r < 10 ? 90 : 1}`, `${r} 0 new sea 2`, `${r} 0 new sky ${r === 39 ? 11 : 1}`);
  const parts = partsOf(framesRead(lines.join('\n') + '\n').new);
  assert.deepEqual(parts.sky, { middle: 2, worst: (12 + 2 + 2) / 3 });
  assert.equal(parts['all parts'].middle, 4);
  assert.equal(parts['the whole frame, waited for'].middle, 5);
  assert.throws(() => partsOf([{ whole: 1 }]), /too few/);
  assert.deepEqual(summed([4, 1, 3, 2]), { middle: 2.5, worst: 4 });
});

test('the table says old, new and the change, and a part only one of them has', () => {
  const both = table({ old: { sky: { middle: 10, worst: 12 }, 'all parts': { middle: 10, worst: 12 } }, new: { sky: { middle: 5, worst: 6 }, rays: { middle: 1, worst: 1 }, 'all parts': { middle: 6, worst: 7 } } });
  assert.match(both, /sky +10\.0 +5\.000 +-50\.0% +12\.0 +6\.000/);
  assert.match(both, /rays +- +1\.000 +- /);
  assert.ok(both.indexOf('all parts') > both.indexOf('rays'));
});

test('the same numbers are kept once, each where a card may read from', () => {
  const seq = new Sequence(fresh(), 'nowhere');
  assert.equal(seq.block(Buffer.alloc(300, 1)), '@0:300');
  assert.equal(seq.block(Buffer.alloc(16, 2)), '@512:16');
  assert.equal(seq.block(Buffer.alloc(300, 1)), '@0:300');
  assert.equal(Buffer.concat(seq.blocks).length, 768);
});

test('a film goes to ffmpeg as raw pixels, and says what held it back', () => {
  const words = encoderWords({ width: 640, height: 360, rate: 24, out: 'a.mp4' });
  assert.ok(words.join(' ').includes('-f rawvideo -pix_fmt rgba -s 640x360 -r 24 -i -'));
  const film = { frames: 240, seconds: 4, waited: 1, telling: 0.2, people: 2, piped: 0.5, drawing: 0.9, copying: 0.1, whole: 4, out: 'a.mp4', card: { name: 'A card' } };
  assert.equal(heldBack(film), 'laying the people');
  assert.equal(heldBack({ ...film, people: 0 }), 'the drawing');
  assert.equal(heldBack({ ...film, people: 0, copying: 2 }), 'reading the pictures back');
  assert.match(filmSaid(film, { rate: 24, before: 6 }), /240 frames, 10\.0 s of film, in 10\.0 s .*\n +60\.0 a second all told/);
});

test('the first run says the card, what it lacks and how far the pictures differ', () => {
  const moved = { most: 9, mean: 0.15 }, said = paragraph({ cards: [card(), card({ needs: [{ what: 'texels across a picture', need: 8192, has: 4096 }] })], moved, past: 0.01, against: 'the kept picture' });
  assert.match(said, /The card is A card, driver its 1, Vulkan 1\.3\. For our shaders it lacks: texels across a picture \(ours need 8192, it has 4096\)\./);
  assert.match(said, /differs from the kept picture by 0\.150 of 255 on the mean and 9 at the most, with 1\.00%/);
  assert.match(paragraph({ cards: [card({ card: false })], moved, past: 0, against: 'x' }), /No graphics card here .*It lacks nothing/);
  assert.equal(lacksOf(card()).length, 0);
});

test('the pictures side by side with their difference, and how much of it is past a little', () => {
  const a = { width: 2, height: 1, rgb: Buffer.from([0, 0, 0, 10, 10, 10]) }, b = { width: 2, height: 1, rgb: Buffer.from([0, 0, 0, 10, 10, 16]) }, up = threeUp(a, b);
  assert.deepEqual([up.readUInt32BE(16), up.readUInt32BE(20)], [14, 1]);
  assert.equal(pastLittle(a.rgb, b.rgb), 1 / 6);
  assert.deepEqual(movedBetween(a.rgb, b.rgb), { most: 6, mean: 1, share: 1 / 6 });
});

test('many commands run side by side answer in their order, and the first that fails is told', () => {
  const say = (n) => [process.execPath, ['-e', `setTimeout(() => console.log(${n}), ${30 - n * 10})`]];
  assert.deepEqual(runAll([say(0), say(1), say(2)], process.env).map((s) => s.trim()), ['0', '1', '2']);
  assert.throws(() => runAll([[process.execPath, ['-e', 'console.error("a fault in the shader"); process.exit(3)']]], process.env), /a fault in the shader/);
});

test('the host reads every kind of line the lists hold', () => {
  const host = readFileSync(new URL('./host.c', import.meta.url), 'utf8');
  for (const kind of ['in', 'part', 'frame', 'again', 'clock', 'film', 'tex', 'target', 'depth', 'wipe', 'mesh', 'storage', 'mips', 'compute', 'store', 'into', 'draw', 'image', 'sampler', 'pass', 'bind', 'save'])
    assert.ok(host.includes(`!strcmp(kind, "${kind}")`), kind);
});
