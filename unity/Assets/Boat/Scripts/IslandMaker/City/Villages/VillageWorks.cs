using System;
using System.Collections.Generic;
using UnityEngine;

// The rest of what a fishing village laid by rules has (#1596), each thing by a rule of its own read from the ground and from what is already laid, the list and how many of each the hand-made village's (FjordVillage): by the landing the fish store, the smokehouse, two more boat sheds, the landing for boats and their stand, the fish racks on the shingle or the open shore, the net racks, and the gut heap downwind of the homes; behind and beside the cottages their lean-tos and privies; by the meadows the byre, the hay barns, the hay racks and a gate into each meadow; and each home's and the shore's clutter. What the ground will not take is named with why.
public sealed partial class VillageMaker
{
    public const float RackWithin = 30f, NetsWithin = 34f, StoreWithin = 30f, SmokeWithin = 36f, GutWithin = 75f, ByreBeside = 3f, PrivyWithin = 11f, RackLong = 8f, RackWide = 1.4f, GutFromHomes = 14f;
    public const int FishRacks = 5, NetRacks = 2, LeanTos = 4, Privies = 4, Barns = 3, HayRacks = 4, ShoreBoats = 5;

    readonly struct Wanted
    {
        public readonly string name;
        public readonly FjordUse use;
        public readonly Vector2 size;
        public readonly float eaves, pitch, lift;
        public readonly FjordRoof roof;
        public readonly int floors, age;
        public readonly FjordState state;

        public Wanted(string name, FjordUse use, float wide, float deep, float eaves, FjordRoof roof, float pitch, int age, FjordState state, int floors = 1, float lift = 0f)
        {
            this.name = name;
            this.use = use;
            size = new Vector2(wide, deep);
            this.eaves = eaves;
            this.pitch = pitch;
            this.roof = roof;
            this.floors = floors;
            this.age = age;
            this.state = state;
            this.lift = lift;
        }
    }

    bool Build(Wanted w, IEnumerable<(Vector2 at, float turn, Vector2 faces, float score)> places, float gap, bool entered, float dry = 0.5f, float mostWorked = 1.2f)
    {
        var tries = new List<(Vector2 at, float turn, Vector2 faces, float score)>(places);
        tries.Sort((a, b) => b.score.CompareTo(a.score) != 0 ? b.score.CompareTo(a.score) : a.at.x != b.at.x ? a.at.x.CompareTo(b.at.x) : a.at.y.CompareTo(b.at.y));
        foreach (var (at, turn, faces, _) in tries)
        {
            var pad = FjordVillage.PadOn(g, at, w.size, turn, FjordVillage.Rule.OnGround, w.lift);
            if (pad.cut > mostWorked || pad.fill > mostWorked + FjordVillage.FootingHigh + w.lift || !Clear(pad, gap) || !Dry(pad, 0.5f, dry)) continue;
            if (pad.Holds(landing.at, VillageWalk.LandingReach)) continue;
            var door = DoorOn(pad, faces);
            var way = entered ? DoorAt(w.name, pad, door, -1) : null;
            if (way != null && !walk.Reached(way.step)) continue;
            if (!Holds(new[] { pad }, way)) continue;
            plan.buildings.Add(new FjordBuilding(w.name, w.use, pad, w.eaves, w.roof, w.pitch, w.floors, w.age, w.state, door));
            return true;
        }
        return false;
    }

    IEnumerable<Vector2> Round(Vector2 at, float from, float to)
    {
        for (float z = -to; z <= to; z += 2f)
            for (float x = -to; x <= to; x += 2f)
            {
                var d = new Vector2(x, z);
                if (d.magnitude >= from && d.magnitude <= to) yield return at + d;
            }
    }

    IEnumerable<(Vector2 at, float turn, Vector2 faces, float score)> ByTheLanding(float from, float to, Func<Vector2, float> score)
    {
        foreach (var at in Round(landing.at, from, to))
        {
            if (!walk.Reached(at)) continue;
            yield return (at, Turn(landing.seaward), (landing.at - at).normalized, score(at));
        }
    }

