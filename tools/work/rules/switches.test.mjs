// The command-line switches rule (R43), tools/work/rules/switches.mjs: the command line read only by the list, every switch read listed with an owner and a default, no listed one read by nothing, and the repository holds it.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { execFileSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';
import { switchFindings, readList, ListFile } from './switches.mjs';

const B = 'unity/Assets/Boat/Scripts/';
const list = (...rows) => [ListFile, `public static class CommandLine\n{\n    public static string[] Given => System.Environment.GetCommandLineArgs();\n    public static readonly CommandSwitch[] Switches =\n    {\n${rows.map((r) => `        new(${r.map((w) => JSON.stringify(w)).join(', ')}),`).join('\n')}\n    };\n}\n`];
const modules = new Set(['life', 'sea', 'sky']);

test('the list is read: name, owner, default and issue', () => {
  const rows = readList(list(['-fish-flick', 'life', 'off', '#1156'], ['-no-glow', 'sky', 'off'])[1]);
  assert.deepEqual(rows.map((r) => [r.name, r.owner, r.byDefault, r.issue]), [['-fish-flick', 'life', 'off', '#1156'], ['-no-glow', 'sky', 'off', '']]);
});

test('a switch read through the list and listed passes', () => {
  const found = switchFindings([list(['-fish-flick', 'life', 'off', '#1156']), [B + 'Life/FishFlick.cs', 'public static class FishFlick { public const string Flag = "-fish-flick"; public static bool On = CommandLine.Has(Flag); }']], modules);
  assert.deepEqual(found.errors, []);
  assert.equal(found.readers, 1);
  assert.equal(found.read, 1);
});

test('the command line read anywhere but the list fails', () => {
  const found = switchFindings([list(['-x', 'sea', 'off']), [B + 'Sea/X.cs', 'class X {\n bool on = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-x") >= 0;\n string s = System.Environment.CommandLine; }']], modules);
  assert.equal(found.errors.length, 2);
  assert.match(found.errors[0], /Sea\/X\.cs:2: switch: the command line read here/);
  assert.match(found.errors[1], /Sea\/X\.cs:3:/);
});

test('a switch read and not listed fails; in a comment or a test it is not read', () => {
  const found = switchFindings([list(['-a', 'sea', 'off']), [B + 'Sea/A.cs', 'class A { bool a = CommandLine.Has("-a"), b = CommandLine.Has("-b"); }'], [B + 'Sea/C.cs', '// "-c" once\nclass C { }'], [B + 'Sea/Tests/T.cs', 'class T { string d = "-d"; }']], modules);
  assert.deepEqual(found.errors.length, 1);
  assert.match(found.errors[0], /Sea\/A\.cs:1: switch: -b is read and not in the list/);
});

test('a listed one nothing reads fails, but a family row', () => {
  const found = switchFindings([list(['-gone', 'sea', 'off'], ['-<weather setting>', 'sky', 'unset'])], modules);
  assert.equal(found.errors.length, 1);
  assert.match(found.errors[0], /-gone is listed and nothing reads it/);
});

test('a row with no owner, no default, an unknown owner, or twice fails', () => {
  const files = [list(['-a', '', 'off'], ['-b', 'sea', ''], ['-c', 'harbour', 'off'], ['-d', 'sea', 'off'], ['-d', 'sea', 'on']), [B + 'Sea/A.cs', 'class A { string[] s = { "-a", "-b", "-c", "-d" }; }']];
  const errors = switchFindings(files, modules).errors;
  assert.equal(errors.length, 4);
  assert.match(errors.join('\n'), /-a has no owner/);
  assert.match(errors.join('\n'), /-b has no default/);
  assert.match(errors.join('\n'), /-c's owner harbour is no module/);
  assert.match(errors.join('\n'), /-d listed twice/);
});

test('the repository holds it', () => {
  const root = fileURLToPath(new URL('../../../', import.meta.url));
  const paths = execFileSync('git', ['-C', root, 'ls-files', '--cached', '--others', '--exclude-standard', 'unity/Assets/Boat'], { encoding: 'utf8' }).split('\n').filter((p) => p.endsWith('.cs'));
  const map = readFileSync(root + 'tools/work/modules.txt', 'utf8');
  const names = new Set([...map.matchAll(/^module\s+(\S+)/gm)].map((m) => m[1]));
  const found = switchFindings(paths.map((p) => [p, readFileSync(root + p, 'utf8')]), names);
  assert.deepEqual(found.errors, []);
  assert.equal(found.readers, 1);
  assert.ok(found.listed > 100);
});
