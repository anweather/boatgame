# D19. Each player is the wave master of their own sea (2026-11-21)

**Status:** Accepted (the user, 2026-11-21, answering X02: "When players are far apart, each should be the wave
master of their domain. When together, we pick one to be the wave master. There will be some drift when the two
wave masters come together and need to reconcile.")

- **Decision:** the sea round a player is that player's **domain**, and their machine is its **wave master**: it
  works out the waves there and the boats on them, and the others take its word for them. Players far apart each
  master their own domain. Players together share one domain with one master, picked by a fixed rule (the host if
  it is among them, else the lowest player number), never by chance (D2).
- **Meeting:** when two domains come together their seas and boats have drifted a little apart (each master ran
  its own sums). The domains merge under the picked master and the other side's sea and boats are eased onto the
  master's over a few seconds (a blend, not a jump), so no boat is thrown or a player tipped off a deck.
- **Parting:** when a player leaves a shared domain past a distance, they become the master of a new one, starting
  from the sea and boats as the old master last had them, so nothing jumps.
- **Still from the seed:** a master's sea is the same sums of the seed, the clock and the wind's past (D3, D11, D12)
  as before; the master only decides whose sums count for the boats and the sea a crew is on. What is far from
  everyone is computed by no one.
- **Why:** players far apart each need their own sea worked out where they are, and the machine that is there
  works it out best and soonest; one master a shared place keeps every boat in it agreeing. The cost is a
  reconcile when domains meet, which the user accepts.
- **Amends:** D3 and D12 ("every machine computes the same sea") for boats and players apart: the sea is still one
  function, but which machine's answer counts is the domain's master's. X02 is decided by this.
- **Built by:** B228 (domains and their masters) and B229 (meeting and parting without a jump), after B145 measures
  today's far-apart drift and B171 gives one list of boats.

## Amended 2026-12-16: a domain's master runs its boats (B228 with B491)

**Status:** Accepted (the user, 2026-12-16, through the curator's questions: "The computer that's there runs the
boat"; a crewless boat far from everyone "sleeps where she lies"; "Yes, a small jump is fine for now", the smooth
handover following as B229). The distances, 2 km to share and 2.5 km to part, stand as a starting number on the
curator's word, named once in the code so they can be tuned after play. Written for B228 (domains and their masters)
and B491 (a friend's boat far from the host sails through reefs, rocks and ice).

**What is true today.** The host runs every boat's physics: the hull in the water, the sail and every strike. Each
other machine only moves and shows a copy (`NetBoat`). But the host makes what a hull can strike only round its own
eye:
- the islands, their ground and their reef, within 3.2 km of it;
- the drifting ice's solids within 320 m of it, and the ice wall within 4 km.

Its sea is its own too: past its own place the waves are capped (B455, B502).

So a friend 5 km off sails over a reef their own screen shows, up a beach, or through a berg. Their boat rides the
host's guess at a sea the host cannot see. Every warning sign there lies, against D2.

**The amendment.** D19 says a domain's master "works out the waves there and the boats on them". This makes that
literal.

- **A boat is run by the master of the domain it is in.** Its physics, its strikes on ground, reef, rock and ice, its
  water and its rig are run by the machine whose player masters that domain. That machine raises the islands and
  the ice round its own player anyway, so the boat meets the ground and ice that player sees. The others show a
  copy, as every machine but the host does today.
  - In the network, the boat's owner moves to the master (Netcode's ownership, with an owner-run transform).
  - A crew member's steering, rowing and bailing go to the boat's owner, not always to the host.
- **Domains.** Players share a domain when they are within **2 km** of each other, as B228's build says. A shared
  domain parts only past **2.5 km**, so two players near the line do not hand their boats back and forth. Domains are
  worked out each second from the players' places, the same on every machine.
- **The master.** The master of a domain is the host if the host is in it, else the lowest player number (D19's fixed
  rule, never chance).
- **Which domain a boat is in.**
  - A boat with crew aboard is in its crew's domain.
  - A boat without crew is in the domain within whose 2 km it lies.
  - A boat in no domain is left asleep where it is, its place kept by the host, until a domain reaches it. This
    follows D19's "what is far from everyone is computed by no one".
- **What stays the host's.** Everything there is only one of stays the host's: the world's clock and weather book,
  the chances and the freak waves' record, saves, doors, the village's mast and the loose things. Only boats and the
  sea under them move to a domain's master. A chance or a rogue that falls on a boat is still decided from the seed
  and the shared clock (D2, D23), whoever runs the boat.
- **Handing a boat over.** When a domain splits or merges, the boat changes owner where she lies. The new owner
  starts from the old owner's last place, speed and rig. B228 may let the boat jump by the network's lag (well
  under a metre at a raft's speed). B229 then eases the two seas and boats together over a few seconds, as D19's
  meeting and parting say.
- **Why not have the host raise the ground and ice round every crewed boat instead** (B491's other road):
  - Raising an island is the heaviest thing the game does. Growing the home island takes 28 s at a start, and
    every island a second or more. The host would carry every player's islands as well as its own.
  - It would still float the far boat on the host's capped sea.
  - D19 already chose the machine that is there.
- **The cost.** A master runs its own domain's boats and nothing else. B228 measures the CPU of a second domain
  on the friend's machine. The host loses the far boats' physics, so its CPU should fall.

**Amends:** D19's "the others take its word for them" now names the boats' physics and strikes, not only the waves;
D1's "the host runs every boat" for boats in another player's domain. **Built by:** B228 (domains, masters, boats
handed over, B491's two-player run of a friend's raft holed on a reef and on ice 5 km from the host), then B229.

## As built (B229, 2026-12-19)

A boat handed between machines is eased, not jumped (`Net/HandoverEase.cs`, `NetBoat.TakeOver` and `GiveUp`): the
machine that takes her starts her where its copy showed her, at her old runner's last going; the machine that gives her
up shows her going on as she went while the copy's stream, about half a metre behind her, catches up, the gap dying away
over 0.6 s. In the two-player `meet` run (an hour apart, then meeting and parting) no frame moves her more than 4 cm past
her going on either machine. The sea is one sum of the seed and the shared clock everywhere, so two masters' seas drift
apart only by what each takes for the sea's strength near its own eye, 1 to 4 cm under her as they met; nothing of the
sea is blended.
