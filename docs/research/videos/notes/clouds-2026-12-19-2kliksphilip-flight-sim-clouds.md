# Clouds: "Are THESE images real or fake? - Flight Simulator weather comparisons" (2kliksphilip)

- **Link:** https://youtu.be/xuxmYQag4G4
- **Channel:** 2kliksphilip (661k followers), a long-running channel on game graphics and how games look; no note had
  read it.
- **Numbers:** 198,850 views, 9,176 likes (4.6%), 345 comments; 12:03; 2022-10-08.
- **Why this one:** clouds had four notes, on how clouds are lit (SimonDev), the kinds and a storm's life (the weather
  service, a storm chaser) and clouds made from the weather (X-Plane). None had set a game's clouds beside photographs
  of the same place and asked what makes them read as real. This does, from Microsoft Flight Simulator in the Lake
  District, and it is the best-received clouds video found (4.6% likes on 199k views). It is a player's comparison,
  not a talk, and light on method. Three searches ("Nubis volumetric clouds Horizon Forbidden West talk", "trade wind
  cumulus clouds ocean science", "cloud rendering GDC talk sky", then Red Dead Redemption 2, Flight Simulator and
  cumulus time-lapses). Left: Ghislain Girardot's "Naughty Dog's sky flow map technique" (2EnBx8YRaL4, 12.7k, 3:20;
  painted skies, which we don't have, and already left by the Forza note), his 3.5-hour volumetric clouds deep dive
  (d6xu2BQK3Kg, 22k), SIGGRAPH 2019's "Advances" part 2 (9-HTvoBi0Iw, 2 h 50, a re-upload), and EUREC4A's trade-wind
  cloud lectures (under 1k views).
- **Tags:** cloud-kinds, island-clouds, seeing-the-wind, haze

## What it teaches

- **Layers you set, that look right whatever you set (0:33 to 0:57).** The clouds have a height, thickness and
  density per layer; several layers can overlap; "no matter what you do it looks realistic", and moving them teaches
  why real clouds look as they do. They are best where they meet mountains and valleys.
- **Clouds are what makes a place vary (1:55 to 2:29).** General presets applied anywhere look "designed for this
  particular spot". A day and night cycle made one place look different by the hour; clouds give "a thousand times
  more variety again, no two moments are the same". Good clouds lift the whole picture, not just the sky.
- **The sun where it really is (2:31 to 2:46).** Set the date and time of a photo and the sun sits where it did,
  close enough to plan where to stand for a sunrise.
- **Damp air makes the sunset (3:31 to 4:12).** Clouds alone gave a plain sunset; raising the humidity gave the glow
  that "makes you reach for your phone", and too much gave an oversaturated one. Haze in the air, not the clouds,
  made the difference to real photos.
- **Choppy water reflects nothing (6:27 to 7:35).** Real water is sometimes clear, sometimes a mirror, and in wind
  reflects no image at all, only the sky's colour; the simulator's water reflects too much until the wind is raised.
- **A gale is seen in the sky (8:06 to 8:25).** With the wind turned up: trees thrash, "clouds begin to race across
  the sky", then dark storms come over with rain falling as dark blobs on the land.
- **Sunbeams (9:26 to 9:31).** An old promo image's crepuscular rays, everywhere; the real place, recreated, has
  fewer.
- **Reading a cloud's height (11:15 to 11:22).** He judges real clouds' heights by eye to set them in the game.

## Against ours

- **Ahead: clouds made by the weather, not presets.** Ours are the weather's own clouds (heaps, decks, rain sheets,
  veils, cirrus, `Sky.Region`), varying over space and time from the seed, so every place and hour differs as the
  video wants, and every player sees the same sky with nothing sent. The video's clouds are presets a player picks.
- **Ahead: clouds lifted by the land.** The video's best clouds are where they meet hills; ours build over hot
  islands and cap the forest island (`ForestCap`, `LandTops`), a sign seen across the crossing.
- **Level: overlapping layers.** Ours have the heaped layer and deck (base 1500 m), the altocumulus at about 5 km
  that casts the rays, and the high veil and cirrus, each from the weather. Their heights are fixed where his are
  set; the low base everywhere is #1141's question already.
- **Level: damp air makes the evening.** Our rays and haze already follow the air's damp (B414: rays show where haze
  catches the light, a quarter as deep in dry air), and the sunset is tuned to the user's photographs (`low-sun`).
- **Level: the sun's place.** Our sun follows the world's clock and place; set by the game, not a real date, which a
  made-up world needs.
- **Behind: the clouds don't say how hard it blows.** Our whole cloud field drifts the steering way at one steady
  fresh breeze (`Sky.Apply`, `Scripts/Sky/CLAUDE.md`), in a flat calm and a gale alike, so no change of the wind
  shifts the whole sky; the same is why the calm's "clouds stand still" was never drawn (B438). The deck's scud
  (`ScudAt`) rides with the deck. The video's gale reads at a glance because the clouds race. Experiment #1452.
- **Not judged here: choppy water's reflection.** A water question (`sea-light`); our sea's reflections come from its
  own wave normals, so they should break up in wind, but no picture was taken to check.

## Experiments

- #1452: in a blow, ragged low cloud racing under the deck at the wind's own speed (near still in light air), so a
  crew can judge from the sky how hard it blows.
