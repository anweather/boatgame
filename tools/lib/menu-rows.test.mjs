// A row of the menu found by its name (menu-rows.mjs), on a page that goes round
import test from 'node:test';
import assert from 'node:assert/strict';
import { rowChosen } from './menu-rows.mjs';

function pageOf(rows, at = 0) {
  const page = { downs: 0, state: async () => ({ page: 'Debug', chosen: rows[at] }), down: async () => { page.downs++; at = (at + 1) % rows.length; } };
  return page;
}

const long = [...Array(90).keys()].map((k) => `Row ${k}`);

test('a row is found however far down it stands', async () => assert.equal((await rowChosen('Fly', pageOf([...long, 'Fly', 'The great storm: strikes in 5 minutes']))).chosen, 'Fly'));

test('a row above the one chosen is found by going round', async () => assert.equal((await rowChosen('Fly', pageOf(['Back', 'Fly', 'Advanced'], 2))).chosen, 'Fly'));

test('the row already chosen is taken without a step', async () => {
  const page = pageOf(['Fly', 'Back']);
  await rowChosen('Fly', page);
  assert.equal(page.downs, 0);
});

test('a page without the row ends the check, once round, with the row wanted and the one it stands on', async () => {
  const page = pageOf(long, 40);
  await assert.rejects(rowChosen('Fly', page), /no row "Fly".*"Row 40"/);
  assert.equal(page.downs, long.length);
});

test('a longer name is taken only where a beginning is asked for', async () => {
  await assert.rejects(rowChosen('Time x', pageOf(['Back', 'Time x8'])));
  assert.equal((await rowChosen('Time x', { ...pageOf(['Back', 'Time x8'], 1), starts: true })).chosen, 'Time x8');
});

test('a press the game lost is made again, and is not taken for a whole round', async () => {
  const page = pageOf(['Resume', 'Settings', 'Debug']);
  let presses = 0;
  const down = async () => { if (++presses % 2 === 0) await page.down(); };
  assert.equal((await rowChosen('Debug', { state: page.state, down })).chosen, 'Debug');
});

test('a menu that no press moves ends the check', async () => {
  let presses = 0;
  await assert.rejects(rowChosen('Debug', { state: async () => ({ page: 'Main', chosen: 'Resume' }), down: async () => { presses++; } }), /no row "Debug"/);
  assert.equal(presses, 6);
});
