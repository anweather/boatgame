# #1663: who hears whom

**The question:** from which places on the ship, the raft and the shore can a crew hear each other in three winds, and what
carries the word where a voice cannot?

**The answer: one number.** Let a voice between two people in the open on the same boat fade out at 40 m instead of 26. The bow
is then heard at the wheel on a still day (+6 dB) and a fair one (+4), and is lost in a great storm (-6). Nothing nearer than
15.6 m changes at all, so a storm drowns exactly what it drowned.

![The deck, by where a call from the bow and from the wheel is heard](deck.png)

`core/Experiments/E1663` (`dotnet run -c Release --project core/Experiments/E1663 -- <folder>`), from `ShipPlan`'s places,
the voice's fall in `NetVoice` and the weather's loudness measured for #520. `measure.txt` has every pair.

## As it is

How far the voice is over the weather, dB; under 0 it is lost. A voice is heard to 21 m on a still day, 20 on a fair one and
**under 6 in a great storm**; the horn to 174, 163 and 85 m.

| From, to | Metres | Still | Fair | Storm |
|---|---|---|---|---|
| wheel, chart table | 1.4 | +18 | +16 | +6 |
| wheel, main shrouds (where the lead could be hove) | 11.0 | +9 | +7 | -3 |
| wheel, waist | 12.7 | +8 | +6 | -4 |
| wheel, crow's nest | 14.9 | +8 | +6 | -4 |
| wheel, the oars below | 14.9 | +8 | +6 | -4 |
| wheel, cabin | 22.4 | -5 | -7 | -17 |
| **wheel, bow** | 23.9 | **-14** | **-16** | **-25** |
| waist, bow | 11.7 | +9 | +7 | -3 |
| crow's nest, bow | 14.4 | +8 | +6 | -4 |
| raft: tiller, bow | 4.6 | +13 | +11 | +1 |
| two rafts 15 m apart | 15 | +8 | +6 | -4 |
| two rafts 30 m apart | 30 | never | never | never |
| a swimmer 10 m off | 10 | +9 | +7 | -3 |
| a swimmer 25 m off | 25 | -26 | -28 | -38 |
| beach, a boat 20 m off | 20 | +2 | 0 | -10 |
| beach, a boat 40 m off | 40 | never | never | never |
| the same with the horn, 100 m | 100 | +10 | +8 | -2 |

So on the ship only the bow (and the cabin) is cut off from the wheel; every other place is heard on a fair day already. The
raft is small enough to talk across even in a storm.

## What carries the word from the bow

| | Fair day | Great storm | |
|---|---|---|---|
| a mate in the waist passing it on | +7 each leg | -3: lost | works today; takes a third player |
| four mates passing it on | +11 | +1: heard | a chain of hands in a storm |
| the lead hove from the main shrouds, not the bow | +7 | -3 | works today; only for depths |
| the lookout in the crow's nest, not the bow | +6 | -4 | works today; not for depths |
| an arm raised or pointing | 27 pixels tall on 1080 lines | the same, by day | hidden by the masts from about two thirds of the bow, and **wholly by the sails at full sail** |
| the horn kept in the bow | +17 | +7 | beats the storm |
| a speaking tube | +17 | +8 | beats the storm |
| **a voice that carries 40 m along the open deck** | **+4** | **-6** | the smallest change |

- **Not the tube or a second horn:** each hands the bow's word to the wheel in the worst storm, which is what the user wants a
  storm to take ("Part of the point of the storms is to make it so that it's harder to hear people").
- **Why 40:** at 34 m the bow is only 2 dB over a fair day, at 36 it is 3, and past 40 nothing more is gained at that distance.
- **What a storm still takes:** every place over 6 m off. The word then goes hand to hand, or somebody walks aft with it, or
  the horn is carried forward.
- **By full sail nobody at the wheel sees the bow at all**, so an arm can never be the only way.

## What was built, off

`BoatPlan/DeckVoice` (`-deck-voice`), plain, with tests: the reach by whether both are on the same boat and in the open; below
decks, in the cabin, in the water or off the boat it is as today. A test holds its numbers to `NetVoice`'s. The voices in play
do not read it yet: that is a line in `NetVoice.Configure` and in how it asks where the two stand, and needs Unity.

## What it can't tell

- The voice's loudness is a stand-in; a real one is not measured (#520, #141). A louder friend is heard further.
- Decks, hulls and hills still dull nothing, and a diver talks as if on deck. Left alone: no place with a job needs it.
- Friends in one room or on another voice chat hear each other whatever the weather does.

**Verdict: take it** (S, needs Unity for its last step and two real voices to judge it).
