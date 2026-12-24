# Light: "Low Complexity, High Fidelity: The Rendering of INSIDE" (Playdead): how a dark game is lit

- **Link:** https://youtu.be/RdN06E6Xn9E (read in the studio's own slides, whose notes hold nearly every word of the talk:
  `rendering_inside_gdc2016.pdf` in https://github.com/playdeadgames/publications/tree/master/INSIDE)
- **Channel:** GDC (555,000 followers), its recording from GDC Europe 2016. The speakers, Mikkel Gjøl and Mikkel Svendsen,
  drew INSIDE at Playdead. GDC's channel was read before; no note had read Playdead
- **Numbers:** 198,222 views, 4,790 likes (2.4%), 114 comments; 1:05:34; uploaded 2016-12-21
- **Why this one:** ten themes had six notes. Light is the first of those in the table, and next after the last run's
  weather. Its six read the picture's tone, contact shade, a film's night, light under cloud, the glow and light in
  shade: all the open air. None asked how a dark place is lit, and this night's city in a cave says "the light is the
  whole art here". INSIDE is a game of darkness and dread, made in Unity, told by those who drew it, and 198,000 is very
  high for a talk on drawing. Searches: eyes getting used to the dark (tiny channels); why light needs darkness; lighting
  horror games; photographing caves (little); mirages at sea; caves lit in engines (how-tos); lighthouse lenses; INSIDE;
  light that guides a player (nothing on it)
- **How it was read:** YouTube refuses captions to this address, as on the last runs. The words are the slides' notes
  (the numbers in brackets are slides), and **the times are the video's own chapters**, not the sentence's