    void ByTheShore()
    {
        if (!Build(new Wanted("the fish store", FjordUse.FishStore, 8f, 7f, 4.6f, FjordRoof.Slate, 35f, 70, FjordState.Worn, 2, 0.2f), ByTheLanding(9f, StoreWithin, p => -Vector2.Distance(p, landing.at)), 2f, true, 0.3f))
            LeaveOut("the fish store", $"no dry level ground for it within {StoreWithin:0} m of the landing");
        if (!Build(new Wanted("the smokehouse", FjordUse.Smokehouse, 4f, 4f, 2f, FjordRoof.Turf, 35f, 45, FjordState.Worn), ByTheLanding(12f, SmokeWithin, p => -Vector2.Distance(p, landing.at) - 6f * Vector2.Dot((p - landing.at).normalized, g.Weather)), 3f, true, 0.4f))
            LeaveOut("the smokehouse", $"no dry level ground for it within {SmokeWithin:0} m of the landing");
        int more = 0;
        foreach (var (name, wide, deep, eaves, age, state) in new[] { ("the north boat shed", 9f, 5.5f, 2.2f, 90, FjordState.Sagging), ("the bank shed", 9f, 5f, 2.2f, 110, FjordState.Sagging) })
            foreach (float side in new[] { 17f, -17f, 21f, -21f, 26f, -26f, 32f, -32f })
                if (Shed(side, name, wide, deep, eaves, FjordRoof.Turf, 30f, age, state))
                {
                    more++;
                    break;
                }
        if (more < 2) LeaveOut($"{2 - more} of the four boat sheds", "no room for it on the bank by the slipway");
        Boats();
        Racks();
    }

    void LeaveOut(string what, string why) => leftOut.Add($"{what}: {why}");

    bool Work(FjordWorkKind kind, string name, Vector2 middle, Vector2 along, float length, float width, float high, float room, float over, float gentle = 0.25f)
    {
        var from = middle - along * (length * 0.5f);
        var to = middle + along * (length * 0.5f);
        var strip = new FjordPad(middle, new Vector2(length, Mathf.Max(0.5f, width)), Turn(along), 0f, 0f, 0f, 0f, 0f, Vector2.zero);
        float a = g.Height(from.x, from.y), b = g.Height(to.x, to.y);
        if (Mathf.Abs(a - b) > gentle * length || !Clear(strip, room) || !Dry(strip, 0.2f, over) || strip.Holds(landing.at, VillageWalk.LandingReach) || !walk.Reached(middle)) return false;
        if (doors.Exists(d => strip.Holds(d.step, 1f)) || !Holds(new[] { strip }, null)) return false;
        plan.works.Add(new FjordWork(name, kind, from, to, width, high));
        return true;
    }

    Vector2 Shoreward(Vector2 at)
    {
        var away = Vector2.zero;
        for (float r = 4f; r <= 28f; r += 4f)
            for (int k = 0; k < 16; k++)
            {
                var d = Way(k * 22.5f);
                var p = at + d * r;
                if (g.Height(p.x, p.y) < g.Water - 0.3f) away += d / r;
            }
        return away.sqrMagnitude < 1e-6f ? landing.seaward : away.normalized;
    }

    float ToTheSea(Vector2 at)
    {
        var way = Shoreward(at);
        for (float d = 0f; d <= 30f; d += 1f)
        {
            var p = at + way * d;
            if (g.Height(p.x, p.y) < g.Water) return d;
        }
        return 31f;
    }

