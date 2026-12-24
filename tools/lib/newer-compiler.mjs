// Our shaders asked of Unity's newer compiler (DXC) for one build under Direct3D 12 alone (tools/make/build.mjs --direct3d12, unity/docs/newer-compiler.md): the mark goes into every program's text before that build and out again after it, so that none ever stands in the repository, where a release would take it: a shader so marked draws nothing under Direct3D 11. A program that says never_use_dxc stays with the older compiler.
import { existsSync, readFileSync, readdirSync, writeFileSync } from 'node:fs';
import path from 'node:path';

export const Windows = 'd3d11', Mark = `#pragma use_dxc ${Windows}`;
const program = /^([ \t]*)HLSLPROGRAM[ \t]*\r?\n[\s\S]*?^[ \t]*ENDHLSL/gm, asked = /^([ \t]*#pragma use_dxc)((?:[ \t]+\w+)+)[ \t]*$/m;

export const marked = (text) => text.replace(program, (all, indent) => {
  if (/#pragma never_use_dxc/.test(all) || /#pragma use_dxc[ \t]*$/m.test(all)) return all;
  const own = asked.exec(all);
  if (!own) return all.replace(/\n/, `\n${indent}    ${Mark}\n`);
  return own[2].split(/\s+/).includes(Windows) ? all : all.replace(asked, `$1$2 ${Windows}`);
});

export const unmarked = (text) => text.replace(new RegExp(`^[ \\t]*${Mark}[ \\t]*\\r?\\n`, 'gm'), '').replace(new RegExp(`^([ \\t]*#pragma use_dxc(?:[ \\t]+\\w+)*?)[ \\t]+${Windows}([ \\t]*)$`, 'gm'), '$1$2');

export const isMarked = (text) => new RegExp(`#pragma use_dxc(?:[ \\t]+\\w+)*[ \\t]+${Windows}\\b`).test(text);

export function shaders(root) {
  const at = path.join(root, 'unity', 'Assets', 'Boat'), found = [];
  const into = (dir) => {
    for (const e of readdirSync(dir, { withFileTypes: true })) {
      if (e.isDirectory()) into(path.join(dir, e.name));
      else if (e.name.endsWith('.shader')) found.push(path.join(dir, e.name));
    }
  };
  if (existsSync(at)) into(at);
  return found.sort();
}

export function lay(root, on) {
  let many = 0;
  for (const file of shaders(root)) {
    const text = readFileSync(file, 'utf8'), wanted = on ? marked(text) : unmarked(text);
    if (wanted === text) continue;
    writeFileSync(file, wanted);
    many++;
  }
  return many;
}
