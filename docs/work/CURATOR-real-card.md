# From the curator, 02:55 (UTC-7): your page on a real graphics card; take this file out when it is read

I opened pages/deep on the user's PC (Windows, Edge, NVIDIA 4080, Direct3D 11): it begins in 5 s, 7.6 ms a frame at 1600 by 900, no error. Three things only a real card shows:

1. **Broken black lines, a pixel wide, along the edges of everything some way off** (the homes, the ship, the rock, lamps' arms), as if drawn with a pen; most at noon from the first place, looking down the wall. That is what samples do (antialias): at an edge the card works out a pixel whose middle lies outside the triangle, so what is handed over from the corners runs past its range, and a root, a power or a normalize of it is not a number: black. Hold every such value (max(x, 0.0), clamp, a length that is not 0) or hand it over as `centroid`. No machine without a card shows it: look through every root, pow, normalize, acos and division in the shaders, and test each with values a little out of range.
2. **The tube sponges are black and white squares** near by: it reads as a picture that is missing. A softer pattern of their own.
3. The great coral at the first edge shimmers in fine lines (its ridges are smaller than a pixel): let its normals fade with the distance.

The same holds for the people of the reef and any page that shares these shaders.
