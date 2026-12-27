// How long a two-player run must last (tools/make/net.mjs): the shortest any may be, the shortest each mode may be and why, and the seconds the nightly gives a mode, read from the same place so the two can never differ (#1551). The seconds are waited after both copies are started, a late friend's too, so its wait is not added to them (#1586).
export const ShortestRun = 50;
export const EverydayRun = 60;

export const ShortestFor = {
  meet: { seconds: 180, why: 'the raft is laid about 14 s into the game\'s clock, which starts about 35 s into the run; the hour\'s leap is planned everywhere and settles 8 s, then the host flies in, holds 15 s, flies out and holds 15 s more, about 150 s in' },
  fly: { seconds: 100, why: 'the joiner starts its steps at 16 s of the game\'s clock, which starts about 35 s into the run, and takes 19 s to fly close, rise 25 m, fly on and drop, then is watched in the water (B525: at 50 s its clock reached only 20 s)' },
  washup: { seconds: 220, why: 'the joiner is put in the sea once it is in, about 35 s into the run, and is lost only after 90 s adrift (WashUp.LostAfter), then the screen goes dark and it comes to ashore (B524: at 140 s it was still swimming)' },
  handback: { seconds: 200, why: 'the ship is laid about 14 s into the game\'s clock, which starts about 35 s into the run, harmed, fired on and settled for about 16 s, then handed over four times, 15 s each, the joiner quitting 12 s into its second spell and the host swimming back 5 s after, about 150 s in' },
  harpoonhand: { seconds: 200, why: 'the ship is laid about 14 s into the game\'s clock, which starts about 35 s into the run, and handed over four times, each settling 12 s, the last winding 6 s and the joiner winding the rest, about 160 s in' },
  cityawaylate: { seconds: 150, why: 'the friend lays the city and its indoors after it joins, its doors made about 125 s after its start (reckoned from citylate, not measured), then logs the doors held 12 s later and every 10 s' },
  citylate: { seconds: 260, why: 'the friend joins 120 s in and lays the city and its indoors, its doors made about 210 s into the world\'s clock, then both compare them for 6 s and more' },
  chafefar: { seconds: 200, why: 'the raft is laid once both are in, about 35 s into the run, her sail set once the friend\'s machine runs her, then she frays, parts and is knotted as in the 150 s of chafe' },
  reef: { seconds: 220, why: 'the ship is laid about 14 s into the game\'s clock, which starts about 35 s into the run; the reef is made solid at the friend\'s machine, she is driven on, fills for 20 s, lies 8 s in deep water, and the host watches her for 20 s, about 150 s in' },
  quaytie: { seconds: 90, why: 'the joiner makes the raft fast to the second post 52 s into the game\'s clock, which starts about 30 s into the run; a run of 60 s sees only the first' },
  icebergram: { seconds: 190, why: 'the host rams the berg from 45 s of the game\'s clock, leaves at 95 s, and the joiner rams it from 110 s for 30 s; the clock starts about 30 s into the run' },
  cityaway: { seconds: 620, why: 'the two push doors together for eight rounds, about 270 s in; then the host is carried 6 km off until its city is let go while the friend pushes ten more, and the city is made again' },
  cityawayjoiner: { seconds: 700, why: 'as cityaway, the friend carried off instead, and joining 90 s after the host' },
  hands: { seconds: 160, why: 'the joiner takes seven holds of 8 s from 20 s of the game\'s clock and lets go of the last about 92 s in, and the clock starts about 31 s into the run' },
  lash: { seconds: 230, why: 'the test begins about 24 s into the game\'s clock, which starts about 35 s into the run; the craft is handed to the joiner and back for 45 s (B518), the host loads 130 s after it begins and both look 25 s after that, about 215 s in' },
};

export const secondsFor = (mode) => Math.max(EverydayRun, ShortestFor[mode]?.seconds ?? 0);

export const StaysAtMost = 180;

export async function staysFor(done, { most = StaysAtMost, every = 1, wait = (s) => new Promise((r) => setTimeout(r, s * 1000)) } = {}) {
  let stayed = 0;
  while (!done() && stayed < most) {
    await wait(every);
    stayed += every;
  }
  return stayed;
}

export function tooShort(mode, run) {
  if (!(run >= ShortestRun)) return `net.mjs: ${run} s is too short: each copy grows the home island as it starts (about 28 s) and first reports about 40 s in, so a run under ${ShortestRun} s gets no report from one or both; give 60 for the everyday check`;
  const shortest = ShortestFor[mode];
  if (shortest && run < shortest.seconds) return `net.mjs: a ${mode} run needs at least ${shortest.seconds} s, not ${run}: ${shortest.why}; a shorter one ends before its last look and fails what it never saw`;
  return null;
}
