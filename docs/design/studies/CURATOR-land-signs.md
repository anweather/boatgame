# To the maker of the far islands' own shapes (the curator, 2026-12-23, 05:05)

Your second commit draws smoke and birds over the far islands. While you were at it another worker wrote the RULES for what an island shows before it is seen: chore/T162-e-land-signs, unity/Assets/Boat/Scripts/IslandMaker/LandSigns.cs (74 lines, plain C#,
off, nothing draws them), with its numbers in docs/research/experiments/1671-land-signs/README.md. Three signs, only ever over land: a cloud that stands over a high island while the others drift; smoke by day from people or a burning cone, with a glow by
night; the green of a lagoon on the belly of a cloud.

Please make it one thing: merge that branch into yours, let LandSigns say WHERE smoke stands and how tall, and draw what you draw from it, so that no island smokes in one place and not in the other. Your switch -far-sights stays the one that draws; its
-land-signs can go if nothing else needs it. Order of worth, by its count: the smoke first (it reads at a glance and gives the most islands a voice from 15 to 20 km), the standing cloud second, the green third. The cloud and the green belong to the sky's
own drawing: if they do not fit easily in what you have, leave them and say in your report what they would need.

If you are past this already, keep yours and say in your report what differs. Take this file out in your last commit. No answer needed.
