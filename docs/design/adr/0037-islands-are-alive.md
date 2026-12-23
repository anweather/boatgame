# D37. Islands are alive: plants in layers, stone underfoot, and animals that hunt and are hunted (2026-11-24)

**Status:** Proposed; its creatures of legend settled by the user, 2026-12-22 ("Amended", below). Asked for by the user,
2026-11-24 ("what makes these islands feel alive ... per island biome what's the
flora ... a few different plants that kind of synergize together ... high and low ... the geology ... sand, boulders,
flaky rock, salt, jagged sharp rocks, smooth river stones ... animals, birds or fish ... predator and prey ... the more
esoteric and bizarre ones can have some more mythical creatures like griffins ... unicorns. Dinosaurs could be an
option.")

- **Decision:**
  - **Plants grow in layers**: tall trees (the canopy), shrubs and small trees under them, ground cover, the beach
    and shore, and the water's edge. Each plant has its heights, the grounds it grows on, how it grows (groves,
    scattered, carpets, clumps, alone, a fringe), the plants it grows with, and what it gives. Every biome has ground
    cover; every wooded one (a canopy height, D35) has tall trees and an understory too.
  - **Stone and sand**: each biome says what its beach, streams, cliffs, heights and lowlands are made of, by kind
    (sand, shingle, pebbles, boulders, slabs, columns, scree, crust, crystals, glass, bone, ice, mud, earth) and by how
    it breaks (rounded, angular, flat, flaky, jagged, columnar, porous, crystalline, fine); some are sharp underfoot.
  - **Animals by role**: birds, shore life, fish, prey, hunters, scavengers, and creatures out of myth. Each has a
    body size, when it is about, its ways, what it gives, and, for every hunter and every creature of myth, a sign
    that warns of it (D2, D27). Every hunter names what it eats, and its prey lives in the same biome.
  - **An island takes its own share by its size and its seed**: an islet holds birds, fish and small shore life; a
    large animal needs at least a medium island and a huge one a large island; a hunter stays only where its prey is;
    two islands of one biome differ. Creatures of myth come only to islands strange enough: dinosaurs to jungle
    islands from strangeness 0.5, a griffin to lodestone islands from 0.6, a unicorn to lantern moss from 0.6, a roc to
    bird mountains from 0.55, a phoenix to ash gardens and cones, and others.
- **Why:** an island feels alive when what grows, what lies underfoot and what moves all belong together, and when
  the walk through it has a high and a low, a sound and a sign. Island size deciding the animals is how real islands
  work, and it makes the big islands worth the crossing.
- **The catalogue:** `Scripts/IslandMaker/Natures.cs`, read on the field guide (`islands nature`, `tools/nature/`):
  https://claude.ai/artifact/8vNPKwMSEp84Z9CJGFAMzb (a cross-section of each biome from the sea to the summit, its
  plants by layer, its stone and who eats whom, with island size and strangeness to slide). The user on it, 2026-11-24:
  "This is awesome!"
- **Reopen if:** the myths make the world feel like a menagerie rather than a sea of rumours (then fewer, rarer);
  hunters make the islands unwalkable (then their signs earlier, their numbers fewer).
- **Built by:** `Nature.cs` (`Plant`, `Stone`, `Animal`, `IslandNature.For`), `Natures.cs` (22 biomes),
  `core/Tests.Islandmaker/NatureTests.cs`; `islands nature` and the field guide page.
- **Amended (2026-12-22): a few creatures of legend, rarely seen.** The user, asked which stay: "A few, rarely seen": **a
  giant bird's shadow**, **one island of dinosaurs** and **a unicorn's glowing tracks**; the rest stay **stories people
  tell**. This takes the place of the creatures and their strangenesses listed in the decision above:
  - Of the giant bird (bird mountain's roc) a crew meets its shadow passing over, and of the unicorn the tracks it leaves
    by night on lantern moss. One island in a world has dinosaurs, not every strange jungle.
  - The griffin, the phoenix and the catalogue's other creatures of myth are told of and never met: no island holds one.
  - **The sleeping giant stays:** a chosen city stands on it (D30).
  - **Real animals wait on none of this:** bears, jaguars, crocodiles and the other hunters keep the rules above, their
    signs first (K20, #246).
  - To be built by K43 (the shadow, #1633), K44 (the dinosaurs, #1634) and K45 (the tracks, #1635). Until K43's first step
    `Natures.cs` still gives islands all 17 creatures of myth by the old rule, in the core alone.
- **As built (2026-12-23, #246, first part, behind `-animals-ashore`, off):** birds and shore life first, then prey that flees: twelve
  animals on the ten planted kinds, by the rule above (an islet has birds and crabs, a deer needs 130 m of radius). No
  hunter yet, only their hush. Beyond the catalogue, which gives each kind to fewer islands: gulls on every shore, crabs and
  bats on every warm one, seals, larks and geese on two or three more kinds each, frogs and fireflies wherever there is
  fresh water, deer for the pine fells' elk and rabbits for its hares. Table and films: `docs/design/studies/ashore/moves/`.
