# The terraced cone: its architecture

Describes: `cone.buildings`, `house`, `roof`, `colour`, `silhouette` in `CityThemes.cs`, and the cone's kit recipes in
`City/ConeKit.cs` with their sizes from the `buildings cone` tool.

## How they build and why

The ground is a steep, round mountain of lava that slides and smokes. They cut a level shelf, back each house against the
face above, and build no house free of the slope. A row of houses is its own retaining wall; the street in front is the
roof line of the row below. Heavy lava below, light pumice above, so the weight sits low and the terrace holds.

## Roof, wall, footing and silhouette

- Roof: flat, a walk (`cone.roof`), lava behind a lava parapet, on ohia beams and tree-fern rafters; people dry fern and
  sleep in the heat on them, and a house's roof walk is often level with the street of the terrace above. Some houses
  carry four ohia posts on the roof for an awning (the kit's `extra` variant).
- Wall: a dark storey under a pale one: dressed ropy lava with clinker corners below, pumice above (`cone.house`).
- Meeting the ground: the back wall is the terrace face itself; the front stands on the terrace's level edge.
- Silhouette: the cone and its plume ringed with fine level lines, lit at night like a contour chart climbing the black
  mountain, a fire on the top.

## Its building types

From `cone.buildings` (the plan's types and plots) and the kit (`ConeKit`, its recipes):

| Type | For | Plot (m) | Shape | Open or a front |
|---|---|---|---|---|
| terrace house | a household, to five | 6 x 10, 2 floors | a lava floor and a pumice floor backed into the terrace, a flat roof walked on, a red ohia in a lava trough at the door (kit 5.4 x 8.3, 5.0 high) | a front |
| fern hut | the poor | 4 x 6 | (no kit recipe yet) | a front |
| fire temple | the great building | 24 x 24 in the plan, 22 x 22 in the kit | three lava courses stepped up to a court open to the plume, a fire kept on it, pumice pillars round (21.6 x 21.6, 8.1 high) | open |
| obsidian market | the market | 16 x 12 (kit) | the widest terrace: knapping floors and stalls under fern awnings on ohia posts | open |
| black-sand slip | the shipyard | 10 x 30 | (no kit recipe yet) | a front |
| forge | smiths | 6 x 12 in the plan, 6 x 10 in the kit | a lava vault into the terrace face, glowing at night: the forge, the anvil, the quench tub | open in the kit |
| bath house | a hot spring | 14 x 18 in the plan, 10 x 12 in the kit | pumice walls and roof over a hot spring's pool, lava benches round it, a steam vent on top | open in the kit |
| plume watchtower | the fire-keepers | 5 x 5, 4 floors | a slim pumice tower at the rim, open at the top (11.8 high) | a street piece |
| obsidian works | knappers' yard | 12 x 16 | (no kit recipe yet) | a front |
| knapper (blade shop) | obsidian blades | 6 x 10 | a shop; sign a blade | open |
| sulphur seller (sulphur shop) | sulphur | 6 x 10 | a shop; sign a flame | open |
| bakery | bread | 6 x 10, 2 floors | a shop; sign a loaf | open |
| fishmonger (fish shop) | tuna | 6 x 10 | a shop; sign a fish | open |
| inn | travellers | 10 x 14, 2 floors | a shop; sign a tankard | open |
| pumice store | the store | 10 x 16, 2 floors (`Finish`) | (no kit recipe) | a front |
| ash field | sacred ground | 24 x 24 (`Finish`) | open ground | open ground |
| fish landing | the catch | 6 x 12 (`Finish`) | on the water | a front |
| stair-street gate | street | 6 x 2 | a lava arch on clinker feet over the stair street, every tenth terrace | a street piece |
| stair street | street | 3 x 12 a flight | lava steps between clinker cheeks, climbing a terrace | a street piece |

The plan and the kit disagree on a few sizes and on the forge and bath house (works in the plan, shops in the kit): a
question in [open-questions.md](open-questions.md).

## The core buildings

**The fire temple** (the great building). On the best ground in sight of the sea: Niras's stands 34 m up and sees the
sea on 14 of 16 bearings. Three lava courses step up to a court open to the sky and the plume; pumice pillars ring it; a
fire is kept on it day and night, and that fire is the light on the top seen from the sea. Proposed: the fire-keepers live
by it; a visitor climbs the courses, stands at the fire and looks up at the plume, and before dawn finds the keepers there
watching the lean. It carries the plume as its mark and no words.

**The obsidian market.** The widest terrace, where the Stair meets the market's ring: knapping floors and stalls under
pioneer-fern awnings on ohia posts, blades laid on lava counters. A visitor walks its ring, hears the knapping, and trades
here (what is traded is the economy's: [goods.md](goods.md)).

**The yard's stand-in.** The theme has a black-sand slip, but seed 1's Niras has no shipyard: its plan found no plot on
the water for one (`shipyard: none`). The cone is not a city a ship is ordered at; the chalk city is. Proposed: where the
slip is laid, it mends hulls and builds canoes on the black sand.

**The inn.** Two floors, a tankard on its sign, within 160 m of the quay (Tolik's inn in Niras). Proposed: the roof walk
is its best room; crews sleep there under the plume's glow.

**The shops.** Each open shop carries its picture and its keeper's name: Suho's blade shop (a blade), Kes's sulphur shop
(a flame), Man's bakery (a loaf), Sak's fish shop (a fish), Tolik's inn (a tankard). The forge's lava vault glows in the
terrace face at night; the bath house is a pool under a pumice roof with a steam vent on top. In Niras the forge, the
bath house, the watchtower and the obsidian works were not laid (no room on its small island): a question.
