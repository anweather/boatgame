# B307: which boat lives in which sea, the ship's rows over 12 minutes

`node tools/sailing.mjs table` on 16cdb15b (the hull's wind as far as the sails are down, the user's answer of 2026-11-24): three minutes lying (the ship twelve, her heading held exactly), the sails down, the crew bailing (the ship two at her pumps, 0.12 m3 a stroke), the ports shut; held beam-on, and head to sea by the sea anchor where the boat has one (the raft held there). Each cell: lived, or over and when (s from laid), the largest roll, the most water in her. Every outcome as B288 kept it.

| Boat, lying | a fresh sea | a strong sea | a gale's sea | a great storm's sea | 
|---|---|---|---|---|
| the raft, held beam-on | lived, rolled 20, 0 % water | lived, rolled 23, 0 % water | lived, rolled 55, 0 % water | lived, rolled 41, 0 % water | 
| the raft, held head to sea | lived, rolled 6, 0 % water | lived, rolled 15, 0 % water | lived, rolled 24, 0 % water | lived, rolled 25, 0 % water | 
| the dugout, held beam-on | lived, rolled 38, 21 % water | over at 63 s, rolled 180, 100 % water | over at 4 s, rolled 180, 100 % water | over at 4 s, rolled 180, 100 % water | 
| the dugout, the sea anchor out | lived, rolled 19, 3 % water | lived, rolled 29, 3 % water | lived, rolled 46, 12 % water | over at 5 s, rolled 180, 100 % water | 
| the village canoe, held beam-on | lived, rolled 24, 16 % water | lived, rolled 27, 20 % water | over at 58 s, rolled 180, 100 % water | over at 7 s, rolled 180, 100 % water | 
| the village canoe, the sea anchor out | lived, rolled 10, 4 % water | lived, rolled 21, 14 % water | lived, rolled 15, 8 % water | over at 7 s, rolled 180, 100 % water | 
| the ship, held beam-on | lived, rolled 16, 0 % water | lived, rolled 27, 0 % water | lived, rolled 40, 0 % water | lived, rolled 63, 12 % water | 
| the ship, the sea anchor out | lived, rolled 11, 0 % water | lived, rolled 20, 0 % water | lived, rolled 18, 0 % water | lived, rolled 18, 1 % water |
