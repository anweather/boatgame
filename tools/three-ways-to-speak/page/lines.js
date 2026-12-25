// Who is at the evening fire, where each is, and what they say: every line is the person's own from the game (tools/walk-page/Talk/theirs.json, held by the test), put together so that two or three of them answer each other. `kind` is how they sit, `turn` which way in radians (0 looks along z), `seat` how high.
export const Fire = [1286.35, 3.6, 866.8];

export const People = [
  { n: 8, name: 'Famer', kind: 'sit', at: [1288.38, 3.65, 865.34], turn: 5.0, seat: 0.35, old: true },
  { n: 20, name: 'Zer', kind: 'sit', at: [1287.97, 3.6, 864.77], turn: 5.9, seat: 0.4, old: true },
  { n: 7, name: 'Riramu', kind: 'floor', at: [1286.75, 3.6, 864.42], turn: 0.55, old: true },
  { n: 9, name: 'Moralik', kind: 'sit', at: [1284.16, 3.62, 868.37], turn: 2.0, seat: 0.38 },
  { n: 10, name: 'Sano', kind: 'sit', at: [1284.75, 3.6, 868.95], turn: 2.75, seat: 0.4 },
  { n: 17, name: 'Loth', kind: 'stand', at: [1292.6, null, 868.9], turn: 0.25 },
  { n: 16, name: 'Sukir', kind: 'stand', at: [1293.0, null, 870.1], turn: 3.45 },
  { n: 21, name: 'Zenogok', kind: 'floor', at: [1280.6, null, 872.4], turn: 2.3 },
];

export const Circles = [
  { name: 'the whale', who: ['Famer', 'Zer', 'Riramu'], talks: [
    [['Famer', 'So the whale looks at me. And I look at the whale.'], ['Zer', 'There was no whale. There was a log, and two frightened boys.'], ['Riramu', 'Hush, now. Famer has got to the part that did not happen.'], ['Famer', 'I was there.']],
    [['Zer', 'Ratasen says my nut is coarse. She has eaten it for forty years.'], ['Riramu', 'So brave.'], ['Zer', 'I heard.']],
    [['Famer', 'It was as long as the dock. The dock was longer then.'], ['Riramu', 'I am not dozing. I am agreeing slowly.'], ['Famer', 'Where was I? No, do not help me, the whale.']],
    [['Zer', 'A round of shells? I will let you win until I do not.'], ['Riramu', 'I say nothing, dear.'], ['Zer', 'I heard.']],
  ] },
  { name: 'the fish', who: ['Moralik', 'Sano'], talks: [
    [['Moralik', 'You should have seen the one that got off. Sano has seen it many times.'], ['Sano', 'Yes, I have heard about the fish. I was married to it before you came.'], ['Moralik', 'This big.']],
    [['Moralik', 'It will stay fine.'], ['Sano', 'He said fine? Then bring the washing in.']],
    [['Moralik', 'Sugon said a whole word to me today. It was no.'], ['Sano', 'Sugon is not quiet. You are loud.'], ['Moralik', 'The reef fishers walk to work. Walk, with feet!']],
    [['Sano', 'It is a good canoe. He would sleep in it, and I have offered.'], ['Moralik', 'I say goodnight to the canoe. It is only polite.'], ['Sano', 'Moralik is telling the canoe goodnight. Then me, in that order.']],
  ] },
  { name: 'the boats', who: ['Loth', 'Sukir'], talks: [
    [['Loth', 'Yes, soon. You asked at noon, and it is nearer now.'], ['Sukir', 'No.'], ['Loth', 'He told you no? Good, that means he has started thinking about it.']],
    [['Sukir', 'Kas asked a tree if it minded. I had to go for a walk.'], ['Loth', 'Kas wants to know if it hurts them. I said only when he asks.'], ['Sukir', 'She will leak.']],
    [['Loth', 'Kemu asked me why boats are not round. I built one to show him, and we do not use it.'], ['Sukir', 'What did you hit?'], ['Loth', 'Soon.']],
    [['Sukir', 'Loth tells people soon, and I tell people no. Between us they get a boat.'], ['Loth', 'You would do.']],
  ] },
];

export const Answers = {
  Famer: { hello: 'You, good, sit! I was there.', own: ['Flat as this it was. That is how I saw the eye.', 'Zer says there was no whale. She was not there, nor was she asked.'], bye: 'You will miss the good part.' },
  Zer: { hello: 'I heard you three huts ago.', own: ['Smooth your sleeve, the left. I put a shell in it.', 'Sukir goes down to pat them at night. We are not to know.'], bye: 'Go well. I will hear you come in.' },
  Riramu: { hello: 'Come closer. You look better closer.', own: ['Neth was the best-looking man here. There were four.', 'Pogok will run this place. I am teaching her to smile first.'], bye: 'Go well, dear. You nearly look rested.' },
  Moralik: { hello: 'There you are! A big day, I can smell it.', own: ['Fish have teeth.', 'You should have seen the one that got off. Sano has seen it many times.'], bye: 'Go well! It will stay fine.' },
  Sano: { hello: 'Four. No, you are not one of mine.', own: ['Kal saw a ship, and he saw one yesterday. It was a cloud with ideas.', 'Tarith threw a stone at the sea. She says it started it.'], bye: 'Go well. Come back the same number.' },
  Loth: { hello: 'You have two hands? Good.', own: ['Look at him, drinking by the hulls. He is happy, it looks like that.', 'Kemu asked me why boats are not round. I built one to show him, and we do not use it.'], bye: null },
  Sukir: { hello: 'No. ...Oh, it is you.', own: ['Neth says he built the one over the gate. He held the end.', 'I drink by the hulls and look at the fire. Somebody should do it that way round.'], bye: 'Go well. She will leak.' },
  Zenogok: { hello: 'Ho.', own: ['I sit this side. I like to see all of it.', 'My sister lives on the other reef, and says her crabs are better. Hm.', 'Canoes. They will pass.'], bye: 'Slide the foot. Never step.' },
};
