// The web game on one port: the made site (site/) as nginx would serve it, and the room its friends meet in (server/), which keeps what players say and how far they come in the folder heard/ beside it (node server/heard.mjs heard prints it). Usage: node run.mjs [port, 8170] [--open (other devices on this network may come too; without it this machine alone)] [--deaf (nothing players say is kept)]. The people with minds go by rules; with ANTHROPIC_API_KEY in the surroundings a mind of Claude's stands behind them (MINDS_MONTH, MINDS_DAY: dollars at most, 50 and 4 if not said). The first time it fetches the two packages the room needs (npm ci in server/).
import { execFileSync } from 'node:child_process';
import { existsSync, readdirSync, readFileSync, statSync } from 'node:fs';
import { networkInterfaces } from 'node:os';
import { dirname, extname, join, sep } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), site = join(here, 'site'), server = join(here, 'server');
const Kinds = { '.html': 'text/html; charset=utf-8', '.js': 'text/javascript', '.css': 'text/css', '.json': 'application/json', '.jpg': 'image/jpeg', '.webp': 'image/webp', '': 'application/json' }, Packs = [['br', '.br'], ['gzip', '.gz']];
const Policy = "default-src 'self'; script-src 'self' 'wasm-unsafe-eval'; worker-src 'self' blob:; style-src 'self' 'unsafe-inline'; img-src 'self' data: blob:; connect-src 'self' ws: wss:; base-uri 'self'; frame-ancestors 'none'";
const files = new Set(readdirSync(site, { recursive: true, encoding: 'utf8' }).filter((f) => statSync(join(site, f)).isFile()).map((f) => f.split(sep).join('/')));

function serves(request, response) {
  const path = request.url.split('?')[0], file = path === '/' || /^\/p\/[A-Za-z0-9]{6}\/?$/.test(path) ? 'index.html' : path.slice(1);
  if (!['GET', 'HEAD'].includes(request.method)) return void response.writeHead(405).end();
  if (!files.has(file)) return void response.writeHead(404).end();
  const taken = (request.headers['accept-encoding'] ?? '').split(',').map((e) => e.split(';')[0].trim()), pack = Packs.find(([name, end]) => taken.includes(name) && files.has(file + end)), body = readFileSync(join(site, pack ? file + pack[1] : file));
  response.writeHead(200, { 'content-type': Kinds[extname(file)] ?? 'application/octet-stream', 'content-length': body.length, 'cache-control': ['index.html', 'version'].includes(file) ? 'no-cache' : 'public, max-age=31536000, immutable', 'x-content-type-options': 'nosniff', 'referrer-policy': 'no-referrer', 'content-security-policy': Policy, vary: 'accept-encoding', ...(pack ? { 'content-encoding': pack[0] } : {}) });
  response.end(request.method === 'HEAD' ? undefined : body);
}

const args = process.argv.slice(2), open = args.includes('--open'), asked = Number(args.find((a) => /^\d+$/.test(a)) ?? 8170);
if (!['ws', '@anthropic-ai/sdk'].every((p) => existsSync(join(server, 'node_modules', p)))) execFileSync('npm', ['ci', '--omit=dev', '--ignore-scripts', '--no-audit', '--no-fund'], { cwd: server, stdio: 'inherit', shell: process.platform === 'win32' });
const { RoomServer } = await import('./server/room-server.mjs'), { Hears, secretIn } = await import('./server/hears.mjs'), { Minds } = await import('./server/minds.mjs'), { doorIn } = await import('./server/doors.mjs'), { Purse, limitsIn } = await import('./server/purse.mjs'), folder = args.includes('--deaf') ? '' : join(here, 'heard'), heard = folder ? new Hears(folder) : null, purse = new Purse({ limits: limitsIn(), folder: folder || null }), minds = new Minds({ door: await doorIn(), purse }), room = new RoomServer({ heard, secret: await secretIn(folder), minds, owner: process.env.MINDS_OWNER ?? '' });
await purse.begins();
await heard?.begins();
room.http.removeAllListeners('request');
room.http.on('request', (q, r) => (['/party', '/heard', '/healthz', '/minds'].includes(q.url.split('?')[0]) ? room.asked(q, r) : serves(q, r)));
const port = await room.opens(asked, open ? '0.0.0.0' : '127.0.0.1');
console.log(`http://127.0.0.1:${port}/`);
if (open) for (const { address, family, internal } of Object.values(networkInterfaces()).flat()) if (family === 'IPv4' && !internal) console.log(`http://${address}:${port}/   (another device on this network)`);
for (const signal of ['SIGTERM', 'SIGINT']) process.once(signal, async () => {
  await room.closes();
  await heard?.ends();
  await purse.ends();
  process.exit(0);
});
