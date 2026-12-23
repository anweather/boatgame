# In their own words (#1567)

**Read [book.html](book.html)** (one file, made for a phone): the 24 of home with their pictures, the 12 of the first landfall, the nine cities. Made by
`dotnet run --project core/Islands -c Release -- spoken-book`, from the text in `docs/design/cities/home/says/` and each city's `says.txt`. Change a line there,
then `node tools/work/voices.mjs`. How a line is chosen: `unity/Assets/Boat/Scripts/Talk/CLAUDE.md`, "Own words".

## What the game cannot know yet

Lines wait, written and tested, for these; until something tells `CrewWatched` of them nobody says them. `VillageTalk.Seen` (Unity) is the place.

- a first fish sold, the raft's hut, a lamp on her, the ship begun, a storm sat out, home without a boat, somebody new brought home, the first landfall, the Door found.

It does tell: gone two days, home with the raft's mast gone, the ship afloat.

## To settle

- **The old net-mender** is a man here, as the near village has it (Isako's brother, Ruma's uncle). His body in the game (`HomeCast`) is an old man's since the parts were joined.
- **Neth and Zer** say the first canoes were bound for the Door and only stopped here for the night. It is new: the song should agree with it.
- **Niloth is expecting,** which nobody says. If the story runs long enough, somebody will have to be born.
