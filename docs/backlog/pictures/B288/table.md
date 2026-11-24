# Which boat lives in which sea (B288)

`node tools/sailing.mjs table` on `task/B288-which-boat-lives-in-which-sea` (2026-11-23, the PC's second clone; the core only).
Three minutes lying, the sails down, the crew bailing (the canoes one, the ship two), the ship's ports shut; held
beam-on (its turn locked), and head to sea: by its sea anchor where it has one (the canoes 0.5 m2, the ship 7 m2, laid
head to sea with the line streamed ahead, free to swing), the raft held there. Each cell: lived, filled or over and
when (s from laid), the largest roll (degrees), the most water in her (of what she holds). Held cell by cell by
`core/Tests/WhichSeaTests.cs`.

| Boat, lying | a fresh sea | a strong sea | a gale's sea | a great storm's sea | 
|---|---|---|---|---|
| the raft, held beam-on | lived, rolled 20, 0 % water | lived, rolled 23, 0 % water | lived, rolled 55, 0 % water | lived, rolled 41, 0 % water | 
| the raft, held head to sea | lived, rolled 6, 0 % water | lived, rolled 15, 0 % water | lived, rolled 24, 0 % water | lived, rolled 25, 0 % water | 
| the dugout, held beam-on | lived, rolled 38, 21 % water | over at 63 s, rolled 180, 100 % water | over at 4 s, rolled 180, 100 % water | over at 4 s, rolled 180, 10 % water | 
| the dugout, the sea anchor out | lived, rolled 19, 3 % water | lived, rolled 29, 3 % water | lived, rolled 46, 12 % water | over at 5 s, rolled 180, 100 % water | 
| the village canoe, held beam-on | lived, rolled 24, 16 % water | lived, rolled 27, 20 % water | over at 58 s, rolled 180, 100 % water | over at 9 s, rolled 180, 100 % water | 
| the village canoe, the sea anchor out | lived, rolled 10, 4 % water | lived, rolled 21, 14 % water | lived, rolled 15, 8 % water | over at 7 s, rolled 180, 100 % water | 
| the ship, held beam-on | lived, rolled 14, 0 % water | lived, rolled 23, 0 % water | lived, rolled 35, 0 % water | lived, rolled 64, 12 % water | 
| the ship, the sea anchor out | lived, rolled 8, 0 % water | lived, rolled 14, 0 % water | lived, rolled 21, 0 % water | lived, rolled 16, 0 % water |
