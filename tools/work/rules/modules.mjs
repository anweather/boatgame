// The module map (R01, D22; tools/work/modules.txt): which module each file under unity/Assets/Boat/ is in and which others it may use, the references between modules found in the C# (a type defined in one file named in another) and the shaders (an include, a shader global read against the C# that writes it, a shader loaded by name), and the reaches the map does not allow, held against tools/work/modules-known.txt so their count may only fall.
import { blanked, once } from './csharp.mjs';
import { writes } from './globals.mjs';

export const boat = 'unity/Assets/Boat/';

export function readMap(text) {
  const rows = [], uses = new Map(), order = [];
  for (const raw of text.split(/\r?\n/)) {
    const l = raw.trim();
    if (!l || l.startsWith('#')) continue;
    const words = l.split(/\s+/);
    if (words[0] === 'module') {
      const [, name, ...rest] = words;
      if (uses.has(name)) throw new Error(`tools/work/modules.txt: module ${name} named twice`);
      uses.set(name, new Set(rest.filter((w) => w !== 'uses')));
      order.push(name);
      continue;
    }
    if (words[0] === 'assembly' || words[0] === 'place') continue;
    if (words.length !== 2) throw new Error(`tools/work/modules.txt: a row is a path and a module: ${l}`);
    rows.push({ at: words[0], module: words[1] });
  }
  for (const r of rows) if (!uses.has(r.module)) throw new Error(`tools/work/modules.txt: no such module ${r.module} (${r.at})`);
  for (const [m, set] of uses) for (const u of set) if (u !== '*' && !uses.has(u)) throw new Error(`tools/work/modules.txt: ${m} uses no such module ${u}`);
  return { rows, uses, order };
}

const pattern = (at) => new RegExp('^' + at.split('').map((c) => (c === '*' ? '[^/]*' : c.replace(/[.+?^${}()|[\]\\]/g, '\\$&'))).join('') + (at.endsWith('/') || at.endsWith('*') ? '' : '$'));

export function moduleOf(path, map) {
  map.homes ??= new Map();
  if (!map.homes.has(path)) map.homes.set(path, homeIn(path, map));
  return map.homes.get(path);
}

function homeIn(path, map) {
  if (!path.startsWith(boat)) return null;
  const inner = path.slice(boat.length).replace(/\.meta$/, '');
  let best = null;
  for (const r of map.rows) {
    r.re ??= pattern(r.at);
    if (r.re.test(inner) && (!best || r.at.length > best.at.length)) best = r;
  }
  return best ? best.module : '';
}

export const allowed = (map, from, to) => from === to || map.uses.get(from)?.has(to) || map.uses.get(from)?.has('*');

const keywords = new Set('new return is as case typeof nameof else throw in out ref await yield using default sizeof stackalloc when not and or'.split(' '));

function outermost(code) {
  let depth = 0, out = '';
  for (const ch of code) {
    if (ch === '{') depth++;
    if (depth === 0 || ch === '\n') out += ch;
    else out += ' ';
    if (ch === '}') depth = Math.max(0, depth - 1);
  }
  return out;
}

const typesOf = { true: once((text) => typesOfCode(blanked(text))), false: once((text) => typesOfCode(outermost(blanked(text)))) };

export const typesIn = (text, nested = false) => typesOf[Boolean(nested)](text);

