# D13. Islands come from the seed, far apart (2026-11-14)

**Status:** Superseded by D26 (what an island is: a recipe and a biome, not one of four kinds) and D33 (where the islands
lie: seascapes, not one to a square). Its world's size and wrap ("As built", W02) stand, and the game lays these squares
until the made islands are turned on (D56)

- **Decision:** the world's seed fixes which islands there are, where, and
  the shape of each (D2): the same sea every time, to be learned and
  charted. There are a lot of them, and they are **far apart**: no island
  is ever seen from another, so each has to be found (by its warning signs, a song's
  verses, a chart), not spotted.
  - **The map:** the sea is cut into squares 6 km on a side. About three in
    five hold one island, within a kilometre of the square's middle, so no
    two islands' middles are nearer than 4 km and there is always at least
    2.5 km of open sea between their grounds (tested). The haze hides
    anything past about 2 km.
  - **Kinds** (each reads differently from the sea, and asks something
    different of a crew):

    | Kind | What it is | From the sea | For a crew |
    |---|---|---|---|
    | High island | Hills along a ridge, beaches, usually a reef round a lagoon | A green hill over palms | Water, wood, a harbour inside the reef: find the gap |
    | Atoll | A ring of reef round a deep lagoon, low sandy islets on parts of it | A line of palms and breakers, nothing behind | Shelter in the lagoon; one or two ways in |
    | Cay | A low bank of sand on a wide shallow flat | A few palms on the horizon, pale water far out | Shoal water a long way off: a canoe's landing |
    | Islet | A steep rock out of deep water | A crag, white water at its foot | No landing; rocks off it; a seamark |

  - **Nothing is a circle:** every shore, reef and hill is bent by the
    island's own noise, and an island may be long, lying any way.
- **Why:** the user wants "a lot of islands, but very far apart so you can't
  just see them in the distance", and the first test island's reef was a
  perfect circle that showed through the water. An exploring game needs the
  sea between islands to be a real crossing (D8: the song leads to the
  island; docs/design/IDEAS.md, "Read the sea").
- **Built as the view comes near, never stopping the game:** an island's
  ground, palms and collider are worked out on other threads and handed to
  the scene when ready; it is dropped when the view has gone. Far off it is
  drawn coarsely (the user: "LoD could help here too").
- **As built (`IslandPlan`, `Islands`, `Land.shader`, `Look/PalmShape`):** the
  numbers are first guesses, judged on screenshots of one island of each
  kind.
  - **The plan (`IslandPlan`)** is one island as numbers, and answers "how
    high is the ground here" as plain arithmetic (so it runs on any thread
    and in tests). Kinds by share: high 40%, atoll 22%, cay 22%, islet 16%.
    A high island is 70 to 190 m in radius with 2 to 5 hills up to about
    60 m; an atoll's reef 150 to 270 m; a cay 24 to 60 m; an islet 22 to
    64 m and about as high. The start's square always holds the **home
    island**: a high island 300 m ahead of the start, its gap toward it.
  - **The ground:** a grid of heights at 2 to 4 m, coloured by height and
    slope (sand, wet sand, grass in more than one green, scrub, rock, coral)
    by its own shader, with a copy at a quarter of the fineness for far off.
    The reef has a deep gap and up to three shallow breaks; the lagoon has
    coral heads; rocks lie off the shore.
  - **Palms:** up to 240, in groves behind the beaches and thinning up the
    slopes; each drawn in full within 140 m and simply beyond.
  - **Coming and going (`Islands`):** built when its ground is within 3.2 km
    of the view, dropped past 4.6 km. Building took about 2.5 s in the
    Editor, on other threads. The nearest island's depths go to the sea's
    shader (pale water, white water on the reef).
  - **A cloud standing over land** (2026-11-15; `Sky.LandClouds`, and
    `Density` in `SkyCommon.hlsl`): by day a tower of cloud builds over each
    of the four high or wide islands nearest the view (none over a small one
    since 2026-12-25), from mid-morning, gone after dusk,
    the bigger the island the bigger the cloud. It stands still while the
    other clouds drift, and stands taller than they do: seen from 5 km, past
    the haze. (The islands go to the cloud shader by themselves: the clouds
    read the weather's picture pushed about by kilometres, which would have
    stood the cloud off its island.)
  - **Hitting the ground** (2026-11-15; `Boat.Touch`): a hull that loses
    half its speed to the ground has struck. On coral or rock it is holed,
    the harder the worse (`Bilge.holed`, litres a second), and leaks until
    it is mended; sand only stops it. The readout says "aground" and what
    was struck. The home island's reef is never less than 0.2 m under: a
    canoe floats over it, a longship would not.
  - **A living reef** (2026-11-15; `Life/Reef`, `Look/ReefShape`,
    `Reef.shader`): coral grows on the reef (branching, boulders of brain
    coral, tables, sea fans) and in heads scattered over the lagoon's sand
    where it is deep enough for big ones; sea grass in beds on the sand,
    weed and boulders on the rocks. What grows where is the island's seed's
    (by what the plan says the bed is there). Built a patch of 28 m at a
    time as the view comes within 70 m, one mesh a patch; grass and fans
    sway. Seen from under water and, through it, from a boat. Each thing
    stands on the bed as drawn, and coral on a boulder sunk in it.
  - **Tunnels under the reef** (2026-11-15; `IslandPlan.Tunnels`,
    `Reef.Roof`): one to three where there is a reef, ways through for a
    swimmer from the lagoon to the open sea. The plan cuts a channel through
    the reef down to the floor; the reef's own rock is laid over it as a
    roof, so from above the reef is whole. About 6 m wide and 2 m high.
    They are slots more than caves: the ground is a height map, and a real
    cave needs ground that isn't.
  - **The world's size and edges** (W02, 2026-11-19; `World`): the map is 40
    squares around (240 km) east to west and wraps: a square past the seam is
    the square 40 along, the same island moved by 240 km, so sailing on east
    brings you back from the west. The seam is a squares' edge 117 km east of
    the home island's square (123 km west), so home is near the middle. North
    to south it is 20 squares (120 km, from 63 km south of home to 57 km north
    of it), the ice wall (W03) and the sand coast (W04) at its edges, not built
    yet. About 480 squares, so about 300 islands.
- **Not yet:** mending a holed hull (the test's Backspace puts a boat back
  whole); surf that throws a boat onto the reef; the other warning signs of an
  island a crew can't see (floating weed, the green of a lagoon on a
  cloud's base, the song: docs/design/IDEAS.md); bushes, rocks
  and paths on land; surf on the beaches; palms that sway and can be walked
  into; a village; islands in groups; the cost on the GPU and in a build.
  The squares make islands evenly scattered: real seas have chains and
  empty quarters.
- **Reopen if:** 6 km is too far to cross on the boats there are (a raft
  makes under 2 knots: over an hour and a half), or too near to feel like a
  voyage; finding an island turns out to be luck, not reading; two islands
  near each other would make a better sea than one in each square.
