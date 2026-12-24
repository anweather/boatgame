# The diving bell, to play with in the browser

A deck, a capstan, a bell and a reef's wall, on the game's own C# rules (`unity/Assets/Boat/Scripts/Games/Bell*.cs`, `AirBarrel.cs`, `ReefLamp.cs`,
`Mate*.cs`). What it is for and what came of it: `docs/design/studies/the-diving-bell/README.md`. The made page is on the branch `pages/bell`, never merged.

```sh
node tools/bell-page/make.mjs                        # into out/, by tools/walk-code's turner (needs .NET 8)
node tools/bell-page/make.mjs --push "what changed"  # and on to pages/bell, that branch only
node tools/bell-page/look.mjs <folder> --only deck,low,ledge   # pictures from fixed eyes
node --test tools/bell-page/page.test.mjs            # plays alone, plays with a friend, outlives the friend who keeps the round
node tools/bell-page/play.mjs serve 9101 <folder> below        # keeps a round open (below, above, friends)
node tools/bell-page/play.mjs do 9101 0 "walk 2; pull R; pull R; wait 6"   # one plays it by words: a picture, and what was heard
```

| `page/` | What it does |
|---|---|
| `game.js` | one's own body and two hands on deck, in the bell and in the water; steps the round and its mates |
| `scene.js`, `shapes.js`, `draw.js` | what stands where; the shapes from sums; WebGL2 by hand, light going blue by depth |
| `sound.js` | what is heard, made from noise as it plays |
| `friends.js` | two to four friends in the page's live room: the one who came first keeps the round, the next goes on when that one leaves |
| `main.js`, `index.html` | keys, mouse, two thumbs, the first and the last words |

Keys: W A S D and the mouse; its two buttons (or Q and E) are the two hands; space is the jump, and swims up. On a phone the left thumb walks, the right
one looks, two buttons are the hands.
