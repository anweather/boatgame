// Opens the walking page here, on this machine only, running on the game's own C# files, with a drawer in which the rules' numbers are turned by hand: save a .cs file or turn a number, and the page moves by it at its next step. Only Keep and Back write, and only that number, into one of the files the drawer lists. The towns are the page's own made ones (tools/walk-page/out) or, where they are not made, those of the branch pages/walk. Usage: node tools/walk-code/serve.mjs [place, as cap-landing] [--port 8150] [--quiet (opens no browser)] [--two (the stand-in room: two tabs of one browser are two friends)].
import { execFileSync, spawn, spawnSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, statSync, watch, writeFileSync } from 'node:fs';
import { createServer } from 'node:http';
import { basename, extname, join, resolve, sep } from 'node:path';
import { createInterface } from 'node:readline';
import { fileURLToPath } from 'node:url';
import { Asked, hasNet, here, root, turner } from './make.mjs';

const Kinds = { '.html': 'text/html; charset=utf-8', '.js': 'text/javascript', '.css': 'text/css', '.json': 'application/json', '.jpg': 'image/jpeg' }, From = 'origin/pages/walk';
const page = join(root, 'tools/walk-page/page'), made = join(root, 'tools/walk-page/out'), drawer = join(here, 'drawer'), Scripts = join(root, 'unity/Assets/Boat/Scripts');

export const Lives = `
const now = { m: first };
const lives = (name) => {
  const o = {};
  for (const k of Object.keys(first[name])) if (typeof first[name][k] === 'function') o[k] = (...a) => now.m[name][k](...a); else Object.defineProperty(o, k, { enumerable: true, get: () => now.m[name][k] });
  return o;
};
const classes = first.$classes;
let latest = 0;
export function $turn(m, version) {
  if (version < latest) return;
  latest = version;
  now.m = m;
  for (const [name, c] of Object.entries(m.$classes)) for (const [k, how] of Object.entries(Object.getOwnPropertyDescriptors(c.prototype))) if (k !== 'constructor' && classes[name]) Object.defineProperty(classes[name].prototype, k, how);
}
`;

export const rulesOf = (text) => `import * as first from './turned/0.js';\n${Lives}${[...text.matchAll(/^export const (\w+\$) =/gm)].map((m) => `export const ${m[1]} = lives('${m[1]}');\n`).join('')}`;

export const written = (value, was) => {
  if (!Number.isFinite(value) || Math.abs(value) > 1e9) throw new Error('that is no number for a rule');
  const text = String(Number(value.toPrecision(7))).replace(/e\+/, 'e'), ends = /[fFdD]$/.exec(was)?.[0] ?? '';
  return `${text}${!ends && !/[.e]/.test(text) ? '.0' : ''}${ends}`;
};

export class Numbers {
  constructor(files, folder = Scripts) {
    this.folder = resolve(folder) + sep;
    this.tries = new Map();
    this.firsts = new Map();
    this.takes(files);
  }

  takes(files) {
    this.files = files.filter((f) => resolve(f.file).startsWith(this.folder)).map((f) => ({ file: resolve(f.file), name: basename(f.file), says: f.says, numbers: f.numbers.map((n) => ({ ...n, id: `${basename(f.file)} ${n.type} ${n.name}`, file: resolve(f.file) })) })).sort((a, b) => (a.name < b.name ? -1 : 1));
    this.by = new Map(this.files.flatMap((f) => f.numbers.map((n) => [n.id, n])));
    for (const n of this.by.values()) if (!this.tries.has(n.id)) n.kept = n.value;
  }

  reads(files) {
    const was = this.by;
    for (const f of files) for (const n of f.numbers) if (this.tries.has(`${basename(f.file)} ${n.type} ${n.name}`)) {
      const old = was.get(`${basename(f.file)} ${n.type} ${n.name}`);
      Object.assign(n, { value: old.value, text: old.text, kept: old.kept });
    }
    this.takes(files);
    this.finds();
  }

  finds() {
    for (const f of this.files) {
      const text = readFileSync(f.file, 'utf8').replace(/^\ufeff/, '');
      for (const n of f.numbers) {
        if (!n.turns) continue;
        const at = new RegExp(`\\b${n.name}\\s*=\\s*(-?[\\d.]+(?:[eE][-+]?\\d+)?[fFdD]?)(?=\\s*[,;])`, 'g'), all = [...text.matchAll(at)].map((m) => ({ at: m.index + m[0].length - m[1].length, text: m[1] }));
        const near = all.sort((a, b) => Math.abs(a.at - n.at) - Math.abs(b.at - n.at))[0];
        if (near) Object.assign(n, near, { kept: Number(near.text.replace(/[fFdD]$/, '')) });
        if (!this.firsts.has(n.id)) this.firsts.set(n.id, { text: n.text, value: n.kept });
      }
    }
  }

  one(id) {
    const n = this.by.get(id);
    if (!n || !n.turns) throw new Error('that number is not in the drawer');
    return n;
  }

  turn(id, value) {
    const n = this.one(id), text = written(value, n.text);
    if (Number(text.replace(/[fFdD]$/, '')) === n.kept) this.tries.delete(id);
    else this.tries.set(id, text);
  }

