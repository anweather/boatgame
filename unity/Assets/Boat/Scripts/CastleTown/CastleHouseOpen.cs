using System.Collections.Generic;
using UnityEngine;

// Which of the lord's quarters one may walk into (#1824): eight rooms done well and not sixteen alike. On the ground the great hall, the kitchen, the chapel and the armoury; above them the map room and the library; above those the lord's chamber and the nursery. Beside each lie a store room and a passage to its tower, where the household sleeps; every other door is shut, and behind a shut door there is nothing at all.
public enum CastleUse : byte { Shut, Hall, Kitchen, Chapel, Arms, Maps, Books, Lord, Nursery }

public sealed partial class CastleHouse
{
    public const float RoomFrom = 23.3f, WallFrom = Hall + Inner;

    static readonly CastleUse[] Uses =
    {
        CastleUse.Hall, CastleUse.Kitchen, CastleUse.Chapel, CastleUse.Arms,
        CastleUse.Maps, CastleUse.Books, CastleUse.Shut, CastleUse.Shut,
        CastleUse.Lord, CastleUse.Nursery, CastleUse.Shut, CastleUse.Shut,
        CastleUse.Shut, CastleUse.Shut, CastleUse.Shut, CastleUse.Shut,
    };

    public static CastleUse UseOf(int storey, int quarter) => storey is < 0 or >= Storeys ? CastleUse.Shut : Uses[storey * 4 + quarter];

    static bool Open(int storey, int quarter) => UseOf(storey, quarter) != CastleUse.Shut;

    public static Vector2 Turned(int quarter, float x, float z) => quarter switch { 0 => new(x, z), 1 => new(z, -x), 2 => new(-x, -z), _ => new(-z, x) };

    public static string NameOf(CastleUse use) => use switch
    {
        CastleUse.Hall => "the great hall",
        CastleUse.Kitchen => "the kitchen",
        CastleUse.Chapel => "the chapel",
        CastleUse.Arms => "the armoury",
        CastleUse.Maps => "the map room",
        CastleUse.Books => "the library",
        CastleUse.Lord => "the lord's chamber",
        CastleUse.Nursery => "the nursery",
        _ => "",
    };

    public readonly struct Doorway
    {
        public readonly string name;
        public readonly int storey;
        public readonly Vector2 within, beyond;

        public Doorway(string name, int storey, Vector2 within, Vector2 beyond) => (this.name, this.storey, this.within, this.beyond) = (name, storey, within, beyond);
    }

    public static IEnumerable<Doorway> Doorways()
    {
        for (int storey = 0; storey < Storeys; storey++)
            for (int q = 0; q < 4; q++)
            {
                var use = UseOf(storey, q);
                if (use == CastleUse.Shut) continue;
                var (s, quarter, name) = (storey, q, NameOf(use));
                Doorway One(string of, float x, float z, float toX, float toZ) => new(of, s, Turned(quarter, x, z), Turned(quarter, toX, toZ));
                bool hall = use == CastleUse.Hall;
                yield return One($"{name} from the hall", 29.7f, 8.7f, 29.7f, 5.4f);
                if (hall) yield return One($"{name} from the hall, by its gallery", 18.7f, 8.7f, 18.7f, 5.4f);
                if (hall) yield return One($"{name} through its screen", 16.4f, 19f, 13.4f, 19f);
                else yield return One($"{name} from its store", 24.7f, 16.8f, 21.6f, 16.8f);
                if (!hall) yield return One($"the store by {name}", 18.7f, 8.7f, 18.7f, 5.4f);
                yield return One($"the lobby by {name}", 8.8f, 19f, 5.4f, 19f);
                yield return One($"the passage by {name}", 16.8f, 24.6f, 16.8f, 21.6f);
                yield return One($"the passage by {name} from the hall", 8.8f, 30f, 5.4f, 30f);
                Vector2 way = CastleMason.Round(1f, 202.5f);
                yield return One($"the tower by {name}", TowerAt + way.x * 11.4f, TowerAt + way.y * 11.4f, TowerAt + way.x * 15f, TowerAt + way.y * 15f);
            }
    }

