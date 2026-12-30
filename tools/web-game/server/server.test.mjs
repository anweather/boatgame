// The room server on real sockets (room-server.mjs): where a page may come from, each limit and what happens at it, rubbish that arrives, a reader who does not read, and that neither the log nor an answer names anybody. Left out where `ws` is not installed: npm ci in tools/web-game/server.
import assert from 'node:assert/strict';
import { connect } from 'node:net';
import { existsSync } from 'node:fs';
import { describe, test } from 'node:test';
import { setTimeout as rest } from 'node:timers/promises';

const skip = existsSync(new URL('node_modules/ws', import.meta.url)) ? false : 'ws is not installed: npm ci in tools/web-game/server', o = { skip, timeout: 30000 };
const { RoomServer } = skip ? {} : await import('./room-server.mjs'), { WebSocket } = skip ? {} : await import('ws');
const key = (n) => n.toString(16).padStart(32, '0');

async function begun(limits = {}, more = {}) {
  const said = [], server = new RoomServer({ limits, says: (w) => said.push(w), ...more }), port = await server.opens(0), at = `127.0.0.1:${port}`, open = [];
  const makes = async (headers = { origin: `http://${at}` }) => fetch(`http://${at}/party`, { method: 'POST', headers });
  const comes = (headers = { origin: `http://${at}` }) => new Promise((done) => {
    const s = new WebSocket(`ws://${at}/room`, { headers }), words = [], one = { s, words, says: (w) => s.send(typeof w === 'string' ? w : JSON.stringify(w)), of: (t) => words.filter((w) => w.t === t) };
    one.closed = new Promise((r) => s.on('close', (code) => r(code)));
    s.on('error', () => {});
    s.on('unexpected-response', (_, r) => (done({ refused: r.statusCode }), s.terminate()));
    s.on('message', (d) => words.push(...[JSON.parse(d)].flat()));
    s.on('open', () => (open.push(one), done(one)));
  });
  const sits = async (party, n, room = 'town') => {
    const one = await comes();
    one.says({ t: 'hello', party, key: key(n), rooms: [] });
    one.says({ t: 'in', r: room, s: {} });
    await until(() => one.of('all').length);
    one.peer = one.of('hi')[0].peer;
    return one;
  };
  return { server, said, at, port, makes, comes, sits, party: async () => (await (await makes()).json()).party, close: async () => (open.forEach((x) => x.s.terminate()), server.closes()) };
}

async function until(f, ms = 6000) {
  for (const end = Date.now() + ms; Date.now() < end; await rest(10)) if (f()) return;
  assert.fail(`never: ${f}`);
}

const held = (name, limits, does, more) => test(name, o, async () => {
  const b = await begun(limits, more);
  try {
    await does(b);
  } finally {
    await b.close();
  }
});

