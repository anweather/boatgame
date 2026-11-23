# Water and boats: the core mechanics

How the sea and the boats work, as built in the engine-free core
(`core/Sea/`, namespace `Sea`) with every number in `rules/sea.json` and
`rules/boats.json`. Unity will draw it and feed it input; the rules and the
maths live here so they're testable without the Editor, the way the 5e game
keeps its chemistry core (D1).

Three ideas hold it together:

1. **The sea is one function** of position, time, the wind's strength and
   direction (D3). The shader will draw the same sum the core samples.
2. **The hull's shape does the work.** Water pushes on every triangle of the
   hull mesh; buoyancy, stability, drag and leeway all come out of that. A boat
   is its shape, its weights, its foils and its sail, all data.
3. **Nothing is rolled** (D2). A boat swamps, capsizes, is holed or loses its
   mast when the sea asks more than it can take, and the numbers say when.

## The sea (`Waves.cs`)

A sum of **Gerstner waves** (water moving in circles, bunched under sharp
crests and spread in broad troughs). Each wind strength in `sea.json` lists
its waves:

| Field | Meaning |
|---|---|
| `length` | Crest to crest (m). Speed follows from deep-water dispersion, ω = √(g k) |
| `height` | Trough to crest (m) |
| `angle` | Off the way the wind blows (degrees) |
| `steepness` | 0 to 1, how sharp the crests are. The sum is kept under 1, so the surface never folds |
| `phase` | Fixed; left out, a golden-ratio spread. Never random |

The strengths are 0 calm, 1 light, 2 fresh, 3 strong, 4 gale, the same as the
paper prototypes. Today the biggest gale wave is 2.6 m; a gale sea stands up
to about 3.6 m above the mean. Each strength also has a `choppiness` (1 to
1.3) that crowds the crests together.

**Breaking crests.** Where the waves bunch the surface (its Jacobian, how much
an area of water is squeezed) under `breaking.jacobian` (0.65), the crest is
breaking: about 1% of a fresh sea, 3% of a strong one and 5% of a gale. The
shader draws foam from the same number, so **foam is the sign** of a crest that
can hurt you (D2). In a breaking crest the water near the top surges forward
at up to 0.6 of the crest's speed, and pours over any gunwale within 0.4 m of
it on the side the sea comes from (0.3 m³/s per metre at full breaking). That
surge and that water, not the swell, are what knock small open boats down.

Choppiness is kept low on purpose. At 2 to 3 it gave realistic whitecap cover,
but the surface boats float on was then far steeper than a real sea, and small
boats rolled 40° in a fresh breeze. The water's own velocity always follows
the real orbit (as big as the wave), whatever the choppiness does to the
shape.

**Height at a point.** Gerstner waves move the water sideways too, so the
water over (x, z) came from somewhere else. `Waves.Sample` works back to that
water in four fixed-point steps, then sums the heights. It also returns the
**water's own velocity** there (the orbits, fading with depth as e^(−k·depth)),
so waves push boats about and drift things. A current adds to it.

**On a shared clock.** Every machine computes the same sea from the network's
time; only boats' positions travel (D3).

Still to come: the near-field ripples (wakes, splashes; a small height-field
around the camera), a current field instead of one current, weather blending
between strengths, an FFT sea for the look.

## The hull model (`Hydro.cs`)

Per triangle, after Jacques Kerner ("Water interaction model for boats in
video games", 2015):

1. **Cut** each triangle at the water's surface (heights sampled at its
   corners), keeping the part under water.
2. **Hydrostatic pressure** on each submerged piece: ρ g d A, square to the
   face, applied at its **centre of pressure** (Σ pᵢ(D + dᵢ) / 4D for corner
   depths dᵢ, D their sum). Applying it at the centroid instead gets the
   righting moment wrong on big faces; that bug made the raft list 5°.
3. **Skin friction** along the face: ½ ρ C_f A |v_t| v_t, with the ITTC 1957
   line C_f = 0.075 / (log₁₀ Re − 2)².
4. **Pressure drag** on faces moving into the water, ρ A c v² cos^f θ, and
   **suction** on faces moving away (`hydro.pressure`, `hydro.suction`).
5. **Damping** square to each face, ρ A c v_n (`hydro.normalDamping`): it
   stands in for the waves a bobbing hull sends off, so boats settle instead
   of bouncing for ever. And **eddy damping** for the part of that motion that
   comes from rolling and pitching, ρ A c |v_r| v_r (`hydro.rollDamping`): the
   water shed off bilges and keels, which a round hull sliding through the
   water would otherwise never feel. Neither adds drag going ahead.
6. **Windage** on the faces above the water.

