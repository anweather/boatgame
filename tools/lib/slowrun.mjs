// The slow checks' plan and page (#625, tools/check/slow.mjs): the kept times (tools/check/slow-times.txt), a long test class as parts that run side by side, a process each, the likeliest to fail first and then the longest, which classes are due after a week, and the page of what is red.
export const timesFile = 'tools/check/slow-times.txt';
export const week = 7 * 24 * 3600 * 1000;
const unknownSeconds = 60;
const startSeconds = 4;

export function readTimes(text) {
  const out = new Map();
  let at = null;
  for (const line of (text ?? '').split('\n')) {
    const cls = line.match(/^(\w+) (\d+) s, (\d+) s of work(?:, found (\d+))?(?:, together(?:: .*)?)?$/);
    const method = line.match(/^  (\w+) (\d+)$/);
    if (cls) out.set(cls[1], at = { wall: +cls[2], work: +cls[3], found: +(cls[4] ?? 0), together: /, together/.test(line), why: (line.match(/, together: (.*)$/) ?? [])[1] ?? '', methods: new Map() });
    else if (method && at) at.methods.set(method[1], +method[2]);
  }
  return out;
}

export function writeTimes(head, times) {
  const rows = [...times].sort(([, a], [, b]) => b.work - a.work || b.wall - a.wall);
  const lines = rows.flatMap(([c, t]) => [
    `${c} ${Math.round(t.wall)} s, ${Math.round(t.work)} s of work${t.found ? `, found ${t.found}` : ''}${t.together ? `, together${t.why ? `: ${t.why}` : ''}` : ''}`,
    ...[...t.methods].filter(([, s]) => s >= 5).sort(([, a], [, b]) => b - a).map(([m, s]) => `  ${m} ${Math.round(s)}`),
  ]);
  return `${head.trim()}\n${lines.join('\n')}\n`;
}

export const headOf = (text) => (text ?? '').split('\n').filter((l) => l.startsWith('#')).join('\n');

export function partsOf(x, t, most) {
  const whole = { c: x.c, p: x.p, only: null, but: [], seconds: t?.wall ?? unknownSeconds, known: !!t, cores: coresOf(t) };
  if (!t || t.together || t.wall <= most || t.methods.size < 2) return [whole];
  const bins = [];
  const count = Math.min(t.methods.size, Math.ceil(t.wall / most));
  for (let i = 0; i < count; i++) bins.push({ methods: [], seconds: startSeconds });
  for (const [m, s] of [...t.methods].sort(([, a], [, b]) => b - a)) {
    const least = bins.reduce((a, b) => (b.seconds < a.seconds ? b : a));
    least.methods.push(m);
    least.seconds += s;
  }
  const rest = bins.pop();
  const named = bins.flatMap((b) => b.methods);
  return [...bins.map((b) => ({ ...whole, only: b.methods, seconds: b.seconds })), { ...whole, but: named, seconds: rest.seconds }];
}

const coresOf = (t) => (t && t.wall > 0 ? Math.max(1, Math.round((t.work / t.wall) * 2) / 2) : 1);

export function whereOf(part) {
  const any = (ms) => ms.map((m) => `method == ${m}`).join(' || ');
  const some = part.only ? ` && (${any(part.only)})` : part.but.length ? ` && !(${any(part.but)})` : '';
  return `cat == Long && class == ${part.c}${some}`;
}

export function likelihood(c, { found = 0, red = false, changedItself = false } = {}) {
  return (red ? 100 : 0) + (changedItself ? 10 : 0) + found;
}

export function inOrder(parts, known) {
  const score = new Map(parts.map((x) => [x, likelihood(x.c, known(x.c))]));
  const likely = parts.filter((x) => score.get(x) > 0).sort((a, b) => score.get(b) / (b.seconds + 30) - score.get(a) / (a.seconds + 30));
  const rest = parts.filter((x) => score.get(x) <= 0).sort((a, b) => b.seconds - a.seconds);
  return [...likely, ...rest];
}

export function nextFor(waiting, running, cores) {
  const busy = running.reduce((a, x) => a + Math.min(x.cores, cores), 0);
  if (!running.length) return waiting[0] ?? null;
  if (busy >= cores) return null;
  return waiting.find((x) => busy + Math.min(x.cores, cores) <= cores + 0.5) ?? null;
}