    void Boats()
    {
        bool stood = false;
        foreach (var at in Sorted(Round(landing.at, 8f, 34f), p => -ToTheSea(p) - 0.3f * Vector2.Distance(p, landing.at)))
        {
            var sea = Shoreward(at);
            if (stood = Work(FjordWorkKind.BoatStand, "the boat stand", at, new Vector2(-sea.y, sea.x), 14f, 4f, 0f, 1.5f, 0.3f)) break;
        }
        if (!stood) LeaveOut("the boat stand", "no level bank by the landing long enough");
        foreach (float side in new[] { 8f, -8f, 12f, -12f, 18f, -18f })
        {
            var across = new Vector2(-landing.seaward.y, landing.seaward.x);
            var middle = landing.at + across * side;
            for (float d = 0f; d < 20f && g.Height(middle.x, middle.y) > g.Water - 0.3f; d += 0.5f) middle += landing.seaward * 0.5f;
            var from = middle - across * 6f;
            var to = middle + across * 6f;
            if (Mathf.Abs(g.Height(from.x, from.y) - g.Water) > 1.2f || Mathf.Abs(g.Height(to.x, to.y) - g.Water) > 1.2f) continue;
            var strip = new FjordPad(middle, new Vector2(12f, 4f), Turn(across), 0f, 0f, 0f, 0f, 0f, Vector2.zero);
            if (!Clear(strip, 0.3f)) continue;
            plan.works.Add(new FjordWork("the shed landing", FjordWorkKind.Landing, from, to, 4f, 0f));
            return;
        }
        LeaveOut("the shed landing", "the shore by the slipway falls too steeply into the water");
    }

    static List<Vector2> Sorted(IEnumerable<Vector2> places, Func<Vector2, float> score)
    {
        var list = new List<(Vector2 at, float score)>();
        foreach (var p in places) list.Add((p, score(p)));
        list.Sort((a, b) => b.score.CompareTo(a.score) != 0 ? b.score.CompareTo(a.score) : a.at.x != b.at.x ? a.at.x.CompareTo(b.at.x) : a.at.y.CompareTo(b.at.y));
        return list.ConvertAll(l => l.at);
    }

    float Shore(Vector2 p)
    {
        var look = g.Look(p.x, p.y);
        return look.shingle + 0.7f * look.sand + 0.2f * look.mud;
    }

    static readonly string[] Nth = { "first", "second", "third", "fourth", "fifth" };

    void Racks()
    {
        int n = 0, onShore = 0;
        foreach (var at in Sorted(Round(landing.at, 7f, RackWithin), p => 1.5f * Shore(p) - ToTheSea(p) / 12f + (g.Height(p.x, p.y) < g.Water + 0.3f ? -9f : 0f)))
        {
            if (n >= FishRacks) break;
            var sea = Shoreward(at);
            float length = RackLong + 2f * Unit(n, 1, 91);
            if (!Work(FjordWorkKind.FishRack, $"the {Nth[n]} fish rack", at, new Vector2(-sea.y, sea.x), length, RackWide, 2.2f + 0.6f * Unit(n, 2, 91), 1.6f, 0.3f)) continue;
            if (Shore(at) > 0.5f) onShore++;
            n++;
        }
        if (n < FishRacks) LeaveOut($"{FishRacks - n} of the {FishRacks} fish racks", $"no more level dry shore within {RackWithin:0} m of the landing");
        if (n > 0 && onShore == 0) LeaveOut("shingle under the fish racks", $"none within {RackWithin:0} m of the landing stands above the water; they stand on the bank");
        n = 0;
        foreach (var at in Sorted(Round(landing.at, 7f, NetsWithin), p => -Vector2.Distance(p, landing.at) / 10f - ToTheSea(p) / 20f))
        {
            if (n >= NetRacks) break;
            var sea = Shoreward(at);
            if (Work(FjordWorkKind.NetRack, n == 0 ? "the west net rack" : "the east net rack", at, new Vector2(-sea.y, sea.x), 9f, 0.4f, 2.2f, 1.4f, 0.3f)) n++;
        }
        if (n < NetRacks) LeaveOut($"{NetRacks - n} of the {NetRacks} net racks", $"no more level dry bank within {NetsWithin:0} m of the landing");
    }

