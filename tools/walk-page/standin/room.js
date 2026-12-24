// A stand-in for the live room a Claude artifact is offered (`claude.use('room')`), of the same calls, carried between tabs of one browser by BroadcastChannel: for the tests and for trying the page here with friends (tools/walk-page/standin/serve.mjs). It is never part of the made page. `window.standin` set before it: { rate (messages a second, 30), lost (share that never arrive, 0), late (seconds each may be delayed, 0), least (seconds each is late at least, 0), stopped (true while nothing arrives; may be turned while it runs) }.
(() => {
  const set = Object.assign((window.standin ??= {}), { rate: 30, lost: 0, late: 0, least: 0, ...window.standin }), peer = Array.from(crypto.getRandomValues(new Uint8Array(16)), (b) => (b % 36).toString(36)).join('');
  const inTime = (f) => (set.late || set.least ? setTimeout(f, (set.least + Math.random() * set.late) * 1000) : f());
  function room(name) {
    const wire = new BroadcastChannel(`standin room ${name}`), all = new Map(), hears = new Set();
    let mine = {}, at = 0, timer = 0, left = false;
    const me = () => Object.freeze({ peer, by: null, isMe: true, sameTab: true, kind: 'viewer', guest: false, presence: Object.freeze({ ...mine }), updatedAt: Date.now() });
    const peers = () => Object.freeze([me(), ...all.values()]);
    const say = (change) => hears.forEach((h) => h({ joined: [], left: [], updated: [], ...change, peers: peers() }));
    const send = (kind) => !left && wire.postMessage({ kind, peer, presence: mine });
    wire.onmessage = ({ data }) => {
      alive.set(data.peer, Date.now());
      if (data.kind === 'alive') return;
      if (data.kind === 'state' && (set.stopped || Math.random() < set.lost)) return;
      inTime(() => {
        if (left) return;
        if (data.kind === 'bye') return void (all.has(data.peer) && (([p]) => (all.delete(data.peer), say({ left: [p] })))([all.get(data.peer)]));
        const known = all.has(data.peer), p = Object.freeze({ peer: data.peer, by: null, isMe: true, sameTab: false, kind: 'viewer', guest: false, presence: Object.freeze(data.presence), updatedAt: Date.now() });
        all.set(data.peer, p);
        if (data.kind === 'hello') send('here');
        say(known ? { updated: [p] } : { joined: [p] });
      });
    };
    send('hello');
    const alive = new Map(), beat = setInterval(() => {
      send('alive');
      for (const [k, t] of alive) if (Date.now() - t > 5000 && all.has(k)) {
        const p = all.get(k);
        all.delete(k);
        alive.delete(k);
        say({ left: [p] });
      }
    }, 1000);
    addEventListener('pagehide', () => send('bye'));
    return {
      name,
      presence: async (patch) => {
        const next = { ...mine };
        for (const k in patch) if (patch[k] === null) delete next[k];
        else next[k] = structuredClone(patch[k]);
        if (JSON.stringify(next).length > 4096) throw Object.assign(new Error('over 4 KiB'), { code: 'invalid_argument' });
        mine = next;
        const wait = 1000 / set.rate - (performance.now() - at);
        if (timer) return;
        timer = setTimeout(() => {
          timer = 0;
          at = performance.now();
          send('state');
        }, Math.max(0, wait));
      },
      peers,
      onPeers: (h) => {
        hears.add(h);
        queueMicrotask(() => hears.has(h) && h({ peers: peers(), joined: peers(), left: [], updated: [] }));
        return () => hears.delete(h);
      },
      connected: () => !left,
      onConnection: (h) => (queueMicrotask(() => h(true)), () => {}),
      leave: async () => {
        send('bye');
        clearInterval(beat);
        left = true;
        hears.clear();
        wire.close();
      },
    };
  }
  let lobby = null;
  const rooms = new Map();
  window.claude = {
    use: async (what) => {
      if (what !== 'room') return null;
      lobby ??= room('lobby');
      return Object.freeze({
        ...lobby,
        join: async (name) => {
          if (!/^[a-z0-9][a-z0-9_.-]{0,47}$/.test(name)) throw Object.assign(new Error('name'), { code: 'invalid_argument' });
          if (!rooms.has(name)) {
            const r = room(name), leave = r.leave;
            rooms.set(name, { ...r, leave: () => (rooms.delete(name), leave()) });
          }
          return rooms.get(name);
        },
      });
    },
  };
})();
