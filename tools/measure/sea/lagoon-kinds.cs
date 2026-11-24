// The reef's shelter on the other kinds of island (B53): the first atoll, cay and high island with a reef and the first islet near the home island, each one's ground worked out on a 3 m grid and ShoreField made from it, and the share of the open sea's waves on a ring inside the reef and one outside it (out of Play mode is fine).
var list = new System.Collections.Generic.List<IslandPlan>();
IslandPlan.Near(1, IslandPlan.Home(1).centre, 40000f, list);
var r = new System.Text.StringBuilder();
foreach (var kind in new[] { IslandKind.Atoll, IslandKind.Cay, IslandKind.Islet, IslandKind.High })
{
    IslandPlan p = null;
    foreach (var q in list) if (q.kind == kind && (kind == IslandKind.Islet || q.reefAt > 0f) && q.seed != 1) { p = q; break; }
    if (p == null) { r.Append(kind + ": none near\n"); continue; }
    float step = 3f; int n = UnityEngine.Mathf.CeilToInt(p.half * 2f / step) + 1; step = p.half * 2f / (n - 1);
    var h = new float[n * n];
    for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) h[j * n + i] = p.Shape(p.centre + new UnityEngine.Vector2(-p.half + i * step, -p.half + j * step), out _, out _, out _);
    var (cells, ways) = ShoreField.Make(h, n, step, p.reefAt > 0f);
    float Ring(float rad) { float s = 0f; int c = 0; for (int b = 0; b < 72; b++) { float a = b * 5f * UnityEngine.Mathf.Deg2Rad; var at = new UnityEngine.Vector2(UnityEngine.Mathf.Cos(a), UnityEngine.Mathf.Sin(a)) * rad; int i = UnityEngine.Mathf.RoundToInt((at.x + p.half) / step), j = UnityEngine.Mathf.RoundToInt((at.y + p.half) / step); if (i < 0 || j < 0 || i >= n || j >= n || h[j * n + i] >= -0.3f) continue; s += ways[j * n + i].z; c++; } return c > 0 ? s / c : float.NaN; }
    float inside = kind == IslandKind.Islet ? p.radius * 1.6f : kind == IslandKind.Atoll ? p.reefAt * 0.5f : 0.5f * (p.radius + p.reefAt);
    float outside = (p.reefAt > 0f ? p.reefAt : p.radius) * 1.4f + 40f;
    r.Append($"{kind} at {p.centre} (radius {p.radius:0}, reef at {p.reefAt:0}, lagoon {p.lagoon:0.0} m, gap {p.gapWidth:0} m): the open sea's waves inside (ring at {inside:0} m) {Ring(inside):0.00} of outside, outside (ring at {outside:0} m) {Ring(outside):0.00}\n");
}
return r.ToString();