    void GutHeap()
    {
        var middle = Vector2.zero;
        int homes = 0;
        foreach (var b in plan.buildings)
            if (Home(b))
            {
                middle += b.pad.centre;
                homes++;
            }
        if (homes > 0) middle /= homes;
        foreach (var at in Sorted(Round(landing.at, 10f, GutWithin), p => -Vector2.Dot(p - middle, g.Weather) / 20f - ToTheSea(p) / 8f - Vector2.Distance(p, landing.at) / 40f))
            if (Vector2.Dot(at - middle, g.Weather) < 0f && ToHomes(at) > GutFromHomes && Work(FjordWorkKind.Midden, "the gut heap", at, new Vector2(1f, 0f), 3f, 3f, 0.6f, 1.5f, 0.2f)) return;
        LeaveOut("the gut heap", $"no shore within {GutWithin:0} m of the landing lies downwind of the homes and {GutFromHomes:0} m from each");
    }

    void Outhouses()
    {
        var cottages = plan.buildings.FindAll(b => b.use == FjordUse.Cottage);
        cottages.Sort((a, b) => Unit(Mathf.RoundToInt(a.pad.centre.x), Mathf.RoundToInt(a.pad.centre.y), 101).CompareTo(Unit(Mathf.RoundToInt(b.pad.centre.x), Mathf.RoundToInt(b.pad.centre.y), 101)));
        int leans = 0, privies = 0;
        foreach (var c in cottages)
        {
            var out_ = (c.door - c.pad.centre).normalized;
            if (leans < LeanTos)
                foreach (var side in new[] { -out_, new Vector2(-out_.y, out_.x), new Vector2(out_.y, -out_.x) })
                    if (LeanTo(c, side))
                    {
                        leans++;
                        break;
                    }
        }
        foreach (var b in plan.buildings.FindAll(b => b.use == FjordUse.House))
            if (Privy(b)) privies++;
        foreach (var c in cottages)
            if (privies < Privies && Privy(c)) privies++;
        if (leans < LeanTos) LeaveOut($"{LeanTos - leans} of the {LeanTos} lean-tos", "no cottage's wall has room left for one");
        if (privies < Privies) LeaveOut($"{Privies - privies} of the {Privies} privies", "no reached ground behind the homes has room for one");
    }

    bool LeanTo(FjordBuilding home, Vector2 side)
    {
        bool end = Mathf.Abs(Vector2.Dot(side, home.pad.Along)) > 0.7f;
        float half = end ? home.pad.size.x * 0.5f : home.pad.size.y * 0.5f;
        var size = end ? new Vector2(1.8f, home.pad.size.y * 0.85f) : new Vector2(home.pad.size.x * 0.7f, 1.8f);
        var pad = FjordVillage.PadOn(g, home.pad.centre + side * (half + 0.95f), size, home.pad.turn, FjordVillage.Rule.OnGround);
        if (!Shallow(pad) || pad.fill > 1f || !Dry(pad, 0.5f) || plan.buildings.Exists(b => b.name != home.name && FjordVillage.Overlap(b.pad, pad, 0.8f)) || plan.terraces.Exists(t => FjordVillage.Overlap(t, pad, 0.8f)) || plan.works.Exists(w => FjordVillage.ToLine(new[] { w.from, w.to }, pad.centre) < 3f) || !Holds(new[] { pad }, null)) return false;
        plan.buildings.Add(new FjordBuilding($"{home.name}'s lean-to", FjordUse.Store, pad, 1.55f, FjordRoof.Lean, 20f, 1, 30, FjordState.Worn, DoorOn(pad, side)));
        return true;
    }

