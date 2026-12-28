# The last city kinds (#1794, brief 510)

All pictures are the bench's. Nobody has seen any of this in Unity.

## The cliff city as a cliff (part A)

**[From a boat, 300 m and 100 m out, by day and at dusk](cliff-from-the-sea.jpg)**, [its sheet](cliff-sheet.jpg), [beside today's](cliff-pairs.jpg), [down over the rail of the highest gallery](cliff-over-the-rail.jpg).

| | before | now |
|---|---|---|
| the face | 0.92 up for 1 along, green | 1.75 up for 1 along, bare white rock, 74 to 94 m high |
| homes higher than 15 m | not measured | 97 in 100 |
| the homes span | 31 m of height | 77 m |
| galleries one over another before the landing | not measured | 5 |
| face between the lowest and highest gallery left as bare rock | not measured | 66 in 100 |
| homes | 197 of 198 | 190 of 198 |
| islands of 40 the game can use | 3 | 31 |

- **The ground first.** Behind a foot of some 24 m the rock goes up steeper than anything grows on. It is white with the birds and darker where water runs down. No turf is painted on it, neither on the ledges nor in the gullies.
- **Galleries lie by height, not by distance:** one every 13.5 m, each kept level round the face. No home stands lower than 13 m. On the foot are the landing, the market and the works.
- **Stairs** are cut slantwise from ledge to ledge, as long as their climb asks for. The old rule laid a lane straight up between two rows, which here would be a ladder.
- **What stopped the other islands:** nearly all had no shore broad enough for the yard's slip. The face steps back in a cove every 180 m now, with a beach before it. After that it was stairs too steep, and stairs that began in the middle of a street and left a step of a metre at its edge.
- **The islands still refused:** on most of them the yard finds a cove but no lane to it; on the others a deep valley cuts some galleries off, or leaves too few homes.

**The sharp pale wedges beside the pier** ([chalk and cliff, mended](no-more-wedges.jpg), below left the cliff city before) had three causes, all in the ground and not in the pier: ground of the landing's height left standing in front of its own wall; ground levelled for houses out over the beach before the landing, with no wall under it; and no wall at all where the ground before it lay near the water's height. All three are mended for every kind, and a test holds it for chalk, cliff and cone.

**Not right yet:**
- From more than 150 m a cut in the rock is drawn in one flat colour, as every city's walls are. On this city, which is mostly cuts, one sees it from the boat 100 m out, at the left and right of the picture. Drawing the painted wall farther would mend it; what that costs a frame can only be measured in Unity.
- By day at eleven the face lies in its own shade and the cut rock looks grey beside the slopes. It is the same white.
- Palms stand on the foot and a few on the top; the bird mountain's own planting puts them there.

## The towns round every city (part B)

**[Six towns at eye height](towns-at-eye-height.jpg)**, [their grey plans](towns-grey-plans.jpg), [the same six in the game's worlds, from above](towns-in-the-world.jpg).

A town is a small recipe laid over its city's own: `Resources/TownRecipes/<city>-<word>.json` says only what differs. It has two or three districts and 42 to 46 homes, narrower streets than its city, and a reason. The planner looks for that reason on the city's own island, no nearer than 90 m to a house of the city, lays a road from the city to it and on past it, and then does what it does for a city.

| Town | Of | Its reason | From the city's market, in its world | Homes |
|---|---|---|---|---|
| Withyford | chalk, world 1 | the road crosses a stream | 295 m | 44 asked |
| Whitepit | chalk, world 1 | a face of stone, cut into a white pit | 432 m | 44 asked |
| Blacksand | cone, world 1 | a second shore that takes boats | 530 m | 46 asked |
| Glassface | cone, world 1 | the same as Whitepit, in black glass, its market a flight of steps | 338 m | 42 asked |
| Crabwater | stilt, world 26 | a channel through the flats, its market round a pool | 269 m | 44 asked |
| Rootend | stilt, world 26 | the boards end and firm ground begins | 352 m | 42 asked |

- **Behind `-land-first`** they are there with their cities. Without the switch nothing is read or laid.
- **What one takes to make:** the planner lays one in half a second to a second; its sheet of twelve pictures takes 50 to 95 s. The six recipes were written together; 14 minutes later the first was a sheet worth showing, and all six were after 24, new rules for the quarry and the firm ground included.
- **The table of checks** is the cities' own, with the reason in place of the view from the sea: `node tools/cities/make-city.mjs chalk --town ford`. On the bench's islands all is ok but one line: in Crabwater 4 of 269 people stand inside a house. They cut a corner between two streets. It was not mended.
- **Two things the world showed and the bench did not:** the land grown behind a city buried Crabwater's channel and stood like a crater's rim round Glassface; it begins behind the farthest town now. And the chalk city's bank and ditch ran round its towns too; it is the city's alone again.
- **`TownPlans`, the old planner of towns, is asked by no part of the game,** only by the text tool `core/Islands city`. The villages one meets on a city's island today are laid by `HinterlandVillages`, and they stay.

**Not right yet:**
- **Withyford** finds room for 34 of its 44 homes on the bench's island.
- **Time:** the island of the chalk city takes 10.5 s the first time on this machine, the cone's 10.3 s. Two towns are in that, but how much of it is theirs was not measured.
- **Stilt, from far off:** land is drawn where sea will be, or the other way round, on 12 hectares; it was 5 before the land behind was moved.
- Only the chalk, cone and stilt cities have towns. The others need their recipes, two each.