  writes(n, text) {
    const whole = readFileSync(n.file, 'utf8'), mark = whole.startsWith('\ufeff') ? 1 : 0, at = n.at + mark;
    if (whole.slice(at, at + n.text.length) !== n.text) throw new Error(`${basename(n.file)} has changed under the drawer; look again`);
    writeFileSync(n.file, whole.slice(0, at) + text + whole.slice(at + n.text.length));
    this.tries.delete(n.id);
    this.finds();
  }

  keep(id) {
    const n = this.one(id), text = this.tries.get(id);
    if (text) this.writes(n, text);
    return n;
  }

  back(id) {
    const n = this.one(id), first = this.firsts.get(id);
    this.tries.delete(id);
    if (n.text !== first.text) this.writes(n, first.text);
    return n;
  }

  get asked() {
    return [...this.tries].map(([id, now]) => ({ file: this.by.get(id).file, at: this.by.get(id).at, was: this.by.get(id).text, now }));
  }

  get told() {
    return this.files.map(({ name, says, numbers }) => ({ name, says, numbers: numbers.map(({ id, type, name: own, turns, setting, asked, kept }) => ({ id, type, name: own, turns, setting, asked, kept, first: this.firsts.get(id)?.value ?? kept, value: this.tries.has(id) ? Number(this.tries.get(id).replace(/[fFdD]$/, '')) : kept })) }));
  }
}

export const ours = (q, port) => [`127.0.0.1:${port}`, `localhost:${port}`].includes(q.headers.host) && (q.method === 'GET' || (q.headers.origin === `http://${q.headers.host}` && q.headers['content-type'] === 'application/json'));

const given = (name) => (process.argv.includes(name) ? process.argv[process.argv.indexOf(name) + 1] : null);

export class Turner {
  constructor(to) {
    this.to = to;
    this.waits = [];
    this.stays = spawn('dotnet', [turner(), root, to, ...Asked, '--stay'], { stdio: ['pipe', 'pipe', 'inherit'] });
    createInterface({ input: this.stays.stdout }).on('line', (line) => this.waits.shift()?.(JSON.parse(line)));
    this.first = new Promise((done) => this.waits.push(done));
  }

  asks(what) {
    return new Promise((done) => {
      this.waits.push(done);
      this.stays.stdin.write(`${JSON.stringify(what)}\n`);
    });
  }
}

function towns(path) {
  const own = join(made, path);
  if (own.startsWith(made + sep) && existsSync(own) && statSync(own).isFile()) return readFileSync(own);
  const got = spawnSync('git', ['cat-file', 'blob', `${From}:${path}`], { cwd: root, maxBuffer: 1e8 });
  return got.status === 0 ? got.stdout : null;
}

