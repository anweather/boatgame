# D50. Words belong to the world: people talk at a wave, and the screen tells no one what to press (2026-11-26)

**Status:** Accepted (the user's rulings of 2026-11-26, `docs/work/RULINGS.md`: "The game", and "The user's answers of
2026-11-26 (morning)"). The code has cited this decision from its first day with no record of it; this one was written on
2026-12-22 from those rulings and from what the code does. Amends D7 and D16, whose rule of no words it sets aside. As
built: the rules of talk, in the core (`Scripts/Talk/`, K32; `docs/design/studies/talk-D50/README.md`), and a great
city's street signs (C39). Nobody speaks in play yet (#1567).

- **Decision:**
  - **Words in the world are welcome, interface text is not.** What a person says, a sign, a name, the chart: yes. A line
    on the screen that says what to press or do: no.
  - **Show first, and few words.** A thing is known by what it shows (a sign carries a thing or a picture); a written word
    only where a picture cannot say it; a person says two short sentences a turn at most.
  - **Talk needs no button** (D7). An open, empty hand raised at a person within 5 m opens it; a second wave ends it, and
    so does walking off. A look alone gets a nod. An empty hand held out toward a place asks the way there.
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
- **How the words look** (the user, 2026-12-23, having seen four ways on real pictures of the game): *"For dialog, let's go
  option A with text that stands out more. Also check for text clipping behind other models. And keep the scroll text for
  special moments."*
  - **Option A, for all talk:** the words stay in the air beside the speaker's head, larger, each people in its own lettering, a
    soft dark glow behind, word by word with the voice. A capital is never under 2.6 nor over 5 in a hundred of the picture's
    height, and at least 7 to 1 against whatever is behind it; a line stays a third of a second a word after its last word, and a
    second more.
  - **Never hidden, and hiding no face:** nothing in the world stands before the letters, and they lie on no face, the
    speaker's or a friend's. They keep one place for the whole line, inside the picture, and wait at its edge when the speaker
    goes out of view. Through a wall nobody's words are seen.
  - **The scroll, for special moments only:** the words on a piece of the speaker's own cloth, with their people's weave and
    pattern: a job somebody holds out, a line of the old song when it is found, the wright's word when the ship is paid for, and
    her name. Not more than one in ten minutes, never two at once.
  - **Each player's own settings:** the size of words (four steps), how strong the glow is (three), and words under the picture
    with the speaker's name, off unless one turns it on.
  - Whose letters: `tools/words/CREDITS.md`, all under the SIL Open Font License.
- **An arm's length** (the curator's rule of 2026-12-23, on the user's question *"Do we have rules on how close the camera can be
  to the people?"*; the curator may change it): nobody's face is nearer the eye than about 75 cm where there is room. People keep
  it first: who walks goes round or stops at 1.2 m, who stands gives half a step once, who sits leans back. The player is stopped
  by nobody and slides round them, closer only where there is no room. Friends who play are not moved by it. A head the eye has
  come into (35 cm) is not drawn for that eye.
- **One line on the screen that asks** (the user, 2026-12-23, #1667, behind `-sit-together`): *"maybe people can get a message that
  says someone is sitting down to hurry. Do you want to sit too, or some sort of a prompt?"* A friend's sitting down is the one
  thing the world cannot show somebody who is on another island, so it is said at the foot of the picture, in the friend's own
  colour, with the one key that answers it: once for each time they sit, eight seconds, never twice in a minute, never to
  somebody with a rope in hand in a blow or in the water. The same line says who is still up and who got up. No other prompt
  follows from it.
- **Why:** the user: "The big thing I want to avoid is a bunch of text in the user interface like 'press x to row' ... But
  words that fit in world are totally fine." A city needs names to find a way by and people worth stopping for, which a
  picture cannot give; the game is still learned by hands and signs, which a line of prompts would take away.
- **Reopen if:** the lettering is not read in play (too small, too quick, lost against a bright sky); players stand before a
  person and never find the wave; or the words crowd out what the world shows.
