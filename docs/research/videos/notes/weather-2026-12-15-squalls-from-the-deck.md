# Weather: squalls from the deck (Yachting World, with Sailing Virgins)

- **Link:** https://youtu.be/sioAqF475fo, "How to sail safely through squalls" (Yachting World Bluewater Sailing
  Series), read with https://youtu.be/4TjT2aVKtM4, "How to Handle Squalls" (Sailing Virgins, Ep. 33). Two short
  videos on one question, as RUN.md allows.
- **Channels:** Yachting World (192k followers), the yachting magazine, filmed aboard a bluewater yacht in Fiji and on
  an Atlantic crossing; Sailing Virgins (34k), a sailing school in the British Virgin Islands. No note had read
  either, nor any sailor's channel.
- **Numbers:** Yachting World: 431,403 views, 1,541 likes (0.4%), 96 comments; 3:55; 2014-11-11. Sailing Virgins:
  23,725 views, 788 likes (3.3%), 21 comments; 8:32; 2020-12-08.
- **Why these:** the last clouds run left the gust front (the gusty wind running out ahead of a storm, with the
  shelf cloud on it) for a weather run. Searches: "gust front outflow boundary explained", "shelf cloud outflow
  boundary thunderstorm", "squall line at sea sailing". The meteorologists' gust-front videos were TV-station clips
  of a minute or two with few views (the best, a university lecture, 2k views); storm chasers' shelf-cloud videos
  have huge views but no words. The question for us is what a squall at sea looks and feels like to a crew, and
  what a crew does about it, so the sailors' side won: Yachting World's has the most views of the kind and shows a
  real squall arriving from the cockpit; Sailing Virgins' is the best-liked and lists the signs in order. Left for
  later: "METR2023 Lecture 20: Outflow Boundaries" (NT61GTgmtHw, the science), Yachting World's other squall
  footage, "62 Knot Squall Hits Spirit of the Winds" (DA0kyx_bAVI, 313k, a racing yacht's knockdown).
- **Tags:** rain-on-sea, shelf-cloud, storms, storm-signs

## What it teaches

- **What a squall is, and how long (SV 0:54 to 1:15; YW 0:57 to 1:07).** A sudden, violent gust under a local storm,
  usually with rain: "a big grey wall" you sit out for 10 to 30 minutes. It brings a big rise in the wind and often
  a shift of it.
- **The signs, earliest first (SV 1:24 to 2:14; YW 0:57 to 1:18).** Big towering clouds with a flat bottom, often rain
  seen under them; virga (rain that dries before it lands) means rough air under the cloud. A late, daunting sign:
  the squall's line on the water, a dark rough edge coming across the sea toward you. Rain usually follows the wind
  but sometimes leads it. Radar shows the rain. Warning is one to ten minutes.
- **Treat it as a ship on a collision course (YW 1:07 to 1:16; SV 2:19 to 2:45).** Take its bearing: if the bearing
  holds steady, it will run over you. In the Caribbean the cells stand apart, and a boat can slow down or turn to
  let one pass, or dodge between cells, "a game of how not to get wet".
- **Get ready (SV 2:50 to 5:29; YW 1:20 to 1:44).** Two on deck, foul-weather gear on even on a sunny day (the rain is
  cold for ten minutes), the boat stowed, the position written down, a refuge in mind. The biggest thing: shorten
  sail early and more than you think (the third reef), keep a small headsail you can still handle.
- **When it hits (YW 1:58 to 2:52; SV 5:34 to 7:00).** Bear away and run with it, "go with the blow", watching the wind
  angle, not a compass course, so a sudden shift doesn't throw a gybe. The helm loads up hard. On film: "the wall
  coming up behind us", the wind rising and shifting first, then hard rain; "the sea is flattening down a little
  bit" under the downpour; 30 knots. Then clear blue sky behind it (3:31).
- **It can be fun (SV 6:43 to 7:20).** Short and intense, and racing crews sail toward squalls for their wind.

## Against ours

- **Level: the signs from far.** Our storms say themselves in order, from fifteen minutes out: cirrus, the high
  veil, the grey veil, towers building, flashes from a great one's towers before it comes (`Storms.cs`,
  `weather-and-storms.md`); rain sheets hang under clouds with a lowered base (`sheetBase`). The sailors' first
  signs are ours.
