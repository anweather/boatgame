// Every word the page says: the cards of P17 as they are written there, the song's lines with the second each syllable begins in its clip, and the few words the page needs of its own. The clips' seconds are printed by making/Voices.
const Song = [
  { words: "Sail to the morning until you see", ends: 10.84, sung: [["Sail", 1.12], [" to", 2.35], [" the", 3.03], [" morn", 3.67], ["ing", 4.96], [" un", 5.58], ["til", 6.22], [" you", 8.18], [" see", 8.87]] },
  { words: "The sun come up inside a stone", ends: 12.16, sung: [["The", 1.12], [" sun", 1.72], [" come", 3.63], [" up", 4.29], [" in", 6.19], ["side", 6.86], [" a", 8.81], [" stone", 9.52]] },
  { words: "Lower no sail: the door is high", ends: 10.85, sung: [["Low", 1.1], ["er", 2.37], [" no", 3.01], [" sail:", 3.68], [" the", 5.58], [" door", 6.22], [" is", 8.19], [" high", 8.89]] },
  { words: "Go in with the evening, and be home", ends: 13.67, sung: [["Go", 1.11], [" in", 1.73], [" with", 3.02], [" the", 3.65], [" eve", 4.3], ["ning,", 5.58], [" and", 6.23], [" be", 6.85], [" home", 9.53]] },
];

const Near = "A farm, a hermit, a pine wood. They are glad of you. One coin.";

const Cards = {
  home: ["Nine huts and a fire. They have kept you a mat."],
  farm: [Near],
  hermit: [Near],
  pine: [Near],
  yard: ["The slip is empty now; it was yours.", "Somebody planing a board sings: <i>Lower no sail: the door is high.</i>"],
  ships: ["A town made of wrecks, all of it creaking."],
  fire: ["A mountain with houses to its rim; red lamps burn by day."],
  giant: ["The quay breathes. On its hour, the whole city turns over."],
  birds: ["A cliff of windows. At dusk every bird on the sea comes home to it."],
};

const Names = {
  home: "home",
  farm: "a farm",
  hermit: "a hermit",
  pine: "a pine wood",
  yard: "the yard's city",
  ships: "the city of lashed ships",
  fire: "the city of fire",
  giant: "the city on the giant",
  birds: "the city of birds",
  east: "east, off the chart",
};

const Guests = {
  hens: { who: "An old woman with six hens in a basket", short: "the old woman with the hens", says: "“I have the end of that. <i>Go in with the evening, and be home.</i> I never had anybody to sing it at. Is there room?”" },
  bell: { who: "A bell founder, twelve years old, carrying the bell", short: "the bell founder", says: "“<i>The sun come up inside a stone.</i> My mother had it. I can work.”" },
  seedlings: { who: "A man with a tray of seedlings", short: "the man with the seedlings", says: "“<i>Sail to the morning until you see.</i> Nobody here wants to go anywhere. I do.”" },
  boat: { who: "A boat builder with no boat", short: "the boat builder", says: "“<i>Sail to the morning until you see.</i> I will sing it for you when I am sitting down somewhere that keeps still.”" },
};

const Works = {
  smokehouse: "a smokehouse",
  loom: "a loom house",
  headland: "a fire on the headland",
  long: "a long house",
};

const East = {
  knowing: [
    ["Six nights.", "ship-evening"],
    ["On the last one nobody sleeps.", "ship-deck"],
    ["Then a hole of light opens in the dark ahead,", "door-dawn"],
    ["and it is the sun, coming up inside a stone.", "door-dawn"],
    ["There is an arch.", "door-arch"],
    ["It is higher than your mast.", "door-mast"],
  ],
  unknowing: [
    ["Six nights of open water,", "ship-evening"],
    ["and then a green island with an arch in it.", "door-island"],
    ["Nobody lives here.", "door-island"],
  ],
};

const Ordinals = ["first", "second", "third", "fourth", "fifth", "sixth", "seventh", "eighth"];

const Asked = "You have a ship. Where would you like to go?";

const LastQuestions = ["If we played on next week, where would you go first?", "What do you think is there?", "Who lives in your village?"];
