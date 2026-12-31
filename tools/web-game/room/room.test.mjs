// The room's client (room.js) held to the calls the page has today: the same questions asked of the walking page's stand-in and of ours over the real server, then what only ours has: a line that is cut, stands still or begins again, two windows with one secret, a party full or gone, and no party at all. Left out where `ws` is not installed: npm ci in tools/web-game/server.
import assert from 'node:assert/strict';
import { existsSync, readFileSync } from 'node:fs';
import { describe, test } from 'node:test';
import { setTimeout as rest } from 'node:timers/promises';
import { laid } from '../server/badline.mjs';
import { paged } from './pages.mjs';

const skip = existsSync(new URL('../server/node_modules/ws', import.meta.url)) ? false : 'ws is not installed: npm ci in tools/web-game/server', o = { skip, timeout: 40000 };
const { RoomServer } = skip ? {} : await import('../server/room-server.mjs'), { keeperOf } = await import('../server/hears.mjs'), Secret = Buffer.alloc(32, 7), plain = (v) => JSON.parse(JSON.stringify(v));

async function until(f, ms = 9000) {
  for (const end = Date.now() + ms; Date.now() < end; await rest(10)) if (await f()) return;
  assert.fail(`never: ${f}`);
}

async function world(which, limits = {}, bad = null) {
  const pages = [], begins = async (port = 0) => {
    const s = new RoomServer({ mayCome: () => true, limits, secret: Secret });
    return Object.assign(s, { port: await s.opens(port) });
  };
  const w = { name: `world ${Math.random()}`, server: which === 'ours' ? await begins() : null, pages };
  w.party = w.server?.parties.makes(w.server.clock()).code;
  w.line = bad ? await laid(w.server.port, bad) : null;
  w.page = (given = {}, kept) => {
    const p = paged(which, which === 'ours' ? { partyLine: { party: w.party, socket: `ws://127.0.0.1:${(given.good ? null : w.line?.port) ?? w.server.port}/room`, ...given } } : { world: w.name }, kept);
    pages.push(p);
    return p;
  };
  w.town = async (page, name = 'town') => {
    const room = await (await page.window.claude.use('room')).join(name), heard = [], lines = [];
    room.onPeers((c) => heard.push(c), (e) => lines.push(e.code));
    room.onConnection((v) => lines.push(v));
    return { room, heard, lines, others: () => room.peers().filter((p) => !p.sameTab) };
  };
  w.again = async (ms = 0) => {
    const { port } = w.server;
    await w.server.closes();
    await rest(ms);
    w.server = await begins(port);
  };
  w.close = async () => (pages.forEach((p) => p.dies()), w.line?.close(), await w.server?.closes());
  return w;
}

const held = (name, which, does, limits, bad) => test(name, o, async () => {
  const w = await world(which, limits, bad);
  try {
    await does(w);
  } finally {
    await w.close();
  }
});

