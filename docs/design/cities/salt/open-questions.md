# The white grid: open questions

What is not decided for this city. Each a plain question, the recommended answer first. Anything here the game does
not have is a proposal, not a fact.

## Which name is the city's id: `grid` or `salt`?

Recommended: one id, `salt`, in both the plan (`CityThemes.cs`, today `T("grid", ...)`) and the kit (`SaltKit`), with
the tools (`city`, `regions`, `buildings`) taking the same word. Two ids for one city will drift; this folder already
uses `salt`.

## Should the plan's building types and the kit's recipes agree?

Recommended: yes, the kit's sizes and the plan's are made one, and the plan gains the kit's dike market,
dike gatehouse and windcatcher as street types. Today the salting house is 10 x 30 m in the plan and 8 x 16 in the
kit, the brine boiler 8 x 10 against 8 x 6, and the plan's glass kiln is a works where the kit makes it an open shop.

## Why does Nineduk lay no salting house, mending slip, salt barn or burial ground?

Recommended: every white grid must lay its salting house on the water, since salting the catch is the one thing done
only here; the plan's check (`CityPlanTests`) should hold it. Seed 9's Nineduk lays 100 buildings and none of these
four, on an island only 399 m across with 52% of the city's disc on land.

## How long is the city to walk?

Recommended: keep the code's 600 m (3.1 minutes at the code's 3.2 m/s) for this flat, low island and make the walk
feel longer by its straight dikes and the pans' openness, or else grow the city as the owner asks. The owner's ruling
is about eight minutes end to end; at 3.2 m/s that is about 1.5 km, more than most salt islands hold (their radius
is 140 to 380 m). A question for the owner, for every city.

## How does salting the catch work in hand?

Recommended (a proposal; nothing in the game does it yet): carry the fresh fish to the salting house's counter and
put it down; a salter packs it; pay in coins, take back the salted fish. Two hands and the counter, no new button, no
menu; the salt is a quarter of the fish's weight, as the glossary's **salted fish** has it. Whether the crew may salt
its own catch with bought salt aboard is a second question; recommended: yes, anywhere, with salt bought here, so the
city is where salt is cheap rather than the only place salting happens.

## Is glass a good?

Recommended: yes, a ware the white grid makes from glasswort and white sand, dear elsewhere and fragile in the hold
(it breaks only when the boat is hit, never by a roll). Today the kiln and the glass shop exist but the economy has no
glass.

## Does the salt wyrm come to the city?

Recommended: no. The myth lives only on strange islands (from 0.7 strangeness) and the salt pans are 0.55; the city's
people tell of it and keep to the dikes, and on a strange salt island far out the crust cracking in a long line at night
is its sign. It never takes a crew by chance: the crack is seen and heard first.

## Is the Whitening a festival the game keeps?

Recommended: a proposal for when the world has festivals: once a run of dry wind has lasted a set time on the
weather's own clock, the walls are whitened and the salt weighed in the salt store, and the market is at its fullest.
Nothing in the code keeps a festival today.

## Do the lamps draw a grid at night?

Recommended: yes: the gypsum lantern on a post every 25 m along the major roads, as the plan already sets lamp posts,
and in every court; from the sea at night the city is a lit grid with the boilers' red low downwind. Unity's half is
not built.

See also [the compendium](../README.md).
