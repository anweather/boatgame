// The kit "A new home" (docs/design/paper/P16-a-new-home.md and its print): its pieces, storms, charts, cards, drawings and words, as they are printed.
export const Heart = '<path class="solid" d="M0 1.1C-.5 .3 -1.6 -.5 -1.6 -1.5C-1.6 -2.6 -.4 -2.8 0 -1.8C.4 -2.8 1.6 -2.6 1.6 -1.5C1.6 -.5 .5 .3 0 1.1Z"/>';
const body = '<circle class="ln" cx="0" cy="-6.6" r="1.25"/><path class="ln" d="M-1.7 0L-1.3 -4.8Q0 -5.6 1.3 -4.8L1.7 0Z"/>';
export const People = { grown: body, child: `<g transform="scale(.68)">${body}</g>`, old: `${body}<path class="ln" d="M2.8 0V-4.4Q2.8 -5.2 2 -5"/>` };
const line = (d) => `<path class="ln" d="${d}"/>`;
export const Ship = line('M4 8.6Q15 11 26 7.6Q24 12.6 15 12.6Q6 12.6 4 8.6ZM10 9V3M15 9.6V1.8M20 9V3M8 3.6H12V7H8ZM12.6 2.4H17.4V7H12.6ZM18 3.6H22V7H18Z');

export const Households = [
  { id: 'growers', name: "The grower's family", folk: ['grown', 'grown', 'old', 'child', 'child'], dear: 'nuts', dearName: 'Seed nuts', says: 'My mother planted every palm you can see. The sprouts are from hers.' },
  { id: 'fishers', name: "The fisher's family", folk: ['grown', 'grown', 'child', 'child', 'child'], dear: 'net', dearName: 'Great net', says: 'We all knotted that net, the little ones too. It took a hundred evenings.' },
  { id: 'reef', name: 'The reef fishers', folk: ['grown', 'grown', 'child', 'child'], dear: 'toys', dearName: 'Toy boats', says: "The children ask for one thing: the basket of toy boats. We said we'd ask." },
  { id: 'boatwrights', name: "The boatwright's family", folk: ['grown', 'grown', 'child'], dear: 'tools', dearName: 'Tools', says: "With the tools we can make the rest again. Without them we're three people on a beach." },
  { id: 'weavers', name: 'The weaver and her mother', short: 'Weaver and mother', folk: ['grown', 'old'], dear: 'loom', dearName: 'Loom', says: "The cloth on the loom is half done. You don't cut a cloth half done." },
  { id: 'young', name: 'The young fishers', folk: ['grown', 'grown'], dear: 'canoe', dearName: 'Their canoe', says: "We built her ourselves. We've only had her one moon." },
  { id: 'couple', name: 'The old couple', folk: ['old', 'old'], dear: 'post', dearName: 'Door post', says: "Every child here was measured against that door post. We'd like to go last." },
  { id: 'mender', name: 'The net-mender', short: 'Net-mender', folk: ['old'], dear: 'oldcanoe', dearName: 'Old canoe', says: "She's upturned for mending. She has been for nine years. I won't go below, and I'd rather go with her." },
];

