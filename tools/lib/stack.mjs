// The search behind tools/work/stack.mjs bisect (T21): given n stacked commits, the base passing, and a check that says whether commit i passes, the first commit that fails, trying the last first (one check when all pass), then halving; -1 when the last passes.
export function firstFailing(n, passes) {
  if (n === 0 || passes(n - 1)) return -1;
  let good = -1, bad = n - 1;
  while (bad - good > 1) {
    const mid = (good + bad) >> 1;
    if (passes(mid)) good = mid;
    else bad = mid;
  }
  return bad;
}
