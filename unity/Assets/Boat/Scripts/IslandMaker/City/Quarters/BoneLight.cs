using UnityEngine;

// The light of the bone town's rooms (KitStorey), kind by kind: a house's lower and upper floor, a round hut, a vault, the open try house, each with its door, its lit gut panes and what burns in it, found among the recipe's own glows (KitRoomed.Burn). The rib hall and the skull are open between their bones and are lit as out of doors.
public static class BoneLight
{
    static void Lit(KitRecipe r, Vector3 lo, Vector3 hi, params Vector3[] doors)
    {
        var s = new KitStorey { lo = lo, hi = hi, faces = true };
        s.doors.AddRange(doors);
        r.storeys.Add(s);
    }

    public static void Of(KitRecipe r, SettlementBuilding b)
    {
        float mid = b.wide * 0.5f, floor = BoneParts.Floor;
        switch (b.kit)
        {
            case BoneLandingKit.RibHouse:
                var f = BoneHouses.FrameOf(b);
                float half = f.shell.half - 0.12f;
                Lit(r, new Vector3(f.mid - half, floor, f.room0), new Vector3(f.mid + half, f.tall ? BoneFrame.Level - 0.12f : b.eaves - 0.2f, f.room1), new Vector3(f.door, 1.2f, f.room0));
                if (f.tall) Lit(r, new Vector3(f.mid - half, BoneFrame.Level, f.room0), new Vector3(f.mid + half, b.eaves - 0.2f, f.room1), new Vector3(f.mid, BoneFrame.Level + 1.2f, f.room0));
                break;
            case BoneLandingKit.KelpHut:
                float reach = Mathf.Min(mid, 2.6f) - 0.2f, back = b.deep - reach - 0.23f;
                Lit(r, new Vector3(mid - reach, floor, back - reach), new Vector3(mid + reach, b.eaves - 0.15f, back + reach), new Vector3(mid, 1.2f, back - reach));
                break;
            case BoneLandingKit.TryWorks: Lit(r, new Vector3(0.9f, floor, 1.1f), new Vector3(b.wide - 0.9f, 4.7f, 9.3f), new Vector3(mid, 1.6f, 1.1f), new Vector3(mid, 1.6f, 9.2f)); break;
            case BoneLandingKit.Vault: KitRoomed.Light(r, null, CityLooks.GutPane); return;
        }
        KitRoomed.Burn(r, null, CityLooks.GutPane);
    }
}