export const Things = [
  { id: 'nuts', name: 'The seed nuts', squares: 2, days: 3, of: 'growers', came: 'Six sprouts go in above the beach, in a row. Grandmother counts them twice.', left: 'Grandmother walks along the trees, looking for a palm she knows.', art: '<circle class="ln" cx="0" cy="1.4" r="2"/>' + line('M0 -.6Q-.4 -2.6 -2.4 -3.2M0 -.6Q.3 -3 2.4 -3.4M0 -.6V-3.6') },
  { id: 'net', name: 'The great net', squares: 2, days: 3, of: 'fishers', came: 'The net goes out at dawn with everyone pulling, and comes in silver.', left: 'We fish with lines, one fish at a time, and talk about the knots.', art: line('M-3.4 -2.6Q0 -1.4 3.4 -2.6L2.4 2.8Q0 3.6 -2.4 2.8ZM-2 -2.1L1.2 3.1M0 -1.9L2.7 1.4M2 -2.1L-1.2 3.1M0 -1.9L-2.7 1.4') },
  { id: 'toys', name: 'The toy boats', short: 'Toy boats', squares: 1, days: 0, of: 'reef', came: 'There is a race in the shallows before the food is cooked.', left: 'By evening there are four new boats, made of bark. One floats.', art: line('M-3 .8H3Q2 2.6 0 2.6Q-2 2.6 -3 .8ZM0 .8V-2.8L2.2 -.2H0') },
  { id: 'tools', name: 'The tools', squares: 2, days: 4, of: 'boatwrights', came: 'There is the sound of an adze before breakfast.', left: 'The boatwright ties a sharp shell to a stick, looks at it, and starts.', art: line('M-3 3L1.6 -2.6M.4 -3.4L3.2 -1.2L1.8 -.6L-.2 -2.2ZM.6 3.2H3.4M2 3.2V.8') },
  { id: 'loom', name: 'The loom and its cloth', squares: 3, days: 3, of: 'weavers', came: 'The loom is up before any wall. The cloth goes on from where it stopped.', left: 'The weaver sits with her mother. Their hands still move.', art: line('M-3 3.4V-3.4M3 3.4V-3.4M-3.6 -2.8H3.6M-3.6 2.8H3.6M-2 -2.8V2.8M-1 -2.8V2.8M0 -2.8V2.8M1 -2.8V2.8M2 -2.8V2.8M-2 -1.8H2M-2 -1.1H2M-2 -.4H2') },
  { id: 'canoe', name: "The young fishers' canoe", squares: 4, days: 3, of: 'young', came: 'They paddle round the point to see what is there, and come back shouting.', left: 'The young fishers look at every tree as if there were a canoe in it.', art: line('M-9 -1.4Q-6.5 .4 0 .4Q6.5 .4 9 -1.4Q7 2.4 0 2.4Q-7 2.4 -9 -1.4Z') },
  { id: 'post', name: 'The carved door post', squares: 3, days: 0, of: 'couple', came: 'It stands in the first house. The smallest child is put against it, and has grown.', left: 'The old couple stand each child against a new post. Eight marks, the first evening.', art: line('M-1.4 3.6V-3.4L0 -4.2L1.4 -3.4V3.6ZM-1.4 2H0M-1.4 1H-.2M-1.4 .2H0M-1.4 -1H-.2M-1.4 -2H0') },
  { id: 'oldcanoe', name: "The net-mender's old canoe", squares: 4, days: 1, of: 'mender', came: 'She lies upturned on new sand. "Tomorrow," says the net-mender, "I\'ll mend her."', left: 'The net-mender tells the young fishers how she sailed. They ask to hear it again.', art: line('M-9 2.4Q-6.5 -1.4 0 -1.4Q6.5 -1.4 9 2.4Q7 1 0 1Q-7 1 -9 2.4ZM-2 -1.2L-1 .8M-1 -1.2L-2 .8') },
  { id: 'food', name: 'The food', squares: 3, days: 4, came: 'Everyone eats. Then somebody sings the old song, to the end.', left: "Shellfish and coconut. The children say it's better than at home. It isn't.", art: line('M-3 -1H3L2.2 3H-2.2ZM-2.4 -1Q-2 -3 -.6 -1M-.6 -1Q.2 -3.6 1.2 -1M1 -1Q2 -2.8 2.6 -1M-2.7 .4H2.7M-2.4 1.7H2.4') },
  { id: 'poles', name: 'Roof poles and mats', squares: 4, days: 5, came: 'The first roof is up the second night, and smells of the old smoke.', left: "We sleep under the ship's sail, and see stars at its edge.", art: line('M-9 2.4L8 1.4M-9 1L8 0M-9 -.4L8 -1.4M-5 -1V2.6M4 -1.6V2') },
  { id: 'chest', name: "The village's chest", squares: 2, days: 1, came: 'The coins are counted. Nobody can think what to spend them on.', left: '"Nobody here is rich now," someone says, and people laugh.', art: line('M-3 -.4H3V3H-3ZM-3 -.4Q-3 -2.6 0 -2.6Q3 -2.6 3 -.4M-.5 -.4H.5V.8H-.5Z') },
  { id: 'fire', name: 'The old fire', short: 'Old fire', squares: 1, days: 1, came: 'The new fire is lit from the old one. It has never gone out.', left: 'It takes a long time to light. Then it takes.', art: line('M-2.4 1H2.4Q2 3.4 0 3.4Q-2 3.4 -2.4 1ZM0 .6Q-1.8 -.4 -.8 -1.8Q-.2 -2.4 -.2 -3.4Q1.8 -1.8 1 -.2Q.8 .4 0 .6Z') },
];

