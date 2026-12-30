// A page asks its rules only for what they have: each `Kind$.name` in a page's own files is looked up in the rules file it imports the kind from. The turner names a rule by its kinds once there are two of a name, so a rule that gains a brother in C# changes its name on the page, and a ladder there could no longer be climbed.
import assert from 'node:assert/strict';
import { existsSync, readFileSync, readdirSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { test } from 'node:test';
import { fileURLToPath, pathToFileURL } from 'node:url';

const tools = resolve(dirname(fileURLToPath(import.meta.url)), '..');

test('every page finds in its rules what it asks of them', async () => {
  const wrong = [];
  let asked = 0;
  for (const page of readdirSync(tools).map((d) => join(tools, d, 'page')).filter(existsSync))
    for (const f of readdirSync(page).filter((n) => n.endsWith('.js'))) {
      const text = readFileSync(join(page, f), 'utf8');
      for (const [, names, from] of text.matchAll(/import \{([^}]*\$[^}]*)\} from '(\.\/[\w-]+\.js)'/g)) {
        if (!existsSync(join(page, from))) continue;
        const rules = await import(pathToFileURL(join(page, from)));
        for (const name of names.split(',').map((n) => n.trim()).filter((n) => n.endsWith('$')))
          for (const [, member] of text.matchAll(new RegExp(`(?<![\\w$])${name.replace('$', '\\$')}\\.(\\w+)`, 'g'))) {
            asked++;
            if (rules[name]?.[member] === undefined) wrong.push(`${page.slice(tools.length + 1)}/${f}: ${name}.${member} is not in ${from}`);
          }
      }
    }
  assert.ok(asked > 100, `${asked} looked up`);
  assert.deepEqual(wrong, []);
});
