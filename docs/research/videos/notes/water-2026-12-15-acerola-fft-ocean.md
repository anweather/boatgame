# Water: "I Tried Simulating The Entire Ocean" (Acerola)

- **Link:** https://youtu.be/yPfagLeUa7k
- **Channel:** Acerola (316k followers), a graphics programmer who builds each technique on screen.
- **Numbers:** 798,264 views, 42,724 likes (5.4%), 1,500 comments; 27:18; 2023-08-31.
- **Why this one:** the most-watched, best-liked ocean rendering video in three searches ("ocean rendering FFT",
  "ocean waves rendering GDC", "Gerstner waves ocean shader"), and it walks through the whole Tessendorf FFT ocean
  that Sea of Thieves, Black Flag and Atlas use, with the result on screen. The Sea of Thieves GDC talk (y9BOz2dFZzs,
  58k) is a re-upload on a small channel; left for a later run.
- **Tags:** waves, foam-and-spray, sea-light

## What it teaches

- **Tiling is judged in the view, not from above (1:24).** Everything real-time repeats; the aim is a repeat you
  can't see in the field of view. A sum of sines tops out at about 650 waves a frame on his card, which tiles at once.
- **The ocean as a spectrum (3:00 to 10:00).** Write the sea in the frequency domain: a texture where each texel is a
  wave (its distance from the middle the wavenumber, its direction the way it runs), its height drawn from an
  oceanographers' spectrum times a pair of fixed random numbers. Tessendorf used Phillips; the Atlas GDC talk found it
  poor and used JONSWAP, built from North Sea buoy data, with wind speed, fetch, peak sharpness, spread and a low-pass
  built in (8:20).
- **Time by turning each wave's phase (11:40 to 13:20).** Each texel is multiplied by e^(i w t), w from the
  dispersion relation (sqrt(g k)), so the sea can be asked at any time.
- **The inverse FFT (13:30 to 15:15).** A plain sum is n squared (256 x 256 took 40 ms); the FFT is n log n, a
  million waves in next to nothing. Extra transforms give exact slopes for the normals and **horizontal displacement**
  for choppy crests (15:20). The output tiles perfectly by construction.
- **Light (16:40 to 20:05).** Water is not diffuse: replace the diffuse term with a scattered one. Atlas's cheap
  subsurface scatter: more where the wave stands high, where the normal faces the eye, a Lambert term and an ambient,
  each times a blue-green scatter colour; then a physically based specular (instead of Blinn-Phong) and the
  environment's reflection.
- **Foam from the Jacobian (20:10 to 23:30).** Where the horizontal displacement folds the surface in on itself the
  Jacobian goes negative: lay foam there (bias it to get more), add it into a texture each frame and decay the
  texture, so busy water gathers foam and it dissolves slowly. Sea of Thieves kept the water realistic and stylised
  only the foam, because simplifying the waves looked worse.
- **Cascades (23:45 to 25:00).** One FFT square still tiles diagonally into the distance. Run four of different sizes
  and lay them over each other: huge rolling waves and fine detail at once, tiling gone from view, 4 million waves in
  6.6 ms on a GTX 1660 (four 256 squares would be the shipping setting).
- **Not done:** sea spray, buoyancy, underwater, wakes (26:40).

## Against ours

Ours (`unity/Assets/Boat/Scripts/Sea/`, `unity/docs/sea-and-waves.md`): a bank of 560 fixed Gerstner waves per seed
whose heights follow the wind's last minutes (D12); the 64 highest are drawn and floated on, the same sums in C# and
the shader (D3); every wave under 3.5 m is an FFT on the card in three squares (37, 7.3, 1.45 m, about 65,000 waves
each) for slopes and squeeze only.

- **Ahead, the one sea for boats and eyes.** His FFT ocean has no buoyancy; ours floats every hull on the same 64
  Gerstner waves the shader draws, in double-precision phase, the same to the bit. An FFT for the big waves would need
  the heights read back from the card or the FFT run again on the CPU; the 64-wave sum is the right trade for us.
- **Ahead, the sea remembers the wind.** His sea is one fixed state from a spectrum; ours grows, turns and dies down
  wave by wave as the weather changes, with storm sets, swell bent round islands and a world seam.
- **Ahead, light.** Ours already drops diffuse for absorption and scatter (`Sea.shader`, the water's body colour by
  red, green and blue), GGX glitter with roughness from the slopes a pixel can't see and Bruneton's rough-sea Fresnel,
  light through thin crests, and a bottle-green light through a storm's steep faces. More than the Atlas formula.
- **Ahead, the rest.** Spray, spindrift, crest mist, wakes, surf, underwater, the far sea's waves from height and far
  whitecaps: all the things he lists as not done.
- **Level, foam from the fold.** Ours lays foam where the surface's Jacobian is under `breaksUnder` (biased by wind),
  keeps it in a texture and decays it (`SeaFoam.compute`), with fresh and kept foam and streaks along the wind beyond.
  The same idea, carried further.
- **Level, small waves as FFT cascades.** Our three squares, of sizes that never line up, are his cascades for the
  waves under 3.5 m.
- **Behind, maybe: the mid-size waves.** His cascades cover everything from the swell down; ours covers under 3.5 m
  by FFT and above by the 64 highest bank waves. In a gale the 64 highest crowd round the peak (80 m), so the bank's
  waves of about 3.5 to 25 m may be neither drawn nor in the squares: a big wave's back would lack its chop. Not
  measured yet; experiment #1102.
- **Behind, maybe: the spectrum's shape.** Ours is hand-made (`SeaWaves.WindSea`: x^2.2 below the peak, a narrow
  bell above, a cosine spread); its tail is close to the usual one, but it has no JONSWAP peak sharpening and no fetch
  knob. Whether that shows is a question; experiment #1103.
- **Not for us, a pure FFT ocean for the big waves.** Against D3 (one function a boat floats on and the eye sees) at
  our cost; and it would lose the wave bank's memory of the wind (D12).

## Experiments

- #1102: are the 3.5 to 40 m waves missing from the drawn sea in a gale, and would a fourth small-wave square fill them?
- #1103: does JONSWAP read better than our hand-shaped spectrum at the same height and peak?