export const HomeRows = [
  ['growers', 'fishers', 'mender'], ['reef', 'boatwrights', 'weavers', 'young'], ['couple', 'canoe', 'oldcanoe', 'toys'],
  ['poles', 'loom', 'post', 'fire'], ['food', 'nuts', 'net', 'tools', 'chest'],
];

export const Signs = {
  swell: { tile: ['The', 'swell'], name: 'The swell', says: '<b>The swell:</b> long waves from one side, and no wind', strikes: 'The storm strikes 5 to 13 days after you first see it.', art: line('M-5 0Q-2.5 -3 0 0Q2.5 3 5 0M-5 2.4Q-2.5 -.6 0 2.4Q2.5 5.4 5 2.4') },
  cloud: { tile: ['High', 'cloud'], name: 'High cloud', says: '<b>High cloud</b>, thicker each day', strikes: 'The storm strikes 4 to 10 days after you first see it.', art: line('M-5 -1Q0 -3 5 -1M-4 .8Q1 -1 5 .8M-5 2.6Q0 .8 4 2.6') },
  birds: { tile: ['The birds', 'gone'], name: 'The birds gone', says: "<b>The birds</b> go out and don't come home", strikes: 'The storm strikes 3 to 7 days after you first see it.', art: line('M-4 0Q-3 -1.6 -2 0Q-1 -1.6 0 0M0 3Q1 1.4 2 3Q3 1.4 4 3') },
  towers: { tile: ['Towers'], name: 'Towers', says: '<b>Towers</b> of cloud by day, flashes by night', strikes: 'The storm strikes 2 to 4 days after you first see it.', art: line('M-3 3.4Q-4.6 1.8 -2.8 .8Q-3.6 -1.4 -1.4 -1.6Q-.4 -3.6 1.2 -1.8Q3.6 -1.8 2.8 .6Q4.6 1.8 3 3.4ZM.4 -.6L-.6 1.2H.8L-.2 3') },
  still: { tile: ['The', 'still'], name: 'The still', says: '<b>The still:</b> no wind, a yellow sky', strikes: 'The storm strikes the next day.', art: line('M-5 2H5') + '<circle class="ln" cx="0" cy="-.8" r="1.8"/>' },
  storm: { tile: ['THE', 'STORM'], name: 'The storm', says: '<b>The storm</b> lasts two days. It ruins the village, and the sea is <b>foul</b> everywhere.', art: '<path class="solid" d="M-5 3Q-3 -3 3 -3Q0 -2 1 0Q3 0 4 2Q0 1 -5 3Z"/>' },
  fair: { tile: ['Fair'], name: 'Fair', says: '<b>Fair</b>', strikes: 'After the storm every day is fair, and the people on the hill can still be fetched.', art: '<circle class="ln" cx="0" cy="0" r="1.6"/>' },
};
const Order = ['swell', 'cloud', 'birds', 'towers'];
const spell = (lasts) => [...Order.flatMap((sign, i) => Array(lasts[i]).fill(sign)), 'still', 'storm', 'storm'];
const Known = [3, 2, 2, 2];
const Prepared = Array.from({ length: 81 }, (_, n) => [1 + Math.floor(n / 27), 1 + (Math.floor(n / 9) % 3), 1 + (Math.floor(n / 3) % 3), 1 + (n % 3)]).filter((lasts) => lasts.join() !== Known.join());
export const LastSet = 2 + Prepared.length;
export const stormOf = (set) => (set === 1 ? spell(Known) : set === 2 ? ['towers', 'still', 'storm', 'storm'] : spell(Prepared[((set - 3) * 37 + 53) % Prepared.length]));
export const signOf = (set, day) => stormOf(set)[day - 1] ?? 'fair';

