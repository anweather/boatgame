// The page of the pass through broken ledges (699): once it is made, it opens, its own body walks the whole way, and nothing fails in it.
import assert from 'node:assert';
import { spawnSync } from 'node:child_process';
import { existsSync, mkdtempSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';

const made = fileURLToPath(new URL('out/ledges-pass.html', import.meta.url)), look = fileURLToPath(new URL('look.mjs', import.meta.url));

test('the way is walked from its mouth to the high place', { skip: existsSync(made) ? false : 'the page is not made here: node tools/ledges-page/make.mjs' }, () => {
  const said = spawnSync(process.execPath, [look, mkdtempSync(join(tmpdir(), 'ledges-')), '0/noon', '--size', '320x180', '--walked'], { encoding: 'utf8' });
  assert.match(said.stdout, /nothing wrong/);
  assert.equal(said.status, 0, said.stdout + said.stderr);
});
