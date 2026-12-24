// The drawer of the walking page here (serve.mjs): a number kept is written into its own file, that number and nothing else, and put back as it was; what is not listed, no number at all, or changed under the drawer is never written; only this machine's own page may ask; a rule turned while the page runs is felt by what was made before; and nothing of it is in the page that goes online.
import assert from 'node:assert/strict';
import { mkdtempSync, readFileSync, readdirSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { test } from 'node:test';
import { pathToFileURL } from 'node:url';
import { root } from './make.mjs';
import { Numbers, ours, rulesOf, written } from './serve.mjs';

const folder = mkdtempSync(join(tmpdir(), 'drawer-')), file = join(folder, 'Near.cs'), text = '\ufeffpublic static class Near\n{\n    public const float Round = 0.46f, High = -2f, Half = Round * 0.5f;\n    public const double Wall = 0.75;\n}\n';
test.after(() => rmSync(folder, { recursive: true }));

function drawer() {
  writeFileSync(file, text);
  const bare = text.slice(1), number = (name, said, value, turns = true) => ({ type: 'Near', name, at: bare.indexOf(said, bare.indexOf(`${name} =`)), text: said, value, turns, asked: true, setting: false });
  const n = new Numbers([{ file, says: '', numbers: [number('Round', '0.46f', 0.46), number('High', '-2f', -2), number('Half', 'Round * 0.5f', 0.23, false), number('Wall', '0.75', 0.75)] }], folder);
  n.finds();
  return n;
}

test('a number tried is written nowhere, one kept is written alone, and back is as it was', () => {
  const n = drawer();
  n.turn('Near.cs Near Round', 0.6125);
  assert.equal(readFileSync(file, 'utf8'), text);
  assert.deepEqual(n.asked.map(({ was, now }) => [was, now]), [['0.46f', '0.6125f']]);
  n.keep('Near.cs Near Round');
  assert.equal(readFileSync(file, 'utf8'), text.replace('0.46f', '0.6125f'));
  n.turn('Near.cs Near High', 3);
  n.turn('Near.cs Near Wall', 2);
  n.keep('Near.cs Near Wall');
  n.keep('Near.cs Near High');
  assert.equal(readFileSync(file, 'utf8'), text.replace('0.46f', '0.6125f').replace('-2f', '3f').replace('0.75', '2.0'));
  for (const name of ['Round', 'High', 'Wall']) n.back(`Near.cs Near ${name}`);
  assert.equal(readFileSync(file, 'utf8'), text);
  assert.deepEqual(n.asked, []);
});

test('nothing but a listed number is ever written', () => {
  const n = drawer();
  for (const id of ['Near.cs Near Half', 'Near.cs Near Other', '../x']) assert.throws(() => n.turn(id, 1), /not in the drawer/);
  for (const v of [NaN, Infinity, 1e12]) assert.throws(() => n.turn('Near.cs Near Round', v), /no number/);
  n.turn('Near.cs Near Round', 1);
  writeFileSync(file, text.replace('class Near', 'class Nearer'));
  assert.throws(() => n.keep('Near.cs Near Round'), /changed under/);
  assert.equal(readFileSync(file, 'utf8'), text.replace('class Near', 'class Nearer'));
  assert.deepEqual(new Numbers([{ file: join(tmpdir(), 'Elsewhere.cs'), says: '', numbers: [] }], folder).files, []);
  assert.deepEqual([written(0.1 + 0.2, '1f'), written(3, '1.0'), written(-0.5, '1f'), written(1e-7, '1f')], ['0.3f', '3.0', '-0.5f', '1e-7f']);
});

test('only this machine\'s own page may turn, keep or read', () => {
  const asks = (method, host, origin, type = 'application/json') => ours({ method, headers: { host, origin, 'content-type': type } }, 8150);
  assert.ok(asks('GET', '127.0.0.1:8150') && asks('POST', 'localhost:8150', 'http://localhost:8150'));
  assert.ok(!asks('GET', 'elsewhere.example:8150') && !asks('POST', '127.0.0.1:8150', 'https://elsewhere.example') && !asks('POST', '127.0.0.1:8150') && !asks('POST', '127.0.0.1:8150', 'http://127.0.0.1:8150', 'text/plain'));
});

test('what was made before a rule was turned goes by the new one', async () => {
  const rule = (far) => `class Walk { Far() { return ${far}; } }\nexport const Walk$ = { Far: ${far}, fresh: () => new Walk(), Twice: (a) => a * ${far} };\nexport const $classes = { Walk };\n`;
  writeFileSync(join(folder, 'package.json'), '{"type":"module"}');
  for (const [k, far] of [[0, 1], [1, 5]]) writeFileSync(join(folder, `${k}.js`), rule(far));
  writeFileSync(join(folder, 'rules.js'), rulesOf(rule(1)).replace('./turned/0.js', './0.js'));
  const { Walk$, $turn } = await import(pathToFileURL(join(folder, 'rules.js'))), one = Walk$.fresh(), { Twice } = Walk$;
  assert.deepEqual([one.Far(), Walk$.Far, Twice(2)], [1, 1, 2]);
  $turn(await import(pathToFileURL(join(folder, '1.js'))), 1);
  assert.deepEqual([one.Far(), Walk$.Far, Twice(2)], [5, 5, 10]);
});

test('the page that goes online has no drawer in it, and asks for the rules\' numbers where it uses them', () => {
  const page = join(root, 'tools/walk-page/page');
  for (const f of readdirSync(page).filter((n) => /\.(js|html|css)$/.test(n))) {
    const said = readFileSync(join(page, f), 'utf8');
    assert.ok(!/drawer|\/numbers\/|\$turn|\$classes/.test(said), f);
    for (const [, taken] of said.matchAll(/\{([^{}]*)\} = \w+\$[;,]/g)) for (const name of taken.split(',').map((n) => n.split(':')[0].trim())) assert.ok(/^(Luck|ShareAt|Cutoff)$/.test(name), `${f} keeps ${name} from before it was turned`);
  }
});