    bool Privy(FjordBuilding home)
    {
        var out_ = (home.door - home.pad.centre).normalized;
        var places = new List<(Vector2 at, float turn, Vector2 faces, float score)>();
        foreach (var at in Round(home.pad.centre, home.pad.size.x * 0.5f + 1.5f, home.pad.size.x * 0.5f + PrivyWithin))
            if (walk.Reached(at)) places.Add((at, home.pad.turn, out_, -Vector2.Dot(at - home.pad.centre, out_) / 4f - Vector2.Distance(at, home.pad.centre) / 8f));
        return Build(new Wanted($"{home.name}'s privy", FjordUse.Privy, 1.2f, 1.2f, 1.9f, FjordRoof.Lean, 15f, 40, FjordState.Worn), places, 1f, true);
    }

    void Farmed()
    {
        var meadows = plan.plots.FindAll(p => p.use == FjordUse.HayBarn);
        if (meadows.Count == 0)
        {
            LeaveOut("the byre, the hay barns and the hay racks", "there is no meadow for them");
            return;
        }
        var beside = new List<(Vector2 at, float turn, Vector2 faces, float score)>();
        foreach (var m in meadows)
            for (int i = 0; i < 4; i++)
            {
                var a = m.edge[i];
                var b = m.edge[(i + 1) % 4];
                var along = (b - a).normalized;
                var away = ((a + b) * 0.5f - (m.edge[0] + m.edge[2]) * 0.5f).normalized;
                for (float t = 0.2f; t <= 0.81f; t += 0.1f)
                {
                    var at = Vector2.Lerp(a, b, t) + away * (2.5f + ByreBeside * 0.5f);
                    if (walk.Reached(at)) beside.Add((at, Turn(along), away, -ToHomes(at)));
                }
            }
        if (!Build(new Wanted("the cow byre", FjordUse.Byre, 8f, 5f, 2f, FjordRoof.Turf, 30f, 130, FjordState.Worn), beside, 0.8f, true)) LeaveOut("the byre", "no dry reached ground along a meadow's wall has room for it");
        int barns = 0, racks = 0;
        foreach (var m in meadows)
        {
            var middle = (m.edge[0] + m.edge[2]) * 0.5f;
            var along = (m.edge[1] - m.edge[0]).normalized;
            var across = (m.edge[3] - m.edge[0]).normalized;
            float wide = Vector2.Distance(m.edge[0], m.edge[1]), deep = Vector2.Distance(m.edge[0], m.edge[3]);
            if (barns < Barns && Vector2.Distance(m.edge[0], m.edge[1]) > 20f)
                foreach (float sx in new[] { 1f, -1f })
                {
                    var at = middle + along * (sx * (wide * 0.5f - 5f)) - across * (deep * 0.5f - 4f);
                    if (!Barn($"the {(barns == 0 ? "south" : barns == 1 ? "middle" : "north")} hay barn", at, Turn(along), across)) continue;
                    barns++;
                    break;
                }
            if (racks >= HayRacks) continue;
            var line = middle + across * (deep * 0.2f);
            plan.works.Add(new FjordWork($"{m.name}'s hay rack", FjordWorkKind.HayRack, line - along * (wide * 0.3f), line + along * (wide * 0.3f), 0.5f, 1.7f));
            racks++;
        }
        if (barns < Barns) LeaveOut($"{Barns - barns} of the {Barns} hay barns", "too few large meadows with room and a way in");
        foreach (var m in meadows) MeadowGate(m);
    }

    const float MeadowIn = 3f;

    void MeadowGate(FjordPlot meadow)
    {
        if (doors.Exists(d => FjordVillage.Inside(meadow.edge, d.at))) return;
        var middle = (meadow.edge[0] + meadow.edge[2]) * 0.5f;
        var sides = new List<Vector2>();
        for (int i = 0; i < 4; i++)
        {
            var side = (meadow.edge[i] + meadow.edge[(i + 1) % 4]) * 0.5f;
            sides.Add(side + (middle - side).normalized * MeadowIn);
        }
        foreach (var at in Sorted(sides, p => -walk.ReachAt(p)))
            if (Holds(Array.Empty<FjordPad>(), new Door { name = meadow.name, at = at, step = at, spot = -1 })) return;
        LeaveOut($"a gate into {meadow.name}", "no way reaches it");
    }

