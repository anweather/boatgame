// Opens the page on this machine and keeps it at what was last saved: a rule (.cs) or a card (page/things/*.js) is on the page within half a second, with everything left where it was. Its sliders turn the rules' own numbers; Keep writes one into its .cs file, Back takes it out again. Usage: node tools/see.mjs [--port 8150] [--quiet]
import { spawn } from 'node:child_process';
import { existsSync, readFileSync, statSync, writeFileSync } from 'node:fs';
import { createServer } from 'node:http';
import { basename, extname, join, normalize } from 'node:path';
import { createInterface } from 'node:readline';
import { at, dotnet, filesIn, kinder, madeAt, numbersIn, root, rulesAt, shown, thingsAt, turnerAsks, withNumber } from './lib.mjs';

const args = process.argv.slice(2), pages = new Set(), times = new Map();
let port = Number(args[args.indexOf('--port') + 1] || 8150) || 8150, version = 0, refused = '', any = false;

const kinds = { '.html': 'text/html; charset=utf-8', '.js': 'text/javascript; charset=utf-8', '.css': 'text/css; charset=utf-8' };
const texts = new Map(filesIn(rulesAt, '.cs').map((f) => [f, readFileSync(f, 'utf8')])), tried = new Map(), were = new Map();
const key = (file, name) => `${file}\0${name}`;
const asTried = (file) => { let text = texts.get(file); for (const n of numbersIn(text)) if (tried.has(key(file, n.name))) text = withNumber(text, n.name, tried.get(key(file, n.name))); return text; };

const stays = spawn(dotnet(), turnerAsks(join(madeAt, 'rules.js'), '--stay'), { cwd: root, stdio: ['pipe', 'pipe', 'inherit'] });
stays.on('exit', (code) => { console.error(`the turner stopped (${code}); start me again`); process.exit(1); });
const waits = [], left = new Map();
let busy = true, about = null;

createInterface({ input: stays.stdout }).on('line', (line) => {
  const told = JSON.parse(line);
  refused = told.fine ? '' : told.refused.map(kinder).join('\n');
  any ||= told.fine;
  if (!told.fine) console.log(`refused, the page keeps what it had:\n  ${refused.replaceAll('\n', '\n  ')}`);
  if (about) tells(about);
  else opens(told);
  if (about && told.fine) console.log(`turned ${shown(about.file)}: ${told.methods} methods in ${told.ms} ms`);
  waits.splice(0).forEach((done) => done());
  busy = false;
  turns();
});

function turns() {
  if (busy || !left.size) return;
  busy = true;
  about = { file: [...left.keys()][0], from: Math.min(...left.values()) };
  const told = Object.fromEntries([...left.keys()].map((f) => [f, texts.has(f) ? asTried(f) : null]));
  left.clear();
  stays.stdin.write(`${JSON.stringify({ texts: told })}\n`);
}

function tells(what) {
  times.set(++version, what);
  for (const p of pages) p.write(`event: saved\ndata: ${JSON.stringify({ version, refused, any, seen: true })}\n\n`);
}

const marks = new Map(), mark = (f) => { const s = statSync(f, { throwIfNoEntry: false }); return s ? `${s.mtimeMs} ${s.size}` : null; };
const watched = () => [...filesIn(rulesAt, '.cs'), ...filesIn(at('page'), '.js').filter((f) => !f.startsWith(madeAt))];
for (const f of watched()) marks.set(f, mark(f));
setInterval(() => {
  const now = new Set(watched()), cards = [];
  for (const f of new Set([...now, ...marks.keys()])) {
    const is = now.has(f) ? mark(f) : null;
    if (is === (marks.get(f) ?? null)) continue;
    if (is) marks.set(f, is);
    else marks.delete(f);
    const from = is ? Number(is.split(' ')[0]) : Date.now();
    if (!f.endsWith('.cs')) { cards.push({ file: f, from }); continue; }
    if (is) texts.set(f, readFileSync(f, 'utf8'));
    else texts.delete(f);
    left.set(f, from);
  }
  if (cards.length && !left.size) tells(cards[0]);
  turns();
}, 60);

const numbers = () => [...texts.keys()].sort().flatMap((f) => { const saved = numbersIn(texts.get(f)); return numbersIn(asTried(f)).map((n, i) => ({ ...n, file: shown(f).split('/Rules/')[1], turned: n.value !== saved[i].value, kept: !!were.get(key(f, n.name))?.length })); });

