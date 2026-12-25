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
- **The pictures again:** `node tools/kit-bench/scenes.mjs docs/design/studies/ship-made/views.json <folder>` (39 of them), or with parts of names
  (`--only cabin,last`); that file names them.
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

## In the game (feature/ship-in-play)

Drawn by the game itself behind `-ship-made`, off. The C# compiles against Unity 6000.3.27's own assemblies; nobody has seen it in Unity.
How it works is in `unity/Assets/Boat/Scripts/Boats/CLAUDE.md`, "The ship made as a home". Four pictures of her as the game would show
her, drawn by the bench from the game's own numbers: `in-play-way.jpg`, `in-play-fifty.jpg` (her lighter shape), `in-play-fore-deck.jpg`,
`in-play-stern-night.jpg`. In them the cloth has no weave and lets no sun through: the game's shader does that.

- **Her anchor** is worked at the windlass on the fore deck; the stone hangs from the port cathead. The cabin's aisle is clear. Where the
  line pulls at her has not moved, so she lies to it as before.
- **Two faults of the drawing mended:** daylight through the seams of her castles' bulwarks, and her shipped oars lying through the hands'
  sea chests.

What a builder with Unity looks at, in order, is in the last commit of that branch.

## For the user to decide

- **A goose, and the name Greylag?** Orange is her one rare colour (bill, mark, gangway posts, pennant), slate her castles.
- **The mark is on the fore course** and the mizzen topsail, not the main course: on the main it is hidden from ahead.
- **What each city gives** (`plan.md`).

## What in her plan I would change (nothing is changed)

- **A staysail or two** from the fore mast to the pole: the pole over the bow carries nothing.
- **A way into the hold:** a real hatch where the grating is, so stores are fetched and the bilge is seen.
- **The canoe on her deck** (ADR 0034 says it rides there): there is no place for it between the masts that leaves both sides free.
- **The stairs to the castles** hide the cabin's and the stern room's doors from the side; a little further out they would frame them.
