# C100: stairs that reach land, the edge searched, the landings left on a cliff top

The plan keeps a terrace stair only where it fits the ground (TerraceStairFit). This round answers the user's two answers:

- "Yes, search the edge": near each street end cut back with no stair, the plan follows its terrace's edge up to 60 m each
  way for a place a stair fits, never across a house, a place or another street. On the five bone cities it finds none.
- "Move to nearest quay": a quay landing left on such a cut end goes to the nearest point of the quay with its two
  bollards. On all three cities the nearest point already has a landing (or the city's quay) within 70 m, so the landing
  is taken off with its bollards instead.

Made with `dotnet run --project core/Islands -c Release -- edges 1:bone 3:bone --png docs/design/studies/C100`.

| Picture | What it shows |
|---|---|
| `bone-seed1-rik-edges.png` | Rik's south-west terrace: Totaner, Nith and Ralis Ribs cut back (red crosses), the edge searched from each (yellow, stopped by Han Street and the rising terrace), Nith's landing (orange) and the line to the nearest point of the quay (red), beside the city's quay and its row of bollards. |
| `bone-seed3-perinen-edges.png` | Perinen's Zenepal Rib cut back, the edge searched (stopped by Fagok Rib one way and a terrace 3.5 m higher the other), its landing (orange) and the line to the nearest point of the quay, 13 m from the landing already there (green). |

Ground: shaded by height, a line every metre, the sea blue. Streets grey, buildings brown, landings green, bollards black.

| City | Stairs that fit of all, before | after | Cut back with no stair, before | after | Landing on a cut end, before | after | Homes before | after |
|---|---|---|---|---|---|---|---|---|
| Rik | 1 of 4 | 1 of 4 | 3 | 3 | Nith Rib's, 20.5 m up | taken off (nearest quay point 197 m off, 23 m from the city's quay) | 224 | 224 |
| Perinen | 0 of 1 | 0 of 1 | 1 | 1 | Zenepal Rib's, 7.6 m up | taken off (57 m off, 13 m from a landing) | 292 | 292 |
| Woval | 0 of 8 | 0 of 8 | 8 | 8 | Perus Rib's, 23.5 m up | taken off (67 m off, 11 m from a landing) | 191 | 191 |
| Mawas | 0 of 0 | 0 of 0 | 0 | 0 | none | none | 296 | 296 |
| Nelo | 0 of 0 | 0 of 0 | 0 | 0 | none | none | 139 | 139 |
