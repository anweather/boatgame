// Cuts one plain figure out of the walk's people: the first build in its middle fineness (the coarsest looks torn from near by), with only what somebody of a party can be seen doing. It is sent before the people and stands in for a friend until they are here; people.js reads it as it reads the others.
import { gzipSync, gunzipSync } from 'node:zlib';

export const Does = ['walking', 'chasing', 'arms round the knees, knees up', 'hands on the knees, on a seat', 'hailing, standing', 'swimming', 'treading water', 'climbing', 'leaping', 'standing easy'], Level = 1;
const levelLong = ([n, corners]) => n * (3 * 2 + 3 + 4 + 2) + corners * 2;

export function plainOf(texts) {
  const all = gunzipSync(Buffer.concat(texts.map((t) => Buffer.from(JSON.parse(t), 'base64')))), size = all.readUInt32LE(0), said = JSON.parse(all.toString('utf8', 4, 4 + size)), bytes = all.subarray(4 + size);
  const build = said.builds[0], past = (n) => build.levels.slice(0, n).reduce((sum, l) => sum + levelLong(l), build.from), level = build.levels[Level], laidAt = past(build.levels.length), wide = said.bones * 3 + 4, acts = said.acts.filter((a) => Does.includes(a.name)), rows = acts.reduce((sum, a) => sum + a.rows, 0), laid = Buffer.alloc(rows * wide * 2);
  if (acts.length !== Does.length) throw new Error('the people no longer do all that a plain figure needs');
  for (let c = 0; c < wide; c++) {
    const from = laidAt + c * said.rows * 2, to = c * rows * 2, column = new Int32Array(said.rows);
    for (let r = 0, was = 0; r < said.rows; r++) {
      const d = bytes[from + r] | (bytes[from + said.rows + r] << 8);
      column[r] = was += (d >>> 1) ^ -(d & 1);
    }
    acts.flatMap((a) => Array.from({ length: a.rows }, (_, k) => column[a.row + k])).forEach((v, r, kept) => {
      const d = v - (r ? kept[r - 1] : 0), z = ((d << 1) ^ (d >> 31)) & 0xffff;
      laid[to + r] = z & 0xff;
      laid[to + rows + r] = z >> 8;
    });
  }
  let row = 0;
  const head = Buffer.from(JSON.stringify({ ...said, rows, looks: [], plain: true, acts: acts.map((a) => ({ ...a, row: (row += a.rows) - a.rows })), builds: [{ ...build, from: 0, levels: [level] }] })), long = Buffer.alloc(4);
  long.writeUInt32LE(head.length);
  return JSON.stringify(gzipSync(Buffer.concat([long, head, bytes.subarray(past(Level), past(Level + 1)), laid]), { level: 9 }).toString('base64'));
}