export function lasting(parts, cores) {
  let now = 0;
  const waiting = [...parts], running = [];
  while (waiting.length || running.length) {
    for (let x = nextFor(waiting, running, cores); x; x = nextFor(waiting, running, cores)) {
      waiting.splice(waiting.indexOf(x), 1);
      running.push({ ...x, until: now + x.seconds });
    }
    now = Math.min(...running.map((r) => r.until));
    for (let i = running.length - 1; i >= 0; i--) if (running[i].until <= now) running.splice(i, 1);
  }
  return now;
}

export function toRun({ classes, picked, record, moved, all = false, weekly = false, fresh = false, now = Date.now() }) {
  const run = [], skipped = [], due = [];
  for (const x of classes) {
    const kept = record.classes[x.c];
    const red = record.red?.[x.c];
    const old = !kept || now - Date.parse(kept.at) > week;
    const why = red ? 'it was red when it last ran here'
      : kept && kept.hash !== x.hash ? moved(x, kept)
      : kept ? null
      : picked.get(x.c) ?? (all || weekly ? 'it has not passed here yet' : null);
    if (why) run.push({ ...x, why });
    else if (fresh && (all || picked.has(x.c))) run.push({ ...x, why: picked.get(x.c) || 'asked for' });
    else if (weekly && old) run.push({ ...x, why: 'a week since it last passed here' });
    else {
      if (kept) skipped.push({ ...x, at: kept.at });
      if (old) due.push(x);
    }
  }
  return { run, skipped, due };
}

export function limitOf(part) {
  return Math.max(part.known ? 3600 : 7200, part.seconds * 8);
}

const minutes = (s) => (s < 90 ? `${Math.round(s)} s` : `${Math.round(s / 60)} min`);

export function pageOf({ red, green, left, skipped, due, took, stopped, commit }) {
  const o = [`# The slow checks on ${commit}`, ''];
  const unfinished = red.filter((r) => !r.tests.length);
  const tests = red.flatMap((r) => r.tests.map((t) => ({ ...t, part: r })));
  o.push(!red.length ? (left.length ? `**Nothing red so far.** ${left.length} parts still to run.` : '**Nothing is red.**')
    : `**${tests.length} test${tests.length === 1 ? ' is' : 's are'} red${unfinished.length ? `, and ${unfinished.length} did not finish` : ''}.**`);
  o.push('', `${green.length} parts green in ${minutes(took)}${skipped.length ? `; ${skipped.length} classes not run, for they passed with the same files` : ''}${left.length && red.length ? `; ${left.length} parts ${stopped ? 'not run' : 'still to run'}` : ''}.`);
  if (due.length) o.push('', `Not run for a week or more, or never here: ${due.length} classes. \`node tools/check/slow.mjs --week\` runs them.`);
  for (const t of tests) {
    o.push('', `## ${t.test}`, '');
    if (t.part.why) o.push(`Run because: ${t.part.why}`, '');
    o.push('```', t.message.trim().split('\n').slice(0, 12).join('\n'), '```', '', `By itself: \`${t.part.command}\``);
  }
  for (const r of unfinished) o.push('', `## ${r.c} did not finish`, '', r.said, '', `By itself: \`${r.command}\``);
  return o.join('\n') + '\n';
}

const unescaped = (s) => s.replace(/&lt;/g, '<').replace(/&gt;/g, '>').replace(/&quot;/g, '"').replace(/&apos;/g, "'").replace(/&#x([0-9A-Fa-f]+);/g, (_, h) => String.fromCodePoint(parseInt(h, 16))).replace(/&amp;/g, '&');

export function redOf(trx) {
  const out = [];
  for (const m of trx.matchAll(/<UnitTestResult\s([^>]*?)outcome="Failed"([^>]*)>([\s\S]*?)<\/UnitTestResult>/g)) {
    const name = ((m[1] + m[2]).match(/testName="([^"]*)"/) ?? [])[1] ?? '?';
    out.push({ test: unescaped(name), message: unescaped((m[3].match(/<Message>([\s\S]*?)<\/Message>/) ?? [])[1] ?? 'no message') });
  }
  return out;
}

export function workByGroup(ps) {
  const out = new Map();
  for (const m of ps.matchAll(/^\s*(\d+)\s+(?:(\d+)-)?([\d:.]+)\s*$/gm)) {
    const seconds = m[3].split(':').reduce((a, x) => a * 60 + +x, 0) + +(m[2] ?? 0) * 86400;
    out.set(+m[1], (out.get(+m[1]) ?? 0) + seconds);
  }
  return out;
}
