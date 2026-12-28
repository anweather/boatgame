// The game's sealed assemblies (T111, the user: "build and test independently"): a folder with an assembly definition named in Sealed holds a part of the game the rest of the game may not name but from the folders the row allows (the city's own code, which lays it through its scene's part, and for the city's scene the scene builder and its tests, the scene's part: T114; the measurers and the two-player runs, which name everything and nothing names, R23; the network, which only they, the Editor and its tests may name, the game reaching it through its faces, R23), so a change inside it cannot break a file outside; the compiler already stops the assembly naming the game, and this stops the game naming it. Every type a sealed folder defines, named by a game file under unity/Assets/Boat outside the row's own and allowed folders, is an error. And every cut assembly (R17: a row of tools/work/modules.txt whose folder holds its .asmdef) is held to its row: its .asmdef references no more than the row lets it (no package it does not list: no Netcode outside Net), it references Boat.Analyzers, and every file of it lies in its folder and no other file does (an upward crossing is the compiler's to refuse: the scanner reads some names as types that are not, CityPaving's constant PathStep). And each assembly of the spell chemistry's piece (packages/com.anweather.chemistry-core, D41) has its row in tools/work/modules.txt, with no folder of the game's, and references no more than the row lets it (I25).
import { typesDefined, namedTypes } from '../../lib/picked.mjs';
import { readMap, boat } from './modules.mjs';
import { readPlan, planReport } from './assembly-plan.mjs';

const Measurers = ['unity/Assets/Boat/Scripts/Measure/', 'unity/Assets/Boat/Scripts/Net/Runs/'];

export const Sealed = [
  { assembly: 'Boat.CityLook', folder: 'unity/Assets/Boat/Scripts/City/Look/', allowed: ['unity/Assets/Boat/Scripts/City/', ...Measurers] },
  { assembly: 'Boat.CityScene', folder: 'unity/Assets/Boat/Scripts/City/Scene/', allowed: ['unity/Assets/Boat/Scripts/City/', 'unity/Assets/Boat/Editor/', ...Measurers] },
  { assembly: 'Boat.CityFaces', folder: 'unity/Assets/Boat/Scripts/City/Faces/', allowed: ['unity/Assets/Boat/Scripts/City/', ...Measurers] },
  { assembly: 'Boat.Net', folder: 'unity/Assets/Boat/Scripts/Net/', allowed: ['unity/Assets/Boat/Editor/', ...Measurers], how: "the session's face (Faces/Peers) or another machine's player's (Play/IMate)" },
];

export function sealedFindings(files, sealed = Sealed, only = null) {
  const errors = [];
  let types = 0;
  for (const row of sealed) {
    const where = new Map();
    for (const [path, text] of files) {
      if (!path.startsWith(row.folder) || !path.endsWith('.cs')) continue;
      for (const t of typesDefined(text)) {
        if (!where.has(t)) where.set(t, new Set());
        where.get(t).add(path);
        types++;
      }
    }
    for (const [path, text] of files) {
      if ((only && !only.has(path)) || !path.endsWith('.cs') || !path.startsWith('unity/Assets/Boat/') || path.startsWith(row.folder) || row.allowed.some((a) => path.startsWith(a))) continue;
      const named = namedTypes(text, where, path);
      if (named.size === 0) continue;
      const names = [...where].filter(([, at]) => [...at].some((f) => named.has(f))).map(([t]) => t).filter((t) => new RegExp(`\\b${t}\\b`).test(text));
      const line = text.split('\n').findIndex((l) => names.some((t) => new RegExp(`\\b${t}\\b`).test(l))) + 1;
      errors.push(`${path}:${line}: assembly: names ${names.join(', ')} of ${row.assembly} (${row.folder}), which only ${row.allowed.join(', ')} may name (T111): reach it through ${row.how ?? "the city's scene part"}, or ask the curator`);
    }
  }
  return { errors, types };
}

export const Analyzers = 'Boat.Analyzers';

export function cutFindings(files, asmdefs, mapText) {
  const map = readMap(mapText);
  const plan = readPlan(mapText, map);
  const report = planReport(new Map([...files].filter(([p]) => p.endsWith('.cs'))), map, plan, false);
  const errors = [];
  const cut = [];
  for (const a of plan.assemblies) {
    if (!a.home) continue;
    const at = `${boat}${a.home}${a.name}.asmdef`;
    const text = asmdefs.get(at);
    if (text === undefined) continue;
    cut.push(a.name);
    let def;
    try { def = JSON.parse(text); } catch { errors.push(`${at}: assembly: not JSON`); continue; }
    if (def.name !== a.name) errors.push(`${at}: assembly: named ${def.name}, its row in tools/work/modules.txt says ${a.name}`);
    const may = plan.refs.get(a.name);
    const refs = def.references ?? [];
    const beyond = refs.filter((r) => r !== Analyzers && !may.has(r));
    if (beyond.length) errors.push(`${at}: assembly: references ${beyond.join(', ')}, beyond what its row in tools/work/modules.txt lets it (${[...may].join(', ') || 'nothing'}; a package only where its row lists it, R17: no Netcode outside Net)`);
    if (!refs.includes(Analyzers)) errors.push(`${at}: assembly: does not reference ${Analyzers}, so the game's analyzers do not check it (R17)`);
    const row = report.rows.get(a.name);
    for (const f of row.moveIn) errors.push(`${boat}${f}: assembly: of ${a.name} by tools/work/modules.txt but outside its folder ${a.home}: move it in (git mv with its .meta)`);
    for (const f of row.swallowed) errors.push(`${boat}${f.split(' ')[0]}: assembly: inside ${a.name}'s folder ${a.home} but of ${f.split(' ')[1].slice(1, -1)}: move it out, or give its folder an .asmref`);
  }
  return { errors, cut };
}

export function pieceFindings(asmdefs, mapText) {
  const plan = readPlan(mapText, readMap(mapText));
  const errors = [];
  const named = [];
  for (const [at, text] of asmdefs) {
    let def;
    try { def = JSON.parse(text); } catch { errors.push(`${at}: assembly: not JSON`); continue; }
    named.push(def.name);
    const row = plan.assemblies.find((a) => a.name === def.name);
    if (!row) { errors.push(`${at}: assembly: ${def.name} has no row in tools/work/modules.txt: give the piece's assembly its row (I25)`); continue; }
    if (row.home) errors.push(`${at}: assembly: ${def.name}'s row in tools/work/modules.txt names a folder under the game, ${row.home}; the piece's is -`);
    const may = plan.refs.get(def.name);
    const beyond = (def.references ?? []).filter((r) => !may.has(r));
    if (beyond.length) errors.push(`${at}: assembly: references ${beyond.join(', ')}, beyond what its row in tools/work/modules.txt lets it (${[...may].join(', ') || 'nothing'})`);
  }
  return { errors, named };
}
