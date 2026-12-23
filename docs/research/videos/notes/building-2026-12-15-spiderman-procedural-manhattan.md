# Procedurally Crafting Manhattan for Marvel's Spider-Man

- **Link:** https://youtu.be/4aw9uyj9MAE
- **Channel:** GDC Festival of Gaming (555k followers), the conference's own upload of the GDC 2019 talk by David
  Santiago, principal technical artist at Insomniac Games.
- **Numbers:** 89,300 views, 1,708 likes (1.9% of views, high for a GDC talk), 93 comments, 67 min, 2019-04-15.
- **Why picked:** the second `building` note; the curator asked for a different channel and question from the first
  (Townscaper's tile solver), naming how studios build a city from modular kits and hide repetition, or vernacular
  building. Searches on Spider-Man's Manhattan, modular kits and repetition, vernacular island stone houses, Hebridean
  blackhouses, Faroese turf houses and shape grammars turned up this talk, its sister talks ("It's Still Just Level
  Design", 49k; the technical postmortem, 191k), Houdini's building generator (45k) and several vernacular
  documentaries. The vernacular ones with views (Scottish blackhouses 292k, Faroese houses 110k) come from new faceless
  channels with few likes for their views (0.6% to 0.9%) and no named maker, and the one well made (Batanes' stone
  houses, GMA News) is in Filipino with machine English captions; none passes "someone who knows the field". This is
  the studio's own account of laying a whole city from rules and kits, the first note kept it for a later run, and it
  answers a question the first left open: how rules and hand work live together at the scale of thousands of
  buildings. GDC's channel has been read before (other themes), but not on building.
- **Tags:** houses, village-signs, village-variety

## What it teaches

- **The streets are the bones; everything hangs off them (9:20 to 10:00, 27:00 to 30:20).** Roads and alleys are
  curves in the editor, and the ground (streets, kerbs, sidewalks, the sea wall) is made from them; designers drew only
  the avenues, and the rules chose every other street's width, one-way direction and lanes ("70% one-way, 70% of those
  one lane and one parking"). A painted colour map set the range of building sizes in each district. When separate
  buildings fill a block, the gaps between them are made into alley curves automatically, so the ground, props, light
  and traffic can use them.
- **Grey blocks dressed from kits (12:40 to 13:20, 53:50 to 55:00).** A building is a stack of boxes, cylinders and
  floor outlines; the system lays the pieces of an assigned building kit ("architectural set") over its faces, tiles a
  roof from pieces or makes one when it can't, adds rooftop things (vents, water towers) and writes the climbing
  marks (ledges, wall-crawl paths) itself. It knew a kit only by its pieces' sizes. An artist reshapes a building by
  its outline and picks another set, and the building is dressed again in a minute; 8,300 buildings stand in 3,250
  block prefabs.
- **Things placed by what they depend on (14:30 to 18:30, 39:10 to 40:10).** Pedestrians, parked cars and traffic
  follow paths made from the streets (corner to corner, crossings timed to the lights); a hand-drawn path through a
  plaza joins the network just by crossing a made one. Street things are placed in groups by their dependencies: a
  traffic light needs only the road's direction and the kerb's corner, so it is placed as soon as those are fixed;
  a mailbox also avoids alleys, bus stops and crossings, so it is placed in a later group. A change then reruns only
  what depends on it.
- **Play placed by measured rules (22:50 to 24:00).** A jetpack crime needs a roof with 64 m² of fighting space within
  40 m of two other such roofs, no more than 20 m up or down from it, with a clear way between them and down to the
  street; the system finds every such place in the city as it stands and fills each district to its density.
- **Place them all, flag the doubtful (40:10 to 41:00, 47:40 to 49:20).** Rules that try to be perfect find too few
  places, and then someone must remember to add the missing ones by hand. Better to place every planned thing with
  loose rules, mark the ones the system is unsure of, and fix or nudge automatically only when certain (a spawn point
  inside a building with no inside is deleted; one that could stand outside is moved; the rest are switched off until
  a person looks).
- **The world's state laid over it (42:00 to 42:50).** Late in the project, overlay zones set the city's state by time
  of day, weather and act: shops open by day and shut at night, other people out, the third act's litter, all over the
  same made city.
- **Far: an impostor for every building (20:40 to 22:00).** Each block prefab is simplified, its textures projected
  into an atlas, and regenerated whenever the ground, the buildings or the lighting change; at most twelve tiles are
  ever loaded near.
- **The lesson (43:30 to 47:00).** Lock what is upstream (the street curves) as early as possible; split the rules into
  small modules by dependency; tag what the system made so it can be remade without losing a person's work; the
  80% target was met, and the time saved went into more hand polish.

## Against ours

Ours: the building kit (`unity/Assets/Boat/Scripts/Kit/`, `unity/docs/building-kit.md`), the cities' recipes
(`Scripts/IslandMaker/City/KitBuildings.cs` and each city's kit), the settlements' plan
(`Scripts/IslandMaker/City/Grounds/SettlementPlan.cs`), the yard plan (`Scripts/IslandMaker/City/Things/YardPlan.cs`),
the test grounds' villages (`Scripts/IslandMaker/City/Villages/`), and D56's plan
(`docs/design/studies/settlements-in-the-world/README.md`).

- **Ahead (nothing hand-edited to lose):** Insomniac's hardest problem was hand work on top of made content being lost
  when a street moved. Ours has no such layer: a hand-placed village is data in code (`CoastalVillageData`), every made
  thing (pads, worn ways, yard things, rooms and furniture) is remade from the plan and the seed every time (D2), so a
  change to a way reruns everything below it with nothing to protect.
- **Ahead (far shapes lit live):** baked impostors suit Manhattan's fixed lighting; ours has a day and night, storms
  and fire, so a village's far levels are real meshes in the kit's looks (whole, bare thatch, plain blocks to 520 m,
  skyline shapes to 1.6 km; the cities' skyline from 12 km, D53), lit by the sky as it is.
- **Level (things placed by what they depend on):** the yard plan places each household's things by its trade and the
  house's sides (the bench on the sunny side, the woodpile in the lee, the net heap by a fisher's door) and slides each
  until it keeps off every way, door, bound and other thing; the field village lays worn paths from each door to its
  plot's gate before its clutter; furnishing reads the walled room. Ordered by dependency like Insomniac's groups.
- **Level (a building as a shape plus a dressing):** a `SettlementBuilding` is a footprint, floor, eaves and rise with
  its wall look, roof, lean-to, chimney and household; a city's type is sized to any plot (`KitBuildings.Make`), and a
  street's houses take its 48 variants no two alike.
- **Level (validate, don't trust):** `KitRoomPlan.Faults` reads a furnished room back, the furniture audit finds any
  piece outside its plot, `KitFurnished` says what was left out; a yard thing too steep is not laid. Insomniac's "place
  them all and flag the doubtful" is a nuance we could take when the village maker (#1120) comes: report what it could
  not place rather than drop it.
- **Level (state by the clock):** doors open, shut or locked by the clock (`CityDoors`) and hearths lit by it.
- **Behind (a village's state by the weather):** Insomniac changes what is out in the same city by weather and act. Our
  villages look the same whatever weather is coming, though every danger must have a warning sign (D2) and a storm's
  signs are all in the sky today. A village that readies for a storm (boats hauled up and turned over, washing in, nets
  carried in, doors shut) would be a sign seen from the water, made by people who know the weather. On screen: a crew
  coming in to a village reads the storm from its shore. Experiment #1153.
- **Behind (one village laid many times):** the user accepted one hand-made village on several islands, turned,
  mirrored and peopled by the seed (2026-12-10, `docs/work/RULINGS.md`). Insomniac's answer to repetition is to keep
  the shape and change the dressing: a building's architectural set is swapped and it is dressed again. Our plan's
  buildings already carry their dressing apart from their shape, but nothing redraws it for a second island, so the
  fjord village on two islands would be the same houses in the same states with the same washing. On screen: a second
  village that does not read as the first one turned round. Experiment #1154.
- **Not for us (play placed by measured rules, now):** finding every roof that fits a jetpack fight is how a city
  fills thousands of encounters; our settlements are small, their play is walking in, sleeping, trading, and the
  village maker (#1120) already carries reachability inside its rules. Worth keeping for the cities' quarters (D56
  step 10).
- **Not for us (streets' lanes and traffic):** one-way streets, lane templates, traffic lights and parked cars belong to
  a modern city; our cities' streets come from the ground, and their traffic is people on foot.

## Experiments

- #1153: would a village readying for a storm (boats hauled up and turned over, washing in, nets carried in, doors
  shut) tell a crew on the water a storm is coming, and from how far?
- #1154: would a hand-made village laid again on a second island, turned, mirrored and each building re-dressed from
  that island's seed, be taken for a different village by a player who has seen the first?
