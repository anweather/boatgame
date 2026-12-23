// The first run on a machine with a real graphics card: the open sea at noon and one house drawn on the card, the sea again by the software driver (or its kept picture where a machine has none), and one paragraph of what was found: the card, its driver, what it lacks for our shaders and how far the two pictures differ, with a picture of both and the difference. Usage: node tools/bench-card/first.mjs <folder> [--size 1280x720]; node tools/bench-card/first.mjs keep makes the kept picture again.
import { spawnSync } from 'node:child_process';
import { createHash } from 'node:crypto';
import { existsSync, mkdirSync, readFileSync, readdirSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { readPng } from '../kit-bench/lib.mjs';
import { png } from './lib.mjs';
import { cardSaid, cardTaken, cardsSeen, lacksOf } from './machine.mjs';
import { movedBetween } from './time.mjs';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..');
const keptAt = join(here, 'kept'), keptSize = '640x360';
const view = ['--look', 'noon', '--looks', 'all', '--frames', '16', '--foam-seconds', '4'];
const shaderFolders = ['Sea', 'Sky', 'Air', 'World'].map((f) => join(root, 'unity/Assets/Boat/Scripts', f, 'Shaders'));

export function shadersHash() {
  const h = createHash('sha256');
  for (const f of shaderFolders) for (const name of readdirSync(f).filter((n) => /\.(shader|hlsl|compute)$/.test(n)).sort()) h.update(name).update(readFileSync(join(f, name), 'utf8').replaceAll('\r\n', '\n'));
  return h.digest('hex').slice(0, 16);
}

const picture = (file) => readPng(readFileSync(file));

export function threeUp(card, software) {
  const { width, height } = card, gap = 4, wide = width * 3 + gap * 2, out = Buffer.alloc(wide * height * 3, 40);
  const apart = Buffer.from(card.rgb.map((v, i) => Math.min(255, Math.abs(v - software.rgb[i]) * 8)));
  [card.rgb, software.rgb, apart].forEach((rgb, k) => {
    for (let y = 0; y < height; y++) rgb.copy(out, (y * wide + k * (width + gap)) * 3, y * width * 3, (y + 1) * width * 3);
  });
  return png(wide, height, out);
}

export function pastLittle(a, b, little = 2) {
  let past = 0;
  for (let i = 0; i < a.length; i++) past += Math.abs(a[i] - b[i]) > little;
  return past / a.length;
}

export function paragraph({ cards, moved, past, against }) {
  const last = cards[0], needs = new Map();
  for (const n of cards.flatMap(lacksOf)) needs.set(n.what, n);
  const lacks = [...needs.values()].map((n) => (n.need > 1 ? `${n.what} (ours need ${n.need}, it has ${n.has})` : n.what));
  return [
    last.card ? `The card is ${cardSaid(last)}.` : `No graphics card here answers Vulkan, so all of this was drawn by the software driver, ${cardSaid(last)}.`,
    lacks.length ? `For our shaders it lacks: ${lacks.join('; ')}.` : 'It lacks nothing our shaders need.',
    last.halves ? 'Because it cannot read 32-bit pictures smoothly, the smooth ones are kept in 16 bits, as the game keeps them, so a little more difference is to be expected.' : '',
    last.stampBits ? `Its clock counts in steps of ${last.stampNanoseconds} billionths of a second, so --time works part by part.` : 'It has no clock of its own, so --time gives whole frames only.',
    moved ? `The open sea at noon differs from ${against} by ${moved.mean.toFixed(3)} of 255 on the mean and ${moved.most} at the most, with ${(past * 100).toFixed(2)}% of the numbers more than 2 apart.` : `There was no software picture to set beside it: ${against}.`,
  ].filter(Boolean).join(' ');
}

function bench(which, words, card) {
  const { BENCH_CARD: _, ...plain } = process.env;
  return spawnSync(process.execPath, [join(here, '..', `${which}-bench`, 'bench.mjs'), 'draw', ...words], { env: card ? process.env : plain, encoding: 'utf8', maxBuffer: 64 << 20 });
}

function keep() {
  mkdirSync(keptAt, { recursive: true });
  const r = bench('sea', [...view, '--size', keptSize, '--out', join(keptAt, 'sea-noon.png')], false);
  if (r.status) throw new Error(r.stderr);
  writeFileSync(join(keptAt, 'sea-noon.json'), JSON.stringify({ shaders: shadersHash(), size: keptSize, view: view.join(' ') }, null, 1) + '\n');
  console.log(`first: kept ${join(keptAt, 'sea-noon.png')}`);
}

async function first(args) {
  const rest = await cardTaken([...args, '--card'], 'first'), out = resolve(rest[0]), files = { card: join(out, 'sea-card.png'), software: join(out, 'sea-software.png') };
  mkdirSync(out, { recursive: true });
  const sea = await import('../sea-bench/bench.mjs'), kit = await import('../kit-bench/bench.mjs');
  sea.draw(sea.options([...view, '--size', keptSize, '--out', files.card]));
  await kit.draw(kit.options(['village:coastal-village', 'house', join(out, 'kit'), '--count', '1', '--views', 'street', '--no-sheet', '--size', keptSize]));
  const r = bench('sea', [...view, '--size', keptSize, '--out', files.software], false), kept = JSON.parse(readFileSync(join(keptAt, 'sea-noon.json'), 'utf8'));
  const old = kept.shaders === shadersHash() ? '' : ', which was made from older shaders than these, so part of the difference may be theirs';
  const software = r.status === 0 ? files.software : join(keptAt, 'sea-noon.png');
  const against = r.status === 0 ? "this machine's own software driver" : `the kept picture of the software driver${old}`;
  const [ours, theirs] = [files.card, software].map(picture);
  writeFileSync(join(out, 'beside.png'), threeUp(ours, theirs));
  const said = paragraph({ cards: cardsSeen, moved: movedBetween(ours.rgb, theirs.rgb), past: pastLittle(ours.rgb, theirs.rgb), against });
  writeFileSync(join(out, 'found.txt'), said + '\n');
  writeFileSync(join(out, 'cards.json'), JSON.stringify(cardsSeen, null, 1) + '\n');
  console.log(`\n${said}\n\nfirst: ${join(out, 'beside.png')}: the card's picture, the software's, and the difference eight times over\nfirst: ${join(out, 'found.txt')}, ${join(out, 'cards.json')}`);
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const args = process.argv.slice(2);
  try {
    if (!args[0] || args[0].startsWith('--')) throw new Error('usage: node tools/bench-card/first.mjs <folder> | keep');
    if (args[0] === 'keep') keep();
    else await first(args);
  } catch (e) {
    console.error(`first: ${e.message}`);
    process.exit(1);
  }
}