    static Vector3 SizeOf(CastleUse use) => use switch
    {
        CastleUse.Hall => new(CastleRoomHall.U, 7.55f, CastleRoomHall.V),
        CastleUse.Kitchen => new(CastleRoomKitchen.U, CastleRoomKitchen.H, CastleRoomKitchen.V),
        CastleUse.Chapel => new(CastleRoomChapel.U, 7.55f, CastleRoomChapel.V),
        CastleUse.Arms => new(CastleRoomArms.U, CastleRoomArms.H, CastleRoomArms.V),
        CastleUse.Maps => new(CastleRoomMaps.U, CastleRoomMaps.H, CastleRoomMaps.V),
        CastleUse.Books => new(CastleRoomBooks.U, 7.55f, CastleRoomBooks.V),
        CastleUse.Lord => new(CastleRoomLord.U, CastleRoomLord.H, CastleRoomLord.V),
        _ => new(CastleRoomNursery.U, CastleRoomNursery.H, CastleRoomNursery.V),
    };

    CastleFit Fitted(string name, Vector3 corner, Vector3 size, bool laid)
    {
        var f = new CastleFit(m, plan, folk, name, corner, size);
        f.room.laid = laid;
        float under = plan.recipe.castle.ground + Base + corner.y;
        f.room.seenLow = new Vector3(plan.middle.x - Half - 1f, under - 0.6f, plan.middle.y - Half - 1f);
        f.room.seenHigh = new Vector3(plan.middle.x + Half + 1f, under + Storey - Floor, plan.middle.y + Half + 1f);
        return f;
    }

    void ToTheTower(CastleRoom room, int quarter)
    {
        Vector2 far = plan.middle + Turned(quarter, TowerAt + TowerOut, TowerAt + TowerOut);
        room.seenLow = new Vector3(Mathf.Min(room.seenLow.x, far.x), room.seenLow.y, Mathf.Min(room.seenLow.z, far.y));
        room.seenHigh = new Vector3(Mathf.Max(room.seenHigh.x, far.x), room.seenHigh.y, Mathf.Max(room.seenHigh.z, far.y));
    }

    void Lived(int storey, int quarter, float y)
    {
        var use = UseOf(storey, quarter);
        if (use == CastleUse.Shut) return;
        var size = SizeOf(use);
        var f = Fitted(NameOf(use), new Vector3(use == CastleUse.Hall ? CastleRoomHall.From : RoomFrom, y, WallFrom), size, true);
        Backed(f, use);
        switch (use)
        {
            case CastleUse.Hall: CastleRoomHall.Lay(f); break;
            case CastleUse.Kitchen: CastleRoomKitchen.Lay(f); break;
            case CastleUse.Chapel: CastleRoomChapel.Lay(f); break;
            case CastleUse.Arms: CastleRoomArms.Lay(f); break;
            case CastleUse.Maps:
                CastleRoomMaps.Lay(f);
                TownInSmall(f);
                break;
            case CastleUse.Books: CastleRoomBooks.Lay(f); break;
            case CastleUse.Lord: CastleRoomLord.Lay(f); break;
            default: CastleRoomNursery.Lay(f); break;
        }
        f.Done();
        f.room.beside = use == CastleUse.Hall ? Lobby(y) : Store(storey, quarter, y);
        Passage(storey, quarter, y);
    }

    static void Backed(CastleFit f, CastleUse use)
    {
        if (use == CastleUse.Hall) return;
        f.Before(2, wide =>
        {
            f.Use(CastleStuff.Plaster, Plaster);
            f.Sheet(-0.1f, wide, 0f, Storey - Floor, 0f);
        });
    }

    CastleRoom Lobby(float y)
    {
        var f = Fitted(CastleFolk.Passing, new Vector3(WallFrom, y, WallFrom), new Vector3(7.3f, 7.5f, 15.4f), false);
        f.Lantern(4f, 2.7f, 9.4f, 7.4f);
        f.Bench(3.6f, 15f, 3f, 180f);
        f.Before(1, _ =>
        {
            f.Use(CastleStuff.Timber, CastleFit.Walnut);
            f.m.Box(5.6f, 9.6f, 1.7f, 1.8f, 0f, 0.06f, CastleMason.Side.Back);
            for (int k = 0; k < 6; k++)
            {
                f.Folds(5.8f + 0.64f * k, 6.2f + 0.64f * k, 0.55f + 0.2f * (k % 2), 1.68f, CastleFit.Shade(CastleFit.Dyes[k % 4], 0.8f), 0.05f, 0.09f, 0.12f);
            }
            f.Bench(7.6f, 0.3f, 3.6f);
        });
        f.Done();
        return f.room;
    }