function saves(file, name, value) {
  const text = withNumber(texts.get(file), name, value);
  writeFileSync(file, text);
  marks.set(file, mark(file));
  texts.set(file, text);
}

async function number(what, { file: called, name, value }) {
  const file = join(rulesAt, called), is = texts.has(file) && numbersIn(texts.get(file)).find((n) => n.name === name), k = key(file, name);
  if (!is) return;
  if (what === '/number' && Number.isFinite(value)) tried.set(k, value);
  else if (what === '/keep' && tried.has(k)) {
    if (!were.has(k)) were.set(k, []);
    were.get(k).push(is.value);
    saves(file, name, tried.get(k));
    tried.delete(k);
    console.log(`kept ${name} = ${numbersIn(texts.get(file)).find((n) => n.name === name).value} in ${shown(file)} (it was ${is.value})`);
  } else if (what === '/back') {
    if (tried.has(k)) tried.delete(k);
    else if (were.get(k)?.length) { saves(file, name, were.get(k).pop()); console.log(`put ${name} back in ${shown(file)}`); }
  } else return;
  left.set(file, Date.now());
  const done = new Promise((r) => waits.push(r));
  turns();
  await done;
}

const things = (v) => { const all = filesIn(thingsAt, '.js').map((f) => basename(f, '.js')); return `${all.map((t, i) => `import t${i} from '../things/${t}.js?v=${v}';`).join('\n')}\nexport default { ${all.map((t, i) => `'${t}': t${i}`).join(', ')} };\n`; };

const server = createServer(async (q, r) => {
  const url = new URL(q.url, `http://127.0.0.1:${port}`), sends = (body, kind = 'application/json', code = 200) => r.writeHead(code, { 'content-type': kind, 'cache-control': 'no-store' }).end(body);
  if (![`127.0.0.1:${port}`, `localhost:${port}`].includes(q.headers.host)) return sends('', 'text/plain', 403);
  if (q.method === 'POST') {
    if (q.headers['content-type'] !== 'application/json' || ![`http://127.0.0.1:${port}`, `http://localhost:${port}`].includes(q.headers.origin)) return sends('', 'text/plain', 403);
    let body = '';
    for await (const part of q) body += part;
    await number(url.pathname, JSON.parse(body));
    return sends(JSON.stringify(numbers()));
  }
  if (url.pathname === '/numbers') return sends(JSON.stringify(numbers()));
  if (url.pathname === '/saves') {
    r.writeHead(200, { 'content-type': 'text/event-stream', 'cache-control': 'no-store' }).write(`event: saved\ndata: ${JSON.stringify({ version, refused, any })}\n\n`);
    pages.add(r);
    return void q.on('close', () => pages.delete(r));
  }
  if (url.pathname === '/seen') {
    const s = times.get(Number(url.search.slice(1)));
    if (s) console.log(`${shown(s.file)}: seen ${((Date.now() - s.from) / 1000).toFixed(2)} s after it was saved`);
    times.delete(Number(url.search.slice(1)));
    return sends('', 'text/plain', 204);
  }
  if (url.pathname === '/made/things.js') return sends(things(version), kinds['.js']);
  const file = normalize(at('page', decodeURIComponent(url.pathname).replace(/\/$/, '/index.html')));
  if (!file.startsWith(at('page')) || !existsSync(file) || !statSync(file).isFile()) return sends('', 'text/plain', 404);
  sends(readFileSync(file), kinds[extname(file)] ?? 'application/octet-stream');
});

function opens(told) {
  about = null;
  server.on('error', (e) => { if (e.code !== 'EADDRINUSE') throw e; server.listen(++port, '127.0.0.1'); });
  server.listen(port, '127.0.0.1', () => {
    const url = `http://127.0.0.1:${port}/`;
    console.log(`${told.fine ? `${told.methods} methods turned. ` : ''}The page is at ${url} ; save a file and look. Ctrl+C ends it.`);
    if (args.includes('--quiet')) return;
    const [program, ...more] = process.platform === 'win32' ? ['cmd', '/c', 'start', ''] : [process.platform === 'darwin' ? 'open' : 'xdg-open'];
    spawn(program, [...more, url], { stdio: 'ignore', detached: true }).on('error', () => {}).unref();
  });
}
