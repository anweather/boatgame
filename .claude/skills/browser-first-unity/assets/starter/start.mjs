#!/usr/bin/env node
// Lays out a new Unity game that begins in the browser: its rules in plain C#, a page to see them on, a Unity project that compiles the same files. Usage: node start.mjs <folder> <GameName>
import { cpSync, existsSync, readFileSync, readdirSync, renameSync, statSync, writeFileSync } from 'node:fs';
import { join, relative, resolve } from 'node:path';

const [to, name] = process.argv.slice(2), folder = resolve(to ?? '.');
const stops = (why) => { console.error(why); process.exit(1); };
if (!to || !name) stops('node start.mjs <folder> <GameName>     for instance: node start.mjs ~/games/lantern Lantern');
if (!/^[A-Z][A-Za-z0-9]{1,40}$/.test(name)) stops(`${name} has to name a C# namespace: begin with a capital, then letters and numbers, no spaces (LongNight)`);
if (/^(Unity\w*|System|Microsoft|Rules|Play|Tests|Walker|Flock|Crag|Field|Bodies|Shape|Chance|Places|Ground|Numbers)$/.test(name)) stops(`${name} is the name of something inside already: choose another`);
if (existsSync(folder) && readdirSync(folder).some((f) => f !== '.git')) stops(`${folder} is not empty`);
if (Number(process.versions.node.split('.')[0]) < 22) stops(`this wants Node 22 or later; here is ${process.version}`);

cpSync(join(import.meta.dirname, 'template'), folder, { recursive: true });
const names = { gitignore: '.gitignore', 'guide.md': 'CLAUDE.md' };
for (const f of readdirSync(folder, { recursive: true }).sort((a, b) => b.length - a.length)) {
  const file = join(folder, f), called = f.split(/[\\/]/).pop(), now = names[f] ?? called.replaceAll('__Game__', name);
  if (statSync(file).isFile()) {
    const text = readFileSync(file, 'utf8');
    if (text.includes('__Game__')) writeFileSync(file, text.replaceAll('__Game__', name));
  }
  if (now !== called) renameSync(file, join(file, '..', now));
}
const near = relative(process.cwd(), folder) || '.', where = near.startsWith('..') ? folder : near;
console.log(`${name} is laid out in ${folder}\n\n  cd ${/\s/.test(where) ? `"${where}"` : where}\n  node tools/see.mjs\n\nThen README.md: the first hour.`);