- **Read beside it, named where used:** Gjøl's "Banding in Games: A Noisy Rant"
  (https://loopit.dk/banding_in_games.pdf)
- **New tags,** both in the light's area: `lamplight`, for the light of lamps and torches and what it leaves dark, and
  `smooth-shades`, for whether a slow change of light is drawn without steps. Nothing named either
- **Tags:** lamplight, smooth-shades, ambient-occlusion, indoor-light, glow, underwater, flames, night

## What it teaches

- **Fog does most of it (4:17 to 5:17; 7 to 9).** "Many of the initial scenes in the game were literally just fog +
  silhouettes." It is the plainest fog there is, and without it their pictures are bare. One trick: it never closes
  altogether, so a headlight still comes through.
- **Two glows (5:17 to 6:36; 10 to 18).** A wide one round everything bright makes the air look misty. A tight one is for
  lamps alone. One glow doing both jobs did not work. And a light must be shown as strong as its glow says it is.
- **Light one can see in the air (9:17 to 16:59; 22 to 44).** They set a box where the air is dusty or wet, and in it a
  torch's beam shows, with the shadows of what stands in the way. It takes three looks along each line of sight where
  the plain way takes about 128: each dot looks at a slightly different place, and the pass that smooths the picture from
  frame to frame does the rest. Under water the beam carries moving ripples.
- **Steps in the dark (8:10 to 9:17, 16:59 to 26:28; 48 to 72).** A screen has 256 steps a colour, and in the dark each is
  a visible jump. A grain about a step deep, added just before the picture is rounded off, lets the eye see the smooth
  change. An even grain leaves stripes of its own; two added together do not; one without clumps is seen least. Every
  step that writes few numbers needs it. Gjøl's own slides add the trap: grain put on after the rounding mends nothing.
- **Soft lamps for bounced light (26:28 to 29:42; 75 to 78).** A second lamp that reaches a little round corners, pulled
  into the shape of a corridor.
- **Shade without shadows (29:42 to 35:41; 79 to 87).** Many of their lights cast none, so things carry their own soft
  dark. People have one a limb, which "ground them to the world, other characters and to themselves". A submarine has a
  ball, a crate a box with crisp corners. Under the boy lies a plain dark patch, "to avoid rendering point shadows from a
  torch". There are a great many of them. They refused the screen's own shade, the kind we use, as it can't be steered in
  one place.
- **Water in layers (45:20 to 49:08; 133 to 148).** Murk, then what lies in it, then the bending, then the mirror. From
  below the order turns round, and the surface goes from window to mirror within a thin ring. Close to the eye the surface
  is given a thickness, or one passes through a sheet of paper.
- **A light that kills is told three ways (56:50 to 58:36; 182 to 186).** A searchlight on a lake: if it finds the boy, he
  dies. So it shows in the rain falling through it, as a beam over and under the water, and as a gleam on the surface.
- **Fire (51:11 to 54:17; 162 to 171).** Drawn as one number, how hot, and coloured last by one strip, so layers never pile
  up to a wrong colour. Nine flame shapes, taken partly in order and partly by chance, so nobody catches the repeat.

## Against ours

Read in the research worktree: `ToneCurve`, `GlowShown`, `Flame.shader`, `FireShadow`, `VillageFires`, `RaftLamp`,
`ShipLampsShown`, `ShipLampLights`, `Waterline`, the PC's pipeline settings, the sky, sea and kit topic files, and Unity's
own code for the version we use. From tonight's branches: the hollow, its way in, the deep and the peak, their pages and
pictures. What is marked (worked out) comes from throwaway sums, not kept.

- **Ahead: a big fire's shadows.** They lay a dark patch under the boy to be spared them. Our village's fire and a burning
  boat throw true ones: at dusk everybody round the fire sits on the ground with a long shadow behind them.
- **Ahead: where the fog comes from.** Theirs is set by hand for each scene. Ours is weather, with its signs.
- **Level: the sea from below,** the round window with the mirror about it, **and the waterline** across the eye.
- **Level: a fire's colour** from one strip.
- **Level, on the cave's page only: dark shapes before paler air.** The first sight of the city is exactly their picture:
  black pillars before a lit mist. The sunbeam there, with its dust, its edge and people's shadows on the ground, is as
  good as theirs. **The game has neither:** "no indoor dark, no laid light and no beam yet", says the page's own write-up.
- **Behind: no lamp of ours casts a shadow.** Not on the raft, the ship, in the village or in a city. In the growers' house
  the stools stand a step from the hearth and leave no mark on the mats; the raft's crew leave none on her deck. Two of
  our own makers wrote it down: "things look a little as if they float" (the caps' inside), "the friend is lit but casts
  no shadow" (the way in). #1739.
- **Behind, though how much one sees is open: steps in the dark.** From overhead to the sea's line a strip of clear night
  sky has a dozen or so shades a colour, each step of green 4.8% brighter than the last (worked out), and nothing smooths
  them. All our browser pages put a grain on their last step; the game does not. Unity has the talk's own way behind one
  switch on the camera, and we never turn it on. #1740.
- **Behind, for when a cave is built: a cheap beam.** Their three looks lean on smoothing from frame to frame, which we do
  not have; we smooth edges another way. Our clouds do keep a picture over frames, so that is the road. Not filed: no
  cave is in the game yet, and the page's one beam needs no such trick.
- **Already asked: two glows** (#1465) **and flames that repeat** (#1433). A comment on each says what the talk adds.
- **Tried already: soft lamps for bounce.** On the sun's side it hardly showed (#1114). The cave's page lays two bounces
  into its walls beforehand.
- **Not for us: placing every patch of shade by hand.** Our places are made by rule, so #1739 asks for shades that follow
  from the thing itself.

**Where I was wrong.** I first counted the stripes in `in-play-stern-night.jpg` and wrote that the game's whole night sky is
striped. That picture is the bench's, drawn under an empty sky. In the game's own nights the shades are as few, but clouds
and stars break most of the steps up. So #1740 asks how much one sees before anything is changed.

## Found on the way, for the curator, not filed

- **The raft's and the ship's lamps go out in a fog as a dark shape does.** The village's fire is told to shine through it
  (`_FogThrough`), the lamps' glow is not. A lamp should be the last thing one loses of a friend's boat. One number each.
- **By day blue skips about one shade in three** in the sky (190, 191, 193, 195, 197...), because the frame keeps blue in
  fewer steps than red and green. It hardly shows. A finer frame would mend it, at a cost.
- **The ship's `in-play-*.jpg` are the bench's pictures,** the raft's and the village's `in-play/` are the game's. The
  names misled me, and may mislead the next one.
- **For whoever makes the cave's way in:** the cheapest cure for the friend with no shadow is there already, the soft patch
  the walking page draws under feet.

## Left for later light runs

- **"Why light needs darkness"** (Rogier van der Heide, TED, https://youtu.be/qKmuMQT5E6Y, 674,000 plays on TED's own site,
  17 min): a lighting architect, for the lamps of our cities. The page a program gets from TED has no words in it.
- **Eyes that get used to the dark.** On the cave's page the eye opens in two and a half seconds. In the game it follows
  the sky's light alone (`Sky.cs`, `adapt`), so a cave or a ship's hold would need its own.
- For a sky run: **mirages at sea,** an island lifted over the horizon by still, cold air ("Fata Morgana", The Action Lab,
  https://youtu.be/CrgKUFbwNf0, 262,000 views, 7 min).
- For sound and craft runs: Playdead prints its other talks in the same place, on INSIDE's sound and on how it was kept
  free of stutter in Unity.

## Experiments

- #1739: by lamplight, would people, chests and tables stand on the deck if each threw a soft shade away from the lamp?
  (M; no Unity for the answer.) **The bigger gain:** a crew sees it every night.
- #1740: would a grain too fine to see smooth the dark where it is empty? (S; one switch in Unity, then the user's own eyes
  in a dark room.) It may be too plain for an experiment: turn it on and look.
- Comments on #1465 (two glows, and a light as strong as its glow) and #1433 (the next flame shape picked unevenly).
