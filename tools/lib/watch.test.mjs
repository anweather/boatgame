import { test } from 'node:test';
import assert from 'node:assert/strict';
import { cardLine, countersOf, head, heldBack, heldBy, loadBetween, readWatched, rowOf, saidOf, viewsHeld } from './watch.mjs';

const table = '# a card\nview,fps,frame_ms,main_ms,render_ms,gpu_ms,p99_ms\nisland,108.0,9.26,5.53,1.31,8.39,12\naboard-fair,128.0,7.80,7.19,1.10,5.46,19\ndock-night,117,8.5,6.6,2.1,6.8,10\n';
const watched = (...rows) => readWatched(`${head}\n${rows.join('\n')}\n`);

test('the card is read from one line of nvidia-smi, what it does not know stays empty, and a line that is none gives nothing', () => {
  assert.deepEqual(cardLine('97, 61, 2820, 288.10, 5120, 0x0000000000000000'), { load: 97, temp: 61, mhz: 2820, watts: 288.1, memory: 5120, held: '' });
  assert.equal(cardLine('97, 61, 2820, [N/A], 5120, 0x0000000000000004').watts, null);
  assert.equal(cardLine('97, 61, 2820, 288.10, 5120, 0x0000000000000004').held, 'power');
  assert.equal(cardLine('NVIDIA-SMI has failed'), null);
});

test('being idle is told apart, a set clock is not being held back, heat and power are', () => {
  assert.equal(heldBy(0x1), 'idle');
  assert.equal(heldBy(0x2), '');
  assert.equal(heldBy(0x20), 'heat');
  assert.equal(heldBy(0x44), 'heat+power');
  assert.equal(heldBy(0x8), 'heat-or-power');
});

test('the counters give the clock and the programs that take over a twentieth of the whole, two of a name together, the game left out', () => {
  const p = (n) => `"\\\\PC\\Process(${n})\\% Processor Time"`;
  const read = countersOf(`"(PDH-CSV 4.0) (x)(420)","\\\\PC\\Processor Information(_Total)\\% Processor Performance",${['Idle', '_Total', 'Boat', 'firefox', 'firefox#1', 'node'].map(p).join(',')}`, 16);
  assert.deepEqual(read('"12/26/2026 20:00:00.000","118.5","1200","1600","180","60","70","16"'), { clock: 118.5, others: ['firefox 8%'] });
  assert.deepEqual(read('"12/26/2026 20:00:01.000"," "," "," "," "," "," "," "'), { clock: null, others: [] });
  assert.equal(read('The command completed successfully.'), null);
});

test("the processor's load is what its threads did between two looks, and the busiest is told beside the whole", () => {
  const at = (...busy) => busy.map((b) => ({ times: { user: b, nice: 0, sys: 0, irq: 0, idle: 1000 - b } }));
  assert.deepEqual(loadBetween(at(0, 0).map((c) => ({ times: { ...c.times, idle: 0 } })), at(1000, 0)), { load: 50, busiest: 100 });
});

test('a row is written and read back, with nothing where a source is missing', () => {
  const [row] = watched(rowOf('20:00:00', null, { load: 12.3, busiest: 80 }, null, 9000, []));
  assert.deepEqual(row, { load: null, temp: null, mhz: null, watts: null, held: '', cpuLoad: 12, cpuBusiest: 80, cpuMhz: null, free: 9000, others: [] });
});

test('what held a view back is told by the milliseconds, alike within a tenth', () => {
  assert.equal(heldBack(8.4, 5.5), 'CARD');
  assert.equal(heldBack(5.5, 7.2), 'PROCESSOR');
  assert.equal(heldBack(6.8, 6.6), 'BOTH');
  assert.equal(heldBack(NaN, 6.6), '?');
  assert.deepEqual(viewsHeld(table).map((v) => v.word), ['CARD', 'PROCESSOR', 'BOTH']);
});

test('the lines at the end name the hottest, the holding back, the other programs, and warn when the clock falls', () => {
  const steady = watched('1,90,60,2800,280,5000,,20,90,5300,9000,', '2,90,64,2790,280,5000,power,20,90,5300,8000,firefox 7%', '3,55,64,210,30,5000,idle,3,9,4500,8000,');
  const said = saidOf(viewsHeld(table), steady).join('\n');
  assert.match(said, /the card in 1 views, the processor in 1, both alike in 1/);
  assert.match(said, /at most 64 degrees.*held back by power in 1 of 2 seconds/);
  assert.match(said, /at least 8000 MB free; other programs over 5%: firefox \(up to 7%, 1 of 3 seconds\)/);
  assert.doesNotMatch(said, /WARNING/);
  const falling = saidOf([], watched('1,90,60,2800,280,5000,,20,90,5300,9000,', '2,90,80,2500,280,5000,heat,20,90,5300,8000,', '3,90,80,2790,280,5000,,20,90,5300,8000,')).at(-1);
  assert.match(falling, /WARNING.*\(2800 MHz\) in 1 of its 3 seconds at work, to 2500 MHz/);
  assert.match(saidOf(viewsHeld(table), []).join('\n'), /this machine does not tell/);
});
