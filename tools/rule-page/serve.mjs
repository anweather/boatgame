#!/usr/bin/env node
// One rule on a page of its own, before Unity is opened: `node tools/rule-page/serve.mjs <Name> [--port 8160]`, a rule laid out by tools/make/new-rule.mjs (cards.txt lists them). The page runs the game's own .cs file: save it and the page has it, with everything where it was; turn a slider and the rule has the number; Keep writes that number, and nothing else, into the file. It listens on this machine only.
import { spawn } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, statSync, unwatchFile, watchFile, writeFileSync } from 'node:fs';
import { createServer } from 'node:http';
import { dirname, extname, isAbsolute, join, resolve } from 'node:path';
import { createInterface } from 'node:readline';
import { fileURLToPath } from 'node:url';
import { dotnet } from './dotnet.mjs';

export const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), scripts = join(root, 'unity/Assets/Boat/Scripts'), CardsFile = 'tools/rule-page/cards.txt';
const kinds = { '.html': 'text/html', '.js': 'text/javascript', '.css': 'text/css' };

export const cards = (text = readFileSync(join(root, CardsFile), 'utf8')) => text.split(/\r?\n/).filter((l) => l.trim() && !l.startsWith('#')).map((l) => { const [name, file, ...see] = l.trim().split(/\s+/); return { name, file, see: see.join(' ') }; });

const usual = /(static\s+Settings\s+Usual\s*=>\s*new(?:\s+Settings)?(?:\(\))?\s*\{)([^}]*)(\})/;
export function numbersIn(text) {
  const all = usual.exec(text)?.[2] ?? '';
  return [...all.matchAll(/(\w+)\s*=\s*(-?[\d.]+)f?\b/g)].map((m) => ({ name: m[1], value: Number(m[2]) }));
}
export function kept(text, name, value) {
  if (!Number.isFinite(value)) throw new Error('not a number');
  const was = usual.exec(text), at = was && new RegExp(`\\b${name}\\s*=\\s*(-?[\\d.]+f?)\\b`).exec(was[2]);
  if (!/^\w+$/.test(name) || !at) throw new Error(`no number ${name} in Settings.Usual`);
  const from = was.index + was[1].length + at.index + at[0].length - at[1].length, said = `${Number(value.toPrecision(4))}${at[1].endsWith('f') ? 'f' : ''}`;
  return text.slice(0, from) + said + text.slice(from + at[1].length);
}

export async function serve(name, port = 8160, card = cards().find((c) => c.name === name)) {
  if (!card) throw new Error(`no rule ${name ?? ''} on the page; there are: ${cards().map((c) => c.name).join(', ') || 'none yet (node tools/make/new-rule.mjs <Name> --in <Module>)'}`);
  dotnet();
  const { turner } = await import('../walk-code/make.mjs');
  const file = resolve(scripts, card.file), out = join(here, 'out'), turned = join(out, `${name}.js`), pages = new Set();
  mkdirSync(out, { recursive: true });
  const stays = spawn(dotnet(), [turner(), root, turned, ...['', '.Settings', '.Seen', '.State'].map((p) => name + p.replace('.', '+')), ...(isAbsolute(card.file) ? ['--with', file] : []), '--stay'], { stdio: ['pipe', 'pipe', 'inherit'] });
  let version = 0, refused = null, saved = 0;
  const tell = () => { for (const p of pages) p.write(`data: ${JSON.stringify({ version, refused })}\n\n`); };
  const first = new Promise((done) => createInterface({ input: stays.stdout }).on('line', (line) => {
    const told = JSON.parse(line);
    refused = told.fine ? null : told.refused;
    if (told.fine) version++;
    console.log(told.fine ? (saved ? `on the page ${((Date.now() - saved) / 1000).toFixed(2)} s after the save` : `turned ${told.methods} methods`) : `the page keeps what it had; refused:\n  ${told.refused.join('\n  ')}`);
    tell();
    done();
  }));
  watchFile(file, { interval: 100 }, (now, was) => { if (now.mtimeMs !== was.mtimeMs && existsSync(file)) { saved = now.mtimeMs; stays.stdin.write(`${JSON.stringify({ read: [file] })}\n`); } });
  const server = createServer((q, r) => {
    const url = new URL(q.url, 'http://x');
    const says = (what, type = 'application/json') => r.writeHead(200, { 'content-type': type, 'cache-control': 'no-store', 'content-security-policy': "default-src 'self'; style-src 'self' 'unsafe-inline'" }).end(what);
    if (url.pathname === '/turns') { r.writeHead(200, { 'content-type': 'text/event-stream', 'cache-control': 'no-store' }); pages.add(r); q.on('close', () => pages.delete(r)); return void r.write(`data: ${JSON.stringify({ version, refused })}\n\n`); }
    if (url.pathname === '/rule') return void says(JSON.stringify({ name, see: card.see, numbers: numbersIn(readFileSync(file, 'utf8')) }));
    if (url.pathname === '/keep' && q.method === 'POST') {
      if (q.headers['x-by-hand'] !== 'yes') return void r.writeHead(403).end();
      let body = '';
      q.on('data', (d) => { body += d; }).on('end', () => {
        try { const { name: n, value } = JSON.parse(body); writeFileSync(file, kept(readFileSync(file, 'utf8'), n, Number(value))); says('{}'); console.log(`kept ${n} = ${value} in ${card.file}`); } catch (e) { r.writeHead(400).end(e.message); }
      });
      return;
    }
    if (url.pathname === '/game.js') return existsSync(turned) ? void says(readFileSync(turned), 'text/javascript') : void r.writeHead(404).end();
    const at = join(here, 'page', url.pathname === '/' ? 'index.html' : decodeURIComponent(url.pathname));
    if (!at.startsWith(join(here, 'page')) || !existsSync(at) || !statSync(at).isFile()) return void r.writeHead(404).end();
    says(readFileSync(at), kinds[extname(at)] ?? 'application/octet-stream');
  });
  await new Promise((done, no) => server.once('error', no).listen(port, '127.0.0.1', done));
  await first;
  const stop = () => { unwatchFile(file); stays.kill(); server.close(); server.closeAllConnections(); };
  process.once('exit', () => stays.kill());
  return { url: `http://127.0.0.1:${server.address().port}/`, refused, stop };
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const args = process.argv.slice(2), at = args.indexOf('--port');
  try { console.log(`${args[0]}: ${(await serve(args[0], at < 0 ? 8160 : Number(args[at + 1]))).url}`); } catch (e) { console.error(e.message); process.exit(1); }
}
