// A task kept as an issue (tools/lib/tasks.mjs, T72): written and read back with nothing lost, and the backlog's checks over the issues (node --test tools).
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { bodyOf, labelsOf, titleOf, taskOfIssue, idOfTitle, writeupOf } from './tasks.mjs';
import { problems, orderAfter, doneWhenLines } from '../work/backlog.mjs';

const row = { id: 'B07', name: 'The storm looks like a storm (the user)', group: 'M1', size: 'M', status: 'blocked', who: 'builder', lane: 'pc', by: 'pc2', needs: ['B05', 'B06'], waits: 'a picture', spec: 'docs/backlog/B07-the-storm-looks-it.md', order: 120 };
const writeup = '## Goal\n\nA storm.\n\n## Done when\n\n- one\n- two\n\n## Not in this task\n\n- three';
const issue = (t, w = writeup, extra = {}) => ({ number: 9, state: t.status === 'done' ? 'CLOSED' : 'OPEN', title: titleOf(t), body: bodyOf(t, { numberOf: (id) => ({ B05: 3, B06: 4 })[id], writeup: w, pictures: '**Pictures:** a link' }), labels: [...labelsOf(t), 'theme:sea-sky'], milestone: { title: 'M1. The demo holds up' }, parent: { number: 2 }, ...extra });

test('every field of a row comes back from its issue', () => {
  const t = taskOfIssue(issue(row));
  for (const k of ['id', 'name', 'group', 'size', 'status', 'who', 'lane', 'by', 'needs', 'waits', 'spec', 'order']) assert.deepEqual(t[k], row[k], k);
  assert.equal(t.writeup, writeup);
  assert.equal(t.parent, 2);
  assert.equal(idOfTitle(titleOf(row)), 'B07');
});

test('the needs are shown as links to their issues and the labels say the status, size, who, machine and taker', () => {
  const i = issue(row);
  assert.match(i.body, /\*\*Needs:\*\* #3 \(B05\), #4 \(B06\)/);
  assert.deepEqual(labelsOf(row), ['type:task', 'status:blocked', 'size:M', 'who:builder', 'machine:pc', 'by:pc2', 'asked-by-the-user']);
});

test('a chore carries kind:chore, and its kind comes back from its issue (T142)', () => {
  const chore = { ...row, kind: 'chore' };
  assert.ok(labelsOf(chore).includes('kind:chore'));
  assert.ok(!labelsOf(row).some((l) => l.startsWith('kind:')));
  assert.equal(taskOfIssue(issue(chore)).kind, 'chore');
  assert.equal(taskOfIssue(issue(row)).kind, undefined);
});

test('a long name is cut in the title only', () => {
  const t = { ...row, name: 'x'.repeat(250) };
  assert.ok(titleOf(t).length < 210);
  assert.equal(taskOfIssue(issue(t)).name.length, 250);
});

test('a task with no write-up reads back with none, and one in an ADR names it', () => {
  assert.equal(writeupOf(bodyOf({ ...row, spec: null }, {})), '');
  assert.match(bodyOf({ ...row, spec: 'docs/design/adr/0037-islands-are-alive.md' }, {}), /docs\/design\/adr\/0037/);
});

test("the write-up's Done when is counted inside the write-up only", () => {
  assert.equal(doneWhenLines(issue(row, '## Done when\n\n- a\n- b').body), 2);
});

const data = () => {
  const tasks = [
    taskOfIssue(issue({ ...row, id: 'B05', needs: [], status: 'done', order: 10 }, writeup, { number: 3 })),
    taskOfIssue(issue({ ...row, id: 'B06', needs: [], status: 'ready', order: 20 }, writeup, { number: 4 })),
    taskOfIssue(issue({ ...row, status: 'ready' })),
  ];
  return { tasks, tree: [{ number: 2, type: 'feature', parent: 1 }, { number: 1, type: 'epic', parent: null }] };
};

test('the checks pass on a sound backlog, and find an open task under no feature, a task in two issues and an unknown need', () => {
  assert.deepEqual(problems(data()), []);
  const d = data();
  d.tasks[1].parent = 1;
  d.tasks.push({ ...d.tasks[2], number: 12 });
  d.tasks[0].needs = ['Z9'];
  const bad = problems(d).join('\n');
  assert.match(bad, /B06 \(#4\) is open and under no feature/);
  assert.match(bad, /B07: in two issues, #9 and #12/);
  assert.match(bad, /B05: needs Z9, which is not a task/);
});

test('a ready task with no write-up and one with seven Done when lines fail', () => {
  const d = data();
  d.tasks[1].writeup = '';
  delete d.tasks[1].spec;
  d.tasks[2].writeup = '## Done when\n\n' + Array.from({ length: 7 }, (_, i) => `- ${i}`).join('\n');
  const bad = problems(d).join('\n');
  assert.match(bad, /B06: ready for a builder with no write-up/);
  assert.match(bad, /B07: its write-up's "Done when" has 7 lines/);
});

test('a new task put after another takes the place between it and the next', () => {
  const d = data();
  assert.equal(orderAfter(d, 'B05'), 15);
  assert.equal(orderAfter(d, 'B07'), 130);
  assert.equal(orderAfter(d, 'Q1'), null);
});
