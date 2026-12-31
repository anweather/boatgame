using System.Threading;
using UnityEngine;

// A village's people gone through once by the worker that lays them (brief 638), before the thread that draws meets any of it: their talk, their song, their bodies' steps. The first time costs many times the second, and it all came in the one picture in which a village's day was first shown. Nobody sees what is made here.
public static class PeopleReady
{
    const float Noon = 12f, Dt = 0.02f;
    static int gone;

    public static void Once(LiveVillage alive, PersonActing acting, int seed)
    {
        if (Interlocked.Exchange(ref gone, 1) == 0) GoneThrough(alive, acting, seed);
    }

    public static void GoneThrough(LiveVillage alive, PersonActing acting, int seed)
    {
        float t = alive.SecondsAt(Noon);
        if (alive.Folk != null)
        {
            var talking = new VillageTalking(alive, acting, new SpokenBook());
            var ear = new Hearer { id = 0, at = alive.middle, facing = Vector2.up, waving = true };
            talking.Decide(t, t, new[] { ear });
            for (int i = 0; i < alive.life.people.Count; i++) talking.shown.Now(i, t, Vector3.zero, Dt);
        }
        if (alive is HomeVillageAlive home)
        {
            var sung = new FireSung(home);
            for (int i = 0; i < alive.life.people.Count; i++) sung.Now(i, default, t, Vector3.zero);
        }
        foreach (var p in alive.life.people) new LiveBody(p, acting, seed).Step(alive.life.Now(p, t), t, Dt, Vector3.zero);
    }
}
