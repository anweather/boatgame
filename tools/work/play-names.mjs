#!/usr/bin/env node
// The measures' names (T149, T150): every game type the C# that tools/measure runs in the Editor names, and every member it names through a game type's name (Boat.Gear, or h.Boat.Gear through a property named for its type), is declared in the game's code, and every field, property and method it reaches by its name in quotes (typeof(Boat).GetField("paced")) is declared as that very kind, since a field made a property gives null there and the tool falls over in the middle; prints each that is not, or "measure names: all there".
import { readdirSync, readFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '../..');
const gameRoot = path.join(root, 'unity/Assets');
const measureRoot = path.join(root, 'tools/measure');

const outside = new Set([
  'UnityEngine', 'UnityEditor', 'UnityEditorInternal', 'System', 'Unity', 'TMPro', 'NUnit', 'Mathf', 'Vector2', 'Vector3', 'Vector4', 'Quaternion', 'Color', 'Time',
  'Debug', 'Object', 'GameObject', 'Transform', 'Camera', 'Physics', 'Application', 'Screen', 'Math', 'String', 'Array', 'Enumerable', 'Linq',
  'List', 'Dictionary', 'HashSet', 'StringBuilder', 'Func', 'Action', 'Convert', 'Environment', 'Path', 'File', 'Directory', 'DateTime',
  'TimeSpan', 'Stopwatch', 'CultureInfo', 'Type', 'GC', 'Random', 'Rigidbody', 'Collider', 'Renderer', 'Material', 'Shader', 'Texture2D',
  'RenderTexture', 'Light', 'MonoBehaviour', 'Component', 'Behaviour', 'Resources', 'LayerMask', 'Input', 'Cursor', 'EditorApplication',
  'SceneManager', 'AppDomain', 'Exception', 'Tuple', 'KeyValuePair', 'Task', 'JSON', 'Date', 'Number', 'Promise', 'Set', 'Map', 'Error',
  'RegExp', 'Buffer', 'Infinity', 'NaN', 'ObjC',
]);

const everyObject = ['ToString', 'Equals', 'GetHashCode', 'GetType'];
const unityBases = {
  Object: ['name', 'hideFlags', 'GetInstanceID'],
  ScriptableObject: [],
  Component: ['transform', 'gameObject', 'tag', 'CompareTag', 'GetComponent', 'GetComponents', 'GetComponentInChildren', 'GetComponentsInChildren',
    'GetComponentInParent', 'GetComponentsInParent', 'TryGetComponent', 'SendMessage', 'BroadcastMessage'],
  Behaviour: ['enabled', 'isActiveAndEnabled'],
  MonoBehaviour: ['StartCoroutine', 'StopCoroutine', 'StopAllCoroutines', 'Invoke', 'InvokeRepeating', 'CancelInvoke', 'IsInvoking', 'useGUILayout', 'destroyCancellationToken'],
  NetworkBehaviour: ['IsServer', 'IsClient', 'IsHost', 'IsOwner', 'IsOwnedByServer', 'IsSpawned', 'IsLocalPlayer', 'NetworkObject', 'NetworkObjectId',
    'NetworkManager', 'OwnerClientId'],
};
const unityChain = { ScriptableObject: 'Object', Component: 'Object', Behaviour: 'Component', MonoBehaviour: 'Behaviour', NetworkBehaviour: 'MonoBehaviour' };
const unityMembers = (base) => {
  const out = new Set(everyObject);
  for (let b = base; b; b = unityChain[b]) for (const m of unityBases[b]) out.add(m);
  return out;
};

const csFiles = (dir) => readdirSync(dir, { withFileTypes: true, recursive: true })
  .filter((e) => e.isFile() && e.name.endsWith('.cs'))
  .map((e) => path.join(e.parentPath ?? e.path, e.name));

