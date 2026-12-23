// Serves the quay here and keeps the game's C# read: save a file, and the page has the new rule at its next frame, with nobody moved. It says how long that took, from the save to the page's first frame. The page may run no eval. Usage: node tools/walk-code/serve.mjs [--tree <a clone with the C#>] [--port 8150]
import { spawn } from 'node:child_process';
import { existsSync, readFileSync, readdirSync, statSync, watch } from 'node:fs';
import { createServer } from 'node:http';
import { extname, join } from 'node:path';
import { createInterface } from 'node:readline';
import { gzipSync } from 'node:zlib';
import { Types, given, laid, out, tree, turner } from './make.mjs';

const port = Number(given('--port') ?? 8150), scripts = join(tree(), 'unity/Assets/Boat/Scripts'), pages = new Set(), saved = new Map(), sent = new Map();
const kinds = { '.html': 'text/html', '.js': 'text/javascript', '.css': 'text/css', '.json': 'application/json', '.wasm': 'application/wasm' };
laid();
const stays = spawn('dotnet', [turner(), tree(), join(out, 'game.js'), ...Types, '--stay'], { stdio: ['pipe', 'pipe', 'inherit'] });
let version = 0, doing = null, open = false;

createInterface({ input: stays.stdout }).on('line', (line) => {
  const told = JSON.parse(line);
  if (!told.fine) console.log(`refused, the page keeps what it had:\n  ${told.refused.join('\n  ')}`);
  else if (doing) {
    saved.set(++version, { at: doing.at, file: doing.file, ms: told.ms });
    for (const p of pages) p.write(`data: ${version}\n\n`);
  } else console.log(`read ${told.files} files, turned ${told.methods} methods in ${told.ms} ms: http://127.0.0.1:${port}/`);
  doing = null;
  open = true;
  next();
});

const waiting = new Map();
function next() {
  if (!open || doing || !waiting.size) return;
  const [file, at] = waiting.entries().next().value;
  waiting.delete(file);
  doing = { file, at };
  stays.stdin.write(`${file}\n`);
}

const folders = [scripts, ...readdirSync(scripts, { recursive: true, withFileTypes: true }).filter((d) => d.isDirectory()).map((d) => join(d.parentPath, d.name))];
for (const folder of folders) watch(folder, (_, name) => {
  const file = join(folder, String(name));
  if (!file.endsWith('.cs') || !existsSync(file)) return;
  const { mtimeMs: at, size } = statSync(file), is = `${at} ${size}`;
  if (!size || sent.get(file) === is) return;
  sent.set(file, is);
  waiting.set(file, at);
  next();
});

createServer((q, r) => {
  const url = new URL(q.url, 'http://x'), path = decodeURIComponent(url.pathname);
  if (path === '/turns') {
    r.writeHead(200, { 'content-type': 'text/event-stream', 'cache-control': 'no-store' }).write('\n');
    pages.add(r);
    return void q.on('close', () => pages.delete(r));
  }
  if (path === '/seen') {
    const s = saved.get(Number(url.search.slice(1)));
    if (s) console.log(`seen ${((Date.now() - s.at) / 1000).toFixed(3)} s after the save (turned in ${s.ms} ms): ${s.file.slice(scripts.length + 1)}`);
    return void r.writeHead(204).end();
  }
  const file = join(out, path.replace(/\/$/, '/index.html'));
  if (!file.startsWith(out) || !existsSync(file) || !statSync(file).isFile()) return void r.writeHead(404).end();
  const body = file.endsWith('index.html') ? Buffer.from(String(readFileSync(file)).replace('<link', '<meta name="turns">\n<link')) : readFileSync(file);
  r.writeHead(200, { 'content-type': kinds[extname(file)] ?? 'application/octet-stream', 'content-encoding': 'gzip', 'cache-control': 'no-store', 'content-security-policy': "script-src 'self' 'wasm-unsafe-eval'" }).end(gzipSync(body, { level: 6 }));
}).listen(port, '127.0.0.1');
