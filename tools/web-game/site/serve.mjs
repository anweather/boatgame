// Serves the made site (out/) on this machine alone, as the server it is meant for would: a party's address gives the first screen, files that carry their print may be kept for ever, all sent packed. With no room client in the site (web-game/room is another's) a stand-in carries the party between any two browsers here: the walk's own (walk-page/standin/room.js) over a wire of this server's. Usage: node tools/web-game/site/serve.mjs [port, 8170] [--bad (late, and one message in ten lost)] [--alone (no room at all)] [--server <port> (the web game's room server that listens there: web-game/server; the site must hold its room.js)]
import { randomInt } from 'node:crypto';
import { existsSync, readFileSync, statSync } from 'node:fs';
import { createServer, request } from 'node:http';
import { connect } from 'node:net';
import { dirname, extname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), kinds = { '.html': 'text/html; charset=utf-8', '.js': 'text/javascript', '.css': 'text/css', '.json': 'application/json', '.jpg': 'image/jpeg', '.webp': 'image/webp', '': 'application/json' }, Signs = 'ABCDEFGHJKMNPQRTUVWXY346789', Room = join(here, '../../walk-page/standin/room.js');
export const Bad = { rate: 30, lost: 0.1, least: 0.15, late: 0.03 };

const wire = (line) => `window.standin = ${JSON.stringify(line)};
window.BroadcastChannel = class {
  constructor(name) {
    this.at = 'wire?room=' + encodeURIComponent(location.pathname + ' ' + name) + '&from=' + Math.random().toString(36).slice(2);
    this.hears = new EventSource(this.at);
    this.hears.onmessage = (e) => this.onmessage?.({ data: JSON.parse(e.data) });
    this.opened = new Promise((r) => (this.hears.onopen = r));
  }
  postMessage(m) {
    const body = JSON.stringify(m);
    this.opened.then(() => fetch(this.at, { method: 'POST', body, keepalive: true }).catch(() => {}));
  }
  close() {
    setTimeout(() => this.hears.close(), 300);
  }
};
`;

export function served(folder = join(here, 'out'), port = 0, line = { rate: 30 }, server = 0, road = server) {
  const rooms = new Map(), site = createServer((q, r) => {
    const url = new URL(q.url, 'http://x'), path = decodeURIComponent(url.pathname);
    if ((path === '/party' || path === '/heard') && server) return void q.pipe(request({ host: '127.0.0.1', port: server, path: q.url, method: q.method, headers: q.headers }, (a) => a.pipe(r.writeHead(a.statusCode, a.headers))).on('error', () => r.writeHead(502).end()));
    if (path === '/heard') return void r.writeHead(q.method === 'GET' ? 200 : 404, { 'content-type': 'application/json' }).end('{"hears":false}');
    if (path === '/party' && q.method === 'POST') return void r.writeHead(201, { 'content-type': 'application/json' }).end(JSON.stringify({ party: Array.from({ length: 6 }, () => Signs[randomInt(Signs.length)]).join('') }));
    if (path.endsWith('/wire')) {
      const name = url.searchParams.get('room'), from = url.searchParams.get('from'), all = rooms.get(name) ?? rooms.set(name, new Map()).get(name);
      if (q.method === 'POST') {
        let body = '';
        q.on('data', (d) => (body += d)).on('end', () => {
          for (const [k, o] of all) if (k !== from) o.write(`data: ${body}\n\n`);
          r.writeHead(204).end();
        });
        return;
      }
      r.writeHead(200, { 'content-type': 'text/event-stream', 'cache-control': 'no-store' }).write(':\n\n');
      all.set(from, r);
      return void q.on('close', () => all.delete(from));
    }
    if (path === '/standin.js') return void r.writeHead(200, { 'content-type': 'text/javascript' }).end(wire(line) + readFileSync(Room, 'utf8'));
    const file = join(folder, path === '/' || /^\/p\/[A-Za-z0-9]{6}$/.test(path) ? 'index.html' : path);
    if (!file.startsWith(folder) || !existsSync(file) || !statSync(file).isFile()) return void r.writeHead(404).end();
    const html = file.endsWith('index.html'), kept = !html && path !== '/version', head = { 'content-type': kinds[extname(file)] ?? 'application/octet-stream', 'cache-control': !kept ? 'no-cache' : 'public, max-age=31536000, immutable', 'x-content-type-options': 'nosniff', 'referrer-policy': 'no-referrer', vary: 'accept-encoding', 'content-security-policy': "default-src 'self'; script-src 'self' 'wasm-unsafe-eval'; worker-src 'self' blob:; style-src 'self' 'unsafe-inline'; img-src 'self' data: blob:; connect-src 'self' ws: wss:; base-uri 'self'; frame-ancestors 'none'" };
    if (html) return void r.writeHead(200, head).end(readFileSync(file, 'utf8').replace(/data-room="[^"]*"/, (own) => (server ? own : line ? 'data-room="standin.js"' : 'data-room=""')));
    const how = ['br', 'gzip'].find((h) => new RegExp(`\\b${h}\\b`).test(q.headers['accept-encoding'] ?? '') && existsSync(`${file}.${h === 'br' ? 'br' : 'gz'}`));
    r.writeHead(200, how ? { ...head, 'content-encoding': how } : head).end(readFileSync(how ? `${file}.${how === 'br' ? 'br' : 'gz'}` : file));
  });
  site.on('upgrade', (q, near, head) => {
    const far = connect(road, '127.0.0.1', () => {
      far.write(`${q.method} ${q.url} HTTP/1.1\r\n${Array.from({ length: q.rawHeaders.length / 2 }, (_, i) => `${q.rawHeaders[i * 2]}: ${q.rawHeaders[i * 2 + 1]}`).join('\r\n')}\r\n\r\n`);
      far.write(head);
      far.pipe(near).pipe(far);
    });
    for (const s of [near, far]) s.setNoDelay(true).on('error', () => {}).on('close', () => (near.destroy(), far.destroy()));
  });
  return new Promise((r) => site.listen(port, '127.0.0.1', () => r({ at: `http://127.0.0.1:${site.address().port}/`, close: () => (site.closeAllConnections(), site.close()) })));
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const args = process.argv.slice(2);
  console.log((await served(undefined, Number(args.find((a, i) => /^\d+$/.test(a) && args[i - 1] !== '--server') ?? 8170), args.includes('--alone') ? null : args.includes('--bad') ? Bad : { rate: 30 }, args.includes('--server') ? Number(args[args.indexOf('--server') + 1]) : 0)).at);
}
