// Takes a thing out again: its rule, test, component and card, and its lines in Places.cs and Field.cs. Usage: node tools/take-out.mjs <Name>...     (node tools/take-out.mjs Flock Crag leaves an empty field)
import { existsSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';
import { at, playAt, rulesAt, shown, stops, thingsAt } from './lib.mjs';

const names = process.argv.slice(2);
if (!names.length || names.some((n) => n.startsWith('-'))) stops('node tools/take-out.mjs <Name>...');
for (const name of names) {
  if (['Walker', 'Shape', 'Chance', 'Places'].includes(name)) stops(`${name} is what the field itself stands on`);
  if (!existsSync(join(rulesAt, `${name}.cs`))) stops(`there is no ${shown(join(rulesAt, `${name}.cs`))}`);
}
for (const name of names) {
  const card = name.replace(/(?<=[a-z0-9])(?=[A-Z])/g, '-').toLowerCase();
  for (const f of [join(rulesAt, `${name}.cs`), at('core/Tests', `${name}Tests.cs`), join(playAt, `${name}Shown.cs`), join(thingsAt, `${card}.js`)]) for (const one of [f, `${f}.meta`]) if (existsSync(one)) { rmSync(one); console.log(`gone: ${shown(one)}`); }
  for (const [f, line] of [[join(rulesAt, 'Places.cs'), new RegExp(`^.* Vector3 ${name} = .*\\r?\\n`, 'm')], [join(playAt, 'Field.cs'), new RegExp(`^\\s*typeof\\(${name}Shown\\),\\r?\\n`, 'm')]]) writeFileSync(f, readFileSync(f, 'utf8').replace(line, ''));
}
console.log('now node tools/check.mjs says what still leans on it; README.md may still speak of it');
