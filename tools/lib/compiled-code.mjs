// Where a running game's compiled code lies (#1791, D69), read from the text macOS's vmmap prints of it: Mono asks for the memory it compiles into as plain memory that may be written and run at once (VM_ALLOCATE, rwx/rwx), and on an Apple chip nothing else in the game was seen to (Burst's code and Metal's are read from files, r-x). With the library of tools/make/code-together/ in the build it all lies in the one stretch.
import { execFileSync } from 'node:child_process';

export const stretch = { from: 0x800000000, to: 0x900000000 };
export const nearCall = 128 * 1048576;
const block = 4 * 1024 ** 3;
const region = /^(\S.*?)\s+([0-9a-f]+)-([0-9a-f]+)\s+\[[^\]]*\]\s+rwx\/rwx\s/;

export function compiledIn(text) {
  const runs = text.split('\n').map((l) => region.exec(l)).filter(Boolean).map((m) => ({ kind: m[1], from: parseInt(m[2], 16), to: parseInt(m[3], 16) }));
  const code = runs.filter((r) => r.kind === 'VM_ALLOCATE'), from = Math.min(...code.map((r) => r.from)), to = Math.max(...code.map((r) => r.to));
  return {
    apple: /^Code Type:\s+ARM64/m.test(text),
    footprint: /^Physical footprint:\s+(\S+)/m.exec(text)?.[1] ?? null,
    count: code.length,
    bytes: code.reduce((sum, r) => sum + r.to - r.from, 0),
    elsewhere: code.filter((r) => r.from < stretch.from || r.to > stretch.to),
    others: runs.filter((r) => r.kind !== 'VM_ALLOCATE'),
    ...(code.length ? { from, to, near: to - from <= nearCall, oneBlock: Math.floor(from / block) === Math.floor((to - 1) / block) } : {}),
  };
}

const hex = (n) => `0x${n.toString(16)}`, mb = (n) => `${(n / 1048576).toFixed(1)} MB`;

function saidOf(c) {
  return [
    `${c.count} regions of compiled code, ${mb(c.bytes)}, from ${hex(c.from)} to ${hex(c.to)}, ${mb(c.to - c.from)} from end to end`,
    `${c.near ? 'within' : 'NOT within'} a near call's reach (128 MB); ${c.oneBlock ? 'within' : 'NOT within'} one block of 4 GB`,
    ...(c.elsewhere.length ? [`${c.elsewhere.length} of them outside the stretch from ${hex(stretch.from)}, the first at ${hex(c.elsewhere[0].from)}`] : []),
    ...(c.others.length ? [`${c.others.length} other regions that may be written and run, not counted: ${[...new Set(c.others.map((r) => r.kind))].join(', ')}`] : []),
    `the game holds ${c.footprint ?? 'an unknown amount'} of memory`,
  ];
}

export function judged(text) {
  const c = compiledIn(text);
  if (!c.apple) return { value: null, max: 0, pass: false, lines: ['VOID: this is not a game running as an Apple chip\'s own'] };
  if (!c.count) return { value: null, max: 0, pass: false, lines: ['no compiled code was found at all: either Mono asks for its memory another way now, or vmmap says it another way'] };
  return { value: c.elsewhere.length, max: 0, pass: c.elsewhere.length === 0, lines: saidOf(c) };
}

export const mapOf = (pid) => execFileSync('vmmap', [String(pid)], { encoding: 'utf8', maxBuffer: 2 ** 30, stdio: ['ignore', 'pipe', 'pipe'] });
