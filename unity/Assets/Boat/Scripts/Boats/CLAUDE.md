# Boats and sailing

Code in `Assets/Boat/Scripts/Boats/`. Boats are boat stats sailed by one
model (D4, `docs/adr/0004-boats-are-designs-sailed-by-one-model.md`) and made
of parts (D9, `docs/adr/0009-boats-are-made-of-parts.md`).

## The parts

- `BoatDesign`: a boat's stats. `HullShape`: its hull's shape.
- `Hull`: the water on the hull, slamming too. `Bilge`: the water in it.
- The sail, the oars and the rudder.
- `Boat` puts them together.
- `Motor`: the test's motor, on the motor canoe only.
- `Beam`, `Boat.Lash`: boats lashed into one craft with beams;
  `LashedAtStart` for the outrigger canoe (D9).
- `Anchor`: a stone on a 36 m line at the bow, worked by a hand on the line.
  It lies on the bed where the line reaches it, holds best with three depths
  of line out, and drags past what it holds.
- What a hand holds on a boat is a `Handle` (D7, `../Play/CLAUDE.md`).

## What `Boat` does

- **Tied up (B03):** its mooring rope at the bow ties it to a dock post
  (`Boat.MakeFast`), held at the bow as by a short anchor line that never
  drags.
- **Its crew's weight (B27):** 75 kg each, weighed where they stand, their
  middle 0.55 m over the deck as they kneel (`ICrew.Place`); the hull's own
  weight is its stats' less one crew member. `CrewStub` is a test's crew
  member. Loose things aboard are weighed where they lie (`Boat.Cargo`,
  `../Land/CLAUDE.md`).
- **The sail's cloth (`Boat.ShapeSail`), each frame:** it fills with the push
  on it, hangs slack in a calm, shivers when it flaps (not pulling). A square sail hangs from
  a yard across the mast with no boom and a sheet (the rope that sets the
  sail's angle) at each lower corner, and the yard is hauled up and let down.
  Another sail is fitted with `Boat.Fit` (`../Land/CLAUDE.md`).
- **Spares and stowing:** `Boat.Spare`, `HasSpare` (the raft starts with no
  spare spar, `../Land/CLAUDE.md`); `Boat.Stow` keeps the raft hidden until built.
- **Netcode** holds a body kinematic until spawned: anything measured from a
  boat's body at startup must allow for it (`Boat.SetUpBody`).

## The rudder seen (B36)

On the tiller's pivot, so it turns with `Rudder.angle` about the same stock
as the bar: the blade's trailing edge to the side the bow turns toward and the
bar the other way (`Boat.BuildRudder`, `RudderBlade`, `RudderEdge`,
`RudderBladeAngle`). Drawn only: no collider, no force.

- the raft and the dugout: a steering oar trailing over the stern;
- a planked boat: a blade hung on a stock at the sternpost;
- the motor canoe: none (its leg is its rudder).

## Checks

- `node tools/polar.mjs [Raft Canoe Longship] [--wind 0-4] [--sail 0.5] [--pair 2 | --outrigger] [--flat] [--seconds 60] [--woven]`
  (the sailing measurer, `PolarProbe`): sails each boat on autopilot at fixed
  angles off the wind and prints its boat speed table: speed, tilt, sideways
  drift, speed made good upwind and the most water shipped (its crew bails).
  `--wind` takes the wind by hand (until B22 the weather set it back at once,
  and every run sailed the weather's wind). The cheap check that a physics
  change didn't break the boats.
- `node tools/fast.mjs [wind 0-6, default 2] [degrees off the wind, default 0: into the waves] [seconds, default 60]`:
  the motor canoe at full throttle on autopilot in open water, 4 km from land:
  each ten seconds its speed, how long it has been clear of the water, its
  longest flight, its hardest landing and the water in it.
- `node tools/rudder.mjs [folder] [wind 0-6] [look down]` (about six minutes,
  Play mode): the scene's raft made each of the raft, the canoe and the
  longship, rowed ahead with the tiller hard to port, amidships and hard to
  starboard for 10 s each: the blade's angle as drawn, the bar's side, the yaw
  gained; then, from the helm's eyes looking aft and down, whether the blade is
  in the frustum, what a ray to its middle hits (the colliders, and the drawn
  hull: the colliders are convex, and the eyes are inside one), and how many
  of 49 points on the blade above the sea are seen. With a folder, a picture
  of each.
- Does a boat float on the drawn water: `tools/float.cs` (`sea-and-waves.md`).
- The boats' sounds (the sail flapping, the rope that raises the sail, the
  oars, the anchor): `../Sound/CLAUDE.md`.
