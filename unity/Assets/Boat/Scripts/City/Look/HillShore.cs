using System.Collections.Generic;
using UnityEngine;

// What lies on the trodden ground by a cliff city's quay (707; the ground itself is QuayTrodden): boats drawn up in pairs with their bows to the sea, nets on frames, coils and sacks, boulders the storms left, a cleit or two. Each on ground that is nearly level, dry, and clear of every way, door, square and house, with room to walk round it. The pieces are the cliff town's own (RookeryLandingWorks).
public static class HillShore
{
    public const int Tries = 260, Boats = 7, Frames = 3, Others = 18;
    public const float Over = 60f, Deep = 34f, BoatFrom = 0.75f, BoatTo = 3.4f, Steepest = 0.24f, Dry = 0.7f, Coarse = 0.6f, Apart = 1.4f;
    public const string Boat = "an egg boat";
    const int Salt = 7400;

    static float U(int k, int n) => Seeded.Unit(Salt, k, n);

    public static void Lay(CityPlan plan, CityBlocks blocks, System.Func<Vector2, float> ground, HillLooks looks, HillTies ties)
    {
        if (plan.seaward.sqrMagnitude < 0.5f) return;
        Vector2 sea = plan.seaward.normalized, along = QuayTrodden.Shore(plan);
        var laid = new List<(Vector2 at, float round)>();
        int boats = 0, frames = 0, others = 0;
        for (int k = 0; k < Tries && boats + frames + others < Boats + Frames + Others; k++)
        {
            bool boat = boats < Boats, frame = !boat && frames < Frames;
            var at = plan.quay + along * ((U(k, 1) * 2f - 1f) * Over) - sea * (Deep * U(k, 2) * (boat ? 0.45f : 1f) - (boat ? 4f : 0f));
            float round = boat ? 2.9f : frame ? 1.9f : 0.95f, y = ground(at);
            if (y < Dry || boat && (y < BoatFrom || y > BoatTo) || !Level(ground, at, round, y) || laid.Exists(l => (l.at - at).magnitude < l.round + round + (boat ? -0.6f : Apart)) || !ties.Free(at, y, y - 0.5f, null, round)) continue;
            laid.Add((at, round));
            float turn = Mathf.Atan2(sea.x, sea.y) * Mathf.Rad2Deg + (U(k, 3) - 0.5f) * (boat ? 34f : 300f);
            if (boat)
            {
                bool over = U(k, 4) < 0.35f;
                Stand(ties, looks, RookeryLandingWorks.Boat(k, over, Thing(Boat, k)), new Vector3(at.x, y - (over ? 0f : 0.06f), at.y), turn, new Vector3(1.6f, 0.85f, 5f));
                boats++;
            }
            else if (frame)
            {
                Piece(ties, looks, 5, new Vector3(at.x, y, at.y), turn, k);
                frames++;
            }
            else
            {
                Piece(ties, looks, U(k, 5) < 0.45f ? 6 : U(k, 5) < 0.6f ? 0 : U(k, 5) < 0.8f ? 7 : 3, new Vector3(at.x, y - 0.03f, at.y), turn, k);
                others++;
            }
        }
    }

    static bool Level(System.Func<Vector2, float> ground, Vector2 at, float round, float y)
    {
        for (int k = 0; k < 6; k++)
            if (Mathf.Abs(ground(at + new Vector2(Mathf.Cos(k * 1.047f), Mathf.Sin(k * 1.047f)) * round) - y) > Steepest * round) return false;
        return true;
    }

    static KitRecipe Thing(string what, int seed) => new(RookeryLandingKit.Id, what, BuildingRole.Street, false, 1f, 1f, seed) { coarse = Coarse };

    static void Stand(HillTies ties, HillLooks looks, KitRecipe r, Vector3 at, float turn, Vector3 stops)
    {
        r = r.Restyled(looks.OfItsOwn);
        r.dressed = true;
        foreach (var g in r.grown) g.uvs.Clear();
        ties.Stand(r, at, new List<(Vector3, Vector3, Quaternion)> { (Vector3.up * (stops.y * 0.5f), stops, Quaternion.identity) }, Quaternion.Euler(0f, turn, 0f));
    }

    public static void Piece(HillTies ties, HillLooks looks, int kind, Vector3 at, float turn, int seed)
    {
        var r = Thing(RookeryLandingWorks.YardThing, seed);
        var g = new Grown(r) { thrifty = true };
        Vector3 stops;
        switch (kind)
        {
            case 0: RookeryLandingWorks.Cleit(r, g, seed); stops = new Vector3(1.3f, 1.4f, 1.1f); break;
            case 1: RookeryLandingWorks.Birds(r, g, seed); stops = new Vector3(2f, 1.8f, 0.4f); break;
            case 2: RookeryLandingWorks.Feathers(r, g, seed); stops = new Vector3(1.8f, 1.7f, 0.4f); break;
            case 3: RookeryLandingWorks.Sacks(r, g, seed); stops = new Vector3(1.4f, 0.6f, 1f); break;
            case 4: RookeryLandingWorks.Cistern(r, g, seed); stops = new Vector3(1.2f, 0.75f, 1.1f); break;
            case 5: RookeryLandingWorks.NetFrame(r, g, seed); stops = new Vector3(3.3f, 1.7f, 0.4f); break;
            case 6: RookeryLandingWorks.Boulders(r, g, seed); stops = new Vector3(0.8f, 0.45f, 0.8f); break;
            default: RookeryLandingWorks.Coils(r, g, seed); stops = new Vector3(0.6f, 0.2f, 0.6f); break;
        }
        Stand(ties, looks, r, at, turn, stops);
    }
}
