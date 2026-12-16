#!/usr/bin/env node
// Whether a builder's clone has moved (T163): its branch, its newest commit's age, its uncommitted files, its newest picture and whether Unity or the game runs, in a few lines; read-only, and it exits 1 when nothing moved for over an hour and neither runs.
import { execFileSync } from 'node:child_process';
import { existsSync, readdirSync, statSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

export const quietFor = 60 * 60 * 1000;
export const picturesDir = path.join('unity', 'Builds', 'pictures');
const watched = ['Unity', 'Boat'];
const usage = `node tools/work/watch.mjs <clone>
  its branch, the newest commit's age, the uncommitted files, the newest file in ${picturesDir.replace(/\\/g, '/')} (and in its ten
  newest folders, never deeper) with its age, and whether Unity.exe or Boat.exe runs, with its memory
  (tasklist on Windows, ps elsewhere); exit 1 when nothing moved for over an hour and neither runs`;

const sh = (cmd, args, cwd) => {
  try { return execFileSync(cmd, args, { cwd, encoding: 'utf8', stdio: ['ignore', 'pipe', 'ignore'], maxBuffer: 1 << 26 }); } catch { return null; }
};

export function ageOf(ms) {
  if (ms == null) return 'never';
  const m = Math.max(0, Math.round(ms / 60000));
  if (m < 1) return 'under a minute';
  if (m < 60) return `${m} min`;
  const h = Math.floor(m / 60);
  if (h < 48) return `${h} h ${m % 60} min`;
  return `${Math.floor(h / 24)} days`;
}

export function parseTasklist(text) {
  const found = [];
  for (const line of String(text ?? '').split(/\r?\n/)) {
    const cells = [...line.matchAll(/"([^"]*)"/g)].map((m) => m[1]);
    if (cells.length < 5) continue;
    const name = cells[0].replace(/\.exe$/i, '');
    if (!watched.some((w) => w.toLowerCase() === name.toLowerCase())) continue;
    const kb = Number(cells[4].replace(/[^0-9]/g, ''));
    found.push({ name: cells[0], pid: Number(cells[1]), mb: Math.round(kb / 1024) });
  }
  return found;
}

export function parsePs(text) {
  const found = [];
  for (const line of String(text ?? '').split(/\r?\n/)) {
    const m = /^\s*(\d+)\s+(\d+)\s+(.+?)\s*$/.exec(line);
    if (!m) continue;
    const name = path.posix.basename(m[3]);
    if (!watched.includes(name)) continue;
    found.push({ name, pid: Number(m[1]), mb: Math.round(Number(m[2]) / 1024) });
  }
  return found;
}

export function running(platform = process.platform) {
  if (platform === 'win32') return parseTasklist(sh('tasklist', ['/FO', 'CSV', '/NH']));
  return parsePs(sh('ps', ['-axo', 'pid=,rss=,comm=']));
}

export function newestPicture(clone, folders = 10) {
  const dir = path.join(clone, picturesDir);
  if (!existsSync(dir)) return null;
  const entries = (folder) => readdirSync(folder, { withFileTypes: true }).flatMap((e) => {
    const file = path.join(folder, e.name);
    try { return [{ file, mtimeMs: statSync(file).mtimeMs, dir: e.isDirectory() }]; } catch { return []; }
  });
  const top = entries(dir);
  const newestFolders = top.filter((e) => e.dir).sort((a, b) => b.mtimeMs - a.mtimeMs).slice(0, folders);
  const seen = [...top.filter((e) => !e.dir), ...newestFolders.flatMap((e) => entries(e.file))];
  return seen.reduce((best, e) => (!best || e.mtimeMs > best.mtimeMs ? e : best), null);
}

export function look(clone, { now = Date.now(), processes = running() } = {}) {
  const branch = (sh('git', ['rev-parse', '--abbrev-ref', 'HEAD'], clone) ?? '').trim();
  const at = branch === 'HEAD' ? `detached at ${(sh('git', ['rev-parse', '--short', 'HEAD'], clone) ?? '').trim()}` : branch;
  const [when, ...subject] = (sh('git', ['log', '-1', '--format=%ct %h %s'], clone) ?? '').trim().split(' ');
  const commitMs = when ? Number(when) * 1000 : null;
  const dirty = (sh('git', ['status', '--porcelain'], clone) ?? '').split(/\r?\n/).filter(Boolean);
  let dirtyMs = null;
  for (const l of dirty.slice(0, 200)) {
    const file = l.slice(3).replace(/^.* -> /, '').replace(/^"|"$/g, '');
    try { dirtyMs = Math.max(dirtyMs ?? 0, statSync(path.join(clone, file)).mtimeMs); } catch { }
  }
  const picture = newestPicture(clone);
  const moved = Math.max(commitMs ?? 0, dirtyMs ?? 0, picture?.mtimeMs ?? 0) || null;
  return {
    clone, branch: at || '(not a git clone)', commit: subject.join(' '), commitAge: commitMs == null ? null : now - commitMs,
    dirty, dirtyAge: dirtyMs == null ? null : now - dirtyMs,
    picture: picture && { file: path.relative(clone, picture.file).replace(/\\/g, '/'), age: now - picture.mtimeMs },
    processes, quiet: moved == null ? null : now - moved,
  };
}

export const stalled = (seen) => !seen.processes.length && (seen.quiet == null || seen.quiet > quietFor);

export function render(seen) {
  const out = [
    `${seen.clone}: on ${seen.branch}`,
    `  newest commit ${ageOf(seen.commitAge)} ago${seen.commit ? `: ${seen.commit.slice(0, 90)}` : ''}`,
    `  uncommitted: ${seen.dirty.length ? `${seen.dirty.length} file(s), the newest changed ${ageOf(seen.dirtyAge)} ago: ${seen.dirty.slice(0, 3).map((l) => l.slice(3)).join(', ')}${seen.dirty.length > 3 ? ', ...' : ''}` : 'none'}`,
    `  newest picture: ${seen.picture ? `${seen.picture.file}, ${ageOf(seen.picture.age)} ago` : 'none'}`,
    `  running: ${seen.processes.length ? seen.processes.map((p) => `${p.name} (pid ${p.pid}, ${p.mb} MB)`).join(', ') : 'no Unity, no game'}`,
  ];
  out.push(stalled(seen) ? `  STALLED: nothing moved for ${ageOf(seen.quiet)} and nothing runs` : `  moving: last change ${ageOf(seen.quiet)} ago`);
  return out;
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const [clone] = process.argv.slice(2);
  if (!clone || clone === '--help' || clone === '-h') { console.log(usage); process.exit(clone ? 0 : 1); }
  if (!existsSync(clone)) { console.error(`no folder ${clone}`); process.exit(1); }
  const seen = look(path.resolve(clone));
  console.log(render(seen).join('\n'));
  process.exit(stalled(seen) ? 1 : 0);
}
