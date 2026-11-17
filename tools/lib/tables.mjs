// The weather's tables compared (T08): where two answers to the same question differ, the Editor's and the .NET build's, field by field or line by line; the kept answers the .NET tests check against; and the sea's samples read back from their exact bits.

export function differences(a, b, { skip = () => false } = {}) {
  const la = a.replace(/\r\n/g, '\n').trimEnd().split('\n'), lb = b.replace(/\r\n/g, '\n').trimEnd().split('\n');
  const found = [];
  for (let i = 0; i < Math.max(la.length, lb.length); i++) {
    const x = la[i] ?? '', y = lb[i] ?? '';
    if (x === y || (skip(x) && skip(y))) continue;
    const fx = x.split(/([|; ])/), fy = y.split(/([|; ])/);
    const fields = [];
    for (let k = 0; k < Math.max(fx.length, fy.length); k++) if (fx[k] !== fy[k]) fields.push({ at: k, a: fx[k] ?? '', b: fy[k] ?? '' });
    found.push({ line: i + 1, a: x, b: y, fields });
  }
  return found;
}

export function sayDifferences(found, { a = 'the Editor', b = 'the .NET build', most = 12 } = {}) {
  if (found.length === 0) return 'identical, number for number';
  const lines = [`${found.length === 1 ? '1 line differs' : `${found.length} lines differ`}:`];
  for (const d of found.slice(0, most)) {
    const fields = d.fields.slice(0, 6).map((f) => `${f.a || '(none)'} in ${a}, ${f.b || '(none)'} in ${b}`).join('; ');
    lines.push(`  line ${d.line}: ${fields}${d.fields.length > 6 ? `; and ${d.fields.length - 6} more` : ''}`);
  }
  if (found.length > most) lines.push(`  and ${found.length - most} more lines`);
  return lines.join('\n');
}

export function keptFile(blocks) {
  return blocks.map(({ ask, answer }) => `> ${ask.join(' ')}\n${answer.replace(/\r\n/g, '\n').trimEnd()}\n`).join('');
}

export function readKept(text) {
  const blocks = [];
  for (const line of text.replace(/\r\n/g, '\n').split('\n')) {
    if (line.startsWith('> ')) blocks.push({ ask: line.slice(2).split(' '), lines: [] });
    else if (blocks.length) blocks.at(-1).lines.push(line);
  }
  return blocks.map(({ ask, lines }) => ({ ask, answer: lines.join('\n').trimEnd() }));
}

const buffer = new DataView(new ArrayBuffer(8));

export function floatOf(hex) {
  buffer.setUint32(0, parseInt(hex, 16));
  return buffer.getFloat32(0);
}

export function doubleOf(hex) {
  buffer.setBigUint64(0, BigInt(`0x${hex}`));
  return buffer.getFloat64(0);
}

export const waveColumns = ['x', 'z', 'sea', 'height', 'vx', 'vy', 'vz', 'lifted', 'floated'];

export function readWaves(text) {
  return text.trim().split('\n').filter(Boolean).map((line) => {
    const w = line.trim().split(' ');
    const row = { i: Number(w[0]), bits: w.slice(1, 10), world: doubleOf(w[10]), drawn: Number(w[11]), count: Number(w[12]) };
    waveColumns.forEach((c, k) => { row[c] = floatOf(w[1 + k]); });
    return row;
  });
}

export function compareWaves(a, b) {
  const most = Object.fromEntries(waveColumns.map((c) => [c, 0]));
  let same = 0, rows = 0, counts = 0;
  for (let i = 0; i < Math.min(a.length, b.length); i++) {
    rows++;
    if (a[i].bits.join() === b[i].bits.join() && a[i].world === b[i].world) same++;
    if (a[i].drawn !== b[i].drawn || a[i].count !== b[i].count) counts++;
    for (const c of waveColumns) most[c] = Math.max(most[c], Math.abs(a[i][c] - b[i][c]));
  }
  return { rows, same, counts, most, lengths: a.length === b.length };
}
