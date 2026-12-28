// Every painting a town of the walking page borrows (`borrows` in places.json) is one the kit still has, so that the town can be made: the maker stops at one that is gone.
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { test } from 'node:test';

const read = (file) => readFileSync(new URL(file, import.meta.url), 'utf8'), kit = '../../unity/Assets/Boat/Scripts/Kit/';

test('every painting a town borrows is there', () => {
  const names = Object.fromEntries([...read(`${kit}CityLooks.cs`).matchAll(/(\w+) = "kit\.(\w+)"/g)].map(([, own, name]) => [name, own])), laid = new Set([...read(`${kit}KitPaintings.cs`).matchAll(/\{ CityLooks\.(\w+),/g)].map(([, own]) => own));
  const borrowed = JSON.parse(read('places.json')).places.flatMap((p) => Object.values(p.borrows ?? {}).map((b) => [p.key, b.split(',')[0]]));
  assert.ok(borrowed.length > 5);
  assert.deepEqual(borrowed.filter(([, name]) => !laid.has(names[name])), []);
});
