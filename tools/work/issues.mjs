#!/usr/bin/env node
// The backlog's tree and board on GitHub (T72): the themes, epics and features over the task issues, the project board's cards, and the ideas inbox.
import { repo, gh, graphql, pause, backlog } from '../lib/tasks.mjs';
import { problems } from './backlog.mjs';

const PROJECT = 4;
const STATUS = [['Ideas', 'PURPLE'], ['Later', 'GRAY'], ['Waiting on the user', 'RED'], ['Blocked', 'ORANGE'], ['Ready', 'BLUE'], ['In progress', 'YELLOW'], ['Done', 'GREEN']];
const COLUMN = { later: 'Later', decide: 'Waiting on the user', blocked: 'Blocked', ready: 'Ready', doing: 'In progress', done: 'Done' };

function ideas() {
  const list = JSON.parse(gh(['issue', 'list', '--label', 'idea', '--state', 'open', '--limit', '200', '--json', 'number,title,labels,createdAt']));
  for (const i of list.reverse()) console.log(`#${i.number}  ${i.createdAt.slice(0, 10)}  ${i.title}${i.labels.some((l) => l.name === 'needs-grooming') ? '' : '  (groomed, kept as an idea)'}`);
  console.log(`${list.length} idea(s) waiting`);
}

function idea(text, more) {
  const r = JSON.parse(gh(['api', '-X', 'POST', `repos/${repo()}/issues`, '--input', '-'], JSON.stringify({ title: `Idea: ${text}`, body: `${more || text}\n\n---\n_An idea, not yet a task. Grooming makes it one or more task issues under a feature (\`node tools/work/backlog.mjs add\`), or closes it with the reason._`, labels: ['idea', 'needs-grooming'] })));
  console.log(`#${r.number} ${r.html_url}`);
}

function groomed(number, where) {
  const data = backlog();
  const known = where.split(',').map((id) => { const t = data.tasks.find((x) => x.id === id); return t ? `#${t.number} (${id})` : id; }).join(', ');
  gh(['issue', 'comment', number, '--body', `Groomed into the backlog: ${known}.`]);
  gh(['issue', 'edit', number, '--remove-label', 'needs-grooming', '--add-label', 'groomed']);
  gh(['issue', 'close', number]);
  console.log(`#${number} closed as groomed into ${known}`);
}

function options(project, fields, name, wanted) {
  const input = wanted.map(([n, color]) => ({ name: n, color: color ?? 'GRAY', description: '' }));
  const f = fields.find((x) => x.name === name);
  const pick = 'projectV2Field { ... on ProjectV2SingleSelectField { id options { id name } } }';
  if (f && f.options && wanted.every(([n], i) => f.options[i]?.name === n) && f.options.length === wanted.length) return f;
  if (f) return graphql(`mutation($f: ID!, $o: [ProjectV2SingleSelectFieldOptionInput!]) { updateProjectV2Field(input: { fieldId: $f, singleSelectOptions: $o }) { ${pick} } }`, { f: f.id, o: input }).updateProjectV2Field.projectV2Field;
  return graphql(`mutation($p: ID!, $n: String!, $o: [ProjectV2SingleSelectFieldOptionInput!]) { createProjectV2Field(input: { projectId: $p, dataType: SINGLE_SELECT, name: $n, singleSelectOptions: $o }) { ${pick} } }`, { p: project, n: name, o: input }).createProjectV2Field.projectV2Field;
}

function items(owner) {
  const out = new Map();
  let after = null;
  for (;;) {
    const d = graphql(`query($o: String!, $n: Int!, $a: String) { user(login: $o) { projectV2(number: $n) { items(first: 100, after: $a) { pageInfo { hasNextPage endCursor } nodes { id content { ... on Issue { number } } fieldValues(first: 10) { nodes { ... on ProjectV2ItemFieldSingleSelectValue { name field { ... on ProjectV2SingleSelectField { name } } } } } } } } } }`, { o: owner, n: PROJECT, a: after });
    const page = d.user.projectV2.items;
    for (const i of page.nodes) {
      if (!i.content?.number) continue;
      const values = Object.fromEntries(i.fieldValues.nodes.filter((v) => v.field).map((v) => [v.field.name, v.name]));
      out.set(i.content.number, { id: i.id, values });
    }
    if (!page.pageInfo.hasNextPage) return out;
    after = page.pageInfo.endCursor;
  }
}

