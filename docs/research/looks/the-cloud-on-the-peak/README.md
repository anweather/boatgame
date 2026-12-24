# The cloud on the peak (#1689)

`before-after.jpg`: home's peak from the sky bench, before beside after: from 1.5 km against the sunset, 1 km at noon, 1.5 km on a grey day, 5 km with
the sun behind the eye, and the dock at five. The bare green land is the bench's own stand-in. Drawn by `node tools/sky-bench/cap-views.mjs`.

- **Which shader it was:** `PeakCap.shader`, which the new sky draws in place of `FarCap.shader`'s ten heaps. It was as thick as the great banks
  for a cloud a seventh of their size, so it had an outline, and near by it took the two flat colours meant for banks 9 km off and more.
- **Why not in the sky's cloud march:** the sky's clouds begin at 1.5 km up, the peak ends at 314 m. A second layer would be asked by every ray of
  every picture; the box is asked only by the pixels it covers. The stuff and the light are the sky's own functions.
- **What it costs:** texture reads a screen pixel, counted, not timed (see the last commit): with the peak filling the view 57 at the dock (37 before), 43 at 1.5 km (30), about 1 from 5 km.
- **Left:** the band on the lee side is smoother than the great clouds beside it.
- **The grey smear with a dark band at 20:00** was the Milky Way with its dark lane as one blob (`Sky.shader` `MilkyWay`), not the moon and not this cloud.
