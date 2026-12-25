# The city on the giant's back: its materials

Describes: `giant.own` in `CityThemes.cs` (`CityMaterials`), the giant's entries in `City/CityLooks.cs` and their colours
in `Natures.cs` (`Tone`, `Good`, the stones), and `City/GiantKit.cs`. Colours are linear red, green, blue from 0 to 1.

## Its materials

| Material | Biome entry | Colour | Used for |
|---|---|---|---|
| weed meadow | plant, weed meadow (`Tone` 0.34, 0.43, 0.27) | grey-green | the walls and panels: woven weed, the hurdles of the goat pens, the cushion of a stool, the sign's board |
| back thicket | plant, back thicket (`Tone` 0.42, 0.36, 0.26) | dun brown | the frames: poles, stakes, crooks, legs, tripods, the rods of a basket chest |
| giant's scale | good, giant's scale (0.58, 0.63, 0.61) | pale grey-green, glinting | the roofs (a curved shell-shingle), the spout-guard over the well, the brow house's window, the lining of a fire basket |
| barnacle shore | stone, barnacle shore (0.60, 0.58, 0.52) | grey-white | the footings: pads under every post and frame, so nothing stands on bare hide |
| barnacle pearl | good, barnacle pearl (0.91, 0.89, 0.85) | near white | the lamps' shells and the sign hung over a shop |
| rope (the kit's own) | the building kit's rope | | the girths and every lashing |

The city's colour, which its towns take after: "grey hide and glinting scale".

## How it is worked

Proposed for the owner, from the code's descriptions:

- Weed is cut from the meadow and woven wet into panels and cord; it grows back.
- Thicket is cut for poles where it is thickest, never pulled up by the root (the root is in the hide).
- Scale is never taken from the giant: only shed scale, gathered from the flanks, dried on the curing racks, trimmed and
  drilled ("where shed scales are trimmed and drilled into armour for hulls", the kit's scale smith).
- Barnacle crust is broken off the shore into pads; a pad spreads a post's weight on the hide.

## What it lacks

Proposed: no stone but crust, no timber longer than a thicket pole, no clay, no sand for glass, no field for grain, no
iron. The city must buy long timber and iron (it has no shipyard), grain and fruit, oil when the pearl lamps need more
than its catch gives, and cloth heavier than weed. It sells scale and pearl to pay for them ([goods.md](goods.md)).
