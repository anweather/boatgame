using System.Collections.Generic;
using UnityEngine;

// The leading marks among the loose things (#1782, behind -leading-marks; LeadingMarks): the tall pole and the white stone made and drawn, the old pair standing at home behind the reef's gap with another pair lying by its stone, the pole a lamp is to hang on, the lamp that falls when its pole is taken up, and which marks standing about make a line.
public partial class LooseThings
{
    readonly List<Vector2> stones = new(), poles = new();

    Loose MakeMark(LooseKind kind, int id, Vector3 at, Quaternion turn)
    {
        bool pole = kind == LooseKind.MarkPole;
        var go = new GameObject(pole ? "Leading mark, the pole" : "Leading mark, the stone");
        go.transform.SetPositionAndRotation(at, turn);
        go.AddComponent<BoxCollider>().size = pole ? new Vector3(LeadingMarks.PoleThick, LeadingMarks.PoleThick, LeadingMarks.PoleLong) : new Vector3(LeadingMarks.StoneWide, LeadingMarks.StoneHigh, LeadingMarks.StoneWide) * 0.9f;
        if (pole)
        {
            PartsDrawn.Draw(go.transform, "Pole", CarriedParts.MarkPole(LeadingMarks.PoleLong, LeadingMarks.PoleThick, LeadingMarks.HeadHigh), BuildingKit.Of(KitLook.Pole));
            var head = PartsDrawn.Draw(go.transform, "Red top", CarriedParts.MarkHead(LeadingMarks.PoleLong, LeadingMarks.HeadWide, LeadingMarks.HeadHigh), BuildingKit.Of(KitLook.Cloth));
            Painted(head, CityLooks.MarkRed);
        }
        else Painted(PartsDrawn.Draw(go.transform, "White stone", CarriedParts.MarkStone(LeadingMarks.StoneWide, LeadingMarks.StoneHigh), BuildingKit.Of(KitLook.Shell)), CityLooks.LimedWhite);
        var x = Add(go.transform, kind, pole ? LeadingMarks.PoleMass : LeadingMarks.StoneMass, pole ? LeadingMarks.PoleThick * 0.5f : LeadingMarks.StoneHigh * 0.5f, id);
        x.Moved = true;
        nextId = Mathf.Max(nextId, id + 1);
        return x;
    }

    static void Painted(Transform part, string look)
    {
        if (global::KitDrawn.Material(look) is not { } paint) return;
        foreach (var r in part.GetComponentsInChildren<MeshRenderer>()) r.sharedMaterial = paint;
    }

    public void MakeMarks(IslandPlan home, int seed)
    {
        if (!LeadingMarks.On || Find(LeadingMarks.FirstId) != null || LeadingMarks.AtHome(home, LeadingMarks.Houses(VillageHomes.Laid, seed)) is not { } place) return;
        var line = place.line;
        float yaw = Mathf.Atan2(line.Seaward.x, line.Seaward.y) * Mathf.Rad2Deg;
        int next = nextId;
        StandAtHome(LooseKind.MarkStone, LeadingMarks.FirstId, OnHome(home, line.near, LeadingMarks.StoneOver), Quaternion.Euler(0f, yaw, 0f));
        StandAtHome(LooseKind.MarkPole, LeadingMarks.FirstId + 1, OnHome(home, line.far, LeadingMarks.PoleOver), LeadingMarks.Upright(yaw));
        var (stone, from, to) = LeadingMarks.SparesBy(line, home.Height);
        PlaceStill(MakeThing(LooseKind.MarkStone, LeadingMarks.FirstId + 2, Vector3.zero, Quaternion.identity), OnHome(home, stone, LeadingMarks.StoneOver), Quaternion.Euler(0f, yaw + 40f, 0f));
        Vector3 a = OnHome(home, from, LeadingMarks.HeadWide * 0.2f), b = OnHome(home, to, LeadingMarks.HeadWide * 0.5f);
        PlaceStill(MakeThing(LooseKind.MarkPole, LeadingMarks.FirstId + 3, Vector3.zero, Quaternion.identity), (a + b) * 0.5f, Quaternion.LookRotation(b - a, Vector3.up));
        nextId = Mathf.Max(next, FirstBundle);
    }

    void StandAtHome(LooseKind kind, int id, Vector3 at, Quaternion turn)
    {
        var x = MakeThing(kind, id, at, turn);
        Stand(x, -1, at, turn);
        x.Moved = false;
    }

    static Vector3 OnHome(IslandPlan home, Vector2 at, float over) => new(at.x, home.Height(at) + over, at.y);

    static float MarkStands(Loose x) => x.IsMarkPole ? LeadingMarks.PoleOver : LeadingMarks.StoneOver;

    Vector3? MarkLooked(ILandCrew s, Transform eye)
    {
        Vector3? best = null;
        float angle = LeadingMarks.HookLooked;
        foreach (var x in All)
        {
            if (x == null || !x.IsMarkPole || x.State != LooseState.Stood || LampOn(x) != null) continue;
            var hook = LeadingMarks.HookAt(x.transform.position, x.transform.rotation);
            var to = hook - eye.position;
            float a = Vector3.Angle(eye.forward, to);
            if (to.magnitude >= s.ArmsReach + LeadingMarks.HookReach || a >= angle) continue;
            (angle, best) = (a, hook);
        }
        return best;
    }

    Loose LampOn(Loose pole)
    {
        foreach (var x in All)
            if (x != null && (x.IsLidLamp || x.IsTorch) && x.State == LooseState.Stood && LeadingMarks.HangsOn(x.transform.position, pole.transform.position, pole.transform.rotation)) return x;
        return null;
    }

    void LampFallsFrom(Loose pole)
    {
        if (!pole.IsMarkPole || pole.State != LooseState.Stood || LampOn(pole) is not { } lamp) return;
        DropAt(lamp, lamp.transform.position, lamp.transform.rotation, Vector3.zero);
    }

    public List<LeadingLine> Leading()
    {
        stones.Clear();
        poles.Clear();
        foreach (var x in All)
        {
            if (x == null || !x.IsMark || x.State != LooseState.Stood) continue;
            var at = World.Of(new Vector2(x.transform.position.x, x.transform.position.z));
            (x.IsMarkPole ? poles : stones).Add(at);
        }
        return LeadingLine.Pairs(stones, poles);
    }

    Put? LampHangs(ILandCrew s, Transform eye, Loose x)
    {
        if (!x.IsLidLamp && !x.IsTorch) return null;
        if (MarkLooked(s, eye) is { } hook)
            return new Put { goes = Goes.Stands, slot = -1, at = hook - Vector3.up * (x.IsLidLamp ? LidLampShape.RingAt : 0f), turn = x.IsTorch ? Torches.Upright(eye.eulerAngles.y) : Quaternion.Euler(0f, eye.eulerAngles.y, 0f) };
        return x.IsLidLamp && MastForALamp(s, eye) is { } mast ? HungOn(mast) : null;
    }
}
