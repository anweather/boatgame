// One writer for each shader global (T56, D20): every Shader.SetGlobal* in our C# found with the global it writes (a name in quotes, or an id made by Shader.PropertyToID in the same file) and the class that writes it; a global with two writing classes is a fault, but for those already known (warnings until their own task).
export const knownShared = {
  _CloudsFromPass: 'CloudFeature and Sky, before T56',
  _CloudStepScale: 'CloudFeature and Sky, before T56',
  _FlashColor: 'Lightning and Sky, before T56',
};

const blank = (text) => text.replace(/\/\*[\s\S]*?\*\//g, '').replace(/\/\/.*$/gm, '');

export function writes(path, text) {
  const code = blank(text);
  const ids = new Map();
  for (const m of code.matchAll(/(\w+)\s*=\s*Shader\.PropertyToID\(\s*"(\w+)"\s*\)/g)) ids.set(m[1], m[2]);
  for (const m of code.matchAll(/\(\s*(\w+)\s*=\s*Shader\.PropertyToID\(\s*"(\w+)"\s*\)/g)) ids.set(m[1], m[2]);
  const declared = /[\s\S]*?\b(?:class|struct)\s+(\w+)/.exec(code)?.[1] ?? path.split('/').pop().replace(/\.cs$/, '');
  const found = [];
  for (const m of code.matchAll(/\b\w+\.SetGlobal(?:Float|Int|Integer|Vector|Color|Matrix|Texture|Buffer|ConstantBuffer|FloatArray|VectorArray|MatrixArray)\(\s*("(\w+)"|(\w+))/g)) {
    const name = m[2] ?? ids.get(m[3]) ?? null;
    if (name) found.push({ name, writer: declared, path });
  }
  return found;
}

export function writers(files) {
  const by = new Map();
  for (const [path, text] of files) for (const w of writes(path, text)) {
    if (!by.has(w.name)) by.set(w.name, new Map());
    by.get(w.name).set(w.writer, w.path);
  }
  return by;
}

export function findings(by, known = knownShared) {
  const errors = [], warnings = [];
  for (const [name, who] of [...by].sort()) {
    if (who.size < 2) continue;
    const said = `${name}: written by ${[...who.keys()].sort().join(' and ')} (${[...new Set(who.values())].sort().join(', ')}); one writer for each shader global (D20)`;
    (known[name] ? warnings : errors).push(said);
  }
  return { errors, warnings };
}
