// Prototype mode's plain pieces (#1542, docs/work/prototype-mode.md), naming nothing of this game: whether a branch is a prototype line, the lint's mode and its split of findings into errors and warnings, the owed file (prototypes.txt) and its rules, and the rounds' times with their build, measure and learn parts.
export const lookPrefix = 'look/';

const bare = (name) => String(name ?? '').replace(/^(?:refs\/heads\/|refs\/remotes\/|remotes\/)?(?:origin\/)?/, '');

export const isPrototypeLine = (branch, prefix = lookPrefix) => bare(branch).startsWith(prefix);

export function modeFor(branch, argv = [], prefix = lookPrefix) {
  if (argv.includes('--full')) return { mode: 'full', why: '--full' };
  if (argv.includes('--prototype')) return { mode: 'prototype', why: '--prototype' };
  if (isPrototypeLine(branch, prefix)) return { mode: 'prototype', why: bare(branch) };
  return { mode: 'full', why: branch ? bare(branch) : 'no branch' };
}

export function branchOf(env, headName) {
  if (env.GITHUB_HEAD_REF) return env.GITHUB_HEAD_REF;
  if (headName && headName !== 'HEAD') return headName;
  return env.GITHUB_REF_NAME ?? headName ?? '';
}

export function readKnown(text) {
  const known = new Map();
  for (const raw of String(text ?? '').split(/\r?\n/)) {
    const l = raw.replace(/\s+#.*$/, '').trim();
    if (!l || l.startsWith('#')) continue;
    const parts = l.split(/\s+/);
    const count = /^\d+$/.test(parts[parts.length - 1]) && parts.length > 2 ? Number(parts.pop()) : 1;
    known.set(parts.join(' '), count);
  }
  return known;
}

export function knownText(findings, head = '') {
  const by = new Map();
  for (const f of findings) by.set(f.key, (by.get(f.key) ?? 0) + 1);
  return head + [...by].sort((a, b) => a[0].localeCompare(b[0])).map(([k, n]) => `${k} ${n}`).join('\n') + '\n';
}

export function split(findings, known, mode) {
  const errors = [], warnings = [], fewer = [];
  const by = new Map();
  for (const f of findings) {
    if (!by.has(f.key)) by.set(f.key, []);
    by.get(f.key).push(f);
  }
  for (const [key, list] of by) {
    const kept = known.get(key) ?? 0;
    if (mode === 'prototype' || list.length <= kept) { warnings.push(...list); if (list.length < kept) fewer.push(`${key}: ${list.length} of ${kept} listed`); }
    else errors.push(...list.map((f) => ({ ...f, said: `${f.said}${kept ? ` (${list.length} here, ${kept} known)` : ' (new: not among the known ones)'}` })));
  }
  for (const [key, kept] of known) if (!by.has(key)) fewer.push(`${key}: gone (${kept} listed)`);
  return { errors, warnings, fewer };
}

export function readOwed(text) {
  const rows = [], problems = [];
  String(text ?? '').split(/\r?\n/).forEach((raw, i) => {
    const l = raw.replace(/\s+#\D.*$/, '').trim();
    if (!l || l.startsWith('# ') || l === '#') return;
    const m = /^(\S+)\s+(#\d+)\s+(#\d+)\s+(\d{4}-\d{2}-\d{2})$/.exec(l);
    if (!m) { problems.push(`line ${i + 1}: not "<switch> #<experiment> #<tidy> <yyyy-mm-dd>": ${l}`); return; }
    rows.push({ name: m[1], experiment: m[2], tidy: m[3], began: m[4], line: i + 1 });
  });
  return { rows, problems };
}

export const offByDefault = (byDefault) => /^(off|unset)\b/i.test(String(byDefault ?? '').trim());

export function owedFindings({ owed, switches, notPrototypes = new Set(), file = 'prototypes.txt', table = 'the switch table', isExperimentIssue = (issue) => /^#\d+$/.test(issue ?? '') }) {
  const errors = [], notes = [];
  for (const p of owed.problems ?? []) errors.push(`${file}: ${p}`);
  const byName = new Map(switches.map((s) => [s.name, s]));
  const listed = new Map();
  for (const r of owed.rows) {
    if (listed.has(r.name)) errors.push(`${file}:${r.line}: ${r.name} owed twice`);
    listed.set(r.name, r);
    const s = byName.get(r.name);
    if (!s) { errors.push(`${file}:${r.line}: ${r.name} is owed its tidy-up (${r.tidy}) and is not in ${table}: a prototype's code may not lose its switch until its tidy-up is done and its line taken out`); continue; }
    if (!offByDefault(s.byDefault)) errors.push(`${file}:${r.line}: ${r.name} is owed its tidy-up (${r.tidy}) and is not off by default in ${table} ("${s.byDefault}"): it may go on by default only once the tidy-up is done and its line taken out`);
    if (s.issue !== r.experiment) errors.push(`${file}:${r.line}: ${r.name}'s experiment is ${r.experiment} here and "${s.issue}" in ${table}`);
    if (r.tidy === r.experiment) errors.push(`${file}:${r.line}: ${r.name}'s tidy-up issue is its experiment's (${r.tidy}): name the tidy-up's own issue`);
  }
  for (const s of switches) {
    if (!isExperimentIssue(s.issue) || listed.has(s.name)) continue;
    if (notPrototypes.has(s.name)) continue;
    errors.push(`${table}: ${s.name} is registered with the experiment ${s.issue} and has no line in ${file}: add "<switch> <experiment> <tidy issue> <date it began>"`);
  }
  for (const n of notPrototypes) {
    if (!byName.has(n)) notes.push(`${n}: listed as no prototype and gone from ${table} (its line comes out)`);
    else if (listed.has(n)) errors.push(`${n}: both owed and listed as no prototype; take it out of one`);
  }
  return { errors, notes, owed: owed.rows.length };
}

export function daysSince(date, today) {
  return Math.floor((Date.parse(today) - Date.parse(date)) / 86400000);
}

export function owedSummary(rows, today) {
  if (!rows.length) return 'prototypes owed: none';
  const oldest = rows.reduce((a, b) => (a.began <= b.began ? a : b));
  const tidies = [...new Set(rows.map((r) => r.tidy))];
  return `prototypes owed: ${rows.length}, off by default; oldest ${oldest.name} began ${oldest.began} (${daysSince(oldest.began, today)} days); tidy-up issues ${tidies.join(', ')}`;
}

export const roundSubject = /^#(\d+) round (\d+)\b/;

export function readRounds(commits) {
  const rounds = [];
  for (const c of commits) {
    const m = roundSubject.exec(c.subject ?? '');
    if (m) rounds.push({ issue: Number(m[1]), round: Number(m[2]), at: c.at, commit: c.commit, subject: c.subject });
  }
  return rounds.sort((a, b) => a.at - b.at);
}

export function median(list) {
  if (!list.length) return null;
  const s = [...list].sort((a, b) => a - b);
  const h = s.length >> 1;
  return s.length % 2 ? s[h] : (s[h - 1] + s[h]) / 2;
}

export function roundTimes(rounds, { most = 30, first = 5, doubled = 2 } = {}) {
  const rows = rounds.map((r, i) => ({ ...r, minutes: i ? (r.at - rounds[i - 1].at) / 60000 : null }));
  const gaps = rows.slice(1).map((r) => r.minutes);
  const flags = [];
  for (const r of rows) if (r.minutes !== null && r.minutes > most) flags.push(`round ${r.round} (#${r.issue}) took ${r.minutes.toFixed(1)} minutes, over ${most}`);
  const all = median(gaps);
  const early = median(gaps.slice(0, first));
  if (gaps.length > first && early && all >= doubled * early) flags.push(`the median round (${all.toFixed(1)} min) is ${(all / early).toFixed(1)} times the first ${first} rounds' (${early.toFixed(1)} min)`);
  return { rows, median: all, early, flags };
}

export function readSteps(text) {
  const steps = [];
  for (const raw of String(text ?? '').split(/\r?\n/)) {
    const p = raw.split('\t');
    if (p.length < 6) continue;
    const at = Date.parse(p[0]);
    const seconds = Number(p[3]);
    if (!Number.isFinite(at) || !Number.isFinite(seconds)) continue;
    steps.push({ at, tool: p[1], part: p[2], seconds, branch: p[4], commit: p[5] });
  }
  return steps.sort((a, b) => a.at - b.at);
}

export function roundParts(rounds, steps) {
  const out = [];
  for (let i = 1; i < rounds.length; i++) {
    const from = rounds[i - 1].at, to = rounds[i].at;
    const inside = steps.filter((s) => s.at > from && s.at <= to);
    const sum = (part) => inside.filter((s) => s.part === part).reduce((a, s) => a + s.seconds, 0);
    const build = sum('build');
    const measure = sum('measure') + sum('check');
    const lastEnd = inside.length ? Math.max(...inside.map((s) => s.at)) : from;
    const learn = Math.max(0, (to - lastEnd) / 1000);
    out.push({ round: rounds[i].round, issue: rounds[i].issue, total: (to - from) / 1000, build, measure, learn, steps: inside.length });
  }
  return out;
}

export function stepTotals(steps, keyOf = (s) => s.tool) {
  const by = new Map();
  for (const s of steps) {
    const k = keyOf(s);
    if (!by.has(k)) by.set(k, { key: k, runs: 0, seconds: 0, list: [] });
    const row = by.get(k);
    row.runs++;
    row.seconds += s.seconds;
    row.list.push(s.seconds);
  }
  return [...by.values()].map((r) => ({ ...r, median: median(r.list) })).sort((a, b) => b.seconds - a.seconds);
}

export function checksCount(checks, steps = []) {
  const unity = checks.filter((c) => c.needsEngine);
  const plain = checks.filter((c) => !c.needsEngine);
  const seconds = (c) => median(steps.filter((s) => s.tool === c.tool).map((s) => s.seconds));
  return {
    total: checks.length,
    engine: unity.length,
    plain: plain.length,
    rows: checks.map((c) => ({ name: c.name, tool: c.tool, needsEngine: !!c.needsEngine, seconds: seconds(c) })),
  };
}
