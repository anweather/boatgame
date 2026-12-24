// A new behaviour laid out: the same rows the checks make themselves, a name taken or a module without tests refused with nothing written, and a component that only calls (the rule against components that decide finds nothing in it).
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';
import { cards } from '../rule-page/serve.mjs';
import { decidingFindings } from '../work/rules/deciding.mjs';
import { gameModulesText, readGameModules } from '../lib/testprojects.mjs';
import { plan } from './new-rule.mjs';

const root = join(dirname(fileURLToPath(import.meta.url)), '../..');

test('it writes the rule, its test, the component and every row they need', () => {
  const { files, project, where } = plan('RuleTried', 'Life', 'It lifts off before you touch it');
  assert.equal(project, 'core/Tests.Life');
  assert.equal(where, 'life');
  const S = 'unity/Assets/Boat/Scripts/Life/RuleTried';
  assert.deepEqual([...files.keys()].slice(0, 5), [`${S}.cs`, `${S}.cs.meta`, 'core/Tests.Life/RuleTriedTests.cs', `${S}Shown.cs`, `${S}Shown.cs.meta`]);
  for (const f of ['core/World/World.csproj', 'core/Tests.props', 'core/GameModules.props', 'tools/crossing/crosses.txt', 'tools/rule-page/cards.txt']) {
    const before = readFileSync(join(root, f), 'utf8').split('\n'), after = files.get(f).split('\n'), added = after.filter((l) => !before.includes(l));
    assert.equal(added.length, 1, `${f}: ${added.length} lines added`);
    assert.match(added[0], /RuleTried/);
  }
  assert.deepEqual(cards(files.get('tools/rule-page/cards.txt')).at(-1), { name: 'RuleTried', file: 'Life/RuleTried.cs', see: 'It lifts off before you touch it.' });
  assert.deepEqual(decidingFindings([{ path: `${S}Shown.cs`, text: files.get(`${S}Shown.cs`), added: 'all' }]), []);
});

test('the module list it adds to is written as the check writes it', () => {
  const text = readFileSync(join(root, 'core/GameModules.props'), 'utf8');
  assert.equal(gameModulesText(readGameModules(text)), text);
});

test('a name taken, a bad name and an unknown module are refused', () => {
  assert.throws(() => plan('Birds', 'Life'), /taken: .*Birds\.cs/);
  assert.throws(() => plan('gulls', 'Life'), /a capital first/);
  assert.throws(() => plan('RuleTried', 'Nowhere'), /tests of its own: .*life/);
});
