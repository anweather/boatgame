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
