# D69. The Mac's compiled code is kept together in memory (2026-12-28)

**Status:** Accepted (the curator, 2026-12-28, on #1791).

- **Decision:** every Mac build carries a small library of ours that keeps the code Mono compiles while the game runs in one stretch of memory.
  `tools/make/build.mjs` puts it in, and a build it cannot be put in is no build. Windows and the Editor stay as they are.
- **Why the game crashed.** On an Apple chip Mono calls a method that lies far off through a small stub that holds its address, 8 bytes, and
  writes a new address there when the method is first compiled. When those 8 bytes lie across the edge of a 64-byte line, another thread can read
  half of the old address and half of the new, and jump to nowhere. It is the fault described in dotnet/runtime, issue 136582. Mono takes its
  memory wherever the system gives it, so methods lie far from each other and such stubs are many.
- **What the library does.** It answers Mono's requests for memory to compile into (`mmap` with `MAP_JIT` and no place asked) with the next free
  place from 0x800000000 up. The code then lies close enough for most calls to go straight, with no stub, and all in one block of 4 GB, so the two halves
  of an old and a new address cannot make a wrong one: the top half is the same. A request that cannot be met there is met as before.
  - macOS lets a library take another's place like this only when the main program itself is linked to it. So the main program is linked again
    from the source Unity gives with its player, six lines, and the app is signed (`tools/make/code-together.mjs`).
- **How sure it is.** The game's own crash (three in four days in December) was never made to happen on purpose, with the library or without: 0 of 59
  starts fell without it. It was caught by chance on 28 December, on a build without the library, in a run made for another fault. The address it jumped to fits
  this cause and does not prove it. The proof is beside the game:

  | | without | with |
  |---|---|---|
  | a small test host on the game's own Mono, laid out to provoke the fault: runs that fell | 100 of 100 | 0 of 100 |
  | one start of the game: stubs for far calls | 149,943 | 4,670 |
  | the same start: stubs seen rewritten | 1,944 | 0 |

  With it 30 of 30 starts reached the dock, the worlds are the same to the last digit, and neither the start nor the frame rate changed. **Only one
  Mac was tried:** an M2 Pro with macOS 15. On an Intel Mac the library does nothing: that Mono, as its code reads, has no such stubs.
- **The hang at quitting is another fault,** seen once: the low work's threads are now told to stop and woken as a build quits, which takes away its likely ground.
  In 85 quits it hung neither with that nor without, so it is not shown to be gone.
- **Why not IL2CPP,** which compiles nothing while the game runs: it does not make the same world. Of twelve islands made in both players none came out equal to
  Mono's, since Mono rounds its sums later. Friends on a Mac and a PC would not stand on the same ground, unless everybody moved to it. The numbers are on #1791.
- **After a Unity update, look at these,** in this order:
  1. The build. It stops by itself when Unity's main program is not the one known, or when Mono no longer asks `mmap` for its memory.
  2. `node tools/check/guards.mjs code-together` on the new build: it starts the game and is red when compiled code lies anywhere else, or when none is found.
     This is the one that sees a Mono that no longer asks with `MAP_JIT`.
  3. Whether Unity's notes, or dotnet/runtime, issue 136582, say that the fault is mended. Then the library can go.
- **Reopen if:** the game crashes again on a jump to nowhere with the library in it, a new macOS refuses it, the Mac's app is to be signed with a developer's own
  name (the test host was let do it under a hardened runtime; the game was not tried), or Unity leaves Mono.