describe('the room', { concurrency: 6 }, () => {
  for (const which of ['standin', 'ours']) {
    held(`${which}: the calls and their shapes`, which, async (w) => {
      const page = w.page(), { claude } = page.window, room = await claude.use('room');
      assert.equal(await claude.use('camera'), null);
      for (const r of [room, await room.join('town')]) for (const f of ['presence', 'peers', 'onPeers', 'connected', 'onConnection', 'leave']) assert.equal(typeof r[f], 'function', f);
      assert.equal((await room.join('town')).name, 'town');
      assert.equal(room.name, 'lobby');
      assert.ok(Object.isFrozen(room) && Object.isFrozen(room.peers()));
      await until(() => room.connected());
      await room.presence({ town: 'home', gone: 1 });
      await room.presence({ gone: null });
      const [me] = room.peers();
      assert.deepEqual(plain(me), { peer: me.peer, by: null, isMe: true, sameTab: true, kind: 'viewer', guest: false, presence: { town: 'home' }, updatedAt: me.updatedAt });
      assert.ok(typeof me.peer === 'string' && me.peer && typeof me.updatedAt === 'number' && Object.isFrozen(me) && Object.isFrozen(me.presence));
    });

    held(`${which}: a wrong name and too long a word are refused with the page's code`, which, async (w) => {
      const room = await w.page().window.claude.use('room');
      for (const name of ['', 'Town', '-a', 'a b', 'a'.repeat(49)]) await assert.rejects(room.join(name), { code: 'invalid_argument' });
      await room.presence({ kept: 1 });
      await assert.rejects(room.presence({ long: 'x'.repeat(4097) }), { code: 'invalid_argument' });
      assert.deepEqual(plain(room.peers()[0].presence), { kept: 1 });
    });

    held(`${which}: two see each other come, change, take a word back and go`, which, async (w) => {
      const [a, b] = [await w.town(w.page()), await w.town(w.page())];
      await until(() => a.others().length === 1 && b.others().length === 1);
      const { peer } = a.others()[0];
      assert.equal(peer, b.room.peers().find((p) => p.sameTab).peer);
      assert.equal(a.heard.flatMap((c) => c.joined).filter((p) => p.peer === peer).length, 1);
      const before = a.others()[0].presence;
      await b.room.presence({ at: [1, 2, 3], her: [7] });
      await until(() => a.others()[0].presence.at);
      assert.notEqual(a.others()[0].presence, before);
      assert.deepEqual(plain(a.heard.at(-1).updated.map((p) => p.presence)), [{ at: [1, 2, 3], her: [7] }]);
      assert.ok(Object.isFrozen(a.others()[0]) && Object.isFrozen(a.others()[0].presence));
      await b.room.presence({ her: null });
      await until(() => !('her' in a.others()[0].presence));
      await b.room.leave();
      await until(() => a.others().length === 0);
      assert.deepEqual([...a.heard.at(-1).left].map((p) => p.peer), [peer]);
    });

    held(`${which}: rooms are apart, one can go to another and come back`, which, async (w) => {
      const [p, q] = [w.page(), w.page()], a = await w.town(p, 'one'), b = await w.town(q, 'two');
      await rest(200);
      assert.equal(a.others().length + b.others().length, 0);
      await b.room.leave();
      const c = await w.town(q, 'one');
      await until(() => a.others().length === 1 && c.others().length === 1);
      await c.room.leave();
      await until(() => !a.others().length);
      await w.town(q, 'one');
      await until(() => a.others().length === 1);
    });

    held(`${which}: a hearer hears how it is at once, and nothing once it has stopped`, which, async (w) => {
      const a = await w.town(w.page()), late = [], stop = a.room.onPeers((c) => late.push(c));
      await rest(0);
      assert.equal(late.length, 1);
      assert.deepEqual([late[0].joined.length, late[0].peers.length, late[0].left.length, late[0].updated.length], [1, 1, 0, 0]);
      stop();
      await w.town(w.page());
      await until(() => a.others().length);
      assert.equal(late.length, 1);
    });

    held(`${which}: what is said sixty times a second comes as thirty at most, the last of it whole`, which, async (w) => {
      const [a, b] = [await w.town(w.page()), await w.town(w.page())];
      await until(() => a.others().length === 1);
      const from = a.heard.length, began = Date.now();
      for (let i = 1; i <= 60; i++) {
        b.room.presence({ i });
        await rest(16);
      }
      await until(() => a.others()[0].presence.i === 60);
      assert.ok(a.heard.length - from <= ((Date.now() - began) / 1000) * 30 + 2);
    });

    held(`${which}: who closes the page is gone at once`, which, async (w) => {
      const [p, q] = [w.page(), w.page()], a = await w.town(p);
      await w.town(q);
      await until(() => a.others().length === 1);
      q.happens('pagehide');
      await until(() => !a.others().length, 1000);
    });
  }

  held('others are not me', 'ours', async (w) => {
    const [a] = [await w.town(w.page()), await w.town(w.page())];
    await until(() => a.others().length === 1);
    const [him] = a.others();
    assert.deepEqual(plain(him), { peer: him.peer, by: null, isMe: false, sameTab: false, kind: 'viewer', guest: false, presence: {}, updatedAt: him.updatedAt });
  });

  held('a line cut for a moment: the same one is back and the others never missed them', 'ours', async (w) => {
    const a = await w.town(w.page({ good: true })), b = await w.town(w.page());
    await until(() => a.others().length === 1);
    await b.room.presence({ at: 1 });
    const { peer } = a.others()[0];
    w.line.cut();
    await until(() => b.lines.at(-1) === false);
    await b.room.presence({ at: 2 });
    await until(() => b.lines.at(-1) === true && a.others()[0].presence.at === 2);
    assert.equal(a.others()[0].peer, peer);
    assert.equal(a.heard.flatMap((c) => c.left).length, 0);
  }, {}, {});

  held('a line that stands still for ten seconds: missed in five, back as the same one', 'ours', async (w) => {
    const a = await w.town(w.page({ good: true })), b = await w.town(w.page());
    await until(() => a.others().length === 1);
    const { peer } = a.others()[0], at = Date.now();
    w.line.stop(10000);
    await until(() => !a.others().length);
    assert.ok(Date.now() - at < 5000, `${Date.now() - at} ms`);
    await until(() => b.lines.at(-1) === false);
    await until(() => a.others().length === 1, 15000);
    assert.equal(a.others()[0].peer, peer);
  }, {}, {});

  held('the server begins again: all are back in the same party as the same ones', 'ours', async (w) => {
    const [a, b] = [await w.town(w.page()), await w.town(w.page())];
    await b.room.presence({ at: 5 });
    await until(() => a.others()[0]?.presence.at === 5);
    const { peer } = a.others()[0];
    await w.again(1200);
    await until(() => a.lines.at(-1) === true && b.lines.at(-1) === true && a.others()[0]?.presence.at === 5);
    assert.equal(a.others().length, 1);
    assert.equal(a.others()[0].peer, peer);
  });

  held('a page read anew is the same one; two windows with one secret become two', 'ours', async (w) => {
    const a = await w.town(w.page()), first = w.page(), one = await w.town(first);
    await until(() => a.others().length === 1 && one.room.connected());
    const { peer } = a.others()[0];
    const twin = await w.town(w.page({}, new Map(first.kept)));
    await until(() => a.others().length === 2);
    assert.ok(a.others().some((p) => p.peer === peer));
    first.happens('pagehide');
    await until(() => a.others().length === 1);
    const last = await w.town(w.page({}, first.kept));
    await until(() => a.others().length === 2 && twin.others().length === 2 && last.others().length === 2);
  });

  held('a page put away and brought back is in again', 'ours', async (w) => {
    const a = await w.town(w.page()), q = w.page(), b = await w.town(q);
    await until(() => a.others().length === 1);
    q.happens('pagehide');
    await until(() => !a.others().length);
    q.happens('pageshow');
    await until(() => a.others().length === 1 && b.lines.at(-1) === true);
  });

  held('a full party and one that is gone are said once, and the page is alone', 'ours', async (w) => {
    await until(async () => (await w.town(w.page())).room.connected() || w.server.lines.size > 0);
    const second = w.page(), states = [];
    second.window.partyLine.onState((s) => states.push(s));
    const b = await w.town(second);
    await until(() => second.window.partyLine.state === 'full');
    assert.deepEqual(states, ['coming', 'full']);
    assert.ok(b.lines.includes('not_permitted'));
    assert.equal(await second.window.claude.use('room'), null);
    assert.equal(b.room.connected(), false);
    await b.room.presence({ still: 1 });
    const third = w.page({ party: 'K7QM4X' });
    w.server.parties.began = -1e9;
    await w.town(third);
    await until(() => third.window.partyLine.state === 'gone');
  }, { seats: 1 });

  held('what one leaves is there for the others, and for who comes later', 'ours', async (w) => {
    const one = w.page(), two = w.page(), found = [];
    await w.town(one);
    await w.town(two);
    two.window.partyLine.onKept((all, many) => found.push(plain({ all, many })));
    assert.equal(one.window.partyLine.leaves([3, 13]), true);
    await until(() => found.at(-1)?.many === 1);
    assert.deepEqual(found.at(-1).all, [[3, 13]]);
    const late = w.page();
    await w.town(late);
    await until(() => late.window.partyLine.kept.length === 1);
    assert.deepEqual(plain(late.window.partyLine.kept), [[3, 13]]);
  });

  held('the maker puts one out and shuts the link, and it holds when the server began again', 'ours', async (w) => {
    const made = new Map([[`keeps ${w.party}`, JSON.stringify({ keeper: keeperOf(Secret, w.party) })]]), one = w.page({}, made), two = w.page(), three = w.page(), a = await w.town(one), b = await w.town(two), line = one.window.partyLine, doors = [];
    three.window.partyLine.onDoor((d) => doors.push(plain(d)));
    const c = await w.town(three);
    await until(() => a.others().length === 2 && c.others().length === 2);
    assert.deepEqual([line.makes, two.window.partyLine.makes, two.window.partyLine.putsOut(a.room.peers()[0].peer)], [true, false, false]);
    const bad = b.room.peers()[0].peer;
    assert.equal(line.putsOut(bad), true);
    await until(() => two.window.partyLine.state === 'out' && a.others().length === 1 && c.others().length === 1);
    assert.ok(b.lines.includes('not_permitted'));
    await until(() => line.shut && three.window.partyLine.shut);
    assert.deepEqual(doors.at(-1), { makes: false, shut: true });
    await w.again(300);
    await until(() => a.lines.at(-1) === true && c.lines.at(-1) === true && a.others().length === 1 && c.others().length === 1);
    const back = w.page({}, new Map(two.kept)), fresh = w.page();
    await until(() => w.server.parties.all.get(w.party)?.shut);
    await Promise.all([w.town(back), w.town(fresh)]);
    await until(() => back.window.partyLine.state === 'out' && fresh.window.partyLine.state === 'shut');
    assert.equal(line.shuts(false), true);
    await until(() => !three.window.partyLine.shut);
    await w.town(w.page());
    await until(() => a.others().length === 2);
  });

  test('without a code in the address there is no room; with one it is read, small letters too', o, async () => {
    assert.equal(await paged('ours').window.claude.use('room'), null);
    assert.equal(paged('ours').window.partyLine.state, 'alone');
    for (const [pathname, party] of [['/p/K7QM4X', 'K7QM4X'], ['/p/k7qm4x/', 'K7QM4X'], ['/boat/p/K7QM4X', 'K7QM4X'], ['/p/K7QM4O', null], ['/p/', null], ['/walk', null]]) assert.equal(paged('ours', { location: { pathname } }).window.partyLine.party, party, pathname);
  });

  test('the made page may hold it: none of the words its test looks for', () => assert.ok(!/standin\b|BroadcastChannel/.test(readFileSync(new URL('room.js', import.meta.url), 'utf8'))));
});
