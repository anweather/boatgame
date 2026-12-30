# The web game on a phone (brief 611)

**In short:** a dot of the picture now costs three to six tenths fewer sums, with the same picture; the page finds by itself how much a phone can draw; a
phone that takes the card away gives it back with everything; and `#speed` tells how fast a real phone is. **No real phone has been measured yet.** Every
number about a phone below is worked out from what the page asks for and what makers and testers publish.

Pictures, every dot of a phone's screen kept, four measures side by side (0.7, 1.06, 1.42 and 1.8 dots drawn for each dot of the page): [the cay](cay.jpg),
[at sea](sea.jpg), [the dock](dock.jpg), [by the fire](fire.jpg).

## 1. What a phone is asked for

390 by 844, at the finest measure. Before is `develop` as it was (`2fe52305`), after is this branch. A hard sum is a sine, a power, a root; a reading is one
look into a picture. These are the sums truly taken, each choice as it falls: every shader was made to count itself.

| | The cay | At sea | The dock | By the fire |
|---|---|---|---|---|
| Triangles, before | 134,933 | 69,281 | 172,204 | 303,166 |
| Triangles, after | 134,933 | 68,076 | 158,929 | 297,769 |
| Draws, before / after | 27 / 27 | 43 / 40 | 82 / 77 | 82 / 79 |
| Times each dot is worked out | 1.4 | 2.1 | 2.7 | 2.8 |
| Sums a dot, before | 1,210 | 1,699 | 1,596 | 1,497 |
| **Sums a dot, after** | **626** | **709** | **1,182** | **1,050** |
| Hard sums a dot, before / after | 53 / 19 | 70 / 19 | 55 / 28 | 52 / 21 |
| Readings a dot, before / after | 2.2 / 6.6 | 2.6 / 5.9 | 6.5 / 11.1 | 5.8 / 11.2 |
| Held on the card, without the canvas | 16 MB | 39 MB | 43 MB | 52 MB |
| Sent to the card a frame | 30 KB | 32 KB | 38 KB | 60 KB |
| Script, processor four times slower | 3 ms | 4 ms | 8 ms | 8 ms |
| Script, processor six times slower | 6 ms | 6 ms | 11 ms | 11 ms |

- The script's times are the middle frame's, without the card's work, and swing by a few milliseconds from run to run; one frame in twenty takes about twice as long. The cuts did not change them.
- The canvas comes on top: about 44 bytes a dot with its four samples, 47 MB at the finest measure (an estimate; a browser does not say).
- By thing, sums a dot, before and after:

| | Sea | Sky | Sand | Paint | People | Plants | Raft | Smoke, halos |
|---|---|---|---|---|---|---|---|---|
| The cay | 532 / 183 | 63 / 63 | 470 / 295 | 53 / 34 | 0 | 0 | 58 / 33 | 35 / 18 |
| At sea | 392 / 124 | 26 / 26 | 398 / 52 | 5 / 5 | 0 | 0 | 790 / 460 | 87 / 42 |
| The dock | 79 / 25 | 35 / 35 | 197 / 142 | 775 / 690 | 5 / 4 | 0 | 0 | 504 / 286 |
| By the fire | 0 | 13 / 13 | 362 / 221 | 755 / 629 | 1 / 1 | 1 / 0 | 0 | 365 / 185 |

## 2. The budget

60 frames a second on a phone of three years ago, 30 on one of six, a quarter of the card's time left over so that it stays cool, under 250 MB on the card.

| Phone's graphics | It can do, at most | The dearest place (the dock) asks | Share of it |
|---|---|---|---|
| Mali-G72 MP3 at 850 MHz (Exynos 9611, a plain Android of six years ago) | 61 thousand million sums a second | 0.95 dots, 30 a second: 12 | 19% |
| Mali-G68 MP4 at 897 MHz (Exynos 1280, a plain Android of about three years ago) | 230 | 1.42 dots, 60 a second: 52 | 22% |
| the same | 230 | 1.8 dots, 60 a second: 83 | 36% |
| Apple A13 (an iPhone of 2019) | about 690 | 1.8 dots, 60 a second: 83 | 12% |

A hard sum is taken as four. A card never reaches its most: memory, the readings and the triangles cost too, so a share under about a third is what I would call
safe, and that is a judgement, not a measurement. Before the cuts the first row was 27%.