function board() {
  const data = backlog();
  const owner = repo().split('/')[0];
  const p = graphql('query($o: String!, $n: Int!) { user(login: $o) { projectV2(number: $n) { id fields(first: 50) { nodes { ... on ProjectV2SingleSelectField { id name options { id name } } ... on ProjectV2FieldCommon { id name } } } } } }', { o: owner, n: PROJECT }).user.projectV2;
  const node = (n) => data.tree.find((x) => x.number === n);
  const epics = data.tree.filter((n) => n.type === 'epic');
  const themes = data.tree.filter((n) => n.type === 'theme');
  const bare = (title) => title.replace(/^(Theme|Epic|Feature): /, '');
  const status = options(p.id, p.fields.nodes, 'Status', STATUS);
  const epic = options(p.id, p.fields.nodes, 'Epic', epics.map((e) => [bare(e.title).slice(0, 60)]));
  const theme = options(p.id, p.fields.nodes, 'Theme', themes.map((t) => [bare(t.title), 'GREEN']));
  const opt = (f, name) => f.options.find((o) => o.name === name)?.id;
  const have = items(owner);
  const cards = data.tasks.map((t) => {
    const fe = node(t.parent);
    const ep = fe && node(fe.parent);
    const th = ep && node(ep.parent);
    return { number: t.number, nodeId: t.nodeId, Status: COLUMN[t.status], Epic: ep ? bare(ep.title).slice(0, 60) : null, Theme: th ? bare(th.title) : null };
  });
  const ideaIssues = JSON.parse(gh(['issue', 'list', '--label', 'idea', '--state', 'all', '--limit', '500', '--json', 'number,id,state']));
  for (const i of ideaIssues) if (i.state === 'OPEN' || have.has(i.number)) cards.push({ number: i.number, nodeId: i.id, Status: i.state === 'OPEN' ? 'Ideas' : 'Done' });
  let put = 0, set = 0;
  for (const c of cards) {
    let item = have.get(c.number);
    if (!item) {
      if (c.Status === 'Done' && !c.Epic) continue;
      item = { id: graphql('mutation($p: ID!, $c: ID!) { addProjectV2ItemById(input: { projectId: $p, contentId: $c }) { item { id } } }', { p: p.id, c: c.nodeId }).addProjectV2ItemById.item.id, values: {} };
      put++;
    }
    const parts = [];
    for (const [name, f] of [['Status', status], ['Epic', epic], ['Theme', theme]]) {
      if (!c[name] || item.values[name] === c[name] || !opt(f, c[name])) continue;
      parts.push(`${name.toLowerCase()}: updateProjectV2ItemFieldValue(input: { projectId: "${p.id}", itemId: "${item.id}", fieldId: "${f.id}", value: { singleSelectOptionId: "${opt(f, c[name])}" } }) { clientMutationId }`);
    }
    if (parts.length) { graphql(`mutation { ${parts.join(' ')} }`); set++; pause(250); }
  }
  console.log(`${put} cards put on the board, ${set} set; https://github.com/users/${owner}/projects/${PROJECT}`);
}

const [cmd, ...rest] = process.argv.slice(2);
if (cmd === 'check') {
  const data = backlog({ offline: rest.includes('--offline') });
  const bad = problems(data);
  if (bad.length) { console.error(bad.join('\n')); process.exit(1); }
  const count = (t) => data.tree.filter((n) => n.type === t).length;
  console.log(`${count('theme')} themes, ${count('epic')} epics, ${count('feature')} features, ${data.tasks.filter((t) => t.status !== 'done').length} open tasks, every one under a feature`);
} else if (cmd === 'board') board();
else if (cmd === 'ideas') ideas();
else if (cmd === 'idea' && rest[0]) idea(rest[0], rest[1]);
else if (cmd === 'groomed' && rest[1]) groomed(rest[0], rest[1]);
else {
  console.log('node tools/work/issues.mjs check [--offline] | board | ideas | idea "<a line>" ["<more>"] | groomed <issue number> <task ids, comma separated>\n(the tree: node tools/work/backlog.mjs tree)');
  process.exit(cmd ? 1 : 0);
}
