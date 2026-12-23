// One writer for each shader global (T56, D20): every Shader.SetGlobal* in our C# found with the global it writes (a name in quotes, or an id made by Shader.PropertyToID in the same file) and the class that writes it; a global with two writing classes is a fault, but for those already known (warnings until their own task).
export const knownShared = {
  _CloudsFromPass: 'CloudFeature and Sky, before T56',
  _CloudStepScale: 'CloudFeature and Sky, before T56',
  _FlashColor: 'Lightning and Sky, before T56',
  _TestGroundPlace: 'CapTownLaid and TownLaid, never both in one run, until the town in the caps is laid as every other town is',
  _TestGroundTrodden: 'as _TestGroundPlace',
  _TestGroundWet: 'as _TestGroundPlace',
};

const blank = (text) => text.replace(/\/\*[\s\S]*?\*\//g, '').replace(/\/\/.*$/gm, '');

function argsOf(code, from) {
  const out = [];
  let depth = 0, start = from;
  for (let i = from; i < code.length; i++) {
    const ch = code[i];
    if (ch === '(' || ch === '[' || ch === '{') depth++;
    else if (ch === ')' || ch === ']' || ch === '}') {
      if (depth === 0) { out.push(code.slice(start, i).trim()); return out; }
      depth--;
    } else if (ch === ',' && depth === 0) { out.push(code.slice(start, i).trim()); start = i + 1; }
  }
  return out;
}

function named(arg, ids, arrays) {
  const quoted = /^"(\w+)"$/.exec(arg);
  if (quoted) return [quoted[1]];
  const id = /^(\w+)$/.exec(arg);
  if (id) return ids.has(id[1]) ? [ids.get(id[1])] : null;
  const either = /^[^?]+\?\s*(\w+|"\w+")\s*:\s*(\w+|"\w+")$/.exec(arg);
  if (either) {
    const one = named(either[1], ids, arrays), two = named(either[2], ids, arrays);
    return one && two ? [...one, ...two] : null;
  }
  const item = /^(\w+)\s*\[[^\]]*\]$/.exec(arg);
  if (item) return arrays.get(item[1]) ?? null;
  return null;
}

function forwarded(code, at, arg, ids, arrays) {
  if (!/^\w+$/.test(arg)) return null;
  const heads = [...code.slice(0, at).matchAll(new RegExp(`\\b(\\w+)\\s*\\(\\s*int\\s+${arg}\\s*[,)]`, 'g'))];
  const method = heads.at(-1)?.[1];
  if (!method) return null;
  const names = [];
  for (const call of code.matchAll(new RegExp(`\\b${method}\\s*\\(`, 'g'))) {
    if (heads.at(-1).index <= call.index && call.index < heads.at(-1).index + heads.at(-1)[0].length) continue;
    const first = argsOf(code, call.index + call[0].length)[0];
    const n = first === undefined ? null : named(first, ids, arrays);
    if (!n) return null;
    names.push(...n);
  }
  return names.length ? names : null;
}

export function writes(path, text) {
  const code = blank(text);
  const ids = new Map(), arrays = new Map();
  for (const m of code.matchAll(/(\w+)\s*=\s*Shader\.PropertyToID\(\s*"(\w+)"\s*\)/g)) ids.set(m[1], m[2]);
  for (const m of code.matchAll(/\(\s*(\w+)\s*=\s*Shader\.PropertyToID\(\s*"(\w+)"\s*\)/g)) ids.set(m[1], m[2]);
  for (const m of code.matchAll(/(\w+)\s*=\s*(?:new\s+int\s*\[\s*\]\s*)?\{([^{}]*Shader\.PropertyToID[^{}]*)\}/g)) arrays.set(m[1], [...m[2].matchAll(/PropertyToID\(\s*"(\w+)"\s*\)/g)].map((x) => x[1]));
  const declared = /[\s\S]*?\b(?:class|struct)\s+(\w+)/.exec(code)?.[1] ?? path.split('/').pop().replace(/\.cs$/, '');
  const found = [];
  for (const m of code.matchAll(/\b\w+\.SetGlobal(Float|Int|Integer|Vector|Color|Matrix|Texture|TextureAfterPass|Buffer|ConstantBuffer|FloatArray|VectorArray|MatrixArray)\s*\(/g)) {
    const args = argsOf(code, m.index + m[0].length);
    const arg = m[1] === 'TextureAfterPass' ? args[1] : args[0];
    const line = code.slice(0, m.index).split('\n').length;
    const names = arg === undefined ? null : named(arg, ids, arrays) ?? forwarded(code, m.index, arg, ids, arrays);
    if (names) for (const name of names) found.push({ name, writer: declared, path });
    else found.push({ name: null, writer: declared, path, line, arg: arg ?? '' });
  }
  return found;
}

export function writers(files) {
  const by = new Map();
  for (const [path, text] of files) for (const w of writes(path, text)) {
    if (w.name === null) {
      if (!by.has(null)) by.set(null, []);
      by.get(null).push(`${w.path}:${w.line} (${w.writer}) writes ${w.arg}`);
      continue;
    }
    if (!by.has(w.name)) by.set(w.name, new Map());
    by.get(w.name).set(w.writer, w.path);
  }
  return by;
}

export function list(by) {
  return [...by].filter(([n]) => n !== null).sort(([a], [b]) => a.localeCompare(b)).map(([name, who]) => `${name}: ${[...who].map(([w, p]) => `${w} (${p})`).join(', ')}`);
}

export function findings(by, known = knownShared) {
  const errors = [], warnings = [];
  for (const said of by.get(null) ?? []) errors.push(`a shader global the lint cannot name: ${said}; name it with a string or a Shader.PropertyToID id in the same file (D20)`);
  for (const [name, who] of [...by].filter(([n]) => n !== null).sort()) {
    if (who.size < 2) continue;
    const said = `${name}: written by ${[...who.keys()].sort().join(' and ')} (${[...new Set(who.values())].sort().join(', ')}); one writer for each shader global (D20)`;
    (known[name] ? warnings : errors).push(said);
  }
  return { errors, warnings };
}
