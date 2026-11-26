# The cliff city of the birds: its goods

Describes: the `birdmount` and `organ` biomes' `goods` in `Biomes.cs`, `Goods.cs` (value and weight), `Stall.cs` (local
goods at `Plenty`, others up to `Wanted`) and the Goals module's `CLAUDE.md`. Directions of trade are proposed for the
owner.

## What it makes

The bird mountain's goods: **guano** (value 2, 20 kg a unit: cheap and heavy), **feathers** (not listed in `Goods`, so
`Goods.Default`, 4) and **seabird egg** (food, 0.1 kg; value the default 4). On the organ pipes (seed 1's Fan) its own
goods are seabird egg, samphire (food, spoils after 180 minutes of play) and guano. Proposed, worked here: feather quilts
from the feather seller, and seabird oil for lamps.

## What it needs

Timber (value 12, 60 kg) and resin: it has only scrub. Grain and cheese: it has only turf gardens. Flax (value 3) for lift
rope and nets. Proposed: fresh water in a dry season.

## Its ships: what they carry and to whom

The city has no shipyard; its ships are others' that call. Proposed: guano clippers (the bird mountain's own wreck is a
"guano clipper", so such ships sail these waters) carry guano out to the farming islands and the cities with fields (the
chalk city's downs above all) and bring back grain and timber. Eggs go only short distances: fresh food that a crew eats or
sells quickly. Feathers and quilts are light and go anywhere.

## Prices

At a stall a city's own goods lean to `Stall.Plenty` (0.6 of their value) and others up to `Wanted` (1.5) by the seed.
So here:
- **Cheap:** guano, feathers, eggs (and samphire on the organ pipes).
- **Dear:** timber, resin, grain, flax, sailcloth, and anything a ship must be built from.

A crew that comes with a hold of timber and leaves with sacks of guano for a farming island is trading the way the city
wants.

## Only here

Proposed: the **feather quilt**, sewn in the feather seller from sorted down. No other city sleeps under one, and a crew
that buys one sleeps warm aboard in the cold north. The city's one service found nowhere else is the **rope lift** at
dusk (`cliff.onlyHere`).
