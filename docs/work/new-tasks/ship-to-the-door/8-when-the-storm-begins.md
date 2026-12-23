add <id> "The great storm begins when a crew that has been to the Evening Door comes home and tells of it, and never while they are away (core)" --size S --who builder --group M2 --feature 125 --status later --spec <this file from "## Goal">

# The great storm begins when a crew that has been to the Evening Door comes home and tells of it, and never while they are away (core)

## Goal

The ruining storm takes a moment it is handed. By the clock it comes to crews who have heard nothing, and ruins their village with nowhere to go. By this rule nobody loses a
village they had not already found another for, and everybody sees it come.

## Build

1. `RuinBegins.Now(...)`: true when a crew that knows the first two lines and has landed on the Door is ashore at home, and its last landing there was before that. It sets `RuinDay` so that the swell comes in that same evening.
2. If the whole song is known and the crew has come home twice since without having gone, it begins then too.
3. It is saved as the day it was given. With `-song-in-pieces` off it is never begun.

## Done when

- A crew that never hears the song never has the storm: seeds 1 to 5, sixty game days.
- A crew that lands on the Door first and learns the song after has it when both are true and it is home.
- Begun, the signs are `RuiningStorm`'s own, in their order, the first within a minute.
- Never begun while no player is within 1 km of home's fire.
- Written and read back between the signs, it goes on.

## Not in this task

How it looks (#1630).
