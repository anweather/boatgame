// Serves the made page (tools/walk-page/out) here with the stand-in room in it, so that two tabs of one browser are two friends. Usage: node tools/walk-page/standin/serve.mjs [port, 8140] [--slow (five messages a second, a quarter of them lost)].
import { createServer } from 'node:http';
import { existsSync, readFileSync } from 'node:fs';
import { dirname, extname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), out = join(here, '../out'), kinds = { '.html': 'text/html', '.js': 'text/javascript', '.css': 'text/css', '.json': 'application/json', '.jpg': 'image/jpeg' };
const slow = process.argv.includes('--slow') ? '<script>window.standin={rate:5,lost:0.25}</script>' : '', port = Number(process.argv.slice(2).find((a) => /^\d+$/.test(a)) ?? 8140);
createServer((q, r) => {
  const path = decodeURIComponent(new URL(q.url, 'http://x').pathname), file = path === '/standin.js' ? join(here, 'room.js') : join(out, path.replace(/\/$/, '/index.html'));
  if (!file.startsWith(join(here, '..')) || !existsSync(file)) return void r.writeHead(404).end();
  const body = readFileSync(file);
  r.writeHead(200, { 'content-type': kinds[extname(file)] ?? 'application/octet-stream' }).end(file.endsWith('index.html') ? String(body).replace('<script type="module"', `${slow}<script src="standin.js"></script>\n<script type="module"`) : body);
}).listen(port, '127.0.0.1', () => console.log(`walk: http://127.0.0.1:${port}/ in two tabs`));
