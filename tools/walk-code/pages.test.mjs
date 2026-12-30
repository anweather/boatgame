// Every page that runs on the game's own rules can still be made: each list a page's tool asks of the turner (a const named Asked, Weather, Kite, Crew or Chair) is found in its text and turned from the C# of today, with the files of the folder it names Own where its rules are not the game's yet, four at a time. A rule that grew a call the turner refuses is told here and not by whoever makes the page next. walk-sail's lists stand on files of its own and are turned by sail.test.mjs. Left out, and said so, where there is no .NET.
import assert from 'node:assert/strict';
import { spawn } from 'node:child_process';
import { mkdtempSync, readFileSync, readdirSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { test } from 'node:test';
import { hasNet, root, turner } from './make.mjs';

const skip = hasNet() ? false : 'no .NET 8 on this machine: the pages\' rules are not turned', tools = join(root, 'tools');
const Lists = /^(?:export )?const (Asked|Weather|Kite|Crew|Chair) = (\[[\s\S]*?\])(?:;|, [A-Z]\w+ = .*;)$/gm;

export const asked = () => readdirSync(tools, { withFileTypes: true }).filter((d) => d.isDirectory() && d.name !== 'walk-sail').flatMap((d) => readdirSync(join(tools, d.name)).filter((f) => f.endsWith('.mjs') && !f.endsWith('.test.mjs')).flatMap((f) => {
  const text = readFileSync(join(tools, d.name, f), 'utf8');
  if (!/walk-code\/make\.mjs|function turner/.test(text)) return [];
  const own = text.match(/^const Own = '([^']+)';$/m)?.[1], files = own ? readdirSync(join(root, own)).filter((c) => c.endsWith('.cs') && c !== 'Program.cs').flatMap((c) => ['--with', join(root, own, c)]) : [];
  return [...text.matchAll(Lists)].map(([, name, list]) => ({ files, name: `${d.name}/${f} ${name}`, types: Function(`return ${list}`)(), ways: ['--small', '--apart'].filter((w) => text.includes(`'${w}'`)) }));
}));

test('the lists of the pages are found', () => {
  const names = asked().map((a) => a.name.split(' ')[0]);
  for (const page of ['kite-page', 'lamp-page', 'stem-page', 'erosion-page', 'hollow-way-page', 'black-river-page', 'hollow-page', 'cave-page', 'deep-page']) assert.ok(names.some((n) => n.startsWith(page)), page);
});

test('every page\'s rules can be turned today', { skip }, async () => {
  const made = turner(), folder = mkdtempSync(join(tmpdir(), 'pages-')), left = asked(), wrong = [];
  const turns = async () => {
    for (let one; (one = left.shift());) {
      const at = spawn('dotnet', [made, root, join(folder, `${left.length}.js`), ...one.types, ...one.ways, ...one.files], { stdio: ['ignore', 'pipe', 'pipe'] });
      let said = '', cried = '';
      at.stdout.on('data', (d) => (said += d));
      at.stderr.on('data', (d) => (cried += d));
      await new Promise((done) => at.on('close', done));
      const told = JSON.parse(said || '{}');
      if (!told.fine) wrong.push(`${one.name}:\n  ${(told.refused ?? [cried]).join('\n  ')}`);
    }
  };
  await Promise.all([1, 2, 3, 4].map(turns));
  rmSync(folder, { recursive: true });
  assert.deepEqual(wrong, []);
});
