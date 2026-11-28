# C65: the route printed (the throwaway program behind README.md section 3)

A console against `core/World/World.csproj`, kept here so the numbers can be printed again; not part of the game or the tools.
Put the two files in an empty folder outside the repository, then:

```sh
export PATH=$HOME/.dotnet:$PATH
dotnet build -c Release && dotnet bin/Release/net8.0/route.dll 1 chalk   # or: 13 bone
```

`route.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><Nullable>disable</Nullable><ImplicitUsings>enable</ImplicitUsings></PropertyGroup>
  <ItemGroup><ProjectReference Include="/home/user/boatgame/core/World/World.csproj" /></ItemGroup>
</Project>
```

`Program.cs`:

```cs
using UnityEngine;
int seed = args.Length > 0 ? int.Parse(args[0]) : 1;
var home = IslandPlan.Home(seed); var wreck = IslandPlan.Wreck(seed); var forest = IslandPlan.Forest(seed);
Console.WriteLine($"home centre {home.centre} half {home.half} dock head {home.DockHead}");
Console.WriteLine($"wreck centre {wreck.centre} half {wreck.half}");
Console.WriteLine($"forest centre {forest.centre} half {forest.half}");
var avoid = new List<Vector3>();
foreach (var p in new[] { home, wreck, forest }) avoid.Add(new Vector3(p.centre.x, p.centre.y, p.half));
var placed = IslandLayout.All(seed, avoid);
var ws = WorldSites.Make(seed, placed);
foreach (var key in ws.cityKeys)
{
    var p = placed.First(x => x.key == key);
    Console.WriteLine($"city {ws.NameOf(key)} {ws.ThemeOf(key).id} centre {p.centre} reach {p.recipe.Reach:0} from home {World.Distance(p.centre, home.centre)/1000:0.00} km, from the dock head {World.Distance(p.centre, home.DockHead)/1000:0.00}, from the wreck {World.Distance(p.centre, wreck.centre)/1000:0.00}");
}
string which = args.Length > 1 ? args[1] : "chalk";
int ck = ws.cityKeys.First(k => ws.ThemeOf(k).id == which);
var cp = placed.First(x => x.key == ck);
var shape = IslandMaker.Fitted(cp.recipe, out _);
var sites = IslandMaker.Settle(shape, SiteGrant.City, ws.OrderOf(cp));
var plan = sites.city;
var quayEndW = cp.centre + plan.quayEnd; var quayW = cp.centre + plan.quay;
Console.WriteLine($"{plan.name}: quay {quayW} quay end {quayEndW} seaward {plan.seaward} anchorage {cp.centre + plan.anchorage}");
// obstacles: every placed island's reach disc less 140 (its land and reef) plus 150 m clear; and the three plan islands
var obs = new List<(Vector2 c, float r, string n)>();
foreach (var p in placed) obs.Add((p.centre, p.recipe.Reach - 140f + 150f, ws.NameOf(p.key)));
obs.Add((home.centre, home.half, "home")); obs.Add((wreck.centre, wreck.half, "wreck")); obs.Add((forest.centre, forest.half, "forest"));
Vector2 from = wreck.centre; // grid A*
Vector2 start = home.DockHead, goal = cp.centre + plan.quayEnd + plan.seaward.normalized * 60f;
foreach (var (label, a) in new[] { ("dock head", home.DockHead), ("wreck", wreck.centre) })
{
    float straight = (goal - a).magnitude;
    var crossed = obs.Where(o => o.n != plan.name && o.n != "home" && o.n != "wreck" && SegDist(a, goal, o.c) < o.r).Select(o => o.n).ToList();
    Console.WriteLine($"from the {label} {a} to off the quay's end {goal}: straight {straight/1000:0.00} km; islands' reach crossed on the straight line: {string.Join(", ", crossed)}");
}
// A* on a 100 m grid
float cell = 100f;
Vector2 lo = Vector2.Min(start, goal) - new Vector2(8000, 8000), hi = Vector2.Max(start, goal) + new Vector2(8000, 8000);
int nx = (int)((hi.x - lo.x) / cell), nz = (int)((hi.y - lo.y) / cell);
var near = obs.Where(o => o.c.x > lo.x - 4000 && o.c.x < hi.x + 4000 && o.c.y > lo.y - 4000 && o.c.y < hi.y + 4000).ToList();
var shapes = new Dictionary<string, (Vector2 c, IslandShape s)>();
foreach (var p in placed.Where(p => near.Any(o => o.c == p.centre))) shapes[ws.NameOf(p.key)] = (p.centre, p.key == ck ? shape : IslandMaker.Fitted(p.recipe, out _));
bool Blocked(Vector2 w)
{
    foreach (var o in near)
    {
        if ((w - o.c).magnitude > o.r) continue;
        if (shapes.TryGetValue(o.n, out var sh)) { if (Shoal(sh.s, w - sh.c)) return true; }
        else if (o.n == "home") { if (home.Height(w) > -3f || Ring(home, w)) return true; }
        else if (o.n == "wreck") { if (wreck.Height(w) > -3f || Ring(wreck, w)) return true; }
        else if (o.n == "forest") { if (forest.Height(w) > -3f || Ring(forest, w)) return true; }
    }
    return false;
}
bool Ring(IslandPlan p, Vector2 w) { for (int k = 0; k < 8; k++) { var d = 120f * new Vector2(Mathf.Cos(k * 0.785f), Mathf.Sin(k * 0.785f)); if (p.Height(w + d) > -3f) return true; } return false; }
bool Shoal(IslandShape s, Vector2 l) { if (s.Height(l) > -3f) return true; for (int k = 0; k < 8; k++) { var d = 120f * new Vector2(Mathf.Cos(k * 0.785f), Mathf.Sin(k * 0.785f)); if (s.Height(l + d) > -3f) return true; } return false; }
var blocked = new bool[nx, nz];
System.Threading.Tasks.Parallel.For(0, nx, i => { for (int j = 0; j < nz; j++) blocked[i, j] = Blocked(lo + new Vector2((i + 0.5f) * cell, (j + 0.5f) * cell)); });
(int, int) C(Vector2 w) => ((int)((w.x - lo.x) / cell), (int)((w.y - lo.y) / cell));
var (si, sj) = C(start + (start - home.centre).normalized * 150f); var (gi, gj) = C(goal);
blocked[si, sj] = false; blocked[gi, gj] = false;
for (int i = gi - 3; i <= gi + 3; i++) for (int j = gj - 3; j <= gj + 3; j++) if ((new Vector2(i - gi, j - gj)).magnitude <= 3) { var w = lo + new Vector2((i + 0.5f) * cell, (j + 0.5f) * cell); if (shape.Height(w - cp.centre) < -1f) blocked[i, j] = false; }
var dist = new float[nx, nz]; for (int i = 0; i < nx; i++) for (int j = 0; j < nz; j++) dist[i, j] = float.MaxValue;
var pq = new PriorityQueue<(int, int), float>(); dist[si, sj] = 0; pq.Enqueue((si, sj), 0);
var prev = new Dictionary<(int, int), (int, int)>();
while (pq.Count > 0)
{
    var (i, j) = pq.Dequeue(); if ((i, j) == (gi, gj)) break;
    for (int di = -1; di <= 1; di++) for (int dj = -1; dj <= 1; dj++)
    {
        if (di == 0 && dj == 0) continue; int a = i + di, b = j + dj; if (a < 0 || b < 0 || a >= nx || b >= nz || blocked[a, b]) continue;
        float nd = dist[i, j] + cell * Mathf.Sqrt(di * di + dj * dj);
        if (nd < dist[a, b]) { dist[a, b] = nd; prev[(a, b)] = (i, j); float h = (new Vector2(a - gi, b - gj)).magnitude * cell; pq.Enqueue((a, b), nd + h); }
    }
}
Console.WriteLine($"by sea on a 100 m grid, keeping 120 m off any ground shoaler than 3 m: {dist[gi, gj]/1000:0.00} km from 150 m off the dock head to 60 m off the quay's end");
var path = new List<(int, int)>(); var cur = (gi, gj); while (prev.ContainsKey(cur)) { path.Add(cur); cur = prev[cur]; }
path.Reverse();
var passes = new HashSet<string>();
foreach (var (i, j) in path) { var w = lo + new Vector2((i + 0.5f) * cell, (j + 0.5f) * cell); foreach (var o in near) if ((w - o.c).magnitude < o.r - 150f + 600f && o.n != plan.name) passes.Add(o.n); }
Console.WriteLine("islands within 600 m of their land's reach along it: " + string.Join(", ", passes));
// how much of the way lies within the hurry's land reach of land (150 m + 60 s at speed)
foreach (var kn in new[] { 4.35f, 8.2f, 13f })
{
    float v = kn * 0.5144f, ahead = 150f + 60f * v; int within = 0;
    foreach (var (i, j) in path) { var w = lo + new Vector2((i + 0.5f) * cell, (j + 0.5f) * cell); bool close = false; for (int a = -(int)(ahead / cell); a <= (int)(ahead / cell) && !close; a++) for (int b = -(int)(ahead / cell); b <= (int)(ahead / cell) && !close; b++) { int x = i + a, z = j + b; if (x >= 0 && z >= 0 && x < nx && z < nz && blocked[x, z] && (a * a + b * b) * cell * cell <= ahead * ahead) close = true; } if (close) within++; }
    Console.WriteLine($"at {kn} knots ({v:0.00} m/s) the hurry's look ahead {ahead:0} m: {within * cell / 1000f:0.0} km of the {path.Count * cell / 1000f:0.0} km path (counted by cells) has land within that (an upper bound: ahead, not round)");
}
static float SegDist(Vector2 a, Vector2 b, Vector2 p) { var ab = b - a; float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude); return (a + ab * t - p).magnitude; }
```

