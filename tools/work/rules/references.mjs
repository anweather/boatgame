// An assembly reference nothing in the module uses (M01; the user, 2026-12-03: "make sure the material library doesn't create a spiderweb of coupling"): each .asmdef under unity/Assets/Boat/ and packages/ whose reference names another of ours, where no file of the referencing assembly (its folder, less the folders of a deeper .asmdef or .asmref, plus the folders of the .asmref files that point to it) names a type the referenced assembly defines. A reference to a package or an assembly we hold no sources for (Unity's), or to Boat.Analyzers (every assembly references it so the game's analyzers check it, R17), is not read. Each is an error unless tools/work/references-known.txt lists it, which may only shrink (the compiler needs some: a type of it in a signature the module calls; --references-known writes it, the curator's).
import { typesDefined, namedTypes } from '../../lib/picked.mjs';

export const KnownFile = 'tools/work/references-known.txt';
export const Unread = ['Boat.Analyzers'];

const dirOf = (p) => p.slice(0, p.lastIndexOf('/') + 1);

export function readAssemblies(defs) {
  const homes = [];
  for (const [path, text] of defs) {
    let def;
    try { def = JSON.parse(text); } catch { continue; }
    if (path.endsWith('.asmdef') && def.name) homes.push({ dir: dirOf(path), name: def.name, refs: def.references ?? [], at: path });
    else if (path.endsWith('.asmref') && def.reference && !def.reference.startsWith('GUID:')) homes.push({ dir: dirOf(path), name: def.reference, at: path });
  }
  homes.sort((a, b) => b.dir.length - a.dir.length);
  return homes;
}

export const assemblyOf = (path, homes) => homes.find((h) => path.startsWith(h.dir))?.name ?? null;

export function unusedReferences(files, defs) {
  const homes = readAssemblies(defs);
  const sources = new Map();
  for (const [path, text] of files) {
    if (!path.endsWith('.cs')) continue;
    const a = assemblyOf(path, homes);
    if (!a) continue;
    if (!sources.has(a)) sources.set(a, []);
    sources.get(a).push([path, text]);
  }
  const defined = new Map();
  for (const [a, list] of sources) {
    const where = new Map();
    for (const [path, text] of list) for (const t of typesDefined(text)) {
      for (const n of t.endsWith('Attribute') && t !== 'Attribute' ? [t, t.slice(0, -'Attribute'.length)] : [t]) {
        if (!where.has(n)) where.set(n, new Set());
        where.get(n).add(path);
      }
    }
    defined.set(a, where);
  }
  const unused = [];
  let read = 0;
  for (const h of homes) {
    if (!h.refs) continue;
    for (const r of h.refs) {
      const where = defined.get(r);
      if (!where || where.size === 0 || r === h.name || Unread.includes(r)) continue;
      read++;
      const own = sources.get(h.name) ?? [];
      if (!own.some(([path, text]) => namedTypes(text, where, path).size > 0)) unused.push({ assembly: h.name, at: h.at, reference: r });
    }
  }
  return { unused, read };
}

export function readKnown(text) {
  const known = new Set();
  for (const raw of text.split(/\r?\n/)) {
    const l = raw.trim();
    if (!l || l.startsWith('#')) continue;
    const [a, r] = l.split(/\s+/);
    if (a && r) known.add(`${a} ${r}`);
  }
  return known;
}

export function referenceRule(files, defs, knownText = '') {
  const { unused, read } = unusedReferences(files, defs);
  const known = readKnown(knownText);
  const errors = [];
  for (const u of unused) {
    if (known.has(`${u.assembly} ${u.reference}`)) continue;
    errors.push(`${u.at}: reference: ${u.assembly} references ${u.reference}, and nothing in it names a type of ${u.reference}: take the reference out (M01: only a module that uses an assembly references it), or ask the curator (${KnownFile})`);
  }
  const now = new Set(unused.map((u) => `${u.assembly} ${u.reference}`));
  const gone = [...known].filter((k) => !now.has(k));
  return { unused, read, errors, gone, known: known.size };
}

export function knownText(unused) {
  const rows = [...new Set(unused.map((u) => `${u.assembly} ${u.reference}`))].sort();
  return [
    '# An assembly reference nothing in the module uses (M01, tools/work/rules/references.mjs): an assembly and a reference of its .asmdef where no file',
    '# of the assembly names a type the referenced one defines. The lint fails one not listed; a listed one gone from the code is a note, and its row',
    '# comes out. The list may only shrink. Written by the lint\'s --references-known.',
    ...rows,
  ].join('\n') + '\n';
}
