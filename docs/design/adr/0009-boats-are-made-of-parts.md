# D9. Boats are made of parts you join, break and mend (2026-11-14)

**Status:** Accepted (in force; built: hulls lashed with beams, a mast that breaks and a spar stepped in its place, and the raft made from its parts on the beach, D16; test in U2)

- **Decision:** players make and change boats from **parts**, not from a
  build menu: hulls, **spars** (a mast or a **beam**), sails, oars, a rudder.
  Parts go together with the hands (D7): you carry a part and let go of it
  where it goes. Not hyper-real: no planking plans, no rigging diagrams. A
  part is a few numbers in the boat's stats (D4), so what you put together is what
  you sail.
  - **Lash** two boats with a spar across them and they move as one craft:
    two canoes and two beams are a catamaran. Each hull keeps its own water,
    sail, oars and crew, all pushing one rigidbody.
  - **Parts break** when the load on them is more than their strength: a
    mast under a full sail across a gale, a beam when the hulls work against
    each other in big seas. Fixed by the numbers, never rolled (D2), and each
    has a warning sign first: the **strain** shown rising, the part flexing and
    creaking.
  - **Mend** with a spare part: a spar let go on a broken mast's step is a new
    mast; another beam strengthens a lashing.
- **What the first slice shows** (`docs/play/2026-11-14-U1-probe.md`):
  two lashed canoes heel 3° where one heels 11°, and sail faster. One beam
  holds in a strong wind (strain 66%) and snaps in a reefed gale, leaving a
  lone canoe heeling 27° and shipping water; two beams hold (70%). A full sail
  across a gale breaks the mast; reefed, it holds.
- **Why:** the user wants boats you can build and change yourselves: nail
  two boats together, take a boat's parts and make it constructable, repair a
  broken mast. Parts make every voyage a chance to change the boat, and give
  storms a fair, readable cost. It's also crew-build's lesson: building with
  your hands is fun with friends.
- **The outrigger canoe** is the same lashing: a canoe and a small float
  (`BoatDesign.Float`) on two booms. In a strong wind it heels 3–5° and the
  booms work at about a quarter of their strength.
- **Next:** parts on the beach to build from (a hull, beams, mast, a float),
  prying a part off to take a
  boat apart, beam strength from the lashing's rope and the spar's wood (U3).
- **Reopen if:** joining feels fiddly at sea, or breaking feels like a
  punishment rather than a story.
