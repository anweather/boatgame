using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

// A place's animals in play (#99, -village-animals), beside its people (VillagePeople): each frame told where the crew and the people are, posed and written as one mesh on a worker and drawn the frame it is done, one draw and its shadow. At home the hand's few deeds are done here with no new button and told to the crew, the fish that lie are handed over, the dog hears of the sails, is known by whom he knows, and has a body to be stepped over; and the hens' evening goes on for a friend who is at home while whoever keeps the world is not (Watches); and what they are heard to say is asked for by name.
public sealed class BeastsDrawn
{
    public const string Putting = "BeastsDrawn.Put", Asking = "BeastsDrawn.Ask", VisitsKept = "dog.visits.";
    public const long Place = -99;
    public const int Taking = 101, Knowing = 102, Fetching = 103, Loosed = 104;
    public const float SailsEvery = 1f, TellsEvery = 5f, TellsWithin = 40f, Reach = 220f, Settled = 0.25f, StrokeEvery = 1.2f;

    readonly Beasts herd;
    readonly VillageBeasts home;
    readonly HomeVillageAlive alive;
    readonly Material look;
    readonly Vector3 origin;
    readonly string kept;
    AshoreBody written = new(), shown = new();
    Task drawing;
    Mesh mesh;
    Beasts.Seen seen;
    bool touches, pointed, wasClosed, holds;
    VillageBeasts.Touched touched, inReach;
    bool reaches;
    int holding = -1, saysTo = -1, hands;
    int mine = Shared.Me, voicesReady;
    float nextStroke, nextHeld, nextLoose, was = float.NaN, nextSails, nextTell, lastSails;
    readonly SailsWatched sails = new();
    readonly DogKnows knows = new();
    readonly Dictionary<int, int> visits = new();
    readonly HashSet<Loose> fish = new();
    readonly List<BeastCrew> crew = new();
    readonly List<Vector3> others = new();
    readonly List<(int which, int hands, int deed, bool take, int who, Vector2 at, double clock)> told = new();
    readonly GameObject body;
    Vector3 ear;
    readonly HensInPlay evening;

    public Beasts Herd => herd;

    public BeastsDrawn(Beasts herd, LiveVillage village, Material look, int seed, Transform under)
    {
        this.herd = herd;
        this.look = look;
        home = herd as VillageBeasts;
        alive = village as HomeVillageAlive;
        origin = new Vector3(herd.middle.x, 0f, herd.middle.y);
        if (home == null) return;
        kept = VisitsKept + seed;
        knows.visits = GameFolder.GetInt(kept, 0);
        Shared.AnimalSaid += Heard;
        if (home.HensOut != null) evening = new HensInPlay(home);
        body = new GameObject("The old dog's body");
        body.transform.SetParent(under, false);
        var lies = body.AddComponent<CapsuleCollider>();
        lies.direction = 2;
        lies.radius = 0.13f;
        lies.height = 0.85f;
        lies.center = new Vector3(0f, 0.12f, 0f);
        body.SetActive(false);
    }

    public void Dispose()
    {
        drawing?.Wait();
        evening?.Dispose();
        if (home != null) Shared.AnimalSaid -= Heard;
        if (pointed && Crews.Here is { } me) me.LooseAt = null;
        if (mesh != null) Object.Destroy(mesh);
        if (body != null) Object.Destroy(body);
    }

    bool Heard(long island, int which, int about, int deed, bool take, int who, Vector2 at, double clock)
    {
        if (island != Place) return false;
        if (deed == Knowing) visits[who] = about;
        else told.Add((which, about, deed, take, who, at, clock));
        return true;
    }

    static void Tell(int which, int about, int deed, bool take, Vector2 at)
    {
        if (Shared.Joined) Shared.Send.AnimalHand(Place, which, about, deed, take, Shared.Me, at, GameClock.World);
        else Shared.AnimalSaid?.Invoke(Place, which, about, deed, take, Shared.Me, at, GameClock.World);
    }

    public void Sees(in LiveNow n)
    {
        if (n.seen) others.Add(n.at);
    }

    public void Before() => others.Clear();