export const Charts = {
  one: {
    title: "Play one's chart: each line is a day's sail.",
    places: [{ id: 'home', x: 62, y: 120, under: 'Home' }, { id: 'sea1', x: 195, y: 120, under: 'sea' }, { id: 'sea2', x: 328, y: 120, under: 'sea' }, { id: 'AB', x: 461, y: 120, mark: 'A B', under: 'the White Beach,|or the Ledge' }, { id: 'C', x: 594, y: 120, mark: 'C', under: 'Stream Bay' }],
    lines: ['home sea1', 'sea1 sea2', 'sea2 AB', 'AB C'],
  },
  two: {
    title: "Play two's chart: each line is a day's sail. North is up.",
    places: [{ id: 'home', x: 48, y: 142, under: 'Home' }, { id: '1', x: 190, y: 142, mark: '1' }, { id: '2', x: 312, y: 66, mark: '2' }, { id: '3', x: 344, y: 142, mark: '3' }, { id: '4', x: 312, y: 226, mark: '4' }, { id: '5', x: 454, y: 66, mark: '5', beside: 'north island' }, { id: '6', x: 500, y: 142, mark: '6', beside: 'east island' }, { id: '7', x: 454, y: 226, mark: '7', under: 'south island' }, { id: 'C', x: 594, y: 226, under: 'round the point', after: '7' }],
    lines: ['home 1', '1 2', '1 3', '1 4', '2 3', '3 4', '2 5', '3 6', '4 7', '6 4', '7 C'],
  },
};
export const Numbered = {
  1: ['Out at sea', "Dusk. Small white birds come over in twos and threes, and go on between the east and the south until you lose them. In the north hangs a smudge that isn't a cloud."],
  2: ['The north way', 'Ash on the deck. A mountain stands ahead, smoking at the top.'],
  3: ['The east way', 'Two brown hills ahead. The birds diving here are big dark ones. At dusk the small white birds pass by to the south of you.'],
  4: ['The south way', 'The water has gone green. Far ahead is a cliff, and down it a white thread.'],
  5: ['The north island', 'Black ground, warm underfoot, and no stream. The song said to pass by. Next day, sail on or home.'],
  6: ['The east island', 'Thorn and dry grass, and a stream bed with no stream. From the hill you see a cliff to the south, with a white thread on it.'],
  7: ['The south island', "Green water, and a cliff with a white thread falling down it: this is the song's island. The White Beach and the Ledge lie here; Stream Bay is round the point, a day's sail on."],
};
export const Landings = {
  A: { place: 'AB', name: 'The White Beach', far: '3 days', adds: 6, front: 'Wide white sand, easy to come in to. Old drift logs lie high up among the palms. No stream to be seen.', back: 'The sea has been up here before. Landed before the storm? On its first day the sea comes up the beach: each household ashore saves one thing, the rest are lost. Water is a long walk: ADD 6 DAYS.' },
  B: { place: 'AB', name: 'The Ledge', far: '3 days', adds: 0, front: 'Deep water right up to a shelf of rock, so the ship lies close. Grass on top. The only way up is a climb and a rope.', back: 'High and dry, safe from any sea, and water drips from the rock. But nothing bigger than two squares goes up the rope: bigger things are lost. Add no days.' },
  C: { place: 'C', name: 'Stream Bay', far: '4 days, round the point', adds: 0, front: 'A green gully down to the sea, with a stream, and birds going in at dusk. A headland holds the swell off.', back: 'Fresh water, flat ground, a quiet place for the ship. All you landed is safe. Add no days.' },
};
export const Verse = ['When day goes down, go where', 'the small white birds go.', 'Pass by the mountain that breathes.', 'Where a white thread falls to green water,', 'there light the fire, and call it home.'];

