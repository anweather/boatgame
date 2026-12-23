# Joining a project that exists

Do not convert the project. A big move finds no bugs, makes no game better and collides with everybody's work. Bring the page in for one thing, and let the rest come when it is touched anyway.

## 1. Look first (half an hour)

- Where are decisions made? List the components by how many lines they have and how often they change (`git log --format= --name-only | sort | uniq -c | sort -rn`). The ones that are both long and often changed are where a page pays.
- Is there plain C# already? Many projects have a folder of pure sums without calling it that.
- What do people say takes long? Tune where it hurts.

## 2. Choose the first thing

Something that is being worked on this week, that is a rule of the game's own (movement, a crowd, a camera, a spawn, prices), that can be drawn with capsules, and that one argues about. Not the player's whole controller, not anything that leans on rigid bodies, not the network.

## 3. Cut it out in three commits

1. **Move without changing.** The sums go from the component into a plain static class or struct, called from where they were. The game plays the same. Hold it with a test that runs the old and the new on the same inputs, then delete the old.
2. **The page.** Lay a game out with the kit beside the project and copy the parts over (setup.md, section 7), for this one file. Show it to whoever argues about the thing, and let them hold the slider.
3. **What they decided**, with the numbers they kept.

## 4. Then the habit

- The checks 1 to 3 of enforce.md, over the new folder only. Old code is not refused; it is counted.
- Every change to an old component that adds a decision moves that decision out. Nothing else in it.
- After a month look at the list of step 1 again.

## Traps

- **`Time.deltaTime` deep inside.** Find it before cutting: a rule that takes `dt` in one place and reads the clock in another plays differently on the page.
- **`Random` without a seed.** Hand a seed in, or two runs can never be compared.
- **`Vector3 == Vector3`** in Unity is "nearly equal", in a plain stand-in often "equal": make the stand-in do as Unity does.
- **State spread over components.** If two components each hold half of a thing's state, join the state into one struct first. That is usually the real work, and usually the real gain.
- **Serialized fields.** A number a designer set in the Inspector lives in the scene, not in the code: read it out of the scene before you make it a constant, or the feel changes and nobody knows why.