Plus one term the triangles can't give: **wave-making resistance**,
c W (Fr / 0.4)⁶ with Froude number Fr = v / √(g L) (`hydro.waveMaking`). It
climbs steeply near the **hull speed**, so a longer hull is faster, as in real
boats. Without it two paddlers drove the dugout at 4.8 m/s.

The water's velocity is sampled once per vertex and averaged per triangle,
since sampling per piece doubled the cost.

**A closed hull floats on its material when swamped.** The deck closes the
mesh, so a full hold adds its water's mass while the hull still displaces its
whole volume: a wooden boat full of water floats awash, as a real one does.
Heavy cargo or ballast can take it down.

### Hull shapes (`Hull.cs`)

A hull is lofted through 17 sections, each a superellipse from the keel up to
the gunwale:

| Field | Shape |
|---|---|
| `length`, `beam`, `depth` | Size (m) |
| `fullness` | The section: 1 a V, 2 round, higher boxier |
| `taper` | The plan: how the beam narrows to the ends; 2 an ellipse, higher fuller |
| `rocker` | How far the keel rises at the ends (a fraction of the depth) |
| `sheer` | How far the gunwale rises at the ends (m) |
| `hold` | The fraction of the volume that's open hold water can fill (0 for solid logs) |

A `box` piece (the raft) has its faces cut into a 0.5 m grid, because drag acts
per triangle. A boat can have several pieces: the outrigger is a main hull plus
a float.

## Foils (`Foils.cs`)

Keels, rudders, steering oars and leeboards are **foils**: thin-wing lift
2πα / (1 + 2/AR) up to the stall, a flat plate after it, and induced drag
C_L² / (π AR e). This is what lets a boat sail across and up the wind; the
triangle model alone can't make lift at a few degrees of leeway. A foil
counts only as far as it's under water. A foil with `steers` turns with the
rudder.

## The sail (`Foils.cs`, `Sail`)

The **apparent wind** (the true wind less the boat's own motion at the sail's
centre of effort), taken across the mast. Lift C_L = liftMax · sin 2α, drag
dragMin + dragSquare · sin²α, as a flat sail. The core trims the sail for the
best forward drive within its range (`closest` to `swing` off the centreline:
a square sail's yard braces only to 30° and squares to 90°; a lateen swings
from 0° to 85°). Its force acts at the centre of effort, high up, so it heels
the boat. Over its `strength` the rig breaks.

## Water in the hull (`Boat.cs`, Bilge)

- **Over the gunwale:** wherever the sea stands above it, a weir,
  Q = 1.7 b h^1.5.
- **Through holes:** Q = 0.6 A √(2 g h).
- **Bailing:** each bailer moves 1.5 L/s (`crew.bailRate`).
- **Swamped** at 98% of the hold.
- **It sloshes:** the water's weight sits at a point that slides toward the
  low side of the hold as a damped pendulum, so a boat taking water heels
  further and rolls slower.

## Crew (`Controls`, `rules/boats.json` crew)

Crew are weights in their **seats**. They paddle (110 N each, from the seats
after the helm's, on their seat's side; a lone paddler on the centreline
sculls over the bow), bail, and **lean** out to windward (0.4 m each). The
scenarios' sail hand eases the sail past 15° of heel and leans the crew out:
without that, every boat was knocked flat.

## The sea anchor

A **drogue** (`drogue` on a boat: area, drag, where its line is made fast) is a
drag cone streamed from the bow. It hangs 2 m down where the orbits are small,
so as the wind drives the boat back the line holds the bow into the sea. It's
a crew control (`Controls.Drogue`) and a thing to make. Oars alone can't hold
a longship's bow up to a gale; with the drogue out it rides steady.

## The seabed

Hull vertices below the seabed are pushed back with a spring and damper, with
friction. A vertex that hits faster than the boat's `impactSpeed` makes a
**hole** (its area grows with the speed, to 3 times `holeArea`). More holes
than `hull` and the boat breaks up.

## The boats (`rules/boats.json`)

| Boat | Shape | What the model makes of it |
|---|---|---|
| Log raft | 4 × 2.4 m solid box, square sail, steering oar | Steadiest; can't sail upwind; crawls under paddle; never swamps; shrugs off reefs |
| Coracle | 1.6 m round bowl | Spins; one paddler sculls it; no sail |
| Dugout canoe | 5 m, round, small lateen | Quick to paddle; tippy under sail |
| Outrigger | 6 m V hull and a float 2.2 m to port, lateen | Best upwind; fast |
| Longship | 14 m clinker hull, keel, 70 m² square sail, side rudder, 1 t ballast | Weak to windward, fast off the wind, rides out weather |

