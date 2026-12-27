using UnityEngine;

// A place's people (VillageLife) as those who make way see them (#149, PeopleMakeWay): where the clock has each, whether they walk, and who they are to somebody coming: loaded, at work, sitting, a child.
public sealed class LiveWay : IWayPeople
{
    public readonly VillageLife life;

    public LiveWay(VillageLife life) => this.life = life;

    public int Count => life.people.Count;

    public static bool Child(LivePerson p) => p.row.Age == PersonAge.Child;

    public WayStood At(int i, float t)
    {
        var p = life.people[i];
        var n = life.Where(p, t);
        return new WayStood { at = n.at, turn = n.turn, walks = n.walks, who = Who(n, Child(p)) };
    }

    public static WayWho Who(in LiveNow n, bool child)
    {
        if (!n.seen || n.Abed) return WayWho.Fixed;
        var a = n.act;
        var who = child ? WayWho.Child : 0;
        if (n.walks) return who | (a.thing is PersonThing.Jar or PersonThing.FullBasket or PersonThing.Log ? WayWho.Loaded : WayWho.Walker);
        if (a.Seated || a.posture is Posture.Floor or Posture.KneesUp) return who | (a.atWork ? WayWho.Worker : WayWho.Sitter);
        if (a.atWork || a.posture is Posture.Squat or Posture.Kneel) return who | WayWho.Worker;
        return who | WayWho.Stander;
    }
}
