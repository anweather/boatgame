# The hulk landing: the landing quarter of the city of lashed hulks

The quarter a sailor arrives in, made fresh on one hand-shaped piece of sheltered water: the basin between two outer hulls where
a boat ties up, Hawser Street between the sides of old ships, the rows of bows and sterns that cross it, the poor on the mud bank,
the smoky hulls beyond them, and the flagship in the middle with the market on her deck. 39 buildings, 9 stalls, 17 boats, 10 planks
from deck to deck. No seed: every choice is written in `HulkLanding.cs` or is a fixed hash of a place.

`plan.png`: the plan from above, north up, the open sea to the south. Broadside houses dark brown, high sterns purple, half hulls
grey-green, lofts blue, the cut hulls rust, the flagship red; a white dot at each door. Hawser Street cream, the quay and finger sand,
the rows pale grey, the Ring pink, the Squeeze orange, Pump Lane green, the children's rafts bright green, the fire plank red, the gangway bright orange, the ways over
the decks yellow; pale dots are boats.

## The pictures

At a person's eye height, 1600 wide, drawn by the kit bench with no Unity, each `-noon` and `-low`: `from-the-sea` (300 m out),
`landing`, `market`, `hawser-street`, `figurehead-row`, `squeeze` (the narrowest lane), `family` (where a family lives),
`pump-lane` (the poor), `flagship` (the first whole sight of her), `from-the-lookout` (the highest place one can walk to). `-dusk` for
the sea, the landing, the market, Hawser Street and the Squeeze; `flagship-stern`, `swing-raft`, `pool-raft` and `inn-tables` low and at dusk; `north-raft`,
`rain-sail` and `upwind-walk` low. The rooms are in `insides/` (`insides.md`), the maps in `town/` (`town.md`). **`hawser-street-crest` and `hawser-street-trough` are
one place with the whole city on a crest and in a trough.** **Look first at `landing-low.jpg` and `hawser-street-low.jpg`.**

## The five

- **Paths, in order.** The finger, where boats tie up, and **the quay** (6.8 m wide). **Hawser Street** (4.7 m, the only way with red lamp
  posts) in two lengths with a side-step at **the Crossing**, so the flagship is hidden, then shown. **The Ring** (3.7 m) round her.
  The rows across: **Figurehead Row** (4.4 m, bows on one side, sterns on the other), **Sternlight Row** and **High Stern Row**, their west
  ends joined by **the Upwind Walk** (2.1 m) past the wreck. Lanes: **the
  Squeeze** (1.8 m, between two ships' sides) and **Pump Lane** (2.3 m, low on the water along the bank). Over them all **the High
  Planks**, from deck to deck and on to the flagship. **The gangway** climbs her side to the market.
- **Edges.** The outer line of bows with the open water beyond; the moat of dark water round the flagship; the step down to the mud
  bank; the one thin plank to the fire float, made to be cut loose.
- **Districts.** The landing basin. The middle ranks, tarred and close. The high sterns of the rich in the west, upwind. The half-sunk
  poor in the east, downwind, low, under patched sails. The smoky hulls past them. The flagship.
- **Nodes.** The quay's head; the Crossing; **the Forefoot**, the raft under the flagship's bow where the street meets the Ring; the market deck.
- **Landmarks.** The flagship's patched **mark sail** with the knotted hawser, seen from 300 m out and again over the street; her figurehead,
  a red lady holding a lantern, at the end of Hawser Street; the sheer legs over the wreck in the west; the smokehouse tower in the east.

## Why each way is there

Hawser Street joins the boats, the market and the great cabin. The rows serve the doors in the sterns and carry goods to the lofts. The
Squeeze is the way of those who live on it, and the short way from the quay to the rich row. Pump Lane takes the poor to the boats without the
market, and the tar and smoke to the quay without the streets. The fire plank reaches the two hulls that burn. The hatch joint and the
walk planks join Pump Lane to the Ring. The pickers' plank leads to the wreck being broken. The causeway goes to the island for water and firewood.
The High Planks are how neighbours visit, and how a child gets to the market.

## The ground

`HulkLandingGround`: a 600 m square, a crescent bay open to the south, its island low, green and empty behind; about 7 m of water where the flagship
lies, and a bank of grey mud along the east, where a hull that no longer floats settles with her deck dry. Nothing is dug. Every hull rides at her
own height and heel: the half-sunk lean most, the flagship hardly at all.

## What checks it

`core/Tests.Islandmaker/HulkLandingTests.cs` (21 tests; the rooms' and the town's in `insides.md` and `town.md`): no hull lies on another or in a street; each has water enough, and the half-sunk lie on
the bank; every door, every deck and the market is walked to from the finger; hulls differ in height and heel; the brows and deck planks
reach on a crest and in a trough; nothing is left lying in a walk or on a brow; every kind is entered by a real door into a clear room; a hull's
skin faces out and is cut at her door; the same twice; triangles counted.

## Rounds

1. **First sight.** It read as ships at once, but: patches drew as stripes; a wall crossed the great cabin's door; from the sea the
   masts were few and short; the trees on the island stood higher than the city.
2. **Outline and water.** Taller masts of many heights; the mark sail; dark water in the cracks; oars, patches, nets and shutters on
   the bare sides; a family's yard.
3. **Life.** Finer shadows; goods on the stalls, bunting, heaps of net; ladders to the high sterns' decks.
4. **Mending.** Sails as patchwork; doors that open; the half-sunk set down on the bank, nearer their lane; the crest and the trough; dusk.
5. **From above.** The boards of the rows were found laid the wrong way with gaps, seen only from the lookout, and put right; the flagship's
   stern windows lit and her name carved; washing and pots on the poor hulls. The whole set taken again.
6. **The insides** (the curator's note). Seen from within for the first time: bare, alike, full of slits. A tight shell and painted lining, stairs
   to every upper room, 33 homes each furnished by who lives there, and then too dim and too red, so the lamps were set again.
7. **As a town** (the same note). The sums showed no water, nothing for children, three rows ending at nothing and dark lanes. Rain sails, three rafts, the
   Upwind Walk, the inn's tables, the watch bell, 23 more lamps. The whole set taken again.

## What is weak

- **No smoke.** The guide's first sign of the city is smoke downwind; the bench cannot draw it, so the tower stands cold.
- **The water is a stand-in** and mirrors no hull or lantern: dark, close water is half of this place, and only the game can show it.
- Sides are flat colour close to: planks show as bands, with no grain or tar.
- The middle ranks are much alike in size; a really small and a really big hull among them would help.
- Pump Lane is more open than a poor lane should be: water lies between the half hulls.
- The doors up on deck are drawn shut; the rooms' own weak points are in `insides.md`.
- It stands still: crest and trough are two poses, not a motion.
- Nothing has been compiled or walked in Unity.