- The Mali numbers: [the list of Mali cards on Wikipedia](https://en.wikipedia.org/wiki/Mali_(processor)) (24 and 64 sums a beat for each core). The A13's 690: [cpu-monkey](https://www.cpu-monkey.com/en/compare_cpu-apple_a13_bionic-vs-qualcomm_snapdragon_732g) and others as a search showed them; one says 732.
- An iPhone 11 draws GFXBench's Aztec Ruins at 66 and 96 frames a second in its two forms ([GFXBench](https://gfxbench.com/device.jsp?benchmark=gfx50&testgroup=graphics&os=iOS&api=metal&hwtype=iGPU&hwname=Apple+A13+GPU&D=Apple+iPhone+11), as the search showed it).
- **250 MB:** Apple says there is [no set number](https://developer.apple.com/forums/thread/741624); it goes by the phone's memory and what else runs. The page holds about 100 MB with its canvas, and a test keeps it under 250.
- Safari holds a page to 30 frames a second when the phone saves its battery, [on purpose](https://bugs.webkit.org/show_bug.cgi?id=215745).
- Notebookcheck's site refused to be read by a program, so its frame rates are not used. I found no published number for the A16.

## 3. It finds its own measure

`tools/walk-page/page/measure.js`. It goes by the time frames truly take, as [neither Chrome on Android nor Safari on iPhone](https://caniuse.com/mdn-api_ext_disjoint_timer_query_webgl2) tells how long the card was busy.

- It begins at 1.06 dots and rises about a step a second, a step being 6% of a side, to at most 1.8.
- When three frames in ten come late it steps down at once, one or two steps every quarter to half second. Then it settles four steps under what was too much, and tries one step higher only after two minutes, then after ten.
- If it is the script that is slow, it draws less (fine shapes, people, grass, the sea's fineness, the near shadow) and leaves the size alone.
- At 0.95 dots and still late it goes to 30 frames a second, once in a place, and never back there.
- A screen of 90 beats a second cannot show an even 60: there it is 90, 45 or 30.

Tried on eight made phones for ten minutes each (`measure.test.mjs`): each settled, with under 2% late frames after the first minute and at most six changes after it.

**What it cannot know:** how near the edge a card is that never came late, nor how warm the phone is. A phone that slows down from heat is seen and stepped down.
It is not wholly unseen: what stands near may change its form as the measure rises, a little at a time while one walks; when it must draw less in a hurry it does so at once.

## 4. The waste that was cut

`same.mjs` draws the same moment in the old page and the new one. Of 255: the cay 0.10 apart on average, the sea 0.18, the dock 0.02, the fire 0.00; at most 0.03% of the dots are more than 8 apart.

1. **Noise.** Sand, cloth, wood, foam and smoke all made their grain from sines at each dot, up to 24 times. It is now worked out once, by the same sum, into a picture of 1 MB. This is why the readings rose. On a phone's card a reading of so small a picture should cost less than the four sines it replaces, but that is not measured, and this machine's software drawing could not tell (it was from 18% quicker to 9% slower).
2. **What the sea hides.** The sea's bed was lit in full under water one cannot see through. The sea also looked for the raft's wake and three kinds of foam at every dot; now only where they can be.
3. **What nobody sees.** The haze was worked out for things too near to have any; smoke too thin to show was lit; the raft was drawn behind one's back.

## 5. What phones do to pages

- **The card taken away:** everything comes back in place, raft and people too (`lost.mjs`, at all four places). Leaving out smoke and grass, which are laid by chance, at most 0.02% of the dots differ after it; the smoke's puffs and the grass lie differently, and the paint fades in anew. If the card is not back 8 seconds after one looks at the page, it loads again.
- **Safari:** no extension is needed at all; a test refuses every one. No shader reads more than 16 pictures or more numbers than the least WebGL2 promises.
- **`mediump`:** no shader uses it; all is `highp`. So nothing can break on a chip that counts it strictly, and the speed it could give is not taken.
- **Sound after a phone call:** by reading the code, the sound would stay silent, as Safari then calls it "interrupted" and the page only wakes what is "suspended". Two lines for 610 mend it; not tried on an iPhone.
- **Windows:** all 48 programs of the made places draw by Direct3D 11 and Microsoft's compiler, and the squall's sea too. The three places of the peak are not in the made page and were not asked.

## 6. The speed test

Open the page at an address ending in `#speed`. It walks and sails by itself for a minute and shows one line to copy, such as this from this machine, which has no graphics card:

`Boat speed: cay 11/6, sea 16/12, dock 7/5, fire 7/5; 273x591 of 1170x2532 (0.70 dots, 30, 0 of 4); ...; 9.2 MB`

At each place: frames a second, then those of the slowest twentieth. Nothing leaves the page; I watched its requests, and all went to its own files.

## For 610: a few lines

`git apply tools/web-game/phone/lines.patch` changes `main.js` (the size and the pace come from the measure, a lost card no longer loads the page again) and one line each of `sound.js` and `heard.js`.
Without them the page works as before, but keeps its old size. All that is told above of the measure, a lost card and `#speed` was tried with them in.
`#speed` needs the cay and the crossing to open by `#the-cay,crossing`; if the site's first screen changes that, `page/speed.js` must be told.

## What is not right

1. No real phone yet.
2. By the fire the page draws 288,000 triangles at the finest measure and 204,000 at the lowest; its own budget says 245,000, but the rooms are not counted in it.
3. At the cay home's island far off is 52,000 of the 135,000 triangles, for one dot in twenty.
4. At the cay a pale board hangs in the air at the right, by the far island. It was there before.
5. Tests that failed before this branch and still do: the gorge and the salt city go over the page's limit of 92 draws (95 and 102; before, 93 and 110), and `shaders.test.mjs` names five files that do not hand out their shaders.

## The tools

After `node tools/walk-sail/make.mjs`, from the repository's root; about half a minute each. They lay `lines.patch` in by themselves.

```sh
node tools/web-game/phone/count.mjs                     # point 1 (--was <commit>: that commit's page); needs glslang-tools, spirv-tools, spirv-cross
node tools/web-game/phone/same.mjs <folder>             # is the picture still the same as develop's?
node tools/web-game/phone/lost.mjs <folder>             # the card taken away and given back
node tools/web-game/phone/levels.mjs <folder>           # the pictures of this page
node tools/web-game/phone/sums.mjs                      # each shader by itself, the most a dot can cost
node --test tools/web-game/phone/*.test.mjs
```
