#!/usr/bin/env node
// Appends what the agent work behind a commit cost to its message as trailers (Host-Time, Host-Tokens, Host-Context, Host-Tools, Host-Checks, Host-Merging), read from the transcripts Claude Code keeps under ~/.claude/projects: a session's if it began in the clone or worked in it (a command naming the clone's folder or a file in it, as a session begun in the main checkout that builds in a worktree beside it, T113); where none can be had it writes Host-Cost: not had (why), and it never stops a commit.
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import { createHash } from 'node:crypto';
import { execFileSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';

const tool = (name) => new RegExp(`^node\\s+(\\S*[\\\\/])?${name}\\.mjs\\b`);
export const checkCommands = [
  ['dotnet test', /^dotnet\s+test\b/], ['tools tests', /^node\s+--test\b/], ['lint', tool('lint')], ['picked', tool('picked')],
  ['editor tests', tool('tests')], ['compile', tool('compile')], ['build', /^dotnet\s+build\b/], ['build', tool('build')],
  ['tour', tool('tour(-editor)?')], ['two players', tool('net')], ['bench', tool('bench')], ['guards', tool('guards')],
  ['golden', tool('golden')], ['views', tool('views')], ['sailing', tool('sailing')], ['playthrough', tool('playthrough')],
];
export const mergeCommands = [
  ['merge', /^git\s+(-C\s+\S+\s+)?merge\b/], ['rebase', /^git\s+(-C\s+\S+\s+)?rebase\b/], ['cherry-pick', /^git\s+(-C\s+\S+\s+)?cherry-pick\b/],
  ['stack', tool('stack')],
];

export const commandsIn = (cmd) => {
  const body = cmd.replace(/<<-?\s*['"]?(\w+)['"]?[^\n]*\n[\s\S]*?\n\1(\n|$)/g, '\n');
  return body.split(/\n|&&|\|\||;|\||\(|\)/).map((part) => part.trim().replace(/^((\w+=\S*|time|timeout\s+\S+|env)\s+)+/, '')).filter(Boolean);
};

const inside = (dir, root) => {
  if (typeof dir !== 'string') return false;
  const fold = (p) => (process.platform === 'win32' ? p.toLowerCase() : p);
  const rel = path.relative(fold(path.resolve(root)), fold(path.resolve(dir)));
  return rel === '' || (!rel.startsWith('..') && !path.isAbsolute(rel));
};

const names = (text, root) => {
  if (typeof text !== 'string') return false;
  const fold = (p) => (process.platform === 'win32' ? p.toLowerCase() : p);
  const said = fold(text), r = fold(path.resolve(root));
  for (let at = said.indexOf(r); at >= 0; at = said.indexOf(r, at + 1)) {
    const next = said[at + r.length];
    if (next === undefined || /[\s/\\'"`;:)]/.test(next)) return true;
  }
  return false;
};

export const worksIn = (o, root) => inside(o.cwd, root) || (Array.isArray(o.message?.content) && o.message.content.some((c) => c.type === 'tool_use'
  && (names(c.input?.command, root) || inside(c.input?.file_path, root) || inside(c.input?.path, root) || inside(c.input?.notebook_path, root))));

function* transcripts(dir, since) {
  let entries = [];
  try { entries = fs.readdirSync(dir, { withFileTypes: true }); } catch { return; }
  for (const e of entries) {
    const p = path.join(dir, e.name);
    if (e.isDirectory()) yield* transcripts(p, since);
    else if (e.name.endsWith('.jsonl') && fs.statSync(p).mtimeMs >= since) yield p;
  }
}

export function* linesOf(file, bytes = 1 << 24) {
  const fd = fs.openSync(file, 'r'), chunk = Buffer.allocUnsafe(bytes);
  let begun = [];
  try {
    for (let n; (n = fs.readSync(fd, chunk, 0, bytes, null)) > 0;) {
      let from = 0;
      for (let at = chunk.indexOf(10); at >= 0 && at < n; at = chunk.indexOf(10, from)) {
        yield begun.length ? Buffer.concat([...begun, chunk.subarray(from, at)]).toString('utf8') : chunk.toString('utf8', from, at);
        begun = [];
        from = at + 1;
      }
      if (from < n) begun.push(Buffer.from(chunk.subarray(from, n)));
    }
    if (begun.length) yield Buffer.concat(begun).toString('utf8');
  } finally { fs.closeSync(fd); }
}

const stamp = '"timestamp":"';
const newerThan = (line, iso) => {
  for (let at = line.indexOf(stamp); at >= 0; at = line.indexOf(stamp, at + stamp.length)) if (line.slice(at + stamp.length, at + stamp.length + iso.length) > iso) return true;
  return false;
};

const needed = (o) => ({
  isCompactSummary: o.isCompactSummary, subtype: o.subtype, isApiErrorMessage: o.isApiErrorMessage, type: o.type,
  message: o.message && { id: o.message.id, model: o.message.model, usage: o.message.usage,
    content: Array.isArray(o.message.content) ? o.message.content.map((c) => ({ type: c.type, id: c.id, tool_use_id: c.tool_use_id, is_error: c.is_error, input: { command: c.input?.command } })) : undefined },
});

function readSince(files, root, since, now) {
  const here = new Set(), lines = [], iso = new Date(since).toISOString(), folder = path.basename(path.resolve(root));
  const told = process.platform === 'win32' ? (l) => l.toLowerCase().includes(folder.toLowerCase()) : (l) => l.includes(folder);
  for (const file of files) for (const line of linesOf(file)) {
    const late = newerThan(line, iso);
    if (!late && !told(line)) continue;
    let o;
    try { o = JSON.parse(line); } catch { continue; }
    if (!o?.sessionId) continue;
    if (!here.has(o.sessionId) && worksIn(o, root)) here.add(o.sessionId);
    const t = Date.parse(o.timestamp);
    if (t > since && t <= now) lines.push({ file, t, session: o.sessionId, o: needed(o) });
  }
  return lines.filter((l) => here.has(l.session));
}

const kindOf = (cmd, kinds) => commandsIn(cmd).map((c) => kinds.find(([, re]) => re.test(c))?.[0]).find(Boolean);

export function measure({ config, root, since, now = Date.now() }) {
  const files = [...transcripts(path.join(config, 'projects'), since)];
  const replies = new Map(), calls = new Map(), failed = new Set();
  let compactions = 0, apiErrors = 0;
  for (const { file, t, o } of readSince(files, root, since, now)) {
    if (o.isCompactSummary || o.subtype === 'compact_boundary') compactions++;
    if (o.isApiErrorMessage || (o.type === 'system' && /api_error/i.test(o.subtype ?? ''))) apiErrors++;
    const m = o.message;
    if (o.type === 'assistant' && m?.usage) replies.set(m.id ?? `${file}:${t}`, { t, model: m.model, u: m.usage });
    if (!Array.isArray(m?.content)) continue;
    for (const c of m.content) {
      if (c.type === 'tool_use') calls.set(c.id, { cmd: typeof c.input?.command === 'string' ? c.input.command : '', start: t, end: t });
      if (c.type === 'tool_result') {
        const call = calls.get(c.tool_use_id);
        if (call) call.end = Math.max(call.end, t);
        if (c.is_error) failed.add(c.tool_use_id);
      }
    }
  }
  if (!replies.size) return null;
  const sum = { input: 0, write: 0, read: 0, output: 0 };
  const models = new Set();
  let first = now, peak = 0;
  for (const { t, model, u } of replies.values()) {
    const input = u.input_tokens ?? 0, write = u.cache_creation_input_tokens ?? 0, read = u.cache_read_input_tokens ?? 0;
    sum.input += input; sum.write += write; sum.read += read; sum.output += u.output_tokens ?? 0;
    peak = Math.max(peak, input + write + read);
    if (model && !model.startsWith('<')) models.add(model);
    first = Math.min(first, t);
  }
  const timed = (kinds) => {
    const counts = new Map();
    let ms = 0;
    for (const call of calls.values()) {
      const kind = kindOf(call.cmd, kinds);
      if (!kind) continue;
      counts.set(kind, (counts.get(kind) ?? 0) + 1);
      ms += call.end - call.start;
    }
    return { minutes: ms / 60000, counts: [...counts].map(([k, n]) => `${k} x${n}`).join(', ') || 'none' };
  };
  return { replies: replies.size, sum, models: [...models], peak, minutes: Math.max(1, Math.round((now - first) / 60000)), calls: calls.size, failed: failed.size, checks: timed(checkCommands), merging: timed(mergeCommands), compactions, apiErrors };
}

const n = (x) => x.toLocaleString('en-US');
const mins = (x) => (x < 10 ? x.toFixed(1) : String(Math.round(x)));
const plural = (k, word) => `${k} ${word}${k > 1 ? 's' : ''}`;

export function trailers(m, { role = 'Host', name, account }) {
  const trouble = [m.compactions && plural(m.compactions, 'compaction'), m.apiErrors && plural(m.apiErrors, 'API error')].filter(Boolean);
  return [
    `${role}: ${name}`,
    ...(account ? [`${role}-Account: ${account}`] : []),
    `${role}-Time: ${m.minutes} min`,
    `${role}-Tokens: ${n(m.sum.input + m.sum.write + m.sum.output)} new + ${n(m.sum.read)} cache read (input ${n(m.sum.input)}, cache write ${n(m.sum.write)}, output ${n(m.sum.output)}; ${m.replies} replies; ${m.models.join(', ') || 'no model'})`,
    `${role}-Context: peak ${n(m.peak)}`,
    `${role}-Tools: ${m.calls} calls, ${m.failed} failed`,
    `${role}-Checks: ${mins(m.checks.minutes)} min (${m.checks.counts})`,
    `${role}-Merging: ${mins(m.merging.minutes)} min (${m.merging.counts})`,
    ...(trouble.length ? [`${role}-Trouble: ${trouble.join(', ')}`] : []),
  ];
}

export function whyNotHad(env, config) {
  if (!env.CLAUDECODE) return 'no Claude Code session made this commit: a person, or a tool run outside one';
  const where = env.CLAUDE_CODE_REMOTE ? 'a cloud session' : env.CLAUDE_CODE_ENTRYPOINT ? `a ${env.CLAUDE_CODE_ENTRYPOINT} session` : 'a Claude Code session';
  return `${where} keeps no transcript for this clone under ${path.join(config, 'projects')} since the last commit (a subagent's work shows only in its parent's transcript; one driven from claude.ai may keep none here)`;
}

export function appendTrailers(msg, lines) {
  const text = msg.replace(/\s+$/, '');
  const lastPara = text.split(/\n\s*\n/).pop();
  const sep = /^[\w-]+: /m.test(lastPara) && text.includes('\n\n') ? '\n' : '\n\n';
  return text + sep + lines.join('\n') + '\n';
}

export const alreadyCosted = (msg) => /^(Host|Worker|Coordinator)-(Tokens|Cost): /m.test(msg);

export function machineName(env = process.env, platform = process.platform) {
  if (env.COMMIT_COST_NAME) return env.COMMIT_COST_NAME;
  if (env.CLAUDE_CODE_REMOTE) return 'cloud';
  return platform === 'win32' ? 'boat-pc' : platform === 'darwin' ? 'mac' : os.hostname();
}

function account(home) {
  try {
    const local = path.join(home, '.local', 'bin', 'claude');
    const s = JSON.parse(execFileSync(fs.existsSync(local) ? local : 'claude', ['auth', 'status'], { encoding: 'utf8', timeout: 10000, stdio: ['ignore', 'pipe', 'ignore'], shell: process.platform === 'win32' }));
    if (!s.subscriptionType && !s.orgId) return null;
    return `${s.subscriptionType ?? '?'}${s.orgId ? ` (org ${s.orgId.slice(0, 8)})` : ''}`;
  } catch { return null; }
}

function lastCommitTime(root) {
  try { return Number(execFileSync('git', ['-C', root, 'log', '-1', '--format=%ct'], { encoding: 'utf8', stdio: ['ignore', 'pipe', 'ignore'] }).trim()) * 1000 || 0; } catch { return 0; }
}

function main(msgFile) {
  const env = process.env;
  const role = env.COMMIT_COST_ROLE || 'Host';
  const home = os.homedir();
  const config = env.CLAUDE_CONFIG_DIR || path.join(home, '.claude');
  const root = env.COMMIT_COST_ROOT || execFileSync('git', ['rev-parse', '--show-toplevel'], { encoding: 'utf8' }).trim();
  const msg = fs.readFileSync(msgFile, 'utf8');
  if (alreadyCosted(msg)) return;
  const stateFile = path.join(config, `.commit-cost-${createHash('sha1').update(path.resolve(root)).digest('hex').slice(0, 12)}.txt`);
  let since = Number(env.COMMIT_COST_SINCE) || lastCommitTime(root) || Date.now() - os.uptime() * 1000;
  try { since = Math.max(since, Number(fs.readFileSync(stateFile, 'utf8')) || 0); } catch { }
  const m = measure({ config, root, since });
  const lines = m ? trailers(m, { role, name: machineName(env), account: account(home) }) : [`${role}: ${machineName(env)}`, `${role}-Cost: not had (${whyNotHad(env, config)})`];
  fs.writeFileSync(msgFile, appendTrailers(msg, lines));
  if (m) { fs.mkdirSync(path.dirname(stateFile), { recursive: true }); fs.writeFileSync(stateFile, String(Date.now())); }
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  if (!process.argv[2] || process.argv[2] === '--help' || process.argv[2] === '-h') { console.log('node tools/telemetry/commit-cost.mjs <commit message file>   (the prepare-commit-msg hook runs it; install: node tools/work/lint-install.mjs)'); process.exit(0); }
  try { main(process.argv[2]); } catch (e) { console.error(`commit-cost: ${e.message}; no cost trailers written`); }
}
