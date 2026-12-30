# A thing between two players (`Boat.Between`)

A thing two players may both have their hands on: taken, handed over at arm's length, thrown and caught, a long one carried by an end each
(#1782, `-between-two`, off). The rule, who keeps it, what is asked and told. It knows nothing of any use; the first two are in `Shown/`.

## As a module (R25)

- **Is:** `SharedThing` (one thing: who has which end in which hand, or where it lies, floats or flies), `HandsOnThings` (what a hand may
  do), `BetweenTwo` (all of them for a whole crew, on the machine that keeps them and on one that follows), `BetweenSaid` (sent and saved),
  `LongCarry` (a long thing's ends and the feet that go with them), `HandsBetween` (what one's own two hands mean).
- **Faces:** none of its own. `Shown/` hands it the hands (`ILandCrew`), the crew (`Crews.Shared`) and the network (`Shared.Send.Between`,
  `Shared.Between`), its text to the save (`KeptText.Between`), and says what is in whose hand by `CarriedElse`. **May reference:** nothing.
- **Shaders:** none. **Tests:** `core/Tests.Between/`: `HandsOverTests` (one machine), `HandsBetweenTests` (the buttons), `BadLineTests` (three
  machines on a made line: 150 to 250 ms, a quarter lost, some twice, some overtaking).
- **Prove a change:** `dotnet test core/Tests.Between`, the lint, `node tools/check/unity-compile.mjs`.

## How there is one answer

1. **One machine keeps the things** (the host, or a player alone). The others ask, and until they are answered show what they were told
   with their own asks done on top by the same code, so a hand closes at once.
2. **An ask names what it saw:** each end counts the times it changed hands (`turn`). Two who grab in one moment both saw 0; the first makes it 1
   and the second is refused. It lies in the hand of whoever lost for as long as the line takes, then it is gone from there.
3. **An ask is said again until it is answered**, all of them in order in each message; the keeper does each number once.
4. **A telling is always everything**, and an older one that comes late is not heard. So a lost message costs a moment, and a friend who joins late,
   a save opened and a host changed need no message of their own.
5. **A catch counts when the catcher saw it in reach:** an ask carries its moment (at most a second old) and a flight is a sum of its beginning.
6. **Whoever is gone has nothing in hand:** the thing falls where it was. A held thing is saved so too. What sinks is back where it began.

## Gotchas

- Every machine must add the same things in the same order (`Adds`): a thing is known by its place in the list.
- `Hears` goes by the crew of the last `Step`: an ask from somebody not yet seen waits, and is said again.
- A new number a thing needs told is a column in `BetweenSaid.Tells` and `Reads` (`ThingWide`); a use has `SharedThing.mark` for its own.
