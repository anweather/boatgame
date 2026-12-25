# C36: every building its own design

The report of C36 (the same as its last commit's body):

All nine cities are done. None remain. Every building type of every city theme (139 in all) is now raised
from a kit recipe of its own name: before, 32 were (28 of C32's 125, and 4 of the hulks' 15). There are no
merges: no two types of a city turned out to be truly one building, so each has its own shape. Each city's yard
holds the ship. The giant has no yard by design, so its floating pontoon got a recipe that holds her alongside.

The table, a city a row (the full one, type by type, with parts, triangles and the likest other type, is
docs/design/studies/cities-C36/recipes.md):

| City | Types | Own recipes before -> after | Parts a type | Near triangles a type | Likest two types (bound 0.80) | Whole city near / blocks / far (bars 150,000 / 20,000 / 2,000) | Houses |
|---|---|---|---|---|---|---|---|
| chalk city | 18 | 4 -> 18 | 9 to 205 | 688 to 12,036 | bakery and inn 0.71 | 115,653 / 6,988 / 648 | 194 |
| terraced cone | 16 | 5 -> 16 | 6 to 74 | 216 to 4,804 | forge and bakery 0.72 | 46,507 / 7,226 / 606 | 194 |
| white grid | 15 | 5 -> 15 | 10 to 127 | 364 to 4,456 | dyer and glassblower 0.72 | 69,975 / 6,898 / 606 | 200 |
| bone city | 16 | 4 -> 16 | 6 to 237 | 530 to 11,068 | screen-house and baleen maker 0.70 | 71,239 / 3,458 / 608 | 202 |
| giant's back | 13 | 3 -> 13 | 17 to 350 | 524 to 16,674 | scale smith and scale seller 0.71 | 119,890 / 8,228 / 636 | 212 |
| stilt city | 15 | 3 -> 15 | 15 to 110 | 682 to 8,286 | crab seller and inn 0.71 | 96,839 / 7,866 / 814 | 208 |
| town in the caps | 15 | 3 -> 15 | 7 to 50 | 180 to 3,580 | lantern works and dyer 0.71 | 36,439 / 9,296 / 852 | 202 |
| cliff city | 16 | 1 -> 16 | 6 to 84 | 298 to 2,208 | gallery house and inn 0.72 | 73,079 / 8,080 / 624 | 194 |
| city of hulks | 15 | 4 -> 15 | 10 to 111 | 1,002 to 7,388 | inn and chandler 0.71 | 131,020 / 6,496 / 644 | 184 |

Every city holds its draw-cost budget (48 draws near against a bar of 100, 8 as blocks against 30, 3 far against 4).

What each yard is. Each one has a slip from the street door down to the water, a cradle of keel blocks and
shores outside her beam, and stores of its city's materials. Each keeps her room of at least 7 m wide by
6.1 m high (hull, keel and rail) by 28 m long clear, on its 16 x 40 plot and on plots 1.15 and 1.4 times larger.
- Chalk city, the shipyard slip: a chalk slip with oak ways, an open oak frame thatched over her with its tie beams
  0.5 m above her rail, oak baulks and stacked plank by the gate, and ash sheer legs 15 m high at the water.
- Terraced cone, the black-sand slip: a lava slip on tree-fern rollers, the shipwright's fern-roofed shed at the
  street, crooked ohia logs and pumice launching floats on one side, plank and a lava steam box over a vent on
  the other, and ohia sheer legs beyond her stern.
- White grid, the mending slip: packed salt sand with worn-plank ways, a saltbush shade on palm posts over her
  whole length, palm logs, and wreck plank and frames. A capstan at the head hauls her up.
- Bone city, the spine slip: a way of flat vertebrae, rib shores, rib frames meeting 11.7 m up over her, stores
  of rib and baleen and bought plank, and two ribs as sheer legs.
- Giant's back, the floating pontoon (no yard by design): two arms of lashed log deck off the lee flank, with
  her room on the water between them, under a gantry. Spars, rope, weed nets and scales are stowed on the arms.
  The plan has no type for it, so it is a kit type the test finds by its role.
- Stilt city, the canoe yards: a grey mud slip with log ways running 32 m into the channel, two red mangrove
  sheer frames with tackle, mangrove logs and black plank, and a canoe shed on stilts.
- Town in the caps, the root slip: a tuff slip with shelf-fungus ways through a cap-root gate, shelf shores, cap
  stems as sheer legs, and a store under a cap dome. Its fire is kept in a tuff stove behind a stone wall.
- Cliff city, the cave slip: a sea cave at the cliff's foot behind a white front, a basalt slip and windlasses in
  the cave, and plank, tar and scrub poles in the open part.
- City of hulks, the breaking yard: a floating dock of four longship hulks moored two and two. Her keel blocks
  stand on a sunk plank floor between them, with shores from their decks, salvaged stores and sheer legs on a
  head deck, and a boom of tarred baulks at the water end.

Sacred grounds: each keeps its gate or marker at its street side and now has its own recipe for the ground.
- the chalk burial ground: the market house, kept small, is its lych-gate
- the ash field: the stair-street gate
- the grid's burial ground: the dike gatehouse's arch
- the bone garden: the jaw gate
- the sea-burial stair: two girth posts
- the burial island: the mooring post
- the rot garden: the tuff basin
- the sky burial ledge: two ledge rails
- the drowned bell: the bell hung under a gate of two piles

Built for all nine: the shared groundwork, then one builder a city, each merged here.
- KitRecipe.ShipOn and ShipNeeds keep the ship's room.
- CityThemes.YardWide and YardDeep make a yard 16 x 40, up from 10 x 24 to 12 x 36. 24 to 36 m could not
  hold a 28 m ship with room round her.
- A merge is written "==" in a kit line (BuildingType.merged, CityThemes.SameAs), so a borrowed recipe never
  passes as a merge.
- KitCityCost counts yards, stores, sacred grounds and poor houses.
- KitLikeness.TypeBound is 0.8 for two types of one city.
- Three new tests: own recipes, the ship's room, and likeness within a city.
- `buildings all` writes recipes.md.
- The sheets for all nine are in docs/design/studies/cities-C36/.
- Each city's compendium architecture.md (and plan.md and open-questions.md) is rewritten.
- The glossary has "ship's room" and the end of "borrowed recipe", and the island maker's CLAUDE.md and
  building-kit.md are updated.

Questions for the owner (my pick first):
1. Are ships ordered at the city of hulks and at the white grid, or only mended there? Their compendiums said
   "they only break ships" and "no shipwrights". Both yards now hold her. My pick: they mend and refit her
   (cheaper, slower), and only the shipbuilding cities lay her keel.
2. Should the giant's floating pontoon be a type in the plan, laid on the plan's floating quay? It is only a kit
   type now. My pick: yes, as the giant's yardInstead, so the Unity side raises it where the quay lies.
3. The bone garden, the chalk barrow and the hulks' drowned-bell ring are the builders' own proposals, since the
   design never described those grounds. Keep them?

Found on the way:
- No two types turned out to be one building. The ~25 "same building under another name" were all kit names
  differing from the plan's: house was the flint house, cliff house the gallery house, eyrie hall the gannet hall,
  dye works the dye house, tannery the bark tannery, well-house the blowhole well-house, curing racks the
  scale-curing racks, baleen house the baleen screen-house, kelp racks the kelp drying racks, rope lift the rope
  lift house, canoe yard the canoe yards, cider and cheese house the cider house, and so on. The kit types took
  the plan's names.
- The kits had sizes and roles differing from the plan; each kit type now has its plot's size.
  - The chalk loom hall, the cone's forge, bath house and watchtower, the grid's salting house and glass kiln,
    the bone try-works and screen-house, and the caps' spore mill and dye house are now workplaces, as the plan
    has them.
  - The giant's brow house was 20 x 12 against the plan's 10 x 30 and was rebuilt along its length.
  - The hulks' hulls now lie along their plots' depth (they never fitted across).
- The kits lost the types nothing used: the stilt chandler, the caps' root cellar, the hulks' deckhouse.
- The hulks gained a fish market as the kit's market, since the great hull is the plan's store.
- The hulks' `berth` now names the boat whose lines a hull is made from (the glossary says so).
- The stilt city's smokehouse and chandler were 0.86 alike, and the caps' dye works and spore mill 0.85; both are
  gone.
- A few recipes are over 6,000 near triangles: the giant's brow house 16,674 and sea-burial stair 10,172, the
  chalk shipyard 6,904, the hulks' yard 7,388 and the giant's pontoon store 8,156. Every city still holds its bars.
- The stilt hive log's text says it hangs on the tide temple, which does not place it.
- The giant's compendium README and goods.md still say "pontoon quay" and "curing racks" in passing.
- The sheet tool's captions overlap the next drawing where the text is long; this was so before.
- tools/work/layers.mjs needs origin/u1-sailing-test fetched, or it throws.

Checked, apart from inferred:
- Checked: all of `dotnet test core` (the plain set, run once at the end on this tip, in the foreground): 996 passed, none failed, 20 minutes. Lint: no errors. modules.mjs, layers.mjs, doc-paths.mjs and
  cities.mjs pass.
- Checked: CityPlanTests and CityThemesTests with the long settings, with the bigger yards: 19 passed. That run was
  made after the yard size change, before the cities' recipes came in.
- Checked: I rendered the chalk and hulks sheets in Chromium and looked at them. The other seven I saw only as
  tables and test results.
- Inferred: that the shapes read as their trades to a player. The likeness numbers only say they differ in shape.
- Not done: no Unity. Nothing is drawn in play; the recipes are plans the Unity kit will draw.
