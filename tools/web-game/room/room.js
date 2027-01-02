// The live room for the web game: gives the page the calls it has from Claude's room (`window.claude.use('room')`), carried by the game's own small server (../server). The party is the code in the address (`/p/K7QM4X`, or `/boat/p/K7QM4X` with the server's calls under `/boat/` too); with none there is no room and the page is whole alone. A page's own secret stays in this window's storage and is told to nobody but the server. `window.partyLine`, set before it, may name { party, socket, make }; after it, it is what the page around may ask: { party, state, onState(h), make(), makes, shut, onDoor(h), putsOut(peer), shuts(on), kept, onKept(h), leaves(v) }. `kept` is what the party has left in the village, a row of two colours each. `did(row)`, `done`, `onDid(h)`: what each did with the people of the game, kept as long as the party; `minds` (a mind is behind them) and `thinks(p, ms, { says, ahead })`: what one of them does now, or null; `says(text, whole)` is told the line while it is still being made, and `ahead` asks for an answer nobody has asked for yet. State: 'alone', 'coming', 'in', 'away', or for good 'full', 'gone', 'refused', 'shut', 'out'. `joinsCrew(key)`: this browser is one of the crew of the party's world by a secret of its own, told in every greeting from then on; `world` is what the server keeps of that world (null while it keeps none), `keeps(part)` tells it more, `saw(v)` what was seen of one's day, `talkIsOver()` that one has turned from whom one talked with, `onRegard(h)`: how one stands with the people has changed by what a companion did, `onUnkept(h)`: it could not be kept. `errand`, `onErrand(h)`: where one of the people is under way, what lies about and what there is to tell; `sends(what, moment)` sends him, `callsBack()`, `isTold(number, gave)`. In a common world nobody is the maker: `wantsOut(peer)` says that one wants somebody out, `wanted`, `onWanted(h)`: of whom that is said, by how many, how many it takes, and whether by oneself. Whoever made the party (`makes`) can put somebody out, which shuts the link too, and shut or open it; what they did is kept in their window beside their right to it, and told again to a server that began anew.
(() => {
  const Gap = 40, Quiet = 4000, Patience = 4000, Behind = 8192, Most = 4096, Lobby = 'lobby', Rest = 6000;
  const given = window.partyLine ?? {}, signs = /^[34679CDFHJKMNPQRTVWXY]{6}$/, [, base = '/', written = ''] = /^(.*\/)p\/([^/]+)\/?$/.exec(location.pathname) ?? [], found = (given.party ?? written).toUpperCase();
  const party = signs.test(found) ? found : null, socketAt = given.socket ?? `${location.protocol === 'https:' ? 'wss' : 'ws'}://${location.host}${base}room`, makeAt = given.make ?? `${base}party`;
  const Finals = { 4000: 'refused', 4003: 'full', 4004: 'gone', 4005: 'shut', 4006: 'out' }, wrong = (code, text) => Object.assign(new Error(text), { code });
  const rooms = new Map(), dirty = new Set(), hearsState = new Set(), hearsDoor = new Set(), hearsKept = new Set(), hearsDid = new Set(), hearsRegard = new Set(), thoughts = new Map(), Been = 64, Out = 32;
  let state = party ? 'coming' : 'alone', wire = null, peer = '', key = '', heard = 0, asked = 0, tries = 0, sentAt = -1e9, timer = 0, again = 0, started = false, opened = false, sleeps = false, learns = false, makes = false, shut = false, keeps = null, kept = [], lit = [], lits = 0, glass = [], glasses = 0, hung = [], hungs = 0, salt = [], salts = 0, keptMany = 0, owed = null, minds = false, done = [], many = 0, crew = null, world = null, keepsWorlds = false;
  const hearsWorld = new Set(), hearsUnkept = new Set(), hearsWanted = new Set();
  let wanted = [], errand = null;
  const hearsErrand = new Set(), sent = new Map();

  const turns = (next) => {
    if (state === next) return;
    const was = state;
    state = next;
    if ((was === 'in') !== (next === 'in')) for (const r of [...rooms.values()]) r.turns(next === 'in');
    if (isFinal()) for (const r of [...rooms.values()]) r.ends(next);
    for (const h of [...hearsState]) h(next);
  };
  const isFinal = () => Object.values(Finals).includes(state);
  const says = (word) => wire?.readyState === 1 && wire.send(JSON.stringify(word)), says_ = says;

  const stored = (v) => {
    try {
      if (v) sessionStorage.setItem(`party ${party}`, v);
      return sessionStorage.getItem(`party ${party}`);
    } catch {
      return null;
    }
  };
  const keepsOf = (code, v) => {
    try {
      if (v) sessionStorage.setItem(`keeps ${code}`, JSON.stringify(v));
      const s = JSON.parse(sessionStorage.getItem(`keeps ${code}`) ?? 'null');
      return s && /^[0-9a-f]{32}$/.test(s.keeper) ? { keeper: s.keeper, shut: s.shut === true, out: Array.isArray(s.out) ? s.out.slice(-Out) : [], been: Array.isArray(s.been) ? s.been.slice(-Been) : [] } : null;
    } catch {
      return null;
    }
  };
  const remembers = (change) => {
    if (keeps) keepsOf(party, Object.assign(keeps, change));
  };
  const sees = (peers) => {
    const more = keeps && peers.filter((p) => !keeps.been.includes(p) && !keeps.out.includes(p));
    if (more?.length) remembers({ been: [...keeps.been, ...more].slice(-Been) });
  };
  const pairs = (all) => all.filter((v) => Array.isArray(v) && v.length === 2 && v.every((n) => Number.isInteger(n) && n >= -1 && n < 16));
  const finds = ({ all, kept: held, many, lit: lamps, lits: lamped, glass: floats, glasses: blown, hung: brought, hungs: hangs, salt: slabs, salts: sawn }) => {
    all ??= held;
    if (!Array.isArray(all) || !Number.isInteger(many)) return;
    if (Array.isArray(lamps) && Number.isInteger(lamped)) [lit, lits] = [pairs(lamps), lamped];
    if (Array.isArray(floats) && Number.isInteger(blown)) [glass, glasses] = [pairs(floats), blown];
    if (Array.isArray(brought) && Number.isInteger(hangs)) [hung, hungs] = [pairs(brought), hangs];
    if (Array.isArray(slabs) && Number.isInteger(sawn)) [salt, salts] = [pairs(slabs), sawn];
    keptMany = many;
    kept = pairs(all);
    for (const h of [...hearsKept]) h(kept, keptMany, lit, lits, glass, glasses, hung, hungs, salt, salts);
  };
  const doors = (word) => {
    shut = word.shut === true;
    if (makes) remembers({ shut });
    for (const h of [...hearsDoor]) h({ makes, shut });
  };
  const finds_ = (all) => {
    if (!Array.isArray(all)) return;
    done = all;
    for (const h of [...hearsDid]) h(done);
  };
  const worlds = (now) => {
    world = now && typeof now === 'object' ? now : null;
    if (crew && !world?.crew && !wire?.asksCrew && keepsWorlds) {
      wire.asksCrew = true;
      return says({ t: 'crew', key: crew });
    }
    for (const h of [...hearsWorld]) h(world);
    hearsWorld.clear();
  };
  const fresh = () => {
    key = Array.from(crypto.getRandomValues(new Uint8Array(16)), (b) => b.toString(16).padStart(2, '0')).join('');
    stored(key);
  };
  const holds = (name) => new Promise((done) => {
    if (!navigator.locks) return done(true);
    navigator.locks.request(name, { ifAvailable: true }, (lock) => (done(!!lock), lock ? new Promise(() => {}) : null)).catch(() => done(true));
  });
  const owns = async () => {
    key = /^[0-9a-f]{32}$/.exec(stored() ?? '')?.[0] ?? '';
    for (let i = 0; key && i < 4; i++) {
      if (await holds(`party ${key}`)) return;
      await new Promise((r) => setTimeout(r, 150));
    }
    fresh();
    await holds(`party ${key}`);
  };

  const sends = () => {
    timer = 0;
    if (state !== 'in' || !dirty.size) return;
    if (wire.bufferedAmount > Behind) return plans(Gap);
    const [name] = dirty;
    dirty.delete(name);
    sentAt = performance.now();
    says({ t: 'is', r: name, s: rooms.get(name).mine });
    plans(Gap);
  };
  const plans = (wait) => {
    if (!timer && dirty.size && state === 'in') timer = setTimeout(sends, Math.max(0, wait));
  };

  const comes = () => {
    clearTimeout(again);
    again = 0;
    if (wire || isFinal() || sleeps) return;
    const w = (wire = new WebSocket(socketAt));
    asked = 0;
    heard = performance.now();
    w.onopen = () => says({ t: 'hello', party, key, rooms: [...rooms.keys()], ...keeps, ...(crew ? { crew } : {}) });
    w.onmessage = ({ data }) => w === wire && hears(JSON.parse(data));
    w.onclose = ({ code }) => w === wire && falls(code);
  };
  const falls = (code = 0) => {
    const w = wire;
    wire = null;
    if (w) w.onopen = w.onmessage = w.onclose = null;
    w?.close();
    clearTimeout(timer);
    timer = 0;
    if (sleeps) return;
    if (Finals[code]) return turns(Finals[code]);
    if (code === 4001) fresh();
    turns(opened ? 'away' : 'coming');
    const wait = code === 4008 ? 10000 : code === 4001 ? 0 : code === 1012 ? 300 + Math.random() * 1500 : Math.min(8000, 250 * 2 ** tries) * (0.5 + Math.random() * 0.5);
    tries++;
    clearTimeout(again);
    again = setTimeout(comes, wait);
  };
  const hears = (word) => {
    heard = performance.now();
    asked = 0;
    if (Array.isArray(word)) return word.forEach(hears);
    if (word.t === 'hi') {
      peer = word.peer;
      tries = 0;
      opened = true;
      dirty.clear();
      makes = word.makes === true;
      doors(word);
      minds = word.minds === true;
      learns = word.learns === true;
      finds(word);
      finds_(word.did);
      keepsWorlds = word.keeps === true;
      worlds(word.world);
      if (owed) says({ t: 'leave', v: owed });
      owed = null;
      for (const [name, r] of rooms) says({ t: 'in', r: name, s: r.mine });
      return turns('in');
    }
    if (word.t === 'world') return worlds(word.world);
    if (word.t === 'keeps') return [...hearsUnkept].forEach((h) => h());
    if (word.t === 'wanted') {
      wanted = Array.isArray(word.all) ? word.all.filter((w) => Array.isArray(w) && w.length === 4) : [];
      return [...hearsWanted].forEach((h) => h(wanted));
    }
    if (word.t === 'door') return doors(word);
    if (word.t === 'kept') return finds(word);
    if (word.t === 'did') return finds_(word.all);
    if (word.t === 'regard') return void (word.all && typeof word.all === 'object' && [...hearsRegard].forEach((h) => h(word.all)));
    if (word.t === 'errand') return (errand = word), [...hearsErrand].forEach((h) => h(errand));
    if (word.t === 'sent') return sent.get(word.n)?.(word.a);
    if (word.t === 'thought') return thoughts.get(word.n)?.(word.a);
    if (word.t === 'says') return void (typeof word.say === 'string' && thoughts.get(word.n)?.says?.(word.say, word.whole === true));
    if (word.t === 'all') sees(Object.keys(word.all));
    if (word.t === 'is') sees([word.p]);
    const r = rooms.get(word.r);
    if (word.t === 'all') r?.all(word.all);
    else if (word.t === 'is') r?.is(word.p, word.s);
    else if (word.t === 'left') r?.left(word.p);
  };
  const looks = (patience = Patience) => {
    if (isFinal() || sleeps) return;
    if (!wire) return again ? undefined : comes();
    const now = performance.now();
    if (asked && now - asked >= patience) return falls();
    if (!asked && now - heard >= (wire.readyState === 1 ? Quiet : Quiet * 2)) {
      asked = now;
      says({ t: 'ask' });
    }
  };
  const wakes = () => {
    if (isFinal() || !started || sleeps) return;
    tries = 0;
    if (!wire) return comes();
    if (wire.readyState !== 1) return;
    if (!asked) says({ t: 'ask' });
    asked ||= performance.now();
    setTimeout(() => looks(1400), 1500);
  };
  const starts = async () => {
    started = true;
    keeps = keepsOf(party);
    await owns();
    comes();
    setInterval(looks, 500);
    addEventListener('online', wakes);
    document.addEventListener('visibilitychange', () => document.visibilityState === 'visible' && wakes());
    addEventListener('pagehide', () => {
      says({ t: 'bye' });
      sleeps = true;
      falls();
    });
    addEventListener('pageshow', () => {
      if (!sleeps) return;
      sleeps = false;
      turns('away');
      comes();
    });
  };

  function room(name) {
    const all = new Map(), hearers = new Map(), lines = new Map();
    let gone = false;
    const me = () => Object.freeze({ peer, by: null, isMe: true, sameTab: true, kind: 'viewer', guest: false, presence: Object.freeze({ ...own.mine }), updatedAt: Date.now() });
    const other = (p, presence) => Object.freeze({ peer: p, by: null, isMe: false, sameTab: false, kind: 'viewer', guest: false, presence: Object.freeze(presence), updatedAt: Date.now() });
    const peers = () => Object.freeze([me(), ...all.values()]);
    const say = (change) => [...hearers.keys()].forEach((h) => h({ joined: [], left: [], updated: [], ...change, peers: peers() }));
    const own = {
      mine: {},
      turns: (on) => [...lines.keys()].forEach((h) => h(on)),
      is: (p, presence) => {
        const known = all.has(p), o = other(p, presence);
        all.set(p, o);
        say(known ? { updated: [o] } : { joined: [o] });
      },
      left: (p) => {
        const o = all.get(p);
        if (all.delete(p)) say({ left: [o] });
      },
      all: (now) => {
        const left = [...all.values()].filter((o) => !Object.hasOwn(now, o.peer)), joined = [], updated = [];
        for (const o of left) all.delete(o.peer);
        for (const [p, presence] of Object.entries(now)) {
          const o = other(p, presence);
          (all.has(p) ? updated : joined).push(o);
          all.set(p, o);
        }
        say({ joined, left, updated });
      },
      ends: (why) => {
        const last = [...hearers.values(), ...lines.values()];
        gone = true;
        hearers.clear();
        lines.clear();
        rooms.delete(name);
        for (const f of last) f?.(wrong('not_permitted', why));
      },
      face: {
        name,
        presence: async (patch) => {
          const next = { ...own.mine };
          for (const k in patch) if (patch[k] === null) delete next[k];
          else next[k] = structuredClone(patch[k]);
          if (new TextEncoder().encode(JSON.stringify(next)).length > Most) throw wrong('invalid_argument', 'over 4 KiB');
          own.mine = next;
          if (gone) return;
          dirty.add(name);
          plans(Gap - (performance.now() - sentAt));
        },
        peers,
        onPeers: (h, ended) => {
          if (isFinal()) return void queueMicrotask(() => ended?.(wrong('not_permitted', state))), () => {};
          hearers.set(h, ended);
          queueMicrotask(() => hearers.has(h) && h({ peers: peers(), joined: peers(), left: [], updated: [] }));
          return () => hearers.delete(h);
        },
        connected: () => !gone && state === 'in',
        onConnection: (h, ended) => {
          if (isFinal()) return void queueMicrotask(() => ended?.(wrong('not_permitted', state))), () => {};
          lines.set(h, ended);
          queueMicrotask(() => lines.has(h) && h(!gone && state === 'in'));
          return () => lines.delete(h);
        },
        leave: async () => {
          if (gone) return;
          gone = true;
          says({ t: 'out', r: name });
          hearers.clear();
          lines.clear();
          dirty.delete(name);
          rooms.delete(name);
        },
      },
    };
    rooms.set(name, own);
    if (state === 'in') says({ t: 'in', r: name, s: own.mine });
    return own.face;
  }

  window.claude = {
    use: async (what) => {
      if (what !== 'room' || !party || isFinal()) return null;
      const lobby = rooms.get(Lobby)?.face ?? room(Lobby);
      if (!started) starts();
      return Object.freeze({
        ...lobby,
        join: async (name) => {
          if (!/^[a-z0-9][a-z0-9_.-]{0,47}$/.test(name)) throw wrong('invalid_argument', 'name');
          if (isFinal()) throw wrong('not_permitted', state);
          return rooms.get(name)?.face ?? room(name);
        },
      });
    },
  };
  window.partyLine = {
    party,
    get state() {
      return state;
    },
    onState: (h) => (hearsState.add(h), queueMicrotask(() => hearsState.has(h) && h(state)), () => hearsState.delete(h)),
    make: async () => {
      const r = await fetch(makeAt, { method: 'POST' });
      if (r.status !== 201) throw wrong(r.status === 403 ? 'not_permitted' : 'busy', `no party: ${r.status}`);
      const made = await r.json();
      if (made.keeper) keepsOf(made.party, { keeper: made.keeper });
      return made.party;
    },
    get makes() {
      return makes;
    },
    get shut() {
      return shut;
    },
    onDoor: (h) => (hearsDoor.add(h), queueMicrotask(() => hearsDoor.has(h) && h({ makes, shut })), () => hearsDoor.delete(h)),
    get kept() {
      return kept;
    },
    onKept: (h) => (hearsKept.add(h), queueMicrotask(() => hearsKept.has(h) && h(kept, keptMany, lit, lits, glass, glasses, hung, hungs, salt, salts)), () => hearsKept.delete(h)),
    leaves: (v) => {
      if (!party || isFinal()) return false;
      if (state === 'in') says({ t: 'leave', v });
      else owed = v;
      return true;
    },
    get hasMinds() {
      return minds;
    },
    get minds() {
      return minds && state === 'in';
    },
    thinks: (p, ms = 2500, { notAsked = 0, had = 0, ahead = false, says = null } = {}) => new Promise((answers) => {
      if (!minds || state !== 'in') return answers(null);
      let said = '';
      const n = ++many, ends = (a) => {
        clearTimeout(late);
        thoughts.delete(n);
        answers(a && typeof a === 'object' ? a : said ? { deed: 'look', with: 'you', say: said, offers: [], tier: 'broken off' } : null);
      }, waits = (more) => setTimeout(ends, more, null);
      let late = waits(ms);
      ends.says = says && ((say, whole) => {
        if (!said) clearTimeout(late), (late = waits(Rest));
        said = say;
        says(say, whole);
      });
      thoughts.set(n, ends);
      says_({ t: 'think', n, p, ...(says ? { s: 1 } : {}), ...(ahead ? { a: 1 } : {}), ...(notAsked ? { u: notAsked } : {}), ...(had ? { h: had } : {}) });
    }),
    get done() {
      return done;
    },
    did: (v) => (state === 'in' ? (says({ t: 'did', v }), true) : false),
    saw: (v) => state === 'in' && learns && (says({ t: 'saw', v }), true),
    talkIsOver: () => state === 'in' && learns && (says({ t: 'over' }), true),
    get errand() {
      return errand;
    },
    onErrand: (h) => (hearsErrand.add(h), queueMicrotask(() => errand && hearsErrand.has(h) && h(errand)), () => hearsErrand.delete(h)),
    sends: (o, p = null, ms = 8000) => new Promise((answers) => {
      if (state !== 'in' || !errand) return answers(null);
      const n = ++many, ends = (a) => {
        clearTimeout(late);
        sent.delete(n);
        answers(a && typeof a === 'object' ? a : null);
      }, late = setTimeout(ends, ms, null);
      sent.set(n, ends);
      says({ t: 'errand', do: 'go', n, o, ...(p ? { p } : {}) });
    }),
    callsBack: () => state === 'in' && !!errand && (says({ t: 'errand', do: 'back' }), true),
    isTold: (k, gave) => state === 'in' && !!errand && (says({ t: 'errand', do: 'told', k, gave: !!gave }), true),
    onRegard: (h) => (hearsRegard.add(h), () => hearsRegard.delete(h)),
    onDid: (h) => (hearsDid.add(h), queueMicrotask(() => hearsDid.has(h) && h(done)), () => hearsDid.delete(h)),
    get world() {
      return world;
    },
    get keepsWorlds() {
      return keepsWorlds;
    },
    joinsCrew: (key, ms = 4000) => new Promise((finds) => {
      crew = key;
      const ends = (w) => {
        clearTimeout(late);
        hearsWorld.delete(ends);
        finds(w);
      }, late = setTimeout(() => ends(world), ms);
      hearsWorld.add(ends);
      if (state !== 'in') return;
      if (!keepsWorlds || world?.crew) return ends(world);
      wire.asksCrew = true;
      says({ t: 'crew', key });
    }),
    keeps: (part) => state === 'in' && keepsWorlds && (says({ t: 'keep', ...part }), true),
    onUnkept: (h) => (hearsUnkept.add(h), () => hearsUnkept.delete(h)),
    get wanted() {
      return wanted;
    },
    onWanted: (h) => (hearsWanted.add(h), () => hearsWanted.delete(h)),
    wantsOut: (p) => state === 'in' && !!world?.common && (says({ t: 'away', p }), true),
    putsOut: (p) => {
      if (!makes || state !== 'in') return false;
      remembers({ out: [...keeps.out.filter((o) => o !== p), p].slice(-Out), been: keeps.been.filter((o) => o !== p) });
      return says({ t: 'away', p }), true;
    },
    shuts: (on) => {
      if (!makes || state !== 'in') return false;
      return says({ t: 'door', shut: !!on }), true;
    },
  };
})();
