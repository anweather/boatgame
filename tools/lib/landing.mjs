// The backlog's landing order (tools/backlog.mjs order, tools/issues.mjs sync): from each task's needs, the waves that can land together, what each open task holds back, the longest chains of work, and the blocked-by pairs GitHub's issue dependencies mirror.

export const Weight = { S: 1, M: 2, L: 4 };
const Waiting = new Set(['decide', 'later', 'blocked']);

export function landing(data) {
  const byId = new Map(data.tasks.map((t) => [t.id, t]));
  const isOpen = (id) => byId.has(id) && byId.get(id).status !== 'done';
  const openTasks = data.tasks.filter((t) => t.status !== 'done');
  const needsOf = (t) => t.needs.filter(isOpen);
  const wave = new Map();
  const reach = new Map();
  const visit = (t) => {
    if (wave.has(t.id)) return wave.get(t.id);
    wave.set(t.id, 0);
    const own = needsOf(t);
    const w = own.length ? 1 + Math.max(...own.map((n) => visit(byId.get(n)))) : 0;
    wave.set(t.id, w);
    const chain = own.length ? own.map((n) => reach.get(n) ?? { weight: 0, path: [] }).sort((a, b) => b.weight - a.weight || a.path.join().localeCompare(b.path.join()))[0] : { weight: 0, path: [] };
    reach.set(t.id, { weight: chain.weight + (Weight[t.size] ?? 1), path: [...chain.path, t.id] });
    return w;
  };
  for (const t of openTasks) visit(t);
  const neededBy = new Map(openTasks.map((t) => [t.id, []]));
  for (const t of openTasks) for (const n of needsOf(t)) neededBy.get(n)?.push(t.id);
  const holds = new Map();
  for (const t of openTasks) {
    const seen = new Set();
    const stack = [...(neededBy.get(t.id) ?? [])];
    while (stack.length) { const x = stack.pop(); if (seen.has(x)) continue; seen.add(x); stack.push(...(neededBy.get(x) ?? [])); }
    holds.set(t.id, seen.size);
  }
  const waves = [];
  for (const t of openTasks) (waves[wave.get(t.id)] ??= []).push(t.id);
  const held = (id) => needsOf(byId.get(id)).some((n) => Waiting.has(byId.get(n).status)) || Waiting.has(byId.get(id).status);
  const first = openTasks.filter((t) => !needsOf(t).length && holds.get(t.id) > 0).sort((a, b) => holds.get(b.id) - holds.get(a.id) || a.id.localeCompare(b.id)).map((t) => t.id);
  const chains = openTasks.filter((t) => !openTasks.some((x) => needsOf(x).includes(t.id))).map((t) => reach.get(t.id)).filter((c) => c.path.length > 1).sort((a, b) => b.weight - a.weight || a.path.join().localeCompare(b.path.join()));
  const pairs = [];
  for (const t of openTasks) for (const n of needsOf(t)) pairs.push([t.id, n]);
  return { waves, wave, holds, neededBy, first, chains, pairs, held };
}

export function render(data, l = landing(data), issueOf = () => null) {
  const byId = new Map(data.tasks.map((t) => [t.id, t]));
  const name = (id) => { const n = issueOf(id); return n ? `${id} (#${n})` : id; };
  const out = ['# What lands first', '', 'Made from each task\'s needs in `docs/backlog/tasks.json` by `node tools/backlog.mjs render` (or `order`): change the', 'needs there, not this file. A task lands in the wave after the last of the open tasks it needs; a wave\'s tasks can be', 'worked side by side. "Holds back" counts the open tasks that wait on a task, directly or through others.', ''];
  out.push('## Land these first', '', 'Open tasks that need nothing open and hold the most back.', '', '| Task | Status | Holds back | What it holds back directly |', '|---|---|---|---|');
  for (const id of l.first.slice(0, 30)) out.push(`| ${name(id)} ${byId.get(id).name.slice(0, 80)} | ${byId.get(id).status} | ${l.holds.get(id)} | ${l.neededBy.get(id).map(name).join(', ')} |`);
  out.push('', '## The longest chains', '', 'Weighted by size (S 1, M 2, L 4): the work that must land one after another.', '');
  for (const c of l.chains.slice(0, 12)) out.push(`- ${c.weight}: ${c.path.map(name).join(' → ')}`);
  out.push('', '## The waves', '');
  l.waves.forEach((ids, k) => {
    if (!ids) return;
    const by = (s) => ids.filter((id) => byId.get(id).status === s);
    out.push(`### Wave ${k + 1} (${ids.length})`, '');
    for (const s of ['doing', 'ready', 'blocked', 'decide', 'later']) { const x = by(s); if (x.length) out.push(`- **${s}:** ${x.map(name).join(', ')}`); }
    out.push('');
  });
  return out.join('\n');
}
