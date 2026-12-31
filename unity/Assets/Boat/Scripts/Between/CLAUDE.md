# A thing between two players (`Boat.Between`)

A thing two players may both have their hands on: taken, handed over at arm's length, thrown and caught, a long one carried by an end each
(#1782, `-between-two`, off). The rule, who keeps it, what is asked and told. It knows nothing of any use: the coal, the mast and every loose thing of the world are in `Shown/`.

## As a module (R25)

- **Is:** `SharedThing` (one thing: who has which end in which hand, or where it lies, floats or flies), `HandsOnThings` (what a hand may
  do), `BetweenTwo` (all of them for a whole crew, on the machine that keeps them and on one that follows; where they go between the hands in `BetweenTwoMoves`), `BetweenOwed` (what is still to be said), `BetweenSaid` (sent and saved),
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
4. **A telling is what changed, ten times over, and a page of the rest** (`BetweenOwed`: at most 48 changed rows, 24 of the others going round), what is
   gone by its number, and an older one that comes late is not heard. So a lost message costs a moment, two hundred things that lie still cost next to
   nothing, and a friend who joins late, a save opened and a host changed need no message of their own (`Whole`: everything has been heard once).
5. **A catch counts when the catcher saw it in reach:** an ask carries its moment (at most a second old) and a flight is a sum of its beginning.
6. **Whoever is gone has nothing in hand:** the thing falls where it was. A held thing is saved so too. What sinks is back where it began.

## Gotchas

- What a use lays itself every machine must add in the same order (`Adds`). A thing of the world comes and goes by number on the keeper alone
  (`Comes`, `Goes`); a follower makes it from its kind's number (`Kinds`).
- `kind.rolls`: a thing of the world. The rule holds it in a hand and in the air; from the first thing it meets (`ended`) the world moves it and says
  where it is (`OfTheWorld`). Laid down (`HandDeed.Lay`) it goes where the ask says, and the keeper's world is told (`laid`).
- A hand that opens lets go only what it had when it closed (`HandsBetween.had`): what is pulled or bought into it stays.
- `Hears` goes by the crew of the last `Step`: an ask from somebody not yet seen waits, and is said again.
- A new number a thing needs told is a column in `BetweenSaid.Row` and `Reads` (`ThingWide`, and the marks `MarkAt`, `PlaceAt`, `TurnFrom`); a use has `SharedThing.mark` for its own.
