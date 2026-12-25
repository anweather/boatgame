// Unity's Linux editor archive, read by the block: an .xz of several gigabytes made of blocks that stand alone, so only those that hold a wanted file are fetched and unpacked, side by side.
import { spawn } from 'node:child_process';
import { createHash } from 'node:crypto';
import { mkdirSync, rmSync, writeFileSync } from 'node:fs';
import { cpus } from 'node:os';
import path from 'node:path';
import { Readable } from 'node:stream';
import zlib from 'node:zlib';

const padded = (n, to) => Math.ceil(n / to) * to;
const word = (n) => { const b = Buffer.alloc(4); b.writeUInt32LE(n >>> 0); return b; };

export function varint(n) {
  const out = [];
  do { const low = n % 128; n = Math.floor(n / 128); out.push(n ? low | 128 : low); } while (n);
  return out;
}

export function blocksOf(index) {
  let at = 1;
  const next = () => { let value = 0, scale = 1, b; do { b = index[at++]; value += (b & 127) * scale; scale *= 128; } while (b > 127); return value; };
  const blocks = [], count = next();
  for (let i = 0, from = 12, opened = 0; i < count; i++) {
    const packed = next(), size = next();
    blocks.push({ from, packed, size, opened });
    from += padded(packed, 4);
    opened += size;
  }
  return blocks;
}

export function aloneStream(head, flags, block, bytes) {
  const records = [0, 1, ...varint(block.packed), ...varint(block.size)];
  while (records.length % 4) records.push(0);
  const index = Buffer.from(records), ends = Buffer.concat([word((index.length + 4) / 4 - 1), flags]);
  return Buffer.concat([head, bytes, index, word(zlib.crc32(index)), word(zlib.crc32(ends)), ends, Buffer.from('YZ')]);
}

export function parseBlocks(text) {
  return text.split(',').flatMap((part) => {
    const [a, b = a] = part.trim().split('-').map(Number);
    return Array.from({ length: b - a + 1 }, (_, i) => a + i);
  });
}

export function writeBlocks(numbers) {
  const runs = [];
  for (const n of [...numbers].sort((a, b) => a - b)) {
    if (runs.length && runs.at(-1)[1] === n - 1) runs.at(-1)[1] = n;
    else runs.push([n, n]);
  }
  return runs.map(([a, b]) => (a === b ? `${a}` : `${a}-${b}`)).join(',');
}

const text = (b, at, length) => b.subarray(at, at + length).toString('utf8').split('\0')[0];

function isHeader(b, at) {
  if (text(b, at + 257, 5) !== 'ustar') return false;
  let sum = 0;
  for (let i = 0; i < 512; i++) sum += i >= 148 && i < 156 ? 32 : b[at + i];
  return sum === parseInt(text(b, at + 148, 8), 8);
}

export function tarReader(wanted, found) {
  let kept = Buffer.alloc(0), keptAt = 0, next = null, longName = null, longFrom = null;
  return (bytes, opened) => {
    const joined = keptAt + kept.length === opened;
    if (!joined) { next = null; longName = null; }
    const b = joined && kept.length ? Buffer.concat([kept, bytes]) : bytes, start = joined ? keptAt : opened;
    let at = next === null ? 0 : next - start;
    if (next === null) while (at + 512 <= b.length && !isHeader(b, at)) at += 512;
    while (at + 512 <= b.length) {
      if (!b[at]) { at += 512; continue; }
      const size = parseInt(text(b, at + 124, 12), 8) || 0, kind = String.fromCharCode(b[at + 156]), end = at + 512 + padded(size, 512);
      const prefix = b[at + 263] === 48 ? text(b, at + 345, 155) : '';
      const name = longName ?? (prefix ? `${prefix}/` : '') + text(b, at, 100);
      const isFile = kind === '0' || kind === '\0', want = kind === 'L' || kind === 'x' || (isFile && wanted(name));
      if (want && end > b.length) break;
      const body = want ? b.subarray(at + 512, at + 512 + size) : null;
      if (kind === 'L') { longName = body.toString('utf8').replace(/\0+$/, ''); longFrom = start + at; }
      else if (kind === 'x') { longName = / path=(.*)\n/.exec(body.toString('utf8'))?.[1] ?? null; longFrom = start + at; }
      else {
        if (want) found(name, body, longFrom ?? start + at, start + at + 512 + size, parseInt(text(b, at + 100, 8), 8));
        longName = null;
        longFrom = null;
      }
      at = end;
    }
    next = start + at;
    kept = at < b.length ? Buffer.from(b.subarray(at)) : Buffer.alloc(0);
    keptAt = at < b.length ? start + at : start + b.length;
  };
}

