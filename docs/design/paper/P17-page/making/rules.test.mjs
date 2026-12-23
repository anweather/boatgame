// P17's rules as the page plays them, held to the paper: node --test making/rules.test.mjs. It reads rules.js as the page does, and plays whole evenings, one of them five hundred times over with every kind of choice.
import test from "node:test";
import assert from "node:assert/strict";
import { readFileSync } from "node:fs";
import vm from "node:vm";

const text = readFileSync(new URL("../rules.js", import.meta.url), "utf8");
const names = ["Steps", "StepsAnEvening", "newPlay", "ways", "sail", "land", "whoWaits", "takeAboard", "turnDown", "fire", "raise", "endEvening", "guestsWho", "knowsTheMorning"];
const R = vm.runInNewContext(`${text}; ({ ${names.join(", ")} })`);
const plain = v => JSON.parse(JSON.stringify(v));
const clips = lines => plain(lines.map(l => l.clip));

function voyage(play, city) {
  let landed = false;
  while (!landed) {
    landed = R.sail(play, city, "").reached;
    if (!landed) R.endEvening(play);
  }
  const guest = R.whoWaits(play);
  if (guest) R.takeAboard(play, guest);
  if (!play.left) R.endEvening(play);
  while (!R.sail(play, "home", "").reached) R.endEvening(play);
  return R.fire(play);
}

test("the first fire sings only the line of the yard's city", () => {
  for (const kind of ["a", "b"]) assert.deepEqual(clips(R.fire(R.newPlay(kind, ""))), [null, null, "line-3-village", null]);
});

test("the cities lie as far as the cards say", () => assert.deepEqual(plain(R.Steps), { home: 0, farm: 1, hermit: 1, pine: 1, yard: 1, ships: 3, fire: 4, giant: 5, birds: 6 }));

test("an evening is six steps, may end at sea, and the next begins there", () => {
  const play = R.newPlay("a", "");
  assert.equal(R.sail(play, "fire", "").reached, true);
  assert.equal(play.left, 2);
  assert.equal(R.sail(play, "home", "").reached, false);
  assert.deepEqual([play.place, play.out, play.left], [null, 2, 0]);
  R.endEvening(play);
  assert.deepEqual([play.evening, play.left, play.out], [2, 6, 2]);
  assert.deepEqual(plain(R.ways(play)), ["fire", "home", "east"]);
  assert.equal(R.sail(play, "home", "").reached, true);
  assert.equal(play.left, 4);
});

test("home and the three near islands pay a coin a landing, nothing else pays, three raise a work", () => {
  const play = R.newPlay("a", "");
  R.land(play);
  for (const p of ["farm", "home"]) R.sail(play, p, "");
  assert.equal(play.coins, 3);
  R.sail(play, "yard", "");
  assert.equal(play.coins, 3);
  assert.equal(R.raise(play, "loom"), false);
  R.sail(play, "home", "");
  assert.equal(R.raise(play, "loom"), true);
  assert.deepEqual([play.coins, plain(play.works)], [1, ["loom"]]);
});

test("play a: a line is first sung by the one who brought it, alone, and by the village with them after", () => {
  const play = R.newPlay("a", "");
  R.fire(play);
  const first = voyage(play, "ships");
  assert.deepEqual(clips(first), [null, null, "line-3-village", "line-4-hens"]);
  assert.equal(first[3].first, true);
  assert.deepEqual(clips(R.fire(play)), [null, null, "line-3-village", "line-4-hens-village"]);
});

test("play a: two who hold one line: the newcomer sings alone first, then both", () => {
  const play = R.newPlay("a", "");
  voyage(play, "giant");
  assert.equal(clips(voyage(play, "birds"))[0], "line-1-boat");
  assert.equal(clips(R.fire(play))[0], "line-1-both-village");
});

test("play a: somebody turned down brings no line, and is still there", () => {
  const play = R.newPlay("a", "");
  R.sail(play, "ships", "");
  R.turnDown(play, "hens", "no room");
  assert.equal(R.whoWaits(play), "hens");
  R.sail(play, "home", "");
  assert.equal(clips(R.fire(play))[3], null);
});

test("play b: nobody comes; what was read is sung by the village", () => {
  const play = R.newPlay("b", "");
  R.sail(play, "ships", "");
  assert.equal(R.whoWaits(play), null);
  R.sail(play, "home", "");
  const lines = R.fire(play);
  assert.deepEqual([lines[3].clip, lines[3].first, plain(lines[3].voices)], ["line-4-village", true, []]);
});

test("sailing east ends the play, knowing the morning only after the giant or the birds", () => {
  for (const [city, knows] of [["ships", false], ["fire", false], ["giant", true], ["birds", true]]) {
    const play = R.newPlay("b", "");
    R.sail(play, city, "");
    R.sail(play, "east", "");
    assert.deepEqual([play.stopped, R.knowsTheMorning(play)], ["east", knows], city);
  }
});

test("any crew at all: never more than six steps or eight evenings, never a coin short, always a way on", () => {
  let seed = 11;
  const pick = list => list[(seed = (seed * 16807) % 2147483647) % list.length];
  for (let crew = 0; crew < 500; crew++) {
    const play = R.newPlay(crew % 2 ? "a" : "b", "");
    let turns = 0;
    while (!play.stopped && turns++ < 200) {
      if (!play.left) { R.endEvening(play); continue; }
      const open = plain(R.ways(play)), to = pick(crew % 7 ? open.filter(p => p !== "east") : open);
      const gone = R.sail(play, to, "");
      assert.ok(gone.steps <= 6 && play.left >= 0 && play.coins >= 0);
      if (gone.reached && play.place === "home") { R.fire(play); R.raise(play, pick(["loom", "long", "headland", "smokehouse"])); }
      const guest = gone.reached && R.whoWaits(play);
      if (guest && pick([0, 1, 1])) R.takeAboard(play, guest);
    }
    assert.ok(play.stopped && play.log.length <= 8);
  }
});
