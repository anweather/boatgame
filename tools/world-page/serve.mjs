// The made page (out/) on this machine, under rules as strict as the host it is put on: nothing from elsewhere, no eval. Usage: node tools/world-page/serve.mjs [port].
import { existsSync, readFileSync, statSync } from 'node:fs';
import { createServer } from 'node:http';
import { extname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { out } from './make.mjs';

const Types = { '.html': 'text/html; charset=utf-8', '.js': 'text/javascript', '.css': 'text/css', '.json': 'application/json' };
const Policy = "default-src 'none'; script-src 'self' 'wasm-unsafe-eval'; worker-src 'self'; connect-src 'self'; style-src 'self' 'unsafe-inline'; img-src 'self' data: blob:";

export const serve = (port = 0, folder = out) =>
  new Promise((ready) => {
    const server = createServer((q, a) => {
      const file = resolve(folder, `.${decodeURIComponent(new URL(q.url, 'http://x').pathname).replace(/\/$/, '/index.html')}`);
      if (!file.startsWith(folder) || !existsSync(file) || !statSync(file).isFile()) return a.writeHead(404).end();
      a.writeHead(200, { 'content-type': Types[extname(file)] ?? 'application/octet-stream', 'content-security-policy': Policy, 'cache-control': 'no-store' }).end(readFileSync(file));
    }).listen(port, '127.0.0.1', () => ready({ at: `http://127.0.0.1:${server.address().port}/`, close: () => server.close() }));
  });

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) console.log((await serve(Number(process.argv[2] ?? 8080))).at);
