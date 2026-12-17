// The research's ontology (T162): docs/research/ontology.json's areas, tags and levels, the tags a note or a board entry names, and what is wrong with them.
import { existsSync, readFileSync, readdirSync } from 'node:fs';
import path from 'node:path';

export const ontologyFile = 'docs/research/ontology.json';
export const notesFolder = 'docs/research/videos/notes';
export const boardFile = 'docs/research/experiments/board.json';
export const checkedKinds = ['read', 'built', 'unknown'];
export const openStatuses = ['queued', 'running'];

export const readOntology = (root = '.') => JSON.parse(readFileSync(path.join(root, ontologyFile), 'utf8'));
export const allTags = (onto) => onto.areas.flatMap((a) => a.tags.map((t) => ({ ...t, area: a.id })));
export const tagIds = (onto) => new Set(allTags(onto).map((t) => t.id));

export function noteTags(text) {
  const m = text.match(/^- \*\*Tags:\*\* (.+)$/m);
  return m ? m[1].split(',').map((s) => s.trim()).filter(Boolean) : [];
}

export function readNotes(root = '.') {
  const dir = path.join(root, notesFolder);
  return readdirSync(dir).filter((f) => f.endsWith('.md')).sort().map((file) => {
    const text = readFileSync(path.join(dir, file), 'utf8');
    return { file, tags: noteTags(text), title: (text.match(/^# (.+)$/m) || [, file])[1], url: (text.match(/https:\/\/(?:youtu\.be|www\.youtube\.com)\/\S+/) || [''])[0] };
  });
}

export function evidencePath(item) {
  if (/^#\d+$/.test(item) || !/\.\w+$/.test(item)) return null;
  return item.includes('/') ? item : `${notesFolder}/${item}`;
}

export function checkTags(tags, known, { min = 1, max = 3 } = {}) {
  if (!Array.isArray(tags) || tags.length < min) return [`has no tag`];
  const faults = [];
  if (tags.length > max) faults.push(`has ${tags.length} tags, at most ${max}`);
  for (const t of tags) if (!known.has(t)) faults.push(`names the tag "${t}", not in ${ontologyFile}`);
  return faults;
}

export function faults(root = '.') {
  const onto = readOntology(root);
  const found = [];
  const seen = new Set();
  const levels = new Set(onto.levels.map((l) => l.level));
  for (const a of onto.areas) {
    if (!a.tags.length) found.push(`area ${a.id} has no tags`);
    for (const t of a.tags) {
      if (seen.has(t.id)) found.push(`tag ${t.id} is named twice`);
      seen.add(t.id);
      if (!/^[a-z0-9]+(-[a-z0-9]+)*$/.test(t.id)) found.push(`tag ${t.id} is not kebab-case`);
      if (!levels.has(t.level)) found.push(`tag ${t.id} has the level ${t.level}, not one of ${[...levels].join(', ')}`);
      if (!checkedKinds.includes(t.checked)) found.push(`tag ${t.id} is checked "${t.checked}", not one of ${checkedKinds.join(', ')}`);
      for (const k of ['name', 'what', 'why']) if (!String(t[k] ?? '').trim()) found.push(`tag ${t.id} has no ${k}`);
      if (!t.evidence?.length) found.push(`tag ${t.id} has no evidence`);
      for (const e of t.evidence ?? []) {
        const p = evidencePath(e);
        if (p && !existsSync(path.join(root, p))) found.push(`tag ${t.id}'s evidence ${e} is not there`);
      }
    }
  }
  for (const n of readNotes(root)) for (const f of checkTags(n.tags, seen, { max: Infinity })) found.push(`note ${n.file} ${f}`);
  const board = JSON.parse(readFileSync(path.join(root, boardFile), 'utf8'));
  for (const r of board) for (const f of checkTags(r.tags, seen)) found.push(`experiment #${r.issue} ${f}`);
  return found;
}
