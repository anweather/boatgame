#!/usr/bin/env node
// Everything a far place makes on the graphics card or listens to, with the line that gives it back, or none: node tools/check/given-back.mjs [--all] [folder or file ...] (the cities', the caves' and the air's folders when none is named). It reads the text and no more: a thing kept by a name is given back where that name, or the list it is put in, is destroyed, released or disposed in the same class; one handed to its caller is said to be handed on, and the caller is asked for it.
import { readFileSync, readdirSync, statSync } from 'node:fs';
import { dirname, join, relative, resolve } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';

const root = resolve(dirname(fileURLToPath(import.meta.url)), '../..');
const scripts = join(root, 'unity/Assets/Boat/Scripts');
export const usual = ['City', 'Play/Cave', 'World/LaidLight.cs', 'World/DarkPlacesShown.cs', 'World/CanopyLight.cs', 'Crossing', 'Air'].map((f) => join(scripts, f));

const makes = /\bnew (?:UnityEngine\.)?(Mesh|Material|GraphicsBuffer|ComputeBuffer|RenderTexture|Texture2D|Texture3D|Texture2DArray|Cubemap)\b\s*[({]/;
const lets = (name) => new RegExp(`(?:Destroy(?:Immediate)?\\(\\s*(?:\\w+\\.)*${name}\\b|\\b${name}\\??\\.(?:Release|Dispose)\\(|\\b(?:Drop|Forget|Let)\\(\\s*(?:ref )?${name}\\b|new (?:Object|UnityEngine\\.Object)?\\[\\][^;]*\\b${name}\\b)`);
const files = (path) => (statSync(path).isDirectory() ? readdirSync(path).filter((f) => f !== 'Editor' && f !== 'Tests').flatMap((f) => files(join(path, f))) : path.endsWith('.cs') ? [path] : []);
const first = (lines, what) => lines.findIndex((l) => what.test(l)) + 1;

function listGiven(lines, name) {
  const direct = first(lines, lets(name));
  if (direct) return direct;
  for (const l of lines) {
    const each = l.match(new RegExp(`foreach \\((?:var|[\\w<>.]+) \\(?([\\w, ]+?)\\)? in [^)]*\\b${name}\\b`));
    if (!each) continue;
    for (const one of each[1].split(',').map((w) => w.trim()).filter((w) => w && w !== '_')) {
      const at = first(lines, new RegExp(`Destroy(?:Immediate)?\\(\\s*${one}\\b|\\b${one}\\??(?:\\.\\w+)?\\.(?:Release|Dispose)\\(`));
      if (at) return at;
    }
  }
  return 0;
}

export function made(text) {
  const lines = text.split('\n').map((l) => l.replace(/\/\/.*$/, '')), found = [];
  lines.forEach((l, i) => {
    const say = (what, how, at = 0) => found.push({ line: i + 1, what, how, at });
    const event = l.match(/(?<![\w.])((?:\w+\.)*[A-Za-z]\w*) \+= (?:\w+\.)?([A-Z]\w*);/);
    if (event && !/GameClock\./.test(l) && new RegExp(`\\bvoid ${event[2]}\\(`).test(text)) {
      const off = first(lines, new RegExp(`\\b${event[1].replace(/\./g, '\\.')} -= (?:\\w+\\.)?${event[2]};`));
      say(`${event[1]} +=`, off ? 'given back' : 'none', off);
    }
    if (/\bKitDrawn\.Skins?\(/.test(l)) {
      const off = first(lines, /\bKitDrawn\.Gone\(|Destroy\(\s*\w*(?:mesh|Mesh)\w*\)|Destroy\([^;]*sharedMesh/);
      const near = lines.slice(i, i + 12).join('\n');
      say('KitDrawn meshes', off ? 'given back' : /\b(?:Kept|made\.Add)\(/.test(near) ? 'owned by its drawer' : 'none', off);
    }
    const make = l.match(makes);
    if (!make) return;
    const what = make[1], before = l.slice(0, make.index);
    if (/\b(?:Owned|Made|Kept|Own)(?:<\w+>)?\($/.test(before)) return say(what, 'owned by its drawer');
    if (/\breturn\b[^;]*$|=>\s*$/.test(before)) return say(what, 'handed on');
    const name = before.match(/([\w.]+)\s*(?:\?\?)?=\s*$/)?.[1].split('.').pop() ?? before.match(/\(([\w, .]+)\) = \([^;]*$/)?.[1].split(',')[0].trim().split('.').pop();
    if (!name) return say(what, 'none');
    let at = listGiven(lines, name);
    if (at) return say(what, 'given back', at);
    const after = lines.slice(i, i + 40).join('\n');
    const put = after.match(new RegExp(`\\b(\\w+)\\.Add\\(\\s*\\(?${name}\\b|\\b(\\w+)\\[[^\\]]+\\] = (?:\\w+ = )?${name}\\b`));
    if (put && (at = listGiven(lines, put[1] ?? put[2]))) return say(what, 'given back', at);
    if (new RegExp(`\\b(?:Owned|Made|Kept|Own)\\(\\s*(?:\\w+\\.)*${name}\\b`).test(after)) return say(what, 'owned by its drawer');
    if (new RegExp(`return (?:\\(|\\w+ = )?${name}\\b`).test(after)) return say(what, 'handed on');
    say(what, 'none');
  });
  return found;
}

export function look(paths) {
  return paths.flatMap(files).flatMap((f) => made(readFileSync(f, 'utf8')).map((m) => ({ file: relative(root, f), ...m })));
}

if (process.argv[1] && pathToFileURL(resolve(process.argv[1])).href === import.meta.url) {
  const args = process.argv.slice(2), all = args.includes('--all'), named = args.filter((a) => !a.startsWith('--')).map((a) => resolve(a));
  const rows = look(named.length ? named : usual);
  for (const r of rows) if (all || r.how === 'none') console.log(`${r.file}:${r.line}: ${r.what}: ${r.how}${r.at ? ` at line ${r.at}` : ''}`);
  const none = rows.filter((r) => r.how === 'none').length;
  console.log(`${rows.length} made or listened to, ${rows.filter((r) => r.how === 'handed on').length} handed on to a caller, ${none} with no line that gives them back`);
}