## Its output on seed 1 (chalk) and seed 13 (bone), 2026-11-28, at 276c89ae

```text
home centre (0.00, 300.00) half 384 dock head (159.41, 325.25)
wreck centre (558.62, 895.38) half 208
forest centre (2695.12, 5763.10) half 600
city Per giant centre (-102282.65, 11169.12) reach 970 from home 102.86 km, from the dock head 103.01, from the wreck 103.35
city Niras cone centre (-71842.64, -36228.84) reach 965 from home 80.60 km, from the dock head 80.75, from the wreck 81.36
city Rik chalk centre (-11471.00, 18858.07) reach 1672 from home 21.82 km, from the dock head 21.88, from the wreck 21.62
city Magoth hulks centre (41539.08, -30087.23) reach 1032 from home 51.47 km, from the dock head 51.35, from the wreck 51.37
city Fan cliff centre (84195.52, 29265.34) reach 1197 from home 89.04 km, from the dock head 88.88, from the wreck 88.32
Rik: quay (-10910.39, 18494.01) quay end (-10885.23, 18477.67) seaward (0.84, -0.54) anchorage (-10851.68, 18455.88)
from the dock head (159.41, 325.25) to off the quay's end (-10834.91, 18444.99): straight 21.19 km; islands' reach crossed on the straight line: 
from the wreck (558.62, 895.38) to off the quay's end (-10834.91, 18444.99): straight 20.92 km; islands' reach crossed on the straight line: 
by sea on a 100 m grid, keeping 120 m off any ground shoaler than 3 m: 22.70 km from 150 m off the dock head to 60 m off the quay's end
islands within 600 m of their land's reach along it: home, wreck
at 4.35 knots (2.24 m/s) the hurry's look ahead 284 m: 0.6 km of the 18.1 km path (counted by cells) has land within that (an upper bound: ahead, not round)
at 8.2 knots (4.22 m/s) the hurry's look ahead 403 m: 0.9 km of the 18.1 km path (counted by cells) has land within that (an upper bound: ahead, not round)
at 13 knots (6.69 m/s) the hurry's look ahead 551 m: 1.3 km of the 18.1 km path (counted by cells) has land within that (an upper bound: ahead, not round)

home centre (0.00, 300.00) half 384 dock head (160.40, 325.40)
wreck centre (559.61, 895.53) half 208
forest centre (2696.11, 5763.25) half 600
city Poras giant centre (-90143.04, 54484.28) reach 798 from home 105.17 km, from the dock head 105.30, from the wreck 105.35
city Tos cliff centre (-47002.59, -11359.98) reach 1568 from home 48.43 km, from the dock head 48.59, from the wreck 49.12
city Rar cone centre (12922.32, 18824.44) reach 1232 from home 22.59 km, from the dock head 22.47, from the wreck 21.78
city Tagol caps centre (48339.70, -29652.75) reach 763 from home 56.87 km, from the dock head 56.74, from the wreck 56.71
city Mawas bone centre (101146.01, 24585.35) reach 1005 from home 104.02 km, from the dock head 103.86, from the wreck 103.34
Mawas: quay (100686.95, 24819.25) quay end (100660.22, 24832.87) seaward (-0.89, 0.45) anchorage (100626.36, 24850.12)
from the dock head (160.40, 325.40) to off the quay's end (100606.76, 24860.11): straight 103.40 km; islands' reach crossed on the straight line: 
from the wreck (559.61, 895.53) to off the quay's end (100606.76, 24860.11): straight 102.88 km; islands' reach crossed on the straight line: Malok, Sas
by sea on a 100 m grid, keeping 120 m off any ground shoaler than 3 m: 110.45 km from 150 m off the dock head to 60 m off the quay's end
islands within 600 m of their land's reach along it: home, wreck, Rak, Nimek, Kara, Sunek, Tor, Tadu, Kahos, Nerul, Ponol, Rath, Matan, Fari, Pera, Vino, Sas, Nigo, Fawa, Radul, Suth
at 4.35 knots (2.24 m/s) the hurry's look ahead 284 m: 10.5 km of the 100.3 km path (counted by cells) has land within that (an upper bound: ahead, not round)
at 8.2 knots (4.22 m/s) the hurry's look ahead 403 m: 14.3 km of the 100.3 km path (counted by cells) has land within that (an upper bound: ahead, not round)
at 13 knots (6.69 m/s) the hurry's look ahead 551 m: 20.5 km of the 100.3 km path (counted by cells) has land within that (an upper bound: ahead, not round)
```