const stripComments = (code) => code.replace(/\/\*[\s\S]*?\*\//g, ' ').replace(/(^|[^:"])\/\/.*$/gm, '$1');

const notTypes = new Set(['return', 'new', 'else', 'case', 'throw', 'await', 'yield', 'goto', 'in', 'out', 'ref', 'is', 'as', 'using', 'var']);

export function gameTypes(texts) {
  const types = new Map();
  const nested = new Set();
  const typed = new Map();
  for (const text of texts) {
    const code = stripComments(text);
    for (const m of code.matchAll(/\b([A-Za-z_][\w.]*(?:<[^;{}()]*?>)?(?:\[\])?\??)\s+([A-Z]\w*)\s*(?:\{|=>|;|=(?!=))/g)) {
      if (notTypes.has(m[1])) continue;
      const seen = typed.get(m[2]) ?? new Set();
      seen.add(m[1].replace(/<.*$/, '').split('.').pop());
      typed.set(m[2], seen);
    }
    for (const m of code.matchAll(/^([ \t]*)(?:[\w ]*?\b)?(?:class|struct|enum|interface|record)\s+(\w+)(?:\s*<[^>{]*>)?(?:\s*\([^)]*\))?(?:\s*:\s*([\w<>.,\s]+?))?\s*(?:where\b|\{|;|$)/gm)) {
      if (m[1]) { nested.add(m[2]); continue; }
      const t = types.get(m[2]) ?? { texts: [], bases: new Set() };
      t.texts.push(code);
      for (const b of (m[3] ?? '').split(',')) { const name = b.trim().replace(/<.*$/, '').split('.').pop(); if (name) t.bases.add(name); }
      types.set(m[2], t);
    }
    for (const m of code.matchAll(/\bdelegate\s+[\w<>[\],.?\s]+?\s+(\w+)\s*\(/g)) nested.add(m[1]);
  }
  for (const t of types.values()) {
    t.names = new Set();
    for (const text of t.texts) for (const m of text.matchAll(/(?<![.\w])([A-Za-z_]\w*)/g)) t.names.add(m[1]);
  }
  return { types, nested, typed };
}

export function namedForItsType({ typed }, name) {
  const seen = typed?.get(name);
  return !seen || seen.has(name);
}

export function declares({ types }, type, member, seen = new Set()) {
  if (seen.has(type)) return false;
  seen.add(type);
  const t = types.get(type);
  if (t.names.has(member) || everyObject.includes(member)) return true;
  for (const b of t.bases) {
    if (types.has(b)) { if (declares({ types }, b, member, seen)) return true; }
    else if (b in unityBases) { if (unityMembers(b).has(member)) return true; }
    else if (!/^I[A-Z]/.test(b)) return true;
  }
  return false;
}

export function strings(text) {
  const out = [];
  for (const m of text.matchAll(/`((?:[^`\\]|\\.)*)`|'((?:[^'\\\n]|\\.)*)'|"((?:[^"\\\n]|\\.)*)"/g)) {
    const s = m[1] !== undefined ? m[1].replace(/\$\{[^}]*\}/g, ' ') : (m[2] ?? m[3]);
    if (s.includes(';')) out.push(s);
  }
  return out;
}

const python = /^\s*(?:from\s+\S+\s+)?import\s+\w/m;

export const locals = (csharp) => new Set([...csharp.matchAll(/\bvar\s+(?:\(([^)]*)\)|(\w+))/g)]
  .flatMap((m) => (m[1] ?? m[2]).split(',').map((n) => n.trim().split(/\s+/).pop())));

export function unknownNames(file, csharp, game, own = locals(csharp)) {
  const found = new Set();
  const code = csharp.replace(/@?"(?:[^"\\\n]|\\.)*"/g, '""');
  const known = (name) => game.types.has(name) || game.nested.has(name) || outside.has(name) || own.has(name);
  for (const m of code.matchAll(/(?<![.\w])([A-Z]\w*)(?=\s*\.\s*[A-Za-z_])|\bnew\s+([A-Z]\w*)\s*[({]|\btypeof\(\s*([A-Z]\w*)|<\s*([A-Z]\w*)\s*>|\bis\s+([A-Z]\w*)\b|\bas\s+([A-Z]\w*)\b/g)) {
    const name = m.slice(1).find(Boolean);
    if (!known(name)) found.add(`${file}: the type ${name}`);
  }
  for (const m of code.matchAll(/(?<![\w])([A-Z]\w*)\s*\.\s*([A-Za-z_]\w*)/g)) {
    const throughAProperty = /\.\s*$/.test(code.slice(0, m.index));
    if (throughAProperty && !namedForItsType(game, m[1])) continue;
    if (game.types.has(m[1]) && !own.has(m[1]) && !game.nested.has(m[1]) && !declares(game, m[1], m[2])) found.add(`${file}: ${m[1]}.${m[2]}`);
  }
  return [...found];
}

const declaredAs = {
  Field: (name) => new RegExp(`^(?: {4}|\\t)(?![\\s}])(?:(?!=>)[^(){}])*?\\b${name}\\b\\s*(?:;|,|=(?![>=]))`, 'm'),
  Property: (name) => new RegExp(`^(?: {4}|\\t)(?![\\s}])[^(){};=]*?\\b${name}\\b\\s*(?:\\{|=>)`, 'm'),
  Method: (name) => new RegExp(`^(?: {4}|\\t)(?![\\s}])[^{};=]*?\\b${name}\\s*(?:<[^>]*>)?\\(`, 'm'),
};

export function unknownQuoted(file, csharp, game) {
  const found = new Set();
  const held = new Map([...csharp.matchAll(/\bvar\s+(\w+)\s*=\s*typeof\((\w+)\)\s*;/g)].map((m) => [m[1], m[2]]));
  for (const m of csharp.matchAll(/(?:typeof\((\w+)\)|\b(\w+))\s*\.\s*Get(Field|Property|Method)\(\s*"(\w+)"/g)) {
    const type = m[1] ?? held.get(m[2]);
    const t = game.types.get(type);
    if (t && !t.texts.some((text) => declaredAs[m[3]](m[4]).test(text))) found.add(`${file}: ${type} has no ${m[3].toLowerCase()} ${m[4]}`);
  }
  return [...found];
}

export function missingHere() {
  const game = gameTypes(csFiles(gameRoot).map((f) => readFileSync(f, 'utf8')));
  const out = [];
  const names = readdirSync(measureRoot, { recursive: true }).map((n) => n.split(path.sep).join('/')).sort();
  for (const name of names) {
    if (!name.endsWith('.mjs') && !name.endsWith('.cs')) continue;
    const text = readFileSync(path.join(measureRoot, name), 'utf8');
    const file = `tools/measure/${name}`;
    if (name.endsWith('.mjs')) {
      const csharp = strings(text.replace(/^\s*\/\/.*$/gm, '')).filter((c) => !python.test(c));
      const own = locals(csharp.join('\n'));
      for (const s of csharp) out.push(...unknownNames(file, s, game, own), ...unknownQuoted(file, s, game));
    }
    else if (name.endsWith('.cs')) out.push(...unknownNames(file, stripComments(text), game), ...unknownQuoted(file, stripComments(text), game));
  }
  return [...new Set(out)];
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const gone = missingHere();
  for (const g of gone) console.log(g);
  console.log(gone.length ? `measure names: ${gone.length} not there` : 'measure names: all there');
  process.exit(gone.length ? 1 : 0);
}