The numbers come from `core/Sea.Runner`; see "Measured" below.

## Running it

```sh
dotnet test core                          # the tests (core/Sea.Tests)
dotnet run --project core/Sea.Runner -- all            # every scenario for every boat
dotnet run --project core/Sea.Runner -- sail longship  # one scenario, one boat
```

Scenarios: `settle` (where it floats), `roll` (tipped 15° in a calm),
`paddle` (the whole crew paddling ahead), `sail` (heading 45° to 180° off a
fresh wind, with a sail hand easing the sail past 15° of heel), `windward`
(its best gain to windward), `weather` (a fresh, strong and gale sea with the
sail down for three minutes: beam on with all but the helm bailing, and head
to sea with the sea anchor out, half paddling and half bailing), `grounding`
(paddled onto a reef 0.3 m down, then left to fill).

Set `SEA_RULES` to another rules folder to try changed numbers without
touching `rules/`.

## Measured

Everything below is from `core/Sea.Runner -- all` with today's rules (2026-11-14).

**Afloat and steady (calm):**

| Boat | Mass with crew | Freeboard | Roll period | Paddled (whole crew) |
|---|---|---|---|---|
| Log raft | 1,690 kg | 0.18 m | 1.1 s | 0.4 m/s |
| Coracle | 105 kg | 0.28 m | 0.5 s | 1.8 m/s |
| Dugout canoe | 360 kg | 0.28 m | 2.4 s | 3.0 m/s |
| Outrigger | 520 kg | 0.23 m | (damped out) | 2.9 m/s |
| Longship | 4,880 kg | 0.88 m | 3.9 s | 2.4 m/s (5 rowers) |

Every boat displaces its own mass within 1% and rights itself from 15°.

**Under sail (fresh wind, 8 m/s), best gain to windward:**

| Boat | Best upwind gain | At | Fastest seen |
|---|---|---|---|
| Log raft | −0.13 m/s (loses ground) | any | 1.2 m/s running |
| Coracle | −0.13 m/s (no sail: drifts) | any | |
| Dugout canoe | 0.47 m/s | 45° | 3.3 m/s running |
| Outrigger | 1.13 m/s | 45° | 3.6 m/s reaching |
| Longship | 0.44 m/s | 60° | 5.0 m/s broad reach |

**Three minutes in a sea, sail down** (✓ rides it out, ✗ swamped or capsized,
with when):

| Boat | Fresh, beam on | Strong, beam on | Strong, head to sea | Gale, beam on | Gale, head to sea |
|---|---|---|---|---|---|
| Log raft | ✓ | ✓ | ✓ | ✓ (heels 28°, can't swamp) | ✓ |
| Coracle | ✓ | ✗ 66 s | ✓ | ✗ 18 s | ✓ |
| Dugout canoe | ✓ | ✗ 140 s | ✗ 61 s | ✗ 58 s | ✗ 19 s |
| Outrigger | ✓ | ✓ (hold 30% full) | ✓ | ✗ 99 s | ✗ 17 s |
| Longship | ✓ | ✓ | ✓ | ✓ (heels 46°) | ✓ (heels 38°, sea anchor out) |

**Onto a reef 0.3 m down, paddled:** the raft (0.18 m draft), coracle and
dugout pass over it. The outrigger is holed and full before it stops. The
longship (keel 1.35 m down) is holed in 8 places and, unbailed, is full 105 s
later.

So the boat cards' story comes out of the physics. The raft is safe and slow
and can't go upwind. The small boats are quick but a strong sea finishes them.
The outrigger is the best sailer but fragile in a gale. The longship rides
out a gale, is weak to windward, and its deep keel finds reefs. And seamanship
matters: bow to the sea saves the coracle in a gale and steadies the longship.

**Open questions from these numbers** (for tuning, not bugs yet):

- The longship heels 35 to 46° lying beam on. That's a lot for its size; roll
  damping may still be light.
- The coracle survives a gale held bow-on, which may be too kind.
- The dugout sails to windward about as well as the longship, without a keel.
  Its slim hull resists leeway; maybe right, maybe the hull's sideways drag is
  too high.
- One run of 120 s costs about 7 s for one boat on one core (0.6 ms per step).
  Fine for a game, but the tests take about 3 minutes.

## Still to build

- Slamming (the hull hitting a wave face), for the feel and for damage.
- Near-field ripples: bow waves, wakes, splashes.
- The rig's and the outrigger lashings' stress as signals (creaks) before
  they fail.
- Water spilling back out over a low gunwale when heeled.
- Planing hulls (Fr past about 0.5) if a fast boat wants it.
- A Unity view and input, then two players on one deck (U1 in
  `docs/PROTOTYPES.md`).
