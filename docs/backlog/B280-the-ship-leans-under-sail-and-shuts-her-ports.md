# B280. The ship leans under her sails and shuts her oar ports in a sea, each by a number that can be tuned

**Size:** M · **Milestone:** M1 · **Needs:** B278 · **The user, 2026-11-23** (B279's four answers, on B277's page)

## Goal

The user, on B277's four choices: the roll "is probably fine, let's just leave it for now, parameterize it so we
can change it later"; sails in a strong wind should "lean as they do", and going the wrong way to a strong wind
should be felt in the ship; lids on the oar ports are "a good change", closing "automatically" for now, "but we
have a mechanic so that eventually it's something you need to do"; a great storm's cost is "fine as it is, we'll
tune it later". All four are two-way decisions: make the parameter, decide the value later.

## Build

1. In the core, from B278's branch. **Her roll** is left as it is, and one number in the plan sets how stiff she
   is (it moves her weight's height or her beam's hold, not a force added); at its present value nothing changes.
2. **Sails lean her**: a sail's push acts at its own height, across her as well as along, by one number in the plan
   (0 is today, 1 is a real sail). Set it so that across a fresh wind under all sail she heels 5 to 10 degrees and a
   strong wind across her puts her rail near the water as the warning to take sail in. Her course and speeds stay
   as B270 and B278 left them, or what moved is said.
3. **Oar ports have lids**: open ports under the sea let water in (the danger, with the ports awash as its sign);
   lids shut keep it out and the oars cannot be worked. A setting, on by default: the lids shut themselves when the
   ports would go under and open again in an easier sea; off, a player must shut them (the Unity half, B263).
4. **A great storm's cost** is left as it is; the numbers it turns on (the wind that carries a sail away or puts
   her over) are named in the plan so they can be tuned.
5. B277's weather table made again beside the old one.

## Done when

- The four numbers and the setting named, with their present values, in the log and in the boats' topic file.
- Across a fresh wind under all sail: her heel 5 to 10 degrees; across a strong wind: where the rail meets the
  water and after how long, the sign before the danger.
- Ports: with lids open in the fresh sea, the water taken in a minute; with the setting on, none, and the share of
  time the oars can be worked.
- With every number at its "as today" value: B278's weather table to the line.
- `dotnet test core` and the boats' long tests; the raft's and canoes' `sailing.mjs` lines unchanged.
- The check layers the change touches.

## Not in this task

- The lids drawn or worked by hand, a sail carried away drawn (B263, B261).