    public void Step(double world, float t, Camera cam, int layer)
    {
        if (look == null) return;
        var eye = cam.transform.position;
        if ((new Vector2(eye.x, eye.z) - herd.middle).magnitude > Reach + herd.round)
        {
            Released();
            if (home == null || drawing is { IsCompleted: false }) return;
            Crew(cam, eye);
            if (Shared.Keeper && home.SomebodyWithin(crew, Reach + herd.round)) Lives(world, t, eye);
            else
            {
                Errands(world, t);
                TheLoose(world, t);
            }
            return;
        }
        if (drawing == null || drawing.IsCompleted)
        {
            if (drawing != null) Taken();
            Moment(world, t, cam, eye);
            if (GameClock.Scripted && drawing != null)
            {
                drawing.Wait();
                Taken();
            }
        }
        Hands(t);
        if (mesh == null || shown.indices == 0) return;
        var rp = new RenderParams(look) { layer = layer, shadowCastingMode = ShadowCastingMode.On, receiveShadows = true, worldBounds = new Bounds(origin, Vector3.one * (herd.round * 2f + 60f)) };
        Graphics.RenderMesh(rp, mesh, 0, Matrix4x4.Translate(origin));
    }

    void Released()
    {
        reaches = false;
        if (pointed && Crews.Here is { } me) me.LooseAt = null;
        pointed = false;
    }

    public void Watches(double world, float t, Camera cam, Vector3 eye)
    {
        if (evening == null || !Shared.Keeper || drawing is { IsCompleted: false }) return;
        using var cost = Cost.Of(Asking);
        Crew(cam, eye);
        if (!EveningWatch.AnyAtHome(crew, herd.middle, Reach + herd.round)) return;
        told.RemoveAll(d => d.deed == Taking && evening.Hand(d.which, d.who, d.take, d.at, world));
        evening.Step(world, t, crew);
    }

    void Moment(double world, float t, Camera cam, Vector3 eye)
    {
        using var cost = Cost.Of(Asking);
        Crew(cam, eye);
        Lives(world, t, eye);
        Draws(t, cam, eye);
    }

    void Lives(double world, float t, Vector3 eye)
    {
        if (home != null && mine != Shared.Me) home.Becomes(mine, mine = Shared.Me, t, world);
        if (home != null)
        {
            Errands(world, t);
            foreach (var (which, hands, deed, take, who, at, clock) in told)
                if (deed == Taking && evening?.Hand(which, who, take, at, world) != true) home.Told(which, who, take, at, Mathf.Max(0f, t - (float)(world - clock)), Mathf.Max(1, hands));
            TheLoose(world, t);
            told.Clear();
            Sails(world);
            Visits();
        }
        herd.Step(world, t, crew, others);
        if (home != null)
        {
            evening?.Step(world, t, crew);
            Fish(t);
            Voices(t, eye);
            Lies(t);
        }
        was = t;
    }

