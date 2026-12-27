// The parsing of the game's report and log lines in a two-player check, on real runs from the Mac (node --test tools).
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import * as reports from './reports.mjs';

const fixtures = path.join(path.dirname(fileURLToPath(import.meta.url)), 'fixtures');
const read = (run, name) => readFileSync(path.join(fixtures, run, name), 'utf8');
const run = (name) => ({ host: read(name, 'host.txt'), client: read(name, 'client.txt') });

test('a report line gives the clock, the raft, its rudder and the players seen', () => {
  const [row] = reports.raftRows('t=29.4 client listening=True clients=-1 clock=26.87 world=26.87 hour=10.224 | Log raft at (-21.12,-0.03,-27.43) water=-0.44 heading=217 rudder=35 roll=-3.5 blade=35.0 | player 0 at (-20.40,0.84,-26.48) on Log raft | player 1 (me) at (-21.50,0.95,-26.98) on Log raft');
  assert.equal(row.clock, 26.87);
  assert.deepEqual(row.raft, [-21.12, -0.03, -27.43, -0.44, 217, 35]);
  assert.equal(row.players, 2);
  assert.equal(row.voice, null);
});

test('a moment across a jump of the raft is left out, not read as the two far apart (T38)', () => {
  const row = (clock, x) => `clock=${clock} player 1 player 2 | Log raft at (${x},0.50,0.00) water=0.40 heading=0 rudder=0 roll=0.0 blade=0.0`;
  const host = [row('10.90', '0.00'), row('11.90', '0.50'), row('12.88', '429.50'), row('13.88', '430.00')].join('\n');
  const client = [row('11.51', '0.30'), row('12.51', '429.30'), row('13.51', '429.80')].join('\n');
  assert.equal(reports.compare(host, client).lines[0], '2 moments compared: the raft at most 0.01 m apart, its height over its own water at most 0.00 m apart; 1 across a jump of the raft left out');
});

test('a joiner\'s rows while its clock catches up to the host\'s, and for 2 s after, are left out, not read as the raft 104 km or 27 m apart (#1429)', () => {
  const row = (real, clock, x) => `t=${real} client clock=${clock} world=${clock} hour=15.000 times=1.0 player 1 player 2 | Log raft at (${x},0.50,0.00) water=0.40 heading=0 rudder=0 roll=0.0 blade=0.0`;
  const host = [row('30.0', '0.00', '0.00'), row('31.0', '1.00', '0.00'), ...[100, 101, 102, 103, 104, 105].map((c) => row(String(c - 50), `${c}.00`, `${101300 + c}.00`))].join('\n');
  const client = [row('36.0', '0.00', '0.00'), row('45.0', '0.30', '101397.00'), row('50.0', '0.40', '101397.00'), row('51.0', '100.00', '101379.00'), row('52.0', '101.00', '101380.00'), row('53.0', '102.00', '101402.00'), row('54.0', '103.00', '101403.00'), row('55.0', '104.00', '101404.00')].join('\n');
  assert.equal(reports.compare(host, client).lines[0], '3 moments compared: the raft at most 0.00 m apart, its height over its own water at most 0.00 m apart; 5 with the joiner\'s clock catching up to the host\'s, or within 2 s after, left out');
  const hurried = [row('1.0', '1.00', '0'), row('2.0', '13.00', '0'), row('3.0', '25.00', '0')].map((l) => l.replace('times=1.0', 'times=12.0')).join('\n');
  assert.equal(reports.catchingUp(reports.raftRows(hurried)).size, 0);
});

test('a short skip the host counts as a jump is left out, though under the jump speed (T50: the glass sea is a few metres off)', () => {
  const row = (clock, x, jumps) => `clock=${clock} jumps=${jumps} player 1 player 2 | Log raft at (${x},0.50,0.00) water=0.40 heading=0 rudder=0 roll=0.0 blade=0.0`;
  const host = [row('1.00', '0.00', 3), row('2.00', '8.00', 4), row('3.00', '8.00', 4)].join('\n');
  const client = [row('1.00', '0.00', 3), row('1.50', '0.00', 3), row('2.50', '8.00', 4), row('3.00', '8.00', 4)].join('\n');
  assert.equal(reports.compare(host, client).lines[0], '1 moments compared: the raft at most 0.00 m apart, its height over its own water at most 0.00 m apart; 3 across a jump of the raft left out');
  const old = (t) => t.replace(/ jumps=\d+/g, '');
  assert.match(reports.compare(old(host), old(client)).lines[0], /at most 4\.00 m apart/);
});

test('CRLF lines read the same as LF ones', () => {
  const line = 'clock=1.00 | Log raft at (1.00,0.00,2.00) water=0.10 heading=5 rudder=-35 roll=0.0 blade=-35.0';
  assert.deepEqual(reports.raftRows(`${line}\r\n${line}\r\n`), reports.raftRows(`${line}\n${line}\n`));
});

test('the thirty-second run: two players, the rudder hard over, the blade drawn with it', () => {
  const { host, client } = run('net30');
  assert.deepEqual(reports.compare(host, client).lines, [
    "19 moments compared: the raft at most 0.54 m apart, its height over its own water at most 0.19 m apart; 2 with the joiner's clock catching up to the host's, or within 2 s after, left out",
    'host sees 2 players, client sees 2',
    "the host's rudder with the joiner at the tiller: 35 degrees (35 is hard over)",
    "the raft's blade as drawn (+ trailing edge to starboard): the host's 35.0 deg at rudder 35, the joiner's copy 35.0 deg at rudder 35 (B36)",
    "the two copies at 21 moments, 42 boat and 41 player comparisons (the boats, and 31 of the players moving steadily, held within 0.25 s of the host's way): boats at most 0.11 m (Motor canoe at 22.8 s), headings 1.0 degrees (Motor canoe at 24.8 s), rudders 0 degrees, players 0.09 m (player 0 at 9.6 s), the hour 0.000 h; agree (limits 2 m, 10 and 10 degrees, 0.05 h); 1 report(s) of the joiner's within 1 s after its own game stopped over 1.5 s, left out; 0 from before the joiner's clock was set to the host's left out",
  ]);
  assert.equal(reports.compare(host, client).ok, true);
});

