# Clouds: "Weather 101: A Tutorial on Cloud Types" (NWS Albuquerque), with "Thunderstorm Life Cycle" (Aviation Weather)

- **Link:** https://youtu.be/FMagDRCpJ14, and https://youtu.be/RKzu-0JgKaI
- **Channels:** NWSAlbuquerque, a National Weather Service forecast office (9.8k followers); Aviation Weather, a
  pilots' weather channel (1.7k followers). No note had read either.
- **Numbers:** 2,080,498 views, 25,722 likes (1.2%), 5:05, 2013-10-27; and 58,588 views, 711 likes (1.2%), 2:50,
  2020-07-10.
- **Why these:** the last clouds note read how clouds are drawn (SimonDev's walk through Nubis and Frostbite); this
  run asks the other question the curator named: what shape the weather gives a cloud, and whether ours say what
  the weather is doing. Six searches ("Nubis volumetric cloudscapes Horizon talk", "storm clouds cumulonimbus
  rendering game", "Frostbite physically based sky clouds talk", "Red Dead Redemption 2 clouds sky rendering talk",
  "how cumulonimbus anvil forms meteorology", "procedural cloud types weather map shader"). The forecasters' tutorial
  is by far the most watched science video on the question, from people who read clouds for a living; both are short
  and on one question (what a cloud says about the weather), so they are read together. Left for later: Sebastian
  Lague's "Coding Adventure: Clouds" (4QOcCGI6xOU, 1.38M, 4.6% likes; the same ground as SimonDev's), Ghislain
  Girardot's 3.5-hour deep dive into volumetric clouds and systemic weather in Unreal (d6xu2BQK3Kg, 22k), and the
  SIGGRAPH 2015 Frostbite talk (ddfEnuXZijM, 9k).
- **Tags:** cloud-kinds, cloud-base, storm-towers, island-clouds

## What they teach

- **Four forms, by shape and height (0:31 to 0:46).** Cirro- (curl of hair, high), cumulo- (heap), strato- (layer),
  nimbo- (rain); the rest are hybrids of these: altocumulus, cirrocumulus, stratocumulus, nimbostratus, cumulonimbus.
- **Cirrus as the far sign (0:50 to 1:40).** Ice crystals 5 to 15 km up; an indirect sign, riding a strong jet,
  often a day or two ahead of a front.
- **Cumulus, and where its base sits (1:41 to 2:15).** Detached heaps, cotton or cauliflower, bases a few hundred to
  a few thousand feet up; higher in warm, dry air (New Mexico's bases stand higher than elsewhere).
- **Stratus and nimbostratus (2:20 to 3:25).** A featureless grey sheet at any height; the raining one hides
  everything above it.
- **Lenticulars (3:54 to 4:20).** Standing lens clouds on the lee of mountains where a stable layer lies over the
  crest.
- **A thunderstorm's three stages (Aviation Weather, 0:25 to 1:45).** Towering cumulus: a bubble of warm rising air,
  updrafts only, building. Mature: rain reaches the ground, its fall drags cold air down, updrafts and downdrafts
  together. Dissipating: downdrafts only, so the storm is no longer fed and its rain tails off. A big storm is often
  in several stages at once, one part building while another rains (1:50 to 2:20), and the wind at the ground blows
  toward a storm that is still building (the flag, 2:15). Lightning comes from the air's motion, not the rain, so it
  can come before any rain falls (2:25).

## Against ours

- **Ahead: clouds made from the weather.** Ours are the weather's own, not hand-placed: a type from fair heaps to
  storm decks and rain sheets read from the regional map, cirrus, a high veil, a grey veil and towers coming in that
  order ahead of a storm (`weather-and-storms.md`, "Warning signs in order"), heaps over islands before the sea
  breeze, afternoon towers over hot high islands (`AfternoonStorms`), lightning from a storm's towers before it comes
  overhead (`Storms.Flash`, "a great one's towers flash at 0.3 of it before it comes") as the second video says.
- **Ahead: the orographic cap.** `ForestCap` stands a cloud over the forest island's peak from damp air lifted over
  the ridge, streaming off downwind and raining on the weather side; the video's lens clouds are the same lifting in
  stable air.
- **Level: the four forms.** Cumulus, stratus decks, the altocumulus field at 5.2 km (`MidLayerAt`), cirrus and
  veils, the rain sheet (nimbostratus), and the storm's tower with its anvil (`sky-and-light.md`, "A storm's tower").
- **Behind: a storm's life can't be read from its shape.** Ours build in order (a building cell's heads up to about
  6 km from `towers`, then the darkness lifts the tower to its summit and lays the anvil on it), but they die by the
  same steps run backwards: after its time overhead the darkness fades (`StormRamp`), the summit falls back
  (`StormSummit` reads the darkness), the anvil goes with it (`Anvil` reads the same darkness through
  `NearStormTower`), then the heads go (`TowersStay`). Real towers rise with hard cauliflower tops while building and
  go soft, fibrous and sinking while dying, leaving the anvil adrift downwind; our billows are carved the same at
  every stage. On screen: a crew can't tell a storm coming from a storm going by looking, though D2 wants every
  danger to have a sign. The research notes have the stages
  (`docs/design/research_notes/Realistic sky and weather/maritime_weather.md`, lines 61 to 72); not built. Experiment #1140.
- **Behind: one cloud base everywhere.** `Sky.cloudBase` is `SkyFigures.DefaultCloudBase`, 1500 m, and nothing
  writes it; only a rain sheet's base comes down (`sheetBase`). Trade cumulus have their bases near 500 to 700 m
  (the same research notes, line 32), and the video says the base rises as the air dries. On screen: our fair
  clouds may stand too high and too far over a tropical sea, and the base says nothing about the air. Experiment
  #1141.
- **Behind, not filed: the gust front.** ADR 0011 names the gust front (and the shelf cloud on it) as a storm's
  warning sign, and the second video's flag blowing toward a building storm is its other half; neither the inflow
  nor the outflow is built. A weather question more than a cloud one; left for a weather run.
- **Not for us now: lenticulars.** Lens clouds need a stable layer over a high ridge and wind aloft; our forest cap
  already shows the lifting, and one more cloud kind over a few peaks is little for its cost.

## Experiments

- #1140: can a crew tell a building storm from a dying one by its shape alone (hard rising billows against a sinking,
  softening tower that leaves its anvil drifting on)? (M)
- #1141: should the heaped clouds' base sit lower in damp trade air (about 600 m) and higher in dry, where now it is
  1500 m everywhere? (S for the pair, M for the base from humidity)
