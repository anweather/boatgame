// Two friends' pages with no browser (page/sits.js on the game's own rules): time runs when both sit, stops when one gets up, both are at the same moment through a slow line, a change of who decides and somebody who joins, and one is asked once.
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { Sits } from './page/sits.js';

const Dt = 1 / 60;

class Two {
  constructor(names = ['a', 'b'], late = 0.12) {
    this.late = late;
    this.now = 0;
    this.all = names.map((name) => this.one(name));
  }

  one(name) {
    const sits = new Sits({ style: {}, innerHTML: '' }, false);
    sits.markOf = () => '#fff';
    return { name, sits, seated: false, yaw: 0, wire: [], shown: new Map() };
  }

  runs(seconds, seen = () => {}) {
    for (let t = 0; t < seconds; t += Dt) {
      this.now += Dt;
      for (const o of this.all) {
        o.wire.push([this.now, o.sits.says()]);
        const friends = this.all.filter((f) => f !== o).map((f) => [f.name, { who: 0, said: { sits: f.wire.findLast(([at]) => at <= this.now - this.late)?.[1] } }]);
        o.sits.step(Dt, { seated: o.seated, lies: false, yaw: o.yaw, pitch: 0, busy: false, me: o.name, friends, mark: undefined });
        if (o.wire.length > 60) o.wire.shift();
      }
      seen(this);
    }
  }

  get apart() {
    const a = this.all.map((o) => o.sits.ahead);
    return Math.max(...a) - Math.min(...a);
  }
}

test('one sits, the other is asked and sits by the one key, and time runs for both', () => {
  const t = new Two(), [a, b] = t.all;
  a.seated = true;
  t.runs(6);
  assert.match(b.sits.at.innerHTML, /sitting down to let time pass\. Sit too\?/);
  assert.equal(a.sits.ahead, 0);
  t.runs(1);
  assert.match(a.sits.at.innerHTML, /Still up: .*\(asked\)/);
  assert.ok(b.sits.answers(true));
  b.seated = true;
  t.runs(8);
  assert.equal(a.sits.pace, 4);
  assert.equal(b.sits.pace, 4);
  assert.ok(t.apart < 1.5, `${t.apart} s apart`);
  b.seated = false;
  t.runs(1);
  assert.deepEqual([a.sits.pace, b.sits.pace], [1, 1]);
  assert.ok(t.apart < 1, `${t.apart} s apart after`);
  assert.match(a.sits.at.innerHTML, /got up/);
});

test('whoever decides may leave and somebody may join, and nobody is left in another hour', () => {
  const t = new Two(['a', 'b', 'c']);
  for (const o of t.all) o.seated = true;
  t.runs(20);
  const was = t.all[1].sits.ahead;
  t.all.shift();
  t.runs(5, (x) => assert.ok(x.apart < 2.5, `${x.apart}`));
  assert.ok(t.all[0].sits.ahead > was + 8, 'it goes on without them');
  const late = t.one('0');
  t.all.push(late);
  t.runs(1);
  assert.equal(t.all[0].sits.pace, 1);
  assert.ok(t.all[0].sits.ahead > was + 8, 'time never goes back');
  assert.ok(t.apart < 1, `the one who joined is ${t.apart} s off, though their name comes first`);
});
