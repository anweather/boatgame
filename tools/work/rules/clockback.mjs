// The clock going back: opening an earlier save moves the world's time back while the scene stays, so whatever remembers a moment of it hangs until that moment comes again. A file of the game that keeps a moment (a field of doubles, or of whole ticks begun at long.MinValue, given a value worked out from the world's clock or from a clock it is handed) says how it lets go: by IRemembersTime and WentBack.Tells (World/GameDay.cs), or by a row in tools/work/clock-back.txt with the reason it needs none. The tools' measurers, the runs and the tests are left out, and so is a class's own arithmetic in its local names.
import { membersOf } from './inside.mjs';

export const ClockBackFile = 'tools/work/clock-back.txt';

const boat = 'unity/Assets/Boat/';
const mine = (p) => p.startsWith(boat) && p.endsWith('.cs') && !/\/(?:Tests|Editor|Runs)\/|\/Scripts\/Measure\/|\/World\/(?:GameClock|GameDay)\.cs$/.test(p);
const source = /GameClock\.World\b|\bWeatherNow\b|\bStorms\.Clock\(|\bTickNow\b|\bTickOf\(|\bTickAt\(/;
const handed = /\bdouble (now|clock|world|worldNow|second|when|stamp)\b(?=\s*[,)=])/g;
const holds = (row) => /\bdouble\b/.test(row) || /\blong\b[^;]*long\.MinValue/.test(row);

export function readRows(text) {
  const rows = new Map();
  for (const raw of text.split(/\r?\n/)) {
    const l = raw.trim();
    if (!l || l.startsWith('#')) continue;
    const [file, fields, ...why] = l.split(/\s+/);
    if (!file.endsWith('.cs') || !fields || !why.length) throw new Error(`${ClockBackFile}: a row is "<Folder/File.cs> <field,field> <reason>": ${l}`);
    if (rows.has(file)) throw new Error(`${ClockBackFile}: ${file} is listed twice`);
    rows.set(file, new Set(fields.split(',')));
  }
  return rows;
}

export function momentsKept(text) {
  if (!/\bdouble\b|long\.MinValue/.test(text)) return [];
  const { members, code } = membersOf(text), rows = code.split('\n');
  const said = (m) => rows.slice(m.line - 1, m.last).join('\n');
  const timed = new Set([...code.matchAll(handed)].map((m) => m[1]));
  const isTimed = (e) => source.test(e) || [...e.matchAll(/(?<![.\w])[A-Za-z_]\w*/g)].some((w) => timed.has(w[0]));
  for (let more = true; more;) {
    const was = timed.size;
    for (const m of code.matchAll(/\b(?:var|double|long) (\w+) = ([^;]*);/g)) if (isTimed(m[2])) timed.add(m[1]);
    more = timed.size > was;
  }
  const found = [];
  for (const m of members) {
    const row = said(m);
    if (m.method || !m.name || /\bconst\b/.test(row) || !holds(row) || /\b(?:Func|Action)\s*</.test(row)) continue;
    const name = `(?<![\\w])${m.name}`;
    const given = [...code.matchAll(new RegExp(`${name}(?:\\[[^\\]]*\\])*\\s*\\+?=(?![=>])([^;]*);|${name}\\.(?:Add|Enqueue|Push|TryAdd)\\(([^;]*)\\);`, 'g'))].map((a) => a[1] ?? a[2]);
    for (const a of code.matchAll(/\(([^()=;]*,[^()=;]*)\) = \(([^;]*)\);/g)) if (new RegExp(`${name}\\b`).test(a[1])) given.push(a[2]);
    if (given.some(isTimed)) found.push({ name: m.name, line: m.line });
  }
  return found;
}

export function clockBackFindings(files, text) {
  const rows = readRows(text), errors = [], here = new Set();
  let told = 0, listed = 0;
  for (const [path, code] of files) {
    if (!mine(path)) continue;
    const short = path.slice(boat.length).replace(/^Scripts\//, ''), row = rows.get(short);
    here.add(short);
    const kept = momentsKept(code), takes = /\bIRemembersTime\b/.test(code);
    if (takes && /\bIRemembersTime\b(?=\s*(?:\n|\{|,))/.test(code) && !/\bWentBack\.Tells\(/.test(code)) errors.push(`${path}: clock back: it is an IRemembersTime and never says so to WentBack.Tells: the clock cannot tell it`);
    if (takes) told++;
    const names = new Set(kept.map((k) => k.name));
    if (row) {
      listed++;
      for (const n of row) if (!names.has(n)) errors.push(`${ClockBackFile}: clock back: ${short} keeps no moment named ${n}: take it out`);
    }
    if (takes) continue;
    for (const k of kept) if (!row?.has(k.name)) errors.push(`${path}:${k.line}: clock back: ${k.name} remembers a moment of the world's clock, which goes back when an earlier save is opened: be an IRemembersTime, say WentBack.Tells(this) once and let go of it in ClockWentBack (World/GameDay.cs), or say in ${ClockBackFile} why it needs none`);
  }
  for (const f of rows.keys()) if (!here.has(f)) errors.push(`${ClockBackFile}: clock back: ${f} is listed and not there: take its row out`);
  return { errors, told, listed };
}
