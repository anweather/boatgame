// One's own body on the page, by the game's rules (Play/OwnWalk and its kin) over a small made yard (yard.mjs): it needs no town and no .NET. Stairs are gone up without a shake, a table is not climbed, a jump goes as high as it is told to, one swims, dives off the quay head first, sits on its edge, lies down and gets up, and is knocked over and up again.
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { Yard, walked, yard } from './yard.mjs';

const near = (a, b, by, what) => assert.ok(Math.abs(a - b) <= by, `${what}: ${a}, not ${b}`);

test('up the stairs and down again, and the eyes go up them evenly', () => {
  const body = yard(), { foot, head } = Yard.stairs, eyes = [];
  walked(body, 1.6, () => ({ to: [foot[0], foot[2]] }));
  walked(body, 3, () => ({ to: [head[0] + 0.4, head[2]] }), (t, b, eye) => eyes.push(eye));
  near(body.at[1], head[1], 0.02, 'it is at the head');
  const jerk = Math.max(...eyes.slice(1).map((v, i) => Math.abs(v - eyes[i])));
  assert.ok(jerk < 0.09, `the eyes went ${jerk.toFixed(3)} m in one picture`);
  walked(body, 4, () => ({ to: [foot[0] - 1, foot[2]] }));
  near(body.at[1], 1, 0.02, 'it is down again');
});

test('a rough stair too, met at a slant', () => {
  const body = yard(), { foot, head } = Yard.rough;
  body.set(foot[0] - 0.5, 1, foot[2] - 0.7);
  walked(body, 3, () => ({ to: [head[0] + 0.5, head[2] + 0.4] }));
  near(body.at[1], head[1], 0.02, 'it is at the head');
});

test('a table is walked round, not up; a jump puts one on it', () => {
  const body = yard(), [x, , z] = Yard.table;
  body.set(x, 1, z - 2);
  walked(body, 2, () => ({ way: [0, 1] }), (t, b) => assert.ok(b.at[1] < 1.1, 'it climbed the table'));
  body.set(x, 1, z - 2.4);
  walked(body, 1.5, (t, b) => ({ way: b.at[1] < 1.7 || !b.stands ? [0, 1] : [0, 0], jumps: t < 0.01 }));
  near(body.at[1], 1.75, 0.02, 'it stands on the table');
});

test('a jump goes as high and hangs as long as its numbers say', () => {
  const body = yard();
  let top = 0, aloft = 0;
  walked(body, 1.6, (t) => ({ jumps: t < 0.01 }), (t, b) => {
    top = Math.max(top, b.at[1] - 1);
    aloft += b.stands ? 0 : 1 / 60;
  });
  const { jumpSpeed: v, fallsBy: g } = body.numbers;
  near(top, (v * v) / 2 / g, 0.05, 'how high');
  near(aloft, (2 * v) / g, 0.05, 'how long');
});

test('off the quay head first where one looks down, feet first where one does not, and out by the beach', () => {
  for (const pitch of [-0.6, 0]) {
    const body = yard();
    body.set(1.2, 1, -13.2);
    let dived = false, deepest = 0;
    walked(body, 2.5, (t) => ({ way: t < 0.5 ? [0.6, -0.8] : [0, 0], jumps: t > 0.1 && t < 0.12, pitch }), (t, b) => {
      dived ||= b.own.diving;
      deepest = Math.max(deepest, b.own.under);
    });
    assert.equal(dived, pitch < 0);
    assert.ok(body.swims, 'it swims');
    assert.ok(pitch === 0 || deepest > 0.6, `it went ${deepest} m under`);
    walked(body, 14, () => ({ to: [12, -14] }));
    walked(body, 12, () => ({ to: [12, -10] }));
    assert.ok(body.stands && body.at[1] > 0.4, `it stands on the beach at ${body.at}`);
  }
});

