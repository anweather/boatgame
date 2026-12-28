// Linked to the Mac player's own main program: Mono's memory for compiled code is asked for in one stretch, so that its calls are near and need no address rewritten under a running thread (#1791)
#include <stdatomic.h>
#include <stddef.h>
#include <stdint.h>
#include <sys/mman.h>

#if __arm64__
static const uintptr_t page = 0x4000;
static _Atomic uintptr_t next = 0x800000000;

static void *together(void *at, size_t size, int may, int flags, int file, off_t from) {
  if (at || !(flags & MAP_JIT)) return mmap(at, size, may, flags, file, from);
  void *got = mmap((void *)atomic_fetch_add(&next, (size + page - 1) & ~(page - 1)), size, may, flags, file, from);
  return got == MAP_FAILED ? mmap(at, size, may, flags, file, from) : got;
}

__attribute__((used, section("__DATA,__interpose"))) static const struct { void *ours, *theirs; } swapped = {(void *)together, (void *)mmap};
#endif
