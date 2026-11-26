# The terraced cone: its voice

For dialogue later. All of it is proposed for the owner; the data is in [voice.json](voice.json). It is the voice of the
forecasters: an invented people, spoken in plain words, with no real-world dialect in its spelling.

## The rhythm

Short, formal pronouncements, most of them about what will come: "The wind will back. Rain by noon." Three to six words a
sentence, the verb in the future, a pause between. They live by reading the plume a day ahead, so the future is the tense
they are surest in; and a terrace city is a city of calling down from above, where a long sentence does not carry. They
never guess: when they do not know, they say which sign they are waiting for.

## Greeting and leave-taking

- Greeting: "The plume stands." (all is well); "A clear reading to you." The answer: "And a long one."
- To someone come up from the sea: "You came in before the lean."
- Leave-taking: "Go while the lean holds." "Be down before the lamps." "The fire will keep."

## Yes, no and thanks

- Yes: "It will." "So it will be."
- No: "It will not." "Not on this wind."
- Thanks: "That will be told up the Stair." "The fire will know your name."

## What they swear by, and what they will not name

They swear by the fire on the top, by the plume and by the Stair: "By the fire." "As the plume leans." "On every step."
They will not name the mountain's waking; they call it "the other morning". They do not say the word for the fumes at
night, and call them "the low air".

## Sayings

1. "The plume tells before the sky does."
2. "Read it at dawn, or read it in the sea."
3. "A level street, a steep life."
4. "Heavy below, light above." (of houses, and of a wise person)
5. "Stone that floats is still stone." (pumice: do not judge by weight)
6. "Leave the steps, lose the foot." (the clinker)
7. "Smoke goes down; so do fools."
8. "Every door has its blossom." (everyone has something to give)
9. "Glass cuts both ways." (obsidian: a sharp word cuts the speaker too)
10. "Seen coming is half met."
11. "The fire is kept, not made."
12. "Count arches, not steps." (keep to the big marks)
13. "A goat knows the Stair better than a captain."

## Their own words

| Word | Plain meaning |
|---|---|
| the reading | the plume's lean at dawn, and so the next day's wind |
| the lean | which way the plume bends |
| the other morning | the mountain waking; never said plainly |
| the low air | the fumes that lie in the hollows at night |
| a ring | one terrace street |
| an arch | the lava gate over the Stair, every tenth terrace; a measure of height |
| plume side | the side of the mountain the plume leans toward (downwind) |
| clear side | the side it leans away from (upwind) |
| a blossom | a gift given at the door; from the ohia in the trough |
| keeper | a fire-keeper |
| glass | obsidian |
| a floater | a piece of pumice, and a light-headed person |

## Tics of speech and of body

- Before answering anything that matters they look up at the plume.
- They show a lean with a flat hand tilted: the hand is the plume, the tilt the wind.
- They count terraces on their fingers when giving the way.
- They end a pronouncement with a short "so" ("Rain by noon. So.").
- A knapper turns a blade over and over in one hand while talking; a goat-leader keeps a hand on the rope.

## To a stranger, a friend and a child

- To a stranger: formal and few words; they tell the stranger what the weather will do before anything else.
- To a friend: the same short sentences, but in the plural of the household: "We will eat on the roof."
- To a child: as questions to be read ("Which way does it lean? Then what will come?"); this is how children learn to read
  the plume, and the only time they ask instead of tell.

## Where they live, and the way

Where they live, by ring, side and door: "Fourth ring, plume side, the red door by the goat stone." The way, by the Stair,
its arches and the rings from the market: "Up the Stair. Two arches. Third ring, clear side." Landmarks: the Stair, the
arches, the market's ring, the fire temple, the watchtower, the black-sand shore, the tether stones, the red doors.

## What they never say

"Maybe." "Who knows." "With luck." Every danger has a sign, and a person who says "with luck" has not looked. They never
say the other morning by its name.

## Three exchanges

**A greeting at the quay.**

> Fisher: "The plume stands."
> Crew: "Good day."
> Fisher: "It will be. Wind backs at dusk. So."

**Asking the way.**

> Crew: "Where is the inn?"
> Keeper's child: "Down. Below the market. The tankard."
> Crew: "And the blade shop?"
> Keeper's child: "Market's ring. Clear side. Suho's."

**Being offered a job.**

> Knapper: "You will sail for the chalk city."
> Crew: "Will we?"
> Knapper: "You will. With this glass. They will pay at the yard. Back before the other morning, no. Back in two days.
> The lean says fair."

## The murmur (K32)

The owner's answer of 2026-11-26: "a wordless murmur per city". Nobody hears their words aloud: a line is heard as a
murmur, a beat a syllable, in this city's rhythm, and only the player spoken to reads the words, as lettering in the
air. Here, the forecasters: even beats, a firm gap between words and a long one between pronouncements, falling hard at the end. The numbers are the `murmur` block of [voice.json](voice.json) (`unity/Assets/Boat/Scripts/Talk/Murmur.cs`
times a line by them): a syllable 0.2 s (give or take 5%), 0.12 s between words and 1 s between
sentences, 0.2 s before they speak, pitch +1 semitones, -4 at a sentence's end and +0 at a question's, loudness 0.6,
the second half of a sentence at 1 of it, 0 beats of echo first, 0 s more after a number, the
stress on a word's first syllable. A child speaks five semitones higher, the old two lower, each a
little their own. Said by a grown person here, "The wind is getting up by noon. Twelve jars, then home?" is 12 beats in
4.69 s (0.391 s a beat), +0.3 semitones, loudness 0.59 (`TalkTests.EachCitysMurmurHasItsOwnRhythm`). Proposed for the
owner, like the rest of the voice.
