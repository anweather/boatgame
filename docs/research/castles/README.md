# The user's own castles, brought over (29 December 2026)

Chambord and the Japanese castles with their valleys, made by the user in a private project of theirs, who gives full permission to use them here and to copy as much as we like (29 December 2026: "These are both original from me as the sole developer here"). Brought over by the curator: the shapes and the painted pictures. **Not** brought over: anything of the game they were first built for (its materials, its shaders, pictures taken in it), and the furniture and fine stonework, whose sizes were fitted to other games.

```sh
python make.py chambord out.obj        # or valley, highroads, terraces: metres, z up, one object a part
python pictures.py pictures            # blossom, petals, bamboo, koi, rice, crests, banners, curtains
```

Needs numpy, and Pillow for the pictures. In the code 1 unit is 3.048 m.

| File | What it holds |
|---|---|
| `keep.py`, `spiral.py`, `garden.py` | Chambord: halls in a cross, four towers, roof, lantern; the double stair whose two flights never meet; the walled gardens |
| `tenshu.py`, `valley.py` (`castle`, `roof`, `torii`, `tree`, `pond`, `paths`) | the Japanese castle in red and in blue: swept roofs, gables, gilded fish, banners; torii gates, cherry trees, koi pond, arched bridge |
| `highroads.py` | gatehouse over water, bamboo, waterfall, stepping stones, lilies, garden walls |
| `terraces.py` | rice terraces round a spur with a temple |
| `pictures.py` | every picture, painted by functions |
| `shapes.py` | the base shapes the rest is made of |

Counted: Chambord 128,000 triangles, 80,000 of them trim and railings (thin them); a Japanese castle some 10,300.

**What was learnt there:** start with the outline, the roofs and the colour, not with the plan: the castles looked generic until roof curves, gables and banners came. Make the stair big from the start. Chambord's walls are still too plain. Seat bridges, paths and bases on level ground before decorating. The user disliked zigzag paths and plain rock cliffs between paths, and wants no dead ends and nothing standing in a walking line. They liked Chambord's stair as the centrepiece, the sunset light from one side, the walkable roof, the gardens.

**Real buildings behind them:** Chambord's keep is 44 m square with towers 20 m across and stands 56 m high (Bryant and others 2007; Du Cerceau's plan of 1576, public domain). The Japanese castle takes its sizes from the last keep of Edo (1637; drawings in the National Diet Library, public domain), its open middle from Azuchi, its ring of small towers from Himeji.

`chambord-preview.jpg` and `japan-preview.jpg` are previews of these shapes, for the look of the whole.
