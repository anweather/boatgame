#!/usr/bin/env node
// The play measures' names (T149): every game type the C# that tools/measure/play runs in the Editor names, and every member it names through a game type's name (Boat.Gear, or h.Boat.Gear through a property named for its type), is declared in the game's code; prints each that is not, or "play names: all there".
import { readdirSync, readFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '../..');
const gameRoot = path.join(root, 'unity/Assets');
const playRoot = path.join(root, 'tools/measure/play');

const outside = new Set([
  'UnityEngine', 'UnityEditor', 'System', 'Unity', 'TMPro', 'NUnit', 'Mathf', 'Vector2', 'Vector3', 'Vector4', 'Quaternion', 'Color', 'Time',
  'Debug', 'Object', 'GameObject', 'Transform', 'Camera', 'Physics', 'Application', 'Screen', 'Math', 'String', 'Array', 'Enumerable', 'Linq',
  'List', 'Dictionary', 'HashSet', 'StringBuilder', 'Func', 'Action', 'Convert', 'Environment', 'Path', 'File', 'Directory', 'DateTime',
  'TimeSpan', 'Stopwatch', 'CultureInfo', 'Type', 'GC', 'Random', 'Rigidbody', 'Collider', 'Renderer', 'Material', 'Shader', 'Texture2D',
  'RenderTexture', 'Light', 'MonoBehaviour', 'Component', 'Behaviour', 'Resources', 'LayerMask', 'Input', 'Cursor', 'EditorApplication',
  'SceneManager', 'AppDomain', 'Exception', 'Tuple', 'KeyValuePair', 'Task', 'JSON', 'Date', 'Number', 'Promise', 'Set', 'Map', 'Error',
  'RegExp', 'Buffer', 'Infinity', 'NaN',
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

export function gameTypes(texts) {
  const types = new Map();
  const nested = new Set();
  for (const text of texts) {
    const code = stripComments(text);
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
  return { types, nested };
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
    if (game.types.has(m[1]) && !own.has(m[1]) && !game.nested.has(m[1]) && !declares(game, m[1], m[2])) found.add(`${file}: ${m[1]}.${m[2]}`);
  }
  return [...found];
}

export function missingHere() {
  const game = gameTypes(csFiles(gameRoot).map((f) => readFileSync(f, 'utf8')));
  const out = [];
  for (const name of readdirSync(playRoot).sort()) {
    const text = readFileSync(path.join(playRoot, name), 'utf8');
    const file = `tools/measure/play/${name}`;
    if (name.endsWith('.mjs')) {
      const csharp = strings(text);
      const own = locals(csharp.join('\n'));
      for (const s of csharp) out.push(...unknownNames(file, s, game, own));
    }
    else if (name.endsWith('.cs')) out.push(...unknownNames(file, stripComments(text), game));
  }
  return [...new Set(out)];
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const gone = missingHere();
  for (const g of gone) console.log(g);
  console.log(gone.length ? `play names: ${gone.length} not there` : 'play names: all there');
  process.exit(gone.length ? 1 : 0);
}
