// The game's command-line switches named once (R43): World/CommandLine.cs is the one file of the game that reads the command line, and its table names every switch with the module that owns it, what holds when it is not given and the issue of the experiment it came from. An error for a read of the command line anywhere else, for a switch the game's code reads (a string "-name" outside the tests) that the table does not list, for a listed one nothing reads, and for a row with no owner, no default or an owner the module map does not hold.
import { blanked } from './csharp.mjs';

export const ListFile = 'unity/Assets/Boat/Scripts/World/CommandLine.cs';

export const NotSwitches = new Map([
  ['-down', 'a view name\'s ending (Measure/CityAbove.cs)'],
  ['-village', 'cut from a yard\'s key (IslandMaker/City/Grounds/QuarterPieces.cs)'],
  ['-without', 'a picture name\'s ending (Measure/ViewList.cs, ViewTaker.cs)'],
  ['-outline', 'a picture name\'s ending (Measure/ViewList.cs)'],
  ['-film', 'a folder name\'s ending (Measure/ViewList.cs)'],
  ['-again', 'a picture name\'s ending (Measure/ViewTaker.cs)'],
  ['-nosea', 'a picture name\'s ending (Measure/ViewTaker.cs)'],
  ['-on-the-edge', 'a picture name\'s ending (Net/Runs/NetRestTest.cs)'],
]);

const reads = /\bGetCommandLineArgs\b|\bEnvironment\s*\.\s*CommandLine\b/g;
const switchString = /"(-{1,2}[a-z][a-z0-9]*(?:-[a-z0-9]+)*)"/g;

export const isTest = (path) => /\/Tests\//.test(path) || path.includes('/Editor/TestKit/');

export function readList(text) {
  const rows = [];
  for (const m of blanked(text).matchAll(/new\s*\(\s*"/g)) {
    const rest = text.slice(m.index);
    const args = rest.match(/^new\s*\(\s*((?:"(?:[^"\\]|\\.)*"\s*,?\s*)+)\)/);
    if (!args) continue;
    const parts = [...args[1].matchAll(/"((?:[^"\\]|\\.)*)"/g)].map((p) => p[1]);
    rows.push({ name: parts[0], owner: parts[1] ?? '', byDefault: parts[2] ?? '', issue: parts[3] ?? '', line: text.slice(0, m.index).split('\n').length });
  }
  return rows;
}

export function switchesRead(path, text) {
  const code = blanked(text);
  const found = [];
  for (const m of text.matchAll(switchString)) {
    if (code[m.index] !== '"') continue;
    if (NotSwitches.has(m[1])) continue;
    found.push({ name: m[1], line: text.slice(0, m.index).split('\n').length });
  }
  return found;
}

export function switchFindings(files, modules) {
  const errors = [];
  let readers = 0;
  const list = files.find(([p]) => p === ListFile);
  const rows = list ? readList(list[1]) : [];
  if (!list) errors.push(`${ListFile}: switch: the list of command-line switches is gone`);
  const listed = new Map();
  for (const r of rows) {
    if (listed.has(r.name)) errors.push(`${ListFile}:${r.line}: switch: ${r.name} listed twice`);
    listed.set(r.name, r);
    if (!r.owner || !r.byDefault) errors.push(`${ListFile}:${r.line}: switch: ${r.name} has no ${r.owner ? 'default' : 'owner'}`);
    else if (modules && !modules.has(r.owner)) errors.push(`${ListFile}:${r.line}: switch: ${r.name}'s owner ${r.owner} is no module of tools/work/modules.txt`);
  }
  const used = new Set();
  for (const [path, text] of files) {
    if (!path.endsWith('.cs') || path === ListFile) continue;
    const code = blanked(text);
    const direct = [...code.matchAll(reads)];
    if (direct.length) {
      readers++;
      for (const m of direct) errors.push(`${path}:${code.slice(0, m.index).split('\n').length}: switch: the command line read here; read it through CommandLine.Given or CommandLine.Has (${ListFile}, R43)`);
    }
    if (isTest(path)) continue;
    for (const s of switchesRead(path, text)) {
      used.add(s.name);
      if (!listed.has(s.name)) errors.push(`${path}:${s.line}: switch: ${s.name} is read and not in the list; add its row (its owner, its default, its experiment's issue) to ${ListFile}, R43`);
    }
  }
  for (const r of rows) if (!r.name.includes('<') && !used.has(r.name)) errors.push(`${ListFile}:${r.line}: switch: ${r.name} is listed and nothing reads it; take its row out`);
  return { errors, listed: rows.length, read: used.size, readers: readers + (list ? 1 : 0) };
}
