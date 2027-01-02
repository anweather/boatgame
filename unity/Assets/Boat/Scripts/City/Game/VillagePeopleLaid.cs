using System.Collections.Generic;
using UnityEngine;

// A village's new day put up a part a picture (brief 638), the half of VillagePeople that does it: while the animals, the crowd and the talk of the new day are made, one a picture, everybody goes on by the old one; then all go over in one picture, a body near by kept and only its life begun anew, the old animals drawn till the new ones stand, and what is left over is let go one a picture. MetFirst is the worker's share: what the thread that draws would else have met for the first time.
public partial class VillagePeople
{
    Made coming;
    readonly TurnsAhead laying = new();
    readonly Queue<System.Action> leaving = new();
    BeastsDrawn beastsBefore;
    int laidTimes;

    bool Laying => making != null || coming != null;

    void LaysInTurn()
    {
        if (laying.Waiting == 0 && leaving.Count == 0) return;
        if (!GameClock.Scripted && !FrameShare.Now.Begin("VillagePeople.Lays", GameClock.Frame, GameClock.WorkerSeconds)) return;
        LaysOne();
        if (!GameClock.Scripted) FrameShare.Now.End(GameClock.WorkerSeconds);
    }

    void LaysOne()
    {
        do
        {
            if (laying.Step()) continue;
            if (leaving.Count == 0) return;
            using (Cost.Of("VillagePeople.Leaves")) leaving.Dequeue()();
        }
        while (GameClock.Scripted);
    }

    void Lays(Made o)
    {
        var steps = new List<System.Action>();
        if (o.herd != null)
            steps.Add(() =>
            {
                using (Cost.Of("VillagePeople.Beasts")) o.beasts = o.apart.Try("the animals drawn", () => Beasts(o));
            });
        if (drawn == null)
            steps.Add(() =>
            {
                using (Cost.Of("VillagePeople.Crowd")) drawn = new VillageCrowd(crowdLook, WholeLook, o.packed, o.bakes, o.alive.life.people, GetsWet, !Shares);
                o.packed = null;
            });
        steps.Add(() =>
        {
            using (Cost.Of("VillagePeople.Lives")) Lives(o);
        });
        steps.Add(() =>
        {
            using (Cost.Of("VillagePeople.Laid")) Laid(o);
        });
        laying.Put($"laid {laidTimes++}", steps);
    }

    void Lives(Made o)
    {
        var before = made;
        before?.talk?.Dispose();
        made = o;
        coming = null;
        if (IsHome && LastBoatInPlay.Wanted) (lastBoat ??= new LastBoatInPlay(transform)).Lives(made.lastBoat);
        var apart = made.apart;
        if (Talks && talkLetters != null && made.alive.Folk != null) made.talk = apart.Try("the talk", () => new VillageTalk(made.alive, made.acting, talkLetters, seed));
        if (Shares) shared.stock = made;
        if (SongPieces.InPlay && made.alive is HomeVillageAlive singing) made.sings = apart.Try("the song", () => new VillageSings(singing, made.talk));
        apart.Try("what else is laid with the people", () => OnLaid(made.alive));
        centre = made.alive.middle;
        Carried();
        if (before?.beasts == null) return;
        beastsBefore?.Dispose();
        beastsBefore = before.beasts;
    }

    void Carried()
    {
        var gone = new List<int>();
        foreach (var (person, body) in bodiesNear)
            if (person >= made.alive.life.people.Count || !body.Becomes(made.alive.life.people[person], made.rows, made.acting, seed)) gone.Add(person);
        foreach (int person in gone)
        {
            var body = bodiesNear[person];
            bodiesNear.Remove(person);
            body.Show(false);
            leaving.Enqueue(body.Dispose);
        }
        laid.Clear();
    }

    void Laid(Made o)
    {
        if (made != o) return;
        if (NewSounds.Ears) o.apart.Try("the sounds of the people living", Hear);
        foreach (var p in o.alive.life.people) VillagerMeshes.Ready(p.row.model);
        if (o.took != null) Debug.Log($"PEOPLE {GetType().Name}: {o.alive.life.people.Count} of them, {o.took}");
        foreach (string line in o.apart.ToSay(GetType().Name, seed)) Debug.LogError(line);
    }

    void BeastsAsTheyWere()
    {
        if (beastsBefore == null) return;
        if (made.beasts != null && !made.beasts.Stands && !Away)
        {
            beastsBefore.Draw(gameObject.layer);
            return;
        }
        if (beastsBefore.Busy) return;
        beastsBefore.Dispose();
        beastsBefore = null;
    }

    static Made MetFirst(Made o, int world)
    {
        o.stools = Stools(o.alive.life);
        o.apart.Try("the people gone through once", () => PeopleReady.Once(o.alive, o.acting, world));
        if (NewSounds.Ears) o.living = o.apart.Try("the places of the people's sounds", () => LivingVillage.Of(o.alive));
        return o;
    }

    static Dictionary<string, CrowdBake> Baked(Dictionary<string, CrowdBake> had, LiveVillage alive, PersonMoves moves, IEnumerable<PersonAct> acts)
    {
        var due = new Dictionary<string, PersonFrame>();
        foreach (var p in alive.life.people)
            if (!had.ContainsKey(p.row.model)) due[p.row.model] = p.frame;
        if (due.Count == 0) return had;
        var models = new List<string>(due.Keys);
        var made = CrowdBakesKept.Of(models.ConvertAll(m => due[m]), moves, acts);
        var all = new Dictionary<string, CrowdBake>(had);
        for (int k = 0; k < made.Length; k++) all[models[k]] = made[k];
        return all;
    }
}
