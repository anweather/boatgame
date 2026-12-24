add <id> "What a crew knows of the song: its five cities found in every world, kept in the save, the same for every player (core)" --size S --who builder --group M2 --feature 125 --status later --spec <this file from "## Goal">

# What a crew knows of the song: its five cities found in every world, kept in the save, the same for every player (core)

## Goal

`SongPieces` says which city keeps which line and what a crew knows; nothing in the game asks it yet. This gives it the world's own cities and a
place in the save.

## Build

1. `CrewAsks` holds one `SongHeard`, made from the seed's five cities by how far each lies from home (`WorldSites.cityKeys`, `CentreOf`), only with `-song-in-pieces`.
2. Its `Text()` goes into `AsksSaved` as a field of its own; a save without it reads as a crew that has heard nothing.
3. The host changes it (`Heard` when a crew listens in a city, `CameHome` when it comes ashore at home); friends are handed the text.

## Done when

- Seeds 1 to 60: five cities, four lines, the first line only in the two farthest; a table of who keeps what and how far.
- Following `Next` from the yard's city ends with the whole song in every one of them; the table has the kilometres.
- Written and read back in the middle, with a singer aboard, it goes on as it was.
- Without the switch the save's text is what it was, to the letter.
- `dotnet test core/Tests.Goals core/Tests.Asks`; the lint ends "no errors".

## Not in this task

Anything heard or seen. Who the singers are (the next task).
