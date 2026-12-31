// Pages without a browser, for the tests of the room: a small window of its own for each, with the room's client in it (`ours`) or the stand-in of the walking page (`standin`), so that the same questions are asked of both. A line that is refused is told as closed, as every browser does and Node 22.23 does not.
import { readFileSync } from 'node:fs';
import vm from 'node:vm';

const code = { ours: readFileSync(new URL('room.js', import.meta.url), 'utf8'), standin: readFileSync(new URL('../../walk-page/standin/room.js', import.meta.url), 'utf8') };

export function paged(which, given = {}, kept = new Map()) {
  const hears = new Map(), lines = new Set(), channels = new Set(), timers = new Set();
  const on = (k, h) => hears.set(k, [...(hears.get(k) ?? []), h]);
  class Line extends WebSocket {
    constructor(...a) {
      super(...a);
      lines.add(this);
      this.addEventListener('error', () => setTimeout(() => this.closesAsInABrowser()));
    }

    closesAsInABrowser() {
      if (this.readyState === Line.CONNECTING) this.onclose?.({ code: 1006 });
    }
  }
  class Channel extends BroadcastChannel {
    constructor(name) {
      super(`${given.world ?? ''} ${name}`);
      channels.add(this);
    }
  }
  const later = (make) => (...a) => {
    const t = make(...a);
    timers.add(t);
    return t;
  };
  const page = {
    WebSocket: Line, BroadcastChannel: Channel, TextEncoder, URL, crypto, performance, structuredClone, queueMicrotask, clearTimeout, clearInterval, fetch, setTimeout: later(setTimeout), setInterval: later(setInterval), console, navigator: {},
    location: { pathname: '/', protocol: 'http:', host: 'nowhere', ...given.location }, document: { visibilityState: 'visible', addEventListener: on }, addEventListener: on,
    sessionStorage: { getItem: (k) => kept.get(k) ?? null, setItem: (k, v) => kept.set(k, v) },
  };
  Object.assign(page, { window: page, partyLine: given.partyLine, standin: given.standin });
  vm.runInNewContext(code[which], page);
  return {
    window: page, kept, lines,
    happens: (what) => (hears.get(what) ?? []).forEach((h) => h({})),
    dies: () => {
      timers.forEach((t) => clearInterval(t));
      channels.forEach((c) => c.close());
      lines.forEach((l) => ((l.onclose = l.onmessage = null), l.close()));
    },
  };
}