export const Plays = {
  one: { name: 'Play one: the island is known', words: "Use the first storm and the straight chart. It is three days' sail to the White Beach or the Ledge, four to Stream Bay." },
  two: { name: 'Play two: the storm comes first', words: "The signs are nearly over, and nobody has found the island: you have only the song's last verse. Use the second storm and the forked chart. Each line is a day's sail. When the ship comes to a numbered place, turn its card over. The same three landings wait at the right island. Remember or note the way: it's the same going back." },
  more: { name: 'A third play', words: `Play one again, under a storm none of you has seen. Say a number from 3 to ${LastSet}: under each lies a storm laid out beforehand by the signs' rule.` },
};

const village = '<p><b>The village</b> has eight households, 24 people. Share the households out: each player speaks for theirs. <b>One ship</b> can carry them to a new home. A great storm is coming. Decide who goes, what goes with them, and where they land.</p>';
const stormWords = "<ul><li><b>At home</b>, every thing not on the ship is lost. The people are safe on the hill, but <b>worn</b>. Nobody can load on either day.</li><li><b>On the ship</b>, wherever she is, the lower deck is dry. Things on the open deck and a towed canoe are lost; people on the open deck are worn.</li><li>She can sail through it. After it every day is fair, and the people on the hill can still be fetched.</li><li><b>Landing on a day of the storm:</b> the sea takes its due from the open deck first, then the rest comes ashore.</li></ul>";
export const Words = { village, storm: stormWords, landing: 'Read the three landings on the table and choose one: all later crossings go there. Then turn its card over. A landing is binding once its card is turned. To look before one lands, a crew sails past: one day more, the card is turned, and they may choose again.' };
export const Rules = [
  ['The village', village],
  ['The ship', '<p><b>The ship</b> has two decks of 12 squares. Each person takes a square; each thing takes the squares it is drawn with. A household stays together on one deck. One canoe may be towed astern instead, and takes no room.</p>'],
  ['Each day', "<p><b>Each day</b>, slide the strip to uncover the day and read its sign aloud. Then the ship loads, sails or waits:</p><ul><li><b>Load, at home.</b> Six jobs. A job is one household walking aboard or one thing carried aboard, whatever its size. Take turns: the player whose job it is chooses, and the others may only talk. At home, moving a thing between decks, or carrying it off again, is one job, as loading it was.</li><li><b>Sail.</b> One step along the chart. All must agree to go; if you can't, whoever did the last job decides. Nothing aboard changes place at sea.</li></ul><p>Coming in takes no extra day: on the day you arrive, everything goes ashore, and next day you may sail again. The day the ship comes home is a day at home like any other: what is left of its six jobs may be used for loading.</p>"],
  ["The storm's signs", "<p><b>The storm's signs</b> always come in this order. The first four last one to three days each; the still lasts one.</p><table><tr><th>Sign</th><th>The storm strikes</th></tr><tr><td><b>1. The swell:</b> long waves from one side, and no wind</td><td>5 to 13 days after you first see it</td></tr><tr><td><b>2. High cloud</b>, thicker each day</td><td>4 to 10 days after</td></tr><tr><td><b>3. The birds</b> go out and don't come home</td><td>3 to 7 days after</td></tr><tr><td><b>4. Towers</b> of cloud by day, flashes by night</td><td>2 to 4 days after</td></tr><tr><td><b>5. The still:</b> no wind, a yellow sky</td><td>the next day</td></tr></table>"],
  ['The storm', `<p>${Signs.storm.says}</p>${stormWords}`],
  ['Landing', '<p><b>Landing.</b> Read the three landings on the table and choose one: all later crossings go there. Then turn its card over. A landing is binding once its card is turned. To look before one lands, a crew sails past: one day more, the card is turned, and they may choose again.</p>'],
  ['Staying', '<p><b>A household may stay.</b> At the last loading its speaker may say "We\'re staying". The others get one try to change their mind; the speaker decides. Leave that household out of the sums.</p>'],
  ['The end', "<p><b>The end</b> is the day everyone who is going has landed. Read the first fire (sheet 5) aloud. Then two numbers, which don't add up to one score:</p><ul><li><b>Dear things</b> brought over, of 8 (marked with a heart, each dear to one household).</li><li><b>The last roof's day:</b> the day of your last landing, plus 30, plus 2 for each worn household, plus what your landing adds, less the days printed on the things you brought.</li></ul>"],
  ['The plays', `<p><b>Play one: the island is known.</b> Use the first storm and the straight chart. It is three days' sail to the White Beach or the Ledge, four to Stream Bay.</p><p><b>Play two: the storm comes first.</b> ${"The signs are nearly over, and nobody has found the island: you have only the song's last verse. Use the second storm and the forked chart. Each line is a day's sail. When the ship comes to a numbered place, turn its card over. The same three landings wait at the right island. Remember or note the way: it's the same going back."}</p>`],
  ['Two examples', "<p><b>When will the storm come?</b> High cloud was first seen on day 3, so it strikes on day 7 at the soonest and day 13 at the latest.</p><p><b>A sum at the end,</b> from a play on another island: last landing on day 15, at a landing that adds 2 days, three households worn, the tools (4 days) and the seed nuts (3 days) brought. 15 + 30 + 6 + 2 - 7 = <b>the last roof on day 46</b>, and 2 dear things of 8.</p>"],
];