test('two copies that disagree fail: a boat moved 20 m, a rudder turned, a player moved, the hour put on (T55)', () => {
  const { host, client } = run('net30');
  const moved = (pick, by) => client.replace(pick, (m, ...g) => by(m, ...g));
  const boat = moved(/(\| Log raft at \()([-\d.]+)/g, (m, a, x) => `${a}${(Number(x) + 20).toFixed(2)}`);
  const r = reports.compare(host, boat);
  assert.equal(r.ok, false);
  assert.match(r.lines.at(-1), /NOT agreeing: boat over 2 m/);
  assert.equal(reports.compare(host, moved(/(\| Log raft at [^|]*? rudder=)(-?\d+)/g, (m, a) => `${a}-35`)).ok, false);
  assert.equal(reports.compare(host, moved(/(\| player 1 \(me\) at \()([-\d.]+)/g, (m, a, x) => `${a}${(Number(x) + 5).toFixed(2)}`)).ok, false);
  assert.equal(reports.compare(host, moved(/(hour=)([\d.]+)/g, (m, a, x) => `${a}${(Number(x) + 0.2).toFixed(3)}`)).ok, false);
  assert.equal(reports.compare(host, client.replace(/clock=([\d.]+)/g, (m, c) => `clock=${(Number(c) + 500).toFixed(2)}`)).ok, false);
});

test("a player's first report on the host, before it is put where it joined, is left out (T55)", () => {
  const row = (clock, me, p1) => `clock=${clock} hour=7.000 | Log raft at (0.00,0.20,0.00) water=0.10 heading=0 rudder=0 roll=0.0 blade=0.0 | player 0${me ? '' : ' (me)'} at (1.00,1.00,1.00) on Log raft${p1 ? ` | player 1${me ? ' (me)' : ''} at (${p1},1.60,0.00) on Log raft` : ''}`;
  const host = [row('5.00', false, null), row('6.00', false, '0.00'), row('7.00', false, '20.00'), row('8.00', false, '20.50')].join('\n');
  const client = [row('6.50', true, '19.80'), row('7.50', true, '20.20')].join('\n');
  const r = reports.agree(host, client);
  assert.equal(r.ok, true, r.lines[0]);
  assert.ok(r.worst.player.v < 1);
});

test('a player who leaps (a skip) is left out at the leap, but a copy that is metres off the way the host had it is not (T55)', () => {
  const r = reports.agree(read('netwarp', 'host.txt'), read('netwarp', 'client.txt'));
  assert.equal(r.ok, false);
  assert.equal(r.worst.player.what, 'player 1');
  assert.ok(r.worst.player.v > 2.5, `${r.worst.player.v}`);
  assert.ok(r.worst.boat.v < 1);
});

const twin = (clock, boat, players) => `clock=${clock.toFixed(2)} hour=7.000${boat ? ` | ${boat} at (0.00,0.20,0.00) water=0.10 heading=0 rudder=0 roll=0.0 blade=0.0` : ''}${players.map(([id, x, me]) => ` | player ${id}${me ? ' (me)' : ''} at (${x.toFixed(2)},1.60,0.00) on Log raft`).join('')}`;

test('two copies that share no boat or no player do not agree; what was compared is counted (T59)', () => {
  const host = [5, 6, 7, 8, 9].map((c) => twin(c, 'Log raft', [[0, 1, true]])).join('\n');
  const alone = [5.5, 6.5, 7.5, 8.5].map((c) => twin(c, 'Log raft', [[1, 50, true]])).join('\n');
  const a = reports.agree(host, alone);
  assert.equal(a.ok, false);
  assert.match(a.lines[0], /0 player comparisons.*NOT compared: no player in both copies/);
  const otherRaft = [5.5, 6.5, 7.5, 8.5].map((c) => twin(c, 'Log raft 2', [[0, 1, false]])).join('\n');
  const b = reports.agree(host, otherRaft);
  assert.equal(b.ok, false);
  assert.match(b.lines[0], /0 boat and [1-9]\d* player comparisons.*NOT compared: no boat in both copies/);
});

test('a walker whose copy trails 5 m behind along the way the host had it, for 10 s, fails; one that steps aboard between two reports does not (T59)', () => {
  const walk = (c) => 6 * c;
  const host = Array.from({ length: 16 }, (_, k) => 5 + k).map((c) => twin(c, 'Log raft', [[0, 1, true], [1, walk(c), false]])).join('\n');
  const trailing = Array.from({ length: 10 }, (_, k) => 7.5 + k).map((c) => twin(c, 'Log raft', [[0, 1, false], [1, walk(c) - 5, true]])).join('\n');
  const r = reports.agree(host, trailing);
  assert.equal(r.ok, false, r.lines[0]);
  assert.ok(r.worst.player.v > 3, `${r.worst.player.v}`);
  const step = (c) => (c < 9.6 ? 0 : 7);
  const boarding = Array.from({ length: 10 }, (_, k) => 5 + k).map((c) => twin(c, 'Log raft', [[0, 1, true], [1, step(c), false]])).join('\n');
  const joiner = [6.5, 7.5, 8.5, 9.3, 9.8, 10.5, 11.5].map((c) => twin(c, 'Log raft', [[0, 1, false], [1, c < 9.5 ? 0 : 7, true]])).join('\n');
  const b = reports.agree(boarding, joiner);
  assert.equal(b.ok, true, b.lines[0]);
});

test('no report from one side says which', () => {
  assert.deepEqual(reports.compare('', run('net30').client).lines, ['no report from the host']);
  assert.equal(reports.compare(run('net30').host, '').ok, false);
});

test('the save run: where the joiner was at the save, after the jump and at the end', () => {
  const texts = run('netsave');
  const logs = { host: read('netsave', 'host.log'), client: read('netsave', 'client.log') };
  assert.deepEqual(reports.save(logs, texts), [
    "save: on the host's machine the joiner was at (536.4, 865.9) (ashore) at the save, Log after the jump, and at the end at (536.4, 865.9) (ashore): 0.0 m from where it was",
    "save: on the joiner's machine the joiner was at (536.4, 865.9) (ashore) at the save, Log after the jump, and at the end at (536.4, 865.9) (ashore): 0.0 m from where it was",
    'NET PUT BACK ashore at (536.39,1.18,865.90)',
    'SAVE written, 1 of the crew',
    'SAVE loaded',
    'NET SAVE loaded at clock 32.20',
  ]);
  assert.deepEqual(reports.events(logs, '/x'), ['      1 NET WARPED with the host, aboard the Log raft']);
});

test('a build line gives the parts, what is carried and the raft', () => {
  const line = 'NET BUILD clock=12.50 host doing=took_part_2 | logs=3 mast=False done=False held=2 | parts 0:2@1.00,0.50,2.00 1:0@3.00,0.20,4.00 2:1@5.00,0.30,6.00 | carried 0:0.85 | raft 10.00,0.10,20.00 stowed=False';
  const [r] = reports.buildRows(line);
  assert.equal(r.clock, 12.5);
  assert.equal(r.doing, 'took_part_2');
  assert.equal(r.logs, 3);
  assert.equal(r.held, 2);
  assert.deepEqual(r.parts[1], [1, 0, 3, 0.2, 4]);
  assert.deepEqual(r.carried, [[0, 0.85]]);
  assert.deepEqual(r.raft, [10, 20]);
  assert.equal(r.stowed, 'False');
});

test('the build check prints Python-style lists and the end state', () => {
  const h = 'NET BUILD clock=1.00 host doing=idle | logs=1 mast=False done=False held=-1 | parts 0:0@1.00,0.00,1.00 1:1@2.00,0.00,2.00 | carried | raft 5.00,0.00,6.00 stowed=True';
  const j = 'NET BUILD clock=1.10 joiner doing=idle | logs=1 mast=False done=False held=-1 | parts 0:0@1.00,0.00,1.00 1:2@2.00,0.00,2.00 | carried 1:0.40';
  const lines = reports.build(h, j);
  assert.equal(lines[0], "build: the two agreed on every part's state and the logs laid at 0 of 1 moments; the longest disagreement 0.5 s (at clock 1.0: host [0, 1] logs 1, joiner [0, 2] logs 1)");
  assert.equal(lines[4], 'build: the host at the end: done=False logs=1 raft at (5.0, 6.0) stowed=True');
  assert.equal(lines[5], 'build: the joiner at the end: done=False logs=1 raft at None stowed=None');
});

test('the wind lines and the breeze state, with the wind interpolated across north', () => {
  const host = 'world=10.00 | wind toward 359.00 at 1.600 breeze blowing\nworld=12.00 | wind toward 1.00 at 1.600 breeze blowing\n';
  const client = 'world=11.00 | wind toward 0.50 at 1.590 breeze blowing\n';
  const lines = reports.breeze({ host: '' }, { host, client });
  assert.equal(lines[0], "breeze: while it blows: 1 moments compared, the joiner's wind at most 0.50 deg and 0.010 of strength from the host's");
  assert.equal(lines[1], "breeze: after it is let go: 0 moments compared, the joiner's wind at most 0.00 deg and 0.000 of strength from the host's");
});

test("the breeze check leaves out a joiner's moment inside a gust's half-second step between the host's reports, and still fails a steady wind apart (#1422)", () => {
  const row = (world, strength) => `world=${world.toFixed(2)} | wind toward 215.00 at ${strength.toFixed(3)} breeze blowing`;
  const host = [row(52.01, 1.6), row(53.01, 1.6), row(54.03, 5), row(55.05, 5), row(56.07, 5), row(57.09, 5), row(58.12, 0.8), row(59.14, 0.8)].join('\n');
  const struck = [row(52.5, 1.6), row(53.63, 4.433), row(54.6, 5), row(55.6, 5), row(56.6, 5), row(57.69, 0.993), row(58.6, 0.8)].join('\n');
  const lines = reports.breeze({ host: '' }, { host, client: struck });
  assert.ok(!lines.some((l) => l.includes('FAIL')), lines.join(' | '));
  assert.match(lines[0], /5 moments compared, .* \(2 while the host's wind changed between its reports/);
  const apart = [row(52.5, 1.6), row(54.6, 5.4), row(55.6, 5), row(58.6, 0.8)].join('\n');
  assert.match(reports.breeze({ host: '' }, { host, client: apart })[0], /FAIL/);
});

test('the edge check averages the roll before and after', () => {
  const host = Array.from({ length: 20 }, (_, i) => `clients=2 | Log raft at (0,0,0) water=0 heading=0 rudder=0 roll=${i < 10 ? '0.0' : '-4.0'} blade=0.0`).join('\n');
  assert.deepEqual(reports.edge({ client: 'NET EDGE this player stands at the Log raft\'s starboard edge' }, { host }), [
    "edge: the host's raft's roll with the joiner in the middle +0.0 deg (6 looks), at the starboard edge -4.0 deg (10 looks)",
  ]);
});

test('the join code comes out of the host log', () => {
  assert.equal(reports.joinCode('x\nNET JOIN CODE AB12CD\n'), 'AB12CD');
  assert.equal(reports.joinCode('nothing'), '');
});

test('the voice to send is twenty seconds of 16-bit mono at 48 kHz', () => {
  const w = reports.voiceWav();
  assert.equal(w.toString('ascii', 0, 4), 'RIFF');
  assert.equal(w.readUInt32LE(24), 48000);
  assert.equal(w.length, 44 + 48000 * 20 * 2);
});

test('the build run: the lines the old Python printed for the same logs', () => {
  assert.deepEqual(reports.build(read('netbuild', 'host.log'), read('netbuild', 'client.log')), [
    "build: the two agreed on every part's state and the logs laid at 165 of 166 moments; the longest disagreement 0.5 s (at clock 30.0: host [1, 1, 0, 0, 0] logs 4, joiner [1, 1, 2, 0, 0] logs 4)",
    "build: a part lying still, the two had it at most 0.00 m apart (208 looks)",
    "build: on the host's machine the part the other carried was at most 1.31 m from the other's eyes (7 looks)",
    "build: on the joiner's machine the part the other carried was at most 1.31 m from the other's eyes (20 looks)",
    "build: the host at the end: done=True logs=6 raft at (531.46, 853.05) stowed=False",
    "build: the joiner at the end: done=True logs=6 raft at (531.47, 852.97) stowed=False",
    "build: the raft 0.08 m apart at the end",
    "build: the race, on the host's machine 2 to 3.5 s after: part 2's state 2,2,2,0; in its own hands 2,2,2,-1",
    "build: the race, on the joiner's machine 2 to 3.5 s after: part 2's state 2,2,2,2; in its own hands -1,-1,-1,-1",
  ]);
});

test('the tie run: the lines the old shell printed for the same reports', () => {
  assert.deepEqual(reports.tie({ host: read('nettie', 'host.log'), client: read('nettie', 'client.log') }, run('nettie')), [
    "NET TIE the joiner lets go of the painter looking at post 1: holding Painter/Halyard, aboard Log raft, the bow 2.6 m fro",
    "NET TIE the host lays the raft at the dock's head (again every 2 s until it is tied)",
    "NET MOOR made fast to post 1 on 2.6 m",
    "tie: on the host's machine the raft was tied in 13 reports; the line and the bow's distance from the post at most: 2.6 m, 2.9 m",
    "tie: on the client's machine the raft was tied in 13 reports; the line and the bow's distance from the post at most: 2.6 m, 2.9 m",
  ]);
  assert.equal(reports.tie({ host: read('nettie', 'host.log'), client: read('nettie', 'client.log') }, run('nettie')).some(reports.failing), false, 'the recorded tie passes its verdict');
});

test('the warp run: how fast each clock ran while the whole game was hurried, as the old Python said it', () => {
  assert.deepEqual(reports.clockRates(run('netwarp')), [
    "host: the whole game at x2 for 3 s of real time: the shared clock ran 2.02 s a second, the world's 24.21",
    "client: the whole game at x2 for 2 s of real time: the shared clock ran 1.95 s a second, the world's 23.32",
  ]);
  assert.equal(reports.warp(run('netwarp')).length, 6);
});

test('a warp run never hurried says how few lines it had at times 2', () => {
  const still = 't=1.0 host listening=True clients=1 clock=1.00 world=1.00 hour=10.000 times=1.0 | Log raft at (0,0,0)';
  assert.deepEqual(reports.clockRates({ host: still, client: '' }), [
    'host: the whole game was never hurried (0 lines at times 2): FAIL',
    'client: the whole game was never hurried (0 lines at times 2): FAIL',
  ]);
});

test('the gust on both machines: when the mast broke and was stepped again, and how far apart', () => {
  const host = "MAST the mast broke at 120.50 s of the world's clock, the raft 103.0 m from the dock's head\nMAST a mast stepped again at 200.00 s of the world's clock\n";
  const client = "MAST the mast broke at 120.58 s of the world's clock, the raft 103.1 m from the dock's head\nMAST the village's new mast taken up at 180.25 s of the world's clock\n";
  const lines = reports.gust({ host, client });
  assert.equal(lines[0], "gust: the mast broke on the host at 120.50 s, on the joiner at 120.58 s of the world's clock: 0.08 s apart");
  assert.equal(lines[1], 'gust: a mast stepped again on the host at 200.00 s, on the joiner never');
  assert.equal(lines[2], "gust: the joiner took the village's new mast up at 180.25 s");
});

test('washing up in a session: the joiner from swimming to ashore on each machine, the host not moved', () => {
  const row = (clock, hour, joiner) => `t=1 host listening=True clients=2 clock=${clock} world=${clock} hour=${hour} times=1.0 | player 0 (me) at (10.00,1.60,5.00) on Log raft | player 1 at ${joiner}`;
  const host = [row('100.00', '10.000', '(900.00,0.20,150.00) on (swimming)'), row('101.00', '10.020', '(900.00,0.10,150.00) on (swimming)'), row('102.00', '10.040', '(540.00,2.70,640.00) on (ashore)')].join('\n');
  const client = host.replaceAll('player 0 (me)', 'player 0').replaceAll('player 1 at', 'player 1 (me) at');
  const lines = reports.washup({ host: 'x', client: 'WASHUP came to at (540.0, 640.0, 1.05) facing 210 degrees, 628 m from where lost; the hour not moved' }, { host, client });
  assert.equal(lines[0], 'washup: on the host\'s machine the joiner was swimming at (900.0, 150.0) at clock 101.0, then ashore at (540.0, 640.0, eyes 2.70) at 102.0: 608 m away');
  assert.equal(lines[1], 'washup: on the joiner\'s machine the joiner was swimming at (900.0, 150.0) at clock 101.0, then ashore at (540.0, 640.0, eyes 2.70) at 102.0: 608 m away');
  assert.equal(lines[2], 'washup: the host was on Log throughout; its hour went from 10.00 to 10.04, at most 0.02 h between reports');
  assert.equal(lines[3], 'joiner: WASHUP came to at (540.0, 640.0, 1.05) facing 210 degrees, 628 m from where lost; the hour not moved');
});

test('washing up with things: each machine\'s bundles at the end, held against each other', () => {
  const host = 'NET THINGS at clock 140.0: bundles 2 | 901 Free (540.2, 1.35, 652.0) | 902 Aboard (12.0, 0.30, 4.0)';
  const client = 'NET THINGS at clock 140.0: bundles 2 | 901 Free (540.2, 1.36, 652.1) | 902 Aboard (12.0, 0.30, 4.0)';
  const lines = reports.washedThings({ host, client });
  assert.equal(lines[0], 'washup things: the host has 2 bundles at clock 140.0, the joiner 2 at 140.0');
  assert.equal(lines[1], 'washup things: bundle 901 Free at (540.2, 1.35, 652.0) on the host; Free 0.10 m from there on the joiner');
  assert.equal(lines[2], 'washup things: bundle 902 Aboard at (12.0, 0.30, 4.0) on the host; Aboard 0.00 m from there on the joiner');
  const moved = reports.washedThings({ host, client: client.replace('bundles 2', 'bundles 3').replace('(540.2, 1.36, 652.1)', '(530.0, 1.36, 652.1)') + ' | 903 Free (1.0, 1.00, 1.0)' });
  assert.match(moved[0], /NOT the same/);
  assert.match(moved[1], /NOT the same/);
  assert.equal(moved[3], 'washup things: bundle 903 on the joiner, NOT on the host, FAIL');
});

test('the flax check: what each machine has on the raft at the end, and when the joiner first held a bundle', () => {
  const host = [
    'NET FLAX clock=40.00 host doing=at_the_flax | left=4 aboard=0 | bundles',
    'NET FLAX clock=44.50 host doing=at_the_flax | left=3 aboard=0 | bundles 100:Held:1@-5800.10,2.10,-60.20',
    'FLAX pulled bundle 100 from stand 3 at 44.4 s of the world\'s clock by player 1, 3 left',
    'NET FLAX clock=48.00 host doing=at_the_flax | left=3 aboard=1 | bundles 100:Aboard:-1@0.35,0.08,0.90',
  ].join('\n');
  const client = 'NET FLAX clock=48.10 joiner doing=lets_it_go_on_the_deck | left=3 aboard=1 | bundles 100:Aboard:-1@0.35,0.08,0.90\nNET FLAX joiner pulls a bundle';
  const lines = reports.flax({ host, client });
  assert.equal(lines[0], 'flax: on the host\'s machine at the end the stand has 3 left and 1 bundle(s) lie on the raft: 100 aboard at (0.35, 0.08, 0.90); first seen held by the joiner at clock 44.50, on the deck at 48.00');
  assert.equal(lines[1], 'flax: on the joiner\'s machine at the end the stand has 3 left and 1 bundle(s) lie on the raft: 100 aboard at (0.35, 0.08, 0.90); first seen held by the joiner at clock -, on the deck at 48.10');
  assert.equal(lines[2], 'host: FLAX pulled bundle 100 from stand 3 at 44.4 s of the world\'s clock by player 1, 3 left');
  assert.equal(lines[3], 'joiner: NET FLAX joiner pulls a bundle');
});

test('the sail check: what each machine has of the loom and the raft\'s sail at the end, and when', () => {
  const host = [
    'NET SAIL clock=40.00 host doing=twelve_hung | rack=12 woven=0 | raft=Own area=12.0 | sails',
    'NET SAIL clock=44.50 host doing=six_hours_on | rack=6 woven=6 | raft=Own area=12.0 | sails',
    'LOOM a woven sail made, thing 112, rolled on the dock\'s head at 1240.0 s of the world\'s clock',
    'NET SAIL clock=52.00 host doing=lets_it_go_at_the_mast | rack=0 woven=0 | raft=Woven area=18.0 | sails 113:OldSail:Aboard:-1@0.54,0.13,-0.60',
  ].join('\n');
  const client = 'NET SAIL clock=52.10 joiner doing=lets_it_go_at_the_mast | rack=0 woven=0 | raft=Woven area=18.0 | sails 113:OldSail:Aboard:-1@0.54,0.13,-0.60\nNET SAIL joiner takes it up';
  const lines = reports.sail({ host, client });
  assert.equal(lines[0], 'sail: on the host\'s machine at the end the rack has 0, the loom 0 woven, the raft\'s sail Woven 18.0 m2; rolled sails: 113 old aboard at (0.54, 0.13, -0.60); six woven seen at clock 44.50, the woven sail fitted at 52.00');
  assert.equal(lines[1], 'sail: on the joiner\'s machine at the end the rack has 0, the loom 0 woven, the raft\'s sail Woven 18.0 m2; rolled sails: 113 old aboard at (0.54, 0.13, -0.60); six woven seen at clock -, the woven sail fitted at 52.10');
  assert.equal(lines[2], 'host: LOOM a woven sail made, thing 112, rolled on the dock\'s head at 1240.0 s of the world\'s clock');
  assert.equal(lines[3], 'joiner: NET SAIL joiner takes it up');
});

test('glass reads each press on both machines', () => {
  const row = (clock, hour, sun, calm, on) => `t=1.0 host listening=True clients=2 clock=${clock} world=${clock} hour=${hour} times=1.0 | Log raft at (-1600.00,0.30,-5966.00) water=0.00 heading=0 rudder=0 roll=0.0 blade=0.0 | wind toward 10.00 at 0.000 breeze none | pace day=20 kinds calm=${calm} fog=0.0000 see=99999.0 sun=${sun} windspeed=1.00 | player 1 at (-1600.00,1.80,-5966.00) on ${on} | voice off others=0 placed=0 heard=0.0000`;
  const host = [row('10.00', '12.000', '60.0', '0.0000', 'Log raft'), row('20.00', '13.100', '66.0', '1.0000', 'Log raft')].join('\n');
  const client = [row('20.50', '13.100', '66.0', '1.0000', 'Log raft')].join('\n');
  const lines = reports.glass({ host: 'NET GLASS pressed at clock 11.00', client: '' }, { host, client });
  assert.equal(lines[0], 'glass: press 1 at 11.0, the host\'s machine at 20.0: hour 13.10, the sun 66.0 deg, calm 1.000, the sails\' wind 1.00 m/s, the raft at (-1600, -5966), the joiner on Log raft');
  assert.equal(lines[1], 'glass: press 1 at 11.0, the joiner\'s machine at 20.5: hour 13.10, the sun 66.0 deg, calm 1.000, the sails\' wind 1.00 m/s, the raft at (-1600, -5966), the joiner on Log raft');
});

test('the jump check pairs the two machines by the shared clock', () => {
  const client = ['NET JUMP the joiner came down on the dock at 1.00,1.00,2.00, having risen 0.93 m', 'NET JUMP clock=30.0 joiner has the joiner raft at 1.00,0.20,2.00', 'NET JUMP clock=30.5 joiner has the joiner ashore at 1.50,1.00,2.00'].join('\n');
  const host = ['NET JUMP clock=30.0 host has the joiner raft at 1.10,0.20,2.00', 'NET JUMP clock=30.5 host has the joiner raft at 1.50,1.00,2.30'].join('\n');
  assert.deepEqual(reports.jump({ host, client }), [
    'jump 1: the joiner came down on the dock at 1.00,1.00,2.00, having risen 0.93 m',
    'jump: at 2 moments of the shared clock on both machines, the host had the joiner where it was (raft, ashore, water) at 1, at most 0.30 m apart flat (joiner/host: ashore/raft, raft/raft)',
  ]);
  assert.deepEqual(reports.jump({ host: '', client: '' }), ['jump: FAIL, the joiner never jumped']);
});

test('the torch check pairs every torch on the two machines by the shared clock', () => {
  const client = ['NET TORCH the joiner takes it', 'NET TORCH clock=30.0 joiner 50:Held:-1:1.00:1.00,1.00,2.00 52:Stood:2:0.00:5.00,1.00,5.00', 'NET TORCH clock=30.5 joiner 50:Free:-1:0.00:1.00,0.00,2.00 52:Stood:2:0.00:5.00,1.00,5.00'].join('\n');
  const host = ['NET TORCH the host saves', 'TORCH 50 out in the water at 30.2 s of the world\'s clock (Free)', 'NET TORCH clock=30.0 host 50:Held:-1:1.00:1.40,1.00,2.00 52:Stood:2:0.00:5.00,1.00,5.00', 'NET TORCH clock=30.5 host 50:Free:-1:0.00:1.20,0.00,2.00 52:Stood:2:0.00:5.00,1.00,5.00'].join('\n');
  assert.deepEqual(reports.torch({ host, client }), [
    'torch: the joiner takes it',
    'torch: the host saves',
    'torch: on the host\'s machine 50 out in the water',
    'torch: at 2 moments of the shared clock on both machines, every torch in the same state and place at 2, flames apart by more than 0.05 0 times, those not in a hand at most 0.20 m apart flat; the joiner saw: Free out, Held burning, Stood out',
  ]);
  assert.deepEqual(reports.torch({ host: '', client: '' }), ['torch: FAIL, the joiner did nothing']);
});

test('the prints check pairs the joiner\'s footprints on the two machines by the shared clock', () => {
  const client = ['NET PRINTS the joiner walks along the beach above the waves', "NET PRINTS clock=30 joiner has 2 of the joiner's prints, 0 being taken; laid here 2, taken here 0; at 1.00,0.90,2.00,L;1.70,0.90,2.00,R", "NET PRINTS clock=31 joiner has 1 of the joiner's prints, 1 being taken; laid here 3, taken here 1; at 1.00,0.90,2.00,L"].join('\n');
  const host = ["NET PRINTS clock=30 host has 1 of the joiner's prints, 0 being taken; laid here 1, taken here 0; at 1.10,0.90,2.10,L", "NET PRINTS clock=31 host has 1 of the joiner's prints, 0 being taken; laid here 2, taken here 1; at 1.00,0.90,2.30,L"].join('\n');
  assert.deepEqual(reports.prints({ host, client }), [
    'prints: the joiner walks along the beach above the waves',
    'prints: at 2 moments of the shared clock on both machines, the joiner had up to 2 of its prints and the host up to 1 of them, at most 1 apart in number',
    "prints: 2 of the joiner's prints matched one of the same foot on the host's machine, 0.22 m apart on average and at most 0.30 m; 1 not within 0.5 m",
    "prints: at the end the joiner had laid 3 and seen the sea take 1, keeping 1; the host laid 2, saw 1 taken and kept 1 of the joiner's",
  ]);
  assert.deepEqual(reports.prints({ host: '', client: '' }), ['prints: FAIL, the joiner did nothing']);
});

test('the castles check holds the heaps of the two machines against each other by the shared clock', () => {
  const client = ['NET CASTLES the joiner scoops a mound', 'NET CASTLES clock=30 joiner has 1 heaps: 0,0.24,mound,1.00,2.00; the mould Free 5.00,0.90,6.00', 'NET CASTLES clock=31 joiner has 1 heaps: 0,0.36,castle,1.00,2.00; the mould Free 5.00,0.90,6.00', 'NET CASTLES clock=32 joiner has 1 heaps: 0,0.36,mound,1.00,2.00; the mould Free 1.50,0.90,2.00'].join('\n');
  const host = ['NET CASTLES clock=30 host has 1 heaps: 0,0.18,mound,1.00,2.00; the mould Free 5.00,0.90,6.00', 'NET CASTLES clock=31 host has 1 heaps: 0,0.36,castle,1.00,2.00; the mould Free 5.00,0.90,6.00', 'NET CASTLES clock=32 host has 1 heaps: 0,0.36,mound,1.00,2.00; the mould Free 1.50,0.90,2.10'].join('\n');
  assert.deepEqual(reports.castles({ host, client }), [
    'castles: the joiner scoops a mound',
    "castles: on the joiner's machine heaped to 0.36 m, a castle stamped, then knocked down; on the host's heaped to 0.36 m, a castle stamped, then knocked down",
    'castles: at 2 of 3 moments of the shared clock both machines had the same heaps (ids, heights, castle or mound), the same heap at most 0.00 m apart',
    "castles: at the end the joiner had 1 heaps and the host 1; the mould Free on the joiner's, Free on the host's, 0.10 m apart",
  ]);
  assert.deepEqual(reports.castles({ host: '', client: '' }), ['castles: FAIL, the joiner did nothing']);
});

test('the rest check holds each player\'s pose on the two machines against each other by the shared clock', () => {
  const client = ['NET REST the joiner is sitting,edge,0.78 aboard', 'NET REST clock=30.0 joiner has the joiner sitting,edge,0.78 and the host up,ground,1.00', 'NET REST clock=30.5 joiner has the joiner lying,edge,0.24 and the host up,ground,1.00', 'NET REST a picture: joiner-sees-the-host-lying-on-the-edge'].join('\n');
  const host = ['NET REST clock=30.0 host has the joiner sitting,edge,0.80 and the host up,ground,1.00', 'NET REST clock=30.5 host has the joiner sitting,edge,0.78 and the host up,ground,1.00'].join('\n');
  assert.deepEqual(reports.rest({ host, client }), [
    'rest: the joiner is sitting,edge,0.78 aboard',
    "rest: the joiner's pose, at 2 moments of the shared clock on both machines: the same pose and edge at 1, the eyes' height over the feet at most 0.02 m apart where they agreed (it was sitting on the edge, lying on the edge): FAIL, under 90% the same or over 0.1 m apart",
    "rest: the host's pose, at 2 moments of the shared clock on both machines: the same pose and edge at 2, the eyes' height over the feet at most 0.00 m apart where they agreed (it was up)",
    'rest: pictures joiner-sees-the-host-lying-on-the-edge',
  ]);
  assert.deepEqual(reports.rest({ host: '', client: '' }), ['rest: FAIL, nobody rested']);
});

test('the hurry check holds the multiplier and the raft on the two machines against each other by the shared clock', () => {
  const host = 'NET HURRY clock=20.0 host times=1.00 raft=(1.00,0.10,2.00) sitting\nHURRY at the top, the whole game 4 times as fast at (1, 2)\nNET HURRY clock=20.5 host times=4.00 raft=(1.00,0.10,2.00) sitting\nHURRY stopped: Standing at (1, 2)\n';
  const client = 'NET HURRY clock=20.0 joiner times=1.00 raft=(1.30,0.10,2.40) sitting\nNET HURRY clock=20.5 joiner times=4.00 raft=(1.00,0.10,2.00) sitting\nNET HURRY clock=21.0 joiner times=1.00 raft=(1.00,0.10,2.00) up\n';
  assert.deepEqual(reports.hurry({ host, client }), [
    'hurry: the host HURRY at the top, the whole game 4 times as fast at (1, 2); HURRY stopped: Standing at (1, 2)',
    'hurry: told on the host nothing; on the joiner nothing (the same)',
    'hurry: at 2 moments of the shared clock on both machines: the same multiplier at 2, the most 4.00 times; the raft at most 0.50 m apart',
    'hurry: at the end the joiner has the game at 1.00 times',
  ]);
});

test('the hurry check says what each machine told and whether it is the same (C72)', () => {
  const row = (who) => `NET HURRY clock=20.0 ${who} times=8.00 raft=(1.00,0.10,2.00) sitting\n`;
  const host = row('host') + 'HURRY told: Light, the whole game 8 times as fast at (1, 2)\nHURRY told: Wind (level 2.0 from 90 degrees), the whole game 8 times as fast at (1, 2)\n';
  assert.equal(reports.hurry({ host, client: row('joiner') + 'HURRY told: Light, x\nHURRY told: Wind (level 2.0 from 90 degrees), x\n' })[1], 'hurry: told on the host Light, Wind; on the joiner Light, Wind (the same)');
  assert.equal(reports.hurry({ host, client: row('joiner') + 'HURRY told: Light, x\n' })[1], 'hurry: told on the host Light, Wind; on the joiner Light (NOT the same, FAIL)');
});

test('the own-raft check holds both rafts on the two machines against each other by the shared clock', () => {
  const host = 'NET OWN the host asks: aboard Own raft 1\nNET OWN clock=30.0 host a=(1.00,0.20,2.00) b=(10.00,0.20,2.00) shown=11 apart=9.0 on=Own_raft_1 times=1.0\nNET OWN clock=30.5 host a=(1.00,0.20,2.00) b=(910.00,0.20,2.00) shown=11 apart=909.0 on=Own_raft_1 times=4.0\nNET OWN met again, 40 m apart (closest 40 m)';
  const client = 'NET OWN clock=30.0 joiner a=(1.50,0.20,2.00) b=(10.00,0.20,2.00) shown=11 apart=9.0 on=Own_raft_2 times=1.0\nNET OWN clock=30.5 joiner a=(1.00,0.20,2.00) b=(910.00,0.20,2.20) shown=11 apart=909.0 on=Own_raft_2 times=4.0';
  assert.deepEqual(reports.own({ host, client }), [
    'own: the host asks: aboard Own raft 1; met again, 40 m apart (closest 40 m)',
    "own: at 2 moments of the shared clock with both rafts out on both machines: the host's raft at most 0.50 m apart, the joiner's 0.20 m; the two rafts at most 909 m from each other",
    'own: at 0 of those moments both rafts were all but still (under 0.25 m in half a second): there at most 0.00 m apart on the two machines',
    'own: at the end the host is on Own_raft_1 and the joiner on Own_raft_2, the rafts 909 m apart',
  ]);
});

test("a joiner's first report, from before its clock is set to the host's, is not held against the host; the same gap later in the run still is", () => {
  const row = (who, own, clock, x) => `t=${own.toFixed(1)} ${who} listening=True clients=2 clock=${clock.toFixed(2)} world=${clock.toFixed(2)} hour=1 times=1.0 | Log raft at (${x.toFixed(2)},0.00,2.00) water=0.00 heading=10 rudder=0 roll=0.0 blade=0.0 pennant=0.0/0.0 | wind toward 150.00 at 3.000 breeze none | player 0 at (1.00,1.00,0.00) on Log raft | player 1 at (1.00,1.00,0.00) on Log raft`;
  const at = (clock) => 1.5 * clock;
  const host = Array.from({ length: 30 }, (_, k) => row('host', 100 + k, k + 0.1, at(k + 0.1))).join('\n');
  const joiner = (from) => [[132.9, from, at(from) + 14], ...Array.from({ length: 12 }, (_, k) => [133.9 + k, from + 5.56 + k, at(from + 5.56 + k)])].map((r) => row('client', ...r)).join('\n');
  const first = reports.agree(host, joiner(0.74));
  assert.ok(first.ok, first.lines[0]);
  assert.match(first.lines[0], /1 from before the joiner's clock was set to the host's left out/);
  assert.equal(reports.agree(host, joiner(8.74)).ok, false);
  const again = `${joiner(0.74)}\n${[[145.9, 18.3, at(18.3) + 14], [146.9, 23.9, at(23.9)], [147.9, 24.9, at(24.9)]].map((r) => row('client', ...r)).join('\n')}`;
  const second = reports.agree(host, again);
  assert.equal(second.ok, false, 'a second leap in the same run');
  assert.match(second.lines[0], /; 1 from before the joiner's clock/);
  assert.match(reports.agree(host, joiner(0.74).split('\n').slice(1).join('\n')).lines[0], /; 0 from before the joiner's clock/);
});

test("the three-player run of 2026-12-26 whose first joiner was set to the host's clock at 0.74 s holds, and fails with the same reports a while later", () => {
  const [host, client] = ['host', 'client'].map((who) => readFileSync(new URL(`fixtures/joined-not-in-time.${who}.txt`, import.meta.url), 'utf8'));
  const r = reports.agree(host, client);
  assert.ok(r.ok, r.lines[0]);
  assert.match(r.lines[0], /; [12] from before the joiner's clock/);
  const later = (text) => text.replace(/clock=([\d.]+)/g, (_, c) => `clock=${(Number(c) + 5).toFixed(2)}`);
  const late = reports.agree(later(host), later(client));
  assert.equal(late.ok, false);
  assert.ok(late.worst.boat.v > 14, late.lines[0]);
});

test('dock: a raft turning back and forth in a frame is a flicker, a still one is not (B246)', () => {
  const line = (clock, who, path, most, turns) => `NET DOCK clock=${clock} ${who} on=Log_raft | raft1 at=(1.00,0.10,2.00) stowed=1 post=-1 resting=0 kinematic=1 remote=1 crew=0 owner=none path=0.000 net=0.000 most=0.000 turns=0 | raft2 at=(10.00,0.10,20.00) stowed=0 post=3 resting=0 kinematic=1 remote=1 crew=0 owner=none path=${path} net=0.010 most=${most} turns=${turns}`;
  const shaking = { host: [line('10.0', 'host', '0.010', '0.001', '0'), line('10.5', 'host', '0.010', '0.001', '0')].join('\n'), client: [line('10.0', 'joiner1', '4.000', '0.400', '20'), line('10.5', 'joiner1', '4.000', '0.400', '20')].join('\n') };
  const out = reports.dock(shaking).join('\n');
  assert.match(out, /joiner1 \(client\): own raft 2 out 2 half-seconds, 2 of them tied at the dock; flickering .* in 2 from clock 10/);
  assert.match(out, /host \(host\): own raft 2 out 2 half-seconds, 2 of them tied at the dock; flickering .* in 0;/);
  assert.equal(reports.dockRows(shaking.client)[0].rafts.length, 2);
});

test('dock: a run whose story was not played whole fails and says what was missed', () => {
  const heard = (who, rung = 2, flat = 1) => `NET DOCK ${who} heard the bell rung ${rung} times and flat ${flat}`;
  const whole = {
    host: ["NET DOCK the host tows Own raft 1 30 m off the dock's head and sails it on a beam reach, owner player 1, 1 aboard", heard('host0')].join('\n'),
    client: ['NET DOCK joiner1 strikes the bell', 'NET DOCK joiner1 strikes the bell again, the berth empty', 'NET DOCK joiner1 boards Own raft 2 at the berth and casts it off', heard('joiner1')].join('\n'),
    client2: ['NET DOCK joiner2 strikes the bell while the berth is taken', 'NET DOCK joiner2 boards Own raft 1 at the berth and casts it off', heard('joiner2')].join('\n'),
  };
  assert.equal(reports.failing(reports.dockStory(whole)), false);
  const untowed = reports.dockStory({ ...whole, host: ['NET DOCK the host: no raft taken from the berth to tow', heard('host0', 1, 2)].join('\n') });
  assert.ok(reports.failing(untowed));
  assert.match(untowed, /not done: the host tows it off; the bell not heard rung twice and flat once on host$/);
  assert.match(reports.dockStory({ ...whole, client: heard('joiner1') }), /not done: the first joiner strikes the bell, the first strikes again, the first takes the second raft/);
  assert.match(reports.dock({ host: `NET DOCK clock=10.0 host0 on=Log_raft | raft1 at=(1.00,0.10,2.00) stowed=1 post=-1 resting=0 kinematic=1 remote=1 crew=0 owner=none path=0.000 net=0.000 most=0.000 turns=0` }).join('\n'), /dock: FAIL, the story was not played whole/);
});

test('pennant: the joiner pennant against the host one, by the shared clock, in a breeze and a calm (B91)', () => {
  const row = (clock, pennant, wind) => `t=1.0 host listening=True clients=2 clock=${clock} world=1 hour=1 times=1.0 | Log raft at (1.00,0.00,2.00) water=0.00 heading=10 rudder=0 roll=0.0 blade=0.0 pennant=${pennant} | wind toward 90.00 at ${wind} breeze none`;
  const host = [row('9.50', '170.0/5.0', '3.000'), row('10.50', '170.0/5.0', '3.000'), row('10.90', '-175.0/5.0', '3.000'), row('11.10', '-175.0/5.0', '3.000'), row('11.90', '-175.0/80.0', '0.100'), row('12.10', '-175.0/80.0', '0.100')].join('\n');
  const before = [row('10.00', '180.0/0.0', '3.000'), row('11.00', '180.0/0.0', '3.000'), row('12.00', '180.0/0.0', '0.100')].join('\n');
  const after = [row('10.00', '172.0/5.0', '3.000'), row('11.00', '-176.0/5.0', '3.000'), row('12.00', '-170.0/79.0', '0.100'), row('10.70', '177.5/5.0', '3.000')].join('\n');
  const was = reports.pennant(host, before), now = reports.pennant(host, after);
  assert.equal(was.ok, false);
  assert.ok(was.kinds.calm.worst > 75);
  assert.ok(now.ok);
  assert.equal(now.kinds.breeze.n, 3);
  assert.equal(now.kinds.calm.n, 1);
  assert.ok(now.worst < 2.1);
  const joiner = (clock, pennant) => row(clock, pennant, '3.000').replace(' host ', ' client ');
  const joined = [row('0.00', '-5.0/5.0', '3.000'), joiner('9.60', '-5.0/5.0'), joiner('10.00', '172.0/5.0'), joiner('11.00', '-176.0/5.0')].join('\n');
  const first = reports.pennant(host, joined);
  assert.ok(first.ok, first.lines[0]);
  assert.match(first.lines[0], /2 in the joiner's first 1 s in the session left out/);
  assert.equal(reports.pennant(host, joined.replace(/ client /g, ' host ')).ok, false);
});

test('pennant: the moments while a pennant swings round to a wind that turned are left out, as the joiner joining into the host\'s wind set by hand (B498)', () => {
  const row = (who, clock, pennant, way) => `t=1.0 ${who} listening=True clients=2 clock=${clock} world=1 hour=1 times=1.0 | Log raft at (1.00,0.00,2.00) water=0.00 heading=10 rudder=0 roll=0.0 blade=0.0 pennant=${pennant} | wind toward ${way} at 4.000 breeze none`;
  const host = ['9.00', '10.00', '11.00', '12.00', '13.00', '14.00', '15.00', '16.00', '17.00'].map((c) => row('host', c, '43.0/5.0', '36.87')).join('\n');
  const swings = [row('client', '0.00', '120.0/5.0', '119.83'), row('client', '10.00', '23.0/5.0', '36.87'), row('client', '12.00', '32.0/5.0', '36.87'), row('client', '14.00', '41.0/5.0', '36.87'), row('client', '16.00', '43.0/5.0', '36.87')].join('\n');
  const r = reports.pennant(host, swings);
  assert.ok(r.ok, r.lines[0]);
  assert.equal(r.kinds.breeze.n, 1);
  assert.match(r.lines[0], /3 within 5 s of the wind turning left out/);
  const never = swings.replace(/pennant=43.0\/5.0 \| wind toward 36.87 at 4.000 breeze none$/, 'pennant=120.0/5.0 | wind toward 36.87 at 4.000 breeze none');
  assert.equal(reports.pennant(host, never).ok, false);
});

test("pennant: a host's pennant that jumps between two of its rows is not known closer than those two, and the joiner's is held to what lies between", () => {
  const was = { yaw: 44.5, droop: 0 }, then = { yaw: 24.9, droop: 0 };
  assert.ok(reports.pennantFrom(was, then, 0.52, { yaw: 44.3, droop: 0 }) < 1, 'the canoe slid off the beach a moment later on the joiner\'s machine');
  assert.ok(reports.pennantFrom(was, then, 0.52, { yaw: 60, droop: 0 }) > 15, 'one that points past both is still apart');
  assert.ok(Math.abs(reports.pennantFrom({ yaw: 30, droop: 0 }, { yaw: 34, droop: 0 }, 0.5, { yaw: 40, droop: 0 }) - 8) < 1e-6, 'a pennant that lies quiet is held to the moment');
});

test('pennant: the moments held to what lies between two rows are counted, and more than one in ten of them fails the run (one launch of a boat makes some 18 such moments of 412 by itself; the curator, 2026-12-24)', () => {
  const row = (who, clock, pennant) => `t=1.0 ${who} listening=True clients=2 clock=${clock} world=1 hour=1 times=1.0 | Log raft at (1.00,0.00,2.00) water=0.00 heading=10 rudder=0 roll=0.0 blade=0.0 pennant=${pennant}/0.0 | wind toward 30.00 at 3.000 breeze none`;
  const run = (turnsAt) => {
    const yaw = (c) => (turnsAt.filter((t) => c > t).length % 2 ? 20 : 0), clocks = Array.from({ length: 60 }, (_, k) => 10 + k);
    return reports.pennant(clocks.map((c) => row('host', `${c}.00`, yaw(c).toFixed(1))).join('\n'), clocks.map((c) => row('client', `${c}.50`, yaw(c).toFixed(1))).join('\n'));
  };
  const once = run([30]), often = run([13, 20, 27, 34, 41, 48, 55]);
  assert.equal(once.ok, true);
  assert.match(once.lines[0], /; 1 where the host's own pennant turned over 10 degrees between two of its rows held to what lies between them/);
  assert.equal(often.ok, false);
  assert.match(often.lines[0], /; 7 where .*\(FAIL, more than one in 10\)/);
});

test('pennant: a raft that turns under a steady wind is no swing of her pennant, which is held to the moment over the world, and one that is wrong there still fails', () => {
  const row = (who, clock, heading, way) => `t=1.0 ${who} listening=True clients=2 clock=${clock} world=1 hour=1 times=1.0 | Log raft at (1.00,0.00,2.00) water=0.00 heading=${heading} rudder=0 roll=0.0 blade=0.0 pennant=${(way - heading).toFixed(1)}/0.0 | wind toward 150.00 at 3.000 breeze none`;
  const clocks = Array.from({ length: 30 }, (_, k) => 10 + k), turning = (c) => 100 + 15 * ((c - 10) % 5);
  const host = clocks.map((c) => row('host', c.toFixed(2), turning(c), 150)).join('\n');
  const joiner = (way) => clocks.map((c) => row('client', (c + 0.4).toFixed(2), turning(c) + 6, way)).join('\n');
  const r = reports.pennant(host, joiner(151));
  assert.ok(r.ok, r.lines[0]);
  assert.equal(r.swung, 0);
  assert.ok(r.n > 20 && r.worst < 1.1, r.lines[0]);
  assert.equal(reports.pennant(host, joiner(165)).ok, false, 'a pennant 15 degrees off over the world, on a raft that turns 15 degrees a second');
});

test('pennant: moments with the two players far apart are left out, each feeling the wind at its own place (T160)', () => {
  const row = (who, clock, pennant, x) => `t=1.0 ${who} listening=True clients=2 clock=${clock} world=1 hour=1 times=1.0 | Log raft at (1.00,0.00,2.00) water=0.00 heading=10 rudder=0 roll=0.0 blade=0.0 pennant=${pennant} | wind toward 90.00 at 3.000 breeze none | player ${who === 'host' ? 0 : 1} (me) at (${x},1.00,0.00) on Log raft`;
  const host = ['9.00', '10.00', '11.00', '12.00', '13.00'].map((c) => row('host', c, '170.0/5.0', '0.00')).join('\n');
  const client = [row('client', '9.50', '171.0/5.0', '1.00'), row('client', '10.50', '171.0/5.0', '1.00'), row('client', '11.50', '90.0/5.0', '30000.00'), row('client', '12.50', '90.0/5.0', '30000.00')].join('\n');
  const r = reports.pennant(host, client);
  assert.ok(r.ok, r.lines[0]);
  assert.equal(r.kinds.breeze.n, 1);
  assert.match(r.lines[0], /2 with the players over 250 m apart left out/);
});

test('pennant: with the players apart at every moment, it fails by name, not by the limit (the far run, 2026-12-22)', () => {
  const row = (who, clock, pennant, x) => `t=1.0 ${who} listening=True clients=2 clock=${clock} world=1 hour=1 times=1.0 | Log raft at (1.00,0.00,2.00) water=0.00 heading=10 rudder=0 roll=0.0 blade=0.0 pennant=${pennant} | wind toward 90.00 at 3.000 breeze none | player ${who === 'host' ? 0 : 1} (me) at (${x},1.00,0.00) on Log raft`;
  const host = ['9.00', '10.00', '11.00', '12.00'].map((c) => row('host', c, '170.0/5.0', '0.00')).join('\n');
  const client = ['9.50', '10.50', '11.50'].map((c) => row('client', c, '90.0/5.0', '30000.00')).join('\n');
  const r = reports.pennant(host, client);
  assert.equal(r.ok, false);
  assert.equal(r.n, 0);
  assert.match(r.lines[0], /FAIL, no moment to compare: the players were over 250 m apart/);
  assert.doesNotMatch(r.lines[0], /the limit 10/);
  assert.equal(reports.failing(r.lines[0]), true);
});

test('fly: the joiner flying as both machines have it, then in the water (B243)', () => {
  const host = ['NET FLY clock=20.0 host has the joiner at (1.00,25.00,2.00)', 'NET FLY clock=30.0 host has the joiner at (1.00,-1.00,17.00) in the water'].join('\n');
  const client = ['NET FLY the joiner flies, 25 m over the sea beside the raft', 'NET FLY clock=20.0 joiner has the joiner at (1.20,25.00,2.00) flying', 'NET FLY clock=30.0 joiner has the joiner at (1.00,-1.00,17.00) in the water'].join('\n');
  const out = reports.fly({ host, client });
  assert.match(out[1], /1 moments flying: .* at most 0\.20 m .* highest 25\.0 m \(the host saw 25\.0 m\)/);
  assert.doesNotMatch(out.join('\n'), /NOT as meant/);
  assert.match(reports.fly({ host: host.replace(' in the water', ''), client }).at(-1), /NOT as meant/);
});

test('the switches worked by a joiner: the peg, the gong, the shrine and the stone, each seen by the host', () => {
  const logs = { host: read('switches', 'host.log'), client: read('switches', 'client.log') };
  const lines = reports.switches(logs);
  assert.equal(lines.filter((l) => /^switches: NOT/.test(l)).length, 0, lines.join('\n'));
  assert.ok(lines.some((l) => /peg lashed at 1 moments/.test(l)));
  const none = reports.switches({ host: logs.host.replace(/gong=1/g, 'gong=0'), client: logs.client });
  assert.ok(none.some((l) => /^switches: NOT the gong heard 0/.test(l)));
});

test('the night with two players: one lying keeps the plain pace, both lying it runs on, and the host standing stops it on both', () => {
  const line = (clock, world, hour, pose, passing) => `NET SLEEP clock=${clock} world=${world} hour=${hour} pose=${pose} passing=${passing} pace=1.00 stopped=None`;
  const host = [line(1, 10, 20.0, 'Up', 'False'), line(1.5, 10.5, 20.01, 'Up', 'False'), line(2, 11, 20.02, 'Lying', 'True'), line(2.5, 25, 20.3, 'Lying', 'True'), line(3, 26, 20.32, 'Up', 'False'), line(3.5, 26.5, 20.33, 'Up', 'False')].join('\n');
  const client = [line(1, 10, 20.0, 'Lying', 'False'), line(1.5, 10.5, 20.01, 'Lying', 'False'), line(2, 11, 20.02, 'Lying', 'False'), line(2.5, 25, 20.29, 'Lying', 'False'), line(3, 26, 20.32, 'Lying', 'False'), line(3.5, 26.5, 20.33, 'Lying', 'False')].join('\n');
  const r = reports.sleep({ host, client });
  assert.ok(r.includes('sleep: one lying, one standing: the world ran 1.0 s in 1.0 s of the shared clock'), r.join('\n'));
  assert.ok(r.includes('sleep: both lying: the world ran 14.0 s in 0.5 s of the shared clock (28.0 times)'), r.join('\n'));
  assert.ok(r.some((l) => l.startsWith('sleep: the host stood; passing ended by 3 s')), r.join('\n'));
  assert.ok(r.includes('sleep: at 6 moments of the shared clock the two machines\' hours at most 0.010 h apart'), r.join('\n'));
});

test("the joiner's first report, before it has the host's clock (clock 0), is left out: its raft where its own start left it (C80)", () => {
  const raftAt = (x) => `| Log raft at (${x.toFixed(2)},0.20,0.00) water=0.10 heading=0 rudder=0 roll=0.0 blade=0.0`;
  const host = [0, 1, 2, 3, 4, 5].map((c) => `clock=${c.toFixed(2)} hour=7.000 ${raftAt(1000)} | player 0 (me) at (1000.00,1.60,0.00) on Log raft`).join('\n');
  const client = [0, 2, 3, 3.5].map((c) => `clock=${c.toFixed(2)} hour=7.000 ${raftAt(c === 0 ? 0 : 1000)} | player 0 at (1000.00,1.60,0.00) on Log raft`).join('\n');
  const r = reports.agree(host, client);
  assert.equal(r.ok, true, r.lines[0]);
  assert.ok(r.worst.boat.v < 1, `${r.worst.boat.v}`);
});

test('the doors the joiner pushed while the host was away are open on both as the host takes them, and alike after (C80)', () => {
  const doors = Array.from({ length: 10 }, (_, i) => 100 + i);
  const crew = (last) => [...doors.map((d, i) => `CITY DOORS TWO away push ${i}: the crew member pushed ${d}, open`), `CITY DOORS TWO away check the crew member's:${doors.map((d, i) => ` ${d} ${i === 9 ? last : 'locked'}`).join('')}`].join('\n');
  const kept = doors.map((d) => `CITY DOOR ${d} swung open by a crew member at the city by (101146, 24585), kept by the host, whose doors there are not made (1 kept)`);
  const host = (taken) => [...kept, ...doors.map((d, i) => `CITY DOOR ${d} ${i === 9 ? taken : 'open'}, as swung while this machine's doors here were not made`), `CITY DOORS TWO away check the host's:${doors.map((d, i) => ` ${d} ${i === 9 ? 'open' : 'locked'}`).join('')}`].join('\n');
  assert.ok(!reports.cityAway({ host: host('open'), client: crew('open') }).some((l) => l.startsWith('FAIL')));
  const shut = reports.cityAway({ host: host('shut'), client: crew('open') });
  assert.ok(shut.some((l) => l.startsWith('FAIL')));
  assert.match(shut.join('\n'), /9 of 10 open on both machines \(109: open on the joiner, shut on the host\)/);
  assert.ok(reports.cityAway({ host: host('open'), client: crew('locked') }).some((l) => l.startsWith('FAIL')));
});

test('the city doors run fails when its rounds stop for want of doors, not only when a push is unseen (B505)', () => {
  const round = (r, who) => `CITY DOORS TWO round ${r} ${who}: pushed 1, the host's ${2 * r + 1} open, the crew member's ${2 * r + 2} open; every door pushed so far 11 (1,2)`;
  const plan = 'CITY plan of Mawas (bone, seed 13, island 4): hash abc';
  const host = [plan, round(0, 'the host'), round(1, 'the host')], client = [plan, round(0, 'the crew member'), round(1, 'the crew member')];
  assert.ok(!reports.cityTwo({ host: host.join('\n'), client: client.join('\n') }).some((l) => l.startsWith('FAIL')));
  const stopped = 'CITY DOORS TWO FAILED: no two shut and unlocked home doors left in round 2; the city\'s hour 10.99';
  const lines = reports.cityTwo({ host: [...host, stopped].join('\n'), client: [...client, stopped].join('\n') });
  assert.ok(lines.includes("FAIL the rounds stopped on the host after 2 of them: no two shut and unlocked home doors left in round 2; the city's hour 10.99"), lines.join('\n'));
});

test('a printed FAIL line fails the two-player run, whatever printed it (B386)', () => {
  assert.equal(reports.failing("pennant: every boat's pennant on the joiner's screen against the host's: in a breeze at most 10.9 degrees (FAIL, the limit 10)"), true);
  assert.equal(reports.failing('FAIL the guest never pushed a door'), true);
  assert.equal(reports.failing('the meteors: both copies show the same six strikes and rings'), false);
  assert.equal(reports.failing('FAILED'), false);
  const pennant = reports.pennant(...['10.9', '0.0'].map((p, i) => [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12].map((c) => `t=1.0 ${i ? 'client' : 'host'} listening=True clients=2 clock=${c + 10}.00 world=1 hour=1 times=1.0 | Log raft at (1.00,0.00,2.00) water=0.00 heading=10 rudder=0 roll=0.0 blade=0.0 pennant=${p}/0.0 | wind toward 90.00 at 3.000 breeze none`).join('\n')));
  assert.equal(pennant.ok, false);
  assert.ok(pennant.lines.some(reports.failing));
  const net = readFileSync(path.join(path.dirname(fileURLToPath(import.meta.url)), '..', 'make', 'net.mjs'), 'utf8');
  const judged = net.slice(net.indexOf('const r = reports.compare('), net.indexOf('} catch (e) {'));
  assert.ok(judged.length > 0 && !judged.includes('console.log('), 'net.mjs prints its verdicts only through say, which fails the run on a FAIL line');
});

test("a player's jump is left out until both copies have landed, though the other copy lands rows later (T161)", () => {
  const tenths = (from, to) => Array.from({ length: Math.round((to - from) * 10) + 1 }, (_, k) => from + k / 10);
  const host = tenths(3, 8).map((c) => twin(c, null, [[0, c < 4.0 ? 0 : 104000, true], [1, 5, false]])).join('\n');
  const client = tenths(3.05, 7.95).map((c) => twin(c, null, [[0, c < 4.8 ? 0 : 104000, false], [1, 5, true]])).join('\n');
  const r = reports.agree(host, client);
  assert.ok(r.worst.player.v < 1, r.lines[0]);
  assert.ok(r.shared.players > 0, r.lines[0]);
  const stuck = tenths(3.05, 7.95).map((c) => twin(c, null, [[0, 0, false], [1, 5, true]])).join('\n');
  assert.ok(reports.agree(host, stuck).worst.player.v > 1000, 'a copy that never lands is still found');
});

test("a joiner's report while its shared clock holds is left out, and said (T161)", () => {
  const walk = (c) => 1.4 * c;
  const host = Array.from({ length: 20 }, (_, k) => 115 + k * 0.5).map((c) => twin(c, null, [[0, 1, true], [1, walk(c), false]])).join('\n');
  const rows = [[118, 118], [118.5, 118.5], [119, 119], [119, 119.5], [119, 120], [119, 120.5], [121, 121], [121.5, 121.5], [123.5, 123.5], [124, 124]];
  const client = rows.map(([clock, t]) => twin(clock, null, [[0, 1, false], [1, walk(t), true]])).join('\n');
  const r = reports.agree(host, client);
  assert.ok(r.worst.player.v < 0.5, r.lines[0]);
  assert.match(r.lines[0], /5 report\(s\) of the joiner's with its shared clock held, or in the 2 s after it ran on, left out/);
  const lagged = [[118, 118, 1], [119, 119, 1], [119, 119.5, 1], [121.5, 121.5, 0], [122, 122, 1], [124, 124, 1]];
  const caught = lagged.map(([clock, t, on]) => twin(clock, null, [[0, on ? 1 : -3, false], [1, walk(t), true]])).join('\n');
  const hostStill = host.replace(/player 0 \(me\) at \(1\.00/g, 'player 0 (me) at (1.00');
  assert.ok(reports.agree(hostStill, caught).worst.player.v < 0.5, 'the first report after the clock runs on is left out');
});

test("a joiner's report written twice is one report, not its shared clock held (B423)", () => {
  const walk = (c) => 1.4 * c;
  const host = Array.from({ length: 20 }, (_, k) => 115 + k * 0.5).map((c) => twin(c, 'Log raft', [[0, 1, true], [1, walk(c), false]])).join('\n');
  const once = Array.from({ length: 10 }, (_, k) => 116 + k);
  const twice = once.flatMap((c) => [c, c]).map((c) => `t=${(c - 80).toFixed(1)} client ${twin(c, 'Log raft', [[0, 1, false], [1, walk(c), true]])}`).join('\n');
  const r = reports.agree(host, twice);
  assert.ok(r.ok, r.lines[0]);
  assert.equal(r.n, 9, r.lines[0]);
  assert.doesNotMatch(r.lines[0], /shared clock held/);
  const stopped = once.map((c) => `t=${(c - 80).toFixed(1)} client ${twin(Math.min(c, 119), 'Log raft', [[0, 1, false], [1, walk(Math.min(c, 119)), true]])}`).join('\n');
  assert.match(reports.agree(host, stopped).lines[0], /report\(s\) of the joiner's with its shared clock held/);
});

const raftRow = (clock, x, heading, roll, z = 0, own = clock) => `t=${own.toFixed(1)} clock=${clock.toFixed(2)} hour=7.000 | Log raft at (${x.toFixed(2)},0.20,${z.toFixed(2)}) water=0.10 heading=${Math.round(((heading % 360) + 360) % 360)} rudder=0 roll=${roll.toFixed(1)} blade=0.0 | player 0 at (1.00,1.00,1.00) on Log raft | player 1 (me) at (2.00,1.00,1.00) on Log raft`;

test("a raft's copy shown a fifth of a second late in a hard sea agrees; one 3 m beside its way does not; its heading is not judged while it turns over (B502)", () => {
  const at = (c) => 8 * c, yaw = (c) => 30 * Math.sin(c * 0.5);
  const host = Array.from({ length: 21 }, (_, k) => 5 + k).map((c) => raftRow(c, at(c), yaw(c), 0)).join('\n');
  const late = Array.from({ length: 16 }, (_, k) => 7.5 + k).map((c) => raftRow(c, at(c - 0.2), yaw(c - 0.2), 0)).join('\n');
  const r = reports.agree(host, late);
  assert.equal(r.ok, true, r.lines[0]);
  const off = Array.from({ length: 16 }, (_, k) => 7.5 + k).map((c) => raftRow(c, at(c - 0.2), yaw(c - 0.2), 0, 3)).join('\n');
  assert.equal(reports.agree(host, off).ok, false);
  const turned = Array.from({ length: 16 }, (_, k) => 7.5 + k).map((c) => raftRow(c, at(c), yaw(c) + 40, 0)).join('\n');
  assert.match(reports.agree(host, turned).lines[0], /NOT agreeing: heading over 10/);
  const capsizing = Array.from({ length: 21 }, (_, k) => 5 + k).map((c) => raftRow(c, at(c), 0, c >= 12 && c <= 13 ? (c - 12) * 150 : c > 13 ? 150 : 0)).join('\n');
  const flipped = Array.from({ length: 16 }, (_, k) => 7.5 + k).map((c) => raftRow(c, at(c), c > 12 && c < 13 ? 40 : 0, 0)).join('\n');
  assert.equal(reports.agree(capsizing, flipped).ok, true, reports.agree(capsizing, flipped).lines[0]);
  const steadyFlipped = Array.from({ length: 21 }, (_, k) => 5 + k).map((c) => raftRow(c, at(c), 0, 0)).join('\n');
  assert.equal(reports.agree(steadyFlipped, flipped).ok, false);
});

test("a joiner's report just after its own game stopped 2 s is left out and counted; its copy has not caught up yet (B502)", () => {
  const at = (c) => 8 * c;
  const host = Array.from({ length: 21 }, (_, k) => 5 + k).map((c) => raftRow(c, at(c), 0, 0)).join('\n');
  const times = [7.5, 8.5, 9.5, 11.7, 12.5, 13.5, 14.5, 15.5];
  const behind = (c) => (c > 11 && c < 12 ? at(c - 1.5) : at(c));
  const stalled = times.map((c) => raftRow(c, behind(c), 0, 0, 0, c)).join('\n');
  const r = reports.agree(host, stalled);
  assert.equal(r.ok, true, r.lines[0]);
  assert.match(r.lines[0], /2 report\(s\) of the joiner's within 1 s after its own game stopped over 1.5 s, left out/);
  const steadyClock = times.map((c) => raftRow(c, behind(c), 0, 0, 0, 7.5 + times.indexOf(c))).join('\n');
  assert.equal(reports.agree(host, steadyClock).ok, false);
});

test("a joiner's report written before it heard the host move the world's clock is left out and counted (B502)", () => {
  const row = (clock, world, hour) => `t=${clock.toFixed(1)} clock=${clock.toFixed(2)} world=${world.toFixed(2)} hour=${hour.toFixed(3)} | Log raft at (0.00,0.20,0.00) water=0.10 heading=0 rudder=0 roll=0.0 blade=0.0 | player 0 at (1.00,1.00,1.00) on Log raft | player 1 (me) at (2.00,1.00,1.00) on Log raft`;
  const moved = (c) => (c < 14.1 ? [c, 7 + c / 3600] : [111486 + c, 5 + (c - 14) / 3600]);
  const host = Array.from({ length: 21 }, (_, k) => 5 + k).map((c) => row(c, ...moved(c))).join('\n');
  const late = [7.5, 8.5, 9.5, 10.5, 11.5, 12.5, 13.5, 14.2, 15.5, 16.5, 17.5].map((c) => row(c, ...(c === 14.2 ? [c, 7 + c / 3600] : moved(c)))).join('\n');
  const r = reports.agree(host, late);
  assert.equal(r.ok, true, r.lines[0]);
  assert.match(r.lines[0], /report\(s\) across a leap of the world's clock left out/);
  const wrongHour = [7.5, 8.5, 9.5, 10.5].map((c) => row(c, c, 9)).join('\n');
  assert.equal(reports.agree(host, wrongHour).ok, false);
});

test('the far run fails when the storm it went to is not there (B503)', () => {
  const row = (who, world, sea, sky) => `NET FAR ${who} world=${world.toFixed(1)} raft=1.00,0.00,2.00 tilt=3.0 water=0.10 hsRaft=${sea.toFixed(2)} hsHere=${sea.toFixed(2)} rough=1.00 stormAtRaft=${sky.toFixed(2)} eye=0,0 aboard=1 remote=0`;
  const stormy = ['NET FAR joiner holds on aboard in the storm', row('joiner', 111500, 6.2, 0.9), row('joiner', 111505, 7.8, 1)].join('\n');
  const calm = ['NET FAR joiner holds on aboard in the storm', row('joiner', 37252, 1.6, -1), row('joiner', 37257, 1.6, -1)].join('\n');
  assert.equal(reports.failing(reports.farStorm({ host: '', client: stormy }, false)[0]), false);
  assert.equal(reports.failing(reports.farStorm({ host: '', client: calm }, false)[0]), true);
  assert.equal(reports.failing(reports.farStorm({ host: stormy.replaceAll('joiner', 'host'), client: '' }, true)[0]), false);
  assert.equal(reports.failing(reports.farStorm({ host: '', client: '' }, false)[0]), true);
});

test('the far run names each machine\'s frames over 0.3 s (B504)', () => {
  const host = ['FRAME WATCH every frame over 0.3 s said', 'FRAME SLOW 1.42 {before:1420.0_steps:1_update:1400.0[Fog.Plan:1100.0]} world=111500.10 gc=0 making=0'].join('\n');
  const lines = reports.farStorm({ host, client: '' }, false);
  assert.ok(lines.some((l) => l.includes("the host's 1 frame(s) over 0.3 s")));
  assert.ok(lines.some((l) => l.includes('Fog.Plan:1100.0')));
  assert.ok(!lines.some((l) => l.includes("the joiner's")));
});

test('the far leave run fails when the boats a far joiner ran go with it (#1384)', () => {
  const left = (by) => `NET FARLEAVE the joiner has left; just before, the host had 9 boats and the raft at (3100, -800), 3200 m from the village's dock, run by player ${by}`;
  const after = 'NET FARLEAVE AFTER boats before=9 after=9 raft=there moved=0.4 m ranBy=1 runBy=0 at (3100, -800)';
  const kept = [left(1), after, 'NET FARLEAVE SAVE read=yes raftThere=1 moved=0.6 m at (3100, -800)'].join('\n');
  const gone = [left(1), 'NET FARLEAVE AFTER boats before=9 after=8 raft=gone moved=-1.0 m ranBy=1 runBy=none at (0, 0)', 'NET FARLEAVE SAVE read=yes raftThere=0 moved=-1.0 m at (0, 0)'].join('\n');
  const notSaved = [left(1), after, 'NET FARLEAVE SAVE read=yes raftThere=0 moved=-1.0 m at (0, 0)'].join('\n');
  const fails = (host) => reports.farLeave({ host, client: '' }).some(reports.failing);
  assert.equal(fails(kept), false);
  assert.equal(fails(gone), true);
  assert.equal(fails(notSaved), true);
  assert.equal(fails(kept.replace(left(1), left(0))), true);
  assert.equal(fails([left(1), after].join('\n')), true);
  assert.equal(fails(''), true);
});

test('a two-player run whose scripted step never happened fails (B499): the save run that never saved or loaded, and the others', () => {
  const none = { host: '', client: '' };
  const fails = (lines) => lines.some(reports.failing);
  assert.ok(fails(reports.save(none, none)), 'save: nothing saved');
  assert.ok(fails(reports.save({ host: 'NET SAVE saved at clock 10.0\n', client: '' }, none)), 'save: saved, never loaded');
  for (const [name, run] of Object.entries({ edge: () => reports.edge(none, none), washup: () => reports.washup(none, { host: 'x', client: 'x' }), glass: () => reports.glass(none, none), jump: () => reports.jump(none), torch: () => reports.torch(none), prints: () => reports.prints(none), castles: () => reports.castles(none), gust: () => reports.gust(none), version: () => reports.version(none), switches: () => reports.switches(none), warp: () => reports.clockRates(none), hurry: () => reports.hurry(none), sleep: () => reports.sleep(none), haul: () => reports.haul(none), boats: () => reports.boats(none), fly: () => reports.fly(none), ship: () => reports.ship(none), shipwheel: () => reports.shipWheel(none), build: () => reports.build('', ''), hands: () => reports.hands(none), dock: () => reports.dock(none) })) {
    const lines = run();
    assert.ok(fails(lines), `${name}: ${lines.join(' | ')}`);
  }
});

test("the strain run fails when the joiner's mast never strains (B493)", () => {
  const row = (who, world, strain) => `NET STRAIN ${who} world=${world.toFixed(1)} strain=${strain.toFixed(3)} creak=${Math.max(0, Math.min(1, (strain - 0.55) / 0.4)).toFixed(3)} broken=0 remote=${who === 'joiner' ? 1 : 0}`;
  const worlds = [10, 10.5, 11, 11.5, 12];
  const host = worlds.map((w, i) => row('host', w, 0.4 + i * 0.1)).join('\n');
  const heard = worlds.map((w, i) => row('joiner', w, 0.4 + i * 0.1 + 0.004)).join('\n');
  const deaf = worlds.map((w) => row('joiner', w, 0)).join('\n');
  assert.equal(reports.failing(reports.strain({ host, client: heard })[0]), false);
  assert.equal(reports.failing(reports.strain({ host, client: deaf })[0]), true);
});

test('the icenear run passes only when the host ran the friend\'s raft from afar and she struck the floe and the wall (#1380)', () => {
  const push = (who, what, struck, off, along, solid, run = 'here') => `[12:00] NET ICENEAR ${who} at ${what}: ${struck ? 'struck at 3.41 m/s' : 'NOT struck'}, the hull holed 0.00 L/s, the host's eye ${off} m off, ${along} m along, ${solid} solid ice within 80 m of her, at (120, 41000), run ${run}, her hold 0 L`;
  const laid = 'NET ICENEAR the host lays the raft short of the drifting ice at (120, 41000) and hangs 800 m from her at (920, 41000)';
  const fails = (logs) => reports.iceNear(logs).filter(reports.failing);
  const fixed = { host: [laid, push('host', 'the drifting ice', true, 801, 799, 2), push('host', 'the ice wall', true, 1830, 1800, 1)].join('\n'), client: '' };
  assert.deepEqual(fails(fixed), []);
  assert.match(reports.iceNear(fixed)[0], /hangs 800 m/);
  const develop = { host: [laid, push('host', 'the drifting ice', false, 801, 799, 0), push('host', 'the ice wall', false, 1830, 1800, 0)].join('\n'), client: '' };
  assert.equal(fails(develop).length, 2);
  assert.match(fails(develop)[0], /#1380.*NOT struck/);
  const near = { host: [push('host', 'the drifting ice', true, 30, 20, 2), push('host', 'the ice wall', true, 1830, 900, 1)].join('\n'), client: '' };
  assert.equal(fails(near).length, 2, 'the host\'s eye beside her proves nothing');
  const joinerRan = { host: '', client: [push('joiner', 'the drifting ice', true, 'NaN', 'NaN', 2), push('joiner', 'the ice wall', true, 'NaN', 'NaN', 1)].join('\n') };
  assert.equal(fails(joinerRan).length, 2, 'a domain of her own is aground\'s case, not this one');
  assert.equal(fails({ host: '', client: '' }).length, 2);
});

test('the version run passes only when the host turned the older friend away and the two never played together (#1367)', () => {
  const alone = (me) => `t=40.0 clock=30.00 world=30.00 hour=10.000 | Log raft at (0.00,0.20,0.00) water=0.10 heading=0 rudder=0 roll=0.0 blade=0.0 | player 0${me ? ' (me)' : ''} at (0.00,0.90,0.00) on Log raft`;
  const together = `t=40.0 clock=30.00 world=30.00 hour=10.000 | Log raft at (0.00,0.20,0.00) water=0.10 heading=0 rudder=0 roll=0.0 blade=0.0 | player 0 at (0.00,0.90,0.00) on Log raft | player 1 (me) at (0.50,0.90,0.00) on Log raft`;
  const hosting = 'NET STATUS Hosting on this network. A friend types 10.0.0.2 in the box on their Play together page. Only you so far.';
  const refused = 'NET STATUS A friend on Boat 0.0.0-older could not join: you have 0.4.2-alpha. Whoever has the older one should start Boat again to update.';
  const told = 'NET STATUS Your friend plays Boat 0.4.2-alpha; you have 0.0.0-older. Start Boat again to update, or ask your friend to.';
  const verdict = (logs, texts) => reports.version(logs, texts).at(-1);
  const turnedAway = verdict({ host: `${hosting}\n${refused}`, client: told }, { host: alone(true), client: '' });
  assert.equal(reports.failing(turnedAway), false, turnedAway);
  assert.match(turnedAway, /refused/);
  const joined = verdict({ host: hosting, client: '' }, { host: together, client: together });
  assert.equal(reports.failing(joined), true, joined);
  assert.equal(reports.failing(verdict({ host: `${hosting}\n${refused}`, client: told }, { host: together, client: alone(true) })), true);
  assert.equal(reports.failing(verdict({ host: `${hosting}\n${refused}`, client: 'NET STATUS No game found at 127.0.0.1.' }, { host: alone(true), client: '' })), true);
  assert.equal(reports.failing(verdict({ host: '', client: '' }, { host: '', client: '' })), true);
});

test('the world run passes only when the friend with other switches was turned away and told how to start the same', () => {
  const alone = 't=40.0 clock=30.00 world=30.00 hour=10.000 | Log raft at (0.00,0.20,0.00) water=0.10 heading=0 rudder=0 roll=0.0 blade=0.0 | player 0 (me) at (0.00,0.90,0.00) on Log raft';
  const together = `${alone} | player 1 at (0.50,0.90,0.00) on Log raft`;
  const host = 'NET STATUS A friend could not join: their game was started another way than yours. They were told: You would not see the same world';
  const client = 'NET STATUS You would not see the same world: your friend\'s game has the people and the other islands\' own woods, and yours has not. To join, choose "Start again like your friend\'s" below, or start Boat yourself with -nothing-new -people -island-plants.';
  const fails = (logs, texts) => reports.failing(reports.world(logs, texts).at(-1));
  assert.equal(fails({ host, client }, { host: alone, client: '' }), false);
  assert.equal(fails({ host, client }, { host: together, client: together }), true);
  assert.equal(fails({ host, client: '' }, { host: alone, client: '' }), true);
  assert.equal(fails({ host: '', client: '' }, { host: together, client: together }), true);
});

test('an exception of ours in either log fails the run, one of what is not ours does not (#1370)', () => {
  const ours = ['NET STATUS Joined 127.0.0.1.', 'NullReferenceException: Object reference not set to an instance of an object', '  at Sailor.Update ()', ''].join('\n');
  const theirs = ['InvalidOperationException: x', '  at RobotKit.Awake ()', ''].join('\n');
  const lines = reports.events({ host: '', client: ours }, '/x');
  assert.equal(lines.some(reports.failing), true, lines.join('\n'));
  assert.match(lines.find(reports.failing), /\/x\/client\.log.*NullReferenceException/);
  assert.equal(reports.events({ host: theirs, client: '' }, '/x').some(reports.failing), false);
  assert.deepEqual(reports.events({ host: 'fine', client: 'fine' }, '/x'), []);
});

const knockLogs = (where, first, second) => ({
  host: [`NET KNOCK the host stands ${where === 'ashore' ? 'ashore at (1.0,2.0,3.0), the ground 1.20 m over the sea, aboard nothing' : 'on the raft'}`, 'NET KNOCK the host closes a hand on the joiner'].join('\n'),
  client: [
    `NET KNOCK the joiner stands ${where === 'ashore' ? 'ashore at (1.0,2.0,3.0), the ground 1.20 m over the sea, aboard nothing' : 'on the raft'}`,
    'NET KNOCK the joiner is knocked down; before it held nothing and nothing',
    `NET KNOCK clock=40.0 joiner: me lying ${where === 'ashore' ? 'ashore' : 'aboard'} down 3.0 s, holding nothing and nothing; the other standing`,
    `NET KNOCK the joiner up: ${first}`,
    'NET KNOCK the joiner is knocked down again, alone',
    `NET KNOCK the joiner up: ${second}`,
  ].join('\n'),
});

test('knock: a friend knocked down is helped up by a hand within seconds, and alone comes to after about 30 s, on the raft or ashore (#1356)', () => {
  for (const [where, ashore] of [['raft', false], ['ashore', true]]) {
    const good = reports.knock(knockLogs(where, 'HelpedUp after 4.8 s down', 'CameTo after 30.0 s down'), ashore);
    assert.equal(good.some(reports.failing), false, good.join('\n'));
    assert.match(good.at(-1), /helped up by a hand/);
  }
  const unhelped = reports.knock(knockLogs('ashore', 'CameTo after 30.0 s down', 'CameTo after 30.0 s down'), true);
  assert.match(unhelped.at(-1), /FAIL .*first fall was not helped up \(CameTo after 30\.0 s\)/, 'ashore before #1356: the hand did nothing and the friend lay the whole 30 s');
  const aboard = reports.knock(knockLogs('raft', 'HelpedUp after 4.8 s down', 'CameTo after 30.0 s down'), true);
  assert.match(aboard.at(-1), /FAIL .*not both ashore/, 'a run meant ashore whose friend lay on the raft proves nothing of the land');
  assert.match(reports.knock({ host: '', client: '' }, false).at(-1), /FAIL/);
});

test("the pennant check leaves out the joiner's rows from while it is out of the session (#1384: a joiner that left plays on alone)", () => {
  const row = (who, clock, yaw) => `t=${clock + 30} ${who} listening=True clients=2 clock=${clock.toFixed(2)} world=${clock.toFixed(2)} hour=8.000 | Log raft at (0.00,0.20,0.00) water=0.10 pennant=${yaw.toFixed(1)}/0.2`;
  const clocks = [10, 11, 12, 13, 14, 15];
  const host = clocks.map((k) => row('host', k, 30)).join('\n');
  const stayed = clocks.map((k) => row('client', k, 31)).join('\n');
  const left = clocks.map((k) => row(k < 12 ? 'client' : 'alone', k, k < 12 ? 31 : 90)).join('\n');
  const wrong = clocks.map((k) => row('client', k, k < 12 ? 31 : 90)).join('\n');
  assert.equal(reports.pennant(host, stayed).ok, true);
  const gone = reports.pennant(host, left);
  assert.equal(gone.ok, true, gone.lines.join(' '));
  assert.match(gone.lines[0], /out of the session left out/);
  assert.equal(reports.pennant(host, wrong).ok, false);
});

test("the pennant check leaves out a late joiner's rows on its own clock, before its clock starts again from the host's (1385: the joining run)", () => {
  const row = (who, clock, yaw) => `t=${clock + 30} ${who} listening=True clients=2 clock=${clock.toFixed(2)} world=${clock.toFixed(2)} hour=8.000 | Log raft at (0.00,0.20,0.00) water=0.10 pennant=${yaw.toFixed(1)}/0.2`;
  const clocks = [10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30];
  const host = clocks.map((k) => row('host', k, 30)).join('\n');
  const own = clocks.map((k) => row('client', k, 90));
  const joined = clocks.map((k) => row('client', k, 31));
  const late = reports.pennant(host, [...own, ...joined].join('\n'));
  assert.equal(late.ok, true, late.lines.join(' '));
  assert.match(late.lines[0], new RegExp(`${own.length} with the joiner out of the session left out`));
  assert.equal(reports.pennant(host, [...joined, ...own].join('\n')).ok, false);
});

test('joining: a joiner still joining strikes the gong as alone, sends nothing, then joins as crew (#1385)', () => {
  const alone = 'listening=True joined=False together=False crew=False keeper=True';
  const joined = 'NET JOINING joined: listening=True joined=True together=True crew=True keeper=False; while joining the gong worked here 2 times and threw 0';
  const good = reports.joining({ host: '', client: [`NET JOINING the joiner strikes the gong while joining: worked here (${alone}), heard 0 before and 1 after`, `NET JOINING the joiner strikes the gong while joining: worked here (${alone}), heard 1 before and 2 after`, joined].join('\n') });
  assert.equal(good.some(reports.failing), false, good.join('\n'));
  assert.match(good[0], /2 times: 2 worked on its own machine as alone, 0 threw/);
  const before = 'listening=True joined=False together=True crew=True keeper=True';
  const broken = reports.joining({ host: '', client: [`NET JOINING the joiner strikes the gong while joining: threw RpcException (${before}): The NetworkBehaviour must be spawned before calling this method.`, joined.replace('2 times and threw 0', '0 times and threw 1')].join('\n') });
  assert.match(broken.at(-1), /FAIL .*1 strikes not worked as alone/, 'develop: counted as crew while joining, the send threw');
  assert.match(broken[0], /1 threw \(the first: threw RpcException/);
  assert.match(reports.joining({ host: '', client: joined }).at(-1), /FAIL .*no strike while joining/);
  assert.match(reports.joining({ host: '', client: `NET JOINING the joiner strikes the gong while joining: worked here (${alone}), heard 0 before and 1 after` }).at(-1), /FAIL .*not joined as crew/);
});

test("the hands run fails a friend's hands off their grip, a hold never worked, and a joiner that never finished (#1369)", () => {
  const holds = ['tiller', 'oar+oar', 'oar+oar', 'sheet', 'halyard', 'anchor', 'horn', 'bucket'];
  const shown = [...new Set(holds)];
  const row = (clock, who, held, gap) => `NET HANDS clock=${clock.toFixed(1)} ${who} has the joiner holding ${held}: its hands ${gap.toFixed(2)} and - m from their grips, going 0.10 and 0.00 m a second`;
  const make = (gapOf = () => 0.03, skip = '', done = true) => {
    const host = [], client = [];
    shown.forEach((held, i) => {
      if (held === skip) return;
      for (const t of [0, 0.5, 1.5, 2, 3]) {
        host.push(row(20 + i * 8 + t, 'host', held, t < 1 ? 0.6 : gapOf('host', held)));
        client.push(row(20 + i * 8 + t, 'joiner', held, t < 1 ? 0.6 : gapOf('joiner', held)));
      }
    });
    if (done) client.push('NET HANDS the joiner lets go: done');
    return { host: host.join('\n'), client: client.join('\n') };
  };
  const fails = (logs) => reports.hands(logs, reports.handsRun).some(reports.failing);
  assert.deepEqual(reports.handsRun.holds, shown);
  assert.equal(fails(make()), false, reports.hands(make(), reports.handsRun).join(' | '));
  assert.ok(reports.hands(make(), reports.handsRun, 'everything new').every((l) => l.startsWith('hands, everything new: ')), 'each line says which game it is of');
  assert.equal(fails(make((who, held) => (who === 'host' && held === 'oar+oar' ? 1.0 : 0.03))), true, "the host sees the friend's hands a metre off the oars");
  assert.equal(fails(make((who, held) => (who === 'joiner' && held === 'tiller' ? 0.2 : 0.03))), true, "the joiner's own hands off the tiller");
  assert.equal(fails(make(undefined, 'horn')), true, 'the horn never worked');
  assert.equal(fails(make(undefined, '', false)), true, 'the joiner never said it was done');
  assert.equal(reports.hands(make(), {}).some(reports.failing), false, 'the ashore run is held to no list of holds');
});

test('the knock, spar, lash, rest, breeze and tie runs each give a verdict that fails when their step did not happen or the copies disagree (#1368)', () => {
  const fails = (lines) => lines.some(reports.failing);
  const none = { host: '', client: '' };
  for (const [name, run] of Object.entries({ knock: () => reports.knock(none), spar: () => reports.spar(none), lash: () => reports.lash(none), rest: () => reports.rest(none), breeze: () => reports.breeze(none, none), tie: () => reports.tie(none, none) })) assert.ok(fails(run()), `${name} on empty logs: ${run().join(' | ')}`);


  const round = (r, how) => `NET SPAR round ${r}: the bundle ${how}`;
  const spar = (mast = 'stands', rounds = 10, gone = -1) => ({
    host: [`NET SPAR host 5 s after the step: the mast ${mast}, a spare gone`, ...Array.from({ length: rounds }, (_, r) => round(r, r === gone ? 'gone' : 'held by player 0, in the host\'s hand')), `NET SPAR the race: the host kept the bundle ${rounds} of 10`].join('\n'),
    client: 'NET SPAR joiner 5 s after the step: the mast stands, a spare gone',
  });
  assert.equal(fails(reports.spar(spar())), false, reports.spar(spar()).join(' | '));
  assert.ok(fails(reports.spar(spar('broken'))), "the host's mast still broken");
  assert.ok(fails(reports.spar(spar('stands', 10, 4))), 'a bundle lost in the race');
  assert.ok(fails(reports.spar(spar('stands', 6))), 'the race cut short');

  const said = (who, when, lashed, off) => `NET LASH ${who} ${when}: lashed ${lashed}, 2 beams, the own raft ${off.toFixed(3)} m from where it was lashed, 3.10 m from the raft's middle, a spare gone`;
  const handed = (who, when, off, rides) => `${said(who, when, 'True', off)}, run ${(when === 'handed back') === (who === 'host') ? 'here' : 'elsewhere'}, riding ${rides((when === 'handed back') === (who === 'host'))}, heel 1.5 deg`;
  const lash = (off = 0.02, load = 'True', handOff = 0.02, rides = (here) => (here ? 1 : 0)) => {
    const of = (who) => [...[10, 20, 30].map((s) => said(who, `lashed ${s} s`, 'True', off)), handed(who, 'handed to the joiner', handOff, rides), handed(who, 'handed back', handOff, rides), said(who, 'after the beams snapped', 'False', 2), said(who, 'after the load', load, 0)].join('\n');
    return { host: of('host'), client: of('joiner') };
  };
  assert.equal(fails(reports.lash(lash())), false, reports.lash(lash()).join(' | '));
  assert.ok(fails(reports.lash(lash(0.02, 'True', 1.8))), 'the own raft dropping away at a handover (B518)');
  assert.ok(fails(reports.lash(lash(0.02, 'True', 0.02, () => 0))), 'the new runner\'s own raft left on her own body (B518)');
  assert.ok(fails(reports.lash(lash(0.9))), 'the own raft drifting from where it was lashed');
  assert.ok(fails(reports.lash(lash(0.02, 'False'))), 'not lashed after the load');

  const restRow = (clock, who, j, h) => `NET REST clock=${clock.toFixed(1)} ${who} has the joiner ${j} and the host ${h}`;
  const restLogs = (disagree) => {
    const host = ['NET REST the joiner is sitting aboard'], client = ['NET REST the joiner is sitting aboard'];
    for (let i = 0; i < 20; i++) {
      host.push(restRow(30 + i * 0.5, 'host', 'Sitting,edge,0.80', 'Up,-,1.60'));
      client.push(restRow(30 + i * 0.5, 'joiner', disagree && i > 4 ? 'Up,-,1.60' : 'Sitting,edge,0.80', 'Up,-,1.60'));
    }
    return { host: host.join('\n'), client: client.join('\n') };
  };
  assert.equal(fails(reports.rest(restLogs(false))), false, reports.rest(restLogs(false)).join(' | '));
  assert.ok(fails(reports.rest(restLogs(true))), 'the host sees the friend standing while it sits');

  const wind = (world, toward, strength, breeze) => `t=${world} clock=${world.toFixed(2)} world=${world.toFixed(2)} hour=10.000 | wind toward ${toward.toFixed(2)} at ${strength.toFixed(3)} breeze ${breeze}`;
  const winds = (off) => ({
    host: [0, 2, 4, 6, 8].map((w) => wind(w, 200 + w, 1.5, 'blowing')).join('\n'),
    client: [1, 3, 5, 7].map((w) => wind(w, 200 + w + off, 1.5, 'blowing')).join('\n'),
  });
  assert.equal(fails(reports.breeze(none, winds(0.1))), false, reports.breeze(none, winds(0.1)).join(' | '));
  assert.ok(fails(reports.breeze(none, winds(20))), "the joiner's wind 20 degrees off the host's");

  const tied = (most) => ({ host: `x Log raft tied to post 1 on 2.6 m, ${most} m from it`, client: `x Log raft tied to post 1 on 2.6 m, ${most} m from it` });
  assert.equal(fails(reports.tie(none, tied(2.9))), false, reports.tie(none, tied(2.9)).join(' | '));
  assert.ok(fails(reports.tie(none, tied(9.5))), 'the raft far past its line from the post');
  assert.ok(fails(reports.tie(none, { ...tied(2.9), client: '' })), 'never tied on the joiner');
});

test('the pull, city, sail-in, land, stand-ins and games runs each give a verdict that fails when their step did not happen or the copies disagree (#1368)', () => {
  const fails = (lines) => lines.some(reports.failing);
  const none = { host: '', client: '' };
  for (const [name, run] of Object.entries({ pull: () => reports.pull(none), city: () => reports.city(none), citysail: () => reports.citySail(none), land: () => reports.land(none), standins: () => reports.standIns(none), games: () => reports.gamesPlayed(none) })) assert.ok(fails(run()), `${name} on empty logs: ${run().join(' | ')}`);

  const pulled = { host: 'NET PULL a crew mate out of the water', client: 'NET PULLED aboard the Log raft' };
  assert.equal(fails(reports.pull(pulled)), false, reports.pull(pulled).join(' | '));
  assert.ok(fails(reports.pull({ ...pulled, client: '' })), 'the host pulled, the friend never came aboard');

  const laid = (streets, buildings) => `CITY laid: ${streets} streets (4000 m, 0 m of them under the plan's line, 3900 m laid by the plan over the ground as drawn), the waterfront (12), 3 squares, the quay, ${buildings} buildings (4 open over water, 2 laid with no box of their own: shells, open recipes and those over water) and 40 street signs (1 moved off another street, 0 left out) over 90 frames; 2 door quays paved`;
  assert.equal(fails(reports.city({ host: laid(60, 410), client: laid(60, 410) })), false, reports.city({ host: laid(60, 410), client: laid(60, 410) }).join(' | '));
  assert.ok(fails(reports.city({ host: laid(60, 410), client: laid(60, 395) })), 'the two copies laid different cities');
  assert.ok(fails(reports.city({ host: laid(60, 410), client: '' })), 'the joiner never laid it');

  const sailed = "CITY SAIL IN Mawas (bone, seed 13): the Log raft 900 m off its quay's end at (10, 20), heading at it, the sail set; a fair wind toward 30 degrees on the quarter for 300 s";
  const inWorld = (name) => `CITY laid in the sailing world: ${name} of bone 4.2 s after its island was raised (4.0 s of the game's clock), over 80 frames`;
  assert.equal(fails(reports.citySail({ host: `${sailed}\n${inWorld('Mawas')}`, client: inWorld('Mawas') })), false);
  assert.ok(fails(reports.citySail({ host: `CITY SAIL IN its island not made within 60 s\n${inWorld('Mawas')}`, client: inWorld('Mawas') })), 'the jump failed');
  assert.ok(fails(reports.citySail({ host: `${sailed}\n${inWorld('Mawas')}`, client: '' })), 'the joiner never had the city laid');

  const note = (when, kind, x) => `NET LAND ${when} ${kind} at ${x.toFixed(2)},1.20,5.00 ground 1.00`;
  const beach = (loadedX) => ['laid', 'back', 'loaded'].flatMap((w) => [note(w, 'WovenSail', w === 'loaded' ? loadedX : 3), note(w, 'Resin', 7), note(w, 'Mast', 9)]);
  const land = (loadedX = 3.1, farOff = 0.05) => ({
    host: [...beach(loadedX), 'NET LAND 6 km off: the village\'s island dropped', 'NET LAND far host 41 Flax at 100.00,2.00,200.00 ground 2.00 kinematic False'].join('\n'),
    client: ['NET LAND the joiner pulled a bundle', 'NET LAND the joiner holds the sail', `NET LAND far joiner 41 Flax at ${(100 + farOff).toFixed(2)},2.00,200.00 ground 2.00 kinematic False`].join('\n'),
  });
  assert.equal(fails(reports.land(land())), false, reports.land(land()).join(' | '));
  assert.ok(fails(reports.land(land(8))), 'the woven sail moved 5 m across the save');
  assert.ok(fails(reports.land(land(3.1, 4))), 'the flax bundle 4 m apart on the two copies');
  assert.ok(fails(reports.land({ ...land(), client: land().client.replace('pulled a bundle', 'pulled nothing') })), 'the joiner pulled nothing');

  const stand = (who, metres, sum) => `NET STANDINS ${who} metres=${metres} level=${metres > 1000 ? 2 : 1} plain=900 block=40 blocksum=${sum.toFixed(1)} sails=1.00/12`;
  const standLogs = (joinerSum) => ({ host: [400, 1500, 4000].map((m) => stand('host', m, 123.4)).join('\n'), client: [400, 1500, 4000].map((m) => stand('joiner', m, m === 4000 ? joinerSum : 123.4)).join('\n') });
  assert.equal(fails(reports.standIns(standLogs(123.4))), false, reports.standIns(standLogs(123.4)).join(' | '));
  assert.ok(fails(reports.standIns(standLogs(99))), "the joiner drew her block otherwise at 4 km");
  assert.equal(fails(reports.standIns(standLogs(123.9))), false, 'a boom a hair further out as her block was made is the same ship');

  const said = (who, steps) => steps.map((s) => `NET GAMES the ${who} ${s}`).join('\n');
  const steps = ['strikes the game post', 'holds the game post', 'lets go: Counting', 'holds the game post again', 'lets go: CalledOff', 'strikes the race stake', 'holds the race stake', 'strikes the bell'];
  const end = (tolled) => `NET GAMES clock=160.0 x rung=0 flat=0 tolled=${tolled} | post`;
  const games = (joinerSteps = steps, tolled = 5, hostTolled = 5) => ({ host: `${said('host', steps)}\n${end(hostTolled)}`, client: `${said('joiner', joinerSteps)}\n${end(tolled)}` });
  assert.equal(fails(reports.gamesPlayed(games())), false, reports.gamesPlayed(games()).join(' | '));
  assert.ok(fails(reports.gamesPlayed(games(steps.filter((s) => s !== 'strikes the bell')))), 'the joiner never reached the bell');
  assert.ok(fails(reports.gamesPlayed(games(steps.map((s) => s.replace('CalledOff', 'Playing'))))), 'the round called off on one copy and played on the other');
  assert.ok(fails(reports.gamesPlayed(games(steps, 1))), 'the copies disagree on how often the bell tolled');
  assert.ok(fails(reports.gamesPlayed(games(steps, 0, 0))), 'the bell never tolled for the race (B523: a race strike tolls, it does not ring for a raft)');
});

test("the host's view of a friend's hands has 2 s to catch up after taking hold; the friend's own hands are judged from when they reach the grip, 2 s after at the latest, and how long that took is said (#1420, the curator's rulings)", () => {
  const row = (clock, who, gap) => `NET HANDS clock=${clock.toFixed(1)} ${who} has the joiner holding sheet: its hands ${gap.toFixed(2)} and - m from their grips, going 0.10 and 0.00 m a second`;
  const logs = (who, late) => {
    const rows = [row(50, who, 0.6), row(50.5, who, 0.3), row(51.5, who, late), row(52, who, 0.03), row(53, who, 0.02)];
    const other = who === 'host' ? 'joiner' : 'host';
    const quiet = [50, 50.5, 51.5, 52, 53].map((t) => row(t, other, 0.02));
    return who === 'host' ? { host: rows.join('\n'), client: quiet.join('\n') } : { host: quiet.join('\n'), client: rows.join('\n') };
  };
  const fails = (l) => reports.hands(l, { most: reports.handsRun.most }).some(reports.failing);
  assert.equal(fails(logs('host', 0.09)), false, "the friend's body still stepping in 1.5 s after the host saw the hold");
  assert.equal(fails(logs('joiner', 0.12)), false, 'the friend still walking to the grip 1.5 s after taking hold');
  const own = (...gaps) => ({ host: row(50, 'host', 0.02), client: gaps.map((g, i) => row(50 + i * 0.5, 'joiner', g)).join('\n') });
  assert.equal(fails(own(1.61, 0.79, 0.12, 0.01, 0.01, 0.01)), false, 'a walk of 1.6 m');
  assert.match(reports.hands(own(1.61, 0.79, 0.12, 0.01, 0.01, 0.01), reports.handsRun).join(' | '), /own body: at most 0\.01 m from the grip over 3 moments .*on the grip 1\.5 s after/);
  assert.equal(fails(own(0.6, 0.02, 0.09, 0.02, 0.02)), true, 'off the grip again once it was reached');
  assert.equal(fails(own(1.6, 1.2, 0.8, 0.4, 0.09, 0.02)), true, 'not there 2 s after taking hold');
  assert.match(reports.hands(own(1.6, 1.2, 0.8, 0.4, 0.3), reports.handsRun).join(' | '), /the grip never reached/);
  assert.equal(fails({ host: [row(50, 'host', 0.6), row(52, 'host', 0.09)].join('\n'), client: row(50, 'joiner', 0.02) }), true, 'the host still sees them off 2 s after');
});

test('the mast lightning run passes only when both machines glow and are struck on the same mast within 2 s, and nothing glows out of the storm (B511)', () => {
  const row = (who, world, flash, glowing) => `NET MASTGLOW ${who} world=${world.toFixed(1)} flash=${flash.toFixed(3)} glowing=${glowing} sign=0.00 waiting=none split=0 ship=0,0 sea=2.0 remote=0`;
  const laid = 'NET MASTGLOW the host lays the ship 600 m off a great storm\'s heart at (12000, 20500), its flash 0.62, at world=111560.0; her sails set, their sheets eased, the wind set by hand to 2.0';
  const machine = (who, lag, more = []) => [
    row(who, 111540, 0, 'none'),
    row(who, 111542, 0, 'none'),
    `NET MASTGLOW ${who} glow on Ship mast 0 world=${(111580.4 + lag).toFixed(2)} flash=0.512`,
    "LIGHTNING glow on Ship's mast 0: St Elmo's fire, its sign 1.02, flash near her 0.51",
    row(who, 111582, 0.512, 'Ship:0'),
    who === 'host' ? "LIGHTNING from the storm down Ship's mast 0 at (12000.0, 31.0, 20500.0): sent to every peer" : 'LIGHTNING heard from the keeper: struck Mast 0 of Ship at (12000.0, 31.0, 20500.0) tick 9',
    `NET MASTGLOW ${who} strike Ship mast 0 world=${(111585.1 + lag).toFixed(2)} split=1`,
    `NET MASTGLOW ${who} glow gone world=${(111585.2 + lag).toFixed(2)}`,
    ...more,
  ].join('\n');
  const fails = (host, client) => reports.mastLightning({ host, client }).some(reports.failing);
  const host = `${laid}\n${machine('host', 0)}`;
  assert.equal(fails(host, machine('joiner', 0.8)), false, reports.mastLightning({ host, client: machine('joiner', 0.8) }).join(' | '));
  assert.equal(fails(host, machine('joiner', 3.5)), true, 'the joiner 3.5 s late');
  assert.equal(fails(host, machine('joiner', 0.8).replace('strike Ship mast 0', 'strike Ship mast 1')), true, 'another mast struck');
  assert.equal(fails(host, machine('joiner', 0.8).replace('split=1', 'split=0')), true, 'struck and not split');
  assert.equal(fails(host, machine('joiner', 0.8).replace(/LIGHTNING heard from the keeper.*\n/, '')), true, 'the strike never heard');
  assert.equal(fails(host, machine('joiner', 0.8, [row('joiner', 111700, 0, 'Ship:1')])), true, 'a glow with no flash near her');
  assert.equal(fails(host, machine('joiner', 0.8).replace('flash near her 0.51', 'flash near her 0.00')), true, 'the game glowed out of the storm');
  assert.equal(fails(machine('host', 0), machine('joiner', 0.8)), true, 'never laid by the storm');
  assert.equal(fails('', ''), true);
});

test('the chafe run passes only when both see the sheet fray, part and flog, and the joiner\'s knot reaches the host and sets the sail again (B512)', () => {
  const row = (who, world, parted) => `NET CHAFE ${who} world=${world.toFixed(1)} chafe=${parted ? '1.000' : '0.990'} frayed=${parted ? 0 : 1} parted=${parted ? 1 : 0} sheetParted=${parted ? 1 : 0} knots=0 push=0 straining=0 remote=0`;
  const whole = (who, world) => `NET CHAFE ${who} world=${world.toFixed(1)} chafe=0.000 frayed=0 parted=0 sheetParted=0 knots=1 push=310 straining=0 remote=0`;
  const machine = (who, lag) => [
    `NET CHAFE ${who} frayed Log raft sheet 0 world=${(60 + lag).toFixed(2)}`,
    row(who, 61, false),
    `NET CHAFE ${who} parted Log raft sheet 0 world=${(70 + lag).toFixed(2)}`,
    row(who, 71, true),
    row(who, 72, true),
    `NET CHAFE ${who} whole Log raft sheet 0 world=${(80 + lag).toFixed(2)}`,
    whole(who, 81),
  ].join('\n');
  const host = ['NET CHAFE the host lays the raft 400 m off the dock on a beam reach, both aboard', 'CHAFE Log raft sheet 0: frayed, loaded 1.20 of its 500 N', 'CHAFE Log raft sheet 0: knotted, 0.25 m shorter', machine('host', 0)].join('\n');
  const knot = ["NET CHAFE joiner closes an empty hand (empty) on the parted sheet's end 1.40 m off, 3.0 degrees from its look, world=78.00", 'NET CHAFE joiner: the hand knotted it, world=80.10'];
  const joiner = [...knot, machine('joiner', 0.3)].join('\n');
  const fails = (h, j) => reports.chafe({ host: h, client: j }).some(reports.failing);
  assert.equal(fails(host, joiner), false, reports.chafe({ host, client: joiner }).join(' | '));
  assert.equal(fails(host, joiner.replace(/NET CHAFE joiner frayed.*\n/, '')), true, 'the joiner never saw it frayed');
  const far = (h, j) => reports.chafeFar({ host: h, client: j }).some(reports.failing);
  assert.equal(far(host.replaceAll('remote=0', 'remote=1'), joiner), false, reports.chafeFar({ host: host.replaceAll('remote=0', 'remote=1'), client: joiner }).join(' | '));
  assert.equal(far(host, joiner), true, 'far off, the host ran the raft itself, so the friend\'s pull was never told');
  assert.equal(fails(host, joiner.replaceAll('sheetParted=1', 'sheetParted=0')), true, "the joiner's sail never flogged");
  assert.equal(fails(host, joiner.replace(/NET CHAFE joiner whole.*\n/, '')), true, 'never whole on the joiner');
  assert.equal(fails(host.replace('CHAFE Log raft sheet 0: knotted, 0.25 m shorter\n', ''), joiner), true, 'the knot never reached the host');
  assert.equal(fails(host, joiner.replace('the hand knotted it', 'FAIL, the hand did NOT knot it in 8 s')), true, 'knotted by the call, not the hand');
  assert.equal(fails(host, joiner.replace('(empty)', '(NOT empty)')), true, 'a full hand');
  assert.equal(fails(host, joiner.replace(/sheetParted=0 knots=1/, 'sheetParted=1 knots=1')), true, 'the sail never set again');
  assert.equal(fails('', ''), true);
});

test('pennant: the moments a boat tumbles or spins in a wave (turning over 45 degrees a row or rolled past 60) are left out, as the raft thrown over by a rogue wave (#1432)', () => {
  const row = (who, clock, heading, roll, pennant) => `t=1.0 ${who} listening=True clients=2 clock=${clock} world=1 hour=1 times=1.0 | Log raft at (1.00,0.00,2.00) water=0.00 heading=${heading} rudder=0 roll=${roll} blade=0.0 pennant=${pennant} | wind toward 90.00 at 3.000 breeze none`;
  const host = [row('host', '9.00', '10', '0.0', '20.0/0.0'), row('host', '10.00', '10', '0.0', '20.0/0.0'), row('host', '11.00', '10', '0.0', '20.0/0.0'), row('host', '11.50', '298', '-1.4', '-177.6/0.0'), row('host', '12.00', '194', '-100.1', '-46.3/0.0'), row('host', '13.00', '104', '172.1', '-14.7/0.0')].join('\n');
  const joiner = [row('client', '0.00', '10', '0.0', '20.0/0.0'), row('client', '9.50', '10', '0.0', '20.0/0.0'), row('client', '10.60', '10', '0.0', '21.0/0.0'), row('client', '12.20', '173', '-121.2', '-27.0/0.0'), row('client', '12.70', '110', '174.4', '-60.0/0.0')].join('\n');
  const r = reports.pennant(host, joiner);
  assert.ok(r.ok, r.lines[0]);
  assert.equal(r.kinds.breeze.n, 1);
  assert.match(r.lines[0], /2 while a boat tumbles or spins left out/);
});

test('the meet run: two masters meet and part, a frame that moves the raft past her going by over 5 cm failing it (B229)', () => {
  const row = (who, w, here, step, x = 0, aboard = 1, water = '0.100') => `NET MEET ${who} world=${w.toFixed(2)} at=${(x + w).toFixed(3)},0.500,0.000 turn=0.00,200.00,0.00 water=${water} runs=${here ? 'here' : 'there'} step=${step} spin=0.400 aboard=${aboard} stage=Meeting`;
  const rows = (who, hereAt) => Array.from({ length: 60 }, (_, i) => 3600 + i * 0.25).map((w) => row(who, w, hereAt(w), '0.0100'));
  const hostHere = (w) => w >= 3606 && w < 3610, joinerHere = (w) => !hostHere(w);
  const host = ['NET MEET the clock is at 3594.0 s; the host flies in from 2300 m off the raft at (1, 2) to 1600 m', ...rows('host', hostHere)].join('\n');
  const client = rows('joiner', joinerHere).join('\n');
  const lines = reports.meet({ host, client });
  assert.equal(lines.filter(reports.failing).length, 0, lines.join('\n'));
  assert.match(lines[0], /as they met \(3605\.75 s\) the host's copy had her 0\.000 m from the joiner's/);
  const jumped = client.replace('world=3606.25 at=3606.250,0.500,0.000 turn=0.00,200.00,0.00 water=0.100 runs=there step=0.0100', 'world=3606.25 at=3606.250,0.500,0.000 turn=0.00,200.00,0.00 water=0.100 runs=there step=0.1349');
  assert.ok(reports.meet({ host, client: jumped }).some((l) => /joiner's machine.*FAIL/.test(l)));
  const off = client.replace(/aboard=1 stage=Meeting$/m, 'aboard=0 stage=Meeting');
  assert.ok(reports.meet({ host, client: off }).some((l) => /off her deck/.test(l)));
  assert.match(reports.meet({ host: host.replace(/NET MEET the clock.*\n/, ''), client })[0], /FAIL/);
});

test('the handover run: the leak and the lashed tiller kept by each machine that takes the raft, a peg turned north failing it (B517)', () => {
  const row = (who, w, here, holed, peg, heading) => `NET HANDOVER ${who} world=${w}.0 runs=${here ? 'here' : 'there'} holed=${holed} pegged=1 peg=${peg} heading=${heading} owner=0`;
  const client = ["NET HANDOVER the joiner's machine runs the raft: it holes her (2.00), sets her sail and lashes her tiller at 200.0 deg",
    row('joiner', 1, true, '2.00', '200.0', '200.0'), row('joiner', 2, false, '2.00', '200.0', '200.0'), row('joiner', 3, true, '2.00', '200.0', '201.0'), row('joiner', 4, true, '2.00', '200.0', '199.0')].join('\n');
  const good = [row('host', 0, true, '0.00', '0.0', '90.0'), 'NET HANDOVER the host swims to 300 m off the raft at (1, 2)', row('host', 1, false, '0.00', '0.0', '200.0'), row('host', 2, true, '2.00', '200.0', '200.0'), row('host', 3, false, '2.00', '200.0', '200.0'), 'NET HANDOVER the joiner has left', row('host', 5, false, '2.00', '200.0', '198.0'), 'NET HANDOVER the host swims back to 300 m off the raft, asleep at (1, 2)', row('host', 6, true, '2.00', '200.0', '198.0')].join('\n');
  const lines = reports.handover({ host: good, client });
  assert.equal(lines.filter((l) => l.includes('FAIL')).length, 0, lines.join('\n'));
  const north = good.replace("host world=2.0 runs=here holed=2.00 pegged=1 peg=200.0 heading=200.0", "host world=2.0 runs=here holed=0.00 pegged=1 peg=0.0 heading=150.0");
  assert.match(reports.handover({ host: north, client })[1], /FAIL: the leak changed, the peg changed, heading over 25 deg off/);
});

test('pennant: a moment the host has the wind turn between its rows, the joiner not yet in the host\'s wind, or the host\'s own pennant swinging over 30 degrees within a row, is left out (#1434)', () => {
  const row = (who, clock, pennant, way, strength) => `t=1.0 ${who} listening=True clients=2 clock=${clock} world=1 hour=1 times=1.0 | Log raft at (1.00,0.00,2.00) water=0.00 heading=139 rudder=0 roll=-2.0 blade=0.0 pennant=${pennant} | wind toward ${way} at ${strength} breeze none`;
  const steady = (who, from, to, pennant, way) => Array.from({ length: to - from + 1 }, (_, i) => row(who, `${from + i}.00`, pennant, way, '2.000'));
  const host = [...steady('host', 9, 30, '17.6/0.0', '156.00'), row('host', '30.80', '105.5/0.0', '244.03', '2.131'), ...steady('host', 31, 40, '105.5/0.0', '244.03'), row('host', '41.00', '71.8/77.5', '244.03', '0.100'), row('host', '42.00', '-106.2/18.3', '244.03', '0.100'), ...steady('host', 43, 50, '-106.2/18.3', '244.03')].join('\n');
  const joiner = [row('client', '0.00', '17.6/0.0', '156.00', '2.000'), row('client', '2.00', '160.0/0.0', '215.00', '1.600'), row('client', '12.00', '160.0/0.0', '215.00', '1.600'), ...steady('client', 13, 29, '17.6/0.0', '156.00'), row('client', '30.10', '17.5/0.0', '156.00', '2.000'), ...steady('client', 31, 40, '105.5/0.0', '244.03'), row('client', '41.50', '-73.9/59.8', '244.03', '0.100'), ...steady('client', 46, 50, '-106.2/18.3', '244.03')].join('\n');
  const r = reports.pennant(host, joiner);
  assert.ok(r.ok, r.lines[0]);
  assert.match(r.lines[0], /1 with the joiner not yet in the host's wind \(over 20 degrees off it\) left out/);
  assert.match(r.lines[0], /1 with the host's own pennant swinging over 30 degrees between its rows left out/);
  const never = joiner.replace(/wind toward [\d.]+ at [\d.]+/g, 'wind toward 215.00 at 1.600');
  assert.match(reports.pennant(host, never).lines[0], /FAIL, the joiner not in the host's wind/);
});

test('cityAwayLate: a friend joining after the host left a city takes the swings the host kept (#1401)', () => {
  const host = ['NET CITYLATE the host pushed doorway 5 at 76.5 s of the world, alone: open', 'NET CITYLATE the host pushed doorway 6 at 78.5 s of the world, alone: open', 'NET CITYLATE the host pushed doorway 7 at 80.5 s of the world, alone: open', 'NET CITYLATE the host away, its city let go at 95.0 s of the world, 2 swings kept, players 1; of its pushes kept: 5:open 6:open'].join('\n');
  const made = "NET CITYLATE the joiner's doors made at 300.0 s of the world";
  const took = (ds) => [...ds.map((d) => `CITY DOOR ${d} open, as swung while this machine's doors here were not made`), made].join('\n');
  assert.ok(reports.cityAwayLate({ host, client: took([5, 6]) }).ok);
  const r = reports.cityAwayLate({ host, client: took([5]) });
  assert.equal(r.ok, false);
  assert.match(r.lines[0], /6 not taken/);
  assert.equal(reports.cityAwayLate({ host: host.replace('players 1', 'players 2'), client: took([5, 6]) }).ok, false);
});

test('towOwn: a friend running her own boat with a log astern must feel the line pull on her own machine (#1378)', () => {
  const row = (who, clock, runs, pull) => `NET TOWOWN clock=${clock}.0 ${who} runs=${runs} towed=True pull=${pull} pace=1.20 apart=6.0`;
  const host = Array.from({ length: 12 }, (_, i) => row('host', i, 'False', 0)).join('\n');
  const felt = Array.from({ length: 12 }, (_, i) => row('joiner', i, 'True', i % 2 ? 300 : 0)).join('\n');
  const none = Array.from({ length: 12 }, (_, i) => row('joiner', i, 'True', 0)).join('\n');
  assert.doesNotMatch(reports.towOwn({ host, client: felt })[0], /FAIL/);
  assert.match(reports.towOwn({ host, client: none })[0], /FAIL/);
  assert.match(reports.towOwn({ host, client: '' })[0], /FAIL, the joiner never ran/);
});

test('the harpoonhand run: the line kept on the raft, cut when the raft is gone, and an empty gun winding only the rest, each failing when lost (B519)', () => {
  const r = (who, when, runs, gun, held, wound = '0.0') => `NET HARPOONHAND ${who} ${when}: runs=${runs} gun=${gun} held=${held} out=18.0 wound=${wound}`;
  const logs = (joinerGun = 'Holding', cutGun = 'Empty', loaded = 'NET HARPOONHAND joiner loaded 4.1 s after taking her, wound 5.9 s when it took her') => ({
    host: [r('host', 'fired', 'here', 'Holding', 'boat'), r('host', 'B', 'here', 'Holding', 'boat'), r('host', 'C', 'here', cutGun, cutGun === 'Empty' ? 'none' : 'boat'), r('host', 'wound', 'here', 'Empty', 'none', '6.0')].join('\n'),
    client: [r('joiner', 'took her 1', 'here', joinerGun, joinerGun === 'Holding' ? 'boat' : 'none'), 'NET HARPOONHAND the joiner stows the raft', loaded].join('\n'),
  });
  const fails = (l) => l.some((x) => x.includes('FAIL'));
  assert.equal(fails(reports.harpoonHand(logs())), false, reports.harpoonHand(logs()).join('\n'));
  assert.ok(fails(reports.harpoonHand(logs('Loaded'))), 'the line lost at the first handover');
  assert.ok(fails(reports.harpoonHand(logs('Holding', 'Holding'))), 'still holding a raft that is gone');
  assert.ok(fails(reports.harpoonHand(logs('Holding', 'Empty', 'NET HARPOONHAND joiner loaded 0.0 s after taking her, wound 0.0 s when it took her'))), 'loaded again at once');
});

test('the handback run compares each runner\'s last fingerprint with the next runner\'s, and fails on any piece lost (B520)', () => {
  const row = (who, w, f = {}) => {
    const v = { holed: 1.5, fought: 0, burnt: 0.1, pegged: 1, peg: 200, sails: 0.3, parted: 2, lashed: 1, beams: 2, riding: 1, gun: 'Holding', held: 'boat', cargo: 12, water: 300, ...f };
    return `NET HANDBACK ${who} world=${w}.0 runs=here holed=${v.holed} fought=${v.fought} burnt=${v.burnt} pegged=${v.pegged} peg=${v.peg} sails=${v.sails} parted=${v.parted} lashed=${v.lashed} beams=${v.beams} riding=${v.riding} gun=${v.gun} held=${v.held} cargo=${v.cargo} water=${v.water}`;
  };
  const there = (who, w) => `NET HANDBACK ${who} world=${w}.0 runs=there`;
  const make = (after = {}) => {
    const host = [], joiner = [];
    const spell = (who, from, f) => { for (let w = from; w < from + 5; w++) { (who === 'host' ? host : joiner).push(row(who, w, f)); (who === 'host' ? joiner : host).push(there(who === 'host' ? 'joiner' : 'host', w)); } };
    spell('host', 10, {}); spell('joiner', 20, after); spell('host', 30, after); spell('joiner', 40, after); spell('host', 50, after);
    return { host: host.join('\n'), client: joiner.join('\n') };
  };
  const fails = (l) => l.some((x) => x.includes('FAIL'));
  assert.equal(fails(reports.handback(make())), false, reports.handback(make()).join('\n'));
  assert.equal(reports.handback(make()).filter((l) => /handover \d/.test(l)).length, 4);
  for (const [piece, f] of [['leaks', { holed: 0 }], ['the tiller', { pegged: 0, peg: 0 }], ['sails', { sails: 0, parted: 0 }], ['the gun', { gun: 'Loaded', held: 'none' }], ['the raft', { riding: 0 }]]) {
    const lines = reports.handback(make(f));
    assert.ok(lines.some((l) => l.includes('FAIL') && l.includes(piece)), `${piece} lost: ${lines.join(' | ')}`);
  }
  assert.equal(fails(reports.handback(make({ cargo: 0, burnt: 0.4 }))), false, 'cargo (#1404) and a fire burning on are notes, not failures');
  const loose = make();
  for (const k of ['host', 'client']) loose[k] = loose[k].replaceAll('lashed=1 beams=2 riding=1', 'lashed=0 beams=0 riding=0');
  assert.ok(reports.handback(loose).some((l) => l.includes('FAIL') && l.includes('B522')), 'a raft loose at setup fails (B522)');
});

test('a coconut the joiner takes is gone from the ground and in their hand on both machines, then lies where they let it go (#1559)', () => {
  const row = (who, clock, left, drawn, nut) => `NET NUTS clock=${clock} ${who} left=${left} drawn=${drawn} nut=${nut}`;
  const run = (who, { left = 0, drawn = 0, held = '101:Held:1@4.00,2.10,6.00', end = '101:Free:-1@4.10,1.30,6.20' } = {}) => [
    row(who, 18, 1, 1, 'none'), row(who, 19, 1, 1, 'none'), row(who, 22, left, drawn, held), row(who, 30, left, drawn, end)].join('\n');
  const good = reports.coconuts({ host: run('host'), client: `NET NUTS the joiner closes a hand on it\n${run('joiner')}` });
  assert.ok(good.some((l) => /as meant$/.test(l)) && !good.some((l) => reports.failing(l)), good.join('\n'));
  const wrong = [
    { host: run('host', { drawn: 1 }), client: run('joiner') },
    { host: run('host', { held: 'none' }), client: run('joiner') },
    { host: run('host', { held: '101:Held:0@4.00,2.10,6.00' }), client: run('joiner') },
    { host: run('host'), client: run('joiner', { left: 1 }) },
    { host: run('host'), client: run('joiner', { end: '101:Free:-1@9.00,1.30,6.20' }) },
    { host: run('host'), client: '' },
  ];
  for (const logs of wrong) assert.ok(reports.coconuts(logs).some((l) => reports.failing(l)), JSON.stringify(logs));
});

test('a friend\'s ship on a reef far from the host: the same holes and water on both, and no strike heard again as the host takes her over (#1575, #1577)', () => {
  const row = (who, world, here, f) => `NET REEF ${who} world=${world.toFixed(1)} step=Filling runs=${here ? 'here' : 'there'} strikes=${f.strikes} broken=${f.broken} leak=11.51 water=${f.water.toFixed(3)} speed=0.10 aground=1 off=4200`;
  const make = ({ hostBroken = 3, fills = 0.0115, hostWater = 1, heardAgain = 0, watched = 18 } = {}) => {
    const host = [], joiner = [];
    for (let i = 0; i < 28; i++) {
      const water = fills * i;
      joiner.push(row('joiner', 100 + i, true, { strikes: 1, broken: 3, water }));
      host.push(row('host', 100.4 + i, false, { strikes: 1, broken: hostBroken, water: water * hostWater }));
    }
    for (let i = 0; i < watched; i++) {
      host.push(row('host', 130 + i, true, { strikes: 1 + heardAgain, broken: hostBroken, water: 0.35 }));
      joiner.push(row('joiner', 130.2 + i, false, { strikes: 1, broken: 3, water: 0.35 }));
    }
    return { host: host.join('\n'), client: joiner.join('\n') };
  };
  const fails = (logs) => reports.reef(logs).some(reports.failing);
  assert.equal(fails(make()), false, reports.reef(make()).join(' | '));
  assert.equal(fails(make({ hostBroken: 0 })), true, 'the host never saw the hole');
  assert.equal(fails(make({ fills: 0 })), true, 'the friend\'s ship never filled');
  assert.equal(fails(make({ hostWater: 0 })), true, 'the host never saw the water');
  assert.equal(fails(make({ heardAgain: 1 })), true, 'the old strike heard again at the handover');
  assert.equal(fails(make({ watched: 3 })), true, 'the host hardly ran her');
  assert.equal(fails({ host: '', client: '' }), true, 'nothing happened');
});

test('a fire on two machines is the same when its patch steps are, though one is a send behind by the clock (X17)', () => {
  const of = (who, burning, stepHash = 'aa') => [30, 60, 120].flatMap((c) => [`NET FIRE clock=${c} ${who} hash=${who}${c} burning=${burning(c)} sent=${c} taken=${c} fire=${c}`, `NET FIRE step=${c * 4} ${who} hash=${stepHash} burning=${burning(c)}`]).join('\n');
  const fails = (host, client) => reports.fire({ host, client }).some(reports.failing);
  const host = of('host', (c) => c * 10);
  assert.equal(fails(host, of('joiner', (c) => c * 10 - 6)), false, 'a send behind');
  assert.equal(fails(host, of('joiner', (c) => c * 10, 'bb')), true, 'another hash at the same step');
  assert.equal(fails(host, of('joiner', (c) => c * 5)), true, 'half the fire');
});

test('a two-player report line saying the two machines disagree fails the run (B513)', () => {
  const disagree = (lines) => lines.filter((l) => /NOT (the same|as meant|within one|on the host)/.test(l));
  const failsOn = (name, lines, also = /./) => {
    const said = disagree(lines).filter((l) => also.test(l));
    assert.ok(said.length > 0, `${name} said no disagreement: ${lines.join(' | ')}`);
    for (const l of said) assert.ok(reports.failing(l), `${name}: ${l}`);
  };
  failsOn('washup things', reports.washedThings({ host: 'NET THINGS at clock 10.0: bundles 2 | 1 Lying (1.0, 0.1, 2.0) | 2 Lying (3.0, 0.1, 4.0)', client: 'NET THINGS at clock 10.0: bundles 1 | 1 Held (1.0, 0.1, 2.0) | 3 Lying (5.0, 0.1, 6.0)' }));
  failsOn('shelf', reports.shelf({ host: 'NET SHELF clock=1 host sees 2 on the shelf; its own hand 1, the other\'s none', client: 'NET SHELF clock=1 joiner sees 3 on the shelf; its own hand none, the other\'s none' }));
  const dip = (who, n) => `NET HANDS clock=1.0 ${who} sees the joiner's bucket dip ${n} times in a second`;
  const holding = (who) => `NET HANDS clock=1.0 ${who} has the joiner holding bucket: its hands 0.01 and 0.01 m from their grips`;
  failsOn('the bucket dips', reports.hands({ host: `${holding('host')}\n${dip('host', 0)}`, client: `${holding('joiner')}\n${dip('joiner', 3)}` }), /bucket/);
  const hurryRow = (who) => `NET HURRY clock=20.0 ${who} times=8.00 raft=(1.00,0.10,2.00) sitting\n`;
  failsOn('the hurry', reports.hurry({ host: hurryRow('host') + 'HURRY told: Light, x\nHURRY told: Wind, x\n', client: hurryRow('joiner') + 'HURRY told: Light, x\n' }));
  const village = (who, hash) => `NET VILLAGE FIRE clock=10 ${who} Hut 1 hash=${hash} burning=1 burnt=0 roofGone=False fire=5`;
  failsOn('village fire', reports.villageFire({ host: village('host', 'aa'), client: village('joiner', 'bb') }));
  const fire = (who, hash) => `NET FIRE clock=10 ${who} hash=${hash} burning=2 sent=1 taken=1 fire=40`;
  failsOn('fire', reports.fire({ host: fire('host', 'aa'), client: fire('joiner', 'bb') }));
  failsOn('the ship\'s posts', reports.shipAlongside({ host: 'NET SHIP POSTS host 1 2 3', client: 'NET SHIP POSTS joiner 1 2' }), /posts/);
  const flyHost = ['NET FLY clock=20.0 host has the joiner at (1.00,25.00,2.00)', 'NET FLY clock=30.0 host has the joiner at (1.00,-1.00,17.00)'].join('\n');
  const flyJoiner = ['NET FLY the joiner flies', 'NET FLY clock=20.0 joiner has the joiner at (1.20,25.00,2.00) flying', 'NET FLY clock=30.0 joiner has the joiner at (1.00,-1.00,17.00) in the water'].join('\n');
  failsOn('fly\'s end', reports.fly({ host: flyHost, client: flyJoiner }));
  const heaps = (who, kind) => `NET CASTLES clock=30 ${who} has 1 heaps: 0,0.36,${kind},1.00,2.00; the mould Free 5.00,0.90,6.00`;
  const shipRow = (who) => `NET SHIP clock=10.0 ${who} ship=Ship mine=Ship crew=2 at=(1.0,2.0) speed=1.0 set=0.5 heading=90`;
  assert.ok(reports.castles({ host: heaps('host', 'castle'), client: ['NET CASTLES the joiner scoops a mound', heaps('joiner', 'castle')].join('\n') }).some((l) => reports.failing(l) && /knocked down/.test(l)), 'a castle never knocked down fails');
  assert.ok(reports.ship({ host: shipRow('host'), client: shipRow('joiner') }).some((l) => reports.failing(l) && /ladder/.test(l)), 'the host never seeing the joiner on the ladder fails');
});

test('a friend who leaves mid-round frees the game post: the round over, their ribbon gone, the crew free to rest (B434)', () => {
  const client = 'NET GAMES the joiner leaves the session mid-round: Playing';
  const took = 'POST Game post took out 1 gone from the session: 1 in, the round over with no winner';
  const host = (round, ribbons, post) => `${took}\nNET GAMES the host after the joiner left: the round ${round}, ${ribbons} ribbons on the post, the post ${post}`;
  const fails = (l) => l.some((x) => reports.failing(x));
  assert.equal(fails(reports.gamesLeave({ host: host('Over', 1, 'lets the crew rest the time away'), client })), false);
  assert.ok(fails(reports.gamesLeave({ host: host('Playing', 2, 'still holds the time at its pace'), client })));
  assert.ok(fails(reports.gamesLeave({ host: host('Over', 1, 'lets the crew rest the time away').replace(took, ''), client })));
  assert.ok(fails(reports.gamesLeave({ host: '', client: '' })));
});

test('the menuhost run fails a host whose world stays held with the joiner in, and passes one that goes on (B450)', () => {
  const opened = 'NET MENUHOST the host opens the menu alone: the world held True';
  const row = (real, held, count, clock) => `NET MENUHOST real=${real} the menu open, the world held ${held}, ${count} in the session, the clock ${clock}`;
  const going = reports.menuHost({ host: [opened, row(40, 'False', 1, 2), row(43, 'False', 2, 5), row(46, 'False', 2, 8), row(49, 'False', 2, 11)].join('\n') });
  assert.ok(!going[0].includes('FAIL'), going[0]);
  const stopped = reports.menuHost({ host: [opened, row(40, 'True', 1, 2), row(43, 'True', 2, 2), row(46, 'True', 2, 2)].join('\n') });
  assert.ok(stopped[0].includes('FAIL'), stopped[0]);
  const notAlone = reports.menuHost({ host: ['NET MENUHOST the host opens the menu in a session: the world held False', row(43, 'False', 2, 5), row(46, 'False', 2, 8)].join('\n') });
  assert.ok(notAlone[0].includes('FAIL'), notAlone[0]);
});

test("the raft frame by frame: a stop of 1 s of the joiner's sets her metres off as she stood before the frame, not as drawn, and the report says how long the frame took (#1772)", () => {
  const at = (c) => 2.5 * c;
  const row = (c, took, x, was) => `RAFT real=${c.toFixed(3)} frame=1 took=${took.toFixed(3)} fixed=1 clock=${c.toFixed(3)} server=1 local=1 joiner at (${x.toFixed(3)},0.200,0.000) heading=0.00 speed=2.500 kinematic=True resting=False heardago=0.010 was=(${was.toFixed(3)},0.200,0.000)`;
  const ticks = Array.from({ length: 300 }, (_, k) => 5 + k / 30);
  const host = ticks.map((c) => row(c, 0.033, at(c), at(c))).join('\n');
  const joiner = ticks.filter((c) => c < 9 || c >= 10).map((c, i, a) => row(c, i ? c - a[i - 1] : 0.033, at(c - 0.1), at((i ? a[i - 1] : c) - 0.1))).join('\n');
  const said = reports.raftDrawn(host, joiner);
  assert.match(said, /as drawn at most 0\.00 m apart.*, over 2 m for 0\.00 s in all; .* at most 2\.\d\d m apart \(at 10\.0 s, in a frame that took 1\.0\d s\)/);
  assert.match(reports.raftDrawn(host, ''), /no moment in both/);
  const timed = (c, x) => raftRow(c, x, 0, 0).replace(' hour=', ' took=1.020 hour=');
  const seconds = Array.from({ length: 12 }, (_, k) => 5 + k);
  assert.match(reports.agree(seconds.map((c) => raftRow(c, at(c), 0, 0)).join('\n'), seconds.map((c) => timed(c, at(c - 1.5))).join('\n')).lines[0], /boats at most 3\.\d+ m \(Log raft at [\d.]+ s, in a frame of the joiner's that took 1\.02 s\)/);
});
