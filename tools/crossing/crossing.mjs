#!/usr/bin/env node
// The plain files of the game that run in the browser, held (browser first): each on tools/crossing/crosses.txt is turned to JavaScript and answers as .NET does, whatever its functions are asked (Tried/ thinks up the questions). `node tools/crossing/crossing.mjs` holds the list; `... Life/Schooling.cs` tries the files named and says where the turner stops; `--add <file>` puts one that crosses on the list; `--whole` tries every plain file and writes the lists afresh (minutes; the curator's).
import { spawnSync } from 'node:child_process';
import { closeSync, existsSync, mkdirSync, openSync, readFileSync, readdirSync, statSync, utimesSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { dotnet } from '../rule-page/dotnet.mjs';
import { CannotFile, CrossesFile, NotYetFile, listText, namesIn } from '../work/rules/crossing.mjs';

export const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..');
const read = (p) => readFileSync(join(root, p), 'utf8');

function newest(folder, kinds = /\.(cs|js|csproj)$/) {
  let at = 0;
  for (const f of readdirSync(folder, { recursive: true, withFileTypes: true })) if (f.isFile() && kinds.test(f.name) && !/[\\/](bin|obj|build|out)([\\/]|$)/.test(f.parentPath)) at = Math.max(at, statSync(join(f.parentPath, f.name)).mtimeMs);
  return at;
}

export function built() {
  const made = join(here, 'build/tried/tried.dll');
  const from = Math.max(newest(join(here, 'Tried')), newest(join(root, 'tools/walk-code/Turner')), newest(join(root, 'core/World')), newest(join(root, 'core/UnityMath')), newest(join(root, 'unity/Assets/Boat/Scripts')));
  if (existsSync(made) && statSync(made).mtimeMs >= from) return made;
  const told = spawnSync(dotnet(), ['build', join(here, 'Tried'), '-c', 'Release', '-o', dirname(made), '-v', 'q', '--nologo'], { encoding: 'utf8' });
  if (told.status !== 0) throw new Error(told.stdout.split('\n').filter((l) => / error /.test(l)).slice(0, 8).join('\n') || told.stderr);
  utimesSync(made, new Date(), new Date());
  return made;
}

const bits = new DataView(new ArrayBuffer(4));
const floatOf = (b) => (bits.setInt32(0, b), bits.getFloat32(0));
const bitsOf = (v) => (bits.setFloat32(0, v), bits.getInt32(0));
export const Near = 1e-4;

export function apart(theirs, ours, library) {
  if (theirs.length !== ours.length) return `${ours.length} numbers, .NET ${theirs.length}`;
  for (let i = 0; i < theirs.length; i++) {
    const b = bitsOf(ours[i]);
    if (b === theirs[i]) continue;
    const net = floatOf(theirs[i]);
    if (net !== net && ours[i] !== ours[i]) continue;
    if (library && Math.abs(net - ours[i]) <= Near * Math.max(1, Math.abs(net))) continue;
    return `number ${i} is ${ours[i]}, .NET ${net}`;
  }
  return null;
}

export async function held(files, folder = join(here, 'out')) {
  mkdirSync(folder, { recursive: true });
  const asked = join(folder, 'asked.txt');
  writeFileSync(asked, files.join('\n'));
  const given = openSync(asked, 'r');
  const ran = spawnSync(dotnet(), [built(), root, folder, ...(files.length ? ['-'] : [])], { encoding: 'utf8', maxBuffer: 1 << 28, stdio: [given, 'pipe', 'pipe'] });
  closeSync(given);
  if (ran.status !== 0) throw ran.error ?? new Error(ran.stderr);
  return answers(folder);
}

export async function answers(folder) {
  const found = JSON.parse(readFileSync(join(folder, 'found.json'), 'utf8')), questions = join(folder, 'questions.mjs'), all = existsSync(questions) ? await import(`${pathToFileURL(questions)}?${statSync(questions).mtimeMs}`) : {};
  return Object.entries(found).map(([file, it]) => {
    const wrong = [];
    for (const q of it.asked) {
      let what;
      try { what = apart(q.bits, all[`${q.trial}$`][q.name](), q.library); } catch (e) { what = `throws ${e.message}`; }
      if (what) wrong.push(`${q.of}: ${what}`);
    }
    return { file, refused: it.refused, wrong, asked: it.asked.length, numbers: it.asked.reduce((n, q) => n + q.bits.length, 0), left: it.left };
  });
}

const say = (r) => r.refused.length ? `${r.file}: does not cross:\n${r.refused.slice(0, 12).map((x) => '    ' + x).join('\n')}${r.refused.length > 12 ? `\n    and ${r.refused.length - 12} more` : ''}`
  : r.wrong.length ? `${r.file}: turned, and answers otherwise than .NET:\n${r.wrong.slice(0, 6).map((x) => '    ' + x).join('\n')}`
  : `${r.file}: crosses${r.asked ? `, ${r.asked} questions answered as .NET does (${r.numbers} numbers)` : ', turned whole; none of its functions could be asked by itself'}`;
export const armCasts = process.arch === 'arm64';
const fine = (r) => !r.refused.length && !r.wrong.length;
export const held64 = (rows, listed = new Set(), arm = armCasts) => rows.filter((r) => fine(r) || arm && !r.refused.length && listed.has(r.file));

async function main() {
  const args = process.argv.slice(2), given = args.filter((a) => !a.startsWith('--')).map((f) => f.replace(/\\/g, '/').replace(/^.*Assets\/Boat\/Scripts\//, ''));
  if (args.includes('--whole')) {
    const rows = await held([]), cannot = namesIn(read(CannotFile)), good = held64(rows, namesIn(read(CrossesFile)));
    writeFileSync(join(root, CrossesFile), listText(read(CrossesFile), good.map((r) => r.file)));
    writeFileSync(join(root, NotYetFile), listText(read(NotYetFile), rows.filter((r) => !good.includes(r) && !cannot.has(r.file)).map((r) => r.file)));
    for (const r of rows.filter((x) => x.wrong.length)) console.log(say(r));
    console.log(`${good.length} of ${rows.length} plain files cross; ${CrossesFile} and ${NotYetFile} written`);
    return;
  }
  const rows = await held(given.length ? given : [...namesIn(read(CrossesFile))]), bad = rows.filter((r) => !fine(r));
  for (const r of given.length ? rows : bad) console.log(say(r));
  for (const f of given) if (!rows.some((r) => r.file === f)) { console.log(`${f}: not among the plain files (core/GameModules.props)`); process.exitCode = 1; }
  if (args.includes('--add')) {
    const good = rows.filter(fine).map((r) => r.file);
    writeFileSync(join(root, CrossesFile), listText(read(CrossesFile), [...namesIn(read(CrossesFile)), ...good]));
    writeFileSync(join(root, NotYetFile), listText(read(NotYetFile), [...namesIn(read(NotYetFile))].filter((f) => !good.includes(f))));
  }
  console.log(`${rows.length - bad.length} of ${rows.length} run in the browser; ${rows.filter((r) => r.asked).length} asked ${rows.reduce((n, r) => n + r.asked, 0)} questions, ${rows.reduce((n, r) => n + r.numbers, 0)} numbers`);
  if (bad.length) process.exitCode = 1;
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) await main();
