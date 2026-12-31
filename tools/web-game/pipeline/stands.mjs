// Puts the two images of a commit in containers of their own on this machine, asks for their health and their version through the front, has a party made, sees that two players see each other, that a page a player keeps for ever and the first screen come as they should, and takes all away again. Usage: node tools/web-game/pipeline/stands.mjs [--commit <commit>] [--to <registry/owner>]
import assert from 'node:assert/strict';
import { met, party } from './party.mjs';
import { named } from './images.mjs';
import { commitOf, said, stands } from './lib.mjs';

const version = commitOf(said('--commit') ?? 'HEAD'), from = Date.now(), s = await stands('stands', named(version.commit)), says = (what) => console.log(`${((Date.now() - from) / 1000).toFixed(1)} s: ${what}`);
try {
  says('both are healthy behind the front');
  assert.deepEqual(await (await fetch(`${s.at}/version`)).json(), version);
  assert.deepEqual(JSON.parse(s.compose('exec', '-T', 'room', 'node', '-e', "fetch('http://127.0.0.1:8090/version').then((r) => r.text()).then(console.log)")), version);
  says(`both say they are ${version.commit.slice(0, 8)} of ${version.date}`);
  const first = await fetch(`${s.at}/p/K7QM4X`), html = await first.text(), script = /src="(start\.[0-9a-f]{10}\.js)"/.exec(html)[1], kept = await fetch(`${s.at}/${script}`);
  assert.match(html, new RegExp(`data-version="${version.commit.slice(0, 8)}"`));
  assert.equal(first.headers.get('cache-control'), 'no-cache');
  assert.match(kept.headers.get('cache-control'), /immutable/);
  assert.ok(['br', 'gzip'].includes(kept.headers.get('content-encoding')));
  assert.equal((await fetch(`${s.at}/start.0123456789.js`)).status, 404);
  says('the first screen and what a browser keeps come as they should');
  const two = await party(s.at);
  assert.ok(await met(two), 'two players see each other');
  two.forEach((p) => p.leaves());
  says('a party was made, and two players see each other');
} finally {
  s.away();
}