test('down where one looks and swims, up again by oneself', () => {
  const body = yard();
  body.set(20, 0, -40);
  walked(body, 1, () => ({}));
  assert.ok(body.swims);
  walked(body, 2, () => ({ way: [0, -1], pitch: -1 }));
  assert.ok(body.own.under > 1, `${body.own.under} m under`);
  walked(body, 10, () => ({}));
  near(body.own.under, 0, 0.01, 'it is up');
});

test('sits, on the quay\'s edge too, lies down, sits up and gets up by walking', () => {
  const body = yard();
  walked(body, 0.1, (t) => ({ rests: t < 0.01 }));
  assert.equal(body.own.pose, 2);
  walked(body, 0.1, (t) => ({ rests: t < 0.01 }));
  assert.equal(body.own.pose, 3);
  let eye;
  walked(body, 1.6, () => ({}), (t, b, e) => (eye = e));
  near(eye - 1, 0.4, 0.02, 'the eyes, lying');
  walked(body, 0.5, () => ({ way: [1, 0] }));
  assert.equal(body.own.pose, 0);
  body.set(1.1, 1, -11);
  body.turns(Math.PI / 2, 0);
  walked(body, 0.1, (t) => ({ rests: t < 0.01 }));
  assert.ok(body.own.onEdge, 'it sits on the edge');
  assert.ok(body.at[0] > 1.2 && body.at[0] < 1.5, `it sits at ${body.at[0]}`);
});

test('knocked over it lies, does not walk, and gets up', () => {
  const body = yard();
  walked(body, 0.5, () => ({ way: [1, 0] }));
  body.knock(1);
  const [x] = body.at;
  walked(body, 0.8, () => ({ way: [1, 0], jumps: true }));
  assert.ok(body.down && body.own.pose === 3 && body.at[0] - x < 0.05);
  walked(body, 0.6, () => ({ way: [1, 0] }));
  assert.ok(!body.down && body.own.pose === 0 && body.at[0] - x > 0.3);
});

test('from the quay on to the raft by a jump, and it carries one', () => {
  const body = yard({ swell: 0.15 });
  body.set(0, 1, -12);
  walked(body, 1.6, (t, b) => ({ way: b.aboard ? [0, 0] : [0, -1], jumps: b.at[2] < -13.4 }));
  assert.ok(body.aboard && body.stands, `it is at ${body.at}`);
  const highs = [];
  walked(body, 6, () => ({}), (t, b) => highs.push(b.at[1]));
  assert.ok(Math.max(...highs) - Math.min(...highs) > 0.2, 'it rides the swell');
});

test('a deck that tips slides one down it, and over the side when it tips far', () => {
  const body = yard();
  body.boards(body.raft);
  body.raft.tipped = [0, 0.3];
  walked(body, 1, () => ({}));
  assert.ok(body.aboard && Math.abs(body.own.feet.x) < 0.01, 'at 17 degrees one stands');
  body.raft.tipped = [0, 0.5];
  walked(body, 1.5, () => ({}));
  assert.ok(body.aboard && body.own.feet.x < -0.5, 'at 29 one slides, and holds at the edge');
  body.raft.tipped = [0, 1];
  walked(body, 1.5, () => ({}));
  assert.ok(!body.aboard && body.swims, 'at 57 one is in the water');
});

test('swimming at the raft one hangs on to it, and hauls oneself up in the time it takes', () => {
  const body = yard();
  body.set(3.8, 0, -17);
  walked(body, 1.5, () => ({}));
  assert.ok(body.swims);
  let held = 0, up = 0;
  walked(body, 14, (t, b) => ({ way: b.aboard ? [0, 0] : [-1, 0] }), (t, b) => {
    if (b.grip) held ||= t;
    if (b.aboard) up ||= t;
  });
  assert.ok(held && up, `it held on at ${held} and was up at ${up}`);
  near(up - held, body.numbers.haulsOntoRaftIn, 0.1, 'how long the haul took');
});
