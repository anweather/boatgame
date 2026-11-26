# The stilt city: open questions

Describes: what the code (`CityThemes.cs`, `CityLayouts.cs`, `City/StiltKit.cs`, the sea's code) does not yet decide for
this city. Each a plain question, the recommended answer first. A mechanic named here is a proposal, not a thing the game
has.

## Does the sea have a tide?

Recommended: yes, a tide fixed by the game clock, the same everywhere at the same hour, about two highs a game day, small
on the open sea and up to a metre or so in the mangrove channels. The city's one thing done only here ("the tide makes the
streets") needs it, and so does the mangrove's own oddity ("channels that open and close with the tide"). Today the sea
has no tide; the building kit's `KitPalette.TideLine` (0.35 m) is only the wet stain painted on a building's foot. A tide
by the clock keeps the rule of almost no chance: it is never a surprise, the temple's marks and the wet line on every
stilt are its warning signs, and a player learns to read them.

## Until there is a tide, what makes the streets?

Recommended: the channels stay water at all hours and the canoe is the second street: a crew can paddle between the rings
or walk the boardwalks. When the tide comes, low water turns the channels to mud and only the boardwalks remain.

## Should the plan's and the kit's buildings be one list?

Recommended: yes, the compendium's list: the stilt house, a raft hut (the poor's house, which the kit has no recipe for
yet), the tide temple, the water market, the canoe yards, the smokehouse, the bark tannery, the honey store, the chandler,
the shops (crab seller, fishmonger, honey seller, tanner) and the inn. Today the plan (`CityThemes.cs`) and the kit
(`StiltKit.cs`) name them differently (the plan's "canoe yards" and "bark tannery", the kit's "canoe yard" and "tannery";
the kit's chandler and water market are not in the plan; the plan's raft hut, honey store and shops have no recipe).

## How long is a walk across the city?

Recommended: follow the owner's ruling of about eight minutes end to end, and grow the plan to it where the island holds
it. The code's city is 600 m across, 3.1 minutes at the walking pace of 3.2 m/s. A stilt city could reach that size without
land, since its rings run out over the mud: it may be the one city that can honour the ruling on a small island.

## Does a shell bell call a ferry?

Recommended: yes, and the ferry always comes when the bell is struck and the channel is clear: a hand strikes the shell, a
ferry canoe paddles over within a set time and carries the crew across. No new button: the bell is a thing struck by a hand.
Not built: there is no ferry keeper in the game.

## What does the saltwater crocodile do here?

Recommended: it lies in the channels, never on the boardwalks, and always shows its sign first (a slide mark down the mud,
rings on still water), so a crew that reads the sign never meets it by surprise. By the physical combat rule it could be
driven off with a thrown spear or a torch held out, and a sailor it catches washes up on the quay, not killed. Whether it
hunts inside a city at all is the Life module's (D37) to decide.

## Can the ship be ordered here?

Recommended: yes, when the stilt city is the nearest great city to home: the canoe yards then hold a slip long enough for
the ship, at the water's edge on the waterfront. The Goals module's `Shipyard` is the nearest city's, whatever its theme;
the stilt city has canoe yards, not a slip.

## Is fire a danger here?

Recommended: yes, shown not rolled: a fire only spreads where its heat reaches thatch or a dry plank (D38, patches), so the
mud hearth boxes and the rain barrels under every eave are the city's answer, and a crew carrying a torch along a ring is
watched.

## Does a canoe stall go home when it has sold out?

Recommended: yes, as the market's life: a stall that has sold out unties and paddles off, and another takes its place, on
the clock, never by chance. Not built.

## What do the people say and do at the night of doubles?

Recommended: a quiet festival, the candles on boards on the water every full moon (every 8 game days), with the market
closing early. Proposed only; no festival exists in the game.

[Back to the stilt city](README.md).
