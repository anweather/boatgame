using System.Collections.Generic;
using UnityEngine;

// The whole castle island (#1823): its land, what grows on it, what people built, and every firm thing on it. One is made for all who ask; it takes a few seconds.
public sealed class CastleIsle : ICastleBuilt
{
    public readonly CastleIsleLand land = new();
    public readonly CastleKeep keep;
    public readonly CastleWoods woods;
    public readonly CastleCover cover;
    public readonly List<(string name, CastleShape shape)> built = new(), waters = new();

    public IReadOnlyList<(string name, CastleShape shape)> Built => built;
    public IReadOnlyList<(string name, CastleShape shape)> Waters => waters;

    public CastleIsle()
    {
        keep = new CastleKeep(land.Height);
        built.Add(("castle", keep.near));
        built.Add(("castlefine", keep.near.fine));
        for (int k = 0; k < CastleFields.Rows; k++)
        {
            built.Add(($"terraces{k}", land.fields.banks[k]));
            built.Add(($"farterraces{k}", land.fields.far[k]));
        }
        built.Add(("spouts", land.fields.spouts));
        built.Add(("channel", land.waters.edge));
        waters.Add(("paddies", land.fields.water));
        waters.Add(("notches", land.fields.notches));
        waters.Add(("streams", land.waters.shown));
        Settle();
        woods = new CastleWoods(land, Taken);
        cover = new CastleCover(land, woods);
    }

    public const float FieldsNear = 62f;

    public static float SeenFrom(string name) => name.StartsWith("farterraces") ? FieldsNear : 0f;

    public static float SeenTo(string name) => name switch { "castlefine" => 48f, "spouts" => 80f, "rooms" => 70f, "hillsteps" => 120f, "steps" => 130f, "lanterns" => 130f, "tea" => 420f, "pond" => 420f, _ => name.StartsWith("terraces") ? FieldsNear : name.StartsWith("gates") ? 700f : 1e9f };

    public readonly List<(Vector3 at, float reach)> lamps = new();

    CastleShape Of(string name)
    {
        foreach (var b in built) if (b.name == name) return b.shape;
        built.Add((name, new CastleShape()));
        return built[^1].shape;
    }

    public CastleShape far;

    void Settle()
    {
        var plan = land.plan;
        var houses = new CastleHouses(land, lamps);
        foreach (var p in plan.plots)
            if (p.retainer) houses.Retainer(Of($"retainers{p.seed % 2}"), p);
            else houses.Town(Of($"village{Mathf.FloorToInt((p.at.y + 230f) / 28f)}"), p);
        var toShrine = plan.Of("the shrine").at - CastleIslePlan.SeaGate;
        built.Add(("seagate", CastleGates.Sea(land.Height(CastleIslePlan.SeaGate), Mathf.Atan2(toShrine.y, toShrine.x) * Mathf.Rad2Deg - 90f)));
        var gates = CastleGates.Tunnel(land, lamps, p => Crossed(p) || Joined(p, plan.Way("the high way"), 2.6f));
        for (int k = 0; k < gates.Count; k++) if (gates[k].at.Count > 0) built.Add(($"gates{k}", gates[k]));
        foreach (var w in plan.ways)
            if (w.name != "the ridge way" && w.name != "the mountain way") CastleSmall.Steps(Of("steps"), w, k => Crossed(w.at[k]) || Under(w, k));
            else CastleSmall.Steps(Of("hillsteps"), w, k => Crossed(w.at[k]));
        foreach (var c in land.waters.crossings)
        {
            float a = Mathf.Max(0f, c.station - 3.5f), b = Mathf.Min(c.way.at.Length - 1f, c.station + 3.5f);
            Vector2 from = c.at + c.along * (a - c.station), to = c.at + c.along * (b - c.station);
            CastleSmall.Planks(Of("bridges"), new Vector3(from.x, c.way.HighAt(a) + 0.02f, from.y), new Vector3(to.x, c.way.HighAt(b) + 0.02f, to.y), c.way.half + 0.1f);
        }
        var toWest = CastleSites.Free(plan, "the shrine", new Vector2(-1f, 0.2f));
        houses.Shrine(Of("shrine"), CastleSites.Foot(plan, "the shrine", toWest, 8.2f), CastleSites.Faces(-toWest));
        var up = CastleSites.Free(plan, "the temple", new Vector2(-1f, -0.4f));
        houses.Temple(Of("temple"), CastleSites.Foot(plan, "the temple", up, 7.4f), CastleSites.Faces(-up));
        var aside = new Vector2(-up.y, up.x);
        houses.Tower(Of("temple"), CastleSites.Foot(plan, "the temple", (aside * 0.95f + up * 0.35f).normalized, 11.5f), CastleSites.Faces(-up));
        var over = CastlePond.At - plan.Of("the tea room").at;
        houses.TeaRoom(Of("tea"), CastleSites.Foot(plan, "the tea room", -over.normalized, 5f), CastleSites.Faces(over.normalized));
        far = CastleFar.Make(land);
        CastleFar.Holy(far, CastleSites.Foot(plan, "the shrine", toWest, 8.2f), CastleSites.Faces(-toWest), CastleSites.Foot(plan, "the temple", up, 7.4f), CastleSites.Faces(-up), CastleSites.Foot(plan, "the temple", (aside * 0.95f + up * 0.35f).normalized, 11.5f));
        CastleSites.Pond(Of("pond"), land, lamps);
        CastleSites.Landing(Of("landing"), land, lamps);
        CastleSites.Lights(Of("lanterns"), this);
        CastleSites.Rocks(Of("rocks"), land, Taken);
        CastleSites.Court(Of("court"), lamps);
        var rooms = Of("rooms");
        rooms.Frame(new Vector3(CastleKeep.Middle.x + CastleKeep.KeepAt.x, CastleIslePlan.CourtHigh, CastleKeep.Middle.y + CastleKeep.KeepAt.z));
        CastleKeep.Rooms(rooms);
        CastleRooms.Furnish(rooms, lamps);
    }