function typesOfCode(code) {
  const names = new Set();
  for (const m of code.matchAll(/\b(?:class|struct|interface|enum|record)\s+([A-Za-z_]\w*)/g)) names.add(m[1]);
  for (const m of code.matchAll(/\bdelegate\s+[\w<>\[\],.?\s]+?\s+([A-Za-z_]\w*)\s*[<(]/g)) names.add(m[1]);
  return names;
}

export const withoutEnumBodies = once((code) => code.replace(/\benum\s+\w+[^{;]*\{[^}]*\}/g, (s) => s.replace(/[^\n]/g, ' ')));

export const membersIn = once((code) => {
  const names = new Set();
  for (const m of code.matchAll(/([\w>\])?]+)\s+([A-Z]\w*)\s*(?=[;={(]|=>)/g)) if (!keywords.has(m[1])) names.add(m[2]);
  for (const m of code.matchAll(/\bconst\s+[\w.]+\s+([^;{}]*);/g)) for (const n of m[1].matchAll(/(?:^|,)\s*([A-Z]\w*)\s*=(?!=)/g)) names.add(n[1]);
  return names;
});

export function strictUse(code, at, name) {
  const before = code.slice(Math.max(0, at - 12), at);
  const after = code.slice(at + name.length, at + name.length + 40);
  if (/(?:\bnew|\btypeof\s*\(|\bis|\bas|\bnameof\s*\(|<|\[)\s*$/.test(before)) return true;
  if (/^\s*(?:\[\])?\??\s+[a-z_@]\w*/.test(after)) return true;
  if (/^\s*[>,]/.test(after) && /<[\w\s,]*$/.test(before)) return true;
  if (/^\s*\.\s*(?:Instance|Mine)\b/.test(after)) return true;
  return false;
}

export function indexTypes(files) {
  const where = new Map();
  for (const [path, text] of files) {
    if (!path.endsWith('.cs')) continue;
    for (const n of typesIn(text)) {
      if (!where.has(n)) where.set(n, new Set());
      where.get(n).add(path);
    }
  }
  return where;
}

export function csharpReferences(files, map, where = indexTypes(files)) {
  const refs = [], ambiguous = new Map();
  let shadowed = 0;
  for (const [path, text] of files) {
    if (!path.endsWith('.cs')) continue;
    const from = moduleOf(path, map);
    const code = withoutEnumBodies(blanked(text));
    const own = typesIn(text, true);
    const members = membersIn(code);
    const lineStarts = [0];
    for (let i = 0; i < code.length; i++) if (code[i] === '\n') lineStarts.push(i + 1);
    const lineAt = (i) => { let lo = 0, hi = lineStarts.length - 1; while (lo < hi) { const mid = (lo + hi + 1) >> 1; if (lineStarts[mid] <= i) lo = mid; else hi = mid - 1; } return lo + 1; };
    for (const m of code.matchAll(/(?<![\w.@])[A-Za-z_]\w*/g)) {
      const name = m[0];
      const defs = where.get(name);
      if (!defs || own.has(name)) continue;
      const mods = new Set([...defs].map((d) => moduleOf(d, map)));
      if (mods.has(from)) continue;
      if (mods.size > 1) { ambiguous.set(name, mods); continue; }
      if (members.has(name) && !strictUse(code, m.index, name)) { shadowed++; continue; }
      const to = [...mods][0];
      refs.push({ from, to, path, line: lineAt(m.index), kind: 'type', target: name, defined: [...defs][0] });
    }
  }
  return { refs, ambiguous, shadowed };
}

const shaderKinds = ['.shader', '.hlsl', '.compute', '.cginc'];
const isShader = (p) => shaderKinds.some((k) => p.endsWith(k));
const shaderCode = (text) => text.replace(/\/\*[\s\S]*?\*\//g, (s) => s.replace(/[^\n]/g, ' ')).replace(/\/\/.*$/gm, '');

export function shaderReferences(files, map) {
  const refs = [];
  const byBase = new Map(), byName = new Map(), globals = new Map();
  for (const [path, text] of files) {
    if (isShader(path)) byBase.set(path.split('/').pop(), path);
    const named = /^\s*Shader\s+"([^"]+)"/m.exec(text);
    if (path.endsWith('.shader') && named) byName.set(named[1], path);
  }
  for (const [path, text] of files) {
    if (!path.endsWith('.cs') || !path.startsWith(boat + 'Scripts/') || /\/Tests\//.test(path.slice((boat + 'Scripts/').length))) continue;
    for (const w of writes(path, text)) {
      if (!w.name) continue;
      if (!globals.has(w.name)) globals.set(w.name, new Map());
      globals.get(w.name).set(path, w.writer);
    }
  }
  for (const [path, text] of files) {
    const from = moduleOf(path, map);
    if (isShader(path)) {
      const code = shaderCode(text);
      const rows = code.split('\n');
      const seen = new Set();
      rows.forEach((row, i) => {
        const inc = /#include\s+"([^"]+)"/.exec(row);
        if (inc) {
          const target = byBase.get(inc[1].split('/').pop());
          if (target) refs.push({ from, to: moduleOf(target, map), path, line: i + 1, kind: 'include', target: target.split('/').pop(), defined: target });
        }
        for (const m of row.matchAll(/\b_[A-Za-z]\w*/g)) {
          if (seen.has(m[0]) || !globals.has(m[0])) continue;
          seen.add(m[0]);
          for (const [writer] of globals.get(m[0])) refs.push({ from, to: moduleOf(writer, map), path, line: i + 1, kind: 'global', target: m[0], defined: writer });
        }
      });
    } else if (path.endsWith('.cs')) {
      text.split('\n').forEach((row, i) => {
        for (const m of row.matchAll(/Shader\.Find\(\s*"([^"]+)"/g)) {
          const target = byName.get(m[1]);
          if (target) refs.push({ from, to: moduleOf(target, map), path, line: i + 1, kind: 'shader', target: target.split('/').pop(), defined: target });
        }
      });
    }
  }
  return { refs, globals };
}

export function references(files, map) {
  const cs = csharpReferences(files, map);
  const sh = shaderReferences(files, map);
  const refs = [...cs.refs, ...sh.refs].filter((r) => r.from !== r.to && r.from !== '' && r.to !== '');
  return { refs, ambiguous: cs.ambiguous, shadowed: cs.shadowed, globals: sh.globals, unmapped: [...new Set([...files.keys()].filter((p) => moduleOf(p, map) === ''))] };
}

export const reachKey = (r) => `${r.path.slice(boat.length)} ${r.kind}:${r.target}`;

export function reaches(refs, map) {
  const by = new Map();
  for (const r of refs) {
    if (allowed(map, r.from, r.to)) continue;
    const k = reachKey(r);
    if (!by.has(k)) by.set(k, { ...r, key: k, uses: 0, lines: [] });
    const e = by.get(k);
    e.uses++;
    e.lines.push(r.line);
  }
  return by;
}

export function readKnown(text) {
  const known = new Map();
  for (const raw of text.split(/\r?\n/)) {
    const l = raw.trim();
    if (!l || l.startsWith('#')) continue;
    const words = l.split(/\s+/);
    const uses = Number(words[2]);
    if (!Number.isInteger(uses) || uses < 1) throw new Error(`tools/work/modules-known.txt: a line is a file, what it reaches and its uses: ${l}`);
    known.set(words.slice(0, 2).join(' '), uses);
  }
  return known;
}

export function reachFindings(files, mapText, knownText) {
  const map = readMap(mapText);
  const { refs, unmapped } = references(files, map);
  const now = reaches(refs, map);
  const known = readKnown(knownText);
  const errors = [], notes = [];
  let old = 0;
  for (const [k, r] of now) {
    if (!known.has(k)) {
      errors.push(`${r.path}:${r.lines[0]}: module: ${r.from} reaches ${r.to} (${r.kind} ${r.target}), which tools/work/modules.txt does not let ${r.from} use (D22); go through a face ${r.from} may use, or ask the curator to change the map`);
      continue;
    }
    old++;
    const was = known.get(k);
    if (r.uses > was) errors.push(`${r.path}:${r.lines[0]}: module: ${r.from} reaches ${r.to} (${r.kind} ${r.target}) ${r.uses} times, over the ${was} tools/work/modules-known.txt holds (D22): a known reach may not grow; go through a face ${r.from} may use, or ask the curator to change the map`);
    else if (r.uses < was) notes.push(`${k}: ${r.uses} uses, ${was} listed in tools/work/modules-known.txt (the curator lowers it)`);
  }
  const gone = [...known.keys()].filter((k) => !now.has(k));
  return { errors, notes, old, listed: known.size, gone, unmapped };
}

export function cycles(edges, names) {
  const index = new Map(), low = new Map(), on = new Set(), stack = [], out = [];
  let i = 0;
  const visit = (v) => {
    index.set(v, i); low.set(v, i); i++; stack.push(v); on.add(v);
    for (const w of edges.get(v) ?? []) {
      if (!index.has(w)) { visit(w); low.set(v, Math.min(low.get(v), low.get(w))); }
      else if (on.has(w)) low.set(v, Math.min(low.get(v), index.get(w)));
    }
    if (low.get(v) === index.get(v)) {
      const part = [];
      let w;
      do { w = stack.pop(); on.delete(w); part.push(w); } while (w !== v);
      if (part.length > 1) out.push(part.sort());
    }
  };
  for (const n of names) if (!index.has(n)) visit(n);
  return out;
}
