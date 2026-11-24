// The golden limits (T43): a region of a picture moves past a mean CIE76 delta E of 3.5 or a 95th percentile of 14, times a view's loose=; shared by the golden views (tools/check/golden.mjs) and any two takes of a views file (tools/views/views.mjs compare).
export const limits = { mean: 3.5, p95: 14 };
