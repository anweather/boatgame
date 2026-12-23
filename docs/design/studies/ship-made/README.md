# The ship made as a home

The ship of the game (`docs/design/adr/0021`, #1655) drawn again as the place a crew lives in, beside the look she has now and
behind the switch `-ship-made`. Her plan and how she sails are untouched to the number (`ShipMadeTests` holds the sum of them
against the tree before this one). `plan.md`: what she is, room by room, her three ages, her five pieces on the slip, the rounds of
pictures and what was wrong in each, what is weak.

She is the **Greylag**: a wild goose at her bow with its neck stretched out under the pole, its wings folded back along her sides,
its tail fanned over her stern. The name is data and the crew's to change.

- **Code** (`unity/Assets/Boat/Scripts/Boats/`): `ShipMade.cs` (a dress of her, `ShipDress`, and her pieces), `ShipMadeHull.cs`,
  `ShipMadeRig.cs`, `ShipMadeDecks.cs`, `ShipMadeRooms.cs`, `ShipMadeThings.cs`, `ShipMadeSlip.cs`, and what they are built with,
  `ShipWright.cs`. Drawn in the game by `ShipLook.DrawMade`. The look's colours are in `Kit/CityLooks.cs`.
- **The pictures again:** `node tools/kit-bench/ship.mjs <folder>` (39 of them, two to four minutes), or with a part of a name
  (`... <folder> cabin last`). `node tools/kit-bench/ship.mjs list` names them.
- **Tests:** `dotnet test core/Tests.Boats --filter ShipMadeTests`.

## See first

`raft-low.jpg`, `last-night-deck.jpg`, `cabin-door-night.jpg`. Then `mark-noon.jpg`, `stern-dusk.jpg`, `galley-night.jpg`,
`slip-2-ribs.jpg`.

## Her triangles

| Dress | outside | inside |
|---|---|---|
| allowed | 60,000 | 40,000 |
| new, sails set / furled | 46,263 / 39,599 | 23,916 / 25,692 |
| lived in, sails set / furled | 53,757 / 46,085 | 33,506 / 35,282 |
| the last night, sails set / furled | 59,545 / 51,873 | 37,414 / 39,190 |

Furled is counted with the hammocks slung. Her oars (1,536) are counted outside.

## What a builder with Unity does next

1. **Compile it.** Nothing here has been compiled or seen in Unity: `node tools/make/compile.mjs`, then a build with `-ship-made`.
2. **The sails.** In the game the boat's own cloth is still what is set; the made sails (panels, patches, the mark) are only in the
   bench. Hand `Sail.shader` the mark and the panels' tones, or hang `ShipMadeRig.Set`'s cloth on the brace.
3. **Which ship she is.** `ShipLook.DrawMade` draws a lived-in ship with every keepsake. Give it the crew's own: her name, the cities
   she has called at (`CityKind.keepsake`), new or lived in, the last voyage; save them.
4. **The slip:** `ShipMade.Pieces` with `ShipDress.stage`, and `ShipMadeSlip.Laid`, at the shipyard for each piece paid (#1655).
5. **Light.** Each lamp is a glow in its recipe; the game lights only the five hooks it had. Sails the sun shines through, and the
   mirroring sea, are the bench's.
6. **Draw what is inside only from inside or through a door:** the piece named `rooms`, and what is `within` in the piece `hull`.
7. **The patches** (fire, holes) still lie on the old planks' places; look at them on the new ones.
8. Walk her. What stands in her has no colliders, as the old stores had none; the test keeps it out of her ways.

## For the user to decide

- **A goose, and the name Greylag?** Orange is her one rare colour (bill, mark, gangway posts, pennant), slate her castles.
- **The mark is on the fore course** and the mizzen topsail, not the main course: on the main it is hidden from ahead.
- **What each city gives** (`plan.md`).

## What in her plan I would change (nothing is changed)

- **The anchor's post stands in the middle of the cabin** (`AnchorPostForward`, 10.6 m): the crew's own room has the anchor line and
  its stone in the aisle. Move it to the fore deck above. It is not in these pictures; in the game it will be.
- **A staysail or two** from the fore mast to the pole: the pole over the bow carries nothing.
- **A way into the hold:** a real hatch where the grating is, so stores are fetched and the bilge is seen.
- **The canoe on her deck** (ADR 0034 says it rides there): there is no place for it between the masts that leaves both sides free.
- **The stairs to the castles** hide the cabin's and the stern room's doors from the side; a little further out they would frame them.