    void Draws(float t, Camera cam, Vector3 eye)
    {
        var to = written;
        var looks = cam.transform.forward;
        float tall = Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad), wide = tall * cam.aspect, cos = 1f / Mathf.Sqrt(1f + tall * tall + wide * wide) - 0.05f, reach = Crews.Here?.ArmsReach ?? 1f;
        drawing = LowWork.Run(() =>
        {
            to.Clear();
            seen = herd.Draw(to, origin, eye, looks, cos, t);
            touches = home != null && home.Within(eye, looks, reach, t, out touched);
        });
    }

    void Taken()
    {
        using var cost = Cost.Of(Putting);
        if (drawing.IsFaulted) Debug.LogException(drawing.Exception);
        drawing = null;
        reaches = touches;
        inReach = touched;
        (written, shown) = (shown, written);
        if (mesh == null)
        {
            mesh = new Mesh { name = "A place's animals", hideFlags = HideFlags.DontSave, indexFormat = IndexFormat.UInt32 };
            mesh.MarkDynamic();
        }
        mesh.Clear();
        if (shown.indices == 0) return;
        const MeshUpdateFlags quick = MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontRecalculateBounds;
        mesh.SetVertices(shown.verts, 0, shown.corners, quick);
        mesh.SetNormals(shown.normals, 0, shown.corners, quick);
        mesh.SetColors(shown.colours, 0, shown.corners, quick);
        mesh.SetTriangles(shown.tris, 0, shown.indices, 0, false);
        mesh.bounds = new Bounds(Vector3.zero, Vector3.one * (herd.round * 2f + 60f));
    }

    bool Known(int who) => who == Shared.Me ? knows.Known : visits.TryGetValue(who, out int n) && n > DogKnows.Visits;

    void Crew(Camera cam, Vector3 eye)
    {
        crew.Clear();
        foreach (var mate in Crews.Shared)
            if (Crews.Alive(mate) && mate.IsSpawned) One(mate.Who, mate.Feet, mate.Eyes, mate.LookYaw);
        if (crew.Count == 0 && Crews.Here is { } here) One(Shared.Me, here.transform.position, eye, cam.transform.eulerAngles.y);
    }

    void One(int who, Vector3 feet, Vector3 eyes, float yaw)
    {
        float turn = yaw * Mathf.Deg2Rad;
        var ahead = new Vector3(Mathf.Sin(turn), 0f, Mathf.Cos(turn));
        crew.Add(new BeastCrew { who = who, feet = feet, hand = eyes + ahead * 0.55f + Vector3.down * 0.42f + new Vector3(ahead.z, 0f, -ahead.x) * 0.12f, known = home != null && Known(who) });
    }

    void Sails(double world)
    {
        if (!GameClock.Reached(nextSails)) return;
        nextSails = GameClock.Next(SailsEvery);
        float seconds = lastSails > 0f ? Mathf.Max(0.1f, (float)world - lastSails) : SailsEvery;
        lastSails = (float)world;
        if (home.dog == null) return;
        sails.Begin();
        foreach (var b in LandFaces.BoatsHere)
        {
            if (b == null || b.Stowed || !b.isActiveAndEnabled) continue;
            var at = b.transform.position;
            sails.Sees(b, (new Vector2(at.x - home.dogEnd.x, at.z - home.dogEnd.z)).magnitude, b.HasSail && b.SailSet > 0.1f, seconds);
        }
        home.sail = sails.Coming;
        home.landed |= sails.Landed;
        if (sails.Bark && home.DogAtTheEnd) Sounds.Once(BeastSounds.Bark, home.dogEnd + Vector3.up * 0.5f, 0.8f, 1f, 3f, 160f);
    }

    void Visits()
    {
        if (home.dog == null) return;
        foreach (var c in crew)
        {
            if (c.who != Shared.Me) continue;
            float away = (c.feet - home.Pose(home.all.IndexOf(home.dog), float.IsNaN(was) ? 0f : was).at).magnitude;
            if (knows.Step(away))
            {
                GameFolder.SetInt(kept, knows.visits);
                GameFolder.SaveSettings();
                nextTell = 0f;
            }
            if (!Shared.Joined || away > TellsWithin || !GameClock.Reached(nextTell)) return;
            nextTell = GameClock.Next(TellsEvery);
            Tell(0, knows.visits, Knowing, true, default);
        }
    }

    void Fish(float t)
    {
        var things = LooseThings.Instance;
        if (things == null) return;
        fish.RemoveWhere(f => f == null || f.State != LooseState.Free);
        foreach (var x in things.All)
        {
            if (x == null || !x.IsFish || x.State != LooseState.Free || fish.Contains(x) || x.Body != null && x.Body.linearVelocity.magnitude > Settled) continue;
            var at = x.transform.position;
            fish.Add(x);
            if (Mathf.Abs(at.y - home.big.height(new Vector2(at.x, at.z))) < 0.6f) home.Fish(new Vector2(at.x, at.z), t);
        }
        if (!LooseThings.Keeper || home.Eaten(t) is not { } gone) return;
        for (int k = things.All.Count - 1; k >= 0; k--)
        {
            var x = things.All[k];
            if (x == null || !x.IsFish || x.State != LooseState.Free) continue;
            var lies = x.transform.position;
            if ((new Vector2(lies.x, lies.z) - gone).magnitude < 0.5f) things.Remove(x);
        }
    }

    void Errands(double world, float t)
    {
        if (LooseThings.Instance is not { Rule: not null } things) return;
        if (things.CameToRest is { thing: var thrown, thrower: var by })
        {
            things.CameToRest = null;
            if (thrown != null) Say(new VillageBeasts.Thrown(thrown.Id, new Vector2(thrown.transform.position.x, thrown.transform.position.z), new Vector2(by.x, by.z)), world);
        }
        foreach (var (east, north, deed, _, thing, at, clock) in told)
            if (deed == Fetching) home.Fetches(new VillageBeasts.Thrown(thing, at, east, north), Mathf.Max(0f, t - (float)(world - clock)));
        told.RemoveAll(one => one.deed == Fetching);
        things.InAMouth = home.HasInHisMouth(t) is { } mouth ? (home.Fetching, mouth) : null;
    }

    void TheLoose(double world, float t)
    {
        foreach (var (faces, which, deed, _, _, at, clock) in told)
            if (deed == Loosed && !Shared.Keeper) home.WasLetLoose(new VillageBeasts.LetLoose(which, at, faces * Mathf.Deg2Rad, Mathf.Max(0f, t - (float)(world - clock))), t);
        told.RemoveAll(one => one.deed == Loosed);
        if (!Shared.Keeper || !Shared.Together || !GameClock.Reached(nextLoose)) return;
        nextLoose = GameClock.Next(TellsEvery);
        if (home.FetchNow(t) is { } fetch) Say(fetch.one, world - (t - fetch.from));
        foreach (var one in home.LooseNow(t)) Shared.Send.AnimalHand(Place, Mathf.RoundToInt(one.faces * Mathf.Rad2Deg), one.which, Loosed, false, Shared.Me, one.at, world - (t - one.t));
    }

    static void Say(in VillageBeasts.Thrown one, double world)
    {
        if (Shared.Joined) Shared.Send.AnimalHand(Place, one.East, one.North, Fetching, true, one.thing, one.at, world);
        else Shared.AnimalSaid?.Invoke(Place, one.East, one.North, Fetching, true, one.thing, one.at, world);
    }

    void Voices(float t, Vector3 eye)
    {
        ear = eye;
        if (voicesReady < BeastSounds.All.Length) Sounds.Ready(BeastSounds.All[voicesReady++]);
        if (!float.IsNaN(was)) home.Crossed(was, t, Asked);
        home.EveningHeard(Asked);
        int to = home.TalksToHim(t);
        if (to == saysTo) return;
        saysTo = to;
        if (to < 0 || alive == null) return;
        var who = alive.life.people[to];
        Hums.Said(new HumLine { notes = Said, mouth = TalkHum.MouthOf(alive.Folk.people[to], who.row), moment = Mathf.FloorToInt(t) }, () => alive.life.Now(who, was).at + Vector3.up * 1.4f);
    }

    static readonly HumNote[] Said = { new(0f, 0.16f, 1.12f, 0.6f, true, false, 'h', 'e'), new(0.2f, 0.13f, 1f, 0.45f, false, false, 'l', 'o'), new(0.42f, 0.3f, 0.86f, 0.6f, true, true, 'b', 'o') };

    void Asked(string name, Vector3 at, float loud)
    {
        var (much, near, far) = BeastSounds.Heard(name);
        if ((at - ear).sqrMagnitude > far * far) return;
        Sounds.Once(name, at + Vector3.up * 0.3f, loud * much, 0.94f + 0.12f * Mathf.Repeat(loud * 7.3f, 1f), near, far);
    }

    void Lies(float t)
    {
        bool there = home.DogLiesThere(t) && home.DogOut < 0.3f;
        if (body.activeSelf != there) body.SetActive(there);
        if (!there) return;
        body.transform.SetPositionAndRotation(home.dogLies, Quaternion.LookRotation(new Vector3(home.alive.plan.site.Side.x, 0f, home.alive.plan.site.Side.y)));
    }

    void Hands(float t)
    {
        if (home == null || Crews.Here is not { } me) return;
        if (pointed) me.LooseAt = null;
        pointed = false;
        bool closed = me.HandClosed;
        if (holds)
        {
            int now = Mathf.Max(1, me.HandsHeld);
            bool dog = home.all[holding] == home.dog;
            if (dog && me.HandHeld && (now != hands || GameClock.Reached(nextStroke)))
            {
                hands = now;
                nextStroke = GameClock.Next(StrokeEvery);
                me.Touch(body.transform, new Vector3(0f, 0.2f, 0.1f), StrokeEvery);
                Tell(holding, hands, Taking, true, default);
            }
            if (!dog && me.HandHeld && Shared.Together && GameClock.Reached(nextHeld) && home.HenOf(holding) < 0)
            {
                nextHeld = GameClock.Next(TellsEvery);
                Tell(holding, 1, Taking, true, default);
            }
            if (!me.HandHeld || dog && (home.Pose(holding, t).at - me.transform.position).magnitude > 2.6f)
            {
                holds = false;
                var feet = me.transform.position;
                Tell(holding, 0, Taking, false, new Vector2(feet.x, feet.z));
            }
        }
        else if (reaches && me.HandsEmpty && !me.Aboard && me.LooseAt == null)
        {
            me.LooseAt = inReach.at;
            pointed = true;
            if (closed && !wasClosed)
            {
                holding = inReach.which;
                holds = true;
                hands = 1;
                nextStroke = 0f;
                Tell(holding, 1, Taking, true, default);
            }
        }
        wasClosed = closed;
    }

    public string Report() => $"{herd.all.Count} animals, {seen.bodies} in sight, {seen.triangles} triangles";
}
