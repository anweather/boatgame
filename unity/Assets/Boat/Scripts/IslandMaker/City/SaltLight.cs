using UnityEngine;
using static SaltQuarterKit;
using static SaltCourtHouses;
using static SaltGates;

// The light of the white salt city's rooms (KitStorey), kind by kind: a court house's front rooms and its great room each lit from the open court between them, its upper room from the roof, a raker's vault from its one door, the works from their open sides; what burns in each is found among the recipe's own glows (KitRoomed.Burn). The courts themselves are out of doors.
public static class SaltLight
{
    const float Hall = 15.6f;

    static Vector3 V(float x, float y, float z) => new(x, y, z);

    static void Lit(KitRecipe r, Vector3 lo, Vector3 hi, params Vector3[] doors)
    {
        var s = new KitStorey { lo = lo, hi = hi, faces = true };
        s.doors.AddRange(doors);
        r.storeys.Add(s);
    }

    static void Day(KitRecipe r, params Vector3[] openings)
    {
        foreach (var o in openings) r.storeys[^1].Open((o, 1f));
    }

    public static void Of(KitRecipe r, SettlementBuilding h)
    {
        float w = h.wide, d = h.deep;
        switch (h.kit)
        {
            case House or Shop:
                var c = new CourtPlan(h);
                float t = c.t, arch = Mathf.Min(c.split - t - 0.7f, 3.5f), set = c.back + 1.4f;
                Lit(r, V(t, 0f, t), V(w - t, Roof - 0.2f, c.front), c.shop ? new[] { V(w * 0.3f, 1.4f, t), V(w * 0.7f, 1.4f, t) } : new[] { V((t + c.passage + w - t) * 0.5f, 1.2f, c.front), V(t + 0.76f, 1.2f, c.front) });
                Lit(r, V(t, 0f, c.back + c.ti), V(w - t, Roof - 0.2f, d - t), V((t + c.split) * 0.5f, 1.5f, c.back + c.ti), V((t + c.split) * 0.5f + arch * 0.3f, 1.2f, c.back + c.ti));
                Day(r, V((t + c.split) * 0.5f - arch * 0.3f, 1.9f, c.back + c.ti), V((t + c.split) * 0.5f, 2.2f, c.back + c.ti), V((t + c.split) * 0.5f + arch * 0.3f, 1.9f, c.back + c.ti));
                if (c.tall) Lit(r, V(t, Roof, set), V(w - t, Roof + 2.5f, d - t), V(w * 0.62f, Roof + 1.2f, set));
                break;
            case Vault: Lit(r, V(0.36f, 0f, 1.85f), V(w - 0.36f, 4.4f, d - 0.42f), r.doors[0].at + Vector3.up * 1.1f); break;
            case Works when h.household.use == GlassHouse: Lit(r, V(0.5f, 0f, 0.5f), V(w - 0.5f, 6.2f, d - 0.5f), V(w * 0.5f, 1.2f, 0.6f), V(w * 0.5f, 1.2f, d - 0.6f)); break;
            case Works when h.household.use == Barn:
                Lit(r, V(0.6f, 0f, 0.6f), V(w - 0.6f, 3.1f, d - 0.6f), V(w * 0.5f, 1.4f, 0.6f));
                Lit(r, V(0.6f, 3.4f, 0.6f), V(w - 0.6f, 7f, d - 0.6f), V(w * 0.5f, 4.6f, 0.6f));
                break;
            case Works when h.household.use is Salting: Lit(r, V(0.55f, 0f, 0.3f), V(w - 0.55f, 6f, d - 0.3f), V(w - 0.6f, 1.4f, d * 0.25f), V(0.6f, 1.4f, d * 0.7f)); break;
            case Works: Lit(r, V(0.5f, 0f, 0.2f), V(w - 0.5f, 4.9f, d - 0.2f), V(w * 0.5f, 1.4f, 0.2f), V(w * 0.5f, 3.6f, d * 0.48f)); break;
            case Gate when h.household.use == SeaGate: Lit(r, V(0.5f, GateRoom, 0.5f), V(w - 0.5f, 10.3f, d - 0.5f), V(w * 0.5f, GateRoom + 1.6f, 0.6f), V(w * 0.5f, GateRoom + 1.6f, d - 0.6f)); break;
            case Cistern:
                Lit(r, V(0.6f, -0.8f, 0.6f), V(w - 0.6f, 7.6f, w - 0.6f), V(w * 0.5f, 1.5f, 0.6f), V(w - 0.6f, 1.5f, w * 0.5f));
                Day(r, V(w * 0.5f, 7.4f, w * 0.5f), V(0.7f, 1.9f, w * 0.5f), V(w * 0.5f, 1.9f, w - 0.7f), V(w - 0.7f, 1.9f, w * 0.5f));
                break;
            case Store:
                var m = SaltStore.Middle;
                Lit(r, m + V(-Hall, 0f, -Hall), m + V(Hall, SaltStore.Two - 0.2f, Hall), m + V(0f, 2.4f, -Hall), m + V(-Hall, 2f, 0f));
                Day(r, m + V(-1.6f, 3.4f, -Hall), m + V(1.6f, 3.4f, -Hall), m + V(-Hall, 3f, 0f), m + V(0f, SaltStore.Two - 0.4f, 0f));
                break;
        }
        KitRoomed.Burn(r);
    }
}