    CastleRoom Store(int storey, int quarter, float y)
    {
        var f = Fitted(CastleFolk.Passing, new Vector3(WallFrom, y, WallFrom), new Vector3(15.4f, 7.5f, 15.4f), false);
        f.Lantern(11.2f, 2.6f, 6f, 7.4f);
        f.Lantern(8.6f, 2.6f, 11.8f, 7.4f);
        int seed = storey * 4 + quarter;
        for (int k = 0; k < 6; k++) f.Barrel(0.5f + 0.82f * (k % 2), 13.1f + 0.85f * (k / 2), 0.36f, 0.92f);
        f.Barrel(0.9f, 14.4f, 0.34f, 0.86f, 0.92f);
        for (int k = 0; k < 6; k++) f.Sack(2.4f + 0.66f * (k % 3), 14.3f + 0.62f * (k / 3), 0.9f + 0.25f * f.Dice(k, seed));
        for (int k = 0; k < 2; k++) f.Chest(8.4f, 0.5f + 1.1f * k, 0f, 1.25f, k == 1 ? CastleFit.Walnut : CastleFit.Oak);
        f.Barrel(0.5f, 8.6f, 0.36f, 0.92f);
        f.Barrel(1.3f, 8.4f, 0.34f, 0.86f);
        f.Before(2, _ => f.In(11.2f, 0f, 0.04f, 0f, () => f.Shelves(5f, 0.05f, 2.4f, 0.5f, 4, (at, _, r) =>
        {
            for (int k = 0; k < 11; k++)
                if (f.Dice(k, r + seed) < 0.8f) f.Jug(-2.2f + 0.44f * k, at, 0.27f, k % 3 == 0 ? CastleFit.Clay : new Color32(170, 150, 112, 255), 1.1f + 0.4f * f.Dice(k, r + 9));
        }, CastleFit.Oak)));
        f.Bench(6.4f, 9.2f, 2.6f, 90f);
        if (UseOf(storey, quarter) == CastleUse.Books) Behind(f);
        f.Done();
        return f.room;
    }

    void Passage(int storey, int quarter, float y)
    {
        var f = Fitted(CastleFolk.Passing, new Vector3(WallFrom, y, RoomFrom), new Vector3(14f, 7.5f, 14f), false);
        f.Lantern(5.5f, 2.6f, 6.5f, 7.4f);
        f.Lantern(12.5f, 2.6f, 11.8f, 7.4f);
        for (int k = 0; k < 4; k++) f.Bench(0.4f, 1.6f + 2.4f * k, 2f, 90f);
        for (int k = 0; k < 5; k++) f.Chest(4.4f + 1.5f * k, 13.9f, 180f, 1.2f, k % 2 == 0 ? CastleFit.Oak : CastleFit.Walnut);
        f.Table(8f, 6.8f, 2.6f, 1f, 0.76f, null, true);
        f.Laid(8f, 0.765f, 6.8f, 2.2f, storey + quarter);
        ToTheTower(f.room, quarter);
        foreach (float z in new[] { 5.95f, 7.65f }) f.Bench(8f, z, 2.4f);
        f.Done();
        var t = Fitted(CastleFolk.Passing, new Vector3(TowerAt, y, TowerAt), new Vector3(TowerOut, 7.5f, TowerOut), false);
        ToTheTower(t.room, quarter);
        t.Lantern(0f, 2.7f, 0f, 7.4f);
        for (int k = 0; k < 15; k++)
        {
            if (k is 8 or 9) continue;
            Vector2 at = CastleMason.Round(10.6f, k * 24f + 8f);
            t.In(at.x, 0f, at.y, 90f - (k * 24f + 8f) + 180f, () => Pallet(t, k));
        }
        t.Done();
    }

    static void Pallet(CastleFit f, int k)
    {
        f.Wood(CastleFit.Oak);
        f.m.Box(-0.5f, 0.5f, 0.12f, 0.34f, -1f, 1f, CastleMason.Side.Under);
        f.Soft(() =>
        {
            f.Use(CastleStuff.Cloth, CastleFit.Linen);
            f.m.Box(-0.44f, 0.44f, 0.34f, 0.46f, -0.95f, 0.95f, CastleMason.Side.Under);
            f.Use(CastleStuff.Cloth, CastleFit.Shade(CastleFit.Dyes[k % 4], 0.8f));
            f.m.Box(-0.47f, 0.47f, 0.4f, 0.5f, -0.45f, 0.97f, CastleMason.Side.Under);
        });
    }
}