    public IEnumerable<CastleSolid> Solids()
    {
        foreach (var b in built)
            foreach (var s in b.shape.solids) yield return s;
        foreach (var t in woods.all)
            if (t.when != CastleWoods.Before && CastlePlants.Stem(t.tree) > 0f) yield return new CastleSolid { x = t.at.x, z = t.at.z, halfX = CastlePlants.Stem(t.tree) * t.size, halfZ = CastlePlants.Stem(t.tree) * t.size, low = t.at.y - 1f, high = t.at.y + 3f };
    }

    public static float[] Told(IEnumerable<CastleSolid> solids)
    {
        var all = new List<float>();
        foreach (var s in solids) all.AddRange(new[] { s.x, s.z, s.halfX, s.halfZ, s.cos, s.sin, s.low, s.high, s.rise });
        return all.ToArray();
    }

    bool Under(CastleIsleWay w, int k)
    {
        foreach (var o in land.plan.ways)
        {
            if (o == w) return false;
            if (o.Off(w.at[k], out _) < o.half + w.half + 0.3f) return true;
        }
        return false;
    }

    bool Joined(Vector2 p, CastleIsleWay own, float room)
    {
        foreach (var w in land.plan.ways) if (w != own && w.Off(p, out _) < w.half + room) return true;
        foreach (var q in land.plan.places) if (q.radius > 0f && (q.at - p).magnitude < q.radius * 0.7f) return true;
        return false;
    }

    public bool Crossed(Vector2 p)
    {
        foreach (var c in land.waters.crossings) if ((c.at - p).magnitude < 3.8f) return true;
        return false;
    }

    public bool Taken(Vector2 p, float round)
    {
        var plan = land.plan;
        if (p.x > CastleIslePlan.CourtMin.x - 7f && p.x < CastleIslePlan.CourtMax.x + 7f && p.y > CastleIslePlan.CourtMin.y - 9f && p.y < CastleIslePlan.CourtMax.y + 7f) return !(p.x > CastleIslePlan.CourtMin.x + 4f && p.x < CastleIslePlan.CourtMax.x - 4f && p.y > CastleIslePlan.CourtMin.y + 4f && p.y < CastleIslePlan.CourtMax.y - 4f) || round > 2f || (p - CastleIslePlan.Keep).magnitude < 17f;
        if (CastlePond.Off(p) < round * 0.4f) return true;
        foreach (var q in plan.places)
            if ((p - q.at).magnitude < q.radius + round - 0.8f && q.name != "the pond") return true;
        foreach (var w in plan.ways)
            if (w.Off(p, out _) < w.half + round * 0.62f + 0.35f) return true;
        foreach (var q in plan.plots) if (q.Off(p) < round * 0.8f) return true;
        return land.fields.Holds(p, round);
    }
}