describe('the room server', { concurrency: 5 }, () => {
  held('a page of another host is not let in, nor one that says no host', {}, async (b) => {
    for (const headers of [{}, { origin: 'https://elsewhere.example' }, { origin: 'null' }, { origin: `http://${b.at}.elsewhere.example` }]) {
      assert.equal((await b.makes(headers)).status, 403);
      assert.equal((await b.comes(headers)).refused, 403);
    }
    assert.equal((await b.makes()).status, 201);
    assert.equal((await fetch(`http://${b.at}/healthz`)).status, 200);
    assert.equal((await fetch(`http://${b.at}/party`)).status, 405);
    assert.equal((await fetch(`http://${b.at}/parties`)).status, 404);
  });

  held('two of one party hear each other, one of another hears nothing', {}, async (b) => {
    const [p, q] = [await b.party(), await b.party()], [one, two, far] = [await b.sits(p, 1), await b.sits(p, 2), await b.sits(q, 1)];
    one.says({ t: 'is', r: 'town', s: { at: [1, 2, 3], '<b>': '</script>' } });
    await until(() => two.of('is').some((w) => w.s.at));
    assert.deepEqual(two.of('is').at(-1), { t: 'is', r: 'town', p: one.peer, s: { at: [1, 2, 3], '<b>': '</script>' } });
    one.says({ t: 'bye' });
    await until(() => two.of('left').length);
    assert.equal(far.of('is').length + far.of('left').length, 0);
    assert.ok(!JSON.stringify([...two.words, ...far.words]).includes(key(1)));
  });

  held('the ninth is told the party is full', {}, async (b) => {
    const p = await b.party();
    for (let i = 0; i < 8; i++) await b.sits(p, i);
    const nine = await b.comes();
    nine.says({ t: 'hello', party: p, key: key(9), rooms: [] });
    assert.equal(await nine.closed, 4003);
  });

  held('rubbish closes the line of who sent it and nobody else\'s', { perAddress: { connections: 99, comes: { most: 99, each: 99 }, makes: { most: 9, each: 1 } } }, async (b) => {
    const p = await b.party(), good = await b.sits(p, 1);
    const deep = '['.repeat(2000) + ']'.repeat(2000), rubbish = ['', 'x', '[]', 'null', '7', deep, '{"t":"is"}', '{"t":"__proto__"}', '{"t":"hello"}', `{"t":"hello","party":"${p}","key":"short","rooms":[]}`, `{"t":"hello","party":["K"],"key":"${key(3)}","rooms":[]}`, `{"t":"hello","party":"${p}","key":"${key(3)}","rooms":{"length":2}}`, Buffer.from([0, 1, 255])];
    for (const r of rubbish) {
      const bad = await b.comes();
      bad.s.send(r);
      assert.equal(await bad.closed, 4000, String(r).slice(0, 60));
    }
    for (const word of [{ t: 'in', r: '../x', s: {} }, { t: 'in', r: 'town', s: [] }, { t: 'in', r: 'town' }, { t: 'nobody' }, { t: 'in', r: 'town', s: { long: 'é'.repeat(2100) } }]) {
      const bad = await b.sits(p, 2);
      bad.says(word);
      assert.equal(await bad.closed, 4000, JSON.stringify(word).slice(0, 60));
    }
    const big = await b.sits(p, 2);
    big.says({ t: 'is', r: 'town', s: { long: 'x'.repeat(5000) } });
    assert.equal(await big.closed, 1009);
    good.says({ t: 'ask' });
    await until(() => good.of('beat').length);
  });

  held('a flood reaches the others as thirty a second, the newest last, and then it is closed', {}, async (b) => {
    const p = await b.party(), [one, two] = [await b.sits(p, 1), await b.sits(p, 2)], began = two.of('is').length;
    for (let i = 1; i <= 200; i++) one.says({ t: 'is', r: 'town', s: { i } });
    await until(() => two.of('is').at(-1)?.s.i === 200);
    assert.ok(two.of('is').length - began <= 34, `${two.of('is').length - began} came through`);
    for (let i = 0; i < 2000; i++) one.says({ t: 'is', r: 'town', s: { i } });
    assert.equal(await one.closed, 4008);
    two.says({ t: 'ask' });
    await until(() => two.of('beat').length);
  });

  held('asking again and again for a room is a flood too', {}, async (b) => {
    const one = await b.sits(await b.party(), 1);
    for (let i = 0; i < 500; i++) one.says({ t: 'in', r: 'town', s: {} });
    assert.equal(await one.closed, 4008);
    assert.ok(one.of('all').length < 20);
  });

  held('too many lines, too many tries and too many parties from one address, and too many in all', { connections: 5, parties: 3, perAddress: { connections: 3, comes: { most: 5, each: 0.001 }, makes: { most: 2, each: 0.001 } } }, async (b) => {
    const three = [await b.comes(), await b.comes(), await b.comes()];
    assert.equal((await b.comes()).refused, 429);
    three[0].s.close();
    await until(() => b.server.lines.size === 2);
    assert.ok((await b.comes()).s);
    assert.deepEqual([(await b.makes()).status, (await b.makes()).status, (await b.makes()).status], [201, 201, 429]);
  });

  held('behind nginx each address is counted by itself, and the whole has an end', { connections: 3, parties: 2, perAddress: { connections: 1, comes: { most: 5, each: 1 }, makes: { most: 1, each: 0.001 } } }, async (b) => {
    const from = (n) => ({ origin: `http://${b.at}`, 'x-real-ip': `10.0.0.${n}` });
    for (const n of [1, 2, 3]) assert.ok((await b.comes(from(n))).s);
    assert.equal((await b.comes(from(4))).refused, 503);
    assert.deepEqual([(await b.makes(from(1))).status, (await b.makes(from(1))).status, (await b.makes(from(2))).status, (await b.makes(from(3))).status], [201, 429, 201, 503]);
  }, { behindProxy: true });

  held('who says no hello is let go', { hello: 300 }, async (b) => assert.ok((await (await b.comes()).closed) > 0));

  held('guessing codes on an old server costs dear', { empty: 0, perAddress: { connections: 9, comes: { most: 60, each: 0.001 }, makes: { most: 9, each: 1 } } }, async (b) => {
    let tries = 0;
    for (let one = await b.comes(); one.s; one = await b.comes()) {
      one.says({ t: 'hello', party: 'K7QM4X', key: key(++tries), rooms: [] });
      assert.equal(await one.closed, 4004);
    }
    assert.ok(tries <= 3, `${tries} guesses`);
  });

  held('who falls silent on an open line is missed within five seconds, and is back at the first word', {}, async (b) => {
    const p = await b.party(), [one, two] = [await b.sits(p, 1), await b.sits(p, 2)];
    one.s._socket.pause();
    const at = Date.now();
    await until(() => two.of('left').length);
    assert.ok(Date.now() - at < 5000, `${Date.now() - at} ms`);
    two.words.length = 0;
    one.s._socket.resume();
    await until(() => two.of('is').length);
    assert.equal(two.of('is')[0].p, one.peer);
  });

  held('who only listens is asked, answers and is not missed', {}, async (b) => {
    const p = await b.party(), [, two] = [await b.sits(p, 1), await b.sits(p, 2)];
    await rest(6500);
    assert.equal(two.of('left').length, 0);
  });

  held('a reader who does not read holds up nobody and is caught up with the newest', { silent: 60000, dead: 60000, states: { most: 5000, each: 5000 }, bytes: { most: 1e8, each: 1e8 } }, async (b) => {
    const p = await b.party(), [one, two, three] = [await b.sits(p, 1), await b.sits(p, 2), await b.sits(p, 3)], long = 'x'.repeat(4000);
    two.s._socket.pause();
    for (let i = 1; i <= 3000; i++) {
      one.says({ t: 'is', r: 'town', s: { i, long } });
      if (i % 100 === 0) await rest(5);
    }
    await until(() => three.of('is').at(-1)?.s.i === 3000);
    const most = Math.max(...[...b.server.lines].map((l) => l.socket.bufferedAmount));
    assert.ok(most < 40000, `${most} bytes wait`);
    two.s._socket.resume();
    await until(() => two.of('is').at(-1)?.s.i === 3000);
    assert.ok(two.of('is').length < 3000);
  });

  held('half a request, a long header and a cut in the middle harm nothing', {}, async (b) => {
    for (const text of ['GET / HTTP/1.1\r\n', `GET /room HTTP/1.1\r\nhost: x\r\nx: ${'y'.repeat(20000)}\r\n\r\n`, `GET /room HTTP/1.1\r\nhost: ${b.at}\r\norigin: http://${b.at}\r\nupgrade: websocket\r\nconnection: upgrade\r\n\r\n`, '\0\0\0']) {
      const s = connect(b.port, '127.0.0.1');
      s.on('error', () => {});
      s.write(text);
      await rest(30);
      s.destroy();
    }
    assert.equal((await fetch(`http://${b.at}/healthz`)).status, 200);
  });

  held('the log holds numbers and nothing of anybody', {}, async (b) => {
    const p = await b.party(), one = await b.sits(p, 1, 'home-village');
    one.says({ t: 'is', r: 'home-village', s: { name: 'Somebody' } });
    await until(() => b.server.counted.heard >= 3);
    b.server.saysCounts();
    assert.equal(b.said.length, 1);
    assert.ok(Object.values(b.said[0]).every((v) => typeof v === 'number'), JSON.stringify(b.said));
    assert.ok(!JSON.stringify(b.said).match(/127|home|Some/) && !JSON.stringify(b.said).includes(p) && !JSON.stringify(b.said).includes(one.peer));
  });
});
