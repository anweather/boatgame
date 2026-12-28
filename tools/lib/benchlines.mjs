// The frame rate's kept lines (T55): a line a view, the frames a second the view must hold, set by the curator's commit from the median of three runs of the tip's build with no Editor open (tools/measure/bench-lines.txt on the PC, bench-lines.mac.txt on the Mac); a view more than 7% under its line fails, whatever the night before drew.
import { existsSync, readFileSync } from 'node:fs';
import path from 'node:path';

export const Share = 0.07;

export const linesFile = (repo, platform = process.platform) => path.join(repo, 'tools', 'measure', platform === 'darwin' ? 'bench-lines.mac.txt' : 'bench-lines.txt');

export const AsPlayed = 'the game as played', OfBefore = 'the game of before';

export const gameTimed = (csv) => /, (the game (?:as played|of before).*)$/.exec((csv ?? '').split(/\r?\n/)[0])?.[1] ?? null;

export function readLines(text) {
  const lines = { size: null, game: OfBefore, waited: false, views: {} };
  for (const raw of (text ?? '').split(/\r?\n/)) {
    const l = raw.trim();
    const size = /^#\s*size\s+(\d+)x(\d+)/.exec(l);
    if (/^#\s*waited/.test(l)) lines.waited = true;
    const game = /^#\s*game: (.+)$/.exec(l);
    if (game) lines.game = game[1];
    if (size) lines.size = `${size[1]}x${size[2]}`;
    if (!l || l.startsWith('#')) continue;
    const [view, fps] = l.split(/\s+/);
    if (view && Number.isFinite(Number(fps))) lines.views[view] = Number(fps);
  }
  return lines;
}

export const waitedIn = (csv) => /^#\s*(waited .*)$/m.exec(csv ?? '')?.[1] ?? null;

export const loadLines = (file) => (existsSync(file) ? readLines(readFileSync(file, 'utf8')) : null);

export function expectedViews(lines, args = []) {
  const i = args.indexOf('-bench-views');
  const only = i >= 0 && args[i + 1] ? args[i + 1].split(',').map((v) => v.trim()).filter(Boolean) : null;
  return Object.keys(lines.views).filter((v) => !only || only.includes(v));
}

export function judgeLines(now, lines, share = Share, expected = Object.keys(lines.views)) {
  const rows = Object.entries(now).filter(([v]) => lines.views[v] !== undefined).map(([view, fps]) => {
    const line = lines.views[view];
    const under = 1 - fps / line;
    return { view, fps, line, under, pass: fps >= line * (1 - share) };
  });
  const unlined = Object.keys(now).filter((v) => lines.views[v] === undefined);
  const missing = expected.filter((v) => now[v] === undefined);
  return { rows, unlined, missing, failed: rows.filter((r) => !r.pass) };
}

export const sayLine = (r) => `${r.pass ? 'PASS' : 'FAIL'} ${r.view}: ${r.fps.toFixed(0)} fps against its line ${r.line.toFixed(0)} (${r.under > 0 ? `${(r.under * 100).toFixed(1)}% under` : `${(-r.under * 100).toFixed(1)}% over`}; fails over ${(Share * 100).toFixed(0)}% under)`;

export function linesFrom(runs) {
  const views = {};
  for (const run of runs) for (const [v, fps] of Object.entries(run)) (views[v] ??= []).push(fps);
  return Object.fromEntries(Object.entries(views).map(([v, a]) => {
    const s = [...a].sort((x, y) => x - y);
    return [v, s.length % 2 ? s[s.length >> 1] : (s[s.length / 2 - 1] + s[s.length / 2]) / 2];
  }));
}

export function roundsAsked(given) {
  const at = given.indexOf('--rounds');
  if (at < 0) return { rounds: 1, args: given };
  const rounds = Number(given[at + 1]);
  const args = given.filter((_, i) => i !== at && i !== at + 1);
  return Number.isInteger(rounds) && rounds >= 1 ? { rounds, args } : { rounds: 0, args, error: '--rounds wants a whole number, 1 or more' };
}

export const roundFiles = (out, rounds) => (rounds === 1 ? [out] : Array.from({ length: rounds }, (_, i) => (/\.csv$/i.test(out) ? out.replace(/\.csv$/i, `-${i + 1}.csv`) : `${out}-${i + 1}.csv`)));