    bool Barn(string name, Vector2 at, float turn, Vector2 faces)
    {
        var pad = FjordVillage.PadOn(g, at, new Vector2(7f, 5f), turn, FjordVillage.Rule.OnGround);
        if (!Shallow(pad) || !Dry(pad, 0.5f) || plan.buildings.Exists(b => FjordVillage.Overlap(b.pad, pad, 1f))) return false;
        var door = DoorOn(pad, faces);
        if (!Holds(new[] { pad }, DoorAt(name, pad, door, -1))) return false;
        plan.buildings.Add(new FjordBuilding(name, FjordUse.HayBarn, pad, 3f, FjordRoof.Turf, 32f, 1, 100, FjordState.Worn, door));
        return true;
    }

    void Clutter()
    {
        foreach (var b in plan.buildings.FindAll(Home)) FjordVillage.Household(plan, b);
        foreach (var b in plan.buildings.FindAll(b => b.use is FjordUse.BoatShed or FjordUse.FishStore or FjordUse.Byre or FjordUse.Smokehouse))
        {
            var out_ = (b.door - b.pad.centre).normalized;
            var side = new Vector2(-out_.y, out_.x);
            var things = b.use switch
            {
                FjordUse.BoatShed => new[] { FjordClutterKind.CreelStack, FjordClutterKind.OarStack },
                FjordUse.FishStore => new[] { FjordClutterKind.Barrel, FjordClutterKind.Barrel, FjordClutterKind.Barrel },
                FjordUse.Byre => new[] { FjordClutterKind.Cart, FjordClutterKind.Bucket },
                _ => new[] { FjordClutterKind.Ladder, FjordClutterKind.Woodpile },
            };
            for (int i = 0; i < things.Length; i++) Lay(things[i], b.door + out_ * 1.2f + side * (i % 2 == 0 ? 2.4f + 0.7f * i : -2.4f - 0.7f * i), b.name);
        }
        foreach (var w in plan.works.ToArray())
        {
            var along = (w.to - w.from).normalized;
            var side = new Vector2(-along.y, along.x);
            if (w.kind == FjordWorkKind.NetRack) Lay(FjordClutterKind.NetHeap, w.from - along * 1.2f, w.name);
            else if (w.kind == FjordWorkKind.Midden) Lay(FjordClutterKind.Bucket, w.to + along * 1.5f, w.name);
            else if (w.kind == FjordWorkKind.Slipway)
            {
                Lay(FjordClutterKind.Trestle, w.from + side * 3f, w.name);
                Lay(FjordClutterKind.Anchor, w.from - side * 3f, w.name);
            }
            else if (w.kind == FjordWorkKind.BoatStand)
                for (int i = 0; i < ShoreBoats; i++) Lay(FjordClutterKind.UpturnedBoat, Vector2.Lerp(w.from, w.to, 0.1f + 0.2f * i) + side * (i % 2 == 0 ? 0.7f : -0.7f), w.name);
        }
        foreach (var p in plan.plots)
            if (p.use == FjordUse.HayBarn && Unit(Mathf.RoundToInt(p.edge[0].x), 1, 111) < 0.4f) Lay(FjordClutterKind.StonePile, p.edge[0] + (p.edge[2] - p.edge[0]).normalized * 1.8f, p.name);
    }

    void Lay(FjordClutterKind kind, Vector2 at, string by)
    {
        if (g.Height(at.x, at.y) < g.Water + 0.1f || g.Wet(at.x, at.y) || !FjordVillage.Free(plan, at, 0.3f)) return;
        FjordVillage.Put(plan, kind, at.x, at.y, by);
    }
}