- **Level: the line on the water, once.** The first trip's gust (B39, GLOSSARY) is exactly the late sign: a dark band
  of ruffled water runs at the raft for 8 s (`Sea.shader`'s `Squall`, from `_SeaSquall`), the wind gets louder,
  then a gale that breaks a mast left up. It teaches the lesson the videos teach. But it is scripted, the only one.
- **Level: a cold front's squall.** `WeatherCells.Wind` puts a 9 m/s squall in a band at each cold front, blowing
  along the front's way, and the wind veers about 90 degrees there: the "big wind and a shift" the sailors meet.
- **Behind: a storm's wind doesn't run out ahead of it, nor turn.** A storm of its own (`Storms`, the ones a crew
  meets most) raises the wind at a place in step with its rain and dark: `WeatherHere.FeltStrength` lifts the
  weather's own wind toward `StormWind(size)` as `h.storm` rises, keeping the wind's direction. There is no gust
  front: no wind blowing out from the storm a kilometre or two before its rain, no shift, no line on the water
  running ahead of it (the sea under a storm whitens where its gale is, `Sea.shader`'s `local`, which is where its
  rain is). On screen and in play: the crew never sees the dark edge come across the water and has no minute between
  "here it comes" and the rain to drop sail, which is the one moment both videos are about. Experiment #1142.
- **Behind: a storm can't be dodged.** A storm comes down over its site's whole ground, about 8 km across, as its
  time comes (`Storms.Add`: `site.storm`, its time's ramp of 90 s, times the place's share of the ground; it drifts
  4 to 6 m/s but stays clipped to that ground, `Moved`). So it doesn't come at you as a cell whose bearing you can
  take, and with 4 minutes overhead over 8 km there is no sailing round it or between two. The videos' sailors do
  exactly that. Not a look but a play question, and it touches the storms' timing rules (B50, B105); experiment
  #1143 measures it on paper first.
- **Behind: no shelf cloud.** The sky draws towers, anvils and rain sheets, no low dark arc on a storm's leading
  edge (no `shelf` or `arcus` anywhere in `Scripts/Sky/`), though ADR 0011 names the gust front and its cloud as a
  storm's sign. It is the sign between the towers and the line on the water. Experiment #1144.
- **Behind, commented, not filed: heavy rain flattens the sea.** Yachting World's crew see the sea "flattening down"
  in the downpour; heavy rain damps the short chop and whitecaps. Ours does the reverse: `Sea.shader` raises the
  small slopes' roughness by `1 + 0.8 * rain`. It belongs with rain on the water, open as #1112; a comment there
  names this video.
- **Not for us: radar, logging the position, a motor.** Our boats carry none, and the sailors' radar does the eye's
  work we already ask of the crew.
- **Not judged: reefing.** The videos' key act is shortening sail early. Our square sails draw reef points
  (`SailTrim.ReefRows`), and the first trip's gust punishes a sail left up, but whether a sail can be shortened
  rather than only lowered is a sailing question for a boats run, not checked here.

## Experiments

- #1142: would a storm's wind running out ahead of its rain, a dark ruffled line coming across the water, the wind
  turning to blow out from the storm and rising to its gale a minute or two before the rain, give a crew the moment
  to drop sail? (M)
- #1143: can a crew see a storm coming on a steady bearing and sail out of its way, as sailors dodge squalls, and
  what storm size and drift would let them? (S, on paper)
- #1144: would a low dark shelf cloud along a storm's leading edge, seen from 5 to 10 km, tell a crew which way it
  is coming before its line reaches the water? (M)