export const Fire = {
  opens: "It is the first evening. The ship lies still, and everybody has come up from the water. Somebody has cleared a ring of stones. Before the fire is lit, each of us says what is here, and what isn't.",
  worn: '<b>Each worn household</b> says, in its own words, where it was when the storm went over.',
  stayed: "<b>If a household stayed behind,</b> somebody asks when we're going back to see them. Say when.",
  last: '<b>Last, together:</b> give this place a name. Now work out the two numbers.',
};
export const OnTheLedge = {
  opens: "It is the first evening. The ship lies close under the rock, and the last of us has come up the rope. Somebody has cleared a ring of stones in the grass. Before the fire is lit, each of us says what is here, and what isn't.",
  nuts: { came: "Six sprouts go in where the grass is deepest, in a row. Grandmother counts them twice.", left: "Grandmother walks the grass from end to end. There is no palm on it." },
  net: { came: "The net goes down the rock at dawn, and everyone pulls it up silver." },
  toys: { came: "There is a race in the pool under the dripping rock before the food is cooked." },
  canoe: { left: "The young fishers lie at the edge and look down at the water, as if there were a canoe on it." },
  food: { left: "Fish on a line, and a gull's egg each. The children say it's better than at home. It isn't." },
};
export const Questions = [
  ['argued', 'Who argued, over which loading, and about what?'],
  ['sorry', 'What were you sorriest to leave?'],
  ['felt', 'Was it sad and hopeful, or a chore? When did you feel it, if you did?'],
  ['real', "Were the choices of what to take real ones? Name one you'd still argue about."],
  ['change', 'A rule you argued about, or would change?'],
  ['again', 'Do you want to play it again, now? What would you do differently?'],
];