async function main() {
  const place = process.argv.slice(2).find((a, i, all) => !a.startsWith('--') && all[i - 1] !== '--port') ?? '', port = Number(given('--port') ?? 8150);
  if (!hasNet()) throw new Error('.NET 8 or later is needed: https://dotnet.microsoft.com/download');
  if (!existsSync(join(made, 'places.json')) && spawnSync('git', ['rev-parse', '-q', '--verify', From], { cwd: root }).status !== 0) execFileSync('git', ['fetch', 'origin', 'pages/walk:refs/remotes/origin/pages/walk'], { cwd: root, stdio: 'inherit' });
  const places = JSON.parse(towns('places.json')).places.map((p) => p.key);
  if (place && place !== 'yard' && !places.includes(place)) throw new Error(`no place ${place}; there are ${places.join(', ')}`);
  mkdirSync(join(here, 'build'), { recursive: true });
  const live = new Turner(join(here, 'build/live.js')), told = await live.first;
  if (!told.fine) throw new Error(`the rules cannot be turned:\n  ${told.refused.join('\n  ')}`);
  const versions = [readFileSync(live.to, 'utf8')], pages = new Set(), numbers = new Numbers(told.numbers);
  numbers.finds();
  const tells = (what) => pages.forEach((p) => p.write(`data: ${JSON.stringify(what)}\n\n`));
  let last = Promise.resolve();
  const again = (read, said) => (last = last.catch(() => {}).then(async () => {
    const from = performance.now(), t = await live.asks({ read, tries: numbers.asked });
    if (!t.fine) {
      tells({ said: `not taken: ${t.refused.join('; ')}` });
      throw new Error(`the page keeps the rule it had:\n${t.refused.join('\n')}`);
    }
    if (read.length) numbers.reads(t.numbers);
    versions.push(readFileSync(live.to, 'utf8'));
    versions[versions.length - 9] = null;
    tells({ version: versions.length - 1, files: numbers.told, ...(said ? { said } : {}) });
    if (read.length) console.log(`turned again in ${Math.round(performance.now() - from)} ms: ${read.map((f) => basename(f)).join(', ')}`);
  }));
  const seen = new Map(), changed = new Set();
  let soon = null;
  watch(Scripts, { recursive: true }, (_, name) => {
    const file = join(Scripts, String(name));
    if (!file.endsWith('.cs') || !existsSync(file)) return;
    const { mtimeMs, size } = statSync(file), is = `${mtimeMs} ${size}`;
    if (!size || seen.get(file) === is) return;
    seen.set(file, is);
    changed.add(file);
    clearTimeout(soon);
    soon = setTimeout(() => {
      const all = [...changed];
      changed.clear();
      again(all, `${all.map((f) => basename(f)).join(', ')}: taken from the file`).catch((e) => console.log(e.message));
    }, 40);
  });

  const mine = (n) => {
    const { mtimeMs, size } = statSync(n.file);
    seen.set(n.file, `${mtimeMs} ${size}`);
    return again([n.file]);
  };
  const does = {
    async turn({ id, value }) {
      numbers.turn(id, value);
      await again([]);
      return {};
    },
    async keep({ id }) {
      const n = numbers.keep(id);
      await mine(n);
      return { said: `${n.type}.${n.name} is ${n.text} in ${basename(n.file)}` };
    },
    async back({ id }) {
      const n = numbers.back(id);
      await mine(n);
      return { said: `${n.type}.${n.name} is ${n.text} again` };
    },
  };

  createServer(async (q, r) => {
    const path = decodeURIComponent(new URL(q.url, 'http://x').pathname).slice(1), sends = (body, kind, code = 200) => void r.writeHead(code, { 'content-type': kind, 'cache-control': 'no-store', 'content-security-policy': "script-src 'self'", 'x-frame-options': 'DENY' }).end(body);
    if (!ours(q, port)) return sends('', 'text/plain', 403);
    if (q.method === 'POST') {
      const what = does[path.replace(/^numbers\//, '')];
      if (!what || !path.startsWith('numbers/')) return sends('{}', Kinds['.json'], 404);
      let body = '';
      for await (const part of q) if ((body += part).length > 1000) return sends('{}', Kinds['.json'], 413);
      try {
        sends(JSON.stringify({ ...(await what(JSON.parse(body))), files: numbers.told }), Kinds['.json']);
      } catch (e) {
        sends(JSON.stringify({ said: e.message, files: numbers.told }), Kinds['.json'], 400);
      }
      return;
    }
    if (path === 'numbers/told') {
      r.writeHead(200, { 'content-type': 'text/event-stream', 'cache-control': 'no-store' }).write(`data: ${JSON.stringify({ version: versions.length - 1, files: numbers.told })}\n\n`);
      pages.add(r);
      return void q.on('close', () => pages.delete(r));
    }
    const turned = /^turned\/(\d+)\.js$/.exec(path);
    if (turned) return versions[turned[1]] ? sends(versions[turned[1]], Kinds['.js']) : sends('', 'text/plain', 404);
    if (path === 'rules.js') return sends(rulesOf(versions[0]), Kinds['.js']);
    if (/^drawer\.(js|css)$/.test(path)) return sends(readFileSync(join(drawer, path)), Kinds[extname(path)]);
    if (path === 'yard.html') return sends(String(readFileSync(join(here, 'page/yard.html'))).replace('</body>', '<script type="module" src="drawer.js"></script>\n</body>'), Kinds['.html']);
    if (path === 'yard-page.js') return sends(readFileSync(join(here, 'page/yard-page.js')), Kinds['.js']);
    if (path === 'yard.js') return sends(String(readFileSync(join(root, 'tools/walk-page/yard.mjs'))).replaceAll('./page/', './'), Kinds['.js']);
    if (path === 'standin.js') return sends(readFileSync(join(root, 'tools/walk-page/standin/room.js')), Kinds['.js']);
    if (path === '' || path === 'index.html') return sends(String(readFileSync(join(page, 'index.html'))).replace('<script type="module"', `${process.argv.includes('--two') ? '<script src="standin.js"></script>\n' : ''}<script type="module"`).replace('</body>', '<script type="module" src="drawer.js"></script>\n</body>'), Kinds['.html']);
    const own = join(page, path), body = !own.startsWith(page + sep) ? null : existsSync(own) && statSync(own).isFile() ? readFileSync(own) : towns(path);
    return body ? sends(body, Kinds[extname(path)] ?? 'application/octet-stream') : sends('', 'text/plain', 404);
  }).listen(port, '127.0.0.1', () => {
    const url = `http://127.0.0.1:${port}/${place === 'yard' ? 'yard.html' : place ? `#${place}` : ''}`;
    console.log(`${url}: ${told.methods} methods of the game's own files run there; the button Numbers opens the drawer. Ctrl+C ends it.`);
    if (process.argv.includes('--quiet')) return;
    const [opens, ...more] = process.platform === 'win32' ? ['cmd', '/c', 'start', '""', url] : [process.platform === 'darwin' ? 'open' : 'xdg-open', url];
    spawn(opens, more, { stdio: 'ignore', detached: true, windowsVerbatimArguments: true }).on('error', () => {}).unref();
  });
  for (const end of ['SIGINT', 'SIGTERM']) process.on(end, () => {
    live.stays.kill();
    process.exit(0);
  });
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) await main().catch((e) => {
  console.error(e.message);
  process.exit(1);
});
