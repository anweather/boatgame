// The git flow's branch names (T137, D54): the base read from one place, a task's branch feature/ or bugfix/ by the rule.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { developBranch, developTip, mainBranch, branchFor, kindOf, slugOf, hotfixBranch, releaseBranch, isWorkBranch, retiredPattern, retiredBranches } from './branches.mjs';

test('the development line is develop and releases are main', () => {
  assert.equal(developBranch, 'develop');
  assert.equal(developTip, 'origin/develop');
  assert.equal(mainBranch, 'main');
});

test('a task found by someone is a bugfix, any other a feature', () => {
  assert.equal(kindOf({ id: 'F30', name: "An afternoon storm's haze over the horizon is not burnt out to white (found by the PC)" }), 'bugfix');
  assert.equal(kindOf({ id: 'B237', name: 'The boats made of kit parts, not bare cubes (found by B232)' }), 'bugfix');
  assert.equal(kindOf({ id: 'R06', name: 'Each module has its own small scene (the user)' }), 'feature');
  assert.equal(kindOf({ id: 'T137', name: 'Git flow: the tools name develop' }), 'feature');
});

test("a task's branch is its prefix, its id and the first words of its name", () => {
  assert.equal(branchFor({ id: 'T137', name: 'Git flow: the tools, the skills and the docs name main, develop' }), 'feature/T137-git-flow-the-tools-the-skills');
  assert.equal(branchFor({ id: 'F30', name: "An afternoon storm's haze over the horizon (found by the PC)" }), 'bugfix/F30-an-afternoon-storm-s-haze-over');
  assert.equal(slugOf('(the user)'), 'task');
  assert.equal(hotfixBranch('The launcher crashes'), 'hotfix/the-launcher-crashes');
  assert.equal(releaseBranch('0.0.14'), 'release/0.0.14');
});

test('work branches are told from the lines, and the retired lines are matched', () => {
  assert.ok(isWorkBranch('feature/T137-git-flow'));
  assert.ok(isWorkBranch('origin/bugfix/F30-x'));
  assert.ok(!isWorkBranch('develop'));
  assert.ok(!isWorkBranch('main'));
  for (const b of retiredBranches) assert.ok(retiredPattern.test(`on ${b}-2026`));
  assert.ok(!retiredPattern.test('on develop'));
});