export async function fetched(url, headers = {}) {
  for (let tries = 1; ; tries++) {
    try {
      const r = await fetch(url, { headers });
      if (!r.ok || (headers.Range && r.status !== 206)) throw new Error(`${r.status} for ${url}`);
      return Buffer.from(await r.arrayBuffer());
    } catch (e) {
      if (tries === 5) throw new Error(`cannot fetch ${url}: ${e.cause?.message ?? e.message}`);
      await new Promise((done) => setTimeout(done, 500 * 2 ** tries));
    }
  }
}

const unpacked = (stream) => new Promise((done, failed) => {
  const xz = spawn('xz', ['-dc']), out = [];
  let said = '';
  xz.on('error', () => failed(new Error('xz is not on this machine: it unpacks the Editor\'s archive (apt-get install xz-utils)')));
  xz.stdout.on('data', (d) => out.push(d));
  xz.stderr.on('data', (d) => (said += d));
  xz.on('close', (code) => (code ? failed(new Error(`xz: ${said.trim()}`)) : done(Buffer.concat(out))));
  xz.stdin.on('error', () => {});
  xz.stdin.end(stream);
});

export async function unpackEditor(url, size, folder, wanted, known) {
  const range = (from, length) => fetched(url, { Range: `bytes=${from}-${from + length - 1}` });
  const [head, foot] = await Promise.all([range(0, 12), range(size - 12, 12)]);
  if (foot.subarray(10).toString() !== 'YZ') throw new Error(`${url} does not end as an .xz file`);
  const flags = foot.subarray(8, 10), indexSize = (foot.readUInt32LE(4) + 1) * 4;
  const blocks = blocksOf(await range(size - 12 - indexSize, indexSize)), numbers = known ?? blocks.map((_, i) => i);
  const used = new Set(), holding = (at) => blocks.findIndex((b) => at < b.opened + b.size);
  let files = 0;
  const keep = kept(folder);
  const read = tarReader(wanted, (name, body, from, end, mode) => {
    keep(name, body, from, end, mode);
    files++;
    for (let i = holding(from); i <= holding(end - 1); i++) used.add(i);
  });
  const ready = new Map(), workers = cpus().length * 2;
  let taken = 0, given = 0;
  await Promise.all(Array.from({ length: workers }, async () => {
    while (taken < numbers.length) {
      const mine = taken++;
      while (mine > given + workers * 2) await new Promise((done) => setTimeout(done, 20));
      const block = blocks[numbers[mine]];
      ready.set(mine, await unpacked(aloneStream(head, flags, block, await range(block.from, padded(block.packed, 4)))));
      for (; ready.has(given); given++) { read(ready.get(given), blocks[numbers[given]].opened); ready.delete(given); }
    }
  }));
  return { files, blocks: writeBlocks(used), megabytes: Math.round(numbers.reduce((sum, i) => sum + blocks[i].packed, 0) / 1e6) };
}

const kept = (folder) => (name, body, from, end, mode) => {
  const to = path.join(folder, name);
  mkdirSync(path.dirname(to), { recursive: true });
  writeFileSync(to, body, { mode: mode & 0o100 ? 0o755 : 0o644 });
};

export async function unpackPackage(url, sum, folder, wanted) {
  const inside = (name) => name.replace(/^[^/]+\//, ''), keep = kept(folder);
  for (let tries = 1; ; tries++) {
    try {
      const r = await fetch(url), hash = createHash('sha1'), read = tarReader((name) => wanted(inside(name)), (name, ...rest) => keep(inside(name), ...rest));
      if (!r.ok) throw new Error(`${r.status}`);
      mkdirSync(folder, { recursive: true });
      let at = 0;
      const opened = Readable.fromWeb(r.body).on('data', (d) => hash.update(d)).pipe(zlib.createGunzip({ chunkSize: 1 << 20 }));
      for await (const chunk of opened) { read(chunk, at); at += chunk.length; }
      if (sum && hash.digest('hex') !== sum) throw new Error('it came broken');
      return;
    } catch (e) {
      rmSync(folder, { recursive: true, force: true });
      if (tries === 5) throw new Error(`cannot fetch ${url}: ${e.cause?.message ?? e.message}`);
    }
  }
}
