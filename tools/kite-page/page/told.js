// What the weather asks of the game's islands, answered from what the game's C# told (worlds.json).
export function worldsOf({ SkyFaces$, IslandsSeen$, LaneEnds$, IslandBounds$, IslandSeen$, Vector2$ }, worlds) {
  const f = Math.fround, at = ([x, y]) => Vector2$.make(f(x), f(y)), seen = (plan) => IslandSeen$.make(plan), by = new Map(worlds.map((w) => [w.seed, w]));
  const isles = (list) => list.map(([kind, x, y, radius, stretch, turn, rough, reefAt, peak, half, top]) => seen({ kind, half: f(half), peak: f(top), extent: IslandBounds$.make(at([x, y]), ...[radius, stretch, turn, rough, reefAt, peak].map(f)) }));
  for (const w of worlds) Object.assign(w, { at: at(w.place), home: seen({ village: at(w.village), way: at(w.villageWay) }), all: isles(w.isles) });
  SkyFaces$.FillPlan({ Steering: (n) => at(by.get(n).steering), ToTheVillage: (n) => at(by.get(n).toTheVillage), Lane: (n) => LaneEnds$.AsFound(at(by.get(n).lane[0]), at(by.get(n).lane[1]), by.get(n).lane[2]) });
  IslandsSeen$.Fill({
    Home: (n) => by.get(n).home, Village: (i) => i.plan.village, VillageWay: (i) => i.plan.way, Extent: (i) => i.plan.extent, KindOf: (i) => i.plan.kind, Centre: (i) => i.plan.extent.centre, Peak: (i) => i.plan.peak,
    NearInWorld(n, xz, range, into) { into.length = 0; for (const i of by.get(n).all) if (Math.hypot(i.plan.extent.centre.x - xz.x, i.plan.extent.centre.y - xz.y) - i.plan.half <= range) into.push(i); },
  });
  return { stands: (n) => by.get(n).at };
}
