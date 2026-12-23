# The island of dinosaurs, drawn and walking (K44, #1634)

Behind `-dinosaurs` (off), with `-made-islands` and `-island-plants`. World seed 1, the island 71 km from home, drawn by the game's own
shaders with no Unity (`tools/ashore-bench/`, `--beasts`). Nobody has seen it in Unity.

1. `walk.gif`: the walk past, at noon, from 12 m, a sailor's eyes. The mother, and the calf that trots to keep up.
2. `rush.gif`: the dusk. The last second and a half of the silence, then the rush, then nothing.
3. `dawn.gif`: from a deck, 620 m to 280 m off, about four times as fast as it happens, through a glass (26 degrees).

`on-their-ground.jpg`: at 12 h the mother from ten metres; the calf; a print that shivers; the nest and its three bones; a raptor
lying up; dung with its beetles.

## Again

```sh
B="node tools/ashore-bench/bench.mjs draw 1 537722720 out/ --plants --eyes sea --beasts life --size 640x360"
$B --hour 11.99 --look beast:0:0:12.5:86:7:1.65:0:0.5:3 --film 45 --rate 6 --shade 75 --fov 72 --name walk
$B --hour 17.9 --look rush:14:8:Silent:18.6 --film 44 --rate 6 --shade 60 --name rush
$B --hour 6.2 --look dawn:1:0:620:280:3.4:0:15 --film 30 --rate 1.6 --shade 60 --fov 26 --name dawn
```
