# D50. Words belong to the world: people talk at a wave, and the screen tells no one what to press (2026-11-26)

**Status:** Accepted (the user's rulings of 2026-11-26, `docs/work/RULINGS.md`: "The game", and "The user's answers of
2026-11-26 (morning)"). The code has cited this decision from its first day with no record of it; this one was written on
2026-12-22 from those rulings and from what the code does. Amends D7 and D16, whose rule of no words it sets aside. As
built: the rules of talk, in the core (`Scripts/Talk/`, K32; `docs/design/studies/talk-D50/README.md`), and a great
city's street signs (C39). Home's people speak in play since 2026-12-23 behind `-talk` (#1567), off until the user has seen and heard it.

- **Decision:**
  - **Words in the world are welcome, interface text is not.** What a person says, a sign, a name, the chart: yes. A line
    on the screen that says what to press or do: no.
  - **Show first, and few words.** A thing is known by what it shows (a sign carries a thing or a picture); a written word
    only where a picture cannot say it; a person says two short sentences a turn at most.
  - **Talk needs no button** (D7). An open, empty hand raised at a person within 5 m opens it; a second wave ends it, and
    so does walking off. (In play, #1567, tried in its place: the talk lasts while the hand is up, and lowering it ends it once the line is out.) A look alone gets a nod. An empty hand held out toward a place asks the way there.
  - **Only the player spoken to reads the words,** as lettering in the air by the speaker. Everyone else within 14 m hears
    a wordless murmur, in a rhythm that is each city's own.
  - **What they say is their city's own, and never rolled** (D2): a small grammar in the city's voice (`voice.json`, in its
    folder of `docs/design/cities/`), the line picked by the seed, the person and the moment. Distances are in the world's
    own days; a way is two legs, then "ask again at" a landmark.
  - **Unasked, they speak of two things** to a player within 12 m: a danger they see coming, and their own ask. Now and
    then, every 90 s at most, one says in passing why they are about. Where they live they say only when talked to.
  - **Every ask is a person's** (D25). The board is where their tokens hang. A hand that closes on the token a person holds
    out takes the ask; the token given back with the ask done is paid.
  - The distances and times are `TalkSettings`', kept until a playtest says otherwise.
- **Why:** the user: "The big thing I want to avoid is a bunch of text in the user interface like 'press x to row' ... But
  words that fit in world are totally fine." A city needs names to find a way by and people worth stopping for, which a
  picture cannot give; the game is still learned by hands and signs, which a line of prompts would take away.
- **Reopen if:** the lettering is not read in play (too small, too quick, lost against a bright sky); players stand before a
  person and never find the wave; or the words crowd out what the world shows.
