// A task of the backlog as a GitHub issue (T72): its title, labels, milestone and body read and written, the issues fetched into a cache the reads use without a network.
import { execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

export const root = join(dirname(fileURLToPath(import.meta.url)), '..', '..');
export const cacheFile = process.env.BACKLOG_CACHE || join(root, '.cache', 'backlog.json');
export const statuses = ['ready', 'doing', 'done', 'blocked', 'decide', 'later'];
export const lanes = ['pc', 'mac'];
export const people = ['builder', 'curator', 'user', 'mac'];
export const takers = { pc: 'pc', pc2: 'pc', mac: 'mac' };
export const groups = [
  { id: 'process', name: 'How we work' },
  { id: 'M1', name: 'M1. A solid evening' },
  { id: 'M2', name: 'M2. A reason to play' },
  { id: 'M3', name: 'M3. Finding your way by sky and sea' },
  { id: 'M4', name: 'M4. Far places worth the trip' },
  { id: 'M5', name: 'M5. A living land' },
  { id: 'later', name: 'Later' },
];
export const draftLabel = 'type:draft-task';
export const managedLabel = /^(type|status|machine|size|who|by):|^(asked-by-the-user|waits-on-the-user)$/;
const HEAD = /^<!-- task (\{.*?\}) -->/;
const WRITEUP = '<!-- write-up -->';
const WRITEUP_END = '<!-- /write-up -->';

export const idOfBody = (body) => { const h = String(body ?? '').match(HEAD); try { return h ? JSON.parse(h[1]).id ?? null : null; } catch { return null; } };
export const idOfIssue = (i) => idOfBody(i.body) ?? idOfTitle(i.title ?? '');
export const idOfTitle = (title) => title.match(/\[([A-Z]+\d+[a-z]?)\]\s*$/)?.[1] ?? null;
export const titleOf = (t) => `${t.name.length > 200 ? t.name.slice(0, 197) + '...' : t.name} [${t.id}]`;
export const groupName = (id) => groups.find((g) => g.id === id)?.name ?? id;
export const groupOfMilestone = (title) => groups.find((g) => g.name === title)?.id ?? null;

export function labelsOf(t) {
  const l = ['type:task', `status:${t.status}`, `size:${t.size}`, `who:${t.who}`];
  if (t.lane) l.push(`machine:${t.lane}`);
  if (t.by) l.push(`by:${t.by}`);
  if (t.kind) l.push(`kind:${t.kind}`);
  if (/the user/.test(t.name)) l.push('asked-by-the-user');
  if (t.status === 'decide' || t.who === 'user') l.push('waits-on-the-user');
  return l;
}

export function bodyOf(t, { numberOf = () => null, writeup = null, pictures = null } = {}) {
  const head = { id: t.id, order: t.order, needs: t.needs ?? [], waits: t.waits ?? null, spec: t.spec ?? null };
  const needs = head.needs.map((id) => (numberOf(id) ? `#${numberOf(id)} (${id})` : id)).join(', ') || 'nothing';
  const facts = [`**Size:** ${t.size}`, `**Who:** ${t.who}`, t.lane ? `**Machine:** ${t.lane}` : '', `**Milestone:** ${groupName(t.group)}`, `**Needs:** ${needs}`].filter(Boolean).join(' · ');
  const parts = [`<!-- task ${JSON.stringify(head)} -->`, t.name, facts];
  if (t.waits) parts.push(`_Waits on: ${t.waits}_`);
  let text = writeup?.trim();
  if (!text) text = t.spec && !t.spec.startsWith('docs/backlog/') ? `The write-up is \`${t.spec}\` in the repository.` : '_No write-up._';
  parts.push(`${WRITEUP}\n\n${text}\n\n${WRITEUP_END}`);
  if (pictures) parts.push(pictures);
  return parts.join('\n\n') + '\n';
}

export function writeupOf(body) {
  const a = body.indexOf(WRITEUP);
  const b = body.indexOf(WRITEUP_END);
  if (a < 0 || b < a) return '';
  const text = body.slice(a + WRITEUP.length, b).trim();
  return text === '_No write-up._' ? '' : text;
}

export function taskOfIssue(issue) {
  const head = issue.body?.match(HEAD);
  if (!head) return null;
  const h = JSON.parse(head[1]);
  const labels = issue.labels.map((l) => (typeof l === 'string' ? l : l.name));
  const label = (k) => labels.find((l) => l.startsWith(k + ':'))?.slice(k.length + 1);
  const after = issue.body.slice(head[0].length).trimStart();
  const t = {
    id: h.id,
    name: after.split('\n')[0],
    group: groupOfMilestone(issue.milestone?.title ?? '') ?? 'later',
    size: label('size') ?? 'S',
    status: label('status') ?? (issue.state.toLowerCase() === 'closed' ? 'done' : 'later'),
    who: label('who') ?? 'builder',
    needs: h.needs ?? [],
    order: h.order ?? 0,
    number: issue.number,
    parent: issue.parent?.number ?? null,
  };
  if (label('machine')) t.lane = label('machine');
  if (label('by')) t.by = label('by');
  if (label('kind')) t.kind = label('kind');
  if (label('priority')) t.priority = label('priority');
  if (h.waits) t.waits = h.waits;
  if (h.spec) t.spec = h.spec;
  t.writeup = writeupOf(issue.body);
  return t;
}

export function gh(args, input) {
  const stand = process.env.BACKLOG_GH;
  if (stand) return execFileSync(process.execPath, [stand, ...args], { cwd: root, input, encoding: 'utf8', maxBuffer: 256 * 1024 * 1024, stdio: ['pipe', 'pipe', 'pipe'] });
  return execFileSync('gh', args, { cwd: root, input, encoding: 'utf8', maxBuffer: 256 * 1024 * 1024, stdio: ['pipe', 'pipe', 'pipe'] });
}

export function pause(ms) {
  Atomics.wait(new Int32Array(new SharedArrayBuffer(4)), 0, 0, ms);
}

export function api(method, path, body, { made = null, again = method !== 'POST' } = {}) {
  for (let tries = 0; ; tries++) {
    try {
      const out = gh(['api', '-X', method, path, ...(body ? ['--input', '-'] : [])], body ? JSON.stringify(body) : undefined);
      return out.trim() ? JSON.parse(out) : null;
    } catch (e) {
      const said = String(e.stderr || e.message);
      const busy = /secondary rate limit|rate limit|abuse|HTTP 429|was submitted too quickly/i.test(said);
      const fault = /HTTP 5\d\d/i.test(said);
      if (tries < 12 && fault && made) {
        const found = made();
        if (found) return found;
      }
      if (tries < 12 && (busy || (fault && (again || made)))) {
        console.error(`GitHub said wait (${said.trim().split('\n')[0].slice(0, 120)}); waiting ${60 * (tries + 1)} s`);
        pause(60000 * (tries + 1));
        if (fault && made) {
          const found = made();
          if (found) return found;
        }
        continue;
      }
      throw e;
    }
  }
}

export function graphql(query, variables = {}) {
  for (let tries = 0; ; tries++) {
    try {
      const r = JSON.parse(gh(['api', 'graphql', '--input', '-'], JSON.stringify({ query, variables })));
      if (r.errors) throw new Error(JSON.stringify(r.errors).slice(0, 400));
      return r.data;
    } catch (e) {
      if (tries < 5 && /rate limit|HTTP 5\d\d|timeout|ECONNRESET/i.test(String(e.stderr || e.message))) { pause(30000 * (tries + 1)); continue; }
      throw e;
    }
  }
}

export const graphqlRefused = (e) => /graphql/i.test(String(e?.stderr || e?.message)) && /HTTP 403|not available|forbidden/i.test(String(e?.stderr || e?.message));

export function repoOfRemote(url) {
  const m = String(url).trim().replace(/\.git$/, '').replace(/\/+$/, '').match(/(?:github\.com[/:]|\/git\/)([^/:@\s]+)\/([^/:@\s]+)$/);
  return m ? `${m[1]}/${m[2]}` : null;
}

function remoteUrl() {
  try { return execFileSync('git', ['remote', 'get-url', 'origin'], { cwd: root, encoding: 'utf8', stdio: ['ignore', 'pipe', 'ignore'] }); } catch { return ''; }
}

let repoName = '';
export const repo = () => (repoName ||= repoOfRemote(remoteUrl()) ?? gh(['repo', 'view', '--json', 'nameWithOwner', '--jq', '.nameWithOwner']).trim());

const ISSUE_FIELDS = 'number id databaseId title state body milestone { title } labels(first: 40) { nodes { name } } parent { number }';
let graphqlWorks = true;

function fetchLabelledByGraphql(label, fields) {
  const [owner, name] = repo().split('/');
  const out = [];
  let after = null;
  for (;;) {
    const d = graphql(`query($o: String!, $n: String!, $a: String, $l: [String!]) { repository(owner: $o, name: $n) { issues(first: 50, after: $a, labels: $l, states: [OPEN, CLOSED]) { pageInfo { hasNextPage endCursor } nodes { ${fields} } } } }`, { o: owner, n: name, a: after, l: [label] });
    const page = d.repository.issues;
    out.push(...page.nodes.map((i) => ({ ...i, labels: i.labels.nodes.map((l) => l.name) })));
    if (!page.pageInfo.hasNextPage) return out;
    after = page.pageInfo.endCursor;
  }
}

export const issueOfRest = (i) => ({
  number: i.number,
  id: i.node_id,
  databaseId: i.id,
  title: i.title,
  state: String(i.state).toUpperCase(),
  body: i.body ?? '',
  milestone: i.milestone ? { title: i.milestone.title } : null,
  labels: i.labels.map((l) => (typeof l === 'string' ? l : l.name)),
  parent: i.parent_issue_url ? { number: Number(i.parent_issue_url.split('/').pop()) } : null,
});

export function recentIssues(label, since, state = 'all') {
  const out = [];
  for (let page = 1; ; page++) {
    const got = api('GET', `repos/${repo()}/issues?labels=${encodeURIComponent(label)}&state=${state}&since=${encodeURIComponent(since)}&per_page=100&page=${page}`);
    out.push(...got.filter((i) => !i.pull_request));
    if (got.length < 100) return out;
  }
}

function fetchLabelledByRest(label) {
  const out = [];
  for (let page = 1; ; page++) {
    const got = api('GET', `repos/${repo()}/issues?labels=${encodeURIComponent(label)}&state=all&per_page=100&page=${page}`);
    out.push(...got.filter((i) => !i.pull_request).map(issueOfRest));
    if (got.length < 100) return out;
  }
}

function fetchLabelled(label, fields) {
  if (graphqlWorks) {
    try { return fetchLabelledByGraphql(label, fields); } catch (e) {
      if (!graphqlRefused(e)) throw e;
      graphqlWorks = false;
    }
  }
  return fetchLabelledByRest(label);
}

export function fetchAll() {
  const issues = fetchLabelled('type:task', ISSUE_FIELDS);
  const tree = ['type:theme', 'type:epic', 'type:feature'].flatMap((l) => fetchLabelled(l, 'number title state labels(first: 10) { nodes { name } } parent { number }'));
  const tasks = [];
  const odd = [];
  for (const i of issues) {
    const t = taskOfIssue(i);
    if (t) tasks.push({ ...t, nodeId: i.id, databaseId: i.databaseId });
    else odd.push(`#${i.number} ${i.title.slice(0, 80)}: a task's issue with no head`);
  }
  tasks.sort((a, b) => a.order - b.order || a.number - b.number);
  const nodes = tree.map((n) => ({ number: n.number, title: n.title, type: n.labels.find((l) => l.startsWith('type:')).slice(5), theme: n.labels.find((l) => l.startsWith('theme:')) ?? null, state: n.state, parent: n.parent?.number ?? null }));
  const data = { fetched: new Date().toISOString(), repo: repo(), tasks, tree: nodes, odd };
  mkdirSync(dirname(cacheFile), { recursive: true });
  writeFileSync(cacheFile, JSON.stringify(data));
  return data;
}

export function loadCache() {
  if (!existsSync(cacheFile)) return null;
  return JSON.parse(readFileSync(cacheFile, 'utf8'));
}

export function saveCache(data) {
  mkdirSync(dirname(cacheFile), { recursive: true });
  writeFileSync(cacheFile, JSON.stringify(data));
}

export function backlog({ offline = false } = {}) {
  if (!offline) {
    try {
      return fetchAll();
    } catch (e) {
      const kept = loadCache();
      if (!kept) throw e;
      console.error(`could not read the issues (${String(e.stderr || e.message).split('\n')[0].slice(0, 120)}); using the copy fetched ${kept.fetched}`);
      return kept;
    }
  }
  const kept = loadCache();
  if (!kept) throw new Error('no copy of the backlog yet: node tools/work/backlog.mjs fetch');
  return kept;
}

export function milestones() {
  const have = api('GET', `repos/${repo()}/milestones?state=all&per_page=100`);
  const out = {};
  for (const g of groups) {
    const m = have.find((x) => x.title === g.name) ?? api('POST', `repos/${repo()}/milestones`, { title: g.name });
    out[g.id] = m.number;
  }
  return out;
}

export function ensureLabels(names) {
  const have = new Set(JSON.parse(gh(['label', 'list', '--limit', '500', '--json', 'name'])).map((l) => l.name));
  const colour = { kind: 'c2e0c6', type: '5319e7', theme: '0e8a16', status: 'fbca04', machine: 'c5def5', size: 'd4c5f9', who: 'bfdadc', by: 'ededed' };
  for (const name of new Set(names)) {
    if (have.has(name)) continue;
    gh(['label', 'create', name, '--color', colour[name.split(':')[0]] ?? (name.startsWith('waits') ? 'd93f0b' : '1d76db'), '--force']);
    have.add(name);
  }
}

const STATUS_COLUMN = { later: 'Later', decide: 'Waiting on the user', blocked: 'Blocked', ready: 'Ready', doing: 'In progress', done: 'Done' };

export function moveCard(nodeId, status, projectNumber = 4) {
  const owner = repo().split('/')[0];
  const p = graphql('query($o: String!, $n: Int!) { user(login: $o) { projectV2(number: $n) { id field(name: "Status") { ... on ProjectV2SingleSelectField { id options { id name } } } } } }', { o: owner, n: projectNumber }).user.projectV2;
  const option = p.field.options.find((o) => o.name === STATUS_COLUMN[status]);
  if (!option) return false;
  const item = graphql('mutation($p: ID!, $c: ID!) { addProjectV2ItemById(input: { projectId: $p, contentId: $c }) { item { id } } }', { p: p.id, c: nodeId }).addProjectV2ItemById.item.id;
  graphql('mutation($p: ID!, $i: ID!, $f: ID!, $o: String!) { updateProjectV2ItemFieldValue(input: { projectId: $p, itemId: $i, fieldId: $f, value: { singleSelectOptionId: $o } }) { clientMutationId } }', { p: p.id, i: item, f: p.field.id, o: option.id });
  return true;
}

export function setLabels(number, wanted) {
  const now = api('GET', `repos/${repo()}/issues/${number}`);
  const own = now.labels.map((l) => l.name).filter((l) => !managedLabel.test(l));
  return api('PATCH', `repos/${repo()}/issues/${number}`, { labels: [...new Set([...wanted, ...own])] });
}
